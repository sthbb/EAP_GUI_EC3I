using Nebula.Next.Common.RedisCommon;
using System.Data;

namespace Nebula.EAP.EC3I.WebApi.Models._ViewPPCEntities
{
    /// <summary>
    /// rpc远程调用EAP返回数据
    /// data 为 DataSet的数据类型
    /// </summary>
    public class ResponseEntityEx
    {
        /// <summary>
        /// 
        /// </summary>
        public virtual string result { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public virtual string resultDetail { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public virtual string replyMessage { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public virtual string errorMsg { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public virtual string key { get; set; }

        /// <summary>
        /// DataSet的数据类型
        /// </summary>
        public virtual DataSet data { get; set; }
    }
}
