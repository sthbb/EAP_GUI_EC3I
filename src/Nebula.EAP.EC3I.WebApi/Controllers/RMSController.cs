using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Nebula.EAP.EC3I.WebApi.Authorization;
using Nebula.EAP.EC3I.WebApi.Models;
using Nebula.EAP.EC3I.WebApi.Models._ViewEntities;
using Nebula.EAP.EC3I.WebApi.Services;
using Newtonsoft.Json.Linq;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Security.Claims;
using TNT.Engine.WebQuery;
using WebApiExtends.Logging;

namespace Nebula.EAP.EC3I.WebApi.Controllers
{
    /// <summary>
    /// RMS模块相关接口
    /// </summary>
    [Authorize]
    [ApiController] 
    [Route("api/[controller]/[action]")]
    [ApiExplorerSettings(GroupName = "RECIPE")]
    public class RmsController : ControllerBase
    {
        private readonly WebQueryCenter _dataCenter;
        private readonly RmsSrv _rMSSrv;

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="dataCenter"></param>
        /// <param name="rMSSrv"></param>
        public RmsController(WebQueryCenter dataCenter, RmsSrv rMSSrv)
        {
            _dataCenter = dataCenter;
            _rMSSrv = rMSSrv;
        }
        private string UserId { get { return HttpContext.User.Claims.SingleOrDefault(c => c.Type == ClaimTypes.NameIdentifier)?.Value; } }

