using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Nebula.EAP.EC3I.WebApi.Models;
using Nebula.EAP.EC3I.WebApi.Services;
using Nebula.Next.Common.Model;
using Nebula.Next.Common.RedisCommon;
using Nebula.Next.Common.Utilities;
using System;
using System.Collections.Generic;
using System.Globalization;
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
    public class SignalR_Insert_CheckFail:BackgroundService
    {
        readonly WebQueryCenter _dataCenter;
 
        private readonly Log _logger;
        private readonly BackgroundServiceCtrl _svrCtrl;
        /// <summary>
        /// 
        /// </summary>
        /// <param name="log"></param>
        /// <param name="svrCtrl"></param>
        /// <param name="dataCenter"></param>
        public SignalR_Insert_CheckFail(
            [FromServices] Log log,
            [FromServices] BackgroundServiceCtrl svrCtrl,

            [FromServices] WebQueryCenter dataCenter)
        {
         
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
                        DateTime now = DateTime.Now;
                        DateTime last = now.AddHours(-1);
                        string nowHour = now.ToString("yyyy-MM-dd HH");
                        string lastHour = last.ToString("yyyy-MM-dd HH");
                        var dayStr = "";
                        var dayEnd = "";
                        var dt_min = now.Minute;
                        if (dt_min >= 0 && dt_min < 30)
                        {
                            dayStr = lastHour + ":30:00";
                            dayEnd = lastHour + ":59:59";
                        }
                        else
                        {
                            dayStr = nowHour + ":00:00";
                            dayEnd = nowHour + ":30:00";
                        }
                        TransactionHelper trans = new TransactionHelper();
                        List<BoardCheckFailReport> datatable = _dataCenter.QueryDataTable("GetCheckFail", _dataCenter.GetDefaultVer(), ("START_TIME", dayStr), ("END_TIME", dayEnd)).ToList<BoardCheckFailReport>();
                        foreach (BoardCheckFailReport checkFail in datatable)
                        {
                            BoardCheckFailReport entity = new BoardCheckFailReport();
                            entity.GUID = Guid.NewGuid().ToString();
                            entity.TIME_KEY = TimeUtil.GetNowDateTime_20();
                            entity.EQP_TYPE = checkFail.EQP_TYPE;
                            entity.ERROR_COUNT = checkFail.ERROR_COUNT;
                            entity.START_TIME = Convert.ToDateTime(dayStr);
                            entity.END_TIME = Convert.ToDateTime(dayEnd) ;
                            entity.EVENT_TIME = now;
                            trans.AddInsertTrans<BoardCheckFailReport>(entity);
                                             
                        }
                        trans.RunTransaction();

                        //循环间隔 
                        await Task.Delay(30 * 60 * 1000, stoppingToken);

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
