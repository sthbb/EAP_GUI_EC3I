using Microsoft.AspNetCore.Mvc;
using Nebula.EAP.Core.Common.Utilities;
using Nebula.EAP.EC3I.WebApi.Models;
using Nebula.Next.Common.RedisCommon;
using Nebula.Next.Common.Utilities;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using TNT.Engine;
using Nebula.Next.Common.Model;
using WebApiExtends.Logging;
using Nebula.EAP.EC3I.WebApi.Models._ViewEntities;
using Microsoft.Extensions.Options;
using TNT.Engine.Entity;
using TNT.Engine.WebQuery;
using Nebula.EAP.EC3I.WebApi.Utilities;
using Newtonsoft.Json;
using TNT.Engine.Utilities;
using System.Text;
using Nebula.EAP.EC3I.WebApi.Models._ViewPPCEntities;
using FluentFTP;
using System.IO;
using NPOI.SS.Formula.Functions;
using FluentFTP.Helpers;
using System.Collections;

namespace Nebula.EAP.EC3I.WebApi.Services
{
    /// <summary>
    /// 配方 服务类
    /// </summary>
    public class RecipeSrv
    {
        private readonly WebQueryCenter _dataCenter;
        private readonly AppSettings _settings;
        private readonly Msg _msg;

        /// <summary>
        /// InitDic
        /// </summary> 
        /// <param name="dataCenter"></param>
        /// <param name="settings"></param>
        /// <param name="msg"></param>
        /// <returns></returns>
        public RecipeSrv([FromServices] WebQueryCenter dataCenter, IOptions<AppSettings> settings, Msg msg)
        {
            _dataCenter = dataCenter;
            _settings = settings.Value;
            _msg = msg;
        }

        /// <summary>
        /// InitDic
        /// </summary> 
        /// <returns></returns>
        public Dictionary<string, object> InitDic()
        {
            Dictionary<string, object> dic = new()
            {
                { "recordsTotal",0},
                { "recordsFiltered", 0},
                { "list", null },
                { CommonConst.ResultKey.IsOk, false },
                { CommonConst.ResultKey.Msg, "" }
            };
            return dic;
        }

        /// <summary>
        /// DoGetChamberList
        /// </summary>
        /// <param name="cstEqpChQry"></param>
        /// <returns></returns>
        public Dictionary<string, object> DoGetChamberList(EqpChamberQueryDto cstEqpChQry)
        {
            Dictionary<string, object> dic = InitDic();

            List<EqpChamber> col = new();
            try
            {
                col = GetChamberList(cstEqpChQry).ToList<EqpChamber>();

                int start = (cstEqpChQry.CURR_PAGE - 1) * cstEqpChQry.PAGE_SIZE;
                int pageSize = cstEqpChQry.PAGE_SIZE;

                if (col != null && col.Count > 0)
                {
                    // 后台假分页
                    var colConfigPage = col.OrderByDescending(o => o.EQP_ID).Skip(start).Take(pageSize).ToList();
                    dic["recordsTotal"] = col.Count;
                    dic["recordsFiltered"] = colConfigPage.Count;
                    dic["list"] = colConfigPage;
                    dic["IsOk"] = true;
                    dic["Msg"] = "";
                    return dic;
                }
                else
                {
                    dic["IsOk"] = false;
                    dic["Msg"] = "没有数据，尝试更换条件后重新查询！";
                }
            }
            catch (Exception ex)
            {
                dic["IsOk"] = false;
                dic["Msg"] = ex.Message;
            }
            return dic;
        }

        /// <summary>
        /// GetRecipeDraftList
        /// </summary>
        /// <param name="recipeDraft"></param>
        /// <returns></returns>
        public Dictionary<string, object> GetRecipeDraftList(RecipeDraft recipeDraft)
        {
            Dictionary<string, object> dic = InitDic();
            if (recipeDraft == null)
            {
                dic[CommonConst.ResultKey.IsOk] = false;
                dic[CommonConst.ResultKey.Msg] = "请输入配方相关数据";
                return dic;
            }
            try
            {
                List<RecipeDraft> recipeDrafts = GetNewestRecipeDraft(recipeDraft);

                bool isByEqp = CommonConst.ModelList.Contains(recipeDraft.MODEL_ID);
                if (isByEqp)
                {
                    if (recipeDrafts == null || recipeDrafts.Count == 0)
                    {
                        dic[CommonConst.ResultKey.IsOk] = false;
                        dic[CommonConst.ResultKey.Msg] = "未查找到配方相关数据";
                        return dic;
                    }
                    else
                    {
                        //代码审查需要
                    }
                }
                // 后台假分页
                dic["recordsTotal"] = recipeDrafts.Count;
                dic["recordsFiltered"] = recipeDrafts.Count;
                dic["list"] = recipeDrafts;
                dic[CommonConst.ResultKey.IsOk] = true;
            }
            catch (Exception ex)
            {
                dic[CommonConst.ResultKey.IsOk] = false;
                dic[CommonConst.ResultKey.Msg] = ex.Message;
            }

            return dic;
        }

        /// <summary>
        /// UploadRecipeAction
        /// </summary>
        /// <param name="draft"></param>
        /// <returns></returns>
        public Dictionary<string, object> UploadRecipeAction(RecipeParamV draft)
        {
            Dictionary<string, object> dic = InitDic();

            string result = string.Empty;
            string resultDetail = string.Empty;

            var SvcId = _msg.GetEqpRMSMapping(draft.EQP_ID);
            var dataTable = new DataTable();

            SendNormalMessage(draft.EQP_ID, "RecipeUpload", "", SvcId, draft, ref result, ref resultDetail, ref dataTable);

            dic[CommonConst.ResultKey.IsOk] = CommonConst.ReplyMSG.Result_Y.Equals(result);
            dic[CommonConst.ResultKey.Msg] = result == null ? "TimeOut, No Data!" : resultDetail;

            Dictionary<string, Object> resDic = InitialLayoutV(draft);
            dic["ParaMap"] = resDic;
            return dic;
        }

        /// <summary>
        /// InitialLayoutV
        /// </summary>
        /// <param name="draft"></param>
        /// <returns></returns>
        private Dictionary<string, Object> InitialLayoutV(RecipeParamV draft)
        {
            List<RecipeParaCheckHist> listInfo = new List<RecipeParaCheckHist>();
            List<RecipeParaSpec> listSpec = new List<RecipeParaSpec>();
            Dictionary<string, Object> dd = new Dictionary<string, Object>();
            string EQP_ID;
            if (!CommonConst.ModelList.Contains(draft.MODEL_ID) || "true".Equals(draft.UPLOAD_MOTHER_RECIPE))
            {
                EQP_ID = "ALL";
            }
            else
            {
                EQP_ID = draft.EQP_ID;
            }

            RecipeHist param = new RecipeHist();
            param.MODEL_ID = draft.MODEL_ID;
            param.EQP_ID = EQP_ID;
            param.PROD_TYPE = draft.PROD_TYPE;
            param.RECIPE_ID = draft.RECIPE_ID;
            param.UPDATE_USER = draft.EVENT_USER;
            if ("DFD6362".Equals(draft.MODEL_ID))
            {
                param.RECIPE_ID = draft.RECIPE_ID_MES;
            }

            //GetRecipeParaCheckInfo  0002
            List<RecipeParaCheckHist> list = GetWEBQueryData("GetRecipeParaCheckInfoByUser", _dataCenter.GetDefaultVer()
                    , ("RECIPE_ID", param.RECIPE_ID)
                    , ("MODEL_ID", param.MODEL_ID)
                    , ("EQP_ID", param.EQP_ID)
                    , ("PROD_TYPE", param.PROD_TYPE)
                    , ("UPDATE_USER", param.UPDATE_USER)
                ).ToList<RecipeParaCheckHist>();


            if (list.Count == 0)
            {
                return dd;
            }

            // uLabelGridTitle2.Text = "配方参数," + list[0].RECIPE_VER + "版本"

            bool is_auto_defend = false;
            if ((((draft.MODEL_ID == "DFL7161" || draft.MODEL_ID == "DGP8761") && draft.UPLOAD_MOTHER_RECIPE == "Sup") || (list[0].RECIPE_VER == "001" && draft.MODEL_ID == "DFD6361")) && draft.PROD_TYPE == "P")
            {
                //维护
                is_auto_defend = true;
            }

            foreach (RecipeParaCheckHist info in list)
            {
                if (is_auto_defend)
                {//维护
                    RecipeParaSpec spec = new RecipeParaSpec()
                    {
                        RECIPE_ID = info.RECIPE_ID,
                        MODEL_ID = info.MODEL_ID,
                        EQP_ID = "ALL",
                        PROD_TYPE = info.PROD_TYPE,
                        PARA_GROUP = info.PARA_GROUP,
                        PARA_TYPE = info.PARA_TYPE,
                        PARA_NAME = info.PARA_NAME,
                        PARA_DESC = "",
                        PARA_ID = info.PARA_ID,
                        PARA_ATTR = info.PARA_TYPE,
                        PARA_MODE = info.PARA_MODE,
                        PARA_UNITS = info.PARA_UNITS,
                        TARGET = info.TARGET,
                        LOWER_LIMIT = info.LOWER_LIMIT,
                        UPPER_LIMIT = info.UPPER_LIMIT,
                        RECIPE_VER = info.RECIPE_VER,
                        UPDATE_USER = draft.EVENT_USER,
                        UPDATE_TIME = DateTime.Now
                    };
                    listInfo.Add(info);
                    listSpec.Add(spec);
                }
                else
                { //查看
                    listInfo.Add(info);
                }
            }
            dd.Add("listInfo", listInfo);
            dd.Add("listSpec", listInfo);
            return dd;
        }

        /// <summary>
        /// UploadRecipeActionPre
        /// </summary>
        /// <param name="draft"></param>
        /// <returns></returns>
        public Dictionary<string, object> UploadRecipeActionPre(RecipeParamV draft)
        {
            Dictionary<string, object> dic = InitDic();
            dic.Add(CommonConst.ResultKey.Dict, null);
            try
            {
                if (string.IsNullOrWhiteSpace(draft.EVENT_USER))
                {
                    dic[CommonConst.ResultKey.IsOk] = false;
                    dic[CommonConst.ResultKey.Msg] = "请重新登录";
                }

                //// 调试注释 20211119  实际发送 RPC 给 EAP 要求上传程序
                var rmsSvcId = _msg.GetEqpRMSMapping(draft.EQP_ID);

                if (string.IsNullOrWhiteSpace(rmsSvcId))
                {
                    dic[CommonConst.ResultKey.IsOk] = false;
                    dic[CommonConst.ResultKey.Msg] = "未找到对应的 RMS Service";
                }
                else
                {
                    string result = string.Empty;
                    string resultDetail = string.Empty;
                    DataTable resultCheckDt = new();  //  同 RECIPE_PARA_CHECK_HIST 表栏位 20211228

                    SendNormalMessage(draft.EQP_ID, CommonConst.NormalMessageName.RecipeUpload, "", rmsSvcId, draft, ref result, ref resultDetail, ref resultCheckDt);     // "RecipeUpload"

                    dic[CommonConst.ResultKey.IsOk] = CommonConst.ReplyMSG.Result_Y.Equals(result);
                    dic[CommonConst.ResultKey.Msg] = result == null ? "TimeOut, No Data!" : resultDetail;

                    if (CommonConst.ReplyMSG.Result_Y.Equals(result))
                    {

                        Dictionary<string, Object> resDic = InitialLayoutR(draft, resultCheckDt);

                        dic[CommonConst.ResultKey.Dict] = resDic;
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
                        dic[CommonConst.ResultKey.Msg] = string.IsNullOrEmpty(resultDetail) ? "通讯中断": resultDetail;
                    }
                }

            }
            catch (Exception ex)
            {
                dic[CommonConst.ResultKey.Msg] = ex.Message;
            }
            return dic;
        }

        /// <summary>
        /// InitialLayoutR
        /// </summary>
        /// <param name="draft"></param>
        /// <param name="resultCheckDt"></param>
        /// <returns></returns>
        private Dictionary<string, Object> InitialLayoutR(RecipeParamV draft, DataTable resultCheckDt)
        {
            Dictionary<string, Object> dd = new Dictionary<string, Object>();
            RecipeHist param = new RecipeHist();
            param.MODEL_ID = draft.MODEL_ID;
            param.EQP_ID = draft.EQP_ID;
            param.PROD_TYPE = draft.PROD_TYPE;
            param.RECIPE_ID = draft.RECIPE_ID;
            param.UPDATE_USER = draft.EVENT_USER;

            string maxTimeKey = GetMaxTimeKeyInRecipeHist(param);

            if (string.IsNullOrWhiteSpace(maxTimeKey)) return dd;

            List<RecipeHist> recipeHists = GetNewUploadRecipeHist(maxTimeKey);

            if (recipeHists == null || recipeHists.Count < 1) return dd;

            RecipeHist recipeHist = recipeHists[0];

            if (null != resultCheckDt && resultCheckDt.Rows.Count > 0)
            {
                // resultCheckDt 转 List<RECIPE_PARA_CHECK_HIST>
                List<RecipeParaCheckHist> listCheckHist = resultCheckDt.ToList<RecipeParaCheckHist>();
                dd.Add("listInfo", listCheckHist);
            }
            #region GetRecipeGoldenBodyParas
            draft.RECIPE_VER = recipeHist.RECIPE_VER;
            //List<RECIPE_GOLDEN_BODY_PARA_DRAFT> recipeGoldenBodyParas = GetRecipeGoldenBodyParas(draft)

            List<RecipeGoldenBodyParaDraftPrevious> recipeGoldenBodyParasPrevious = GetRecipeGoldenBodyParasWithPreVal(draft);

            dd.Add("listGolden", recipeGoldenBodyParasPrevious);
            #endregion

            return dd;
        }

        /// <summary>
        /// GetRecipeList4Download
        /// </summary>
        /// <param name="eqpType"></param>
        /// <param name="modelId"></param>
        /// <param name="eqpId"></param>
        /// <param name="recipeId"></param>
        /// <param name="prodType"></param>
        /// <returns></returns>
        public Dictionary<string, object> GetRecipeList4Download(string eqpType, string modelId, string eqpId, string recipeId, string prodType)
        {
            Dictionary<string, object> dic = InitDic();

            Recipe recipe = new Recipe();
            recipe.EQP_ID = CommonConst.ModelList.Contains(modelId) ? eqpId : "ALL";
            recipe.MODEL_ID = modelId;
            recipe.RECIPE_ID = recipeId;
            recipe.PROD_TYPE = prodType;

            // GetRecipeList 获取recipe表中的recipe信息
            List<Recipe> col = GetWEBQueryData("GetRecipeListFromRECIPE", _dataCenter.GetDefaultVer(), ("MODEL_ID", modelId), ("EQP_ID", eqpId), ("RECIPE_ID", recipeId), ("PROD_TYPE", prodType)).ToList<Recipe>();

            List<RecipeDraft> listDrafts = new List<RecipeDraft>();
            if (col != null && col.Count > 0)
            {
                RecipeDraft recipeDraft = new RecipeDraft();
                ////Bind RecipeID
                recipeDraft.RECIPE_ID = col[0].RECIPE_ID.Trim();

                ////Bind Recipe Info
                recipeDraft.RECIPE_ID = col[0].RECIPE_ID.Trim();
                recipeDraft.RECIPE_VER = col[0].RECIPE_VER.Trim();
                recipeDraft.RECIPE_STATE = col[0].RECIPE_STATE.Trim();
                recipeDraft.MODEL_ID = col[0].MODEL_ID.Trim();
                recipeDraft.EQP_ID = col[0].EQP_ID;
                recipeDraft.PROD_ID = (col[0].PROD_ID == null) ? "" : col[0].PROD_ID.Trim();
                recipeDraft.PROD_TYPE = col[0].PROD_TYPE.Trim();
                recipeDraft.UPLOAD_EQP_ID = col[0].UPLOAD_EQP_ID.Trim();
                recipeDraft.UPDATE_USER = col[0].UPDATE_USER;
                recipeDraft.UPDATE_TIME = col[0].UPDATE_TIME;
                recipeDraft.REMARK = (col[0].REMARK == null) ? "" : col[0].REMARK;

                listDrafts.Add(recipeDraft);

                dic["recordsTotal"] = listDrafts.Count;
                dic["recordsFiltered"] = listDrafts.Count;
                dic["list"] = listDrafts;
                dic[CommonConst.ResultKey.IsOk] = true;
                dic[CommonConst.ResultKey.Msg] = "";
            }
            else
            {
                dic[CommonConst.ResultKey.IsOk] = false;
                dic[CommonConst.ResultKey.Msg] = "没有此程序，尝试切换下配方型号查询！";
            }
            return dic;
        }

        /// <summary>
        /// GetRecipeListDownload
        /// </summary>
        /// <param name="eqpType"></param>
        /// <param name="modelId"></param>
        /// <param name="eqpId"></param>
        /// <param name="recipeId"></param>
        /// <param name="prodType"></param>
        /// <returns></returns>
        public Dictionary<string, object> GetRecipeListDownload(string eqpType, string modelId, string eqpId, string recipeId, string prodType)
        {
            Dictionary<string, object> dic = InitDic();

            Recipe recipe = new Recipe();
            recipe.EQP_ID = CommonConst.ModelList.Contains(modelId) ? eqpId : "ALL";
            recipe.MODEL_ID = modelId;
            recipe.RECIPE_ID = recipeId;
            recipe.PROD_TYPE = prodType;

            // GetRecipeList 获取recipe表中的recipe信息
            List<Recipe> col = GetWEBQueryData("GetRecipeListFromRECIPE", "V200_0002", ("MODEL_ID", modelId), ("EQP_ID", eqpId), ("RECIPE_ID", recipeId), ("PROD_TYPE", prodType)).ToList<Recipe>();

            List<RecipeDraft> listDrafts = new List<RecipeDraft>();
            if (col != null && col.Count > 0)
            {
                RecipeDraft recipeDraft = new RecipeDraft();
                ////Bind RecipeID
                recipeDraft.RECIPE_ID = col[0].RECIPE_ID.Trim();

                ////Bind Recipe Info
                recipeDraft.RECIPE_ID = col[0].RECIPE_ID.Trim();
                recipeDraft.RECIPE_VER = col[0].RECIPE_VER.Trim();
                recipeDraft.RECIPE_STATE = col[0].RECIPE_STATE.Trim();
                recipeDraft.MODEL_ID = col[0].MODEL_ID.Trim();
                recipeDraft.EQP_ID = col[0].EQP_ID;
                recipeDraft.PROD_ID = (col[0].PROD_ID == null) ? "" : col[0].PROD_ID.Trim();
                recipeDraft.PROD_TYPE = col[0].PROD_TYPE.Trim();
                recipeDraft.UPLOAD_EQP_ID = col[0].UPLOAD_EQP_ID.Trim();
                recipeDraft.UPDATE_USER = col[0].UPDATE_USER;
                recipeDraft.UPDATE_TIME = col[0].UPDATE_TIME;
                recipeDraft.REMARK = (col[0].REMARK == null) ? "" : col[0].REMARK;

                listDrafts.Add(recipeDraft);

                dic["recordsTotal"] = listDrafts.Count;
                dic["recordsFiltered"] = listDrafts.Count;
                dic["list"] = listDrafts;
                dic[CommonConst.ResultKey.IsOk] = true;
                dic[CommonConst.ResultKey.Msg] = "";
            }
            else
            {
                dic[CommonConst.ResultKey.IsOk] = false;
                dic[CommonConst.ResultKey.Msg] = "没有此程序，尝试切换下配方型号查询！";
            }
            return dic;
        }

        /// <summary>
        /// GetRecipeList4DownloadSetup
        /// </summary>
        /// <param name="eqpType"></param>
        /// <param name="modelId"></param>
        /// <param name="eqpId"></param>
        /// <param name="recipeId"></param>
        /// <param name="prodType"></param>
        /// <returns></returns>
        public Dictionary<string, object> GetRecipeList4DownloadSetup(string eqpType, string modelId, string eqpId, string recipeId, string prodType)
        {
            Dictionary<string, object> dic = InitDic();

            Recipe recipe = new Recipe();
            recipe.EQP_ID = CommonConst.ModelList.Contains(modelId) ? eqpId : "ALL";
            recipe.MODEL_ID = modelId;
            recipe.RECIPE_ID = recipeId;
            recipe.PROD_TYPE = prodType;

            // GetRecipeList 获取recipe表中的recipe信息
            List<Recipe> col = GetWEBQueryData("GetRecipeListFromRECIPELikeRecipeId", _dataCenter.GetDefaultVer(), ("MODEL_ID", modelId), ("EQP_ID", eqpId), ("RECIPE_ID", recipeId), ("PROD_TYPE", prodType)).ToList<Recipe>();

            List<RecipeDraft> listDrafts = new List<RecipeDraft>();

            if (col != null && col.Count > 0)
            {
                col.ForEach(recipe =>
                {
                    RecipeDraft recipeDraft = new RecipeDraft();
                    ////Bind RecipeID
                    recipeDraft.RECIPE_ID = recipe.RECIPE_ID.Trim();

                    ////Bind Recipe Info
                    recipeDraft.RECIPE_ID = recipe.RECIPE_ID.Trim();
                    recipeDraft.RECIPE_VER = recipe.RECIPE_VER.Trim();
                    recipeDraft.RECIPE_STATE = recipe.RECIPE_STATE.Trim();
                    recipeDraft.MODEL_ID = recipe.MODEL_ID.Trim();
                    recipeDraft.EQP_ID = recipe.EQP_ID;
                    recipeDraft.PROD_ID = (recipe.PROD_ID == null) ? "" : recipe.PROD_ID.Trim();
                    recipeDraft.PROD_TYPE = recipe.PROD_TYPE.Trim();
                    recipeDraft.UPLOAD_EQP_ID = recipe.UPLOAD_EQP_ID.Trim();
                    recipeDraft.UPDATE_USER = recipe.UPDATE_USER;
                    recipeDraft.UPDATE_TIME = recipe.UPDATE_TIME;
                    recipeDraft.REMARK = (recipe.REMARK == null) ? "" : recipe.REMARK;
                    listDrafts.Add(recipeDraft);
                });

                dic["recordsTotal"] = listDrafts.Count;
                dic["recordsFiltered"] = listDrafts.Count;
                dic["list"] = listDrafts;
                dic[CommonConst.ResultKey.IsOk] = true;
                dic[CommonConst.ResultKey.Msg] = "";
            }
            else
            {
                dic[CommonConst.ResultKey.IsOk] = false;
                dic[CommonConst.ResultKey.Msg] = "没有此程序，尝试切换下配方型号查询！";
            }
            return dic;
        }

