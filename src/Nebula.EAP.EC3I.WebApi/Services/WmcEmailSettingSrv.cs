using Microsoft.AspNetCore.Mvc;
using System.Data;
using System;
using TNT.Engine.WebQuery;
using Nebula.EAP.EC3I.WebApi.Models;
using System.Collections.Generic;
using TNT.Engine.Utilities;
using WebApiExtends.Logging;
using TNT.Engine;
using System.Linq;

namespace Nebula.EAP.EC3I.WebApi.Services
{
    /// <summary>
    /// WaferMapConvert邮件配置 服务类
    /// </summary>
    public class WmcEmailSettingSrv
    {
        private readonly WmcRuleSrv _wmcRuleSrv;
        private readonly WebQueryCenter _dataCenter;

        /// <summary>
        /// 构造函数
        /// </summary> 
        /// <param name="dataCenter"></param>
        /// <param name="wmcRuleSrv"></param>  
        public WmcEmailSettingSrv([FromServices] WebQueryCenter dataCenter, WmcRuleSrv wmcRuleSrv)
        {
            _dataCenter = dataCenter;
            _wmcRuleSrv = wmcRuleSrv;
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
        /// 获取邮件配置列表
        /// </summary>
        /// <param name="custId"></param>
        /// <param name="groupId"></param>
        /// <param name="pager"></param>
        /// <returns></returns>
        public Dictionary<string, object> GetWmcEmailSettingList(string custId, string groupId, [FromQuery] Pager pager = default)
        {
            var list = GetWEBQueryData("GetWmcEmailSettingList", _dataCenter.GetDefaultVer(),
                        ("CUST_ID", custId),
                        ("REG_GROUP", groupId),
                        ("CURR_PAGE", pager.Page),
                        ("PAGE_SIZE", pager.Size))?.ToList();
            int total = (int)(list?.Count > 0 ? list[0].TOTAL : 0);
            return new Dictionary<string, object>
            {
                { CommonConst.ResultKey.IsOk, true },
                { CommonConst.ResultKey.Msg, "查询成功" },
                { CommonConst.ResultKey.RecordsTotal, total},
                { CommonConst.ResultKey.List, list }
            };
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
        public Dictionary<string, object> GetWmcEmailSendList(
            string custId, string groupId, string startTime, string endTime, Pager pager)
        {
            List<WmcEmailSendRecord> list = GetWEBQueryData("GetWmcEmailSendList", _dataCenter.GetDefaultVer(),
                                        ("CUST_ID", custId),
                                        ("REG_GROUP", groupId),
                                        ("EVENT_TIME_START", startTime),
                                        ("EVENT_TIME_END", endTime),
                                        ("CURR_PAGE", pager.Page),
                                        ("PAGE_SIZE", pager.Size)).ToList<WmcEmailSendRecord>();
            int total = (int)(list?.Count > 0 ? list[0].TOTAL : 0);

            return new Dictionary<string, object>
            {
                { CommonConst.ResultKey.IsOk, true },
                { CommonConst.ResultKey.Msg, "查询成功" },
                { CommonConst.ResultKey.RecordsTotal, total},
                { CommonConst.ResultKey.List, list },
            };
        }

        /// <summary>
        /// 获取SMTP配置
        /// </summary>
        /// <param name="smtpId"></param>
        /// <returns></returns>
        public WmcEmailSmtpSetting GetSmtpConfig(string smtpId)
        {
            return tnt.Select<WmcEmailSmtpSetting>(("ID", smtpId), ("IS_DELETE", "N")).FirstOrDefault();
        }

        /// <summary>
        /// 获取邮件模板配置
        /// </summary>
        /// <param name="templateId"></param>
        /// <returns></returns>
        public WmcEmailTemplate GetEmailTemplateConfig(string templateId)
        {
            return tnt.Select<WmcEmailTemplate>(("ID", templateId)).FirstOrDefault();
        }

        /// <summary>
        /// 新增/编辑 邮件配置
        /// </summary>
        /// <param name="custSetting"></param>
        /// <param name="userId"></param>
        /// <returns></returns>
        public bool SaveOrUpdateWmcEmailSettings(WmcEmailRuleCust custSetting, string userId)
        {
            TransactionHelper helper = new TransactionHelper();
            bool isExist = tnt.IsExits<WmcEmailRuleCust>(("CUST_ID", custSetting.CUST_ID),("REG_GROUP", custSetting.REG_GROUP));
            if (isExist)
            {
                custSetting.MODIFY_BY = userId;
                custSetting.MODIFY_TIME = DateTime.Now;
                helper.AddUpdateTrans(custSetting);
            }
            else 
            {
                custSetting.ID = _wmcRuleSrv.CreateWmcRuleId(1).FirstOrDefault();
                custSetting.CREATE_BY = userId;
                custSetting.CREATE_TIME = DateTime.Now;
                custSetting.IS_DELETE = "N";
                helper.AddInsertTrans(custSetting);
            }
            int result = helper.RunTransaction();
            return result > 0;
        }

        /// <summary>
        /// 新增/编辑 邮件模板
        /// </summary>
        /// <param name="emailTemplate"></param>
        /// <param name="userId"></param>
        /// <returns></returns>
        public bool SaveOrUpdateEmaiTemplate(WmcEmailTemplate emailTemplate, string userId)
        {
            TransactionHelper helper = new TransactionHelper();
            WmcEmailTemplate emailTemplateOld = tnt.Select<WmcEmailTemplate>(("ID", emailTemplate.ID)).FirstOrDefault();
            if (null != emailTemplateOld)
            {
                emailTemplateOld.TEMPLATE_NAME = emailTemplate.TEMPLATE_NAME;
                emailTemplateOld.EMAIL_SUBJECT = emailTemplate.EMAIL_SUBJECT;
                emailTemplateOld.EMAIL_BODY = emailTemplate.EMAIL_BODY;
                emailTemplateOld.MODIFY_BY = userId;
                emailTemplateOld.MODIFY_TIME = DateTime.Now;
                helper.AddUpdateTrans(emailTemplateOld);
            }
            else
            {
                emailTemplate.ID = _wmcRuleSrv.CreateWmcRuleId(1).FirstOrDefault();
                emailTemplate.TEMPLATE_CODE = emailTemplate.ID;
                emailTemplate.EMAIL_TYPE = "0";
                emailTemplate.IS_DEFAULT = "N";
                emailTemplate.IS_ENABLE = "N";
                emailTemplate.IS_DELETE = "N";
                emailTemplate.CREATE_BY = userId;
                emailTemplate.CREATE_TIME = DateTime.Now;                
                helper.AddInsertTrans(emailTemplate);
            }
            int result = helper.RunTransaction();
            return result > 0;
        }

        /// <summary>
        /// 新增/编辑 SMTP配置
        /// </summary>
        /// <param name="smtpSetting"></param> 
        /// <param name="userId"></param>
        /// <returns></returns>
        public bool SaveOrUpdateSmtpConfig(WmcEmailSmtpSetting smtpSetting, string userId)
        {
            TransactionHelper helper = new TransactionHelper();
            WmcEmailSmtpSetting smtpSettingOld = tnt.Select<WmcEmailSmtpSetting>(("ID", smtpSetting.ID)).FirstOrDefault();
            if (null != smtpSettingOld)
            {
                smtpSetting.MODIFY_BY = userId;
                smtpSetting.MODIFY_TIME = DateTime.Now;
                smtpSetting.CREATE_BY = smtpSettingOld.CREATE_BY;
                smtpSetting.CREATE_TIME = smtpSettingOld.CREATE_TIME;
                smtpSetting.IS_DELETE = smtpSettingOld.IS_DELETE;
                smtpSetting.DELETE_BY = smtpSettingOld.DELETE_BY;
                smtpSetting.DELETE_TIME = smtpSettingOld.DELETE_TIME;
                helper.AddUpdateTrans(smtpSetting);
            }
            else 
            {
                smtpSetting.ID = _wmcRuleSrv.CreateWmcRuleId(1).FirstOrDefault();
                smtpSetting.IS_DELETE = "N";
                smtpSetting.CREATE_BY = userId;
                smtpSetting.CREATE_TIME = DateTime.Now;
                helper.AddInsertTrans(smtpSetting);
            }
            int result = helper.RunTransaction();
            return result > 0;
        }

        /// <summary>
        /// 删除 邮件配置
        /// </summary>
        /// <param name="custSetting"></param>
        /// <param name="userId"></param>
        /// <returns></returns>
        public bool DelWmcEmailSetting(WmcEmailRuleCust custSetting, string userId)
        {
            bool result;
            bool isExist = tnt.IsExits<WmcEmailRuleCust>(("CUST_ID", custSetting.CUST_ID), ("REG_GROUP", custSetting.REG_GROUP));
            if (isExist)
            {
                custSetting.DELETE_BY = userId;
                custSetting.DELETE_TIME = DateTime.Now;
                custSetting.IS_DELETE = "Y";
                result = tnt.Update(custSetting);
            }
            else 
            {
                result = false;
            }
            return result;
        }

        
    }    
}
