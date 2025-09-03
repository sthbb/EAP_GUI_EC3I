using System.Collections.Generic;

namespace Nebula.EAP.EC3I.WebApi.Models._ViewEntities
{
    /// <summary>
    /// 
    /// </summary>
    public class EqpTypeTreeDto :BaseTreeDto
    {
        /// <summary>
        /// 
        /// </summary>
        public List<EqpModelTreeDto> Children { get; set; }
    }
}
