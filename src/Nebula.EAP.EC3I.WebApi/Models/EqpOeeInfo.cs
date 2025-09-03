using System;
using TNT.Engine.Entity;

namespace Nebula.EAP.EC3I.WebApi.Models
{
    /// <summary>
    /// 设备工站稼动率报表
    /// </summary>
    [DataBase("EAP")]
    [TableName("EQP_OEE_INFO")]
    public class EqpOeeInfo
    {
        /// <summary>
        /// 设备工站
        /// </summary>
        [Key]
        public string EQP_TYPE { get; set; }

        /// <summary>
        /// 设备稼动率
        /// </summary>
        public int OEE { get; set; }

        /// <summary>
        /// 报表时间
        /// </summary>
        public DateTime SEND_REPORT_TIME { get; set; }

        /// <summary>
        /// 设备型号
        /// </summary>
        [Key]
        public string MODEL_ID { get; set; }
    }
}
