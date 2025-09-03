using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Nebula.Next.Common.RedisCommon;
using Nebula.Next.Utilities.PPCHelper;
using System.Data;
using System;
using TNT.Engine.WebQuery;
using Nebula.EAP.EC3I.WebApi.Models;
using System.Collections.Generic;
using WebApiExtends.Logging;
using Org.BouncyCastle.Ocsp;
using TNT.Engine;
using Nebula.EAP.EC3I.WebApi.Models._ViewEntities;
using static Nebula.EAP.EC3I.WebApi.Models.CommonConst;
using Nebula.EAP.EC3I.WebApi.Utilities;
using System.Linq;
using TNT.Engine.Utilities;
using Nebula.Next.Common.Utilities;
using Nebula.Next.Common.Model;
using NPOI.Util;
using System.Numerics;
using TimeUtil = Nebula.Next.Common.Utilities.TimeUtil;

namespace Nebula.EAP.EC3I.WebApi.Services
{
    /// <summary>
    /// WaferMap转换规则 服务类
    /// </summary>
    public class WmcRuleSrv
    { 
        private readonly AppSettings _settings; 
        private readonly WebQueryCenter _dataCenter; 

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="settings"></param> 
        /// <param name="dataCenter"></param> 
        public WmcRuleSrv(IOptions<AppSettings> settings, [FromServices] WebQueryCenter dataCenter)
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
        /// 获取WaferMap转换规则信息列表
        /// </summary>
        /// <param name="custId"></param>
        /// <param name="groupId"></param>
        /// <param name="version"></param>
        /// <param name="regSearch"></param>
        /// <param name="pager"></param>
        /// <returns></returns>
        public Dictionary<string, object> GetWmcRuleList(string custId, string groupId, string version, string regSearch, [FromQuery] Pager pager = default)
        {
            List<WmcRule> list = GetWEBQueryData("GetWmcRuleList", _dataCenter.GetDefaultVer(),
                                        ("ID", groupId),
                                        ("VERSION", version),
                                        ("CUST_ID", custId),
                                        ("REG_SEARCH", regSearch),  
                                        ("CURR_PAGE", pager.Page),
                                        ("PAGE_SIZE", pager.Size)).ToList<WmcRule>(); 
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
        /// 获取WaferMap转换规则更新列表
        /// </summary>
        /// <param name="ruleId"></param>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <param name="pager"></param>
        /// <returns></returns>
        public Dictionary<string, object> GetWmcRuleHistory(string ruleId, string startTime, string endTime, [FromQuery] Pager pager = default)
        {
            List<WmcRuleHist> list = GetWEBQueryData("GetWmcRuleHistory", _dataCenter.GetDefaultVer(),
                                        ("REGULATION_ID", ruleId),
                                        ("EVENT_TIME_START", startTime),
                                        ("EVENT_TIME_END", endTime),
                                        ("CURR_PAGE", pager.Page),
                                        ("PAGE_SIZE", pager.Size)).ToList<WmcRuleHist>();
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
        /// 保存/更新 WaferMap转换规则信息
        /// </summary>
        /// <param name="wmcRule"></param>
        /// <param name="userId"></param>
        /// <returns></returns>
        public bool SaveOrUpdateWmcRule(WmcRule wmcRule, string userId)
        {
            TransactionHelper transHelper = new TransactionHelper(); 
            WmcRule entity = tnt.Select<WmcRule>(("REGULATION_ID", wmcRule.REGULATION_ID))?.FirstOrDefault();
               
            if (entity != null)
            {
                WmcRuleHist wmcRuleHist = new WmcRuleHist()
                {
                    GUID = Guid.NewGuid().ToString(),
                    TIME_KEY = TimeUtil.GetNowDateTime_20(),
                    REGULATION_ID = entity.REGULATION_ID,
                    REG_NAME = entity.REG_NAME,
                    REG_DETAIL = entity.REG_DETAIL,
                    REG_TYPE = entity.REG_TYPE,
                    REG_DESC = entity.REG_DESC,
                    ACTION_TYPE = entity.ACTION_TYPE,
                    IS_ENABLE = entity.IS_ENABLE,
                    IS_DELETE = entity.IS_DELETE,
                    CREATE_TIME = entity.CREATE_TIME,
                    CREATE_USER = entity.CREATE_USER,
                    UPDATE_TIME = entity.UPDATE_TIME,
                    UPDATE_USER = entity.UPDATE_USER,
                    EVENT_NAME = entity.EVENT_NAME,
                    EVENT_TIME = entity.EVENT_TIME,
                    EVENT_USER = entity.EVENT_USER,
                    OFFSET_OF_ROW = entity.OFFSET_OF_ROW
                };
                transHelper.AddInsertTrans<WmcRuleHist>(wmcRuleHist);

                wmcRule.UPDATE_USER = userId;
                wmcRule.UPDATE_TIME = DateTime.Now;
                wmcRule.EVENT_NAME = CommonConst.EVENT_NAME.Update;
                wmcRule.EVENT_TIME = DateTime.Now;
                wmcRule.EVENT_USER = userId;
                transHelper.AddUpdateTrans<WmcRule>(wmcRule);
            }
            else
            {
                wmcRule.REGULATION_ID = CreateWmcRuleId(1).FirstOrDefault();
                wmcRule.IS_DELETE = "N"; 
                wmcRule.CREATE_USER = userId;
                wmcRule.CREATE_TIME = DateTime.Now;
                wmcRule.EVENT_NAME = CommonConst.EVENT_NAME.Insert;
                wmcRule.EVENT_USER = userId;
                wmcRule.EVENT_TIME = DateTime.Now;
                transHelper.AddInsertTrans<WmcRule>(wmcRule);
            } 

            return transHelper.RunTransaction() > 0;
        }

        /// <summary>
        /// 删除 WaferMap转换规则信息
        /// </summary>
        /// <param name="ruleId"></param>
        /// <param name="userId"></param>
        /// <returns></returns>
        public bool DelWmsRule(string ruleId, string userId) {
            TransactionHelper transHelper = new TransactionHelper();
            WmcRule entity = tnt.Select<WmcRule>(("REGULATION_ID", ruleId))?.FirstOrDefault();
            if (null != entity)
            {
                //保存删除前的数据，并记录删除人员及删除时间
                WmcRuleHist wmcRuleHist = new WmcRuleHist()
                {
                    GUID = Guid.NewGuid().ToString(),
                    TIME_KEY = TimeUtil.GetNowDateTime_20(),
                    REGULATION_ID = entity.REGULATION_ID,
                    REG_NAME = entity.REG_NAME,
                    REG_DETAIL = entity.REG_DETAIL,
                    REG_TYPE = entity.REG_TYPE,
                    REG_DESC = entity.REG_DESC,
                    ACTION_TYPE = entity.ACTION_TYPE,
                    IS_ENABLE = entity.IS_ENABLE,
                    IS_DELETE = entity.IS_DELETE,
                    CREATE_TIME = entity.CREATE_TIME,
                    CREATE_USER = entity.CREATE_USER,
                    UPDATE_TIME = entity.UPDATE_TIME,
                    UPDATE_USER = entity.UPDATE_USER,
                    EVENT_NAME = CommonConst.EVENT_NAME.Delete,
                    EVENT_TIME = DateTime.Now,
                    EVENT_USER = userId,
                    OFFSET_OF_ROW = entity.OFFSET_OF_ROW
                };
                transHelper.AddInsertTrans<WmcRuleHist>(wmcRuleHist);

                //执行删除操作
                transHelper.AddDeleteTrans<WmcRule>(entity);
            }
            return transHelper.RunTransaction() > 0;
        }

        /// <summary>
        /// 批量导入 WaferMap转换规则信息
        /// </summary>
        /// <param name="rowList"></param>
        /// <param name="userId"></param>
        /// <param name="msg"></param>
        /// <returns></returns>
        public bool BatchImportWmcRule(List<List<string>> rowList, string userId, ref string msg)
        {
            if (rowList.Count <= 0)
            {
                msg = "未获取到WaferMap转换规则信息!";
                return false;
            }

            TransactionHelper transHelper = new TransactionHelper();
            var ruleIdList = CreateWmcRuleId(rowList.Count).ToList();
            DateTime importTime = DateTime.Now;
            for (int i = 0; i < rowList.Count; i++){
                //获取行数据
                var row = rowList[i];
                //WaferMap转换规则信息
                WmcRule ruleRow = new WmcRule
                {
                    REGULATION_ID = ruleIdList[i],
                    REG_NAME = row[1],
                    REG_DETAIL = row[2],
                    REG_TYPE = row[3],
                    REG_DESC = row[4],
                    ACTION_TYPE = row[5],
                    IS_ENABLE = "N",
                    IS_DELETE = "N",
                    CREATE_TIME = importTime,
                    CREATE_USER = userId,
                    UPDATE_TIME = importTime,
                    UPDATE_USER = userId,
                    EVENT_NAME = CommonConst.EVENT_NAME.Import,
                    EVENT_TIME = importTime,
                    EVENT_USER = userId
                };
                var _arrRuleInfo = TntUtility.ModelToValueTuple(ruleRow, true); 
                var addSql1 = tnt.GetBean(_settings.ConnStr.DataBase.Key).GetSpliceInsertSql("WMC_BASE_RULE", _arrRuleInfo);
                transHelper.AddSqlTrans(_settings.ConnStr.DataBase.Key, addSql1, _arrRuleInfo);
            }
            int result = transHelper.RunTransaction();
            msg = result > 0 ? "Import sucess" : "Import fail";
            return result > 0;
        }

        /// <summary>
        /// 生成REGULATION_ID
        /// 20230315-131313-001
        /// </summary>
        /// <param name="ruleCount"></param>
        /// <returns></returns>
        public HashSet<string> CreateWmcRuleId(int ruleCount)
        {
            HashSet<string> strList = new HashSet<string>();

            DateTime nowTime = DateTime.Now;                   
            int loopCount = ruleCount % 999 == 0 ? ruleCount / 999 : ruleCount / 999 + 1;
            int moreCount = ruleCount - (loopCount - 1) * 999;
            do
            {
                int innerLoop = loopCount * 999 < ruleCount ? 999 : moreCount;                
                for (int i = 1; i <= innerLoop; i++)
                {
                    //不足3位，左侧补零
                    string seqId = i.ToString().PadLeft(3, '0');
                    //生成REGULATION_ID
                    string ruleId = nowTime.ToString("yyyyMMdd") + "-" + nowTime.ToString("HHmmss") + "-" + seqId;
                    strList.Add(ruleId);
                }

                nowTime = nowTime.AddSeconds(1);
                loopCount--;
            } while (loopCount > 0);
            
            return strList;
        }
    }
}
