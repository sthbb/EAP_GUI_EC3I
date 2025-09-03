using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Nebula.EAP.EC3I.WebApi.Authorization;
using Nebula.EAP.EC3I.WebApi.Models;
using Nebula.EAP.EC3I.WebApi.Models._ViewEntities;
using Nebula.EAP.EC3I.WebApi.Models._ViewPPCEntities;
using Nebula.EAP.EC3I.WebApi.Services;
using Newtonsoft.Json.Linq;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using TNT.Engine.WebQuery;

namespace Nebula.EAP.EC3I.WebApi.Controllers
{
    /// <summary>
    /// PPC GoldenRecipe相关接口
    /// </summary>
    [ApiController]
    [Route("api/[controller]/[action]")]
    [ApiExplorerSettings(GroupName = "PPC")]
    public class GoldenRecipeCompareController : ControllerBase
    { 
        private readonly GoldenRecipeCompareSrv _goldenRecipeCompareSrv;

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="goldenRecipeCompareSrv"></param>
        public GoldenRecipeCompareController([FromServices] GoldenRecipeCompareSrv goldenRecipeCompareSrv)
        {
            _goldenRecipeCompareSrv = goldenRecipeCompareSrv;
        } 

        #region 查询
        /// <summary>
        /// PPC手动校验 获取Golden程序编号及版本
        /// </summary>
        /// <param name="eqpType"></param>
        /// <param name="modelId"></param>
        /// <param name="prodType"></param>
        /// <returns></returns>
        [HttpGet]
        public ActionResult GetGoldenRecipeList(string eqpType, string modelId, string prodType)
        {
            try
            {
                var res = _goldenRecipeCompareSrv.GetGoldenRecipeList(eqpType, modelId, prodType);
                return Ok(res);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        #endregion

        #region 程序比对
        /// <summary>
        /// 执行程序比对
        /// </summary>
        /// <param name="compareItem"></param>
        /// <returns></returns>
        [HttpPost]
        public ActionResult ExecGoldenRecipeCompare(RecipeCompareV compareItem)
        {
            try
            { 
                var res = _goldenRecipeCompareSrv.ExecGoldenRecipeCompare(compareItem);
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
