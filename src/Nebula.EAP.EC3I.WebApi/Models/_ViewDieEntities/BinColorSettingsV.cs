using System.Collections.Generic;

namespace Nebula.EAP.EC3I.WebApi.Models._ViewDieEntities
{
    /// <summary>
    /// 
    /// </summary>
    public class BinColorSettingsV
    {
        /// <summary>
        /// 
        /// </summary>
        public string ROULE_ID { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string CUST_ID { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string IS_DEFAULT { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public List<BinColorBase> waferMapCodeList { get; set; } 
    }
}
