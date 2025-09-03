using Microsoft.AspNetCore.Mvc;
using System;
using System.Data;
using Nebula.Next.Common.Utilities;
using Nebula.EAP.EC3I.WebApi.Models;
using TNT.Engine.WebQuery;
using Nebula.Next.Common.RedisCommon;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.Linq;
using TNT.Engine;
using TNT.Engine.Entity;
using Nebula.EAP.EC3I.WebApi.Utilities;
using TNT.Engine.Utilities;
using System.IO;
using System.Text;
using Nebula.Next.Common.Model;
using Microsoft.Extensions.Options;
using Nebula.EAP.EC3I.WebApi.Models.Chart;
using System.Text.RegularExpressions;
using Nebula.EAP.Core.Common.Utilities;

namespace Nebula.EAP.EC3I.WebApi.Services
{
    /// <summary>
    /// wafermap相关服务
    /// </summary>
    public class WaferMapSrv
    {
        readonly WebQueryCenter _dataCenter;
        readonly Msg _msg;
        readonly UserService _userService;
        readonly AppSettings _settings;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="dataCenter"></param>
        /// <param name="msg"></param>
        /// <param name="userService"></param>
        /// <param name="settings"></param>
        public WaferMapSrv([FromServices] WebQueryCenter dataCenter, Msg msg,UserService userService, IOptions<AppSettings> settings)
        {
            _dataCenter = dataCenter;
            _msg = msg;
            _userService = userService;
            _settings = settings.Value;
        }
        #region  原warfer页面
        /// <summary>
        /// wafer清单查询
        /// </summary>
        /// <param name="lotId"></param>
        /// <param name="start"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public Dictionary<string, object> QueryWaferMapLotLinkWafer(string lotId, int start, int pageSize)
        {
            Dictionary<string, object> dic = new Dictionary<string, object>
                        {
                            { "recordsTotal",0},
                            { "recordsFiltered", 0},
                            { "list", null },
                            { "IsOk", false },
                            { "Msg", "" }
            };

            if (string.IsNullOrWhiteSpace(lotId))
            {
                dic["IsOk"] = false;
                dic["Msg"] = "请输入查询的批次号";
                return dic;
            }

            #region EES FORM

            List<WaferMap> collectWaferMap = GetWEBQueryData("GetWaferMap", "V200_0002", ("LOT_ID", lotId)).ToList<WaferMap>();

            #endregion

            // 后台假分页
            var colConfigPage = collectWaferMap.OrderByDescending(o => o.WAFER_ID).Skip(start).Take(pageSize).ToList();
            foreach (WaferMap item in colConfigPage) {
                item.BIN_LIST = WaferMapUtil.FormatStrBinList(item.BIN_LIST?.ToString());
            }

            dic["recordsTotal"] = collectWaferMap.Count;
            dic["recordsFiltered"] = colConfigPage.Count;
            dic["list"] = colConfigPage;

            return dic;
        }

        /// <summary>
        /// wafer预览查询
        /// </summary>
        /// <param name="waferId"></param>
        /// <param name="custId"></param>
        /// <param name="start"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public Dictionary<string, object> QueryWaferMapWaferMapView(string waferId, string custId, int start, int pageSize)
        {
            Dictionary<string, object> dic = new Dictionary<string, object>
            {
                { "recordsTotal",0},
                { "recordsFiltered", 0},
                { "list", null },
                { "waferdata", null},
                { "IsOk", false },
                { "Msg", "" },
                { "lstCodes","" },
                { "waferGoodCode","" }
            };
            try
            {
                if (string.IsNullOrWhiteSpace(waferId))
                {
                    dic["IsOk"] = false;
                    dic["Msg"] = "请输入查询的芯片型号";
                    return dic;
                }
                if (string.IsNullOrWhiteSpace(custId))
                {
                    dic["IsOk"] = false;
                    dic["Msg"] = "请输入查询的客户名";
                    return dic;
                }

                #region EES FORM

                List<WaferMap> colWaferMap = GetWEBQueryData("GetWaferMap", _dataCenter.GetDefaultVer(), ("WAFER_ID", waferId), ("CUST_ID", custId)).ToList<WaferMap>();



                #endregion

                // 后台假分页
                var colConfigPage = colWaferMap.OrderByDescending(o => o.WAFER_ID).Skip(start).Take(pageSize).ToList();

                dic["recordsTotal"] = colWaferMap.Count;
                dic["recordsFiltered"] = colConfigPage.Count;
                dic["list"] = colConfigPage;

                var waferMapInfo = GetWEBQueryData("GetWaferMap", _dataCenter.GetDefaultVer(), ("WAFER_ID", waferId), ("CUST_ID", custId)).ToList<WaferMap>().FirstOrDefault();
                //format bin code list
                waferMapInfo.BIN_LIST = WaferMapUtil.FormatStrBinList(waferMapInfo.BIN_LIST?.ToString());
                dic["waferdata"] = waferMapInfo;

                //获取好品编码
                dic["waferGoodCode"] = WaferMapUtil.GetWaferInkGoodStr(waferMapInfo);
                //获取空编码
                dic["waferNullCode"] = WaferMapUtil.GetWaferInkEmptyStr(waferMapInfo);
                //获取去重后的 bin code
                dic["lstCodes"] = WaferMapUtil.GetBinCodeSet(waferMapInfo.BIN_LIST.ToString());  

                dic[CommonConst.ResultKey.IsOk] = true;
            }
            catch(Exception ex)
            {
                  dic[CommonConst.ResultKey.IsOk] = false;
                  dic[CommonConst.ResultKey.Msg]=ex.Message;
            }

            return dic;
        }

        /// <summary>
        /// wafer远程下载查询
        /// </summary>
        /// <param name="lotId"></param>
        /// <param name="start"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public Dictionary<string, object> QueryWaferMapDownload(string lotId, int start, int pageSize)
        {
            Dictionary<string, object> dic = new Dictionary<string, object>
                        {
                            { "recordsTotal",0},
                            { "recordsFiltered", 0},
                            { "list", null },
                            { "IsOk", false },
                            { "Msg", "" }
            };

            if (string.IsNullOrWhiteSpace(lotId))
            {
                dic["IsOk"] = false;
                dic["Msg"] = "请输入查询的批次号";
                return dic;
            }

            #region EES FORM
            List<WaferMap> collectWaferMap = GetWEBQueryData("GetWaferMap", "V200_0003", ("LOT_ID", lotId)).ToList<WaferMap>();

            #endregion

            // 后台假分页
            var colConfigPage = collectWaferMap.OrderByDescending(o => o.WAFER_ID).Skip(start).Take(pageSize).ToList();

            dic["recordsTotal"] = collectWaferMap.Count;
            dic["recordsFiltered"] = colConfigPage.Count;
            dic["list"] = colConfigPage;

            return dic;
        }

