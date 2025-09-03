using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Nebula.EAP.EC3I.WebApi.Models
{
    /// <summary>
    /// 
    /// </summary>
    public class PullDownGridVM
    {
        /// <summary>
        /// 
        /// </summary>
        public String MODEL_ID { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public String RPTID { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public List<PullDownGridExpand> SVID_LIST { get; set; }
    }

    /// <summary>
    /// 
    /// </summary>
    public class PullDownGridExpand
    {
        /// <summary>
        /// 
        /// </summary>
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