        /// <summary>
        /// 配方版本下载 将配方下载到机台功能
        /// </summary>
        /// <param name="draft"></param>
        /// <param name="UserId"></param>
        /// <returns></returns>
        public Dictionary<string, object> DownloadRecipeAction(RecipePv draft, string UserId)
        {
            Dictionary<string, object> dic = InitDic();

            draft.UPDATE_USER = UserId;
            draft.EVENT_NAME = UserId;

            #region Todo RecipeDownload

            draft.EVENT_USER = UserId;
            draft.EQP_ID = draft.DOWN_EQP_ID;
            string result = string.Empty;
            string resultDetail = string.Empty;
            //转换RECIPE ID
            if (draft.MODEL_ID == "DFD6362")
            {
                if (draft.RECIPE_ID.Contains('\\'))
                {
                    draft.RECIPE_ID_MES = draft.RECIPE_ID[(draft.RECIPE_ID.IndexOf("\\") + 1)..];
                }
                else
                {
                    draft.RECIPE_ID_MES = draft.RECIPE_ID;
                }
            }
            #endregion

            #region 发给eap
            var SvcId = _msg.GetEqpRMSMapping(draft.DOWN_EQP_ID);
            var dataTable = new DataTable();
            SendNormalMessage(draft.DOWN_EQP_ID, "RecipeDownload", "", SvcId, draft, ref result, ref resultDetail, ref dataTable);
            dic[CommonConst.ResultKey.IsOk] = CommonConst.ReplyMSG.Result_Y.Equals(result);
            dic[CommonConst.ResultKey.Msg] = result == null ? "TimeOut, No Data!" : resultDetail;
            #endregion

            #region 模拟下载不发
            //dic[CommonConst.ResultKey.IsOk] = true
            //dic[CommonConst.ResultKey.Msg] = "配方下载成功"

            // 后台假分页
            //bool res = SimulateRecipeDownload(draft)

            //dic[CommonConst.ResultKey.IsOk] = true
            //dic[CommonConst.ResultKey.Msg] = "模拟下载成功"
            #endregion

            return dic;
        }

        /// <summary>
        /// DownloadRecipeAction4Setup
        /// </summary>
        /// <param name="draft"></param>
        /// <param name="UserId"></param>
        /// <returns></returns>
        public Dictionary<string, object> DownloadRecipeAction4Setup(RecipePv draft, string UserId)
        {
            Dictionary<string, object> dic = InitDic();

            draft.UPDATE_USER = UserId;
            draft.EVENT_NAME = UserId;

            EapObjLinkV eap = new EapObjLinkV();
            eap.EQP_ID = draft.EQP_ID;

            #region Todo RecipeDownload

            draft.EVENT_USER = UserId;
            draft.EQP_ID = draft.DOWN_EQP_ID;
            string result = string.Empty;
            string resultDetail = string.Empty;
            DataTable resultCheckDt = new();
            //转换RECIPE ID
            if (draft.MODEL_ID == "DFD6362")
            {
                List<EapEnumdef> enums = GetWEBQueryData("GetRecipeAliasInfo", _dataCenter.GetDefaultVer(), ("ENUM_VAL_DESC", draft.RECIPE_ID)).ToList<EapEnumdef>();
                if (enums == null || enums.Count == 0)
                {
                    dic[CommonConst.ResultKey.IsOk] = false;
                    dic[CommonConst.ResultKey.Msg] = "未查找到之前维护的Mes程序名对应机台程序名称";
                    return dic;
                }
                else
                {
                    draft.RECIPE_ID_MES = enums[0].ENUM_VAL;
                    draft.RECIPE_ID = enums[0].ENUM_VAL_DESC;
                }
            }
            SendNormalMessage(draft.DOWN_EQP_ID, "RecipeDownload", "", "", draft, ref result, ref resultDetail, ref resultCheckDt);

            #endregion

            // 后台假分页
            dic[CommonConst.ResultKey.IsOk] = CommonConst.ReplyMSG.Result_Y.Equals(result);
            dic[CommonConst.ResultKey.Msg] = result == null ? "TimeOut, No Data!" : resultDetail;
            return dic;
        }

        /// <summary>
        /// GetRecipeParaCheckInfo
        /// </summary>
        /// <param name="draft"></param>
        /// <returns></returns>
        public Dictionary<string, object> GetRecipeParaCheckInfo(RecipeDraft draft)
        {
            Dictionary<string, object> dic = InitDic();

            #region 从甬矽移过来的代码
            List<RecipeParaCheckHist> currRecipeParams = _dataCenter.QueryDataTable("GetRecipeParaCheckInfo", "V200_0003",
                ("RECIPE_ID", draft.RECIPE_ID),
                ("MODEL_ID", draft.MODEL_ID),
                ("EQP_ID", draft.EQP_ID),
                ("PROD_TYPE", draft.PROD_TYPE),
                ("RECIPE_VER", draft.RECIPE_VER)).ToList<RecipeParaCheckHist>();
            string recipeVer = "";
            if (currRecipeParams.Count > 0)
            {
                if ("001".Equals(currRecipeParams[0].RECIPE_VER))
                {
                    recipeVer = "001";
                }
                else
                {

                    _ = int.TryParse(currRecipeParams[0].RECIPE_VER, out int currRecipeVer);
                    if (currRecipeVer < 10 && currRecipeVer > 1)
                    {
                        recipeVer = "00" + currRecipeVer;
                    }
                    else if (currRecipeVer > 10 && currRecipeVer < 100)
                    {
                        recipeVer = "0" + currRecipeVer;
                    }
                    else if (currRecipeVer >= 100)
                    {
                        recipeVer = currRecipeVer + "";
                    }
                    else
                    {
                        //不需要做逻辑处理
                    }
                }
            }

            List<RecipeParaCheckHist> preRecipeParams = new List<RecipeParaCheckHist>();
            if (!string.IsNullOrEmpty(recipeVer))
            {
                draft.RECIPE_VER = recipeVer;
                //uLabelGridTitle2.Text = "配方参数，上一版本：" + recipeVer
                //preRecipeParams = commonService.GetRecipeParaCheckInfo(draft, "0003")
                preRecipeParams = _dataCenter.QueryDataTable("GetRecipeParaCheckInfo", "V200_0003",
                    ("RECIPE_ID", draft.RECIPE_ID),
                    ("MODEL_ID", draft.MODEL_ID),
                    ("EQP_ID", draft.EQP_ID),
                    ("PROD_TYPE", draft.PROD_TYPE),
                    ("RECIPE_VER", recipeVer)
                ).ToList<RecipeParaCheckHist>();
            }
            else
            {
                //uLabelGridTitle2.Text = "配方参数，上传时没有维护SPEC！！！"
            }

            List<RecipeParaCheckHist> list = new List<RecipeParaCheckHist>();
            for (int i = 0; i < currRecipeParams.Count; i++)
            {
                RecipeParaCheckHist currPecipeParamItem = currRecipeParams[i];
                RecipeParaCheckHist prePecipeParamItem = null;
                try
                {
                    prePecipeParamItem = preRecipeParams.First(a => a.PARA_ID == currPecipeParamItem.PARA_ID);
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                }

                if (prePecipeParamItem != null)
                {
                    currPecipeParamItem.PRE_VAL = prePecipeParamItem.CURR_VAL;
                }
                else
                {
                    currPecipeParamItem.PRE_VAL = "未记录参数";
                }
                list.Add(currPecipeParamItem);
            }
            for (int i = 0; i < preRecipeParams.Count; i++)
            {
                RecipeParaCheckHist prePecipeParamItem = preRecipeParams[i];
                RecipeParaCheckHist currPecipeParamItem = null;
                try
                {
                    currPecipeParamItem = currRecipeParams.First(a => a.PARA_ID == prePecipeParamItem.PARA_ID);
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                }

                if (currPecipeParamItem == null)
                {
                    prePecipeParamItem.PRE_VAL = prePecipeParamItem.CURR_VAL;
                    prePecipeParamItem.CURR_VAL = "配方SPEC未定义";
                    list.Add(prePecipeParamItem);
                }
            }
            #endregion

            dic["list"] = list;
            dic[CommonConst.ResultKey.IsOk] = true;
            dic["recordsTotal"] = list.Count;
            dic["recordsFiltered"] = list.Count;
            return dic;
        }

        /// <summary>
        /// GetRecipeParaCheckInfo
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public Dictionary<string, object> QueryRecipeListApprove(MainRecipeParam param)
        {
            Dictionary<string, object> dic = new Dictionary<string, object>
            {
                { CommonConst.ResultKey.IsOk, false},
                { CommonConst.ResultKey.Msg, null },
                { "totalRecords",0},
                { "list", null }
            };
            try
            {
                List<RecipeDraft> recipeDrafts = GetSequenceRecipeDraftListFromDraft4Approve(param);

                //首先查出审核人员名单

                //查询出对应人员需要审核的程序？不是，这条程序的ByOff人员或审核人员看不到
                if (param.RECIPE_STATE.Equals("A"))
                {
                    //代码审查需要
                }

                // int start = param.CURR_PAGE == 0 ? 0 : (param.CURR_PAGE - 1) * param.PAGE_SIZE
                // int pageSize = param.PAGE_SIZE

                var list = recipeDrafts;
                dic["totalRecords"] = recipeDrafts.Count;
                dic["list"] = list;
                dic[CommonConst.ResultKey.IsOk] = true;
            }
            catch (Exception ex)
            {
                dic[CommonConst.ResultKey.IsOk] = false;
                dic[CommonConst.ResultKey.Msg] = ex.Message;
            }
            return dic;
        }

        /// <summary>
        /// GetParamSpecList
        /// </summary>
        /// <param name="modelId"></param>
        /// <param name="eqpId"></param>
        /// <param name="recipeId"></param>
        /// <param name="prodType"></param>
        /// <param name="recipeVer"></param>
        /// <returns></returns>
        public Dictionary<string, object> GetParamSpecList(string modelId, string eqpId, string recipeId, string prodType, string recipeVer)
        {
            Dictionary<string, object> dic = new Dictionary<string, object>
            {
                { CommonConst.ResultKey.IsOk, false },
                { CommonConst.ResultKey.Msg, null },
            };
            try
            {
                bool result = false;
                string msg = string.Empty;
                //查询参数spec
                List<RecipeParaCheckHist> list = new List<RecipeParaCheckHist>();
                var specList = tnt.Select<RecipeParaSpec>(("RECIPE_ID", recipeId), ("MODEL_ID", modelId)
                       , ("EQP_ID", eqpId)
                       , ("PROD_TYPE", prodType));
                if (specList != null && specList.Count > 0)
                {
                    //查询上传时参数值
                    list = tnt.Select<RecipeParaCheckHist>(("RECIPE_ID", recipeId)
                            , ("MODEL_ID", modelId)
                            , ("EQP_ID", eqpId)
                            , ("PROD_TYPE", prodType), ("RECIPE_VER", recipeVer), ("EVENT_NAME", "UploadRecipe"));
                    for (int i = 0; i < specList.Count; i++)
                    {
                        for (int j = 0; j < list.Count; j++)
                        {
                            if (list[j].PARA_ID.Equals(specList[i].PARA_ID))
                            {
                                list[j].PARA_NAME = specList[i].PARA_NAME;
                                list[j].PARA_MODE = specList[i].PARA_MODE;
                                list[j].TARGET = specList[i].TARGET;
                                list[j].LOWER_LIMIT = specList[i].LOWER_LIMIT;
                                list[j].UPPER_LIMIT = specList[i].UPPER_LIMIT;
                                break;
                            }
                        }
                    }
                    if (list.Count == 0)
                    {
                        msg = "上传参数为空！";
                    }
                    else
                    {
                        result = true;
                    }
                }
                else
                {
                    msg = "参数规格为空！请确认是否已设置参数规格！";
                }

                dic["ParaList"] = list;
                dic[CommonConst.ResultKey.IsOk] = result;
                dic[CommonConst.ResultKey.Msg] = msg;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
                dic[CommonConst.ResultKey.IsOk] = false;
                dic[CommonConst.ResultKey.Msg] = ex.Message;
            }
            return dic;

        }

        /// <summary>
        /// LockRecipe
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        public string LockRecipe(RecipeHist data)
        {
            Dictionary<string, object> _dicRecipeDraft = new Dictionary<string, object>();
            _dicRecipeDraft.Add("RECIPE_STATE", data.RECIPE_STATE);

            int result1 = 0;
            int result2 = 0;
            int result3 = 0;
            string msg = "";

            Dictionary<string, object> dicWhere = new Dictionary<string, object>();

            dicWhere.Add("MODEL_ID", data.MODEL_ID);
            dicWhere.Add("RECIPE_ID", data.RECIPE_ID);
            dicWhere.Add("RECIPE_VER", data.RECIPE_VER);
            dicWhere.Add("UPLOAD_EQP_ID", data.UPLOAD_EQP_ID);
            dicWhere.Add("EQP_ID", data.EQP_ID);
            dicWhere.Add("PROD_TYPE", data.PROD_TYPE);
            dicWhere.Add("UPDATE_USER", data.UPDATE_USER);

            var _arrWhere = TntUtility.DictionaryToValueTuple(dicWhere);

            result1 = TntExtend.ExecuteUpdate(_settings.ConnStr.DataBase.Key, "RECIPE_DRAFT", _dicRecipeDraft, _arrWhere);
            result2 = TntExtend.ExecuteUpdate(_settings.ConnStr.DataBase.Key, "RECIPE", _dicRecipeDraft, _arrWhere);

            RecipeHist rehis = new RecipeHist();
            rehis.TIME_KEY = TimeUtil.GetNowDateTime_20();
            rehis.EVENT_DESC = data.EVENT_DESC;
            rehis.RECIPE_STATE = data.RECIPE_STATE;
            rehis.MODEL_ID = data.MODEL_ID;
            rehis.RECIPE_ID = data.RECIPE_ID;
            rehis.RECIPE_VER = data.RECIPE_VER;
            rehis.UPLOAD_EQP_ID = data.UPLOAD_EQP_ID;
            rehis.EQP_ID = data.EQP_ID;
            rehis.PROD_TYPE = data.PROD_TYPE;
            rehis.UPDATE_USER = data.UPDATE_USER;

            if (data.RECIPE_STATE.Equals("Y"))
            {
                rehis.EVENT_NAME = "EnableRecipe";
                rehis.EVENT_TIME = DateTime.Now;
            }

            if (data.RECIPE_STATE.Equals("N"))
            {
                rehis.EVENT_NAME = "DisableRecipe";
                rehis.EVENT_TIME = DateTime.Now;
            }

            var dicWhere2 = TntUtility.ModelToValueTuple(rehis, true);
            result3 = TntExtend.ExecuteInsert(_settings.ConnStr.DataBase.Key, "RECIPE_HIST", dicWhere2);

            msg = (result1 > 0 && result2 > 0 && result3 > 0) ? "Update sucess" : "Update fail";

            return msg;
        }

        /// <summary>
        /// DoGetEqpRecipeChamberList
        /// </summary>
        /// <param name="eqpRecipeChQry"></param>
        /// <returns></returns>
        public Dictionary<string, object> DoGetEqpRecipeChamberList(EqpRecipeChamberQueryDto eqpRecipeChQry)
        {
            Dictionary<string, object> dic = InitDic();

            List<Recipe> col = new List<Recipe>();
            List<RecipeChamberName> colName = new List<RecipeChamberName>();

            try
            {
                col = GetEqpRecipeChamberList(eqpRecipeChQry).ToList<Recipe>();

                int start = (eqpRecipeChQry.CURR_PAGE - 1) * eqpRecipeChQry.PAGE_SIZE;
                int pageSize = eqpRecipeChQry.PAGE_SIZE;

                if (col != null && col.Count > 0)
                {
                    // 后台假分页
                    var colConfigPage = col.OrderByDescending(o => o.MODEL_ID).ThenByDescending(p => p.EQP_ID).Skip(start).Take(pageSize).ToList();

                    // 替换CHAMBER_ID 为 CHAMBER_NAME
                    var chamberListByEqp = GetChamberList(new EqpChamberQueryDto() { EQP_ID = eqpRecipeChQry.EQP_ID });

                    colConfigPage.ForEach(t =>
                    {
                        RecipeChamberName recipeChName = SequenceToSequenceName(t, chamberListByEqp);
                        colName.Add(recipeChName);
                    });

                    dic["recordsTotal"] = col.Count;
                    dic["recordsFiltered"] = colConfigPage.Count;
                    dic["list"] = colName;
                    dic["IsOk"] = true;
                    dic["Msg"] = "";

                    return dic;
                }
                else
                {
                    dic["IsOk"] = false;
                    dic["Msg"] = "没有数据，尝试更换条件后重新查询！";
                }
            }
            catch (Exception ex)
            {
                dic["IsOk"] = false;
                dic["Msg"] = ex.Message;
            }
            return dic;
        }

        /// <summary>
        /// RecipeSettingUnlockAction
        /// </summary>
        /// <param name="recipeState"></param>
        /// <param name="modelId"></param>
        /// <param name="eqpId"></param>
        /// <param name="recipeId"></param>
        /// <param name="mainRecipeID"></param>
        /// <param name="prodType"></param>
        /// <param name="recipeVer"></param>
        /// <param name="remark"></param>
        /// <param name="uploadEqpId"></param>
        /// <param name="prodId"></param>
        /// <param name="procPkgId"></param>
        /// <param name="UserId"></param>
        /// <returns></returns>
        public Dictionary<string, object> RecipeSettingUnlockAction(string recipeState, string modelId, string eqpId, string recipeId, string mainRecipeID,
            string prodType, string recipeVer, string remark, string uploadEqpId, string prodId, string procPkgId, string UserId)   //RECIPEView reciprView
        {
            Dictionary<string, object> dic = InitDic();

            try
            {
                if (!"N".Equals(recipeState))
                {
                    dic["IsOk"] = false;
                    dic["Msg"] = "当前状态不符合,无法解锁！";
                    return dic;
                }

                if (string.IsNullOrWhiteSpace(remark))
                {
                    dic["IsOk"] = false;
                    dic["Msg"] = "请填写解锁原因！";
                    return dic;
                }
                RecipeDraft recipeDraft = new RecipeDraft();
                recipeDraft.RECIPE_ID = recipeId;
                recipeDraft.RECIPE_STATE = recipeState;
                recipeDraft.MAIN_RECIPE_ID = mainRecipeID;
                recipeDraft.UPDATE_USER = UserId;
                recipeDraft.REMARK = remark;
                recipeDraft.RECIPE_VER = recipeVer;
                recipeDraft.EQP_ID = eqpId;
                recipeDraft.MODEL_ID = modelId;
                recipeDraft.PROD_TYPE = prodType;

                recipeDraft.UPLOAD_EQP_ID = uploadEqpId;
                bool isByEqp = CommonConst.ModelList.Contains(recipeDraft.MODEL_ID);
                string time_key = TimeUtil.GetNowDateTime_20();
                bool result = BatchInsertRecipeLock(recipeDraft, isByEqp, "A", recipeVer, time_key, DateTime.Now);
                if (result)
                {
                    dic["IsOk"] = true;
                    dic["Msg"] = "解锁成功！";
                    return dic;
                }
                else
                {
                    dic["IsOk"] = false;
                    dic["Msg"] = "当前状态不符合,无法解锁！";
                    return dic;
                }
            }
            catch (Exception ex)
            {
                dic["IsOk"] = false;
                dic["Msg"] = ex.Message;
            }
            return dic;
        }

        /// <summary>
        /// RecipeSettingLockPreview
        /// </summary>
        /// <param name="recipeState"></param>
        /// <param name="modelId"></param>
        /// <param name="eqpId"></param>
        /// <param name="recipeId"></param>
        /// <param name="prodType"></param>
        /// <param name="recipeVer"></param>
        /// <param name="remark"></param> 
        /// <returns></returns>
        public Dictionary<string, object> RecipeSettingLockPreview(string recipeState, string modelId, string eqpId, string recipeId, string prodType, string recipeVer, string remark)   //RECIPEView reciprView
        {
            Dictionary<string, object> dic = InitDic();
            try
            {
                if (!"Y".Equals(recipeState))
                {
                    dic["IsOk"] = false;
                    dic["Msg"] = "当前状态不符合,无法锁定！";
                    return dic;
                }
                if (string.IsNullOrWhiteSpace(remark))
                {
                    dic["IsOk"] = false;
                    dic["Msg"] = "请填写锁定原因！";
                    return dic;
                }

                string lastPpidTip = "";
                if (eqpId == "ALL" && CommonConst.ModelList.Contains(modelId))
                {
                    List<RecipeDraft> recipeDrafts = GetNewestRecipeDraft(new RecipeDraft()
                    {
                        RECIPE_ID = recipeId,
                        MODEL_ID = modelId,
                        EQP_ID = eqpId,
                        PROD_TYPE = prodType
                    });

                    if (recipeDrafts.Count > 0)
                    {
                        int maxVer = TryParse(recipeVer);
                        int currVer = TryParse(recipeDrafts[0].RECIPE_VER);
                        if (maxVer <= currVer)
                        {
                            lastPpidTip = "最新版本母程序不可以锁定，锁定会影响《配方上传》功能！！！";
                            dic["IsOk"] = true;
                            dic["Msg"] = lastPpidTip;
                            return dic;
                        }
                    }
                }
                dic["IsOk"] = true;
                dic["Msg"] = "";
                return dic;
            }
            catch (Exception ex)
            {
                dic["IsOk"] = false;
                dic["Msg"] = ex.Message;
            }
            return dic;
        }

