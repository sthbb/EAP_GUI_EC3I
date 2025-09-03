using System;
using TNT.Engine.Entity;

namespace Nebula.EAP.EC3I.WebApi.Models
{
    /// <summary>
    /// 
    /// </summary>
    [DataBase("EAP")]
    [TableName("WMC_RULE_CUST")]
    public class WmcRuleCustDemo
    {
        /// <summary>
        /// 编号
        /// </summary>
        public virtual string ID { get; set; }
        /// <summary>
        /// 版本
        /// </summary>
        [Key]
        public virtual string VERSION { get; set; }
        /// <summary>
        /// 规则编号
        /// </summary>
        [Key]
        public virtual string REGULATION_ID { get; set; }
        /// <summary>
        /// 组合类型
        /// </summary>
        public virtual string COMBINATION_TYPE { get; set; }
        /// <summary>
        /// 根目录
        /// </summary>
        public virtual string ROOT_PATH { get; set; }
        /// <summary>
        /// 客户编号
        /// </summary>
        [Key]
        public virtual string CUST_ID { get; set; }
        /// <summary>
        /// 保存失败路径
        /// </summary>
        public virtual string FAILED_PATH { get; set; }
        /// <summary>
        /// 保存成功路径
        /// </summary>
        public virtual string SUCCESS_PATH { get; set; }
        /// <summary>
        /// BAK路径
        /// </summary>
        public virtual string BAK_PATH { get; set; }
        /// <summary>
        /// 容错限制
        /// </summary>
        public virtual int FAULT_TOLERANCE_LIMIT { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public virtual string IS_ENABLE { get; set; }
        /// <summary>
        /// 创建时间
        /// </summary>
        public virtual DateTime? CREATE_TIME { get; set; }
        /// <summary>
        /// 创建用户
        /// </summary>
        public virtual string CREATE_USER { get; set; }
        /// <summary>
        /// 更新时间
        /// </summary>
        public virtual DateTime? UPDATE_TIME { get; set; }
        /// <summary>
        /// 更新用户
        /// </summary>
        public virtual string UPDATE_USER { get; set; }
        /// <summary>
        /// 事件名称
        /// </summary>
        public virtual string EVENT_NAME { get; set; }
        /// <summary>
        /// 事件触发时间
        /// </summary>
        public virtual DateTime? EVENT_TIME { get; set; }
        /// <summary>
        /// 事件触发用户
        /// </summary>
        public virtual string EVENT_USER { get; set; }
        /// <summary>
        /// BinCode转换
        /// </summary>
        public virtual string BIN_CODE_TRANSFER { get; set; }
        /// <summary>
        /// BinCode长度
        /// </summary>
        public virtual int BIN_CODE_LENGTH { get; set; }
        /// <summary>
        /// 文件外延
        /// </summary>
        public virtual string FILE_EXTENSION { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public virtual int SKIP_COLUMN { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public virtual int SKIP_ROW { get; set; }
        /// <summary>
        /// 总数
        /// </summary>
        [NoField]
        public virtual int? TOTAL { get; set; }
    }

    /// <summary>
    /// 
    /// </summary>
    public class WmcRuleCustDemo_V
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
    /// 
    /// </summary>
    public class WmcRuleCustDemo_Query
    {
        /// <summary>
        /// 规则名称
        /// </summary>
        public virtual string REG_NAME { get; set; }
        /// <summary>
        /// 编号
        /// </summary>
        public virtual string ID { get; set; }
        /// <summary>
        /// 版本
        /// </summary>
        [Key]
        public virtual string VERSION { get; set; }
        /// <summary>
        /// 规则编号
        /// </summary>
        [Key]
        public virtual string REGULATION_ID { get; set; }
        /// <summary>
        /// 组合类型
        /// </summary>
        public virtual string COMBINATION_TYPE { get; set; }
        /// <summary>
        /// 根目录
        /// </summary>
        public virtual string ROOT_PATH { get; set; }
        /// <summary>
        /// 客户编号
        /// </summary>
        [Key]
        public virtual string CUST_ID { get; set; }
        /// <summary>
        /// 保存失败路径
        /// </summary>
        public virtual string FAILED_PATH { get; set; }
        /// <summary>
        /// 保存成功路径
        /// </summary>
        public virtual string SUCCESS_PATH { get; set; }
        /// <summary>
        /// BAK路径
        /// </summary>
        public virtual string BAK_PATH { get; set; }
        /// <summary>
        /// 容错次数
        /// </summary>
        public virtual int FAULT_TOLERANCE_LIMIT { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public virtual string IS_ENABLE { get; set; }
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
        public virtual string BIN_CODE_TRANSFER { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public virtual int BIN_CODE_LENGTH { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public virtual string FILE_EXTENSION { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public virtual int SKIP_COLUMN { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public virtual int SKIP_ROW { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public virtual string CURR_PAGE { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public virtual string PAGE_SIZE { get; set; }
        /// <summary>
        /// 
        /// </summary>
        [NoField]
        public virtual int? TOTAL { get; set; }
    }

    /// <summary>
    /// 
    /// </summary>
    public class WmcRuleCustDemo_B
    {
        
        /// <summary>
        /// 
        /// </summary>
        public virtual string ID { get; set; }
        /// <summary>
        /// 
        /// </summary>
        [Key]
        public virtual string VERSION { get; set; }
        /// <summary>
        /// 
        /// </summary>
        [Key]
        public virtual string REGULATION_ID { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public virtual string COMBINATION_TYPE { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public virtual string ROOT_PATH { get; set; }
        /// <summary>
        /// 
        /// </summary>
        [Key]
        public virtual string CUST_ID { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public virtual string FAILED_PATH { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public virtual string SUCCESS_PATH { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public virtual string BAK_PATH { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public virtual int FAULT_TOLERANCE_LIMIT { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public virtual string IS_ENABLE { get; set; }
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
        public virtual string BIN_CODE_TRANSFER { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public virtual int BIN_CODE_LENGTH { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public virtual string FILE_EXTENSION { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public virtual int SKIP_COLUMN { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public virtual int SKIP_ROW { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public virtual string BIN_CODE_ITEM1 { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public virtual string BIN_CODE_ITEM2 { get; set; }
        /// <summary>
        /// 
        /// </summary>
        [NoField]
        public virtual int? TOTAL { get; set; }
    }
}