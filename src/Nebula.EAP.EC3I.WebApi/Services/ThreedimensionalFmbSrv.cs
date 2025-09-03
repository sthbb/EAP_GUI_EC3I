using FluentFTP.Helpers;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Nebula.EAP.EC3I.WebApi.Models;
using Nebula.EAP.EC3I.WebApi.Models._ViewEntities;
using Nebula.EAP.EC3I.WebApi.Models._ViewEntities.ThreedimensionalFmb;
using Nebula.EAP.EC3I.WebApi.Models.Chart;
using Nebula.EAP.EC3I.WebApi.Utilities;
using Nebula.Next.Common.Model;
using Nebula.Next.Common.Utilities;
using NPOI.SS.Formula.Functions;
using NPOI.Util;
using NPOI.XSSF.UserModel;
using Org.BouncyCastle.Ocsp;
using Quartz.Util;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Text;
using TNT.Engine;
using TNT.Engine.Utilities;
using TNT.Engine.WebQuery;
using static Nebula.EAP.EC3I.WebApi.Models.CommonConst;

namespace Nebula.EAP.EC3I.WebApi.Services
{
    /// <summary>
    /// 3dfmb服务类
    /// </summary>
    public class ThreedimensionalFmbSrv
    {

        //查询类
        private readonly WebQueryCenter _dataCenter;
        private readonly AppSettings _settings;
        //月日字符串
        private readonly string _monthDayStr = "MM/dd";

        /// <summary>
        /// 带参构造
        /// </summary>
        /// <param name="dataCenter"></param>
        /// <param name="settings"></param>
        public ThreedimensionalFmbSrv([FromServices] WebQueryCenter dataCenter, IOptions<AppSettings> settings)
        {
            _dataCenter = dataCenter;
            _settings = settings.Value;
        }

        /// <summary>
        /// 获取公司相关信息和工站数据
        /// </summary>
        /// <returns></returns>
        public FacEqpTypeInfoDto GetFacAndEqpTypeInfo()
        {

            var res= (FacEqpTypeInfoDto)tnt.Select<RptBaseInfo>(("IS_DEFAULT", "true")).FirstOrDefault();
            res.EqpTypeInfos = tnt.Select<RptEqpType>().Select(s=>new EqpTypeInfoV { 
                Name=s.NAME,
                Desc=s.DESC
            }).ToList();
            return res;
        }

        /// <summary>
        /// 获取设备FMB数据
        /// </summary>
        /// <param name="companyCode">公司编码</param>
        /// <param name="facId">厂别编号</param>
        /// <param name="eqpType">设备工站</param>
        /// <param name="modelId">设备型号</param>
        /// <param name="eqpId">设备编号</param>
        /// <returns></returns>
        public List<EqpFmbInfoDto> GetEqpFmbInfo(string companyCode,string facId,string eqpType, string modelId,string eqpId)
        {
            var fileStr = " \"EQP_STATE\",\"CONTROL_STATE\",\"RECIPE_ID\",\"LOT_ID\",\"MTBA\",\"MTBF\",RS.\"OEE\",RS.\"DT\"";
            var otherFileStr = "\"EQP_STATE\",\"CONTROL_STATE\",\"RECIPE_ID\",\"LOT_ID\",\"MTBA\",\"MTBF\",\"OEE\" || '%' AS \"OEE\",\"DT\" || 'h' AS \"DT\"";
            var sqlSb = new StringBuilder();
            sqlSb.Append(" select ");
            sqlSb.Append(" \"EQP_TYPE\",\"MODEL_ID\",RS.\"EQP_ID\", \"LOC_INDEX\", ");
            sqlSb.Append(fileStr);
            sqlSb.Append(" from \"RPT_EQP\" RE INNER JOIN ");
            sqlSb.Append(" (select ROW_NUMBER() OVER (partition BY \"EQP_ID\" ORDER BY \"CREATE_TIME\" DESC) AS  \"ROWID\", ");
            sqlSb.Append(" \"EQP_ID\",");
            sqlSb.Append(otherFileStr);
            sqlSb.Append(" from \"RPT_STATISTICS\") ");
            sqlSb.Append(" RS ON RE.\"EQP_ID\"=RS.\"EQP_ID\" WHERE \"COMPANY_CODE\"=@COMPANY_CODE AND \"ROWID\"=1 AND \"FAC_ID\"=@FAC_ID AND RE.\"EQP_TYPE\" IN(SELECT \"NAME\" FROM \"RPT_EQP_TYPE\" WHERE \"COMPANY_CODE\"=@COMPANY_CODE AND \"FAC_ID\"=@FAC_ID)  ");
            if (!string.IsNullOrEmpty(eqpType))
            {
                sqlSb.Append(" AND \"EQP_TYPE\"=@EQP_TYPE ");
            }
            if (!string.IsNullOrEmpty(modelId))
            {
                sqlSb.Append(" AND \"MODEL_ID\"=@MODEL_ID ");
            }
            if (!string.IsNullOrEmpty(eqpId))
            {
                sqlSb.Append(" AND RS.\"EQP_ID\"=@EQP_ID ");
            }
            return tnt.GetDataTable(_settings.ConnStr.DataBase.IndexKey, sqlSb.ToString(), ("EQP_TYPE", eqpType),
                ("MODEL_ID", modelId),
                ("EQP_ID", eqpId),
                ("FAC_ID", facId),
                ("COMPANY_CODE", companyCode)).ToList<EqpFmbInfoDto>();
        }

