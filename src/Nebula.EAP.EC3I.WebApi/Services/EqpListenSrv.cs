using Microsoft.AspNetCore.Mvc;
using Nebula.EAP.EC3I.WebApi.Models;
using System;
using System.Collections.Generic;
using System.Data;
using Nebula.EAP.EC3I.WebApi.Models._ViewEntities;
using TNT.Engine.WebQuery;
using TNT.Engine;
using System.Linq;
using static Nebula.EAP.EC3I.WebApi.Models.CommonConst;
using TNT.Engine.Entity;

namespace Nebula.EAP.EC3I.WebApi.Services
{
    /// <summary>
    /// 设备监听服务类
    /// </summary>
    public class EqpListenSrv
    {
        private readonly WebQueryCenter _dataCenter;

        /// <summary>
        /// 带参构造
        /// </summary>
        /// <param name="dataCenter"></param>
        public EqpListenSrv( [FromServices] WebQueryCenter dataCenter)
        {
            _dataCenter = dataCenter;
        }

        /// <summary>
        /// 获取设备Fmb数据
        /// </summary>
        /// <param name="eqpType"></param>
        /// <param name="modelId"></param>
        /// <param name="facId"></param>
        /// <returns></returns>
        public (List<EqpVM>, List<SelectComboxVM>) GetFMBQueryData(string eqpType, string modelId, string facId)
        {
            List<EqpVM> list = _dataCenter.QueryDataTable("GETFMBINFORMATION_BYAREA", _dataCenter.GetDefaultVer(),
                ("EQP_TYPE", eqpType),
                ("MODEL_ID", modelId),
                ("EAP_ID", ""),
                ("FAC_ID", facId))?.ToList<EqpVM>();
            if (list != null && !string.IsNullOrWhiteSpace(facId))
            {
                list = list.Where(item => item.FAC_ID == facId).ToList();
            }

            CalcMTBAFAndDT();
            var data = _dataCenter.QueryDataTable("GetMtbafDtInfo", _dataCenter.GetDefaultVer(),
                ("EQP_TYPE", eqpType));
            var beginTime = BeginTime();
            if (list == null)
            {
                return (new List<EqpVM>(), new List<SelectComboxVM>());
            }
            list.ForEach(item => {
                if (data == null || data.Rows.Count == 0)
                {
                    return;
                }
                var eqpList = data.Select("EQP_ID = '" + item.EQP_ID + "'")?.ToList();
                if (eqpList == null)
                {
                    return;
                }
                SetItemData(eqpList, beginTime, ref item);
            });
            var pieData = GetPieData(list);
            return (list, pieData);
        }

        /// <summary>
        /// 获取饼图数据
        /// </summary>
        /// <param name="eqpDatas"></param>
        /// <returns></returns>
        internal static List<SelectComboxVM> GetPieData(List<EqpVM> eqpDatas)
        {
            var states = new List<string> { EqpState.RUN, EqpState.IDLE, EqpState.DOWN, ControlState.OFFLINE };
            var pieData = new List<SelectComboxVM>();
            states.ForEach(item => {
                int count = 0;
                if (item == ControlState.OFFLINE)
                {
                    count = eqpDatas.Count(x => x.CONTROL_STATE == item);
                }
                else if (item == EqpState.DOWN)
                {
                    count = eqpDatas.Count(x => (x.EQP_STATE == item || x.EQP_STATE == EqpState.PM) && x.CONTROL_STATE != ControlState.OFFLINE);
                }
                else
                {
                    count = eqpDatas.Count(x => x.EQP_STATE == item && x.CONTROL_STATE != ControlState.OFFLINE);
                }
                if (count > 0)
                    pieData.Add(new SelectComboxVM { label = item, value = count.ToString() });

            });
            return pieData;
        }

