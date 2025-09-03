using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Nebula.Next.Common.RedisCommon; 
using System.Data;
using System;
using TNT.Engine.WebQuery;
using Nebula.EAP.EC3I.WebApi.Models;
using System.Collections.Generic;
using WebApiExtends.Logging;
using TNT.Engine; 
using System.Linq;
using TNT.Engine.Utilities;
using Nebula.Next.Common.Model;
using Nebula.EAP.EC3I.WebApi.Models._ViewWmcEntities; 
using Nebula.Next.Common.Utilities;

namespace Nebula.EAP.EC3I.WebApi.Services
{
    /// <summary>
    /// WaferMap转换规则和规则组关联 服务类
    /// </summary>
    public class WmcRuleGroupSrv
    {
        private readonly WmcRuleSrv _wmcRuleSrv; 
        private readonly AppSettings _settings; 
        private readonly WebQueryCenter _dataCenter;
        private readonly Signal _signal;

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="settings"></param> 
        /// <param name="dataCenter"></param>
        /// <param name="wmcRuleSrv"></param> 
        /// <param name="signal"></param> 
        public WmcRuleGroupSrv(IOptions<AppSettings> settings, 
            [FromServices] WebQueryCenter dataCenter, WmcRuleSrv wmcRuleSrv, Signal signal)
        {
            _settings = settings.Value; 
            _dataCenter = dataCenter;
            _wmcRuleSrv = wmcRuleSrv; 
            _signal = signal;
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
        /// 获取 WaferMap转换规则组与规则的关联表信息
        /// </summary>
        /// <param name="groupId"></param>
        /// <param name="version"></param>
        /// <returns></returns>
        public Dictionary<string, object> GetWmcBindList(string groupId, string version)
        {
            var list = GetWEBQueryData("GetWmcBindList", _dataCenter.GetDefaultVer(),
                                        ("ID", groupId),
                                        ("VERSION", version))?.ToList();
            var ruleIdArr = list.Select(x => x.REGULATION_ID).Distinct().ToArray();
            int total = (int)(list?.Count > 0 ? list[0].TOTAL : 0); 
            return new Dictionary<string, object>
            {
                { CommonConst.ResultKey.IsOk, true },
                { CommonConst.ResultKey.Msg, "查询成功" },
                { CommonConst.ResultKey.RecordsTotal, total},
                { CommonConst.ResultKey.List, list },
                { CommonConst.ResultKey.Dict, ruleIdArr },
            };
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
        public Dictionary<string, object> GetWmcBindHistory(string groupId, string groupName, string version,
            string startTime, string endTime, [FromQuery] Pager pager = default)
        {
            var list = GetWEBQueryData("GetWmcBindHistory", _dataCenter.GetDefaultVer(),
                                        ("ID", groupId),
                                        ("VERSION", version),
                                        ("EVENT_TIME_START", startTime),
                                        ("EVENT_TIME_END", endTime),
                                        ("CURR_PAGE", pager.Page),
                                        ("PAGE_SIZE", pager.Size))?.ToList();
            var ruleIdArr = list.Select(x => x.REGULATION_ID).Distinct().ToArray();
            int total = (int)(list?.Count > 0 ? list[0].TOTAL : 0);
            return new Dictionary<string, object>
            {
                { CommonConst.ResultKey.IsOk, true },
                { CommonConst.ResultKey.Msg, "查询成功" },
                { CommonConst.ResultKey.RecordsTotal, total},
                { CommonConst.ResultKey.List, list },
                { CommonConst.ResultKey.Dict, ruleIdArr },
            };
        }

        /// <summary>
        /// 获取WaferMap转换规则组信息列表
        /// </summary>
        /// <param name="custId"></param>
        /// <param name="groupId"></param>
        /// <param name="version"></param>
        /// <param name="pager"></param>
        /// <returns></returns>
        public Dictionary<string, object> GetWmcRuleGroupList(string custId, string groupId, string version, [FromQuery] Pager pager = default)
        {
            List<WmcGroup> list = GetWEBQueryData("GetWmcRuleGroupList", _dataCenter.GetDefaultVer(),
                                        ("ID", groupId),
                                        ("VERSION", version),
                                        ("CUST_ID", custId),
                                        ("CURR_PAGE", pager.Page),
                                        ("PAGE_SIZE", pager.Size)).ToList<WmcGroup>();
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
        /// 获取WaferMap转换规则组更新履历
        /// </summary>
        /// <param name="custId"></param>
        /// <param name="groupId"></param>
        /// <param name="version"></param>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <param name="pager"></param>
        /// <returns></returns>
        public Dictionary<string, object> GetWmcGroupHistory(string custId, string groupId, string version,
            string startTime, string endTime, [FromQuery] Pager pager = default)
        {
            List<WmcGroupHist> list = GetWEBQueryData("GetWmcGroupHistory", _dataCenter.GetDefaultVer(),
                                        ("REG_GROUP", groupId),
                                        ("VERSION", version),
                                        ("CUST_ID", custId),
                                        ("EVENT_TIME_START", startTime),
                                        ("EVENT_TIME_END", endTime),
                                        ("CURR_PAGE", pager.Page),
                                        ("PAGE_SIZE", pager.Size)).ToList<WmcGroupHist>();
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
        /// 保存/更新 WaferMap转换规则组信息
        /// </summary>
        /// <param name="wmcRuleGroup"></param>
        /// <param name="userId"></param>
        /// <param name="msg"></param>
        /// <returns></returns>
        public bool SaveOrUpdateWmcRuleGroup(WmcGroup wmcRuleGroup, string userId, ref string msg)
        {
            var helper = new TransactionHelper();

            if (string.IsNullOrEmpty(wmcRuleGroup.VERSION)) {
                wmcRuleGroup.VERSION = "001";
            }
            var _arrRuleInfo = TntUtility.ModelToValueTuple(wmcRuleGroup, true);
            WmcGroup entity = tnt.Select<WmcGroup>(("CUST_ID", wmcRuleGroup.CUST_ID),
                                                   ("REG_GROUP", wmcRuleGroup.REG_GROUP),
                                                   ("VERSION", wmcRuleGroup.VERSION))?.FirstOrDefault();
             
            if (entity != null)
            {
                wmcRuleGroup.ID = entity.ID;
                wmcRuleGroup.CREATE_USER = entity.CREATE_USER;
                wmcRuleGroup.CREATE_TIME = entity.CREATE_TIME;
                wmcRuleGroup.UPDATE_USER = userId;
                wmcRuleGroup.UPDATE_TIME = DateTime.Now;
                wmcRuleGroup.EVENT_NAME = CommonConst.EVENT_NAME.Update;
                wmcRuleGroup.EVENT_TIME = DateTime.Now;
                wmcRuleGroup.EVENT_USER = userId;
                helper.AddUpdateTrans<WmcGroup>(wmcRuleGroup);

                WmcGroupHist wmcGroupHist = new WmcGroupHist
                {
                    GUID = Guid.NewGuid().ToString(),
                    TIME_KEY = TimeUtil.GetNowDateTime_20(),
                    ID = entity.ID,
                    VERSION = entity.VERSION,
                    COMBINATION_TYPE = entity.COMBINATION_TYPE,
                    ROOT_PATH = entity.ROOT_PATH,
                    CUST_ID = entity.CUST_ID,
                    REG_GROUP = entity.REG_GROUP,
                    FAILED_PATH = entity.FAILED_PATH,
                    SUCCESS_PATH = entity.SUCCESS_PATH,
                    BAK_PATH = entity.BAK_PATH,
                    FAULT_TOLERANCE_LIMIT = entity.FAULT_TOLERANCE_LIMIT,
                    IS_ENABLE = entity.IS_ENABLE,
                    CREATE_TIME = entity.CREATE_TIME,
                    CREATE_USER = entity.CREATE_USER,
                    UPDATE_TIME = entity.UPDATE_TIME,
                    UPDATE_USER = entity.UPDATE_USER,
                    EVENT_NAME = entity.EVENT_NAME,
                    EVENT_TIME = entity.EVENT_TIME,
                    EVENT_USER = entity.EVENT_USER,
                    BIN_CODE_TRANSFER = entity.BIN_CODE_TRANSFER,
                    BIN_CODE_LENGTH = entity.BIN_CODE_LENGTH,
                    FILE_EXTENSION = entity.FILE_EXTENSION,
                    SKIP_COLUMN = entity.SKIP_COLUMN,
                    SKIP_ROW = entity.SKIP_ROW,
                    BIN_CODE_SPLIT = entity.BIN_CODE_SPLIT,
                    SUBSTRATE_TYPE = entity.SUBSTRATE_TYPE,
                    BIN_CODE_TRANSFER_CUR = entity.BIN_CODE_TRANSFER_CUR,
                    GOOD_BC = entity.GOOD_BC,
                    NULL_BC = entity.NULL_BC,
                    WAFER_ID_GEN_STRATEGY = entity.WAFER_ID_GEN_STRATEGY
                };
                helper.AddInsertTrans<WmcGroupHist>(wmcGroupHist);
            }
            else
            {
                wmcRuleGroup.ID = _wmcRuleSrv.CreateWmcRuleId(1).FirstOrDefault();
                wmcRuleGroup.IS_ENABLE = "N";
                wmcRuleGroup.CREATE_USER = userId;
                wmcRuleGroup.CREATE_TIME = DateTime.Now;
                wmcRuleGroup.EVENT_NAME = CommonConst.EVENT_NAME.Insert;
                wmcRuleGroup.EVENT_USER = userId;
                wmcRuleGroup.EVENT_TIME = DateTime.Now;
                helper.AddInsertTrans<WmcGroup>(wmcRuleGroup);
            }
            int result = helper.RunTransaction();
            
            //启用状态变化通知EAP
            if (entity != null && result > 0 && !entity.IS_ENABLE.Equals(wmcRuleGroup.IS_ENABLE))
            {
                switch (entity.IS_ENABLE.ToUpper())
                {
                    case "Y":
                        _signal.SendSignal(TopicKey.Cmd_ConfigUpdate, _settings.ExternalSrvInfo.wmc.ServerName,
                            new
                            {
                                RedisKey = _settings.ExternalSrvInfo.wmc.ServerName,
                                CustList = new List<string>() { }
                            });
                        break;
                    case "N":
                        _signal.SendSignal(TopicKey.Cmd_ConfigUpdate, _settings.ExternalSrvInfo.wmc.ServerName,
                            new
                            {
                                RedisKey = _settings.ExternalSrvInfo.wmc.ServerName,
                                CustList = new List<string>() { $"{entity.CUST_ID}\\{entity.REG_GROUP}"
                            }
                            });
                        break;
                    default:
                        break;
                }
            }
            
            return result > 0;
        }

        /// <summary>
        /// 绑定/解绑 WaferMap转换规则组信息
        /// </summary>
        /// <param name="bindItem"></param>
        /// <param name="msg"></param>
        /// <returns></returns>
        public bool BindWmcRule(WaferMapConvertBindV bindItem, ref string msg)
        {
            var helper = new TransactionHelper();
            var helperHist = new TransactionHelper();

            //获取 绑定的规则组
            WmcGroup groupItem = CreatOrUpdateWmcGroup(bindItem, ref helper, ref helperHist);
            //客户规则维护绑定时需要校验（LotID,waferID,MAP）规则是否存在 
            bool vaildFlag = IsBindWmcRule(groupItem, bindItem.REGULATION_ID, ref msg);
            if (!vaildFlag) {
                return false;
            }             
            //获取已绑定的规则及规则组
            List<WmcRuleGroup> ruleGroupList = tnt.Select<WmcRuleGroup>(("ID", groupItem.ID), ("VERSION", groupItem.VERSION))?.ToList();

            //删除移除项
            List<string> newRuleIdList = bindItem.REGULATION_ID.Select(v => v.REGULATION_ID).ToList();
            List<WmcRuleGroup> delRuleGroupList = ruleGroupList.Where(v=> !newRuleIdList.Contains(v.REGULATION_ID))?.ToList();
            foreach (var ruleGroupItem in delRuleGroupList) {
                WmcRuleGroupHist ruleGroupItemHist = new WmcRuleGroupHist
                {
                    GUID = Guid.NewGuid().ToString(),
                    TIME_KEY = TimeUtil.GetNowDateTime_20(),
                    ID = ruleGroupItem.ID,
                    VERSION = ruleGroupItem.VERSION,
                    REGULATION_ID = ruleGroupItem.REGULATION_ID,
                    IS_ENABLE = ruleGroupItem.IS_ENABLE,
                    CREATE_TIME = ruleGroupItem.CREATE_TIME,
                    CREATE_USER = ruleGroupItem.CREATE_USER,
                    UPDATE_TIME = ruleGroupItem.UPDATE_TIME,
                    UPDATE_USER = ruleGroupItem.UPDATE_USER,
                    EVENT_NAME = CommonConst.EVENT_NAME.Delete,
                    EVENT_TIME = bindItem.EVENT_TIME,
                    EVENT_USER = bindItem.EVENT_USER,
                    OFFSET_OF_ROW = ruleGroupItem.OFFSET_OF_ROW
                };
                helperHist.AddInsertTrans<WmcRuleGroupHist>(ruleGroupItemHist);
                helper.AddDeleteTrans<WmcRuleGroup>(ruleGroupItem);
            }

            //保存编辑项
            foreach (var ruleItem in bindItem.REGULATION_ID)
            {
                //获取 绑定的规则与规则组
                var ruleGroupItem = ruleGroupList?.FirstOrDefault(v => v.REGULATION_ID == ruleItem.REGULATION_ID);
                if (null == ruleGroupItem)
                {
                    ruleGroupItem = new WmcRuleGroup
                    {
                        ID = groupItem.ID,
                        VERSION = groupItem.VERSION,
                        REGULATION_ID = ruleItem.REGULATION_ID,
                        IS_ENABLE = "Y",
                        OFFSET_OF_ROW = ruleItem.OFFSET_OF_ROW,
                        CREATE_USER = bindItem.EVENT_USER,
                        CREATE_TIME = bindItem.EVENT_TIME,
                        EVENT_NAME = CommonConst.EVENT_NAME.Insert,
                        EVENT_TIME = bindItem.EVENT_TIME,
                        EVENT_USER = bindItem.EVENT_USER
                    };
                    helper.AddInsertTrans<WmcRuleGroup>(ruleGroupItem);
                }
                else
                {
                    WmcRuleGroupHist ruleGroupItemHist = new WmcRuleGroupHist
                    {
                        GUID = Guid.NewGuid().ToString(),
                        TIME_KEY = TimeUtil.GetNowDateTime_20(),
                        ID = ruleGroupItem.ID,
                        VERSION = ruleGroupItem.VERSION,
                        REGULATION_ID = ruleGroupItem.REGULATION_ID,
                        IS_ENABLE = ruleGroupItem.IS_ENABLE,
                        CREATE_TIME = ruleGroupItem.CREATE_TIME,
                        CREATE_USER = ruleGroupItem.CREATE_USER,
                        UPDATE_TIME = ruleGroupItem.UPDATE_TIME,
                        UPDATE_USER = ruleGroupItem.UPDATE_USER,
                        EVENT_NAME = ruleGroupItem.EVENT_NAME,
                        EVENT_TIME = ruleGroupItem.EVENT_TIME,
                        EVENT_USER = ruleGroupItem.EVENT_USER,
                        OFFSET_OF_ROW = ruleGroupItem.OFFSET_OF_ROW
                    };
                    helperHist.AddInsertTrans<WmcRuleGroupHist>(ruleGroupItemHist);

                    ruleGroupItem.IS_ENABLE = "Y";
                    ruleGroupItem.OFFSET_OF_ROW = ruleItem.OFFSET_OF_ROW;
                    ruleGroupItem.UPDATE_USER = bindItem.EVENT_USER;
                    ruleGroupItem.UPDATE_TIME = bindItem.EVENT_TIME;
                    ruleGroupItem.EVENT_NAME = CommonConst.EVENT_NAME.Update;
                    ruleGroupItem.EVENT_TIME = bindItem.EVENT_TIME;
                    ruleGroupItem.EVENT_USER = bindItem.EVENT_USER;
                    helper.AddUpdateTrans<WmcRuleGroup>(ruleGroupItem);
                }
            }
            int resultHist = helperHist.RunTransaction();
            int result = helper.RunTransaction();
            msg = $"已成功操作1条规则组数据， {result-1} 条关联规则数据，共计操作{result}条数据,产生{resultHist}条规则更新数据";

            //启用状态变化通知EAP
            if (!bindItem.IS_ENABLE.Equals(groupItem.IS_ENABLE) && result > 0)
            {
                switch (groupItem.IS_ENABLE.ToUpper())
                {
                    case "Y":
                        _signal.SendSignal(TopicKey.Cmd_ConfigUpdate, _settings.ExternalSrvInfo.wmc.ServerName,
                            new
                            {
                                RedisKey = _settings.ExternalSrvInfo.wmc.ServerName,
                                CustList = new List<string>() { }
                            });
                        break;
                    case "N":
                        _signal.SendSignal(TopicKey.Cmd_ConfigUpdate, _settings.ExternalSrvInfo.wmc.ServerName,
                            new
                            {
                                RedisKey = _settings.ExternalSrvInfo.wmc.ServerName,
                                CustList = new List<string>() { $"{groupItem.CUST_ID}\\{groupItem.REG_GROUP}"
                            }
                            });
                        break;
                    default:
                        break;
                }
            }
            return result > 0;
        }

        /// <summary>
        /// 获取 绑定的规则组
        /// </summary>
        /// <param name="bindItem"></param>
        /// <param name="helper"></param>
        /// <param name="helperHist"></param>
        /// <returns></returns>
        private WmcGroup CreatOrUpdateWmcGroup(WaferMapConvertBindV bindItem, 
            ref TransactionHelper helper, ref TransactionHelper helperHist)
        {
            List<WmcGroup> groupList = tnt.Select<WmcGroup>(("CUST_ID", bindItem.CUST_ID), ("REG_GROUP", bindItem.REG_GROUP))?.OrderByDescending(x => x.VERSION)?.ToList();
            var maxVersion = (null == groupList || groupList.Count == 0) ? "001" : groupList[0].VERSION;
            WmcGroup groupItem = groupList?.FirstOrDefault(v => v.VERSION == bindItem.VERSION);
            
            if (null == groupItem)
            {
                groupItem = new WmcGroup
                {
                    ID = _wmcRuleSrv.CreateWmcRuleId(1).FirstOrDefault(),
                    VERSION = bindItem.VERSION,
                    COMBINATION_TYPE = bindItem.COMBINATION_TYPE,
                    ROOT_PATH = bindItem.ROOT_PATH,
                    CUST_ID = bindItem.CUST_ID,
                    REG_GROUP = bindItem.REG_GROUP,
                    FAILED_PATH = bindItem.FAILED_PATH,
                    SUCCESS_PATH = bindItem.SUCCESS_PATH,
                    BAK_PATH = bindItem.BAK_PATH,
                    FAULT_TOLERANCE_LIMIT = bindItem.FAULT_TOLERANCE_LIMIT,
                    IS_ENABLE = bindItem.IS_ENABLE,
                    CREATE_USER = bindItem.EVENT_USER,
                    CREATE_TIME = bindItem.EVENT_TIME,
                    EVENT_NAME = CommonConst.EVENT_NAME.Insert,
                    EVENT_USER = bindItem.EVENT_USER,
                    EVENT_TIME = bindItem.EVENT_TIME
                };
                helper.AddInsertTrans<WmcGroup>(groupItem);
            }
            else
            {
                groupItem.COMBINATION_TYPE = bindItem.COMBINATION_TYPE;
                groupItem.ROOT_PATH = bindItem.ROOT_PATH;
                groupItem.CUST_ID = bindItem.CUST_ID;
                groupItem.REG_GROUP = bindItem.REG_GROUP;
                groupItem.FAILED_PATH = bindItem.FAILED_PATH;
                groupItem.SUCCESS_PATH = bindItem.SUCCESS_PATH;
                groupItem.BAK_PATH = bindItem.BAK_PATH;
                groupItem.FAULT_TOLERANCE_LIMIT = bindItem.FAULT_TOLERANCE_LIMIT;
                groupItem.IS_ENABLE = bindItem.IS_ENABLE;
                
                switch (bindItem.IS_NEW_VERSION)
                {
                    case true:
                        int newVersion = int.Parse(maxVersion) + 1; 
                        groupItem.VERSION = string.Format("{0:d3}", newVersion);
                        groupItem.CREATE_USER = bindItem.EVENT_USER;
                        groupItem.CREATE_TIME = bindItem.EVENT_TIME;
                        groupItem.EVENT_NAME = CommonConst.EVENT_NAME.Insert;
                        groupItem.EVENT_USER = bindItem.EVENT_USER;
                        groupItem.EVENT_TIME = bindItem.EVENT_TIME;
                        helper.AddInsertTrans<WmcGroup>(groupItem);
                        break;
                    case false:
                        WmcGroupHist groupItemHist = new WmcGroupHist
                        {
                            GUID = Guid.NewGuid().ToString(),
                            TIME_KEY = TimeUtil.GetNowDateTime_20(),
                            ID = groupItem.ID,
                            VERSION = groupItem.VERSION,
                            COMBINATION_TYPE = groupItem.COMBINATION_TYPE,
                            ROOT_PATH = groupItem.ROOT_PATH,
                            CUST_ID = groupItem.CUST_ID,
                            REG_GROUP = groupItem.REG_GROUP,
                            FAILED_PATH = groupItem.FAILED_PATH,
                            SUCCESS_PATH = groupItem.SUCCESS_PATH,
                            BAK_PATH = groupItem.BAK_PATH,
                            FAULT_TOLERANCE_LIMIT = groupItem.FAULT_TOLERANCE_LIMIT,
                            IS_ENABLE = groupItem.IS_ENABLE,
                            CREATE_TIME = groupItem.CREATE_TIME,
                            CREATE_USER = groupItem.CREATE_USER,
                            UPDATE_TIME = groupItem.UPDATE_TIME,
                            UPDATE_USER = groupItem.UPDATE_USER,
                            EVENT_NAME = groupItem.EVENT_NAME,
                            EVENT_TIME = groupItem.EVENT_TIME,
                            EVENT_USER = groupItem.EVENT_USER,
                            BIN_CODE_TRANSFER = groupItem.BIN_CODE_TRANSFER,
                            BIN_CODE_LENGTH = groupItem.BIN_CODE_LENGTH,
                            FILE_EXTENSION = groupItem.FILE_EXTENSION,
                            SKIP_COLUMN = groupItem.SKIP_COLUMN,
                            SKIP_ROW = groupItem.SKIP_ROW,
                            BIN_CODE_SPLIT = groupItem.BIN_CODE_SPLIT,
                            SUBSTRATE_TYPE = groupItem.SUBSTRATE_TYPE,
                            BIN_CODE_TRANSFER_CUR = groupItem.BIN_CODE_TRANSFER_CUR,
                            GOOD_BC = groupItem.GOOD_BC,
                            NULL_BC = groupItem.NULL_BC,
                            WAFER_ID_GEN_STRATEGY = groupItem.WAFER_ID_GEN_STRATEGY
                        };
                        helperHist.AddInsertTrans<WmcGroupHist>(groupItemHist);

                        groupItem.UPDATE_USER = bindItem.EVENT_USER;
                        groupItem.UPDATE_TIME = bindItem.EVENT_TIME;
                        groupItem.EVENT_NAME = CommonConst.EVENT_NAME.Update;
                        groupItem.EVENT_USER = bindItem.EVENT_USER;
                        groupItem.EVENT_TIME = bindItem.EVENT_TIME;
                        helper.AddUpdateTrans<WmcGroup>(groupItem);
                        break;
                }
            }

            return groupItem;
        }

        /// <summary>
        /// 客户规则维护绑定时需要校验（LotID,waferID,MAP）规则是否存在 
        /// </summary>
        /// <param name="groupItem"></param>
        /// <param name="ruleList"></param>
        /// <param name="msg"></param>
        /// <returns></returns>
        private bool IsBindWmcRule(WmcGroup groupItem, List<WmcRule> ruleList, ref string msg) {
            if (null == ruleList || ruleList.Count == 0)
            {
                msg = "请至少绑定一条转换规则";
                return false;
            }

            WmcRule bindRegColLot = ruleList.FirstOrDefault(t => t.REG_NAME == "LOT_ID_COL");
            if (null == bindRegColLot)
            {
                msg = "未绑定LotID的转换规则";
                return false;
            }
            WmcRule bindRegColWafer = ruleList.FirstOrDefault(t => t.REG_NAME == "WAFER_ID_COL");
            if (null == bindRegColWafer)
            {
                msg = "未绑定WaferID的转换规则";
                return false;
            } 
            if ("SINGLE".Equals(groupItem.COMBINATION_TYPE))
            {
                WmcRule bindRegColMap = ruleList.FirstOrDefault(item => item.REG_TYPE == "BINMAPLINESTART"
                                || item.REG_TYPE == "BINMAPLINEEND"
                                || item.REG_TYPE == "BODY");
                if (null == bindRegColMap)
                {
                    msg = "未绑定MAP的转换规则";
                    return false;
                }
            }
            else if ("MULTI".Equals(groupItem.COMBINATION_TYPE))
            {
                WmcRule bindRegColMapStart = ruleList.FirstOrDefault(item => item.REG_TYPE == "MULTIBINMAPSTART");                
                if (null == bindRegColMapStart)
                {
                    WmcRule bindRegColMap = ruleList.FirstOrDefault(item => item.REG_TYPE == "BINMAPLINESTART"
                                                || item.REG_TYPE == "BINMAPLINEEND"
                                                || item.REG_TYPE == "BODY");
                    if (null == bindRegColMap)
                    {
                        msg = "未绑定MAP的转换规则";
                        return false;
                    }
                    msg = $"Wafer数量为:{groupItem.COMBINATION_TYPE},未绑定MAP的转换规则MULTIBINMAPSTART";
                    return false;
                }
                WmcRule bindRegColMapEnd = ruleList.FirstOrDefault(item => item.REG_TYPE == "MULTIBINMAPEND");
                if (null == bindRegColMapEnd)
                {
                    msg = $"Wafer数量为:{groupItem.COMBINATION_TYPE},未绑定MAP的转换规则MULTIBINMAPEND";
                    return false;
                }
            }
            
            return true;
        }

        /// <summary>
        /// 删除 WaferMap转换规则组信息
        /// </summary>
        /// <param name="wmcGroup"></param>
        /// <param name="userId"></param> 
        /// <returns></returns>
        public bool DelWmsRuleGroup(WmcGroup wmcGroup, string userId)
        {
            TransactionHelper transHelper = new TransactionHelper();
            WmcGroup entity = tnt.Select<WmcGroup>(wmcGroup)?.FirstOrDefault();
            if (null != entity)
            {
                //保存删除前的数据，并记录删除人员及删除时间
                WmcGroupHist wmcGroupHist = new WmcGroupHist()
                {
                    GUID = Guid.NewGuid().ToString(),
                    TIME_KEY = TimeUtil.GetNowDateTime_20(),
                    ID = entity.ID,
                    VERSION = entity.VERSION,
                    COMBINATION_TYPE = entity.COMBINATION_TYPE,
                    ROOT_PATH = entity.ROOT_PATH,
                    CUST_ID = entity.CUST_ID,
                    REG_GROUP = entity.REG_GROUP,
                    FAILED_PATH = entity.FAILED_PATH,
                    SUCCESS_PATH = entity.SUCCESS_PATH,
                    BAK_PATH = entity.BAK_PATH,
                    FAULT_TOLERANCE_LIMIT = entity.FAULT_TOLERANCE_LIMIT,
                    IS_ENABLE = entity.IS_ENABLE,
                    CREATE_TIME = entity.CREATE_TIME,
                    CREATE_USER = entity.CREATE_USER,
                    UPDATE_TIME = entity.UPDATE_TIME,
                    UPDATE_USER = entity.UPDATE_USER,
                    EVENT_NAME = CommonConst.EVENT_NAME.Delete,
                    EVENT_TIME = DateTime.Now,
                    EVENT_USER = userId,
                    BIN_CODE_TRANSFER = entity.BIN_CODE_TRANSFER,
                    BIN_CODE_LENGTH = entity.BIN_CODE_LENGTH,
                    FILE_EXTENSION = entity.FILE_EXTENSION,
                    SKIP_COLUMN = entity.SKIP_COLUMN,
                    SKIP_ROW = entity.SKIP_ROW,
                    BIN_CODE_SPLIT = entity.BIN_CODE_SPLIT,
                    SUBSTRATE_TYPE = entity.SUBSTRATE_TYPE,
                    BIN_CODE_TRANSFER_CUR = entity.BIN_CODE_TRANSFER_CUR,
                    GOOD_BC = entity.GOOD_BC,
                    NULL_BC = entity.NULL_BC,
                    WAFER_ID_GEN_STRATEGY = entity.WAFER_ID_GEN_STRATEGY
                };
                transHelper.AddInsertTrans<WmcGroupHist>(wmcGroupHist);

                //执行删除操作
                transHelper.AddDeleteTrans<WmcGroup>(entity);
            } 
            return transHelper.RunTransaction() > 0;
        }
    }
}
