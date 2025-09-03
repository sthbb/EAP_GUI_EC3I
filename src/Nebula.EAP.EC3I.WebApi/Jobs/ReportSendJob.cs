using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Nebula.EAP.EC3I.WebApi.Services;
using Quartz;
using System;
using System.Threading.Tasks;

namespace Nebula.EAP.EC3I.WebApi.Jobs
{
    /// <summary>
    /// 
    /// </summary>
    [DisallowConcurrentExecution]
    public class ReportSendJob : IJob
    {
        private readonly SendMailSrv _sendMailSrv;
        private readonly ILogger<ReportSendJob> _logger;
        /// <summary>
        /// 
        /// </summary>
        /// <param name="logger"></param>
        /// <param name="sendMailSrv"></param>
        public ReportSendJob(ILogger<ReportSendJob> logger,[FromServices]SendMailSrv sendMailSrv)
        {
            _sendMailSrv = sendMailSrv;
            _logger = logger;   
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="context"></param>
        /// <returns></returns>
        public Task Execute(IJobExecutionContext context)
        {
            try
            {
                var triggerData = context.Trigger.JobDataMap;
                var IS_SEND = triggerData.GetInt("REPORT_IS_SEND");
                if (IS_SEND == 1)
                {
                    //发送邮件
                    return Task.Run(() =>
                    {
                        _sendMailSrv.SendReportMail();
                    });
                }
                else
                {
                    //取消发送
                    return Task.CompletedTask;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError("ReportSendJob Error: {ex}",ex);
            }
            return Task.CompletedTask;



        }
    }
}