        /// <summary>
        /// 计算MTBAF和DT
        /// </summary>
        internal void CalcMTBAFAndDT()
        {
            try
            {
                //结束时间
                var endTime = DateTime.Now;
                //结束小时
                var endHour = endTime.Hour;
                //结束分钟
                var endMinute = endTime.Minute;
                //前一天
                var preDay = endTime.AddDays(-1).ToString("yyyy-MM-dd");
                //当天
                var currDay = endTime.ToString("yyyy-MM-dd");

                //开始时间
                DateTime? startTime = null;

                //所有设备编号
                var allEapIds = new List<string>();

                if ((endHour > 8 && endHour < 20) || (endHour == 8 && endMinute >= 30) || (endHour == 20 && endMinute <= 30))
                {
                    startTime = DateTime.Parse(currDay + " 8:30:00");
                }
                else if (endHour > 20)
                {
                    startTime = DateTime.Parse(currDay + " 20:30:00");
                }
                else
                {
                    startTime = DateTime.Parse(preDay + " 20:30:00");
                }
                //清空表TMP_UTILIZATION_BASEDATA
                _dataCenter.QueryExecute("ClearTmpUtilzationBaseData", _dataCenter.GetDefaultVer());
                #region --开始时间小于执行时间，并且结束时间处于执行时间的区间。计算执行开始时间和结束时间的间隔，单位是秒，属于该执行时间区间的稼动率
                //查询符合条件的记录
                var oeeStateHists = tnt.SelectByOperator<OeeStateHist>(
                    ("START_TIME", OperatorType.Less, startTime),
                    ("END_TIME", OperatorType.Between, (startTime.Value, endTime)));
                var gpOEEInfos = new List<TmpUtilizationBaseData>();
                GetTmpUtilzationBasedata(oeeStateHists, gpOEEInfos, allEapIds, startTime.Value, endTime, t => (int)((TimeSpan)(t.END_TIME - startTime)).TotalSeconds);
                #endregion

                #region --开始时间处于执行时间的区间，但是结束时间大于执行区间结束时间或者没有结束。计算开始时间至执行结束时间的间，单位是秒，属于该执行时间区间的稼动率
                //查询符合条件的记录
                oeeStateHists = tnt.SelectByOperator<OeeStateHist>(
                    ("START_TIME", OperatorType.Between, (startTime.Value, endTime)),
                    ("END_TIME", OperatorType.Greater, startTime));
                //因为tnt不支持or条件，所以END_TIME的or条件的查询独立
                oeeStateHists.AddRange(
                    tnt.SelectByOperator<OeeStateHist>(
                    ("START_TIME", OperatorType.Between, (startTime.Value, endTime)),
                    ("END_TIME", OperatorType.Equal, null))
                );
                GetTmpUtilzationBasedata(oeeStateHists, gpOEEInfos, allEapIds, startTime.Value, endTime, t => (int)(endTime - t.START_TIME).TotalSeconds);
                #endregion

                #region --开始时间小于执行开始时间，结束时间大于执行结束时间或没有结束 。计算执行区间的时间间隔，单位是秒，属于该执行时间区间的稼动率。
                //查询符合条件的记录
                oeeStateHists = tnt.SelectByOperator<OeeStateHist>(
                    ("START_TIME", OperatorType.Less, startTime),
                    ("END_TIME", OperatorType.Greater, endTime));
                //因为tnt不支持or条件，所以END_TIME的or条件的查询独立
                oeeStateHists.AddRange(
                    tnt.SelectByOperator<OeeStateHist>(
                    ("START_TIME", OperatorType.Between, (startTime.Value, endTime)),
                    ("END_TIME", OperatorType.Equal, null))
                );
                GetTmpUtilzationBasedata(oeeStateHists, gpOEEInfos, allEapIds, startTime.Value, endTime, t => (int)((TimeSpan)(endTime - startTime)).TotalSeconds);
                #endregion

                #region --开始时间和结束时间处于执行时间的区间的时间间隔，单位是秒，属于该执行时间区间的稼动率。
                //查询符合条件的记录
                oeeStateHists = tnt.SelectByOperator<OeeStateHist>(
                    ("START_TIME", OperatorType.GreaterEqual, startTime),
                    ("END_TIME", OperatorType.LessEqual, endTime));

                GetTmpUtilzationBasedata(oeeStateHists, gpOEEInfos, allEapIds, startTime.Value, endTime, t => (int)(t.END_TIME - t.START_TIME).TotalSeconds);

                #endregion
                //一天总秒数
                var dayTotalSenconds = 86400;
                //开始时间和当前时间相差天数
                var diffDayas = ((TimeSpan)(startTime - DateTime.Now)).TotalSeconds / dayTotalSenconds;

                //插入统计记录
                gpOEEInfos.ForEach(g =>
                {
                    tnt.Insert<TmpUtilizationBaseData>(g);
                });

                //查询设备
                if (allEapIds.Any()) {
                    var eqpDatas = tnt.SelectByOperator<Eqp>(("EQP_ID", OperatorType.In, allEapIds.Distinct().ToList()));
                    //更新设备OEE
                    eqpDatas.ForEach(e =>
                    {
                        e.OEE = gpOEEInfos
                        .Where(w => w.EQP_ID == e.EQP_ID)
                        .GroupBy(g => new {
                            g.EQP_ID,
                            g.MODEL_ID,
                            g.EQP_TYPE
                        })
                        .Select(s => s.Sum(t => t.TOTAL_TIME)).FirstOrDefault() / dayTotalSenconds / diffDayas;
                        tnt.Update(e);
                    });
                }
            }
            catch
            {
                // 8
            }
        }