        /// <summary>
        /// wafermap历史记录查询
        /// </summary>
        /// <param name="waferId"></param>
        /// <param name="custId"></param>
        /// <param name="start"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public Dictionary<string, object> QueryWaferMapHistory(string waferId, string custId, int start, int pageSize)
        {
            Dictionary<string, object> dic = new Dictionary<string, object>
                        {
                            { "recordsTotal",0},
                            { "recordsFiltered", 0},
                            { "list", null },
                            { "IsOk", false },
                            { "Msg", "" }
            };

            if (string.IsNullOrWhiteSpace(waferId))
            {
                dic["IsOk"] = false;
                dic["Msg"] = "请输入查询的WaferMap";
                return dic;
            }
            if (string.IsNullOrWhiteSpace(custId))
            {
                dic["IsOk"] = false;
                dic["Msg"] = "请输入查询的客户编码";
                return dic;
            }

            #region EES FORM

            List<WaferMapHist> colWaferMap = GetWEBQueryData("GetWaferMapHist", _dataCenter.GetDefaultVer(), ("WAFER_ID", waferId), ("CUST_ID", custId)).ToList<WaferMapHist>();

            #endregion

            // 后台假分页
            var colConfigPage = colWaferMap.OrderByDescending(o => o.WAFER_ID).Skip(start).Take(pageSize).ToList();

            dic["recordsTotal"] = colWaferMap.Count;
            dic["recordsFiltered"] = colConfigPage.Count;
            dic["list"] = colConfigPage;

            return dic;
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
        /***
        /// <summary>
        /// 
        /// </summary>
        /// <param name="eqpId"></param>
        /// <param name="messageName"></param>
        /// <param name="eapId"></param>
        /// <param name="paraObj"></param>
        /// <param name="resultMessage"></param>
        /// <param name="detailMessage"></param>
        public void SendNormalMessage(string eqpId, string messageName, string eapId, object paraObj, ref string resultMessage, ref string detailMessage)
        {
            try
            {
                string messageKey = TimeUtil.GetNowDateTime();
                string messageType = "Normal";

                string sendMessage = JsonUtil.WriteRequestJson(messageKey, eqpId, messageType, messageName, eapId, paraObj);

                string result = string.Empty;
                string resultDetail = string.Empty;
                string errorMsg = string.Empty;
                string replyMsg = string.Empty;
                DataTable dt_Reply = new DataTable();

                var replyDataList = RcpSendMsg(sendMessage, eqpId);

                result = replyDataList.result;
                resultDetail = replyDataList.resultDetail;
                errorMsg = replyDataList.errorMsg;
                dt_Reply = replyDataList.data;

                resultMessage = result;
                detailMessage = resultDetail;
            }
            catch 
            {
                resultMessage = CommonConst.ReplyMSG.Result_N;
            }
        }
        */
        /// <summary>
        /// 
        /// </summary>
        /// <param name="requestEntity"></param>
        /// <param name="eqId"></param>
        /// <returns></returns>
        public ResponseEntity RcpSendMsg(string requestEntity, string eqId)
        {
            //根据EqpId获取ScnioId
            var scnioId = _msg.GetEqpScnioMapping(eqId);
            //组织消息体
            var res = _msg.RpcSendMsg(requestEntity, scnioId);
            if (!string.IsNullOrEmpty(res))
                return JsonConvert.DeserializeObject<ResponseEntity>(res);
            else
                return new ResponseEntity();
        }

        #endregion

        #region BIN_COLOR

        #region 查询
        /// <summary>
        /// 获取所有的颜色定义
        /// </summary>
        /// <param name="roule_id"></param>
        /// <param name="bin_key"></param>
        /// <returns></returns>
        public Dictionary<string, object> GetAllBinColorInfo(string roule_id, string bin_key)
        {
            Dictionary<string, object> dic = new Dictionary<string, object>
                        {
                            { "records", null },
                            { "IsOk", false },
                            { "Msg", "" }
            };
            try
            {
            var data = _dataCenter.QueryDataTable("GetbincolorList", _dataCenter.GetDefaultVer(),
                                                    ("ROULE_ID", roule_id), 
                                                      ("BIN_KEY", bin_key));  
                if (data != null)
                {
                    dic["IsOk"] = true;
                    dic["records"] = data;
                }
            }
            catch(Exception ex)
            {
                dic["IsOk"] = false;
                dic["Msg"] = ex;
            }
            return dic;
        }
        /// <summary>
        /// 获取rouleId对应的颜色定义
        /// </summary>
        /// <param name="roule_id"></param>
        /// <returns></returns>
        public Dictionary<string, object> GetBinColorbyroule_id(string roule_id)
        {
            Dictionary<string, object> dic = new Dictionary<string, object>
                        {
                            { "list", null },
                            { "IsOk", false },
                            { "Msg", "" }
            };
            try
            {
                var data = _dataCenter.QueryDataTable("GetBinColoryRouleId", _dataCenter.GetDefaultVer(), ("ROULE_ID", roule_id));
                if (data != null)
                {
                    dic["list"] = data;
                    dic["IsOk"] = true;
                }
                else
                {
                    dic["IsOk"] = true;
                }
            }
            catch(Exception ex)
            {
                dic["Msg"] = ex;
            }
          
            return dic;
        }
        #endregion

        #region 添加
        /// <summary>
        /// 插入颜色定义单条
        /// </summary>
        /// <param name="Model"></param>
        /// <returns></returns>
        public int Insertbincolor(BinColor Model)
        {
            Model.EVENT_TIME = DateTime.Now;
            Model.EVENT_NAME = "INSERT";
            Model.TIME_KEY = TimeUtil.GetNowDateTime_20();
            UserService RuleSrc = new UserService();
            (bool exist, IdRuleState RuleEntiry) = RuleSrc.getRule("BIN_COLOR_RULE", Model.EVENT_USER);
            try
            {
                TransactionHelper th = new TransactionHelper();
                string RuleStr = "";
                if (exist)//数据存在 做的+1操作
                {
                    RuleEntiry.SERIAL_VAL = (Convert.ToInt32(RuleEntiry.SERIAL_VAL.ToString()) + 1).ToString("#00000");
                    RuleEntiry.UPDATE_TIME = DateTime.Now;
                    RuleEntiry.EVENT_USER = Model.EVENT_USER;
                    th.AddUpdateTrans(RuleEntiry);
                    RuleStr = RuleEntiry.ID_BODY + RuleEntiry.SERIAL_VAL;
                }
                else if (RuleEntiry != null)//数据不存在 执行插入操作
                {
                    th.AddInsertTrans(RuleEntiry);
                    RuleStr = RuleEntiry.ID_BODY + RuleEntiry.SERIAL_VAL;
                }
                else//方法执行错误 rule失败
                {
                    return -2;
                }
                Model.ROULE_ID = RuleStr;
                th.AddInsertTrans(Model);
                int result = th.RunTransaction();
                return result;
            }
            catch (Exception _e)
            {
                if (_e.Message.Contains("PRIMARY KEY"))
                {
                    return -1;
                }
                throw;
            }

        }
        /// <summary>
        /// 插入颜色定义多条
        /// </summary>
        /// <param name="Models"></param>
        /// <returns></returns>
        public int Inserstbincolor(List<BinColor> Models)
        {
            if (Models.Count == 0)
            {
                return -1;
            }
            TransactionHelper th = new TransactionHelper();
            string RuleStr = "";
            UserService RuleSrc = new UserService();
            (bool exist, IdRuleState RuleEntiry) = RuleSrc.getRule("BIN_COLOR_RULE", Models[0].EVENT_USER);
            if (exist)//数据存在 做的+1操作
            {
                RuleEntiry.SERIAL_VAL = (Convert.ToInt32(RuleEntiry.SERIAL_VAL.ToString()) + 1).ToString("#00000");
                RuleEntiry.UPDATE_TIME = DateTime.Now;
                RuleEntiry.EVENT_USER = Models[0].EVENT_USER;
                th.AddUpdateTrans(RuleEntiry);
                RuleStr = RuleEntiry.ID_BODY + RuleEntiry.SERIAL_VAL;
            }
            else if (RuleEntiry != null)//数据不存在 执行插入操作
            {
                th.AddInsertTrans(RuleEntiry);
                RuleStr = RuleEntiry.ID_BODY + RuleEntiry.SERIAL_VAL;
            }
            else//方法执行错误 rule失败
            {
                return -2;
            }
            foreach (BinColor Model in Models)
            {
                Model.EVENT_TIME = DateTime.Now;
                Model.EVENT_NAME = "INSERT";
                Model.TIME_KEY = TimeUtil.GetNowDateTime_20();
                Model.ROULE_ID = RuleStr;
                th.AddInsertTrans(Model);
            }
            try
            {
                int result = th.RunTransaction();
                return result;
            }
            catch (Exception _e)
            {
                if (_e.Message.Contains("PRIMARY KEY"))
                {
                    return -1;
                }
                throw;
            }

        }
        #endregion

        #region 删除
        /// <summary>
        /// 删除颜色定义
        /// </summary>
        /// <param name="Model"></param>
        /// <returns></returns>
        public int Deletebincolor(BinColor Model)
        {
            List<(string, object)> WherePara = new List<(string, object)>();
            WherePara.Add(("ROULE_ID", Model.ROULE_ID));
            WherePara.Add(("BIN_KEY", Model.BIN_KEY));
            bool result = tnt.Del<BinColor>(WherePara.ToArray());
            return result ? 1 : 0;
        }
        /// <summary>
        /// 删除颜色定义（多条）
        /// </summary>
        /// <param name="Model"></param>
        /// <returns></returns>
        public int Deletesbincolor(BinColor Model)
        {
            List<(string, object)> WherePara = new List<(string, object)>();
            WherePara.Add(("ROULE_ID", Model.ROULE_ID));
            bool result = tnt.Del<BinColor>(WherePara.ToArray());
            return result ? 1 : 0;
        }

        #endregion

        #region 修改
        /// <summary>
        /// 单个更新
        /// </summary>
        /// <param name="Model"></param>
        /// <returns></returns>
        public int Updatebincolor(BinColor Model)
        {
            Model.EVENT_TIME = DateTime.Now;
            Model.EVENT_NAME = "UPDATE";
            Model.TIME_KEY = TimeUtil.GetNowDateTime_20();
            List<(string, object)> WherePara = new List<(string, object)>();
            WherePara.Add(("ROULE_ID", Model.ROULE_ID));
            WherePara.Add(("BIN_KEY", Model.BIN_KEY));
            bool result = tnt.Update<BinColor>(Model, GenParType.Other, WherePara.ToArray());
            return result ? 1 : 0;
        }
        /// <summary>
        /// 批量更新
        /// </summary>
        /// <param name="Models"></param>
        /// <returns></returns>
        public int Updatesbincolor(List<BinColor> Models)
        {
            TransactionHelper th = new TransactionHelper();
            foreach (BinColor Model in Models)
            {
                Model.EVENT_TIME = DateTime.Now;
                Model.EVENT_NAME = "UPDATE";
                Model.TIME_KEY = TimeUtil.GetNowDateTime_20();
                th.AddUpdateTrans(Model);
            }
            int result = th.RunTransaction();
            return result;
        }

        #endregion
        #endregion

        #region wafer查询2

        #region 模糊查询
        /// <summary>
        /// 模糊获取wafer信息
        /// </summary>
        /// <param name="waferId"></param>
        /// <param name="version"></param>
        /// <param name="custId"></param>
        /// <param name="lotId"></param>
        /// <param name="start"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public Dictionary<string, object> GetWaferinfo(string waferId, string version, string custId, string lotId, int start, int pageSize)
        {
            Dictionary<string, object> dic = new Dictionary<string, object>
                        {
                            { "list", null },
                            { "IsOk", false },
                            { "Msg", "" },
                            {"total",null }
            };
            try
            {
                var list = _dataCenter.QueryDataTable("GetWarferinfolist", _dataCenter.GetDefaultVer(),
                                                         ("WAFER_ID", waferId),
                                                         ("VERSION", version),
                                                         ("CUST_ID", custId),
                                                          ("LOT_ID", lotId)).ToList();
              
                var data = list.OrderByDescending(o => o.WAFER_ID).Skip(start).Take(pageSize).ToList();
                dic["total"] = list.Count;
                dic["list"] = data;
                dic["IsOk"] = true;
            }
         catch (Exception e)
            {
                dic["Msg"] = e.ToString();
            }
            return dic;
        }
        #endregion

        #region 精准查询
        /// <summary>
        /// 获取单条wafer信息
        /// </summary>
        /// <param name="waferId"></param>
        /// <param name="version"></param>
        /// <param name="custId"></param>
        /// <param name="lotId"></param>
        /// <returns></returns>
        public Dictionary<string, object> GetOneWaferinfo(string waferId, string version, string custId, string lotId)
        {
            Dictionary<string, object> dic = new Dictionary<string, object>
            {
                      { "list", null },
                      { CommonConst.ResultKey.IsOk, false },
                      { CommonConst.ResultKey.Msg, "" },
                      {"waferGoodCode","" }
            };
            WaferMap item = _dataCenter.QueryDataTable("GetoneWarferinfolist", _dataCenter.GetDefaultVer(),
                                                            ("WAFER_ID", waferId),
                                                            ("VERSION", version),
                                                            ("CUST_ID", custId),
                                                             ("LOT_ID", lotId)
                                                            ).ToList<WaferMap>().FirstOrDefault();
            if (null == item) {
                dic[CommonConst.ResultKey.Msg] = "The information does not exist.";
                return dic;
            }
            //format bin code list
            item.BIN_LIST = WaferMapUtil.FormatStrBinList(item.BIN_LIST?.ToString());
            //获取好品编码
            dic["waferGoodCode"] = WaferMapUtil.GetWaferInkGoodStr(item);
            //获取空编码
            dic["waferNullCode"] = WaferMapUtil.GetWaferInkEmptyStr(item);
            
            dic["list"] = new List<WaferMap> { item };
            dic[CommonConst.ResultKey.IsOk] = true;
            return dic;
        }
        #endregion

        #region   导入
        /// <summary>
        /// wafer导入
        /// </summary>
        /// <param name="wafermp"></param>
        /// <returns></returns>
        public int Insert(WaferMap wafermp)
        {
            wafermp.EVENT_NAME = "Insert";
            wafermp.EVENT_TIME = DateTime.Now;
            try
            {
                int result = tnt.Insert<WaferMap>(wafermp) ? 1 : 0;
                var wafermpHist = new WaferMapHist()
                {
                    WAFER_ID = wafermp.WAFER_ID,
                    CUST_ID = wafermp.CUST_ID,
                    EQP_ID = wafermp.EQP_ID,
                    IDTYP = wafermp.IDTYP,
                    MAPFT = wafermp.MAPFT,
                    FNLOC = wafermp.FNLOC,
                    FFROT = wafermp.FFROT,
                    ORLOC = wafermp.ORLOC,
                    PRAXI = wafermp.PRAXI,
                    BCEQU = wafermp.BCEQU,
                    NULBC = wafermp.NULBC,
                    RPSEL = wafermp.RPSEL,
                    REFP1_X = wafermp.REFP1_X,
                    REFP1_Y = wafermp.REFP1_Y,
                    REFP2_X = wafermp.REFP2_X,
                    REFP2_Y = wafermp.REFP2_Y,
                    ROWCT = wafermp.ROWCT,
                    COLCT = wafermp.COLCT,
                    PRDCT = wafermp.PRDCT,
                    STRP_X = wafermp.STRP_X,
                    STRP_Y = wafermp.STRP_Y,
                    BIN_LIST = wafermp.BIN_LIST,
                    LOT_ID = wafermp.LOT_ID,
                    DEVICE_ID = wafermp.DEVICE_ID,
                    MAPFILE_ID = wafermp.MAPFILE_ID,
                    EVENT_USER = wafermp.EVENT_USER,
                    EVENT_NAME = wafermp.EVENT_NAME,
                    EVENT_TIME = wafermp.EVENT_TIME,
                    EQ_BCEQU = wafermp.EQ_BCEQU,
                    EQ_NULBC = wafermp.EQ_NULBC,
                    VERSION = wafermp.VERSION >0 ? wafermp.VERSION:1,
                    GUID = Guid.NewGuid().ToString(),
                    TIME_KEY = TimeUtil.GetNowDateTime_20()

                };
                _ = tnt.Insert<WaferMapHist>(wafermpHist) ? 1 : 0;
                return result;
            }
            catch (Exception _e)
            {
                if (_e.Message.Contains("PRIMARY KEY")||_e.Message.Contains("ORA-00001"))
                {
                    return -1;
                }
                throw;
            }

        }

        #endregion

        #endregion

        #region wafer预览2
        #region 查询当前最新版本的wafer图
        /// <summary>
        /// 查询当前最新版本的wafer图
        /// </summary>
        /// <param name="waferId"></param>
        /// <param name="custId"></param>
        /// <returns></returns>
        public Dictionary<string, object> GetWaferMapTopnew(string waferId, string custId)
        {
            Dictionary<string, object> dic = new Dictionary<string, object>
                        {
                            { "list", null },
                            { "IsOk", false },
                            { "Msg", "" },
                            { "waferGoodCode",null },
                            { "lstCodes",null }
            };
            try { 
                var list = _dataCenter.QueryDataTable("GetWaferMapTopnew", _dataCenter.GetDefaultVer(),
                                                                ("WAFER_ID", waferId),
                                                                ("CUST_ID", custId)
                                                                ).ToList<WaferMap>();
                foreach (WaferMap item in list) 
                {
                    item.BIN_LIST = WaferMapUtil.FormatStrBinList(item.BIN_LIST?.ToString());
                }
                  
                if(list.Count>0) { 
                    //获取好品编码
                    dic["waferGoodCode"] = WaferMapUtil.GetWaferInkGoodStr(list[0]);
                    //获取空编码
                    dic["waferNullCode"] = WaferMapUtil.GetWaferInkEmptyStr(list[0]);
                    //获取去重后的 bin code
                    dic["lstCodes"] = WaferMapUtil.GetBinCodeSet(list[0].BIN_LIST.ToString()); 
                }
                dic["IsOk"] = true;
                dic["list"] = list;
            }
            catch
            {
                dic["IsOk"] = false;
            }
            return dic;
        }
        #endregion
        #endregion

        #region wafer编辑、wafer旋转
        //页面用的接口为
        //BIN_COLOR中的 GetAllBinColorInfo、GetBinColorbyroule_id
        //wafer预览2中的GetWaferMapTopnew
        /// <summary>
        /// 更新wafermap数据
        /// </summary>
        /// <param name="WAFERMAP"></param>
        /// <returns></returns>
        public Dictionary<string, object> UpdateWaferMap(WaferMap WAFERMAP)
        {
            Dictionary<string, object> dic = new Dictionary<string, object>
                        {
                            { "list", null },
                            { "IsOk", false },
                            { "Msg1", "" },
                            { "Msg2", "" },
            };
            TransactionHelper th = new TransactionHelper();

            (bool objExist, WaferMap entity) = tnt.GetModel<WaferMap>(("WAFER_ID", WAFERMAP.WAFER_ID), ("CUST_ID", WAFERMAP.CUST_ID), ("VERSION", WAFERMAP.VERSION));
            if (!objExist)
            {
             
                dic["Msg1"] = "数据不存在，更新失败！";
            }

            var newBcequ = new StringBuilder();
            int goodBinData = 0;
            //拆解BCEQU,分析出WaferGoodStr==>Bin 1:50 , Bin D(  1):1899 ,
            WAFERMAP.BCEQU.Split(',')?.Where(w => w.Contains(':'))?.ToList().ForEach(bc =>
            {

                var cstr = bc.Trim().Split(' ');
                var start=bc.Split(":")[0];
                int data = 0;
                if (cstr.Length > 1)
                {
                    var goodBin = cstr[1][0];

                    for (var i = 0; i < WAFERMAP.BIN_LIST.Length; i++)
                    {
                        if (goodBin == WAFERMAP.BIN_LIST[i]) data++;
                    }
                    Regex reg = new Regex("[0-9]{1,9}");
                    goodBinData += data;
                    string end = reg.Replace(bc.Split(":")[1], data.ToString(), 1);
                    newBcequ.Append(start);
                    newBcequ.Append(':');
                    newBcequ.Append(end);
                    newBcequ.Append(',');
                }
            });
            WAFERMAP.BCEQU=newBcequ.ToString();
            WAFERMAP.PRDCT = goodBinData;
            WAFERMAP.EVENT_NAME = "UPDATE";
            WAFERMAP.EVENT_TIME = DateTime.Now;
            entity.EVENT_TIME = DateTime.Now;
            th.AddUpdateTrans(WAFERMAP);
            //WAFERMAP_HIST表数据
            WaferMapHist wafermp_hist = new WaferMapHist()
            {
                WAFER_ID = WAFERMAP.WAFER_ID,
                CUST_ID = WAFERMAP.CUST_ID,
                EQP_ID = WAFERMAP.EQP_ID,
                IDTYP = WAFERMAP.IDTYP,
                MAPFT = WAFERMAP.MAPFT,
                FNLOC = WAFERMAP.FNLOC,
                FFROT = WAFERMAP.FFROT,
                ORLOC = WAFERMAP.ORLOC,
                PRAXI = WAFERMAP.PRAXI,
                BCEQU = WAFERMAP.BCEQU,
                NULBC = WAFERMAP.NULBC,
                RPSEL = WAFERMAP.RPSEL,
                REFP1_X = WAFERMAP.REFP1_X,
                REFP1_Y = WAFERMAP.REFP1_Y,
                REFP2_X = WAFERMAP.REFP2_X,
                REFP2_Y = WAFERMAP.REFP2_Y,
                ROWCT = WAFERMAP.ROWCT,
                COLCT = WAFERMAP.COLCT,
                PRDCT = WAFERMAP.PRDCT,
                STRP_X = WAFERMAP.STRP_X,
                STRP_Y = WAFERMAP.STRP_Y,
                BIN_LIST = WAFERMAP.BIN_LIST,
                LOT_ID = WAFERMAP.LOT_ID,
                DEVICE_ID = WAFERMAP.DEVICE_ID,
                MAPFILE_ID = WAFERMAP.MAPFILE_ID,
                EVENT_USER = WAFERMAP.EVENT_USER,
                EVENT_NAME = WAFERMAP.EVENT_NAME,
                EVENT_TIME = WAFERMAP.EVENT_TIME,
                EQ_BCEQU = WAFERMAP.EQ_BCEQU,
                EQ_NULBC = WAFERMAP.EQ_NULBC,
                VERSION = WAFERMAP.VERSION,
                GUID = Guid.NewGuid().ToString(),
                TIME_KEY = TimeUtil.GetNowDateTime_20()
            };
            
            th.AddInsertTrans(wafermp_hist);//历史表写入

            
            dic.Add("BIN_LIST", WAFERMAP.BIN_LIST);

            int num = th.RunTransaction();
            if (num == 0)
            {
                var msg = "执行失败！";
                dic["Msg2"] = msg;
                dic["IsOk"] = false;
            }
            else {
                var msg = "执行成功！";
                dic["Msg2"] = msg;
                dic["IsOk"] = true;
            }
            return dic;
        }
        #endregion

        #region wafer合并
        #region 查询当前最新的两个版本的wafer图
        /// <summary>
        /// 查询当前最新的两个版本的wafer图
        /// </summary>
        /// <param name="waferId"></param>
        /// <param name="custId"></param>
        /// <returns></returns>
        public Dictionary<string, object> GetWaferMapTopTwo(string waferId, string custId)
        {
            Dictionary<string, object> dic = new Dictionary<string, object>
                        {
                            { "list", null },
                            { "IsOk", false },
                            { "Msg", "" }
            };
            var list = _dataCenter.QueryDataTable("GetWaferMapTopTwo", _dataCenter.GetDefaultVer(),
                                                            ("WAFER_ID", waferId),
                                                            ("CUST_ID", custId)).ToList<WaferMap>();
            foreach (WaferMap item in list) {
                item.BIN_LIST = WaferMapUtil.FormatStrBinList(item.BIN_LIST?.ToString());
            }

            if (list.Count == 1)
            {
                
                string msg = "此wafer不存在多个版本，暂不能合并";
                dic["list"] = null;
                dic["Msg"] = msg;
                return dic;
            }
            else
            {
                //获取好品编码
                dic["waferGoodCode1"] = WaferMapUtil.GetWaferInkGoodStr(list[0]); 
                dic["waferGoodCode2"] = WaferMapUtil.GetWaferInkGoodStr(list[1]);
                //获取空编码
                dic["waferNullCode1"] = WaferMapUtil.GetWaferInkEmptyStr(list[0]);
                dic["waferNullCode2"] = WaferMapUtil.GetWaferInkEmptyStr(list[1]);

                dic["IsOk"] = true;
                dic["list"] = list;
                return dic;
            }
           
        }
        #endregion

        #region 获取WaferMap 每个点信息
        /// <summary>
        /// GetWaferMapPointInfo
        /// </summary>
        /// <param name="waferId"></param>
        /// <param name="custId"></param>
        /// <param name="version"></param>
        /// <returns></returns>
        public Dictionary<string, object> GetWaferMapPointInfo(string waferId, string custId, string version)
        {
            Dictionary<string, object> dic = new Dictionary<string, object>
                        {
                            { "list", null },
                            { "IsOk", false },
                            { "Msg", "" }
            };
           
            if(version == null)
            {
                string msg = "此wafer不存在";
                dic["msg"]=msg;
            }
            else if (version.Length == 1)
            {
                string msg = "此wafer不存在第二个版本";
                dic["msg"] = msg;
            }
            else
            {
                string[] VERSIONS = version.Split(',');
                int  VERSION_1 = Convert.ToInt32(VERSIONS[0]);
                int  VERSION_2 = Convert.ToInt32(VERSIONS[1]);
                //区分版本，不要修改为VERSION
                var list = _dataCenter.QueryDataTable("GetWaferMapPointInfo", "V200_0002",
                                                            ("WAFER_ID", waferId),
                                                            ("CUST_ID", custId),
                                                            ("VERSION_1", VERSION_1), ("VERSION_2", VERSION_2)
                                                            ).ToList();
                dic["list"] = list;
            }    
            return dic;

        }
        #endregion

        #region 保存合并的wafer信息
        /// <summary>
        /// 保存合并的wafer信息
        /// </summary>
        /// <param name="wafermp"></param>
        /// <returns></returns>
        public Dictionary<string, object> SaveWaferMap(WebWaferMap wafermp)
        {
            Dictionary<string, object> dic = new Dictionary<string, object>
                        {
                            { "list", null },
                            { "IsOk", false },
                            { "Msg", "" },
            };
            //创建同一事务
            TransactionHelper th = new TransactionHelper();
            wafermp.EVENT_TIME = DateTime.Now;
            wafermp.EVENT_NAME = "Save";
            wafermp.EVENT_USER = _userService.GetUser();
            int version = Convert.ToInt32(wafermp.VERSION);
            int version1 = Convert.ToInt32(wafermp.VERSION) + 1;

            wafermp.VERSION = (version1 + 1) + "";

            //WAFERMAP表数据
            WaferMap wafermp_cur = new WaferMap()
            {
                WAFER_ID = wafermp.WAFER_ID,
                CUST_ID = wafermp.CUST_ID,
                EQP_ID = wafermp.EQP_ID,
                IDTYP = wafermp.IDTYP,
                MAPFT = wafermp.MAPFT,
                FNLOC = wafermp.FNLOC,
                FFROT = wafermp.FFROT,
                ORLOC = wafermp.ORLOC,
                PRAXI = wafermp.PRAXI,
                BCEQU = wafermp.BCEQU,
                NULBC = wafermp.NULBC,
                RPSEL = wafermp.RPSEL,
                REFP1_X = wafermp.REFP1_X,
                REFP1_Y = wafermp.REFP1_Y,
                REFP2_X = wafermp.REFP2_X,
                REFP2_Y = wafermp.REFP2_Y,
                ROWCT = int.Parse(wafermp.ROWCT),
                COLCT = int.Parse(wafermp.COLCT),
                PRDCT = int.Parse(wafermp.PRDCT),
                STRP_X = wafermp.STRP_X,
                STRP_Y = wafermp.STRP_Y,
                BIN_LIST = wafermp.BIN_LIST,
                LOT_ID = wafermp.LOT_ID,
                DEVICE_ID = wafermp.DEVICE_ID,
                MAPFILE_ID = wafermp.MAPFILE_ID,
                EVENT_USER = wafermp.EVENT_USER,
                EVENT_NAME = wafermp.EVENT_NAME,
                EVENT_TIME = wafermp.EVENT_TIME,
                EQ_BCEQU = wafermp.EQ_BCEQU,
                EQ_NULBC = wafermp.EQ_NULBC,
                ORIGIN_BINLIST = wafermp.ORIGIN_BINLIST,
                VERSION = int.Parse(wafermp.VERSION),
            };
            th.AddInsertTrans(wafermp_cur);

            //WAFERMAP_HIST表数据
            WaferMapHist wafermp_hist = new WaferMapHist()
            {
                WAFER_ID = wafermp.WAFER_ID,
                CUST_ID = wafermp.CUST_ID,
                EQP_ID = wafermp.EQP_ID,
                IDTYP = wafermp.IDTYP,
                MAPFT = wafermp.MAPFT,
                FNLOC = wafermp.FNLOC,
                FFROT = wafermp.FFROT,
                ORLOC = wafermp.ORLOC,
                PRAXI = wafermp.PRAXI,
                BCEQU = wafermp.BCEQU,
                NULBC = wafermp.NULBC,
                RPSEL = wafermp.RPSEL,
                REFP1_X = wafermp.REFP1_X,
                REFP1_Y = wafermp.REFP1_Y,
                REFP2_X = wafermp.REFP2_X,
                REFP2_Y = wafermp.REFP2_Y,
                ROWCT = int.Parse(wafermp.ROWCT),
                COLCT = int.Parse(wafermp.COLCT),
                PRDCT = int.Parse(wafermp.PRDCT),
                STRP_X = wafermp.STRP_X,
                STRP_Y = wafermp.STRP_Y,
                BIN_LIST = wafermp.BIN_LIST,
                LOT_ID = wafermp.LOT_ID,
                DEVICE_ID = wafermp.DEVICE_ID,
                MAPFILE_ID = wafermp.MAPFILE_ID,
                EVENT_USER = wafermp.EVENT_USER,
                EVENT_NAME = wafermp.EVENT_NAME,
                EVENT_TIME = wafermp.EVENT_TIME,
                EQ_BCEQU = wafermp.EQ_BCEQU,
                EQ_NULBC = wafermp.EQ_NULBC,
                VERSION = int.Parse(wafermp.VERSION),
                GUID= Guid.NewGuid().ToString(),
                TIME_KEY = TimeUtil.GetNowDateTime_20()
        };
            th.AddInsertTrans(wafermp_hist);

            //查出新版的数据
            List<WaferDefect> VERSION1_Data = _dataCenter.QueryDataTable("GetWaferMapPointInfo", _dataCenter.GetDefaultVer(), ("WAFER_ID", wafermp.WAFER_ID), ("CUST_ID", wafermp.CUST_ID), ("VERSIONS", version)).ToList<WaferDefect>();

            //查出旧版的数据
            List<WaferDefect> VERSION2_Data = _dataCenter.QueryDataTable("GetWaferMapPointInfo", _dataCenter.GetDefaultVer(), ("WAFER_ID", wafermp.WAFER_ID), ("CUST_ID", wafermp.CUST_ID), ("VERSIONS", version1)).ToList<WaferDefect>();


            List<WaferDefect> VERSION3_Data = VERSION2_Data.FindAll(item => {
                //找出1没有的数据
                bool fingFlg = false;//默认没有找到
                for (int i = 0; i < VERSION1_Data.Count; i++)
                {

                    //找到有
                    if (item.X_COORD == VERSION1_Data[i].X_COORD && item.Y_COORD == VERSION1_Data[i].Y_COORD)
                    {
                        fingFlg = true;
                        break;
                    }
                }
                return !fingFlg;
            });
            VERSION1_Data = VERSION1_Data.Concat(VERSION3_Data).ToList();
            //4.根据 提交过来的 wafermp.PointInfo(3) x_Code 和Y_Code 替换掉 (1)的数据
            List<WaferDefect> VERSION4_Data = wafermp.PointInfo;
            for (int i = 0; i < VERSION1_Data.Count; i++)
            {
                for (int j = 0; j < VERSION4_Data.Count; j++)
                {
                    if (VERSION1_Data[i].X_COORD == VERSION4_Data[j].X_COORD && VERSION1_Data[i].Y_COORD == VERSION4_Data[j].Y_COORD)
                    {
                        VERSION1_Data[i] = VERSION4_Data[j];
                    }
                }
            }
            //接下来将数据插入到数据库
            //Insert_WAFER_DEFECT_Merge
            //@WAFER_ID @CUST_ID @VERSION @X_COORD @Y_COORD
            foreach (WaferDefect item in VERSION1_Data)
            {
                item.VERSION = int.Parse(wafermp.VERSION);
                th.AddInsertTrans(item);
            }
            string Msg=th.RunTransaction() > 0 ? "1" : "保存失败！";
            dic["IsOk"] = true;
            dic["Msg"] = Msg;
            return dic;

        }
        #endregion
        #endregion

        #region  WaferEwi
        /// <summary>
        /// 获取EWI数据
        /// </summary>
        /// <param name="eqpType"></param>
        /// <param name="facId"></param>
        /// <param name="venderId"></param>
        /// <param name="waferType"></param>
        /// <param name="dieType"></param>
        /// <param name="ewiState"></param>
        /// <param name="rowct"></param>
        /// <param name="colct"></param>
        /// <param name="fnloc"></param>
        /// <param name="start"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public Dictionary<string, object> GetWaferEwi(string eqpType, string facId, string venderId, string waferType, string dieType, string ewiState, int? rowct, int? colct, string fnloc,int start,int pageSize)
        {
            Dictionary<string, object> dic = new Dictionary<string, object>
                        {
                            { "recordsTotal",0},
                            { "recordsFiltered", 0},
                            { "list", null },
                            { "IsOk", false },
                            { "Msg", "" }
            };
            try
            {
                List<WaferEwi> collectWaferWi = GetWEBQueryData("GetWaferEwi", "V200_0001", ("EQP_TYPE", eqpType), ("FAC_ID", facId), ("VENDER_ID", venderId), ("WAFER_TYPE", waferType), ("DIE_TYPE", dieType), ("EWI_STATE", ewiState), ("ROWCT", rowct), ("COLCT", colct), ("FNLOC", fnloc)).ToList<WaferEwi>();

                for (int i = 0; i < collectWaferWi.Count; i++)
                {
                    collectWaferWi[i].EWI_ID = collectWaferWi[i].VENDER_ID + "/" + collectWaferWi[i].WAFER_TYPE + "/" + collectWaferWi[i].DIE_TYPE + "/" + collectWaferWi[i].COLCT + "/" + collectWaferWi[i].ROWCT + "/" + collectWaferWi[i].FNLOC;
                }
                // 后台假分页
                var colConfigPage = collectWaferWi.OrderByDescending(o => o.EQP_TYPE).Skip(start).Take(pageSize).ToList();

                dic["recordsTotal"] = collectWaferWi.Count;
                dic["recordsFiltered"] = colConfigPage.Count;
                dic["list"] = colConfigPage;
                dic["IsOk"] = true;

            }
            catch(Exception ex)
            {
                dic["Msg"] = ex;
            }
            return dic;
        }
        /// <summary>
        /// 获取ftp上对应EWI的图片
        /// </summary>
        /// <param name="mWaferEwiApprove"></param>
        /// <returns></returns>
        public Dictionary<string, object> GetWaferEwiPic(WaferEwi mWaferEwiApprove)
        {
            Dictionary<string, object> dic = new Dictionary<string, object>
                        {
                            { "MapPic",null},
                            { "MapRefpPic", null},
                            { "RealMapPic", null },
                            { "RealRefpPic", null },
                            { "IsOk", false },
                            { "Msg", "" }
            };
            try
            {
                List<Models.FtpConfig> ftpList = tnt.Select<Models.FtpConfig>(("FTP_ID", "EMAP_WI"));

                string ip = ftpList[0].IP;
                string byoffPath = ftpList[0].PATH;
                string user = ftpList[0].USER_NAME;
                string password = ftpList[0].PASSWORD;
                string port = ftpList[0].PORT;
                FluentFtpHelper ftpHelper = new FluentFtpHelper(ip, int.Parse(port), user, password);
                ftpHelper.Connect();
                if(ftpHelper.isConnected())
                {
                    List<string> MapPics = ftpHelper.ListDirectory(byoffPath + getPathNet(mWaferEwiApprove, "MapPic"));
                    List<string> MapRefpPics = ftpHelper.ListDirectory(byoffPath + getPathNet(mWaferEwiApprove, "MapRefpPic"));
                    List<string> RealMapPics = ftpHelper.ListDirectory(byoffPath + getPathNet(mWaferEwiApprove, "RealMapPic"));
                    List<string> RealRefpPics = ftpHelper.ListDirectory(byoffPath + getPathNet(mWaferEwiApprove, "RealRefpPic"));

                    if (MapPics.Count > 0)
                    {
                        MemoryStream pbMapPic = ftpHelper.DownloadFileToStream(MapPics[0]);

                        byte[] arr = new byte[pbMapPic.Length];
                        pbMapPic.Position = 0;
                        pbMapPic.Read(arr, 0, (int)pbMapPic.Length);
                        pbMapPic.Close();
                        dic["MapPic"] = Convert.ToBase64String(arr);

                    }
                    if (MapRefpPics.Count > 0)
                    {
                        MemoryStream pbMapRefpPic = ftpHelper.DownloadFileToStream(MapRefpPics[0]);
                        byte[] arr = new byte[pbMapRefpPic.Length];
                        pbMapRefpPic.Position = 0;
                        pbMapRefpPic.Read(arr, 0, (int)pbMapRefpPic.Length);
                        pbMapRefpPic.Close();
                        dic["MapRefpPic"] = Convert.ToBase64String(arr);
                    }
                    if (RealMapPics.Count > 0)
                    {
                        MemoryStream pbRealMapPic = ftpHelper.DownloadFileToStream(RealMapPics[0]);
                        byte[] arr = new byte[pbRealMapPic.Length];
                        pbRealMapPic.Position = 0;
                        pbRealMapPic.Read(arr, 0, (int)pbRealMapPic.Length);
                        pbRealMapPic.Close();
                        dic["RealMapPic"] = Convert.ToBase64String(arr);
                    }
                    if (RealRefpPics.Count > 0)
                    {
                        MemoryStream pbRealRefpPic = ftpHelper.DownloadFileToStream(RealRefpPics[0]);
                        byte[] arr = new byte[pbRealRefpPic.Length];
                        pbRealRefpPic.Position = 0;
                        pbRealRefpPic.Read(arr, 0, (int)pbRealRefpPic.Length);
                        pbRealRefpPic.Close();
                        dic["RealRefpPic"] = Convert.ToBase64String(arr);
                    }
                    dic["IsOk"] = true;
                    return dic;
                }               
            }
            catch (Exception ex)
            {
                   dic["Msg"] = ex.Message;
            }
            return dic;
        }
        private static string GetPathNet(WaferEwiHist waferEwiHist, string picPath)
        {
            return waferEwiHist.FAC_ID + @"\" + waferEwiHist.EQP_TYPE + @"\" + waferEwiHist.VENDER_ID + @"\" + waferEwiHist.WAFER_TYPE
                + @"\" + waferEwiHist.DIE_TYPE + @"\" + waferEwiHist.COLCT + @"\" + waferEwiHist.ROWCT + @"\" + waferEwiHist.FNLOC + @"\" + waferEwiHist.EWI_VER + @"\" + picPath;
        }
        private static string getPathNet(WaferEwi waferEwi, string picPath)
        {
            return waferEwi.FAC_ID + @"\" + waferEwi.EQP_TYPE + @"\" + waferEwi.VENDER_ID + @"\" + waferEwi.WAFER_TYPE
                + @"\" + waferEwi.DIE_TYPE + @"\" + waferEwi.COLCT + @"\" + waferEwi.ROWCT + @"\" + waferEwi.FNLOC + @"\" + waferEwi.EWI_VER + @"\" + picPath;
        }
        /// <summary>
        /// 创建WAFER_EWI，逻辑限制，不与更新放置在同一个接口
        /// </summary>
        /// <param name="waferEwi"></param>
        /// <returns></returns>
        public Dictionary<string,object> CreateEwi(WaferEwiHist waferEwi)
        {
            Dictionary<string, object> dic = new()
            {
                { "IsOk", false },
                { "Msg", "" }
            };
            List<WaferEwi> old = GetWEBQueryData("GetWaferEwi", "V200_0002", 
                ("EQP_TYPE", waferEwi.EQP_TYPE),
                ("FAC_ID", waferEwi.FAC_ID),
                ("VENDER_ID", waferEwi.VENDER_ID),
                ("WAFER_TYPE", waferEwi.WAFER_TYPE), 
                ("DIE_TYPE", waferEwi.DIE_TYPE),
                ("ROWCT", waferEwi.ROWCT), 
                ("COLCT", waferEwi.COLCT), 
                ("FNLOC", waferEwi.FNLOC)).ToList<WaferEwi>();
            //若版本存在做加1操作
            if (old.Count!=0)
            {
                int ewiVer = int.Parse(old[0].EWI_VER);
                waferEwi.EWI_VER = (ewiVer + 1 + "").PadLeft(4, '0');
            }
            else
            {
                waferEwi.EWI_VER = "0001";
            }
            //获取当前操作人员
           string user= _userService.GetUser();
            //上传图片
           string uoLoadFtppic = FtpUploadPic(waferEwi);
            if (uoLoadFtppic == "success")
            {
                TransactionHelper th = new TransactionHelper();
                if (old.Count > 0 &&( old[0].EWI_STATE != "Y" || old[0].EWI_STATE != "N"))
                {
                    old[0].EWI_STATE = "N";
                    old[0].REMARK = "新增版本，未审核版本自动锁定";
                    old[0].EVENT_USER = user;
                    old[0].EVENT_TIME = DateTime.Now;
                    th.AddUpdateTrans(old[0]);
                }
                WaferEwi newData = new WaferEwi()
                {
                    EQP_TYPE = waferEwi.EQP_TYPE,
                    FAC_ID = waferEwi.FAC_ID,
                    VENDER_ID = waferEwi.VENDER_ID,
                    WAFER_TYPE = waferEwi.WAFER_TYPE,
                    DIE_TYPE = waferEwi.DIE_TYPE,
                    ROWCT = waferEwi.ROWCT,
                    COLCT = waferEwi.COLCT,
                    FNLOC = waferEwi.FNLOC,
                    EWI_STATE = CommonConst.EWI_STATE.A,
                    EWI_VER = waferEwi.EWI_VER,
                    REFP_INFO = waferEwi.REFP_INFO,
                    REFP1_X = waferEwi.REFP1_X,
                    REFP1_Y = waferEwi.REFP1_Y,
                    REFP2_X = waferEwi.REFP2_X,
                    REFP2_Y = waferEwi.REFP2_Y,
                    REFP3_X = waferEwi.REFP3_X,
                    REFP3_Y = waferEwi.REFP3_Y,
                    REFP4_X = waferEwi.REFP4_X,
                    REFP4_Y = waferEwi.REFP4_Y,
                    FILE_ROT = waferEwi.FILE_ROT,
                    FILE_NO = waferEwi.FILE_NO,
                    FILE_VER = waferEwi.FILE_VER,
                    CREATE_USER = user,
                    CREATE_TIME = DateTime.Now,
                    EVENT_USER = user,
                    EVENT_TIME = DateTime.Now,
                    REMARK = waferEwi.REMARK,
                    DEPT_ID = "",
                };
                th.AddInsertTrans(newData);

                waferEwi.TIME_KEY = TimeUtil.GetNowDateTime_20();
                waferEwi.EWI_STATE = CommonConst.EWI_STATE.A;
                waferEwi.CREATE_USER = user;
                waferEwi.CREATE_TIME = DateTime.Now;
                waferEwi.EVENT_USER = user;
                waferEwi.EVENT_TIME = DateTime.Now;
                waferEwi.DEPT_ID = "";
                th.AddInsertTrans(waferEwi);
                int result = th.RunTransaction();

                if(result ==2|| result==3)
                {
                    dic["IsOk"] = true;
                }
            }
            else
            {
                dic["Msg"] = uoLoadFtppic;
            }
            return dic;
        }

        private static string FtpUploadPic(WaferEwiHist waferEwi)
        {
            string uploadPic;
            try {
                List<Models.FtpConfig> ftpList = tnt.Select<Models.FtpConfig>(("FTP_ID", "EMAP_WI"));

                string ip = ftpList[0].IP;
                string byoffPath = ftpList[0].PATH;
                string user = ftpList[0].USER_NAME;
                string password = ftpList[0].PASSWORD;
                string port = ftpList[0].PORT;
                FluentFtpHelper ftpHelper = new FluentFtpHelper(ip, int.Parse(port), user, password);

          
            if (waferEwi.pbMapPic==null || waferEwi.pbMapRefpPic==null || waferEwi.pbRealMapPic==null || waferEwi.pbRealRefpPic==null)
            {
                uploadPic = "缺少上传的图片佐证！";
                return uploadPic;
            }
            ftpHelper.Connect();
            if (ftpHelper.isConnected())
            {
                string MapPic_folder = GetPathNet(waferEwi, "MapPic");
                string MapRefpPic_folder = GetPathNet(waferEwi, "MapRefpPic");
                string RealMapPic_folder = GetPathNet(waferEwi, "RealMapPic");
                string RealRefpPic_folder = GetPathNet(waferEwi, "RealRefpPic");
                string MapPic_net = byoffPath + MapPic_folder + "/";
                string MapRefpPic_net = byoffPath + MapRefpPic_folder + "/";
                string RealMapPic_net = byoffPath + RealMapPic_folder + "/";
                string RealRefpPic_net = byoffPath + RealRefpPic_folder + "/";
                if (!ftpHelper.IsDirExists(MapPic_net))
                    ftpHelper.MakeDir(MapPic_net);
                if (!ftpHelper.IsDirExists(MapRefpPic_net))
                    ftpHelper.MakeDir(MapRefpPic_net);
                if (!ftpHelper.IsDirExists(RealMapPic_net))
                    ftpHelper.MakeDir(RealMapPic_net);
                if (!ftpHelper.IsDirExists(RealRefpPic_net))
                    ftpHelper.MakeDir(RealRefpPic_net);
                var pbRealMapPicStream = waferEwi.pbRealMapPic.OpenReadStream();
                bool result = ftpHelper.UploadFileFromStream(pbRealMapPicStream,"RealMapPic" + ".png", RealMapPic_net );
                pbRealMapPicStream.Close();
                var pbRealRefpPicStream = waferEwi.pbRealMapPic.OpenReadStream();
                bool result1 = ftpHelper.UploadFileFromStream(pbRealRefpPicStream, "RealRefpPic" + ".png", RealRefpPic_net);
                pbRealRefpPicStream.Close();
                var pbMapPicStream = waferEwi.pbRealMapPic.OpenReadStream();
                bool result2 = ftpHelper.UploadFileFromStream(pbMapPicStream, "MapPic" + ".png", MapPic_net );
                pbMapPicStream.Close();
                var pbMapRefpPicStream = waferEwi.pbRealMapPic.OpenReadStream();
                bool result3 = ftpHelper.UploadFileFromStream(pbMapRefpPicStream, "MapRefpPic" + ".png", MapRefpPic_net );
                pbMapRefpPicStream.Close();
                if (result && result1 && result2 && result3)
                {
                    uploadPic = "success";
                }
                else
                {
                    uploadPic=( "图片上传失败:" + result + " " + result1 + " " + result2 + " " + result3);
                }
            }
            else
            {
                uploadPic= "远程连接失败！";
            }
          
            }
            catch(Exception ex)
            {
                uploadPic = ex.Message;
            }
            return uploadPic;
        }
        /// <summary>
        /// 审核/锁定E-MAP
        /// </summary>
        /// <param name="waferEwi"></param>
        /// <returns></returns>
        public Dictionary<string, object> approveEwi(WaferEwiHist waferEwi)
        {
            Dictionary<string, object> dic = new()
            {
                { "IsOk", false },
                { "Msg", "" },
            };
            List<WaferEwi> currentData = GetWEBQueryData("GetWaferEwi", "V200_0003",
                ("EQP_TYPE", waferEwi.EQP_TYPE),
                ("FAC_ID", waferEwi.FAC_ID),
                ("VENDER_ID", waferEwi.VENDER_ID),
                ("WAFER_TYPE", waferEwi.WAFER_TYPE),
                ("EWI_VER",waferEwi.EWI_VER),
                ("DIE_TYPE", waferEwi.DIE_TYPE),
                ("ROWCT", waferEwi.ROWCT),
                ("COLCT", waferEwi.COLCT),
                ("FNLOC", waferEwi.FNLOC)).ToList<WaferEwi>();
            
            if (currentData[0].EWI_STATE != waferEwi.EWI_STATE)
            {
                dic["Msg"] = "当前状态已过期，请刷新界面!";
                return dic;
            }
            if(!waferEwi.IsLock)
            {
                if (waferEwi.EWI_STATE ==CommonConst.EWI_STATE.A)
                {
                    waferEwi.EWI_STATE = CommonConst.EWI_STATE.O1;
                }
                else if(waferEwi.EWI_STATE == CommonConst.EWI_STATE.O1)
                {
                    waferEwi.EWI_STATE = CommonConst.EWI_STATE.Y;
                }
            }
            else
            {
                waferEwi.EWI_STATE =CommonConst.EWI_STATE.N;
            }
            //验证权限！！！
            string user = _userService.GetUser();
            List<ApproveConfig> mEwiApproveUsers = tnt.Select<ApproveConfig>
                (("EQP_TYPE", waferEwi.EQP_TYPE),
                ("FAC_ID", waferEwi.FAC_ID),
                ("APPROVE_STATE", waferEwi.EWI_STATE),
                ("APPROVE_TYPE", "EWI"));
            bool res = false;
            if (mEwiApproveUsers.Count > 0)
            {
                for (var i = 0; i < mEwiApproveUsers.Count; i++)
                {
                    res = mEwiApproveUsers[i].USERS.Contains(user);
                    if (res)
                    {
                        break;
                    }
                }
            }
            if (res)
            {
                var tableName = "WAFER_EWI";
                TransactionHelper th = new TransactionHelper();

                //修改条件
                var vWhere = new List<(string, object)>();
                vWhere.Add(("EQP_TYPE", waferEwi.EQP_TYPE));
                vWhere.Add(("FAC_ID", waferEwi.FAC_ID));
                vWhere.Add(("VENDER_ID", waferEwi.VENDER_ID));
                vWhere.Add(("WAFER_TYPE", waferEwi.WAFER_TYPE));
                vWhere.Add(("DIE_TYPE", waferEwi.DIE_TYPE));
                vWhere.Add(("ROWCT",waferEwi.ROWCT ));
                vWhere.Add(("COLCT",waferEwi.COLCT ));
                vWhere.Add(("FNLOC", waferEwi.FNLOC));
                vWhere.Add(("EWI_VER", waferEwi.EWI_VER));

                //修改
                var updParam = new Dictionary<string, object>();
                updParam.Add("EWI_STATE", waferEwi.EWI_STATE);
                updParam.Add("EVENT_USER", user);
                updParam.Add("EVENT_TIME", DateTime.Now);
               
                waferEwi.TIME_KEY = TimeUtil.GetNowDateTime_20();
                waferEwi.EVENT_USER = user;
                waferEwi.EVENT_TIME = DateTime.Now;
                string sql = "";
                if (waferEwi.EWI_STATE == "O1")
                {
                    updParam.Add("CHECK_USER",user);
                    updParam.Add("CHECK_TIME",DateTime.Now);
                     sql = tnt.GetBean(_settings.ConnStr.DataBase.Key).GetSpliceUpdateSql(tableName, updParam, TntUtility.getEqualPar(vWhere.ToArray()));
                    waferEwi.CHECK_TIME = DateTime.Now;
                    waferEwi.CHECK_USER = user;
                }
                else if (waferEwi.EWI_STATE == "Y")
                {
                    updParam.Add("CONFIRM_USER", user);
                    updParam.Add("CONFIRM_TIME", DateTime.Now);
                     sql = tnt.GetBean(_settings.ConnStr.DataBase.Key).GetSpliceUpdateSql(tableName, updParam, TntUtility.getEqualPar(vWhere.ToArray()));

                    waferEwi.CONFIRM_TIME = DateTime.Now;
                    waferEwi.CONFIRM_USER = user;
                }
                else if(waferEwi.EWI_STATE == "N")
                {
                     sql = tnt.GetBean(_settings.ConnStr.DataBase.Key).GetSpliceUpdateSql(tableName, updParam, TntUtility.getEqualPar(vWhere.ToArray()));

                }
                th.AddSqlTrans(_settings.ConnStr.DataBase.Key, sql, updParam.Select(a => ValueTuple.Create(a.Key, a.Value)).Concat(vWhere.Select(b => ValueTuple.Create(b.Item1, b.Item2))).ToArray());
                th.AddInsertTrans(waferEwi);
                int result = th.RunTransaction();
                if(result==2)
                {
                    dic["IsOk"] = true;
                }
            }
            return dic;
        }


        /// <summary>
        /// 删除e-map wi信息
        /// </summary>
        /// <param name="waferEwi"></param>
        /// <returns></returns>
        public Dictionary<string,object> deleteEwi(WaferEwi waferEwi)
        {
            Dictionary<string, object> dic = new()
            {
                { "IsOk", false },
                { "Msg", false },
            };
            //验证权限！！！
            string user = _userService.GetUser();
            var mEwiApproveUsers = tnt.Select<ApproveConfig>
                (("EQP_TYPE", waferEwi.EQP_TYPE),
                ("FAC_ID", waferEwi.FAC_ID),
                //("APPROVE_STATE", waferEwi.EWI_STATE),
                ("APPROVE_TYPE", "EWI"));
            bool res = false;
            if (mEwiApproveUsers.Count > 0)
            {
                for (var i = 0; i < mEwiApproveUsers.Count; i++)
                {
                    res = mEwiApproveUsers[i].USERS.Contains(user);
                    if (res)
                    {
                        break;
                    }
                }
            }

            dic["IsOk"] = res;

            if (res)
            {
                TransactionHelper th = new TransactionHelper();

                th.AddDeleteTrans(waferEwi);
                WaferEwiHist data = new WaferEwiHist
                {
                    TIME_KEY = TimeUtil.GetNowDateTime_20(),
                    EQP_TYPE = waferEwi.EQP_TYPE,
                    FAC_ID = waferEwi.FAC_ID,
                    VENDER_ID = waferEwi.VENDER_ID,
                    WAFER_TYPE = waferEwi.WAFER_TYPE,
                    DIE_TYPE = waferEwi.DIE_TYPE,
                    ROWCT = waferEwi.ROWCT,
                    COLCT = waferEwi.COLCT,
                    FNLOC = waferEwi.FNLOC,
                    EWI_STATE = waferEwi.EWI_STATE,
                    EWI_VER = waferEwi.EWI_VER,
                    REFP_INFO = waferEwi.REFP_INFO,
                    REFP1_X = waferEwi.REFP1_X,
                    REFP1_Y = waferEwi.REFP1_Y,
                    REFP2_X = waferEwi.REFP2_X,
                    REFP2_Y = waferEwi.REFP2_Y,
                    REFP3_X = waferEwi.REFP3_X,
                    REFP3_Y = waferEwi.REFP3_Y,
                    REFP4_X = waferEwi.REFP4_X,
                    REFP4_Y = waferEwi.REFP4_Y,
                    FILE_ROT = waferEwi.FILE_ROT,
                    FILE_NO = waferEwi.FILE_NO,
                    FILE_VER = waferEwi.FILE_VER,
                    CREATE_USER = waferEwi.CREATE_USER,
                    CREATE_TIME = waferEwi.CREATE_TIME,
                    CHECK_USER = waferEwi.CHECK_USER,
                    CHECK_TIME = waferEwi.CHECK_TIME,
                    CONFIRM_USER = waferEwi.CONFIRM_USER,
                    CONFIRM_TIME = waferEwi.CONFIRM_TIME,
                    EVENT_USER = _userService.GetUser(),
                    EVENT_TIME = DateTime.Now,
                    REMARK = waferEwi.REMARK,
                    DEPT_ID = waferEwi.DEPT_ID
                };
                th.AddInsertTrans(data);
                int result = th.RunTransaction();
                if (result == 2)
                {
                    dic["Msg"] = true;
                }
            }
          
              
           
            return dic;
        }

        #endregion
    }
}
