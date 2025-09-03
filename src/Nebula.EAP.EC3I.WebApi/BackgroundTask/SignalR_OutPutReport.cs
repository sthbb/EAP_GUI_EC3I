using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Nebula.EAP.EC3I.WebApi.Services;
using Nebula.Next.Common.Model;
using Nebula.Next.Common.RedisCommon;
using System;
using System.Collections;
using System.Threading;
using System.Threading.Tasks;
using TNT.Engine.WebQuery;

namespace Nebula.EAP.EC3I.WebApi.BackgroundTask
{
    /// <summary>
    /// 
    /// </summary>
    public class SignalR_OutPutReport : BackgroundService
    {
        private readonly IHubContext<ChatHub> _hubContext;
        private readonly Log _logger;
        private readonly BackgroundServiceCtrl _svrCtrl;
        private readonly BoardSrv _boardSrv;
        /// <summary>
        /// 
        /// </summary>
        /// <param name="log"></param>
        /// <param name="svrCtrl"></param>
        /// <param name="hubContext"></param>
        /// <param name="boardSrv"></param>
        public SignalR_OutPutReport(
            [FromServices] Log log,
            [FromServices] BackgroundServiceCtrl svrCtrl,
            IHubContext<ChatHub> hubContext,
            [FromServices] BoardSrv boardSrv)
        {
            _hubContext = hubContext;
            _logger = log;
            _svrCtrl = svrCtrl;
            _boardSrv = boardSrv;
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
                await Task.Delay(1 * 1000, stoppingToken);
                _logger.AddDebug("Signa Task Service starting");
                while (!stoppingToken.IsCancellationRequested)
                {
                    //循环间隔 
                    await Task.Delay(5 * 1000, stoppingToken);
                    ////服务启用开关
                    if (!_svrCtrl.SR_CommandCenterService) continue;
                    /***
                     * try
                    //{

                    //    _logger.AddDebug($"{DateTime.Now}: SignalR Run Task!\r\n{JsonConvert.SerializeObject(dicChartData)}");//在此写需要执行的任务
                    //    await _hubContext.SendToGroupAsync(GroupName.ServiceMonitor, MethodName.PerformanceInfo, dicChartData.Select(d => d.Value).ToArray());
                    //}
                    //catch (Exception ex)
                    //{
                    //    _loggerF.LogError(ex.ToString());
                    //}
                    //服务启用开关
                    //if (!_svrCtrl.SR_CommandCenterService) continue;
                    */
                    try
                    {
                        ArrayList al = _boardSrv.GetOutPutSum();
                        
                        await _hubContext.SendToGroupAsync(GroupName.CommandCenterMonitor, MethodName.OutPut, al);
                    }
                    catch (Exception ex)
                    {
                        _logger.AddError(ex.ToString());
                    }
                    //循环间隔 
                    await Task.Delay(30 * 60 * 1000, stoppingToken);
                }

                _logger.AddDebug("Signa Task Service stopping");
            }
            catch (Exception ex)
            {
                _logger.AddError(ex.ToString());
            }
        }
    }
}
