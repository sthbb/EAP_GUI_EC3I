using System.Collections.Generic;

namespace Nebula.EAP.EC3I.WebApi.Models
{
    /// <summary>
    /// 返回格式
    /// </summary>
    public class responseFormat
    {
        /// <summary>
        /// 状态码
        /// </summary>
        public virtual int code { get; set; }
        /// <summary>
        /// 状态码信息
        /// </summary>
        public virtual string msg { get; set; }
        /// <summary>
        /// 数据
        /// </summary>
        public virtual Dictionary<string, object> data { get; set; }
    }
 
}
