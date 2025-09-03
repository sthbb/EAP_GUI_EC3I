using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Nebula.EAP.EC3I.WebApi.Models.Chart
{
    /// <summary>
    /// 
    /// </summary>
    public class EqpNumByType
    {
        /// <summary>
        /// 设备工站
        /// </summary>
        public virtual string EQP_TYPE { get; set; }
        /// <summary>
        /// 总数
        /// </summary>
        public virtual string COUNT { get; set; }
    }
}
