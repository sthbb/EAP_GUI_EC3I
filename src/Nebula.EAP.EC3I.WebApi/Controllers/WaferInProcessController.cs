using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Nebula.EAP.EC3I.WebApi.Services;
using System;
using System.Threading.Tasks;

namespace Nebula.EAP.EC3I.WebApi.Controllers
{
    /// <summary>
    /// 获取设备正在作业的Wafer信息
    /// </summary>
    [ApiController]
    [Route("api/[controller]/[action]")]
    public class WaferInProcessController : ControllerBase
    {
        private readonly WaferInProcessSrv _waferInProcessSrv;

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="waferInProcessSrv"></param>
        public WaferInProcessController(WaferInProcessSrv waferInProcessSrv)
        {
            _waferInProcessSrv = waferInProcessSrv;
        }

        #region 查询
        /// <summary>
        /// 获取设备正在作业的Wafer信息
        /// </summary>
        /// <param name="connectionId">signalR客户端连接ID</param>
        /// <param name="facId">工厂编号</param>
        /// <param name="eqpType">设备工站</param>
        /// <param name="modelId">设备型号</param>
        /// <param name="eqpId">设备编号</param>
        /// <returns></returns>
        [HttpGet]
        public ActionResult GetWaferInProcessByEqpId(string connectionId, string facId, string eqpType, string modelId, string eqpId)
        {
            try
            {
                var res = _waferInProcessSrv.GetWaferInProcessByEqpId(connectionId,facId, eqpType, modelId, eqpId);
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
