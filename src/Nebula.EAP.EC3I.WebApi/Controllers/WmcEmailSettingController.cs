using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Nebula.EAP.EC3I.WebApi.Models;
using Nebula.EAP.EC3I.WebApi.Services;
using Newtonsoft.Json.Linq;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using TNT.Engine;
using WebApiExtends.Logging;

namespace Nebula.EAP.EC3I.WebApi.Controllers
{
    /// <summary>
    /// WaferMapConvert邮件配置 控制层
    /// </summary>
    [ApiController]
    [Authorize(Roles = "WMC_MGMT|1")]
    [Route("api/[controller]/[action]")]
    [ApiExplorerSettings(GroupName = "WMC")]
    public class WmcEmailSettingController : ControllerBase
    {
        private readonly WmcEmailSettingSrv _wmcEmailSettingSrv;

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="wmcEmailSettingSrv"></param>
        public WmcEmailSettingController(WmcEmailSettingSrv wmcEmailSettingSrv)
        {
            _wmcEmailSettingSrv = wmcEmailSettingSrv;
        }

        private string UserId { get { return HttpContext.User.Claims.SingleOrDefault(c => c.Type == ClaimTypes.NameIdentifier)?.Value; } }

        #region 查询
        /// <summary>
        /// 下拉列表 获取所有邮件模板
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        //[Authorize(Roles = "WMC_RULE|1")]
        public IEnumerable GetAllEmailTemplateList()
        {
            var data = tnt.Select<WmcEmailTemplate>().AsEnumerable();
            var query = (from x in data
                         select new SelectComboxVM
                         {
                             value = x.ID,
                             label = x.TEMPLATE_NAME
                         });
            return query.ToArray();
        }
        
        /// <summary>
        /// 下拉列表 获取所有邮件SMTP
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        //[Authorize(Roles = "WMC_RULE|1")]
        public IEnumerable GetAllEmailSmtpList()
        {
            var data = tnt.Select<WmcEmailSmtpSetting>().AsEnumerable();
            var query = (from x in data
                         select new SelectComboxVM
                         {
                             value = x.ID,
                             label = x.SMTP_EMAIL
                         });
            return query.ToArray();
        }

