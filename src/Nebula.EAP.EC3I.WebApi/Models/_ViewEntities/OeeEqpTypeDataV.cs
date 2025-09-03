using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Nebula.EAP.EC3I.WebApi.Models._ViewEntities
{
    /// <summary>
    /// 
    /// </summary>
    public class OeeEqpTypeDataV
    {
        /// <summary>
        /// 设备工站
        /// </summary>
        public string EQP_TYPE { get;  set; }
        /// <summary>
        /// 
        /// </summary>
        public Dictionary<string,OeeDataInfoV> INFO { get;  set; }
    }
}
