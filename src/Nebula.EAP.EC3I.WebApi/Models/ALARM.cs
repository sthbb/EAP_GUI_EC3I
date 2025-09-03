using System;
using TNT.Engine.Entity;

namespace Nebula.EAP.EC3I.WebApi.Models
{
    /// <summary>
    /// 实时报警表
    /// </summary>
    [DataBase("EAP")]
    [TableName("ALARM")]
    public class Alarm
    {
        /// <summary>
        /// ALARM_ID
        /// </summary>
        [Key]
        public virtual string ALARM_ID { get; set; }

        /// <summary>
        /// EQP_ID
        /// </summary>
        [Key]
        public virtual string EQP_ID { get; set; }

        /// <summary>
        /// ALARM_LEVEL
        /// </summary>
        public virtual string ALARM_LEVEL { get; set; }

        /// <summary>
        /// ALARM_TEXT
        /// </summary>
        public virtual string ALARM_TEXT { get; set; }

        /// <summary>
        /// ALARM_STATE
        /// </summary>
        public virtual string ALARM_STATE { get; set; }

        /// <summary>
        /// EVENT_TIME
        /// </summary>
        public virtual DateTime? EVENT_TIME { get; set; }

    }

   
}