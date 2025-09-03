using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Nebula.EAP.EC3I.WebApi.Models;
using Nebula.EAP.EC3I.WebApi.Models._ViewEntities;
using Nebula.EAP.EC3I.WebApi.Models._ViewPPCEntities;
using Nebula.Next.Common.Model;
using Nebula.Next.Common.RedisCommon;
using Nebula.Next.Utilities.PPCHelper;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using TNT.Engine.Utilities;
using TNT.Engine.WebQuery;

namespace Nebula.EAP.EC3I.WebApi.Services
{
    /// <summary>
    /// Golden程序 相关服务类
    /// </summary>
    public class GoldenRecipeCompareSrv
    {
        private readonly RecipeSrv _recipeSrv;
        private readonly WebQueryCenter _dataCenter;
        private readonly AppSettings _settings;

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="settings"></param>
        /// <param name="dataCenter"></param>
        /// <param name="recipeSrv"></param>
        public GoldenRecipeCompareSrv(IOptions<AppSettings> settings, [FromServices] WebQueryCenter dataCenter, RecipeSrv recipeSrv)
        {
            _settings = settings.Value;
            _dataCenter = dataCenter;
            _recipeSrv = recipeSrv;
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
        /// PPC手动校验 获取Golden程序编号及版本
        /// </summary>
        /// <param name="eqpType"></param>
        /// <param name="modelId"></param>
        /// <param name="prodType"></param>
        /// <returns></returns>
        public Dictionary<string, object> GetGoldenRecipeList(string eqpType, string modelId, string prodType)
        {
            var list = GetWEBQueryData("GetGoldenRecipeList", _dataCenter.GetDefaultVer(),
                                        ("EQP_TYPE", eqpType),
                                        ("MODEL_ID", modelId),
                                        ("PROD_TYPE", prodType)).ToList();
            int total = list?.Count > 0 ? list.Count : 0;

            return new Dictionary<string, object>
            {
                { CommonConst.ResultKey.IsOk, true },
                { CommonConst.ResultKey.Msg, "" },
                { CommonConst.ResultKey.RecordsTotal, total},
                { CommonConst.ResultKey.List, list },
            };
        }

        /// <summary>
        /// 执行程序比对
        /// </summary>
        /// <param name="compareItem"></param>
        /// <returns></returns>
        public Dictionary<string, object> ExecGoldenRecipeCompare(RecipeCompareV compareItem)
        {
            Dictionary<string, object> dic = _recipeSrv.InitDic();
            dic.Add(CommonConst.ResultKey.Dict, null); 

            //声明返回变量
            string result = string.Empty;
            string resultDetail = string.Empty;
            DataSet resultCheckDt = new();

            int requestCount = 0;
            int successCount = 0;
            int failureCount = 0;  
            do
            {
                requestCount++;
                // 发送请求
                _recipeSrv.SendPPCMessage("", CommonConst.NormalMessageName.PPCManualCheckRequest, "", _settings.ExternalSrvInfo.ppc.ServerName, compareItem, ref result, ref resultDetail, ref resultCheckDt);

                // 处理请求结果
                bool isSuccess = CommonConst.ReplyMSG.Result_Y.Equals(result);
                dic[CommonConst.ResultKey.IsOk] = isSuccess;
                dic[CommonConst.ResultKey.Msg] = result == null ? "TimeOut, No Data!" : resultDetail;

                // 计数
                if (isSuccess)
                {
                    successCount++;
                }
                else
                {
                    failureCount++;
                }

            } while (requestCount < 2 && !CommonConst.ReplyMSG.Result_Y.Equals(result));


            if (CommonConst.ReplyMSG.Result_Y.Equals(result))
            { 
                dic[CommonConst.ResultKey.Msg] = "比对成功";
                dic[CommonConst.ResultKey.Dict] = resultCheckDt;
            }
            else if (CommonConst.ReplyMSG.Result_N.Equals(result))
            { 
                dic[CommonConst.ResultKey.Msg] = string.IsNullOrEmpty(resultDetail)? "比对失败" : resultDetail;
            }
            else if (CommonConst.ReplyMSG.Result_C.Equals(result))
            { 
                dic[CommonConst.ResultKey.Msg] = string.IsNullOrEmpty(resultDetail)? "通讯中断" : resultDetail;
            } 
             
            return dic;
        }

        
    }
}