        /// <summary>
        /// RecipeSettingLockAction
        /// </summary>
        /// <param name="recipeState"></param>
        /// <param name="modelId"></param>
        /// <param name="eqpId"></param>
        /// <param name="recipeId"></param>
        /// <param name="mainRecipeId"></param>
        /// <param name="prodType"></param>
        /// <param name="recipeVer"></param>
        /// <param name="remark"></param> 
        /// <param name="uploadEqpId"></param> 
        /// <param name="prodId"></param>
        /// <param name="procPkgId"></param>
        /// <param name="UserId"></param>
        /// <returns></returns>
        public Dictionary<string, object> RecipeSettingLockAction(string recipeState, string modelId, string eqpId, string recipeId, string mainRecipeId,
            string prodType, string recipeVer, string remark, string uploadEqpId, string prodId, string procPkgId, string UserId)   //RECIPEView reciprView
        {
            Dictionary<string, object> dic = InitDic();
            try
            {
                if (!"Y".Equals(recipeState))
                {
                    dic["IsOk"] = false;
                    dic["Msg"] = "当前状态不符合,无法锁定！";
                    return dic;
                }

                string lastPpidTip = "";
                if (eqpId == "ALL" && CommonConst.ModelList.Contains(modelId))
                {
                    List<RecipeDraft> recipeDrafts = GetNewestRecipeDraft(new RecipeDraft()
                    {
                        RECIPE_ID = recipeId,
                        MODEL_ID = modelId,
                        EQP_ID = eqpId,
                        PROD_TYPE = prodType
                    });
                    if (recipeDrafts.Count > 0)
                    {
                        int maxVer = TryParse(recipeVer);
                        int currVer = TryParse(recipeDrafts[0].RECIPE_VER);
                        if (maxVer <= currVer)
                        {
                            lastPpidTip = "最新版本母程序不可以锁定，锁定会影响《配方上传》功能！！！";
                            dic["IsOk"] = true;
                            dic["Msg"] = lastPpidTip;
                            return dic;
                        }
                    }
                }
                if (string.IsNullOrWhiteSpace(remark))
                {
                    dic["IsOk"] = false;
                    dic["Msg"] = "请填写锁定原因！";
                    return dic;
                }
                RecipeDraft recipeDraft = new RecipeDraft();
                recipeDraft.RECIPE_ID = recipeId;
                recipeDraft.RECIPE_STATE = recipeState;
                recipeDraft.UPDATE_USER = UserId;
                recipeDraft.REMARK = remark;
                recipeDraft.RECIPE_VER = recipeVer;
                recipeDraft.EQP_ID = eqpId;
                recipeDraft.MODEL_ID = modelId;
                recipeDraft.PROD_TYPE = prodType;
                recipeDraft.UPLOAD_EQP_ID = uploadEqpId;
                recipeDraft.MAIN_RECIPE_ID = mainRecipeId;

                bool isByEqp = CommonConst.ModelList.Contains(recipeDraft.MODEL_ID);
                string time_key = TimeUtil.GetNowDateTime_20();
                bool result = BatchInsertRecipeLock(recipeDraft, isByEqp, "N", recipeVer, time_key, DateTime.Now);
                if (result)
                {
                    dic["IsOk"] = true;
                    dic["Msg"] = "锁定成功！";
                }
                else
                {
                    dic["IsOk"] = false;
                    dic["Msg"] = "当前状态不符合,无法锁定！";
                }
            }
            catch (Exception ex)
            {
                dic["IsOk"] = false;
                dic["Msg"] = ex.Message;
            }
            return dic;
        }

        /// <summary>
        /// TryParse
        /// </summary>
        /// <param name="num"></param>
        /// <returns></returns>
        public int TryParse(string num)
        {
           _=int.TryParse(num, out int number);
            return number;
        }

        /// <summary>
        /// GetWEBQueryData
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
        /// GetWEBQueryDataByPage
        /// </summary>
        /// <param name="queryId"></param>
        /// <param name="ver"></param>
        /// <param name="Page"></param>
        /// <param name="Size"></param>
        /// <param name="vtPar"></param>
        /// <returns></returns>
        public DataTable GetWEBQueryDataByPage(string queryId, string ver, int Page, int Size, params ValueTuple<string, object>[] vtPar)
        {
            return _dataCenter.QueryDataTableByPage(queryId, ver, Page, Size, vtPar);
        }

        /// <summary>
        /// GetWEBQueryDataByPageAndTotalCount
        /// </summary>
        /// <param name="queryId"></param>
        /// <param name="ver"></param>
        /// <param name="Page"></param>
        /// <param name="Size"></param>
        /// <param name="vtPar"></param>
        /// <returns></returns>
        public Dictionary<string, object> GetWEBQueryDataByPageAndTotalCount(string queryId, string ver, int Page, int Size, params ValueTuple<string, object>[] vtPar)
        {
            var res = _dataCenter.QueryDataTableByPageAndTotalCount(queryId, ver, Page, Size, vtPar);
            Dictionary<string, object> dic = new Dictionary<string, object>();
            if (res != null)
            {
                dic.Add("SUM", res.SUM);
                dic.Add("DATA_TABLE", res.DATA_TABLE);
            }
            return dic;
        }

        /// <summary>
        /// IsExistsWEBQueryData
        /// </summary>
        /// <param name="queryId"></param>
        /// <param name="ver"></param>
        /// <param name="vtPar"></param>
        /// <returns></returns>
        public bool IsExistsWEBQueryData(string queryId, string ver, params ValueTuple<string, object>[] vtPar)
        {
            return _dataCenter.QueryDataTable(queryId, ver, vtPar).Rows.Count > 0;
        }

        /// <summary>
        /// GetWEBQueryDataScalar
        /// </summary>
        /// <param name="queryId"></param>
        /// <param name="ver"></param>
        /// <param name="vtPar"></param>
        /// <returns></returns>
        public string GetWEBQueryDataScalar(string queryId, string ver, params ValueTuple<string, object>[] vtPar)
        {
            return _dataCenter.QueryExecuteScalar<string>(queryId, ver, vtPar);
        }

        /// <summary>
        /// QueryExecute
        /// </summary>
        /// <param name="queryId"></param>
        /// <param name="ver"></param>
        /// <param name="msg"></param>
        /// <param name="vtPar"></param>
        /// <returns></returns>
        public bool QueryExecute(string queryId, string ver, ref string msg, params ValueTuple<string, object>[] vtPar)
        {
            return _dataCenter.QueryExecuteS(queryId, ver, out msg, vtPar);
        }

        /// <summary>
        /// Save
        /// </summary>
        /// <param name="eapEnumdef"></param>
        /// <returns></returns>
        public int Save(EapEnumdef eapEnumdef)
        {
            Dictionary<string, object> dicContent = new Dictionary<string, object>();
            dicContent.Add("DEFAULT_FLAG", eapEnumdef.DEFAULT_FLAG);
            dicContent.Add("ENUM_VAL_DESC", eapEnumdef.ENUM_VAL_DESC);
            //代码审查需要，修改后未测试
            int result = TntExtend.ExecuteUpdate(_settings.ConnStr.DataBase.Key, "EAP_ENUMDEF", dicContent, ("ENUM_ID", eapEnumdef.ENUM_ID), ("ENUM_VAL", eapEnumdef.ENUM_VAL));
            return result;
        }

        /// <summary>
        /// ByModel,,更新recipe审批信息
        /// </summary>
        /// <param name="msg"></param>
        /// <param name="param"></param>
        /// <param name="timeKey"></param>
        /// <param name="userId"></param>
        /// <returns></returns>
        public bool ApproveRecipeByModel(ref string msg, ViewRecipeDraftV param, string timeKey, string userId)
        {
            //查询当前recipe版本RECIPE_DRFATE(原始数据)
            RecipeDraft recipeDrft = GetRecipeDraftAndPPbodyList(("RECIPE_ID", param.RECIPE_ID)
                                                        , ("RECIPE_STATE", param.RECIPE_STATE)
                                                        , ("MODEL_ID", param.MODEL_ID)
                                                        , ("EQP_ID", param.EQP_ID)
                                                        , ("PROD_TYPE", param.PROD_TYPE)
                                                        , ("RECIPE_VER", param.RECIPE_VER)).FirstOrDefault();
            if (recipeDrft == null)
            {
                return false;
            }

            DateTime dateTime = timeKey == null ? TimeUtil.GetNowDateTime_DateTime() : DateTime.ParseExact(timeKey, "yyyyMMddHHmmssfff", CultureInfo.InvariantCulture);
            Recipe newRecipe = TransformRecipeDraft2Recipe(recipeDrft);
            newRecipe.RECIPE_STATE = param.NEW_RECIPE_STATE;
            newRecipe.UPDATE_USER = userId;
            newRecipe.UPDATE_TIME = dateTime;

            //更新RECIPE_DRAFT
            Dictionary<string, object> updateParam = new Dictionary<string, object>();
            updateParam.Add("RECIPE_STATE", param.NEW_RECIPE_STATE);
            updateParam.Add("BYOFF_APPROVE_USER", param.BYOFF_APPROVE_USER == null ? "" : param.BYOFF_APPROVE_USER);
            if (!string.IsNullOrWhiteSpace(param.BYOFF_APPROVE_USER))
                updateParam.Add("BYOFF_APPROVE_TIME", param.BYOFF_APPROVE_TIME == null ? dateTime : param.BYOFF_APPROVE_TIME);
            updateParam.Add("F_APPROVE_USER", param.F_APPROVE_USER == null ? "" : param.F_APPROVE_USER);
            if (!string.IsNullOrWhiteSpace(param.F_APPROVE_USER))
                updateParam.Add("F_APPROVE_TIME", param.F_APPROVE_TIME == null ? dateTime : param.F_APPROVE_TIME);
            updateParam.Add("F_APPROVE_DESC", param.F_APPROVE_DESC == null ? "" : param.F_APPROVE_DESC);
            updateParam.Add("S_APPROVE_USER", param.S_APPROVE_USER == null ? "" : param.S_APPROVE_USER);
            if (!string.IsNullOrWhiteSpace(param.F_APPROVE_USER))
                updateParam.Add("S_APPROVE_TIME", param.S_APPROVE_TIME == null ? dateTime : param.S_APPROVE_TIME);
            updateParam.Add("S_APPROVE_DESC", param.S_APPROVE_DESC == null ? "" : param.S_APPROVE_DESC);
            updateParam.Add("T_APPROVE_USER", param.T_APPROVE_USER == null ? "" : param.T_APPROVE_USER);
            if (!string.IsNullOrWhiteSpace(param.F_APPROVE_USER))
                updateParam.Add("T_APPROVE_TIME", param.T_APPROVE_TIME == null ? dateTime : param.T_APPROVE_TIME);
            updateParam.Add("T_APPROVE_DESC", param.T_APPROVE_DESC == null ? "" : param.T_APPROVE_DESC);
            updateParam.Add("UPDATE_USER", userId);
            updateParam.Add("UPDATE_TIME", dateTime);

            TransactionHelper transHelper = new TransactionHelper();

            List<(string, object)> vWhere = new List<(string, object)>();
            vWhere.Add(("RECIPE_ID", param.RECIPE_ID));
            vWhere.Add(("MODEL_ID", param.MODEL_ID));
            vWhere.Add(("EQP_ID", param.EQP_ID));
            vWhere.Add(("PROD_TYPE", param.PROD_TYPE));
            vWhere.Add(("RECIPE_VER", param.RECIPE_VER));

            var sql = tnt.GetBean(_settings.ConnStr.DataBase.Key).GetSpliceUpdateSql("RECIPE_DRAFT", updateParam, TntUtility.getEqualPar(vWhere.ToArray()));
            var parms = updateParam.Select(a => ValueTuple.Create(a.Key, a.Value)).Concat(vWhere.Select(b => ValueTuple.Create(b.Item1, b.Item2))).ToArray();
            transHelper.AddSqlTrans(_settings.ConnStr.DataBase.Key, sql, parms);


            //注意 _settings.ConnStr.DataBase.Key 与实体类 上备注的DataBase 是同名的
            RecipeHist hist = new RecipeHist()
            {
                GUID = Guid.NewGuid().ToString(),
                TIME_KEY = timeKey,
                RECIPE_ID = recipeDrft.RECIPE_ID,
                EQP_ID = recipeDrft.EQP_ID,
                MODEL_ID = recipeDrft.MODEL_ID,
                PROD_TYPE = recipeDrft.PROD_TYPE,
                RECIPE_VER = recipeDrft.RECIPE_VER,
                PROD_ID = recipeDrft.PROD_ID == null ? "" : recipeDrft.PROD_ID,
                PROC_PKG_ID = recipeDrft.PROC_PKG_ID == null ? "" : recipeDrft.PROC_PKG_ID,
                UPLOAD_EQP_ID = recipeDrft.UPLOAD_EQP_ID,
                RECIPE_STATE = param.NEW_RECIPE_STATE,//插入新的审核状态
                UPDATE_USER = userId,
                EVENT_NAME = param.EVENT_NAME,
                EVENT_TIME = dateTime
            };

            transHelper.AddInsertTrans<RecipeHist>(hist);


            if ("Y".Equals(param.NEW_RECIPE_STATE))
            {
                //非审核完成不需要更新RECIPE表
                ////删除原有RECIPE表中的数据
                List<(string, object)> delWhere = new List<(string, object)>();
                delWhere.Add(("RECIPE_ID", recipeDrft.RECIPE_ID));
                delWhere.Add(("MODEL_ID", recipeDrft.MODEL_ID));
                delWhere.Add(("EQP_ID", recipeDrft.EQP_ID));
                delWhere.Add(("PROD_TYPE", recipeDrft.PROD_TYPE));//因主键不全，没有用实体方式删除

                sql = tnt.GetBean(_settings.ConnStr.DataBase.Key).GetSpliceDeleteSql("RECIPE", TntUtility.getEqualPar(delWhere.ToArray()));
                transHelper.AddSqlTrans(_settings.ConnStr.DataBase.Key, sql, delWhere.ToArray());

                ////插入RECIPE表
                Recipe recipe = new Recipe()
                {
                    RECIPE_ID = newRecipe.RECIPE_ID,
                    EQP_ID = newRecipe.EQP_ID,
                    MODEL_ID = newRecipe.MODEL_ID,
                    PROD_TYPE = newRecipe.PROD_TYPE,
                    RECIPE_VER = newRecipe.RECIPE_VER,
                    PROD_ID = newRecipe.PROD_ID == null ? "" : newRecipe.PROD_ID,
                    PROC_PKG_ID = newRecipe.PROC_PKG_ID == null ? "" : newRecipe.PROC_PKG_ID,
                    UPLOAD_EQP_ID = newRecipe.UPLOAD_EQP_ID,
                    RECIPE_STATE = newRecipe.RECIPE_STATE,// RECIPE_DATA,= newRecipe.RECIPE_DATA == null ? "" : newRecipe.RECIPE_DATA
                    UPDATE_USER = userId,
                    UPDATE_TIME = dateTime,
                    REMARK = param.REMARK == null ? "" : param.REMARK,
                    MAIN_RECIPE_ID = recipeDrft.RECIPE_ID//新加的 我不确定MAIN_RECIPE_ID 与 RECIPE_ID之间的关系
                };
                transHelper.AddInsertTrans<Recipe>(recipe);


                //修改001版本母程序时，将相关联001子程序也审批掉，需要上传母程序时的机台号
                //if (CommonConst.ModelList.Contains(param.MODEL_ID))
                //{ //
                //    if ("001".Equals(param.RECIPE_VER))
                //    {//
                //        //母程序审核完成子程序也审核完成
                //        //修改原始数据

                //        //param.EQP_ID = param.UPLOAD_EQP_ID
                //        param.RECIPE_STATE = "A"
                //        this.ApproveSonRecipeByEqp(transHelper,param, timeKey, userId))
                //    }//
                //}//

            }
            int count = transHelper.RunTransaction();
            if (count > 0)
            {
                return true;
            }
            return false;

        }

        /// <summary>
        /// 更新ByOff信息
        /// </summary>
        /// <param name="param"></param>
        /// <param name="userId"></param>
        private void UpdateByOffInfo(ByOffDto param,string userId)
        {
            //更新RECIPE_DRAFT
            Dictionary<string, object> updateParam = new Dictionary<string, object>();
            updateParam.Add("BYOFF_APPROVE_USER", userId);
                updateParam.Add("BYOFF_APPROVE_TIME", DateTime.Now);
            List<(string, object)> vWhere = new List<(string, object)>();
            vWhere.Add(("RECIPE_ID", param.RECIPE_ID));
            vWhere.Add(("MODEL_ID", param.MODEL_ID));
            vWhere.Add(("EQP_ID", param.EQP_ID));
            vWhere.Add(("PROD_TYPE", param.PROD_TYPE));
            vWhere.Add(("RECIPE_VER", param.RECIPE_VER));

            var sql = tnt.GetBean(_settings.ConnStr.DataBase.Key).GetSpliceUpdateSql("RECIPE_DRAFT", updateParam, TntUtility.getEqualPar(vWhere.ToArray()));
            var parms = updateParam.Select(a => ValueTuple.Create(a.Key, a.Value)).Concat(vWhere.Select(b => ValueTuple.Create(b.Item1, b.Item2))).ToArray();
            tnt.Execute(_settings.ConnStr.DataBase.Key, sql, parms);
        }

        /// <summary>
        /// 上传byoff文件
        /// </summary>
        /// <param name="input"></param>
        /// <param name="userId"></param>
        /// <returns></returns>
        public (bool flag,string msg) FtpUploadFile(ByoffInputDto input,string userId)
        {
            string uploadPic;
            try
            {
                var ftpCfg = tnt.Select<Models.FtpConfig>(("FTP_ID", "BY_OFF")).FirstOrDefault();

                if (ftpCfg == null)
                {
                    uploadPic = "BY_OFF对应的FTP配置不存在，请先配置再维护";
                    return (false, uploadPic);
                }
                string ip = ftpCfg.IP;
                string byoffPath = ftpCfg.PATH;
                string user = ftpCfg.USER_NAME;
                string password = ftpCfg.PASSWORD;
                string port = ftpCfg.PORT;
                FluentFtpHelper ftpHelper = new FluentFtpHelper(ip, int.Parse(port), user, password);

                if (input.UpFile==null)
                {
                    uploadPic = "缺少上传的图片！";
                    return (false, uploadPic);
                }
                ftpHelper.Connect();
                if (!ftpHelper.isConnected())
                {
                    uploadPic = "远程连接失败！";
                    return (false, uploadPic);
                }

                var upFilePath = getUpFilePath(byoffPath, input);
                if (!ftpHelper.IsDirExists(upFilePath))
                    ftpHelper.MakeDir(upFilePath);
                var flag = false;
                var fileName = TimeUtil.GetNowDateTime_20() + Path.GetExtension(input.UpFile.FileName);
                using (var upFileStream = input.UpFile.OpenReadStream())
                {
                    flag = ftpHelper.UploadFileFromStream(upFileStream, fileName, upFilePath);
                }
                if (flag)
                {
                    UpdateByOffInfo(input, userId);
                    return (true, fileName);
                }
                uploadPic = ("图片上传失败");
                

            }
            catch (Exception ex)
            {
                uploadPic = ex.Message;
            }
            return (false, uploadPic);
        }

        /// <summary>
        /// 获取上传路径
        /// </summary>
        /// <param name="byoffPath"></param>
        /// <param name="input"></param>
        /// <returns></returns>
        private string getUpFilePath(string byoffPath, ByOffDto input)
        {
            return Path.Combine(byoffPath, input.MODEL_ID, input.EQP_ID, input.RECIPE_ID, input.RECIPE_VER, input.PROD_TYPE);
        }

        /// <summary>
        /// 获取配方对应的ByOff文件
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public Dictionary<string, object> GetByOffFiles(ByOffDto input)
        {
            Dictionary<string, object> dic = new Dictionary<string, object>
                        {
                            { "Pics",null},
                            { "IsOk", false },
                            { "Msg", "" }
            };
            try
            {
               var ftpCfg = tnt.Select<Models.FtpConfig>(("FTP_ID", "BY_OFF")).FirstOrDefault();
                if (ftpCfg == null)
                {
                    dic["IsOk"] = false;
                    dic["Msg"] = "BY_OFF对应的FTP配置不存在，请先配置再维护";
                    return dic;
                }
                string ip = ftpCfg.IP;
                string byoffPath = ftpCfg.PATH;
                string user = ftpCfg.USER_NAME;
                string password = ftpCfg.PASSWORD;
                string port = ftpCfg.PORT;
                
                FluentFtpHelper ftpHelper = new FluentFtpHelper(ip, int.Parse(port), user, password);
                ftpHelper.Connect();
                if (ftpHelper.isConnected())
                {
                    var filePaths = ftpHelper.ListDirectory(getUpFilePath(byoffPath,input));
                    var byOffPics = new List<ByOffFileDto>();
                    filePaths.ForEach(p =>
                    {
                        using (var fileMs = ftpHelper.DownloadFileToStream(p)) {
                            var fileExtension = Path.GetExtension(p);
                            var fileDto = new ByOffFileDto
                            {
                                FileName = Path.GetFileName(p)
                            };
                            if (fileExtension == ".png" || fileExtension == ".jpg")
                            {
                                byte[] arr = new byte[fileMs.Length];
                                fileMs.Position = 0;
                                fileMs.Read(arr, 0, (int)fileMs.Length);
                                fileDto.PicBase64Str = Convert.ToBase64String(arr);
                            }
                            byOffPics.Add(fileDto);
                        }  
                    });
                    dic["Pics"] = byOffPics;
                    dic["IsOk"] = true;
                    return dic;
                }
            }
            catch (Exception ex)
            {
                dic["Msg"] = ex.Message;
            }
            return dic;
        }

        /// <summary>
        /// 删除配方对应的ByOff文件
        /// </summary>
        /// <param name="input"></param>
        /// <param name="userId"></param>
        /// <returns></returns>
        public Dictionary<string, object> DelByOffFile(DelByOffDto input,string userId)
        {
            Dictionary<string, object> dic = new Dictionary<string, object>
                        {
                            { "Pics",null},
                            { "IsOk", false },
                            { "Msg", "" }
            };
            try
            {
                var ftpCfg = tnt.Select<Models.FtpConfig>(("FTP_ID", "BY_OFF")).FirstOrDefault();
                if (ftpCfg == null)
                {
                    dic["IsOk"] = false;
                    dic["Msg"] = "BY_OFF对应的FTP配置不存在，请先配置再维护";
                    return dic;
                }
                string ip = ftpCfg.IP;
                string byoffPath = ftpCfg.PATH;
                string user = ftpCfg.USER_NAME;
                string password = ftpCfg.PASSWORD;
                string port = ftpCfg.PORT;

                FluentFtpHelper ftpHelper = new FluentFtpHelper(ip, int.Parse(port), user, password);
                ftpHelper.Connect();
                if (ftpHelper.isConnected())
                {

                    ftpHelper.DeleteFile(Path.Combine(getUpFilePath(byoffPath, input), input.FileName),out var replyMsg);

                    if (string.IsNullOrWhiteSpace(replyMsg))
                    {
                        UpdateByOffInfo(input, userId);
                        dic["IsOk"] = true;
                    }
                    else
                    {
                        dic["IsOk"] = false;
                    }
                    dic["Msg"] = replyMsg;
                    return dic;
                }
            }
            catch (Exception ex)
            {
                dic["Msg"] = ex.Message;
            }
            return dic;
        }

        /// <summary>
        /// 下载配方对应的ByOff文件
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public (string errMsg,byte[] data) DownLoadByOffFile(DelByOffDto input)
        {
            var errMsg = string.Empty;
            try
            {
                var ftpCfg = tnt.Select<Models.FtpConfig>(("FTP_ID", "BY_OFF")).FirstOrDefault();
                if (ftpCfg == null)
                {
                    errMsg = "BY_OFF对应的FTP配置不存在，请先配置再维护";
                }
                string ip = ftpCfg.IP;
                string byoffPath = ftpCfg.PATH;
                string user = ftpCfg.USER_NAME;
                string password = ftpCfg.PASSWORD;
                string port = ftpCfg.PORT;

                FluentFtpHelper ftpHelper = new FluentFtpHelper(ip, int.Parse(port), user, password);
                ftpHelper.Connect();
                if (ftpHelper.isConnected())
                {
                    ftpHelper.DownloadFileBytes(Path.Combine(getUpFilePath(byoffPath, input), input.FileName), out var data, out var replyMsg);
                    return (replyMsg,data);
                }
            }
            catch (Exception ex)
            {
                errMsg= ex.Message;
            }
            return (errMsg, null);
        }

