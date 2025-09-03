using System.Collections.Generic;

namespace Nebula.EAP.EC3I.WebApi.Models._ViewEntities
{
    /// <summary>
    /// 
    /// </summary>
    public class EqpFuncManagerSaveDto : EqpFuncManagerBaseDto
    {
        /// <summary>
        /// 设备编号
        /// </summary>
        public string EqpId { get; set; }

        /// <summary>
        /// 开关设置集合
        /// </summary>
        public List<SwitchSettingsDto> SwitchSettings { get; set; }
    }
}
