using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.JsonPatch.Internal;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Nancy.Session;
using Nebula.EAP.Core.Common.Utilities;
using Nebula.EAP.EC3I.WebApi.Authorization;
using Nebula.EAP.EC3I.WebApi.Models;
using Nebula.EAP.EC3I.WebApi.Models._ViewEntities;
using Nebula.EAP.EC3I.WebApi.Models._ViewPPCEntities;
using Nebula.EAP.EC3I.WebApi.Utilities;
using Nebula.Next.Common.Model;
using Nebula.Next.Common.RedisCommon;
using Nebula.Next.Common.Utilities;
using Nebula.Next.Utilities.PPCHelper;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using TNT.Engine;
using TNT.Engine.Entity;
using TNT.Engine.Utilities;
using TNT.Engine.WebQuery;
using WebApiExtends.Logging;
using static Nebula.EAP.EC3I.WebApi.Models.CommonConst;

namespace Nebula.EAP.EC3I.WebApi.Services
{
    /// <summary>
    /// Parameter Process Control服务类
    /// </summary>
    public class PpcSrv
    {
        private readonly RecipeSrv _recipeSrv;
        private readonly AppSettings _settings;
        private readonly WebQueryCenter _dataCenter;
        private readonly Msg _msg;

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="settings"></param>
        /// <param name="dataCenter"></param>
        /// <param name="recipeSrv"></param>
        /// <param name="msg"></param>
        public PpcSrv(IOptions<AppSettings> settings, [FromServices] WebQueryCenter dataCenter, RecipeSrv recipeSrv, Msg msg)
        {
            _settings = settings.Value; 
            _dataCenter = dataCenter;
            _recipeSrv = recipeSrv;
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
        /// 获取PPC配置信息列表
        /// </summary>
        /// <param name="eqpType"></param>
        /// <param name="modelId"></param>
        /// <param name="facId"></param>
        /// <param name="execTime"></param>
        /// <param name="eqpId"></param>
        /// <param name="pager"></param>
        /// <returns></returns>
        public JsonMessage GetPPCConfigList(string eqpType, string modelId, string facId, string execTime, string eqpId, [FromQuery] Pager pager = default)
        {
            List<PpcSwith> list;
            if (string.IsNullOrEmpty(eqpId))
            {
                list = GetWEBQueryData("GetPPCSwitch", "V200_0003",
                                        ("EQP_TYPE", eqpType),
                                        ("MODEL_ID", modelId),
                                        ("FAC_ID", facId),
                                        ("EXEC_TIME", execTime)).ToList<PpcSwith>();
            }
            else
            {
                list = GetWEBQueryData("GetPPCSwitch", "V200_0002",
                                        ("EQP_ID", eqpId)).ToList<PpcSwith>();
            }
            int total = list.Count;
            list = list.OrderByDescending(x => x.EXEC_TIME).Skip((pager.Page - 1) * pager.Size).Take(pager.Size).ToList();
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
        /// 建模PPC配置 更新操作
        /// </summary>
        /// <param name="ppcSwitch"></param>
        /// <returns></returns>
        public string UpdatePPCConfig(PpcSwith ppcSwitch)
        {
            PpcSwith ppcConfig = tnt.Select<PpcSwith>(("EQP_ID", ppcSwitch.EQP_ID))?.FirstOrDefault();
            string msg;
            bool result;
            if (null != ppcConfig)
            {
                //MODEL_TYPE 、MODEL_TYPE 不更新
                ppcSwitch.UPDATE_TIME = DateTime.Now;
                result = tnt.Update<PpcSwith>(ppcSwitch);
                msg = result ? "Update sucess" : "Update fail";
            }
            else
            {
                msg = "Update fail,建模PPC配置中没有此配置的基础数据";
            }
            return msg;
        }

        /// <summary>
        /// 建模PPC配置 批量更新操作
        /// </summary>
        /// <param name="data"></param>
        /// <param name="msg"></param>
        /// <returns></returns>
        public bool BatchUpdatePPCConfig(JObject data, ref string msg)
        {

            List<PpcSwith> ppcSwitchList = data["ppcSwitchList"].ToObject<List<PpcSwith>>();

            if (ppcSwitchList.Count <= 0)
            {
                msg = "未获取到新增配置信息!";
                return false;
            }

            TransactionHelper transHelper = new TransactionHelper();
            ppcSwitchList.ForEach(item =>
            {
                //删除原有配置信息
                List<(string, object)> delWhere = new List<(string, object)>();
                delWhere.Add(("EQP_ID", item.EQP_ID));
                var delSql = tnt.GetBean(_settings.ConnStr.DataBase.Key).GetSpliceDeleteSql("PPC_SWITCH", TntUtility.getEqualPar(delWhere.ToArray()));
                transHelper.AddSqlTrans(_settings.ConnStr.DataBase.Key, delSql, delWhere.ToArray());

                //新增配置信息
                List<(string, object)> addParam = new List<(string, object)>();
                addParam.Add(("EQP_ID", item.EQP_ID));
                addParam.Add(("MODEL_ID", item.MODEL_ID));
                addParam.Add(("FAC_ID", item.FAC_ID));
                addParam.Add(("EQP_TYPE", item.EQP_TYPE));
                addParam.Add(("EXEC_TIME", item.EXEC_TIME));
                addParam.Add(("EXEC_SWITCH", item.EXEC_SWITCH));
                addParam.Add(("DIE_COUNT", item.DIE_COUNT));
                addParam.Add(("SUSPEND", item.SUSPEND));
                addParam.Add(("UPDATE_TIME", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff")));
                var addSql1 = tnt.GetBean(_settings.ConnStr.DataBase.Key).GetSpliceInsertSql("PPC_SWITCH", addParam.ToArray());
                transHelper.AddSqlTrans(_settings.ConnStr.DataBase.Key, addSql1, addParam.ToArray());
            });
            return transHelper.RunTransaction() > 0;
        }

        /// <summary>
        /// 建模PPC配置 调用EAP接口执行校验（已废弃）
        /// </summary>
        /// <param name="ppcSwitchList"></param>
        /// <returns></returns>
        public Dictionary<string, object> ExecPPCCheck(List<PpcSwith> ppcSwitchList)
        {
            Dictionary<string, object> dic = new Dictionary<string, object>
            {
                { CommonConst.ResultKey.IsOk, false},
                { CommonConst.ResultKey.Msg, "批量命令执行，EAP直接返回，不会等待完整回复。" }
            };

            //PPCValid 批量命令执行，EAP直接返回，不会等待完整回复。
            ppcSwitchList.ForEach(ppcSwitch =>
            {
                string result = string.Empty;
                DataTable resultDetail = new DataTable();
                _recipeSrv.SendNormalMessage(ppcSwitch.EQP_ID, "PPC_REQUEST", "", ppcSwitch, ref result, ref resultDetail);
            });
            return dic;
        }

        /// <summary>
        /// 获取程序信息
        /// </summary>
        /// <param name="draft"></param>
        /// <returns></returns>
        public Dictionary<string, object> GetWbRecipeData(WbRecipeUploadV draft)
        {
            Dictionary<string, object> dic = _recipeSrv.InitDic();
            dic.Add(CommonConst.ResultKey.Dict, null); 

            string result = string.Empty;
            string resultDetail = string.Empty;
            DataSet resultCheckDt = new();

            _recipeSrv.SendPPCMessage(draft.EQP_ID, CommonConst.NormalMessageName.PPCBodyParameterRequest, "", _settings.ExternalSrvInfo.ppc.ServerName, draft, ref result, ref resultDetail, ref resultCheckDt);
            dic[CommonConst.ResultKey.IsOk] = CommonConst.ReplyMSG.Result_Y.Equals(result);
            dic[CommonConst.ResultKey.Msg] = result == null ? "TimeOut, No Data!" : resultDetail;

            if (CommonConst.ReplyMSG.Result_Y.Equals(result))
            {  
                dic[CommonConst.ResultKey.Dict] = resultCheckDt;
                dic[CommonConst.ResultKey.IsOk] = true;
                dic[CommonConst.ResultKey.Msg] = "查询成功";
            }
            else if (CommonConst.ReplyMSG.Result_N.Equals(result))
            {
                dic[CommonConst.ResultKey.IsOk] = false;
                dic[CommonConst.ResultKey.Msg] = string.IsNullOrEmpty(resultDetail) ? "查询失败" : resultDetail;
            }
            else if (CommonConst.ReplyMSG.Result_C.Equals(result))
            {
                dic[CommonConst.ResultKey.IsOk] = false;
                dic[CommonConst.ResultKey.Msg] = string.IsNullOrEmpty(resultDetail) ? "通讯中断": resultDetail;
            } 
            return dic;
        }


        /// <summary>
        /// 上传功能
        /// </summary>
        /// <param name="draft"></param>
        /// <returns></returns>
        public Dictionary<string, object> WbUpload(RecipeParamV draft)
        {
            Dictionary<string, object> dic = _recipeSrv.InitDic();
            string result = string.Empty;
            string resultDetail = string.Empty;
            DataTable resultCheckDt = new();

            _recipeSrv.SendNormalMessage(draft.EQP_ID, CommonConst.NormalMessageName.RecipeUpload, "", draft, ref result, ref resultCheckDt);

            dic[CommonConst.ResultKey.IsOk] = CommonConst.ReplyMSG.Result_Y.Equals(result);
            dic[CommonConst.ResultKey.Msg] = result == null ? "TimeOut, No Data!" : resultDetail;

            return dic;
        }

        /// <summary>
        /// 锁参数范围
        /// </summary>
        /// <param name="draft"></param>
        /// <param name="recipeParamList"></param>
        /// <returns></returns>
        public Dictionary<string, object> LockWbParam(RecipeParamV draft, List<RecipePara> recipeParamList)
        {
            Dictionary<string, object> dic = _recipeSrv.InitDic();
            TransactionHelper trans = new TransactionHelper();
            try
            {
                foreach (RecipePara x in recipeParamList)
                {
                    RecipeParaSpec recipeSpec = new RecipeParaSpec
                    {
                        RECIPE_ID = draft.RECIPE_ID,
                        MODEL_ID = draft.MODEL_ID,
                        EQP_ID = draft.EQP_ID,
                        PROD_TYPE = draft.PROD_TYPE,
                        PARA_GROUP = x.PARA_GROUP,
                        PARA_TYPE = x.PARA_TYPE,
                        PARA_NAME = x.PARA_NAME,
                        PARA_ID = x.PARA_ID,
                        PARA_ATTR = x.PARA_ATTR,
                        PARA_MODE = x.PARA_MODE,
                        PARA_UNITS = x.PARA_UNITS,
                        TARGET = x.TARGET,
                        LOWER_LIMIT = x.LOWER_LIMIT,
                        UPPER_LIMIT = x.UPPER_LIMIT,
                        RECIPE_VER = draft.RECIPE_VER,
                        UPDATE_USER = draft.UPDATE_USER,
                        UPDATE_TIME = DateTime.Now,
                        PROD_ID = "ALL",
                        PROC_PKG_ID = "ALL",
                        CUST_ID = "ALL"
                    };
                    RecipeParaSpec entity = tnt.Select<RecipeParaSpec>(("RECIPE_ID", recipeSpec.RECIPE_ID),
                                                                    ("MODEL_ID", recipeSpec.MODEL_ID),
                                                                    ("EQP_ID", recipeSpec.EQP_ID),
                                                                    ("PARA_ID", recipeSpec.PARA_ID),
                                                                    ("PROD_TYPE", recipeSpec.PROD_TYPE))?.FirstOrDefault();
                    if (null == entity)
                    {
                        trans.AddInsertTrans<RecipeParaSpec>(recipeSpec);
                    }
                    else
                    {
                        trans.AddUpdateTrans<RecipeParaSpec>(recipeSpec);
                    }

                    //生成历史记录
                    RecipeParaSpecHist recipeSpecHist = new RecipeParaSpecHist
                    {
                        TIME_KEY = TimeUtil.GetNowDateTime_20(),
                        RECIPE_ID = recipeSpec.RECIPE_ID,
                        MODEL_ID = recipeSpec.MODEL_ID,
                        EQP_ID = recipeSpec.EQP_ID,
                        PROD_TYPE = recipeSpec.PROD_TYPE,
                        PARA_GROUP = recipeSpec.PARA_GROUP,
                        PARA_TYPE = recipeSpec.PARA_TYPE,
                        PARA_NAME = recipeSpec.PARA_NAME,
                        PARA_ID = recipeSpec.PARA_ID,
                        PARA_ATTR = recipeSpec.PARA_ATTR,
                        PARA_MODE = recipeSpec.PARA_MODE,
                        PARA_UNITS = recipeSpec.PARA_UNITS,
                        TARGET = recipeSpec.TARGET,
                        LOWER_LIMIT = recipeSpec.LOWER_LIMIT,
                        UPPER_LIMIT = recipeSpec.UPPER_LIMIT,
                        RECIPE_VER = recipeSpec.RECIPE_VER,
                        UPDATE_USER = recipeSpec.UPDATE_USER,
                        UPDATE_TIME = DateTime.Now,
                        PROD_ID = recipeSpec.PROD_ID ?? "ALL",
                        PROC_PKG_ID = recipeSpec.PROC_PKG_ID ?? "ALL",
                        CUST_ID = recipeSpec.CUST_ID ?? "ALL"
                    };
                    trans.AddInsertTrans<RecipeParaSpecHist>(recipeSpecHist);
                }
                //执行事务
                if (trans.RunTransaction() > 0)
                {
                    dic[CommonConst.ResultKey.IsOk] = true;
                    dic[CommonConst.ResultKey.Msg] = "执行成功";
                }
                else
                {
                    dic[CommonConst.ResultKey.IsOk] = false;
                    dic[CommonConst.ResultKey.Msg] = "执行失败";
                }
            }
            catch (Exception ex)
            {
                dic[CommonConst.ResultKey.IsOk] = false;
                dic[CommonConst.ResultKey.Msg] = ex.Message;
            }
            return dic;
        }

        /// <summary>
        /// 校验已获取的程序信息
        /// </summary>
        /// <param name="modelId"></param>
        /// <returns></returns>
        public Dictionary<string, object> GetRecipeParamList(string modelId)
        {
            List<RecipePara> list = GetWEBQueryData("GetRecipeParamList", _dataCenter.GetDefaultVer(), ("MODEL_ID", modelId)).ToList<RecipePara>();

            int total = list.Count;
            return new Dictionary<string, object>
            {
                { CommonConst.ResultKey.IsOk, true },
                { CommonConst.ResultKey.Msg, "查询成功！" },
                { CommonConst.ResultKey.RecordsTotal, total},
                { CommonConst.ResultKey.List, list },
            };
        }

        /// <summary>
        /// 获取设备型号对应参数模式的枚举数据
        /// </summary>
        /// <param name="enumId"></param>
        /// <param name="modelId"></param>
        /// <returns></returns>
        public DataTable GetRecipeModelEnumList(string enumId, string modelId)
        {
            return GetWEBQueryData("GetRecipeModelEnumList", _dataCenter.GetDefaultVer(), ("ENUM_ID", enumId), ("ENUM_VAL", modelId));
        }

        /// <summary>
        /// 查询WB程序名列表
        /// </summary>
        /// <param name="eqpType"></param>
        /// <param name="modelId"></param>
        /// <param name="eqpId"></param>
        /// <param name="recipeId"></param>
        /// <param name="pager"></param>
        /// <returns></returns>
        public Dictionary<string, object> GetWBRecipeNameList(string eqpType, string modelId, string eqpId, string recipeId, [FromQuery] Pager pager = default)
        {
            var list = GetWEBQueryData("GetWBRecipeNameList", _dataCenter.GetDefaultVer(),
                                        ("EQP_TYPE", eqpType),
                                        ("MODEL_ID", modelId),
                                        ("EQP_ID", eqpId),
                                        ("RECIPE_ID", recipeId),
                                        ("RECIPE_STATE", "Y"),
                                        ("CURR_PAGE", pager.Page),
                                        ("PAGE_SIZE", pager.Size)).ToList();
            int total = (int)(list?.Count > 0 ? list[0].TOTAL : 0);

            return new Dictionary<string, object>
            {
                { CommonConst.ResultKey.IsOk, true },
                { CommonConst.ResultKey.Msg, "查询成功！" },
                { CommonConst.ResultKey.RecordsTotal, total},
                { CommonConst.ResultKey.List, list },
            };
        }

        /// <summary>
        /// 修改WB程序名称
        /// </summary>
        /// <param name="oldData"></param>
        /// <param name="newData"></param>
        /// <param name="msg"></param>
        /// <returns></returns>
        public bool UpdateWbRecipeName(RecipeDraftV oldData, RecipeDraftV newData, ref string msg)
        {
            //TransactionHelper transHelper = new TransactionHelper()

            //修改内容与原内容不能相同
            if (oldData.RECIPE_ID == newData.RECIPE_ID
                && oldData.PROD_TYPE == newData.PROD_TYPE)
            {
                msg = "请确保修改程序信息后再保存!";
                return false;
            }

            //修改内容不能与其他已存在记录相同
            RecipeDraft newDraft = tnt.Select<RecipeDraft>(
                                    ("RECIPE_ID", newData.RECIPE_ID),
                                    ("EQP_ID", newData.EQP_ID),
                                    ("MODEL_ID", newData.MODEL_ID),
                                    ("PROD_TYPE", newData.PROD_TYPE),
                                    ("RECIPE_VER", newData.RECIPE_VER))?.FirstOrDefault();
            if (null != newDraft)
            {
                msg = "请确保修改程序信息与其他已存在记录不相同!";
                return false;
            }

            //未找到原程序信息
            RecipeDraft oldDraft = tnt.Select<RecipeDraft>(
                                    ("RECIPE_ID", oldData.RECIPE_ID),
                                    ("EQP_ID", oldData.EQP_ID),
                                    ("MODEL_ID", oldData.MODEL_ID),
                                    ("PROD_TYPE", oldData.PROD_TYPE),
                                    ("RECIPE_VER", oldData.RECIPE_VER))?.FirstOrDefault();
            if (null == oldDraft)
            {
                msg = "未找到原程序信息!";
                return false;
            }

            //RECIPE_DRAFT更新原有记录
            /*方式一 不可行，updateParamWhere参数重名问题未解决
             * Dictionary<string, object> updateParam = new Dictionary<string, object>()
            updateParam.Add("RECIPE_ID", newData.RECIPE_ID)
            updateParam.Add("PROD_TYPE", newData.PROD_TYPE)
            updateParam.Add("UPDATE_USER", newData.UPDATE_USER)
            updateParam.Add("UPDATE_TIME", DateTime.Now)
            List<(string, object)> updateWhere = new List<(string, object)>()
            updateWhere.Add(("RECIPE_ID", oldData.RECIPE_ID))
            updateWhere.Add(("EQP_ID", oldData.EQP_ID))
            updateWhere.Add(("MODEL_ID", oldData.MODEL_ID))
            updateWhere.Add(("PROD_TYPE", oldData.PROD_TYPE))
            updateWhere.Add(("RECIPE_VER", oldData.RECIPE_VER))
            var updateSql = tnt.GetBean(_settings.ConnStr.DataBase.Key).GetSpliceUpdateSql("RECIPE_DRAFT", updateParam, TntUtility.getEqualPar(updateWhere.ToArray()))

            List<(string, object)> updateParamWhere = new List<(string, object)>()
            updateParamWhere.Add(("RECIPE_ID", newData.RECIPE_ID))
            updateParamWhere.Add(("PROD_TYPE", newData.PROD_TYPE))
            updateParamWhere.Add(("UPDATE_USER", newData.UPDATE_USER))
            updateParamWhere.Add(("UPDATE_TIME", DateTime.Now))
            updateParamWhere.Add(("RECIPE_ID", oldData.RECIPE_ID))
            updateParamWhere.Add(("EQP_ID", oldData.EQP_ID))
            updateParamWhere.Add(("MODEL_ID", oldData.MODEL_ID))
            updateParamWhere.Add(("PROD_TYPE", oldData.PROD_TYPE))
            updateParamWhere.Add(("RECIPE_VER", oldData.RECIPE_VER))
            transHelper.AddSqlTrans(_settings.ConnStr.DataBase.Key, updateSql, updateParamWhere.ToArray())*/

            /*方式二 不可行，根据主键更新信息，主键不更新
             * oldDraft.RECIPE_ID = newData.RECIPE_ID
            oldDraft.PROD_TYPE = newData.PROD_TYPE
            oldDraft.UPDATE_USER = newData.UPDATE_USER
            oldDraft.UPDATE_TIME = DateTime.Now
            transHelper.AddUpdateTrans<RECIPE_DRAFT>(oldDraft)*/

            //方式三 不想用，更新多张表没有事务
            List<(string, object)> updateParamWhere = new List<(string, object)>();
            updateParamWhere.Add(("RECIPE_ID_NEW", newData.RECIPE_ID));
            updateParamWhere.Add(("PROD_TYPE_NEW", newData.PROD_TYPE));
            updateParamWhere.Add(("UPDATE_USER_NEW", newData.UPDATE_USER));
            updateParamWhere.Add(("UPDATE_TIME_NEW", DateTime.Now));
            updateParamWhere.Add(("RECIPE_ID", oldData.RECIPE_ID));
            updateParamWhere.Add(("EQP_ID", oldData.EQP_ID));
            updateParamWhere.Add(("MODEL_ID", oldData.MODEL_ID));
            updateParamWhere.Add(("PROD_TYPE", oldData.PROD_TYPE));
            updateParamWhere.Add(("RECIPE_VER", oldData.RECIPE_VER));
            GetWEBQueryData("UpdateWbRecipeName", _dataCenter.GetDefaultVer(), updateParamWhere.ToArray()).ToList<RecipeDraft>();

            //更新关联表  待实现

            return true;
        }

        /// <summary>
        /// 解析RECIPE_DATA
        /// </summary>
        /// <param name="recipeId"></param>
        /// <param name="eqpId"></param>
        /// <param name="modelId"></param>
        /// <param name="prodType"></param>
        /// <param name="recipeVer"></param>
        /// <returns></returns>
        public Dictionary<string, object> ParseWbRecipeData(string recipeId, string eqpId, string modelId, string prodType, string recipeVer)
        {
            Dictionary<string, object> dic = new Dictionary<string, object>
            {
                { "recordsTotal",0},
                { "recordsFiltered", 0},
                { "list", null },
                { CommonConst.ResultKey.IsOk, false },
                { CommonConst.ResultKey.Msg, "" }
            };
            var list = GetWEBQueryData("GetParsedRecipeBodyData", _dataCenter.GetDefaultVer(),
                                        ("RECIPE_ID", recipeId),
                                        ("EQP_ID", eqpId),
                                        ("MODEL_ID", modelId),
                                        ("PROD_TYPE", prodType),
                                        ("RECIPE_VER", recipeVer)).ToList();
            int total = list?.Count > 0 ? list[0].TOTAL : 0;

            dic[CommonConst.ResultKey.IsOk] = true;
            dic[CommonConst.ResultKey.Msg] = "查询成功！";
            dic[CommonConst.ResultKey.RecordsTotal] = total;
            dic[CommonConst.ResultKey.List] = list;
            return dic;
        } 

        /// <summary>
        /// 生成RECIPE_DATA
        /// </summary>
        /// <param name="recipeParamSpec"></param>
        /// <returns></returns>
        public Dictionary<string, object> ConvertWbRecipeDataToBinary(RecipeParaSpec recipeParamSpec)
        {
            Dictionary<string, object> dic = _recipeSrv.InitDic();
            dic.Add(CommonConst.ResultKey.Dict, null);

            //组装请求数据 
            RecipeConvertV requestParam = new RecipeConvertV()
            {
                RECIPE_ID = recipeParamSpec.RECIPE_ID,
                MODEL_ID = recipeParamSpec.MODEL_ID,
                PROD_TYPE = recipeParamSpec.PROD_TYPE,
                VERSION = recipeParamSpec.RECIPE_VER,
                PARAMS = new List<RecipeConvertItem>() {
                    new RecipeConvertItem(){
                        GROUP_NAME = recipeParamSpec.PARA_GROUP,
                        PARA_NAME = recipeParamSpec.PARA_NAME,
                        VALUE = recipeParamSpec.TARGET
                    }
                }
            };

            //声明返回变量
            string result = string.Empty;
            string resultDetail = string.Empty;
            DataSet resultCheckDt = new();

            //发送请求
            _recipeSrv.SendPPCMessage(recipeParamSpec.EQP_ID, CommonConst.NormalMessageName.PPCParameterModifyRequest, "", _settings.ExternalSrvInfo.ppc.ServerName, requestParam, ref result, ref resultDetail, ref resultCheckDt);

            //处理请求结果
            dic[CommonConst.ResultKey.IsOk] = CommonConst.ReplyMSG.Result_Y.Equals(result);
            dic[CommonConst.ResultKey.Msg] = result == null ? "TimeOut, No Data!" : resultDetail;
            if (CommonConst.ReplyMSG.Result_Y.Equals(result))
            {
                //更新RECIPE_PARA_SPEC表记录
                tnt.Update<RecipeParaSpec>(recipeParamSpec);

                dic[CommonConst.ResultKey.Dict] = resultCheckDt;
                dic[CommonConst.ResultKey.IsOk] = true;
                dic[CommonConst.ResultKey.Msg] = "修改成功";
            }
            else if (CommonConst.ReplyMSG.Result_N.Equals(result))
            {
                dic[CommonConst.ResultKey.IsOk] = false;
                dic[CommonConst.ResultKey.Msg] = string.IsNullOrEmpty(resultDetail)? "修改失败" : resultDetail;
            }
            else if (CommonConst.ReplyMSG.Result_C.Equals(result))
            {
                dic[CommonConst.ResultKey.IsOk] = false;
                dic[CommonConst.ResultKey.Msg] = string.IsNullOrEmpty(resultDetail)? "通讯中断" : resultDetail;
            }
             
            return dic;
        }

        /// <summary>
        /// 导出RECIPE_DATA到文件
        /// </summary>
        /// <param name="recipe"></param>
        /// <returns></returns>
        public Dictionary<string, object> ExportRecipeBodyData(Recipe recipe)
        {
            Dictionary<string, object> dic = _recipeSrv.InitDic();
            dic.Add(CommonConst.ResultKey.Dict, null);

            //组装请求数据 
            RecipeDownloadV requestParam = new RecipeDownloadV { 
                MODEL_ID = recipe.MODEL_ID,
                PROD_TYPE= recipe.PROD_TYPE,
                RECIPE_ID = recipe.RECIPE_ID,
                VERSION = recipe.RECIPE_VER
            }; 

            //声明返回变量
            string result = string.Empty;
            string resultDetail = string.Empty;
            DataSet resultCheckDt = new(); 

            //发送请求
            _recipeSrv.SendPPCMessage("", CommonConst.NormalMessageName.OfflineRecipeDownload, "", _settings.ExternalSrvInfo.ppc.ServerName, requestParam, ref result, ref resultDetail, ref resultCheckDt);

            //处理请求结果 
            dic[CommonConst.ResultKey.IsOk] = CommonConst.ReplyMSG.Result_Y.Equals(result);
            dic[CommonConst.ResultKey.Msg] = result == null ? "TimeOut, No Data!" : resultDetail;
            if (CommonConst.ReplyMSG.Result_Y.Equals(result))
            {
                //PPC接口返回文件流
                DataRow recipeRow = resultCheckDt.Tables["RECIPE"].Select()[0];
                string ppBody = recipeRow["RECIPE_DATA"].ToString(); 

                dic[CommonConst.ResultKey.Dict] = ppBody;
                dic[CommonConst.ResultKey.IsOk] = true;
                dic[CommonConst.ResultKey.Msg] = "下载成功";
            }
            else if (CommonConst.ReplyMSG.Result_N.Equals(result))
            {
                dic[CommonConst.ResultKey.IsOk] = false;
                dic[CommonConst.ResultKey.Msg] = string.IsNullOrEmpty(resultDetail) ? "下载失败" : resultDetail;
            }
            else if (CommonConst.ReplyMSG.Result_C.Equals(result))
            {
                dic[CommonConst.ResultKey.IsOk] = false;
                dic[CommonConst.ResultKey.Msg] =  string.IsNullOrEmpty(resultDetail) ? "通讯中断": resultDetail;
            } 
            return dic;
        }

        /// <summary>
        /// 校验Recipe文件参数是否合法
        /// </summary>
        /// <param name="recipeId"></param>
        /// <param name="modelId"></param>
        /// <param name="eqpId"></param>
        /// <param name="prodType"></param>
        /// <param name="bytes"></param>
        /// <returns></returns>
        public Dictionary<string, object> CheckWbRecipeFileData(string recipeId, string modelId, string eqpId, string prodType, byte[] bytes)
        {
            Dictionary<string, object> dic = _recipeSrv.InitDic();
            dic.Add(CommonConst.ResultKey.Dict, null);

            //组装请求数据
            WbRecipeUploadV requestParam = new WbRecipeUploadV
            {
                RECIPE_ID = recipeId,
                MODEL_ID = modelId,
                PROD_TYPE = prodType,
                PP_BODY = JsonConvert.SerializeObject(bytes)
            };

            //声明返回变量
            string result = string.Empty;
            string resultDetail = string.Empty;
            DataSet resultCheckDt = new();

            //发送请求
            _recipeSrv.SendPPCMessage(eqpId, CommonConst.NormalMessageName.PPCCheckRequest, "", _settings.ConnStr.DataBase.Key, requestParam, ref result, ref resultDetail, ref resultCheckDt);

            //处理请求结果
            dic[CommonConst.ResultKey.IsOk] = CommonConst.ReplyMSG.Result_Y.Equals(result);
            dic[CommonConst.ResultKey.Msg] = result == null ? "TimeOut, No Data!" : resultDetail;
            if (CommonConst.ReplyMSG.Result_Y.Equals(result))
            {
                dic[CommonConst.ResultKey.Dict] = resultCheckDt;
                dic[CommonConst.ResultKey.IsOk] = true;
                dic[CommonConst.ResultKey.Msg] = "上传成功";
            }
            else if (CommonConst.ReplyMSG.Result_N.Equals(result))
            {
                dic[CommonConst.ResultKey.IsOk] = false;
                dic[CommonConst.ResultKey.Msg] = string.IsNullOrEmpty(resultDetail) ? "上传失败" : resultDetail;
            }
            else if (CommonConst.ReplyMSG.Result_C.Equals(result))
            {
                dic[CommonConst.ResultKey.IsOk] = false;
                dic[CommonConst.ResultKey.Msg] =  string.IsNullOrEmpty(resultDetail) ? "通讯中断": resultDetail;
            } 
            return dic;
        }

        /// <summary>
        /// 离线上传
        /// </summary>
        /// <param name="recipeId"></param>
        /// <param name="modelId"></param>
        /// <param name="eqpId"></param>
        /// <param name="prodType"></param>
        /// <param name="bytes"></param>
        /// <returns></returns>
        public Dictionary<string, object> WbOfflineUpload(string recipeId, string modelId, string eqpId, string prodType, byte[] bytes)
        {
            Dictionary<string, object> dic = _recipeSrv.InitDic();
            dic.Add(CommonConst.ResultKey.Dict, null);

            //组装请求数据
            WbRecipeUploadV requestParam = new WbRecipeUploadV
            {
                RECIPE_ID = recipeId,
                MODEL_ID = modelId,
                PROD_TYPE = prodType,
                PP_BODY = JsonConvert.SerializeObject(bytes)
            };

            //声明返回变量
            string result = string.Empty;
            string resultDetail = string.Empty;
            DataSet resultCheckDt = new();

            //发送请求
            _recipeSrv.SendPPCMessage(eqpId, CommonConst.NormalMessageName.OfflineRecipeUpload, "", _settings.ExternalSrvInfo.ppc.ServerName, requestParam, ref result, ref resultDetail, ref resultCheckDt);

            //处理请求结果
            dic[CommonConst.ResultKey.IsOk] = CommonConst.ReplyMSG.Result_Y.Equals(result);
            dic[CommonConst.ResultKey.Msg] = result == null ? "TimeOut, No Data!" : resultDetail;
            if (CommonConst.ReplyMSG.Result_Y.Equals(result))
            {
                dic[CommonConst.ResultKey.Dict] = resultCheckDt;
                dic[CommonConst.ResultKey.IsOk] = true;
                dic[CommonConst.ResultKey.Msg] = "上传成功";
            }
            else if (CommonConst.ReplyMSG.Result_N.Equals(result))
            {
                dic[CommonConst.ResultKey.IsOk] = false;
                dic[CommonConst.ResultKey.Msg] = string.IsNullOrEmpty(resultDetail) ? "上传失败" : resultDetail;
            }
            else if (CommonConst.ReplyMSG.Result_C.Equals(result))
            {
                dic[CommonConst.ResultKey.IsOk] = false;
                dic[CommonConst.ResultKey.Msg] =  string.IsNullOrEmpty(resultDetail) ? "通讯中断": resultDetail;
            }
             
            return dic;
        }

    }
}
