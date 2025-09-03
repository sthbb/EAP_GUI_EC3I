using System;
using TNT.Engine.Entity;

namespace Nebula.EAP.EC3I.WebApi.Models
{
    /// <summary>
    /// 
    /// </summary>
    [DataBase("EAP")]
    [TableName("EQP_REPORT_LINK")]
    public class EqpReportLink
    {
        /// <summary>
        /// …Ë±∏–Õ∫≈
        /// </summary>
        [Key]
        public String MODEL_ID { get; set; }
        /// <summary>
        /// 
        /// </summary>
        [Key]
        public String RPTID { get; set; }
        /// <summary>
        /// 
        /// </summary>
        [Key]
        public String SVID { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public String SVID_INDEX { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public String SVID_DESC { get; set; }
    }
}
