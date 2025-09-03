using Microsoft.AspNetCore.Mvc;
using Nebula.EAP.Core.Common.Utilities;
using Nebula.EAP.EC3I.WebApi.Models;
using Nebula.Next.Common.RedisCommon;
using Nebula.Next.Common.Utilities;
using Newtonsoft.Json;
using System;
using System.Data;
using TNT.Engine.WebQuery;

namespace Nebula.EAP.EC3I.WebApi.Services
{
    /// <summary>
    /// 
    /// </summary>
    public class InterLockSrv
    {
        readonly WebQueryCenter _dataCenter;
        readonly Msg _msg;
        /// <summary>
        /// 
        /// </summary>
        /// <param name="dataCenter"></param>
        /// <param name="msg"></param>
        public InterLockSrv([FromServices] WebQueryCenter dataCenter,[FromServices] Msg msg)
        {
            _dataCenter = dataCenter;
            _msg = msg;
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

                string sendMessage = JsonUtil.WriteRequestJson(messageKey, messageType, messageName, eapId, paraObj);

                string result = string.Empty;
                string resultDetail = string.Empty;
               
                var replyDataList = RcpSendMsg(sendMessage, eqpId);
                result = replyDataList.result;
                resultDetail = replyDataList.resultDetail;
                
                resultMessage = result;
                detailMessage = resultDetail;
            }
            catch 
            {
                resultMessage = CommonConst.ReplyMSG.Result_N;
            }
        }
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

    }
}
