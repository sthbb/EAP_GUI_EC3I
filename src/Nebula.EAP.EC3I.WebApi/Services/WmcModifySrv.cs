using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Nebula.EAP.EC3I.WebApi.Models;
using Nebula.Next.Common.Model;
using System.Collections.Generic;
using System.Data;
using System;
using TNT.Engine.WebQuery;
using Nebula.EAP.EC3I.WebApi.Models._ViewWmcEntities;
using Newtonsoft.Json;
using WebApiExtends.Logging;
using TNT.Engine;

namespace Nebula.EAP.EC3I.WebApi.Services
{
    /// <summary>
    /// WaferMap转换 服务类
    /// </summary>
    public class WmcModifySrv
    {
        private readonly RecipeSrv _recipeSrv;
        private readonly AppSettings _settings;
        private readonly WebQueryCenter _dataCenter; 

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="settings"></param> 
        /// <param name="dataCenter"></param>
        /// <param name="recipeSrv"></param>
        public WmcModifySrv(IOptions<AppSettings> settings, [FromServices] WebQueryCenter dataCenter, RecipeSrv recipeSrv)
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
        /// 获取未转换 WaferId
        /// MAP 转换界面(预览)
        /// </summary>
        /// <param name="custId"></param>
        /// <param name="ruleId"></param>
        /// <returns></returns>
        public Dictionary<string, object> GetBeforeWmcWaferIdList(string custId, string ruleId)
        { 
            Dictionary<string, object> dic = _recipeSrv.InitDic();
            //组装请求数据 
            WaferMapConvertFileV requestParam = new WaferMapConvertFileV()
            {
                CUST_ID = custId,
                CUST_RULE = ruleId,
                SUBSTRATE_TYPE = "WaferMap"
            };

            //声明返回变量
            string result = string.Empty;
            string resultMsg = string.Empty;
            DataTable resultDt = new();

            //发送请求
            _recipeSrv.SendWmcMessage("", CommonConst.NormalMessageName.WfMapPreConvertListInquiry, "", _settings.ExternalSrvInfo.wmc.ServerName, requestParam, ref result, ref resultMsg, ref resultDt);

            //处理请求结果 
            dic[CommonConst.ResultKey.IsOk] = CommonConst.ReplyMSG.Result_Y.Equals(result);
            dic[CommonConst.ResultKey.Msg] = result == null ? "TimeOut, No Data!" : resultMsg;
            if (CommonConst.ReplyMSG.Result_Y.Equals(result))
            {
                //{\"WAFER_MAP_FILES\":\"FA11-1111-01(4).txt\"}
                dic[CommonConst.ResultKey.List] = resultDt;
                dic[CommonConst.ResultKey.IsOk] = true;
                dic[CommonConst.ResultKey.Msg] = "查询成功";
            }
            else if (CommonConst.ReplyMSG.Result_N.Equals(result))
            {
                dic[CommonConst.ResultKey.IsOk] = false;
                dic[CommonConst.ResultKey.Msg] = string.IsNullOrEmpty(resultMsg) ? "查询失败" : resultMsg;
            }
            else if (CommonConst.ReplyMSG.Result_C.Equals(result))
            {
                dic[CommonConst.ResultKey.IsOk] = false;
                dic[CommonConst.ResultKey.Msg] = string.IsNullOrEmpty(resultMsg) ? "通讯中断" : resultMsg;
            }
            return dic;
        }

        /// <summary>
        /// 获取已转换 WaferId
        /// MAP 信息查询, MAP 变更履历
        /// </summary>
        /// <param name="custId"></param>
        /// <param name="ruleId"></param>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <returns></returns>
        public Dictionary<string, object> GetAfterWmcWaferIdList(string custId, string ruleId, string startTime, string endTime)
        {
            Dictionary<string, object> dic = _recipeSrv.InitDic();
            //组装请求数据 
            WaferMapConvertFileV requestParam = new WaferMapConvertFileV()
            {
                CUST_ID = custId,
                CUST_RULE = ruleId,
                START_TIME_KEY = Convert.ToDateTime(startTime).ToString("yyyyMMddHHmmssffffff"),
                END_TIME_KEY = Convert.ToDateTime(endTime).ToString("yyyyMMddHHmmssffffff"),
                SUBSTRATE_TYPE = "WaferMap"
            };

            //声明返回变量
            string result = string.Empty;
            string resultMsg = string.Empty;
            DataTable resultDt = new();

            //发送请求
            _recipeSrv.SendWmcMessage("", CommonConst.NormalMessageName.WfMapConvertedListInquiry, "", _settings.ExternalSrvInfo.wmc.ServerName, requestParam, ref result, ref resultMsg, ref resultDt);

            //处理请求结果 
            dic[CommonConst.ResultKey.IsOk] = CommonConst.ReplyMSG.Result_Y.Equals(result);
            dic[CommonConst.ResultKey.Msg] = result == null ? "TimeOut, No Data!" : resultMsg;
            if (CommonConst.ReplyMSG.Result_Y.Equals(result))
            {
                //[{\"WAFER_ID\":\"FA11-1111-01(7)\",\"CUST_ID\":\"JL_CUST_TEST\\\\R1\"}]
                dic[CommonConst.ResultKey.List] = resultDt;
                dic[CommonConst.ResultKey.IsOk] = true;
                dic[CommonConst.ResultKey.Msg] = "查询成功";
            }
            else if (CommonConst.ReplyMSG.Result_N.Equals(result))
            {
                dic[CommonConst.ResultKey.IsOk] = false;
                dic[CommonConst.ResultKey.Msg] = string.IsNullOrEmpty(resultMsg) ? "查询失败" : resultMsg;
            }
            else if (CommonConst.ReplyMSG.Result_C.Equals(result))
            {
                dic[CommonConst.ResultKey.IsOk] = false;
                dic[CommonConst.ResultKey.Msg] = string.IsNullOrEmpty(resultMsg) ? "通讯中断" : resultMsg;
            }
            return dic;
        }

