using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Nebula.EAP.Core.Common.Utilities;
using Nebula.EAP.EC3I.WebApi.Authorization;
using Nebula.EAP.EC3I.WebApi.Exceptions;
using Nebula.EAP.EC3I.WebApi.Models;
using Nebula.EAP.EC3I.WebApi.Models.EESEntities;
using Nebula.Next.Common.Model;
using Nebula.Next.Common.RedisCommon;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using TNT.Engine;
using TNT.Engine.WebQuery;

namespace Nebula.EAP.EC3I.WebApi.Services
{
    /// <summary>
    /// EESWinform服务类
    /// </summary>
    public class EesWinformSrv: EesWinformBase
    {
        /// <summary>
        /// 消息类型
        /// </summary>
        public struct MessageType
        {
            /// <summary>
            /// 
            /// </summary>
            public const string Normal = "Normal";

            /// <summary>
            /// 
            /// </summary>
            public const string Execute = "Execute";

            /// <summary>
            /// 
            /// </summary>
            public const string Query = "Query";

            /// <summary>
            /// 
            /// </summary>
            public const string NonQueryLocal = "NonQueryLocal";

            /// <summary>
            /// 
            /// </summary>
            public const string NonQueryBatch = "NonQueryBatch";

            /// <summary>
            /// 
            /// </summary>
            public const string NonQueryBatchSql = "NonQueryBatchSql";

            /// <summary>
            /// 
            /// </summary>
            public const string NonQuery = "NonQuery";

            /// <summary>
            /// 
            /// </summary>
            public const string Procedure = "Procedure";

            /// <summary>
            /// 
            /// </summary>
            public const string NonProcedure = "NonProcedure"; 

            /// <summary>
            /// 
            /// </summary>
            public const string NonProcedureRetNum = "NonProcedureRetNum";

            /// <summary>
            /// 
            /// </summary>
            public const string HeartBeat = "HeartBeat";

            /// <summary>
            /// 
            /// </summary>
            public const string WebService = "WebService";

            /// <summary>
            /// 
            /// </summary>
            public const string HostMessage = "HostMessage";

            /// <summary>
            /// 
            /// </summary>
            public const string EMMessage = "EMMessage";
        }

        /// <summary>
        /// 主机消息名称
        /// </summary>
        public struct HostMessageName
        {
            /// <summary>
            /// 
            /// </summary>
            public const string ParaCheck = "ParaCheck";
        }

        private readonly AppSettings _settings;
        private readonly Msg _msg;
        private readonly TokenAuthenticationService _authService;

        /// <summary>
        /// 带参构造
        /// </summary>
        /// <param name="settings"></param>
        /// <param name="msg"></param>
        /// <param name="dataCenter"></param>
        /// <param name="log"></param>
        /// <param name="authService"></param>
        public EesWinformSrv(IOptions<AppSettings> settings,
             [FromServices] Msg msg,
             [FromServices] WebQueryCenter dataCenter, 
             [FromServices] Log log,
             [FromServices] TokenAuthenticationService authService) :base(settings, dataCenter, log)
        {
            _msg = msg;
            _settings = settings.Value;
            _authService = authService;
        }

        /// <summary>
        /// 登录
        /// </summary>
        /// <param name="message"></param>
        /// <param name="conrolName"></param>
        /// <param name="functionName"></param>
        /// <returns></returns>
        public string Login(RequestMessage message,string conrolName,string functionName)
        {
            message.Para.TryGetValue("USER_ID", out object uid);
            message.Para.TryGetValue("PASSWORD", out object password);
            message.Para.Remove("PASSWORD");
            string msg = ReceiveAndRoutingMessage(message);
            if (!string.IsNullOrEmpty(msg))
            {
                dynamic obj = JsonConvert.DeserializeObject(msg);
                object dt = obj["data"];
                if (dt != null)
                {
                    string pwd = ((JArray)dt)?.FirstOrDefault()["PASSWORD"]?.ToString();
                    if (pwd == password?.ToString())
                    {
                        string token = _authService.GetAuthenticatedForWinform(uid.ToString(), $"{conrolName}_{functionName}");
                        JsonSerializerSettings setting = new JsonSerializerSettings();
                        setting.NullValueHandling = NullValueHandling.Include;
                        string key = obj["key"];
                        string result = obj["result"];
                        string resultDetail = obj["resultDetail"];
                        msg = JsonConvert.SerializeObject(new { key, result, resultDetail, data = dt, token }, setting);
                    }
                }
            }
            return msg;
        }

