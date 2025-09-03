using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Nebula.EAP.EC3I.WebApi.Authorization;
using Nebula.EAP.EC3I.WebApi.ExternalInterface;
using Nebula.EAP.EC3I.WebApi.Models;
using Nebula.EAP.EC3I.WebApi.Services;
using Nebula.Next.Common.Model;
using Nebula.Next.Common.Utilities;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using TNT.Engine.Utilities;
using Nebula.EAP.EC3I.WebApi.Models._ViewEntities;
using Nebula.Next.Common.RedisCommon;
using WebApiExtends.Logging;
using TNT.Engine.WebQuery;
using TNT.Engine;
using Nebula.EAP.EC3I.WebApi.Utilities;
using Newtonsoft.Json;
using System.Security.Claims;
using Microsoft.Net.Http.Headers;
using System.IO;

namespace Nebula.EAP.EC3I.WebApi.Controllers
{
    /// <summary>
    /// 配方相关Controller
    /// </summary>
    //[Authorize]
    [ApiController]
    [Route("api/[controller]/[action]")]
    [ApiExplorerSettings(GroupName = "RECIPE")]  
    public class RecipeController : ControllerBase
    {
        private readonly AppSettings _settings;
        private readonly RecipeSrv _recipeSrv;
        private readonly WebQueryCenter _dataCenter;
        private readonly MesSrv _mesSrv;

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="settings"></param>
        /// <param name="recipeSrv"></param>
        /// <param name="mesSrv"></param>
        /// <param name="dataCenter"></param>
        public RecipeController(IOptions<AppSettings> settings, [FromServices] RecipeSrv recipeSrv, [FromServices] MesSrv mesSrv, [FromServices] WebQueryCenter dataCenter)
        {
            _settings = settings.Value;
            _recipeSrv = recipeSrv;
            _dataCenter = dataCenter;
            _mesSrv = mesSrv;
        }

        private string UserId { get { return HttpContext.User.Claims.SingleOrDefault(c => c.Type == ClaimTypes.NameIdentifier)?.Value; } }

        #region Chamber 管理
        /// <summary>
        /// Chamber管理 获取列表数据
        /// </summary>
        /// <returns></returns>
        [Authorize(Roles = "CHAMBER|1,CHAMBER_RECIPE|1,WARMUP_RULE_SETTING|1")]
        [HttpPost]

        public IActionResult GetChamberList(EqpChamberQueryDto cstEqpChQry)
        {
            return Ok(_recipeSrv.DoGetChamberList(cstEqpChQry));
        }

        /// <summary>
        /// 保存 Chamber 数据
        /// </summary>
        /// <param name="cstEqpCh"></param>
        /// <returns></returns>
        [Authorize(Roles = "CHAMBER|1")]
        [HttpPost]
        public ActionResult SaveChamber(EqpChamber cstEqpCh)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(cstEqpCh.EQP_ID))
                {
                    return Ok(new JsonMessage() { isOk = false, status = Status.Fail, message = $"保存 Chamber 数据发生错误.错误内容:设备编号不能为空" });
                }
                if (string.IsNullOrWhiteSpace(cstEqpCh.CHAMBER_ID))
                {
                    return Ok(new JsonMessage() { isOk = false, status = Status.Fail, message = $"保存 Chamber 数据发生错误.错误内容:CHAMBER编号不能为空" });
                }
                bool saveRes = true;
                _recipeSrv.SaveChamber(cstEqpCh, UserId, true, ref saveRes);