        /// <summary>
        /// 获取设备状态数据
        /// </summary>
        /// <param name="companyCode">工厂编号</param>
        /// <param name="facId">厂别编号</param>
        /// <param name="eqpType">设备工站</param>
        /// <param name="modelId">设备型号</param>
        /// <returns></returns>
        public EqpStateDto GetEqoState(string companyCode,string facId,string eqpType, string modelId)
        {
            var res = new EqpStateDto();
            var eqpFmbInfos =  GetEqpFmbInfo(companyCode, facId, eqpType, modelId, null);
            if (eqpFmbInfos == null || eqpFmbInfos.Count == 0)
            {
                return res;
            }
            var eqpStateDatas = eqpFmbInfos.GroupBy(g => g.EQP_STATE).Select(s => new StateData
            {
                label = s.Key,
                value = s.Sum(t => 1).ToString()
            }).ToList();
            res.PieData = new List<StateData>();
            var pmData = eqpStateDatas.FirstOrDefault(w => w.label == "PM");
            if (pmData != null)
            {
                pmData.color = "#ff9f46";
                res.PieData.Add(pmData);
            }
            var idleData = eqpStateDatas.FirstOrDefault(w => w.label == "IDLE");
            if (idleData != null)
            {
                idleData.color = "#dee136";
                res.PieData.Add(idleData);
            }
            var runData = eqpStateDatas.FirstOrDefault(w => w.label == "RUN");
            if (runData != null)
            {
                runData.color = "#3ec15e";
                res.PieData.Add(runData);
            }
            var downData = eqpStateDatas.FirstOrDefault(w => w.label == "DOWN");
            if (downData != null)
            {
                downData.color = "#db3333";
                res.PieData.Add(downData);
            }
            res.OnLine = eqpFmbInfos.Count;
            var nowStr = DateTime.Now.ToString("yyyy-MM-dd");
            var oeeDatas = GetEqpTypeDatas("RPT_OEE", nowStr + " 00:00:00", nowStr + " 23:59:59", companyCode, facId, eqpType, modelId);
            res.Oee = oeeDatas.OrderByDescending(o => o.DATE_TYPE).GroupBy(g => g.DATE_TYPE).Select(s => new {
                DAY = s.Key,
                TOTAL = s.Sum(t => double.Parse(t.TVAL))
            }).FirstOrDefault().TOTAL;
            return res;
        }

