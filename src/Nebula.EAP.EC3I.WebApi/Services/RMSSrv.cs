using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Nebula.EAP.EC3I.WebApi.Models;
using Nebula.EAP.EC3I.WebApi.Models._ViewEntities;
using Nebula.Next.Common.Model;
using Nebula.Next.Utilities;
using Nebula.Next.Utilities.PPCHelper;
using Org.BouncyCastle.Ocsp;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Reflection;
using TNT.Engine;
using TNT.Engine.Entity;
using TNT.Engine.WebQuery;
using WebApiExtends.Logging;

namespace Nebula.EAP.EC3I.WebApi.Services
{
    /// <summary>
    /// rms 相关服务类
    /// </summary>
    public class RmsSrv
    {
        private double magScreen = 1;
        private readonly double magnificationZoom = 1;
        private double moveX = 0;
        private double moveY = 0;

        private readonly WebQueryCenter _dataCenter;

        /// <summary>
        /// 构造函数
        /// </summary> 
        /// <param name="dataCenter"></param>
        public RmsSrv([FromServices] WebQueryCenter dataCenter)
        {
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
        /// 根据条件查询所有登记信息
        /// </summary>
        /// <param name="carrierId"></param>
        /// <param name="eqpId"></param>
        /// <param name="eventUser"></param>
        /// <param name="mesUser"></param>
        /// <param name="beginTime"></param>
        /// <param name="endTime"></param>
        /// <param name="pager"></param>
        /// <returns></returns>
        public JsonMessage GetAllMesLogin(string carrierId, string eqpId, string eventUser, string mesUser, string beginTime, string endTime, [FromQuery] Pager pager = default)
        {
            var list = _dataCenter.QueryDataTable("GetAllMesLogin", _dataCenter.GetDefaultVer(),
                ("START_TIME", beginTime),
                ("END_TIME", endTime),
                ("CARRIER_ID", carrierId),
                ("EQP_ID", eqpId),
                ("EVENT_USER", eventUser),
                ("MES_USER", mesUser)).ToList<MesLogin>();
            int total = list.Count;
            list = list.OrderByDescending(x => x.EVENT_TIME).Skip((pager.Page - 1) * pager.Size).Take(pager.Size).ToList();
            return new JsonMessage()
            {
                status = 1000,
                isOk = true,
                message = "查询成功！",
                total = total,
                data = list
            };
        }

        /// <summary>
        /// 删除登记信息
        /// </summary>
        /// <param name="input"></param>
        /// <param name="UserId"></param>
        /// <returns></returns>
        public JsonMessage DelMesLogin(CommonInputList input, string UserId)
        {
            TransactionHelper helper = new TransactionHelper();
            foreach (CommonInputV obj in input.list)
            {
                var delObj = tnt.SelectByOperator<MesLogin>(("EQP_ID", OperatorType.Equal, obj.EQP_ID), ("CARRIER_ID", OperatorType.Equal, obj.CARRIER_ID)).FirstOrDefault();
                if (delObj != null)
                {
                    helper.AddDeleteTrans<MesLogin>(delObj);
                    MesLoginHist his = new MesLoginHist()
                    {
                        GUID = System.Guid.NewGuid().ToString(),
                        TIME_KEY = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss FFFFFFF"),
                        EQP_ID = delObj.EQP_ID,
                        CARRIER_ID = delObj.CARRIER_ID,
                        MES_USER = delObj.MES_USER,
                        MES_PASSWORD = delObj.MES_PASSWORD,
                        EVENT_NAME = CommonConst.EVENT_NAME.Delete,
                        EVENT_TIME = DateTime.Now,
                        EVENT_USER = UserId
                    };
                    helper.AddInsertTrans<MesLoginHist>(his);
                }
            }
            int count = helper.RunTransaction();
            return new JsonMessage()
            {
                status = 1000,
                isOk = true,
                message = $"成功删除{count / 2}条数据！"
            };
        }

        /// <summary>
        /// 插入或者更新登记信息
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public JsonMessage CreateOrUpdateMesLogin(MesLogin input)
        {
            TransactionHelper helper = new TransactionHelper();
            var mes_login = tnt.Select<MesLogin>(("EQP_ID", input.EQP_ID), ("CARRIER_ID", input.CARRIER_ID)).FirstOrDefault();
            if (mes_login != null && input.EVENT_TIME == null)
            {
                return new JsonMessage()
                {
                    status = 1001,
                    isOk = false,
                    message = $"设备:{input.EQP_ID},载具：{input.CARRIER_ID} 已经存在，不能重复插入！"
                };
            }
            else if (mes_login != null && input.EVENT_TIME != null)
            {
                //CommonConst
                MesLoginHist his = new MesLoginHist()
                {
                    GUID = System.Guid.NewGuid().ToString(),
                    TIME_KEY = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss FFFFFFF"),
                    EQP_ID = mes_login.EQP_ID,
                    CARRIER_ID = mes_login.CARRIER_ID,
                    MES_USER = mes_login.MES_USER,
                    MES_PASSWORD = mes_login.MES_PASSWORD,
                    EVENT_NAME = CommonConst.EVENT_NAME.Update,
                    EVENT_TIME = DateTime.Now,
                    EVENT_USER = input.EVENT_USER
                };
                helper.AddInsertTrans<MesLoginHist>(his);

                mes_login.MES_USER = input.MES_USER;
                mes_login.EVENT_NAME = CommonConst.EVENT_NAME.Update;
                mes_login.EVENT_USER = input.EVENT_USER;
                mes_login.EVENT_TIME = DateTime.Now;
                mes_login.MES_PASSWORD = input.MES_PASSWORD;

                helper.AddUpdateTrans<MesLogin>(mes_login);

            }
            else
            {
                input.EVENT_TIME = DateTime.Now;
                input.EVENT_NAME = CommonConst.EVENT_NAME.Insert;
                helper.AddInsertTrans<MesLogin>(input);

                MesLoginHist his = new MesLoginHist()
                {
                    GUID = System.Guid.NewGuid().ToString(),
                    TIME_KEY = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss FFFFFFF"),
                    EQP_ID = input.EQP_ID,
                    CARRIER_ID = input.CARRIER_ID,
                    MES_USER = input.MES_USER,
                    MES_PASSWORD = input.MES_PASSWORD,
                    EVENT_NAME = CommonConst.EVENT_NAME.Insert,
                    EVENT_TIME = DateTime.Now,
                    EVENT_USER = input.EVENT_USER
                };
                helper.AddInsertTrans<MesLoginHist>(his);
            }
            int count = helper.RunTransaction();
            return new JsonMessage()
            {
                status = 1000,
                isOk = true,
                message = "操作成功！",
                total = count
            };
        }

        /// <summary>
        /// 根据查询条件获取所有warmUp卡控的信息
        /// </summary>
        /// <param name="eqp_id"></param>
        /// <param name="pager"></param>
        /// <returns></returns>
        public JsonMessage GetAllEqpCHRules(string eqp_id, [FromServices] Pager pager)
        {
            List<EqpChamberRule> list;
            if (!string.IsNullOrEmpty(eqp_id))
            {
                list = tnt.SelectByOperator<EqpChamberRule>(("EQP_ID", OperatorType.Like, '%' + eqp_id + '%'));
            }
            else
            {
                list = tnt.Select<EqpChamberRule>();
            }
            int total = list.Count;
            list = list.Skip((pager.Page - 1) * pager.Size).Take(pager.Size).ToList();
            return new JsonMessage()
            {
                status = 1000,
                isOk = true,
                message = "查询成功！",
                total = total,
                data = list
            };
        }

        /// <summary>
        /// 插入warmUp卡控信息
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public JsonMessage CreateOrUpdateEqpCHRule(EqpChamberRule input)
        {
            TransactionHelper helper = new TransactionHelper();
            JsonMessage result = new JsonMessage()
            {
                isOk = true,
                message = "操作成功！",
                status = 1000

            };
            var eqpCHRule = tnt.SelectByOperator<EqpChamberRule>(("EQP_ID", OperatorType.Equal, input.EQP_ID), ("CHAMBER_ID", OperatorType.Equal, input.CHAMBER_ID), ("RULE_ID", OperatorType.Equal, input.RULE_ID)).FirstOrDefault();
            if (eqpCHRule != null && input.EVENT_TIME == null)
            {
                result.isOk = false;
                result.message = "数据已经存在，插入失败！";
                result.status = 1001;
                return result;
            }
            else if (eqpCHRule != null && input.EVENT_TIME != null)
            {
                //维护信息都是主键，不存在更新
                eqpCHRule.IS_ACTIVE = input.IS_ACTIVE;
                eqpCHRule.EVENT_TIME = DateTime.Now;
                eqpCHRule.EVENT_USER = input.EVENT_USER;
                eqpCHRule.EVENT_NAME = CommonConst.EVENT_NAME.Update;
                helper.AddUpdateTrans<EqpChamberRule>(eqpCHRule);

                EqpChamberRuleHist his = new EqpChamberRuleHist()
                {
                    TIME_KEY = DateTime.Now.ToString("yyyy-MM-dd hh:mm:ss fffffff"),
                    RULE_ID = input.RULE_ID,
                    IS_ACTIVE = input.IS_ACTIVE,
                    EVENT_NAME = CommonConst.EVENT_NAME.Insert,
                    EVENT_TIME = DateTime.Now,
                    EVENT_USER = input.EVENT_USER,
                    CHAMBER_ID = input.CHAMBER_ID,
                    EQP_ID = input.EQP_ID
                };
                helper.AddInsertTrans<EqpChamberRuleHist>(his);
            }
            else
            {

                input.EVENT_NAME = CommonConst.EVENT_NAME.Insert;
                input.EVENT_TIME = DateTime.Now;

                helper.AddInsertTrans<EqpChamberRule>(input);
                EqpChamberRuleHist his = new EqpChamberRuleHist()
                {
                    TIME_KEY = DateTime.Now.ToString("yyyy-MM-dd hh:mm:ss fffffff"),
                    RULE_ID = input.RULE_ID,
                    IS_ACTIVE = input.IS_ACTIVE,
                    EVENT_NAME = CommonConst.EVENT_NAME.Insert,
                    EVENT_TIME = DateTime.Now,
                    EVENT_USER = input.EVENT_USER,
                    CHAMBER_ID = input.CHAMBER_ID,
                    EQP_ID = input.EQP_ID
                };
                helper.AddInsertTrans<EqpChamberRuleHist>(his);
            }
            int count = helper.RunTransaction();
            result.total = count;
            return result;
        }

        /// <summary>
        /// 获取建模参数履历弹框 坐标比较结果表格的数据
        /// </summary>
        /// <param name="timeKey"></param>
        /// <param name="eqpId"></param>
        /// <param name="recipeId"></param>
        /// <param name="pager"></param>
        /// <returns></returns>
        public Dictionary<string, object> GetRecipeCoordinateCheck(string timeKey, string eqpId, string recipeId, [FromServices] Pager pager)
        {
            var list = GetWEBQueryData("GetRecipeCoordinateCheckList", _dataCenter.GetDefaultVer(),
               ("TIME_KEY", timeKey),
               ("EQP_ID", eqpId),
               ("RECIPE_ID", recipeId),
               ("CURR_PAGE", pager.Page),
               ("PAGE_SIZE", pager.Size))?.ToList<RecipeCoordinateCheck>();
            int total = list?.Count > 0 ? (int)(list[0].TOTAL) : 0;
            return new Dictionary<string, object>
            {
                { CommonConst.ResultKey.IsOk, true },
                { CommonConst.ResultKey.Msg, "查询成功！" },
                { CommonConst.ResultKey.RecordsTotal, total},
                { CommonConst.ResultKey.List, list },
            };
        }

        /// <summary>
        /// 删除warmup
        /// </summary>
        /// <param name="input"></param>
        /// <param name="userId"></param>
        /// <returns></returns>
        public JsonMessage DeleteEqpCHRule(CommonInputList input, string userId)
        {
            TransactionHelper helper = new TransactionHelper();
            foreach (CommonInputV obj in input.list)
            {
                var eqpCHRule = tnt.SelectByOperator<EqpChamberRule>(("EQP_ID", OperatorType.Equal, obj.EQP_ID), ("CHAMBER_ID", OperatorType.Equal, obj.CHAMBER_ID), ("RULE_ID", OperatorType.Equal, obj.RULE_ID)).FirstOrDefault();
                if (eqpCHRule != null)
                {
                    helper.AddDeleteTrans<EqpChamberRule>(eqpCHRule);
                    EqpChamberRuleHist his = new EqpChamberRuleHist()
                    {
                        EQP_ID = eqpCHRule.EQP_ID,
                        CHAMBER_ID = eqpCHRule.CHAMBER_ID,
                        RULE_ID = eqpCHRule.RULE_ID,
                        EVENT_NAME = CommonConst.EVENT_NAME.Delete,
                        EVENT_TIME = DateTime.Now,
                        EVENT_USER = userId,
                        TIME_KEY = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss FFFFFFF")
                    };
                    helper.AddInsertTrans<EqpChamberRuleHist>(his);
                }

            }
            int count = helper.RunTransaction();
            return new JsonMessage()
            {
                status = 1000,
                isOk = true,
                message = $"成功删除{count / 2}条数据！"
            };
        }

        /// <summary>
        /// 查询所有的规则明细
        /// </summary>
        /// <param name="RuleId"></param>
        /// <param name="pager"></param>
        /// <returns></returns>
        public JsonMessage GetAllEqpCHRulesSpec(string RuleId, [FromServices] Pager pager)
        {
            List<EqpChamberRuleSpec> list;
            if (!string.IsNullOrEmpty(RuleId))
            {
                list = tnt.SelectByOperator<EqpChamberRuleSpec>(("RULE_ID", OperatorType.Like, RuleId));
            }
            else
            {
                list = tnt.Select<EqpChamberRuleSpec>();
            }
            int total = list.Count;
            list = list.OrderByDescending(x => x.EVENT_TIME).Skip((pager.Page - 1) * pager.Size).Take(pager.Size).ToList();
            return new JsonMessage()
            {
                status = 1000,
                isOk = true,
                message = "查询成功！",
                total = total,
                data = list
            };
        }

        /// <summary>
        /// 新增或者修改规则明细
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public JsonMessage CreateOrUpdateEqpCHRuleSpec(EqpChamberRuleSpec input)
        {
            TransactionHelper helper = new TransactionHelper();
            var ruleSpec = tnt.SelectByOperator<EqpChamberRuleSpec>(("RULE_ID", OperatorType.Equal, input.RULE_ID)).FirstOrDefault();
            if (ruleSpec != null && input.EVENT_TIME == null)
            {
                return new JsonMessage()
                {
                    status = 1001,
                    isOk = false,
                    message = $"已经存在，不能重复添加！"
                };
            }
            else if (ruleSpec != null && input.EVENT_TIME != null)
            {
                EqpChamberRuleSpecHist his = new EqpChamberRuleSpecHist()
                {
                    IDLE_TIME = ruleSpec.IDLE_TIME,
                    IS_CHAMBER = ruleSpec.IS_CHAMBER,
                    IS_DUMMY = ruleSpec.IS_DUMMY,
                    QTY = ruleSpec.QTY,
                    EVENT_NAME = CommonConst.EVENT_NAME.Update,
                    RULE_ID = ruleSpec.RULE_ID,
                    TIME_KEY = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss FFFFFFF"),
                    EVENT_USER = input.EVENT_USER,
                    EVENT_TIME = DateTime.Now
                };
                helper.AddInsertTrans<EqpChamberRuleSpecHist>(his);

                ruleSpec.IDLE_TIME = input.IDLE_TIME;
                ruleSpec.IS_CHAMBER = input.IS_CHAMBER;
                ruleSpec.IS_DUMMY = input.IS_DUMMY;
                ruleSpec.QTY = input.QTY;
                ruleSpec.EVENT_NAME = CommonConst.EVENT_NAME.Update;
                ruleSpec.EVENT_TIME = DateTime.Now;
                ruleSpec.EVENT_USER = input.EVENT_USER;
                helper.AddUpdateTrans<EqpChamberRuleSpec>(ruleSpec);

            }
            else
            {
                input.EVENT_TIME = DateTime.Now;
                input.EVENT_NAME = CommonConst.EVENT_NAME.Insert;
                helper.AddInsertTrans<EqpChamberRuleSpec>(input);
                EqpChamberRuleSpecHist his = new EqpChamberRuleSpecHist()
                {
                    IDLE_TIME = input.IDLE_TIME,
                    IS_CHAMBER = input.IS_CHAMBER,
                    IS_DUMMY = input.IS_DUMMY,
                    QTY = input.QTY,
                    EVENT_NAME = CommonConst.EVENT_NAME.Insert,
                    RULE_ID = input.RULE_ID,
                    TIME_KEY = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss FFFFFFF"),
                    EVENT_USER = input.EVENT_USER,
                    EVENT_TIME = DateTime.Now
                };
                helper.AddInsertTrans<EqpChamberRuleSpecHist>(his);
            }
            int count = helper.RunTransaction();
            return new JsonMessage()
            {
                status = 1000,
                isOk = true,
                message = "操作成功！",
                total = count
            };
        }

        /// <summary>
        /// 根据规则ID删除规则明细
        /// </summary>
        /// <param name="input"></param>
        /// <param name="UserId"></param>
        /// <returns></returns>
        public JsonMessage DeleteCHRuleSpec(CommonInputList input, string UserId)
        {
            TransactionHelper helper = new TransactionHelper();
            foreach (CommonInputV obj in input.list)
            {
                var delObj = tnt.SelectByOperator<EqpChamberRuleSpec>(("RULE_ID", OperatorType.Equal, obj.RULE_ID)).FirstOrDefault();
                if (delObj != null)
                {
                    helper.AddDeleteTrans<EqpChamberRuleSpec>(delObj);
                    EqpChamberRuleSpecHist his = new EqpChamberRuleSpecHist()
                    {
                        IDLE_TIME = delObj.IDLE_TIME,
                        IS_CHAMBER = delObj.IS_CHAMBER,
                        IS_DUMMY = delObj.IS_DUMMY,
                        QTY = delObj.QTY,
                        EVENT_NAME = CommonConst.EVENT_NAME.Delete,
                        RULE_ID = delObj.RULE_ID,
                        TIME_KEY = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss FFFFFFF"),
                        EVENT_USER = UserId,
                        EVENT_TIME = DateTime.Now
                    };
                    helper.AddInsertTrans<EqpChamberRuleSpecHist>(his);
                }
            }
            int count = helper.RunTransaction();
            return new JsonMessage()
            {
                status = 1000,
                isOk = true,
                message = $"成功删除{count / 2}条数据！",
                total = count
            };
        }

        /// <summary>
        /// 根据设备编号，参数编号，参数类型，参数组查询操作历史记录
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public JsonMessage GetRecipeParamHist(CommonInputV input)
        {
            string beginDate = input.BEGIN_DATE.ToString("yyyy-MM-dd");
            string endDate = input.END_DATE.AddDays(1).ToString("yyyy-MM-dd");
            var list = GetWEBQueryData("GetRecipeParamHist", _dataCenter.GetDefaultVer(),
                ("EVENT_TIME_START", beginDate),
                ("EVENT_TIME_END", endDate),
                ("MODEL_ID", input.MODEL_ID),
                ("PARA_ID", input.PARA_ID),
                ("PARA_TYPE", input.PARA_TYPE),
                ("PARA_GROUP", input.PARA_GROUP))?.ToList<RecipeParaHistDtoV>();

            int count = null == list ? 0 : list.Count;
            list = list.Skip((input.Page - 1) * input.Size).Take(input.Size).ToList();
            return new JsonMessage()
            {
                status = 1000,
                isOk = true,
                data = list,
                total = count,
                message = "查询成功！"
            };
        }

        /// <summary>
        /// 根据设备编号，参数编号，参数类型，参数组查询操作历史记录 的数据导出
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public JsonMessage GetRecipeParamHistExportData(CommonInputV input)
        {
            string beginDate = input.BEGIN_DATE.ToString("yyyy-MM-dd");
            string endDate = input.END_DATE.AddDays(1).ToString("yyyy-MM-dd");
            var list = GetWEBQueryData("GetRecipeParamHist", _dataCenter.GetDefaultVer(), ("EVENT_TIME_START", beginDate), ("EVENT_TIME_END", endDate), ("MODEL_ID", input.MODEL_ID), ("PARA_ID", input.PARA_ID), ("PARA_TYPE", input.PARA_TYPE), ("PARA_GROUP", input.PARA_GROUP))?.ToList<RecipeParaHistDtoV>();

            int count = null == list ? 0 : list.Count;
            return new JsonMessage()
            {
                status = 1000,
                isOk = true,
                data = list,
                total = count,
                message = "查询成功！"
            };
        }

        /// <summary>
        /// 设备参数管理 列表查询
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public JsonMessage GetEqpParaList(CommonInputV input)
        {
            JsonMessage res = new JsonMessage()
            {
                status = 1000,
                isOk = true,
                message = "查询成功！"
            };
            var list = _dataCenter.QueryDataTable("GetEqpParaList", _dataCenter.GetDefaultVer(), ("MODEL_ID", input.MODEL_ID), ("EQP_ID", input.EQP_ID), ("PARA_ID", input.PARA_ID)).ToList<EqpParaSpec>();
            int count = list.Count;
            list = list.Skip((input.Page - 1) * input.Size).Take(input.Size).ToList<EqpParaSpec>();
            res.total = count;
            res.data = list;
            return res;
        }

        /// <summary>
        /// 创建设备参数卡控值
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public JsonMessage CreateOrUpdateEqpPara(EqpParaSpec input)
        {
            JsonMessage res = new JsonMessage()
            {
                status = 1000,
                isOk = true,
                message = "操作成功！"
            };
            TransactionHelper helper = new TransactionHelper();
            if (input.UPDATE_TIME != default(DateTime))
            {
                var obj = tnt.SelectByOperator<EqpParaSpec>(
                    ("MODEL_ID", OperatorType.Equal, input.MODEL_ID),
                    ("EQP_ID", OperatorType.Equal, input.EQP_ID),
                    ("PARA_ID", OperatorType.Equal, input.PARA_ID)).FirstOrDefault();
                if (null == obj) obj = new EqpParaSpec();

                obj.LOWER_LIMIT = input.LOWER_LIMIT;
                obj.UPPER_LIMIT = input.UPPER_LIMIT;
                obj.PARA_UNITS = input.PARA_UNITS;
                obj.PARA_NAME = input.PARA_NAME;
                obj.TARGET = input.TARGET;
                obj.UPDATE_USER = input.UPDATE_USER;
                obj.PARA_ATTR = input.PARA_ATTR;
                obj.UPDATE_TIME = DateTime.Now;
                obj.PARA_MODE = input.PARA_MODE;
                helper.AddUpdateTrans<EqpParaSpec>(obj);
                EqpParaSpecHist his = new EqpParaSpecHist()
                {
                    TIME_KEY = DateTime.Now.ToString("yyyy-mm-dd HH:mm:ss FFFFFFF"),
                    EVENT_NAME = CommonConst.EVENT_NAME.Update,
                    UPDATE_TIME = DateTime.Now,
                    UPDATE_USER = input.UPDATE_USER,
                    MODEL_ID = obj.MODEL_ID,
                    EQP_ID = obj.EQP_ID,
                    PARA_ID = obj.PARA_ID,
                    LOWER_LIMIT = obj.LOWER_LIMIT,
                    UPPER_LIMIT = obj.UPPER_LIMIT,
                    PARA_UNITS = obj.PARA_UNITS,
                    PARA_NAME = obj.PARA_NAME,
                    TARGET = obj.TARGET,
                    PARA_MODE = obj.PARA_MODE
                };
                helper.AddInsertTrans<EqpParaSpecHist>(his);
                int count = helper.RunTransaction();
                if (count > 0)
                {
                    res.isOk = true;
                    res.message = "更新成功！";
                }
                else
                {
                    res.isOk = false;
                    res.message = "更新失败！";
                }
                return res;
            }
            else
            {
                var obj = tnt.SelectByOperator<EqpParaSpec>(("MODEL_ID", OperatorType.Equal, input.MODEL_ID), ("EQP_ID", OperatorType.Equal, input.EQP_ID), ("PARA_ID", OperatorType.Equal, input.PARA_ID)).FirstOrDefault();
                if (obj != null)
                {
                    res.status = 1001;
                    res.isOk = false;
                    res.message = "主键不能重复！";
                    return res;
                }
                input.UPDATE_TIME = DateTime.Now;
                helper.AddInsertTrans<EqpParaSpec>(input);

                EqpParaSpecHist his = new EqpParaSpecHist()
                {
                    TIME_KEY = DateTime.Now.ToString("yyyy-mm-dd HH:mm:ss FFFFFFF"),
                    EVENT_NAME = CommonConst.EVENT_NAME.Insert,
                    UPDATE_TIME = DateTime.Now,
                    UPDATE_USER = input.UPDATE_USER,
                    MODEL_ID = input.MODEL_ID,
                    EQP_ID = input.EQP_ID,
                    PARA_ID = input.PARA_ID,
                    LOWER_LIMIT = input.LOWER_LIMIT,
                    UPPER_LIMIT = input.UPPER_LIMIT,
                    PARA_UNITS = input.PARA_UNITS,
                    PARA_NAME = input.PARA_NAME,
                    TARGET = input.TARGET,
                    PARA_MODE = input.PARA_MODE
                };
                helper.AddInsertTrans<EqpParaSpecHist>(his);
                int count = helper.RunTransaction();
                if (count > 0)
                {
                    res.isOk = true;
                    res.message = "添加成功！";
                }
                else
                {
                    res.isOk = false;
                    res.message = "添加失败！";
                }
                return res;
            }
        }

        /// <summary>
        /// 根据key删除
        /// </summary>
        /// <param name="input"></param>
        /// <param name="UserId"></param>
        /// <returns></returns>
        public JsonMessage DeleteEqpPara(CommonInputList input, string UserId)
        {
            JsonMessage res = new JsonMessage()
            {
                status = 1000,
                isOk = true,
                message = ""
            };
            TransactionHelper helper = new TransactionHelper();
            foreach (CommonInputV obj in input.list)
            {
                var delObj = tnt.SelectByOperator<EqpParaSpec>(("MODEL_ID", OperatorType.Equal, obj.MODEL_ID), ("EQP_ID", OperatorType.Equal, obj.EQP_ID), ("PARA_ID", OperatorType.Equal, obj.PARA_ID)).FirstOrDefault();
                helper.AddDeleteTrans<EqpParaSpec>(delObj);
            }
            int count = helper.RunTransaction();
            if (count > 0)
            {
                res.isOk = true;
                res.message = "删除成功！";
            }
            else
            {
                res.isOk = false;
                res.message = "删除失败！";
            }
            return res;
        }

        /// <summary>
        /// 建模参数比对履历页面 查询
        /// </summary>
        /// <param name="modelId"></param>
        /// <param name="eqpId"></param>
        /// <param name="isResult"></param>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <param name="pager"></param>
        /// <returns></returns>
        public Dictionary<string, object> GetRecipeParamCheckHistList(string modelId, string eqpId, string isResult, string startTime, string endTime, [FromQuery] Pager pager = default)
        {
            var list = _dataCenter.QueryDataTable("GetRecipeHistList", "V200_0002",
                ("MODEL_ID", modelId),
                ("EQP_ID", eqpId),
                ("IS_RESULT", isResult),
                ("EVENT_TIME_START", startTime),
                ("EVENT_TIME_END", endTime),
                ("EVENT_NAME", "ParaCheck"),
                ("CURR_PAGE", pager.Page),
                ("PAGE_SIZE", pager.Size)).ToList<RecipeHist>();
            int total = list?.Count > 0 ? list[0].TOTAL : 0;

            return new Dictionary<string, object>
            {
                { CommonConst.ResultKey.IsOk, true },
                { CommonConst.ResultKey.Msg, "查询成功！" },
                { CommonConst.ResultKey.RecordsTotal, total},
                { CommonConst.ResultKey.List, list },
            };
        }

        /// <summary>
        /// 获取建模参数履历弹框 参数比较结果表格的数据
        /// </summary>
        /// <param name="timeKey"></param>
        /// <param name="pager"></param>
        /// <returns></returns>
        public DataTable GetParaCheckHist(string timeKey, [FromServices] Pager pager)
        {
            return _dataCenter.QueryDataTable("GetRecipeParaCheckHistList", "V200_0002",
                ("TIME_KEY", timeKey),
                ("CURR_PAGE", pager.Page),
                ("PAGE_SIZE", pager.Size));
        }

        /// <summary>
        /// 建模参数比对履历弹框获取“WB焊线图”的数据
        /// </summary>
        /// <param name="eqpId"></param>
        /// <param name="timeKey"></param>
        /// <param name="recipeId"></param>
        /// <param name="recipeVer"></param>
        /// <returns></returns>
        public Dictionary<string, object> GetRecipeWireCompareData(string eqpId, string timeKey, string recipeId, string recipeVer)
        {
            RecipeData Golden_ds = new RecipeData();
            RecipeData Current_ds = new RecipeData();
            DataSet ds = new DataSet();
            try
            {
                List<RecipeCoordinateCheck> wireColList = _dataCenter.QueryDataTable("GetRecipeCoordinateCheckList", "V200_0002",
                                            ("TIME_KEY", timeKey), ("EQP_ID", eqpId), ("RECIPE_ID", recipeId))?.ToList<RecipeCoordinateCheck>();

                DataTable rpcDt = _dataCenter.QueryDataTable("GetRecipeAlignPointCheckList", "V200_0002", ("TIME_KEY", timeKey));
                List<RecipePlateAlignPointCheck> rectColList = rpcDt?.ToList<RecipePlateAlignPointCheck>();

                DataTable rhDt = _dataCenter.QueryDataTable("GetRecipeHistList", "V200_0003", ("TIME_KEY", timeKey));

                ds = new DataSet();
                ds.Tables.Add(rpcDt);
                ds.Tables.Add(rhDt);

                //装载数据
                LoadWireAndRectData(Golden_ds, Current_ds, wireColList, rectColList);
                //重新计算点坐标及绘制点坐标颜色
                SetPointData(Golden_ds, Current_ds);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                throw;
            }

            return new Dictionary<string, object>
            {
                { "ds",ds},
                { "Golden_ds", Golden_ds},
                { "Current_ds", Current_ds }
            };
        }

        /// <summary>
        /// 处理EAP返回的“WB焊线图”的数据和“参数比较结果”表格数据 
        /// PPC手动校验
        /// </summary>
        /// <param name="wireColList"></param>
        /// <param name="rectColList"></param>
        /// <returns></returns>
        public Dictionary<string, object> DoRecipeManualCompareData(List<RecipeCoordinateCheck> wireColList, List<RecipePlateAlignPointCheck> rectColList)
        {
            RecipeData Golden_ds = new RecipeData();
            RecipeData Current_ds = new RecipeData();
            try
            {
                //装载数据
                LoadWireAndRectData(Golden_ds, Current_ds, wireColList, rectColList);
                //重新计算点坐标及绘制点坐标颜色
                SetPointData(Golden_ds, Current_ds);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                throw;
            }

            return new Dictionary<string, object>
            {
                { "Golden_ds", Golden_ds},
                { "Current_ds", Current_ds }
            };
        }

        /// <summary>
        /// 建模参数比对履历弹框获取“WB焊线图”的数据
        /// 装载数据
        /// </summary>
        /// <param name="Golden_ds"></param>
        /// <param name="Current_ds"></param>
        /// <param name="wireList"></param>
        /// <param name="rectList"></param>
        private static void LoadWireAndRectData(RecipeData Golden_ds, RecipeData Current_ds, List<RecipeCoordinateCheck> wireList, List<RecipePlateAlignPointCheck> rectList)
        {
            foreach (RecipePlateAlignPointCheck Plate in rectList)
            {
                DataRow rowPlate = Golden_ds.Tables["PLATE_ALIGN_POINT"].NewRow();
                rowPlate[1] = Plate.PLATE_ID;// 1  PLATE_ID
                rowPlate[3] = Plate.ATTRIBUTE;// 3  ATTRIBUTE
                rowPlate[5] = Plate.GOLDEN_ALIGN_X1;// 5  ALIGN_X1
                rowPlate[6] = Plate.GOLDEN_ALIGN_Y1;// 6  ALIGN_Y1
                rowPlate[7] = Plate.GOLDEN_ALIGN_X2;// 7  ALIGN_X2
                rowPlate[8] = Plate.GOLDEN_ALIGN_Y2;// 8  ALIGN_Y2
                rowPlate[13] = Plate.GOLDEN_ACCUMULATE_INSTANCE_X;// 13  ACCUMULATE_INSTANCE_X
                rowPlate[14] = Plate.GOLDEN_ACCUMULATE_INSTANCE_Y;// 14  ACCUMULATE_INSTANCE_Y
                Golden_ds.Tables["PLATE_ALIGN_POINT"].Rows.Add(rowPlate);

                DataRow rowPlate_Current = Current_ds.Tables["PLATE_ALIGN_POINT"].NewRow();
                rowPlate_Current[1] = Plate.PLATE_ID;//  PLATE_ID
                rowPlate_Current[3] = Plate.ATTRIBUTE;//  ATTRIBUTE
                rowPlate_Current[5] = Plate.CURRENT_ALIGN_X1; //Plate.CURRENT_ALIGN_X1; //  ALIGN_X1
                rowPlate_Current[6] = Plate.CURRENT_ALIGN_Y1; //Plate.CURRENT_ALIGN_Y1; //  ALIGN_Y1
                rowPlate_Current[7] = Plate.CURRENT_ALIGN_X2; //Plate.CURRENT_ALIGN_X2; //  ALIGN_X2
                rowPlate_Current[8] = Plate.CURRENT_ALIGN_Y2; //Plate.CURRENT_ALIGN_Y2; //  ALIGN_Y2
                rowPlate_Current[13] = Plate.CURRENT_ACCUMULATE_INSTANCE_X; //  ACCUMULATE_INSTANCE_X
                rowPlate_Current[14] = Plate.CURRENT_ACCUMULATE_INSTANCE_Y; //  ACCUMULATE_INSTANCE_Y
                Current_ds.Tables["PLATE_ALIGN_POINT"].Rows.Add(rowPlate_Current);
            }

            foreach (RecipeCoordinateCheck recipe in wireList)
            {
                DataRow rowWire = Golden_ds.Tables["WIRE"].NewRow();
                rowWire[0] = recipe.WIRE_ID;//0  WIRE_ID
                rowWire[2] = recipe.START_POINT_ATTRIBUTE;//2  START_ATTRIBUTE
                rowWire[7] = recipe.END_POINT_ATTRIBUTE;//7  END_ATTRIBUTE
                rowWire[4] = recipe.GOLDEN_START_POINT_X;//4  START_X
                rowWire[5] = recipe.GOLDEN_START_POINT_Y;//5  START_Y
                rowWire[9] = recipe.GOLDEN_END_POINT_X;//9  END_X
                rowWire[10] = recipe.GOLDEN_END_POINT_Y;//10  END_Y
                Golden_ds.Tables["WIRE"].Rows.Add(rowWire);

                DataRow rowWire_Current = Current_ds.Tables["WIRE"].NewRow();
                rowWire_Current[0] = recipe.WIRE_ID;
                rowWire_Current[2] = recipe.START_POINT_ATTRIBUTE;
                rowWire_Current[7] = recipe.END_POINT_ATTRIBUTE;
                rowWire_Current[4] = recipe.CURRENT_START_POINT_X;
                rowWire_Current[5] = recipe.CURRENT_START_POINT_Y;
                rowWire_Current[9] = recipe.CURRENT_END_POINT_X;
                rowWire_Current[10] = recipe.CURRENT_END_POINT_Y;
                if (recipe.IS_PASS != "PASS")
                {
                    rowWire_Current["COMPARE_COUNT"] = 0;
                }
                Current_ds.Tables["WIRE"].Rows.Add(rowWire_Current);
            }
        }

        /// <summary>
        /// 建模参数比对履历弹框获取“WB焊线图”的数据
        /// 重新计算点坐标及绘制点坐标颜色
        /// </summary>
        /// <param name="dsBase"></param>
        /// <param name="dsTarget"></param>
        private void SetPointData(DataSet dsBase, DataSet dsTarget)
        {
            bool isGolden = false;
            if (dsBase != null && dsTarget != null)
            {
                isGolden = true;
            }
            if (dsBase != null)
            {
                if (dsBase.Tables["WIRE"].Rows.Count > 0)
                {
                    SetWireData(dsBase, true);
                }
                if (dsBase.Tables["PLATE_ALIGN_POINT"].Rows.Count > 0)
                {
                    SetAlignPointData(dsBase);
                }
            }
            if (dsTarget != null)
            {
                if (dsTarget.Tables["WIRE"].Rows.Count > 0)
                {
                    SetWireData(dsTarget, false);
                }
                if (dsTarget.Tables["PLATE_ALIGN_POINT"].Rows.Count > 0)
                {
                    SetAlignPointData(dsTarget);
                }
            }
            //绘制点坐标颜色
            SetColor(dsBase, dsTarget, isGolden, false);
        }

        #region - SetWireData(DataSet ds, bool isBase) : Wire 数据根据画面大小变更
        private void SetWireData(DataSet ds, bool isBase)
        {
            foreach (DataRow row in ds.Tables["WIRE"].Rows)
            {
                row["START_X"] = FormatUtil.ConvertToDouble(row["START_X"].ToString());
                row["START_Y"] = FormatUtil.ConvertToDouble(row["START_Y"].ToString());

                row["END_X"] = FormatUtil.ConvertToDouble(row["END_X"].ToString());
                row["END_Y"] = FormatUtil.ConvertToDouble(row["END_Y"].ToString());
            }

            DataRow[] drsX = ds.Tables["WIRE"].Select("", "END_X ASC");
            double minX = FormatUtil.ConvertToDouble(drsX[0]["END_X"].ToString());
            double maxX = FormatUtil.ConvertToDouble(drsX[drsX.Length - 1]["END_X"].ToString());

            drsX = ds.Tables["WIRE"].Select("", "END_Y ASC");
            double minY = FormatUtil.ConvertToDouble(drsX[0]["END_Y"].ToString());
            double maxY = FormatUtil.ConvertToDouble(drsX[drsX.Length - 1]["END_Y"].ToString());

            if (isBase)
            {
                if ((maxX - minX) >= (maxY - minY))
                {
                    magScreen = 350 / (maxX - minX);
                }
                else
                {
                    magScreen = 300 / (maxY - minY);
                }
            }


            foreach (DataRow row in ds.Tables["WIRE"].Rows)
            {
                PointF p1 = new PointF();
                p1.X = (float)(FormatUtil.ConvertToDouble(row["START_X"].ToString()));
                p1.Y = (float)(FormatUtil.ConvertToDouble(row["START_Y"].ToString()));

                PointF p2 = new PointF();
                p2.X = (float)(FormatUtil.ConvertToDouble(row["END_X"].ToString()));
                p2.Y = (float)(FormatUtil.ConvertToDouble(row["END_Y"].ToString()));


                if (p1.X == 0 && p1.Y == 0 && p2.X == 0 && p2.Y == 0)
                    continue;
                else if (p1.X == 0 && p1.Y == 0)
                {
                    p1.X = p2.X;
                    p1.Y = p2.Y;
                }
                else if (p2.X == 0 && p2.Y == 0)
                {
                    p2.X = p1.X;
                    p2.Y = p1.Y;
                }


                row["START_X"] = p1.X * magScreen;
                row["START_Y"] = p1.Y * magScreen;
                row["END_X"] = p2.X * magScreen;
                row["END_Y"] = p2.Y * magScreen;
            }

            drsX = ds.Tables["WIRE"].Select("", "END_X ASC");
            minX = FormatUtil.ConvertToDouble(drsX[0]["END_X"].ToString());
            //maxX = FormatUtil.ConvertToDouble(drsX[drsX.Length - 1]["END_X"].ToString()) //代码审查需要去掉该语句

            drsX = ds.Tables["WIRE"].Select("", "END_Y ASC");
            minY = FormatUtil.ConvertToDouble(drsX[0]["END_Y"].ToString());
            //maxY = FormatUtil.ConvertToDouble(drsX[drsX.Length - 1]["END_Y"].ToString()) //代码审查需要去掉该语句

            // Wire 좌표 데이터 시작 위치의 x,y값 보정
            //校正坐标数据起始位置的x、y值
            if (isBase)
            {
                moveX = -minX + 100;
                moveY = -minY + 90;
            }

            foreach (DataRow row in ds.Tables["WIRE"].Rows)
            {
                PointF p1 = new PointF();
                p1.X = (float)(FormatUtil.ConvertToDouble(row["START_X"].ToString()));
                p1.Y = (float)(FormatUtil.ConvertToDouble(row["START_Y"].ToString()));

                PointF p2 = new PointF();
                p2.X = (float)(FormatUtil.ConvertToDouble(row["END_X"].ToString()));
                p2.Y = (float)(FormatUtil.ConvertToDouble(row["END_Y"].ToString()));


                if (p1.X == 0 && p1.Y == 0 && p2.X == 0 && p2.Y == 0)
                    continue;
                else if (p1.X == 0 && p1.Y == 0)
                {
                    p1.X = p2.X;
                    p1.Y = p2.Y;
                }
                else if (p2.X == 0 && p2.Y == 0)
                {
                    p2.X = p1.X;
                    p2.Y = p1.Y;
                }

                row["START_X"] = p1.X + moveX;
                row["START_Y"] = p1.Y + moveY;
                row["END_X"] = p2.X + moveX;
                row["END_Y"] = p2.Y + moveY;
            }
        }

        #endregion

        #region - SetAlignPointData(DataSet ds) : Align Point 数据根据画面大小变更
        private void SetAlignPointData(DataSet ds)
        {
            foreach (DataRow row in ds.Tables["PLATE_ALIGN_POINT"].Rows)
            {
                PointF p1 = new PointF();
                p1.X = (float)(FormatUtil.ConvertToDouble(row["ALIGN_X1"].ToString())) + (float)(FormatUtil.ConvertToDouble(row["ACCUMULATE_INSTANCE_X"].ToString()));
                p1.Y = (float)(FormatUtil.ConvertToDouble(row["ALIGN_Y1"].ToString())) + (float)(FormatUtil.ConvertToDouble(row["ACCUMULATE_INSTANCE_Y"].ToString()));

                p1.X = (float)(p1.X * magScreen);
                p1.Y = (float)(p1.Y * magScreen);

                row["ALIGN_X1"] = p1.X + moveX;
                row["ALIGN_Y1"] = p1.Y + moveY;

                PointF p2 = new PointF();
                p2.X = (float)(FormatUtil.ConvertToDouble(row["ALIGN_X2"].ToString())) + (float)(FormatUtil.ConvertToDouble(row["ACCUMULATE_INSTANCE_X"].ToString()));
                p2.Y = (float)(FormatUtil.ConvertToDouble(row["ALIGN_Y2"].ToString())) + (float)(FormatUtil.ConvertToDouble(row["ACCUMULATE_INSTANCE_Y"].ToString()));

                p2.X = (float)(p2.X * magScreen);
                p2.Y = (float)(p2.Y * magScreen);

                row["ALIGN_X2"] = p2.X + moveX;
                row["ALIGN_Y2"] = p2.Y + moveY;
            }
        }
        #endregion

        #region - SetColor(PaintEventArgs e) : override 函数. 画坐标
        private void SetColor(DataSet dsBase, DataSet dsTarget, bool isGolden, bool m_ForPad)
        {
            string baseColor;
            string TargetColor;

            if (isGolden)
            {
                baseColor = "yellow";//Color.Gold 因gold颜色在前端显示问题，由gold变为yellow
            }
            else
            {
                baseColor = "white";//Color.White
            }

            TargetColor = "white";//Color.White
            if (!m_ForPad)
            {
                PaintWire(dsBase, baseColor);
                PaintWire(dsTarget, TargetColor);

                PaintAligePoint(dsBase, "lightblue");//Color.LightBlue
            }
            else
            {
                PaintWireForPad(dsBase, "white");//Color.White
            }
        }
        #endregion

        #region - PaintAligePoint(PaintEventArgs e, DataSet ds, Color color) : 画Align Point
        private void PaintAligePoint(DataSet ds, string color)
        {
            if (ds != null)
            {
                foreach (DataRow row in ds.Tables["PLATE_ALIGN_POINT"].Rows)
                {
                    if (row["ATTRIBUTE"].ToString() == "DIE" || row["ATTRIBUTE"].ToString() == "PAD")
                    {
                        row["COLOR"] = "yellowgreen";//Color.YellowGreen
                        row["COLOR_POINT"] = "deeppink";//Color.DeepPink                    

                        PointF p1 = new PointF();
                        p1.X = (float)(FormatUtil.ConvertToDouble(row["ALIGN_X1"].ToString()));
                        p1.Y = (float)(FormatUtil.ConvertToDouble(row["ALIGN_Y1"].ToString()));
                        p1.X = (float)(p1.X * magnificationZoom);
                        p1.Y = (float)(p1.Y * magnificationZoom);
                        row["ALIGN_X1"] = p1.X;
                        row["ALIGN_Y1"] = p1.Y;

                        PointF p2 = new PointF();
                        p2.X = (float)(FormatUtil.ConvertToDouble(row["ALIGN_X2"].ToString()));
                        p2.Y = (float)(FormatUtil.ConvertToDouble(row["ALIGN_Y2"].ToString()));
                        p2.X = (float)(p2.X * magnificationZoom);
                        p2.Y = (float)(p2.Y * magnificationZoom);
                        row["ALIGN_X2"] = p2.X;
                        row["ALIGN_Y2"] = p2.Y;
                    }
                    else
                    {
                        row["COLOR"] = "deepskyblue";//Color.DeepSkyBlue
                        row["COLOR_POINT"] = color;

                        PointF p1 = new PointF();
                        p1.X = (float)(FormatUtil.ConvertToDouble(row["ALIGN_X1"].ToString()));
                        p1.Y = (float)(FormatUtil.ConvertToDouble(row["ALIGN_Y1"].ToString()));
                        p1.X = (float)(p1.X * magnificationZoom);
                        p1.Y = (float)(p1.Y * magnificationZoom);
                        row["ALIGN_X1"] = p1.X;
                        row["ALIGN_Y1"] = p1.Y;

                        PointF p2 = new PointF();
                        p2.X = (float)(FormatUtil.ConvertToDouble(row["ALIGN_X2"].ToString()));
                        p2.Y = (float)(FormatUtil.ConvertToDouble(row["ALIGN_Y2"].ToString()));
                        p2.X = (float)(p2.X * magnificationZoom);
                        p2.Y = (float)(p2.Y * magnificationZoom);
                        row["ALIGN_X2"] = p2.X;
                        row["ALIGN_Y2"] = p2.Y;
                    }
                }
            }
        }
        #endregion

        #region - PaintWire(DataSet ds, PaintEventArgs e) : 画Wire
        private void PaintWire(DataSet ds, string color)
        {
            if (ds != null)
            {
                foreach (DataRow row in ds.Tables["WIRE"].Rows)
                {
                    if (FormatUtil.ConvertToInt(row["COMPARE_COUNT"]) == 0)
                    {
                        row["Color"] = "red";//Color.Red
                    }
                    else
                    {
                        row["Color"] = color;
                    }

                    PointF p1 = new PointF();
                    p1.X = (float)(FormatUtil.ConvertToDouble(row["START_X"].ToString()));
                    p1.Y = (float)(FormatUtil.ConvertToDouble(row["START_Y"].ToString()));
                    PointF p2 = new PointF();
                    p2.X = (float)(FormatUtil.ConvertToDouble(row["END_X"].ToString()));
                    p2.Y = (float)(FormatUtil.ConvertToDouble(row["END_Y"].ToString()));
                    if (p1.X == 0 && p1.Y == 0 && p2.X == 0 && p2.Y == 0)
                    {
                        continue;
                    }
                    else if (p1.X == 0 && p1.Y == 0)
                    {
                        p1.X = p2.X;
                        p1.Y = p2.Y;
                    }
                    else if (p2.X == 0 && p2.Y == 0)
                    {
                        p2.X = p1.X;
                        p2.Y = p1.Y;
                    }

                    p1.X = (float)(p1.X * magnificationZoom);
                    p1.Y = (float)(p1.Y * magnificationZoom);
                    p2.X = (float)(p2.X * magnificationZoom);
                    p2.Y = (float)(p2.Y * magnificationZoom);

                    row["START_X"] = p1.X;
                    row["START_Y"] = p1.Y;
                    row["END_X"] = p2.X;
                    row["END_Y"] = p2.Y;
                }
            }
        }

        private void PaintWireForPad(DataSet ds, string color)
        {
            if (ds != null)
            {
                PointF[] pfs = new PointF[ds.Tables["WIRE"].Rows.Count];
                int i = 0;

                foreach (DataRow row in ds.Tables["WIRE"].Rows)
                {
                    row["COLOR"] = color;

                    PointF p1 = new PointF();
                    p1.X = (float)(FormatUtil.ConvertToDouble(row["START_X"].ToString()));
                    p1.Y = (float)(FormatUtil.ConvertToDouble(row["START_Y"].ToString()));
                    p1.X = (float)(p1.X * magnificationZoom);
                    p1.Y = (float)(p1.Y * magnificationZoom);
                    row["START_X"] = p1.X;
                    row["START_Y"] = p1.Y;
                    pfs.SetValue(p1, i);
                }
                //用所有点绘制多边形，待实现
                Console.WriteLine($"用所有点绘制{pfs.Length}方形::::::::（{Color.Pink}多边形，待实现）");
            }
        }
        #endregion
    }
}
