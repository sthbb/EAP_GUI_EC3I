using System;
using TNT.Engine.Entity;

namespace Nebula.EAP.EC3I.WebApi.Models
{
    /// <summary>
    /// 3DFMB报警数量
    /// </summary>
    [DataBase("EAP")]
    [TableName("RPT_ALARM")]
    public class RptAlarm
    {
        /// <summary>
        /// 唯一标识符
        /// </summary>
        [Key]
        [DefaultValue(DefaultValue.AutoGuid)]
        public string GUID { get; set; }
        /// <summary>
        /// 时间关键字
        /// </summary>
        public string TIME_KEY { get; set; }
        /// <summary>
        /// 厂别
        /// </summary>

        public string FAC_ID { get; set; }
        /// <summary>
        /// 设备工站
        /// </summary>
        public string EQP_TYPE { get; set; }
        /// <summary>
        /// 报警总数
        /// </summary>
        public string ALARM_COUNT { get; set; }
        /// <summary>
        /// 开始时间
        /// </summary>
        public DateTime? START_TIME { get; set; }
        /// <summary>
        /// 结束时间
        /// </summary>
        public DateTime? END_TIME { get; set; }
        /// <summary>
        /// 事件时间
        /// </summary>
        public DateTime? EVENT_TIME { get; set; }
    }
}
