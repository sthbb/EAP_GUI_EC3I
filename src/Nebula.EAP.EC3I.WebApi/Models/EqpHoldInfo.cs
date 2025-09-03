using System;
using TNT.Engine.Entity;

namespace Nebula.EAP.EC3I.WebApi.Models
{
    /// <summary>
    /// 
    /// </summary>
    [DataBase("EAP")]
    [TableName("EQP_HOLD_INFO")]
    public class EqpHoldInfo
    {
        /// <summary>
        /// EQP_ID
        /// </summary>
        [Key]
        public virtual string EQP_ID { get; set; }

        /// <summary>
        /// HOLD_CODE
        /// </summary>
        [Key]
        public virtual string HOLD_CODE { get; set; }
        /// <summary>
        /// ALARM_ID
        /// </summary>
        public virtual string ALARM_ID { get; set; }
        /// <summary>
        /// LOT_ID
        /// </summary>
        public virtual string LOT_ID { get; set; }
        /// <summary>
        /// STRIP_ID
        /// </summary>
        public virtual string STRIP_ID { get; set; }
        /// <summary>
        /// ITEM_TYPE
        /// </summary>
        public virtual string ITEM_TYPE { get; set; }
        /// <summary>
        /// ITEM_ID
        /// </summary>
        public virtual string ITEM_ID { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public virtual string ITEM_ID2 { get; set; }
        /// <summary>
        /// ITEM_ID
        /// </summary>
        public virtual string HOLD_FLAG { get; set; }
        /// <summary>
		/// ITEM_ID
        /// </summary>
        public virtual string ITEM_TAG { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public virtual string HOLD_TYPE { get; set; }
        /// <summary>
        /// EVENT_TIME
        /// </summary>
        public virtual DateTime? LIFE1 { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public virtual DateTime? LIFE2 { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public virtual DateTime? LIFE3 { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public virtual int? LAST_COUNT { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public virtual int? CURR_COUNT { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public virtual string HAS_NOTIFY_MES { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public virtual DateTime EVENT_TIME { get; set; }
    }
}