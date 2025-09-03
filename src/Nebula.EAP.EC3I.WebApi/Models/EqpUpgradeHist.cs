using System;
using TNT.Engine.Entity;

namespace Nebula.EAP.EC3I.WebApi.Models
{
    /// <summary>
    /// 设备版本管理表
    /// </summary>
    [DataBase("EAP")]
    [TableName("EQP_UPGRADE_HIST")]
    public class EqpUpgradeHist
    {
        /// <summary>
        /// 时间关键字
        /// </summary>
        [Key]
        public string TIME_KEY { get; set; }
        /// <summary>
        /// 设备编号
        /// </summary>
        [Key]
        public string EQP_ID { get; set; }
        /// <summary>
        /// 软件版本
        /// </summary>
        public string SOFT_VERSION { get; set; }
        /// <summary>
        /// 升级说明
        /// </summary>
        public string EQP_UPGRADE_DESC { get; set; }
        /// <summary>
        /// 操作人
        /// </summary>
        public string EVENT_USER { get; set; }
        /// <summary>
        /// 事件名称
        /// </summary>
        public string EVENT_NAME { get; set; }
        /// <summary>
        /// 审核状态
        /// </summary>
        public string APPROVE_STATE { get; set; }
        /// <summary>
        /// 事件时间
        /// </summary>
        public DateTime EVENT_TIME { get; set; }
        /// <summary>
        /// 设备型号
        /// </summary>
        [NoField]
        public string MODEL_ID { get; set; }
        /// <summary>
        /// 是否锁定（前端用）
        /// </summary>
        [NoField]
        public bool isLock { get; set; }
    }
}
