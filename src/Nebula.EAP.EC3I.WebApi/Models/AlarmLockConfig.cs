using Nebula.EAP.EC3I.WebApi.Models;
using System;
using TNT.Engine.Entity;


namespace Nebula.EAP.Models.EAP
{
    /// <summary>
    /// 重复报警锁机配置
    /// </summary>
    [DataBase("EAP")]
    [TableName("ALARM_LOCK_CONFIG")]
    public class AlarmLockConfig
    {
        /// <summary>
        /// ALARM_ID
        /// </summary>
        [Key]
        public string ALARM_ID { get; set; }
        /// <summary>
        /// MODEL_ID
        /// </summary>
        [Key]
        public string MODEL_ID { get; set; }
        /// <summary>
        /// EQP_ID
        /// </summary>
        [Key]
        public string EQP_ID { get; set; }
        /// <summary>
        /// ALARM_LEVEL
        /// </summary>
        public string ALARM_LEVEL { get; set; }
        /// <summary>
        /// ALARM_TEXT
        /// </summary>
        public string ALARM_TEXT { get; set; }
        /// <summary>
        /// ALARM_CLEAR_CODE
        /// </summary>
        public string ALARM_CLEAR_CODE { get; set; }
        /// <summary>
        /// EDIT_TIME
        /// </summary>
        public DateTime EDIT_TIME { get; set; }
        /// <summary>
        /// EDIT_USER
        /// </summary>
        public string EDIT_USER { get; set; }
        /// <summary>
        /// REPEAT_TIME
        /// </summary>
        public string REPEAT_TIME { get; set; }
        /// <summary>
        /// REPEAT_COUNT
        /// </summary>
        public string REPEAT_COUNT { get; set; }
        /// <summary>
        /// REPEAT_ACTION
        /// </summary>
        public string REPEAT_ACTION { get; set; }
        /// <summary>
        /// 单位
        /// </summary>
        public string REPEAT_UNIT { get; set; }
        /// <summary>
        /// NOTIFY_EMAIL
        /// </summary>
        public string NOTIFY_EMAIL { get; set; }
        /// <summary>
        /// 审核状态
        /// </summary>
        public string APPROVE_STATE { get; set; }
        /// <summary>
        /// 首次审核人员
        /// </summary>
        public string FIRST_AUDIT_USER { get; set; }
        /// <summary>
        /// 第二次审核人员
        /// </summary>
        public virtual string SECOND_AUDIT_USER { get; set; }
        /// <summary>
        /// 首次审核时间
        /// </summary>
        public virtual string FIRST_AUDIT_TIME { get; set; }
        /// <summary>
        /// 第二次审核时间
        /// </summary>
        public virtual string SECOND_AUDIT_TIME { get; set; }
        /// <summary>
        /// 版本
        /// </summary>
        [Key]
        public virtual string ALARM_VER { get; set; }

        /// <summary>
        /// BPM流程实例id
        /// </summary>
        public virtual string BPM_PROC_ID { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        public virtual string REMARK { get; set; }
        /// <summary>
        /// 是否锁定
        /// </summary>
        [NoField]
        public virtual bool IsLock  { get; set; }
        /// <summary>
        /// 设备工站
        /// </summary>
        [NoField]
        public virtual string EQP_TYPE { get; set; }
        /// <summary>
        /// 厂别
        /// </summary>
        [NoField]
        public virtual string FAC_ID { get; set; }
    }
}