        /// <summary>
        /// 获取设备报警信息
        /// </summary>
        /// <param name="companyCode"></param>
        /// <param name="facId"></param>
        /// <param name="eqpType"></param>
        /// <param name="modelId"></param>
        /// <param name="eqpId"></param>
        /// <returns></returns>
        public List<EqpAlarmInfoDto> GetEqpAlarmInfo(string companyCode,string facId, string eqpType, string modelId, string eqpId)
        {
            var sqlSb=new StringBuilder();
            sqlSb.Append("select RE.\"EQP_ID\", \"ALARM_ID\", \"ALARM_TEXT\", \"ALARM_COUNT\", \"LATEST_TIME\",\"ALARM_LEVEL\",RE.\"EQP_TYPE\",RE.\"MODEL_ID\" FROM \"RPT_EQP\" ");
            sqlSb.Append("RE INNER JOIN \"RPT_ALARM_INFO\" RAI ON RE.\"EQP_ID\"=RAI.\"EQP_ID\" WHERE \"COMPANY_CODE\"=@COMPANY_CODE AND \"FAC_ID\"=@FAC_ID ");
            if (!string.IsNullOrEmpty(eqpType))
            {
                sqlSb.Append(" AND \"EQP_TYPE\"=@EQP_TYPE ");
            }
            if (!string.IsNullOrEmpty(modelId))
            {
                sqlSb.Append(" AND \"MODEL_ID\"=@MODEL_ID ");
            }
            if (!string.IsNullOrEmpty(eqpId))
            {
                sqlSb.Append(" AND RE.\"EQP_ID\"=@EQP_ID ");
            }
            var res = tnt.GetDataTable(_settings.ConnStr.DataBase.IndexKey, sqlSb.ToString(), ("EQP_TYPE", eqpType),
                ("MODEL_ID", modelId),
                ("EQP_ID", eqpId),
                ("FAC_ID", facId),
                ("COMPANY_CODE", companyCode)).ToList<EqpAlarmInfoDto>();
            res.ForEach(r =>
            {
                r.LATEST_TIME = DateTime.Parse(DateTime.Now.ToString("yyyy-MM-dd") + " " + r.LATEST_TIME.ToString("HH:mm:ss"));
            });
            res.ForEach(r =>
            {
                var tsSpan = DateTime.Now - r.LATEST_TIME;
                if (tsSpan.TotalHours>=0 && tsSpan.TotalHours <= 6)
                {
                    r.IS_PROCESSED = false;
                }
                else
                {
                    r.LATEST_TIME = r.LATEST_TIME.AddDays(-1);
                    r.IS_PROCESSED = true;
                }
            });
            res=res.OrderByDescending(o=>o.LATEST_TIME).ToList<EqpAlarmInfoDto>();
            return res;
        }

        /// <summary>
        /// 获取设备效率分析
        /// </summary>
        /// <param name="companyCode"></param>
        /// <param name="facId"></param>
        /// <param name="eqpType"></param>
        /// <param name="modelId"></param>
        /// <returns></returns>
        public ChartSeriesListInfo GetEqpEfficiency(string companyCode,string facId, string eqpType, string modelId)
        {
            var res = new ChartSeriesListInfo() { LegendDatas=new List<string>(),SeriesDatas=new List<SeriesDataInfo>()};
            (res.XDatas, var startTime, var endTime) = GetTimeInfo(7);
            GetChartSeriesDatas(res, "RPT_EFFICIENCY", startTime, endTime, companyCode, facId, eqpType, modelId);
            res.Limit = 65;
            res.Goal = 90;
            return res;
        }

        /// <summary>
        /// 获取设备MTBF/A
        /// </summary>
        /// <param name="companyCode"></param>
        /// <param name="facId"></param>
        /// <param name="eqpType"></param>
        /// <param name="modelId"></param>
        /// <returns></returns>
        public ChartSeriesListInfo GetEqpMtbfa(string companyCode, string facId, string eqpType, string modelId)
        {
            var res = new ChartSeriesListInfo() { LegendDatas = new List<string>(), SeriesDatas = new List<SeriesDataInfo>() };
            (res.XDatas, var startTime, var endTime) = GetTimeInfo(7);
            GetChartSeriesDatas(res, "RPT_MTBA", startTime, endTime, companyCode, facId, eqpType, modelId);
            res.Limit = 65;
            res.Goal = 90;
            return res;
        }

