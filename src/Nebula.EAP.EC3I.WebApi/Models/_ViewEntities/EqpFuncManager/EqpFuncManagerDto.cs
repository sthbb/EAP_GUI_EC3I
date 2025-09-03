using System.Collections.Generic;

namespace Nebula.EAP.EC3I.WebApi.Models._ViewEntities
{
    /// <summary>
    /// 
    /// </summary>
    public class EqpFuncManagerDto:EqpFuncManagerBaseDto
    {
        /// <summary>
        /// 设备编号
        /// </summary>
        public string EqpId { get; set; }

        /// <summary>
        /// 开关编号
        /// </summary>
        public string SwitchId { get; set; }

        /// <summary>
        /// 开关值
        /// </summary>
        public string SwitchValue { get; set; }
    }
}