                if (!saveRes)
                {
                    return Ok(new JsonMessage() { isOk = saveRes, status = Status.Fail, message = $"保存 Chamber 数据发生错误.错误内容:CHAMBER编号已经存在" });
                }
                return Ok(new JsonMessage() { isOk = true, status = Status.Succeed });
            }
            catch (Exception ex)
            {
                return Ok(new JsonMessage() { isOk = false, status = Status.Abnormity, message = $"保存 Chamber 数据发生异常.异常内容:{ex}" });
            }
        }

        /// <summary>
        /// 新增 Chamber 数据
        /// </summary>
        /// <param name="cstEqpCh"></param>
        /// <returns></returns>
        [Authorize(Roles = "CHAMBER|1")]
        [HttpPost]
        public ActionResult InsertChamber(EqpChamber cstEqpCh)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(cstEqpCh.EQP_ID))
                {
                    return Ok(new JsonMessage() { isOk = false, status = Status.Fail, message = $"新增 Chamber 数据发生错误.错误内容:设备编号不能为空" });
                }
                if (string.IsNullOrWhiteSpace(cstEqpCh.CHAMBER_ID))
                {
                    return Ok(new JsonMessage() { isOk = false, status = Status.Fail, message = $"新增 Chamber 数据发生错误.错误内容:CHAMBER编号不能为空" });
                }
                bool saveRes = true;
                _recipeSrv.SaveChamber(cstEqpCh, UserId, false, ref saveRes);

                if (!saveRes)
                {
                    return Ok(new JsonMessage() { isOk = saveRes, status = Status.Fail, message = $"新增 Chamber 数据发生错误.错误内容:CHAMBER编号已经存在" });
                }

                return Ok(new JsonMessage() { isOk = true, status = Status.Succeed });
            }
            catch (Exception ex)
            {
                return Ok(new JsonMessage() { isOk = false, status = Status.Abnormity, message = $"新增 Chamber 数据发生异常.异常内容:{ex}" });
            }
        }

        /// <summary>
        /// 删除 Chamber 数据
        /// </summary>
        /// <param name="cstEqpCh"></param>
        /// <returns></returns>
        [Authorize(Roles = "CHAMBER|1,CHAMBER_RECIPE|1")]
        [HttpPost]
        public ActionResult DelChamber(EqpChamber cstEqpCh)
        {
            try
            {
                _recipeSrv.DelChamber(cstEqpCh, UserId);

                return Ok(new JsonMessage() { isOk = true, status = Status.Succeed });
            }
            catch (Exception ex)
            {
                return Ok(new JsonMessage() { isOk = false, status = Status.Abnormity, message = $"删除 Chamber 数据发生异常.异常内容:{ex}" });
            }
        }
        #endregion

        #region RecipeUpload
        /// <summary>
        /// 获取枚举表ENUM_ID = RECIPE_ALIAS 的数据
        /// </summary>
        /// <param name="enumVal"></param>
        /// <returns></returns>
        [Authorize(Roles = "RECIPE_UPLOAD|1")]
        [HttpGet]
        public IActionResult GetRecipeAliasInfo(string enumVal)
        {
            Dictionary<string, object> dic = _recipeSrv.InitDic();
            List<EapEnumdef> enums = _recipeSrv.GetWEBQueryData("GetRecipeAliasInfo", _dataCenter.GetDefaultVer(), ("ENUM_VAL", enumVal)).ToList<EapEnumdef>();
            // 后台假分页
            dic["recordsTotal"] = enums.Count;
            dic["recordsFiltered"] = enums.Count;
            dic["list"] = enums;
            dic[CommonConst.ResultKey.IsOk] = true;
            return Ok(dic);
        }

        /// <summary>
        /// 获取最新版本的RECIPE_DRAFT信息
        /// </summary>
        /// <param name="recipeDraft"></param>
        /// <returns></returns>
        [Authorize(Roles = "RECIPE_UPLOAD|1")]
        [HttpPost]
        public IActionResult GetRecipeDraftList(RecipeDraft recipeDraft)
        {
            return Ok(_recipeSrv.GetRecipeDraftList(recipeDraft));
        }

        //[HttpPost]
        //public IActionResult UploadRecipeAction(RECIPE_PARAM_V draft)
        //{//
        //    draft.EVENT_USER = UserId
        //    return Ok(_recipeSrv.UploadRecipeAction(draft))

        //    //// 调试注释 20211119  实际发送 RPC 给 EAP 要求上传程序
        //    #region 模拟上传数据
        //    //RECIPE_DRAFT recipeDraft = new()
        //    //{//
        //    //    RECIPE_ID = draft.RECIPE_ID
        //    //    MODEL_ID = draft.MODEL_ID
        //    //    EQP_ID = "true".Equals(draft.UPLOAD_MOTHER_RECIPE) ? "ALL" : draft.EQP_ID
        //    //    PROD_TYPE = draft.PROD_TYPE
        //    //}//


        //    //string recipeVer = "001"
        //    //List<RECIPE_DRAFT> recipeDrafts = _recipeSrv.GetNewestRecipeDraft(recipeDraft)
        //    //if// (recipeDrafts.Count > 0) //代码审查需要
        //    //{//
        //    //    recipeVer = (recipeDrafts.Count + 1).ToString().PadLeft(3, '0')
        //    //}//

        //    //recipeDraft.RECIPE_VER = recipeVer
        //    //recipeDraft.UPLOAD_EQP_ID = draft.EQP_ID
        //    //recipeDraft.UPDATE_USER = UserId
        //    //recipeDraft.RECIPE_STATE = "A"
        //    //recipeDraft.UPDATE_TIME = DateTime.Now

        //    //bool res = _recipeSrv.SimulateRecipeUpload(recipeDraft)

        //    //DataTable resultCheckDt = new()  //  同 RECIPE_PARA_CHECK_HIST 表栏位
        //    //RECIPE_HIST param = new RECIPE_HIST()
        //    //param.MODEL_ID = draft.MODEL_ID
        //    //param.EQP_ID = draft.EQP_ID
        //    //param.PROD_TYPE = draft.PROD_TYPE
        //    //param.RECIPE_ID = draft.RECIPE_ID
        //    //param.UPDATE_USER = draft.EVENT_USER

        //    //string maxTimeKey = _recipeSrv.GetMaxTimeKeyInRecipeHist(param)

        //    ////// resultCheckDt 转成  RECIPE_PARA_CHECK_HIST
        //    ////resultCheckDt = _recipeSrv.SimulateGetCheckDt(maxTimeKey)

        //    //Dictionary<string, Object> resDicX = initialLayout(draft)

        //    //////Dictionary<string, Object> resDicX = initialLayout(draft)
        //    //////resDicX.Add("listInfo", resultCheckDt.ToList<RECIPE_PARA_CHECK_HIST>())
        //    ////dic[CommonConst.ResultKey.Dict] = resDicX
        //    ////dic[CommonConst.ResultKey.IsOk] = true
        //    ////dic[CommonConst.ResultKey.Msg] = "上传成功"
        //    //#endregion


        //    //// 后台假分页

        //    //dic[CommonConst.ResultKey.IsOk] = true
        //    //dic["ParaMap"] = resDicX

        //    //return Ok(dic)
        //    #endregion
        //}//

        /// <summary>
        /// 配方上传
        /// </summary>
        /// <param name="draft"></param>
        /// <returns></returns>
        [Authorize(Roles = "RECIPE_UPLOAD|1")]
        [HttpPost]
        public IActionResult UploadRecipeAction(RecipeParamV draft)//2022.11.15模拟成功上传功能（须在RECIPE_PARA_CHECK_HIST中添加模拟校验结果数据）
        {                                                             //2022.11.15 ,真实环境需用上面的注释方法并调试
            draft.EVENT_USER = UserId;
            return Ok(_recipeSrv.UploadRecipeAction(draft));

            /*//// 调试注释 20211119  实际发送 RPC 给 EAP 要求上传程序
            //// 模拟上传数据
            RECIPE_DRAFT recipeDraft = new()
            //{//
                RECIPE_ID = draft.RECIPE_ID,
                MODEL_ID = draft.MODEL_ID,
                EQP_ID = "true".Equals(draft.UPLOAD_MOTHER_RECIPE) ? "ALL" : draft.EQP_ID,
                PROD_TYPE = draft.PROD_TYPE
            //}//

            string recipeVer = "001"
            List<RECIPE_DRAFT> recipeDrafts = _recipeSrv.GetNewestRecipeDraft(recipeDraft)
            // if //(recipeDrafts.Count > 0) // 代码审查需要
            //{//
                recipeVer = (recipeDrafts.Count + 1).ToString().PadLeft(3, '0')
            //}//

            recipeDraft.RECIPE_VER = recipeVer
            recipeDraft.UPLOAD_EQP_ID = draft.EQP_ID
            recipeDraft.UPDATE_USER = UserId
            recipeDraft.RECIPE_STATE = "A"
            recipeDraft.UPDATE_TIME = DateTime.Now

            _recipeSrv.SimulateRecipeUpload(recipeDraft)

            //DataTable resultCheckDt = new()  //  同 RECIPE_PARA_CHECK_HIST 表栏位
            RECIPE_HIST param = new RECIPE_HIST()
            param.MODEL_ID = draft.MODEL_ID
            param.EQP_ID = draft.EQP_ID
            param.PROD_TYPE = draft.PROD_TYPE
            param.RECIPE_ID = draft.RECIPE_ID
            param.UPDATE_USER = draft.EVENT_USER

            //string maxTimeKey = _recipeSrv.GetMaxTimeKeyInRecipeHist(param)

            // resultCheckDt 转成  RECIPE_PARA_CHECK_HIST
            //resultCheckDt = _recipeSrv.SimulateGetCheckDt(maxTimeKey)

            Dictionary<string, Object> resDicX = new()
            Dictionary<string, object> dic = _recipeSrv.InitDic()
            //Dictionary<string, Object> resDicX = initialLayout(draft)
            //resDicX.Add("listInfo", resultCheckDt.ToList<RECIPE_PARA_CHECK_HIST>())
            resDicX.Add("listInfo", _recipeSrv.GetParamSpecList(param.MODEL_ID, "ALL", param.RECIPE_ID, param.PROD_TYPE, recipeVer))
            dic[CommonConst.ResultKey.Dict] = resDicX
            dic[CommonConst.ResultKey.IsOk] = true
            dic[CommonConst.ResultKey.Msg] = "上传成功"

            // 后台假分页
            dic[CommonConst.ResultKey.IsOk] = true
            dic["ParaMap"] = resDicX

            return Ok(dic) */
        }

        /// <summary>
        /// 配方上传前道
        /// </summary>
        /// <param name="draft"></param>
        /// <returns></returns>
        [HttpPost]
        public IActionResult UploadRecipeActionPre(RecipeParamV draft)
        {
            draft.EVENT_USER = UserId;
            return Ok(_recipeSrv.UploadRecipeActionPre(draft));
        }

        /// <summary>
        /// 更新枚举表ENUM_ID = RECIPE_ALIAS 的数据
        /// </summary>
        /// <param name="eapEnumdef"></param>
        /// <returns></returns>
        [Authorize(Roles = "RECIPE_UPLOAD|1")]
        [HttpPost]
        public IActionResult SaveMdmRecipeIdAlias(EapEnumdef eapEnumdef)
        {
            Dictionary<string, object> dic = _recipeSrv.InitDic();
            eapEnumdef.ENUM_ID = "RECIPE_ALIAS";

            int res = _recipeSrv.Save(eapEnumdef);
            string msg = res > 0 ? "Update sucess" : "Update fail";
            dic[CommonConst.ResultKey.IsOk] = res > 0;
            dic[CommonConst.ResultKey.Msg] = msg;
            return Ok(dic);
        }
        #endregion

        #region RecipeDownload
        /// <summary>
        /// 根据条件获取配方下拉框数据
        /// </summary>
        /// <param name="modelId"></param>
        /// <param name="eqpId"></param>
        /// <returns></returns>
        [Authorize(Roles = "RECIPE_APPROVE_PRE|1,RECIPE_DOWNLOAD|1,RECIPE_VER_DOWNLOAD|1")]
        [HttpGet]
        public IActionResult InitComboRecipeList(string modelId, string eqpId)
        {
            Dictionary<string, object> dic = _recipeSrv.InitDic();

            List<Recipe> recipeList = _recipeSrv.GetWEBQueryData("GetRecipeIDListFromDraft4Approve", _dataCenter.GetDefaultVer(),
                ("MODEL_ID", modelId), ("EQP_ID", eqpId))?.ToList<Recipe>();
            if (recipeList == null || recipeList.Count == 0)
            {
                dic[CommonConst.ResultKey.IsOk] = false;
                dic[CommonConst.ResultKey.Msg] = "未查找到对应机台程序名称";
                return Ok(dic);
            }
            // 后台假分页
            dic["recordsTotal"] = recipeList.Count;
            dic["recordsFiltered"] = recipeList.Count;
            dic["list"] = recipeList;
            dic[CommonConst.ResultKey.IsOk] = true;

            return Ok(dic);
        }

        /// <summary>
        /// 枚举表获取产品型号下拉框数据
        /// </summary>
        /// <returns></returns>
        [Authorize(Roles = "RECIPE_DOWNLOAD|1,RECIPE_VER_DOWNLOAD|1,RECIPE_UPLOAD|1")]
        [HttpGet]
        public IActionResult InitComboProdType()
        {
            Dictionary<string, object> dic = _recipeSrv.InitDic();

            #region E FORM
            //GetEnumInfoList  0005

            List<EapEnumdef> eqpTypeList = _recipeSrv.GetWEBQueryData("GetEnumInfoList", "V200_0005").ToList<EapEnumdef>();
            if (eqpTypeList == null || eqpTypeList.Count == 0)
            {
                dic[CommonConst.ResultKey.IsOk] = false;
                dic[CommonConst.ResultKey.Msg] = "未查找到配方型号数据";
                return Ok(dic);
            }
            #endregion

            dic["recordsTotal"] = eqpTypeList.Count;
            dic["recordsFiltered"] = eqpTypeList.Count;
            dic["list"] = eqpTypeList;
            dic[CommonConst.ResultKey.IsOk] = true;

            return Ok(dic);
        }

        /// <summary>
        /// 配方SETUP下载
        /// </summary>
        /// <param name="eqpType"></param>
        /// <param name="modelId"></param>
        /// <param name="eqpId"></param>
        /// <param name="recipeId"></param>
        /// <param name="prodType"></param>
        /// <returns></returns>
        [HttpGet]
        public IActionResult GetRecipeList4Download(string eqpType, string modelId, string eqpId, string recipeId, string prodType)
        {
            return Ok(_recipeSrv.GetRecipeList4Download(eqpType, modelId, eqpId, recipeId, prodType));
        }

        /// <summary>
        /// 配方查询 仅用于配方下载页面 
        /// </summary>
        /// <param name="eqpType"></param>
        /// <param name="modelId"></param>
        /// <param name="eqpId"></param>
        /// <param name="recipeId"></param>
        /// <param name="prodType"></param>
        /// <returns></returns>
        [Authorize(Roles = "RECIPE_DOWNLOAD|1")]
        [HttpGet]
        public IActionResult GetRecipeListDownload(string eqpType, string modelId, string eqpId, string recipeId, string prodType)
        {
            return Ok(_recipeSrv.GetRecipeListDownload(eqpType, modelId, eqpId, recipeId, prodType));
        }

        /// <summary>
        /// recipeLock页面使用，暂时未使用该页面
        /// </summary>
        /// <param name="modelId"></param>
        /// <param name="eqpId"></param>
        /// <returns></returns>
        [HttpGet]
        public IActionResult GetRecipeID(string modelId, string eqpId)
        {
            Dictionary<string, object> dic = new Dictionary<string, object>
            {
                { CommonConst.ResultKey.IsOk, false},
                { CommonConst.ResultKey.Msg, null },
                { "list", null}
            };

            try
            {
                var dt = _recipeSrv.GetWEBQueryData("GetRecipeID", _dataCenter.GetDefaultVer(),
                            ("MODEL_ID", modelId),
                            ("EQP_ID", eqpId))
                            .ToList<Recipe>().Select(p => new { p.RECIPE_ID });

                dic[CommonConst.ResultKey.IsOk] = true;
                dic["list"] = dt;
            }
            catch (Exception ex)
            {
                dic[CommonConst.ResultKey.IsOk] = false;
                dic[CommonConst.ResultKey.Msg] = ex.Message;
            }
            return Ok(dic);
        }

        /// <summary>
        /// 模糊查询，专门查询，不做他用
        /// </summary>
        /// <param name="eqpType"></param>
        /// <param name="modelId"></param>
        /// <param name="eqpId"></param>
        /// <param name="recipeId"></param>
        /// <param name="prodType"></param>
        /// <returns></returns>
        [HttpGet]
        public IActionResult GetRecipeList4DownloadSetup(string eqpType, string modelId, string eqpId, string recipeId, string prodType)
        {
            return Ok(_recipeSrv.GetRecipeList4DownloadSetup(eqpType, modelId, eqpId, recipeId, prodType));
        }

        /// <summary>
        /// 配方版本下载页面 将配方下载到机台功能
        /// </summary>
        /// <param name="draft"></param>
        /// <returns></returns>
        [Authorize(Roles = "RECIPE_DOWNLOAD|1,RECIPE_VER_DOWNLOAD|1")]
        [HttpPost]
        public IActionResult DownloadRecipeAction(RecipePv draft)
        {
            return Ok(_recipeSrv.DownloadRecipeAction(draft, UserId));
        }

        /// <summary>
        /// 暂时未使用该方法
        /// </summary>
        /// <param name="draft"></param>
        /// <returns></returns>
        [HttpPost]
        public IActionResult DownloadRecipeAction4Setup(RecipePv draft)
        {
            return Ok(_recipeSrv.DownloadRecipeAction4Setup(draft, UserId));
        }

        /// <summary>
        /// 参数查询 按钮
        /// </summary>
        /// <param name="draft"></param>
        /// <returns></returns>
        [Authorize(Roles = "RECIPE_DOWNLOAD|1,RECIPE_VER_DOWNLOAD|1")]
        [HttpPost]
        public IActionResult GetRecipeParaCheckInfo(RecipeDraft draft)
        {
            return Ok(_recipeSrv.GetRecipeParaCheckInfo(draft));
        }
        #endregion

        #region RecipeDownloadByVer 配方版本下载
        /// <summary>
        /// 配方版本下载/配方配置上传 查询 按钮
        /// </summary>
        /// <param name="eqpType"></param>
        /// <param name="modelId"></param>
        /// <param name="eqpId"></param>
        /// <param name="recipeId"></param>
        /// <param name="recipeState"></param>
        /// <returns></returns>
        [Authorize(Roles = "RECIPE_VER_DOWNLOAD|1")]
        [HttpGet]
        public IActionResult GetRecipeList4Download8Ver(string eqpType, string modelId, string eqpId, string recipeId, string recipeState)
        {
            Dictionary<string, object> dic = _recipeSrv.InitDic();

            Recipe recipe = new Recipe();
            recipe.EQP_ID = CommonConst.ModelList.Contains(modelId) ? eqpId : "ALL";
            recipe.MODEL_ID = modelId;
            recipe.RECIPE_ID = recipeId;
            recipe.RECIPE_STATE = recipeState;

            // GetRecipeDraftList  0001
            List<RecipeDraft> col = _recipeSrv.GetWEBQueryData("GetRecipeDraftList", _dataCenter.GetDefaultVer(), ("MODEL_ID", modelId), ("EQP_ID", eqpId), ("RECIPE_ID", recipeId), ("RECIPE_STATE", recipeState)).ToList<RecipeDraft>();

            if (col != null && col.Count > 0)
            {
                dic["recordsTotal"] = col.Count;
                dic["recordsFiltered"] = col.Count;
                dic["list"] = col;
                dic[CommonConst.ResultKey.IsOk] = true;
                dic[CommonConst.ResultKey.Msg] = "";
            }
            else
            {
                dic[CommonConst.ResultKey.IsOk] = false;
                dic[CommonConst.ResultKey.Msg] = "没有此程序，尝试更换条件后重新查询！";
            }

            return Ok(dic);
        }

        /// <summary>
        /// 配方配置上传页面  下载功能
        /// </summary>
        /// <param name="draft"></param>
        /// <returns></returns>
        [HttpPost]
        public IActionResult DownloadRecipeAction8Ver(RecipeParamV draft)
        {
            Dictionary<string, object> dic = _recipeSrv.InitDic();

            if (!"Y".Equals(draft.RECIPE_STATE))
            {
                dic[CommonConst.ResultKey.IsOk] = false;
                dic[CommonConst.ResultKey.Msg] = "版本未审核通过";
            }

            draft.UPDATE_USER = UserId;
            draft.EVENT_NAME = "UploadData";

            string result = string.Empty;
            string resultDetail = string.Empty;

            //GetEapID  0001
            //string eapID = _recipeSrv.GetWEBQueryDataScalar("GetEapID", _dataCenter.GetDefaultVer(), ("EQP_ID", draft.EQP_ID))

            draft.DOWN_EQP_ID = draft.EQP_ID;
            _recipeSrv.SendNormalMessage(draft.DOWN_EQP_ID, "RecipeDownload", "", draft, ref result, ref resultDetail);
            dic[CommonConst.ResultKey.IsOk] = CommonConst.ReplyMSG.Result_Y.Equals(result);
            dic[CommonConst.ResultKey.Msg] = result == null ? "TimeOut, No Data!" : resultDetail; //"未实现方法" //"下载成功"

            return Ok(dic);
        }
        #endregion

        #region RecipeApprove
        /// <summary>
        /// 暂时未使用
        /// </summary>
        /// <param name="modelId"></param>
        /// <param name="eqpId"></param>
        /// <param name="version"></param>
        /// <returns></returns>
        [HttpGet]
        public IActionResult GetRecipeList(string modelId, string eqpId, string version)
        {
            Dictionary<string, object> dic = new Dictionary<string, object>
            {
                { CommonConst.ResultKey.IsOk, false},
                { CommonConst.ResultKey.Msg, null },
                { "list", null}
            };
            try
            {
                var dt = _recipeSrv.GetWEBQueryData("GetRecipeList", version,
                            ("MODEL_ID", modelId),
                            ("EQP_ID", eqpId))
                            .ToList<Recipe>().Select(p => new { p.RECIPE_ID });

                dic[CommonConst.ResultKey.IsOk] = true;
                dic["list"] = dt;
            }
            catch (Exception ex)
            {
                dic[CommonConst.ResultKey.IsOk] = false;
                dic[CommonConst.ResultKey.Msg] = ex.Message;
            }
            return Ok(dic);
        }

        /// <summary>
        /// 从RECIPE_DRAFT表中获取对应机型或机台的RECIPE_ID列表
        /// </summary>
        /// <param name="modelId"></param>
        /// <param name="eqpId"></param>
        /// <returns></returns>
        [Authorize(Roles = "RECIPE_APPROVE|1")]
        [HttpGet]
        public IActionResult GetRecipeIDListFromDraft4Approve(string modelId, string eqpId)
        {
            Dictionary<string, object> dic = new Dictionary<string, object>
            {
                { CommonConst.ResultKey.IsOk, false},
                { CommonConst.ResultKey.Msg, null },
                { "list", null}
            };

            try
            {
                var dt = _recipeSrv.GetWEBQueryData("GetRecipeIDListFromDraft4Approve", _dataCenter.GetDefaultVer(), ("MODEL_ID", modelId), ("EQP_ID", eqpId)).ToList<Recipe>().Select(p => new { p.RECIPE_ID });

                dic[CommonConst.ResultKey.IsOk] = true;
                dic["list"] = dt;
            }
            catch (Exception ex)
            {
                dic[CommonConst.ResultKey.IsOk] = false;
                dic[CommonConst.ResultKey.Msg] = ex.Message;
            }
            return Ok(dic);
        }

        /// <summary>
        /// 获取配方版本
        /// 程序审核、程序审核-前道、recipeLock、程序设置等前端页面使用
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [Authorize(Roles = "RECIPE_APPROVE_PRE|1,RECIPE_APPROVE|1,")]
        [HttpPost]
        public IActionResult GetRecipeVerList(Recipe param)
        {
            Dictionary<string, object> dic = new Dictionary<string, object>
            {
                { CommonConst.ResultKey.IsOk, false},
                { CommonConst.ResultKey.Msg ,null },
                { "list", null }
            };

            try
            {
                var dt = _recipeSrv.GetWEBQueryData("GetRecipeVerList", _dataCenter.GetDefaultVer(), ("RECIPE_ID", param.RECIPE_ID), ("EQP_ID", param.EQP_ID), ("MODEL_ID", param.MODEL_ID)).ToList<Recipe>().Select(x => new { x.RECIPE_VER });

                dic[CommonConst.ResultKey.IsOk] = true;
                dic["list"] = dt;
            }
            catch (Exception ex)
            {
                dic[CommonConst.ResultKey.IsOk] = false;
                dic[CommonConst.ResultKey.Msg] = ex.Message;
            }
            return Ok(dic);
        }

        /// <summary>
        /// 机台配方查询
        /// </summary>
        /// <param name="draft"></param>
        /// <returns></returns>
        [Authorize(Roles = "RECIPE_UPLOAD|1")]
        [HttpPost]
        public IActionResult GetRecipeListAction(RecipePv draft)
        {
            Dictionary<string, object> dic = _recipeSrv.InitDic();

            draft.UPDATE_USER = UserId;
            draft.EVENT_NAME = UserId;
            draft.EVENT_USER = UserId;
            draft.EQP_ID = draft.DOWN_EQP_ID;
            string result = string.Empty;
            string resultDetail = string.Empty;
            DataTable resultCheckDt = new();

            _recipeSrv.SendNormalMessage(draft.DOWN_EQP_ID, "GetRecipeList", "", "", draft, ref result, ref resultDetail, ref resultCheckDt);
            dic[CommonConst.ResultKey.IsOk] = CommonConst.ReplyMSG.Result_Y.Equals(result);
            dic[CommonConst.ResultKey.Msg] = resultDetail;

            return Ok(dic);
        }

        /// <summary>
        /// 审核流程查看
        /// 程序审核、程序审核-前道、recipeLock等页面使用
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [Authorize(Roles = "RECIPE_APPROVE_PRE|1,RECIPE_APPROVE|1")]
        [HttpPost]
        public IActionResult QueryRecipeListApprove(MainRecipeParam param)
        {
            return Ok(_recipeSrv.QueryRecipeListApprove(param));
        }

        /// <summary>
        /// 三级审核
        /// 目前和一键审核除了方法名不一样，其余都一样
        /// 代码审查，只能保留一个，故保留本方法ApproveRecipe
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [Authorize(Roles = "RECIPE_APPROVE_PRE|1,RECIPE_APPROVE|1,")]
        [HttpPost]
        public IActionResult ApproveRecipe(ViewRecipeDraftV param)
        {
            Dictionary<string, object> dic = new Dictionary<string, object>
            {
                { CommonConst.ResultKey.IsOk, false },
                { CommonConst.ResultKey.Msg, null },
            };
            try
            {

                bool result = false;
                string timeKey = TimeUtil.GetNowDateTime();
                string msg = string.Empty;
                //三级审批流程

                //直接母程序审批，by机台，by机型都可以
                result = _recipeSrv.ApproveRecipeByModel(ref msg, param, timeKey, UserId);

                dic[CommonConst.ResultKey.IsOk] = result;
                dic[CommonConst.ResultKey.Msg] = msg;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
                dic[CommonConst.ResultKey.IsOk] = false;
                dic[CommonConst.ResultKey.Msg] = ex.Message;
            }
            return Ok(dic);
        }

        /// <summary>
        /// 程序审核-前道 页面的程序审核功能
        /// 参考扬哥的代码来修改 20221013
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [Authorize(Roles = "RECIPE_APPROVE_PRE|1")]

        [HttpPost]
        public IActionResult ApproveRecipeFab(ViewRecipeDraftV param)
        {
            Dictionary<string, object> dic = new Dictionary<string, object>
            {
                { CommonConst.ResultKey.IsOk, false },
                { CommonConst.ResultKey.Msg, null },
            };
            try
            {

                bool result = false;
                string timeKey = TimeUtil.GetNowDateTime();
                string msg = string.Empty;
                //三级审批流程

                //直接母程序审批，by机台，by机型都可以
                result = _recipeSrv.ApproveRecipeByModelFab(ref msg, param, timeKey, UserId);

                //扬哥改的用于Fab 程序审核-前道的程序审核

                dic[CommonConst.ResultKey.IsOk] = result;
                dic[CommonConst.ResultKey.Msg] = msg;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
                dic[CommonConst.ResultKey.IsOk] = false;
                dic[CommonConst.ResultKey.Msg] = ex.Message;
            }
            return Ok(dic);
        }

        /// <summary>
        /// 程序审核页面使用
        /// </summary>
        /// <param name="modelId"></param>
        /// <param name="eqpId"></param>
        /// <param name="recipeId"></param>
        /// <param name="prodType"></param>
        /// <param name="recipeVer"></param>
        /// <returns></returns>
        [Authorize(Roles = "RECIPE_APPROVE_PRE|1")]
        [HttpGet]
        public IActionResult GetParamSpecList(string modelId, string eqpId, string recipeId, string prodType, string recipeVer)
        {
            return Ok(_recipeSrv.GetParamSpecList(modelId, eqpId, recipeId, prodType, recipeVer));
        }

        /// <summary>
        /// 程序设置页面使用
        /// </summary>
        /// <param name="modelId"></param>
        /// <param name="eqpId"></param>
        /// <param name="recipeId"></param>
        /// <param name="prodType"></param>
        /// <param name="recipeVer"></param>
        /// <returns></returns>
        [HttpGet]
        public IActionResult GetParamSpecListPre(string modelId, string eqpId, string recipeId, string prodType, string recipeVer)
        {
            Dictionary<string, object> dic = new Dictionary<string, object>
            {
                { CommonConst.ResultKey.IsOk, false },
                { CommonConst.ResultKey.Msg, null },
                { CommonConst.ResultKey.List, null }
            };
            try
            {
                bool result = false;
                string msg = string.Empty;

                // 查询 RECIPE_GOLDEN_BODY_PARA
                RecipeParamV draft = new()
                {
                    RECIPE_ID = recipeId,
                    EQP_ID = eqpId,
                    RECIPE_VER = recipeVer
                };
                List<RecipeGoldenBodyParaDraftPrevious> recipeGoldenBodyParas = _recipeSrv.GetRecipeGoldenBodyParasWithPreVal(draft);

                if (recipeGoldenBodyParas == null || recipeGoldenBodyParas.Count < 1)
                {
                    msg = "RecipeParaSpec为空!";
                }
                else
                {
                    result = true;
                }

                dic[CommonConst.ResultKey.List] = recipeGoldenBodyParas;
                dic[CommonConst.ResultKey.IsOk] = result;
                dic[CommonConst.ResultKey.Msg] = msg;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
                dic[CommonConst.ResultKey.IsOk] = false;
                dic[CommonConst.ResultKey.Msg] = ex.Message;
            }
            return Ok(dic);

        }

        /// <summary>
        /// 程序审核-前道 页面使用
        /// </summary>
        /// <param name="modelId"></param>
        /// <returns></returns>
        [Authorize(Roles = "RECIPE_APPROVE_PRE|1")]
        [HttpGet]
        public IActionResult GetEqpModelApprovers(string modelId)
        {
            Dictionary<string, object> dic = new Dictionary<string, object>
            {
                { CommonConst.ResultKey.RecordsTotal,0},
                { CommonConst.ResultKey.RecordsFiltered, 0},
                { CommonConst.ResultKey.List, null },
                { CommonConst.ResultKey.IsOk, false},
                { CommonConst.ResultKey.Msg, null }
            };
            try
            {
                var eqpModelApprovers = _recipeSrv.GetEqpModelApproverList(modelId).ToList<EqpModelApprover>();

                dic[CommonConst.ResultKey.RecordsTotal] = eqpModelApprovers.Count;
                dic[CommonConst.ResultKey.List] = eqpModelApprovers;
                dic[CommonConst.ResultKey.IsOk] = true;
                dic[CommonConst.ResultKey.Msg] = "";
            }
            catch (Exception ex)
            {
                dic[CommonConst.ResultKey.IsOk] = false;
                dic[CommonConst.ResultKey.Msg] = ex.Message;
            }

            return Ok(dic);

        }
        #endregion

        #region RecipeInterlock
        /// <summary>
        /// recipeLock页面使用
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        [HttpPost]
        public ActionResult LockRecipe(RecipeHist data)
        {
            return Ok(_recipeSrv.LockRecipe(data));
        }
        #endregion

        #region RecipePriority 配方优先级管理
        /// <summary>
        /// 获取 配方优先级列表
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        //[Authorize("Permission")]
        public IActionResult GetEqpRecipeChamberList(EqpRecipeChamberQueryDto eqpRecipeChQry)
        {
            return Ok(_recipeSrv.DoGetEqpRecipeChamberList(eqpRecipeChQry));
        }

        /// <summary>
        /// 获取 配方优先级列表 BY eqpId
        /// </summary>
        /// <returns></returns>
        [Authorize(Roles = "CHAMBER_RECIPE|1,WARMUP_RULE_SETTING|1")]
        [HttpGet]
        public IActionResult GetChamberListByEqpId(string eqpId)
        {
            Dictionary<string, object> dic = _recipeSrv.InitDic();
            try
            {
                List<EqpChamber> col = _recipeSrv.GetChamberList(new EqpChamberQueryDto() { EQP_ID = eqpId }).ToList<EqpChamber>();
                if (col != null && col.Count > 0)
                {
                    dic["recordsTotal"] = col.Count;
                    dic["list"] = col;
                    dic["IsOk"] = true;
                    dic["Msg"] = "";
                    return Ok(dic);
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
            return Ok(dic);
        }

        /// <summary>
        /// 获取 配方列表 ByEqp
        /// </summary>
        /// <returns></returns>
        [Authorize(Roles = "CHAMBER_RECIPE|1")]
        [HttpGet]
        public IActionResult GetRecipeListByEqpId(string eqpId)
        {
            Dictionary<string, object> dic = _recipeSrv.InitDic();

            EqpRecipeChamberQueryDto eqpRecipeChQry = new EqpRecipeChamberQueryDto() { EQP_ID = eqpId };

            List<Recipe> col = new List<Recipe>();
            try
            {
                col = _recipeSrv.GetEqpRecipeChamberList(eqpRecipeChQry).ToList<Recipe>();

                if (col != null && col.Count > 0)
                {
                    /*var colConfigPage = col.OrderByDescending(o => o.MODEL_ID)
                                           .ThenByDescending(p => p.EQP_ID)
                                           .Select(a => new { a.MODEL_ID, a.EQP_ID, a.RECIPE_ID, a.LOGICAL_ID })
                                           .ToList()*/

                    dic["recordsTotal"] = col.Count;
                    dic["list"] = col;
                    dic["IsOk"] = true;
                    dic["Msg"] = "";

                    return Ok(dic);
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

            return Ok(dic);
        }

        /// <summary>
        /// 保存 Chamber 数据
        /// </summary>
        /// <param name="cstEqpCh"></param>
        /// <returns></returns>
        [HttpPost]
        public ActionResult SaveRecipeChamber(RecipeChamberSbmt cstEqpCh)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(cstEqpCh.EQP_ID))
                {
                    return Ok(new JsonMessage() { isOk = false, status = Status.Fail, message = $"保存 RecipeChamber 数据发生错误.错误内容:设备编号不能为空" });
                }
                if (cstEqpCh.CHAMBER_LIST.Length <= 0)
                {
                    return Ok(new JsonMessage() { isOk = false, status = Status.Fail, message = $"保存 RecipeChamber 数据发生错误.错误内容:CHAMBER编号不能为空" });
                }
                bool saveRes = true;
                _recipeSrv.SaveRecipeChamber(cstEqpCh, UserId, true, ref saveRes);

                if (!saveRes)
                {
                    return Ok(new JsonMessage() { isOk = saveRes, status = Status.Fail, message = $"保存 RecipeChamber 数据发生错误.错误内容:CHAMBER编号已经存在" });
                }

                return Ok(new JsonMessage() { isOk = true, status = Status.Succeed });
            }
            catch (Exception ex)
            {
                return Ok(new JsonMessage() { isOk = false, status = Status.Abnormity, message = $"保存 RecipeChamber 数据发生异常.异常内容:{ex}" });
            }
        }

        /// <summary>
        /// 新增 Chamber 数据
        /// </summary>
        /// <param name="cstEqpCh"></param>
        /// <returns></returns>
        [HttpPost]
        public ActionResult InsertRecipeChamber(RecipeChamberSbmt cstEqpCh)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(cstEqpCh.EQP_ID))
                {
                    return Ok(new JsonMessage() { isOk = false, status = Status.Fail, message = $"新增 RecipeChamber 数据发生错误.错误内容:设备编号不能为空" });
                }
                if (string.IsNullOrWhiteSpace(cstEqpCh.MODEL_ID))
                {
                    return Ok(new JsonMessage() { isOk = false, status = Status.Fail, message = $"新增 RecipeChamber 数据发生错误.错误内容:MODEL编号不能为空" });
                }
                bool saveRes = true;
                _recipeSrv.SaveRecipeChamber(cstEqpCh, UserId, false, ref saveRes);

                if (!saveRes)
                {
                    return Ok(new JsonMessage() { isOk = saveRes, status = Status.Fail, message = $"新增 RecipeChamber 数据发生错误.错误内容:CHAMBER编号已经存在" });
                }

                return Ok(new JsonMessage() { isOk = true, status = Status.Succeed });
            }
            catch (Exception ex)
            {
                return Ok(new JsonMessage() { isOk = false, status = Status.Abnormity, message = $"新增 RecipeChamber 数据发生异常.异常内容:{ex}" });
            }
        }

        /// <summary>
        /// 删除 Chamber 数据
        /// </summary>
        /// <param name="cstEqpCh"></param>
        /// <returns></returns>
        [Authorize(Roles = "CHAMBER_RECIPE|1")]
        [HttpPost]
        public ActionResult DelRecipeChamber(RecipeChamberSbmt cstEqpCh)
        {
            try
            {
                _recipeSrv.DelRecipeChamber(cstEqpCh, UserId);

                return Ok(new JsonMessage() { isOk = true, status = Status.Succeed });
            }
            catch (Exception ex)
            {
                return Ok(new JsonMessage() { isOk = false, status = Status.Abnormity, message = $"删除 Chamber 数据发生异常.异常内容:{ex}" });
            }
        }

        /// <summary>
        /// 排序 Chamber 数据
        /// </summary>
        /// <param name="cstEqpCh"></param>
        /// <returns></returns>
        [HttpPost]
        public ActionResult SortChamberRecipe(RecipeChamberSbmt cstEqpCh)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(cstEqpCh.EQP_ID))
                {
                    return Ok(new JsonMessage() { isOk = false, status = Status.Fail, message = $"排序 ChamberRecipe 数据发生错误.错误内容:设备编号不能为空" });
                }
                if (string.IsNullOrWhiteSpace(cstEqpCh.MODEL_ID))
                {
                    return Ok(new JsonMessage() { isOk = false, status = Status.Fail, message = $"排序 ChamberRecipe 数据发生错误.错误内容:设备型号不能为空" });
                }
                if (string.IsNullOrWhiteSpace(cstEqpCh.RECIPE_ID))
                {
                    return Ok(new JsonMessage() { isOk = false, status = Status.Fail, message = $"排序 ChamberRecipe 数据发生错误.错误内容:配方编号不能为空" });
                }
                if (string.IsNullOrWhiteSpace(cstEqpCh.PROD_TYPE))
                {
                    return Ok(new JsonMessage() { isOk = false, status = Status.Fail, message = $"排序 ChamberRecipe 数据发生错误.错误内容:配方类型不能为空" });
                }
                if (string.IsNullOrWhiteSpace(cstEqpCh.MAIN_RECIPE_ID))
                {
                    return Ok(new JsonMessage() { isOk = false, status = Status.Fail, message = $"排序 ChamberRecipe 数据发生错误.错误内容:主配方号不能为空" });
                }
                bool resVal = true;
                _recipeSrv.SortRecipeChamber(cstEqpCh, UserId, ref resVal);

                return Ok(new JsonMessage() { isOk = true, status = Status.Succeed });
            }
            catch (Exception ex)
            {
                return Ok(new JsonMessage() { isOk = false, status = Status.Abnormity, message = $"排序 ChamberRecipe 数据发生异常.异常内容:{ex}" });
            }
        }

        #endregion

        #region 程序设置
        /// <summary>
        /// 枚举表获取ENUM_ID = RECIPE_STATE 的数据
        /// </summary>
        /// <returns></returns>
        [Authorize(Roles = "RECIPE_APPROVE_PRE|1,RECIPE_DOWNLOAD|1,RECIPE_VER_DOWNLOAD|1")]
        [HttpGet]
        public IActionResult InitComboRecipeState()
        {
            Dictionary<string, object> dic = _recipeSrv.InitDic();

            List<EapEnumdef> recipeStateList = _recipeSrv.GetEesEnumdefs("RECIPE_STATE");
            if (recipeStateList == null || recipeStateList.Count == 0)
            {
                dic["IsOk"] = false;
                dic["Msg"] = "未查找到配方状态数据";
                return Ok(dic);
            }
            // 后台假分页
            dic["recordsTotal"] = recipeStateList.Count;
            dic["recordsFiltered"] = recipeStateList.Count;
            dic["list"] = recipeStateList;
            dic["IsOk"] = true;

            return Ok(dic);
        }

        /// <summary>
        /// 程序设置 查询 按钮
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [HttpPost]
        public IActionResult GetRecipeList4Setting(MainRecipeParam param)
        {
            Dictionary<string, object> dic = _recipeSrv.InitDic();

            if (string.IsNullOrEmpty(param.EQP_TYPE))
            {
                dic["Msg"] = "请选择查询的设备类型";
                return Ok(dic);
            }
            if (string.IsNullOrEmpty(param.MODEL_ID))
            {
                dic["Msg"] = "请选择查询的设备型号";
                return Ok(dic);
            }

            try
            {
                List<RecipeDraft> col = _recipeSrv.GetRecipeSettingList(param);

                if (col != null && col.Count > 0)
                {
                    var colConfigPage = col.ToList();

                    dic["recordsTotal"] = col.Count;
                    dic["recordsFiltered"] = colConfigPage.Count;
                    dic["list"] = colConfigPage;
                    dic["IsOk"] = true;
                    dic["Msg"] = "";

                    return Ok(dic);

                }
                else
                {
                    dic["IsOk"] = false;
                    dic["Msg"] = "没有此程序，尝试更换条件后重新查询！";
                }

            }
            catch (Exception ex)
            {
                dic["IsOk"] = false;
                dic["Msg"] = ex.Message;
            }

            return Ok(dic);
        }

        /// <summary>
        /// 解锁
        /// </summary>
        /// <param name="recipeState"></param>
        /// <param name="modelId"></param>
        /// <param name="eqpId"></param>
        /// <param name="recipeId"> 前台传 MAIN_RECIPE_ID </param>
        /// <param name="mainRecipeID"></param>
        /// <param name="prodType"></param>
        /// <param name="recipeVer"></param>
        /// <param name="remark"></param>
        /// <param name="uploadEqpId"></param>
        /// <param name="prodId"></param>
        /// <param name="procPkgId"></param>
        /// <returns></returns>
        [HttpGet]
        public IActionResult RecipeSettingUnlockAction(string recipeState, string modelId, string eqpId, string recipeId, string mainRecipeID, string prodType, string recipeVer, string remark, string uploadEqpId, string prodId, string procPkgId)   //RECIPEView reciprView
        {
            return Ok(_recipeSrv.RecipeSettingUnlockAction(recipeState, modelId, eqpId, recipeId, mainRecipeID, prodType, recipeVer, remark, uploadEqpId, prodId, procPkgId, UserId));
        }

        /// <summary>
        /// 锁定
        /// </summary>
        /// <param name="recipeState"></param>
        /// <param name="modelId"></param>
        /// <param name="eqpId"></param>
        /// <param name="recipeId">  前台传 MAIN_RECIPE_ID </param>
        /// <param name="prodType"></param>
        /// <param name="recipeVer"></param>
        /// <param name="remark"></param>
        /// <returns></returns>
        [HttpGet]
        public IActionResult RecipeSettingLockPreview(string recipeState, string modelId, string eqpId, string recipeId, string prodType, string recipeVer, string remark)   //RECIPEView reciprView
        {
            return Ok(_recipeSrv.RecipeSettingLockPreview(recipeState, modelId, eqpId, recipeId, prodType, recipeVer, remark));
        }

        /// <summary>
        /// 程序设置 锁定按钮
        /// </summary>
        /// <param name="recipeState"></param>
        /// <param name="modelId"></param>
        /// <param name="eqpId"></param>
        /// <param name="recipeId"> 前台传 MAIN_RECIPE_ID </param>
        /// <param name="mainRecipeId"></param>
        /// <param name="prodType"></param>
        /// <param name="recipeVer"></param>
        /// <param name="remark"></param>
        /// <param name="uploadEqpId"></param>
        /// <param name="prodId"></param>
        /// <param name="procPkgId"></param>
        /// <returns></returns>
        [HttpGet]
        public IActionResult RecipeSettingLockAction(string recipeState, string modelId, string eqpId, string recipeId, string mainRecipeId, string prodType, string recipeVer, string remark, string uploadEqpId, string prodId, string procPkgId)   //RECIPEView reciprView
        {
            return Ok(_recipeSrv.RecipeSettingLockAction(recipeState, modelId, eqpId, recipeId, mainRecipeId, prodType, recipeVer, remark, uploadEqpId, prodId, procPkgId, UserId));

        }
        #endregion

        /// <summary>
        /// 暂时未使用
        /// </summary>
        /// <param name="modelId"></param>
        /// <param name="eqpId"></param>
        /// <param name="version"></param>
        /// <returns></returns>
        [HttpGet]
        public IActionResult GetTestMesInterface(string modelId, string eqpId, string version)
        {
            string msg = _mesSrv.GetTest(modelId, eqpId, version).Result;
            return Ok(msg);
        }

        /// <summary>
        /// 获取配方数据
        /// 配方查询、参数规格管理页面使用
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        [Authorize(Roles = "PARAMSCALEFC|1,RECIPE_VIEW|1")]
        [HttpPost]
        public ActionResult GetRecipeDataTree(CommonInputV input)
        {
            try
            {
                var res = _recipeSrv.GetRecipeDataTree(input);
                return Ok(res);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        /// <summary>
        /// 点击配方列表查询配方对比参数列表，配方参数列表
        /// 参数规格管理封测、配方查询 页面使用
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        [Authorize(Roles = "PARAMSCALEFC|1,RECIPE_VIEW|1")]
        [HttpPost]
        public ActionResult GetRecipePara(CommonInputV input)
        {
            try
            {
                var res = _recipeSrv.GetRecipePara(input);
                return Ok(res);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        #region 审批流信息
        /// <summary>
        /// 获取审批人员
        /// 审批人员管理 页面使用
        /// </summary>
        /// <returns></returns>
        [Authorize(Roles = "ALARMSCALE|1,APPROVERMANAGER|1")]
        [HttpGet]
        public IActionResult GetAllApprover()
        {
            Dictionary<string, object> dic = new Dictionary<string, object>
             {
                 { CommonConst.ResultKey.IsOk, null},
                 { CommonConst.ResultKey.Msg ,null },
                 { "list", null }
             };

            try
            {
                var dt = _recipeSrv.GetWEBQueryData("GetAllUserIDUserName", _dataCenter.GetDefaultVer(), null);

                dic[CommonConst.ResultKey.IsOk] = true;
                dic["list"] = dt;
            }
            catch (Exception ex)
            {
                dic[CommonConst.ResultKey.IsOk] = false;
                dic[CommonConst.ResultKey.Msg] = ex.Message;
            }
            return Ok(dic);
        }

        /// <summary>
        /// 根据条件获取 审批配置信息
        /// </summary>
        /// <param name="approveType"></param>
        /// <param name="facId"></param>
        /// <param name="eqpType"></param>
        /// <param name="modelId"></param>
        /// <returns></returns>
        [Authorize(Roles = "RECIPE_APPROVE|1,APPROVERMANAGER|1")]
        [HttpGet]
        public IActionResult GetApproveConfig(string approveType, string facId, string eqpType, string modelId)
        {
            Dictionary<string, object> dic = new Dictionary<string, object>
             {
                 { CommonConst.ResultKey.IsOk, null},
                 { CommonConst.ResultKey.Msg ,null },
                 { "list", null }
             };

            try
            {
                var LstConfigs = _recipeSrv.GetApproveConfig(approveType, facId, eqpType, modelId);

                //如果是空，则直接返回
                if (!LstConfigs.Any())
                {
                    dic[CommonConst.ResultKey.IsOk] = true;
                    dic["list"] = null;
                    return Ok(dic);
                }
                //转换成前端需要的格式
                ApproveConfigPara resultConfig = new ApproveConfigPara();
                resultConfig.APPROVE_CONFIG = new List<ApproveConfigEntity>();
                ApproveConfigEntity resultConfigPara = null;

                resultConfig.MODEL_ID = LstConfigs.FirstOrDefault().MODEL_ID;
                resultConfig.EQP_TYPE = LstConfigs.FirstOrDefault().EQP_TYPE;
                LstConfigs.Where(w => !w.APPROVE_STEP.Equals(0)).ToList().ForEach(config =>
                {
                    resultConfigPara = new ApproveConfigEntity
                    {
                        APPROVE_LEVEL = config.APPROVE_STEP,
                        APPROVE_STATE = config.APPROVE_STATE ?? "",
                        APPROVE_USERS = config.USERS.Split(",").Where(w => !string.IsNullOrWhiteSpace(w)).ToList()
                    };
                    resultConfig.APPROVE_CONFIG.Add(resultConfigPara);
                });

                dic[CommonConst.ResultKey.IsOk] = true;
                dic["list"] = resultConfig;
            }
            catch (Exception ex)
            {
                dic[CommonConst.ResultKey.IsOk] = false;
                dic[CommonConst.ResultKey.Msg] = ex.Message;
            }
            return Ok(dic);
        }

        /// <summary>
        /// 根据条件获取 审批配置履历
        /// </summary>
        /// <param name="approveType"></param>
        /// <param name="facId"></param>
        /// <param name="eqpType"></param>
        /// <param name="modelId"></param>
        /// <param name="page"></param>
        /// <param name="size"></param>
        /// <returns></returns>
        [Authorize(Roles = "APPROVERMANAGER|1")]
        [HttpGet]
        public IActionResult GetApproveConfigHistory(string approveType, string facId, string eqpType, string modelId, int page, int size)
        {
            Dictionary<string, object> dic = new Dictionary<string, object>
           {
                { CommonConst.ResultKey.IsOk, null},
                { CommonConst.ResultKey.Msg ,null },
                { "list", null },
                { "total", null }
           };

            try
            {
                var LstConfigs = _recipeSrv.GetWEBQueryData("GetApproveConfigHist", _dataCenter.GetDefaultVer(), ("APPROVE_TYPE", approveType), ("FAC_ID", facId), ("EQP_TYPE", eqpType), ("MODEL_ID", modelId)).ToList<ApproveConfigHist>();

                dic[CommonConst.ResultKey.IsOk] = true;
                dic["list"] = LstConfigs.Skip((page - 1) * size).Take(size).ToList();
                dic["total"] = LstConfigs.Count;
            }
            catch (Exception ex)
            {
                dic[CommonConst.ResultKey.IsOk] = false;
                dic[CommonConst.ResultKey.Msg] = ex.Message;
            }
            return Ok(dic);
        }

        /// <summary>
        /// 保存 审批配置信息
        /// 审批人员管理 页面使用
        /// </summary>
        /// <param name="Para"></param>
        /// <returns></returns>
        [Authorize(Roles = "APPROVERMANAGER|1")]
        [HttpPost]
        public IActionResult SaveRecipeApproveConfig(ApproveConfigPara Para)
        {
            Dictionary<string, object> dic = new Dictionary<string, object>
            {
                { CommonConst.ResultKey.IsOk, null},
                { CommonConst.ResultKey.Msg ,null },
            };
            try
            {
                //没有数据，直接返回
                if (Para == null || !Para.APPROVE_CONFIG.Any())
                {
                    dic[CommonConst.ResultKey.IsOk] = false;
                    return Ok(dic);
                }
                List<ApproveConfig> LstConfigs = new List<ApproveConfig>();
                ApproveConfig config = null;
                Para.APPROVE_CONFIG.ForEach(para => {
                    config = new ApproveConfig()
                    {
                        APPROVE_TYPE = Para.APPROVE_TYPE,
                        FAC_ID = Para.FAC_ID,
                        MODEL_ID = Para.MODEL_ID,
                        EQP_TYPE = Para.EQP_TYPE,
                        APPROVE_STEP = para.APPROVE_LEVEL,
                        APPROVE_STATE = para.APPROVE_STATE,
                        USERS = string.Join(",", para.APPROVE_USERS) + ","
                    };
                    LstConfigs.Add(config);
                });

                TransactionHelper transHelper = new TransactionHelper();

                //删除原表 APPROVE_CONFIG
                List<(string, object)> delWhere = new List<(string, object)>();
                delWhere.Add(("APPROVE_TYPE", Para.APPROVE_TYPE));
                delWhere.Add(("FAC_ID", Para.FAC_ID));
                delWhere.Add(("EQP_TYPE", Para.EQP_TYPE));
                delWhere.Add(("MODEL_ID", Para.MODEL_ID));

                var delSql = tnt.GetBean(_settings.ConnStr.DataBase.Key).GetSpliceDeleteSql("APPROVE_CONFIG", TntUtility.getEqualPar(delWhere.ToArray()));
                transHelper.AddSqlTrans(_settings.ConnStr.DataBase.Key, delSql, delWhere.ToArray());

                //插入新的数据  修改后的
                List<(string, object)> addParam = new List<(string, object)>();
                addParam.Add(("APPROVE_TYPE", Para.APPROVE_TYPE));
                addParam.Add(("FAC_ID", Para.FAC_ID));
                addParam.Add(("EQP_TYPE", Para.EQP_TYPE));
                addParam.Add(("MODEL_ID", Para.MODEL_ID));
                addParam.Add(("APPROVE_STEP", 0));
                addParam.Add(("USERS", ""));
                addParam.Add(("APPROVE_STATE", ""));
                addParam.Add(("EVENT_USER", UserId ?? "admin"));
                addParam.Add(("EVENT_TIME", DateTime.Now));
                var addSql = tnt.GetBean(_settings.ConnStr.DataBase.Key).GetSpliceInsertSql("APPROVE_CONFIG", addParam.ToArray());
                transHelper.AddSqlTrans(_settings.ConnStr.DataBase.Key, addSql, addParam.ToArray());

                LstConfigs.ForEach(para => {
                    List<(string, object)> addParam1 = new List<(string, object)>();
                    addParam1.Add(("APPROVE_TYPE", Para.APPROVE_TYPE));
                    addParam1.Add(("FAC_ID", Para.FAC_ID));
                    addParam1.Add(("EQP_TYPE", Para.EQP_TYPE));
                    addParam1.Add(("MODEL_ID", Para.MODEL_ID));
                    addParam1.Add(("APPROVE_STEP", para.APPROVE_STEP));
                    addParam1.Add(("USERS", para.USERS));
                    addParam1.Add(("APPROVE_STATE", para.APPROVE_STATE ?? ""));
                    addParam1.Add(("EVENT_USER", UserId ?? "admin"));
                    addParam1.Add(("EVENT_TIME", DateTime.Now));
                    var addSql1 = tnt.GetBean(_settings.ConnStr.DataBase.Key).GetSpliceInsertSql("APPROVE_CONFIG", addParam1.ToArray());
                    transHelper.AddSqlTrans(_settings.ConnStr.DataBase.Key, addSql1, addParam1.ToArray());
                });

                //插入审核配置履历表 APPROVE_CONFIG_HIST  修改后的
                List<(string, object)> addParam2 = new List<(string, object)>();
                //这行数据还有待确认
                addParam2.Add(("TIME_KEY", TimeUtil.GetNowDateTime_20()));
                //这个字段没有加入数据 数据内容还有待确认
                addParam2.Add(("APPROVE_ATTR", ""));
                addParam2.Add(("APPROVE_TYPE", Para.APPROVE_TYPE));
                addParam2.Add(("FAC_ID", Para.FAC_ID));
                addParam2.Add(("EQP_TYPE", Para.EQP_TYPE));
                addParam2.Add(("MODEL_ID", Para.MODEL_ID));
                addParam2.Add(("APPROVE_CONFIG", JsonConvert.SerializeObject(Para.APPROVE_CONFIG)));
                addParam2.Add(("EVENT_USER", UserId ?? "admin"));
                addParam2.Add(("EVENT_TIME", DateTime.Now));
                var addSql2 = tnt.GetBean(_settings.ConnStr.DataBase.Key).GetSpliceInsertSql("APPROVE_CONFIG_HIST", addParam2.ToArray());
                transHelper.AddSqlTrans(_settings.ConnStr.DataBase.Key, addSql2, addParam2.ToArray());



                //执行事务 修改后
                if (transHelper.RunTransaction() > 0)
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
            return Ok(dic);
        }
        #endregion

        #region ByOff维护
        /// <summary>
        /// 新增ByOff维护文件
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        [Authorize(Roles = "RECIPE_APPROVE|1")]
        [HttpPost]
        public IActionResult UpByOffFile([FromForm]ByoffInputDto input)
        {
            Dictionary<string, object> dic = new()
            {
                { "IsOk", false },
                { "Msg", "" }
            };
            try
            {
                var uploadRes = _recipeSrv.FtpUploadFile(input, UserId);

                if (uploadRes.flag)
                {
                    dic["IsOk"] = true;
                    dic["FileName"] = uploadRes.msg;
                }
                else
                {
                    dic["Msg"] = uploadRes.msg;
                }
                return Ok(dic);
            }
            catch(Exception ex)
            {
                dic["Msg"] = ex.Message;
                return BadRequest(dic);
            }
        }

        /// <summary>
        /// 删除ByOff维护文件
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        [Authorize(Roles = "RECIPE_APPROVE|1")]
        [HttpPost]
        public IActionResult DelByOffFile([FromBody] DelByOffDto input)
        {
            Dictionary<string, object> dic = new()
            {
                { "IsOk", false },
                { "Msg", "" }
            };
            try
            {
                return Ok(_recipeSrv.DelByOffFile(input,UserId));
            }
            catch (Exception ex)
            {
                dic["Msg"] = ex.Message;
                return BadRequest(dic);
            }
        }

        /// <summary>
        /// 下载ByOff维护文件
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        [Authorize(Roles = "RECIPE_APPROVE|1")]
        [HttpPost]
        public IActionResult DownLoadByOffFile([FromBody] DelByOffDto input)
        {
            Dictionary<string, object> dic = new()
            {
                { "IsOk", false },
                { "Msg", "" }
            };
            try
            {
                var res = _recipeSrv.DownLoadByOffFile(input);
                var memoryStream = new MemoryStream(res.data);
                if (string.IsNullOrWhiteSpace(res.errMsg))
                {
                    return new FileStreamResult(memoryStream, "application/x-zip-compressed")
                    {
                        FileDownloadName = input.FileName,
                    };
                }
                else
                {
                    return Ok(dic);
                }
                
            }
            catch (Exception ex)
            {
                dic["Msg"] = ex.Message;
                return BadRequest(dic);
            }
        }

        /// <summary>
        /// 获取ByOff文件
        /// </summary>
        /// <param name="formData"></param>
        /// <returns></returns>
        [Authorize(Roles = "RECIPE_APPROVE|1")]
        [HttpPost]
        public IActionResult GetByOffFiles([FromBody] ByOffDto input)
        {
            Dictionary<string, object> dic = new()
            {
                { "IsOk", false },
                { "Msg", "" }
            };
            try
            {
                return Ok(_recipeSrv.GetByOffFiles(input));
            }
            catch (Exception ex)
            {
                dic["Msg"] = ex.Message;
                return BadRequest(dic);
            }
        }
        #endregion

        #region WB程序对比
        /// <summary>
        /// 获取WB程序对比信息
        /// </summary>
        /// <param name="recipeId"></param>
        /// <param name="eqpId"></param>
        /// <param name="modelId"></param>
        /// <param name="prodType"></param>
        /// <param name="recipeState"></param>
        /// <param name="pageSize"></param>
        /// <param name="currPage"></param>
        /// <returns></returns>
        [HttpGet]
        public ActionResult GetWbRecipeHistList(string recipeId, string eqpId, string modelId, string prodType, string recipeState, int pageSize, int currPage)
        {
            try
            {
                var res = _recipeSrv.GetRecipeHistList(recipeId, eqpId, modelId, prodType, recipeState, pageSize, currPage);
                return Ok(res);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        #endregion
    }
}
