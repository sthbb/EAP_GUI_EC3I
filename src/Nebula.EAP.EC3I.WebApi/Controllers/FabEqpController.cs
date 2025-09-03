using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Nebula.EAP.EC3I.WebApi.Models;
using Nebula.EAP.EC3I.WebApi.Models.FabLog;
using Nebula.EAP.EC3I.WebApi.Services;
using Nebula.Next.Common.Model;
using Nebula.Next.Common.RedisCommon;
using System;
using System.Collections.Generic;
using System.Linq;
using TNT.Engine.WebQuery;

namespace Nebula.EAP.EC3I.WebApi.Controllers
{
    /// <summary>
    /// Fab相关接口
    /// </summary>
    [ApiController]
    [Route("api/[controller]/[action]")]
    public class FabEqpController:ControllerBase
    {
        private readonly Log _log;
        private readonly FabEqpSrv _fabEqpSrv;
        /// <summary>
        /// 
        /// </summary>
        /// <param name="log"></param>
        /// <param name="fabEqpSrv"></param>
        public FabEqpController([FromServices]  Log log,FabEqpSrv fabEqpSrv )
        {
            _log = log;
            _fabEqpSrv = fabEqpSrv;
        }

        /// <summary>
        /// 获取所有设备
        /// </summary>
        /// <returns></returns>
        [Authorize(Roles = "BOARD_FAB|1")]
        [HttpGet]
        public IActionResult GetModelAndEqpList()
        {
            try
            {
                List<Eqp> result = _fabEqpSrv.GetModelAndEqpList();
                List<string> modelList = result?.Select(item => item.MODEL_ID).Distinct().ToList() ?? new();
                IEnumerable<object> list = modelList.Select(model => new
                {
                    label = model,
                    children = result.Where(x => x.MODEL_ID == model).Select(x => new { label = x.EQP_ID }).ToList()
                });
                return Ok(list);
            }
            catch (Exception ex)
            {
                _log.AddError($"GetModelAndEqpList Error: {ex}");
                return BadRequest();
            }
        }

        /// <summary>
        /// 获取一个设备的实时加工状态
        /// </summary>
        /// <param name="eqpId"></param>
        /// <returns></returns>
        [Authorize(Roles = "BOARD_FAB|1")]
        [HttpGet]
        public IActionResult GetEqpWaferProcess(string eqpId)
        {
            try
            {
                List<EqpWaferProcessVM> list = _fabEqpSrv.GetEqpWaferProcessList(10, eqpId);
                /*** List < EqpWaferProcessVM > list = _fabEqpSrv.GetEqpWaferProcessTest(5,eqpId);***/
                return Ok(list);
            }
            catch (Exception ex)
            {
                _log.AddError($"GetEqpWaferProcess Error: {ex}");
                return BadRequest();
            }
        }
        /// <summary>
        /// 收到推送的对应设备FabLog时，回调报备有用到的设备，下次就只推送有最近报备好的设备FabLog数据,防止推送设备数据过多浪费资源
        /// </summary>
        /// <param name="eqpId"></param>
        /// <returns></returns>
        [Authorize(Roles = "BOARD_FAB|1")]
        [HttpPost]
        public IActionResult NotifyEqp(string eqpId)
        {
            FabLogEqpUtil.AddNewEqp(eqpId);
            return Ok();
        }

    }
}
