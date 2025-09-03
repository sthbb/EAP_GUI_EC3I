using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Formatters;
using Nancy;
using Nancy.Helpers;
using Nebula.EAP.Core.Common.Utilities;
using Nebula.EAP.EC3I.WebApi.Authorization;
using Nebula.EAP.EC3I.WebApi.Models;
using Nebula.EAP.EC3I.WebApi.Models._ViewEntities;
using Nebula.EAP.EC3I.WebApi.Models._ViewPPCEntities;
using Nebula.EAP.EC3I.WebApi.Services;
using Nebula.Next.Utilities.PPCHelper;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using NPOI.SS.Formula.Functions;
using Org.BouncyCastle.Ocsp;
using Org.BouncyCastle.Utilities;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using TNT.Engine;
using TNT.Engine.WebQuery;
using WebApiExtends.Logging;
using static Nebula.EAP.EC3I.WebApi.Models.CommonConst;

namespace Nebula.EAP.EC3I.WebApi.Controllers
{
    /// <summary>
    /// Parameter Process Control
    /// </summary>
    [ApiController]
    [Authorize(Roles = "PPC_MGMT|1")]
    [Route("api/[controller]/[action]")]
    [ApiExplorerSettings(GroupName = "PPC")]
    public class PpcController : ControllerBase
    {
        private readonly WebQueryCenter _dataCenter;
        private readonly PpcSrv _ppcSrv;
        private readonly WbAlarmSrv _wbAlarmSrv;

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="dataCenter"></param>
        /// <param name="ppcSrv"></param>
        /// <param name="wbAlarmSrv"></param>
        public PpcController([FromServices] WebQueryCenter dataCenter, [FromServices] PpcSrv ppcSrv, [FromServices] WbAlarmSrv wbAlarmSrv)
        {
            _dataCenter = dataCenter;
            _ppcSrv = ppcSrv;
            _wbAlarmSrv = wbAlarmSrv;
        }
        private string UserId { get { return HttpContext.User.Claims.SingleOrDefault(c => c.Type == ClaimTypes.NameIdentifier)?.Value; } }

        #region 查询
        /// <summary>
        /// 获取绑定时间列表
        /// </summary>
        /// <param name="eqpType"></param>
        /// <param name="modelId"></param>
        /// <param name="facId"></param>
        /// <returns></returns>
        [HttpGet]
        [Authorize(Roles = "WB_SWITCH|1")]
        public IEnumerable GetExecTimeList(string eqpType, string modelId, string facId)
        {
            var data = _dataCenter.QueryDataTable("GetExecTimeList", _dataCenter.GetDefaultVer(),
                ("EQP_TYPE", eqpType),
                ("MODEL_ID", modelId),
                ("FAC_ID", facId))?.AsEnumerable();
            var query = (from x in data
                         select new SelectComboxVM
                         {
                             value = x["EXEC_TIME"].ToString(),
                             label = x["EXEC_EQP_NUM"].ToString()
                         });
            return query.ToArray();
        }

        /// <summary>
        /// 获取建模PPC未配置的设备编号
        /// </summary>
        /// <param name="eqpType"></param>
        /// <param name="modelId"></param>
        /// <param name="facId"></param>
        /// <returns></returns>
        [HttpGet]
        [Authorize(Roles = "WB_SWITCH|1")]
        public IEnumerable GetEqpWithUnConfigPPC(string eqpType, string modelId, string facId)
        {
            var data = _dataCenter.QueryDataTable("GetEqpWithUnConfigPPC", _dataCenter.GetDefaultVer(),
                ("EQP_TYPE", eqpType),
                ("MODEL_ID", modelId),
                ("FAC_ID", facId))?.AsEnumerable();
            var query = (from x in data
                         select new SelectComboxVM
                         {
                             value = x["EQP_ID"].ToString(),
                             label = x["EQP_ID"].ToString()
                         });
            return query.ToArray();
        }

