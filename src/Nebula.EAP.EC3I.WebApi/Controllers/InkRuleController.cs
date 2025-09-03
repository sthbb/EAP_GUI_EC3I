using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Nebula.EAP.EC3I.WebApi.Models;
using Nebula.EAP.EC3I.WebApi.Services;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using TNT.Engine;
using TNT.Engine.WebQuery;
using WebApiExtends.Logging;

namespace Nebula.EAP.EC3I.WebApi.Controllers
{
    /// <summary>
    /// 
    /// </summary>
    [ApiController]
    [Authorize(Roles = "INK_MGMT|1")]
    [Route("api/[controller]/[action]")]
    public class InkRuleController : ControllerBase
    {
        private readonly WebQueryCenter _dataCenter;
        private readonly InkRuleSrv _inkRuleSrv;

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="dataCenter"></param>
        /// <param name="inkRuleSrv"></param>
        public InkRuleController([FromServices] WebQueryCenter dataCenter, [FromServices] InkRuleSrv inkRuleSrv)
        {
            _dataCenter = dataCenter;
            _inkRuleSrv = inkRuleSrv;
        }
        private string UserId { get { return HttpContext.User.Claims.SingleOrDefault(c => c.Type == ClaimTypes.NameIdentifier)?.Value; } }

        #region 查询
        /// <summary>
        /// 获取所有Ink规则信息列表
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Authorize(Roles = "INK_RULE|1")]
        public ActionResult GetAllInkRuleList()
        {
            try
            {
                var res = _inkRuleSrv.GetAllInkRuleList();
                return Ok(res);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        /// <summary>
        /// 获取Ink规则信息列表
        /// </summary>
        /// <param name="inkWay"></param>
        /// <param name="inkType"></param>
        /// <param name="inkTurns"></param>
        /// <param name="pager"></param>
        /// <returns></returns>
        [HttpGet]
        [Authorize(Roles = "INK_RULE|1")]
        public ActionResult GetInkRuleList(string inkWay, string inkType, string inkTurns, [FromQuery] Pager pager = default)
        {
            try
            {
                var res = _inkRuleSrv.GetInkRuleList(inkWay, inkType, inkTurns, pager);
                return Ok(res);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        #endregion

        #region 编辑保存
        /// <summary>
        /// 新增/编辑 Ink规则
        /// </summary>
        /// <param name="InkRule"></param>
        /// <returns></returns>
        [HttpPost]
        [Authorize(Roles = "INK_RULE|1")]
        public ActionResult SaveOrUpdateRule(InkRule InkRule)
        {
            Dictionary<string, object> dic = new Dictionary<string, object>
            {
                { CommonConst.ResultKey.IsOk, false},
                { CommonConst.ResultKey.Msg, null }
            };

            try
            {
                string msg = string.Empty;
                bool res = _inkRuleSrv.SaveOrUpdateInkRule(InkRule, UserId, ref msg);

                dic[CommonConst.ResultKey.IsOk] = res;
                dic[CommonConst.ResultKey.Msg] = msg;
            }
            catch (Exception ex)
            {
                dic[CommonConst.ResultKey.IsOk] = false;
                dic[CommonConst.ResultKey.Msg] = ex.Message;
            }
            return Ok(dic);
        }
        #endregion

        #region 删除
        /// <summary>
        /// 删除 INK规则
        /// </summary>
        /// <param name="ruleId"></param>
        /// <returns></returns>
        [HttpDelete]
        [Authorize(Roles = "INK_RULE|1")]
        public ActionResult DelInkRule(string ruleId)
        {
            Dictionary<string, object> dic = new Dictionary<string, object>
            {
                { CommonConst.ResultKey.IsOk, false},
                { CommonConst.ResultKey.Msg, null }
            };

            try
            {
                string msg = string.Empty;
                bool res = _inkRuleSrv.DelInkRule(ruleId, UserId, ref msg);

                dic[CommonConst.ResultKey.IsOk] = res;
                dic[CommonConst.ResultKey.Msg] = msg;
            }
            catch (Exception ex)
            {
                dic[CommonConst.ResultKey.IsOk] = false;
                dic[CommonConst.ResultKey.Msg] = ex.Message;
            }
            return Ok(dic);
        }
        #endregion
    }
}