        /// <summary>
        /// 获取邮件配置列表
        /// </summary>
        /// <param name="custId"></param>
        /// <param name="groupId"></param>
        /// <param name="pager"></param>
        /// <returns></returns>
        [HttpGet]
        //[Authorize(Roles = "WMC_EMAIL|1")]
        public ActionResult GetEmailSettingList(string custId, string groupId, [FromQuery] Pager pager = default)
        {
            try
            {
                var res = _wmcEmailSettingSrv.GetWmcEmailSettingList(custId, groupId, pager);
                return Ok(res);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        /// <summary>
        /// 获取邮件发送列表
        /// </summary>
        /// <param name="custId"></param>
        /// <param name="groupId"></param>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <param name="pager"></param>
        /// <returns></returns>
        [HttpGet]
        //[Authorize(Roles = "WMC_EMAIL|1")]
        public ActionResult GetEmailSendList(string custId, string groupId, string startTime, string endTime, [FromQuery] Pager pager = default)
        {
            try
            {
                var res = _wmcEmailSettingSrv.GetWmcEmailSendList(custId, groupId, startTime, endTime, pager);
                return Ok(res);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        /// <summary>
        /// 获取邮件SMTP配置
        /// </summary>
        /// <param name="smtpId"></param>
        /// <returns></returns>
        [HttpGet]
        //[Authorize(Roles = "WMC_EMAIL|1")]
        public ActionResult GetSmtpConfig(string smtpId)
        {
            try
            {
                var res = _wmcEmailSettingSrv.GetSmtpConfig(smtpId);
                return Ok(res);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        /// <summary>
        /// 获取邮件模板配置
        /// </summary>
        /// <param name="templateId"></param>
        /// <returns></returns>
        [HttpGet]
        //[Authorize(Roles = "WMC_EMAIL|1")]
        public ActionResult GetEmailTemplateConfig(string templateId)
        {
            try
            {
                var res = _wmcEmailSettingSrv.GetEmailTemplateConfig(templateId);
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
        /// 新增/编辑 邮件配置
        /// </summary>
        /// <param name="custSetting"></param>
        /// <returns></returns>
        [HttpPost]
        //[Authorize(Roles = "WMC_EMAIL|1")]
        public ActionResult SaveOrUpdateEmailSettings(WmcEmailRuleCust custSetting)
        {
            Dictionary<string, object> dic = new Dictionary<string, object>
            {
                { CommonConst.ResultKey.IsOk, false},
                { CommonConst.ResultKey.Msg, null }
            };
             
            try
            { 
                bool res = _wmcEmailSettingSrv.SaveOrUpdateWmcEmailSettings(custSetting, UserId);

                dic[CommonConst.ResultKey.IsOk] = res;
                dic[CommonConst.ResultKey.Msg] = res ? "操作成功！" : "操作失败！";
            }
            catch (Exception ex)
            {
                dic[CommonConst.ResultKey.IsOk] = false;
                dic[CommonConst.ResultKey.Msg] = ex.Message;
            }
            return Ok(dic);
        }

        /// <summary>
        /// 新增/编辑 SMTP配置
        /// </summary>
        /// <param name="smtpSetting"></param>
        /// <returns></returns>
        [HttpPost]
        //[Authorize(Roles = "WMC_EMAIL|1")]
        public ActionResult SaveOrUpdateSmtpConfig(WmcEmailSmtpSetting smtpSetting)
        {
            Dictionary<string, object> dic = new Dictionary<string, object>
            {
                { CommonConst.ResultKey.IsOk, false},
                { CommonConst.ResultKey.Msg, null }
            };

            try
            { 
                bool res = _wmcEmailSettingSrv.SaveOrUpdateSmtpConfig(smtpSetting, UserId);

                dic[CommonConst.ResultKey.IsOk] = res;
                dic[CommonConst.ResultKey.Msg] = res ? "操作成功！" : "操作失败！";
            }
            catch (Exception ex)
            {
                dic[CommonConst.ResultKey.IsOk] = false;
                dic[CommonConst.ResultKey.Msg] = ex.Message;
            }
            return Ok(dic);
        }

        /// <summary>
        /// 新增/编辑 邮件模板
        /// </summary>
        /// <param name="emailTemplate"></param>
        /// <returns></returns>
        [HttpPost]
        //[Authorize(Roles = "WMC_EMAIL|1")]
        public ActionResult SaveOrUpdateEmaiTemplate(WmcEmailTemplate emailTemplate)
        {
            Dictionary<string, object> dic = new Dictionary<string, object>
            {
                { CommonConst.ResultKey.IsOk, false},
                { CommonConst.ResultKey.Msg, null }
            };

            try
            { 
                bool res = _wmcEmailSettingSrv.SaveOrUpdateEmaiTemplate(emailTemplate, UserId);

                dic[CommonConst.ResultKey.IsOk] = res;
                dic[CommonConst.ResultKey.Msg] = res ? "操作成功！" : "操作失败！";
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
        /// 删除 邮件配置
        /// </summary>
        /// <param name="custSetting"></param>
        /// <returns></returns>
        [HttpDelete]
        //[Authorize(Roles = "WMC_EMAIL|1")]
        public ActionResult DelEmailSetting(WmcEmailRuleCust custSetting)
        {
            Dictionary<string, object> dic = new Dictionary<string, object>
            {
                { CommonConst.ResultKey.IsOk, false},
                { CommonConst.ResultKey.Msg, null }
            };

            try
            {
                bool res = _wmcEmailSettingSrv.DelWmcEmailSetting(custSetting, UserId);

                dic[CommonConst.ResultKey.IsOk] = res;
                dic[CommonConst.ResultKey.Msg] = res ? "删除成功！" : "删除失败！";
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
