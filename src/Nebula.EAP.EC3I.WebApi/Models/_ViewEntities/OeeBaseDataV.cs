using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Nebula.EAP.EC3I.WebApi.Models._ViewEntities
{
    /// <summary>
    /// 
    /// </summary>
    public class OeeBaseDataV
    {
        /// <summary>
        /// 设备编号
        /// </summary>
        public string EQP_ID { get;  set; }
        /// <summary>
        /// 
        /// </summary>
        public Dictionary<string,EqpUtilizationBaseData> INFO { get;  set; }
    }
}
