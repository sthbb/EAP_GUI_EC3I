using Nebula.Next.Common.Model;
using Nebula.Next.Common.RedisCommon;
using System.Collections.Generic;

namespace Nebula.EAP.EC3I.WebApi.Models.FabLog
{
    /// <summary>
    /// 
    /// </summary>
    public class EqpWaferProcessVM: EqpWaferProcess
    {
        /// <summary>
        /// 
        /// </summary>
        public List<LogEntity> FAB_LOG_LIST { get; set; }
    }
}
