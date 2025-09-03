using System;
using TNT.Engine.Entity;

namespace Nebula.EAP.EC3I.WebApi.Models
{
    /// <summary>
    /// 
    /// </summary>
    [DataBase("EAP")]
    [TableName("INK_RULE")]
    public class InkRule
    {
        /// <summary>
        /// 
        /// </summary>
        [Key]
        public string RULE_ID { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string INK_WAY { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string INK_TYPE { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string INK_TURNS { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public int INK_DIES { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string INK_BIN_LIST { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string INK_CODE { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string BLANK_DIE_SET { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string GOOD_DIE_SET { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string MARK_DIE_SET { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string FAIL_DIE_SET { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string REMARK { get; set; }

        /// <summary>
        /// 事件名称
        /// </summary>
        public string EVENT_NAME { get; set; }

        /// <summary>
        /// 事件人员
        /// </summary>
        public string EVENT_USER { get; set; }

        /// <summary>
        /// 事件时间
        /// </summary>
        public DateTime EVENT_TIME { get; set; } 




        /// <summary>
        /// 
        /// </summary>
        [NoField]
        public int? TOTAL { get; set; }

    }
}
