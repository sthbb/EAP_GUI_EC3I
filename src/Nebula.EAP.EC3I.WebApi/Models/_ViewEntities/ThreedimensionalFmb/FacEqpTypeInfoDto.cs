using System.Collections.Generic;

namespace Nebula.EAP.EC3I.WebApi.Models._ViewEntities.ThreedimensionalFmb
{
    /// <summary>
    /// 
    /// </summary>
    public class FacEqpTypeInfoDto
    {
        /// <summary>
        /// 公司名称
        /// </summary>
        public string CompanyName { get; set; }

        /// <summary>
        /// 公司编码
        /// </summary>
        public string CompanyCode { get; set; }

        /// <summary>
        /// 厂别
        /// </summary>
        public string FacId { get; set; }

        /// <summary>
        /// 公司简介
        /// </summary>
        public string CompanyProfile { get; set; }

        /// <summary>
        /// 工站集合
        /// </summary>
        public List<EqpTypeInfoV>  EqpTypeInfos{ get; set; }


    }

    /// <summary>
    /// 设备工站信息
    /// </summary>
    public class EqpTypeInfoV {

        /// <summary>
        /// 设备工站
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 设备工站描述
        /// </summary>
        public string Desc { get; set; } 
    }
}
