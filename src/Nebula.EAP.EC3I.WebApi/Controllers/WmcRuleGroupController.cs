using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Nebula.EAP.EC3I.WebApi.Authorization;
using Nebula.EAP.EC3I.WebApi.Models;
using Nebula.EAP.EC3I.WebApi.Models._ViewWmcEntities;
using Nebula.EAP.EC3I.WebApi.Services;
using Nebula.Next.Common.RedisCommon;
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
    /// WaferMapConvert Rule Group 控制层
    /// </summary>
    [ApiController]
    [Authorize(Roles = "WMC_MGMT|1")]
    [Route("api/[controller]/[action]")]
    [ApiExplorerSettings(GroupName = "WMC")]
    public class WmcRuleGroupController : ControllerBase
    {
        private readonly WmcRuleGroupSrv _wmcRuleGroupSrv;

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="wmcRuleGroupSrv"></param>
        public WmcRuleGroupController([FromServices] WmcRuleGroupSrv wmcRuleGroupSrv)
        {
            _wmcRuleGroupSrv = wmcRuleGroupSrv;
        }
        private string UserId { get { return HttpContext.User.Claims.SingleOrDefault(c => c.Type == ClaimTypes.NameIdentifier)?.Value; } }

        #region 查询    
        /// <summary>
        /// 下拉列表 获取所有WaferMap转换规则
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Authorize(Roles = "WMC_RULE_GROUP|1")]
        public IEnumerable GetAllGroupIdList()
        {
            var data = tnt.Select<WmcGroup>().AsEnumerable();
            var query = (from x in data
                         select new SelectComboxVM
                         {
                             value = x.ID,
                             label = x.REG_GROUP
                         });
            return query.DistinctBy(v=>v.value).OrderBy(v => v.value).ToArray();
        }

        /// <summary>
        /// 获取 WaferMap转换规则组与规则的关联表信息
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Authorize(Roles = "WMC_RULE_GROUP|1")]
        public ActionResult GetWmcBindList(string groupId, string version)
        {
            try
            {
                var res = _wmcRuleGroupSrv.GetWmcBindList(groupId, version);
                return Ok(res);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        /// <summary>
        /// 获取 WaferMap转换规则组绑定规则履历
        /// </summary>
        /// <param name="groupId"></param>
        /// <param name="groupName"></param>
        /// <param name="version"></param>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <param name="pager"></param>
        /// <returns></returns>
        [HttpGet]
        [Authorize(Roles = "WMC_RULE_GROUP|1")]
        public ActionResult GetWmcBindHistory(string groupId, string groupName, string version,
            string startTime, string endTime, [FromQuery] Pager pager = default)
        {
            try
            {
                var res = _wmcRuleGroupSrv.GetWmcBindHistory(groupId, groupName, version, startTime, endTime, pager);
                return Ok(res);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        /// <summary>
        /// 获取WaferMap转换规则组信息列表
        /// </summary>
        /// <param name="custId"></param>
        /// <param name="groupId"></param>
        /// <param name="version"></param>
        /// <param name="pager"></param>
        /// <returns></returns>
        [HttpGet]
        [Authorize(Roles = "WMC_RULE_GROUP|1")]
        public ActionResult GetWmcRuleGroupList(string custId, string groupId, string version, [FromQuery] Pager pager = default)
        {
            try
            {
                var res = _wmcRuleGroupSrv.GetWmcRuleGroupList(custId, groupId, version, pager);
                return Ok(res);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        /// <summary>
        /// 获取WaferMap转换规则组更新履历
        /// </summary>
        /// <param name="custId"></param>
        /// <param name="groupId"></param>
        /// <param name="version"></param>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <param name="pager"></param>
        /// <returns></returns>
        [HttpGet]
        [Authorize(Roles = "WMC_RULE_GROUP|1")]
        public ActionResult GetGroupHistory(string custId, string groupId, string version, 
            string startTime, string endTime, [FromQuery] Pager pager = default)
        {
            try
            {
                var res = _wmcRuleGroupSrv.GetWmcGroupHistory(custId, groupId, version, startTime, endTime, pager);
                return Ok(res);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        /// <summary>
        /// 获取单个WaferMap转换规则组信息
        /// </summary>
        /// <param name="custId"></param>
        /// <param name="regGroup"></param>
        /// <param name="version"></param>
        /// <returns></returns>
        [HttpGet]
        [Authorize(Roles = "WMC_RULE_GROUP|1")]
        public ActionResult GetWmcGroup(string custId, string regGroup, string version)
        {
            Dictionary<string, object> dic = new Dictionary<string, object>
            {
                { CommonConst.ResultKey.IsOk, false},
                { CommonConst.ResultKey.Msg, null },
                { CommonConst.ResultKey.Dict, null}
            };
            try
            {
                WmcGroup wmcGroup = tnt.Select<WmcGroup>(("CUST_ID", custId), 
                                                        ("REG_GROUP", regGroup), 
                                                        ("VERSION", version)).FirstOrDefault();

                dic[CommonConst.ResultKey.Dict] = wmcGroup;
                if (null == wmcGroup)
                {
                    dic[CommonConst.ResultKey.IsOk] = false;
                    dic[CommonConst.ResultKey.Msg] = "查询失败！";
                }
                else {
                    dic[CommonConst.ResultKey.IsOk] = true;
                    dic[CommonConst.ResultKey.Msg] = "查询成功！";
                }
                return Ok(dic);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        #endregion

        #region 编辑保存
        /// <summary>
        /// 新增/编辑 WaferMap转换规则组
        /// </summary>
        /// <param name="wmcRuleGroup"></param>
        /// <returns></returns>
        [HttpPost]
        [Authorize(Roles = "WMC_RULE_GROUP|1")]
        public ActionResult SaveOrUpdateRuleGroup(WmcGroup wmcRuleGroup)
        {
            Dictionary<string, object> dic = new Dictionary<string, object>
            {
                { CommonConst.ResultKey.IsOk, false},
                { CommonConst.ResultKey.Msg, null }
            };

            try
            {
                string msg = string.Empty;
                bool res = _wmcRuleGroupSrv.SaveOrUpdateWmcRuleGroup(wmcRuleGroup, UserId, ref msg);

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

        /// <summary>
        /// 绑定/解绑 WaferMap转换规则
        /// </summary>
        /// <param name="bindItem"></param>
        /// <returns></returns>
        [HttpPost]
        [Authorize(Roles = "WMC_RULE_GROUP|1")]
        public ActionResult BindWmcRule(WaferMapConvertBindV bindItem)
        {
            Dictionary<string, object> dic = new Dictionary<string, object>
            {
                { CommonConst.ResultKey.IsOk, false},
                { CommonConst.ResultKey.Msg, null }
            };

            try
            {
                string msg = string.Empty;
                bindItem.EVENT_USER = UserId;
                bindItem.EVENT_TIME = DateTime.Now;
                bool res = _wmcRuleGroupSrv.BindWmcRule(bindItem, ref msg);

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
        /// 删除 WaferMap转换规则组
        /// </summary>
        /// <param name="wmcGroup"></param>
        /// <returns></returns>
        [HttpDelete]
        [Authorize(Roles = "WMC_RULE_GROUP|1")]
        public ActionResult DelWmsRuleGroup(WmcGroup wmcGroup)
        {
            Dictionary<string, object> dic = new Dictionary<string, object>
            {
                { CommonConst.ResultKey.IsOk, false},
                { CommonConst.ResultKey.Msg, null }
            };

            try
            {
                bool res = _wmcRuleGroupSrv.DelWmsRuleGroup(wmcGroup, UserId);

                dic[CommonConst.ResultKey.IsOk] = res;
                dic[CommonConst.ResultKey.Msg] = res ? "删除成功！" : "删除失败！"; ;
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
