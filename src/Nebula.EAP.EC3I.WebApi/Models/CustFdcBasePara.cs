using System;
using TNT.Engine.Entity;

namespace Nebula.EAP.EC3I.WebApi.Models
{
    /// <summary>
    /// 
    /// </summary>
    public class CustFdcBasePara
    {
        /// <summary>
        /// Model
        /// </summary>
        public String MODEL_ID { get; set; }
        /// <summary>
        /// ID
        /// </summary>
        public String PARA_ID { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public String PARA_TYPE { get; set; }
        /// <summary>
        /// Name
        /// </summary>
        public String PARA_NAME { get; set; }
        /// <summary>
        /// Description
        /// </summary>
        public String PARA_DESC { get; set; }
        /// <summary>
        /// 类型：是SVID 还是 CEID
        /// </summary>
        public String PARA_ATTR { get; set; }
 
    }
}
