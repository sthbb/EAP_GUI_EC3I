using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Nebula.EAP.EC3I.WebApi.Authorization;
using Nebula.EAP.EC3I.WebApi.Models.EESEntities;
using Nebula.EAP.EC3I.WebApi.Services;
using System;


namespace Nebula.EAP.EC3I.WebApi.Controllers
{
    /// <summary>
    /// EESWinform相关接口
    /// </summary>
    [ApiController]
    [Route("api/[controller]/[action]")]
    public class EesWinformController : ControllerBase
    {
        private readonly ILogger<EesWinformController> _logger;
        private readonly EesWinformSrv _winformSrv;

        /// <summary>
        /// （暂未使用）
        /// </summary>
        /// <param name="logger"></param>
        /// <param name="winformSrv"></param>
        public EesWinformController(ILogger<EesWinformController> logger, EesWinformSrv winformSrv)
        {
            this._logger = logger;
            this._winformSrv = winformSrv;
        }
        /// <summary>
        /// 登录（暂未使用）
        /// </summary>
        /// <param name="message"></param>
        /// <returns></returns>
        [HttpPost]
        [AllowAnonymous]
        public IActionResult Login(RequestMessage message)
        {
            try
            {
                string controlName = "EESWinform";
                string functionName = "ReceiveAndRoutingMessage";
                string msg = _winformSrv.Login(message, controlName, functionName);
                return Ok(msg);
            }
            catch (Exception ex)
            {
                string msg = ex.Message;
                _logger.LogError("{msg}",msg);
                return BadRequest(ex);
            }
        }
        /// <summary>
        /// 需要Token验证的接口（暂未使用）
        /// </summary>
        /// <param name="message"></param>
        /// <returns></returns>
        [HttpPost]
        //[Authorize("Permission")]
        public IActionResult ReceiveAndRoutingMessage(RequestMessage message)
        {
            try
            {
                string msg = _winformSrv.ReceiveAndRoutingMessage(message);
                return Ok(msg);
            }
            catch (Exception ex)
            {
                string msg = ex.Message;
                _logger.LogError("{msg}", msg);
                return BadRequest(ex);
            }
        }
        /// <summary>
        /// 不需要token验证的接口（暂未使用）
        /// </summary>
        /// <param name="message"></param>
        /// <returns></returns>
        [HttpPost]
        [AllowAnonymous]
        public IActionResult ReceiveAndRoutingMessageNoToken(RequestMessage message)
        {
            try
            {
                string msg = _winformSrv.ReceiveAndRoutingMessage(message);
                return Ok(msg);
            }
            catch (Exception ex)
            {
                string msg = ex.Message;
                _logger.LogError("{msg}", msg);
                return BadRequest(ex);
            }
        }

        /// <summary>
        /// 获取心跳包（暂未使用）
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [AllowAnonymous]
        public IActionResult HeartBeat()
        {
            return Ok();
        }

        
    }
}
