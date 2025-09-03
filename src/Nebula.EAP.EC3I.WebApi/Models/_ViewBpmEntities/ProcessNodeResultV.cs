using System;

namespace Nebula.EAP.EC3I.WebApi.Models._ViewBpmEntities
{
    /// <summary>
    /// 每一个人员NODE节点的最终审批状态、审批人、审批时间
    /// 需要理解NODE节点与STETP节点的区别
    /// </summary>
    public class ProcessNodeResultV
    {
        /// <summary>
        /// 处理人
        /// </summary>
        public string HANDLER_NAME { get; set; }

        /// <summary>
        /// 处理备注
        /// </summary>
        public string COMMENTS { get; set; }

        /// <summary>
        /// 处理时间
        /// </summary>
        public DateTime? FINISH_TIME { get; set; }
    }
}
