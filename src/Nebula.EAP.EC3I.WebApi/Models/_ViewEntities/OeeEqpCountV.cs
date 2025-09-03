using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Nebula.EAP.EC3I.WebApi.Models._ViewEntities
{
    /// <summary>
    /// 
    /// </summary>
    public class OeeEqpCountV
    {
        /// <summary>
        /// 设备工站
        /// </summary>
        public string EQP_TYPE{ set; get; }
        /// <summary>
        /// 设备型号
        /// </summary>
        public int EQP_COUNT { set; get; }
    }
}
