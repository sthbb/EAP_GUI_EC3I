using System.Collections.Generic;

namespace Nebula.EAP.EC3I.WebApi.Models._ViewEntities
{
    /// <summary>
    /// 
    /// </summary>
    public class EqpModelTreeDto:BaseTreeDto
    {
        /// <summary>
        /// 
        /// </summary>
        public List<EqpTreeDto> Children { get; set; }
    }
}