        /// <summary>
        /// 获取TMP_UTILIZATION_BASEDATA数据
        /// </summary>
        /// <param name="oeeStateHists"></param>
        /// <param name="gpOEEInfos"></param>
        /// <param name="allEapIds"></param>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <param name="selFunc"></param>
        internal static void GetTmpUtilzationBasedata(
            List<OeeStateHist> oeeStateHists,
            List<TmpUtilizationBaseData> gpOEEInfos,
            List<string> allEapIds,
            DateTime startTime,
            DateTime endTime,
            Func<OeeStateHistJoinEqp,int> selFunc
            )
        {
            //查询设备编号
            var eqpIds = oeeStateHists.GroupBy(g => g.EQP_ID).Select(g => g.Key).ToList();
            //存在设备才处理
            if (eqpIds.Any())
            {
                allEapIds.AddRange(eqpIds);
                //查询设备信息
                var eqpInfos = tnt.SelectByOperator<Eqp>(("EQP_ID", OperatorType.In, eqpIds)).Select(s => new {
                    s.EQP_ID,
                    s.MODEL_ID,
                    s.EQP_TYPE
                }).ToList();

                //查询统计信息
                gpOEEInfos.AddRange(
                    oeeStateHists.Join(eqpInfos, oh => oh.EQP_ID, e => e.EQP_ID, (oh, e) => new OeeStateHistJoinEqp
                    {
                        EQP_ID = oh.EQP_ID,
                        MODEL_ID = e.MODEL_ID,
                        EQP_TYPE = e.EQP_TYPE,
                        MES_STATE = oh.MES_STATE,
                        START_TIME = oh.START_TIME,
                        END_TIME = oh.END_TIME
                    }).GroupBy(g => new
                    {
                        g.EQP_ID,
                        g.MODEL_ID,
                        g.EQP_TYPE,
                        g.MES_STATE
                    }).Select(s => new TmpUtilizationBaseData
                    {
                        IP = "JOB",
                        EQP_ID = s.Key.EQP_ID,
                        MODEL_ID = s.Key.MODEL_ID,
                        EQP_TYPE = s.Key.EQP_TYPE,
                        MES_STATE = s.Key.MES_STATE,
                        TOTAL_TIME = s.Sum(selFunc),
                        SUM_START_TIME = startTime,
                        SUM_END_TIME = endTime,
                        SUM_COUNT = s.Count()
                    }).ToList()
                );
            }

        }

