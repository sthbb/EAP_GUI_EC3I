using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Nebula.EAP.EC3I.WebApi.ExternalInterface;
using Nebula.EAP.EC3I.WebApi.Models;
using Nebula.EAP.EC3I.WebApi.Models._ViewEntities;
using Nebula.EAP.EC3I.WebApi.Models.Chart;
using Nebula.EAP.EC3I.WebApi.Utilities;
using Nebula.Next.Common.Model;
using Nebula.Next.Common.RedisCommon;
using Nebula.Next.Common.Utilities;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using TNT.Engine;
using TNT.Engine.Utilities;
using TNT.Engine.WebQuery;

namespace Nebula.EAP.EC3I.WebApi.Services
{
    /// <summary>
    /// 看板数据
    /// </summary>
    public class BoardSrv
    {
        private readonly AppSettings _settings;
        private readonly Log _logger;
        private readonly EptSrv _eptSrv;
        private readonly MesSrv _mesSrv;

        private readonly WebQueryCenter _dataCenter;

        /// <summary>
        /// 
        /// </summary>
        public bool Eff { get; set; } = false;

        /// <summary>
        /// 
        /// </summary>
        public bool Mtba { get; set; } = false;

        /// <summary>
        /// 
        /// </summary>
        public bool AllOee { get; set; } = false;
        /// <summary>
        /// 存放看板临时数据
        /// </summary>
        public Dictionary<string, List<BoardBaseData>> EffData { get; set; } = new();

        /// <summary>
        /// 
        /// </summary>
        public Dictionary<string, List<BoardBaseData>> MtbaData { get; set; } = new();

        /// <summary>
        /// 
        /// </summary>
        public Dictionary<string, List<BoardBaseData>> AllOeeData { get; set; } = new();

        /// <summary>
        /// 
        /// </summary>
        public ArrayList OutPutSumData { get; set; } = new();

