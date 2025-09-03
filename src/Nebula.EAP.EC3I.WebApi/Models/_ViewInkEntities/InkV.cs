using Microsoft.AspNetCore.Rewrite;
using System.Collections.Generic;

namespace Nebula.EAP.EC3I.WebApi.Models._ViewInkEntities
{
    /// <summary>
    /// Wafer INK
    /// </summary>
    public class InkV
    {
        /// <summary>
        /// wafer信息
        /// </summary>
        public WaferMap waferMap { get; set; }

        /// <summary>
        /// Ink规则信息
        /// </summary>
        public List<InkRule> inkRuleList { get; set; } 

    }

}
