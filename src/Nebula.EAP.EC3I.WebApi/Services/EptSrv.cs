using FluentFTP.Helpers;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Nebula.EAP.Core.Common.Utilities;
using Nebula.EAP.EC3I.WebApi.Models;
using Nebula.EAP.EC3I.WebApi.Models._ViewEntities;
using Nebula.EAP.EC3I.WebApi.Models.Chart;
using Nebula.EAP.EC3I.WebApi.Utilities;
using Nebula.EAP.Models.EAP;
using Nebula.Next.Common.Model;
using Nebula.Next.Common.Utilities;
using Newtonsoft.Json.Linq;
using Org.BouncyCastle.Ocsp;
using System;
using System.CodeDom;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Net;
using TNT.Engine;
using TNT.Engine.Utilities;
using TNT.Engine.WebQuery;
using static Nebula.EAP.EC3I.WebApi.Models.CommonConst;

namespace Nebula.EAP.EC3I.WebApi.Services
{
    /// <summary>
    /// ept服务类
    /// </summary>
    public class EptSrv
    {
        readonly AppSettings _settings;
        readonly CommonService _commonService;
        readonly WebQueryCenter _dataCenter;

        /// <summary>
        /// 带参构造
        /// </summary>
        /// <param name="settings"></param>
        /// <param name="commonService"></param>
        /// <param name="dataCenter"></param>
        public EptSrv(IOptions<AppSettings> settings, [FromServices] CommonService commonService, [FromServices] WebQueryCenter dataCenter)
        {
            _dataCenter = dataCenter;
            _settings = settings.Value;
            _commonService = commonService;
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

        #region 重复报警锁机
        /// <summary>
        /// 
        /// </summary>
        /// <param name="modelId"></param>
        /// <param name="alarmId"></param>
        /// <param name="alarmText"></param>
        /// <param name="isSetAction"></param>
        /// <param name="alarmState"></param>
        /// <returns></returns>
        public List<AlarmLockConfig> GetAlarmSpec(string modelId, string alarmId, string alarmText, string isSetAction, string alarmState)
        {
            if (!string.IsNullOrEmpty(alarmState) && alarmState.Equals(CommonUtil.AlarmState.Y))
            {
                return _dataCenter.QueryDataTable("GetAlarmSpec", "V200_0002", ("ALARM_ID", alarmId),("ALARM_TEXT", alarmText),("REPEAT_ACTION", isSetAction)).ToList<AlarmLockConfig>();
            }
            else if (!string.IsNullOrEmpty(alarmState) && alarmState.Equals(CommonUtil.AlarmState.N))
            {
                return _dataCenter.QueryDataTable("GetAlarmSpec", "V200_0003", ("ALARM_ID", alarmId), ("ALARM_TEXT", alarmText),("REPEAT_ACTION", isSetAction)).ToList<AlarmLockConfig>();
            }
            else
            {
                return _dataCenter.QueryDataTable("GetAlarmSpec", "V200_0004", ("ALARM_ID", alarmId), ("ALARM_TEXT", alarmText), ("REPEAT_ACTION", isSetAction)).ToList<AlarmLockConfig>();
            }
        }
        
        /// <summary>
        /// 提出修改或者新增
        /// </summary>
        /// <param name="LIST"></param>
        public void InsertAlarmSpec(List<AlarmLockConfig> LIST)
        {
            //在前端并没有使用改方法 所以目前无法测试 方法已经被注释掉
            TransactionHelper transactionHelper = new TransactionHelper();
            for (int i = 0; i < LIST.Count; i++)
            {
                var alarmVer = GetAlarmVer(LIST[i].MODEL_ID, LIST[i].ALARM_ID).Rows[0]["ALARM_VER"].ToString().PadLeft(3, '0');
                if (LIST[i].REPEAT_UNIT == CommonUtil.RepeatUnit.Class)
                {
                    LIST[i].REPEAT_TIME = "1";
                }

                AlarmLockConfig draftEntity = new AlarmLockConfig()
                {
                    ALARM_ID = LIST[i].ALARM_ID,
                    MODEL_ID = LIST[i].MODEL_ID,
                    EQP_ID = LIST[i].EQP_ID,
                    EDIT_TIME = DateTime.Now,
                    EDIT_USER = LIST[i].EDIT_USER,
                    REPEAT_TIME = LIST[i].REPEAT_TIME,
                    REPEAT_COUNT = LIST[i].REPEAT_COUNT,
                    REPEAT_ACTION = LIST[i].REPEAT_ACTION,
                    REPEAT_UNIT = LIST[i].REPEAT_UNIT,
                    APPROVE_STATE = LIST[i].APPROVE_STATE,
                    ALARM_VER = alarmVer,
                    ALARM_TEXT = LIST[i].ALARM_TEXT
                };
                transactionHelper.AddInsertTrans<AlarmLockConfig>(draftEntity);

                if (LIST[i].APPROVE_STATE == CommonUtil.AlarmState.Y)
                {
                    Dictionary<string, object> updateParam = new Dictionary<string, object>();
                    updateParam.Add("REPEAT_TIME", LIST[i].REPEAT_TIME);
                    updateParam.Add("REPEAT_COUNT", LIST[i].REPEAT_COUNT);
                    updateParam.Add("REPEAT_ACTION", LIST[i].REPEAT_ACTION);
                    updateParam.Add("REPEAT_UNIT", LIST[i].REPEAT_UNIT);
                    updateParam.Add("EDIT_USER", LIST[i].EDIT_USER);
                    updateParam.Add("EDIT_TIME", DateTime.Now);
                    updateParam.Add("ALARM_ID", LIST[i].ALARM_ID);
                    updateParam.Add("MODEL_ID", LIST[i].MODEL_ID);

                    List<(string, object)> vWhere = new List<(string, object)>();
                    vWhere.Add(("ALARM_ID", LIST[i].ALARM_ID));
                    vWhere.Add(("MODEL_ID", LIST[i].MODEL_ID));

                    var sql = tnt.GetBean(_settings.ConnStr.DataBase.Key).GetSpliceUpdateSql("ALARM_SPEC", updateParam, TntUtility.getEqualPar(vWhere.ToArray()));
                    //拼接参数合并(按顺序拼接)
                    var parms = updateParam.Select(a => ValueTuple.Create(a.Key, a.Value)).Concat(vWhere.Select(b => ValueTuple.Create(b.Item1, b.Item2))).ToArray();
                    transactionHelper.AddSqlTrans(_settings.ConnStr.DataBase.Key, sql, parms);
                }
            }
            transactionHelper.RunTransaction();
        }

        /// <summary>
        /// 审核
        /// </summary>
        /// <param name="LIST"></param>
        public void UpdateAlarmSpec(List<AlarmLockConfig> LIST)
        {
            //前端调用的方法 被隐藏注释 未被使用 所以还未测试
            TransactionHelper transactionHelper = new TransactionHelper();
            for (int i = 0; i < LIST.Count; i++)
            {
                var alarmState = LIST[i].APPROVE_STATE == CommonUtil.AlarmState.A ? "O1" : "Y";

                //审核状态由O1变为Y之后，一同更新ALARM_SPEC
                if (LIST[i].APPROVE_STATE == CommonUtil.AlarmState.O1)
                {
                    Dictionary<string, object> updateParam = new Dictionary<string, object>();
                    updateParam.Add("APPROVE_STATE", alarmState);
                    updateParam.Add("SECOND_AUDIT_USER", LIST[i].EDIT_USER);
                    updateParam.Add("SECOND_AUDIT_TIME", DateTime.Now);

                    List<(string, object)> vWhere = new List<(string, object)>();
                    vWhere.Add(("ALARM_ID", LIST[i].ALARM_ID));
                    vWhere.Add(("MODEL_ID", LIST[i].MODEL_ID));

                    var sql = tnt.GetBean(_settings.ConnStr.DataBase.Key).GetSpliceUpdateSql("ALARM_LOCK_CONFIG", updateParam, TntUtility.getEqualPar(vWhere.ToArray()));
                    //拼接参数合并(按顺序拼接)
                    var parms = updateParam.Select(a => ValueTuple.Create(a.Key, a.Value)).Concat(vWhere.Select(b => ValueTuple.Create(b.Item1, b.Item2))).ToArray();
                    transactionHelper.AddSqlTrans(_settings.ConnStr.DataBase.Key, sql, parms);


                    Dictionary<string, object> updateParam_1 = new Dictionary<string, object>();
                    updateParam_1.Add("REPEAT_TIME", LIST[i].REPEAT_TIME);
                    updateParam_1.Add("REPEAT_COUNT", LIST[i].REPEAT_COUNT);
                    updateParam_1.Add("REPEAT_ACTION", LIST[i].REPEAT_ACTION);
                    updateParam_1.Add("REPEAT_UNIT", LIST[i].REPEAT_UNIT);
                    updateParam_1.Add("EDIT_USER", LIST[i].EDIT_USER);
                    updateParam_1.Add("EDIT_TIME", DateTime.Now);


                    List<(string, object)> vWhere1 = new List<(string, object)>();
                    vWhere1.Add(("ALARM_ID", LIST[i].ALARM_ID));
                    vWhere1.Add(("MODEL_ID", LIST[i].MODEL_ID));

                    var sql_1 = tnt.GetBean(_settings.ConnStr.DataBase.Key).GetSpliceUpdateSql("ALARM_SPEC", updateParam_1, TntUtility.getEqualPar(vWhere1.ToArray()));
                    //拼接参数合并(按顺序拼接)
                    var parms_1 = updateParam.Select(a => ValueTuple.Create(a.Key, a.Value)).Concat(vWhere.Select(b => ValueTuple.Create(b.Item1, b.Item2))).ToArray();
                    transactionHelper.AddSqlTrans(_settings.ConnStr.DataBase.Key, sql_1, parms_1);
                }
                else
                {
                    //一级审核 只需要更新一级审核人员与一级审核时间
                    Dictionary<string, object> updateParam = new Dictionary<string, object>();
                    updateParam.Add("ALARM_STATE", alarmState);
                    updateParam.Add("FIRST_AUDIT_USER", LIST[i].EDIT_USER);
                    updateParam.Add("FIRST_AUDIT_TIME", DateTime.Now);

                    List<(string, object)> vWhere = new List<(string, object)>();
                    vWhere.Add(("ALARM_ID", LIST[i].ALARM_ID));
                    vWhere.Add(("MODEL_ID", LIST[i].MODEL_ID));
                    vWhere.Add(("APPROVE_STATE", LIST[i].APPROVE_STATE));

                    var sql = tnt.GetBean(_settings.ConnStr.DataBase.Key).GetSpliceUpdateSql("ALARM_LOCK_CONFIG", updateParam, TntUtility.getEqualPar(vWhere.ToArray()));
                    //拼接参数合并(按顺序拼接)
                    var parms = updateParam.Select(a => ValueTuple.Create(a.Key, a.Value)).Concat(vWhere.Select(b => ValueTuple.Create(b.Item1, b.Item2))).ToArray();
                    transactionHelper.AddSqlTrans(_settings.ConnStr.DataBase.Key, sql, parms);
                }
            }
            transactionHelper.RunTransaction();

        }

        /// <summary>
        /// 驳回请求，删除审核数据
        /// </summary>
        /// <param name="LIST"></param>
        public void RejectAlarmSpec(List<AlarmLockConfig> LIST)
        {
            //前端调用的方法 被隐藏注释 未被使用 所以还未测试
            TransactionHelper transactionHelper = new TransactionHelper();
            for (int i = 0; i < LIST.Count; i++)
            {
                Dictionary<string, object> updateParam = new Dictionary<string, object>();
                //审核状态由O1变为N之后，不更新ALARM_SPEC
                if (LIST[i].APPROVE_STATE == CommonUtil.AlarmState.O1)
                {
                    updateParam.Add("APPROVE_STATE", CommonUtil.AlarmState.N);
                    updateParam.Add("SECOND_AUDIT_USER", LIST[i].EDIT_USER);
                    updateParam.Add("SECOND_AUDIT_TIME", DateTime.Now);
                }
                else
                {
                    //一级审核 只需要更新一级审核人员与一级审核时间

                    updateParam.Add("ALARM_STATE", CommonUtil.AlarmState.N);
                    updateParam.Add("FIRST_AUDIT_USER", LIST[i].EDIT_USER);
                    updateParam.Add("FIRST_AUDIT_TIME", DateTime.Now);
                }

                List<(string, object)> vWhere = new List<(string, object)>();
                vWhere.Add(("ALARM_ID", LIST[i].ALARM_ID));
                vWhere.Add(("MODEL_ID", LIST[i].MODEL_ID));
                vWhere.Add(("APPROVE_STATE", LIST[i].APPROVE_STATE));


                var sql = tnt.GetBean(_settings.ConnStr.DataBase.Key).GetSpliceUpdateSql("ALARM_LOCK_CONFIG", updateParam, TntUtility.getEqualPar(vWhere.ToArray()));
                var parms = updateParam.Select(a => ValueTuple.Create(a.Key, a.Value)).Concat(vWhere.Select(b => ValueTuple.Create(b.Item1, b.Item2))).ToArray();
                transactionHelper.AddSqlTrans(_settings.ConnStr.DataBase.Key, sql, parms);
            }
            transactionHelper.RunTransaction();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="modelId"></param>
        /// <param name="alarmId"></param>
        /// <returns></returns>
        public DataTable GetAuditState(string modelId, string alarmId)
        {
            var result = _dataCenter.QueryDataTable("GetAuditState", _dataCenter.GetDefaultVer(), ("MODEL_ID", modelId), ("ALARM_ID", alarmId));
            return result;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="eqpType"></param>
        /// <param name="modelId"></param>
        /// <param name="userId"></param>
        /// <returns></returns>
        public DataTable AgreeEventPower(string eqpType, string modelId, string userId)
        {
            var result = _dataCenter.QueryDataTable("AgreeEventPower", _dataCenter.GetDefaultVer(),("MODEL_ID", modelId),("EQP_TYPE", eqpType),("USER_ID", userId));
            return result;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="eqpType"></param>
        /// <param name="modelId"></param>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <param name="facId"></param>
        /// <returns></returns>
        public (EqpDataV, bool) GetEqpOeeChartInfo(string eqpType, string modelId, string startTime, string endTime, string facId)
        {
            #region 计算时间范围
            startTime = SetSearchTime(startTime);
            endTime = Convert.ToDateTime(endTime).AddDays(1).ToString("yyyy-MM-dd");
            #endregion

            #region 初始化数据
            List<Eqp> modelIdList = _commonService.GetEqpModelByType(eqpType, modelId, null, null).ToList<Eqp>();
            if (modelIdList == null || modelIdList.Count == 0)
            {
                return (null, false);
            }
            List<Eqp> eqpList = _commonService.GetEqpListByType(eqpType, modelId, facId).ToList<Eqp>();
            List<OeeDataTypeV> dateTypeList = new List<OeeDataTypeV>();
            Dictionary<string, Int64> totalTime = new Dictionary<string, Int64>();
            for (int i = -1; i < modelIdList.Count; i++)
            {
                string model_id;
                List<OeeDataInfoV> info = new List<OeeDataInfoV>();
                if (i == -1)
                {
                    model_id = "RATIO";
                    info.Add(new OeeDataInfoV() { DATA_TYPE = "EQP_QTY", BASE_DATA = eqpList.Count.ToString() });
                }
                else
                {
                    model_id = modelIdList[i].MODEL_ID.ToString();
                    info.Add(new OeeDataInfoV() { DATA_TYPE = "EQP_QTY", BASE_DATA = eqpList.Where(p => p.MODEL_ID == model_id).ToList().Count.ToString() });
                }
                info.Add(new OeeDataInfoV() { DATA_TYPE = "PROD", BASE_DATA = "0" });
                info.Add(new OeeDataInfoV() { DATA_TYPE = "IDLE", BASE_DATA = "0" });
                info.Add(new OeeDataInfoV() { DATA_TYPE = "SETUP", BASE_DATA = "0" });
                info.Add(new OeeDataInfoV() { DATA_TYPE = "DOWNSETUP", BASE_DATA = "0" });
                info.Add(new OeeDataInfoV() { DATA_TYPE = "DOWNALARM", BASE_DATA = "0" });

                dateTypeList.Add(new OeeDataTypeV { DATE_TYPE = model_id, INFO = info });
                totalTime.Add(model_id, 0);
            }
            #endregion

            #region 整理数据时间
            //获取数据
            Dictionary<string, List<BoardBaseData>> allBaseData = new Dictionary<string, List<BoardBaseData>>();
            if (modelId == null)
            {
                foreach (var eqp in modelIdList)
                {
                    Dictionary<string, List<BoardBaseData>> modelIdBaseData = GetBoardBaseDataByTimeDistance(CommonUtil.TimeStandard.DAY, startTime + " 08:00:00.000", endTime + " 08:00:00.000", facId, eqpType, eqp.MODEL_ID, null, null);
                    if (modelIdBaseData.Count == 0)
                    {
                        continue;
                    }
                    allBaseData.Add(eqp.MODEL_ID, modelIdBaseData[eqp.MODEL_ID]);
                }
            }
            else
            {
                allBaseData = GetBoardBaseDataByTimeDistance(CommonUtil.TimeStandard.DAY, startTime + " 08:00:00.000", endTime + " 08:00:00.000", facId, eqpType, modelId, null, null);
            }

            if (allBaseData.Count ==0)
            {
                return (null, false);
            }

            //填充发给前端的数据计算数据
            //计算所有OEE，遍历所有机型数据并计算
            decimal allModelTypeTotalTime = 0;
            decimal allModelTypeIdelTime = 0;
            decimal allModelTypeSetupTime = 0;
            decimal allModelTypeDownAlarmTime = 0;
            decimal allModelTypeDownSetupTime = 0;
            decimal allModelTypeProdTime = 0;
            foreach (var item in allBaseData)
            {
                OeeDataTypeV tempDataType = dateTypeList.FirstOrDefault(dayDate => dayDate.DATE_TYPE == item.Key);
                if (tempDataType != null)
                {
                    //计算所有OEE，遍历所有机型数据并计算
                    decimal allTotalTime = 0;
                    decimal allIdelTime = 0;
                    decimal allSetupTime = 0;
                    decimal allDownAlarmTime = 0;
                    decimal allDownSetupTime = 0;
                    decimal allProdTime = 0;
                    foreach (var baseData in item.Value)
                    {
                        switch (baseData.DATA_TYPE)
                        {
                            case "IDLE":
                                allIdelTime += baseData.TOTAL_TIME;
                                break;
                            case "SETUP":
                                allSetupTime += baseData.TOTAL_TIME;
                                break;
                            case "DOWNALARM":
                                allDownAlarmTime += baseData.TOTAL_TIME;
                                break;
                            case "DOWNSETUP":
                                allDownSetupTime += baseData.TOTAL_TIME;
                                break;
                            case "PROD":
                                allProdTime += baseData.TOTAL_TIME;
                                break;
                            default:
                                break;
                        }
                    }
                    allTotalTime = allIdelTime + allDownAlarmTime + allSetupTime + allDownSetupTime + allProdTime;
                    allModelTypeTotalTime += allTotalTime;
                    allModelTypeIdelTime += allIdelTime;
                    allModelTypeSetupTime += allSetupTime;
                    allModelTypeDownAlarmTime += allDownAlarmTime;
                    allModelTypeDownSetupTime += allDownSetupTime;
                    allModelTypeProdTime += allProdTime;
                    foreach (var dataInfo in tempDataType.INFO)
                    {
                        if ("EQP_QTY".Equals(dataInfo.DATA_TYPE))
                        {
                            continue;
                        }
                        decimal allTempTime = 0;
                        switch (dataInfo.DATA_TYPE)
                        {
                            case "IDLE":
                                allTempTime = allIdelTime;
                                break;
                            case "SETUP":
                                allTempTime = allSetupTime;
                                break;
                            case "DOWNALARM":
                                allTempTime = allDownAlarmTime;
                                break;
                            case "DOWNSETUP":
                                allTempTime = allDownSetupTime;
                                break;
                            case "PROD":
                                allTempTime = allProdTime;
                                break;
                            default:
                                break;
                        }
                        decimal percent = allTotalTime == 0 ? 0 : allTempTime / allTotalTime;
                        dataInfo.BASE_DATA = Math.Round(percent * 100, 2).ToString();
                    }
                }
            }
            //计算RATIO
            OeeDataTypeV ratioData = dateTypeList.FirstOrDefault(item => item.DATE_TYPE == "RATIO");
            if (ratioData != null)
            {
                foreach (var dataInfo in ratioData.INFO)
                {
                    if ("EQP_QTY".Equals(dataInfo.DATA_TYPE))
                    {
                        continue;
                    }
                    decimal allTempTime = 0;
                    switch (dataInfo.DATA_TYPE)
                    {
                        case "IDLE":
                            allTempTime = allModelTypeIdelTime;
                            break;
                        case "SETUP":
                            allTempTime = allModelTypeSetupTime;
                            break;
                        case "DOWNALARM":
                            allTempTime = allModelTypeDownAlarmTime;
                            break;
                        case "DOWNSETUP":
                            allTempTime = allModelTypeDownSetupTime;
                            break;
                        case "PROD":
                            allTempTime = allModelTypeProdTime;
                            break;
                        default:
                            break;
                    }
                    decimal percent = allModelTypeTotalTime == 0 ? 0 : allTempTime / allModelTypeTotalTime;
                    dataInfo.BASE_DATA = Math.Round(percent * 100, 2).ToString();
                }
            }

            #endregion
            #region 时间换算至百分比
            #endregion
            Dictionary<string, object> list = new Dictionary<string, object>();
            list.Add("day", dateTypeList);
            DataTable tblDatas = new DataTable();
            List<string> header = new List<string>();
            tblDatas.Columns.Add("STATE", Type.GetType("System.String"));
            header.Add("STATE");
            for (int i = 0; i < dateTypeList.Count; i++)
            {
                tblDatas.Columns.Add(dateTypeList[i].DATE_TYPE, Type.GetType("System.String"));
                header.Add(dateTypeList[i].DATE_TYPE);
            }
            for (int i = 0; i < dateTypeList[0].INFO.Count; i++)
            {
                DataRow newRow;
                newRow = tblDatas.NewRow();
                string mesState = dateTypeList[0].INFO[i].DATA_TYPE;

                if (mesState == "PROD")
                {
                    mesState = "OEE";
                }

                newRow["STATE"] = mesState;
                for (int j = 0; j < dateTypeList.Count; j++)
                {
                    string typeTotalTime = dateTypeList[j].INFO[i].BASE_DATA;
                    newRow[dateTypeList[j].DATE_TYPE] = typeTotalTime + (mesState != "EQP_QTY" ? "%" : "");//其他列
                }
                tblDatas.Rows.Add(newRow);
            }
            JArray table = JsonUtil.getJson(tblDatas);

            EqpDataV result = new EqpDataV()
            {
                DAY = dateTypeList,
                TABLE = table,
                HEADER = header,
            };
            return (result, true);
        }

        private static string SetSearchTime(string searchTime)
        {
            DateTimeFormatInfo dtFormat = new DateTimeFormatInfo();

            dtFormat.ShortDatePattern = "yyyy-MM-dd";
            string todayTime = DateTime.Now.ToString("yyyy-MM-dd");
            double todayHour = DateTime.Now.Hour;
            double todayMinute = DateTime.Now.Minute;
            if (todayTime == searchTime&&(todayHour == 9 || (todayHour == 8 && todayMinute >= 30)))
            {
                return DateTime.Now.AddDays(-1).ToString("yyyy-MM-dd");
            }
            return searchTime;
        }


        /// <summary>
        /// 
        /// </summary>
        /// <param name="eqpType"></param>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <param name="facId"></param>
        /// <param name="modelId"></param>
        /// <returns></returns>
        public (DataTable, bool) GetOeeEqpStateHist(string eqpType, string startTime, string endTime, string facId, string modelId)
        {
            #region 计算时间范围
            DateTimeFormatInfo dtFormat = new DateTimeFormatInfo();
            dtFormat.ShortDatePattern = "yyyy-MM-dd hh:mm:ss";
            DateTime start_time = Convert.ToDateTime(startTime + " 08:00:00", dtFormat);
            DateTime end_time = Convert.ToDateTime(endTime + " 08:00:00", dtFormat).AddDays(1);
            #endregion

            #region 初始化数据
            List<Eqp> eqpList = _commonService.GetEqpListByType(eqpType, modelId, facId).ToList<Eqp>();
            if (eqpList == null || eqpList.Count == 0)
            {
                return (null, false);
            }
            List<OeeDataTypeV> dateTypeList = new List<OeeDataTypeV>();
            Dictionary<string, Int64> totalTime = new Dictionary<string, Int64>();
            for (int i = 0; i < eqpList.Count; i++)
            {
                List<OeeDataInfoV> info = new List<OeeDataInfoV>();
                info.Add(new OeeDataInfoV() { DATA_TYPE = "PROD", TOTAL_TIME = "0" });
                info.Add(new OeeDataInfoV() { DATA_TYPE = "IDLE", TOTAL_TIME = "0" });
                info.Add(new OeeDataInfoV() { DATA_TYPE = "SETUP", TOTAL_TIME = "0" });
                info.Add(new OeeDataInfoV() { DATA_TYPE = "DOWNSETUP", TOTAL_TIME = "0" });
                info.Add(new OeeDataInfoV() { DATA_TYPE = "DOWNALARM", TOTAL_TIME = "0" });
                dateTypeList.Add(new OeeDataTypeV { DATE_TYPE = eqpList[i].EQP_ID, EQP_ID = eqpList[i].EQP_ID, MODEL_ID = eqpList[i].MODEL_ID, AREA_ID = eqpList[i].AREA_ID, INFO = info });
                totalTime.Add(eqpList[i].EQP_ID, 0);
            }

            #endregion
            #region 整理数据时间
            Dictionary<string, List<BoardBaseData>> modelIdBaseData = GetBoardBaseDataByDataType(CommonUtil.TimeStandard.DAY, CommonUtil.DataTypeStandard.EQP_ID, start_time.ToString("yyyy-MM-dd hh:mm:ss"), end_time.ToString("yyyy-MM-dd hh:mm:ss"), facId, eqpType, null, null, null);

            #endregion
            #region 时间换算至百分比,COEE计算

            foreach (var item in dateTypeList)
            {
                if (modelIdBaseData.TryGetValue(item.DATE_TYPE, out List<BoardBaseData> value))
                {
                    foreach (var dataInfo in item.INFO)
                    {
                        BoardBaseData temp = value.FirstOrDefault(b => b.DATA_TYPE == dataInfo.DATA_TYPE);
                        if (temp != null)
                        {
                            dataInfo.BASE_DATA = temp.BASE_DATA;
                        }
                    }
                }

            }


            #endregion

            #region 数据转换存储方式，方便前台使用

            Dictionary<string, object> list = new Dictionary<string, object>();
            list.Add("day", dateTypeList);
            DataTable tblDatas = new DataTable();
            tblDatas.Columns.Add("POSITION", Type.GetType("System.String"));
            tblDatas.Columns.Add("MODEL_ID", Type.GetType("System.String"));
            tblDatas.Columns.Add("EQP_ID", Type.GetType("System.String"));
            tblDatas.Columns.Add("AREA_ID", Type.GetType("System.String"));
            tblDatas.Columns.Add("START_TIME", Type.GetType("System.String"));
            tblDatas.Columns.Add("END_TIME", Type.GetType("System.String"));
            for (int i = 0; i < dateTypeList[0].INFO.Count; i++)
            {
                string mesState = dateTypeList[0].INFO[i].DATA_TYPE;
                /***
                //if (mesState == "DOWNSETUP")
                //{
                //    mesState = "DT";
                //}
                //else if (mesState == "DOWNALARM")
                //{
                //    mesState = "ALARM";
                //}
                //else
                //if (mesState == "SETUP")
                //{
                //    mesState = "ST";
                //}
                //else
                */
                if (mesState == "PROD")
                {
                    mesState = "OEE";
                }
                /***
                //else
                //if (mesState == "ENG")
                //{
                //    mesState = "EB";
                //}
                //else
                //if (mesState == "DOWN")
                //{
                //    mesState = "WP";
                //}
                */
                tblDatas.Columns.Add(mesState, Type.GetType("System.String"));
            }

            for (int i = 0; i < dateTypeList.Count; i++)
            {
                DataRow newRow;
                newRow = tblDatas.NewRow();
                string modelId1 = dateTypeList[i].MODEL_ID;
                string eqpId = dateTypeList[i].EQP_ID;
                string areaId = dateTypeList[i].AREA_ID;

                newRow["POSITION"] = i + 1 + "";//第1列
                newRow["MODEL_ID"] = modelId1;//第1列
                newRow["EQP_ID"] = eqpId;//第2列
                newRow["AREA_ID"] = areaId;//第3列
                newRow["START_TIME"] = startTime;//第4列
                newRow["END_TIME"] = endTime;//第5列
                for (int j = 0; j < dateTypeList[i].INFO.Count; j++)
                {
                    string mesState = dateTypeList[i].INFO[j].DATA_TYPE;
                    /***
                    //if (mesState == "DOWNSETUP")
                    //{
                    //    mesState = "DT";
                    //}
                    //else if (mesState == "DOWNALARM")
                    //{
                    //    mesState = "ALARM";
                    //}
                    //else
                    //if (mesState == "SETUP")
                    //{
                    //    mesState = "ST";
                    //}
                    //else
                    */
                    if (mesState == "PROD")
                    {
                        mesState = "OEE";
                    }
                    /***
                    //else
                    //if (mesState == "ENG")
                    //{
                    //    mesState = "EB";
                    //}
                    //else
                    //if (mesState == "DOWN")
                    //{
                    //    mesState = "WP";
                    //}
                    */
                    double typeTotalTime = Convert.ToDouble(dateTypeList[i].INFO[j].BASE_DATA);
                    newRow[mesState] = typeTotalTime + "%";//其他列
                }
                tblDatas.Rows.Add(newRow);
            }
            #endregion
            /***
            //EQP_DATA result = new EQP_DATA()
            //{
            //    DAY = dateTypeList,
            //    TABLE = table,
            //};
            */
            return (tblDatas, true);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="facId"></param>
        /// <param name="eqpType"></param>
        /// <param name="modelId"></param>
        /// <param name="dataType"></param>
        /// <param name="endTime"></param>
        /// <param name="eqpId"></param>
        /// <returns></returns>
        public (EqpDataV, string) GetEqpOeeInfo(string facId, string eqpType, string modelId, ReportTimeRange dataType, string endTime,string eqpId=null)
        {
            #region 计算时间范围
            var dayFormatStr = "yyyy-MM-dd";
            DateTimeFormatInfo dayFormat = new DateTimeFormatInfo();
            dayFormat.ShortDatePattern = dayFormatStr;

            var end_time = Convert.ToDateTime(endTime, dayFormat);
            var endYear = end_time.Year;
            var endMonth = end_time.Month;
            string startTime = "";
            if (dataType == ReportTimeRange.Month)//月
            {
                //结束时间等于下个月1号
                endTime = new DateTime(endYear, endMonth + 1, 1).ToString(dayFormatStr);
                //开始时间等于前五个月的1号
                startTime = new DateTime(endYear, endMonth - 5, 1).ToString(dayFormatStr);
            }
            else if (dataType == ReportTimeRange.Week)//周
            {
                //结束时间等于下个月1号
                endTime = new DateTime(endYear, endMonth + 1, 1).ToString(dayFormatStr);
                //开始时间等于前一个月的20号
                startTime = new DateTime(endYear, endMonth - 1, 20).ToString(dayFormatStr);
            }
            else if (dataType == ReportTimeRange.Day)//日
            {
                startTime = end_time.AddDays(-7).ToString("yyyy-MM-dd");
                endTime = end_time.AddDays(1).ToString("yyyy-MM-dd");
            }

            var week_end_time = DateTime.Now;
            if (dataType == ReportTimeRange.Month || dataType ==ReportTimeRange.Week)//月周,切當前時間＞查詢時間end_time < week_end_time && 
            {
                if (end_time < week_end_time)
                {
                    week_end_time = end_time.AddDays(1 - end_time.Day).Date.AddMonths(1).AddSeconds(-1);
                }
                int endWeek = CommUtilities.GetCNWeek(week_end_time);
                week_end_time = week_end_time.AddDays(-endWeek);
            }
            #endregion
            #region 初始化数据
            var valueMonth = new List<OeeDataTypeV>();
            var valueWeek = new List<OeeDataTypeV>();
            var valueDay = new List<OeeDataTypeV>();
            var valueHour = new List<OeeDataTypeV>();

            valueMonth.Add(new OeeDataTypeV() { DATE_TYPE = "IDLE", INFO = new List<OeeDataInfoV>() });
            valueMonth.Add(new OeeDataTypeV() { DATE_TYPE = "SETUP", INFO = new List<OeeDataInfoV>() });
            valueMonth.Add(new OeeDataTypeV() { DATE_TYPE = "DOWNSETUP", INFO = new List<OeeDataInfoV>() });
            valueMonth.Add(new OeeDataTypeV() { DATE_TYPE = "DOWNALARM", INFO = new List<OeeDataInfoV>() });
            valueMonth.Add(new OeeDataTypeV() { DATE_TYPE = "PROD", INFO = new List<OeeDataInfoV>() });
            valueMonth.Add(new OeeDataTypeV() { DATE_TYPE = "MTBA", INFO = new List<OeeDataInfoV>() });
            valueMonth.Add(new OeeDataTypeV() { DATE_TYPE = "GOAL", INFO = new List<OeeDataInfoV>() });


            valueDay.Add(new OeeDataTypeV() { DATE_TYPE = "IDLE", INFO = new List<OeeDataInfoV>() });
            valueDay.Add(new OeeDataTypeV() { DATE_TYPE = "SETUP", INFO = new List<OeeDataInfoV>() });
            valueDay.Add(new OeeDataTypeV() { DATE_TYPE = "DOWNSETUP", INFO = new List<OeeDataInfoV>() });
            valueDay.Add(new OeeDataTypeV() { DATE_TYPE = "DOWNALARM", INFO = new List<OeeDataInfoV>() });
            valueDay.Add(new OeeDataTypeV() { DATE_TYPE = "PROD", INFO = new List<OeeDataInfoV>() });
            valueDay.Add(new OeeDataTypeV() { DATE_TYPE = "MTBA", INFO = new List<OeeDataInfoV>() });
            valueDay.Add(new OeeDataTypeV() { DATE_TYPE = "GOAL", INFO = new List<OeeDataInfoV>() });


            valueWeek.Add(new OeeDataTypeV() { DATE_TYPE = "IDLE", INFO = new List<OeeDataInfoV>() });
            valueWeek.Add(new OeeDataTypeV() { DATE_TYPE = "SETUP", INFO = new List<OeeDataInfoV>() });
            valueWeek.Add(new OeeDataTypeV() { DATE_TYPE = "DOWNSETUP", INFO = new List<OeeDataInfoV>() });
            valueWeek.Add(new OeeDataTypeV() { DATE_TYPE = "DOWNALARM", INFO = new List<OeeDataInfoV>() });
            valueWeek.Add(new OeeDataTypeV() { DATE_TYPE = "PROD", INFO = new List<OeeDataInfoV>() });
            valueWeek.Add(new OeeDataTypeV() { DATE_TYPE = "MTBA", INFO = new List<OeeDataInfoV>() });
            valueWeek.Add(new OeeDataTypeV() { DATE_TYPE = "GOAL", INFO = new List<OeeDataInfoV>() });

            valueHour.Add(new OeeDataTypeV() { DATE_TYPE = "IDLE", INFO = new List<OeeDataInfoV>() });
            valueHour.Add(new OeeDataTypeV() { DATE_TYPE = "SETUP", INFO = new List<OeeDataInfoV>() });
            valueHour.Add(new OeeDataTypeV() { DATE_TYPE = "DOWNSETUP", INFO = new List<OeeDataInfoV>() });
            valueHour.Add(new OeeDataTypeV() { DATE_TYPE = "DOWNALARM", INFO = new List<OeeDataInfoV>() });
            valueHour.Add(new OeeDataTypeV() { DATE_TYPE = "PROD", INFO = new List<OeeDataInfoV>() });
            valueHour.Add(new OeeDataTypeV() { DATE_TYPE = "MTBA", INFO = new List<OeeDataInfoV>() });
            valueHour.Add(new OeeDataTypeV() { DATE_TYPE = "GOAL", INFO = new List<OeeDataInfoV>() });



            double goal = 0; int goalCount = 0;
            for (int i = 0; i < valueMonth.Count; i++)
            {
                int count = 0;
                if (i == valueMonth.Count - 1)
                {
                    count = (int)(goalCount == 0 ? 60 : goal / goalCount);
                }
                valueMonth[i].INFO.Add(new OeeDataInfoV { DATE_TIME = end_time.AddMonths(-5).ToString("yyyy-MM"), BASE_DATA = count.ToString() });
                valueMonth[i].INFO.Add(new OeeDataInfoV { DATE_TIME = end_time.AddMonths(-4).ToString("yyyy-MM"), BASE_DATA = count.ToString() });
                valueMonth[i].INFO.Add(new OeeDataInfoV { DATE_TIME = end_time.AddMonths(-3).ToString("yyyy-MM"), BASE_DATA = count.ToString() });
                valueMonth[i].INFO.Add(new OeeDataInfoV { DATE_TIME = end_time.AddMonths(-2).ToString("yyyy-MM"), BASE_DATA = count.ToString() });
                valueMonth[i].INFO.Add(new OeeDataInfoV { DATE_TIME = end_time.AddMonths(-1).ToString("yyyy-MM"), BASE_DATA = count.ToString() });
                valueMonth[i].INFO.Add(new OeeDataInfoV { DATE_TIME = end_time.AddMonths(0).ToString("yyyy-MM"), BASE_DATA = count.ToString() });
            }


            var dayEndTime = end_time;
            if (DateTime.Now.Subtract(end_time).TotalMinutes < 0)
            {
                dayEndTime = DateTime.Now;
            }
            for (int i = 0; i < valueDay.Count; i++)
            {
                int count = 0;
                if (i == valueDay.Count - 1)
                {
                    count = (int)(goalCount == 0 ? 60 : goal / goalCount);
                }
                valueDay[i].INFO.Add(new OeeDataInfoV { DATE_TIME = dayEndTime.AddDays(-6).ToString("MM-dd"), BASE_DATA = count.ToString() });
                valueDay[i].INFO.Add(new OeeDataInfoV { DATE_TIME = dayEndTime.AddDays(-5).ToString("MM-dd"), BASE_DATA = count.ToString() });
                valueDay[i].INFO.Add(new OeeDataInfoV { DATE_TIME = dayEndTime.AddDays(-4).ToString("MM-dd"), BASE_DATA = count.ToString() });
                valueDay[i].INFO.Add(new OeeDataInfoV { DATE_TIME = dayEndTime.AddDays(-3).ToString("MM-dd"), BASE_DATA = count.ToString() });
                valueDay[i].INFO.Add(new OeeDataInfoV { DATE_TIME = dayEndTime.AddDays(-2).ToString("MM-dd"), BASE_DATA = count.ToString() });
                valueDay[i].INFO.Add(new OeeDataInfoV { DATE_TIME = dayEndTime.AddDays(-1).ToString("MM-dd"), BASE_DATA = count.ToString() });
                valueDay[i].INFO.Add(new OeeDataInfoV { DATE_TIME = dayEndTime.AddDays(0).ToString("MM-dd"), BASE_DATA = count.ToString() });
            }
            for (int i = 0; i < valueWeek.Count; i++)
            {
                int count = 0;
                if (i == valueMonth.Count - 1)
                {
                    count = (int)(goalCount == 0 ? 60 : goal / goalCount);
                }
                int year;
                int week = CommUtilities.GetWeekIndexByYear(week_end_time, out year);
                for (int j = 0; j < 5; j++)
                {
                    valueWeek[i].INFO.Add(new OeeDataInfoV { DATA_TYPE = valueWeek[i].DATE_TYPE, DATE_TIME = year + "-" + week + "周", BASE_DATA = count.ToString() }); 
                    week--;
                    if (week == 0)
                    {
                        week = CommUtilities.GetWeekIndexByYear(Convert.ToDateTime(year + "-01-01").AddDays(-1), out year);
                    }
                }
                valueWeek[i].INFO.Reverse();
            }
            #endregion

            #region 整理数据时间
            //按设备型号和时间排序的数据
            var timeStandard = CommonUtil.TimeStandard.DAY;
            List<OeeDataTypeV> valueTemp = valueDay;
            if (dataType == ReportTimeRange.Week)
            {
                timeStandard= CommonUtil.TimeStandard.WEEK;
                valueTemp = valueWeek;
            }
            else if (dataType == ReportTimeRange.Month)
            {
                timeStandard = CommonUtil.TimeStandard.MONTH;
                valueTemp = valueMonth;
            }
            //获取到的数据已站别分开
            var allBaseData = GetBoardBaseDataByTimeDistance(timeStandard, startTime + " 08:00:00.000", endTime + " 08:00:00.000", facId, eqpType, modelId, eqpId, null);
            if (allBaseData.Count == 0)
            {
                return (new EqpDataV(), "该时间段无数据！");
            }
            List<BoardBaseData> baseDataList = null;
            var key = GetKeyTypeForReport(eqpType, modelId, eqpId);
            baseDataList = allBaseData[key];
            foreach (var item in baseDataList)
            {
                var tempDataType = valueTemp.FirstOrDefault(dayDate => dayDate.DATE_TYPE == item.DATA_TYPE);
                if (tempDataType != null)
                {
                    var tempInfo = tempDataType.INFO.FirstOrDefault(info => info.DATE_TIME.EndsWith(item.DATA_TIME));
                    if (tempInfo != null)
                    {
                        tempInfo.DATA_TYPE = item.DATA_TYPE;
                        tempInfo.BASE_DATA = item.BASE_DATA;
                        tempInfo.TOTAL_EQP_COUNT = item.EQP_COUNT;
                    }
                }
            }
            #endregion
            var tblDatas = new DataTable();
            tblDatas.Columns.Add("STATE", Type.GetType("System.String"));
            for (int i = 0; i < valueMonth[0].INFO.Count; i++)
            {
                tblDatas.Columns.Add(valueMonth[0].INFO[i].DATE_TIME, Type.GetType("System.String"));
            }
            for (int i = 0; i < valueWeek[0].INFO.Count; i++)
            {
                tblDatas.Columns.Add(valueWeek[0].INFO[i].DATE_TIME, Type.GetType("System.String"));
            }
            for (int i = 0; i < valueDay[0].INFO.Count; i++)
            {
                tblDatas.Columns.Add(valueDay[0].INFO[i].DATE_TIME, Type.GetType("System.String"));
            }
            for (int i = 0; i < valueDay.Count; i++)
            {
                DataRow newRow;
                newRow = tblDatas.NewRow();
                string dateType = valueDay[i].DATE_TYPE;
                newRow["STATE"] = dateType;
                string unit = dateType.Equals("MTBA") ? "" : "%";
                for (int j = 0; j < valueMonth[i].INFO.Count; j++)
                {
                    string dateTime = valueMonth[i].INFO[j].DATE_TIME;
                    string totalTime = valueMonth[i].INFO[j].BASE_DATA;
                    newRow[dateTime] = totalTime + unit;
                }
                for (int j = 0; j < valueWeek[i].INFO.Count; j++)
                {
                    string dateTime = valueWeek[i].INFO[j].DATE_TIME;
                    string totalTime = valueWeek[i].INFO[j].BASE_DATA;
                    newRow[dateTime] = totalTime + unit;
                }
                for (int j = 0; j < valueDay[i].INFO.Count; j++)
                {
                    string dateTime = valueDay[i].INFO[j].DATE_TIME;
                    string totalTime = valueDay[i].INFO[j].BASE_DATA;
                    newRow[dateTime] = totalTime + unit;
                }
                tblDatas.Rows.Add(newRow);
            }
            var table = JsonUtil.getJson(tblDatas);
            if (dataType == ReportTimeRange.Day)
            {
                valueWeek = new List<OeeDataTypeV>();
                valueMonth = new List<OeeDataTypeV>();
            }
            else if (dataType == ReportTimeRange.Week)
            {
                valueDay = new List<OeeDataTypeV>();
                valueMonth = new List<OeeDataTypeV>();
            }
            else if (dataType == ReportTimeRange.Month)
            {
                valueWeek = new List<OeeDataTypeV>();
                valueDay = new List<OeeDataTypeV>();
            }
            return (new EqpDataV()
            {
                WEEK = valueWeek,
                DAY = valueDay,
                MONTH = valueMonth,
                TABLE = table,
            }, "");
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="facId"></param>
        /// <param name="eqpType"></param>
        /// <param name="modelId"></param>
        /// <param name="eqpId"></param>
        /// <param name="dateTime"></param>
        /// <param name="dateType"></param>
        /// <returns></returns>
        public (EqpDataV, string) GetEqpRunTimePercentageInfo(string facId, string eqpType, string modelId, string eqpId, string dateTime, string dateType)
        {
            #region 初始化标准
            string keyType = GetKeyTypeForReport(eqpType, modelId, eqpId);
            #endregion

            #region 计算时间范围
            string startTime = "";
            string endTime = "";
            DateTimeFormatInfo dtFormat = new DateTimeFormatInfo();

            dtFormat.ShortDatePattern = "yyyy-MM-dd";
            if (dateType == "Day")
            {
                startTime = dateTime;
                DateTime data_time = Convert.ToDateTime(dateTime, dtFormat);
                endTime = data_time.AddDays(1).ToString("yyyy-MM-dd");
            }
            else if (dateType == "Week")
            {
                DateTime data_time = Convert.ToDateTime(dateTime, dtFormat);
                int week = CommUtilities.GetCNWeek(data_time);
                startTime = data_time.AddDays(-week).ToString("yyyy-MM-dd");
                endTime = data_time.AddDays(7 - week - 1).ToString("yyyy-MM-dd");
            }
            else
            {
                startTime = string.Concat(str0: dateTime.AsSpan(0, 7), "-01");
                DateTime start_time = Convert.ToDateTime(dateTime, dtFormat);
                endTime = start_time.AddMonths(1).AddDays(-1).ToString("yyyy-MM-dd");
            }
            #endregion
            #region 初始化数据

            double goal = 0; int goalCount = 0;

            List<OeeDataTypeV> valueDay = new List<OeeDataTypeV>();
            /***
            //valueDay.Add(new OEE_DATA_TYPE() { DATE_TYPE = "ALL_STATE", INFO = new List<OEE_DATA_INFO>() });
            */
            valueDay.Add(new OeeDataTypeV() { DATE_TYPE = "PROD", INFO = new List<OeeDataInfoV>() });
            /***
            //valueDay.Add(new OEE_DATA_TYPE() { DATE_TYPE = "GLR", INFO = new List<OEE_DATA_INFO>() });
            */
            valueDay.Add(new OeeDataTypeV() { DATE_TYPE = "MTBA", INFO = new List<OeeDataInfoV>() });
            valueDay.Add(new OeeDataTypeV() { DATE_TYPE = "GOAL", INFO = new List<OeeDataInfoV>() });

            for (int i = 0; i < valueDay.Count; i++)
            {
                int count = 0;
                if (i == valueDay.Count - 1)
                {
                    count = (int)(goalCount == 0 ? 90 : goal / goalCount);
                }
                valueDay[i].INFO.Add(new OeeDataInfoV { DATE_TIME = "09:00", BASE_DATA = count.ToString(), TOTAL_EQP_COUNT = 0 });
                valueDay[i].INFO.Add(new OeeDataInfoV { DATE_TIME = "10:00", BASE_DATA = count.ToString(), TOTAL_EQP_COUNT = 0 });
                valueDay[i].INFO.Add(new OeeDataInfoV { DATE_TIME = "11:00", BASE_DATA = count.ToString(), TOTAL_EQP_COUNT = 0 });
                valueDay[i].INFO.Add(new OeeDataInfoV { DATE_TIME = "12:00", BASE_DATA = count.ToString(), TOTAL_EQP_COUNT = 0 });
                valueDay[i].INFO.Add(new OeeDataInfoV { DATE_TIME = "13:00", BASE_DATA = count.ToString(), TOTAL_EQP_COUNT = 0 });
                valueDay[i].INFO.Add(new OeeDataInfoV { DATE_TIME = "14:00", BASE_DATA = count.ToString(), TOTAL_EQP_COUNT = 0 });
                valueDay[i].INFO.Add(new OeeDataInfoV { DATE_TIME = "15:00", BASE_DATA = count.ToString(), TOTAL_EQP_COUNT = 0 });
                valueDay[i].INFO.Add(new OeeDataInfoV { DATE_TIME = "16:00", BASE_DATA = count.ToString(), TOTAL_EQP_COUNT = 0 });
                valueDay[i].INFO.Add(new OeeDataInfoV { DATE_TIME = "17:00", BASE_DATA = count.ToString(), TOTAL_EQP_COUNT = 0 });
                valueDay[i].INFO.Add(new OeeDataInfoV { DATE_TIME = "18:00", BASE_DATA = count.ToString(), TOTAL_EQP_COUNT = 0 });
                valueDay[i].INFO.Add(new OeeDataInfoV { DATE_TIME = "19:00", BASE_DATA = count.ToString(), TOTAL_EQP_COUNT = 0 });
                valueDay[i].INFO.Add(new OeeDataInfoV { DATE_TIME = "20:00", BASE_DATA = count.ToString(), TOTAL_EQP_COUNT = 0 });
                valueDay[i].INFO.Add(new OeeDataInfoV { DATE_TIME = "21:00", BASE_DATA = count.ToString(), TOTAL_EQP_COUNT = 0 });
                valueDay[i].INFO.Add(new OeeDataInfoV { DATE_TIME = "22:00", BASE_DATA = count.ToString(), TOTAL_EQP_COUNT = 0 });
                valueDay[i].INFO.Add(new OeeDataInfoV { DATE_TIME = "23:00", BASE_DATA = count.ToString(), TOTAL_EQP_COUNT = 0 });
                valueDay[i].INFO.Add(new OeeDataInfoV { DATE_TIME = "00:00", BASE_DATA = count.ToString(), TOTAL_EQP_COUNT = 0 });
                valueDay[i].INFO.Add(new OeeDataInfoV { DATE_TIME = "01:00", BASE_DATA = count.ToString(), TOTAL_EQP_COUNT = 0 });
                valueDay[i].INFO.Add(new OeeDataInfoV { DATE_TIME = "02:00", BASE_DATA = count.ToString(), TOTAL_EQP_COUNT = 0 });
                valueDay[i].INFO.Add(new OeeDataInfoV { DATE_TIME = "03:00", BASE_DATA = count.ToString(), TOTAL_EQP_COUNT = 0 });
                valueDay[i].INFO.Add(new OeeDataInfoV { DATE_TIME = "04:00", BASE_DATA = count.ToString(), TOTAL_EQP_COUNT = 0 });
                valueDay[i].INFO.Add(new OeeDataInfoV { DATE_TIME = "05:00", BASE_DATA = count.ToString(), TOTAL_EQP_COUNT = 0 });
                valueDay[i].INFO.Add(new OeeDataInfoV { DATE_TIME = "06:00", BASE_DATA = count.ToString(), TOTAL_EQP_COUNT = 0 });
                valueDay[i].INFO.Add(new OeeDataInfoV { DATE_TIME = "07:00", BASE_DATA = count.ToString(), TOTAL_EQP_COUNT = 0 });
                valueDay[i].INFO.Add(new OeeDataInfoV { DATE_TIME = "08:00", BASE_DATA = count.ToString(), TOTAL_EQP_COUNT = 0 });
            }
            #endregion
            #region 整理数据时间
            Dictionary<string, List<BoardBaseData>> allBaseData = GetBoardBaseDataByTimeDistance(CommonUtil.TimeStandard.HOUR, startTime + " 08:00:00", endTime + " 08:00:00", facId, eqpType, modelId, eqpId, null);
            List<OeeDataTypeV> valueTemp = valueDay;

            List<BoardBaseData> baseDataList = null;
            if (!allBaseData.ContainsKey(keyType))
            {
                return (new EqpDataV(), "未查询到固定时间内[" + keyType + "]的数据");
            }
            baseDataList = allBaseData[keyType];

            foreach (var item in baseDataList)
            {
                OeeDataTypeV tempDataType = valueTemp.FirstOrDefault(dayDate => dayDate.DATE_TYPE == item.DATA_TYPE);
                if (tempDataType != null)
                {
                    OeeDataInfoV tempInfo = tempDataType.INFO.FirstOrDefault(info => info.DATE_TIME.EndsWith(item.DATA_TIME));
                    if (tempInfo != null)
                    {
                        tempInfo.DATA_TYPE = item.DATA_TYPE;
                        tempInfo.BASE_DATA = item.BASE_DATA;
                        tempInfo.TOTAL_EQP_COUNT = item.EQP_COUNT;
                    }
                }
            }
            #endregion


            Dictionary<string, object> list = new Dictionary<string, object>();
            list.Add("day", valueDay);
            DataTable tblDatas = new DataTable();
            tblDatas.Columns.Add("STATE", Type.GetType("System.String"));
            for (int i = 0; i < valueDay[0].INFO.Count; i++)
            {
                tblDatas.Columns.Add(valueDay[0].INFO[i].DATE_TIME, Type.GetType("System.String"));
            }

            for (int i = 0; i < valueDay.Count; i++)
            {
                DataRow newRow;
                newRow = tblDatas.NewRow();
                string date_type = valueDay[i].DATE_TYPE;
                newRow["STATE"] = date_type;
                for (int j = 0; j < valueDay[i].INFO.Count; j++)
                {
                    string infoTime = valueDay[i].INFO[j].DATE_TIME;
                    string totalTime = valueDay[i].INFO[j].BASE_DATA;
                    newRow[infoTime] = totalTime;
                    valueDay[i].INFO[j].BASE_DATA = totalTime + "";
                }
                tblDatas.Rows.Add(newRow);
            }
            JArray table = JsonUtil.getJson(tblDatas);
            EqpDataV result = new EqpDataV()
            {
                CHART = valueDay,
                TABLE = table,
            };
            return (result, "");
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="modelId"></param>
        /// <param name="alarmId"></param>
        /// <returns></returns>
        public DataTable GetAlarmVer(string modelId, string alarmId)
        {
            return _dataCenter.QueryDataTable("GetAlarmVer", _dataCenter.GetDefaultVer(), ("MODEL_ID", modelId), ("ALARM_ID", alarmId));
        }
        #endregion

        #region 设备OEE查询，OEE报表

        /// <summary>
        /// 
        /// </summary>
        public void TestSrv()
        {
            Console.WriteLine("test TestSrv");
        }
        /// <summary>
        /// 获取最小级别的划分标准
        /// </summary>
        /// <param name="eqpType"></param>
        /// <param name="modelId"></param>
        /// <param name="eqpId"></param>
        /// <returns></returns>
        public string GetKeyTypeForReport(string eqpType, string modelId, string eqpId)
        {
            string key = string.Empty;
            if (eqpId != null && eqpId != "NULL")
            {
                key = eqpId;
            }
            else if (modelId != null && modelId != "NULL")
            {
                key = modelId;
            }
            else if (eqpType != null && eqpType != "NULL")
            {
                key = eqpType;
            }
            return key;

        }

        /// <summary>
        /// 自定义规则
        /// </summary>
        /// <param name="dataType"></param>
        /// <param name="eqpType"></param>
        /// <param name="modelId"></param>
        /// <param name="eqpId"></param>
        /// <returns></returns>
        public string GetKeyTypeForReport(string dataType, string eqpType, string modelId, string eqpId)
        {
            string key = string.Empty;
            if (dataType != null)
            {
                if (dataType == CommonUtil.DataTypeStandard.EQP_ID)
                {
                    key = eqpId;
                }
                else if (dataType == CommonUtil.DataTypeStandard.MODEL_ID)
                {
                    key = modelId;
                }
                else if (dataType == CommonUtil.DataTypeStandard.EQP_TYPE)
                {
                    key = eqpType;
                }

            }
            else
            {
                key = GetKeyTypeForReport(eqpType, modelId, eqpId);
            }

            return key;

        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="timeStandard"></param>
        /// <param name="dts"></param>
        /// <param name="dte"></param>
        /// <param name="facId"></param>
        /// <param name="eqpType"></param>
        /// <param name="modelId"></param>
        /// <param name="eqpId"></param>
        /// <param name="mesSate"></param>
        /// <param name="queryName"></param>
        /// <returns></returns>
        public Dictionary<string, List<BoardBaseData>> GetBoardBaseDataByTimeDistance(string timeStandard, string dts, string dte, string facId, string eqpType, string modelId, string eqpId, string mesSate, string queryName= "GetBaseDataBetweenTime")
        {
            return GetBoardBaseDataByTimeDistance(timeStandard, queryName,("FAC_ID", facId), ("EQP_TYPE", eqpType), ("MODEL_ID", modelId), ("MES_STATE", mesSate), ("EQP_ID", eqpId), ("START_TIME", dts), ("END_TIME", dte));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="timeStandard"></param>
        /// <param name="dataType"></param>
        /// <param name="dts"></param>
        /// <param name="dte"></param>
        /// <param name="facId"></param>
        /// <param name="eqpType"></param>
        /// <param name="modelId"></param>
        /// <param name="eqpId"></param>
        /// <param name="mesSate"></param>
        /// <returns></returns>
        public Dictionary<string, List<BoardBaseData>> GetBoardBaseDataByDataType(string timeStandard, string dataType, string dts, string dte, string facId, string eqpType, string modelId, string eqpId, string mesSate)
        {
            return GetBoardBaseDataByTimeDistanceAndType(timeStandard, dataType, ("FAC_ID", facId), ("EQP_TYPE", eqpType), ("MODEL_ID", modelId), ("MES_STATE", mesSate), ("EQP_ID", eqpId), ("START_TIME", dts), ("END_TIME", dte));
        }

        /// <summary>
        /// 获取对应时间内效率数据，并可以分别已站别，机型，机台分开,以最小单位区分
        /// </summary>
        /// <param name="timeStandard"></param>
        /// <param name="queryName"></param>
        /// <param name="vtPar"></param>
        /// <returns></returns>
        private Dictionary<string, List<BoardBaseData>> GetBoardBaseDataByTimeDistance(string timeStandard, string queryName, params ValueTuple<string, object>[] vtPar)
        {
            //**
            var dicBoardChartData = new Dictionary<string, List<BoardBaseData>>();
            var allTotalTimeMap = new Dictionary<string, Dictionary<string, decimal>>();

            //累计计算

            var baseDatas = _dataCenter.QueryDataTable(queryName, _dataCenter.GetDefaultVer(), vtPar)
            .ToList<EqpUtilizationBaseDataV>();


            var _arrWhere = TntUtility.ValueTupleToDictionary(vtPar);
            //划分条件 KEY_TYPE,DATE_TYPE,DATE_TIME,

            foreach (var item in baseDatas)
            {
                //看板查询的时候不会带任何设备参数，这里KEY_TYPE默认为EQP_TYPE
                string key = GetKeyTypeForReport(_arrWhere["EQP_TYPE"].ToString(), _arrWhere["MODEL_ID"].ToString(), _arrWhere["EQP_ID"].ToString());

                if (string.IsNullOrEmpty(key))
                {
                    key = item.EQP_TYPE;
                }
                //这里只根据查询到的数据进行处理，为了方法可重用,并且时间减掉8小时,以方便计算在哪一天
                string time = GetDataType(timeStandard, item.START_TIME);


                //查询字典中是否存在当前key，防止新增MES_STATE
                if (!dicBoardChartData.ContainsKey(key))
                {
                    var datas = new List<BoardBaseData>();

                    dicBoardChartData.Add(key, datas);
                }
                BoardBaseData data = null;
                //查看是否存在数据
                data = dicBoardChartData[key].FirstOrDefault(b => b.KEY_TYPE == key && b.DATA_TYPE == item.MES_STATE && b.DATA_TIME == time);
                if (data == null)
                {
                    data = new BoardBaseData() { KEY_TYPE = key, DATA_TYPE = item.MES_STATE, BASE_DATA = "0", DATA_TIME = time, TOTAL_TIME = 0 };
                    dicBoardChartData[key].Add(data);
                }

                //计算

                decimal count = data.EQP_COUNT;
                //由于计算的单个时间的OEE时分母会出现偏差，平均值的方法不可取，换做时间直接计算
                if (data.DATA_TYPE == "MTBA")
                {
                    decimal percent = (Convert.ToDecimal(data.BASE_DATA) * count + Convert.ToDecimal(item.BASE_DATA)) / (count + 1);
                    data.BASE_DATA = Math.Round(percent, 2).ToString();
                }


                data.TOTAL_TIME += item.TOTAL_TIME;
                data.EQP_COUNT++;




                //这里要获取计算值总的范围内的累计的所有时间
                if (!allTotalTimeMap.ContainsKey(key))
                {
                    allTotalTimeMap.Add(key, new Dictionary<string, decimal>());
                }
                if (!allTotalTimeMap[key].ContainsKey(time))
                {
                    allTotalTimeMap[key].Add(time, 0);
                }
                if (!data.DATA_TYPE.Equals("MTBA") && !data.DATA_TYPE.Equals("GLR"))
                {
                    allTotalTimeMap[key][time] += item.TOTAL_TIME;
                }

            }

            foreach (var keyType in dicBoardChartData.Keys)
            {
                for (int i = 0; i < dicBoardChartData[keyType].Count; i++)
                {

                    if (allTotalTimeMap[keyType][dicBoardChartData[keyType][i].DATA_TIME] == 0 || dicBoardChartData[keyType][i].DATA_TYPE == "MTBA" || dicBoardChartData[keyType][i].DATA_TYPE == "GLR")
                    {
                        continue;
                    }
                    decimal percent = dicBoardChartData[keyType][i].TOTAL_TIME / allTotalTimeMap[keyType][dicBoardChartData[keyType][i].DATA_TIME];


                    dicBoardChartData[keyType][i].BASE_DATA = Math.Round(percent * 100, 2).ToString();

                }
            }

            return dicBoardChartData;
        }


        /// <summary>
        /// 获取对应时间内效率数据，并可以分别已站别，机型，机台分开,以最小单位区分
        /// </summary>
        /// <param name="timeStandard"></param>
        /// <param name="dataType"></param>
        /// <param name="vtPar"></param>
        /// <returns></returns>
        private Dictionary<string, List<BoardBaseData>> GetBoardBaseDataByTimeDistanceAndType(string timeStandard, string dataType, params ValueTuple<string, object>[] vtPar)
        {

            Dictionary<string, List<BoardBaseData>> dicBoardChartData = new Dictionary<string, List<BoardBaseData>>();
            Dictionary<string, Dictionary<string, decimal>> allTotalTimeMap = new Dictionary<string, Dictionary<string, decimal>>();

            //累计计算

            List<EqpUtilizationBaseDataV> baseDatas = _dataCenter.QueryDataTable("GetBaseDataBetweenTime", _dataCenter.GetDefaultVer(), vtPar)
            .ToList<EqpUtilizationBaseDataV>();


            //划分条件 KEY_TYPE,DATE_TYPE,DATE_TIME,

            foreach (var item in baseDatas)
            {
                //看板查询的时候不会带任何设备参数，这里KEY_TYPE默认为EQP_TYPE
                string key = GetKeyTypeForReport(dataType, item.EQP_TYPE, item.MODEL_ID, item.EQP_ID);

                //这里只根据查询到的数据进行处理，为了方法可重用,并且时间减掉8小时,以方便计算在哪一天
                string time = GetDataType(timeStandard, item.START_TIME);


                //查询字典中是否存在当前key，防止新增MES_STATE
                if (!dicBoardChartData.ContainsKey(key))
                {
                    List<BoardBaseData> datas = new List<BoardBaseData>();

                    dicBoardChartData.Add(key, datas);
                }
                BoardBaseData data = null;
                //查看是否存在数据
                data = dicBoardChartData[key].FirstOrDefault(b => b.KEY_TYPE == key && b.DATA_TYPE == item.MES_STATE && b.DATA_TIME == time);
                if (data == null)
                {
                    data = new BoardBaseData() { KEY_TYPE = key, DATA_TYPE = item.MES_STATE, BASE_DATA = "0", DATA_TIME = time, TOTAL_TIME = 0 };
                    dicBoardChartData[key].Add(data);
                }

                //计算

                decimal count = data.EQP_COUNT;
                //由于计算的单个时间的OEE时分母会出现偏差，平均值的方法不可取，换做时间直接计算
                /***
                //decimal oee = (Convert.ToDecimal(data.BASE_DATA) * count + Convert.ToDecimal(item.BASE_DATA)) / (count + 1);
                //decimal oee = 0;
                //data.BASE_DATA = Math.Round(oee, 2).ToString();
                */
                if (data.DATA_TYPE == "MTBA")
                {
                    decimal percent = (Convert.ToDecimal(data.BASE_DATA) * count + Convert.ToDecimal(item.BASE_DATA)) / (count + 1);
                    data.BASE_DATA = Math.Round(percent, 2).ToString();
                }


                data.TOTAL_TIME += item.TOTAL_TIME;
                data.EQP_COUNT++;




                //这里要获取计算值总的范围内的累计的所有时间
                if (!allTotalTimeMap.ContainsKey(key))
                {
                    allTotalTimeMap.Add(key, new Dictionary<string, decimal>());
                }
                if (!allTotalTimeMap[key].ContainsKey(time))
                {
                    allTotalTimeMap[key].Add(time, 0);
                }
                if (!data.DATA_TYPE.Equals("MTBA") && !data.DATA_TYPE.Equals("GLR"))
                {
                    allTotalTimeMap[key][time] += item.TOTAL_TIME;
                }

            }

            foreach (var keyType in dicBoardChartData.Keys)
            {
                for (int i = 0; i < dicBoardChartData[keyType].Count; i++)
                {

                    if (allTotalTimeMap[keyType][dicBoardChartData[keyType][i].DATA_TIME] == 0 || dicBoardChartData[keyType][i].DATA_TYPE == "MTBA" || dicBoardChartData[keyType][i].DATA_TYPE == "GLR")
                    {
                        continue;
                    }
                    decimal percent = dicBoardChartData[keyType][i].TOTAL_TIME / allTotalTimeMap[keyType][dicBoardChartData[keyType][i].DATA_TIME];

                    dicBoardChartData[keyType][i].BASE_DATA = Math.Round(percent * 100, 2).ToString();

                }
            }

            return dicBoardChartData;
        }



        /// <summary>
        ///这里只根据查询到的数据进行处理，为了方法可重用,并且时间减掉8小时,以方便计算在哪一天
        /// </summary>
        /// <param name="timeStandard"></param>
        /// <param name="dateTime"></param>
        /// <returns></returns>
        public string GetDataType(string timeStandard, DateTime dateTime)
        {
            DateTime dt = Convert.ToDateTime(dateTime);
            string time = string.Empty;
            //确定划分时间划分条件规则
            if (timeStandard == CommonUtil.TimeStandard.HOUR)
            {
                //确定当前是哪一小时
                time = dt.AddHours(1).ToString("HH:00");
            }
            else if (timeStandard == CommonUtil.TimeStandard.DAY)
            {
                //确定当前是哪一天
                //计算一天的数据从8:00:00到第二天8:00:00
                time = dt.AddHours(-8).ToString("MM-dd");
            }
            else if (timeStandard == CommonUtil.TimeStandard.WEEK)
            {
                //确定当前是哪个周
                int year;
                int week = CommUtilities.GetWeekIndexByYear(dt.AddHours(-8), out year);
                time = year + "-" + week + "周";
            }
            else if (timeStandard == CommonUtil.TimeStandard.MONTH)
            {
                //确定当前是哪个月
                time = dt.AddHours(-8).ToString("yyyy-MM");
            }
            return time;

        }

        #endregion

        #region 设备时序图

        #endregion

        #region 程序参数比对

        /// <summary>
        /// 
        /// </summary>
        /// <param name="recipeId"></param>
        /// <param name="facId"></param>
        /// <param name="beginTime"></param>
        /// <param name="endTime"></param>
        /// <returns></returns>
        public Dictionary<string, object> getRecipeNgListByRecipeId(string recipeId, string facId, string beginTime, string endTime)
        {
            Dictionary<string, object> dic = new Dictionary<string, object>
            {
                       { "IsOk", false },
                       { "Data", null },
                       { "Msg", "" }
            };
            try
            {
                var data = _dataCenter.QueryDataTable("GetRecipeNgListByRecipeId", _dataCenter.GetDefaultVer(), ("RECIPE_ID", recipeId), ("FAC_ID", facId),  ("EVENT_TIME_START", beginTime),  ("EVENT_TIME_END", endTime)).ToList<RecipeParaCheckHist>();
                dic["IsOk"] = true;
                dic["Data"] = data;
                return dic;
            }
            catch
            {
                return dic;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="recipeId"></param>
        /// <param name="modelId"></param>
        /// <param name="facId"></param>
        /// <param name="beginTime"></param>
        /// <param name="endTime"></param>
        /// <returns></returns>
        public Dictionary<string, object> getRecipeNgListByRecipeIdModelId(string recipeId, string modelId, string facId, string beginTime, string endTime)
        {
            Dictionary<string, object> dic = new Dictionary<string, object>
            {
                       { "IsOk", false },
                       { "Data", null },
                       { "Msg", "" }
            };
            try
            {
               var data= _dataCenter.QueryDataTable("GetRecipeNgListByRecipeIdModelId", _dataCenter.GetDefaultVer(), ("RECIPE_ID", recipeId), ("MODEL_ID", modelId), ("FAC_ID", facId),  ("EVENT_TIME_START", beginTime),  ("EVENT_TIME_END", endTime)).ToList<RecipeParaCheckHist>();
                dic["IsOk"]=true;
                dic["Data"] = data;
                return dic;
            }
            catch
            {
                return dic;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="facId"></param>
        /// <param name="eqpType"></param>
        /// <param name="modelId"></param>
        /// <param name="eqpId"></param>
        /// <param name="beginTime"></param>
        /// <param name="endTime"></param>
        /// <returns></returns>
        public DataTable getRecipeNgListQueryByCriteria(string facId, string eqpType, string modelId, string eqpId, string beginTime, string endTime)
        {
            try
            {
                if (!string.IsNullOrEmpty(eqpId))
                {
                    return _dataCenter.QueryDataTable("GetRecipeNgListQueryByCriteria", _dataCenter.GetDefaultVer(),
                        ("EQP_ID", eqpId), 
                        ("EVENT_TIME_START", beginTime), ("EVENT_TIME_END", endTime));
                }
                else
                {
                    return _dataCenter.QueryDataTable("GetRecipeNgListQueryByCriteria", "V200_0002",
                        ("MODEL_ID", modelId),
                        ("EQP_TYPE", eqpType), 
                        ("FAC_ID", facId), 
                        ("EVENT_TIME_START", beginTime), ("EVENT_TIME_END", endTime));
                }

            }
            catch
            {
                return new DataTable();
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="facId"></param>
        /// <param name="eqpType"></param>
        /// <param name="modelId"></param>
        /// <param name="eqpId"></param>
        /// <param name="beginTime"></param>
        /// <param name="endTime"></param>
        /// <returns></returns>
        public DataTable getRecipeNgListInfo(string facId, string eqpType, string modelId, string eqpId, string beginTime, string endTime)
        {
            try
            {
                return _dataCenter.QueryDataTable("GetRecipeNgListInfo", _dataCenter.GetDefaultVer(),
                    ("EQP_ID", eqpId), 
                    ("MODEL_ID", eqpId), 
                    ("FAC_ID", facId), 
                    ("EQP_TYPE", eqpType), 
                    ("EVENT_TIME_START", beginTime), ("EVENT_TIME_END", endTime));

            }
            catch
            {
                return new DataTable();
            }
        }
        #endregion

        #region TOP10报警

        /// <summary>
        /// 
        /// </summary>
        /// <param name="starttime"></param>
        /// <param name="endtime"></param>
        /// <param name="facId"></param>
        /// <param name="step"></param>
        /// <param name="mctype"></param>
        /// <returns></returns>
        public object GetAlarmReportRequest(string starttime, string endtime, string facId, string step, string mctype)
        {
            String start_time = TimeUtil.DateToStr8(starttime);
            String end_time = TimeUtil.DateToStr8(endtime);

            end_time = (int.Parse(end_time) + 1).ToString();

            //Top10报警查询
            var alarmCountData = getAlarmCount(start_time + "080000", end_time + "080000", facId, step, mctype)?.AsEnumerable();
            var alarmCountModelData = alarmCountData.OrderByDescending(o=>o["ALARM_COUNT"]).Select(s => new
            {
                ALARM_TEXT = s["ALARM_TEXT"].ToString(),
                ALARM_ID = s["ALARM_ID"].ToString(),
                ALARM_COUNT = int.Parse(s["ALARM_COUNT"].ToString())
            });
            //报警次数 table
            var listAlarmCount = alarmCountModelData?.ToList();
            //报警次数 echart X坐标值
            var listAlarmChartxAxis = alarmCountModelData.Select(p => p.ALARM_ID).ToList();
            //报警次数 echart series data
            var listAlarmChartyAxis = alarmCountModelData.Select(p => p.ALARM_COUNT).ToList();

            //Top10设备报警次数查询
            var eqpAlarmCountData = getEqpAlarmCount(start_time + "080000", end_time + "080000", facId, step, mctype)?.AsEnumerable();
            var eqpAlarmCountModelQuery = eqpAlarmCountData.OrderByDescending(o => o["ALARM_COUNT"]).Select(s => new
            {
                MODEL_ID = s["MODEL_ID"].ToString(),
                EQP_ID = s["EQP_ID"].ToString(),
                ALARM_COUNT = int.Parse(s["ALARM_COUNT"].ToString())
            });
               
            //设备报警次数 table
            var listEqpAlarmCount = eqpAlarmCountModelQuery?.ToList();
            //设备报警次数 echart X坐标值
            var listEqpAlarmCountxAxis = eqpAlarmCountModelQuery.Select(p => p.EQP_ID)?.ToList();
            //设备报警次数 echart series data
            var listEqpAlarmCountyAxis = eqpAlarmCountModelQuery.Select(p => p.ALARM_COUNT)?.ToList();

            //Top10程序报警次数查询
            var recipeParaCheckNGCountData = getRecipeParaCheckNGCount(start_time + "080000", end_time + "080000", facId, step, mctype)?.AsEnumerable();
            var recipeParaCheckNGCountModelQuery = recipeParaCheckNGCountData.OrderByDescending(o => o["ALARM_COUNT"]).Select(s => new
            {
                RECIPE_ID = s["RECIPE_ID"]?.ToString(),
                MODEL_ID = s["MODEL_ID"]?.ToString(),
                ALARM_COUNT = int.Parse(s["ALARM_COUNT"]?.ToString())
            });

            //程序报警次数 table
            var listRecipeParaCheckNGCount = recipeParaCheckNGCountModelQuery?.ToList();
            //程序报警次数 echart X坐标
            var listRecipeParaCheckNGxAxis = recipeParaCheckNGCountModelQuery.Select(p => p.RECIPE_ID)?.ToList();
            //程序报警次数 echart series data
            var listRecipeParaCheckNGyAxis = recipeParaCheckNGCountModelQuery.Select(p => p.ALARM_COUNT)?.ToList();

            var query = new
            {
                ALARMCOUNTDATA = listAlarmCount,
                ALARMCOUNTXAXIS = listAlarmChartxAxis,
                ALARMCOUNTYAXIS = listAlarmChartyAxis,
                EQPALARMDATA = listEqpAlarmCount,
                EQPALARMXAXIS = listEqpAlarmCountxAxis,
                EQPALARMYAXIS = listEqpAlarmCountyAxis,
                RECIPEPARACHECKNGDATA = listRecipeParaCheckNGCount,
                RECIPEPARACHECKNGXAXIS = listRecipeParaCheckNGxAxis,
                RECIPEPARACHECKNGYAXIS = listRecipeParaCheckNGyAxis
            };
            return query;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="starttime"></param>
        /// <param name="endtime"></param>
        /// <param name="facId"></param>
        /// <param name="step"></param>
        /// <param name="mctype"></param>
        /// <returns></returns>
        public object GetAlarmReportList(string starttime, string endtime, string facId, string step, string mctype)
        {
            String startTimeKey = TimeUtil.DateToStr8(starttime);
            String endTimeKey = TimeUtil.DateToStr8(endtime);
            endTimeKey = (int.Parse(endTimeKey) + 1).ToString();
            //Top10报警查询
            var alarmCountdata = getAlarm(startTimeKey + "080000", endTimeKey + "080000", facId, step, mctype)?.AsEnumerable();
            var alarmCountquery = (from x in alarmCountdata
                                   select new
                                   {
                                       EQP_ID = x["EQP_ID"].ToString(),
                                       EQP_TYPE = x["EQP_TYPE"].ToString(),
                                       MODEL_ID = x["MODEL_ID"].ToString(),
                                       ALARM_TEXT = x["ALARM_TEXT"].ToString(),
                                       ALARM_ID = x["ALARM_ID"].ToString(),
                                       EVENT_TIME = x["EVENT_TIME"].ToString()

                                   });
            //报警次数 table
            IEnumerable listAlarmCount = alarmCountquery?.ToList();
            //Top10设备报警次数查询
            var alarmEqpAlarmCount = getEqpAlarmCount(startTimeKey + "080000", endTimeKey + "080000", facId, step, mctype)?.AsEnumerable();
            var alarmEqpAlarmCountQuery = (from x in alarmEqpAlarmCount
                                           orderby x["ALARM_COUNT"] descending
                                           select new
                                           {
                                               MODEL_ID = x["MODEL_ID"].ToString(),
                                               EQP_ID = x["EQP_ID"].ToString(),
                                               ALARM_COUNT = int.Parse(x["ALARM_COUNT"].ToString())
                                           });
            //设备报警次数 table
            IEnumerable listEqpAlarmCount = alarmEqpAlarmCountQuery?.ToList();
            //Top10程序报警次数查询

            var recipeParaCheckNGCount = getRecipeParaCheckNG(startTimeKey + "080000", endTimeKey + "080000", mctype, "")?.AsEnumerable();
            var recipeParaCheckNGCountQuery = (from x in recipeParaCheckNGCount
                                               select new
                                               {
                                                   RECIPE_ID = x["RECIPE_ID"].ToString(),
                                                   EQP_ID = x["EQP_ID"].ToString(),
                                                   MODEL_ID = x["MODEL_ID"].ToString(),
                                                   PROD_TYPE = x["PROD_TYPE"].ToString(),
                                                   PARA_GROUP = x["PARA_GROUP"].ToString(),
                                                   PARA_TYPE = x["PARA_TYPE"].ToString(),
                                                   PARA_ID = x["PARA_ID"].ToString(),
                                                   PARA_UNITS = x["PARA_UNITS"].ToString(),
                                                   PARA_MODE = x["PARA_MODE"].ToString(),
                                                   TARGET = x["TARGET"].ToString(),
                                                   LOWER_LIMIT = x["LOWER_LIMIT"].ToString(),
                                                   UPPER_LIMIT = x["UPPER_LIMIT"].ToString(),
                                                   CURR_VAL = x["CURR_VAL"].ToString(),
                                                   RECIPE_VER = x["RECIPE_VER"].ToString(),
                                                   IS_RESULT = x["IS_RESULT"].ToString(),
                                                   EVENT_NAME = x["EVENT_NAME"].ToString(),
                                                   EVENT_TIME = x["EVENT_TIME"].ToString()
                                               });
            //程序报警次数 table
            IEnumerable listRecipeParaCheckNGCount = recipeParaCheckNGCountQuery?.ToList();
            var query = new
            {
                ALARMCOUNTDATA = listAlarmCount,
                EQPALARMDATA = listEqpAlarmCount,
                RECIPEPARACHECKNGDATA = listRecipeParaCheckNGCount
            };
            return query;
        }

        /// <summary>
        /// 获取报警数量
        /// </summary>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <param name="facId"></param>
        /// <param name="step"></param>
        /// <param name="modelId"></param>
        /// <returns></returns>
        public DataTable getAlarmCount(string startTime, string endTime, string facId, string step, string modelId)
        {
            try
            {
                return _dataCenter.QueryDataTable("GetAlarmCount", _dataCenter.GetDefaultVer(),
                    ("START_TIME", startTime), ("END_TIME", endTime), ("EQP_TYPE", step),
                    ("FAC_ID", facId), 
                    ("MODEL_ID", modelId));
            }
            catch
            {
                return new DataTable();
            }
        }
        /// <summary>
        /// 获取报警
        /// </summary>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <param name="facId"></param>
        /// <param name="step"></param>
        /// <param name="eqType"></param>
        /// <returns></returns>
        public DataTable getAlarm(string startTime, string endTime, string facId, string step, string eqType)
        {
            try
            {
                return _dataCenter.QueryDataTable("GetAlarm", _dataCenter.GetDefaultVer(), ("START_TIME", startTime), ("END_TIME", endTime), ("FAC_ID", facId),  ("MODEL_ID", eqType),  ("EQP_TYPE", step));
            }
            catch
            {
                return new DataTable();
            }
        }

        /// <summary>
        /// 获取设备报警数量
        /// </summary>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <param name="facId"></param>
        /// <param name="step"></param>
        /// <param name="modelId"></param>
        /// <returns></returns>
        public DataTable getEqpAlarmCount(string startTime, string endTime, string facId, string step, string modelId)
        {
            try
            {
                return _dataCenter.QueryDataTable("GetEqpAlarmCount", _dataCenter.GetDefaultVer(), ("START_TIME", startTime), ("END_TIME", endTime), ("EQP_TYPE", step), ("FAC_ID", facId),  ("MODEL_ID", modelId));
            }
            catch
            {
                return new DataTable();
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <param name="facId"></param>
        /// <param name="step"></param>
        /// <param name="modelId"></param>
        /// <returns></returns>
        public DataTable getRecipeParaCheckNGCount(string startTime, string endTime, string facId, string step, string modelId)
        {
            return _dataCenter.QueryDataTable("GetRecipeParaCheckNGCount", _dataCenter.GetDefaultVer(),
              ("START_TIME", startTime), ("END_TIME", endTime),
              ("FAC_ID", facId), 
              ("MODEL_ID", modelId),  ("EQP_TYPE", step));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <param name="ModelId"></param>
        /// <param name="eqpId"></param>
        /// <returns></returns>
        public DataTable getRecipeParaCheckNG(string startTime, string endTime, string ModelId, string eqpId)
        {
            try
            {
                return _dataCenter.QueryDataTable("GetRecipeParaCheckNG", _dataCenter.GetDefaultVer(), ("START_TIME", startTime), ("END_TIME", endTime), ("MODEL_ID", ModelId), ("EQP_ID", eqpId));

            }
            catch
            {
                return new DataTable();
            }
        }
        
        /// <summary>
        ///获取报警报表
        /// </summary>
        /// <param name="suffix"></param>
        /// <param name="facId"></param>
        /// <param name="eqpType"></param>
        /// <returns></returns>

        public Dictionary<string, TodayAlarmCount> GetAlarmReportDate4Board(string suffix="",string facId=null,string eqpType=null)
        {
            Dictionary<string, TodayAlarmCount> dicBoardChartData = new Dictionary<string, TodayAlarmCount>();
            List<string> modelTypeList = new List<string>();
            for (var i = 0; i < 7; i++)
            {
                DateTime dt = DateTime.Now.AddDays(-1 * i);
                dt.AddHours(0);
                string dt2 = dt.ToString("yyyy-MM-dd");
                var dts = dt2 + " 00:00:00";
                var dte = dt2 + " 23:59:59";
                List<TodayAlarmCount> datatable = _dataCenter.QueryDataTable("GetBoardAlarmReport"+ suffix, _dataCenter.GetDefaultVer(), ("START_TIME", dts), ("END_TIME", dte), ("FAC_ID", facId), ("EQP_TYPE", eqpType)).ToList<TodayAlarmCount>();
                List<EqpNumByType> Nums = _dataCenter.QueryDataTable("GetEqpTypeEqpNum"+suffix, _dataCenter.GetDefaultVer(), ("FAC_ID", facId), ("EQP_TYPE", eqpType)).ToList<EqpNumByType>();

                if (datatable.Count != 0)
                {
                    foreach (EqpNumByType eqpNumByType in Nums)
                    {
                        foreach (TodayAlarmCount todayAlarmCount in datatable)
                        {
                            if (modelTypeList.IndexOf(todayAlarmCount.EQP_TYPE) < 0)
                            {
                                modelTypeList.Add(todayAlarmCount.EQP_TYPE);
                            }
                            if (eqpNumByType.EQP_TYPE == todayAlarmCount.EQP_TYPE)
                            {
                                if (dt2 != DateTime.Now.ToString("yyyy-MM-dd"))
                                {
                                    var s1 = Math.Round((decimal)int.Parse(todayAlarmCount.ALARM_COUNT) / int.Parse(eqpNumByType.COUNT) / 24, 2);
                                    todayAlarmCount.ALARM_COUNT = Convert.ToString(s1);
                                    dicBoardChartData.Add(todayAlarmCount.EQP_TYPE + i, todayAlarmCount);
                                }
                                else
                                {
                                    var s1 = Math.Round((decimal)int.Parse(todayAlarmCount.ALARM_COUNT) / int.Parse(eqpNumByType.COUNT) / dt.Hour, 2);
                                    todayAlarmCount.ALARM_COUNT = Convert.ToString(s1);
                                    dicBoardChartData.Add(todayAlarmCount.EQP_TYPE + i, todayAlarmCount);
                                }

                            }
                        }
                    }
                }

            }
            //补全
            for (int i = 0; i < modelTypeList.Count; i++)
            {
                for (int j = 0; j < 7; j++)
                {
                    if (!dicBoardChartData.ContainsKey(modelTypeList[i] + j))
                    {
                        TodayAlarmCount todayAlarmCount = new TodayAlarmCount();
                        todayAlarmCount.EQP_TYPE = modelTypeList[i];
                        todayAlarmCount.ALARM_COUNT = "0";
                        dicBoardChartData.Add(modelTypeList[i] + j, todayAlarmCount);
                    }
                }
            }

            return dicBoardChartData;
        }

        /// <summary>
        /// 获取绿灯率报表数据
        /// </summary>
        /// <param name="suffix"></param>
        /// <param name="facId"></param>
        /// <param name="eqpType"></param>
        /// <returns></returns>
        public Dictionary<string, TodayGreenRate> GetGreenRate4Board(string suffix= "", string facId = null, string eqpType = null)
        {

            Dictionary<string, TodayGreenRate> dicBoardChartData = new Dictionary<string, TodayGreenRate>();
            DateTime dt = DateTime.Now;
            DateTime dta = DateTime.Now.AddDays(-1);
            string dt2 = dt.ToString("yyyy-MM-dd");
            string dt3 = dta.ToString("yyyy-MM-dd");
            var i = 0;
            int h = dt.Hour;
            int m = dt.Minute;
            int s = dt.Second;
            int total = h * 3600 + m * 60 + s;
            //两点
            if (total >= 7200 && total < 16200)
            {
                var dts = dt3 + " 02:10:00";
                var dte = dt2 + " 02:10:00";
                i = GetGreenRateData(dicBoardChartData, i, dts, dte, suffix, facId, eqpType);
            }
            //四点半
            if (total >= 16200 && total < 25200)
            {
                var dts = dt3 + " 04:40:00";
                var dte = dt2 + " 04:40:00";
                i = GetGreenRateData(dicBoardChartData, i, dts, dte, suffix, facId, eqpType);
            }

            //七点
            if (total >= 25200 && total < 36000)
            {
                var dts = dt3 + " 07:10:00";
                var dte = dt2 + " 07:10:00";
                i = GetGreenRateData(dicBoardChartData, i, dts, dte, suffix, facId, eqpType);
            }

            //十点
            if (total >= 36000 && total < 45000)
            {
                var dts = dt3 + " 12:29:00";
                var dte = dt2 + " 10:10:00";
                i = GetGreenRateData(dicBoardChartData, i, dts, dte, suffix, facId, eqpType);
            }

            //十二点半
            if (total >= 45000 && total < 54000)
            {
                var dts = dt3 + " 12:40:00";
                var dte = dt2 + " 12:40:00";
                i = GetGreenRateData(dicBoardChartData, i, dts, dte, suffix, facId, eqpType);
            }

            //十五点
            if (total >= 54000 && total < 63000)
            {
                var dts = dt3 + " 15:10:00";
                var dte = dt2 + " 15:10:00";
                i = GetGreenRateData(dicBoardChartData, i, dts, dte, suffix, facId, eqpType);
            }
            //十七点半
            if (total >= 63000 && total < 79200)
            {
                var dts = dt3 + " 17:40:00";
                var dte = dt2 + " 17:40:00";
                i = GetGreenRateData(dicBoardChartData, i, dts, dte, suffix, facId, eqpType);

            }
            //二十二点
            if (total >= 79200 && total <= 86399 || total >= 0 && total < 7200)
            {
                var dts = dt2 + " 00:00:00";
                var dte = dt2 + " 23:59:59";
                GetGreenRateData(dicBoardChartData, i, dts, dte, suffix, facId, eqpType);

            }
            return dicBoardChartData;
        }

        /// <summary>
        /// 获取利率率数据
        /// </summary>
        /// <param name="dicBoardChartData"></param>
        /// <param name="i"></param>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <param name="suffix"></param>
        /// <param name="facId"></param>
        /// <param name="eqpType"></param>
        /// <returns></returns>
        private int GetGreenRateData(Dictionary<string,TodayGreenRate> dicBoardChartData, int i, string startTime, string endTime,string suffix,string facId,string eqpType)
        {
            var datatable = _dataCenter.QueryDataTable("GetBoardGreenRate" + suffix, _dataCenter.GetDefaultVer(), ("START_TIME", startTime), ("END_TIME", endTime),("FAC_ID", facId), ("EQP_TYPE", eqpType)).ToList<TodayGreenRate>();
            if (datatable.Count != 0)
            {
                foreach (var todayGreenRate in datatable)
                {
                    i++;
                    dicBoardChartData.Add(todayGreenRate.EQP_TYPE + i, todayGreenRate);
                }
            }
            return i;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public Dictionary<string, TodayGreenRate> GetGreenRateDay4Board()
        {

            Dictionary<string, TodayGreenRate> dicBoardChartData = new Dictionary<string, TodayGreenRate>();

            for (var i = 0; i < 7; i++)
            {
                DateTime dt = DateTime.Now.AddDays(-1 * i);
                string dt2 = dt.ToString("yyyy-MM-dd");
                var dts = dt2 + " 00:00:00";
                var dte = dt2 + " 23:59:59";
                var n = 0;
                n = n + (i * 8);
                List<TodayGreenRate> datatable = _dataCenter.QueryDataTable("GetBoardGreenRateDay", _dataCenter.GetDefaultVer(), ("START_TIME", dts), ("END_TIME", dte)).ToList<TodayGreenRate>();
                if (datatable.Count != 0)
                {
                    foreach (TodayGreenRate todayGreenRate in datatable)
                    {
                        n++;
                        dicBoardChartData.Add(todayGreenRate.EQP_TYPE + n, todayGreenRate);
                    }
                }
            }
            return dicBoardChartData;
        }


        #endregion

        #region 设备报警记录

        /// <summary>
        /// 
        /// </summary>
        /// <param name="facId"></param>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <param name="eqpType"></param>
        /// <param name="modelId"></param>
        /// <param name="eqpId"></param>
        /// <param name="alarmId"></param>
        /// <param name="alarmLevel"></param>
        /// <returns></returns>
        public DataTable getEqpAlarmReportByEqp(string facId, string startTime, string endTime, string eqpType, string modelId, string eqpId, string alarmId, string alarmLevel)
        {
            try
            {
                return _dataCenter.QueryDataTable("GetEqpAlarmReportByEqp", _dataCenter.GetDefaultVer(),
                    ("START_TIME", startTime), ("END_TIME", endTime), ("EQP_TYPE", eqpType),
                    ("FAC_ID", facId), 
                    ("MODEL_ID", modelId), 
                    ("EQP_ID", eqpId), 
                    ("ALARM_ID", alarmId), 
                    ("ALARM_LEVEL", alarmLevel));

            }
            catch
            {
                return new DataTable();
            }
        }


        /// <summary>
        /// 
        /// </summary>
        /// <param name="facId"></param>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <param name="eqpType"></param>
        /// <param name="modelId"></param>
        /// <param name="eqpId"></param>
        /// <param name="alarmId"></param>
        /// <param name="alarmLevel"></param>
        /// <returns></returns>
        public DataTable getEqpAlarmReportChart(string facId, string startTime, string endTime, string eqpType, string modelId, string eqpId, string alarmId, string alarmLevel)
        {
            try
            {
                return _dataCenter.QueryDataTable("GetEqpAlarmReportChart", _dataCenter.GetDefaultVer(),
                    ("START_TIME", startTime), ("END_TIME", endTime), ("EQP_TYPE", eqpType),
                    ("FAC_ID", facId), 
                    ("MODEL_ID", modelId), 
                    ("EQP_ID", eqpId), 
                    ("ALARM_ID", alarmId), 
                    ("ALARM_LEVEL", alarmLevel));

            }
            catch
            {
                return new DataTable();
            }
        }

        #endregion

        #region OEE查询
        /// <summary>
        /// 
        /// </summary>
        /// <param name="dts"></param>
        /// <param name="dte"></param>
        /// <param name="mesSate"></param>
        /// <returns></returns>
        public Dictionary<string, List<BoardBaseData>> GetBaseDataByTimeDistance(string dts, string dte, string mesSate)
        {
            return GetBaseDataByTimeDistance(CommonUtil.TimeStandard.DAY, dts, dte, null, null, null, null, mesSate);
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="timeStandard"></param>
        /// <param name="dts"></param>
        /// <param name="dte"></param>
        /// <param name="facId"></param>
        /// <param name="eqpType"></param>
        /// <param name="modelId"></param>
        /// <param name="eqpId"></param>
        /// <param name="mesSate"></param>
        /// <returns></returns>
        public Dictionary<string, List<BoardBaseData>> GetBaseDataByTimeDistance(string timeStandard, string dts, string dte, string facId, string eqpType, string modelId, string eqpId, string mesSate)
        {
            return GetBaseDataByTimeDistance(timeStandard, ("FAC_ID", facId), ("EQP_TYPE", eqpType), ("MODEL_ID", modelId), ("EQP_ID", eqpId), ("MES_STATE", mesSate), ("START_TIME", dts), ("END_TIME", dte));
        }


        /// <summary>
        /// 获取对应时间内效率数据，并可以分别已站别，机型，机台分开,以最小单位区分
        /// </summary>
        /// <param name="timeStandard"></param>
        /// <param name="vtPar"></param>
        /// <returns></returns>
        private Dictionary<string, List<BoardBaseData>> GetBaseDataByTimeDistance(string timeStandard, params ValueTuple<string, object>[] vtPar)
        {

            Dictionary<string, List<BoardBaseData>> dicBoardChartData = new Dictionary<string, List<BoardBaseData>>();
            Dictionary<string, Dictionary<string, decimal>> allTotalTimeMap = new Dictionary<string, Dictionary<string, decimal>>();

            //累计计算

            List<EqpUtilizationBaseDataV> baseDatas = _dataCenter.QueryDataTable("GetBaseDataBetweenTime", _dataCenter.GetDefaultVer(), vtPar)
            .ToList<EqpUtilizationBaseDataV>();


            var _arrWhere = TntUtility.ValueTupleToDictionary(vtPar);
            //划分条件 KEY_TYPE,DATE_TYPE,DATE_TIME,

            foreach (var item in baseDatas)
            {
                //看板查询的时候不会带任何设备参数，这里KEY_TYPE默认为EQP_TYPE
                string key = GetKeyTypeForReport(_arrWhere["EQP_TYPE"].ToString(), _arrWhere["MODEL_ID"].ToString(), _arrWhere["EQP_ID"].ToString());

                if (string.IsNullOrEmpty(key))
                {
                    key = item.EQP_TYPE;
                }
                //这里只根据查询到的数据进行处理，为了方法可重用,并且时间减掉8小时,以方便计算在哪一天
                string time = GetDataTypeCC(timeStandard, item.START_TIME);


                //查询字典中是否存在当前key，防止新增MES_STATE
                if (!dicBoardChartData.ContainsKey(key))
                {
                    List<BoardBaseData> datas = new List<BoardBaseData>();

                    dicBoardChartData.Add(key, datas);
                }
                BoardBaseData data = null;
                //查看是否存在数据
                data = dicBoardChartData[key].FirstOrDefault(b => b.KEY_TYPE == key && b.DATA_TYPE == item.MES_STATE && b.DATA_TIME == time);
                if (data == null)
                {
                    data = new BoardBaseData() { FAC_ID = item.FAC_ID, EQP_TYPE = item.EQP_TYPE, EQP_ID = item.EQP_ID, TOTAL_COUNT = 0, KEY_TYPE = key, DATA_TYPE = item.MES_STATE, BASE_DATA = "0", DATA_TIME = time, TOTAL_TIME = 0 };
                    dicBoardChartData[key].Add(data);
                }

                if (data.DATA_TYPE == "PROD")
                {
                    data.TOTAL_COUNT += item.TOTAL_COUNT;
                }
                if (data.DATA_TYPE == "DOWNALARM")
                {
                    data.TOTAL_COUNT += item.TOTAL_COUNT;
                }
                if (data.DATA_TYPE == "DOWNSETUP")
                {
                    data.TOTAL_COUNT += item.TOTAL_COUNT;
                }
                if (data.DATA_TYPE == "SETUP")
                {
                    data.TOTAL_COUNT += item.TOTAL_COUNT;
                }
                if (data.DATA_TYPE == "IDLE")
                {
                    data.TOTAL_COUNT += item.TOTAL_COUNT;
                }

                //计算

                decimal count = data.EQP_COUNT;
                //由于计算的单个时间的OEE时分母会出现偏差，平均值的方法不可取，换做时间直接计算
                /***
                //decimal oee = (Convert.ToDecimal(data.BASE_DATA) * count + Convert.ToDecimal(item.BASE_DATA)) / (count + 1);
                //decimal oee = 0;
                //data.BASE_DATA = Math.Round(oee, 2).ToString();
                */
                if (data.DATA_TYPE == "MTBA")
                {
                    decimal percent = (Convert.ToDecimal(data.BASE_DATA) * count + Convert.ToDecimal(item.BASE_DATA)) / (count + 1);
                    data.BASE_DATA = Math.Round(percent, 2).ToString();
                }


                data.TOTAL_TIME += item.TOTAL_TIME;
                data.EQP_COUNT++;




                //这里要获取计算值总的范围内的累计的所有时间
                if (!allTotalTimeMap.ContainsKey(key))
                {
                    allTotalTimeMap.Add(key, new Dictionary<string, decimal>());
                }
                if (!allTotalTimeMap[key].ContainsKey(time))
                {
                    allTotalTimeMap[key].Add(time, 0);
                }
                if (!data.DATA_TYPE.Equals("MTBA") && !data.DATA_TYPE.Equals("GLR"))
                {
                    allTotalTimeMap[key][time] += item.TOTAL_TIME;
                }
            }
            foreach (var keyType in dicBoardChartData.Keys)
            {
                for (int i = 0; i < dicBoardChartData[keyType].Count; i++)
                {

                    if (allTotalTimeMap[keyType][dicBoardChartData[keyType][i].DATA_TIME] == 0 || dicBoardChartData[keyType][i].DATA_TYPE == "MTBA" || dicBoardChartData[keyType][i].DATA_TYPE == "GLR")
                    {
                        continue;
                    }
                    decimal percent = dicBoardChartData[keyType][i].TOTAL_TIME / allTotalTimeMap[keyType][dicBoardChartData[keyType][i].DATA_TIME];

                    dicBoardChartData[keyType][i].BASE_DATA = Math.Round(percent * 100, 2).ToString();

                }
            }
            return dicBoardChartData;
        }


        /// <summary>
        ///这里只根据查询到的数据进行处理，为了方法可重用,并且时间减掉8小时,以方便计算在哪一天
        /// </summary>
        /// <param name="timeStandard"></param>
        /// <param name="dateTime"></param>
        /// <returns></returns>
        public string GetDataTypeCC(string timeStandard, DateTime dateTime)
        {
            DateTime dt = Convert.ToDateTime(dateTime);
            string time = string.Empty;
            //确定划分时间划分条件规则
            if (timeStandard == CommonUtil.TimeStandard.HOUR)
            {
                //确定当前是哪一小时
                time = dt.AddHours(1).ToString("yyyy-MM-dd HH:00");
            }
            else if (timeStandard == CommonUtil.TimeStandard.DAY)
            {
                //确定当前是哪一天
                //计算一天的数据从8:00:00到第二天8:00:00
                time = dt.AddHours(-8).ToString("MM-dd");
            }
            else if (timeStandard == CommonUtil.TimeStandard.WEEK)
            {
                //确定当前是哪个周
                int year;
                int week = CommUtilities.GetWeekIndexByYear(dt.AddHours(-8), out year);
                time = year + "-" + week + "周";
            }
            else if (timeStandard == CommonUtil.TimeStandard.MONTH)
            {
                //确定当前是哪个月
                time = dt.AddHours(-8).ToString("yyyy-MM");
            }
            else if (timeStandard == CommonUtil.TimeStandard.SHIFT)
            {
                if (dateTime.Hour + 1 > 8 && dateTime.Hour + 1 <= 20)
                {
                    time = dt.ToString("MM-dd 白班");
                }
                else
                {
                    time = dt.ToString("MM-dd 夜班");
                }

            }
            return time;

        }
        #endregion

        #region 绿灯率时序图

        /// <summary>
        /// 
        /// </summary>
        /// <param name="startTimeKeyb"></param>
        /// <param name="endTimeKeyb"></param>
        /// <param name="eqpType"></param>
        /// <returns></returns>
        public DataTable getEqpGreenRate(string startTimeKeyb, string endTimeKeyb, string eqpType)
        {
            try
            {
                return _dataCenter.QueryDataTable("GetEqpGreenRate", _dataCenter.GetDefaultVer(), ("START_TIME", startTimeKeyb), ("END_TIME", endTimeKeyb), ("EQP_TYPE", eqpType));

            }
            catch
            {
                return new DataTable();
            }
        }
        #endregion

        #region OEE查询

        /// <summary>
        /// 
        /// </summary>
        /// <param name="facId"></param>
        /// <param name="eqpType"></param>
        /// <param name="modelId"></param>
        /// <param name="eqpId"></param>
        /// <param name="dataType"></param>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <param name="dataMode"></param>
        /// <returns></returns>
        public (DataTable, bool) GetEqpOeeInfoC(string facId, string eqpType, string modelId, string eqpId, int dataType, string startTime, string endTime, int dataMode)
        {
            #region 计算时间范围
            DateTimeFormatInfo dtFormat = new DateTimeFormatInfo();
            dtFormat.ShortDatePattern = "yyyy-MM-dd";

            DateTime start_time = Convert.ToDateTime(startTime, dtFormat);
            DateTime end_time = Convert.ToDateTime(endTime, dtFormat);
            /***
             * if (dataType == 3)//月
                    {
                        end_time = end_time.AddDays(1 - end_time.Day).Date.AddMonths(1).AddSeconds(-1);
                        endTime = end_time.AddDays(1).ToString("yyyy-MM-dd");
                        startTime = end_time.AddMonths(-5).ToString("yyyy-MM-") + "01";
                    }
                    else if (dataType == 2)//周
                    {
                        end_time = end_time.AddDays(1 - end_time.Day).Date.AddMonths(1).AddSeconds(-1);
                        endTime = end_time.AddDays(1).ToString("yyyy-MM-dd");
                        startTime = end_time.AddMonths(-1).ToString("yyyy-MM-") + "20";
                    }
                    else if (dataType == 1)//日
                    {

                        startTime = end_time.AddDays(-7).ToString("yyyy-MM-dd");
                        endTime = end_time.AddDays(1).ToString("yyyy-MM-dd");
                    }*/
            startTime = start_time.ToString("yyyy-MM-dd");
            endTime = end_time.AddDays(1).ToString("yyyy-MM-dd");

            #endregion


            #region 整理数据时间
            //按设备型号和时间排序的数据
            string timeStandard;
            if (dataType == 1) {
                timeStandard = CommonUtil.TimeStandard.HOUR;
            }
            else
            {
                if (dataType == 2)
                {
                    timeStandard = CommonUtil.TimeStandard.DAY;
                }
                else
                {
                    timeStandard = CommonUtil.TimeStandard.SHIFT;
                }
            }
            //获取到的数据已站别分开
            Dictionary<string, List<BoardBaseData>> allBaseData = GetBaseDataByTimeDistance(timeStandard, startTime + " 08:00:00.000", endTime + " 08:00:00.000", facId, eqpType, modelId, eqpId, null);
            List<OeeEntityV> oeeDataList = new List<OeeEntityV>();
            #endregion
            DataTable tblDatas = new DataTable();
            tblDatas.Columns.Add("STATE", Type.GetType("System.String"));
            if (dataType == 2 && dataMode == 1)//天/OEE
            {
                try
                {
                    for (int i = 0; i < allBaseData[eqpId].Count; i++)
                    {
                        string facIdG = allBaseData[eqpId][i].FAC_ID;
                        string eqpIdG = allBaseData[eqpId][i].EQP_ID;
                        string eqpTypeG = allBaseData[eqpId][i].EQP_TYPE;
                        string dateType = allBaseData[eqpId][i].DATA_TYPE;
                        string dataTime = allBaseData[eqpId][i].DATA_TIME;
                        var totalCount = allBaseData[eqpId][i].TOTAL_COUNT;
                        var totalTime = allBaseData[eqpId][i].TOTAL_TIME;
                        bool flag = false;
                        for (var j = 0; j < oeeDataList.Count; j++)
                        {
                            OeeEntityV entity = oeeDataList[j];
                            if (entity.DATE_TIME.Equals(dataTime))
                            {
                                entity.sumsumTotalTime = Decimal.Add(entity.sumsumTotalTime, allBaseData[eqpId][i].TOTAL_TIME);
                                entity.EQP_TYPE = eqpTypeG;
                                entity.FAC_ID = facIdG;
                                entity.EQP_ID = eqpIdG;
                                entity.TIME_INTERVAL = CommonUtil.TimeStandard.DAY;
                                SumStateCount ssc = new SumStateCount()
                                {
                                    State = dateType,
                                    Cunt = totalCount
                                };
                                entity.State.Add(ssc);
                                if (dateType == "PROD")
                                {
                                    entity.sumProdTotalTime += allBaseData[eqpId][i].TOTAL_TIME;
                                }
                                if (dateType == "IDLE")
                                {
                                    entity.sumIdleTotalTime += allBaseData[eqpId][i].TOTAL_TIME;
                                }
                                if (dateType == "SETUP")
                                {
                                    entity.sumSetupTotalTime += allBaseData[eqpId][i].TOTAL_TIME;
                                }
                                if (dateType == "DOWNALARM")
                                {
                                    entity.sumDownAlarmTotalTime += allBaseData[eqpId][i].TOTAL_TIME;
                                }
                                if (dateType == "DOWNSETUP")
                                {
                                    entity.sumDownSetupTotalTime += allBaseData[eqpId][i].TOTAL_TIME;
                                }

                                flag = true;
                            }
                        }
                        if (!flag)
                        {
                            OeeEntityV entity = new OeeEntityV()
                            {
                                DATE_TIME = dataTime,
                                sumsumTotalTime = totalTime
                            };
                            SumStateCount ssc = new SumStateCount()
                            {
                                State = dateType,
                                Cunt = totalCount
                            };
                            entity.State = new List<SumStateCount>();
                            entity.State.Add(ssc);
                            if (dateType == "PROD")
                            {
                                entity.sumProdTotalTime = allBaseData[eqpId][i].TOTAL_TIME;
                            }
                            else if (dateType == "IDLE")
                            {
                                entity.sumIdleTotalTime = allBaseData[eqpId][i].TOTAL_TIME;
                            }
                            else if (dateType == "SETUP")
                            {
                                entity.sumSetupTotalTime = allBaseData[eqpId][i].TOTAL_TIME;
                            }
                            else if (dateType == "DOWNALARM")
                            {
                                entity.sumDownAlarmTotalTime = allBaseData[eqpId][i].TOTAL_TIME;
                            }
                            else if (dateType == "DOWNSETUP")
                            {
                                entity.sumDownSetupTotalTime = allBaseData[eqpId][i].TOTAL_TIME;
                            }
                            oeeDataList.Add(entity);
                        }
                    }
                    tblDatas.Columns.Add("FAC_ID", typeof(string));
                    tblDatas.Columns.Add("DATA_BASE", typeof(string));
                    tblDatas.Columns.Add("EQP_TYPE", typeof(string));
                    tblDatas.Columns.Add("EQP_ID", typeof(string));
                    tblDatas.Columns.Add("TIME_INTERVAL", typeof(string));
                    tblDatas.Columns.Add("DATE_TIME", typeof(string));
                    tblDatas.Columns.Add("PRODMin", typeof(string));
                    tblDatas.Columns.Add("IDLEMin", typeof(string));
                    tblDatas.Columns.Add("SETUPMin", typeof(string));
                    tblDatas.Columns.Add("DOWNALARMMin", typeof(string));
                    tblDatas.Columns.Add("DOWNSETUPMin", typeof(string));
                    foreach (var item in oeeDataList)
                    {
                        List<SumStateCount> sList = item.State;
                        //共用
                        DataRow newRow;
                        newRow = tblDatas.NewRow();
                        item.oee = (item.sumProdTotalTime / 86400000) * 100;
                        item.oee = Math.Round(item.oee, 2);
                        item.sumProdTotalTimeMin = Math.Round(item.sumProdTotalTime / 60000, 2);
                        item.sumIdleTotalTimeMin = Math.Round(item.sumIdleTotalTime / 60000, 2);
                        item.sumSetupTotalTimeMin = Math.Round(item.sumSetupTotalTime / 60000, 2);
                        item.sumDownAlarmTotalTimeMin = Math.Round(item.sumDownAlarmTotalTime / 60000, 2);
                        item.sumDownSetupTotalTimeMin = Math.Round(item.sumDownSetupTotalTime / 60000, 2);
                        newRow["FAC_ID"] = item.FAC_ID;
                        newRow["EQP_ID"] = item.EQP_ID;
                        newRow["DATA_BASE"] = item.oee;
                        newRow["EQP_TYPE"] = item.EQP_TYPE;
                        newRow["TIME_INTERVAL"] = item.TIME_INTERVAL;
                        newRow["DATE_TIME"] = item.DATE_TIME;
                        newRow["PRODMin"] = item.sumProdTotalTimeMin;
                        newRow["IDLEMin"] = item.sumIdleTotalTimeMin;
                        newRow["DOWNALARMMin"] = item.sumDownAlarmTotalTimeMin;
                        newRow["SETUPMin"] = item.sumSetupTotalTimeMin;
                        newRow["DOWNSETUPMin"] = item.sumDownSetupTotalTimeMin;
                        foreach (var s in sList)
                        {
                            if (!tblDatas.Columns.Contains(s.State))
                            {
                                tblDatas.Columns.Add(s.State, typeof(string));
                            }
                            newRow[s.State] = s.Cunt;
                        }
                        tblDatas.Rows.Add(newRow);
                    }
                }
                catch
                {
                    return (new DataTable(), false);
                }
            }
            else if (dataType == 1 && dataMode == 1)//小时/OEE
            {
                try
                {
                    for (int i = 0; i < allBaseData[eqpId].Count; i++)
                    {
                        string facIdG = allBaseData[eqpId][i].FAC_ID;
                        string eqpIdG = allBaseData[eqpId][i].EQP_ID;
                        string eqpTypeG = allBaseData[eqpId][i].EQP_TYPE;
                        string dateType = allBaseData[eqpId][i].DATA_TYPE;
                        string baseData = allBaseData[eqpId][i].BASE_DATA;
                        string dataTime = allBaseData[eqpId][i].DATA_TIME;
                        DateTime time1 = DateTime.Parse(dataTime);
                        int date = time1.Hour;
                        int dateHour = date * 60 * 60;
                        if (dateHour < 28800 || dateHour > 72000)
                        {
                            dataTime = time1.ToString("MM-dd HH:00 夜班");

                        }
                        else if (dateHour >= 28800 || dateHour >= 72000)
                        {
                            dataTime = time1.ToString("MM-dd HH:00 白班");
                        }
                        var totalCount = allBaseData[eqpId][i].TOTAL_COUNT;
                        bool flag = false;
                        for (var j = 0; j < oeeDataList.Count; j++)
                        {
                            OeeEntityV entity = oeeDataList[j];
                            if (entity.DATE_TIME.Equals(dataTime))
                            {
                                entity.EQP_TYPE = eqpTypeG;
                                entity.FAC_ID = facIdG;
                                entity.EQP_ID = eqpIdG;
                                entity.TIME_INTERVAL = CommonUtil.TimeStandard.HOUR;
                                if (dateType == "PROD")
                                {
                                    entity.PRODTime = Math.Round(allBaseData[eqpId][i].TOTAL_TIME / 60000, 2);
                                    entity.oee = Convert.ToDecimal(baseData);

                                }
                                if (dateType == "IDLE")
                                {
                                    entity.IDLETime = Math.Round(allBaseData[eqpId][i].TOTAL_TIME / 60000, 2);
                                }
                                if (dateType == "SETUP")
                                {
                                    entity.SETUPTime = Math.Round(allBaseData[eqpId][i].TOTAL_TIME / 60000, 2);
                                }
                                if (dateType == "DOWNSETUP")
                                {
                                    entity.DOWNSETUPTime = Math.Round(allBaseData[eqpId][i].TOTAL_TIME / 60000, 2);
                                }
                                flag = true;
                            }
                        }
                        if (!flag)
                        {
                            OeeEntityV entity = new OeeEntityV()
                            {

                                DATE_TIME = dataTime,
                                /*oee = Convert.ToDecimal(baseData),*/
                            };
                            SumStateCount ssc = new SumStateCount()
                            {
                                State = dateType,
                                Cunt = totalCount
                            };
                            entity.State = new List<SumStateCount>();
                            entity.State.Add(ssc);

                            if (dateType == "DOWNALARM")
                            {
                                entity.DOWNALARMTime = Math.Round(allBaseData[eqpId][i].TOTAL_TIME / 60000, 2);
                            }



                            oeeDataList.Add(entity);
                        }
                    }
                    tblDatas.Columns.Add("FAC_ID", typeof(string));
                    tblDatas.Columns.Add("DATA_BASE", typeof(string));
                    tblDatas.Columns.Add("EQP_TYPE", typeof(string));
                    tblDatas.Columns.Add("EQP_ID", typeof(string));
                    tblDatas.Columns.Add("TIME_INTERVAL", typeof(string));
                    tblDatas.Columns.Add("DATE_TIME", typeof(string));
                    tblDatas.Columns.Add("PRODMin", typeof(string));
                    tblDatas.Columns.Add("IDLEMin", typeof(string));
                    tblDatas.Columns.Add("SETUPMin", typeof(string));
                    tblDatas.Columns.Add("DOWNALARMMin", typeof(string));
                    tblDatas.Columns.Add("DOWNSETUPMin", typeof(string));
                    foreach (var item in oeeDataList)
                    {
                        List<SumStateCount> sList = item.State;
                        //共用
                        DataRow newRow;
                        newRow = tblDatas.NewRow();
                        newRow["FAC_ID"] = item.FAC_ID;
                        newRow["EQP_ID"] = item.EQP_ID;
                        newRow["DATA_BASE"] = item.oee;
                        newRow["EQP_TYPE"] = item.EQP_TYPE;
                        newRow["TIME_INTERVAL"] = item.TIME_INTERVAL;
                        newRow["DATE_TIME"] = item.DATE_TIME;
                        newRow["PRODMin"] = item.PRODTime;
                        newRow["IDLEMin"] = item.IDLETime;
                        newRow["SETUPMin"] = item.SETUPTime;
                        newRow["DOWNALARMMin"] = item.DOWNALARMTime;
                        newRow["DOWNSETUPMin"] = item.DOWNSETUPTime;
                        foreach (var s in sList)
                        {
                            if (!tblDatas.Columns.Contains(s.State))
                            {
                                tblDatas.Columns.Add(s.State, typeof(string));
                            }
                            newRow[s.State] = s.Cunt;
                        }
                        tblDatas.Rows.Add(newRow);
                    }
                }
                catch
                {
                    return (new DataTable(), false);
                }
            }
            else if (dataType == 2 && dataMode == 2) //天/MTBA
            {
                try
                {
                    for (int i = 0; i < allBaseData[eqpId].Count; i++)
                    {
                        string facIdG = allBaseData[eqpId][i].FAC_ID;
                        string eqpIdG = allBaseData[eqpId][i].EQP_ID;
                        string eqpTypeG = allBaseData[eqpId][i].EQP_TYPE;
                        string dateType = allBaseData[eqpId][i].DATA_TYPE;
                        string dataTime = allBaseData[eqpId][i].DATA_TIME;
                        var totalCount = allBaseData[eqpId][i].TOTAL_COUNT;
                        var totalTime = allBaseData[eqpId][i].TOTAL_TIME;
                        bool flag = false;
                        for (var j = 0; j < oeeDataList.Count; j++)
                        {
                            OeeEntityV entity = oeeDataList[j];
                            if (entity.DATE_TIME.Equals(dataTime))
                            {
                                entity.EQP_TYPE = eqpTypeG;
                                entity.FAC_ID = facIdG;
                                entity.EQP_ID = eqpIdG;
                                entity.TIME_INTERVAL = CommonUtil.TimeStandard.DAY;
                                SumStateCount ssc = new SumStateCount()
                                {
                                    State = dateType,
                                    Cunt = totalCount
                                };
                                entity.State.Add(ssc);
                                if (dateType == "PROD")
                                {
                                    entity.sumProdTotalTime += allBaseData[eqpId][i].TOTAL_TIME;
                                }
                                if (dateType == "IDLE")
                                {
                                    entity.sumIdleTotalTime += allBaseData[eqpId][i].TOTAL_TIME;
                                }
                                if (dateType == "SETUP")
                                {
                                    entity.sumSetupTotalTime += allBaseData[eqpId][i].TOTAL_TIME;
                                }
                                if (dateType == "DOWNALARM")
                                {
                                    entity.sumDownAlarmTotalTime += allBaseData[eqpId][i].TOTAL_TIME;
                                    entity.DOWNALARMCunt += totalCount;
                                }
                                if (dateType == "DOWNSETUP")
                                {
                                    entity.sumDownSetupTotalTime += allBaseData[eqpId][i].TOTAL_TIME;
                                }
                                /***
                                 * if (dateType == "DOWNALARM")
                                {
                                    entity.DOWNALARMCunt += totalCount;
                                }*/
                                flag = true;
                            }
                        }
                        if (!flag)
                        {
                            OeeEntityV entity = new OeeEntityV()
                            {
                                DATE_TIME = dataTime,
                                sumsumTotalTime = totalTime
                            };
                            SumStateCount ssc = new SumStateCount()
                            {
                                State = dateType,
                                Cunt = totalCount
                            };
                            entity.State = new List<SumStateCount>();
                            entity.State.Add(ssc);
                            if (dateType == "PROD")
                            {
                                entity.sumProdTotalTime = allBaseData[eqpId][i].TOTAL_TIME;
                            }
                            else if (dateType == "IDLE")
                            {
                                entity.sumIdleTotalTime = allBaseData[eqpId][i].TOTAL_TIME;
                            }
                            else if (dateType == "SETUP")
                            {
                                entity.sumSetupTotalTime = allBaseData[eqpId][i].TOTAL_TIME;
                            }
                            else if (dateType == "DOWNALARM")
                            {
                                entity.sumDownAlarmTotalTime = allBaseData[eqpId][i].TOTAL_TIME;
                                entity.DOWNALARMCunt = allBaseData[eqpId][i].TOTAL_COUNT;
                            }
                            else if (dateType == "DOWNSETUP")
                            {
                                entity.sumDownSetupTotalTime = allBaseData[eqpId][i].TOTAL_TIME;
                            }
                            /***if (dateType == "DOWNALARM")
                            {
                                entity.DOWNALARMCunt = allBaseData[eqpId][i].TOTAL_COUNT;
                            }*/
                            oeeDataList.Add(entity);
                        }
                    }
                    tblDatas.Columns.Add("FAC_ID", typeof(string));
                    tblDatas.Columns.Add("DATA_BASE", typeof(string));
                    tblDatas.Columns.Add("EQP_TYPE", typeof(string));
                    tblDatas.Columns.Add("EQP_ID", typeof(string));
                    tblDatas.Columns.Add("TIME_INTERVAL", typeof(string));
                    tblDatas.Columns.Add("DATE_TIME", typeof(string));
                    tblDatas.Columns.Add("PRODMin", typeof(string));
                    tblDatas.Columns.Add("IDLEMin", typeof(string));
                    tblDatas.Columns.Add("SETUPMin", typeof(string));
                    tblDatas.Columns.Add("DOWNALARMMin", typeof(string));
                    tblDatas.Columns.Add("DOWNSETUPMin", typeof(string));

                    foreach (var item in oeeDataList)
                    {
                        List<SumStateCount> sList = item.State;
                        //共用
                        DataRow newRow;
                        newRow = tblDatas.NewRow();
                        if (item.DOWNALARMCunt == 0)
                        {
                            item.sumProdTotalTimeMin = item.sumProdTotalTime / 60000;
                            item.sumProdTotalTimeMin = Math.Round((item.sumProdTotalTimeMin), 2);
                            item.MTBA = Math.Round((item.sumProdTotalTimeMin / 1), 2);
                        }
                        else
                        {
                            item.sumProdTotalTimeMin = item.sumProdTotalTime / 60000;
                            item.sumProdTotalTimeMin = Math.Round((item.sumProdTotalTimeMin), 2);
                            item.MTBA = Math.Round((item.sumProdTotalTimeMin / item.DOWNALARMCunt), 2);
                        }
                        item.sumIdleTotalTimeMin = item.sumIdleTotalTime / 60000;
                        item.sumSetupTotalTimeMin = item.sumSetupTotalTime / 60000;
                        item.sumDownSetupTotalTimeMin = item.sumDownSetupTotalTime / 60000;
                        item.sumDownAlarmTotalTimeMin = item.sumDownAlarmTotalTime / 60000;
                        item.sumIdleTotalTimeMin = Math.Round((item.sumIdleTotalTimeMin), 2);
                        item.sumSetupTotalTimeMin = Math.Round((item.sumSetupTotalTimeMin), 2);
                        item.sumDownSetupTotalTimeMin = Math.Round((item.sumDownSetupTotalTimeMin), 2);
                        item.sumDownAlarmTotalTimeMin = Math.Round((item.sumDownAlarmTotalTimeMin), 2);

                        newRow["FAC_ID"] = item.FAC_ID;
                        newRow["EQP_ID"] = item.EQP_ID;
                        newRow["DATA_BASE"] = item.MTBA;
                        newRow["EQP_TYPE"] = item.EQP_TYPE;
                        newRow["TIME_INTERVAL"] = item.TIME_INTERVAL;
                        newRow["DATE_TIME"] = item.DATE_TIME;
                        newRow["PRODMin"] = item.sumProdTotalTimeMin;
                        newRow["IDLEMin"] = item.sumIdleTotalTimeMin;
                        newRow["SETUPMin"] = item.sumSetupTotalTimeMin;
                        newRow["DOWNALARMMin"] = item.sumDownAlarmTotalTimeMin;
                        newRow["DOWNSETUPMin"] = item.sumDownSetupTotalTimeMin;
                        foreach (var s in sList)
                        {
                            if (!tblDatas.Columns.Contains(s.State))
                            {
                                tblDatas.Columns.Add(s.State, typeof(string));
                            }
                            newRow[s.State] = s.Cunt;
                        }
                        tblDatas.Rows.Add(newRow);
                    }
                }
                catch
                {
                    return (new DataTable(), false);
                }
            }
            else if (dataType == 1 && dataMode == 2) //小时，MTBA
            {
                try
                {
                    for (int i = 0; i < allBaseData[eqpId].Count; i++)
                    {
                        string facIdG = allBaseData[eqpId][i].FAC_ID;
                        string eqpIdG = allBaseData[eqpId][i].EQP_ID;
                        string eqpTypeG = allBaseData[eqpId][i].EQP_TYPE;
                        string dateType = allBaseData[eqpId][i].DATA_TYPE;
                        string baseData = allBaseData[eqpId][i].BASE_DATA;
                        string dataTime = allBaseData[eqpId][i].DATA_TIME;
                        DateTime time1 = DateTime.Parse(dataTime);
                        int date = time1.Hour;
                        int dateHour = date * 60 * 60;
                        if (dateHour < 28800 || dateHour > 72000)
                        {
                            dataTime = time1.ToString("MM-dd HH:00 夜班");
                        }
                        else if (dateHour >= 28800 || dateHour >= 72000)
                        {
                            dataTime = time1.ToString("MM-dd HH:00 白班");
                        }

                        var totalCount = allBaseData[eqpId][i].TOTAL_COUNT;
                        bool flag = false;
                        for (var j = 0; j < oeeDataList.Count; j++)
                        {
                            OeeEntityV entity = oeeDataList[j];
                            if (entity.DATE_TIME.Equals(dataTime))
                            {
                                entity.EQP_TYPE = eqpTypeG;
                                entity.FAC_ID = facIdG;
                                entity.EQP_ID = eqpIdG;
                                entity.TIME_INTERVAL = CommonUtil.TimeStandard.HOUR;
                                SumStateCount ssc = new SumStateCount()
                                {
                                    State = dateType,
                                    Cunt = totalCount
                                };
                                if (dateType == "PROD")
                                {
                                    entity.PRODTime = Math.Round(allBaseData[eqpId][i].TOTAL_TIME / 60000, 2);
                                    entity.oee = Convert.ToDecimal(baseData);
                                }
                                if (dateType == "IDLE")
                                {
                                    entity.IDLETime = Math.Round(allBaseData[eqpId][i].TOTAL_TIME / 60000, 2);
                                }
                                if (dateType == "SETUP")
                                {
                                    entity.SETUPTime = Math.Round(allBaseData[eqpId][i].TOTAL_TIME / 60000, 2);
                                }
                                if (dateType == "DOWNSETUP")
                                {
                                    entity.DOWNSETUPTime = Math.Round(allBaseData[eqpId][i].TOTAL_TIME / 60000, 2);
                                }
                                entity.State.Add(ssc);
                                flag = true;
                            }
                        }
                        if (!flag)
                        {
                            OeeEntityV entity = new OeeEntityV()
                            {

                                DATE_TIME = dataTime,
                                /*oee = Convert.ToDecimal(baseData),*/
                            };
                            SumStateCount ssc = new SumStateCount()
                            {
                                State = dateType,
                                Cunt = totalCount
                            };

                            entity.State = new List<SumStateCount>();
                            entity.State.Add(ssc);
                            if (dateType == "DOWNALARM")
                            {
                                entity.DOWNALARMTime = Math.Round(allBaseData[eqpId][i].TOTAL_TIME / 60000, 2);
                            }
                            oeeDataList.Add(entity);
                        }
                    }
                    tblDatas.Columns.Add("FAC_ID", typeof(string));
                    tblDatas.Columns.Add("DATA_BASE", typeof(string));
                    tblDatas.Columns.Add("EQP_TYPE", typeof(string));
                    tblDatas.Columns.Add("EQP_ID", typeof(string));
                    tblDatas.Columns.Add("TIME_INTERVAL", typeof(string));
                    tblDatas.Columns.Add("DATE_TIME", typeof(string));
                    tblDatas.Columns.Add("PRODMin", typeof(string));
                    tblDatas.Columns.Add("IDLEMin", typeof(string));
                    tblDatas.Columns.Add("SETUPMin", typeof(string));
                    tblDatas.Columns.Add("DOWNALARMMin", typeof(string));
                    tblDatas.Columns.Add("DOWNSETUPMin", typeof(string));
                    foreach (var item in oeeDataList)
                    {
                        List<SumStateCount> sList = item.State;
                        //共用
                        DataRow newRow;
                        newRow = tblDatas.NewRow();
                        newRow["FAC_ID"] = item.FAC_ID;
                        newRow["EQP_ID"] = item.EQP_ID;
                        newRow["DATA_BASE"] = item.oee;
                        newRow["EQP_TYPE"] = item.EQP_TYPE;
                        newRow["TIME_INTERVAL"] = item.TIME_INTERVAL;
                        newRow["DATE_TIME"] = item.DATE_TIME;
                        newRow["PRODMin"] = item.PRODTime;
                        newRow["IDLEMin"] = item.IDLETime;
                        newRow["SETUPMin"] = item.SETUPTime;
                        newRow["DOWNALARMMin"] = item.DOWNALARMTime;
                        newRow["DOWNSETUPMin"] = item.DOWNSETUPTime;
                        foreach (var s in sList)
                        {
                            if (!tblDatas.Columns.Contains(s.State))
                            {
                                tblDatas.Columns.Add(s.State, typeof(string));
                            }
                            newRow[s.State] = s.Cunt;
                        }
                        tblDatas.Rows.Add(newRow);
                    }
                }
                catch
                {
                    return (new DataTable(), false);
                }

            }
            else if (dataType == 3 && dataMode == 1)//班次/OEE
            {
                try
                {
                    for (int i = 0; i < allBaseData[eqpId].Count; i++)
                    {
                        string facIdG = allBaseData[eqpId][i].FAC_ID;
                        string eqpIdG = allBaseData[eqpId][i].EQP_ID;
                        string eqpTypeG = allBaseData[eqpId][i].EQP_TYPE;
                        string dateType = allBaseData[eqpId][i].DATA_TYPE;
                        string dataTime = allBaseData[eqpId][i].DATA_TIME;
                        var totalCount = allBaseData[eqpId][i].TOTAL_COUNT;
                        var totalTime = allBaseData[eqpId][i].TOTAL_TIME;
                        bool flag = false;
                        for (var j = 0; j < oeeDataList.Count; j++)
                        {
                            OeeEntityV entity = oeeDataList[j];
                            if (entity.DATE_TIME.Equals(dataTime))
                            {
                                entity.sumsumTotalTime = Decimal.Add(entity.sumsumTotalTime, allBaseData[eqpId][i].TOTAL_TIME);
                                entity.EQP_TYPE = eqpTypeG;
                                entity.FAC_ID = facIdG;
                                entity.EQP_ID = eqpIdG;
                                entity.TIME_INTERVAL = CommonUtil.TimeStandard.SHIFT;
                                SumStateCount ssc = new SumStateCount()
                                {
                                    State = dateType,
                                    Cunt = totalCount
                                };
                                entity.State.Add(ssc);
                                if (dateType == "PROD")
                                {
                                    entity.sumProdTotalTime += allBaseData[eqpId][i].TOTAL_TIME;
                                }
                                if (dateType == "IDLE")
                                {
                                    entity.sumIdleTotalTime += allBaseData[eqpId][i].TOTAL_TIME;
                                }
                                if (dateType == "SETUP")
                                {
                                    entity.sumSetupTotalTime += allBaseData[eqpId][i].TOTAL_TIME;
                                }
                                if (dateType == "DOWNALARM")
                                {
                                    entity.sumDownAlarmTotalTime += allBaseData[eqpId][i].TOTAL_TIME;
                                }
                                if (dateType == "DOWNSETUP")
                                {
                                    entity.sumDownSetupTotalTime += allBaseData[eqpId][i].TOTAL_TIME;
                                }

                                flag = true;
                            }
                        }
                        if (!flag)
                        {
                            OeeEntityV entity = new OeeEntityV()
                            {
                                DATE_TIME = dataTime,
                                sumsumTotalTime = totalTime
                            };
                            SumStateCount ssc = new SumStateCount()
                            {
                                State = dateType,
                                Cunt = totalCount
                            };
                            entity.State = new List<SumStateCount>();
                            entity.State.Add(ssc);
                            if (dateType == "PROD")
                            {
                                entity.sumProdTotalTime = allBaseData[eqpId][i].TOTAL_TIME;
                            }
                            else if (dateType == "IDLE")
                            {
                                entity.sumIdleTotalTime = allBaseData[eqpId][i].TOTAL_TIME;
                            }
                            else if (dateType == "SETUP")
                            {
                                entity.sumSetupTotalTime = allBaseData[eqpId][i].TOTAL_TIME;
                            }
                            else if (dateType == "DOWNALARM")
                            {
                                entity.sumDownAlarmTotalTime = allBaseData[eqpId][i].TOTAL_TIME;
                            }
                            else if (dateType == "DOWNSETUP")
                            {
                                entity.sumDownSetupTotalTime = allBaseData[eqpId][i].TOTAL_TIME;
                            }
                            oeeDataList.Add(entity);
                        }
                    }
                    tblDatas.Columns.Add("FAC_ID", typeof(string));
                    tblDatas.Columns.Add("DATA_BASE", typeof(string));
                    tblDatas.Columns.Add("EQP_TYPE", typeof(string));
                    tblDatas.Columns.Add("EQP_ID", typeof(string));
                    tblDatas.Columns.Add("TIME_INTERVAL", typeof(string));
                    tblDatas.Columns.Add("DATE_TIME", typeof(string));
                    tblDatas.Columns.Add("PRODMin", typeof(string));
                    tblDatas.Columns.Add("IDLEMin", typeof(string));
                    tblDatas.Columns.Add("SETUPMin", typeof(string));
                    tblDatas.Columns.Add("DOWNALARMMin", typeof(string));
                    tblDatas.Columns.Add("DOWNSETUPMin", typeof(string));
                    foreach (var item in oeeDataList)
                    {
                        List<SumStateCount> sList = item.State;
                        //共用
                        DataRow newRow;
                        newRow = tblDatas.NewRow();
                        item.oee = (item.sumProdTotalTime / 43200000) * 100;
                        item.oee = Math.Round(item.oee, 2);
                        item.sumProdTotalTimeMin = Math.Round(item.sumProdTotalTime / 60000, 2);
                        item.sumIdleTotalTimeMin = Math.Round(item.sumIdleTotalTime / 60000, 2);
                        item.sumSetupTotalTimeMin = Math.Round(item.sumSetupTotalTime / 60000, 2);
                        item.sumDownAlarmTotalTimeMin = Math.Round(item.sumDownAlarmTotalTime / 60000, 2);
                        item.sumDownSetupTotalTimeMin = Math.Round(item.sumDownSetupTotalTime / 60000, 2);
                        newRow["FAC_ID"] = item.FAC_ID;
                        newRow["EQP_ID"] = item.EQP_ID;
                        newRow["DATA_BASE"] = item.oee;
                        newRow["EQP_TYPE"] = item.EQP_TYPE;
                        newRow["TIME_INTERVAL"] = item.TIME_INTERVAL;
                        newRow["DATE_TIME"] = item.DATE_TIME;
                        newRow["PRODMin"] = item.sumProdTotalTimeMin;
                        newRow["IDLEMin"] = item.sumIdleTotalTimeMin;
                        newRow["DOWNALARMMin"] = item.sumDownAlarmTotalTimeMin;
                        newRow["SETUPMin"] = item.sumSetupTotalTimeMin;
                        newRow["DOWNSETUPMin"] = item.sumDownSetupTotalTimeMin;
                        foreach (var s in sList)
                        {
                            if (!tblDatas.Columns.Contains(s.State))
                            {
                                tblDatas.Columns.Add(s.State, typeof(string));
                            }
                            newRow[s.State] = s.Cunt;
                        }
                        tblDatas.Rows.Add(newRow);
                    }
                }
                catch
                {
                    return (new DataTable(), false);
                }
            }
            else if (dataType == 3 && dataMode == 2)//班次/MTBA
            {
                try
                {
                    for (int i = 0; i < allBaseData[eqpId].Count; i++)
                    {
                        string facIdG = allBaseData[eqpId][i].FAC_ID;
                        string eqpIdG = allBaseData[eqpId][i].EQP_ID;
                        string eqpTypeG = allBaseData[eqpId][i].EQP_TYPE;
                        string dateType = allBaseData[eqpId][i].DATA_TYPE;
                        string dataTime = allBaseData[eqpId][i].DATA_TIME;
                        var totalCount = allBaseData[eqpId][i].TOTAL_COUNT;
                        var totalTime = allBaseData[eqpId][i].TOTAL_TIME;
                        bool flag = false;
                        for (var j = 0; j < oeeDataList.Count; j++)
                        {
                            OeeEntityV entity = oeeDataList[j];
                            if (entity.DATE_TIME.Equals(dataTime))
                            {
                                entity.EQP_TYPE = eqpTypeG;
                                entity.FAC_ID = facIdG;
                                entity.EQP_ID = eqpIdG;
                                entity.TIME_INTERVAL = CommonUtil.TimeStandard.SHIFT;
                                SumStateCount ssc = new SumStateCount()
                                {
                                    State = dateType,
                                    Cunt = totalCount
                                };
                                entity.State.Add(ssc);
                                if (dateType == "PROD")
                                {
                                    entity.sumProdTotalTime += allBaseData[eqpId][i].TOTAL_TIME;
                                }
                                if (dateType == "IDLE")
                                {
                                    entity.sumIdleTotalTime += allBaseData[eqpId][i].TOTAL_TIME;
                                }
                                if (dateType == "SETUP")
                                {
                                    entity.sumSetupTotalTime += allBaseData[eqpId][i].TOTAL_TIME;
                                }
                                if (dateType == "DOWNALARM")
                                {
                                    entity.sumDownAlarmTotalTime += allBaseData[eqpId][i].TOTAL_TIME;
                                    entity.DOWNALARMCunt += totalCount;
                                }
                                if (dateType == "DOWNSETUP")
                                {
                                    entity.sumDownSetupTotalTime += allBaseData[eqpId][i].TOTAL_TIME;
                                }
                                /***if (dateType == "DOWNALARM")
                                {
                                    entity.DOWNALARMCunt += totalCount;
                                }*/
                                flag = true;
                            }
                        }
                        if (!flag)
                        {
                            OeeEntityV entity = new OeeEntityV()
                            {
                                DATE_TIME = dataTime,
                                sumsumTotalTime = totalTime
                            };
                            SumStateCount ssc = new SumStateCount()
                            {
                                State = dateType,
                                Cunt = totalCount
                            };
                            entity.State = new List<SumStateCount>();
                            entity.State.Add(ssc);
                            if (dateType == "PROD")
                            {
                                entity.sumProdTotalTime = allBaseData[eqpId][i].TOTAL_TIME;
                            }
                            else if (dateType == "IDLE")
                            {
                                entity.sumIdleTotalTime = allBaseData[eqpId][i].TOTAL_TIME;
                            }
                            else if (dateType == "SETUP")
                            {
                                entity.sumSetupTotalTime = allBaseData[eqpId][i].TOTAL_TIME;
                            }
                            else if (dateType == "DOWNALARM")
                            {
                                entity.sumDownAlarmTotalTime = allBaseData[eqpId][i].TOTAL_TIME;
                                entity.DOWNALARMCunt = allBaseData[eqpId][i].TOTAL_COUNT;
                            }
                            else if (dateType == "DOWNSETUP")
                            {
                                entity.sumDownSetupTotalTime = allBaseData[eqpId][i].TOTAL_TIME;
                            }
                            /***if (dateType == "DOWNALARM")
                            {
                                entity.DOWNALARMCunt = allBaseData[eqpId][i].TOTAL_COUNT;
                            }*/
                            oeeDataList.Add(entity);
                        }
                    }
                    tblDatas.Columns.Add("FAC_ID", typeof(string));
                    tblDatas.Columns.Add("DATA_BASE", typeof(string));
                    tblDatas.Columns.Add("EQP_TYPE", typeof(string));
                    tblDatas.Columns.Add("EQP_ID", typeof(string));
                    tblDatas.Columns.Add("TIME_INTERVAL", typeof(string));
                    tblDatas.Columns.Add("DATE_TIME", typeof(string));
                    tblDatas.Columns.Add("PRODMin", typeof(string));
                    tblDatas.Columns.Add("IDLEMin", typeof(string));
                    tblDatas.Columns.Add("SETUPMin", typeof(string));
                    tblDatas.Columns.Add("DOWNALARMMin", typeof(string));
                    tblDatas.Columns.Add("DOWNSETUPMin", typeof(string));

                    foreach (var item in oeeDataList)
                    {
                        List<SumStateCount> sList = item.State;
                        //共用
                        DataRow newRow;
                        newRow = tblDatas.NewRow();
                        if (item.DOWNALARMCunt == 0)
                        {
                            item.sumProdTotalTimeMin = item.sumProdTotalTime / 60000;
                            item.sumProdTotalTimeMin = Math.Round((item.sumProdTotalTimeMin), 2);
                            item.MTBA = Math.Round((item.sumProdTotalTimeMin / 1), 2);
                        }
                        else
                        {
                            item.sumProdTotalTimeMin = item.sumProdTotalTime / 60000;
                            item.sumProdTotalTimeMin = Math.Round((item.sumProdTotalTimeMin), 2);
                            item.MTBA = Math.Round((item.sumProdTotalTimeMin / item.DOWNALARMCunt), 2);
                        }
                        item.sumIdleTotalTimeMin = item.sumIdleTotalTime / 60000;
                        item.sumSetupTotalTimeMin = item.sumSetupTotalTime / 60000;
                        item.sumDownSetupTotalTimeMin = item.sumDownSetupTotalTime / 60000;
                        item.sumDownAlarmTotalTimeMin = item.sumDownAlarmTotalTime / 60000;
                        item.sumIdleTotalTimeMin = Math.Round((item.sumIdleTotalTimeMin), 2);
                        item.sumSetupTotalTimeMin = Math.Round((item.sumSetupTotalTimeMin), 2);
                        item.sumDownSetupTotalTimeMin = Math.Round((item.sumDownSetupTotalTimeMin), 2);
                        item.sumDownAlarmTotalTimeMin = Math.Round((item.sumDownAlarmTotalTimeMin), 2);

                        newRow["FAC_ID"] = item.FAC_ID;
                        newRow["EQP_ID"] = item.EQP_ID;
                        newRow["DATA_BASE"] = item.MTBA;
                        newRow["EQP_TYPE"] = item.EQP_TYPE;
                        newRow["TIME_INTERVAL"] = item.TIME_INTERVAL;
                        newRow["DATE_TIME"] = item.DATE_TIME;
                        newRow["PRODMin"] = item.sumProdTotalTimeMin;
                        newRow["IDLEMin"] = item.sumIdleTotalTimeMin;
                        newRow["SETUPMin"] = item.sumSetupTotalTimeMin;
                        newRow["DOWNALARMMin"] = item.sumDownAlarmTotalTimeMin;
                        newRow["DOWNSETUPMin"] = item.sumDownSetupTotalTimeMin;
                        foreach (var s in sList)
                        {
                            if (!tblDatas.Columns.Contains(s.State))
                            {
                                tblDatas.Columns.Add(s.State, typeof(string));
                            }
                            newRow[s.State] = s.Cunt;
                        }
                        tblDatas.Rows.Add(newRow);
                    }
                }
                catch
                {
                    return (new DataTable(), false);
                }
            }
            return (tblDatas, false);

        }

        #endregion

        #region 异常卡控报表

        /// <summary>
        /// 
        /// </summary>
        /// <param name="starttime"></param>
        /// <param name="endtime"></param>
        /// <param name="facId"></param>
        /// <param name="eqpType"></param>
        /// <param name="modelId"></param>
        /// <returns></returns>
        public Dictionary<string,object> GetCheckFailReport(string starttime, string endtime, string facId, string eqpType, string modelId)
        {
            Dictionary<string, object> dic = new Dictionary<string, object>
            {
                       { "IsOk", false },
                       { "ids",null },
                       { "NAMEABNORMALNAMEXAXIS", null },
                       { "NAMEABNORMALIDYAXIS", null },
                       { "CHECKFAILDATA", null },
                       { "CHECKFAILTYPEXAXIS", null },
                       { "CHECKFAILTYPEYAXIS", null },
                       { "ERROR_TABLE", null },
                       { "Msg", null }
                           
            };
            try
            {
            starttime = TimeUtil.DateToStr8(starttime) + "080000";
            endtime = TimeUtil.DateToStr8(endtime);
            endtime = (int.Parse(endtime) + 1).ToString() + "080000";
            var ids = new List<string>();
            var listCheckChartxAxis = new List<string>();
            var listCheckChartyAxis = new List<int>();
            DataTable tblDatas = new DataTable();
            var CheckFailNameDate = GetCheckFailNameRequest(starttime, endtime, eqpType, modelId, facId);
            for (int i = 0; i < CheckFailNameDate.Count; i++)
            {
                ids.Add(CheckFailNameDate[i].ABNORMAL_ID.ToString().Replace("ERR_", ""));
                listCheckChartxAxis.Add(CheckFailNameDate[i].ABNORMAL_NAME);
                listCheckChartyAxis.Add(CheckFailNameDate[i].ERROR_COUNT);
                tblDatas.Columns.Add(ids[i], Type.GetType("System.String"));
            }
            for (int j = 0; j < 2; j++)
            {
                DataRow newRow;
                newRow = tblDatas.NewRow();
                for (int i = 0; i < CheckFailNameDate.Count; i++)
                {

                    if (j == 0)
                    {
                        newRow[ids[i]] = listCheckChartxAxis[i];
                    }
                    else
                    {
                        newRow[ids[i]] = listCheckChartyAxis[i];
                    }
                   
                }
                tblDatas.Rows.Add(newRow);
             }

            var listCheckFailChartxAxis = new List<string>();
            var listCheckFailChartyAxis = new List<int>();
            DataTable tblDatas2 = new DataTable();
            DataRow newRow2;
            newRow2 = tblDatas2.NewRow();
            var CheckFailTypeDate = GetCheckFailTypeRequest(starttime, endtime);

            for (int i = 0; i < CheckFailTypeDate.Count; i++)
            {
                listCheckFailChartxAxis.Add(CheckFailTypeDate[i].EQP_TYPE);
                listCheckFailChartyAxis.Add(CheckFailTypeDate[i].COUNT);
                tblDatas2.Columns.Add(CheckFailTypeDate[i].EQP_TYPE, Type.GetType("System.String"));
                newRow2[CheckFailTypeDate[i].EQP_TYPE] = CheckFailTypeDate[i].COUNT + "";
            }
            tblDatas2.Rows.Add(newRow2);
            JArray a = JsonUtil.getJson(tblDatas);
            JArray b = JsonUtil.getJson(tblDatas2);

            dic["ids"] = ids;
            dic["NAMEABNORMALNAMEXAXIS"] = ids;
            dic["NAMEABNORMALIDYAXIS"] = listCheckChartyAxis;
            dic["CHECKFAILDATA"] = b;
            dic["CHECKFAILTYPEXAXIS"]= listCheckFailChartxAxis;
            dic["CHECKFAILTYPEYAXIS"]= listCheckFailChartyAxis;
            dic["ERROR_TABLE"]= a;
      
            }
            catch(Exception ex)
            {
                dic["Msg"] = ex.ToString();
            }
            return dic;
        }

       
        /// <summary>
        /// 
        /// </summary>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <param name="eqpType"></param>
        /// <param name="modelId"></param>
        /// <param name="facId"></param>
        /// <returns></returns>
        public List<EqpAbnormalSpec> GetCheckFailNameRequest(string startTime, string endTime, string eqpType, string modelId, string facId)
        {
            try
            {
                return _dataCenter.QueryDataTable("GetCheckFailNameRequest", _dataCenter.GetDefaultVer(),
                    ("START_TIME", startTime), ("END_TIME", endTime), ("MODEL_ID", modelId), ("EQP_TYPE", eqpType), 
                    ("FAC_ID", facId)).ToList<EqpAbnormalSpec>();
            }
            catch
            {
                return new List<EqpAbnormalSpec>();
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <returns></returns>
        public List<EqpAbnormalHistV> GetCheckFailTypeRequest(string startTime, string endTime)
        {
            try
            {
                return _dataCenter.QueryDataTable("GetCheckFailTypeRequest", _dataCenter.GetDefaultVer(), ("START_TIME", startTime), ("END_TIME", endTime)).ToList<EqpAbnormalHistV>();
            }
            catch
            {
                return new List<EqpAbnormalHistV>();
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <param name="eqpType"></param>
        /// <param name="modelId"></param>
        /// <returns></returns>
        public DataTable GetCheckFailNameInfoList(string startTime, string endTime, string eqpType, string modelId)
        {
            try
            {
                return _dataCenter.QueryDataTable("GetCheckFailNameInfoList", _dataCenter.GetDefaultVer(),
                    ("START_TIME", startTime), ("END_TIME", endTime),
                    ("MODEL_ID", modelId), ("EQP_TYPE", eqpType));
            }
            catch
            {
                return null;
            }
        }

        #endregion

        #region 锁机状态

        /// <summary>
        /// 获取设备型号对应的锁机状态汇总
        /// </summary>
        /// <param name="eqpType"></param>
        /// <param name="modelId"></param>
        /// <param name="facId"></param>
        /// <returns></returns>
        public List<Dictionary<string,string>> GetModelFunManagerSummary(string eqpType, string modelId, string facId)
        {
            var res = new List<Dictionary<string, string>>();
            
            //获取设备型号
            List<Eqp> eqpModels = _commonService.GetEqpModelByType(eqpType, modelId, null, facId).ToList<Eqp>();
            if (eqpModels == null || eqpModels.Count == 0)
            {
                return res;
            }
            //获取开关信息
            var switchConfigs = tnt.Select<SwitchConfig>();
            //获取设备对应的开关设置
            var funEqpManagers = GetEqpFunManager(eqpType, modelId, null, facId)?.ToList<EqpFuncManager>();
            eqpModels.ForEach(m =>
            {
                var modelRes = new Dictionary<string, string>();
                modelRes.Add("eqpType", eqpType);
                modelRes.Add("modelId", m.MODEL_ID);
                //通过设备型号获取对应的设备
                List<string> eqpids = _commonService.GetEqpId(facId, eqpType, m.MODEL_ID).ToList<Eqp>().Select(p => p.EQP_ID).ToList();
                modelRes.Add("eqpCount", eqpids.Count.ToString());
                //获取对应设备的开关设置
                var fms = funEqpManagers?.Where(p => eqpids.Contains(p.EQP_ID)).ToList() ?? new();

                //开启数量
                double openCount = 0;
                //开启和关闭数量
                double setCount = 0;

                //汇总开启数量以及开启和关闭数量
                openCount=fms.Count(w=>w.SWITCH_VAL==CommonConst.SwitchValue.Open);
                setCount=openCount + fms.Count(w=>w.SWITCH_VAL!=CommonConst.SwitchValue.Close);
                modelRes.Add("allFunc", Math.Round(setCount == 0 ? 0 : 100 * openCount / setCount, 2) + "%");

                if (switchConfigs != null && switchConfigs.Count > 0)
                {
                    switchConfigs.ForEach(sc => {
                        // 汇总开启数量以及开启和关闭数量
                        double switchOpenCount = fms.Count(w=>w.SWITCH_ID==sc.SWITCH_ID&&w.SWITCH_VAL==CommonConst.SwitchValue.Open);
                        double switchSetCount = switchOpenCount + fms.Count(w => w.SWITCH_ID == sc.SWITCH_ID && w.SWITCH_VAL == CommonConst.SwitchValue.Close);
                        modelRes.Add(sc.SWITCH_ID, Math.Round((switchSetCount == 0 ? 0 : 100 * switchOpenCount / switchSetCount), 2) + "%");
                    });
                }
                res.Add(modelRes);
            });
            return res;
        }

        /// <summary>
        /// 获取设备对应的锁机状态汇总
        /// </summary>
        /// <param name="eqpType"></param>
        /// <param name="modelId"></param>
        /// <param name="eqpId"></param>
        /// <param name="facId"></param>
        /// <returns></returns>
        public List<Dictionary<string, string>> GetEqpFunManagerSummary(string eqpType, string modelId, string eqpId, string facId)
        {
            var res = new List<Dictionary<string, string>>();
            //获取设备开关数据
            var eqpFuncDatas = GetEqpFunManager(eqpType, modelId, eqpId, facId);
            if (eqpFuncDatas == null || eqpFuncDatas.Count == 0)
            {
                return res;
            }
            //设备分组信息
            var eqpInfos = eqpFuncDatas.GroupBy(g => new { 
                g.EQP_TYPE,
                g.MODEL_ID,
                g.EQP_ID
            }).Select(s=>s.Key).ToList();
            //获取开关信息
            var switchConfigs = tnt.Select<SwitchConfig>();
            //循环处理设备对应的信息
            eqpInfos.ForEach(e =>
            {
                var eqpRes = new Dictionary<string, string>();
                eqpRes.Add("eqpType", e.EQP_TYPE);
                eqpRes.Add("modelId", e.MODEL_ID);
                eqpRes.Add("eqpId", e.EQP_ID);
                //开启数量
                double openCount = 0;
                //开启和关闭数量
                double setCount = 0;
                var eqpSwitchDatas = eqpFuncDatas.Where(w => w.EQP_TYPE == e.EQP_TYPE && w.MODEL_ID == e.MODEL_ID && w.EQP_ID == e.EQP_ID).ToList();
                //汇总开启数量以及开启和关闭数量
                openCount = eqpSwitchDatas.Count(w => w.SWITCH_VAL == CommonConst.SwitchValue.Open);
                setCount = openCount + eqpSwitchDatas.Count(w => w.SWITCH_VAL != CommonConst.SwitchValue.Close);
                eqpRes.Add("allFunc", Math.Round(setCount == 0 ? 0 : 100 * openCount / setCount, 2) + "%");
                switchConfigs.ForEach(sc =>
                {
                    var switchSet=eqpSwitchDatas.FirstOrDefault(w=>w.SWITCH_ID == sc.SWITCH_ID);
                    eqpRes.Add(sc.SWITCH_ID, switchSet?.SWITCH_VAL);
                });
                res.Add(eqpRes);
            });
            return res;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="eqpType"></param>
        /// <param name="modelId"></param>
        /// <param name="eqpId"></param>
        /// <param name="facId"></param>
        /// <returns></returns>
        public DataTable GetCustEqpFunManager(string eqpType, string modelId, string eqpId, string facId)
        {
            try
            {
                return _dataCenter.QueryDataTable("GetCustEqpFunManager", _dataCenter.GetDefaultVer(),
                    ("EQP_TYPE", eqpType), ("MODEL_ID", modelId), ("FAC_ID", facId),
                    ("EQP_ID", eqpId), 
                    ("MODEL_ID", modelId), 
                    ("EQP_TYPE", eqpType));
            }
            catch
            {
                return new DataTable();
            }

        }
        /// <summary>
        /// 获取设备对应的开关设置
        /// </summary>
        /// <param name="eqpType"></param>
        /// <param name="modelId"></param>
        /// <param name="eqpId"></param>
        /// <param name="facId"></param>
        /// <returns></returns>
        public List<EqpFuncManager> GetEqpFunManager(string eqpType, string modelId, string eqpId, string facId)
        {
            try
            {
                return _dataCenter.QueryDataTable("GetEqpFunManager", _dataCenter.GetDefaultVer(),
                    ("EQP_TYPE", eqpType), ("MODEL_ID", modelId), ("FAC_ID", facId),
                    ("EQP_ID", eqpId)).ToList<EqpFuncManager>();
            }
            catch
            {
                return new List<EqpFuncManager>(); 
            }

        }

        /// <summary>
        /// 获取设备对应的开关设置（平铺）
        /// </summary>
        /// <param name="eqpType"></param>
        /// <param name="modelId"></param>
        /// <param name="eqpId"></param>
        /// <param name="facId"></param>
        /// <returns></returns>
        public List<EqpFuncManager> GetEqpFunManagerTile(string eqpType, string modelId, string eqpId, string facId)
        {
            try
            {
                return _dataCenter.QueryDataTable("GetEqpFunManagerTile", _dataCenter.GetDefaultVer(),
                    ("EQP_TYPE", eqpType), ("MODEL_ID", modelId), ("FAC_ID", facId),
                    ("EQP_ID", eqpId),
                    ("MODEL_ID", modelId),
                    ("EQP_TYPE", eqpType)).ToList<EqpFuncManager>();
            }
            catch
            {
                return new List<EqpFuncManager>();
            }

        }

        /// <summary>
        /// 保存设备锁定信息
        /// </summary>
        /// <param name="saveData"></param>
        /// <param name="currentUser"></param>
        /// <returns></returns>
        public int SaveEqpLockInfo(EqpFuncManagerSaveDto saveData,string currentUser)
        {
            List<EqpFuncManager> funcManagers = GetEqpFunManager("", "", saveData.EqpId, saveData.FacId);
            var currentTime = DateTime.Now;
            TransactionHelper transactionHelper = new TransactionHelper();
            //循环处理
            saveData.SwitchSettings.ForEach(s =>
            {
                //判断设备开关值是否已存在
                if (funcManagers.FirstOrDefault(w => w.SWITCH_ID == s.SwitchId) == null)
                {
                    //新增设备开关设置
                    AddEqpFuncManager(transactionHelper, saveData.EqpType, saveData.EqpModel, saveData.EqpId, s.SwitchId, s.SwitchValue, currentTime, currentUser);
                }
                else
                {
                    UpdEqpFuncManager(transactionHelper, saveData.EqpType, saveData.EqpModel, saveData.EqpId, s.SwitchId, s.SwitchValue, currentTime, currentUser);
                }
                AddEqpHist(transactionHelper, saveData.EqpType, saveData.EqpModel, saveData.EqpId, saveData.EqpId, currentTime, currentUser);
            });
            return transactionHelper.RunTransaction();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="batchSaveData"></param>
        /// <param name="currentUser"></param>
        /// <returns></returns>
        public int SaveBatchEqpLockInfo(EqpFuncManagerBatchSaveDto batchSaveData, string currentUser)
        {
            //当前时间
            var currentTime = DateTime.Now;
            List<string> updSetEqpIds = null;
            List<string> delSetEqpIds = null;
            List<string> addSetEqpIds = null;
            //查询开关历史设备记录
            var historySetEqpIds = GetSetEqpIds(batchSaveData.SwitchId);
            if (!historySetEqpIds.Any())
            {
                addSetEqpIds = batchSaveData.EqpIds;
            }
            else
            {
                //需要更新的设备
                updSetEqpIds = batchSaveData.EqpIds.Where(w => historySetEqpIds.Any(a => a == w)).ToList();
                //需要删除的设备
                delSetEqpIds = historySetEqpIds.Where(w => !batchSaveData.EqpIds.Any(a => a == w)).ToList();
                //需要新增的设备
                addSetEqpIds = batchSaveData.EqpIds.Where(w => !historySetEqpIds.Any(a => a == w)).ToList();
            }

            TransactionHelper transactionHelper = new TransactionHelper();
            if (updSetEqpIds != null&&updSetEqpIds.Count>0)
            {
                //更新设备开关设置
                updSetEqpIds.ForEach(u =>
                {
                    UpdEqpFuncManager(transactionHelper, batchSaveData.EqpType, batchSaveData.EqpModel, u, batchSaveData.SwitchId, batchSaveData.SwitchValue, currentTime, currentUser);
                    AddEqpHist(transactionHelper, batchSaveData.EqpType, batchSaveData.EqpModel, u, u, currentTime, currentUser);
                });
            }

            if (delSetEqpIds != null && delSetEqpIds.Count > 0)
            {
                //删除设备开关设置
                delSetEqpIds.ForEach(d =>
                {
                    DelEqpFuncManager(transactionHelper, d, batchSaveData.SwitchId);
                    AddEqpHist(transactionHelper, batchSaveData.EqpType, batchSaveData.EqpModel, d, d, currentTime, currentUser);
                });
            }

            if (addSetEqpIds != null && addSetEqpIds.Count > 0)
            {

                //新增设备开关设置
                addSetEqpIds.ForEach(a =>
                {
                    AddEqpFuncManager(transactionHelper, batchSaveData.EqpType, batchSaveData.EqpModel, a, batchSaveData.SwitchId, batchSaveData.SwitchValue, currentTime, currentUser);
                    AddEqpHist(transactionHelper, batchSaveData.EqpType, batchSaveData.EqpModel, a, a, currentTime, currentUser);
                });
            }

            
            return transactionHelper.RunTransaction();
        }

        /// <summary>
        /// 新增设备锁机
        /// </summary>
        /// <param name="transactionHelper"></param>
        /// <param name="eqpType"></param>
        /// <param name="eqpModel"></param>
        /// <param name="eqpId"></param>
        /// <param name="switchId"></param>
        /// <param name="switchValue"></param>
        /// <param name="currentTime"></param>
        /// <param name="currentUser"></param>
        private void AddEqpFuncManager(
            TransactionHelper transactionHelper,
            string eqpType,
            string eqpModel,
            string eqpId,
            string switchId,
            string switchValue,
            DateTime currentTime,
            string currentUser)
        {
            //新增设备开关设置
            var insertParam = new List<(string, object)>();
            insertParam.Add(("EQP_ID", eqpId));
            insertParam.Add(("MODEL_ID", eqpModel));
            insertParam.Add(("EQP_TYPE", eqpType));
            insertParam.Add(("SWITCH_ID",switchId));
            insertParam.Add(("SWITCH_VAL", switchValue));
            insertParam.Add(("CREATE_TIME", currentTime));
            insertParam.Add(("CREATE_USER", currentUser));
            insertParam.Add(("EVENT_KEY", CommonConst.OperateAction.Insert));
            insertParam.Add(("EVENT_USER", currentUser));
            insertParam.Add(("EVENT_TIME", currentTime));
            var sql = tnt.GetBean(_settings.ConnStr.DataBase.Key).GetSpliceInsertSql("EQP_FUNC_MANAGER", insertParam.ToArray());
            transactionHelper.AddSqlTrans(_settings.ConnStr.DataBase.Key, sql, insertParam.ToArray());
        }

        /// <summary>
        /// 更新设备锁机
        /// </summary>
        /// <param name="transactionHelper"></param>
        /// <param name="eqpType"></param>
        /// <param name="eqpModel"></param>
        /// <param name="eqpId"></param>
        /// <param name="switchId"></param>
        /// <param name="switchValue"></param>
        /// <param name="currentTime"></param>
        /// <param name="currentUser"></param>
        private void UpdEqpFuncManager(
            TransactionHelper transactionHelper,
            string eqpType,
            string eqpModel,
            string eqpId,
            string switchId,
            string switchValue,
            DateTime currentTime,
            string currentUser)
        {
            //修改条件
            var vWhere = new List<(string, object)>();
            vWhere.Add(("EQP_ID", eqpId));
            vWhere.Add(("SWITCH_ID", switchId));
            //修改
            var updParam = new Dictionary<string, object>();
            updParam.Add("SWITCH_VAL", switchValue);
            updParam.Add("EQP_TYPE", eqpType);
            updParam.Add("MODEL_ID", eqpModel);
            updParam.Add("UPDATE_TIME", currentTime);
            updParam.Add("UPDATE_USER", currentUser);
            updParam.Add("EVENT_KEY", CommonConst.OperateAction.Update);
            updParam.Add("EVENT_USER", currentUser);
            updParam.Add("EVENT_TIME", currentTime);
            var sql = tnt.GetBean(_settings.ConnStr.DataBase.Key).GetSpliceUpdateSql("EQP_FUNC_MANAGER", updParam, TntUtility.getEqualPar(vWhere.ToArray()));
            transactionHelper.AddSqlTrans(_settings.ConnStr.DataBase.Key, sql, updParam.Select(a => ValueTuple.Create(a.Key, a.Value)).Concat(vWhere.Select(b => ValueTuple.Create(b.Item1, b.Item2))).ToArray());
        }

        /// <summary>
        /// 删除设备锁机
        /// </summary>
        /// <param name="transactionHelper"></param>
        /// <param name="eqpId"></param>
        /// <param name="switchId"></param>
        private void DelEqpFuncManager(
            TransactionHelper transactionHelper,
            string eqpId,
            string switchId)
        {
            //修改条件
            var vWhere = new ValueTuple<string, object>[] { ("EQP_ID", eqpId), ("SWITCH_ID", switchId) };
            var sql = tnt.GetBean(_settings.ConnStr.DataBase.Key).GetSpliceDeleteSql("EQP_FUNC_MANAGER", TntUtility.getEqualPar(vWhere));
            transactionHelper.AddSqlTrans(_settings.ConnStr.DataBase.Key, sql, vWhere);
        }

        /// <summary>
        /// 新增设备历史
        /// </summary>
        /// <param name="transactionHelper"></param>
        /// <param name="eqpType"></param>
        /// <param name="eqpModel"></param>
        /// <param name="eqpId"></param>
        /// <param name="eqpObjId"></param>
        /// <param name="currentTime"></param>
        /// <param name="currentUser"></param>
        public void AddEqpHist(
            TransactionHelper transactionHelper,
            string eqpType,
            string eqpModel,
            string eqpId,
            string eqpObjId,
            DateTime currentTime,
            string currentUser)
        {
            var insertEqpHistParam = new List<(string, object)>();
            insertEqpHistParam.Add(("TIME_KEY", TimeUtil.GetNowDateTime_20()));
            insertEqpHistParam.Add(("GUID", Guid.NewGuid()));
            insertEqpHistParam.Add(("EQP_ID", eqpId));
            insertEqpHistParam.Add(("EQP_OBJ_ID", eqpObjId));
            insertEqpHistParam.Add(("MODEL_ID", eqpModel));
            insertEqpHistParam.Add(("EQP_TYPE", eqpType));
            insertEqpHistParam.Add(("EVENT_NAME", "UPDATE_MDC"));
            insertEqpHistParam.Add(("EVENT_TIME", currentTime));
            insertEqpHistParam.Add(("STATE_CODE", "0"));
            var sql = tnt.GetBean(_settings.ConnStr.DataBase.Key).GetSpliceInsertSql("EQP_HIST", insertEqpHistParam.ToArray());
            transactionHelper.AddSqlTrans(_settings.ConnStr.DataBase.Key, sql, insertEqpHistParam.ToArray());
        }


        /// <summary>
        /// 查询已设置指定开关的设备
        /// </summary>
        /// <param name="switchId"></param>
        /// <returns></returns>
        public List<string> GetSetEqpIds(string switchId)
        {
            return _dataCenter.QueryDataTable("GetSetEqpIds", _dataCenter.GetDefaultVer(),("SWITCH_ID",switchId)).ToList<Eqp>().Select(s => s.EQP_ID).ToList();
        }

        /// <summary>
        /// 删除设备开关设置
        /// </summary>
        /// <param name="eqpId"></param>
        public int DeleteEqpFuncManager(string eqpId)
        {
            TransactionHelper transactionHelper = new TransactionHelper();
            //修改条件
            var vWhere = new ValueTuple<string, object>[] { ("EQP_ID", eqpId)};
            var sql = tnt.GetBean(_settings.ConnStr.DataBase.Key).GetSpliceDeleteSql("EQP_FUNC_MANAGER", TntUtility.getEqualPar(vWhere));
            transactionHelper.AddSqlTrans(_settings.ConnStr.DataBase.Key, sql, vWhere);
            return transactionHelper.RunTransaction();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="dt"></param>
        /// <returns></returns>
        public List<T> GetList<T>(DataTable dt) where T : new()
        {
            return dt.ToList<T>();
        }

        #endregion

        #region WebQuery管理

        /// <summary>
        /// 获取WebQuery列表
        /// </summary>
        /// <returns></returns>
        public DataTable GetWebQueryList()
        {

            return _dataCenter.QueryDataTable("GetWebQueryList", _dataCenter.GetDefaultVer());
        }

        /// <summary>
        /// 获取指定QueryId和版本的查询语句
        /// </summary>
        /// <param name="QueryID"></param>
        /// <param name="Version"></param>
        /// <returns></returns>
        public DataTable GetWebQuery(string QueryID, string Version)
        {
            return _dataCenter.QueryDataTable("GetWebQuery", _dataCenter.GetDefaultVer(), ("QUERY_ID", QueryID), ("VERSION", Version));
        }

        /// <summary>
        /// 删除WebQuery
        /// </summary>
        /// <param name="QueryID"></param>
        /// <param name="Version"></param>
        /// <returns></returns>
        public DataTable DelWebQuery(string QueryID, string Version)
        {
            return _dataCenter.QueryDataTable("DelWebQuery", _dataCenter.GetDefaultVer(), ("QUERY_ID", QueryID), ("VERSION", Version));
        }

        /// <summary>
        /// 更新WebQuery
        /// </summary>
        /// <param name="QueryID"></param>
        /// <param name="QueryStr"></param>
        /// <returns></returns>
        public DataTable UpDateWebQ(string QueryID, string QueryStr)
        {
            return _dataCenter.QueryDataTable("UpDateWebQ", _dataCenter.GetDefaultVer(), ("QUERY_STR", QueryStr), ("QUERY_ID", QueryID));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="QueryId"></param>
        /// <returns></returns>
        public DataTable GetWebQueryListByQueryId(string QueryId)
        {
            return _dataCenter.QueryDataTable("GetWebQueryListByQueryId", _dataCenter.GetDefaultVer(), ("QUERY_ID", QueryId),  ("SQL_TYPE", _settings.ConnStr.DataBase.Type.ToString()));
        }
        #endregion

        #region 新重复报警锁机审核
        /// <summary>
        /// 获取ALARM_SPEC数据
        /// </summary>
        /// <param name="modelId"></param>
        /// <param name="alarmId"></param>
        /// <param name="alarmText"></param>
        /// <param name="start"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public Dictionary<string,object> getInfoFromAlarmSpec( string modelId, string alarmId, string alarmText, int start, int pageSize)
        {
            Dictionary<string, object> dic = new Dictionary<string, object>
            {
                       { "IsOk", false },
                       { "Data", "" },
                       { "Total", "" },
                       { "Msg", "" }
            };
            try
            {
                var replay = _dataCenter.QueryDataTable("GetAlarmSpec", "V200_0005", ("MODEL_ID", modelId), ("ALARM_ID", alarmId), ("ALARM_TEXT", alarmText)).ToList<AlarmSpec>();
                dic["IsOk"] = true;
                dic["Data"] = replay.OrderByDescending(o => o.ALARM_ID).Skip(start).Take(pageSize);
                dic["Total"] = replay.Count;
            }
            catch(Exception e) 
            {
                 dic["Msg"] = e;
            }
            return dic;
        }
        /// <summary>
        /// 获取ALARM_LOCK_CONFIG列表信息
        /// </summary>
        /// <param name="modelId"></param>
        /// <param name="alarmId"></param>
        /// <param name="alarmText"></param>
        /// <param name="approveState"></param>
        /// <param name="start"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public Dictionary<string, object> GetInfoAlarmLockconfig(string modelId, string alarmId, string alarmText, string approveState, int start, int pageSize)
        {
            Dictionary<string, object> dic = new Dictionary<string, object>
            {
                       { "IsOk", false },
                       { "Data", "" },
                       { "Total", "" },
                       { "Msg", "" }
            };
            try
            {
                var replay = _dataCenter.QueryDataTable("GetAlarmLockConfig", "V200_0001", 
                    ("MODEL_ID", modelId), 
                    ("ALARM_ID", alarmId), 
                    ("ALARM_TEXT", alarmText),
                    ("APPROVE_STATE", approveState)).ToList<AlarmLockConfig>();
                dic["IsOk"] = true;
                dic["Data"] = replay.OrderByDescending(o => o.ALARM_ID).Skip(start).Take(pageSize);
                dic["Total"] = replay.Count;
            }
            catch (Exception e)
            {
                dic["Msg"] = e;
            }
            return dic;
        }
        /// <summary>
        /// 创建重复报警审核信息
        /// </summary>
        /// <param name="param"></param>
        /// <param name="user"></param>
        /// <returns></returns>
        public Dictionary<string, object> InsertInfoFromAlarmLockconfig(AlarmLockConfig param,string user)
        {
            Dictionary<string, object> dic = new Dictionary<string, object>
            {
                       { "IsOk", false },
                       { "Msg", "" }
            };
            try
            {
                var old = _dataCenter.QueryDataTable("GetAlarmLockConfig", "V200_0002", 
                    ("MODEL_ID", param.MODEL_ID), 
                    ("ALARM_ID", param.ALARM_ID))?.ToList<AlarmLockConfig>();
                //若版本存在做加1操作
                if (null != old && old.Count>0)
                {
                    int alarmVer = int.Parse(old[0].ALARM_VER);
                    param.ALARM_VER = (alarmVer + 1 + "").PadLeft(4, '0');
                }
                else
                {
                    param.ALARM_VER = "0001";
                }
                
                TransactionHelper th = new TransactionHelper();
                if (old.Count > 0 &&(old[0].APPROVE_STATE != "Y" || old[0].APPROVE_STATE != "N"))
                {
                    old[0].REMARK = "新增版本，未审核通过版本自动锁定";
                    old[0].APPROVE_STATE = "N";
                    old[0].EDIT_USER = user;
                    old[0].EDIT_TIME = DateTime.Now;
                    th.AddUpdateTrans(old[0]);
                }
                param.EDIT_TIME = DateTime.Now;
                param.EDIT_USER = user;
                th.AddInsertTrans(param);
                int result = th.RunTransaction();
                if (result >= 1)
                {
                    dic["IsOk"] = true;
                }
            }
            catch (Exception e)
            {
                dic["Msg"] = e;
            }
            return dic;
        }
        /// <summary>
        /// 获取详细信息
        /// </summary>
        /// <param name="modelId"></param>
        /// <param name="alarmId"></param>
        /// <param name="eqpId"></param>
        /// <param name="alarmVer"></param>
        /// <returns></returns>
        public Dictionary<string, object> GetAllInfoAlarmLockconfig(string modelId, string alarmId, string eqpId, string alarmVer)
        {
            Dictionary<string, object> dic = new Dictionary<string, object>
            {
                       { "IsOk", false },
                       { "Data", "" },
                       { "Msg", "" }
            };
            try
            {
                var data = tnt.Select<AlarmLockConfig>(("MODEL_ID", modelId), ("ALARM_ID", alarmId), ("EQP_ID", eqpId), ("ALARM_VER", alarmVer));
                dic["Data"] = data[0];
                dic["IsOk"] = true;
            }
            catch (Exception e)
            {
                dic["Msg"] = e;
            }
            return dic;
        }
        /// <summary>
        /// 审核/锁定相关数据
        /// </summary>
        /// <param name="param"></param>
        /// <param name="user"></param>
        /// <returns></returns>
        public Dictionary<string, object> UpdataAlarmLockconfig(AlarmLockConfig param, string user)
        {
            Dictionary<string, object> dic = new Dictionary<string, object>
            {
                       { "IsOk", false },
                       { "Msg", "" }
            };
            try
            {
                var currentData = tnt.Select<AlarmLockConfig>(("MODEL_ID", param.MODEL_ID), ("ALARM_ID", param.ALARM_ID), ("EQP_ID", param.EQP_ID), ("ALARM_VER", param.ALARM_VER));
                if (currentData[0].APPROVE_STATE != param.APPROVE_STATE)
                {
                    dic["Msg"] = "当前状态已过期，请刷新界面!";
                    return dic;
                }
              
                if (!param.IsLock)
                {
                    if (param.APPROVE_STATE == CommonConst.EWI_STATE.A)
                    {
                        param.APPROVE_STATE = CommonConst.EWI_STATE.O1;
                    }
                    else if (param.APPROVE_STATE == CommonConst.EWI_STATE.O1)
                    {
                        param.APPROVE_STATE = CommonConst.EWI_STATE.Y;
                    }
                }
                else
                {
                    param.APPROVE_STATE = CommonConst.EWI_STATE.N;
                }
                List<ApproveConfig> list;
                if(param.APPROVE_STATE == CommonConst.EWI_STATE.N)
                {
                     list = tnt.Select<ApproveConfig>
                      (("EQP_TYPE", param.EQP_TYPE),
                      ("MODEL_ID", param.MODEL_ID),
                      ("FAC_ID", param.FAC_ID),
                      //("APPROVE_STATE", waferEwi.EWI_STATE),
                      ("APPROVE_TYPE", "AlarmRepeat"));
                }
                else
                {
                     list = tnt.Select<ApproveConfig>
                     (("EQP_TYPE", param.EQP_TYPE),
                     ("MODEL_ID", param.MODEL_ID),
                     ("FAC_ID", param.FAC_ID),
                     ("APPROVE_STATE", param.APPROVE_STATE),
                     ("APPROVE_TYPE", "AlarmRepeat"));
                }
                bool res=false;
                if (list.Count > 0)
                {
                    for (var i = 0; i < list.Count; i++)
                    {
                        res = list[i].USERS.Contains(user);
                        if (res)
                        {
                            break;
                        }
                    }
                }
                if (res) { 
                    TransactionHelper th = new TransactionHelper();
                    //修改条件
                    var vWhere = new List<(string, object)>();
                    vWhere.Add(("MODEL_ID", param.MODEL_ID));
                    vWhere.Add(("ALARM_ID", param.ALARM_ID));
                    vWhere.Add(("EQP_ID", param.EQP_ID));
                    vWhere.Add(("ALARM_VER", param.ALARM_VER));
                   
                    //修改
                    var updParam = new Dictionary<string, object>();
                    updParam.Add("REMARK", param.REMARK);
                    updParam.Add("APPROVE_STATE", param.APPROVE_STATE);
                    updParam.Add("EDIT_USER", user);
                    updParam.Add("EDIT_TIME", DateTime.Now);
                    if (currentData[0].APPROVE_STATE == CommonConst.EWI_STATE.A)
                    {
                        updParam.Add("FIRST_AUDIT_USER", user);
                        updParam.Add("FIRST_AUDIT_TIME", DateTime.Now);
                    }
                    else if (currentData[0].APPROVE_STATE== CommonConst.EWI_STATE.O1)
                    {
                        updParam.Add("SECOND_AUDIT_USER", user);
                        updParam.Add("SECOND_AUDIT_TIME", DateTime.Now);
                    }
                    var sql = tnt.GetBean(_settings.ConnStr.DataBase.Key).GetSpliceUpdateSql("ALARM_LOCK_CONFIG", updParam, TntUtility.getEqualPar(vWhere.ToArray()));
                    th.AddSqlTrans(_settings.ConnStr.DataBase.Key, sql, updParam.Select(a => ValueTuple.Create(a.Key, a.Value)).Concat(vWhere.Select(b => ValueTuple.Create(b.Item1, b.Item2))).ToArray());
                    int result = th.RunTransaction();
                    if (result == 1)
                    {
                        dic["IsOk"] = true;
                    }
                }

            }
            catch (Exception e)
            {
                dic["Msg"] = e;
            }
            return dic;
        }
        /// <summary>
        /// 删除重复报警锁机信息
        /// </summary>
        /// <param name="param"></param>
        /// <param name="user"></param>
        /// <returns></returns>
        public Dictionary<string, object> DeleteAlarmLockconfig(AlarmLockConfig param, string user)
        {
            Dictionary<string, object> dic = new Dictionary<string, object>
            {
                       { "IsOk", false },
                       { "Msg", false }
            };
           var list = tnt.Select<ApproveConfig>
                     (("EQP_TYPE", param.EQP_TYPE),
                     ("MODEL_ID", param.MODEL_ID),
                     ("FAC_ID", param.FAC_ID),
                     //("APPROVE_STATE", waferEwi.EWI_STATE),
                     ("APPROVE_TYPE", "AlarmRepeat"));
            bool res = false;
            if (list.Count > 0)
            {
                for (var i = 0; i < list.Count; i++)
                {
                    res = list[i].USERS.Contains(user);
                    if (res)
                    {
                        break;
                    }
                }
            }
            dic["IsOk"] = res;
            if (res)
            {
                bool result = tnt.Del<AlarmLockConfig>(("ALARM_ID", param.ALARM_ID), ("MODEL_ID", param.MODEL_ID), ("EQP_ID", param.EQP_ID), ("ALARM_VER", param.ALARM_VER));
                dic["Msg"] = result;
            }

            return dic;
        }
        #endregion
        }
}
