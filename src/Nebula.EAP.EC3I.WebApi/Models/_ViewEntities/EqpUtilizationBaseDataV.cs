using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Nebula.EAP.EC3I.WebApi.Models._ViewEntities
{
    /// <summary>
    /// 
    /// </summary>
    public class EqpUtilizationBaseDataV : EqpUtilizationBaseData
    {
        /// <summary>
        /// 厂别
        /// </summary>
        public string FAC_ID { set; get; }
        /// <summary>
        /// 设备类型
        /// </summary>
        public string MODEL_ID { set; get; }
        /// <summary>
        /// 设备工站
        /// </summary>
        public string EQP_TYPE { set; get; }
    }
}
