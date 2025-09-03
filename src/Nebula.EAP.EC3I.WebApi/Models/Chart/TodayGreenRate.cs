using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Nebula.EAP.EC3I.WebApi.Models.Chart
{
    /// <summary>
    /// 今日绿灯率
    /// </summary>
    public class TodayGreenRate
    {
        
        /// <summary>
        /// 设备工站
        /// </summary>
        public  string EQP_TYPE { get; set; }
       /// <summary>
       /// 事件时间
       /// </summary>
        public  string EVENT_TIME { get; set; }
        /// <summary>
        /// 绿灯率
        /// </summary>
        public  string GREEN_RATE { get; set; }
    }
}
