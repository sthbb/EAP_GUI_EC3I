using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Nebula.EAP.EC3I.WebApi.Models
{
    /// <summary>
    /// 下拉框
    /// </summary>
    public class SelectComboxVM
    {
        /// <summary>
        /// 编码或值
        /// </summary>
        public string value { get; set; }
        /// <summary>
        /// 名称
        /// </summary>
        public string label { get; set; }
    }
}
