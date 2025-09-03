using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Nebula.EAP.EC3I.WebApi.Models;
using Nebula.EAP.EC3I.WebApi.Models._ViewDieEntities;
using Nebula.EAP.EC3I.WebApi.Utilities;
using Nebula.Next.Common.Model;
using Nebula.Next.Common.RedisCommon;
using Newtonsoft.Json;
using NPOI.SS.Formula.Functions;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Runtime.Serialization.Formatters.Binary;
using TNT.Engine;
using TNT.Engine.Utilities;
using TNT.Engine.WebQuery;
using WebApiExtends.Logging;

namespace Nebula.EAP.EC3I.WebApi.Services
{
    /// <summary>
    /// 
    /// </summary>
    public class WaferBinCodeSettingsSrv
    {
        private readonly AppSettings _settings;
        private readonly WebQueryCenter _dataCenter;
        private readonly Msg _msg;

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="settings"></param>
        /// <param name="dataCenter"></param>
        /// <param name="msg"></param>
        public WaferBinCodeSettingsSrv(IOptions<AppSettings> settings, [FromServices] WebQueryCenter dataCenter, Msg msg)
        {
            _settings = settings.Value;
            _dataCenter = dataCenter;
            _msg = msg;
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
        /// 查询WaferMap BIN规则列表（以CUST_ID、ROULE_ID分组）
        /// </summary>
        /// <param name="custId"></param>
        /// <param name="pager"></param>
        /// <returns></returns>
        public Dictionary<string, object> GetList(string custId, Pager pager)
        {
            var list = GetWEBQueryData("GetWaferBinCodeSettings", _dataCenter.GetDefaultVer(),
                                        ("CUST_ID", custId),
                                        ("CURR_PAGE", pager.Page),
                                        ("PAGE_SIZE", pager.Size)).ToList();
            int total = list?.Count > 0 ? (int)(list[0].TOTAL) : 0;
            return new Dictionary<string, object>
            {
                { CommonConst.ResultKey.IsOk, true },
                { CommonConst.ResultKey.Msg, "查询成功！" },
                { CommonConst.ResultKey.List, list },
                { CommonConst.ResultKey.RecordsTotal, total}
            };
        }

        /// <summary>
        /// 查询WaferMap BIN规则详情
        /// </summary>
        /// <param name="custId"></param>
        /// <param name="ruleId"></param>
        /// <returns></returns>
        public Dictionary<string, object> GetBinRuleDetails(string custId, string ruleId)
        {
            List<BinColorBase> waferMapCodeList = GetWEBQueryData("GetWaferBinCodeSettings", "V200_0002",
                                        ("CUST_ID", custId),
                                        ("ROULE_ID", ruleId)).ToList<BinColorBase>();
            int total = null == waferMapCodeList ? 0 : waferMapCodeList.Count;
            return new Dictionary<string, object>
            {
                { CommonConst.ResultKey.IsOk, true },
                { CommonConst.ResultKey.Msg, "查询成功！" },
                { CommonConst.ResultKey.List, waferMapCodeList },
                { CommonConst.ResultKey.RecordsTotal, total}
            };
        }

        /// <summary>
        /// 获取WaferMap的颜色设置
        /// </summary>
        /// <param name="lotId"></param>
        /// <param name="waferId"></param>
        /// <param name="waferVersion"></param>
        /// <param name="custId"></param>
        /// <returns></returns>
        public List<BinColorBase> GetWaferMapColorSettings(string lotId, string waferId, string waferVersion, string custId)
        {
            return GetWEBQueryData("GetWaferBinCodeSettings", "V200_0003",
                                        ("LOT_ID", lotId),
                                        ("WAFER_ID", waferId),
                                        ("WAFER_VERSION", waferVersion),
                                        ("CUST_ID", custId),
                                        ("ROULE_ID",""))?.ToList<BinColorBase>();
        }

        /// <summary>
        /// 新增/编辑规则(客户)
        /// </summary>
        /// <param name="waferMapCodeList"></param>
        /// <param name="userId"></param>
        /// <param name="msg"></param>
        /// <returns></returns>
        public bool SaveOrUpdateBinColorBase(List<BinColorBase> waferMapCodeList, string userId, ref string msg)
        {
            TransactionHelper transHelper = new TransactionHelper();

            var ruleId = waferMapCodeList[0].ROULE_ID;
            if (!string.IsNullOrEmpty(waferMapCodeList[0].ROULE_ID))
            {
                //删除原有配置信息
                List<(string, object)> delWhere = new List<(string, object)>
                {
                    ("CUST_ID", waferMapCodeList[0].CUST_ID),
                    ("ROULE_ID", waferMapCodeList[0].ROULE_ID)
                };
                var delSql = tnt.GetBean(_settings.ConnStr.DataBase.Key).GetSpliceDeleteSql("BIN_COLOR_BASE", TntUtility.getEqualPar(delWhere.ToArray()));
                transHelper.AddSqlTrans(_settings.ConnStr.DataBase.Key, delSql, delWhere.ToArray());
            }
            else 
            {
                ruleId = CreateWmcRuleId(1).FirstOrDefault();
            }

            foreach (BinColorBase waferMapCode in waferMapCodeList) {
                waferMapCode.ROULE_ID = ruleId;
                waferMapCode.EVENT_USER = userId;
                waferMapCode.EVENT_NAME = CommonConst.EVENT_NAME.Insert;
                waferMapCode.EVENT_TIME = DateTime.Now;
                transHelper.AddInsertTrans<BinColorBase>(waferMapCode);
            }
            int result = transHelper.RunTransaction();
            msg = result>0 ? "操作成功！" : "操作失败！";
            return result>0;
        }

        /// <summary>
        /// 新增/编辑规则(Wafer)
        /// </summary>
        /// <param name="binColorWaferList"></param>
        /// <param name="userId"></param>
        /// <param name="msg"></param>
        /// <returns></returns>
        public bool SaveOrUpdateBinColorWafer(List<BinColorWafer> binColorWaferList, string userId, ref string msg)
        {
            TransactionHelper transHelper = new TransactionHelper();
            foreach (BinColorWafer binColorWafer in binColorWaferList) {
                if (string.IsNullOrWhiteSpace(binColorWafer.ROULE_ID)) {
                    binColorWafer.ROULE_ID = null;
                    transHelper.AddDeleteTrans(binColorWafer);
                }
                else if (tnt.IsExits(binColorWafer))
                {
                    binColorWafer.EVENT_USER = userId;
                    binColorWafer.EVENT_NAME = CommonConst.EVENT_NAME.Update;
                    binColorWafer.EVENT_TIME = DateTime.Now;
                    transHelper.AddUpdateTrans(binColorWafer);                    
                } 
                else 
                {
                    binColorWafer.EVENT_USER = userId;
                    binColorWafer.EVENT_NAME = CommonConst.EVENT_NAME.Insert;
                    binColorWafer.EVENT_TIME = DateTime.Now;
                    transHelper.AddInsertTrans(binColorWafer);
                } 
            }
            int result = transHelper.RunTransaction();
            msg = "影响${result}条数据";
            return result > 0;
        }

        /// <summary>
        /// 新增/编辑规则(Lot)
        /// </summary>
        /// <param name="binColorToV"></param>
        /// <param name="userId"></param>
        /// <param name="msg"></param>
        /// <returns></returns>
        public bool SaveOrUpdateBinColorLot(BinColorToV binColorToV, string userId, ref string msg)
        {
            TransactionHelper transHelper = new TransactionHelper();
            //1.删除精确到wafer的规则
            foreach (BinColorWafer binColorWafer in binColorToV.binColorWafer)
            {
                if (string.IsNullOrWhiteSpace(binColorWafer.ROULE_ID))
                {   //该批次下的所有wafer都采用默认颜色规则 
                    List<string> waferIdList = tnt.Select<WaferMap>(("LOT_ID", binColorWafer.WAFER_ID))
                                                        .Select(o => o.WAFER_ID)
                                                        .Distinct().ToList();
                    foreach (string waferId in waferIdList) {
                        BinColorWafer newObj = TntUtility.DeepClone(binColorWafer);
                        newObj.ROULE_ID = null;
                        newObj.WAFER_ID = waferId;
                        newObj.WAFER_VERSION = null;
                        transHelper.AddDeleteTrans(newObj);
                    }                    
                }
                else
                {
                    //只有该wafer采用默认规则
                    transHelper.AddDeleteTrans(binColorWafer);
                }                
            }
            //2.新增/编辑精确到Lot的规则
            foreach (BinColorLot binColorLot in binColorToV.binColorLot)
            {
                if (string.IsNullOrWhiteSpace(binColorLot.ROULE_ID))
                {
                    binColorLot.ROULE_ID = null;
                    transHelper.AddDeleteTrans(binColorLot);
                }
                else if (tnt.IsExits(binColorLot))
                {
                    binColorLot.EVENT_USER = userId;
                    binColorLot.EVENT_NAME = CommonConst.EVENT_NAME.Update;
                    binColorLot.EVENT_TIME = DateTime.Now;
                    transHelper.AddUpdateTrans(binColorLot);
                }
                else
                {
                    binColorLot.EVENT_USER = userId;
                    binColorLot.EVENT_NAME = CommonConst.EVENT_NAME.Insert;
                    binColorLot.EVENT_TIME = DateTime.Now;
                    transHelper.AddInsertTrans(binColorLot);
                }
            }
            
            int result = transHelper.RunTransaction();
            msg = "影响${result}条数据";
            return result > 0;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="waferMapCode"></param>
        /// <param name="userId"></param>
        /// <param name="msg"></param>
        /// <returns></returns>
        public bool EnableBinRule(BinColorBase waferMapCode, string userId, ref string msg)
        {
            TransactionHelper transHelper = new TransactionHelper();
            Dictionary<string, object> _dicInfo = new Dictionary<string, object>() {
                { "IS_DEFAULT", "Y" }
            };
            List<(string, object)> delWhere = new List<(string, object)>
            {
                ("CUST_ID", waferMapCode.CUST_ID),
                ("ROULE_ID", waferMapCode.ROULE_ID)
            };
            var updateSql = tnt.GetBean(_settings.ConnStr.DataBase.Key)
                               .GetSpliceUpdateSql("BIN_COLOR_BASE", _dicInfo, TntUtility.getEqualPar(delWhere.ToArray()));
            //拼接参数合并(按顺序拼接)
            var parms = _dicInfo.Select(a => ValueTuple.Create(a.Key, a.Value))
                                   .Concat(delWhere.Select(b => ValueTuple.Create(b.Item1, b.Item2))).ToArray();
            transHelper.AddSqlTrans(_settings.ConnStr.DataBase.Key, updateSql, parms);
            int result = transHelper.RunTransaction();
            msg = result > 0 ? "操作成功！" : "操作失败！";
            return result > 0;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="waferMapCode"></param>
        /// <param name="msg"></param>
        /// <returns></returns>
        public bool DelBinRule(BinColorBase waferMapCode, ref string msg)
        {
            int count = TntExtend.ExecuteDelete(_settings.ConnStr.DataBase.Key, "BIN_COLOR_BASE",
                                            ("CUST_ID", waferMapCode.CUST_ID),
                                            ("ROULE_ID", waferMapCode.ROULE_ID)); 
            msg = count>0 ? "Delete sucess" : "Delete fail";
            return count > 0;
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