        internal sealed class OeeStateHistJoinEqp
        {
            public string EQP_ID { get; set; }

            public string MODEL_ID { get; set; }

            public string EQP_TYPE { get; set; }

            public string MES_STATE { get; set; }

            public DateTime START_TIME { get; set; }

            public DateTime END_TIME { get; set; }
        }

        /// <summary>
        /// 计算OEE
        /// </summary>
        /// <param name="facId"></param>
        /// <param name="eqpType"></param>
        /// <param name="modelId"></param>
        /// <param name="eqpIds"></param>
        /// <returns></returns>
        public List<CustReportTimeV> CalcOEE(string facId,string eqpType,string modelId,List<string> eqpIds)
        {
            //当前时间
            var currentTime = DateTime.Now;
            //当前小时
            var currentHour = currentTime.Hour;
            //当前分钟
            var currentMinute = currentTime.Minute;

            //开始时间
            DateTime? startTime = null;

            //结束时间
            DateTime? endTime = currentTime;

            if (((currentHour == 8 && currentMinute > 30) || currentHour > 9) && (currentHour < 20 || (currentHour == 20 && currentMinute <= 30)))
            {
                startTime = DateTime.Parse(currentTime.ToString("yyyy-MM-dd") + " 08:30:00.000");
            }
            else if (((currentHour == 20 && currentMinute > 30) || currentHour > 20) && currentHour < 24)
            {
                startTime = DateTime.Parse(currentTime.ToString("yyyy-MM-dd") + " 20:30:00.000");
            }
            else
            {
                startTime = DateTime.Parse(currentTime.AddDays(-1).ToString("yyyy-MM-dd") + " 20:30:00.000");
            }
            try
            {
                var eqpOeeInfo = tnt.Select<EqpOeeInfo>(("EQP_TYPE", eqpType), ("MODEL_ID", modelId)).FirstOrDefault();
                if (eqpOeeInfo == null)
                {
                    eqpOeeInfo = new EqpOeeInfo
                    {
                        EQP_TYPE = eqpType,
                        OEE = 0,
                        SEND_REPORT_TIME = DateTime.Now,
                        MODEL_ID = modelId
                    };
                    tnt.Insert(eqpOeeInfo);
                }
                else
                {
                    eqpOeeInfo.OEE = 0;
                    eqpOeeInfo.SEND_REPORT_TIME = DateTime.Now;
                    tnt.Update(eqpOeeInfo);
                }
                //一小时3600秒
                var hourSeconds = 3600;
                //一天24小时
                var dayHours = 24;
                //MES状态
                var mesStateStr = "PROD";
                //查询指定时间内工站下设备的OEE状态
                var oeeFirstDays = tnt.SelectByOperator<OeeStateHist>(
                    ("EQP_ID", OperatorType.In, eqpIds),
                    ("MES_STATE", OperatorType.Equal, mesStateStr),
                    ("START_TIME", OperatorType.Less, startTime),
                    ("END_TIME", OperatorType.Between, (startTime.Value.AddSeconds(-1), endTime.Value.AddSeconds(1)))
                    )?.Sum(s => ((TimeSpan)(s.END_TIME - startTime)).TotalSeconds / hourSeconds / dayHours) ?? 0;
                eqpOeeInfo.OEE += (int)oeeFirstDays;

                //查询指定时间内工站下设备的OEE状态
                var oeeSecondDays = tnt.SelectByOperator<OeeStateHist>(
                    ("EQP_ID", OperatorType.In, eqpIds),
                    ("MES_STATE", OperatorType.Equal, mesStateStr),
                    ("END_TIME", OperatorType.Greater, endTime),
                    ("START_TIME", OperatorType.Between, (startTime.Value.AddSeconds(-1), endTime.Value.AddSeconds(1)))
                    )?.Sum(s => ((TimeSpan)(endTime - s.START_TIME)).TotalSeconds / hourSeconds / dayHours) ?? 0;
                eqpOeeInfo.OEE += (int)oeeSecondDays;

                //因为tnt不支持or分两条语句执行
                oeeSecondDays = tnt.SelectByOperator<OeeStateHist>(
                    ("EQP_ID", OperatorType.In, eqpIds),
                    ("MES_STATE", OperatorType.Equal, mesStateStr),
                    ("END_TIME", OperatorType.Equal, null),
                    ("START_TIME", OperatorType.Between, (startTime.Value.AddSeconds(-1), endTime.Value.AddSeconds(1)))
                    )?.Sum(s => ((TimeSpan)(endTime - s.START_TIME)).TotalSeconds / hourSeconds / dayHours) ?? 0;
                eqpOeeInfo.OEE += (int)oeeSecondDays;


                //查询指定时间内工站下设备的OEE状态
                var oeeThirdDays = tnt.SelectByOperator<OeeStateHist>(
                    ("EQP_ID", OperatorType.In, eqpIds),
                    ("MES_STATE", OperatorType.Equal, mesStateStr),
                    ("START_TIME", OperatorType.Less, startTime),
                    ("END_TIME", OperatorType.Greater, endTime)
                    )?.Sum(s => ((TimeSpan)(endTime - startTime)).TotalSeconds / hourSeconds / dayHours) ?? 0;
                eqpOeeInfo.OEE += (int)oeeThirdDays;

                //因为tnt不支持or分两条语句执行
                oeeThirdDays = tnt.SelectByOperator<OeeStateHist>(
                    ("EQP_ID", OperatorType.In, eqpIds),
                    ("MES_STATE", OperatorType.Equal, mesStateStr),
                    ("START_TIME", OperatorType.Less, startTime),
                    ("END_TIME", OperatorType.Equal, null)
                    )?.Sum(s => ((TimeSpan)(endTime - startTime)).TotalSeconds / hourSeconds / dayHours) ?? 0;
                eqpOeeInfo.OEE += (int)oeeThirdDays;

                //查询指定时间内工站下设备的OEE状态
                var oeeFourthdDays = tnt.SelectByOperator<OeeStateHist>(
                    ("EQP_ID", OperatorType.In, eqpIds),
                    ("MES_STATE", OperatorType.Equal, mesStateStr),
                    ("START_TIME", OperatorType.Greater, startTime),
                    ("END_TIME", OperatorType.Less, endTime)
                    )?.Sum(s => (s.END_TIME - s.START_TIME).TotalSeconds / hourSeconds / dayHours) ?? 0;
                eqpOeeInfo.OEE += (int)oeeFourthdDays;



                //对应的设备数量
                var facEqpCount = eqpIds.Count;
                var defEqpCount = 1;
                if (facEqpCount > 0)
                {
                    defEqpCount = facEqpCount;
                }
                eqpOeeInfo.OEE += (int)(eqpOeeInfo.OEE / (((TimeSpan)(endTime - startTime)).TotalSeconds / hourSeconds / dayHours * defEqpCount));

                tnt.Update(eqpOeeInfo);
                return tnt.Select<EqpOeeInfo>(("EQP_TYPE", eqpType), ("MODEL_ID", modelId)).Select(s => new CustReportTimeV
                {
                    EQP_TYPE = s.EQP_TYPE,
                    MODEL_ID = s.MODEL_ID,
                    OEE = s.OEE,
                    SEND_REPORT_TIME = s.SEND_REPORT_TIME.ToString("yyyy-MM-dd HH:mm:ss"),
                    DUR_TIME = defEqpCount
                }).ToList();
            }
            catch 
            { 
            // 8
            }
            return new List<CustReportTimeV>();
        }