        #region AU Login
        /// <summary>
        /// 根据条件查询所有登记信息
        /// </summary>
        /// <param name="carrier_id"></param>
        /// <param name="eqp_id"></param>
        /// <param name="mes_user"></param>
        /// <param name="begin_time"></param>
        /// <param name="end_time"></param>
        /// <param name="pager"></param>
        /// <returns></returns>
        [HttpGet]
        [Authorize(Roles = "AULOGIN|1")]
        public ActionResult GetAllMesLogin(string carrier_id, string eqp_id, string mes_user, string begin_time, string end_time, [FromQuery] Pager pager = default)
        {
            try
            {
                var res = _rMSSrv.GetAllMesLogin(carrier_id, eqp_id, UserId, mes_user, begin_time, end_time, pager);
                return Ok(res);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        /// <summary>
        /// 插入或者更新登记信息
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        [HttpPost]
        [Authorize(Roles = "AULOGIN|1")]
        public ActionResult CreateOrUpdateMesLogin(MesLogin input)
        {
            try
            {
                input.EVENT_USER = UserId;
                var res = _rMSSrv.CreateOrUpdateMesLogin(input);
                return Ok(res);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        /// <summary>
        /// 删除登记信息
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        [HttpPost]
        [Authorize(Roles = "AULOGIN|1")]
        public ActionResult DelMesLogin(CommonInputList input)
        {
            try
            {
                var res = _rMSSrv.DelMesLogin(input, UserId);
                return Ok(res);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        /// <summary>
        /// 根据查询条件获取所有warmUp卡控的信息
        /// </summary>
        /// <param name="eqp_id"></param>
        /// <param name="pager"></param>
        /// <returns></returns>
        [HttpGet]
        [Authorize(Roles = "WARMUP_RULE_SETTING|1,WARMUP_RULE_MGMT|1")]
        public ActionResult GetAllEqpCHRules(string eqp_id, [FromQuery] Pager pager = default)
        {
            try
            {
                var res = _rMSSrv.GetAllEqpCHRules(eqp_id, pager);
                return Ok(res);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        #endregion

        /// <summary>
        /// 插入warmUp卡控信息
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        [HttpPost]
        [Authorize(Roles = "WARMUP_RULE_SETTING|1,WARMUP_RULE_MGMT|1")]
        public ActionResult CreateOrUpdateEqpCHRule(EqpChamberRule input)
        {
            try
            {
                input.EVENT_USER = UserId;
                var res = _rMSSrv.CreateOrUpdateEqpCHRule(input);
                return Ok(res);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        /// <summary>
        /// 删除warmUp
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        [HttpPost]
        [Authorize(Roles = "WARMUP_RULE_SETTING|1")]
        public ActionResult DeleteEqpCHRule(CommonInputList input)
        {
            try
            {
                var res = _rMSSrv.DeleteEqpCHRule(input, UserId);
                return Ok(res);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        /// <summary>
        /// 获取规则明细下拉列表
        /// </summary>
        /// <param name="isChamber"></param>
        /// <param name="isDummy"></param>
        /// <returns></returns>
        [HttpGet]
        [Authorize(Roles = "WARMUP_RULE_MGMT|1")]
        public IEnumerable InitComboChRuleSpec(string isChamber, string isDummy)
        {
            var data = _dataCenter.QueryDataTable("GetChamberRulesSpec", _dataCenter.GetDefaultVer(),
                ("IS_CHAMBER", isChamber),
                ("IS_DUMMY", isDummy))?.AsEnumerable();
            var query = (from x in data
                         select new SelectComboxVM
                         {
                             value = x["RULE_ID"].ToString(),
                             label = x["RULE_ID"].ToString()
                         });
            return query.ToArray();
        }

        /// <summary>
        /// 查询所有的规则明细
        /// </summary>
        /// <param name="RuleId"></param>
        /// <param name="pager"></param>
        /// <returns></returns>
        [HttpGet]
        [Authorize(Roles = "WARMUP_RULE_MGMT|1")]
        public ActionResult GetAllEqpCHRulesSpec(string RuleId, [FromQuery] Pager pager = default)
        {
            try
            {
                var res = _rMSSrv.GetAllEqpCHRulesSpec(RuleId, pager);
                return Ok(res);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        /// <summary>
        /// 新增或者修改规则明细
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        [HttpPost]
        [Authorize(Roles = "WARMUP_RULE_MGMT|1")]
        public ActionResult CreateOrUpdateEqpCHRuleSpec(EqpChamberRuleSpec input)
        {
            try
            {
                input.EVENT_USER = UserId;
                var res = _rMSSrv.CreateOrUpdateEqpCHRuleSpec(input);
                return Ok(res);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        /// <summary>
        /// 根据规则ID删除规则明细
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        [HttpPost]
        [Authorize(Roles = "WARMUP_RULE_MGMT|1")]
        public ActionResult DeleteCHRuleSpec(CommonInputList input)
        {
            try
            {
                var res = _rMSSrv.DeleteCHRuleSpec(input, UserId);
                return Ok(res);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        /// <summary>
        /// 根据设备编号，参数编号，参数类型，参数组查询操作历史记录
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        [HttpPost]
        [Authorize(Roles = "RECIPE_MGMT_HIST|1")]
        public ActionResult GetRecipeParamHist(CommonInputV input)
        {
            try
            {
                var res = _rMSSrv.GetRecipeParamHist(input);
                return Ok(res);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        /// <summary>
        /// 根据设备编号，参数编号，参数类型，参数组查询操作历史记录 的数据导出
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        [HttpPost]
        [Authorize(Roles = "RECIPE_MGMT_HIST|1")]
        public ActionResult GetRecipeParamHistExportData(CommonInputV input)
        {
            try
            {
                var res = _rMSSrv.GetRecipeParamHistExportData(input);
                return Ok(res);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        /// <summary>
        /// 设备参数管理 保存
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        [HttpPost]
        [Authorize(Roles = "EQP_PARAM_MGMT|1")]
        public ActionResult CreateOrUpdateEqpPara(EqpParaSpec input)
        {
            try
            {
                input.UPDATE_USER = UserId;
                var res = _rMSSrv.CreateOrUpdateEqpPara(input);
                return Ok(res);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        /// <summary>
        /// 删除设备参数
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        [HttpPost]
        [Authorize(Roles = "EQP_PARAM_MGMT|1")]
        public ActionResult DeleteEqpPara(CommonInputList input)
        {
            try
            {
                var res = _rMSSrv.DeleteEqpPara(input, UserId);
                return Ok(res);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        /// <summary>
        /// 设备参数管理 列表查询
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        [HttpPost]
        [Authorize(Roles = "EQP_PARAM_MGMT|1")]
        public ActionResult GetEqpParaList(CommonInputV input)
        {
            try
            {
                var res = _rMSSrv.GetEqpParaList(input);
                return Ok(res);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        /// <summary>
        /// 建模参数比对履历页面 查询
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Authorize(Roles = "RECIPE_MODIFIED_HIST|1")]
        public ActionResult GetRecipeParamCheckHistList(string modelId, string eqpId, string isResult, string startTime, string endTime, [FromQuery] Pager pager = default)
        {
            try
            {
                var res = _rMSSrv.GetRecipeParamCheckHistList(modelId, eqpId, isResult, startTime, endTime, pager);
                return Ok(res);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        /// <summary>
        /// 获取建模参数履历弹框 参数比较结果表格的数据
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Authorize(Roles = "RECIPE_MODIFIED_HIST|1")]
        public ActionResult GetParaCheckResultHist(string timeKey, [FromQuery] Pager pager = default)
        {
            try
            {
                var res = _rMSSrv.GetParaCheckHist(timeKey, pager);
                return Ok(res);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        /// <summary>
        /// 获取建模参数履历弹框 坐标比较结果表格的数据
        /// </summary>
        /// <param name="timeKey"></param>
        /// <param name="eqpId"></param>
        /// <param name="recipeId"></param>
        /// <param name="pager"></param>
        /// <returns></returns>
        [HttpGet]
        [Authorize(Roles = "RECIPE_MODIFIED_HIST|1")]
        public ActionResult GetRecipeCoordinateCheck(string timeKey, string eqpId, string recipeId, [FromQuery] Pager pager = default)
        {
            try
            {
                var res = _rMSSrv.GetRecipeCoordinateCheck(timeKey, eqpId, recipeId, pager);
                return Ok(res);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        /// <summary>
        /// 建模参数比对履历弹框获取“WB焊线图”的数据
        /// </summary>
        /// <param name="eqpId"></param>
        /// <param name="timeKey"></param>
        /// <param name="recipeId"></param>
        /// <param name="recipeVer"></param>
        /// <returns></returns>
        [HttpGet]
        [Authorize(Roles = "RECIPE_MODIFIED_HIST|1")]
        public ActionResult GetRecipeWireCompareData(string eqpId, string timeKey, string recipeId, string recipeVer)
        {
            try
            {
                var res = _rMSSrv.GetRecipeWireCompareData(eqpId, timeKey, recipeId, recipeVer);
                return Ok(res);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        /// <summary>
        /// 处理EAP返回的“WB焊线图”的数据和“参数比较结果”表格数据 
        /// PPC手动校验
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        [HttpPost]
        [Authorize(Roles = "RECIPE_MODIFIED_HIST|1")]
        public ActionResult DoRecipeManualCompareData([FromBody] JObject data)
        {
            try
            {
                List<RecipeCoordinateCheck> coordinateList = data["wireM"].ToObject<List<RecipeCoordinateCheck>>();
                List<RecipePlateAlignPointCheck> plateAlignPointList = data["rectM"].ToObject<List<RecipePlateAlignPointCheck>>();

                var res = _rMSSrv.DoRecipeManualCompareData(coordinateList, plateAlignPointList);
                return Ok(res);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
