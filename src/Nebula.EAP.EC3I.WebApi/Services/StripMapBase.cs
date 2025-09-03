using Microsoft.Extensions.Options;
using Nebula.EAP.EC3I.WebApi.Models;
using Nebula.EAP.EC3I.WebApi.Models._ViewEntities;
using Nebula.EAP.EC3I.WebApi.Utilities;
using Nebula.Next.Common.Model;
using Nebula.Next.Utilities;
using NPOI.OpenXml4Net.OPC.Internal;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Xml;
using TNT.Engine;
using TNT.Engine.Utilities;
using TNT.Engine.WebQuery;

namespace Nebula.EAP.EC3I.WebApi.Services
{
    /// <summary>
    /// StripMap 基础服务类
    /// </summary>
    public class StripMapBase
    {
        /// <summary>
        /// 
        /// </summary>
        protected WebQueryCenter _dataCenter;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="dataCenter"></param>
        public StripMapBase(WebQueryCenter dataCenter)
        {
            _dataCenter = dataCenter;
        }

        #region StripMapModifyRecords strip履历
        /// <summary>
        /// 查询设备工站
        /// </summary>
        /// <returns></returns>
        public DataTable GetEQPTypeList()
        {
            return _dataCenter.QueryDataTable("GetEqpType", _dataCenter.GetDefaultVer());
        }
        /// <summary>
        /// 根据设备工站获取设备型号
        /// </summary>
        /// <param name="eqpType"></param>
        /// <returns></returns>
        public DataTable GetEqpModelID(string eqpType)
        {
            return _dataCenter.QueryDataTable("GetEqpModelID", _dataCenter.GetDefaultVer(), ("EQP_TYPE", eqpType));
        }
        /// <summary>
        /// 根据设备型号和设备工站获取设备
        /// </summary>
        /// <param name="eqpType"></param>
        /// <param name="modelId"></param>
        /// <returns></returns>
        public DataTable GetEQPIDListByModel(string eqpType, string modelId)
        {
            return _dataCenter.QueryDataTable("GetEqpIDList", _dataCenter.GetDefaultVer(), ("EQP_TYPE", eqpType), ("MODEL_ID", modelId));
        }
        /// <summary>
        /// 查询枚举表中对应的数据
        /// </summary>
        /// <param name="enumId"></param>
        /// <param name="defaultFlag"></param>
        /// <returns></returns>
        internal DataTable GetStripMapEnumDef(string enumId, string defaultFlag)
        {
            return _dataCenter.QueryDataTable("GetStripMapEapEnumdef", _dataCenter.GetDefaultVer(), ("ENUM_ID", enumId), ("DEFAULT_FLAG", defaultFlag));
        }
        /// <summary>
        /// 获取自定义的代码的颜色
        /// </summary>
        /// <returns></returns>
        internal DataTable GetCustDefectCodeColors()
        {
            return _dataCenter.QueryDataTable("GetCustDefectCodeColor", "V200_0006");
        }

        internal DataTable GetCustDefectCodeColors(string modelId)
        {
            return _dataCenter.QueryDataTable("GetCustDefectCodeColor", "V200_0007", ("MODEL_ID", modelId));
        }
        #endregion


        #region StripMapEditByLot
        //internal DataTable GetCustDefectCodeColors()
        /// <summary>
        /// Get Strip Eqp Info
        /// </summary>
        /// <param name="lotId"></param>
        /// <returns></returns>
        public DataTable GetStripEqpInfo(string lotId)
        {
            return _dataCenter.QueryDataTable("GetStripEqpInfo", _dataCenter.GetDefaultVer(), ("LOT_ID", lotId));
        }

