using Microsoft.AspNetCore.Mvc;
using Nebula.Next.Common.RedisCommon;
using System.Collections.Generic;

namespace Nebula.EAP.EC3I.WebApi.Services
{
    /// <summary>
    /// 后台服务
    /// </summary>
    public class BackgroundServiceCtrl
    {
        private readonly Basic _basicRedis;

        /// <summary>
        /// 日期服务
        /// </summary>
        public bool LogService { get => _basicRedis.GetBgServiceStatus(BgService.LogService.ToString()); }

        /// <summary>
        /// 
        /// </summary>
        public bool SR_RTLogService { get => _basicRedis.GetBgServiceStatus(BgService.SR_RTLogService.ToString()); }

        /// <summary>
        /// 
        /// </summary>
        public bool SR_PerformanceService { get => _basicRedis.GetBgServiceStatus(BgService.SR_PerformanceService.ToString()); }

        /// <summary>
        /// 
        /// </summary>
        public bool SR_CommandCenterService { get => _basicRedis.GetBgServiceStatus(BgService.SR_CommandCenterService.ToString()); }

        /// <summary>
        /// 
        /// </summary>
        public bool SR_CommandCenterInsertReportService { get => _basicRedis.GetBgServiceStatus(BgService.SR_CommandCenterInsertReportService.ToString()); }

        /// <summary>
        /// 
        /// </summary>
        public bool Quartz_SendReportJob { get => _basicRedis.GetBgServiceStatus(BgService.Quartz_SendReportJob.ToString()); }

        /// <summary>
        /// 
        /// </summary>
        public bool SR_FabLogService { get => _basicRedis.GetBgServiceStatus(BgService.SR_FabLogService.ToString()); }

        /// <summary>
        /// 带参构造
        /// </summary>
        /// <param name="basicRedis"></param>
        public BackgroundServiceCtrl([FromServices] Basic basicRedis)
        {
            _basicRedis = basicRedis;
        }
        /// <summary>
        /// 获取所有后台服务状态
        /// </summary>
        /// <returns></returns>
        public Dictionary<string, string> GetAllServiceStatus() => _basicRedis.GetAllBgSvrCfg();
        /// <summary>
        /// 改变LogService状态
        /// </summary>
        /// <param name="isRun"></param>
        public void ChangeLogServiceStatus(bool isRun)
        {
            _basicRedis.SetBgSvrCfg(BgService.LogService.ToString(), isRun);
        }
        /// <summary>
        /// 改变SR_RTLogService状态
        /// </summary>
        /// <param name="isRun"></param>
        public void ChangeSR_RTLogServiceStatus(bool isRun)
        {
            _basicRedis.SetBgSvrCfg(BgService.SR_RTLogService.ToString(), isRun);
        }
        /// <summary>
        /// 改变SR_PerformanceService状态
        /// </summary>
        /// <param name="isRun"></param>
        public void ChangeSR_PerformanceServiceStatus(bool isRun)
        {
            _basicRedis.SetBgSvrCfg(BgService.SR_PerformanceService.ToString(), isRun);
        }

        /// <summary>
        /// 改变SR_CommandCenterService状态
        /// </summary>
        /// <param name="isRun"></param>
        public void ChangeSR_CommandCenterService(bool isRun)
        {
            _basicRedis.SetBgSvrCfg(BgService.SR_CommandCenterService.ToString(), isRun);
        }

        /// <summary>
        /// 改变SR_CommandCenterInsertReportService状态
        /// </summary>
        /// <param name="isRun"></param>
        public void ChangeSR_CommandCenterInsertReportService(bool isRun)
        {
            _basicRedis.SetBgSvrCfg(BgService.SR_CommandCenterInsertReportService.ToString(), isRun);
        }

        /// <summary>
        /// 改变SR_CommandCenterInsertReportService状态
        /// </summary>
        /// <param name="isRun"></param>
        public void ChangeQuartz_SendReportJob(bool isRun)
        {
            _basicRedis.SetBgSvrCfg(BgService.Quartz_SendReportJob.ToString(), isRun);
        }
        /// <summary>
        /// 改变SR_FabLogService状态
        /// </summary>
        /// <param name="isRun"></param>
        public void ChangeFabLogServiceStatus(bool isRun)
        {
            _basicRedis.SetBgSvrCfg(BgService.SR_FabLogService.ToString(), isRun);
        }
    }
    /// <summary>
    /// 服务类型
    /// </summary>
    public enum BgService
    {
        /// <summary>
        /// 日志服务
        /// </summary>
        LogService,
        /// <summary>
        /// 实时日志推送
        /// </summary>
        SR_RTLogService,
        /// <summary>
        /// 服务性能实时推送
        /// </summary>
        SR_PerformanceService,
        /// <summary>
        /// 看板信息实时推送
        /// </summary>
        SR_CommandCenterService,
        /// <summary>
        /// 读取基础数据并计算保存为看板数据
        /// </summary>
        SR_CommandCenterInsertReportService,
        /// <summary>
        /// 定时任务发送报表邮件
        /// </summary>
        Quartz_SendReportJob,
        /// <summary>
        /// 实时推送前道设备加工状态及log
        /// </summary>
        SR_FabLogService,
    }
}
