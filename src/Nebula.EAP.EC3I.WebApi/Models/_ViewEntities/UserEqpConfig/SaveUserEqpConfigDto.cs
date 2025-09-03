using System.Collections.Generic;

namespace Nebula.EAP.EC3I.WebApi.Models._ViewEntities
{
    /// <summary>
    /// 
    /// </summary>
    public class SaveUserEqpConfigDto
    {
        /// <summary>
        /// 用户编号
        /// </summary>
        public string UserId { get; set; }

        /// <summary>
        /// 配置类型
        /// </summary>
        public string ConfigType { get; set; }

        /// <summary>
        /// 设备信息
        /// </summary>
        public List<EqpDataInfo> EqpInfos {get;set;}
    }
    /// <summary>
    /// 
    /// </summary>
    public class EqpDataInfo { 
        /// <summary>
        /// 设备工站
        /// </summary>
        public string EqpType { get; set; }

        /// <summary>
        /// 设备型号
        /// </summary>
        public string ModelId { get; set; }

        /// <summary>
        /// 设备编号
        /// </summary>
        public string EqpId { get; set; }
    }
}