        /// <summary>
        /// 为适配ORACLE数据库 使用TNT自带的事务
        /// </summary>
        /// <param name="stripMapList"></param>
        /// <returns></returns>
        public int UpdateStripEventStripOut(List<StripMap> stripMapList)
        {
            var tansactionHelper = new TransactionHelper();
            stripMapList.ForEach(item =>
            {
                //将数据更新到STRIP_MAP_HIST表中
                var stripMapHist = new StripMapHist();
                var stripMap = tnt.Select<StripMap>(("STRIP_ID", item.STRIP_ID)).FirstOrDefault();
                if (stripMap != null)
                {
                    stripMapHist.TIME_KEY = TimeUtil.GetNowDateTime_20();
                    stripMapHist.STRIP_ID = item.STRIP_ID;
                    stripMapHist.EQP_ID = item.EQP_ID;
                    stripMapHist.ORIG_LOCATION = stripMap.ORIG_LOCATION;
                    stripMapHist.ROWS = stripMap.ROWS;
                    stripMapHist.COLUMNS = stripMap.COLUMNS;
                    stripMapHist.BLOCK = stripMap.BLOCK;
                    stripMapHist.CELL_STATES = stripMap.CELL_STATES;
                    stripMapHist.CELL_GRADES = stripMap.CELL_GRADES;
                    stripMapHist.EVENT_USER = item.EVENT_USER;
                    stripMapHist.EVENT_NAME = item.EVENT_NAME;
                    stripMapHist.EVENT_TIME = DateTime.Now;
                    stripMapHist.CURR_PASS = item.CURR_PASS;
                    stripMapHist.TOTAL_PASS = item.TOTAL_PASS;

                    tansactionHelper.AddInsertTrans<StripMapHist>(stripMapHist);
                }
                

                //将数据更新到STRIP_HIST表中
                var stripHist = new StripHist();
                StripEqp strip = _dataCenter.QueryDataTable("GetStripInfoByStripId",_dataCenter.GetDefaultVer(),("STRIP_ID", item.STRIP_ID)).ToList<StripEqp>().FirstOrDefault();
                if (strip != null)
                {
                    stripHist.TIME_KEY = TimeUtil.GetNowDateTime_20();
                    stripHist.STRIP_ID = strip.STRIP_ID;
                    stripHist.LOT_ID = strip.LOT_ID;
                    stripHist.EQP_ID = item.EQP_ID;
                    stripHist.GOOD_QTY = item.GOOD_QTY;
                    stripHist.REJECT_QTY = item.REJECT_QTY;
                    stripHist.DUMMY_QTY = item.DUMMY_QTY;
                    stripHist.X_OUT_QTY = item.X_OUT_QTY;
                    stripHist.CURR_PASS = item.CURR_PASS;
                    stripHist.TOTAL_PASS = item.TOTAL_PASS;
                    stripHist.EVENT_USER = item.EVENT_USER;
                    stripHist.EVENT_NAME = item.EVENT_NAME;
                    stripHist.EVENT_TIME = DateTime.Now;
                    stripHist.FILE_NAME = strip.FILE_NAME;
                    stripHist.RECIPE_ID = strip.RECIPE_ID;
                    stripHist.WORK_STATION = strip.WORK_STATION;
                    stripHist.PLASMA_COUNT_FC = strip.PLASMA_COUNT_FC;
                    stripHist.PLASMA_COUNT_WB = strip.PLASMA_COUNT_WB;

                    tansactionHelper.AddInsertTrans<StripHist>(stripHist);
                }
                

                //更新STRIP_MAP表中的数据
                var updtaeStripMap = new StripMap();
                StripMap rowStripMap = tnt.Select<StripMap>(("STRIP_ID", item.STRIP_ID)).FirstOrDefault();
                if (rowStripMap != null)
                {
                    updtaeStripMap.EQP_ID = item.EQP_ID;
                    updtaeStripMap.EVENT_USER = item.EVENT_USER;
                    updtaeStripMap.EVENT_NAME = item.EVENT_NAME;
                    updtaeStripMap.EVENT_TIME = DateTime.Now;
                    updtaeStripMap.CURR_PASS = item.CURR_PASS;
                    updtaeStripMap.TOTAL_PASS = item.TOTAL_PASS;
                    updtaeStripMap.STRIP_ID = item.STRIP_ID;
                    updtaeStripMap.CELL_GRADES = rowStripMap.CELL_GRADES;
                    updtaeStripMap.CELL_STATES = rowStripMap.CELL_STATES;
                    updtaeStripMap.FILE_NAME = rowStripMap.FILE_NAME;
                    updtaeStripMap.ROWS = rowStripMap.ROWS;
                    updtaeStripMap.COLUMNS = rowStripMap.COLUMNS;
                    updtaeStripMap.BLOCK = rowStripMap.BLOCK;
                    updtaeStripMap.ORIG_LOCATION = rowStripMap.ORIG_LOCATION;

                    tansactionHelper.AddUpdateTrans<StripMap>(updtaeStripMap);

                }

                //更新STRIP表中的数据
                var updateStrip = new Strip();
                updateStrip.EQP_ID = item.EQP_ID;
                updateStrip.LOT_ID = item.LOT_ID;
                updateStrip.STRIP_ID = item.STRIP_ID;
                updateStrip.GOOD_QTY = item.GOOD_QTY;
                updateStrip.REJECT_QTY = item.REJECT_QTY;
                updateStrip.DUMMY_QTY = item.DUMMY_QTY;
                updateStrip.X_OUT_QTY = item.X_OUT_QTY;
                updateStrip.CURR_PASS = item.CURR_PASS;
                updateStrip.TOTAL_PASS = item.TOTAL_PASS;
                updateStrip.EVENT_USER = item.EVENT_USER;
                updateStrip.EVENT_NAME = item.EVENT_NAME;
                updateStrip.EVENT_TIME = DateTime.Now;

                tansactionHelper.AddUpdateTrans(updateStrip);
            });
            return tansactionHelper.RunTransaction();
        }
        /// <summary>
        /// 执行Query语句方法
        /// </summary>
        /// <param name="queryId"></param>
        /// <param name="ver"></param>
        /// <param name="vtPar"></param>
        /// <returns></returns>
        public int QueryExecute(string queryId, string ver, params ValueTuple<string, object>[] vtPar)
        {
            return _dataCenter.QueryExecute(queryId, ver, vtPar);
        }

        /// <summary>
        /// 根据批次号获取STRIP、STRIP_MAP、EQP表中对应的信息
        /// </summary>
        /// <param name="lotId"></param>
        /// <returns></returns>
        public DataTable GetStripMapByLot(string lotId)
        {
            return _dataCenter.QueryDataTable("GetStripMapByLot", _dataCenter.GetDefaultVer(), ("LOT_ID", lotId));
        }
        /// <summary>
        /// 查询MesLot信息
        /// </summary>
        /// <param name="lotId"></param>
        /// <returns></returns>
        public DataTable GetMesLotInfo(string lotId)
        {
            return _dataCenter.QueryDataTable("GetMesLotInfo", _dataCenter.GetDefaultVer(), ("LOT_ID", lotId.Split('.')[0]));
        }

        #endregion

        #region StripMapLotMerget strip批次变更
        /// <summary>
        /// 根据批次编号获取基板信息
        /// </summary>
        /// <param name="lotId"></param>
        /// <returns></returns>
        public DataTable GetStrip(string lotId)
        {
            return _dataCenter.QueryDataTable("GetStripList", "V200_0001", ("LOT_ID", lotId));
        }

