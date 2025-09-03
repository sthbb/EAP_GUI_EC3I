using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Nebula.EAP.EC3I.WebApi.Models.Chart
{
    /// <summary>
    /// 
    /// </summary>
    public class TodayAlarmCount
    {
        /// <summary>
        /// 设备工站
        /// </summary>
        public string EQP_TYPE { get; set; }
        /// <summary>
        /// 报警总数
        /// </summary>
        public string ALARM_COUNT { get; set; }
    }
}
