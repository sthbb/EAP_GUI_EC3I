using System;
using System.Collections.Generic;
using TNT.Engine.Entity;

namespace Nebula.EAP.EC3I.WebApi.Models
{
    /// <summary>
    /// 审核管理
    /// </summary>
    [Serializable]
    [DataBase("EAP")]
    [TableName("APPROVE_CONFIG")]
    public class ApproveConfig
    {
        /// <summary>
        /// 审核类型
        /// </summary>
        public string APPROVE_TYPE { get; set; }
        /// <summary>
        /// 厂别
        /// </summary>
        public string FAC_ID { get; set; }
        /// <summary>
        /// 设备工站
        /// </summary>
        public string EQP_TYPE { get; set; }
        /// <summary>
        /// 设备型号
        /// </summary>
        public string MODEL_ID { get; set; }
        /// <summary>
        /// 审核级数
        /// </summary>
        public int APPROVE_STEP { get; set; }
        /// <summary>
        /// 用户
        /// </summary>
        public string USERS { get; set; }
        /// <summary>
        /// 审核状态
        /// </summary>
        public string APPROVE_STATE { get; set; }
        /// <summary>
        /// 事件人员
        /// </summary>
        public string EVENT_USER { get; set; }
        /// <summary>
        /// 事件时间
        /// </summary>
        public DateTime EVENT_TIME { get; set; }
    }
    /// <summary>
    ///
    /// </summary>
    public class ApproveConfigPara
    {
        /// <summary>
        /// 审核类型
        /// </summary>
        public string APPROVE_TYPE { get; set; }
        /// <summary>
        /// 厂别
        /// </summary>
        public string FAC_ID { get; set; }
        /// <summary>
        /// 设备工站
        /// </summary>
        public string EQP_TYPE { get; set; }
        /// <summary>
        /// 设备型号
        /// </summary>
        public string MODEL_ID { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public List<ApproveConfigEntity> APPROVE_CONFIG { get; set; }

    }
    /// <summary>
    /// 
    /// </summary>
    public class ApproveConfigEntity
    {
        /// <summary>
        /// 
        /// </summary>
        public int APPROVE_LEVEL { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public List<string> APPROVE_USERS { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string APPROVE_STATE { get; set; }
    }
    /// <summary>
    /// 
    /// </summary>
    [Serializable]
    [DataBase("EAP")]
    [TableName("APPROVE_CONFIG_HIST")]
    public class ApproveConfigHist
    {
        /// <summary>
        /// 审核类型
        /// </summary>
        public string APPROVE_TYPE { get; set; }
        /// <summary>
        /// 厂别
        /// </summary>
        public string FAC_ID { get; set; }
        /// <summary>
        /// 设备工站
        /// </summary>
        public string EQP_TYPE { get; set; }
        /// <summary>
        /// 设备类型
        /// </summary>
        public string MODEL_ID { get; set; }
        /// <summary>
        /// 审核配置
        /// </summary>
        public string APPROVE_CONFIG { get; set; }
        /// <summary>
        /// 事件人员
        /// </summary>
        public string EVENT_USER { get; set; }
        /// <summary>
        /// 事件时间
        /// </summary>
        public DateTime EVENT_TIME { get; set; }
    }
}
