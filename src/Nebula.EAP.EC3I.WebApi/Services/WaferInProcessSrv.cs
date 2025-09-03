using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Nebula.Next.Common.Model;
using System.Data;
using System;
using TNT.Engine.WebQuery;
using System.Collections.Generic;
using Nancy.Session;
using Nebula.EAP.EC3I.WebApi.Models;
using WebApiExtends.Logging;
using System.Linq;
using TNT.Engine;
using Nebula.Next.Common.RedisCommon;
using NPOI.SS.Formula.Functions;
using Log = Nebula.Next.Common.RedisCommon.Log;
using System.Text.Json.Nodes;
using Newtonsoft.Json.Linq;
using TNT.Engine.Utilities;
using Nebula.EAP.EC3I.WebApi.Models._ViewEntities;
using Newtonsoft.Json;
using System.Threading.Tasks;
using System.Threading;
using System.Runtime.InteropServices.JavaScript;
using Nebula.EAP.EC3I.WebApi.Models.Chart;
using Microsoft.AspNetCore.SignalR;
using Org.BouncyCastle.Ocsp;
using Nancy.Json;
using System.Text.Json.Serialization;
using System.Reflection;
using Nancy;
using NPOI.POIFS.FileSystem;
using System.Collections;
using Quartz.Util;
using Nebula.EAP.Core.Common.Utilities;
using System.Collections.Concurrent;

namespace Nebula.EAP.EC3I.WebApi.Services
{
    /// <summary>
    /// 查询机台正在作业Wafer 服务类
    /// </summary>
    public class WaferInProcessSrv
    {
        private readonly Basic _basic;
        private readonly WebQueryCenter _dataCenter;

        /// <summary>
        /// 构造函数
        /// </summary> 
        /// <param name="basic"></param>
        /// <param name="dataCenter"></param>
        public WaferInProcessSrv( Basic basic, [FromServices] WebQueryCenter dataCenter)
        {
            _basic = basic; 
            _dataCenter = dataCenter; 
        }

        /// <summary>
        /// 封装函数 使用dataCenter查询SQL语句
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
        /// 根据设备查询正在作业的Wafer
        /// </summary>
        /// <param name="connectionId"></param>
        /// <param name="facId"></param>
        /// <param name="eqpType"></param>
        /// <param name="modelId"></param>
        /// <param name="eqpId"></param>
        /// <returns></returns>
        public Dictionary<string, object> GetWaferInProcessByEqpId(
            string connectionId, string facId, string eqpType, string modelId, string eqpId)
        {
            Dictionary<string, object> dic = new Dictionary<string, object>
            {
                { CommonConst.ResultKey.IsOk, false },
                { CommonConst.ResultKey.Msg, "" },
                { CommonConst.ResultKey.Dict, null },
                { "waferGoodCode","" },
                { "waferNullCode","" }
            };
            var waferInfo = GetWEBQueryData("GetWaferInProcessByEqpId", _dataCenter.GetDefaultVer(),
                                        ("FAC_ID", facId),
                                        ("EQP_TYPE", eqpType),
                                        ("MODEL_ID", modelId),
                                        ("EQP_ID", eqpId)).ToList<WaferMap>().FirstOrDefault();

            if (null == waferInfo) {
                dic[CommonConst.ResultKey.IsOk] = false ;
                dic[CommonConst.ResultKey.Msg] = "未查询到机台正在作业的Wafer!";
                return dic;
            }

            //format bin code list
            waferInfo.BIN_LIST = WaferMapUtil.FormatStrBinList(waferInfo.BIN_LIST?.ToString());
            //获取好品编码
            dic["waferGoodCode"] = WaferMapUtil.GetWaferInkGoodStr(waferInfo);
            //获取空编码
            dic["waferNullCode"] = WaferMapUtil.GetWaferInkEmptyStr(waferInfo);

            // 增加需要SingalR推送历史点的组ID,客户端ID
            if (!string.IsNullOrEmpty(connectionId)) {
                _basic.AddClientIdSignalR($"{waferInfo.EQP_ID},{connectionId}");
            }            

            dic[CommonConst.ResultKey.IsOk] = true;
            dic[CommonConst.ResultKey.Msg] = "查询成功";
            dic[CommonConst.ResultKey.Dict] = waferInfo;
            return dic;
        }

    }
}
