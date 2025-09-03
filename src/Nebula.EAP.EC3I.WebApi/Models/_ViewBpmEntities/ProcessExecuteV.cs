namespace Nebula.EAP.EC3I.WebApi.Models._ViewBpmEntities
{
    /// <summary>
    /// 流程实例-处理
    /// </summary>
    public class ProcessExecuteV
    {
        /// <summary>
        /// 实例ID
        /// </summary>
        public string BPM_PROC_ID { get; set; }

        /// <summary>
        /// 意见
        /// </summary>
        public string OPINION { get; set; }

        /// <summary>
        /// 操作类型
        /// </summary>
        public string OPERATION_KIND { get; set; }

        /// <summary>
        /// 退回步骤ID
        /// 操作类型是退回时，必填
        /// </summary>
        public string RETREAT_STEP_ID { get; set; }

        /// <summary>
        /// 转发人ID
        /// 操作类型是转发时，必填
        /// </summary>
        public string TRANSFER_OWNER { get; set; }

        /// <summary>
        /// 转发人名称
        /// </summary>
        public string TRANSFER_OWNER_NAME { get; set; }

    }

    /// <summary>
    /// 流程实例-处理结果
    /// </summary>
    public class ProcessExecuteResultV {
        /// <summary>
        /// 流程ID
        /// </summary>
        public string BPM_PROC_ID { get; set; }

        /// <summary>
        /// 是否完成
        /// </summary>
        public bool IS_FINISH { get; set; }

        /// <summary>
        /// 返回消息
        /// </summary>
        public string MESSAGE { get; set; }

        /// <summary>
        /// 是否等待
        /// </summary>
        public bool IS_WAIT { get; set; }

        /// <summary>
        /// 是否成功
        /// </summary>
        public bool IS_SUCCESS { get; set; }
    }
}
