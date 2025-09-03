using Nebula.EAP.EC3I.WebApi.Models;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TNT.Engine;
using TNT.Engine.Entity;

namespace Nebula.EAP.EC3I.WebApi.Services
{
    /// <summary>
    /// 
    /// </summary>
    public class FdcSrv
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="modelId"></param>
        /// <param name="eqpId"></param>
        /// <returns></returns>
        public List<SelectComboxVM> GetAllTraceIdInFactByModelAndEqp(string modelId, string eqpId)
        {
            List<ValueTuple<string, object>> vtPar = new List<(string, object)>();
            if (!string.IsNullOrWhiteSpace(modelId)) vtPar.Add(("EQP_MODEL", modelId));
            if (!string.IsNullOrWhiteSpace(eqpId)) vtPar.Add(("EQP_ID", eqpId));

            var custFdcRuleConfigCmbx = tnt.Select<CustFdcRuleConfig>(vtPar.ToArray()).ToList();

            var distinctSelectComboxVM = custFdcRuleConfigCmbx
                .Select(o => new { o.EQP_MODEL, o.EQP_ID, o.TRACE_ID })    //, o.FREQUENCY, o.TIME_OUT
                .Distinct()
                .Select(o => new SelectComboxVM() { value = o.TRACE_ID, label = o.TRACE_ID })
                .OrderByDescending(o => o.value)
                .ToList();

            return distinctSelectComboxVM;

        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="traceId"></param>
        /// <param name="modelId"></param>
        /// <param name="eqpId"></param>
        /// <returns></returns>
        public List<CustFdcRuleConfigView> GetCustFdcRuleConfigByTraceId(string traceId, string modelId, string eqpId)
        {
            List<ValueTuple<string, object>> vtPar = new List<(string, object)>();
            if (!string.IsNullOrWhiteSpace(traceId)) vtPar.Add(("TRACE_ID", traceId));
            if (!string.IsNullOrWhiteSpace(modelId)) vtPar.Add(("EQP_MODEL", modelId));
            if (!string.IsNullOrWhiteSpace(eqpId)) vtPar.Add(("EQP_ID", eqpId));

            var custFdcRuleConfigs = tnt.Select<CustFdcRuleConfig>(vtPar.ToArray());

            List<CustFdcRuleConfigView> custFdcRuleConfigViews = new List<CustFdcRuleConfigView>();

            custFdcRuleConfigs.ForEach((item) =>
            {
                var custFdcRuleSvids = tnt.Select<CustFdcRuleSvid>(("TRACE_ID", item.TRACE_ID), ("EQP_MODEL", item.EQP_MODEL), ("EQP_ID", item.EQP_ID)).ToList();

                CustFdcRuleConfigView custFdcRuleConfigView = new()
                {
                    TRACE_ID = item.TRACE_ID,
                    TRACE_NAME = item.TRACE_NAME,
                    START_CEID = item.START_CEID,
                    START_ALIAS = item.START_ALIAS,
                    START_DESC = item.START_DESC,
                    END_CEID = item.END_CEID,
                    END_ALIAS = item.END_ALIAS,
                    END_DESC = item.END_DESC,
                    EQP_TYPE = item.EQP_TYPE,
                    EQP_MODEL = item.EQP_MODEL,
                    EQP_ID = item.EQP_ID,
                    FREQUENCY = item.FREQUENCY,
                    TIMEOUT = item.TIMEOUT,
                    CONFIG_DESC = item.CONFIG_DESC,
                    REPORT_ID = item.REPORT_ID,
                    SVID_LIST = custFdcRuleSvids
                };

                custFdcRuleConfigViews.Add(custFdcRuleConfigView);
            });


            return custFdcRuleConfigViews;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="modelId"> MODEL_ID</param>
        /// <param name="paraAttr"> SVID or CEID</param>
        /// <returns></returns>
        public List<TransferBoxVM> GetCustFdcBasePara(string modelId, string paraAttr = "CEID")
        {
            var custFdcBaseParas = tnt.Select<CustFdcBasePara>(("MODEL_ID",modelId),("PARA_ATTR",paraAttr));

            var distinctSelectComboxVM = custFdcBaseParas.Select(o => new { o.PARA_ID, o.PARA_NAME, o.PARA_DESC }).Distinct()
                .Select(o => new TransferBoxVM() { key = o.PARA_ID, label = o.PARA_NAME })
                .ToList();

            return distinctSelectComboxVM;

        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public List<CustFdcRuleConfig> GetAllTraceIdInFact()
        {
            var custFdcRuleConfigs = tnt.Select<CustFdcRuleConfig>().ToList();

            return custFdcRuleConfigs;

        }
        /***
        /// <summary>
        /// 
        /// </summary>
        /// <param name="custFdcRuleCfgView"></param>
        /// <returns></returns>
        [Obsolete("Use SaveCustFdcBaseRule Now", true)]
        public bool SaveCustFdcBaseRuleX(CustFdcRuleConfigView custFdcRuleCfgView)
        {
            //// 是否根据 Report 新增 SVID
            //bool isByReportInsertSvid = custFdcRuleCfgView.IS_BY_REPORT_INSERT_SVID;
            

            TransactionHelper transactionHelper = new TransactionHelper();
            // TRACE_ID 为 0 表示 新增  后台自动再生成 TRACE_ID
            // 0 - 4,294,967,295 U4

            if ("0".Equals(custFdcRuleCfgView.TRACE_ID))
            {
                // 新增

                // 查询 TRACE_ID 
                //List<CUST_FDC_RULE_CONFIG> custFdcRuleConfigs = GetAllTraceIdInFact();
                // 按前缀区分查询
                List<CUST_FDC_RULE_CONFIG> custFdcRuleConfigs = GetAllTraceIdInFactByPrefix(CommonConst.TraceId.Prefix);

                var newTraceId = string.Empty;

                if (custFdcRuleConfigs.Count == 0)
                {
                    newTraceId = CommonConst.TraceId.Prefix + "00000001";
                }
                else
                {
                    var maxTraceId = custFdcRuleConfigs.Max(x => x.TRACE_ID);
                    var maxStr = maxTraceId.Substring(CommonConst.TraceId.Prefix.Length);
                    if (int.TryParse(maxStr, out int maxVal))
                    {
                        newTraceId = CommonConst.TraceId.Prefix + (maxVal + 1).ToString().PadLeft(8, '0');
                    }
                    else
                    {
                        // TraceId 解析异常
                        return false;
                    }
                }


                CUST_FDC_RULE_CONFIG custFdcRuleCfg = new()
                {
                    TRACE_ID = newTraceId,   //custFdcRuleCfgView.TRACE_ID,
                    TRACE_NAME = custFdcRuleCfgView.TRACE_NAME ?? "",
                    START_CEID = custFdcRuleCfgView.START_CEID,
                    START_ALIAS = custFdcRuleCfgView.START_ALIAS ?? "",
                    START_DESC = custFdcRuleCfgView.START_DESC ?? "",
                    END_CEID = custFdcRuleCfgView.END_CEID,
                    END_ALIAS = custFdcRuleCfgView.END_ALIAS ?? "",
                    END_DESC = custFdcRuleCfgView.END_DESC ?? "",
                    EQP_TYPE = custFdcRuleCfgView.EQP_TYPE,
                    EQP_MODEL = custFdcRuleCfgView.EQP_MODEL,
                    EQP_ID = custFdcRuleCfgView.EQP_ID,
                    FREQUENCY = custFdcRuleCfgView.FREQUENCY,
                    TIMEOUT = custFdcRuleCfgView.TIMEOUT,
                    CONFIG_DESC = custFdcRuleCfgView.CONFIG_DESC ?? "",
                    REPORT_ID = custFdcRuleCfgView.REPORT_ID??""
                };

                transactionHelper.AddInsertTrans<CUST_FDC_RULE_CONFIG>(custFdcRuleCfg);


                if (true)
                {
                    // 根据 ReportId 查找 SVID
                    var svids = GetSvidByReportId(custFdcRuleCfgView.EQP_MODEL, custFdcRuleCfgView.REPORT_ID);
                    if (svids.Count > 0)
                    {
                        svids.ForEach((s) =>
                        {
                            CUST_FDC_RULE_SVID custFdcRuleSvid = new CUST_FDC_RULE_SVID()
                            {
                                TRACE_ID = newTraceId,   //s.TRACE_ID,
                                SVID = s.SVID,
                                SVID_DESC = s.SVID_DESC ?? ""
                            };

                            transactionHelper.AddInsertTrans<CUST_FDC_RULE_SVID>(custFdcRuleSvid);

                            CUST_FDC_RULE_REPORT custFdcRuleReport = new CUST_FDC_RULE_REPORT()
                            {
                                TRACE_ID = newTraceId,   //s.TRACE_ID,
                                REPORT_ID = s.RPTID,
                                SVID_INDEX = s.SVID_INDEX,
                                SVID_NAME = s.SVID_DESC ?? ""
                            };

                            transactionHelper.AddInsertTrans<CUST_FDC_RULE_REPORT>(custFdcRuleReport);

                        });
                    }
                }
                else
                {
                    custFdcRuleCfgView.SVID_LIST.ForEach((s) => {
                        var custFdcBasePara = tnt.Select<CUST_FDC_BASE_PARA>(("MODEL_ID", custFdcRuleCfgView.EQP_MODEL),("PARA_ID", s.SVID), ("PARA_ATTR", "SVID"));
                        if (custFdcBasePara.Count > 0)
                        {
                            CUST_FDC_RULE_SVID custFdcRuleConfig = new CUST_FDC_RULE_SVID()
                            {
                                TRACE_ID = newTraceId,   //s.TRACE_ID,
                                SVID = s.SVID,
                                SVID_DESC = custFdcBasePara[0].PARA_NAME ?? ""
                            };

                            transactionHelper.AddInsertTrans<CUST_FDC_RULE_SVID>(custFdcRuleConfig);
                        }
                    });
                }
            }
            else
            {
                // 更新

                CUST_FDC_RULE_CONFIG custFdcRuleCfg = new()
                {
                    TRACE_ID = custFdcRuleCfgView.TRACE_ID,
                    TRACE_NAME = custFdcRuleCfgView.TRACE_NAME ?? "",
                    START_CEID = custFdcRuleCfgView.START_CEID,
                    START_ALIAS = custFdcRuleCfgView.START_ALIAS ?? "",
                    START_DESC = custFdcRuleCfgView.START_DESC ?? "",
                    END_CEID = custFdcRuleCfgView.END_CEID,
                    END_ALIAS = custFdcRuleCfgView.END_ALIAS ?? "",
                    END_DESC = custFdcRuleCfgView.END_DESC ?? "",
                    EQP_TYPE = custFdcRuleCfgView.EQP_TYPE,
                    EQP_MODEL = custFdcRuleCfgView.EQP_MODEL,
                    EQP_ID = custFdcRuleCfgView.EQP_ID,
                    FREQUENCY = custFdcRuleCfgView.FREQUENCY,
                    TIMEOUT = custFdcRuleCfgView.TIMEOUT,
                    CONFIG_DESC = custFdcRuleCfgView.CONFIG_DESC ?? "",
                    REPORT_ID = custFdcRuleCfgView.REPORT_ID??""
                };

                transactionHelper.AddUpdateTrans<CUST_FDC_RULE_CONFIG>(custFdcRuleCfg);


                if (true)
                {
                    // 根据 ReportId 查找 SVID
                    
                    var custFdcRuleSvids = tnt.Select<CUST_FDC_RULE_SVID>(("TRACE_ID", custFdcRuleCfgView.TRACE_ID));

                    custFdcRuleSvids.ForEach((c) =>
                    {
                        transactionHelper.AddDeleteTrans<CUST_FDC_RULE_SVID>(c);
                    });

                    var custFdcRuleReports = tnt.Select<CUST_FDC_RULE_REPORT>(("TRACE_ID", custFdcRuleCfgView.TRACE_ID));

                    custFdcRuleReports.ForEach((r) =>
                    {
                        transactionHelper.AddDeleteTrans<CUST_FDC_RULE_REPORT>(r);
                    });

                    var svids = GetSvidByReportId(custFdcRuleCfgView.EQP_MODEL, custFdcRuleCfgView.REPORT_ID);
                    if (svids.Count > 0)
                    {
                        svids.ForEach((s) =>
                        {
                            CUST_FDC_RULE_SVID custFdcRuleSvid = new CUST_FDC_RULE_SVID()
                            {
                                TRACE_ID = custFdcRuleCfgView.TRACE_ID,
                                SVID = s.SVID,
                                SVID_DESC = s.SVID_DESC ?? ""
                            };

                            transactionHelper.AddInsertTrans<CUST_FDC_RULE_SVID>(custFdcRuleSvid);

                            CUST_FDC_RULE_REPORT custFdcRuleReport = new CUST_FDC_RULE_REPORT()
                            {
                                TRACE_ID = custFdcRuleCfgView.TRACE_ID,
                                REPORT_ID = s.RPTID,
                                SVID_INDEX = s.SVID_INDEX,
                                SVID_NAME = s.SVID_DESC ?? ""
                            };

                            transactionHelper.AddInsertTrans<CUST_FDC_RULE_REPORT>(custFdcRuleReport);

                        });
                    }

                }
                else
                {
                    var custFdcRuleSvids = tnt.Select<CUST_FDC_RULE_SVID>(("TRACE_ID", custFdcRuleCfgView.TRACE_ID));

                    custFdcRuleSvids.ForEach((c) =>
                    {
                        transactionHelper.AddDeleteTrans<CUST_FDC_RULE_SVID>(c);
                    });

                    custFdcRuleCfgView.SVID_LIST.ForEach((s) => {
                        var custFdcBasePara = tnt.Select<CUST_FDC_BASE_PARA>(("MODEL_ID", custFdcRuleCfgView.EQP_MODEL), ("PARA_ID", s.SVID), ("PARA_ATTR", "SVID"));
                        if (custFdcBasePara.Count > 0)
                        {
                            CUST_FDC_RULE_SVID custFdcRuleConfig = new CUST_FDC_RULE_SVID()
                            {
                                TRACE_ID = s.TRACE_ID,
                                SVID = s.SVID,
                                SVID_DESC = custFdcBasePara[0].PARA_NAME ?? ""
                            };

                            transactionHelper.AddInsertTrans<CUST_FDC_RULE_SVID>(custFdcRuleConfig);
                        }
                    });
                }

            }

            return transactionHelper.RunTransaction() > 0;
        }
        ***/
        /// <summary>
        /// 
        /// </summary>
        /// <param name="custFdcRuleCfgView"></param>
        /// <param name="msg"></param>
        /// <returns></returns>
        public bool SaveCustFdcBaseRule(CustFdcRuleConfigView custFdcRuleCfgView, ref string msg)
        {
            /***
            //// 是否根据 Report 新增 SVID
            //bool isByReportInsertSvid = custFdcRuleCfgView.IS_BY_REPORT_INSERT_SVID;
            */
            bool isNew = custFdcRuleCfgView.IS_NEW;

            TransactionHelper transactionHelper = new TransactionHelper();
            // TRACE_ID  新增
            // 0 - 4,294,967,295 U4

            if (isNew)
            {
                // 新增

                var newTraceId = custFdcRuleCfgView.TRACE_ID;
                // 按 EQP_ID 和 MODEL_ID 查询
                List<CustFdcRuleConfig> custFdcRuleConfigs = GetAllTraceIdInFactByModelEqp(custFdcRuleCfgView.EQP_ID, custFdcRuleCfgView.EQP_MODEL, custFdcRuleCfgView.TRACE_ID);

                if (custFdcRuleConfigs.Count > 0)
                {
                    msg = "TraceId 已存在!";
                    return false;
                }
                else
                {
                    CustFdcRuleConfig custFdcRuleCfg = new()
                    {
                        TRACE_ID = custFdcRuleCfgView.TRACE_ID,  // 新增时由前台输入
                        TRACE_NAME = custFdcRuleCfgView.TRACE_NAME ?? "",
                        START_CEID = custFdcRuleCfgView.START_CEID,
                        START_ALIAS = custFdcRuleCfgView.START_ALIAS ?? "",
                        START_DESC = custFdcRuleCfgView.START_DESC ?? "",
                        END_CEID = custFdcRuleCfgView.END_CEID,
                        END_ALIAS = custFdcRuleCfgView.END_ALIAS ?? "",
                        END_DESC = custFdcRuleCfgView.END_DESC ?? "",
                        EQP_TYPE = custFdcRuleCfgView.EQP_TYPE,
                        EQP_MODEL = custFdcRuleCfgView.EQP_MODEL,
                        EQP_ID = custFdcRuleCfgView.EQP_ID,
                        FREQUENCY = custFdcRuleCfgView.FREQUENCY,
                        TIMEOUT = custFdcRuleCfgView.TIMEOUT,
                        CONFIG_DESC = custFdcRuleCfgView.CONFIG_DESC ?? "",
                        REPORT_ID = custFdcRuleCfgView.REPORT_ID ?? ""
                    };

                    transactionHelper.AddInsertTrans<CustFdcRuleConfig>(custFdcRuleCfg);

                    // 根据 ReportId 查找 SVID
                    var svids = GetSvidByReportId(custFdcRuleCfgView.EQP_MODEL, custFdcRuleCfgView.REPORT_ID);
                    if (svids.Count > 0)
                    {
                        svids.ForEach((s) =>
                        {
                            /***
                            // CUST_FDC_RULE_SVID 由 SVID_LIST 决定
                            //CUST_FDC_RULE_SVID custFdcRuleSvid = new CUST_FDC_RULE_SVID()
                            //{
                            //    TRACE_ID = newTraceId,   //s.TRACE_ID,
                            //    SVID = s.SVID,
                            //    SVID_DESC = s.SVID_DESC ?? ""
                            //};

                            //transactionHelper.AddInsertTrans<CUST_FDC_RULE_SVID>(custFdcRuleSvid);
                            */

                            CustFdcRuleReport custFdcRuleReport = new CustFdcRuleReport()
                            {
                                TRACE_ID = newTraceId,   //s.TRACE_ID,
                                REPORT_ID = s.RPTID,
                                SVID_INDEX = s.SVID_INDEX,
                                SVID_NAME = s.SVID_DESC ?? "",
                                EQP_ID = custFdcRuleCfgView.EQP_ID,
                                EQP_MODEL = custFdcRuleCfgView.EQP_MODEL
                            };

                            transactionHelper.AddInsertTrans<CustFdcRuleReport>(custFdcRuleReport);

                        });
                    }
                    custFdcRuleCfgView.SVID_LIST.ForEach((s) =>
                    {
                        var custFdcBasePara = tnt.Select<CustFdcBasePara>(("MODEL_ID", custFdcRuleCfgView.EQP_MODEL), ("PARA_ID", s.SVID), ("PARA_ATTR", "SVID"));
                        if (custFdcBasePara.Count > 0)
                        {
                            CustFdcRuleSvid custFdcRuleConfig = new CustFdcRuleSvid()
                            {
                                TRACE_ID = newTraceId,   //s.TRACE_ID,
                                SVID = s.SVID,
                                SVID_DESC = custFdcBasePara[0].PARA_NAME ?? "",
                                EQP_ID = custFdcRuleCfgView.EQP_ID,
                                EQP_MODEL = custFdcRuleCfgView.EQP_MODEL
                            };

                            transactionHelper.AddInsertTrans<CustFdcRuleSvid>(custFdcRuleConfig);
                        }
                    });
                }
            }
            else
            {
                // 更新

                // 按 EQP_ID 和 MODEL_ID 查询
                List<CustFdcRuleConfig> custFdcRuleConfigs = GetAllTraceIdInFactByModelEqp(custFdcRuleCfgView.EQP_ID, custFdcRuleCfgView.EQP_MODEL, custFdcRuleCfgView.TRACE_ID);

                if (custFdcRuleConfigs.Count != 1)
                {
                    msg = "TraceId 不存在!";
                    return false;
                }
                else
                {
                    CustFdcRuleConfig custFdcRuleCfg = custFdcRuleConfigs[0];
                    custFdcRuleCfg.TRACE_NAME = custFdcRuleCfgView.TRACE_NAME ?? "";
                    custFdcRuleCfg.START_CEID = custFdcRuleCfgView.START_CEID;
                    custFdcRuleCfg.START_ALIAS = custFdcRuleCfgView.START_ALIAS ?? "";
                    custFdcRuleCfg.START_DESC = custFdcRuleCfgView.START_DESC ?? "";
                    custFdcRuleCfg.END_CEID = custFdcRuleCfgView.END_CEID;
                    custFdcRuleCfg.END_ALIAS = custFdcRuleCfgView.END_ALIAS ?? "";
                    custFdcRuleCfg.END_DESC = custFdcRuleCfgView.END_DESC ?? "";
                    custFdcRuleCfg.FREQUENCY = custFdcRuleCfgView.FREQUENCY;
                    custFdcRuleCfg.TIMEOUT = custFdcRuleCfgView.TIMEOUT;
                    custFdcRuleCfg.CONFIG_DESC = custFdcRuleCfgView.CONFIG_DESC ?? "";
                    custFdcRuleCfg.REPORT_ID = custFdcRuleCfgView.REPORT_ID ?? "";

                    transactionHelper.AddUpdateTrans<CustFdcRuleConfig>(custFdcRuleCfg);


                        // 根据 ReportId 查找 SVID
                        /***
                        //var custFdcRuleSvids = tnt.Select<CUST_FDC_RULE_SVID>(("TRACE_ID", custFdcRuleCfgView.TRACE_ID));

                        //custFdcRuleSvids.ForEach((c) =>
                        //{
                        //    transactionHelper.AddDeleteTrans<CUST_FDC_RULE_SVID>(c);
                        //});
                        */

                        var custFdcRuleReports = tnt.Select<CustFdcRuleReport>(("TRACE_ID", custFdcRuleCfgView.TRACE_ID), ("EQP_MODEL", custFdcRuleCfgView.EQP_MODEL), ("EQP_ID", custFdcRuleCfgView.EQP_ID));

                        custFdcRuleReports.ForEach((r) =>
                        {
                            transactionHelper.AddDeleteTrans<CustFdcRuleReport>(r);
                        });

                        var svids = GetSvidByReportId(custFdcRuleCfgView.EQP_MODEL, custFdcRuleCfgView.REPORT_ID);
                        if (svids.Count > 0)
                        {
                            svids.ForEach((s) =>
                            {
                                /***
                                // CUST_FDC_RULE_SVID 由 SVID_LIST 决定
                                //CUST_FDC_RULE_SVID custFdcRuleSvid = new CUST_FDC_RULE_SVID()
                                //{
                                //    TRACE_ID = custFdcRuleCfgView.TRACE_ID,
                                //    SVID = s.SVID,
                                //    SVID_DESC = s.SVID_DESC ?? ""
                                //};

                                //transactionHelper.AddInsertTrans<CUST_FDC_RULE_SVID>(custFdcRuleSvid);
                                */

                                CustFdcRuleReport custFdcRuleReport = new CustFdcRuleReport()
                                {
                                    TRACE_ID = custFdcRuleCfgView.TRACE_ID,
                                    REPORT_ID = s.RPTID,
                                    SVID_INDEX = s.SVID_INDEX,
                                    SVID_NAME = s.SVID_DESC ?? "",
                                    EQP_ID = custFdcRuleCfgView.EQP_ID,
                                    EQP_MODEL = custFdcRuleCfgView.EQP_MODEL
                                };

                                transactionHelper.AddInsertTrans<CustFdcRuleReport>(custFdcRuleReport);

                            });
                        }



                        var custFdcRuleSvids = tnt.Select<CustFdcRuleSvid>(("TRACE_ID", custFdcRuleCfgView.TRACE_ID), ("EQP_MODEL", custFdcRuleCfgView.EQP_MODEL), ("EQP_ID", custFdcRuleCfgView.EQP_ID));

                        custFdcRuleSvids.ForEach((c) =>
                        {
                            transactionHelper.AddDeleteTrans<CustFdcRuleSvid>(c);
                        });

                        custFdcRuleCfgView.SVID_LIST.ForEach((s) => {
                            var custFdcBasePara = tnt.Select<CustFdcBasePara>(("MODEL_ID", custFdcRuleCfgView.EQP_MODEL), ("PARA_ID", s.SVID), ("PARA_ATTR", "SVID"));
                            if (custFdcBasePara.Count > 0)
                            {
                                CustFdcRuleSvid custFdcRuleConfig = new CustFdcRuleSvid()
                                {
                                    TRACE_ID = s.TRACE_ID,
                                    SVID = s.SVID,
                                    SVID_DESC = custFdcBasePara[0].PARA_NAME ?? "",
                                    EQP_ID = custFdcRuleCfgView.EQP_ID,
                                    EQP_MODEL = custFdcRuleCfgView.EQP_MODEL
                                };

                                transactionHelper.AddInsertTrans<CustFdcRuleSvid>(custFdcRuleConfig);
                            }
                        });
                }

            }

            return transactionHelper.RunTransaction() > 0;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="modelId"> MODEL_ID</param>
        /// <returns></returns>
        public List<PullDownGridVM> GetEqpReportLink(string modelId)
        {
            var eqpReportLink = tnt.Select<EqpReportLink>(("MODEL_ID", modelId));

            var distinctPullDownGridVM = eqpReportLink.Select(o => new { o.MODEL_ID, o.RPTID }).Distinct()
                .Select(o => new PullDownGridVM() { MODEL_ID = o.MODEL_ID, RPTID = o.RPTID, SVID_LIST = null })
                .ToList();

            distinctPullDownGridVM.ForEach((item)=> {

                var pullDownGridExpands = eqpReportLink.Where(o => o.MODEL_ID == item.MODEL_ID && o.RPTID == item.RPTID)
                .Select(o => new PullDownGridExpand() { SVID = o.SVID, SVID_INDEX = o.SVID_INDEX, SVID_DESC = o.SVID_DESC }).ToList();

                item.SVID_LIST = pullDownGridExpands;
            });

            return distinctPullDownGridVM;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="modelId"></param>
        /// <param name="reportId"></param>
        /// <returns></returns>
        public List<EqpReportLink> GetSvidByReportId(string modelId, string reportId)
        {
            return tnt.Select<EqpReportLink>(("MODEL_ID", modelId),("RPTID", reportId));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public List<CustFdcRuleConfig> GetAllTraceIdInFactByPrefix(string TraceIdPrefix)
        {
            var custFdcRuleConfigs = tnt.SelectByOperator<CustFdcRuleConfig>(("TRACE_ID", OperatorType.LikeRight, TraceIdPrefix + "%")).ToList();

            return custFdcRuleConfigs;

        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public List<CustFdcRuleConfig> GetAllTraceIdInFactByModelEqp(string eqpId, string modelId, string traceId)
        {
            var custFdcRuleConfigs = tnt.SelectByOperator<CustFdcRuleConfig>(("EQP_ID", OperatorType.Equal, eqpId), ("EQP_MODEL", OperatorType.Equal, modelId), ("TRACE_ID", OperatorType.Equal, traceId)).ToList();

            return custFdcRuleConfigs;

        }

    }
}
