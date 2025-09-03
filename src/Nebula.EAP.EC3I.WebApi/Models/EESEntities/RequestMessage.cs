using System;
using System.Collections.Generic;

namespace Nebula.EAP.EC3I.WebApi.Models.EESEntities
{
    /// <summary>
    /// 
    /// </summary>
    [Serializable]
    public class RequestMessage
    {
        /// <summary>
        /// 
        /// </summary>
        public string Key { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string Type { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string Version { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public Dictionary<string, object> Para { get; set; }
    }
}
