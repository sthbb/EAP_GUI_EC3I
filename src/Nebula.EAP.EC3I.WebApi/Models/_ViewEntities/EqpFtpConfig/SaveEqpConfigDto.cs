using System.Collections.Generic;

namespace Nebula.EAP.EC3I.WebApi.Models._ViewEntities
{
    /// <summary>
    /// 
    /// </summary>
    public class SaveEqpConfigDto
    {
        /// <summary>
        /// FTP编号
        /// </summary>
        public string FtpId { get; set; }

        /// <summary>
        /// 设备编号集合
        /// </summary>
        public List<string> EqpIds { get; set; }
    }
}