        /// <summary>
        /// 获取设备OEE
        /// </summary>
        /// <param name="companyCode"></param>
        /// <param name="facId"></param>
        /// <param name="eqpType"></param>
        /// <param name="modelId"></param>
        /// <returns></returns>
        public ChartSeriesListInfo GetOee(string companyCode, string facId, string eqpType, string modelId)
        {
            var res = new ChartSeriesListInfo() { LegendDatas = new List<string>() { "OEE"}, SeriesDatas = new List<SeriesDataInfo>() };
            (res.XDatas, var startTime, var endTime) = GetTimeInfo(12);
            var typeDatas = GetEqpTypeDatas("RPT_OEE", startTime, endTime, companyCode, facId, eqpType, modelId);
            //数据里面的真实日期
            var gpDatas = typeDatas.OrderBy(o => o.DATE_TYPE).GroupBy(g => g.DATE_TYPE).Select(s => s.Key).ToList();
            var dataInfo = new SeriesDataInfo() { Name="OEE",SeriesData=new List<string>()};
            for (var i = 0; i < res.XDatas.Length; i++)
            {
                dataInfo.SeriesData.Add((typeDatas.Where(w => w.DATE_TYPE == gpDatas[i]).Sum(s => decimal.Parse(s.TVAL)).ToString()));
            }
            res.SeriesDatas.Add(dataInfo);
            res.Limit = 50;
            res.Goal = 60;
            return res;
        }


        /// <summary>
        /// 获取设备单机稼动率
        /// </summary>
        /// <param name="companyCode"></param>
        /// <param name="facId"></param>
        /// <param name="eqpType"></param>
        /// <param name="modelId"></param>
        /// <param name="eqpId"></param>
        /// <param name="endTime"></param>
        /// <param name="dataType"></param>
        /// <returns></returns>
        public ChartSeriesListInfo GetEqpOeeInfo(string companyCode, string facId, string eqpType, string modelId,string eqpId,string endTime, ReportTimeRange dataType)
        {
            var res = new ChartSeriesListInfo() { LegendDatas = new List<string>(), SeriesDatas = new List<SeriesDataInfo>() };
            var dayFormatStr = "yyyy-MM-dd";
            var dayFormat = new DateTimeFormatInfo() { ShortDatePattern=dayFormatStr };

            var end_time = Convert.ToDateTime(endTime, dayFormat);
            string startTime = "";
            
            (res.XDatas, startTime, endTime) = GetTimeInfo(7,end_time,endHourStr:"08:00:00");
            GetChartSeriesDatas(res, "RPT_OEE", startTime, endTime, companyCode, facId, eqpType, modelId, eqpId, "DATA_TYPE");

            
            return res;
        }

        /// <summary>
        /// 获取日期数据以及对应的开始时间和结束时间
        /// </summary>
        /// <param name="dayCount"></param>
        /// <param name="speficTime"></param>
        /// <param name="startHourStr"></param>
        /// <param name="endHourStr"></param>
        /// <returns></returns>
        private (string[], string, string) GetTimeInfo(int dayCount,DateTime? speficTime=null,string startHourStr= "08:00:00", string endHourStr=null)
        {

            //当前时间
            var now = DateTime.Now;
            if (speficTime.HasValue)
            { 
                now=speficTime.Value;
            }
            var dateStr = new string[dayCount];
            //开始时间为当前时间往前推6天
            var startDate = now.AddDays(-(dayCount-1));
            var startTime = startDate.ToString("yyyy-MM-dd ") + " " +startHourStr;
            //循环添加日期
            for (var i = 0; i < dayCount; i++)
            {
                dateStr[i] = startDate.AddDays(i).ToString(_monthDayStr);
            }
            var endTime = now.ToString("yyyy-MM-dd HH:mm:ss");
            if (!string.IsNullOrEmpty(endHourStr))
            {
                endTime = now.ToString("yyyy-MM-dd") +" " +endHourStr;
            }
            return (dateStr, startTime, endTime);
        }


        /// <summary>
        /// 获取设备报警
        /// </summary>
        /// <param name="companyCode"></param>
        /// <param name="facId">厂别</param>
        /// <param name="eqpType"></param>
        /// <returns></returns>
        public ChartSeriesListInfo GetEqpAlarm(string companyCode, string facId, string eqpType)
        {
            var res = new ChartSeriesListInfo() { LegendDatas = new List<string>(), SeriesDatas = new List<SeriesDataInfo>() };
            //获取日期数组
            (res.XDatas, var startTime, var endTime) = GetTimeInfo(7);
            GetChartSeriesDatas(res, "RPT_ALARM", startTime, endTime, companyCode, facId, eqpType, null);
            res.Limit = 60;
            return res;
        }

