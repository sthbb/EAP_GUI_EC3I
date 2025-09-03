using System;
using TNT.Engine.Entity;

namespace Nebula.EAP.EC3I.WebApi.Models
{
    /// <summary>
    /// 
    /// </summary>
    public class CustFdcRuleSvid
    {
        /// <summary>
        /// 
        /// </summary>
        [Key]
        public virtual string TRACE_ID { get; set; }
        
        /// <summary>
        /// 
        /// </summary>
        [Key]
        public virtual string SVID { get; set; }
        
        /// <summary>
        /// 
        /// </summary>
        public virtual string SVID_DESC { get; set; }
        
        /// <summary>
        /// 
        /// </summary>
        [Key]
        public virtual string EQP_ID { get; set; }
        
        /// <summary>
        /// 
        /// </summary>
        [Key]
        public virtual string EQP_MODEL { get; set; }

    }
}