        /// <summary>
        /// 获取开始时间
        /// </summary>
        /// <returns></returns>
        public DateTime BeginTime()
        {
            string StartTime = "";
            if ((DateTime.Now.Hour >= 9 || (DateTime.Now.Hour == 8 && DateTime.Now.Minute >= 30)) && (DateTime.Now.Hour < 20 || (DateTime.Now.Hour == 20 && DateTime.Now.Minute < 30)))
            {
                StartTime += DateTime.Now.ToString("yyyy-MM-dd") + " 08:30:00";
            }
            else if (DateTime.Now.Hour < 9)
            {
                StartTime += DateTime.Now.AddDays(-1).ToString("yyyy-MM-dd") + " 20:30:00";
            }
            else
            {
                StartTime += DateTime.Now.ToString("yyyy-MM-dd") + " 20:30:00";
            }
            return DateTime.Parse(StartTime);
        }

        /// <summary>
        /// 设置Item数据
        /// </summary>
        /// <param name="eqpList"></param>
        /// <param name="beginTime"></param>
        /// <param name="item"></param>
        public void SetItemData(List<DataRow> eqpList,DateTime beginTime, ref EqpVM item)
        {
            item.MTBA = 0;
            item.MTBF = 0;
            item.OEE = 0;
            item.RUN = 0;
            item.DT = 0;
            for (int i = 0; i < eqpList.Count; i++)
            {
                string dataType = (string)eqpList[i]["DATA_TYPE"];
                _ = double.TryParse(eqpList[i]["ASSISTANCE_TIME"].ToString(), out double assiTime);
                _ = double.TryParse(eqpList[i]["ASSISTANCE_COUNT"].ToString(), out double assiCount);
                _ = double.TryParse(eqpList[i]["PROD_TIME"].ToString(), out double prodTime);
     
                if (assiCount == 0)
                {
                    assiCount = 1;
                }
                double mtbaf = prodTime - assiTime;
                if (mtbaf < 0)
                {
                    mtbaf = 0;
                }

                switch (dataType)
                {
                    case "DT":
                        item.DT =  decimal.Round((decimal)assiTime / 3600, 2);
                        break;
                    case "MTBA":
                        item.MTBA = decimal.Round((decimal)(mtbaf / assiCount), 2);
                        break;
                    case "MTBF":
                        item.MTBF = decimal.Round((decimal)(mtbaf / assiCount), 2);
                        break;
                    case "PROD_TIME":
                        item.RUN =Double.Parse((assiTime / 60 / 60).ToString("0.00"));//H
                        item.OEE = Double.Parse((assiTime * 100 / ((DateTime.Now - beginTime).TotalSeconds)).ToString("0.00"));
                        break;
                    default:
                        break;
                }
            }
        }

