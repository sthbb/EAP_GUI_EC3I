using System;
using TNT.Engine.Entity;

namespace Nebula.EAP.EC3I.WebApi.Models
{
    /// <summary>
    /// 警报历史
    /// </summary>
    [DataBase("EAP")]
    [TableName("ALARM_HIST")]
    public class AlarmHist
    {
        /// <summary>
        /// 唯一标识符
        /// </summary>
        [Key]
        public string GUID { get; set; }//2020-4-17
        /// <summary>
        /// 时间关键字
        /// </summary>
        [Key]
        public string TIME_KEY { get; set; }
        /// <summary>
        /// 警报编号
        /// </summary>
        [Key]
        public string ALARM_ID { get; set; }
        /// <summary>
        /// 设备编号
        /// </summary>
        [Key]
        public string EQP_ID { get; set; }
        /// <summary>
        /// 报警等级
        /// </summary>
        public string ALARM_LEVEL { get; set; }
        /// <summary>
        /// 警报文本
        /// </summary>
        public string ALARM_TEXT { get; set; }
        /// <summary>
        /// 报警状态
        /// </summary>
        public string ALARM_STATE { get; set; }
        /// <summary>
        /// 事件时间
        /// </summary>
        public DateTime EVENT_TIME { get; set; }
        /// <summary>
        /// 结束时间
        /// </summary>
        public virtual DateTime END_TIME { get; set; }
        /// <summary>
        /// 报警时长
        /// </summary>
        public virtual long? ALARM_DUR { get; set; }
        /// <summary>
        /// 是否重复报警
        /// </summary>
        public virtual Int16? REPEAT_ALARM { get; set; }
        /// <summary>
        /// 废弃设计/报警次数达2次锁机，解机后恢复0次
        /// </summary>
        public virtual Int16? CRITICAL_ALARM { get; set; }//2020-4-17

    }

 
}