        /// <summary>
        /// 获取 MAP变更前的文件内容 及 MAP变更后的WAFER图信息
        /// MAP 变更履历
        /// </summary>
        /// <param name="custId"></param>
        /// <param name="ruleId"></param>
        /// <param name="mapFileId"></param>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <param name="waferId"></param>
        /// <returns></returns>
        public Dictionary<string, object> GetWmcAfterComparisonResult(string custId, string ruleId, string mapFileId, string startTime, string endTime, string waferId)
        {
            Dictionary<string, object> dic = _recipeSrv.InitDic();
            //组装请求数据 
            WaferMapConvertFileV requestParam = new WaferMapConvertFileV()
            {
                WAFER_ID = waferId,
                MAPFILE_ID = mapFileId,
                CUST_ID = custId,
                CUST_RULE = ruleId,
                START_TIME_KEY = Convert.ToDateTime(startTime).ToString("yyyyMMddHHmmssffffff"),
                END_TIME_KEY = Convert.ToDateTime(endTime).ToString("yyyyMMddHHmmssffffff"),
                SUBSTRATE_TYPE = "WaferMap"
            };

            //声明返回变量
            string result = string.Empty;
            string resultMsg = string.Empty;
            DataTable resultDt = new();

            //发送请求
            _recipeSrv.SendWmcMessage("", CommonConst.NormalMessageName.WfMapConvertComparison, "", _settings.ExternalSrvInfo.wmc.ServerName, requestParam, ref result, ref resultMsg, ref resultDt);

            //处理请求结果 
            dic[CommonConst.ResultKey.IsOk] = CommonConst.ReplyMSG.Result_Y.Equals(result);
            dic[CommonConst.ResultKey.Msg] = result == null ? "TimeOut, No Data!" : resultMsg;
            if (CommonConst.ReplyMSG.Result_Y.Equals(result))
            {
                dic[CommonConst.ResultKey.List] = resultDt;
                dic[CommonConst.ResultKey.IsOk] = true;
                dic[CommonConst.ResultKey.Msg] = "查询成功";
            }
            else if (CommonConst.ReplyMSG.Result_N.Equals(result))
            {
                dic[CommonConst.ResultKey.IsOk] = false;
                dic[CommonConst.ResultKey.Msg] = string.IsNullOrEmpty(resultMsg) ? "查询失败" : resultMsg;
            }
            else if (CommonConst.ReplyMSG.Result_C.Equals(result))
            {
                dic[CommonConst.ResultKey.IsOk] = false;
                dic[CommonConst.ResultKey.Msg] = string.IsNullOrEmpty(resultMsg) ? "通讯中断" : resultMsg;
            }
            return dic;
        }

        /// <summary>
        /// 获取 单个 WaferId 文件内容
        /// MAP 信息查询
        /// </summary>
        /// <param name="custId"></param>
        /// <param name="ruleId"></param>
        /// <param name="mapFileId"></param>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <param name="waferId"></param>
        /// <returns></returns>
        public Dictionary<string, object> GetWmcBeforeComparisonResult(string custId, string ruleId, string mapFileId, string startTime, string endTime, string waferId)
        {
            Dictionary<string, object> dic = _recipeSrv.InitDic();
            //组装请求数据 
            WaferMapConvertFileV requestParam = new WaferMapConvertFileV()
            {
                WAFER_ID = waferId,
                MAPFILE_ID = mapFileId,
                CUST_ID = custId,
                CUST_RULE = ruleId,
                START_TIME_KEY = Convert.ToDateTime(startTime).ToString("yyyyMMddHHmmssffffff"),
                END_TIME_KEY = Convert.ToDateTime(endTime).ToString("yyyyMMddHHmmssffffff"),
                SUBSTRATE_TYPE = "WaferMap"
            };

            //声明返回变量
            string result = string.Empty;
            string resultMsg = string.Empty;
            DataTable resultDt = new();

            //发送请求
            _recipeSrv.SendWmcMessage("", CommonConst.NormalMessageName.WfMapInformationInquiry, "", _settings.ExternalSrvInfo.wmc.ServerName, requestParam, ref result, ref resultMsg, ref resultDt);

            //处理请求结果 
            dic[CommonConst.ResultKey.IsOk] = CommonConst.ReplyMSG.Result_Y.Equals(result);
            dic[CommonConst.ResultKey.Msg] = result == null ? "TimeOut, No Data!" : resultMsg;
            if (CommonConst.ReplyMSG.Result_Y.Equals(result))
            {
                dic[CommonConst.ResultKey.List] = resultDt;
                dic[CommonConst.ResultKey.IsOk] = true;
                dic[CommonConst.ResultKey.Msg] = "查询成功";
            }
            else if (CommonConst.ReplyMSG.Result_N.Equals(result))
            {
                dic[CommonConst.ResultKey.IsOk] = false;
                dic[CommonConst.ResultKey.Msg] = string.IsNullOrEmpty(resultMsg) ? "查询失败" : resultMsg;
            }
            else if (CommonConst.ReplyMSG.Result_C.Equals(result))
            {
                dic[CommonConst.ResultKey.IsOk] = false;
                dic[CommonConst.ResultKey.Msg] = string.IsNullOrEmpty(resultMsg) ? "通讯中断" : resultMsg;
            }
            return dic;
        }