        /// <summary>
        /// 前道的程序审核功能
        /// </summary>
        /// <param name="msg"></param>
        /// <param name="param"></param>
        /// <param name="timeKey"></param>
        /// <param name="userId"></param>
        /// <returns></returns>
        public bool ApproveRecipeByModelFab(ref string msg, ViewRecipeDraftV param, string timeKey, string userId)
        {

            //修改001版本母程序时，将相关联001子程序也审批掉，需要上传母程序时的机台号

            //查询当前recipe版本RECIPE_DRFATE(原始数据)
            List<RecipeDraft> recipeDrfts = GetRecipeDraftAndPPbodyList(("RECIPE_ID", param.RECIPE_ID)     //  RECIPE_ID 为前台传的 MAIN_RECIPE_ID
                                                        , ("RECIPE_STATE", param.RECIPE_STATE)
                                                        , ("MODEL_ID", param.MODEL_ID)
                                                        , ("EQP_ID", param.EQP_ID)
                                                        , ("PROD_TYPE", param.PROD_TYPE)
                                                        , ("RECIPE_VER", param.RECIPE_VER));
            RecipeDraft recipeDrft;

            if (recipeDrfts.Count <= 0)
            {
                msg = "待审核RECIPE未找到相关数据";
                return false;
            }
            else
            {
                recipeDrft = recipeDrfts[0];

                if (recipeDrft == null)
                {
                    msg = "待审核RECIPE未找到相关数据";
                    return false;
                }
            }
            timeKey = TimeUtil.GetNowDateTime_20();
            var dateTime = DateTime.Now;
            //string GUID = Guid.NewGuid().ToString()
            Recipe newRecipe = TransformRecipeDraft2Recipe(recipeDrft);
            newRecipe.RECIPE_STATE = param.NEW_RECIPE_STATE;
            newRecipe.UPDATE_USER = userId;
            newRecipe.UPDATE_TIME = dateTime;

            recipeDrft.RECIPE_STATE = param.NEW_RECIPE_STATE;
            var strDataTime = dateTime.ToString("yyyy-MM-dd HH:mm:ss:fff");
            //更新RECIPE_DRAFT
            //Dictionary<string, object> updateParam = new Dictionary<string, object>()

            TransactionHelper transactionHelper = new TransactionHelper();
            if ("Y".Equals(param.NEW_RECIPE_STATE))
            {
                var strUpdate = $@"UPDATE RECIPE_DRAFT SET UPDATE_USER = '{userId}', RECIPE_STATE = '{param.NEW_RECIPE_STATE}', UPDATE_TIME = '{strDataTime}'" +
                    $@" WHERE MAIN_RECIPE_ID = '{recipeDrft.RECIPE_ID}' AND EQP_ID = '{recipeDrft.EQP_ID}' AND RECIPE_VER = '{recipeDrft.RECIPE_VER}' AND PROD_TYPE = '{recipeDrft.PROD_TYPE}'";
                transactionHelper.AddSqlTrans(_settings.ConnStr.DataBase.Key, strUpdate);

                var strInsertRecipe = $@"INSERT INTO RECIPE([RECIPE_ID], [EQP_ID], [MODEL_ID], [PROD_TYPE], [PROD_ID], [PROC_PKG_ID], [UPLOAD_EQP_ID], [RECIPE_DATA], [RECIPE_VER], [RECIPE_STATE], [UPDATE_USER], [UPDATE_TIME], [REMARK], [CUST_ID], [MAIN_RECIPE_ID], [LOGICAL_ID], [PHYSICAL_ID], [SEQUENCE], [PRIORITY], [UPPER_RECIPE_ID], [CHAMBER_ID], [IS_SEQUENCE])" +
                    $@" SELECT [RECIPE_ID], [EQP_ID], [MODEL_ID], [PROD_TYPE], [PROD_ID], [PROD_PKG_ID], [UPLOAD_EQP_ID], [RECIPE_DATA], [RECIPE_VER], [RECIPE_STATE], '{userId}', '{strDataTime}', [REMARK], [CUST_ID], [MAIN_RECIPE_ID], [LOGICAL_ID], [PHYSICAL_ID], [SEQUENCE], [PRIORITY], [UPPER_RECIPE_ID], [CHAMBER_ID], [IS_SEQUENCE] " +
                    $@" FROM RECIPE_DRAFT " +
                    $@" WHERE MAIN_RECIPE_ID = '{recipeDrft.RECIPE_ID}' AND EQP_ID = '{recipeDrft.EQP_ID}' AND RECIPE_VER = '{recipeDrft.RECIPE_VER}' AND PROD_TYPE = '{recipeDrft.PROD_TYPE}'";
                transactionHelper.AddSqlTrans(_settings.ConnStr.DataBase.Key, strInsertRecipe);

                var strInsertHist = $@"INSERT INTO RECIPE_HIST([TIME_KEY], [RECIPE_ID], [EQP_ID], [MODEL_ID], [PROD_TYPE], [RECIPE_VER], [PROD_ID], [PROC_PKG_ID], [UPLOAD_EQP_ID], [RECIPE_DATA], [RECIPE_STATE], [UPDATE_USER], [EVENT_NAME], [EVENT_TIME], [EVENT_DESC], [CUST_ID], [PRIORITY], [IS_SEQUENCE], [CHAMBER_ID], [MAIN_RECIPE_ID], [UPPER_RECIPE_ID], [SEQUENCE], [PHYSICAL_ID], [LOGICAL_ID]) " +
                    $@" SELECT '{timeKey}', [RECIPE_ID], [EQP_ID], [MODEL_ID], [PROD_TYPE], [RECIPE_VER], [PROD_ID], [PROD_PKG_ID], [UPLOAD_EQP_ID], [RECIPE_DATA], [RECIPE_STATE], [UPDATE_USER], '{CommonConst.EVENT_NAME.ApproveRecipe}', '{strDataTime}', '', [CUST_ID], [PRIORITY], [IS_SEQUENCE], [CHAMBER_ID], [MAIN_RECIPE_ID], [UPPER_RECIPE_ID], [SEQUENCE], [PHYSICAL_ID], [LOGICAL_ID]" +
                    $@" FROM RECIPE_DRAFT " +
                    $@" WHERE MAIN_RECIPE_ID = '{recipeDrft.RECIPE_ID}' AND EQP_ID = '{recipeDrft.EQP_ID}' AND RECIPE_VER = '{recipeDrft.RECIPE_VER}' AND PROD_TYPE = '{recipeDrft.PROD_TYPE}'";
                transactionHelper.AddSqlTrans(_settings.ConnStr.DataBase.Key, strInsertHist);

                var strUpdateParaDraft = $@"UPDATE RECIPE_GOLDEN_BODY_PARA_DRAFT " +
                    $@" SET EVENT_TIME = '{strDataTime}', EVENT_NAME = '{param.EVENT_NAME}' " +
                    $@" WHERE MAIN_RECIPE_ID = '{recipeDrft.RECIPE_ID}' AND EQP_ID = '{recipeDrft.EQP_ID}' AND RECIPE_VER = '{recipeDrft.RECIPE_VER}'";
                transactionHelper.AddSqlTrans(_settings.ConnStr.DataBase.Key, strUpdateParaDraft);

                var strInsertRecipePara = $@"INSERT INTO RECIPE_GOLDEN_BODY_PARA([RECIPE_ID], [EQP_ID], [PARA_ID], [CCODE], [PARA_NAME], [PARA_TYPE], [PARA_UNITS], [PARA_VALUE], [EVENT_NAME], [EVENT_TIME], [RECIPE_VER], [PARA_INDEX], [MAIN_RECIPE_ID])" +
                    $@" SELECT [RECIPE_ID], [EQP_ID], [PARA_ID], [CCODE], [PARA_NAME], [PARA_TYPE], [PARA_UNITS], [PARA_VALUE], '{param.EVENT_NAME}', '{strDataTime}', [RECIPE_VER], [PARA_INDEX], [MAIN_RECIPE_ID]" +
                    $@" FROM RECIPE_GOLDEN_BODY_PARA_DRAFT" +
                    $@" WHERE MAIN_RECIPE_ID = '{recipeDrft.RECIPE_ID}' AND EQP_ID = '{recipeDrft.EQP_ID}' AND RECIPE_VER = '{recipeDrft.RECIPE_VER}'";
                transactionHelper.AddSqlTrans(_settings.ConnStr.DataBase.Key, strInsertRecipePara);

                var strInsertRecipeParaHist = $@"INSERT INTO RECIPE_GOLDEN_BODY_PARA_HIST ([RECIPE_ID], [EQP_ID], [PARA_ID], [CCODE], [PARA_NAME], [PARA_TYPE], [PARA_UNITS], [PARA_VALUE], [EVENT_NAME], [EVENT_TIME], [TIME_KEY], [RECIPE_VER], [PARA_INDEX], [MAIN_RECIPE_ID])" +
                    $@" SELECT [RECIPE_ID], [EQP_ID], [PARA_ID], [CCODE], [PARA_NAME], [PARA_TYPE], [PARA_UNITS], [PARA_VALUE], '{param.EVENT_NAME}', '{strDataTime}', '{timeKey}', [RECIPE_VER], [PARA_INDEX], [MAIN_RECIPE_ID]" +
                    $@" FROM RECIPE_GOLDEN_BODY_PARA_DRAFT" +
                    $@" WHERE MAIN_RECIPE_ID = '{recipeDrft.RECIPE_ID}' AND EQP_ID = '{recipeDrft.EQP_ID}' AND RECIPE_VER = '{recipeDrft.RECIPE_VER}'";
                transactionHelper.AddSqlTrans(_settings.ConnStr.DataBase.Key, strInsertRecipeParaHist);
            }

            if (transactionHelper.RunTransaction() > 0)
            {
                return true;
            }
            msg = "审核失败";
            return false;
        }

        /// <summary>
        /// ByEqp,,更新recipe审批信息
        /// </summary>
        /// <param name="transHelper"></param>
        /// <param name="param"></param>
        /// <param name="timeKey"></param>
        /// <param name="userId"></param>
        /// <returns></returns>
        public void ApproveSonRecipeByEqp(TransactionHelper transHelper, ViewRecipeDraftV param, string timeKey, string userId)
        {
            //查询当前recipe版本RECIPE_DRFATE(原始数据)
            RecipeDraft recipeDrft = GetRecipeDraftAndPPbodyList(("RECIPE_ID", param.RECIPE_ID)
                                                        , ("RECIPE_STATE", param.RECIPE_STATE)
                                                        , ("MODEL_ID", param.MODEL_ID)
                                                        , ("EQP_ID", param.EQP_ID)
                                                        , ("PROD_TYPE", param.PROD_TYPE)
                                                        , ("RECIPE_VER", param.RECIPE_VER))?[0];
            if (recipeDrft == null)
            {
                return;
            }

            DateTime dateTime = timeKey == null ? TimeUtil.GetNowDateTime_DateTime() : DateTime.ParseExact(timeKey, "yyyyMMddHHmmssfff", CultureInfo.InvariantCulture);
            Recipe newRecipe = TransformRecipeDraft2Recipe(recipeDrft);
            newRecipe.RECIPE_STATE = param.NEW_RECIPE_STATE;
            newRecipe.UPDATE_USER = userId;
            newRecipe.UPDATE_TIME = dateTime;

            //更新RECIPE_DRAFT
            Dictionary<string, object> updateParam = new Dictionary<string, object>();
            updateParam.Add("RECIPE_STATE", param.NEW_RECIPE_STATE);
            updateParam.Add("BYOFF_APPROVE_USER", param.BYOFF_APPROVE_USER);
            if (!string.IsNullOrWhiteSpace(param.BYOFF_APPROVE_USER))
            {
                updateParam.Add("BYOFF_APPROVE_TIME", param.BYOFF_APPROVE_TIME == null ? dateTime : param.BYOFF_APPROVE_TIME);
            }
            updateParam.Add("F_APPROVE_USER", param.F_APPROVE_USER);
            if (!string.IsNullOrWhiteSpace(param.F_APPROVE_USER))
            {
                updateParam.Add("F_APPROVE_TIME", param.F_APPROVE_TIME == null ? dateTime : param.F_APPROVE_TIME);
            }
            updateParam.Add("F_APPROVE_DESC", param.F_APPROVE_DESC);
            updateParam.Add("S_APPROVE_USER", param.S_APPROVE_USER);
            if (!string.IsNullOrWhiteSpace(param.S_APPROVE_USER))
            {
                updateParam.Add("S_APPROVE_TIME", param.S_APPROVE_TIME == null ? dateTime : param.S_APPROVE_TIME);
            }
            updateParam.Add("S_APPROVE_DESC", param.S_APPROVE_DESC);
            updateParam.Add("T_APPROVE_USER", param.T_APPROVE_USER);
            if (!string.IsNullOrWhiteSpace(param.T_APPROVE_USER))
            {
                updateParam.Add("T_APPROVE_TIME", param.T_APPROVE_TIME == null ? dateTime : param.T_APPROVE_TIME);
            }
            updateParam.Add("T_APPROVE_DESC", param.T_APPROVE_DESC);
            updateParam.Add("UPDATE_USER", userId);
            updateParam.Add("UPDATE_TIME", dateTime);

            List<(string, object)> vWhere = new List<(string, object)>();
            vWhere.Add(("RECIPE_ID", param.RECIPE_ID));
            vWhere.Add(("MODEL_ID", param.MODEL_ID));
            vWhere.Add(("EQP_ID", param.EQP_ID));
            vWhere.Add(("PROD_TYPE", param.PROD_TYPE));
            vWhere.Add(("RECIPE_VER", param.RECIPE_VER));

            var sql = tnt.GetBean(_settings.ConnStr.DataBase.Key).GetSpliceUpdateSql("RECIPE_DRAFT", updateParam, TntUtility.getEqualPar(vWhere.ToArray()));
            var parms = updateParam.Select(a => ValueTuple.Create(a.Key, a.Value)).Concat(vWhere.Select(b => ValueTuple.Create(b.Item1, b.Item2))).ToArray();
            transHelper.AddSqlTrans(_settings.ConnStr.DataBase.Key, sql, parms);

            //将RECIPE_DRAFT记录到RECIPE_HIST中
            RecipeHist hist = new RecipeHist()
            {
                GUID = Guid.NewGuid().ToString(),
                TIME_KEY = timeKey,
                RECIPE_ID = recipeDrft.RECIPE_ID,
                EQP_ID = recipeDrft.EQP_ID,
                MODEL_ID = recipeDrft.MODEL_ID,
                PROD_TYPE = recipeDrft.PROD_TYPE,
                RECIPE_VER = recipeDrft.RECIPE_VER,
                PROD_ID = recipeDrft.PROD_ID == null ? "" : recipeDrft.PROD_ID,
                PROC_PKG_ID = recipeDrft.PROC_PKG_ID == null ? "" : recipeDrft.PROC_PKG_ID,
                UPLOAD_EQP_ID = recipeDrft.UPLOAD_EQP_ID,
                RECIPE_STATE = param.NEW_RECIPE_STATE,//插入新的审核状态
                UPDATE_USER = userId,
                EVENT_NAME = param.EVENT_NAME,
                EVENT_TIME = dateTime
            };

            transHelper.AddInsertTrans<RecipeHist>(hist);


            //非审核完成不需要更新RECIPE表
            ////删除原有RECIPE表中的数据
            List<(string, object)> delWhere = new List<(string, object)>();
            delWhere.Add(("RECIPE_ID", recipeDrft.RECIPE_ID));
            delWhere.Add(("MODEL_ID", recipeDrft.MODEL_ID));
            delWhere.Add(("EQP_ID", recipeDrft.EQP_ID));
            delWhere.Add(("PROD_TYPE", recipeDrft.PROD_TYPE));//因主键不全，没有用实体方式删除

            sql = tnt.GetBean(_settings.ConnStr.DataBase.Key).GetSpliceDeleteSql("RECIPE", TntUtility.getEqualPar(delWhere.ToArray()));
            transHelper.AddSqlTrans(_settings.ConnStr.DataBase.Key, sql, delWhere.ToArray());

            ////插入RECIPE表
            Recipe recipe = new Recipe()
            {
                RECIPE_ID = newRecipe.RECIPE_ID,
                EQP_ID = newRecipe.EQP_ID,
                MODEL_ID = newRecipe.MODEL_ID,
                PROD_TYPE = newRecipe.PROD_TYPE,
                RECIPE_VER = newRecipe.RECIPE_VER,
                PROD_ID = newRecipe.PROD_ID == null ? "" : newRecipe.PROD_ID,
                PROC_PKG_ID = newRecipe.PROC_PKG_ID == null ? "" : newRecipe.PROC_PKG_ID,
                UPLOAD_EQP_ID = newRecipe.UPLOAD_EQP_ID,
                RECIPE_STATE = newRecipe.RECIPE_STATE,
                RECIPE_DATA = newRecipe.RECIPE_DATA,
                UPDATE_USER = userId,
                UPDATE_TIME = dateTime,
                REMARK = param.REMARK == null ? "" : param.REMARK
            };
            transHelper.AddInsertTrans<Recipe>(recipe);

        }

        /// <summary>
        /// ByModel,,更新recipe审批信息
        /// </summary>
        /// <param name="msg"></param>
        /// <param name="param"></param>
        /// <param name="timeKey"></param>
        /// <param name="userId"></param>
        /// <returns></returns>
        public bool ApproveRecipeByOneStep(ref string msg, ViewRecipeDraftV param, string timeKey, string userId)
        {
            //查询当前recipe版本RECIPE_DRFATE(原始数据)
            RecipeDraft recipeDrft = GetRecipeDraftAndPPbodyList(("RECIPE_ID", param.RECIPE_ID)
                                                        , ("RECIPE_STATE", param.RECIPE_STATE)
                                                        , ("MODEL_ID", param.MODEL_ID)
                                                        , ("EQP_ID", param.EQP_ID)
                                                        , ("PROD_TYPE", param.PROD_TYPE)
                                                        , ("RECIPE_VER", param.RECIPE_VER))?[0];
            if (recipeDrft == null)
            {
                return false;
            }

            DateTime dateTime = timeKey == null ? TimeUtil.GetNowDateTime_DateTime() : DateTime.ParseExact(timeKey, "yyyyMMddHHmmssfff", CultureInfo.InvariantCulture);
            Recipe newRecipe = TransformRecipeDraft2Recipe(recipeDrft);
            newRecipe.RECIPE_STATE = param.NEW_RECIPE_STATE;
            newRecipe.UPDATE_USER = userId;
            newRecipe.UPDATE_TIME = dateTime;

            //更新RECIPE_DRAFT
            Dictionary<string, object> updateParam = new Dictionary<string, object>();
            updateParam.Add("RECIPE_STATE", param.NEW_RECIPE_STATE);
            updateParam.Add("BYOFF_APPROVE_USER", param.BYOFF_APPROVE_USER);
            updateParam.Add("BYOFF_APPROVE_TIME", param.BYOFF_APPROVE_TIME == null ? dateTime : param.BYOFF_APPROVE_TIME);
            updateParam.Add("F_APPROVE_USER", param.F_APPROVE_USER);
            updateParam.Add("F_APPROVE_TIME", param.BYOFF_APPROVE_TIME == null ? dateTime : param.BYOFF_APPROVE_TIME);
            updateParam.Add("F_APPROVE_DESC", param.F_APPROVE_DESC);
            updateParam.Add("S_APPROVE_USER", param.S_APPROVE_USER);
            updateParam.Add("S_APPROVE_TIME", param.BYOFF_APPROVE_TIME == null ? dateTime : param.BYOFF_APPROVE_TIME);
            updateParam.Add("S_APPROVE_DESC", param.S_APPROVE_DESC);
            updateParam.Add("T_APPROVE_USER", param.T_APPROVE_USER);
            updateParam.Add("T_APPROVE_TIME", param.BYOFF_APPROVE_TIME == null ? dateTime : param.BYOFF_APPROVE_TIME);
            updateParam.Add("T_APPROVE_DESC", param.T_APPROVE_DESC);
            updateParam.Add("UPDATE_USER", userId);
            updateParam.Add("UPDATE_TIME", dateTime);

            TransactionHelper transHelper = new TransactionHelper();

            List<(string, object)> vWhere = new List<(string, object)>();
            vWhere.Add(("RECIPE_ID", param.RECIPE_ID));
            vWhere.Add(("MODEL_ID", param.MODEL_ID));   //, ("RECIPE_STATE", param.RECIPE_STATE)//此处key重复，tnt赋值？
            vWhere.Add(("EQP_ID", param.EQP_ID));
            vWhere.Add(("PROD_TYPE", param.PROD_TYPE));
            vWhere.Add(("RECIPE_VER", param.RECIPE_VER));

            var sql = tnt.GetBean(_settings.ConnStr.DataBase.Key).GetSpliceUpdateSql("RECIPE_DRAFT", updateParam, TntUtility.getEqualPar(vWhere.ToArray()));
            var parms = updateParam.Select(a => ValueTuple.Create(a.Key, a.Value)).Concat(vWhere.Select(b => ValueTuple.Create(b.Item1, b.Item2))).ToArray();
            transHelper.AddSqlTrans(_settings.ConnStr.DataBase.Key, sql, parms);


            //将RECIPE_DRAFT记录到RECIPE_HIST中
            RecipeHist hist = new RecipeHist()
            {
                GUID = Guid.NewGuid().ToString(),
                TIME_KEY = timeKey,
                RECIPE_ID = recipeDrft.RECIPE_ID,
                EQP_ID = recipeDrft.EQP_ID,
                MODEL_ID = recipeDrft.MODEL_ID,
                PROD_TYPE = recipeDrft.PROD_TYPE,
                RECIPE_VER = recipeDrft.RECIPE_VER,
                PROD_ID = recipeDrft.PROD_ID == null ? "" : recipeDrft.PROD_ID,
                PROC_PKG_ID = recipeDrft.PROC_PKG_ID == null ? "" : recipeDrft.PROC_PKG_ID,
                UPLOAD_EQP_ID = recipeDrft.UPLOAD_EQP_ID,
                RECIPE_STATE = param.NEW_RECIPE_STATE,//插入新的审核状态
                UPDATE_USER = userId,
                EVENT_NAME = param.EVENT_NAME,
                EVENT_TIME = dateTime
            };

            transHelper.AddInsertTrans<RecipeHist>(hist);


            //非审核完成不需要更新RECIPE表
            ////删除原有RECIPE表中的数据
            List<(string, object)> delWhere = new List<(string, object)>();
            delWhere.Add(("RECIPE_ID", recipeDrft.RECIPE_ID));
            delWhere.Add(("MODEL_ID", recipeDrft.MODEL_ID));
            delWhere.Add(("EQP_ID", recipeDrft.EQP_ID));
            delWhere.Add(("PROD_TYPE", recipeDrft.PROD_TYPE));//因主键不全，没有用实体方式删除

            sql = tnt.GetBean(_settings.ConnStr.DataBase.Key).GetSpliceDeleteSql("RECIPE", TntUtility.getEqualPar(delWhere.ToArray()));
            transHelper.AddSqlTrans(_settings.ConnStr.DataBase.Key, sql, delWhere.ToArray());


            ////插入RECIPE表
            Recipe recipe = new Recipe()
            {
                RECIPE_ID = newRecipe.RECIPE_ID,
                EQP_ID = newRecipe.EQP_ID,
                MODEL_ID = newRecipe.MODEL_ID,
                PROD_TYPE = newRecipe.PROD_TYPE,
                RECIPE_VER = newRecipe.RECIPE_VER,
                PROD_ID = newRecipe.PROD_ID == null ? "" : newRecipe.PROD_ID,
                PROC_PKG_ID = newRecipe.PROC_PKG_ID == null ? "" : newRecipe.PROC_PKG_ID,
                UPLOAD_EQP_ID = newRecipe.UPLOAD_EQP_ID,
                RECIPE_STATE = newRecipe.RECIPE_STATE,
                RECIPE_DATA = newRecipe.RECIPE_DATA,
                UPDATE_USER = userId,
                UPDATE_TIME = dateTime,
                REMARK = param.EVENT_NAME
            };
            transHelper.AddInsertTrans<Recipe>(recipe);

            int count = transHelper.RunTransaction();
            if (count > 0)
            {
                return true;
            }
            return false;

        }