        /// <summary>
        /// 单条变更
        /// </summary>
        /// <param name="time_key"></param>
        /// <param name="fromLotId"></param>
        /// <param name="stripId"></param>
        /// <param name="toLotId"></param>
        /// <param name="eventUser"></param>
        /// <param name="eventName"></param>
        /// <param name="eventTime"></param>
        /// <returns></returns>
        public int StripLotMerge(string time_key, string fromLotId, string stripId, string toLotId, string eventUser, string eventName, DateTime eventTime)
        {
            var strip = tnt.Select<Strip>(("STRIP_ID", stripId)).FirstOrDefault();

            Dictionary<string, object> dicContent = new Dictionary<string, object>();
            dicContent.Add("LOT_ID", toLotId);
            dicContent.Add("EVENT_USER", eventUser);
            dicContent.Add("EVENT_NAME", eventName);
            dicContent.Add("EVENT_TIME", eventTime);

            TransactionHelper trans = new TransactionHelper();
            int count = 0;
            if (strip != null)
            {
                StripHist hist = new StripHist()
                {
                    TIME_KEY = time_key,
                    STRIP_ID = strip.STRIP_ID,
                    LOT_ID = toLotId,
                    EQP_ID = strip.EQP_ID,
                    DUMMY_QTY = strip.DUMMY_QTY,
                    GOOD_QTY = strip.GOOD_QTY,
                    REJECT_QTY = strip.REJECT_QTY,
                    X_OUT_QTY = strip.X_OUT_QTY,
                    EVENT_USER = eventUser,
                    EVENT_NAME = eventName,
                    EVENT_TIME = eventTime,
                    CURR_PASS = strip.CURR_PASS,
                    TOTAL_PASS = strip.TOTAL_PASS,
                    FILE_NAME = strip.FILE_NAME,
                    EVENT_DESC = "",
                };
                trans.AddInsertTrans<StripHist>(hist);

                strip.LOT_ID = toLotId;
                strip.EVENT_NAME = eventName;
                strip.EVENT_TIME = eventTime;
                strip.EVENT_USER = eventUser;
                trans.AddUpdateTrans<Strip>(strip);
                count = trans.RunTransaction();
            }
            else
            {
                return 0;
            }
            return count;

        }
        /// <summary>
        /// 全部变更
        /// </summary>
        /// <param name="time_key"></param>
        /// <param name="fromLotId"></param>
        /// <param name="toLotId"></param>
        /// <param name="eventUser"></param>
        /// <param name="eventName"></param>
        /// <param name="eventTime"></param>
        /// <returns></returns>
        public int StripLotMergeAll(string time_key, string fromLotId, string toLotId, string eventUser, string eventName, DateTime eventTime)
        {
            var stripRow = tnt.Select<Strip>(("LOT_ID", fromLotId));
            int count;

            TransactionHelper trans = new TransactionHelper();

            if (stripRow != null)
            {
                foreach (Strip strip in stripRow)
                {
                    StripHist hist = new StripHist()
                    {
                        TIME_KEY = time_key,
                        STRIP_ID = strip.STRIP_ID,
                        LOT_ID = toLotId,
                        EQP_ID = strip.EQP_ID,
                        DUMMY_QTY = strip.DUMMY_QTY,
                        GOOD_QTY = strip.GOOD_QTY,
                        REJECT_QTY = strip.REJECT_QTY,
                        X_OUT_QTY = strip.X_OUT_QTY,
                        EVENT_USER = eventUser,
                        EVENT_NAME = eventName,
                        EVENT_TIME = eventTime,
                        CURR_PASS = strip.CURR_PASS,
                        TOTAL_PASS = strip.TOTAL_PASS,
                        FILE_NAME = strip.FILE_NAME,
                        EVENT_DESC = "",
                    };
                    trans.AddInsertTrans<StripHist>(hist);
                }
                foreach (Strip strip in stripRow)
                {
                    Strip data = new Strip()
                    {
                        TIME_KEY = time_key,
                        STRIP_ID = strip.STRIP_ID,
                        LOT_ID = toLotId,
                        EQP_ID = strip.EQP_ID,
                        DUMMY_QTY = strip.DUMMY_QTY,
                        GOOD_QTY = strip.GOOD_QTY,
                        REJECT_QTY = strip.REJECT_QTY,
                        X_OUT_QTY = strip.X_OUT_QTY,
                        EVENT_USER = eventUser,
                        EVENT_NAME = eventName,
                        EVENT_TIME = eventTime,
                        CURR_PASS = strip.CURR_PASS,
                        TOTAL_PASS = strip.TOTAL_PASS,
                        FILE_NAME = strip.FILE_NAME,
                    };
                    trans.AddUpdateTrans<Strip>(data);
                }
                count = trans.RunTransaction();
            }
            else
            {
                return 0;
            }

            return count;
        }
        #endregion

