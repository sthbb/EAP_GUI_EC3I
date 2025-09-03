using Nebula.Next.Common.Model;
using System.Data;
using System;
using TNT.Engine.WebQuery;
using System.Collections.Generic;
using Nebula.EAP.EC3I.WebApi.Models;
using Microsoft.AspNetCore.Mvc;
using WebApiExtends.Logging;
using TNT.Engine;
using TNT.Engine.Utilities;
using System.Linq;
using Nebula.EAP.EC3I.WebApi.Utilities;
using Microsoft.Extensions.Options;

namespace Nebula.EAP.EC3I.WebApi.Services
{
    /// <summary>
    /// 
    /// </summary>
    public class InkRuleSrv
    {
        private readonly AppSettings _settings;
        private readonly WebQueryCenter _dataCenter;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="settings"></param>
        /// <param name="dataCenter"></param>
        public InkRuleSrv(IOptions<AppSettings> settings, [FromServices] WebQueryCenter dataCenter)
        {
            _settings = settings.Value;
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
        /// 获取Ink规则信息列表
        /// </summary>
        /// <returns></returns>
        public Dictionary<string, object> GetAllInkRuleList()
        {
            List<InkRule> list = tnt.Select<InkRule>()?.OrderByDescending(v=>v.EVENT_TIME)?.ToList();
            int total = null == list ? 0 : list.Count;

            return new Dictionary<string, object>
            {
                { CommonConst.ResultKey.IsOk, true },
                { CommonConst.ResultKey.Msg, "查询成功" },
                { CommonConst.ResultKey.RecordsTotal, total},
                { CommonConst.ResultKey.List, list },
            };
        }

        /// <summary>
        /// 获取Ink规则信息列表
        /// </summary>
        /// <param name="inkWay"></param>
        /// <param name="inkType"></param>
        /// <param name="inkTurns"></param>
        /// <param name="pager"></param>
        /// <returns></returns>
        public Dictionary<string, object> GetInkRuleList(string inkWay, string inkType, string inkTurns, [FromQuery] Pager pager = default)
        {
            List<InkRule> list = GetWEBQueryData("GetInkRuleList", _dataCenter.GetDefaultVer(),
                                        ("INK_WAY", inkWay),
                                        ("INK_TYPE", inkType),
                                        ("INK_TURNS", inkTurns),
                                        ("CURR_PAGE", pager.Page),
                                        ("PAGE_SIZE", pager.Size)).ToList<InkRule>();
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
        /// 保存/更新 Ink规则信息
        /// </summary>
        /// <param name="inkRule"></param>
        /// <param name="userId"></param>
        /// <param name="msg"></param>
        /// <returns></returns>
        public bool SaveOrUpdateInkRule(InkRule inkRule, string userId, ref string msg)
        {
            var _arrRuleInfo = TntUtility.ModelToValueTuple(inkRule, true);
            InkRule entity = tnt.Select<InkRule>(("RULE_ID", inkRule.RULE_ID))?.FirstOrDefault();

            int result;
            if (entity != null)
            {
                Dictionary<string, object> dicWhere = new Dictionary<string, object>
                {
                    { "RULE_ID", entity.RULE_ID }
                };
                var _arrWhere = TntUtility.DictionaryToValueTuple(dicWhere);

                var _dicRuleInfo = TntUtility.ValueTupleToDictionary(_arrRuleInfo);
                _dicRuleInfo.Remove("RULE_ID");
                _dicRuleInfo.Remove("TOTAL");
                _dicRuleInfo["EVENT_NAME"] = CommonConst.EVENT_NAME.Update;
                _dicRuleInfo["EVENT_TIME"] = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                _dicRuleInfo["EVENT_USER"] = userId;

                result = TntExtend.ExecuteUpdate(_settings.ConnStr.DataBase.Key, "INK_RULE", _dicRuleInfo, _arrWhere);
                msg = result > 0 ? "Update sucess" : "Update fail";
            }
            else
            {
                inkRule.RULE_ID = Guid.NewGuid().ToString();
                inkRule.EVENT_NAME = CommonConst.EVENT_NAME.Insert;
                inkRule.EVENT_USER = userId;
                inkRule.EVENT_TIME = DateTime.Now;
                _arrRuleInfo = TntUtility.ModelToValueTuple(inkRule, true);
                result = TntExtend.ExecuteInsert(_settings.ConnStr.DataBase.Key, "INK_RULE", _arrRuleInfo);
                msg = result > 0 ? "Insert sucess" : "Insert fail";
            }
            return result > 0;
        }

        /// <summary>
        /// 删除 Ink规则信息
        /// </summary>
        /// <param name="ruleId"></param>
        /// <param name="userId"></param>
        /// <param name="msg"></param>
        /// <returns></returns>
        public bool DelInkRule(string ruleId, string userId, ref string msg)
        {
            bool isDel = false;
            InkRule entity = tnt.Select<InkRule>(("RULE_ID", ruleId))?.FirstOrDefault();
            if (null != entity)
            {
                isDel = tnt.Del<InkRule>(entity);
                msg = isDel ? "Delete sucess" : "Delete fail";
            }
            else
            {
                msg = "The information to be deleted does not exist.";
            }
            return isDel;
        }

    }
}
