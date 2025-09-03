using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Nebula.EAP.EC3I.WebApi.Models.Chart;
using Nebula.EAP.EC3I.WebApi.Services;
using Nebula.Next.Common.Model;
using Nebula.Next.Common.RedisCommon;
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
    public class SignalR_PerformanceService : BackgroundService
    {
        readonly WebQueryCenter _dataCenter;
        private readonly IHubContext<ChatHub> _hubContext;
        private readonly Log _logger;
        private readonly BackgroundServiceCtrl _svrCtrl;

        private readonly CommonService _commonService;
        /// <summary>
        /// 
        /// </summary>
        /// <param name="commonService"></param>
        /// <param name="log"></param>
        /// <param name="svrCtrl"></param>
        /// <param name="hubContext"></param>
        /// <param name="dataCenter"></param>
        public SignalR_PerformanceService(
            [FromServices] CommonService commonService,
            [FromServices] Log log,

            [FromServices] BackgroundServiceCtrl svrCtrl,
            IHubContext<ChatHub> hubContext,

            [FromServices] WebQueryCenter dataCenter)
        {
            _hubContext = hubContext;
            _logger = log;
            _svrCtrl = svrCtrl;
           
            _commonService = commonService;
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
                    //循环间隔 
                    await Task.Delay(5 * 1000, stoppingToken);
                    ////服务启用开关
                    if (!_svrCtrl.SR_CommandCenterService) continue;
                    /***
                    //try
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
                        Dictionary<string, CurrEqpState> dicBoardChartData = new Dictionary<string, CurrEqpState>();
                        var fac = _commonService.GetEnumDefListByEnumId("FAC_ID");
                        var eqptype = _commonService.GetEnumDefListByEnumId("EQP_TYPE");

                        string facId = "";
                        string eqpType = "";

                        foreach (var facid in fac)
                        {
                            facId = string.Join(",",facId, facid.ENUM_VAL.ToString());
                        }

                        foreach(var etype in eqptype)
                        {
                            eqpType = string.Join(",", eqpType, etype.ENUM_VAL.ToString());
                        }

                        List<CurrEqpState> eqps = _dataCenter.QueryDataTable("GetCurrentEqpState", _dataCenter.GetDefaultVer(),("FAC_ID", facId),("EQP_TYPE", eqpType))?.ToList<CurrEqpState>();
                        if (eqps == null)
                        {
                            return;
                        }
                        foreach (CurrEqpState eqp in eqps)
                        {
                            dicBoardChartData.Add(eqp.EQP_ID,eqp);
                        }
                        //_logger.AddDebug($"{DateTime.Now}: SignalR Run Task!\r\n{JsonConvert.SerializeObject(dicBoardChartData)}");//在此写需要执行的任务
                        await _hubContext.SendToGroupAsync(GroupName.CommandCenterMonitor, MethodName.CommandCenterData, dicBoardChartData.Select(d => d.Value).ToArray());
                    }
                    catch (Exception ex)
                    {
                        _logger.AddError(ex.ToString());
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
