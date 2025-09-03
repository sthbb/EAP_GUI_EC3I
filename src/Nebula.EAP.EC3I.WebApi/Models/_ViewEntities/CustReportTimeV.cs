using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Nebula.EAP.EC3I.WebApi.Models._ViewEntities
{
    /// <summary>
    /// 
    /// </summary>
    public class CustReportTimeV
    {
        /// <summary>
        /// 设备工站
        /// </summary>
        public string EQP_TYPE { get; set; }
        /// <summary>
        /// 稼动率
        /// </summary>
        public double? OEE { get; set; }
        /// <summary>
        /// 发送报告时间
        /// </summary>
        public string SEND_REPORT_TIME { get; set; }
        /// <summary>
        /// 时长
        /// </summary>
        public double? DUR_TIME { get; set; }
        /// <summary>
        /// 为了给TMS监控页面OEE计算传入参数所加
        /// </summary>
        public string MODEL_ID { get; set; } 
    }
}
