using System;
using TNT.Engine.Entity;

namespace Nebula.EAP.EC3I.WebApi.Models
{
    /// <summary>
    /// 腔体规则
    /// </summary>
    [DataBase("EAP")]
    [TableName("EQP_CHAMBER_RULE")]
    public class EqpChamberRule
    {
        /// <summary>
        /// 设备编号
        /// </summary>
        [Key]
        public string EQP_ID { get; set; }
        
        /// <summary>
        /// 腔体编号
        /// </summary>
        [Key]
        public string CHAMBER_ID { get; set; }
        
        /// <summary>
        /// 规则编号
        /// </summary>
        [Key]
        public string RULE_ID { get; set; }
        
        //public string IS_ACTIVE
        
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
                
        /// <summary>
        /// 是否启用
        /// </summary>
        public string IS_ACTIVE { get; set; }
    }
}
