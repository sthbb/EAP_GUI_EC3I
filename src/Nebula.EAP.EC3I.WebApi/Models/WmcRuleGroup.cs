using System;
using TNT.Engine.Entity;

namespace Nebula.EAP.EC3I.WebApi.Models
{
    /// <summary>
    /// WaferMapConvert规则与规则组关联
    /// </summary>
    [DataBase("EAP")]
    [TableName("WMC_BASE_GROUP_RULE")]
    public class WmcRuleGroup
    {
        /// <summary>
        /// 规则组编号
        /// </summary>
        [Key]
        public string ID { get; set; }

        /// <summary>
        /// 版本
        /// </summary>
        [Key]
        public string VERSION { get; set; }
        
        /// <summary>
        /// 规则编号
        /// </summary>
        [Key]
        public string REGULATION_ID { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string IS_ENABLE { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public DateTime? CREATE_TIME { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string CREATE_USER { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public DateTime? UPDATE_TIME { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string UPDATE_USER { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string EVENT_NAME { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public DateTime? EVENT_TIME { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string EVENT_USER { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string OFFSET_OF_ROW { get; set; }

        /// <summary>
        /// 
        /// </summary>
        [NoField]
        public int? TOTAL { get; set; }
    }
}