        /// <summary>
        /// ApproveRecipeByModelByTnt
        /// </summary>
        /// <param name="msg"></param>
        /// <param name="param"></param>
        /// <param name="timeKey"></param>
        /// <param name="userId"></param>
        /// <returns></returns>
        public bool ApproveRecipeByModelByTnt(ref string msg, ViewRecipeDraftV param, string timeKey, string userId)
        {
            //查询当前recipe版本RECIPE_DRFATE(原始数据)
            RecipeDraft recipeDrft = GetRecipeDraftAndPPbodyList(("RECIPE_ID", param.RECIPE_ID)
                                                        , ("RECIPE_STATE", param.RECIPE_STATE)
                                                        , ("MODEL_ID", param.MODEL_ID)
                                                        , ("EQP_ID", param.EQP_ID)
                                                        , ("PROD_TYPE", param.PROD_TYPE)
                                                        , ("RECIPE_VER", param.RECIPE_VER))?[0];
            if (recipeDrft == null)
            {
                return false;
            }
            DateTime dateTime = timeKey == null ? TimeUtil.GetNowDateTime_DateTime() : DateTime.ParseExact(timeKey, "yyyyMMddHHmmssfff", CultureInfo.InvariantCulture);
            Recipe newRecipe = TransformRecipeDraft2Recipe(recipeDrft);

            newRecipe.RECIPE_STATE = param.NEW_RECIPE_STATE;
            newRecipe.UPDATE_USER = userId;
            newRecipe.UPDATE_TIME = dateTime;

            //更新RECIPE_DRAFT
            //            SET RECIPE_STATE = @NEW_RECIPE_STATE,
            //BYOFF_APPROVE_USER = @BYOFF_APPROVE_USER,
            //BYOFF_APPROVE_TIME = GETDATE()
            TransactionHelper transHelper = new TransactionHelper();

            Dictionary<string, object> updateParam = new Dictionary<string, object>();
            updateParam.Add("RECIPE_STATE", param.NEW_RECIPE_STATE);
            updateParam.Add("BYOFF_APPROVE_USER", userId);
            updateParam.Add("BYOFF_APPROVE_TIME", dateTime);

            List<(string, object)> vWhere = new List<(string, object)>();
            vWhere.Add(("RECIPE_ID", param.RECIPE_ID));
            vWhere.Add(("MODEL_ID", param.MODEL_ID));   //, ("RECIPE_STATE", param.RECIPE_STATE)//此处key重复，tnt赋值？
            vWhere.Add(("EQP_ID", param.EQP_ID));
            vWhere.Add(("PROD_TYPE", param.PROD_TYPE));
            vWhere.Add(("RECIPE_VER", param.RECIPE_VER));

            var sql = tnt.GetBean(_settings.ConnStr.DataBase.Key).GetSpliceUpdateSql("RECIPE_DRAFT", updateParam, TntUtility.getEqualPar(vWhere.ToArray()));
            var parms = updateParam.Select(a => ValueTuple.Create(a.Key, a.Value)).Concat(vWhere.Select(b => ValueTuple.Create(b.Item1, b.Item2))).ToArray();
            transHelper.AddSqlTrans(_settings.ConnStr.DataBase.Key, sql, parms);

            //将RECIPE_DRAFT记录到RECIPE_HIST中
            RecipeHist hist = new RecipeHist()
            {
                GUID = Guid.NewGuid().ToString(),
                TIME_KEY = timeKey,
                RECIPE_ID = recipeDrft.RECIPE_ID,
                EQP_ID = recipeDrft.EQP_ID,
                MODEL_ID = recipeDrft.MODEL_ID,
                PROD_TYPE = recipeDrft.PROD_TYPE,
                RECIPE_VER = recipeDrft.RECIPE_VER,
                PROD_ID = recipeDrft.PROD_ID == null ? "" : recipeDrft.PROD_ID,
                PROC_PKG_ID = recipeDrft.PROC_PKG_ID == null ? "" : recipeDrft.PROC_PKG_ID,
                UPLOAD_EQP_ID = recipeDrft.UPLOAD_EQP_ID,
                RECIPE_STATE = param.NEW_RECIPE_STATE,//插入新的审核状态
                UPDATE_USER = userId,
                EVENT_NAME = param.EVENT_NAME,
                EVENT_TIME = dateTime
            };

            transHelper.AddInsertTrans<RecipeHist>(hist);

            ////删除原有RECIPE表中的数据
            List<(string, object)> delWhere = new List<(string, object)>();
            delWhere.Add(("RECIPE_ID", recipeDrft.RECIPE_ID));
            delWhere.Add(("MODEL_ID", recipeDrft.MODEL_ID));
            delWhere.Add(("EQP_ID", recipeDrft.EQP_ID));
            delWhere.Add(("PROD_TYPE", recipeDrft.PROD_TYPE));//因主键不全，没有用实体方式删除

            sql = tnt.GetBean(_settings.ConnStr.DataBase.Key).GetSpliceDeleteSql("RECIPE", TntUtility.getEqualPar(delWhere.ToArray()));
            transHelper.AddSqlTrans(_settings.ConnStr.DataBase.Key, sql, delWhere.ToArray());

            ////插入RECIPE表
            Recipe recipe = new Recipe()
            {
                RECIPE_ID = newRecipe.RECIPE_ID,
                EQP_ID = newRecipe.EQP_ID,
                MODEL_ID = newRecipe.MODEL_ID,
                PROD_TYPE = newRecipe.PROD_TYPE,
                RECIPE_VER = newRecipe.RECIPE_VER,
                PROD_ID = newRecipe.PROD_ID == null ? "" : newRecipe.PROD_ID,
                PROC_PKG_ID = newRecipe.PROC_PKG_ID == null ? "" : newRecipe.PROC_PKG_ID,
                UPLOAD_EQP_ID = newRecipe.UPLOAD_EQP_ID,
                RECIPE_STATE = newRecipe.RECIPE_STATE,
                RECIPE_DATA = newRecipe.RECIPE_DATA,
                UPDATE_USER = userId,
                UPDATE_TIME = dateTime,
                REMARK = param.EVENT_NAME
            };
            transHelper.AddInsertTrans<Recipe>(recipe);

            int count = transHelper.RunTransaction();
            if (count > 0)
            {
                return true;
            }
            return false;

        }

        /// <summary>
        /// ByEqp,,更新recipe审批信息
        /// </summary>
        /// <param name="msg"></param>
        /// <param name="approveParasDic"></param>
        /// <returns></returns>
        public bool ApproveRecipeByEQP(ref string msg, Dictionary<string, string> approveParasDic)
        {
            bool result = this.QueryExecute("ApproveRecipeByEqp", _dataCenter.GetDefaultVer(), ref msg
               , ("NEW_RECIPE_STATE", approveParasDic["NEW_RECIPE_STATE"]), ("BYOFF_APPROVE_USER", approveParasDic["BYOFF_APPROVE_USER"])
               , ("RECIPE_ID", approveParasDic["RECIPE_ID"]), ("RECIPE_STATE", approveParasDic["RECIPE_STATE"])
               , ("MODEL_ID", approveParasDic["MODEL_ID"]), ("EQP_ID", approveParasDic["EQP_ID"]), ("PROD_TYPE", approveParasDic["PROD_TYPE"]), ("RECIPE_VER", approveParasDic["RECIPE_VER"])
               , ("TIME_KEY", approveParasDic["TIME_KEY"]), ("UPDATE_USER", approveParasDic["UPDATE_USER"]), ("EVENT_NAME", approveParasDic["EVENT_NAME"])
               );
            return result;


        }

        /// <summary>
        /// 根据条件查询RECIPE_DRAFT
        /// </summary>
        /// <param name="vtWhere"></param>
        /// <returns></returns>
        public List<RecipeDraft> GetRecipeDraftAndPPbodyList(params ValueTuple<string, object>[] vtWhere)
        {
            var recipeDraftRow = tnt.Select<RecipeDraft>(vtWhere);
            return recipeDraftRow;
        }

        /// <summary>
        /// 转化recipeDraft
        /// </summary>
        /// <param name="recipeDrft"></param>
        /// <returns></returns>
        private static Recipe TransformRecipeDraft2Recipe(RecipeDraft recipeDrft)
        {
            Recipe recipe = new Recipe();
            recipe.RECIPE_ID = recipeDrft.RECIPE_ID;
            recipe.EQP_ID = recipeDrft.EQP_ID;
            recipe.MODEL_ID = recipeDrft.MODEL_ID;
            recipe.PROD_TYPE = recipeDrft.PROD_TYPE;
            recipe.RECIPE_VER = recipeDrft.RECIPE_VER;
            recipe.PROD_ID = recipeDrft.PROD_ID;
            recipe.PROC_PKG_ID = recipeDrft.PROC_PKG_ID;
            recipe.UPLOAD_EQP_ID = recipeDrft.UPLOAD_EQP_ID;
            recipe.RECIPE_STATE = recipeDrft.RECIPE_STATE;
            recipe.RECIPE_DATA = recipeDrft.RECIPE_DATA;
            return recipe;
        }

        /// <summary>
        /// GetRecipeDataTree
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public JsonMessage GetRecipeDataTree(CommonInputV input)
        {
            JsonMessage res = new JsonMessage()
            {
                status = 1000,
                isOk = true,
                message = "查询成功！"
            };

            var list = _dataCenter.QueryDataTable("GetRecipeDataTree", _dataCenter.GetDefaultVer(), ("RECIPE_ID", input.RECIPE_ID),
                ("EQP_ID", input.EQP_ID),
                ("MODEL_ID", input.MODEL_ID),
                ("PROD_TYPE", input.PROD_TYPE),
                ("Page", input.Page),
                ("Page_Size", input.Size)
                );
            var total = _dataCenter.QueryDataTable("GetRecipeDataTreeCount", _dataCenter.GetDefaultVer(), ("RECIPE_ID", input.RECIPE_ID),
                ("EQP_ID", input.EQP_ID),
                ("MODEL_ID", input.MODEL_ID),
                ("PROD_TYPE", input.PROD_TYPE)).ToObjList().Count;
            res.total = total;
            res.data = list;

            return res;
        }

        /// <summary>
        /// GetRecipePara
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public JsonMessage GetRecipePara(CommonInputV input)
        {
            JsonMessage res = new JsonMessage()
            {
                status = 1000,
                isOk = true,
                message = "查询成功！"
            };
            var list = _dataCenter.QueryDataTable("GetRecipePara", _dataCenter.GetDefaultVer(), ("RECIPE_ID", input.RECIPE_ID), ("RECIPE_VER", input.RECIPE_VER), ("EQP_ID", input.EQP_ID)).ToList<RecipeGoldenBodyPara>();
            int count = list.Count;
            list = list.Skip((input.Page - 1) * input.Size).Take(input.Size).ToList();
            res.total = count;
            res.data = list;
            return res;
        }

        /// <summary>
        /// GetApproveConfig
        /// </summary>
        /// <param name="approveType"></param>
        /// <param name="facId"></param>
        /// <param name="eqpType"></param>
        /// <param name="modelId"></param>
        /// <returns></returns>
        public List<ApproveConfig> GetApproveConfig(string approveType, string facId, string eqpType, string modelId)
        {
            List<ApproveConfig> dt;
            if (string.IsNullOrEmpty(approveType) || string.IsNullOrEmpty(facId) || string.IsNullOrEmpty(modelId))
            {
                return new List<ApproveConfig>();
            }
            else
            {
                dt = tnt.Select<ApproveConfig>(("APPROVE_TYPE", approveType), ("FAC_ID", facId), ("EQP_TYPE", eqpType), ("MODEL_ID", modelId)).ToList();
            }
            return dt;
        }

        #region 演示模拟数据
        /// <summary>
        /// GetNewestRecipeDraft
        /// </summary>
        /// <param name="recipeDraft"></param>
        /// <returns></returns>
        public List<RecipeDraft> GetNewestRecipeDraft(RecipeDraft recipeDraft)
        {
            List<RecipeDraft> recipeDrafts = tnt.Select<RecipeDraft>(("MODEL_ID", recipeDraft.MODEL_ID)
                        , ("EQP_ID", recipeDraft.EQP_ID)
                        , ("RECIPE_ID", recipeDraft.RECIPE_ID)
                        , ("PROD_TYPE", recipeDraft.PROD_TYPE)).OrderByDescending(o => o.RECIPE_VER).ToList();
            return recipeDrafts;
        }

        /// <summary>
        /// SimulateRecipeUpload
        /// </summary>
        /// <param name="recipeDraft"></param>
        /// <returns></returns>
        public bool SimulateRecipeUpload(RecipeDraft recipeDraft)
        {
            string timeKey = TimeUtil.GetNowDateTime_20();
            DateTime dateTime = DateTime.Now;
            //string eventTime = dateTime.ToString("G")

            RecipeHist recipeHist = new RecipeHist()
            {
                TIME_KEY = timeKey,
                RECIPE_ID = recipeDraft.RECIPE_ID,
                MODEL_ID = recipeDraft.MODEL_ID,
                EQP_ID = recipeDraft.EQP_ID,
                PROD_TYPE = recipeDraft.PROD_TYPE,
                RECIPE_VER = recipeDraft.RECIPE_VER,
                RECIPE_STATE = recipeDraft.RECIPE_STATE,
                UPLOAD_EQP_ID = recipeDraft.UPLOAD_EQP_ID,
                EVENT_NAME = "UploadRecipe",
                EVENT_TIME = recipeDraft.UPDATE_TIME == null ? dateTime : recipeDraft.UPDATE_TIME,
                UPDATE_USER = recipeDraft.UPDATE_USER,
                GUID = Guid.NewGuid().ToString()
            };
            TransactionHelper transHelper = new TransactionHelper();
            transHelper.AddInsertTrans<RecipeDraft>(recipeDraft);
            transHelper.AddInsertTrans<RecipeHist>(recipeHist);

            // 添加ParaCheckHist
            var recipeParaCheckHist = tnt.Select<RecipeParaCheckHist>(
                ("TIME_KEY", "20220119152617693"),
                ("RECIPE_ID", "SingleOven/SCPL/Hikstor/22C30S"),
                ("EQP_ID", "HDB047"),
                ("MODEL_ID", "HX3100SP2"),
                ("PROD_TYPE", "P"));

            if (recipeParaCheckHist != null && recipeParaCheckHist.Count > 0)
            {
                recipeParaCheckHist.ForEach(item =>
                {
                    RecipeParaCheckHist hist = new RecipeParaCheckHist()
                    {
                        GUID = Guid.NewGuid().ToString(),
                        TIME_KEY = timeKey,
                        RECIPE_ID = recipeHist.RECIPE_ID,
                        MODEL_ID = recipeHist.MODEL_ID,
                        EQP_ID = recipeDraft.UPLOAD_EQP_ID,
                        PROD_TYPE = recipeHist.PROD_TYPE,
                        RECIPE_VER = recipeHist.RECIPE_VER,
                        EVENT_TIME = dateTime,
                        PARA_GROUP = item.PARA_GROUP,
                        PARA_TYPE = item.PARA_TYPE,
                        PARA_ID = item.PARA_ID,
                        PARA_MODE = item.PARA_MODE,
                        TARGET = item.TARGET,
                        LOWER_LIMIT = item.LOWER_LIMIT,
                        UPPER_LIMIT = item.UPPER_LIMIT,
                        CURR_VAL = item.CURR_VAL,
                        IS_RESULT = item.IS_RESULT,
                        EVENT_NAME = item.EVENT_NAME
                    };
                    transHelper.AddInsertTrans<RecipeParaCheckHist>(hist);

                    RecipeParaSpec spec = new RecipeParaSpec()
                    {
                        RECIPE_ID = recipeHist.RECIPE_ID,
                        MODEL_ID = recipeHist.MODEL_ID,
                        EQP_ID = recipeHist.EQP_ID,
                        PROD_TYPE = recipeHist.PROD_TYPE,
                        RECIPE_VER = recipeHist.RECIPE_VER,
                        UPDATE_TIME = dateTime,
                        PARA_GROUP = item.PARA_GROUP,
                        PARA_TYPE = item.PARA_TYPE,
                        PARA_ID = item.PARA_ID,
                        PARA_NAME = "PARA_NAME_" + item.PARA_ID,
                        PARA_ATTR = "SVID",
                        UPDATE_USER = recipeDraft.UPDATE_USER,

                        PARA_UNITS = item.PARA_UNITS,
                        PARA_MODE = item.PARA_MODE,
                        TARGET = item.TARGET,
                        LOWER_LIMIT = item.LOWER_LIMIT,
                        UPPER_LIMIT = item.UPPER_LIMIT
                    };
                    transHelper.AddInsertTrans<RecipeParaSpec>(spec);

                });
            }
            int count = transHelper.RunTransaction();
            if (count > 0)
            {
                return true;
            }
            return false;
        }

        /// <summary>
        /// GetNewUploadRecipeHist
        /// </summary>
        /// <param name="maxTimeKey"></param>
        /// <returns></returns>
        public List<RecipeHist> GetNewUploadRecipeHist(string maxTimeKey)
        {
            var recipeHists = tnt.Select<RecipeHist>(("TIME_KEY", maxTimeKey));

            return recipeHists;

        }

        /// <summary>
        /// GetMaxTimeKeyInRecipeHist
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public string GetMaxTimeKeyInRecipeHist(RecipeHist param)
        {
            var recipeHists = tnt.Select<RecipeHist>(("RECIPE_ID", param.RECIPE_ID),
                ("MODEL_ID", param.MODEL_ID),
                ("EQP_ID", param.EQP_ID),
                ("PROD_TYPE", param.PROD_TYPE),
                ("UPDATE_USER", param.UPDATE_USER),
                ("EVENT_NAME", CommonConst.NormalMessageName.RecipeUpload));
            string maxTimeKey = string.Empty;
            if (recipeHists.Count > 0)
            {
                maxTimeKey = recipeHists.Max(x => x.TIME_KEY);
            }

            return maxTimeKey;
        }

