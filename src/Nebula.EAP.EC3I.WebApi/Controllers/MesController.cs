using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Nebula.EAP.EC3I.WebApi.ExternalInterface;
using Nebula.EAP.EC3I.WebApi.Models.Chart;
using Nebula.EAP.EC3I.WebApi.Services;
using Nebula.Next.Common.Model;
using Nebula.Next.Common.RedisCommon;
using System;
using System.Collections.Generic;
using System.Linq;
using TNT.Engine;
using TNT.Engine.WebQuery;

namespace Nebula.EAP.EC3I.WebApi.Controllers
{
    /// <summary>
    /// 
    /// </summary>
    //[Authorize]
    [ApiController]
    [Route("api/[controller]/[action]")]    
    [ApiExplorerSettings(GroupName = "RPT")]
    public class MesController : ControllerBase
    {
        private readonly MesSrv _mesSrv;
        private readonly MesService _mesService;

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="mesSrv"></param>
        /// <param name="mesService"></param>
        public MesController([FromServices] MesSrv mesSrv, MesService mesService)
        {
            _mesSrv = mesSrv;
            _mesService = mesService;
        }
                
        /// <summary>
        /// 改机
        /// </summary>
        /// <param name="eqpId"></param>
        /// <param name="workStation"></param>
        /// <param name="lotId"></param>
        /// <returns></returns>
        [HttpGet]
        public IActionResult EqpSetup(string eqpId, string workStation, string lotId)
        {
            string result = _mesSrv.EqpSetup(eqpId, workStation, lotId).Result;
            return Ok(result);
        }

        /// <summary>
        /// 获取一个设备的实时加工状态
        /// </summary>
        /// <param name="cycle"></param>
        /// <param name="eqptype"></param>
        /// <param name="shift"></param>
        /// <param name="starttime"></param>
        /// <param name="endtime"></param>
        /// <returns></returns>
        [Authorize(Roles = "OUTPUTREPORT|1")]
        [HttpGet]
        public object GetOutPutData(string cycle,string eqptype,string shift, string starttime, string endtime)
        {
            return _mesService.GetOutPutData( cycle,  eqptype,  shift,  starttime,  endtime);
        }

        /// <summary>
        /// 获取出货量总计数据
        /// </summary>
        /// <param name="cycle"></param>
        /// <param name="starttime"></param>
        /// <param name="endtime"></param>
        /// <returns></returns>
        [Authorize(Roles = "OUTPUTREPORT|1")]
        [HttpGet]
        public object GetOutSumData(string cycle, string starttime, string endtime)
        {
            return _mesService.GetOutSumData( cycle,  starttime,  endtime);
        }

    }
}