        /// <summary>
        /// 获取设备报警记录
        /// </summary>
        /// <param name="eqpId"></param>
        /// <param name="modelId"></param>
        /// <returns></returns>
        public List<AlarmV> GetAlarmInfo(string eqpId,string modelId)
        {
            List<AlarmV> AlarmList = _dataCenter.QueryDataTable("GetAlarm", "V200_0004", ("EQP_ID", eqpId))?.ToList<AlarmV>();//("MODEL_ID", modelId), 
            return AlarmList;
        }

        /// <summary>
        /// 设置Item数据
        /// </summary>
        /// <param name="eqpList"></param>
        /// <param name="beginTime"></param>
        /// <param name="item"></param>
        public void SetItemData1(List<DataRow> eqpList, DateTime beginTime, ref EqpLinkEntity item)
        {
            item.MTBA = 0;
            item.MTBF = 0;
            item.OEE = 0;
            item.RUN = 0;
            item.DT = 0;
            for (int i = 0; i < eqpList.Count; i++)
            {
                string dataType = (string)eqpList[i]["DATA_TYPE"];
                _ = double.TryParse(eqpList[i]["ASSISTANCE_TIME"].ToString(), out double assiTime);
                _ = double.TryParse(eqpList[i]["ASSISTANCE_COUNT"].ToString(), out double assiCount);
                _ = double.TryParse(eqpList[i]["PROD_TIME"].ToString(), out double prodTime);

                if (assiCount == 0)
                {
                    assiCount = 1;
                }
                double mtbaf = prodTime - assiTime;
                if (mtbaf < 0)
                {
                    mtbaf = 0;
                }

                switch (dataType)
                {
                    case "DT":
                        item.DT = decimal.Round((decimal)assiTime / 3600, 2);
                        break;
                    case "MTBA":
                        item.MTBA = decimal.Round((decimal)(mtbaf / assiCount), 2);
                        break;
                    case "MTBF":
                        item.MTBF = decimal.Round((decimal)(mtbaf / assiCount), 2);
                        break;
                    case "PROD_TIME":
                        item.RUN = Double.Parse((assiTime / 60 / 60).ToString("0.00"));//H
                        item.OEE = Double.Parse((assiTime * 100 / ((DateTime.Now - beginTime).TotalSeconds)).ToString("0.00"));
                        break;
                    default:
                        break;
                }
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="eqpType"></param>
        /// <param name="modelId"></param>
        /// <param name="facId"></param>
        /// <returns></returns>
        public (List<EqpLinkEntity>, List<SelectComboxVM>) GetTMSQueryData(string eqpType, string modelId, string facId)
        {
            List<EqpLinkEntity> Tmsinfolist = _dataCenter.QueryDataTable("GETTMSINFORMATION", _dataCenter.GetDefaultVer(), 
                                             ("EQP_TYPE", eqpType), 
                                             ("MODEL_ID", modelId), 
                                             ("FAC_ID", facId))?.ToList<EqpLinkEntity>();
            if (Tmsinfolist != null && !string.IsNullOrWhiteSpace(facId))
            {
                Tmsinfolist = Tmsinfolist.Where(item => item.FAC_ID == facId).ToList();
            }

            _dataCenter.ProcedureNonQuery("UINIT_MTBAF_DT_CALC", "EAP");
            DataTable data = _dataCenter.QueryDataTable("GetMtbafDtInfo", _dataCenter.GetDefaultVer(),
                ("EQP_TYPE", eqpType));
            DateTime beginTime = BeginTime();
            Tmsinfolist.ForEach(item => {
                if (data == null || data.Rows.Count == 0)
                {
                    return;
                }
                List<DataRow> eqpList = data.Select("EQP_ID = '" + item.EQP_ID + "'")?.ToList();
                if (eqpList == null)
                {
                    return;
                }
                SetItemData1(eqpList, beginTime, ref item);
            });

            String[] states = new String[] { EqpState.RUN, EqpState.IDLE, EqpState.DOWN, ControlState.OFFLINE };
            List<SelectComboxVM> pieData1 = new List<SelectComboxVM>();
            states.ToList().ForEach(item => {
                int count = 0;
                if (item == ControlState.OFFLINE)
                {
                    count = Tmsinfolist.Where(x => x.CONTROL_STATE == item)?.Count() ?? 0;
                }
                else if (item == EqpState.DOWN)
                {
                    count = Tmsinfolist.Where(x => (x.EQP_STATE == item || x.EQP_STATE == EqpState.PM) && x.CONTROL_STATE != ControlState.OFFLINE)?.Count() ?? 0;
                }
                else
                {
                    count = Tmsinfolist.Where(x => x.EQP_STATE == item && x.CONTROL_STATE != ControlState.OFFLINE)?.Count() ?? 0;
                }
                if (count > 0)
                    pieData1.Add(new SelectComboxVM { label = item, value = count.ToString() });

            });
            return (Tmsinfolist, pieData1);
        }
    }
}