        /// <summary>
        /// routing query logic
        /// </summary>
        /// <param name="request"></param>
        public string ReceiveAndRoutingMessage(RequestMessage request)
        {
            string result = string.Empty;
            try
            {
                switch (request.Type)
                {
                    case MessageType.Query:
                        result = QueryServer(request);
                        break;

                    case MessageType.NonQueryLocal:
                        result = NonQueryServerLocal(request);
                        break;

                    case MessageType.NonQueryBatch:
                        result = NonQueryServerBatch( request);
                        break;

                   case MessageType.NonQuery:
                        result = NonQueryServer(request);
                        break;
                   case MessageType.Execute:
                        result = NonQueryServer(request, true);
                        break;
                    case MessageType.Procedure: 
                        result = ProcedureServer( request);
                        break;

                    case MessageType.NonProcedure:
                        result = NonProcedureServer( request);
                        break;
                    case MessageType.NonProcedureRetNum:
                        result = NonProcedureServer(request, true);
                        break;

                    case MessageType.Normal:
                        string eapId;
                        string eqid = request.Para["EQP_ID"].ToString();
                        eapId = _msg.GetEqpScnioMapping(eqid);
                        if (!String.IsNullOrEmpty(eapId))
                        {
                            result = RpcSendMsg(request);
                        }
                        else
                        {
                            result = ReplyMessageToClient(request.Key, request.Name, "N", "Host Not Found Or Network Information Incomplete!", new DataTable());
                        }
                        break;

                    case MessageType.HostMessage:
                        result = ReplyMessageToClient(request.Key, request.Name, "", "", new DataTable());
                        if (request.Name == HostMessageName.ParaCheck)
                        {
                            /***
                            //ParaCheck(message);
                            */
                        }
                        break;
                }
                return result;
            }
            catch (EESMessageException ee)
            {
                _log.AddError(request?.Name ?? ee.Message, ee, request?.Key);
                throw;
            }
            catch (Exception ex)
            {
                result = CommonConst.ReplyMSG.Result_N;
                string resultDetail = string.Format("Query : [{0}] Error", request?.Name);
                result = ReplyMessageToClient(request?.Key ?? ex.GetType().ToString(), request?.Name ?? ex.Message, result, resultDetail, new DataTable());
                result = null;
                _log.AddError(request?.Name ?? ex.Message, ex, request?.Key);
                throw;
            }
        }

        
        private EESMessageException GetEESException(RequestMessage request, Exception ex,string type= "Query")
        {
            string result = CommonConst.ReplyMSG.Result_N;
            string resultDetail = string.Format("{0} : [{1}] Error", type,request.Name);
            result = ReplyMessageToClient(request?.Key ?? ex.GetType().ToString(), request?.Name ?? ex.Message, result, resultDetail, new DataTable());
            EESMessageException customExp = new EESMessageException(ex.Message, ex);
            customExp.LabelKey = request.Key;
            customExp.MessageKey = "ReplyMessageException"; 
            customExp.MessageBody = "Server Reply Message : " + result + "\n Reply Message Error!!";
            return customExp;
        }

        private string ReplyMessageToClient(string key, string messageName, string result, string resultDetail, DataTable dt)
        {
            _log.AddInfo("{messageName}", messageName);
            JsonSerializerSettings setting = new()
            {
                NullValueHandling = NullValueHandling.Include
            };
            string replyMessage = JsonConvert.SerializeObject(new { key, result, resultDetail, data = dt }, setting);
            return replyMessage;
        }

