using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Hosting;
using Nebula.EAP.EC3I.WebApi.Services;
using Nebula.Next.Common.RedisCommon;
using System;
using System.Threading;
using System.Threading.Tasks;
using System.Collections.Generic;
using Nebula.EAP.EC3I.WebApi.Models.FabLog;
using System.Linq;

namespace Nebula.EAP.EC3I.WebApi.BackgroundTask
{
    /// <summary>
    /// 用于有前道剧本服务的EC3I
    /// </summary>
    public class SingalR_FabEqp : BackgroundService
    {
        private readonly IHubContext<ChatHub> _hubContext;
        private readonly Log _logger;

        private readonly FabEqpSrv _fabEqpSrv;
        /// <summary>
        /// 
        /// </summary>
        /// <param name="log"></param>
        /// <param name="hubContext"></param>
        /// <param name="fabEqpSrv"></param>
        public SingalR_FabEqp(
            [FromServices] Log log,
 
            IHubContext<ChatHub> hubContext,
            [FromServices] FabEqpSrv fabEqpSrv)
        {
            _hubContext = hubContext;
            _logger = log;
            _fabEqpSrv = fabEqpSrv;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="stoppingToken"></param>
        /// <returns></returns>
        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            try
            {
                //延迟启动,减少服务器压力 
                await Task.Delay(3 * 1000, stoppingToken);
                _logger.AddDebug("Signa Task Service FabLog starting");
                while (!stoppingToken.IsCancellationRequested)
                {
                    //循环间隔 
                    await Task.Delay(2 * 1000, stoppingToken);
                    /***服务启用开关
                    if (!_svrCtrl.SR_FabLogService) continue;
                    */
                    try
                    {
         
                        List<EqpWaferProcessVM> result = _fabEqpSrv.GetEqpWaferProcessList(60, null);
                        if (result.Count > 0)
                        {
                            await _hubContext.SendToGroupAsync(GroupName.FabEqpMonitor, MethodName.FabEqp, result);
                           /*** //FabLogEqpUtil.UpdateSignalREqp();*/
                        }
                    }
                    catch (Exception ex)
                    {
                        _logger.AddError(ex.ToString());
                    }
                }
                _logger.AddDebug("Signa Task Service FabLog stopping");
            }
            catch (Exception ex)
            {
                _logger.AddError(ex.ToString());
            }
        }
    }
}

