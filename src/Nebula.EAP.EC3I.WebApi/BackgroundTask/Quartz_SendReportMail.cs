using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Hosting;
using Nebula.EAP.EC3I.WebApi.Jobs;
using Nebula.EAP.EC3I.WebApi.Services;
using Nebula.Next.Common.RedisCommon;
using Quartz;
using Quartz.Spi;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Nebula.EAP.EC3I.WebApi.BackgroundTask
{
    /// <summary>
    /// 
    /// </summary>
    public class QuartzSendReportMail : BackgroundService
    {
        private readonly Log _logger;
        private readonly ISchedulerFactory _schedulerFactory;
        private readonly IJobFactory _jobFactory;
        private readonly BackgroundServiceCtrl _svrCtrl;
        /// <summary>
        /// 
        /// </summary>
        /// <param name="log"></param>
        /// <param name="svrCtrl"></param>
        /// <param name="schedulerFactory"></param>
        /// <param name="jobFactory"></param>
        public QuartzSendReportMail(
            [FromServices] Log log,
            [FromServices] BackgroundServiceCtrl svrCtrl,
            ISchedulerFactory schedulerFactory,
            [FromServices] IJobFactory jobFactory)
        {
            _logger = log;
            _schedulerFactory = schedulerFactory;
            _svrCtrl = svrCtrl;
            _jobFactory = jobFactory;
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
                await Task.Delay(10 * 1000, stoppingToken);
                _logger.AddDebug("Quartz Task Service starting Quartz_SendReportMail");

                try
                {
                    //通过调度工厂获得调度器
                    var _scheduler = await _schedulerFactory.GetScheduler(stoppingToken);
                    //使用自定义工厂
                    _scheduler.JobFactory = _jobFactory;
                    //开启调度器
                    await _scheduler.Start(stoppingToken);
                    //创建一个触发器
                    var trigger = TriggerBuilder.Create()
                                    .WithCronSchedule("18 30 9 * * ? *")//设置触发时间  cron表达式
                                    .UsingJobData("REPORT_IS_SEND", _svrCtrl.Quartz_SendReportJob)//设置开关参数
                                    .Build();

                    //创建任务
                    var jobDetail = JobBuilder.Create<ReportSendJob>()//添加job
                                    .WithIdentity("job", "group")
                                    .Build();
                    //将触发器和任务器绑定到调度器中
                    await _scheduler.ScheduleJob(jobDetail, trigger, stoppingToken);

                    while (!stoppingToken.IsCancellationRequested)
                    {
                        //更新开关
                        await Task.Delay(60 * 1000, stoppingToken);
                        trigger.JobDataMap["REPORT_IS_SEND"] = _svrCtrl.Quartz_SendReportJob;
                    }

                }
                catch (Exception ex)
                {
                    _logger.AddError("Quartz_SendReportMail=>" + ex.ToString());
                }

                _logger.AddDebug("Quartz_SendReportMail Task Service stopping");
            }
            catch (Exception ex)
            {
                _logger.AddDebug(ex.ToString());
            }
        }


    }
}
