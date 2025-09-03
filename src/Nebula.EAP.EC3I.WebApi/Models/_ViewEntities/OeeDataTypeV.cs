using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Nebula.EAP.EC3I.WebApi.Models._ViewEntities
{
    /// <summary>
    /// 
    /// </summary>
    public class OeeDataTypeV
    {
        /// <summary>
        /// 
        /// </summary>
        public string DATE_TYPE { get;  set; }
        /// <summary>
        /// 
        /// </summary>
        public List<OeeDataInfoV> INFO { get;  set; }
        /// <summary>
        /// 设备编号
        /// </summary>
        public string EQP_ID { get; internal set; }
        /// <summary>
        /// 设备类型
        /// </summary>
        public string MODEL_ID { get; internal set; }
        /// <summary>
        /// 区域编号
        /// </summary>
        public string AREA_ID { get; internal set; }
    }
}