        /// <summary>
        /// 获取设备报警
        /// </summary>
        /// <param name="companyCode">厂别</param>
        /// <param name="facId">厂别</param>
        /// <param name="eqpType"></param>
        /// <returns></returns>
        public ChartSeriesListInfo GetGreenLitghtRate(string companyCode, string facId, string eqpType)
        {
            var res = new ChartSeriesListInfo() { LegendDatas = new List<string>(), SeriesDatas = new List<SeriesDataInfo>() };
            //获取日期数组
            (res.XDatas, var startTime, var endTime) = GetTimeInfo(7);
            GetChartSeriesDatas(res, "RPT_GREEN_RATE", startTime, endTime, companyCode, facId, eqpType, null);
            res.Limit = 60;
            return res;
        }


        /// <summary>
        /// 获取程序对比
        /// </summary>
        /// <param name="companyCode"></param>
        /// <param name="facId"></param>
        /// <param name="eqpType"></param>
        /// <param name="modelId"></param>
        /// <returns></returns>
        public ChartSeriesListInfo GetEqpProgramCheck(string companyCode, string facId, string eqpType, string modelId)
        {
            var res = new ChartSeriesListInfo() { LegendDatas = new List<string>(), SeriesDatas = new List<SeriesDataInfo>() };
            //获取日期数组
            (res.XDatas, var startTime, var endTime) = GetTimeInfo(7);
            GetChartSeriesDatas(res, "RPT_CHECK_FAIL", startTime, endTime, companyCode, facId, eqpType, modelId);
            res.Limit = 65;
            res.Goal = 90;
            return res;
        }

        /// <summary>
        /// 获取设备时序图
        /// </summary>
        /// <param name="companyCode"></param>
        /// <param name="facId"></param>
        /// <param name="eqpType"></param>
        /// <param name="modelId"></param>
        /// <param name="eqpId"></param>
        /// <param name="dateTime"></param>
        /// <param name="dateType"></param>
        /// <returns></returns>
        public ChartSeriesListInfo GetEqpRunTimePercentageInfo(string companyCode, string facId, string eqpType, string modelId, string eqpId, string dateTime, string dateType)
        {
            var res = new ChartSeriesListInfo() { LegendDatas = new List<string>(), SeriesDatas = new List<SeriesDataInfo>() };
            string startTime;
            string endTime;
            var dtFormat = new DateTimeFormatInfo() { ShortDatePattern= "yyyy-MM-dd" };
            startTime = dateTime;
            DateTime data_time = Convert.ToDateTime(dateTime, dtFormat);
            endTime = data_time.AddDays(1).ToString("yyyy-MM-dd");
            res.XDatas = new string[] { "09:00", "10:00", "11:00", "12:00", "13:00", "14:00", "15:00", "16:00", "17:00", "18:00", "19:00", "20:00", "21:00", "22:00", "23:00", "00:00", "01:00", "02:00", "03:00", "04:00", "05:00", "06:00", "07:00", "08:00" };
            GetChartSeriesDatas(res, "RPT_RUNTIME_PERCENT", startTime, endTime, companyCode, facId, eqpType, modelId,eqpId, "DATA_TYPE", TimeGroup.Hour);
            res.Limit = 65;
            res.Goal = 90;
            return res;
        }