        /// <summary>
        /// SimulateRecipeDownload
        /// </summary>
        /// <param name="draft"></param>
        /// <returns></returns>
        public bool SimulateRecipeDownload(RecipePv draft)
        {
            string timeKey = TimeUtil.GetNowDateTime_20();
            DateTime dateTime = DateTime.Now;

            var recipe = tnt.Select<Recipe>(("RECIPE_ID", draft.RECIPE_ID),
                ("MODEL_ID", draft.MODEL_ID),
                ("EQP_ID", draft.EQP_ID),
                ("RECIPE_VER", draft.RECIPE_VER),
                ("PROD_TYPE", draft.PROD_TYPE),
                ("UPDATE_USER", draft.UPDATE_USER));

            if (recipe != null && recipe.Count > 0)
            {
                RecipeHist recipeHist = new RecipeHist()
                {
                    TIME_KEY = timeKey,
                    RECIPE_ID = draft.RECIPE_ID,
                    MODEL_ID = draft.MODEL_ID,
                    EQP_ID = draft.DOWN_EQP_ID,
                    PROD_TYPE = draft.PROD_TYPE,
                    RECIPE_VER = draft.RECIPE_VER,
                    RECIPE_STATE = recipe[0].RECIPE_STATE,
                    UPLOAD_EQP_ID = draft.UPLOAD_EQP_ID,
                    EVENT_NAME = "DownloadRecipe",
                    EVENT_TIME = dateTime,
                    UPDATE_USER = draft.UPDATE_USER,
                    GUID = Guid.NewGuid().ToString()
                };
                var result = tnt.Insert<RecipeHist>(recipeHist);
                if (result)
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>
        /// GetRecipeGoldenBodyParas
        /// </summary>
        /// <param name="draft"></param>
        /// <returns></returns>
        public List<RecipeGoldenBodyParaDraft> GetRecipeGoldenBodyParas(RecipeParamV draft)
        {
            var recipeGoldenBodyParas = tnt.Select<RecipeGoldenBodyParaDraft>(("RECIPE_ID", draft.RECIPE_ID), ("EQP_ID", draft.EQP_ID), ("RECIPE_VER", draft.RECIPE_VER));

            return recipeGoldenBodyParas;
        }
        #endregion

        /// <summary>
        /// GetRecipeGoldenBodyParasWithPreVal
        /// </summary>
        /// <param name="draft"></param>
        /// <returns></returns>
        public List<RecipeGoldenBodyParaDraftPrevious> GetRecipeGoldenBodyParasWithPreVal(RecipeParamV draft)
        {
            List<RecipeGoldenBodyParaDraft> recipeGoldenBodyParas = tnt.Select<RecipeGoldenBodyParaDraft>(("RECIPE_ID", draft.RECIPE_ID), ("EQP_ID", draft.EQP_ID), ("RECIPE_VER", draft.RECIPE_VER));
            List<RecipeGoldenBodyParaDraft> recipeGoldenBodyParasPrevoious = new();

            string recipeVer = "";
            if ("001".Equals(draft.RECIPE_VER))
            {
                recipeVer = "001";
            }
            else
            {
                if (int.TryParse(draft.RECIPE_VER, out int currRecipeVer))
                {
                    recipeVer = string.Format("{0:d3}", currRecipeVer - 1);
                }
            }

            if (!string.IsNullOrEmpty(recipeVer))
            {
                recipeGoldenBodyParasPrevoious = tnt.Select<RecipeGoldenBodyParaDraft>(("RECIPE_ID", draft.RECIPE_ID), ("EQP_ID", draft.EQP_ID), ("RECIPE_VER", recipeVer));
            }

            List<RecipeGoldenBodyParaDraftPrevious> recipeGoldenBodyParasWithPre = recipeGoldenBodyParas.GroupJoin(recipeGoldenBodyParasPrevoious, c => c.PARA_ID, p => p.PARA_ID, (c, tmp) => new RecipeGoldenBodyParaDraftPrevious
            {
                RECIPE_ID = c.RECIPE_ID,
                EQP_ID = c.EQP_ID,
                PARA_ID = c.PARA_ID,
                CCODE = c.CCODE,
                PARA_NAME = c.PARA_NAME ?? "",
                PARA_TYPE = c.PARA_TYPE ?? "",
                PARA_UNITS = c.PARA_UNITS ?? "",
                PARA_VALUE = c.PARA_VALUE ?? "",
                EVENT_NAME = c.EVENT_NAME,
                EVENT_TIME = c.EVENT_TIME,
                RECIPE_VER = c.RECIPE_VER ?? "",
                PARA_INDEX = c.PARA_INDEX ?? "",

                PRE_PARA_VALUE = tmp.Select(t => t.PARA_VALUE).FirstOrDefault() ?? ""
            }).ToList();

            return recipeGoldenBodyParasWithPre;
        }

        /// <summary>
        /// GetEqpRecipeChamberList
        /// </summary>
        /// <param name="cstEqpChQry"></param>
        /// <returns></returns>
        public List<Recipe> GetEqpRecipeChamberList(EqpRecipeChamberQueryDto cstEqpChQry)
        {
            List<ValueTuple<string, object>> vtPar = new List<(string, object)>();
            vtPar.Add(("IS_SEQUENCE", "Y"));
            if (!string.IsNullOrWhiteSpace(cstEqpChQry.EQP_ID) && !"ALL".Equals(cstEqpChQry.EQP_ID)) vtPar.Add(("EQP_ID", cstEqpChQry.EQP_ID));
            if (!string.IsNullOrWhiteSpace(cstEqpChQry.MODEL_ID)) vtPar.Add(("MODEL_ID", cstEqpChQry.MODEL_ID));
            if (!string.IsNullOrWhiteSpace(cstEqpChQry.PROD_TYPE)) vtPar.Add(("PROD_TYPE", cstEqpChQry.PROD_TYPE));
            //if (!string.IsNullOrWhiteSpace(cstEqpChQry.RECIPE_ID)) vtPar.Add(("RECIPE_ID", cstEqpChQry.RECIPE_ID))
            if (!string.IsNullOrWhiteSpace(cstEqpChQry.LOGICAL_ID)) vtPar.Add(("LOGICAL_ID", cstEqpChQry.LOGICAL_ID));
            if (!string.IsNullOrWhiteSpace(cstEqpChQry.PHYSICAL_ID)) vtPar.Add(("PHYSICAL_ID", cstEqpChQry.PHYSICAL_ID));
            if (!string.IsNullOrWhiteSpace(cstEqpChQry.PRIORITY)) vtPar.Add(("PRIORITY", cstEqpChQry.PRIORITY));

            var vtParAry = vtPar.ToArray();

            return tnt.Select<Recipe>(vtParAry).Where(m => (string.IsNullOrWhiteSpace(cstEqpChQry.RECIPE_ID)) || (!string.IsNullOrWhiteSpace(cstEqpChQry.RECIPE_ID) && m.RECIPE_ID.Contains(cstEqpChQry.RECIPE_ID))).ToList();
        }

        #region Chamber管理
        /// <summary>
        /// GetChamberList
        /// </summary>
        /// <param name="cstEqpChQry"></param>
        /// <returns></returns>
        public List<EqpChamber> GetChamberList(EqpChamberQueryDto cstEqpChQry)
        {
            List<ValueTuple<string, object>> vtPar = new List<(string, object)>();
            if (!string.IsNullOrWhiteSpace(cstEqpChQry.EQP_ID) && !"ALL".Equals(cstEqpChQry.EQP_ID)) vtPar.Add(("EQP_ID", cstEqpChQry.EQP_ID));
            if (!string.IsNullOrWhiteSpace(cstEqpChQry.CHAMBER_ID)) vtPar.Add(("CHAMBER_ID", cstEqpChQry.CHAMBER_ID));
            if (!string.IsNullOrWhiteSpace(cstEqpChQry.CHAMBER_STATE)) vtPar.Add(("CHAMBER_STATE", cstEqpChQry.CHAMBER_STATE));

            var vtParAry = vtPar.ToArray();
            return tnt.Select<EqpChamber>(vtParAry);
        }

        /// <summary>
        /// 保存 CHAMBER 数据
        /// </summary>
        /// <param name="cstEqpCh"></param>
        /// <param name="userId"></param>
        /// <param name="isUpdate"></param>
        /// <param name="saveRes"></param>
        /// <returns></returns>
        public void SaveChamber(EqpChamber cstEqpCh, string userId, bool isUpdate, ref bool saveRes)
        {
            string time_key = TimeUtil.GetNowDateTime_20();
            TransactionHelper transactionHelper = new TransactionHelper();

            bool isExits = tnt.IsExits<EqpChamber>(("EQP_ID", cstEqpCh.EQP_ID), ("CHAMBER_ID", cstEqpCh.CHAMBER_ID));
            if (isExits)
            {
                if (isUpdate)
                {
                    var cstEqpChEty = tnt.Select<EqpChamber>(("EQP_ID", cstEqpCh.EQP_ID), ("CHAMBER_ID", cstEqpCh.CHAMBER_ID))[0];

                    cstEqpChEty.CHAMBER_STATE = cstEqpCh.CHAMBER_STATE;
                    cstEqpChEty.CHAMBER_NAME = cstEqpCh.CHAMBER_NAME;
                    cstEqpChEty.RECIPE_ID = cstEqpCh.RECIPE_ID;
                    cstEqpChEty.SUBSTRATE_ID = cstEqpCh.SUBSTRATE_ID;
                    cstEqpChEty.EVENT_NAME = "UpdateChamber";
                    cstEqpChEty.EVENT_TIME = DateTime.Now;
                    cstEqpChEty.EVENT_USER = userId;

                    transactionHelper.AddUpdateTrans<EqpChamber>(cstEqpChEty);

                    EqpChamberHist cstEqpChHst = new()
                    {
                        TIME_KEY = time_key,
                        EQP_ID = cstEqpChEty.EQP_ID,
                        CHAMBER_ID = cstEqpChEty.CHAMBER_ID,
                        CHAMBER_NAME = cstEqpChEty.CHAMBER_NAME,
                        CHAMBER_STATE = cstEqpChEty.CHAMBER_STATE,
                        RECIPE_ID = cstEqpChEty.RECIPE_ID,
                        SUBSTRATE_ID = cstEqpChEty.SUBSTRATE_ID,
                        EVENT_NAME = cstEqpChEty.EVENT_NAME,
                        EVENT_TIME = cstEqpChEty.EVENT_TIME,
                        EVENT_USER = cstEqpChEty.EVENT_USER,
                        //ID = 1,//测试Oracle数据库时该字段是必填项 在代码中并没有 /// 所以临时增加 后续可以继续优化
                    };
                    transactionHelper.AddInsertTrans<EqpChamberHist>(cstEqpChHst);
                }
                else
                {
                    saveRes = false;
                }
            }
            else
            {
                // 获取当前设备的最大CHAMBER_ID
                bool result = false;
                string newChamberId = GetNewChamberIdByEqp(cstEqpCh.EQP_ID, ref result);

                if (result)
                {
                    EqpChamber cstEqpChEty = new()
                    {
                        EQP_ID = cstEqpCh.EQP_ID,
                        CHAMBER_ID = newChamberId, //cstEqpCh.CHAMBER_ID,
                        CHAMBER_NAME = cstEqpCh.CHAMBER_NAME,
                        CHAMBER_STATE = cstEqpCh.CHAMBER_STATE,
                        RECIPE_ID = cstEqpCh.RECIPE_ID,
                        SUBSTRATE_ID = cstEqpCh.SUBSTRATE_ID,
                        EVENT_NAME = "InsertChamber",
                        EVENT_TIME = DateTime.Now,
                        EVENT_USER = userId,
                };
                    transactionHelper.AddInsertTrans<EqpChamber>(cstEqpChEty);

                    EqpChamberHist cstEqpChHst = new()
                    {
                        TIME_KEY = time_key,
                        EQP_ID = cstEqpChEty.EQP_ID,
                        CHAMBER_ID = newChamberId, //cstEqpChEty.CHAMBER_ID,
                        CHAMBER_NAME = cstEqpChEty.CHAMBER_NAME,
                        CHAMBER_STATE = cstEqpChEty.CHAMBER_STATE,
                        RECIPE_ID = cstEqpChEty.RECIPE_ID,
                        SUBSTRATE_ID = cstEqpChEty.SUBSTRATE_ID,
                        EVENT_NAME = cstEqpChEty.EVENT_NAME,
                        EVENT_TIME = cstEqpChEty.EVENT_TIME,
                        EVENT_USER = cstEqpChEty.EVENT_USER,
                       // ID = 1 //测试Oracle数据库时该字段是必填项 在代码中并没有 /// 所以临时增加 后续可以继续优化
                    };
                    transactionHelper.AddInsertTrans<EqpChamberHist>(cstEqpChHst);
                }
                else
                {
                    saveRes = false;
                }
            }

            transactionHelper.RunTransaction();

        }

        /// <summary>
        /// GetNewChamberIdByEqp
        /// </summary>
        /// <param name="eqpId"></param>
        /// <param name="result"></param>
        /// <returns></returns>
        public string GetNewChamberIdByEqp(string eqpId, ref bool result)
        {
            result = true;
            string newChamberId = "";
            List<EqpChamber> custEqpChList = tnt.Select<EqpChamber>(("EQP_ID", eqpId));

            if (custEqpChList == null || custEqpChList.Count == 0)
            {
                newChamberId = "CH1";
            }
            else
            {

                var obd = custEqpChList.OrderByDescending(x => int.TryParse(x.CHAMBER_ID.AsSpan(2), out int xx) ? xx : 0).FirstOrDefault();
                string obdTYemp = obd.CHAMBER_ID ?? "";
                if (int.TryParse(obdTYemp[2..], out int xx))
                {
                    newChamberId = "CH" + (xx + 1);
                }
                else
                {
                    result = false;
                }
            }

            return newChamberId;
        }

        /// <summary>
        /// 删除 CHAMBER 数据
        /// </summary>
        /// <param name="cstEqpCh"></param>
        /// <param name="userId"></param>
        /// <returns></returns>
        public void DelChamber(EqpChamber cstEqpCh, string userId)
        {
            string time_key = TimeUtil.GetNowDateTime_20();
            TransactionHelper transactionHelper = new TransactionHelper();
            bool isExits = tnt.IsExits<EqpChamber>(("EQP_ID", cstEqpCh.EQP_ID), ("CHAMBER_ID", cstEqpCh.CHAMBER_ID));
            if (isExits)
            {
                var cstEqpChEty = tnt.Select<EqpChamber>(("EQP_ID", cstEqpCh.EQP_ID), ("CHAMBER_ID", cstEqpCh.CHAMBER_ID))[0];

                EqpChamberHist cstEqpChHst = new()
                {
                    TIME_KEY = time_key,
                    EQP_ID = cstEqpChEty.EQP_ID,
                    CHAMBER_ID = cstEqpChEty.CHAMBER_ID,
                    CHAMBER_STATE = cstEqpChEty.CHAMBER_STATE,
                    RECIPE_ID = cstEqpChEty.RECIPE_ID,
                    SUBSTRATE_ID = cstEqpChEty.SUBSTRATE_ID,
                    EVENT_NAME = "DeleteChamber",
                    EVENT_TIME = cstEqpChEty.EVENT_TIME,
                    EVENT_USER = userId
                };
                transactionHelper.AddInsertTrans<EqpChamberHist>(cstEqpChHst);

                transactionHelper.AddDeleteTrans<EqpChamber>(cstEqpChEty);
            }

            transactionHelper.RunTransaction();
        }

        #endregion

        /// <summary>
        /// SequenceToSequenceName
        /// </summary>
        /// <param name="recipeCh"></param>
        /// <param name="custEqpChList"></param>
        /// <returns></returns>
        public RecipeChamberName SequenceToSequenceName(Recipe recipeCh, List<EqpChamber> custEqpChList)
        {
            RecipeChamberName recipeChName = new RecipeChamberName()
            {
                RECIPE_ID = recipeCh.RECIPE_ID,
                EQP_ID = recipeCh.EQP_ID,
                MODEL_ID = recipeCh.MODEL_ID,
                PROD_TYPE = recipeCh.PROD_TYPE,
                UPLOAD_EQP_ID = recipeCh.UPLOAD_EQP_ID,
                RECIPE_VER = recipeCh.RECIPE_VER,
                RECIPE_STATE = recipeCh.RECIPE_STATE,
                REMARK = recipeCh.REMARK,
                UPDATE_USER = recipeCh.UPDATE_USER,
                UPDATE_TIME = recipeCh.UPDATE_TIME,
                LOGICAL_ID = recipeCh.LOGICAL_ID,
                PHYSICAL_ID = recipeCh.PHYSICAL_ID,
                SEQUENCE = recipeCh.SEQUENCE,
                PRIORITY = recipeCh.PRIORITY,
                UPPER_RECIPE_ID = recipeCh.UPPER_RECIPE_ID,
                MAIN_RECIPE_ID = recipeCh.MAIN_RECIPE_ID,
                CHAMBER_ID = recipeCh.CHAMBER_ID,
                IS_SEQUENCE = recipeCh.IS_SEQUENCE,
                SEQUENCE_NAME = "",
            };

            if (string.IsNullOrEmpty(recipeCh.SEQUENCE)) { return recipeChName; }
            string[] chamberIdList = recipeCh.SEQUENCE.Split(',');
            List<string> chamberNameList = new();
            foreach (var chamber in chamberIdList)
            {
                var custEqpCh = custEqpChList.Where(o => o.CHAMBER_ID == chamber).AsEnumerable().FirstOrDefault();
                if (custEqpCh != null) chamberNameList.Add(custEqpCh.CHAMBER_NAME);
            }
            string chamberNames = string.Join(',', chamberNameList);
            recipeChName.SEQUENCE_NAME = chamberNames;

            return recipeChName;
        }

        /// <summary>
        /// 保存 CHAMBER 数据
        /// </summary>
        /// <param name="recipeChSbmt"></param>
        /// <param name="userId"></param>
        /// <param name="isSave"></param>
        /// <param name="saveRes"></param>
        /// <returns></returns>
        public void SaveRecipeChamber(RecipeChamberSbmt recipeChSbmt, string userId, bool isSave, ref bool saveRes)
        {
            string time_key = TimeUtil.GetNowDateTime_20();
            DateTime dtStr = TimeUtil.GetNowDateTime_DateTime();
            TransactionHelper transactionHelper = new TransactionHelper();
            bool isExits = tnt.IsExits<Recipe>(("RECIPE_ID", recipeChSbmt.RECIPE_ID), ("MODEL_ID", recipeChSbmt.MODEL_ID), ("EQP_ID", recipeChSbmt.EQP_ID), ("PROD_TYPE", recipeChSbmt.PROD_TYPE));
            if (isExits)
            {
                if (isSave)
                {
                    var cstEqpChEtys = tnt.Select<Recipe>(("RECIPE_ID", recipeChSbmt.RECIPE_ID), ("MODEL_ID", recipeChSbmt.MODEL_ID), ("EQP_ID", recipeChSbmt.EQP_ID), ("PROD_TYPE", recipeChSbmt.PROD_TYPE));

                    var cstEqpChEty = cstEqpChEtys[0];

                    StringBuilder sequence = new StringBuilder();
                    if (recipeChSbmt.CHAMBER_LIST.Length > 0)
                    {
                        for (int i = 0; i < recipeChSbmt.CHAMBER_LIST.Length; i++)
                        {
                            sequence.Append(recipeChSbmt.CHAMBER_LIST[i]);
                            sequence.Append(',');
                        }
                    }

                    cstEqpChEty.PHYSICAL_ID = recipeChSbmt.PHYSICAL_ID; //sequence
                    cstEqpChEty.LOGICAL_ID = recipeChSbmt.LOGICAL_ID;
                    cstEqpChEty.PRIORITY = recipeChSbmt.PRIORITY;
                    cstEqpChEty.REMARK = "UpdateRecipeChamber";
                    cstEqpChEty.UPDATE_TIME = DateTime.Now;
                    cstEqpChEty.UPDATE_USER = userId;
                    cstEqpChEty.CUST_ID ??= "";
                    //cstEqpChEty.PROC_PKG_ID ??= ""
                    //cstEqpChEty.PROD_ID ??= ""
                    cstEqpChEty.PROD_TYPE ??= "";
                    cstEqpChEty.UPLOAD_EQP_ID ??= "";
                    cstEqpChEty.SEQUENCE = sequence.ToString();

                    //不添加改行会报错，如【RECIPE_DATA】不允许从数据类型 nvarchar 到 binary 的隐式转换
                    //已测试，添加该行不更新此【RECIPE_DATA】字段的数据
                    cstEqpChEty.RECIPE_DATA = Array.Empty<byte>();

                    transactionHelper.AddUpdateTrans<Recipe>(cstEqpChEty);

                    RecipeHist recipeChHist = new()
                    {
                        TIME_KEY = time_key,
                        GUID = Guid.NewGuid().ToString(),
                        MODEL_ID = cstEqpChEty.MODEL_ID,
                        EQP_ID = cstEqpChEty.EQP_ID,
                        RECIPE_ID = cstEqpChEty.RECIPE_ID,
                        RECIPE_VER = cstEqpChEty.RECIPE_VER,
                        PHYSICAL_ID = cstEqpChEty.PHYSICAL_ID,
                        LOGICAL_ID = cstEqpChEty.LOGICAL_ID,
                        PRIORITY = cstEqpChEty.PRIORITY,
                        EVENT_NAME = cstEqpChEty.REMARK,
                        EVENT_DESC = "",
                        EVENT_TIME = dtStr,
                        UPDATE_USER = cstEqpChEty.UPDATE_USER,
                        CUST_ID = cstEqpChEty.CUST_ID,
                        PROC_PKG_ID = cstEqpChEty.PROC_PKG_ID,
                        PROD_ID = cstEqpChEty.PROD_ID,
                        PROD_TYPE = cstEqpChEty.PROD_TYPE,
                        UPLOAD_EQP_ID = cstEqpChEty.UPLOAD_EQP_ID,
                        SEQUENCE = cstEqpChEty.SEQUENCE,
                        RECIPE_DATA = cstEqpChEty.RECIPE_DATA,
                        RECIPE_STATE = cstEqpChEty.RECIPE_STATE
                    };

                    transactionHelper.AddInsertTrans<RecipeHist>(recipeChHist);
                }
                else
                {
                    saveRes = false;
                }
            }
            else
            {
                StringBuilder sequence = new StringBuilder();
                if (recipeChSbmt.CHAMBER_LIST.Length > 0)
                {
                    for (int i = 0; i < recipeChSbmt.CHAMBER_LIST.Length; i++)
                    {
                        sequence.Append(recipeChSbmt.CHAMBER_LIST[i]);
                        sequence.Append(',');

                    }
                }

                var cstEqpChEtyXX = tnt.Select<Recipe>(("MODEL_ID", recipeChSbmt.MODEL_ID), ("EQP_ID", recipeChSbmt.EQP_ID))[0];

                Recipe cstEqpChEty = new()
                {
                    RECIPE_ID = cstEqpChEtyXX.RECIPE_ID,
                    EQP_ID = cstEqpChEtyXX.EQP_ID,
                    MODEL_ID = cstEqpChEtyXX.MODEL_ID,
                    PROD_TYPE = cstEqpChEtyXX.PROD_TYPE,
                    //PROD_ID = cstEqpChEtyXX.PROD_ID ?? "",
                    //PROC_PKG_ID = cstEqpChEtyXX.PROC_PKG_ID ?? "",
                    UPLOAD_EQP_ID = cstEqpChEtyXX.UPLOAD_EQP_ID ?? "",
                    RECIPE_DATA = cstEqpChEtyXX.RECIPE_DATA,
                    RECIPE_VER = cstEqpChEtyXX.RECIPE_VER,
                    RECIPE_STATE = cstEqpChEtyXX.RECIPE_STATE,
                    REMARK = "InsertRecipeChamber",
                    UPDATE_USER = userId,
                    UPDATE_TIME = dtStr,
                    //CUST_ID = cstEqpChEtyXX.CUST_ID ?? "",
                    LOGICAL_ID = cstEqpChEtyXX.LOGICAL_ID,
                    PHYSICAL_ID = cstEqpChEtyXX.PHYSICAL_ID,
                    SEQUENCE = sequence.ToString(),
                    PRIORITY = cstEqpChEtyXX.PRIORITY,
                    MAIN_RECIPE_ID = cstEqpChEtyXX.LOGICAL_ID
                };
                transactionHelper.AddInsertTrans<Recipe>(cstEqpChEty);


                RecipeHist recipeChHist = new()
                {
                    TIME_KEY = time_key,
                    GUID = Guid.NewGuid().ToString(),
                    MODEL_ID = cstEqpChEty.MODEL_ID,
                    EQP_ID = cstEqpChEty.EQP_ID,
                    RECIPE_ID = cstEqpChEty.RECIPE_ID,
                    RECIPE_VER = cstEqpChEty.RECIPE_VER,
                    PHYSICAL_ID = cstEqpChEty.PHYSICAL_ID,
                    LOGICAL_ID = cstEqpChEty.LOGICAL_ID,
                    PRIORITY = cstEqpChEty.PRIORITY,
                    EVENT_NAME = cstEqpChEty.REMARK,
                    EVENT_TIME = dtStr,
                    UPDATE_USER = cstEqpChEty.UPDATE_USER,
                    //CUST_ID = cstEqpChEty.CUST_ID,
                    //PROC_PKG_ID = cstEqpChEty.PROC_PKG_ID,
                    //PROD_ID = cstEqpChEty.PROD_ID,
                    PROD_TYPE = cstEqpChEty.PROD_TYPE,
                    UPLOAD_EQP_ID = cstEqpChEty.UPLOAD_EQP_ID,
                    SEQUENCE = cstEqpChEty.SEQUENCE,
                    RECIPE_DATA = cstEqpChEty.RECIPE_DATA,
                    RECIPE_STATE = cstEqpChEty.RECIPE_STATE,
                    MAIN_RECIPE_ID = cstEqpChEty.MAIN_RECIPE_ID
                };
                transactionHelper.AddInsertTrans<RecipeHist>(recipeChHist);
            }
            transactionHelper.RunTransaction();

        }

        /// <summary>
        /// 删除 CHAMBER 数据
        /// </summary>
        /// <param name="recipeChSbmt"></param>
        /// <param name="userId"></param>
        /// <returns></returns>
        public void DelRecipeChamber(RecipeChamberSbmt recipeChSbmt, string userId)
        {
            string time_key = TimeUtil.GetNowDateTime_20();
            var dtStr = TimeUtil.GetNowDateTime_DateTime();
            TransactionHelper transactionHelper = new TransactionHelper();
            bool isExits = tnt.IsExits<Recipe>(("RECIPE_ID", recipeChSbmt.RECIPE_ID), ("MODEL_ID", recipeChSbmt.MODEL_ID), ("EQP_ID", recipeChSbmt.EQP_ID), ("LOGICAL_ID", recipeChSbmt.LOGICAL_ID));
            if (isExits)
            {
                var cstEqpChEty = tnt.Select<Recipe>(("RECIPE_ID", recipeChSbmt.RECIPE_ID), ("MODEL_ID", recipeChSbmt.MODEL_ID), ("EQP_ID", recipeChSbmt.EQP_ID), ("LOGICAL_ID", recipeChSbmt.LOGICAL_ID))[0];

                RecipeHist recipeChHist = new()
                {
                    TIME_KEY = time_key,
                    GUID = Guid.NewGuid().ToString(),
                    MODEL_ID = cstEqpChEty.MODEL_ID,
                    EQP_ID = cstEqpChEty.EQP_ID,
                    RECIPE_ID = cstEqpChEty.RECIPE_ID,
                    RECIPE_VER = cstEqpChEty.RECIPE_VER,
                    PHYSICAL_ID = cstEqpChEty.PHYSICAL_ID,
                    LOGICAL_ID = cstEqpChEty.LOGICAL_ID,
                    PRIORITY = cstEqpChEty.PRIORITY,
                    EVENT_NAME = cstEqpChEty.REMARK,
                    EVENT_TIME = dtStr,
                    UPDATE_USER = cstEqpChEty.UPDATE_USER,
                    //CUST_ID = cstEqpChEty.CUST_ID,
                    //PROC_PKG_ID = cstEqpChEty.PROC_PKG_ID,
                    //PROD_ID = cstEqpChEty.PROD_ID,
                    PROD_TYPE = cstEqpChEty.PROD_TYPE,
                    UPLOAD_EQP_ID = cstEqpChEty.UPLOAD_EQP_ID,
                    SEQUENCE = cstEqpChEty.SEQUENCE,
                    RECIPE_DATA = cstEqpChEty.RECIPE_DATA,
                    RECIPE_STATE = cstEqpChEty.RECIPE_STATE
                };
                transactionHelper.AddInsertTrans<RecipeHist>(recipeChHist);

                transactionHelper.AddDeleteTrans<Recipe>(cstEqpChEty);
            }

            transactionHelper.RunTransaction();
        }

        /// <summary>
        /// SortRecipeChamber
        /// </summary>
        /// <param name="cstEqpCh"></param>
        /// <param name="userId"></param>
        /// <param name="resVal"></param>
        /// <returns></returns>
        public void SortRecipeChamber(RecipeChamberSbmt cstEqpCh, string userId, ref bool resVal)
        {
            var oldObj = tnt.SelectByOperator<Recipe>(
                ("RECIPE_ID", OperatorType.Equal, cstEqpCh.RECIPE_ID),
                ("MODEL_ID", OperatorType.Equal, cstEqpCh.MODEL_ID),
                ("EQP_ID", OperatorType.Equal, cstEqpCh.EQP_ID),
                ("PROD_TYPE", OperatorType.Equal, cstEqpCh.PROD_TYPE),
                ("MAIN_RECIPE_ID", OperatorType.Equal, cstEqpCh.MAIN_RECIPE_ID),
                ("IS_SEQUENCE", OperatorType.Equal, cstEqpCh.IS_SEQUENCE)).FirstOrDefault();
            if (oldObj == null)
            {
                resVal = false;
                return;
            }
            if (cstEqpCh.PRIORITY == oldObj.PRIORITY)
            {
                resVal = false;
                return;
            }
            TransactionHelper transactionHelper = new TransactionHelper();

            if (cstEqpCh.PRIORITY > oldObj.PRIORITY)
            {
                var updateList = tnt.SelectByOperator<Recipe>(
                    //("RECIPE_ID", OperatorType.Equal, cstEqpCh.RECIPE_ID)
                    ("MODEL_ID", OperatorType.Equal, cstEqpCh.MODEL_ID),
                    ("EQP_ID", OperatorType.Equal, cstEqpCh.EQP_ID),
                    ("PROD_TYPE", OperatorType.Equal, cstEqpCh.PROD_TYPE),
                    //("MAIN_RECIPE_ID", OperatorType.Equal, cstEqpCh.MAIN_RECIPE_ID) //改为 LOGICAL_ID 2021年12月17日
                    ("LOGICAL_ID", OperatorType.Equal, cstEqpCh.LOGICAL_ID),
                    ("IS_SEQUENCE", OperatorType.Equal, cstEqpCh.IS_SEQUENCE),
                    ("PRIORITY", OperatorType.Between, (oldObj.PRIORITY.ToString(), cstEqpCh.PRIORITY.ToString()))
                ).OrderByDescending(o => o.PRIORITY).ToList();

                var isPriorityObj = updateList.Where<Recipe>(o => o.PRIORITY == cstEqpCh.PRIORITY).ToList();
                if (isPriorityObj.Count == 0)
                {
                    // 优先级不存在

                }
                else
                {
                    //// 优先级已存在 PRIORITY 前移
                    //foreach (var item in updateList)
                    //{//
                    //    item.PRIORITY--
                    //    //tnt.Update<RECIPE_CH>(item)
                    //    transactionHelper.AddUpdateTrans<RECIPE_CH>(item)
                    //}//

                    MovePriority(transactionHelper, updateList, false, 0);
                }

                oldObj.PRIORITY = cstEqpCh.PRIORITY;
                //tnt.Update<RECIPE_CH>(oldObj)
                transactionHelper.AddUpdateTrans<Recipe>(oldObj);
            }
            else
            {
                var updateList = tnt.SelectByOperator<Recipe>(
                    //("RECIPE_ID", OperatorType.Equal, cstEqpCh.RECIPE_ID)
                    ("MODEL_ID", OperatorType.Equal, cstEqpCh.MODEL_ID),
                    ("EQP_ID", OperatorType.Equal, cstEqpCh.EQP_ID),
                    ("PROD_TYPE", OperatorType.Equal, cstEqpCh.PROD_TYPE),
                    //("MAIN_RECIPE_ID", OperatorType.Equal, cstEqpCh.MAIN_RECIPE_ID) //改为 LOGICAL_ID 2021年12月17日
                    ("LOGICAL_ID", OperatorType.Equal, cstEqpCh.LOGICAL_ID),
                    ("IS_SEQUENCE", OperatorType.Equal, cstEqpCh.IS_SEQUENCE),
                    ("PRIORITY", OperatorType.Between, (cstEqpCh.PRIORITY.ToString(), oldObj.PRIORITY.ToString()))
                ).OrderBy(o => o.PRIORITY).ToList();

                var isPriorityObj = updateList.Where<Recipe>(o => o.PRIORITY == cstEqpCh.PRIORITY).ToList();
                if (isPriorityObj.Count == 0)
                {
                    // 优先级不存在

                }
                else
                {
                    //// 优先级已存在 PRIORITY 后移
                    //foreach (var item in updateList)
                    //{//
                    //    item.PRIORITY = item.PRIORITY +1
                    //    //tnt.Update<RECIPE_CH>(item)
                    //    transactionHelper.AddUpdateTrans<RECIPE_CH>(item)
                    //}//

                    MovePriority(transactionHelper, updateList, true, 0);
                }

                oldObj.PRIORITY = cstEqpCh.PRIORITY;
                //tnt.Update<RECIPE_CH>(oldObj)
                transactionHelper.AddUpdateTrans<Recipe>(oldObj);
            }


            //resVal = transactionHelper.RunTransaction() >= 0
            //return
        }

        /// <summary>
        /// MovePriority
        /// </summary>
        /// <param name="transactionHelper"></param>
        /// <param name="updateList"></param>
        /// <param name="plusOrReduce"></param>
        /// <param name="startIndex"></param>
        /// <returns></returns>
        public void MovePriority(TransactionHelper transactionHelper, List<Recipe> updateList, bool plusOrReduce, int startIndex)
        {
            //// 优先级已存在 PRIORITY 前移
            //foreach (var item in updateList)
            //{//
            //    item.PRIORITY--//
            //    //tnt.Update<RECIPE_CH>(item)
            //    transactionHelper.AddUpdateTrans<RECIPE_CH>(item)
            //}//

            if (startIndex >= updateList.Count - 1)
            {
                var item = updateList[startIndex];
                if (plusOrReduce) item.PRIORITY++;
                else item.PRIORITY--;
                //tnt.Update<RECIPE_CH>(item)
                transactionHelper.AddUpdateTrans<Recipe>(item);
            }
            else
            {
                var item = updateList[startIndex];
                var itemNext = updateList[startIndex + 1];

                if ((plusOrReduce && (item.PRIORITY + 1) == itemNext.PRIORITY) || (!plusOrReduce && (item.PRIORITY - 1) == itemNext.PRIORITY))
                {
                    MovePriority(transactionHelper, updateList, plusOrReduce, startIndex + 1);
                    if (plusOrReduce) item.PRIORITY++;
                    else item.PRIORITY--;
                    //tnt.Update<RECIPE_CH>(item)
                    transactionHelper.AddUpdateTrans<Recipe>(item);
                }
                else
                {
                    if (plusOrReduce) item.PRIORITY++;
                    else item.PRIORITY--;
                    //tnt.Update<RECIPE_CH>(item)
                    transactionHelper.AddUpdateTrans<Recipe>(item);
                }
            }
        }

        /// <summary>
        /// 新增的 驰拓版本
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public List<RecipeDraft> GetSequenceRecipeDraftListFromDraft4Approve(MainRecipeParam param)
        {
            List<ValueTuple<string, OperatorType, object>> vtPar = new List<(string, OperatorType, object)>();
            //if (!string.IsNullOrWhiteSpace(param.RECIPE_ID)) vtPar.Add(("RECIPE_ID", param.RECIPE_ID))//改为 MAIN_RECIPE_ID  20211213
            //if (!string.IsNullOrWhiteSpace(param.MAIN_RECIPE_ID)) vtPar.Add(("MAIN_RECIPE_ID", param.MAIN_RECIPE_ID))
            if (!string.IsNullOrWhiteSpace(param.EQP_ID)) vtPar.Add(("EQP_ID", OperatorType.Equal, param.EQP_ID));
            if (!string.IsNullOrWhiteSpace(param.MODEL_ID)) vtPar.Add(("MODEL_ID", OperatorType.Equal, param.MODEL_ID));
            if (!string.IsNullOrWhiteSpace(param.PROD_TYPE)) vtPar.Add(("PROD_TYPE", OperatorType.Equal, param.PROD_TYPE));
            if (!string.IsNullOrWhiteSpace(param.RECIPE_VER)) vtPar.Add(("RECIPE_VER", OperatorType.Equal, param.RECIPE_VER));
            if (!string.IsNullOrWhiteSpace(param.RECIPE_STATE)) vtPar.Add(("RECIPE_STATE", OperatorType.Like, param.RECIPE_STATE));
            if (!string.IsNullOrWhiteSpace(param.RECIPE_ID)) vtPar.Add(("RECIPE_ID", OperatorType.Equal, param.RECIPE_ID));

            //string recipeId = string.Empty
            //if (!string.IsNullOrWhiteSpace(param.MAIN_RECIPE_ID)) recipeId = param.MAIN_RECIPE_ID

            //var recipeState = param.RECIPE_STATE.Contains("O") ? "O" : param.RECIPE_STATE 

            List<RecipeDraft> recipeDrafts = tnt.SelectByOperator<RecipeDraft>(vtPar.ToArray());
            
            // 子母程序追加查询子程序
            if ("2".Equals(param.RECIPE_TYPE))
            {
                var tuple1 = vtPar.FirstOrDefault(t => t.Item1 == "EQP_ID");
                if (tuple1 != default) vtPar[vtPar.IndexOf(tuple1)] = ("EQP_ID", OperatorType.NotEqual, param.EQP_ID);

                var tuple2 = vtPar.FirstOrDefault(t => t.Item1 == "RECIPE_STATE");
                if (!string.IsNullOrWhiteSpace(param.UNIT_RECIPE_STATE))
                {
                    if (tuple2 != default) vtPar[vtPar.IndexOf(tuple2)] = ("RECIPE_STATE", OperatorType.Like, param.UNIT_RECIPE_STATE);
                }
                else 
                {
                    if (tuple2 != default) vtPar.RemoveAt(vtPar.IndexOf(tuple2));
                }                

                List<RecipeDraft> subRecipeDrafts = tnt.SelectByOperator<RecipeDraft>(vtPar.ToArray());
                recipeDrafts = recipeDrafts.Concat(subRecipeDrafts).ToList();
            }
            
            //.Where(o => o.RECIPE_STATE.Contains(recipeState) && o.MAIN_RECIPE_ID.Contains(recipeId)).OrderByDescending(o => o.EQP_ID).ThenByDescending(o => o.MAIN_RECIPE_ID).ThenByDescending(o => o.RECIPE_VER).ThenByDescending(o => o.IS_SEQUENCE).ToList()

            return recipeDrafts;
        }

        /// <summary>
        /// 根据 EnumId 返回枚举数据
        /// </summary>
        /// <param name="enumId">EnumID 即 枚举类型 </param>
        /// <returns></returns>
        public List<EapEnumdef> GetEesEnumdefs(string enumId)
        {
            List<EapEnumdef> eesEnumdefs = tnt.Select<EapEnumdef>(("ENUM_ID", enumId));

            return eesEnumdefs;
        }

        /// <summary>
        /// 获取 程序设置 列表
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public List<RecipeDraft> GetRecipeSettingList(MainRecipeParam param)
        {
            List<ValueTuple<string, object>> vtPar = new();
            //if (!string.IsNullOrWhiteSpace(param.RECIPE_ID)) vtPar.Add(("RECIPE_ID", param.RECIPE_ID))// 改为 MAIN_RECIPE_ID  20211213
            if (!string.IsNullOrWhiteSpace(param.MAIN_RECIPE_ID)) vtPar.Add(("RECIPE_ID", param.MAIN_RECIPE_ID));
            //if (!string.IsNullOrWhiteSpace(param.MAIN_RECIPE_ID)) vtPar.Add(("MAIN_RECIPE_ID", param.MAIN_RECIPE_ID))// 改为 MAIN_RECIPE_ID  20211213
            if (!string.IsNullOrWhiteSpace(param.EQP_ID)) vtPar.Add(("EQP_ID", param.EQP_ID));
            if (!string.IsNullOrWhiteSpace(param.MODEL_ID)) vtPar.Add(("MODEL_ID", param.MODEL_ID));
            if (!string.IsNullOrWhiteSpace(param.PROD_TYPE)) vtPar.Add(("PROD_TYPE", param.PROD_TYPE));
            if (!string.IsNullOrWhiteSpace(param.RECIPE_VER)) vtPar.Add(("RECIPE_VER", param.RECIPE_VER));

            var recipeState = param.RECIPE_STATE.Contains('O') ? "O" : param.RECIPE_STATE;

            List<RecipeDraft> recipeDrafts = tnt.Select<RecipeDraft>(vtPar.ToArray())
                                                 .Where(o => o.RECIPE_STATE.Contains(recipeState))
                                                 .OrderByDescending(o => o.EQP_ID)
                                                 .ThenByDescending(o => o.MAIN_RECIPE_ID)
                                                 .ThenByDescending(o => o.RECIPE_VER)
                                                 .ThenByDescending(o => o.IS_SEQUENCE)
                                                 .ToList();

            return recipeDrafts;
        }

        /// <summary>
        /// BatchInsertRecipeLock
        /// </summary>
        /// <param name="recipeDraft"></param>
        /// <param name="byEqp"></param>
        /// <param name="newRecipeState"></param>
        /// <param name="ver"></param>
        /// <param name="timeKey"></param>
        /// <param name="curDate"></param>
        /// <returns></returns>
        public bool BatchInsertRecipeLock(RecipeDraft recipeDraft, bool byEqp, string newRecipeState, string ver, string timeKey, DateTime curDate)
        {
            string a = CommonConst.RECIPE_STATE.A.ToString();
            string n = CommonConst.RECIPE_STATE.N.ToString();
            string GUID = Guid.NewGuid().ToString();
            string eventName = newRecipeState == a ? "EnableRecipe" : "DisableRecipe";
            var bean = tnt.GetBean(_settings.ConnStr.DataBase.Key);

            TransactionHelper transactionHelper = new();

            RecipeDraft recipeDraftInFact = tnt.Select<RecipeDraft>(
                                                    ("RECIPE_ID", recipeDraft.RECIPE_ID),
                                                    ("MODEL_ID", recipeDraft.MODEL_ID),
                                                    ("EQP_ID", recipeDraft.EQP_ID),
                                                    ("PROD_TYPE", recipeDraft.PROD_TYPE),
                                                    ("RECIPE_VER", recipeDraft.RECIPE_VER))
                                                .Where(o => o.RECIPE_STATE.Equals(recipeDraft.RECIPE_STATE))
                                                .AsEnumerable()
                                                .FirstOrDefault();
            recipeDraftInFact.RECIPE_STATE = newRecipeState;
            recipeDraftInFact.REMARK = recipeDraft.REMARK;
            recipeDraftInFact.UPDATE_TIME = curDate;
            recipeDraftInFact.UPDATE_USER = recipeDraft.UPDATE_USER;

            transactionHelper.AddUpdateTrans<RecipeDraft>(recipeDraftInFact);

            RecipeHist recipeHist = new()
            {
                TIME_KEY = timeKey,
                RECIPE_ID = recipeDraft.RECIPE_ID,
                MODEL_ID = recipeDraft.MODEL_ID,
                EQP_ID = recipeDraft.EQP_ID,
                PROD_TYPE = recipeDraft.PROD_TYPE,
                RECIPE_VER = recipeDraft.RECIPE_VER,
                GUID = GUID,
                RECIPE_STATE = newRecipeState,
                //PROD_ID = recipeDraft.PROD_ID
                //PROC_PKG_ID = recipeDraft.PROC_PKG_ID
                UPLOAD_EQP_ID = recipeDraft.UPLOAD_EQP_ID ?? "",
                UPDATE_USER = recipeDraft.UPDATE_USER,
                EVENT_NAME = eventName,
                EVENT_TIME = curDate,
                MAIN_RECIPE_ID = recipeDraft.MAIN_RECIPE_ID,
                UPPER_RECIPE_ID = recipeDraft.UPPER_RECIPE_ID,
                LOGICAL_ID = recipeDraft.LOGICAL_ID,
                PHYSICAL_ID = recipeDraft.PHYSICAL_ID,
                SEQUENCE = recipeDraft.SEQUENCE,
                PRIORITY = recipeDraft.PRIORITY,
                CHAMBER_ID = recipeDraft.CHAMBER_ID,
            };
            transactionHelper.AddInsertTrans<RecipeHist>(recipeHist);

            if (!string.IsNullOrWhiteSpace(recipeDraft.RECIPE_ID) && !string.IsNullOrWhiteSpace(recipeDraft.EQP_ID) && !string.IsNullOrWhiteSpace(recipeDraft.RECIPE_VER))
            {
                Dictionary<string, object> dic = new Dictionary<string, object>();
                dic.Add("EVENT_TIME", curDate);
                dic.Add("EVENT_NAME", eventName);
                dic.Add("REMARK", recipeDraft.REMARK);
                string sqlStrUpd = bean.GetSpliceUpdateSql("RECIPE_GOLDEN_BODY_PARA_DRAFT", dic, ("MAIN_RECIPE_ID", OperatorType.Equal, recipeDraft.RECIPE_ID), ("EQP_ID", OperatorType.Equal, recipeDraft.EQP_ID), ("RECIPE_VER", OperatorType.Equal, recipeDraft.RECIPE_VER));

                RecipeGoldenBodyParaDraft rECIPE_GOLDEN_BODY_PARA_DRAFT = tnt.Select<RecipeGoldenBodyParaDraft>(("MAIN_RECIPE_ID", recipeDraft.MAIN_RECIPE_ID), ("EQP_ID", recipeDraft.EQP_ID), ("RECIPE_VER", recipeDraft.RECIPE_VER)).FirstOrDefault();
                string sqlStrIst = bean.GetSpliceInsertSql("RECIPE_GOLDEN_BODY_PARA_HIST", ("TIME_KEY", timeKey), ("RECIPE_ID", rECIPE_GOLDEN_BODY_PARA_DRAFT.RECIPE_ID), ("EQP_ID", rECIPE_GOLDEN_BODY_PARA_DRAFT.EQP_ID), ("PARA_ID", rECIPE_GOLDEN_BODY_PARA_DRAFT.PARA_ID),
                    ("CCODE", rECIPE_GOLDEN_BODY_PARA_DRAFT.CCODE), ("RECIPE_VER", rECIPE_GOLDEN_BODY_PARA_DRAFT.RECIPE_VER), ("PARA_NAME", rECIPE_GOLDEN_BODY_PARA_DRAFT.PARA_NAME), ("PARA_TYPE", rECIPE_GOLDEN_BODY_PARA_DRAFT.PARA_TYPE),
                    ("PARA_UNITS", rECIPE_GOLDEN_BODY_PARA_DRAFT.PARA_UNITS), ("PARA_VALUE", rECIPE_GOLDEN_BODY_PARA_DRAFT.PARA_VALUE), ("EVENT_NAME", rECIPE_GOLDEN_BODY_PARA_DRAFT.EVENT_NAME), ("EVENT_TIME", rECIPE_GOLDEN_BODY_PARA_DRAFT.EVENT_TIME), ("PARA_INDEX", rECIPE_GOLDEN_BODY_PARA_DRAFT.PARA_INDEX), ("MAIN_RECIPE_ID", rECIPE_GOLDEN_BODY_PARA_DRAFT.MAIN_RECIPE_ID)
                    );
                transactionHelper.AddSqlTrans(_settings.ConnStr.DataBase.Key, sqlStrUpd, ("MAIN_RECIPE_ID", recipeDraft.RECIPE_ID), ("EQP_ID", recipeDraft.EQP_ID), ("RECIPE_VER", recipeDraft.RECIPE_VER), ("EVENT_TIME", curDate), ("EVENT_NAME", eventName), ("REMARK", recipeDraft.REMARK));
                transactionHelper.AddSqlTrans(_settings.ConnStr.DataBase.Key, sqlStrIst, ("TIME_KEY", timeKey), ("RECIPE_ID", rECIPE_GOLDEN_BODY_PARA_DRAFT.RECIPE_ID), ("EQP_ID", rECIPE_GOLDEN_BODY_PARA_DRAFT.EQP_ID), ("PARA_ID", rECIPE_GOLDEN_BODY_PARA_DRAFT.PARA_ID),
                    ("CCODE", rECIPE_GOLDEN_BODY_PARA_DRAFT.CCODE), ("RECIPE_VER", rECIPE_GOLDEN_BODY_PARA_DRAFT.RECIPE_VER), ("PARA_NAME", rECIPE_GOLDEN_BODY_PARA_DRAFT.PARA_NAME), ("PARA_TYPE", rECIPE_GOLDEN_BODY_PARA_DRAFT.PARA_TYPE),
                    ("PARA_UNITS", rECIPE_GOLDEN_BODY_PARA_DRAFT.CCODE), ("PARA_VALUE", rECIPE_GOLDEN_BODY_PARA_DRAFT.RECIPE_VER), ("EVENT_NAME", rECIPE_GOLDEN_BODY_PARA_DRAFT.PARA_NAME), ("EVENT_TIME", rECIPE_GOLDEN_BODY_PARA_DRAFT.EVENT_TIME), ("PARA_INDEX", rECIPE_GOLDEN_BODY_PARA_DRAFT.PARA_INDEX), ("MAIN_RECIPE_ID", rECIPE_GOLDEN_BODY_PARA_DRAFT.MAIN_RECIPE_ID));
            }
            // MAIN_RECIPE
            if (newRecipeState == n)//锁定
            {
                //把删除recipe表
                Recipe recipeDel = new()
                {
                    RECIPE_ID = recipeDraft.RECIPE_ID,
                    MODEL_ID = recipeDraft.MODEL_ID,
                    EQP_ID = recipeDraft.EQP_ID,
                    PROD_TYPE = recipeDraft.PROD_TYPE,
                    RECIPE_VER = recipeDraft.RECIPE_VER
                };

                transactionHelper.AddDeleteTrans<Recipe>(recipeDel);
                if (!string.IsNullOrWhiteSpace(recipeDraft.RECIPE_ID) && !string.IsNullOrWhiteSpace(recipeDraft.EQP_ID) && !string.IsNullOrWhiteSpace(recipeDraft.RECIPE_VER))
                {
                    string sqlStrDel = $@"DELETE FROM RECIPE_GOLDEN_BODY_PARA
                                       WHERE MAIN_RECIPE_ID = '{recipeDraft.RECIPE_ID}' AND EQP_ID = '{recipeDraft.EQP_ID}' AND RECIPE_VER = '{recipeDraft.RECIPE_VER}'";
                    transactionHelper.AddSqlTrans(_settings.ConnStr.DataBase.Key, sqlStrDel);
                }
            }

            // 处理 SUB_RECIPES
            List<RecipeDraft> subRecipesInFact = tnt.SelectByOperator<RecipeDraft>(
                                                    ("RECIPE_ID", OperatorType.NotEqual, recipeDraft.RECIPE_ID)
                                                    , ("MAIN_RECIPE_ID", OperatorType.Equal, recipeDraft.RECIPE_ID)
                                                    , ("MODEL_ID", OperatorType.Equal, recipeDraft.MODEL_ID)
                                                    , ("EQP_ID", OperatorType.Equal, recipeDraft.EQP_ID)
                                                    , ("PROD_TYPE", OperatorType.Equal, recipeDraft.PROD_TYPE)
                                                    , ("RECIPE_VER", OperatorType.Equal, recipeDraft.RECIPE_VER)).Where(o => o.RECIPE_STATE.Equals(recipeDraft.RECIPE_STATE)).ToList();
            foreach (RecipeDraft subRecipe in subRecipesInFact)
            {
                if (newRecipeState == n)//锁定
                {
                    subRecipe.RECIPE_STATE = newRecipeState;
                    subRecipe.REMARK = recipeDraft.REMARK;
                    subRecipe.UPDATE_TIME = curDate;
                    subRecipe.UPDATE_USER = recipeDraft.UPDATE_USER;

                    transactionHelper.AddUpdateTrans<RecipeDraft>(subRecipe);

                    RecipeHist subRecipeHist = new()
                    {
                        TIME_KEY = timeKey,
                        RECIPE_ID = subRecipe.RECIPE_ID,
                        MODEL_ID = subRecipe.MODEL_ID,
                        EQP_ID = subRecipe.EQP_ID,
                        PROD_TYPE = subRecipe.PROD_TYPE,
                        RECIPE_VER = subRecipe.RECIPE_VER,
                        GUID = GUID,
                        RECIPE_STATE = newRecipeState,
                        UPLOAD_EQP_ID = subRecipe.UPLOAD_EQP_ID ?? "",
                        UPDATE_USER = recipeDraft.UPDATE_USER,
                        EVENT_NAME = eventName,
                        EVENT_TIME = curDate,
                        MAIN_RECIPE_ID = subRecipe.MAIN_RECIPE_ID,
                        UPPER_RECIPE_ID = subRecipe.UPPER_RECIPE_ID,
                        LOGICAL_ID = subRecipe.LOGICAL_ID,
                        PHYSICAL_ID = subRecipe.PHYSICAL_ID,
                        SEQUENCE = subRecipe.SEQUENCE,
                        PRIORITY = subRecipe.PRIORITY,
                        CHAMBER_ID = subRecipe.CHAMBER_ID,
                    };
                    transactionHelper.AddInsertTrans<RecipeHist>(subRecipeHist);

                    //把删除recipe表
                    Recipe subRecipeDel = new()
                    {
                        RECIPE_ID = subRecipe.RECIPE_ID,
                        MODEL_ID = subRecipe.MODEL_ID,
                        EQP_ID = subRecipe.EQP_ID,
                        PROD_TYPE = subRecipe.PROD_TYPE,
                        RECIPE_VER = subRecipe.RECIPE_VER
                    };

                    transactionHelper.AddDeleteTrans<Recipe>(subRecipeDel);
                }
                else if (newRecipeState == a)//解锁
                {
                    subRecipe.RECIPE_STATE = newRecipeState;
                    subRecipe.REMARK = recipeDraft.REMARK;

                    transactionHelper.AddUpdateTrans<RecipeDraft>(subRecipe);

                    RecipeHist subRecipeHist = new()
                    {
                        TIME_KEY = timeKey,
                        RECIPE_ID = subRecipe.RECIPE_ID,
                        MODEL_ID = subRecipe.MODEL_ID,
                        EQP_ID = subRecipe.EQP_ID,
                        PROD_TYPE = subRecipe.PROD_TYPE,
                        RECIPE_VER = subRecipe.RECIPE_VER,
                        GUID = GUID,
                        RECIPE_STATE = newRecipeState,
                        UPLOAD_EQP_ID = subRecipe.UPLOAD_EQP_ID ?? "",
                        UPDATE_USER = recipeDraft.UPDATE_USER,
                        EVENT_NAME = eventName,
                        EVENT_TIME = curDate,
                        MAIN_RECIPE_ID = subRecipe.MAIN_RECIPE_ID,
                        UPPER_RECIPE_ID = subRecipe.UPPER_RECIPE_ID,
                        LOGICAL_ID = subRecipe.LOGICAL_ID,
                        PHYSICAL_ID = subRecipe.PHYSICAL_ID,
                        SEQUENCE = subRecipe.SEQUENCE,
                        PRIORITY = subRecipe.PRIORITY,
                        CHAMBER_ID = subRecipe.CHAMBER_ID,
                    };
                    transactionHelper.AddInsertTrans<RecipeHist>(subRecipeHist);
                }
            }

            return transactionHelper.RunTransaction() > 0;
        }

        /// <summary>
        /// GetEqpModelApproverList
        /// </summary>
        /// <param name="modelId"></param>
        /// <returns></returns>
        public List<EqpModelApprover> GetEqpModelApproverList(string modelId)
        {
            List<ValueTuple<string, object>> vtPar = new();
            if (!string.IsNullOrWhiteSpace(modelId)) vtPar.Add(("MODEL_ID", modelId));

            var vtParAry = vtPar.ToArray();

            return tnt.Select<EqpModelApprover>(vtParAry);

        }

        /// <summary>
        /// GetRecipeHistList
        /// </summary>
        /// <param name="recipeId"></param>
        /// <param name="eqpId"></param>
        /// <param name="modelId"></param>
        /// <param name="prodType"></param>
        /// <param name="recipeState"></param>
        /// <param name="pageSize"></param>
        /// <param name="currPage"></param>
        /// <returns></returns>
        public Dictionary<string, object> GetRecipeHistList(string recipeId, string eqpId, string modelId, string prodType, string recipeState, int pageSize, int currPage)
        {
            Dictionary<string, object> dic = new Dictionary<string, object>  {
                            { "recordsTotal",0},
                            { "recordsFiltered", 0},
                            { "list", null },
                            { "IsOk", false },
                            { "Msg", "" }
            };
            int start = (currPage - 1) * pageSize;
            List<RecipeHist> rECIPE_HISTs = _dataCenter.QueryDataTable("GetRecipeHistList", "V200_0005",
                ("RECIPE_ID", recipeId),
                ("EQP_ID", eqpId),
                ("MODEL_ID", modelId),
                ("PROD_TYPE", prodType),
                ("RECIPE_STATE", recipeState)).ToList<RecipeHist>();

            var list = rECIPE_HISTs.Skip(start).Take(pageSize).ToList();
            dic["RecordsTotal"] = rECIPE_HISTs.Count;
            dic["recordsFiltered"] = list;
            dic["IsOk"] = false;
            return dic;
        }

        /// <summary>
        /// SendNormalMessage
        /// </summary>
        /// <param name="eqpId"></param>
        /// <param name="messageName"></param>
        /// <param name="eapId"></param>
        /// <param name="paraObj"></param>
        /// <param name="resultMessage"></param>
        /// <param name="detailMessage"></param>
        /// <returns></returns>
        public void SendNormalMessage(string eqpId, string messageName, string eapId, object paraObj, ref string resultMessage, ref string detailMessage)
        {
            try
            {
                string messageKey = TimeUtil.GetNowDateTime();
                string messageType = "Normal";

                string sendMessage = JsonUtil.WriteRequestJson(messageKey, eqpId, messageType, messageName, eapId, paraObj);

                string result = string.Empty;
                string resultDetail = string.Empty;
                //string errorMsg = string.Empty
                //string replyMsg = string.Empty
                //DataTable dt_Reply = new DataTable()

                var replyDataList = RcpSendMsg(sendMessage, eqpId);
                //var replyDataList = _msg.RpcSendMsg(sendMessage, eqpId)

                result = replyDataList.result;
                resultDetail = replyDataList.resultDetail;
                //errorMsg = replyDataList.errorMsg
                //dt_Reply = replyDataList.data

                resultMessage = result;
                detailMessage = resultDetail;
            }
            catch (Exception ex)
            {
                resultMessage = CommonConst.ReplyMSG.Result_N;
                Console.WriteLine(ex.Message);
            }
        }

        /// <summary>
        /// SendNormalMessage
        /// </summary>
        /// <param name="eqpId"></param>
        /// <param name="messageName"></param>
        /// <param name="eapId"></param>
        /// <param name="paraObj"></param>
        /// <param name="resultMessage"></param>
        /// <param name="detailMessage"></param>      
        /// <returns></returns>
        public void SendNormalMessage(string eqpId, string messageName, string eapId, object paraObj, ref string resultMessage, ref DataTable detailMessage)
        {
            try
            {
                string messageKey = TimeUtil.GetNowDateTime();
                string messageType = "Normal";

                string sendMessage = JsonUtil.WriteRequestJson(messageKey, messageType, messageName, eapId, paraObj);

                string result = string.Empty;
                //string resultDetail = string.Empty
                //string errorMsg = string.Empty
                //string replyMsg = string.Empty
                DataTable dt_Reply;

                var replyDataList = RcpSendMsg(sendMessage, eqpId);
                result = replyDataList.result;
                //resultDetail = replyDataList.resultDetail
                //errorMsg = replyDataList.errorMsg
                dt_Reply = replyDataList.data;

                resultMessage = result;
                detailMessage = dt_Reply;
            }
            catch (Exception ex)
            {
                resultMessage = CommonConst.ReplyMSG.Result_N;
                Console.WriteLine(ex.Message);
            }
        }

        /// <summary>
        /// SendNormalMessage
        /// </summary>
        /// <param name="eqpId"></param>
        /// <param name="messageName"></param>
        /// <param name="eapId"></param>
        /// <param name="svcId"></param>
        /// <param name="paraObj"></param>
        /// <param name="resultMessage"></param>
        /// <param name="detailMessage"></param>
        /// <param name="resultCheckDt"></param>
        /// <returns></returns>
        public void SendNormalMessage(string eqpId, string messageName, string eapId, string svcId, object paraObj, ref string resultMessage, ref string detailMessage, ref DataTable resultCheckDt)
        {
            try
            {
                string messageKey = TimeUtil.GetNowDateTime();
                string messageType = "Normal";

                //string sendMessage = JsonUtil.WriteRequestJson(messageKey, messageType, messageName, eapId, paraObj)
                string sendMessage = "";

                string result = string.Empty;
                string resultDetail = string.Empty;
                //string errorMsg = string.Empty
                //string replyMsg = string.Empty
                DataTable dt_Reply;

                if (!string.IsNullOrEmpty(svcId))
                {
                    sendMessage = JsonUtil.WriteRequestJson(messageKey, eqpId, messageType, messageName, eapId, paraObj);
                    var replyDataList = RcpSendMsg(sendMessage, eqpId, svcId);
                    result = replyDataList.result;
                    resultDetail = replyDataList.resultDetail;
                    //errorMsg = replyDataList.errorMsg
                    dt_Reply = replyDataList.data;

                    resultMessage = result;
                    detailMessage = resultDetail;
                    resultCheckDt = dt_Reply;
                }
                else
                {
                    sendMessage = JsonUtil.WriteRequestJson(messageKey, messageType, messageName, eapId, paraObj);
                    var replyDataList = RcpSendMsg(sendMessage, eqpId);
                    result = replyDataList.result;
                    resultDetail = replyDataList.resultDetail;
                    //errorMsg = replyDataList.errorMsg
                    //dt_Reply = replyDataList.data

                    resultMessage = result;
                    detailMessage = resultDetail;
                }
            }
            catch (Exception ex)
            {
                resultMessage = CommonConst.ReplyMSG.Result_N;
                Console.WriteLine(ex.Message);
            }
        }

        /// <summary>
        /// SendPPCMessage
        /// </summary>
        /// <param name="eqpId"></param>
        /// <param name="messageName"></param>
        /// <param name="eapId"></param>
        /// <param name="paraObj"></param>
        /// <param name="resultMessage"></param>
        /// <param name="detailMessage"></param>      
        /// <returns></returns>
        public void SendPPCMessage(string eqpId, string messageName, string eapId, object paraObj, ref string resultMessage, ref DataTable detailMessage)
        {
            try
            {
                string messageKey = TimeUtil.GetNowDateTime();
                string messageType = "PPCMessage";

                string sendMessage = JsonUtil.WriteRequestJson(messageKey, messageType, messageName, eapId, paraObj);

                string result = string.Empty;
                //string resultDetail = string.Empty
                //string errorMsg = string.Empty
                //string replyMsg = string.Empty
                DataTable dt_Reply;

                var replyDataList = RcpSendMsg(sendMessage, eqpId);
                result = replyDataList.result;
                //resultDetail = replyDataList.resultDetail
                //errorMsg = replyDataList.errorMsg
                dt_Reply = replyDataList.data;

                resultMessage = result;
                detailMessage = dt_Reply;
            }
            catch (Exception ex)
            {
                resultMessage = CommonConst.ReplyMSG.Result_N;
                Console.WriteLine(ex.Message);
            }
        }

        /// <summary>
        /// SendPPCMessage
        /// </summary>
        /// <param name="eqpId"></param>
        /// <param name="messageName"></param>
        /// <param name="eapId"></param>
        /// <param name="svcId"></param>
        /// <param name="paraObj"></param>
        /// <param name="resultMessage"></param>
        /// <param name="detailMessage"></param>
        /// <param name="resultCheckDt"></param>
        /// <returns></returns>
        public void SendPPCMessage(string eqpId, string messageName, string eapId, string svcId, object paraObj, ref string resultMessage, ref string detailMessage, ref DataSet resultCheckDt)
        {
            try
            {
                string messageKey = TimeUtil.GetNowDateTime();
                string messageType = "PPCMessage";

                string sendMessage = "";

                string result = string.Empty;
                string resultDetail = string.Empty;
                //string errorMsg = string.Empty
                //string replyMsg = string.Empty
                DataSet dt_Reply;

                if (!string.IsNullOrEmpty(svcId))
                {
                    sendMessage = JsonUtil.WriteRequestJson(messageKey, eqpId, messageType, messageName, eapId, paraObj);
                    var replyDataList = RcpSendMsgEx(sendMessage, eqpId, svcId);
                    result = replyDataList.result;
                    resultDetail = replyDataList.resultDetail;
                    //errorMsg = replyDataList.errorMsg
                    dt_Reply = replyDataList.data;

                    resultMessage = result;
                    detailMessage = resultDetail;
                    resultCheckDt = dt_Reply;
                }
                else
                {
                    sendMessage = JsonUtil.WriteRequestJson(messageKey, messageType, messageName, eapId, paraObj);
                    var replyDataList = RcpSendMsgEx(sendMessage, eqpId);
                    result = replyDataList.result;
                    resultDetail = replyDataList.resultDetail;
                    //errorMsg = replyDataList.errorMsg
                    //dt_Reply = replyDataList.data

                    resultMessage = result;
                    detailMessage = resultDetail;
                }
            }
            catch (Exception ex)
            {
                resultMessage = CommonConst.ReplyMSG.Result_N;
                Console.WriteLine(ex.Message);
            }
        }

        /// <summary>
        /// SendWmcMessage
        /// </summary>
        /// <param name="eqpId"></param>
        /// <param name="messageName"></param>
        /// <param name="eapId"></param>
        /// <param name="svcId"></param>
        /// <param name="paraObj"></param>
        /// <param name="result"></param>
        /// <param name="resultMsg"></param>
        /// <param name="resultDt"></param>    
        /// <returns></returns>
        public void SendWmcMessage(string eqpId, string messageName, string eapId, string svcId, object paraObj, ref string result, ref string resultMsg, ref DataTable resultDt)
        {
            try
            {
                string messageKey = TimeUtil.GetNowDateTime();
                string messageType = "WMCMessage";

                if (!string.IsNullOrEmpty(svcId))
                {
                    string sendMessage = JsonUtil.WriteRequestJson(messageKey, messageType, messageName, eapId, paraObj);
                    var replyDataList = RcpSendMsg(sendMessage, eqpId, svcId);
                    result = replyDataList.result;
                    resultMsg = replyDataList.resultDetail;
                    resultDt = replyDataList.data;
                }
                else
                {
                    string sendMessage = JsonUtil.WriteRequestJson(messageKey, messageType, messageName, eapId, paraObj);
                    var replyDataList = RcpSendMsg(sendMessage, eqpId);
                    result = replyDataList.result;
                    resultMsg = replyDataList.resultDetail;
                    resultDt = replyDataList.data;
                } 
            }
            catch (Exception ex)
            {
                result = CommonConst.ReplyMSG.Result_N;
                Console.WriteLine(ex.Message);
            }
        }

        /// <summary>
        /// RcpSendMsg
        /// 返回消息体为 DataTable
        /// </summary>
        /// <param name="requestEntity"></param>
        /// <param name="eqId"></param>
        /// <returns></returns>
        public ResponseEntity RcpSendMsg(string requestEntity, string eqId)
        {
            //根据EqpId获取ScnioId
            var scnioId = _msg.GetEqpScnioMapping(eqId);
            //组织消息体
            var res = _msg.RpcSendMsg(requestEntity, scnioId);
            if (!string.IsNullOrEmpty(res))
                return JsonConvert.DeserializeObject<ResponseEntity>(res);
            else
                return new ResponseEntity();
        }

        /// <summary>
        /// RcpSendMsg
        /// 返回消息体为 DataTable
        /// </summary>
        /// <param name="requestEntity"></param>
        /// <param name="eqId"></param>
        /// <param name="scnioId"></param>
        /// <returns></returns>
        public ResponseEntity RcpSendMsg(string requestEntity, string eqId, string scnioId)
        {
            //组织消息体
            var res = _msg.RpcSendMsg(requestEntity, scnioId);
            if (!string.IsNullOrEmpty(res))
                return JsonConvert.DeserializeObject<ResponseEntity>(res);
            else
                return new ResponseEntity();
        }

        /// <summary>
        /// RcpSendMsgEx
        /// 返回消息体为 DataSet
        /// </summary>
        /// <param name="requestEntity"></param>
        /// <param name="eqId"></param>
        /// <returns></returns>
        public ResponseEntityEx RcpSendMsgEx(string requestEntity, string eqId)
        {
            //根据EqpId获取ScnioId
            var scnioId = _msg.GetEqpScnioMapping(eqId);
            //组织消息体
            var res = _msg.RpcSendMsg(requestEntity, scnioId);
            if (!string.IsNullOrEmpty(res))
                return JsonConvert.DeserializeObject<ResponseEntityEx>(res);
            else
                return new ResponseEntityEx();
        }

        /// <summary>
        /// RcpSendMsgEx 
        /// 返回消息体为 DataSet
        /// </summary>
        /// <param name="requestEntity"></param>
        /// <param name="eqId"></param>
        /// <param name="scnioId"></param>
        /// <returns></returns>
        public ResponseEntityEx RcpSendMsgEx(string requestEntity, string eqId, string scnioId)
        {
            //组织消息体
            var res = _msg.RpcSendMsg(requestEntity, scnioId);
            if (!string.IsNullOrEmpty(res))
                return JsonConvert.DeserializeObject<ResponseEntityEx>(res);
            else
                return new ResponseEntityEx();
        }

    }
}
