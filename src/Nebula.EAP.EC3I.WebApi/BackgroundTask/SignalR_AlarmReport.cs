using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Nebula.EAP.EC3I.WebApi.Models.Chart;
using Nebula.EAP.EC3I.WebApi.Services;
using Nebula.Next.Common.Model;
using Nebula.Next.Common.RedisCommon;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Nebula.EAP.EC3I.WebApi.BackgroundTask
{
    /// <summary>
    /// 
    /// </summary>
    public class SignalR_AlarmReport : BackgroundService
    {
        private readonly IHubContext<ChatHub> _hubContext;
        private readonly Log _logger;
        private readonly BackgroundServiceCtrl _svrCtrl;
        private readonly EptSrv _eptSrv;
        /// <summary>
        /// 
        /// </summary>
        /// <param name="log"></param>
        /// <param name="svrCtrl"></param>
        /// <param name="hubContext"></param>
        /// <param name="eptSrv"></param>
        public SignalR_AlarmReport(
            [FromServices] Log log,
            [FromServices] BackgroundServiceCtrl svrCtrl,
            IHubContext<ChatHub> hubContext,
            [FromServices] EptSrv eptSrv)
        {
            _hubContext = hubContext;
            _logger = log;
            _svrCtrl = svrCtrl;
            _eptSrv = eptSrv;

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
                    //服务启用开关
                    if (!_svrCtrl.SR_CommandCenterService)
                    {
                        //循环间隔 
                        await Task.Delay(10 * 1000, stoppingToken);
                        continue;
                    }
                    try
                    {
                        Dictionary<string, TodayAlarmCount> dicBoardChartData = _eptSrv.GetAlarmReportDate4Board();

                        _logger.AddDebug($"{DateTime.Now}: SignalR Run Task!\r\n{JsonConvert.SerializeObject(dicBoardChartData)}");//在此写需要执行的任务
                        await _hubContext.SendToGroupAsync(GroupName.CommandCenterMonitor, MethodName.AlarmCountData, dicBoardChartData.Select(d => d.Value).ToArray());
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
