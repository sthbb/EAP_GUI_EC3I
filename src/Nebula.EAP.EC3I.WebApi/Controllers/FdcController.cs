using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Nebula.EAP.EC3I.WebApi.Authorization;
using Nebula.EAP.EC3I.WebApi.Models;
using Nebula.EAP.EC3I.WebApi.Services;
using Nebula.Next.Common.Model;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

namespace Nebula.EAP.EC3I.WebApi.Controllers
{
    /// <summary>
    /// FDC相关接口（暂未使用）
    /// </summary>
    [ApiController]
    [Route("api/[controller]/[action]")]
    public class FdcController : ControllerBase
    {
        private readonly FdcSrv _fdcSrv;
        /// <summary>
        /// 
        /// </summary>
        /// <param name="fdcSrv"></param>
        public FdcController(FdcSrv fdcSrv)
        {
            _fdcSrv = fdcSrv;
        }

        /// <summary>
        /// 暂未使用
        /// </summary>
        /// <param name="modelId"></param>
        /// <param name="eqpId"></param>
        /// <returns></returns>
        [HttpGet]
        public IEnumerable GetAllTraceIdInFact(string modelId, string eqpId)
        {
            List<SelectComboxVM> col = new List<SelectComboxVM>();
            try
            {
                col = _fdcSrv.GetAllTraceIdInFactByModelAndEqp(modelId, eqpId);
            }
            catch
            {
                //9
            }

            return col;
        }
        /// <summary>
        /// 暂未使用
        /// </summary>
        /// <param name="traceId"></param>
        /// <param name="modelId"></param>
        /// <param name="eqpId"></param>
        /// <param name="currentPage"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        [HttpGet]
        public IActionResult GetCustFdcBaseRuleByTraceId(string traceId, string modelId, string eqpId, int currentPage, int pageSize)
        {
            Dictionary<string, object> dic = new Dictionary<string, object>
                        {
                            { CommonConst.ResultKey.RecordsTotal,0},
                            { CommonConst.ResultKey.RecordsFiltered, 0},
                            { CommonConst.ResultKey.List, null },
                            { CommonConst.ResultKey.IsOk, false },
                            { CommonConst.ResultKey.Msg, string.Empty }

            };
            try
            {
                var custFdcRuleConfigs = _fdcSrv.GetCustFdcRuleConfigByTraceId(traceId, modelId, eqpId);
                var custFdcRuleConfigsFiltered = custFdcRuleConfigs.Skip(currentPage == 0 ? 0 : ((currentPage - 1) * pageSize)).Take(pageSize).ToList();

                dic[CommonConst.ResultKey.RecordsTotal] = custFdcRuleConfigs.Count;
                dic[CommonConst.ResultKey.RecordsFiltered] = custFdcRuleConfigsFiltered.Count;
                dic[CommonConst.ResultKey.List] = custFdcRuleConfigsFiltered;
                dic[CommonConst.ResultKey.IsOk] = true;
            }
            catch (Exception ex)
            {
                dic[CommonConst.ResultKey.IsOk] = false;
                dic[CommonConst.ResultKey.Msg] = ex.Message;
            }

            return Ok(dic);
        }
        /// <summary>
        /// 暂未使用
        /// </summary>
        /// <param name="modelId"></param>
        /// <param name="paraAttr"></param>
        /// <returns></returns>
        [HttpGet]
        public IEnumerable GetCustFdcBaseParaByAttr(string modelId, string paraAttr)
        {
            List<TransferBoxVM> col = new List<TransferBoxVM>();
            try
            {
                col = _fdcSrv.GetCustFdcBasePara(modelId, paraAttr);
            }
            catch 
            {
                // 8
            }

            return col;
        }

        /// <summary>
        /// 暂未使用
        /// </summary>
        /// <param name="custFdcRuleCfgView"></param>
        /// <returns></returns>
        [HttpPost]
        public IActionResult SaveCustFdcBaseRule(CustFdcRuleConfigView custFdcRuleCfgView)
        {
            Dictionary<string, object> dic = new Dictionary<string, object>
            {
                { CommonConst.ResultKey.IsOk, false},
                { CommonConst.ResultKey.Msg, null }
            };

            try
            {
                string msg = string.Empty;
                bool res = _fdcSrv.SaveCustFdcBaseRule(custFdcRuleCfgView, ref msg);

                dic[CommonConst.ResultKey.IsOk] = res;
                dic[CommonConst.ResultKey.Msg] = res ? "执行成功" : "执行失败," + msg;
            }
            catch (Exception ex)
            {
                dic[CommonConst.ResultKey.IsOk] = false;
                dic[CommonConst.ResultKey.Msg] = ex.Message;
            }

            return Ok(dic);
        }
        /// <summary>
        /// 暂未使用
        /// </summary>
        /// <param name="modelId"></param>
        /// <returns></returns>
        [HttpGet]
        public IEnumerable GetEqpReportLink(string modelId)
        {
            List<PullDownGridVM> col = new List<PullDownGridVM>();
            try
            {
                col = _fdcSrv.GetEqpReportLink(modelId);
            }
            catch 
            {
                // 5
            }

            return col;
        } 

    }
}