        /// <summary>
        /// 获取图表数据
        /// </summary>
        /// <param name="res"></param>
        /// <param name="tableName"></param>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <param name="companyCode"></param>
        /// <param name="facId"></param>
        /// <param name="eqpType"></param>
        /// <param name="modelId"></param>
        /// <param name="eqpId"></param>
        /// <param name="typeFieldName"></param>
        /// <param name="timeGroup"></param>
        private void GetChartSeriesDatas(ChartSeriesListInfo res,string tableName,string startTime,string endTime, string companyCode, string facId, string eqpType, string modelId,string eqpId=null, string typeFieldName = "EQP_TYPE", TimeGroup timeGroup = TimeGroup.Day)
        {

            var typeDatas = GetEqpTypeDatas(tableName, startTime, endTime, companyCode, facId, eqpType, modelId,eqpId,typeFieldName, timeGroup);
            //数据里面的真实日期
            var gpDatas = typeDatas.OrderBy(o=>o.DATE_TYPE).GroupBy(g => g.DATE_TYPE).Select(s=>s.Key).ToList();
            res.LegendDatas = typeDatas.GroupBy(g => g.DATA_TYPE).Select(s => s.Key).ToList();
            foreach (var name in res.LegendDatas)
            {
                var dateData = new SeriesDataInfo() { Name = name, SeriesData = new List<string>() };
                for (var i = 0; i < res.XDatas.Length; i++)
                {
                    //查询对应日期值（用假日起数据代替）
                    dateData.SeriesData.Add(typeDatas.FirstOrDefault(w => w.DATA_TYPE == name && w.DATE_TYPE == gpDatas[i])?.TVAL ?? "0");
                }
                res.SeriesDatas.Add(dateData);
            }
        }
        /// <summary>
        /// 获取数据
        /// </summary>
        /// <param name="tableName"></param>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <param name="companyCode"></param>
        /// <param name="facId"></param>
        /// <param name="eqpType"></param>
        /// <param name="modelId"></param>
        /// <param name="eqpId"></param>
        /// <param name="typeFieldName"></param>
        /// <param name="timeGroup"></param>
        /// <returns></returns>
        private List<BaseTypeDataDto> GetEqpTypeDatas(string tableName, string startTime, string endTime, string companyCode, string facId, string eqpType, string modelId,string eqpId=null,string typeFieldName="EQP_TYPE", TimeGroup timeGroup = TimeGroup.Day)
        {
            //默认天
            var dateTypeFieldStr = "to_char(RP.\"CREATE_TIME\",'MM/DD')";
            //小时
            if (timeGroup == TimeGroup.Hour)
            {
                dateTypeFieldStr = "to_char(RP.\"CREATE_TIME\",'hh24:00')";
            }
            //周
            else if (timeGroup == TimeGroup.Week)
            {
                dateTypeFieldStr = "date_part('week',RP.\"CREATE_TIME\")";
            }
            //月
            else if (timeGroup == TimeGroup.Month)
            {
                dateTypeFieldStr = "to_char(RP.\"CREATE_TIME\",'YYYY/MM')";
            }
            var sqlSb = new StringBuilder();
            sqlSb.Append("select ");
            sqlSb.Append('\"');
            sqlSb.Append(typeFieldName);
            sqlSb.Append('\"');
            sqlSb.Append(" AS \"DATA_TYPE\"");
            sqlSb.Append(",SUM(\"VAL\") AS \"TVAL\",");
            sqlSb.Append(dateTypeFieldStr);
            sqlSb.Append(" AS \"DATE_TYPE\"");
            sqlSb.Append(" from \"RPT_EQP\" RE INNER JOIN ");
            sqlSb.Append('\"');
            sqlSb.Append(tableName);
            sqlSb.Append('\"');
            sqlSb.Append(" RP ");
            sqlSb.Append(" on RE.\"EQP_ID\"=RP.\"EQP_ID\"");
            sqlSb.Append(" WHERE \"COMPANY_CODE\"=@COMPANY_CODE AND \"FAC_ID\"=@FAC_ID ");
            if (!string.IsNullOrEmpty(eqpType))
            {
                sqlSb.Append(" AND \"EQP_TYPE\"=@EQP_TYPE ");
            }
            if (!string.IsNullOrEmpty(modelId))
            {
                sqlSb.Append(" AND \"MODEL_ID\"=@MODEL_ID ");
            }
            if (!string.IsNullOrEmpty(eqpId))
            {
                sqlSb.Append(" AND RP.\"EQP_ID\"=@EQP_ID ");
            }
            sqlSb.Append(" GROUP BY ");
            sqlSb.Append('\"');
            sqlSb.Append(typeFieldName);
            sqlSb.Append("\",");
            sqlSb.Append(dateTypeFieldStr);
            return tnt.GetDataTable(_settings.ConnStr.DataBase.IndexKey, sqlSb.ToString(), ("EQP_TYPE", eqpType),
                ("MODEL_ID", modelId),
                ("EQP_ID", eqpId),
                ("FAC_ID", facId),
                ("COMPANY_CODE", companyCode)
                ).ToList<BaseTypeDataDto>();
        }

    }

    /// <summary>
    /// 时间你分组
    /// </summary>
    public enum TimeGroup
    { 
        /// <summary>
        /// 小时
        /// </summary>
        Hour=1,

        /// <summary>
        /// 天
        /// </summary>
        Day=2,

        /// <summary>
        /// 周
        /// </summary>
        Week=3,

        /// <summary>
        /// 月
        /// </summary>
        Month=4,


    }
}
