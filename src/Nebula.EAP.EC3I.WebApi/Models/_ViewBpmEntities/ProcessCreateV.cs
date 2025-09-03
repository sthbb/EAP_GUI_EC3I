namespace Nebula.EAP.EC3I.WebApi.Models._ViewBpmEntities
{
    /// <summary>
    /// 创建流程实例
    /// </summary>
    public class ProcessCreateV
    {
        /// <summary>
        /// 审核类型
        /// </summary>
        public string APPROVE_TYPE { get; set; }

        /// <summary>
        /// 工厂
        /// </summary>
        public string FAC_ID { get; set; }        

        /// <summary>
        /// 设备类型
        /// </summary>
        public string EQP_TYPE { get; set; }

        /// <summary>
        /// 设备型号
        /// </summary>
        public string MODEL_ID { get; set; }

        /// <summary>
        /// 流程模板
        /// </summary>
        public string BPM_PROC_TL_ID { get; set; }

    }

    /// <summary>
    /// 创建流程实例 DNO返回数据
    /// </summary>
    public class ProcessCreateResultV
    {
        /// <summary>
        /// 流程实例
        /// </summary>
        public string BPM_PROC_ID { get; set; }

        /// <summary>
        /// 流程是否完成
        /// </summary>
        public string IS_FINISH { get; set; }

        /// <summary>
        /// 返回消息
        /// </summary>
        public string MESSAGE { get; set; }

        /// <summary>
        /// 当前节点是否需要等待其他审批
        /// </summary>
        public string IS_WAIT { get; set; }

        /// <summary>
        /// 操作是否成功
        /// </summary>
        public string IS_SUCCESS { get; set; }
    }
}
