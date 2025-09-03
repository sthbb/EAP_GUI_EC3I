using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Nebula.EAP.EC3I.WebApi.Models.Chart;
using Nebula.EAP.EC3I.WebApi.Services;
using Nebula.Next.Common.Model;
using Nebula.Next.Common.RedisCommon;
using Nebula.Next.Common.Utilities;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using TNT.Engine.WebQuery;

namespace Nebula.EAP.EC3I.WebApi.BackgroundTask
{
    /// <summary>
    /// 
    /// </summary>
    public class SignalR_GreenRateDay : BackgroundService
    {
 
        private readonly IHubContext<ChatHub> _hubContext;
        private readonly Log _logger;
        private readonly BackgroundServiceCtrl _svrCtrl;
        private readonly ILogger _loggerF;
        private readonly EptSrv _eptSrv;
        /// <summary>
        /// 
        /// </summary>
        /// <param name="log"></param>
        /// <param name="svrCtrl"></param>
        /// <param name="hubContext"></param>
        /// <param name="eptSrv"></param>
        /// <param name="LoggerF"></param>

        public SignalR_GreenRateDay(
            [FromServices] Log log,
            [FromServices] BackgroundServiceCtrl svrCtrl,
            IHubContext<ChatHub> hubContext,
            [FromServices] EptSrv eptSrv,
            ILogger LoggerF)
        {
            _hubContext = hubContext;
            _logger = log;
            _svrCtrl = svrCtrl;
            _eptSrv = eptSrv;
            _loggerF = LoggerF;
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
                bool i = true;
                while (!stoppingToken.IsCancellationRequested)
                {
                    //循环间隔 
                    await Task.Delay(1 * 30 * 1000, stoppingToken);
                    //服务启用开关
                    if (!_svrCtrl.SR_CommandCenterService)
                    {
                        //循环间隔 
                        await Task.Delay(10 * 1000, stoppingToken);
                        continue;
                    }

                    if (i)
                    {
                        try
                        {
                            Dictionary<string, TodayGreenRate> dicBoardChartData = _eptSrv.GetGreenRateDay4Board();

                            _logger.AddDebug($"{DateTime.Now}: SignalR Run Task!\r\n{JsonConvert.SerializeObject(dicBoardChartData)}");//在此写需要执行的任务
                            await _hubContext.SendToGroupAsync(GroupName.CommandCenterMonitor, MethodName.GreenRateDataDay, dicBoardChartData.Select(d => d.Value).ToArray());
                        }
                        catch (Exception ex)
                        {
                            string msg = ex.ToString();
                            _loggerF.LogError("{msg}", msg);
                        }
                        i = false;
                    }
                    else {
                        try
                        {
                            Dictionary<string, TodayGreenRate> dicBoardChartData = _eptSrv.GetGreenRate4Board();
                            _logger.AddDebug($"{DateTime.Now}: SignalR Run Task!\r\n{JsonConvert.SerializeObject(dicBoardChartData)}");//在此写需要执行的任务
                            await _hubContext.SendToGroupAsync(GroupName.CommandCenterMonitor, MethodName.GreenRateData, dicBoardChartData.Select(d => d.Value).ToArray());
                        }
                        catch (Exception ex)
                        {
                            _logger.AddError(ex.ToString());
                        }
                        i = true;

                    }

                    

                    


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