        #region QueryServer
        /// <summary>
        /// 
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        private string QueryServer(RequestMessage request)
        {
            DataTable dt_Reply = new DataTable();
            string result = string.Empty;
            string resultDetail = string.Empty;
            try
            {
                dt_Reply = _dataCenter.QueryDataTable(request.Name, request.Version,false, request.Para?.Select(x => (x.Key, x.Value)).ToArray());
                result = CommonConst.ReplyMSG.Result_Y;
                result = ReplyMessageToClient(request.Key, request.Name, result, resultDetail, dt_Reply);
                dt_Reply.Dispose();
                dt_Reply = null;
                resultDetail = null;
                return result;
            } catch (Exception ex)
            {
                dt_Reply = null;
                result = null;
                resultDetail = null;
                throw GetEESException(request, ex);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="request"></param>
        /// <param name="isCud"></param>
        /// <returns></returns>
        private string NonQueryServer( RequestMessage request, bool isCud = false)
        {
            DataTable dt_Reply = new DataTable();
            string result = string.Empty;
            string resultDetail = string.Empty;
            try
            {
                int rows = 0;
                if (isCud)
                {
                    rows = _dataCenter.QueryExecute(request.Name, request.Version, false,request.Para?.Select(x => (x.Key, x.Value)).ToArray());
                }
                else
                {
                    rows = _dataCenter.QueryDataTableReturnRows(request.Name, request.Version, false,request.Para?.Select(x => (x.Key, x.Value)).ToArray());
                }
                if (rows > 0)
                {
                    result = CommonConst.ReplyMSG.Result_Y;
                }
                else
                {
                    result = CommonConst.ReplyMSG.Result_N;
                    resultDetail = "This Query : " + request.Name + ", fail";
                }
                result = ReplyMessageToClient( request.Key, request.Name, result, resultDetail, dt_Reply);
                dt_Reply.Dispose();
                dt_Reply = null;
                resultDetail = null;
                return result;
            }
            catch (Exception ex)
            {
                dt_Reply = null;
                result = null;
                resultDetail = null;
                throw GetEESException(request, ex);
            }
        }


        private string NonQueryServerLocal( RequestMessage request)
        {
            DataTable dt_Reply = new DataTable();
            string result = string.Empty;
            string resultDetail = string.Empty;
            try
            {
                NonQueryServerLocalDB(request, out result, out resultDetail);
                result = ReplyMessageToClient(request.Key, request.Name, result, resultDetail, dt_Reply);
                dt_Reply.Dispose();
                dt_Reply = null;
                resultDetail = null;
                return result;
            }
            catch (Exception ex)
            {
                dt_Reply = null;
                result = null;
                resultDetail = null;
                throw GetEESException(request, ex);
            }
        }

        private string NonQueryServerBatch( RequestMessage request)
        {
            DataTable dt_Reply = new DataTable();
            string result = string.Empty;
            string resultDetail = string.Empty;
            try
            {
                if (request.Name != null)
                {
                    string param = request.Para["param1"].ToString();
                    Dictionary<string, bool> sqls = (Dictionary<string, bool>)JsonUtil.JsonToObject(param, new Dictionary<string, bool>());
                    TransactionBatchHelper helper = new TransactionBatchHelper();
                           
                    bool e_ress = true;
                    foreach (var item in sqls)
                    {
                        int e_res = helper.RunSqlTrans(_connKey, item.Key.ToString());
                        if (item.Value&& e_res <= 0)
                        {
                            e_ress = false;
                        }
                    }
                    if (e_ress)
                    {
                        result = CommonConst.ReplyMSG.Result_Y;
                        helper.CommitTransaction();
                    }
                    else
                    {
                        helper.RollBackTransaction();
                        result = CommonConst.ReplyMSG.Result_N;
                        resultDetail = "";
                    }
                }
                else
                {
                    result = CommonConst.ReplyMSG.Result_N;
                    resultDetail = "This Query : " + request.Name + ", not existed";
                }

                result = ReplyMessageToClient( request.Key, request.Name, result, resultDetail, dt_Reply);
                dt_Reply.Dispose();
                dt_Reply = null;
                resultDetail = null;
                return result;
            }
            catch (Exception ex)
            {
                dt_Reply = null;
                result = null;
                resultDetail = null;
                throw GetEESException(request, ex);
            } 
        }

        private void NonQueryServerLocalDB(RequestMessage request, out string result, out string resultDetail)
        {
            switch (request.Name)
            {
                case "BatchInsertRecipeParaSpec":
                    BatchInsertRecipeParaSpec(request, out result, out resultDetail);
                    break;

                case "RecipeApprove":
                    PPBodyRebuild(request, out result, out resultDetail);
                    break;
                case "GetSqlType":
                    result = CommonConst.ReplyMSG.Result_Y ;
                    resultDetail =_settings.ConnStr.DataBase.Type.ToString();
                    break;
                default:
                    result = CommonConst.ReplyMSG.Result_N;
                    resultDetail = "This Query : " + request.Name + ", not existed";
                    break;
            }
        }

        #endregion QueryServer

        #region ProcedureServer
        private string ProcedureServer(RequestMessage request)
        {
            DataTable dt_Reply = new DataTable();
            string result = string.Empty;
            string resultDetail = string.Empty;
            try
            {
                
                var param = request.Para.Select(x => ValueTuple.Create(x.Key, x.Value)).ToArray();
                string connKey = _connKey ;
                if (!string.IsNullOrEmpty(request.Version) && tnt.ContainsKey(request.Version))
                {
                    connKey = request.Version;
                }
                dt_Reply = _dataCenter.ProcedureDataTable(request.Name, connKey,false, param);
                result = CommonConst.ReplyMSG.Result_Y;
                result = ReplyMessageToClient( request.Key, request.Name, result, resultDetail, dt_Reply);
                dt_Reply.Dispose();
                dt_Reply = null;
                resultDetail = null;
                return result;
            }
            catch (Exception ex)
            {
                dt_Reply = null;
                result = null;
                resultDetail = null;
                throw GetEESException(request, ex, "Procedure");
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="request"></param>
        /// <param name="returnNum">存储过程是否要增加out 参数ResultNum,用于记录执行影响行数</param>
        /// <returns></returns>
        private string NonProcedureServer( RequestMessage request, bool returnNum = false)
        {
            DataTable dt_Reply = new DataTable();
            string result = string.Empty;
            string resultDetail = string.Empty;
            try
            {
                string connKey = _connKey;
                if (!string.IsNullOrEmpty(request.Version) && tnt.ContainsKey(request.Version))
                {
                    connKey = request.Version;
                }
                var param = request.Para.Select(x => ValueTuple.Create(x.Key, x.Value)).ToArray();
                int rows = 0;
                if (returnNum)
                {
                    rows = _dataCenter.ProcedureReturnNum(request.Name, connKey, false, param);
                }
                else
                {
                    rows = _dataCenter.ProcedureNonQuery(request.Name, connKey, false, param);//它总是返回1,不确定存储过程是否真的执行成功
                }
                if (rows > 1)
                {
                    result = CommonConst.ReplyMSG.Result_Y;
                }
                else
                {
                    result = CommonConst.ReplyMSG.Result_N;
                    resultDetail = "This Procedure : " + request.Name + ", fail";
                }

                result = ReplyMessageToClient( request.Key, request.Name, result, resultDetail, dt_Reply);
                dt_Reply.Dispose();
                dt_Reply = null;
                resultDetail = null;
                return result;
            }
            catch (Exception ex)
            {
                dt_Reply = null;
                result = null;
                resultDetail = null;
                throw GetEESException(request, ex, "NonProcedure");
            }
        }
        #endregion ProcedureServer

        #region RpcSendMsg

        /// <summary>
        /// rpc发送消息
        /// </summary>
        /// <param name="Request"></param>
        /// <returns></returns>
        private string RpcSendMsg(RequestMessage Request)
        {
            DataTable dt_Reply = new DataTable();
            string result = string.Empty;
            string resultDetail = string.Empty;
            try
            {

                //取得EqpID
                string eqid = Request.Para["EQP_ID"].ToString();
                string message = JsonConvert.SerializeObject(Request);
                _log.AddInfo($"{eqid} Receive To Redis Msg:{message}", Request.Key, Request.Name);

                //调用Redis RPC
                var res = RcpSendMsg(message, eqid);
                result = res.result;
                resultDetail = res.resultDetail;
                dt_Reply = res.data;

                _log.AddInfo($"{eqid} Send To Redis Msg Result:{res.result}", Request.Key, Request.Name);
                result = ReplyMessageToClient(Request.Key, Request.Name, result, resultDetail, dt_Reply);
                return result;
            }
            catch (Exception ex)
            {
                result = CommonConst.ReplyMSG.Result_N;
                resultDetail = string.Format("MsgName : [{0}] Error: {1}", Request.Name, ex.Message);
                result = ReplyMessageToClient(Request?.Key ?? ex.GetType().ToString(), Request?.Name ?? ex.Message, result, resultDetail, dt_Reply);
                EESMessageException customExp = new EESMessageException(ex.Message, ex);
                customExp.LabelKey = Request.Key;
                customExp.MessageKey = "RpcSendMsg ReplyMessageException";
                customExp.MessageBody = "Server Reply Message : " + result + "\n Reply Message Error!!";
                dt_Reply = null;
                result = null;
                resultDetail = null;
                throw customExp;
            }
        }
        #endregion RpcSendMsg

        #region NormalMessage
        /// <summary>
        /// Rpc发送消息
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

    }


}
