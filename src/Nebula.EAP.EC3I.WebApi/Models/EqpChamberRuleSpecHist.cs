using System;
using TNT.Engine.Entity;

namespace Nebula.EAP.EC3I.WebApi.Models
{
    /// <summary>
    /// 腔体规则规格履历
    /// </summary>
    [DataBase("EAP")]
    [TableName("EQP_CHAMBER_RULE_SPEC_HIST")]
    public class EqpChamberRuleSpecHist
    {
        /// <summary>
        /// 时间戳 yyyyMMddHHmmssffffff(20位)
        /// </summary>
        [Key]
        public string TIME_KEY { get; set; }
        
        /// <summary>
        /// 规则编号
        /// </summary>
        [Key]
        public string RULE_ID { get; set; }
        
        /// <summary>
        /// 待机时间
        /// </summary>
        public int IDLE_TIME { get; set; }
        
        /// <summary>
        /// 晶圆数量
        /// </summary>
        public int QTY { get; set; }
        
        /// <summary>
        /// 是否待料
        /// </summary>
        public string IS_DUMMY { get; set; }
        
        /// <summary>
        /// 是否腔体
        /// </summary>
        public string IS_CHAMBER { get; set; }
        
        /// <summary>
        /// 事件名称
        /// </summary>
        public string EVENT_NAME { get; set; }
        
        /// <summary>
        /// 事件时间
        /// </summary>
        public DateTime? EVENT_TIME { get; set; }
        
        /// <summary>
        /// 事件用户
        /// </summary>
        public string EVENT_USER { get; set; }
    }
}
