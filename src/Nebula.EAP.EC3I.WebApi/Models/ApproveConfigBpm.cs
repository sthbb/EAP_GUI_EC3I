using System;
using TNT.Engine.Entity;

namespace Nebula.EAP.EC3I.WebApi.Models
{
    /// <summary>
    /// 三级审核接入BPM
    /// </summary>
    [DataBase("EAP")]
    [TableName("APPROVE_CONFIG_BPM")]
    public class ApproveConfigBpm
    {
        /// <summary>
        /// 审核类型(EWI、Recipe、AlarmRepeat)
        /// </summary>
        [Key]
        public string APPROVE_TYPE { get; set; }

        /// <summary>
        /// 工厂编号
        /// </summary>
        [Key]
        public string FAC_ID { get; set; }

        /// <summary>
        /// 设备类型
        /// </summary>
        [Key] 
        public string EQP_TYPE { get; set; }

        /// <summary>
        /// 设备型号
        /// </summary>
        [Key] 
        public string MODEL_ID { get; set; }

        /// <summary>
        /// 流程模板
        /// </summary>
        public string BPM_PROC_TL_ID { get; set; }

        /// <summary>
        /// 事件时间
        /// </summary>
        public DateTime? EVENT_TIME { get; set; }

        /// <summary>
        /// 事件人员
        /// </summary>
        public string EVENT_USER { get; set; }

        /// <summary>
        /// 事件名称
        /// </summary>
        public string EVENT_NAME { get; set; }

    }
}
