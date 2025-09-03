using System;
using TNT.Engine.Entity;

namespace Nebula.EAP.EC3I.WebApi.Models
{
    /// <summary>
    /// 
    /// </summary>
    public class CustFdcRuleReport
    {
        /// <summary>
        /// 
        /// </summary>
        [Key]
        public String TRACE_ID { get; set; }
        /// <summary>
        /// 
        /// </summary>
        [Key]
        public String REPORT_ID { get; set; }
        /// <summary>
        /// 
        /// </summary>
        [Key]
        public String SVID_INDEX { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public String SVID_NAME { get; set; }
        /// <summary>
        /// 设备编号
        /// </summary>
        [Key]
        public String EQP_ID { get; set; }
        /// <summary>
        /// 设备类型
        /// </summary>
        [Key]
        public String EQP_MODEL { get; set; }
    }
}
