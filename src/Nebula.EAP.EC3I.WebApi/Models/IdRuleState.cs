using System;
using TNT.Engine.Entity;

namespace Nebula.EAP.EC3I.WebApi.Models
{
    /// <summary>
    /// 表
    /// </summary>
    [DataBase("EAP")]
    [TableName("ID_RULE_STATE")]
    public class IdRuleState
    {
        /// <summary>
        /// 编码规则
        /// </summary>
        [Key]
        public string RULE_ID { get; set; }
        /// <summary>
        /// 序列主编码
        /// </summary>
        [Key]
        public string ID_BODY { get; set; }
        /// <summary>
        /// 序列流水号
        /// </summary>
        public string SERIAL_VAL { get; set; }
        /// <summary>
        /// 更新时间
        /// </summary>
        public DateTime? UPDATE_TIME { get; set; }
        /// <summary>
        /// 厂别
        /// </summary>
        public string FAC_ID { get; set; }
        /// <summary>
        /// 事件key
        /// </summary>
        public string EVENT_KEY { get; set; }
        /// <summary>
        /// 事件用户
        /// </summary>
        public string EVENT_USER { get; set; }
        /// <summary>
        /// 事件消息
        /// </summary>
        public string EVENT_MSG { get; set; }
        /// <summary>
        /// 事件时间
        /// </summary>
        public DateTime? EVENT_TIME { get; set; }
    }
}
