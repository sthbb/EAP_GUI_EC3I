using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Nebula.EAP.EC3I.WebApi.Models.Chart
{
    /// <summary>
    /// 产出报表
    /// </summary>
    public class Data
    {
        /// <summary>
        /// 工步
        /// </summary>
        public  string STEP { get; set; }
        /// <summary>
        /// 时间段
        /// </summary>
        public  string DATES { get; set; }
        /// <summary>
        /// 班次
        /// </summary>
        public  string SHIFT { get; set; }
        /// <summary>
        /// 数量
        /// </summary>
        public  string QTY { get; set; }
        /// <summary>
        /// 设备工站
        /// </summary>
        public  string EQP_TYPE { get; set; }
        /// <summary>
        /// 时间
        /// </summary>
        public  string EVENT_TIME { get; set; }

    }
    /// <summary>
    /// 
    /// </summary>
    public class DataSummary
    {
        /// <summary>
        /// 时间段
        /// </summary>
        public string DATES { get; set; }
        /// <summary>
        /// 数量
        /// </summary>
        public string QTY { get; set; }
        /// <summary>
        /// 事件时间
        /// </summary>
        public string EVENT_TIME { get; set; }

    }
    /// <summary>
    /// 
    /// </summary>
    public class QtyNums
    {
        /// <summary>
        /// 数量
        /// </summary>
        public string QTY { get; set; }
    }
}
