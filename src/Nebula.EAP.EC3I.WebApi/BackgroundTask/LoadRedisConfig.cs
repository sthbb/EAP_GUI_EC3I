using Microsoft.AspNetCore.Mvc;
using Nebula.EAP.EC3I.WebApi.Services;
using System;
using System.Threading;
using System.Threading.Tasks;
using Nebula.Next.Common;
using Nebula.Next.Common.Base;
using TNT.Engine;
using TNT.Engine.WebQuery.Model;
using System.Linq;
using Newtonsoft.Json;

namespace Nebula.EAP.EC3I.WebApi.BackgroundTask
{   /// <summary>
    /// 初始化REDIS中配置
    /// </summary>
    public class LoadRedisConfig : BaseServiceConfig
    {
        readonly BackgroundServiceCtrl _bgSvr;
        /// <summary>
        /// 
        /// </summary>
        /// <param name="service"></param>
        /// <param name="bgSvr"></param>
        public LoadRedisConfig([FromServices] IServiceProvider service, [FromServices] BackgroundServiceCtrl bgSvr) : base(service)
        {
            _bgSvr = bgSvr;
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
                _log.AddDebug("Load Redis Config Starting");
                //延迟启动,减少服务器压力 
                await Task.Delay(1 * 1000, stoppingToken);
                try
                {
                    
                    var bgSvr = _bgSvr.GetAllServiceStatus();
                     /***Initialize BgSvrStatus （Basic）
                    //var SR_CommandCenterService = (from data in bgSvr where data.Key == BgService.SR_CommandCenterService.ToString() select data.Value.ToString().ToLower().Equals("1") ? true : false).FirstOrDefault().ToString();
                    //var SR_CommandCenterInsertReportService = (from data in bgSvr where data.Key == BgService.SR_CommandCenterInsertReportService.ToString() select data.Value.ToString().ToLower().Equals("1") ? true : false).FirstOrDefault().ToString();
                     */
                    var SR_CommandCenterService = true;
                    var SR_CommandCenterInsertReportService = true;
                    var Quartz_SendReportJob = true;

                    foreach (var item in bgSvr)
                    {
                        if (item.Key == BgService.SR_CommandCenterService.ToString())
                        {
                            if (!item.Value.ToString().ToLower().Equals("1"))
                                SR_CommandCenterService = false;
                        }
                        else if (item.Key == BgService.SR_CommandCenterInsertReportService.ToString())
                        {
                            if (!item.Value.ToString().ToLower().Equals("1"))
                                SR_CommandCenterInsertReportService = false;
                        }
                        else if (item.Key == BgService.Quartz_SendReportJob.ToString())
                        {
                            if (item.Value.ToString().ToLower().Equals("1"))
                            {
                                continue;
                            }
                            Quartz_SendReportJob = false;
                        }
                    }
                    _bgSvr.ChangeSR_CommandCenterService(SR_CommandCenterService);
                    _bgSvr.ChangeSR_CommandCenterInsertReportService(SR_CommandCenterInsertReportService);
                    _bgSvr.ChangeQuartz_SendReportJob(Quartz_SendReportJob);
                }
                catch (Exception ex)
                {
                    _log.AddError($"Load Redis Config Error:{ex}");
                }

                _log.AddDebug("Load Redis Config Stopping");
            }
            catch (Exception ex)
            {
                _log.AddError($"Load Redis Config Error:{ex}");
            }
        }
    }
}