        /// <summary>
        /// 预览 单个waferMap文件转换结果
        /// MAP 转换界面(预览)
        /// </summary>
        /// <param name="custId"></param>
        /// <param name="ruleId"></param> 
        /// <param name="waferId"></param>
        /// <param name="waferMapFileLines"></param>
        /// <returns></returns>
        public Dictionary<string, object> GetWmcPreComparisonResult(string custId, string ruleId, string waferId, string waferMapFileLines)
        {
            Dictionary<string, object> dic = _recipeSrv.InitDic();
            //组装请求数据 
            WaferMapConvertFileV requestParam = new WaferMapConvertFileV()
            {
                WAFER_ID = waferId,
                CUST_ID = custId,
                CUST_RULE = ruleId,
                WAFER_MAP_FILE_LINES = waferMapFileLines,
                SUBSTRATE_TYPE = "WaferMap"
            };

            //声明返回变量
            string result = string.Empty;
            string resultMsg = string.Empty;
            DataTable resultDt = new();

            //发送请求
            _recipeSrv.SendWmcMessage("", CommonConst.NormalMessageName.WfMapPreConverting, "", _settings.ExternalSrvInfo.wmc.ServerName, requestParam, ref result, ref resultMsg, ref resultDt);

            //处理请求结果 
            dic[CommonConst.ResultKey.IsOk] = CommonConst.ReplyMSG.Result_Y.Equals(result);
            dic[CommonConst.ResultKey.Msg] = result == null ? "TimeOut, No Data!" : resultMsg;
            if (CommonConst.ReplyMSG.Result_Y.Equals(result))
            {
                dic[CommonConst.ResultKey.List] = resultDt;
                dic[CommonConst.ResultKey.IsOk] = true;
                dic[CommonConst.ResultKey.Msg] = "预览成功";
            }
            else if (CommonConst.ReplyMSG.Result_N.Equals(result))
            {
                dic[CommonConst.ResultKey.IsOk] = false;
                dic[CommonConst.ResultKey.Msg] = string.IsNullOrEmpty(resultMsg) ? "预览失败" : resultMsg;
            }
            else if (CommonConst.ReplyMSG.Result_C.Equals(result))
            {
                dic[CommonConst.ResultKey.IsOk] = false;
                dic[CommonConst.ResultKey.Msg] = string.IsNullOrEmpty(resultMsg) ? "通讯中断" : resultMsg;
            }
            return dic;
        }

        /// <summary>
        /// WMC转换失败查询界面 查询
        /// </summary>
        /// <param name="waferId"></param>
        /// <param name="failedPath"></param>
        /// <param name="failedCount"></param>
        /// <param name="pager"></param>
        /// <returns></returns>
        public Dictionary<string, object> GetAllWmcFailedHistory(string waferId, string failedPath, string failedCount, [FromQuery] Pager pager = default)
        {
            List<WmcFailed_Query> list = GetWEBQueryData("GetDemoWmcFailedQuery", _dataCenter.GetDefaultVer(),
                    ("WAFER_ID", waferId),
                    ("FAILED_PATH", failedPath), 
                    ("FAILED_COUNT", Convert.ToInt32(failedCount)),
                    ("CURR_PAGE", pager.Page),
                    ("PAGE_SIZE", pager.Size))?.ToList<WmcFailed_Query>();
            int total = (int)(list?.Count > 0 ? list[0].TOTAL : 0);
            return new Dictionary<string, object>
            {
                { CommonConst.ResultKey.IsOk, true },
                { CommonConst.ResultKey.Msg, "查询成功" },
                { CommonConst.ResultKey.RecordsTotal, total},
                { CommonConst.ResultKey.List, list },
            };
        }
    }
}
