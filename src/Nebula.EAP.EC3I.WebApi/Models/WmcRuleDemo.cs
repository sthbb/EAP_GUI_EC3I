using System;
using TNT.Engine.Entity;

namespace Nebula.EAP.EC3I.WebApi.Models
{
    /// <summary>
    /// WMC规则库定义
    /// </summary>
    [DataBase("EAP")]
    [TableName("WMC_RULE")]
    public class WmcRuleDemo
    {
        /// <summary>
        /// 规则编号
        /// </summary>
        [Key]
        public virtual string REGULATION_ID { get; set; }
        /// <summary>
        /// 规则名称
        /// </summary>
        public virtual string REG_NAME { get; set; }
        /// <summary>
        /// 规则细节
        /// </summary>
        public virtual string REG_DETAIL { get; set; }
        /// <summary>
        /// 规则类型
        /// </summary>
        public virtual string REG_TYPE { get; set; }
        /// <summary>
        /// 规则划分
        /// </summary>
        public virtual string REG_DESC { get; set; }
        /// <summary>
        /// 动作类型
        /// </summary>
        public virtual string ACTION_TYPE { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public virtual string IS_ENABLE { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public virtual string IS_DELETE { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public virtual DateTime? CREATE_TIME { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public virtual string CREATE_USER { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public virtual DateTime? UPDATE_TIME { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public virtual string UPDATE_USER { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public virtual string EVENT_NAME { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public virtual DateTime? EVENT_TIME { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public virtual string EVENT_USER { get; set; }
        /// <summary>
        /// 
        /// </summary>
        [NoField]
        public virtual int? TOTAL { get; set; }
    }

    /// <summary>
    ///下拉列表 获得所有 REG_NAME
    /// </summary>
    public class WmcRuleDemo_V
    {
        
        /// <summary>
        /// 枚举ID
        /// </summary>
        public String ENUM_ID { get; set; }
        /// <summary>
        /// 枚举值
        /// </summary>
        public String ENUM_VAL { get; set; }
        /// <summary>
        /// 枚举序号
        /// </summary>
        public String SEQ { get; set; }
    }
    /// <summary>
    /// 根据自定义下拉框列表查询数据
    /// </summary>
    public class WmcRuleDemo_Query
    {
        
        /// <summary>
        /// 规则编号
        /// </summary>
        [Key]
        public virtual string REGULATION_ID { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public virtual string REG_NAME { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public virtual string REG_DETAIL { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public virtual string REG_TYPE { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public virtual string REG_DESC { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public virtual string ACTION_TYPE { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public virtual string IS_ENABLE { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public virtual string IS_DELETE { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public virtual string CREATE_TIME { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public virtual string CREATE_USER { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public virtual string UPDATE_TIME { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public virtual string UPDATE_USER { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public virtual string EVENT_NAME { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public virtual string EVENT_TIME { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public virtual string EVENT_USER { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public virtual string CURR_PAGE { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public virtual string PAGE_SIZE { get; set; }
        /// <summary>
        /// 总计
        /// </summary>
        [NoField]
        public virtual int? TOTAL { get; set; }
    }
}