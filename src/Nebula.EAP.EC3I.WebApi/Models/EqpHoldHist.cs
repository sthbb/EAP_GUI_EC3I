using System;
using TNT.Engine.Entity;

namespace Nebula.EAP.EC3I.WebApi.Models
{
    /// <summary>
    /// 
    /// </summary>
    [DataBase("EAP")]
    [TableName("EQP_HOLD_HIST")]
    public class EqpHoldHist
    {
        /// <summary>
        /// 
        /// </summary>
        [Key]
        public string GUID { get; set; }
        /// <summary>
        /// TIME_KEY
        /// </summary>
        [Key]
        public string TIME_KEY { get; set; }
        /// <summary>
        /// EQP_ID
        /// </summary>
        [Key]
        public string EQP_ID { get; set; }
        /// <summary>
        /// HOLD_CODE
        /// </summary>
        public string HOLD_CODE { get; set; }
        /// <summary>
        /// ALARM_ID
        /// </summary>
        public string ALARM_ID { get; set; }
        /// <summary>
        /// LOT_ID
        /// </summary>
        public string LOT_ID { get; set; }
        /// <summary>
        /// STRIP_ID
        /// </summary>
        public string STRIP_ID { get; set; }
        /// <summary>
        /// ITEM_TYPE
        /// </summary>
        public string ITEM_TYPE { get; set; }
        /// <summary>
        /// ITEM_ID
        /// </summary>
        public string ITEM_ID { get; set; }
        /// <summary>
        /// ROOT_CAUSE
        /// </summary>
        public string ROOT_CAUSE { get; set; }
        /// <summary>
        /// ROOT_ACTION
        /// </summary>
        public string ROOT_ACTION { get; set; }
        /// <summary>
        /// EVENT_USER
        /// </summary>
        public string EVENT_USER { get; set; }
        /// <summary>
        /// EVENT_NAME
        /// </summary>
        public string EVENT_NAME { get; set; }
        /// <summary>
        /// EVENT_TIME
        /// </summary>
        public DateTime EVENT_TIME { get; set; }
        /// <summary>
        /// HOLD_FLAG
        /// </summary>
        public string HOLD_FLAG { get; set; }
        /// <summary>
		/// ITEM_TAG
        /// </summary>
        public string ITEM_TAG { get; set; }
        /// <summary>
		/// HOLD_TYPE
        /// </summary>
        public string HOLD_TYPE { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public DateTime? LIFE1 { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public DateTime? LIFE2 { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public DateTime? LIFE3 { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public int? LAST_COUNT { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public int? CURR_COUNT { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string HAS_NOTIFY_MES { get; set; }

    }
}