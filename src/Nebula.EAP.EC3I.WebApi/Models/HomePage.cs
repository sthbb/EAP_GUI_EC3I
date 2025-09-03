using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Nebula.EAP.EC3I.WebApi.Models {
    /// <summary>
    /// 
    /// </summary>
    public class HomePage {
        /// <summary>
        /// 
        /// </summary>
        public List<AmontCount> ON_LINE { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public List<AmontCount> RECIPE_HIST_CUNT { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public List<AmontCount> RECIPE_SPEC_CUNT { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public List<AmontCount> RECIPE_CUNT { get; set; }


    }
    /// <summary>
    /// 
    /// </summary>
    public class AmontCount {
        /// <summary>
        /// 数量
        /// </summary>
        public string Count { get; set; }
    }
}