        /// <summary>
        /// 获取设备表中所有区域编号
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Authorize(Roles = "WB_SWITCH|1")]
        public IEnumerable GetEqpAllAreaList()
        {
            var data = _dataCenter.QueryDataTable("GetEqpAllAreaList", _dataCenter.GetDefaultVer())?.AsEnumerable();
            var query = (from x in data
                         select new SelectComboxVM
                         {
                             value = x["AREA_ID"].ToString(),
                             label = x["AREA_ID"].ToString()
                         });
            return query.ToArray();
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
        [HttpGet]
        [Authorize(Roles = "WB_SWITCH|1")]
        public ActionResult GetPPCConfigList(string eqpType, string modelId, string facId, string execTime, string eqpId, [FromQuery] Pager pager = default)
        {
            try
            {
                var res = _ppcSrv.GetPPCConfigList(eqpType, modelId, facId, execTime, eqpId, pager);
                return Ok(res);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        #endregion

        #region 新增
        /// <summary>
        /// 批量/单条新增 建模PPC配置 信息
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        [HttpPost]
        [Authorize(Roles = "WB_SWITCH|1")]
        public ActionResult BatchUpdatePPCConfig(JObject data)
        {
            Dictionary<string, object> dic = new Dictionary<string, object>
            {
                { CommonConst.ResultKey.IsOk, false},
                { CommonConst.ResultKey.Msg, null }
            };

            try
            {
                string msg = string.Empty;
                bool res = _ppcSrv.BatchUpdatePPCConfig(data, ref msg);

                dic[CommonConst.ResultKey.IsOk] = res;
                dic[CommonConst.ResultKey.Msg] = res ? "执行成功" : "执行失败," + msg;
            }
            catch (Exception ex)
            {
                dic[CommonConst.ResultKey.IsOk] = false;
                dic[CommonConst.ResultKey.Msg] = ex.Message;
            }

            return Ok(dic);
        }
        #endregion

        #region 编辑
        /// <summary>
        /// 更新 建模PPC配置 信息
        /// </summary>
        /// <param name="ppcSwitch"></param>
        /// <returns></returns>
        [HttpPost]
        [Authorize(Roles = "WB_SWITCH|1")]
        public ActionResult UpdatePPCConfig(PpcSwith ppcSwitch)
        {
            return Ok(_ppcSrv.UpdatePPCConfig(ppcSwitch));
        }
        #endregion

        #region 删除
        /// <summary>
        /// 删除 建模PPC配置 信息
        /// </summary>
        /// <param name="ppcSwitch"></param>
        /// <returns></returns>
        [HttpPost]
        [Authorize(Roles = "WB_SWITCH|1")]
        public ActionResult DeletePPCConfig(PpcSwith ppcSwitch)
        {
            bool result = tnt.Del<PpcSwith>(("EQP_ID", ppcSwitch.EQP_ID));
            string msg = result ? "Delete sucess" : "Delete fail";
            return Ok(msg);
        }
        #endregion

        #region 执行
        /// <summary>
        /// 该功能已弃用
        /// </summary>
        /// <param name="ppcSwitchList"></param>
        /// <returns></returns>
        [HttpPost]
        [Authorize(Roles = "WB_SWITCH|1")]
        public ActionResult ExecPPCCheck(List<PpcSwith> ppcSwitchList)
        {
            return Ok(_ppcSrv.ExecPPCCheck(ppcSwitchList));
        }
        #endregion

        #region WB配方上传

        /// <summary>
        /// 校验配方数据是否合法
        /// </summary>
        /// <param name="formCollection"></param>
        /// <returns></returns>
        [HttpPost]
        [Authorize(Roles = "WB_RECIPE_UPLOAD|1")]
        [Obsolete("废弃, EAP暂时未提供-文件内容是否合法的校验接口。")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Info Code Smell", "S1133:Deprecated code should be removed", Justification = "<挂起>")]
        public IActionResult CheckRecipeBodyData([FromForm] IFormCollection formCollection)
        {
            try
            {
                IFormFile file = formCollection.Files[0];
                if (null == file)
                {
                    Dictionary<string, object> dic = new Dictionary<string, object>
                    {
                        { CommonConst.ResultKey.RecordsTotal,0},
                        { CommonConst.ResultKey.RecordsFiltered, 0},
                        { CommonConst.ResultKey.List, null },
                        { CommonConst.ResultKey.Dict, null },
                        { CommonConst.ResultKey.IsOk, false },
                        { CommonConst.ResultKey.Msg, "请先上传文件！" }
                    };
                    return Ok(dic);
                }
                string recipeId = formCollection["recipeId"].ToString();
                string modelId = formCollection["modelId"].ToString();
                string eqpId = formCollection["eqpId"].ToString();
                string prodType = formCollection["prodType"].ToString();

                byte[] bytes = new byte[file.Length];
                using (var stream = file.OpenReadStream())
                {
                    stream.Read(bytes, 0, bytes.Length);
                }
                var res = _ppcSrv.CheckWbRecipeFileData(recipeId, modelId, eqpId, prodType, bytes);
                return Ok(res);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        /// <summary>
        /// 获取程序信息
        /// </summary>
        /// <param name="formCollection"></param>
        /// <returns></returns>
        [HttpPost]
        [Authorize(Roles = "WB_RECIPE_UPLOAD|1")]
        public IActionResult GetWbRecipeData([FromForm] IFormCollection formCollection)
        {
            try
            {
                string isUploadFile = formCollection["isUploadFile"].ToString();
                IFormFileCollection fileList = formCollection.Files;
                if (isUploadFile == "Y" && fileList.Count == 0)
                {
                    Dictionary<string, object> dic = new Dictionary<string, object>
                    {
                        { CommonConst.ResultKey.RecordsTotal,0},
                        { CommonConst.ResultKey.RecordsFiltered, 0},
                        { CommonConst.ResultKey.List, null },
                        { CommonConst.ResultKey.Dict, null },
                        { CommonConst.ResultKey.IsOk, false },
                        { CommonConst.ResultKey.Msg, "请先上传文件！" }
                    };
                    return Ok(dic);
                }
                string recipeId = formCollection["recipeId"].ToString();
                string modelId = formCollection["modelId"].ToString();
                string eqpId = formCollection["eqpId"].ToString();
                string prodType = formCollection["prodType"].ToString();
                string ppBody = string.Empty;
                if (isUploadFile == "Y")
                {
                    IFormFile file = fileList[0];
                    byte[] bytes = isUploadFile == "Y" ? new byte[file.Length] : new byte[0];
                    using (var stream = file.OpenReadStream())
                    {
                        stream.Read(bytes, 0, bytes.Length);
                    }
                    ppBody = JsonConvert.SerializeObject(bytes);
                }

                WbRecipeUploadV draft = new WbRecipeUploadV
                {
                    MODEL_ID = modelId,
                    EQP_ID = eqpId,
                    RECIPE_ID = recipeId,
                    PROD_TYPE = prodType,
                    PP_BODY = ppBody
                };
                var res = _ppcSrv.GetWbRecipeData(draft);
                return Ok(res);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        /// <summary>
        /// 上传功能
        /// </summary>
        /// <param name="draft"></param>
        /// <returns></returns>
        [HttpPost]
        [Authorize(Roles = "WB_RECIPE_UPLOAD|1")]
        public IActionResult WbUpload(RecipeParamV draft)
        {
            draft.UPLOAD_EQP_ID = draft.EQP_ID;
            draft.UPDATE_USER = UserId;
            return Ok(_ppcSrv.WbUpload(draft));
        }

        /// <summary>
        /// 离线上传功能
        /// </summary>
        /// <param name="formCollection"></param>
        /// <returns></returns>
        [HttpPost]
        [Authorize(Roles = "WB_RECIPE_UPLOAD|1")]
        public IActionResult WbOfflineUpload([FromForm] IFormCollection formCollection)
        {
            try
            {
                IFormFile file = formCollection.Files[0];
                if (null == file)
                {
                    Dictionary<string, object> dic = new Dictionary<string, object>
                    {
                        { CommonConst.ResultKey.RecordsTotal,0},
                        { CommonConst.ResultKey.RecordsFiltered, 0},
                        { CommonConst.ResultKey.List, null },
                        { CommonConst.ResultKey.Dict, null },
                        { CommonConst.ResultKey.IsOk, false },
                        { CommonConst.ResultKey.Msg, "请先上传文件！" }
                    };
                    return Ok(dic);
                }
                string recipeId = formCollection["recipeId"].ToString();
                string modelId = formCollection["modelId"].ToString();
                string eqpId = formCollection["eqpId"].ToString();
                string prodType = formCollection["prodType"].ToString();

                byte[] bytes = new byte[file.Length];
                using (var stream = file.OpenReadStream())
                {
                    stream.Read(bytes, 0, bytes.Length);
                }
                var res = _ppcSrv.WbOfflineUpload(recipeId, modelId, eqpId, prodType, bytes);
                return Ok(res);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        /// <summary>
        /// 锁参数范围
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        [HttpPost]
        [Authorize(Roles = "WB_RECIPE_UPLOAD|1")]
        public IActionResult LockWbParam([FromBody] JObject data)
        {
            Dictionary<string, object> dic = new Dictionary<string, object>
            {
                { CommonConst.ResultKey.IsOk, null},
                { CommonConst.ResultKey.Msg ,null },
            };

            try
            {
                //string param = data["uploadData"].ToString()
                //RECIPE_PARAM_V draft = (RECIPE_PARAM_V)JsonUtil.JsonToObject(param, new RECIPE_PARAM_V())

                //JsonConvert.SerializeObject(data["uploadData"], new JsonSerializerSettings { NullValueHandling = NullValueHandling.Ignore })
                RecipeParamV draft = data["uploadData"].ToObject<RecipeParamV>();
                draft.UPLOAD_EQP_ID = draft.EQP_ID;
                draft.UPDATE_USER = UserId;

                List<RecipePara> recipeParamList = data["tableData"].ToObject<List<RecipePara>>();
                dic = _ppcSrv.LockWbParam(draft, recipeParamList);
            }
            catch (Exception ex)
            {
                dic[CommonConst.ResultKey.IsOk] = false;
                dic[CommonConst.ResultKey.Msg] = ex.Message;
            }
            return Ok(dic);
        }

        /// <summary>
        /// 校验已获取的程序信息
        /// </summary>
        /// <param name="modelId"></param>
        /// <returns></returns>
        [HttpGet]
        [Authorize(Roles = "WB_RECIPE_UPLOAD|1")]
        public IActionResult GetRecipeParamList(string modelId)
        {
            return Ok(_ppcSrv.GetRecipeParamList(modelId));
        }

        /// <summary>
        /// 获取设备型号对应参数模式的枚举数据
        /// </summary>
        /// <param name="modelId"></param>
        /// <returns></returns>
        [HttpGet]
        [Authorize(Roles = "WB_RECIPE_UPLOAD|1")]
        public IActionResult GetRecipeModelEnumList(string modelId)
        {
            Dictionary<string, object> dic = new Dictionary<string, object>
            {
                { CommonConst.ResultKey.IsOk, false},
                { CommonConst.ResultKey.Msg, null },
                { CommonConst.ResultKey.List, null},
                { CommonConst.ResultKey.Dict, null}
            };

            try
            {
                var rangeFixed = _ppcSrv.GetRecipeModelEnumList("RECIPE_PARA_RANGE_FIXED", modelId)?.AsEnumerable();
                var rangePercent = _ppcSrv.GetRecipeModelEnumList("RECIPE_PARA_RANGE_PERCENT", modelId)?.AsEnumerable();
                var rangeFixedQuery = (from x in rangeFixed
                                       select new SelectComboxVM
                                       {
                                           value = x["ENUM_VAL"].ToString(),
                                           label = x["ENUM_VAL_DESC"].ToString()
                                       });
                var rangePercentQuery = (from x in rangePercent
                                         select new SelectComboxVM
                                         {
                                             value = x["ENUM_VAL"].ToString(),
                                             label = x["ENUM_VAL_DESC"].ToString()
                                         });
                if (rangeFixedQuery.ToArray().Length > 0 || rangePercentQuery.ToArray().Length > 0)
                {
                    dic[CommonConst.ResultKey.IsOk] = true;
                    dic[CommonConst.ResultKey.Msg] = "查询成功！";
                    dic[CommonConst.ResultKey.List] = rangeFixedQuery.ToArray();
                    dic[CommonConst.ResultKey.Dict] = rangePercentQuery.ToArray();
                }
                else
                {
                    dic[CommonConst.ResultKey.IsOk] = false;
                    dic[CommonConst.ResultKey.Msg] = "该设备型号未配置参数模式计算规则！";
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

        #region 程序内容修改
        /// <summary>
        /// 查询WB程序名列表
        /// </summary>
        /// <param name="eqpType"></param>
        /// <param name="modelId"></param>
        /// <param name="eqpId"></param>
        /// <param name="recipeId"></param>
        /// <param name="pager"></param>
        /// <returns></returns>
        [HttpGet]
        [Authorize(Roles = "WB_RECIPE_BODY_DATA|1")]
        public ActionResult GetWBRecipeNameList(string eqpType, string modelId, string eqpId, string recipeId, [FromQuery] Pager pager = default)
        {
            try
            {
                var res = _ppcSrv.GetWBRecipeNameList(eqpType, modelId, eqpId, recipeId, pager);
                return Ok(res);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        /// <summary>
        /// 修改WB程序名称
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        [HttpPost]
        [Authorize(Roles = "WB_RECIPE_BODY_DATA|1")]
        public ActionResult UpdateWbRecipeName([FromBody] JObject data)
        {
            string msg = string.Empty;
            Dictionary<string, object> dic = new Dictionary<string, object>
            {
                { CommonConst.ResultKey.IsOk, false},
                { CommonConst.ResultKey.Msg, null }
            };

            try
            {
                RecipeDraftV oldData = data["oldData"].ToObject<RecipeDraftV>();
                RecipeDraftV newData = data["newData"].ToObject<RecipeDraftV>();
                newData.UPDATE_USER = UserId;

                bool res = _ppcSrv.UpdateWbRecipeName(oldData, newData, ref msg);

                dic[CommonConst.ResultKey.IsOk] = res;
                dic[CommonConst.ResultKey.Msg] = res ? "更新成功" : "更新失败," + msg;
            }
            catch (Exception ex)
            {
                dic[CommonConst.ResultKey.IsOk] = false;
                dic[CommonConst.ResultKey.Msg] = ex.Message;
            }

            return Ok(dic);
        }

        /// <summary>
        /// 解析RECIPE_DATA
        /// </summary>
        /// <param name="recipeDraft"></param>
        /// <returns></returns>
        [HttpPost]
        [Authorize(Roles = "WB_RECIPE_BODY_DATA|1")]
        public ActionResult ParseWbRecipeData(RecipeDraft recipeDraft)
        {
            try
            {
                var res = _ppcSrv.ParseWbRecipeData(recipeDraft.RECIPE_ID,
                                                    recipeDraft.EQP_ID,
                                                    recipeDraft.MODEL_ID,
                                                    recipeDraft.PROD_TYPE,
                                                    recipeDraft.RECIPE_VER);
                return Ok(res);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        /// <summary>
        /// 生成RECIPE_DATA
        /// </summary>
        /// <param name="recipeParamSpec"></param>
        /// <returns></returns>
        [HttpPost]
        [Authorize(Roles = "WB_RECIPE_BODY_DATA|1")]
        public ActionResult ConvertWbRecipeDataToBinary(RecipeParaSpec recipeParamSpec)
        {
            try
            {
                var res = _ppcSrv.ConvertWbRecipeDataToBinary(recipeParamSpec);
                return Ok(res);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        #endregion

        #region WB报警采集
        /// <summary>
        /// 查询 WB报警列表
        /// </summary>
        /// <param name="eqpType"></param>
        /// <param name="modelId"></param>
        /// <param name="eqpId"></param>
        /// <param name="facId"></param>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <param name="pager"></param>
        /// <returns></returns>
        [HttpGet]
        [Authorize(Roles = "WB_ALARM|1")]
        public ActionResult GetWbAlarmList(string eqpType, string modelId, string eqpId, string facId,
            string startTime, string endTime, [FromQuery] Pager pager = default)
        {
            try
            {
                var res = _wbAlarmSrv.GetWbAlarmList(eqpType, modelId, eqpId, facId, startTime, endTime, pager);
                return Ok(res);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        /// <summary>
        /// 查询 WB报警动态显示列
        /// </summary>
        /// <param name="eqpType"></param>
        /// <param name="modelId"></param>
        /// <param name="eqpId"></param>
        /// <param name="facId"></param>
        /// <returns></returns>
        [HttpGet]
        [Authorize(Roles = "WB_ALARM|1")]
        public ActionResult GetWbAlarmColumns(string eqpType, string modelId, string eqpId, string facId)
        {
            try
            {
                var res = _wbAlarmSrv.GetWbAlarmColumns(eqpType, modelId, eqpId, facId);
                return Ok(res);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        #endregion

        #region 配方下载
        
        /// <summary>
        /// 导出RECIPE BODY DATA文件流到文件中
        /// </summary>
        /// <param name="recipe"></param>
        /// <returns></returns>
        [HttpPost]
        [Authorize(Roles = "RECIPE_DOWNLOAD|1")]
        //public async Task<IActionResult> ExportRecipeBodyData(Recipe recipe)
        public ActionResult ExportRecipeBodyData(Recipe recipe)
        {
            try
            {
                Dictionary<string, object> res = _ppcSrv.ExportRecipeBodyData(recipe);
                return Ok(res);

                //async占用大量内存且不能添加其他MSG,暂不使用此方法
                /*if ((bool)res[CommonConst.ResultKey.IsOk])
                //{//
                    string ppBody = (string)res[CommonConst.ResultKey.Dict]
                    byte[] bytes = JsonConvert.DeserializeObject<byte[]>(ppBody)
                    return File(bytes, "application/octet-stream", "RECIPE")
                //}//
                else
                //{//
                    return Ok(res)
                //}*/
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        #endregion
    }
}