        #region StripMapGenerate
        /// <summary>
        /// 查询WEB_QUERY数据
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
        /// 判断执行query语句后 是否有数据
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
        /// stripMap生成功能
        /// </summary>
        /// <param name="stripMap"></param>
        /// <param name="timeKey"></param>
        /// <returns></returns>
        internal static int CreateStrip(StripMap stripMap, string timeKey)
        {
            TransactionHelper trans = new();
            Strip strip = new()
            {
                STRIP_ID = stripMap.STRIP_ID,
                LOT_ID = stripMap.LOT_ID,
                EQP_ID = stripMap.EQP_ID,
                DUMMY_QTY = (int)stripMap.DUMMY_QTY,
                GOOD_QTY = (int)stripMap.GOOD_QTY,
                REJECT_QTY = (int)stripMap.REJECT_QTY,
                X_OUT_QTY = (int)stripMap.X_OUT_QTY,
                EVENT_USER = stripMap.EVENT_USER,
                EVENT_NAME = stripMap.EVENT_NAME,
                EVENT_TIME = stripMap.EVENT_TIME,
                CURR_PASS = stripMap.CURR_PASS,
                TOTAL_PASS = stripMap.TOTAL_PASS,
            };
            trans.AddInsertTrans<Strip>(strip);

            StripHist stripHist = new()
            {
                TIME_KEY = timeKey,
                STRIP_ID = stripMap.STRIP_ID,
                LOT_ID = stripMap.LOT_ID,
                EQP_ID = stripMap.EQP_ID,
                DUMMY_QTY = (int)stripMap.DUMMY_QTY,
                GOOD_QTY = (int)stripMap.GOOD_QTY,
                REJECT_QTY = (int)stripMap.REJECT_QTY,
                X_OUT_QTY = (int)stripMap.X_OUT_QTY,
                EVENT_USER = stripMap.EVENT_USER,
                EVENT_NAME = stripMap.EVENT_NAME,
                EVENT_TIME = stripMap.EVENT_TIME,
                CURR_PASS = stripMap.CURR_PASS,
                TOTAL_PASS = stripMap.TOTAL_PASS,
            };
            trans.AddInsertTrans<StripHist>(stripHist);

            StripMap map = new()
            {
                STRIP_ID = stripMap.STRIP_ID,
                EQP_ID = stripMap.EQP_ID,
                ROWS = stripMap.ROWS,
                COLUMNS = stripMap.COLUMNS,
                BLOCK = stripMap.BLOCK,
                CELL_GRADES = stripMap.CELL_GRADES,
                EVENT_USER = stripMap.EVENT_USER,
                EVENT_NAME = stripMap.EVENT_NAME,
                EVENT_TIME = stripMap.EVENT_TIME,
                CURR_PASS = stripMap.CURR_PASS,
                TOTAL_PASS = stripMap.TOTAL_PASS,
            };
            trans.AddInsertTrans<StripMap>(map);

            StripMapHist mapHis = new StripMapHist()
            {
                GUID = Guid.NewGuid().ToString(),
                TIME_KEY = timeKey,
                STRIP_ID = stripMap.STRIP_ID,
                EQP_ID = stripMap.EQP_ID,
                ROWS = (int)stripMap.ROWS,
                COLUMNS = (int)stripMap.COLUMNS,
                BLOCK = (int)stripMap.BLOCK,
                CELL_GRADES = stripMap.CELL_GRADES,
                EVENT_USER = stripMap.EVENT_USER,
                EVENT_NAME = stripMap.EVENT_NAME,
                EVENT_TIME = stripMap.EVENT_TIME,
                CURR_PASS = stripMap.CURR_PASS,
                TOTAL_PASS = stripMap.TOTAL_PASS,
            };
            trans.AddInsertTrans<StripMapHist>(mapHis);

            return trans.RunTransaction();
        }
        /// <summary>
        /// strip生成页面 批量生成功能
        /// </summary>
        /// <param name="stripMap"></param>
        /// <returns></returns>
        public Dictionary<string,object> BatchGenerateStripMap(StripMapV stripMap)
        {
            Dictionary<string, object> dic = new Dictionary<string, object>
            {
                { CommonConst.ResultKey.IsOk,false},
                { CommonConst.ResultKey.Msg, "生成失败"}
            };

            TransactionHelper trans = new TransactionHelper();
            stripMap.stripIdList.ForEach(e =>
            {
                Strip strip = new()
                {
                    STRIP_ID = e,
                    LOT_ID = stripMap.LOT_ID,
                    EQP_ID = stripMap.EQP_ID,
                    DUMMY_QTY = stripMap.ROWS*stripMap.COLUMNS*stripMap.BLOCK,
                    GOOD_QTY = 0,
                    REJECT_QTY = 0,
                    X_OUT_QTY = 0,
                    EVENT_USER = stripMap.EVENT_USER,
                    EVENT_NAME = CommonConst.EVENT_NAME.StripCreate,
                    EVENT_TIME = TimeUtil.GetNowDateTime_DateTime(),
                    CURR_PASS = stripMap.CURR_PASS,
                    TOTAL_PASS = stripMap.TOTAL_PASS,
                };
                trans.AddInsertTrans<Strip>(strip);

                StripHist stripHist = new()
                {
                    TIME_KEY = TimeUtil.GetNowDateTime_20(),
                    STRIP_ID = e,
                    LOT_ID = stripMap.LOT_ID,
                    EQP_ID = stripMap.EQP_ID,
                    DUMMY_QTY = stripMap.ROWS * stripMap.COLUMNS * stripMap.BLOCK,
                    GOOD_QTY = 0,
                    REJECT_QTY = 0,
                    X_OUT_QTY = 0,
                    EVENT_USER = stripMap.EVENT_USER,
                    EVENT_NAME = CommonConst.EVENT_NAME.StripCreate,
                    EVENT_TIME = TimeUtil.GetNowDateTime_DateTime(),
                    CURR_PASS = stripMap.CURR_PASS,
                    TOTAL_PASS = stripMap.TOTAL_PASS,
                };
                trans.AddInsertTrans<StripHist>(stripHist);


                StripMap map = new StripMap()
                {
                    STRIP_ID = e,
                    EQP_ID = stripMap.EQP_ID,
                    ROWS = stripMap.ROWS,
                    COLUMNS = stripMap.COLUMNS,
                    BLOCK = stripMap.BLOCK,
                    CELL_GRADES = stripMap.CELL_GRADES,
                    EVENT_USER = stripMap.EVENT_USER,
                    EVENT_NAME = CommonConst.EVENT_NAME.StripCreate,
                    EVENT_TIME = TimeUtil.GetNowDateTime_DateTime(),
                    CURR_PASS = stripMap.CURR_PASS,
                    TOTAL_PASS = stripMap.TOTAL_PASS,
                };
                trans.AddInsertTrans<StripMap>(map);

                StripMapHist mapHis = new StripMapHist()
                {
                    GUID = Guid.NewGuid().ToString(),
                    TIME_KEY = TimeUtil.GetNowDateTime_20(),
                    STRIP_ID = e,
                    EQP_ID = stripMap.EQP_ID,
                    ROWS = stripMap.ROWS,  
                    COLUMNS = stripMap.COLUMNS,
                    BLOCK = stripMap.BLOCK,
                    CELL_GRADES = stripMap.CELL_GRADES,
                    EVENT_USER = stripMap.EVENT_USER,
                    EVENT_NAME = CommonConst.EVENT_NAME.StripCreate,
                    EVENT_TIME = TimeUtil.GetNowDateTime_DateTime(),
                    CURR_PASS = stripMap.CURR_PASS,
                    TOTAL_PASS = stripMap.TOTAL_PASS,
                };
                trans.AddInsertTrans<StripMapHist>(mapHis);
            });
            if (trans.RunTransaction() > 0)
            {
                dic[CommonConst.ResultKey.IsOk] = true;
                dic[CommonConst.ResultKey.Msg] = "生成成功!";
            }
            return dic;
        }
        /***
        /// <summary>
        /// MK文件生成并上传功能
        /// </summary>
        /// <param name="uploadStripMap"></param>
        /// <param name="MKType"></param>
       
        public Dictionary<string, object> StripMapGenerateUpload(List<STRIP_MAP> uploadStripMap,string MKType)
        {
            Dictionary<string, object> dic = new Dictionary<string, object>
            {
                { CommonConst.ResultKey.IsOk,false},
                { CommonConst.ResultKey.Msg, "上传失败"}
            };
            string uploadSuccessStrip = "上传成功的Strip有：";
            try
            {
                #region 初始化 FtpHelper
                var sConfigList = tnt.Select<SYS_CONFIG>(("SYSTEM_ID", "EAP"), ("CONFIG_TYPE", "MK_SFTP"));
                string IP = sConfigList.Where(x => x.CONFIG_ITEM == "IP").Select(m => m.CONFIG_VAL.ToString()).FirstOrDefault().ToString();
                string PORT = sConfigList.Where(x => x.CONFIG_ITEM == "PORT").Select(m => m.CONFIG_VAL.ToString()).FirstOrDefault().ToString();
                string PATH = sConfigList.Where(x => x.CONFIG_ITEM == "PATH").Select(m => m.CONFIG_VAL.ToString()).FirstOrDefault().ToString();
                string BACKUP_PATH = sConfigList.Where(x => x.CONFIG_ITEM == "BACKUP_PATH").Select(m => m.CONFIG_VAL.ToString()).FirstOrDefault().ToString();
                string USER = sConfigList.Where(x => x.CONFIG_ITEM == "USER").Select(m => m.CONFIG_VAL.ToString()).FirstOrDefault().ToString();
                string PASSWORD = sConfigList.Where(x => x.CONFIG_ITEM == "PASSWORD").Select(m => m.CONFIG_VAL.ToString()).FirstOrDefault().ToString();
                string DIE_TRACE_PATH = sConfigList.Where(x => x.CONFIG_ITEM == "DIE_TRACE_PATH").Select(m => m.CONFIG_VAL.ToString()).FirstOrDefault().ToString();
                string IS_SEND_DIELIST = sConfigList.Where(x => x.CONFIG_ITEM == "IS_SEND_DIELIST").Select(m => m.CONFIG_VAL.ToString()).FirstOrDefault().ToString();
                ftpHelper = new FluentFtpHelper(IP, int.Parse(PORT), USER, PASSWORD);
                #endregion
                ftpHelper.Connect();

                if (ftpHelper.isConnected())
                {
                    string xpath = @"D:\EASStrip\";
                    //如果目录不存在，则创建
                    if (!System.IO.Directory.Exists(xpath))
                    {
                        System.IO.Directory.CreateDirectory(xpath);
                    }

                    string add_char = "\n";
                    string folder_name = string.Empty;

                    string controlLotFile_name = uploadStripMap[0].STRIP_ID.Split('.')[0] + ".xml"; //母批文件名
                    string controlLotFile_path = PATH + controlLotFile_name; //母批文件路径
                    MemoryStream controlLotFile_stream;
                    StringBuilder controlLotFile_sb = new StringBuilder();

                    if (ftpHelper.IsFileExists(controlLotFile_path))
                    {//母批文件存在则下载文件流
                        controlLotFile_stream = ftpHelper.DownloadFileToStream(controlLotFile_path);
                        controlLotFile_stream.Position = 0;
                        byte[] controlLotFile_buffer = controlLotFile_stream.ToArray();
                        controlLotFile_sb.Append(Encoding.ASCII.GetString(controlLotFile_buffer));
                    }
                    else
                    {
                        controlLotFile_stream = new MemoryStream();
                    }

                    uploadStripMap.ForEach(map =>
                    {
                        string filefullname = map.STRIP_ID + ".xml";
                        string lotId = map.LOT_ID;
                        string stripId = map.STRIP_ID;

                        if (File.Exists(xpath + filefullname))
                        {
                            File.Delete(xpath + filefullname);
                        }
                        //拼接来料ID至ControlLot对应TXT文件
                        if (string.IsNullOrEmpty(map.FILE_NAME))
                        {
                            if (!controlLotFile_sb.ToString().Contains(stripId + ":" + stripId + ";"))
                                controlLotFile_sb.Append(stripId + ":" + stripId + ";" + Environment.NewLine);
                        }
                        else
                        {
                            if (!controlLotFile_sb.ToString().Contains(map.FILE_NAME + ":" + stripId + ";"))
                                controlLotFile_sb.Append(map.FILE_NAME + ":" + stripId + ";" + Environment.NewLine);
                        }

                        string cellGrades = string.Empty;
                        if (map.CELL_GRADES == null)
                        {
                            for (int j = 0; j < map.ROWS; j++)
                            {
                                cellGrades += "".PadLeft((int)map.COLUMNS * (int)map.BLOCK, '0');
                                cellGrades += add_char;
                            }
                        }
                        else
                        {
                            if (map.CELL_GRADES.Replace("100", "0").Contains(",0,"))
                            {
                                string[] binCodeList = map.CELL_GRADES.Replace("100", "0").Split(',');
                                cellGrades = string.Empty;
                                foreach (var code in binCodeList)
                                {
                                    if (code.Length == 3 && code.Contains("80") == false)
                                        cellGrades += "2";
                                    else if (code.Equals("R"))
                                        cellGrades += "1";
                                    else if (code.Equals("9"))
                                        cellGrades += "3";
                                    else if (code.Equals("0") || code.Contains("80"))//添加 Critical Alarm的 8** Bin Code，视为 Good
                                        cellGrades += "0";
                                    else
                                        cellGrades += "2";
                                }

                                cellGrades = StringInsert(cellGrades, add_char, (int)map.COLUMNS * (int)map.BLOCK);
                            }
                        }

                        if (!string.IsNullOrEmpty(cellGrades))
                        {
                            #region XML文件生成
                            System.Xml.XmlDocument doc = new System.Xml.XmlDocument();
                            System.Xml.XmlDeclaration dec = doc.CreateXmlDeclaration("1.0", "utf-8", null);
                            doc.AppendChild(dec);
                            //创建一个根节点（一级）
                            System.Xml.XmlElement root = doc.CreateElement("SubstrateMaps");
                            doc.AppendChild(root);
                            //创建节点（二级）
                            System.Xml.XmlElement substrateMap = doc.CreateElement("SubstrateMap");
                            substrateMap.SetAttribute("SubstrateType", "UPLOAD");
                            substrateMap.SetAttribute("SubstrateId", stripId);
                            substrateMap.SetAttribute("SubstrateLot", lotId);
                            substrateMap.SetAttribute("TimeStamp", "");
                            root.AppendChild(substrateMap);
                            //创建节点（三级）
                            System.Xml.XmlElement binCodeMap = doc.CreateElement("BinCodeMap");
                            binCodeMap.SetAttribute("BinType", "null");
                            binCodeMap.SetAttribute("NullBin", "null");
                            //*element1.InnerText = fontcolor.Color.ToArgb().ToString();
                            substrateMap.AppendChild(binCodeMap);
                            System.Xml.XmlNode magazines = doc.CreateElement("Magazines");
                            System.Xml.XmlElement magazineIn = doc.CreateElement("MagazineIn");
                            magazineIn.InnerText = "null";
                            System.Xml.XmlElement magazineOut = doc.CreateElement("MagazineOut");
                            magazineOut.InnerText = "null";
                            magazines.AppendChild(magazineIn);
                            magazines.AppendChild(magazineOut);
                            binCodeMap.AppendChild(magazines);
                            System.Xml.XmlNode binMapSize = doc.CreateElement("BinMapSize");
                            System.Xml.XmlElement rows = doc.CreateElement("Rows");
                            rows.InnerText = map.ROWS + "";
                            System.Xml.XmlElement columns = doc.CreateElement("Columns");
                            columns.InnerText = (int)map.COLUMNS * (int)map.BLOCK + "";
                            binMapSize.AppendChild(rows);
                            binMapSize.AppendChild(columns);
                            binCodeMap.AppendChild(binMapSize);
                            System.Xml.XmlNode binDefinitions = doc.CreateElement("BinDefinitions");
                            System.Xml.XmlElement binDefinition = doc.CreateElement("BinDefinition");
                            binDefinition.SetAttribute("BinCode", @cellGrades);
                            binDefinition.SetAttribute("BinCount", "");
                            binDefinition.SetAttribute("BinQuality", "");
                            binDefinition.SetAttribute("BinDescription", "");
                            binDefinition.SetAttribute("Pick", "");
                            binDefinitions.AppendChild(binDefinition);
                            binCodeMap.AppendChild(binDefinitions);
                            List<string> splitCellGrades = cellGrades.Split(new string[] { add_char }, StringSplitOptions.RemoveEmptyEntries).ToList();
                            for (int j = 0; j < splitCellGrades.Count; j++)
                            {
                                System.Xml.XmlElement binCode = doc.CreateElement("BinCode");
                                binCode.InnerText = splitCellGrades[j];
                                binCodeMap.AppendChild(binCode);
                            }
                            //将生成的xml文件保存到本地的EASStrip文件夹中
                            doc.Save(xpath + filefullname);
                            #endregion
                            string FileRoute = xpath + filefullname;
                            folder_name = MKType.Trim().ToUpper() + map.LOT_ID;
                            string remoteFilePath = PATH + folder_name + "/";
                            if (!ftpHelper.IsDirExists(remoteFilePath))
                            {
                                ftpHelper.MakeDir(remoteFilePath);
                            }
                            //将本地EASStrip文件夹中的文件上传到FTP服务器中对应的文件夹中
                            if (ftpHelper.UploadFile(xpath + filefullname, remoteFilePath))
                            {
                                dic[CommonConst.ResultKey.IsOk] = true;
                                uploadSuccessStrip += map.STRIP_ID +",\n";

                                //UILogger.This.Trace(string.Format("Upload {0} Success!\r\n", stripId));

                                //本地EASStrip文件夹中的xml文件已经成功上传到FTP服务器中了，将EASStrip中的文件删掉
                                if (File.Exists(FileRoute))
                                    File.Delete(FileRoute);
                                                      //commonService.InsertStripMapUploadRecord(new
                                //{
                                //    TIME_KEY = TimeUtil.GetNowDateTime_20(),
                                //    STRIP_ID = stripId,
                                //    LOT_ID = lotId,
                                //    EQP_ID = etxtEqpId.Text.Trim().ToUpper(),
                                //    EVENT_USER = ConnectionInfo.EventUser,
                                //    //EVENT_NAME = "StripUpload",
                                //    EVENT_TIME = DateTime.Now
                                //}, "0001");
                                
                                
 
                            }
                            /***                          //else
                            //{
                            //    uploadMessage += string.Format("Upload {0} failed!\r\n", stripId);
                            //    commonService.InsertStripMapUploadRecord(new
                            //    {
                            //        EQP_ID = etxtEqpId.Text.Trim().ToUpper(),
                            //        ABNORMAL_TYPE = lotId,
                            //        ABNORMAL_MSG = uploadMessage,
                            //        WORE_FLOW = ConnectionInfo.EventUser,
                            //        ABNORMAL_DESC = stripId,
                            //        //WORK_FLOW = "StripUpload",
                            //        EVENT_TIME = TimeUtil.GetNowDateTime_DateTime()
                            //    }, "0002");
                            //} 
  
                        }
                    });
                    try
                    {
                        //上传来料对照数据的TXT文件
                        byte[] controlLotFile_W_buffer = Encoding.ASCII.GetBytes(controlLotFile_sb.ToString());
                        //int arrbyte = ms.Read(buffer, 0, buffer.Length);
                        controlLotFile_stream.Write(controlLotFile_W_buffer, 0, controlLotFile_W_buffer.Length);

                        if (!ftpHelper.UploadFileFromStream(controlLotFile_stream, controlLotFile_name, PATH))
                        {
                            ftpHelper.UploadFileFromStream(controlLotFile_stream, controlLotFile_name, PATH);
                        }
                    }
                    catch (Exception exc)
                    {
                        UILogger.This.Trace(string.Format("Upload {0} Failed and By Catched!\r\n{1}", controlLotFile_name, exc.Message));
                    }
                    if (IS_SEND_DIELIST != null && IS_SEND_DIELIST.Equals("Y"))
                    {
                        string TRACE_IP = sConfigList.Where(x => x.CONFIG_ITEM == "DIETRACE_SOURCE_IP").Select(m => m.CONFIG_VAL.ToString()).FirstOrDefault().ToString();
                        string TRACE_PORT = sConfigList.Where(x => x.CONFIG_ITEM == "DIETRACE_SOURCE_PORT").Select(m => m.CONFIG_VAL.ToString()).FirstOrDefault().ToString();
                        string TRACE_PATH = sConfigList.Where(x => x.CONFIG_ITEM == "DIETRACE_SOURCE_PATH").Select(m => m.CONFIG_VAL.ToString()).FirstOrDefault().ToString();
                        string TRACE_USER = sConfigList.Where(x => x.CONFIG_ITEM == "DIETRACE_SOURCE_USER").Select(m => m.CONFIG_VAL.ToString()).FirstOrDefault().ToString();
                        string TRACE_PASSWORD = sConfigList.Where(x => x.CONFIG_ITEM == "DIETRACE_SOURCE_PASSWORD").Select(m => m.CONFIG_VAL.ToString()).FirstOrDefault().ToString();

                        FluentFtpHelper ftpHelper_MK_source = new FluentFtpHelper(TRACE_IP, int.Parse(TRACE_PORT), TRACE_USER, TRACE_PASSWORD);
                        ftpHelper_MK_source.Connect();

                        string die_trace_lot_dir_str = TRACE_PATH + uploadStripMap[0].LOT_ID.Substring(0, 3) + "/" + uploadStripMap[0].LOT_ID.Substring(3, 4) + "/" + uploadStripMap[0].LOT_ID;

                        if (ftpHelper_MK_source.IsDirExists(die_trace_lot_dir_str))
                        {
                            string folder_name_2D = DIE_TRACE_PATH + folder_name + "_2D" + "/";
                            if (!ftpHelper.IsDirExists(folder_name_2D))
                            {
                                ftpHelper.MakeDir(folder_name_2D);
                            }
                            for (int i = 0; i < uploadStripMap.Count; i++)
                            {
                                string stripId = uploadStripMap[i].STRIP_ID;
                                string source_file_path = die_trace_lot_dir_str + "/" + stripId + ".xml";

                                if (!ftpHelper_MK_source.IsFileExists(source_file_path))
                                {
                                    UILogger.This.Trace(string.Format("[DIE_TRACE_MARK_UPLOAD]Strip {0} upload die trace info Failed!file {1} not found!", stripId, source_file_path));
                                    continue;
                                }
                                MemoryStream source_stream = ftpHelper_MK_source.DownloadFileToStream(source_file_path);
                                source_stream.Position = 0;
                                System.Xml.XmlDocument source_doc = new System.Xml.XmlDocument();
                                source_doc.Load(source_stream);
                                List<StripTraceAbility> dieList = LoadStripDieListInfoFromXML(source_doc, stripId);

                                long row = uploadStripMap[i].ROWS;
                                long column = uploadStripMap[i].COLUMNS;
                                // List<CustStripTraceAbility> dieList = GetStripDieListInfo(stripId);
                                string filefullname = stripId + "_2D.txt";
                                MemoryStream ms = new MemoryStream();
                                StringBuilder sb = new StringBuilder();
                                sb.Append("LotID=" + uploadStripMap[0].LOT_ID + Environment.NewLine);
                                sb.Append("StripID=" + stripId + Environment.NewLine);
                                sb.Append("Row=" + row + Environment.NewLine);
                                sb.Append("Column=" + column + Environment.NewLine);
                                sb.Append("UnitIDList" + Environment.NewLine);

                                for (long row_index = 1; row_index <= row; row_index++)
                                {
                                    for (long column_index = 1; column_index <= column; column_index++)
                                    {
                                        long obj_index = column * (row_index - 1) + column_index;
                                        StripTraceAbility CST = dieList.Where(dies => dies.ROW_INDEX.Equals(row_index.ToString()) && dies.COLUMN_INDEX.Equals(column_index.ToString())).AsEnumerable().FirstOrDefault();
                                        if (CST != null)
                                        {
                                            sb.Append("Obj" + obj_index + "=" + CST.DIE_ID + Environment.NewLine);
                                        }
                                        else
                                        {
                                            sb.Append("Obj" + obj_index + "=" + Environment.NewLine);
                                        }
                                    }

                                }
                                sb.Append("UnitIDListEnd");
                                byte[] buffer = Encoding.ASCII.GetBytes(sb.ToString());
                                //int arrbyte = ms.Read(buffer, 0, buffer.Length);
                                ms.Write(buffer, 0, buffer.Length);

                                if (!ftpHelper.UploadFileFromStream(ms, filefullname, folder_name_2D))
                                {
                                    ftpHelper.UploadFileFromStream(ms, filefullname, folder_name_2D);
                                }
                            }
                        }
                        else
                        {
                            UILogger.This.Trace(string.Format("[DIE_TRACE_MARK_UPLOAD]LOT {0} upload die trace info Failed!path {1} not found!", uploadStripMap[0].LOT_ID, die_trace_lot_dir_str));
                        }

                    }
                }
                dic[CommonConst.ResultKey.Msg] = uploadSuccessStrip;
                return dic;
            }
            catch(Exception ex)
            {
                dic[CommonConst.ResultKey.IsOk] = false;
                dic[CommonConst.ResultKey.Msg] = ex.Message;
                return dic;
            }
            finally
            {
                if (ftpHelper != null)
                {
                    ftpHelper.DisConnect();
                }
            }

        }
        ***/
        /***
        /// <summary>
        /// 
        /// </summary>
        /// <param name="sourceString"></param>
        /// <param name="addString">要添加的字符串（一般是是换行符\n）</param>
        /// <param name="spliteLength"></param>
        /// <returns></returns>
        private string StringInsert(string sourceString, string addString, int spliteLength)
        {
            try
            {
                string resultString = "";

                while (sourceString.Length > 0)
                {
                    if (sourceString.Length > spliteLength)
                    {
                        resultString += sourceString.Substring(0, spliteLength);
                        resultString += addString;
                        sourceString = sourceString.Substring(spliteLength);
                    }
                    else
                    {
                        resultString += sourceString;
                        resultString += addString;
                        sourceString = string.Empty;
                    }
                }
                return resultString;
            }
            catch (Exception ex)
            {
                UILogger.This.Trace(ex.ToString());
                return null;
            }
        }***/
        /// <summary>
        /// 从XML文件中加载Strip基板块的信息
        /// </summary>
        /// <param name="strip_XML"></param>
        /// <param name="stripId"></param>
        /// <returns></returns>
        public List<StripTraceAbility> LoadStripDieListInfoFromXML(System.Xml.XmlDocument strip_XML, string stripId)
        {
            List<StripTraceAbility> col = new List<StripTraceAbility>();
            try
            {
                XmlNode dieListNode = strip_XML.DocumentElement.SelectSingleNode("DieList");

                XmlNodeList dieLists = dieListNode.ChildNodes;

                foreach (XmlNode node in dieLists)
                {
                    string DieID = node.Attributes["DieID"].Value;
                    string row = node.Attributes["RowIndex"].Value;
                    string column = node.Attributes["ColumnIndex"].Value;

                    StripTraceAbility cust_strip = new StripTraceAbility();
                    cust_strip.STRIP_ID = stripId;
                    cust_strip.DIE_ID = DieID;
                    cust_strip.ROW_INDEX = row;
                    cust_strip.COLUMN_INDEX = column;
                    col.Add(cust_strip);

                }
            }
            catch (Exception ex)
            {
                UILogger.This.Trace(string.Format("Strip_id={0}, Msg={1}", stripId, ex.StackTrace));
            }

            return col;
        }
        #endregion



    }
}