        /// <summary>
        /// 带参构造
        /// </summary>
        /// <param name="log"></param>
        /// <param name="settings"></param>
        /// <param name="eptSrv"></param>
        /// <param name="mesSrv"></param>
        /// <param name="dataCenter"></param>
        public BoardSrv([FromServices] Log log, IOptions<AppSettings> settings, [FromServices] EptSrv eptSrv, [FromServices] MesSrv mesSrv, [FromServices] WebQueryCenter dataCenter)
        {
            _dataCenter = dataCenter;
            _settings = settings.Value;
            _logger = log;
            _eptSrv = eptSrv;
            _mesSrv = mesSrv;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="queryId"></param>
        /// <param name="ver"></param>
        /// <param name="vtPar"></param>
        /// <returns></returns>
        public DataTable GetWEBQueryData(string queryId, string ver, params ValueTuple<string, object>[] vtPar)
        {
            return _dataCenter.QueryDataTable(queryId, ver, vtPar);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="queryId"></param>
        /// <param name="ver"></param>
        /// <param name="Page"></param>
        /// <param name="Size"></param>
        /// <param name="vtPar"></param>
        /// <returns></returns>
        public DataTable GetWEBQueryDataByPage(string queryId, string ver, int Page, int Size, params ValueTuple<string, object>[] vtPar)
        {
            return _dataCenter.QueryDataTableByPage(queryId, ver, Page, Size, vtPar);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="queryId"></param>
        /// <param name="ver"></param>
        /// <param name="vtPar"></param>
        /// <returns></returns>
        public bool IsExistsWEBQueryData(string queryId, string ver, params ValueTuple<string, object>[] vtPar)
        {
            return _dataCenter.QueryDataTable(queryId, ver, vtPar).Rows.Count > 0;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="queryId"></param>
        /// <param name="ver"></param>
        /// <param name="vtPar"></param>
        /// <returns></returns>
        public string GetWEBQueryDataScalar(string queryId, string ver, params ValueTuple<string, object>[] vtPar)
        {
            return _dataCenter.QueryExecuteScalar<string>(queryId, ver, vtPar);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="queryId"></param>
        /// <param name="ver"></param>
        /// <param name="msg"></param>
        /// <param name="vtPar"></param>
        /// <returns></returns>
        public bool QueryExecute(string queryId, string ver, ref string msg, params ValueTuple<string, object>[] vtPar)
        {
            return _dataCenter.QueryExecuteS(queryId, ver, out msg, vtPar);
        }
        /// <summary>
        /// 计算机台OEE,MTBA,GLR
        /// </summary>
        public void UpdateEqpMTBAOeeGlr()

        {
            try
            {
                DateTime dt = DateTime.Now;
                DateTime dt1 = dt.AddHours(-1);
                string dt2 = dt.ToString("yyyy-MM-dd HH");
                string dt3 = dt1.ToString("yyyy-MM-dd HH");
                var dts = "";
                var dte = "";
                dts = dt3 + ":00:00.000";
                dte = dt2 + ":00:00.000";

                //查询统计时间
                /***
                //获取run时间，及绿灯数量，和记录总数
                //Dictionary<string, OEE_EQP_TYPE_DATA> oeeEqpTypeDatas = GetAllEqpData(dts, dte);
                */
                //查询各个机台报警数
                Dictionary<string, OeeBaseDataV> baseDataMap = GetAllEqpOeeBaseData(dts, dte);
                foreach (var baseData in baseDataMap)
                {
                    //获取基础数据
                    decimal runTime = !baseData.Value.INFO.ContainsKey("PROD") ? 0 : baseData.Value.INFO["PROD"].TOTAL_TIME;
                    //可以通过查询机台报警数来实现，并且设定报警等级
                    decimal alarmCount = !baseData.Value.INFO.ContainsKey("DOWNALARM") || (int)baseData.Value.INFO["DOWNALARM"].TOTAL_COUNT == 0 ? 1 : (int)baseData.Value.INFO["DOWNALARM"].TOTAL_COUNT;


                    decimal totalCount = 0;
                    foreach (var item in baseData.Value.INFO.Values)
                    {
                        totalCount += item.TOTAL_COUNT;
                    }


                    //判断机台是否长时间处于一种状态
                    if ((int)baseData.Value.INFO["IDLE"].TOTAL_TIME+(int)baseData.Value.INFO["SETUP"].TOTAL_TIME
                        +(int)baseData.Value.INFO["PROD"].TOTAL_TIME + (int)baseData.Value.INFO["DOWNALARM"].TOTAL_TIME 
                        + (int)baseData.Value.INFO["DOWNSETUP"].TOTAL_TIME == 0)
                    {
                        //查询机台之前处于什么状态
                        tnt.Select<EqpHist>(("EQP_ID", baseData.Key), ("EVENT_NAME", "EqStateChanged"))?.FirstOrDefault();
                    }

                    //计算MTBA/
                    EqpUtilizationBaseData eqpUtiBaseData = GetBaseDataTemp(baseData.Key, "MTBA", dts, dte);

                    decimal runAlarm = runTime / alarmCount;
                    eqpUtiBaseData.BASE_DATA = Math.Round(runAlarm / 60000, 2).ToString();
                    eqpUtiBaseData.TOTAL_TIME = runAlarm;
                    eqpUtiBaseData.TOTAL_COUNT = alarmCount;
                    baseData.Value.INFO.Add("MTBA", eqpUtiBaseData);

                    /***
                    ////计算GRL
                    //CUST_EQP_UTILIZATION_BASDATA glr = GetBaseDataTemp(baseData.Key, "GLR", dts, dte);
                    //decimal grlData = (decimal)runCount / totalCount;
                    //glr.BASE_DATA = Math.Round(grlData * 100, 2).ToString();
                    //glr.TOTAL_TIME = totalCount;
                    //glr.TOTAL_COUNT = runCount;

                    //baseData.Value.INFO.Add("GLR", glr);
                    */
                    //查询是否已经存在数据
                    List<EqpUtilizationBaseDataV> baseDatas = _dataCenter.QueryDataTable("GetBaseDataBetweenTime", _dataCenter.GetDefaultVer()
                        , ("FAC_ID", null),("EQP_TYPE", null),("MODEL_ID", null), ("MES_STATE", null),("EQP_ID", baseData.Key),("START_TIME", dts),("END_TIME", dte)).ToList<EqpUtilizationBaseDataV>();

                    //插入数据
                    foreach (var item in baseData.Value.INFO.Values)
                    {
                        EqpUtilizationBaseDataV baseTemp = baseDatas.FirstOrDefault(b => b.Equals(item));
                        if (baseTemp == null)
                        {
                            try
                            {
                                 tnt.Insert<EqpUtilizationBaseData>(item);
                            }
                            catch (Exception ex)
                            {
                                _logger.AddError("UpdateEqpMTBAOeeGlr_insert=>" + ex);
                            }
                        }

                    }
                }
            }
            catch (Exception ex)
            {
                _logger.AddError("UpdateEqpMTBAOeeGlr=>" + ex);
            }

        }
        /// <summary>
        /// 初始化数据
        /// </summary>
        /// <param name="eqpId"></param>
        /// <param name="mesState"></param>
        /// <param name="dts"></param>
        /// <param name="dte"></param>
        /// <returns></returns>

        private static EqpUtilizationBaseData GetBaseDataTemp(string eqpId, string mesState, string dts, string dte)
        {
            EqpUtilizationBaseData d = new()
            {
                GUID = Guid.NewGuid().ToString(),
                TIME_KEY = TimeUtil.GetNowDateTime_20(),
                EQP_ID = eqpId,
                MES_STATE = mesState,
                START_TIME = Convert.ToDateTime(dts),
                END_TIME = Convert.ToDateTime(dte),
                EVENT_TIME = DateTime.Now,
                TOTAL_COUNT = 0,
                TOTAL_TIME = 0,
                BASE_DATA = "0"
            };
            return d;
        }

        private Dictionary<string, OeeBaseDataV> GetAllEqpOeeBaseData(string dts, string dte)
        {
            //时间段内所有状态变化时间
            List<ViewOeeStateHistV> oeeStateHistList = _dataCenter.QueryDataTable("GetOeeStateHistBetweenTime", _dataCenter.GetDefaultVer(), ("FAC_ID", null), ("MODEL_ID", null), ("START_TIME", dts), ("END_TIME", dte)).ToList<ViewOeeStateHistV>();

            Dictionary<string, OeeBaseDataV> baseData = new();

            foreach (var oeeStateHist in oeeStateHistList)
            {
                try
                {
                    EqpUtilizationBaseData stateDataTemp;
                    //初始化数据
                    //by EQP_ID
                    if (!baseData.ContainsKey(oeeStateHist.EQP_ID))
                    {
                        //初始化INFO
                        Dictionary<string, EqpUtilizationBaseData> baseDataMap = new() {
                            {  "IDLE",GetBaseDataTemp(oeeStateHist.EQP_ID, "IDLE", dts, dte) },
                            {  "SETUP",GetBaseDataTemp(oeeStateHist.EQP_ID, "SETUP", dts, dte) },
                            {  "PROD",GetBaseDataTemp(oeeStateHist.EQP_ID, "PROD", dts, dte) },
                            {  "DOWNALARM",GetBaseDataTemp(oeeStateHist.EQP_ID, "DOWNALARM", dts, dte) },
                            {  "DOWNSETUP",GetBaseDataTemp(oeeStateHist.EQP_ID, "DOWNSETUP", dts, dte) },
                    };

                        baseData.Add(oeeStateHist.EQP_ID, new OeeBaseDataV { EQP_ID = oeeStateHist.EQP_ID, INFO = baseDataMap });
                    }
                    if (oeeStateHist.MES_STATE == null)
                    {
                        //空数据不计算
                        continue;
                    }
                    //by MES_STATE 防止新增
                    if (!baseData[oeeStateHist.EQP_ID].INFO.ContainsKey(oeeStateHist.MES_STATE))
                    {
                        EqpUtilizationBaseData stateData = GetBaseDataTemp(oeeStateHist.EQP_ID, oeeStateHist.MES_STATE, dts, dte);
                        baseData[oeeStateHist.EQP_ID].INFO.Add(oeeStateHist.MES_STATE, stateData);
                        //赋中间值
                        stateDataTemp = baseData[oeeStateHist.EQP_ID].INFO[oeeStateHist.MES_STATE];
                    }
                    else
                    {
                        //赋中间值
                        stateDataTemp = baseData[oeeStateHist.EQP_ID].INFO[oeeStateHist.MES_STATE];
                    }
                    //累计时间
                    //秒
                    string unit = "millisecond";
                    decimal distance = 0;
                    //比较开始时间和结束时间是否超出范围
                   

                    if (oeeStateHist.END_TIME== DateTime.MinValue)
                    {
                        if ( DateTime.Compare(Convert.ToDateTime(dts), oeeStateHist.START_TIME) > 0)
                        {
                            //状态开始时间--(OEE开始时间--OEE结束时间)
                            distance = TimeUtil.CompareDateTime(Convert.ToDateTime(dte), Convert.ToDateTime(dts), unit);
                        }
                        else if (DateTime.Compare(oeeStateHist.START_TIME,Convert.ToDateTime(dts)) > 0 )
                        {
                            //OEE开始时间--(状态开始时间--OEE结束时间)
                            distance = TimeUtil.CompareDateTime(Convert.ToDateTime(dte), oeeStateHist.START_TIME, unit);
                        }
                        else
                        {
                            distance = 0;
                        }
                    }
                    else
                    {

                        if (DateTime.Compare(Convert.ToDateTime(dts), oeeStateHist.START_TIME) > 0 && (DateTime.Compare(Convert.ToDateTime(dte),oeeStateHist.END_TIME) > 0))
                        {
                            //状态开始时间--(OEE开始时间--状态结束时间)
                            distance = TimeUtil.CompareDateTime(oeeStateHist.END_TIME, Convert.ToDateTime(dts), unit);
                        }
                        else if (DateTime.Compare( oeeStateHist.START_TIME, Convert.ToDateTime(dts)) > 0 && (DateTime.Compare(oeeStateHist.END_TIME,Convert.ToDateTime(dte) ) > 0))
                        {
                            //(状态开始时间--OEE结束时间)--状态结束时间
                            distance = TimeUtil.CompareDateTime(Convert.ToDateTime(dte), oeeStateHist.START_TIME, unit);
                        }
                        else if (DateTime.Compare(Convert.ToDateTime(dts), oeeStateHist.START_TIME )> 0 && DateTime.Compare(oeeStateHist.END_TIME,Convert.ToDateTime(dte)) > 0)
                        {
                            //状态开始时间--(OEE开始时间--OEE结束时间)--状态结束时间
                            distance = TimeUtil.CompareDateTime(Convert.ToDateTime(dte), Convert.ToDateTime(dts), unit);
                        }
                        else
                        {
                            distance = TimeUtil.CompareDateTime(oeeStateHist.END_TIME, oeeStateHist.START_TIME, unit);
                        }

                    }

                    //记录数据
                    stateDataTemp.TOTAL_COUNT++;
                    stateDataTemp.TOTAL_TIME += distance;

                    stateDataTemp.GUID = Guid.NewGuid().ToString();
                    stateDataTemp.TIME_KEY = TimeUtil.GetNowDateTime_20();
                    stateDataTemp.EVENT_TIME = DateTime.Now;

                    //计算百分比
                    decimal percent = (stateDataTemp.TOTAL_TIME / TimeUtil.CompareDateTime(Convert.ToDateTime(dte), Convert.ToDateTime(dts), unit));
                    stateDataTemp.BASE_DATA = Math.Round(percent * 100, 2).ToString();
                }
                catch (Exception ex)
                {
                    _logger.AddError("GetAllEqpOeeBaseData=>" + ex);
                }

            }
            return baseData;
        }

        #region 设备效率分析
        /// <summary>
        /// 获取完整数据
        /// </summary>
        /// <returns></returns>
        public Dictionary<string, List<BoardBaseData>> GetBoardEffData4Board()
        {
            DateTime dt = DateTime.Now;
            string dts0 = dt.AddDays(-6).ToString("yyyy-MM-dd ");
            var dts = dts0 + " 08:00:00";
            var dte = dt.ToString("yyyy-MM-dd HH:mm:ss");

            //获取数据
            Dictionary<string, List<BoardBaseData>> dicBoardChartData = GetBoardBaseDataByTimeDistance(dts, dte, null);
            foreach (var item in dicBoardChartData)
            {
                List<BoardBaseData> list = item.Value.Where(b => b.DATA_TYPE == "PROD").ToList<BoardBaseData>();
                dicBoardChartData[item.Key] = list;
            }
            EffData = dicBoardChartData;
            return dicBoardChartData;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="dts"></param>
        /// <param name="dte"></param>
        /// <param name="mesSate"></param>
        /// <returns></returns>
        public Dictionary<string, List<BoardBaseData>> GetBoardBaseDataByTimeDistance(string dts, string dte, string mesSate)
        {
            return _eptSrv.GetBoardBaseDataByTimeDistance(CommonUtil.TimeStandard.DAY, dts, dte, null, null, null, null, mesSate);
        }



        #endregion

        #region 设备MTBA/MTBF

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public Dictionary<string, List<BoardBaseData>> GetBoardMTBAData4Board()
        {
            DateTime dt = DateTime.Now;
            string dts0 = dt.AddDays(-6).ToString("yyyy-MM-dd ");
            var dts = dts0 + " 08:00:00";
            var dte = dt.ToString("yyyy-MM-dd HH:mm:ss");
            //获取数据
            Dictionary<string, List<BoardBaseData>> dicBoardChartData = GetBoardBaseDataByTimeDistance(dts, dte, "MTBA");
            MtbaData = dicBoardChartData;
            return dicBoardChartData;
        }

        #endregion

        #region 设备报警统计分析

        /// <summary>
        /// 
        /// </summary>
        public void InsertHalfHourAlarmCount()
        {
            try
            {
                DateTime dt = DateTime.Now;
                DateTime dt1 = dt.AddHours(-1);
                string dt2 = dt.ToString("yyyy-MM-dd HH");
                string dt3 = dt1.ToString("yyyy-MM-dd HH");
                var dts = "";
                var dte = "";
                var dt_min = dt.Minute;
                if (dt_min >= 0 && dt_min < 30)
                {
                    dts = dt3 + ":30:00";
                    dte = dt3 + ":59:59";
                }
                else
                {
                    dts = dt2 + ":00:00";
                    dte = dt2 + ":30:00";
                }

                List<BoardAlarmReport> datatable = _dataCenter.QueryDataTable("GetHalfHourAlarm", _dataCenter.GetDefaultVer(), ("START_TIME", dts), ("END_TIME", dte)).ToList<BoardAlarmReport>();
                foreach (BoardAlarmReport alarm in datatable)
                {
                    List<BoardAlarmReport> dtalarm = _dataCenter.QueryDataTable("GetRepeatBoardAlarm", _dataCenter.GetDefaultVer(), ("EQP_TYPE", alarm.EQP_TYPE), ("START_TIME", dts), ("END_TIME", dte)).ToList<BoardAlarmReport>();
                    if (dtalarm.Count == 0)
                    {
                        try
                        {
                            TntExtend.ExecuteInsert(_settings.ConnStr.DataBase.Key, "BOARD_ALARM_REPORT", ("TIME_KEY", TimeUtil.GetNowDateTime_20()), ("EQP_TYPE", alarm.EQP_TYPE), ("ALARM_COUNT", alarm.ALARM_COUNT), ("START_TIME", dts), ("END_TIME", dte), ("EVENT_TIME", dt), ("GUID", Guid.NewGuid().ToString()));
                        }
                        catch (Exception ex)
                        {

                            _logger.AddError("InsertToBOARD_ALARM_REPORT=>" + ex);
                        }
                    }
                }
            }
            catch (Exception ex)
            {

                _logger.AddError("InsertHalfHourAlarmCount=>" + ex);
            }
        }

        #endregion

        #region 设备报警统计分析(3DFMB)

        /// <summary>
        /// 
        /// </summary>
        public void InsertHalfHourAlarmCount_3dfmb()
        {
            try
            {
                DateTime dt = DateTime.Now;
                DateTime dt1 = dt.AddHours(-1);
                string dt2 = dt.ToString("yyyy-MM-dd HH");
                string dt3 = dt1.ToString("yyyy-MM-dd HH");
                var dts = "";
                var dte = "";
                var dt_min = dt.Minute;
                if (dt_min >= 0 && dt_min < 30)
                {
                    dts = dt3 + ":30:00";
                    dte = dt3 + ":59:59";
                }
                else
                {
                    dts = dt2 + ":00:00";
                    dte = dt2 + ":30:00";
                }

                var datatable = _dataCenter.QueryDataTable("GetHalfHourAlarm_3dfmb", _dataCenter.GetDefaultVer(), ("START_TIME", dts), ("END_TIME", dte)).ToList<RptAlarm>();
                foreach (var alarm in datatable)
                {
                    var dtalarm = _dataCenter.QueryDataTable("GetRepeatBoardAlarm_3dfmb", _dataCenter.GetDefaultVer(), ("FAC_ID", alarm.FAC_ID), ("EQP_TYPE", alarm.EQP_TYPE),  ("START_TIME", dts), ("END_TIME", dte)).ToList<RptAlarm>();
                    if (dtalarm.Count == 0)
                    {
                        try
                        {
                            TntExtend.ExecuteInsert(_settings.ConnStr.DataBase.Key, "RPT_ALARM", ("TIME_KEY", TimeUtil.GetNowDateTime_20()), ("FAC_ID", alarm.FAC_ID), ("EQP_TYPE", alarm.EQP_TYPE),  ("ALARM_COUNT", alarm.ALARM_COUNT), ("START_TIME", dts), ("END_TIME", dte), ("EVENT_TIME", dt), ("GUID", Guid.NewGuid().ToString()));
                        }
                        catch (Exception ex)
                        {

                            _logger.AddError("InsertToRPT_ALARM=>" + ex);
                        }
                    }
                }
            }
            catch (Exception ex)
            {

                _logger.AddError("InsertHalfHourAlarmCount_3dfmb=>" + ex);
            }
        }

        #endregion

        #region 设备程序对比统计分析

        #endregion

        #region 综合稼动率趋势

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public Dictionary<string, List<BoardBaseData>> GetBoardAllOeeData4Board()
        {
            DateTime dt = DateTime.Now;
            string dts0 = dt.AddDays(-11).ToString("yyyy-MM-dd ");
            var dts = dts0 + " 08:00:00";
            var dte = dt.ToString("yyyy-MM-dd HH:mm:ss"); 
            //获取数据
            Dictionary<string, List<BoardBaseData>> dicBoardChartData = GetBoardBaseDataByTimeDistance(dts, dte, null);

            //计算所有oee，以时间分开，封装12天数据
            Dictionary<string, List<BoardBaseData>> allOeeBaseData = new Dictionary<string, List<BoardBaseData>>();
            allOeeBaseData.Add("ALLOEE", new List<BoardBaseData>());

            for (int i = 11; i > -1; i--)
            {
                DateTime dt4 = Convert.ToDateTime(dt).AddDays(-i);
                _ = dt4.ToString("MM-dd");
                BoardBaseData baseDataTemp = new();
                //计算所有OEE，遍历所有符合时间的数据
                decimal allTotalTime = 0;
                decimal allProdTime = 0;
                foreach (var item in dicBoardChartData)
                {

                    foreach (var data in item.Value)
                    {
                        if (baseDataTemp.DATA_TIME == data.DATA_TIME)
                        {
                            if (data.DATA_TYPE != "MTBA")
                            {
                                allTotalTime += data.TOTAL_TIME;
                            }
                            if (data.DATA_TYPE == "PROD")
                            {
                                allProdTime += data.TOTAL_TIME;
                                baseDataTemp.EQP_COUNT += data.EQP_COUNT;
                            }
                        }

                    }
                }
                decimal percent = allTotalTime == 0 ? 0 : allProdTime / allTotalTime;
                baseDataTemp.BASE_DATA = Math.Round(percent * 100, 2).ToString();

            }
            this.AllOeeData = allOeeBaseData;
            return allOeeBaseData;
        }
  
        #endregion

        #region 磨划键合装片区域产出分析及日别、年、月、周出货量

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public ArrayList GetOutPutSum()
        {
            ArrayList al = new();
            List<QtyNums> Sumnum = new();

            //获取各站别产出
            List<QtyNums> BGnum = _dataCenter.QueryDataTable("Get12NumsOutput", _dataCenter.GetDefaultVer(), ("EQP_TYPE", "BackGrind")).ToList<QtyNums>();
            List<QtyNums> WSnum = _dataCenter.QueryDataTable("Get12NumsOutput", _dataCenter.GetDefaultVer(), ("EQP_TYPE", "WaferSaw")).ToList<QtyNums>();
            List<QtyNums> WBnum = _dataCenter.QueryDataTable("Get12NumsOutput", _dataCenter.GetDefaultVer(), ("EQP_TYPE", "WireBond")).ToList<QtyNums>();
            List<QtyNums> DBnum = _dataCenter.QueryDataTable("Get12NumsOutput", _dataCenter.GetDefaultVer(), ("EQP_TYPE", "DieBond")).ToList<QtyNums>();

            //获取七天总产量，当天产量可能为空 需处理
            DateTime dt = DateTime.Now;
            for (int i = -6; i <= 0; i++)
            {
                string dates = dt.AddDays(i).ToString("yyyy-MM-dd 00:00:00");
                var sum = _dataCenter.QueryDataTable("Get7SumOut", _dataCenter.GetDefaultVer(), ("DATES", dates)).ToList<QtyNums>().FirstOrDefault();
                if (sum is null)
                {
                    QtyNums nullQTY = new()
                    {
                        QTY = "0"
                    };
                    sum = nullQTY;
                }
                Sumnum.Add(sum);
            }

            //获取年月周产量
            List<QtyNums> Yearsum = _dataCenter.QueryDataTable("Get7SumOut", _dataCenter.GetDefaultVer(), ("DATES", "年")).ToList<QtyNums>();
            List<QtyNums> Monthsum = _dataCenter.QueryDataTable("Get7SumOut", _dataCenter.GetDefaultVer(), ("DATES", "月")).ToList<QtyNums>();
            List<QtyNums> Weeksum = _dataCenter.QueryDataTable("Get7SumOut", _dataCenter.GetDefaultVer(), ("DATES", "周")).ToList<QtyNums>();

            al.Add(BGnum);
            al.Add(WSnum);
            al.Add(WBnum);
            al.Add(DBnum);
            al.Add(Sumnum);
            al.Add(Yearsum);
            al.Add(Monthsum);
            al.Add(Weeksum);

            OutPutSumData = al;

            return al;
        }

        #endregion

        #region 绿灯率统计分析

        /// <summary>
        /// 
        /// </summary>
        public void InsertGreenRateCount()
        {
            try
            {
                DateTime dt = DateTime.Now;
                string dt2 = dt.ToString("yyyy-MM-dd");
                int h = dt.Hour;
                int m = dt.Minute;
                int s = dt.Second;
                int total = h * 3600 + m * 60 + s;
                //两点
                string dtA = dt2 + " 02:00:00";
                DateTime dt2dian = DateTime.Parse(dtA);
                int h2 = dt2dian.Hour;
                int m2 = dt2dian.Minute;
                int s2 = dt2dian.Second;
                int total2 = h2 * 3600 + m2 * 60 + s2;
                //四点半
                string dtB = dt2 + " 04:30:00";
                DateTime dt4dian = DateTime.Parse(dtB);
                int h4 = dt4dian.Hour;
                int m4 = dt4dian.Minute;
                int s4 = dt4dian.Second;
                int total4 = h4 * 3600 + m4 * 60 + s4;
                //七点
                string dtC = dt2 + " 07:00:00";
                DateTime dt7dian = DateTime.Parse(dtC);
                int h7 = dt7dian.Hour;
                int m7 = dt7dian.Minute;
                int s7 = dt7dian.Second;
                int total7 = h7 * 3600 + m7 * 60 + s7;
                //十点
                string dtD = dt2 + " 10:00:00";
                DateTime dt10dian = DateTime.Parse(dtD);
                int h10 = dt10dian.Hour;
                int m10 = dt10dian.Minute;
                int s10 = dt10dian.Second;
                int total10 = h10 * 3600 + m10 * 60 + s10;
                //十二点半
                string dtE = dt2 + " 12:30:00";
                DateTime dt12dian = DateTime.Parse(dtE);
                int h12 = dt12dian.Hour;
                int m12 = dt12dian.Minute;
                int s12 = dt12dian.Second;
                int total12 = h12 * 3600 + m12 * 60 + s12;
                //十五点
                string dtF = dt2 + " 15:00:00";
                DateTime dt15dian = DateTime.Parse(dtF);
                int h15 = dt15dian.Hour;
                int m15 = dt15dian.Minute;
                int s15 = dt15dian.Second;
                int total15 = h15 * 3600 + m15 * 60 + s15;
                //十七点半
                string dtG = dt2 + " 17:30:00";
                DateTime dt17dian = DateTime.Parse(dtG);
                int h17 = dt17dian.Hour;
                int m17 = dt17dian.Minute;
                int s17 = dt17dian.Second;
                int total17 = h17 * 3600 + m17 * 60 + s17;
                //二十二点
                string dtH = dt2 + " 22:00:00";
                DateTime dt22dian = DateTime.Parse(dtH);
                int h22 = dt22dian.Hour;
                int m22 = dt22dian.Minute;
                int s22 = dt22dian.Second;
                int total22 = h22 * 3600 + m22 * 60 + s22;
                if (total - total2 <= 300 && total - total2 >= 0)
                {
                    var dts2 = dt2 + " 02:00:00";
                    var dte2 = dt2 + " 02:05:00";
                    List<TodayGreenRate> datatable2O = _dataCenter.QueryDataTable("GetBoardGreenRate", _dataCenter.GetDefaultVer(), ("START_TIME", dts2), ("END_TIME", dte2)).ToList<TodayGreenRate>();
                    if (datatable2O.Count > 0)
                    {
                        return;
                    }
                    DataTable datatable = _dataCenter.QueryDataTable("GetEqpRUNStateCount", _dataCenter.GetDefaultVer());
                    foreach (DataRow ec in datatable.Rows)
                    {
                        string a = Convert.ToString(ec["EQP_TYPE"]);
                        string b = Convert.ToString(ec["EQP_STATE"]);
                        DataTable datatable2 = _dataCenter.QueryDataTable("GetAllEqpStateCount", _dataCenter.GetDefaultVer());
                        foreach (DataRow ec2 in datatable2.Rows)
                        {
                            string c = Convert.ToString(ec2["EQP_TYPE"]);
                            string d = Convert.ToString(ec2["EQP_STATE"]);
                            if (a == c)
                            {
                                float e = (float.Parse(b) / float.Parse(d)) * 100;
                                float f = (float)(Math.Round(e)) / 1;
                                TntExtend.ExecuteInsert(_settings.ConnStr.DataBase.Key, "BOARD_GREEN_RATE", ("TIME_KEY", TimeUtil.GetNowDateTime_20()), ("EQP_TYPE", c), ("GREEN_COUNT", b), ("GREEN_RATE", f), ("EQP_COUNT", d), ("START_TIME", dts2), ("END_TIME", dte2), ("EVENT_TIME", dt), ("GUID", Guid.NewGuid().ToString()));
                            }
                        }
                    }
                }

                if (total - total4 <= 300 && total - total4 >= 0)
                {
                    var dts4 = dt2 + " 04:30:00";
                    var dte4 = dt2 + " 04:35:00";
                    List<TodayGreenRate> datatable4 = _dataCenter.QueryDataTable("GetBoardGreenRate", _dataCenter.GetDefaultVer(), ("START_TIME", dts4), ("END_TIME", dte4)).ToList<TodayGreenRate>();
                    if (datatable4.Count > 0)
                    {
                        return;
                    }
                    DataTable datatable = _dataCenter.QueryDataTable("GetEqpRUNStateCount", _dataCenter.GetDefaultVer());
                    foreach (DataRow ec in datatable.Rows)
                    {
                        string a = Convert.ToString(ec["EQP_TYPE"]);
                        string b = Convert.ToString(ec["EQP_STATE"]);
                        DataTable datatable2 = _dataCenter.QueryDataTable("GetAllEqpStateCount", _dataCenter.GetDefaultVer());
                        foreach (DataRow ec2 in datatable2.Rows)
                        {
                            string c = Convert.ToString(ec2["EQP_TYPE"]);
                            string d = Convert.ToString(ec2["EQP_STATE"]);
                            if (a == c)
                            {
                                float e = (float.Parse(b) / float.Parse(d)) * 100;
                                float f = (float)(Math.Round(e)) / 1;
                                TntExtend.ExecuteInsert(_settings.ConnStr.DataBase.Key, "BOARD_GREEN_RATE", ("TIME_KEY", TimeUtil.GetNowDateTime_20()), ("EQP_TYPE", c), ("GREEN_COUNT", b), ("GREEN_RATE", f), ("EQP_COUNT", d), ("START_TIME", dts4), ("END_TIME", dte4), ("EVENT_TIME", dt), ("GUID", Guid.NewGuid().ToString()));
                            }
                        }
                    }
                }

                if (total - total7 <= 300 && total - total7 >= 0)
                {
                    var dts7 = dt2 + " 07:00:00";
                    var dte7 = dt2 + " 07:05:00";
                    List<TodayGreenRate> datatable7 = _dataCenter.QueryDataTable("GetBoardGreenRate", _dataCenter.GetDefaultVer(), ("START_TIME", dts7), ("END_TIME", dte7)).ToList<TodayGreenRate>();
                    if (datatable7.Count > 0)
                    {
                        return;
                    }
                    DataTable datatable = _dataCenter.QueryDataTable("GetEqpRUNStateCount", _dataCenter.GetDefaultVer());
                    foreach (DataRow ec in datatable.Rows)
                    {
                        string a = Convert.ToString(ec["EQP_TYPE"]);
                        string b = Convert.ToString(ec["EQP_STATE"]);
                        DataTable datatable2 = _dataCenter.QueryDataTable("GetAllEqpStateCount", _dataCenter.GetDefaultVer());
                        foreach (DataRow ec2 in datatable2.Rows)
                        {
                            string c = Convert.ToString(ec2["EQP_TYPE"]);
                            string d = Convert.ToString(ec2["EQP_STATE"]);
                            if (a == c)
                            {
                                float e = (float.Parse(b) / float.Parse(d)) * 100;
                                float f = (float)(Math.Round(e)) / 1;
                                TntExtend.ExecuteInsert(_settings.ConnStr.DataBase.Key, "BOARD_GREEN_RATE", ("TIME_KEY", TimeUtil.GetNowDateTime_20()), ("EQP_TYPE", c), ("GREEN_COUNT", b), ("GREEN_RATE", f), ("EQP_COUNT", d), ("START_TIME", dts7), ("END_TIME", dte7), ("EVENT_TIME", dt), ("GUID", Guid.NewGuid().ToString()));
                            }
                        }
                    }
                }

                if (total - total10 <= 300 && total - total10 >= 0)
                {
                    var dts10 = dt2 + " 10:00:00";
                    var dte10 = dt2 + " 10:05:00";
                    List<TodayGreenRate> datatable10 = _dataCenter.QueryDataTable("GetBoardGreenRate", _dataCenter.GetDefaultVer(), ("START_TIME", dts10), ("END_TIME", dte10)).ToList<TodayGreenRate>();
                    if (datatable10.Count > 0)
                    {
                        return;
                    }
                    DataTable datatable = _dataCenter.QueryDataTable("GetEqpRUNStateCount", _dataCenter.GetDefaultVer());
                    foreach (DataRow ec in datatable.Rows)
                    {
                        string a = Convert.ToString(ec["EQP_TYPE"]);
                        string b = Convert.ToString(ec["EQP_STATE"]);
                        DataTable datatable2 = _dataCenter.QueryDataTable("GetAllEqpStateCount", _dataCenter.GetDefaultVer());
                        foreach (DataRow ec2 in datatable2.Rows)
                        {
                            string c = Convert.ToString(ec2["EQP_TYPE"]);
                            string d = Convert.ToString(ec2["EQP_STATE"]);
                            if (a == c)
                            {
                                float e = (float.Parse(b) / float.Parse(d)) * 100;
                                float f = (float)(Math.Round(e)) / 1;
                                TntExtend.ExecuteInsert(_settings.ConnStr.DataBase.Key, "BOARD_GREEN_RATE", ("TIME_KEY", TimeUtil.GetNowDateTime_20()), ("EQP_TYPE", c), ("GREEN_COUNT", b), ("GREEN_RATE", f), ("EQP_COUNT", d), ("START_TIME", dts10), ("END_TIME", dte10), ("EVENT_TIME", dt), ("GUID", Guid.NewGuid().ToString()));
                            }
                        }
                    }
                }

                if (total - total12 <= 300 && total - total12 >= 0)
                {
                    var dts12 = dt2 + " 12:30:00";
                    var dte12 = dt2 + " 12:35:00";
                    List<TodayGreenRate> datatable12 = _dataCenter.QueryDataTable("GetBoardGreenRate", _dataCenter.GetDefaultVer(), ("START_TIME", dts12), ("END_TIME", dte12)).ToList<TodayGreenRate>();
                    if (datatable12.Count > 0)
                    {
                        return;
                    }
                    DataTable datatable = _dataCenter.QueryDataTable("GetEqpRUNStateCount", _dataCenter.GetDefaultVer());
                    foreach (DataRow ec in datatable.Rows)
                    {
                        string a = Convert.ToString(ec["EQP_TYPE"]);
                        string b = Convert.ToString(ec["EQP_STATE"]);
                        DataTable datatable2 = _dataCenter.QueryDataTable("GetAllEqpStateCount", _dataCenter.GetDefaultVer());
                        foreach (DataRow ec2 in datatable2.Rows)
                        {
                            string c = Convert.ToString(ec2["EQP_TYPE"]);
                            string d = Convert.ToString(ec2["EQP_STATE"]);
                            if (a == c)
                            {
                                float e = (float.Parse(b) / float.Parse(d)) * 100;
                                float f = (float)(Math.Round(e)) / 1;
                                TntExtend.ExecuteInsert(_settings.ConnStr.DataBase.Key, "BOARD_GREEN_RATE", ("TIME_KEY", TimeUtil.GetNowDateTime_20()), ("EQP_TYPE", c), ("GREEN_COUNT", b), ("GREEN_RATE", f), ("EQP_COUNT", d), ("START_TIME", dts12), ("END_TIME", dte12), ("EVENT_TIME", dt), ("GUID", Guid.NewGuid().ToString()));
                            }
                        }
                    }
                }
                if (total - total15 <= 300 && total - total15 >= 0)
                {
                    var dts15 = dt2 + " 15:00:00";
                    var dte15 = dt2 + " 15:05:00";
                    List<TodayGreenRate> datatable15 = _dataCenter.QueryDataTable("GetBoardGreenRate", _dataCenter.GetDefaultVer(), ("START_TIME", dts15), ("END_TIME", dte15)).ToList<TodayGreenRate>();
                    if (datatable15.Count > 0)
                    {
                        return;
                    }
                    DataTable datatable = _dataCenter.QueryDataTable("GetEqpRUNStateCount", _dataCenter.GetDefaultVer());
                    foreach (DataRow ec in datatable.Rows)
                    {
                        string a = Convert.ToString(ec["EQP_TYPE"]);
                        string b = Convert.ToString(ec["EQP_STATE"]);
                        DataTable datatable2 = _dataCenter.QueryDataTable("GetAllEqpStateCount", _dataCenter.GetDefaultVer());
                        foreach (DataRow ec2 in datatable2.Rows)
                        {
                            string c = Convert.ToString(ec2["EQP_TYPE"]);
                            string d = Convert.ToString(ec2["EQP_STATE"]);
                            if (a == c)
                            {
                                float e = (float.Parse(b) / float.Parse(d)) * 100;
                                float f = (float)(Math.Round(e)) / 1;
                                TntExtend.ExecuteInsert(_settings.ConnStr.DataBase.Key, "BOARD_GREEN_RATE", ("TIME_KEY", TimeUtil.GetNowDateTime_20()), ("EQP_TYPE", c), ("GREEN_COUNT", b), ("GREEN_RATE", f), ("EQP_COUNT", d), ("START_TIME", dts15), ("END_TIME", dte15), ("EVENT_TIME", dt), ("GUID", Guid.NewGuid().ToString()));
                            }
                        }
                    }
                }

                if (total - total17 <= 300 && total - total17 >= 0)
                {
                    var dts17 = dt2 + " 17:30:00";
                    var dte17 = dt2 + " 17:35:00";
                    List<TodayGreenRate> datatable17 = _dataCenter.QueryDataTable("GetBoardGreenRate", _dataCenter.GetDefaultVer(), ("START_TIME", dts17), ("END_TIME", dte17)).ToList<TodayGreenRate>();
                    if (datatable17.Count > 0)
                    {
                        return;
                    }
                    DataTable datatable = _dataCenter.QueryDataTable("GetEqpRUNStateCount", _dataCenter.GetDefaultVer());
                    foreach (DataRow ec in datatable.Rows)
                    {
                        string a = Convert.ToString(ec["EQP_TYPE"]);
                        string b = Convert.ToString(ec["EQP_STATE"]);
                        DataTable datatable2 = _dataCenter.QueryDataTable("GetAllEqpStateCount", _dataCenter.GetDefaultVer());
                        foreach (DataRow ec2 in datatable2.Rows)
                        {
                            string c = Convert.ToString(ec2["EQP_TYPE"]);
                            string d = Convert.ToString(ec2["EQP_STATE"]);
                            if (a == c)
                            {
                                float e = (float.Parse(b) / float.Parse(d)) * 100;
                                float f = (float)(Math.Round(e)) / 1;
                                TntExtend.ExecuteInsert(_settings.ConnStr.DataBase.Key, "BOARD_GREEN_RATE", ("TIME_KEY", TimeUtil.GetNowDateTime_20()), ("EQP_TYPE", c), ("GREEN_COUNT", b), ("GREEN_RATE", f), ("EQP_COUNT", d), ("START_TIME", dts17), ("END_TIME", dte17), ("EVENT_TIME", dt), ("GUID", Guid.NewGuid().ToString()));
                            }
                        }
                    }
                }
                if (total - total22 <= 300 && total - total22 >= 0)
                {
                    var dts22 = dt2 + " 22:00:00";
                    var dte22 = dt2 + " 22:05:00";
                    List<TodayGreenRate> datatable22 = _dataCenter.QueryDataTable("GetBoardGreenRate", _dataCenter.GetDefaultVer(), ("START_TIME", dts22), ("END_TIME", dte22)).ToList<TodayGreenRate>();
                    if (datatable22.Count > 0)
                    {
                        return;
                    }
                    DataTable datatable = _dataCenter.QueryDataTable("GetEqpRUNStateCount", _dataCenter.GetDefaultVer());
                    foreach (DataRow ec in datatable.Rows)
                    {
                        string a = Convert.ToString(ec["EQP_TYPE"]);
                        string b = Convert.ToString(ec["EQP_STATE"]);
                        DataTable datatable2 = _dataCenter.QueryDataTable("GetAllEqpStateCount", _dataCenter.GetDefaultVer());
                        foreach (DataRow ec2 in datatable2.Rows)
                        {
                            string c = Convert.ToString(ec2["EQP_TYPE"]);
                            string d = Convert.ToString(ec2["EQP_STATE"]);
                            if (a == c)
                            {
                                float e = (float.Parse(b) / float.Parse(d)) * 100;
                                float f = (float)(Math.Round(e)) / 1;
                                TntExtend.ExecuteInsert(_settings.ConnStr.DataBase.Key, "BOARD_GREEN_RATE", ("TIME_KEY", TimeUtil.GetNowDateTime_20()), ("EQP_TYPE", c), ("GREEN_COUNT", b), ("GREEN_RATE", f), ("EQP_COUNT", d), ("START_TIME", dts22), ("END_TIME", dte22), ("EVENT_TIME", dt), ("GUID", Guid.NewGuid().ToString()));
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.AddError("InsertGreenRateCount=>" + ex);
            }
        }



        #endregion

        #region 绿灯率统计分析(3dfmb)

        /// <summary>
        /// 
        /// </summary>
        public void InsertGreenRateCount_3dfmb()
        {
            try
            {
                DateTime dt = DateTime.Now;
                string dt2 = dt.ToString("yyyy-MM-dd");
                int h = dt.Hour;
                int m = dt.Minute;
                int s = dt.Second;
                int total = h * 3600 + m * 60 + s;
                //两点
                string dtA = dt2 + " 02:00:00";
                DateTime dt2dian = DateTime.Parse(dtA);
                int h2 = dt2dian.Hour;
                int m2 = dt2dian.Minute;
                int s2 = dt2dian.Second;
                int total2 = h2 * 3600 + m2 * 60 + s2;
                //四点半
                string dtB = dt2 + " 04:30:00";
                DateTime dt4dian = DateTime.Parse(dtB);
                int h4 = dt4dian.Hour;
                int m4 = dt4dian.Minute;
                int s4 = dt4dian.Second;
                int total4 = h4 * 3600 + m4 * 60 + s4;
                //七点
                string dtC = dt2 + " 07:00:00";
                DateTime dt7dian = DateTime.Parse(dtC);
                int h7 = dt7dian.Hour;
                int m7 = dt7dian.Minute;
                int s7 = dt7dian.Second;
                int total7 = h7 * 3600 + m7 * 60 + s7;
                //十点
                string dtD = dt2 + " 10:00:00";
                DateTime dt10dian = DateTime.Parse(dtD);
                int h10 = dt10dian.Hour;
                int m10 = dt10dian.Minute;
                int s10 = dt10dian.Second;
                int total10 = h10 * 3600 + m10 * 60 + s10;
                //十二点半
                string dtE = dt2 + " 12:30:00";
                DateTime dt12dian = DateTime.Parse(dtE);
                int h12 = dt12dian.Hour;
                int m12 = dt12dian.Minute;
                int s12 = dt12dian.Second;
                int total12 = h12 * 3600 + m12 * 60 + s12;
                //十五点
                string dtF = dt2 + " 15:00:00";
                DateTime dt15dian = DateTime.Parse(dtF);
                int h15 = dt15dian.Hour;
                int m15 = dt15dian.Minute;
                int s15 = dt15dian.Second;
                int total15 = h15 * 3600 + m15 * 60 + s15;
                //十七点半
                string dtG = dt2 + " 17:30:00";
                DateTime dt17dian = DateTime.Parse(dtG);
                int h17 = dt17dian.Hour;
                int m17 = dt17dian.Minute;
                int s17 = dt17dian.Second;
                int total17 = h17 * 3600 + m17 * 60 + s17;
                //二十二点
                string dtH = dt2 + " 22:00:00";
                DateTime dt22dian = DateTime.Parse(dtH);
                int h22 = dt22dian.Hour;
                int m22 = dt22dian.Minute;
                int s22 = dt22dian.Second;
                int total22 = h22 * 3600 + m22 * 60 + s22;
                if (total - total2 <= 300 && total - total2 >= 0)
                {
                    var dts2 = dt2 + " 02:00:00";
                    var dte2 = dt2 + " 02:05:00";
                    InsertRptGreenRate(dts2, dte2);
                }

                if (total - total4 <= 300 && total - total4 >= 0)
                {
                    var dts4 = dt2 + " 04:30:00";
                    var dte4 = dt2 + " 04:35:00";
                    InsertRptGreenRate(dts4, dte4);
                }

                if (total - total7 <= 300 && total - total7 >= 0)
                {
                    var dts7 = dt2 + " 07:00:00";
                    var dte7 = dt2 + " 07:05:00";
                    InsertRptGreenRate(dts7, dte7);
                }

                if (total - total10 <= 300 && total - total10 >= 0)
                {
                    var dts10 = dt2 + " 10:00:00";
                    var dte10 = dt2 + " 10:05:00";
                    InsertRptGreenRate(dts10, dte10);
                }

                if (total - total12 <= 300 && total - total12 >= 0)
                {
                    var dts12 = dt2 + " 12:30:00";
                    var dte12 = dt2 + " 12:35:00";
                    InsertRptGreenRate(dts12, dte12);
                }
                if (total - total15 <= 300 && total - total15 >= 0)
                {
                    var dts15 = dt2 + " 15:00:00";
                    var dte15 = dt2 + " 15:05:00";
                    InsertRptGreenRate(dts15, dte15);
                }

                if (total - total17 <= 300 && total - total17 >= 0)
                {
                    var dts17 = dt2 + " 17:30:00";
                    var dte17 = dt2 + " 17:35:00";
                    InsertRptGreenRate(dts17, dte17);
                }
                if (total - total22 <= 300 && total - total22 >= 0)
                {
                    var dts22 = dt2 + " 22:00:00";
                    var dte22 = dt2 + " 22:05:00";
                    InsertRptGreenRate(dts22, dte22);
                }
            }
            catch (Exception ex)
            {
                _logger.AddError("InsertGreenRateCount=>" + ex);
            }
        }

        /// <summary>
        /// 插入绿灯率数据
        /// </summary>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        private void InsertRptGreenRate(string startTime,string endTime)
        {
            //判断当前时间段数据是否已存在
            var currentDatas = _dataCenter.QueryDataTable("GetBoardGreenRate_3dfmb", _dataCenter.GetDefaultVer(), ("START_TIME", startTime), ("END_TIME", endTime),("FAC_ID",null),("EQP_TYPE",null)).ToList<TodayGreenRate>();
            if (currentDatas.Count > 0)
            {
                return;
            }
            //设备为运行状态的数据
            var runDatas = _dataCenter.QueryDataTable("GetEqpRUNStateCount_3dfmb", _dataCenter.GetDefaultVer());
            foreach (DataRow runData in runDatas.Rows)
            {
                var runEqpType = Convert.ToString(runData["EQP_TYPE"]);
                var runFacId= Convert.ToString(runData["FAC_ID"]);
                string runState = Convert.ToString(runData["EQP_STATE"]);
                //设备所有状态数据
                var allDatas = _dataCenter.QueryDataTable("GetAllEqpStateCount_3dfmb", _dataCenter.GetDefaultVer());
                foreach (DataRow allData in allDatas.Rows)
                {
                    string allEqpType = Convert.ToString(allData["EQP_TYPE"]);
                    var allFacId = Convert.ToString(allData["FAC_ID"]);
                    string allState = Convert.ToString(allData["EQP_STATE"]);
                    if (runEqpType == allEqpType&&runFacId==allFacId)
                    {
                        float e = (float.Parse(runState) / float.Parse(allState)) * 100;
                        float f = (float)(Math.Round(e)) / 1;
                        TntExtend.ExecuteInsert(_settings.ConnStr.DataBase.Key, "RPT_GREEN_RATE", ("TIME_KEY", TimeUtil.GetNowDateTime_20()), ("FAC_ID", allFacId), ("EQP_TYPE", allEqpType), ("GREEN_COUNT", runState), ("GREEN_RATE", f), ("EQP_COUNT", allState), ("START_TIME", startTime), ("END_TIME", endTime), ("EVENT_TIME", DateTime.Now), ("GUID", Guid.NewGuid().ToString()));
                    }
                }
            }
        }



        #endregion


        #region 定时获取Mes接口各工站产出
        /// <summary>
        /// 
        /// </summary>
        public void InsertOrUpdateOutPut()
        {
            var data = _mesSrv.GetOutPut();
            var query = data.Result;


            JObject obj = Newtonsoft.Json.Linq.JObject.Parse(query);

            string bb = obj["Data"].ToString();

            List<Data> cc = JsonConvert.DeserializeObject<List<Data>>(bb);

            foreach (Data output in cc)
            {
                List<Data> repeatOutPut = _dataCenter.QueryDataTable("GetRepeatOutPutData", _dataCenter.GetDefaultVer(), ("STEP", output.STEP), ("SHIFT", output.SHIFT), ("DATES", output.DATES)).ToList<Data>();
                if (repeatOutPut.Count == 0)
                {
                    var mes_step_link = _dataCenter.QueryDataTable("GetMesStepLink", _dataCenter.GetDefaultVer())?.AsEnumerable();
                    if (mes_step_link != null)
                    {
                        foreach (var x in mes_step_link)
                        {
                            if (output.STEP == x["STEP"].ToString())
                            {
                                output.EQP_TYPE = x["EQP_TYPE"].ToString();
                                output.EVENT_TIME = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                                output.QTY ??= "0";
                                var outputV = TntUtility.ModelToValueTuple(output, true);

                                TntExtend.ExecuteInsert(_settings.ConnStr.DataBase.Key, "CUST_OUTPUT", outputV);
                            }
                        }
                    }

                }
                else if (repeatOutPut.FirstOrDefault().QTY != output.QTY)
                {
                    Dictionary<string, object> dicWhere = new()
                    {
                        { "STEP", output.STEP },
                        { "SHIFT", output.SHIFT },
                        { "DATES", output.DATES }
                    };
                    var _arrWhere = TntUtility.DictionaryToValueTuple(dicWhere);

                    var mvoutput = TntUtility.ModelToValueTuple(output, true);
                    var _dicOutPut = TntUtility.ValueTupleToDictionary(mvoutput);
                    _dicOutPut.Remove("STEP");
                    _dicOutPut.Remove("SHIFT");
                    _dicOutPut.Remove("DATES");
                    _dicOutPut.Add("EVENT_TIME", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
                    TntExtend.ExecuteUpdate(_settings.ConnStr.DataBase.Key, "CUST_OUTPUT", _dicOutPut, _arrWhere);
                }
            }
        }

        /// <summary>
        /// 
        /// </summary>
        public void InsertOrUpdateOutSummary()
        {
            var data = _mesSrv.GetOutSummary();
            var query = data.Result;


            JObject obj = Newtonsoft.Json.Linq.JObject.Parse(query);

            string bb = obj["Data"].ToString();

            List<DataSummary> cc = JsonConvert.DeserializeObject<List<DataSummary>>(bb);

            foreach (DataSummary output in cc)
            {
                string fulldate = TimeUtil.DateToFull(output.DATES);
                List<DataSummary> repeatOutPut = _dataCenter.QueryDataTable("GetRepeatOutSummaryData", _dataCenter.GetDefaultVer(), ("DATES", fulldate)).ToList<DataSummary>();
                if (repeatOutPut.Count == 0)
                {
                    output.DATES = fulldate;
                    output.QTY ??= "0";
                    output.EVENT_TIME = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                    var outputV = TntUtility.ModelToValueTuple(output, true);
                    TntExtend.ExecuteInsert(_settings.ConnStr.DataBase.Key, "CUST_OUTSUMMARY", outputV);
                }
                else if (repeatOutPut.FirstOrDefault()?.QTY != output.QTY)
                {
                    Dictionary<string, object> dicWhere = new()
                    {
                        { "DATES", fulldate }
                    };
                    var _arrWhere = TntUtility.DictionaryToValueTuple(dicWhere);

                    var mvoutput = TntUtility.ModelToValueTuple(output, true);
                    var _dicOutPut = TntUtility.ValueTupleToDictionary(mvoutput);
                    _dicOutPut.Remove("DATES");
                    _dicOutPut.Add("EVENT_TIME", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
                    TntExtend.ExecuteUpdate(_settings.ConnStr.DataBase.Key, "CUST_OUTSUMMARY", _dicOutPut, _arrWhere);
                }
            }
        }

        #endregion

    }
}
