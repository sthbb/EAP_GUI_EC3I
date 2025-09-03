using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Nebula.EAP.EC3I.WebApi.Models;
using Nebula.EAP.EC3I.WebApi.Services;
using Nebula.Next.Common.Model;
using Nebula.Next.Common.RedisCommon;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using TNT.Engine.WebQuery;

namespace Nebula.EAP.EC3I.WebApi.Controllers {
    /// <summary>
    /// 
    /// </summary>
    [ApiController]
    [Route("api/[controller]/[action]")]
    public class HomeDataController : ControllerBase {
        private readonly HomeSrv _homeSrv;
        /// <summary>
        /// 
        /// </summary>
        /// <param name="homeSrv"></param>
        public HomeDataController([FromServices] HomeSrv homeSrv) {
            _homeSrv = homeSrv;
        }


        /// <summary>
        /// Recipe报表 查询
        /// </summary>
        /// <returns></returns>
        [Authorize(Roles = "RECIPEREPORT|1")]
        [HttpGet]
        public ActionResult GetEqpCountReport() {
            try {
                var eqpDatas = _homeSrv.GetEqpCount()?.AsEnumerable();
                var onlineCountDatas = eqpDatas.Select(s => new AmontCount
                {
                    Count = s["上线的机台数量"].ToString()
                }).ToList();
                var rcpHisDatas = _homeSrv.GetRcpHistCount()?.AsEnumerable();
                var rcpHisCountDatas = rcpHisDatas.Select(s => new AmontCount
                {
                    Count = s["上传Recipe的数量"].ToString()
                }).ToList();
                var rcpSpecDatas = _homeSrv.GetRcpSpecCount()?.AsEnumerable();
                var rcpSpecCountDatas = rcpSpecDatas.Select(s => new AmontCount
                {
                    Count = s["参数维护的Recipe数量"].ToString()
                }).ToList();
                var rcpDatas = _homeSrv.GetRcpCount()?.AsEnumerable();
                var rcpCountDatas = rcpDatas.Select(s => new AmontCount
                {
                    Count = s["程序审核的数量"].ToString()
                }).ToList();
                 return Ok(new HomePage
                 {
                     ON_LINE = onlineCountDatas,
                     RECIPE_HIST_CUNT = rcpHisCountDatas,
                     RECIPE_SPEC_CUNT = rcpSpecCountDatas,
                     RECIPE_CUNT = rcpCountDatas
                 });
            } catch  {
                return null;
                throw;
            }
        }
     }
}
