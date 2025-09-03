using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Nebula.EAP.EC3I.WebApi.Models.Chart;
using Nebula.EAP.EC3I.WebApi.Services;
using Nebula.Next.Common.RedisCommon;
using Nebula.Next.Common.Utilities;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using TNT.Engine;
using TNT.Engine.WebQuery;

namespace Nebula.EAP.EC3I.WebApi.BackgroundTask
{
    /// <summary>
    /// 
    /// </summary>
    public class SignalR_CheckFailReport : BackgroundService
    {
        readonly WebQueryCenter _dataCenter;
        private readonly IHubContext<ChatHub> _hubContext;
        private readonly Log _logger;
        private readonly BackgroundServiceCtrl _svrCtrl;
        /// <summary>
        /// 
        /// </summary>
        /// <param name="log"></param>
        /// <param name="svrCtrl"></param>
        /// <param name="hubContext"></param>
        /// <param name="dataCenter"></param>
        public SignalR_CheckFailReport(
            [FromServices] Log log,
            [FromServices] BackgroundServiceCtrl svrCtrl,
            IHubContext<ChatHub> hubContext,
            [FromServices] WebQueryCenter dataCenter
)
        {
            _hubContext = hubContext;
            _logger = log;
            _svrCtrl = svrCtrl;
            _dataCenter = dataCenter;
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
                        Dictionary<string, BoardCheckFailData> dicBoardChartData = new Dictionary<string, BoardCheckFailData>();
                        for (int i = 1; i < 7; i++)
                        {
                            DateTime week = DateTime.Now.AddDays(-1 * i);
                            string weekDays = week.ToString("yyyy-MM-dd");
                            var dayStr = weekDays + " 00:00:00";
                            var dayEnd = weekDays + " 23:59:59";
                            List<BoardCheckFailData> datatable = _dataCenter.QueryDataTable("GetBoardCheckFail", _dataCenter.GetDefaultVer(), ("START_TIME", dayStr), ("END_TIME", dayEnd)).ToList<BoardCheckFailData>();
                            foreach (BoardCheckFailData BoardCheckFailData in datatable)
                            {
                                dicBoardChartData.Add(BoardCheckFailData.EQP_TYPE + i, BoardCheckFailData);
                            }
                        }

                        _logger.AddDebug($"{DateTime.Now}: SignalR Run Task!\r\n{JsonConvert.SerializeObject(dicBoardChartData)}");//在此写需要执行的任务
                        await _hubContext.SendToGroupAsync(GroupName.CommandCenterMonitor, MethodName.CheckFailData, dicBoardChartData.Select(d => d.Value).ToArray());
                    }
                    catch (Exception ex)
                    {
                        _logger.AddError(ex.ToString());
                    }

                    //循环间隔 
                    await Task.Delay(2 * 60 * 60 * 1000, stoppingToken);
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
