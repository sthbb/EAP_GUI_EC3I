using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TNT.Engine.Entity;

namespace Nebula.EAP.EC3I.WebApi.Models
{
    /// <summary>
    /// 枚举配置
    /// </summary>
    [DataBase("EAP")]
    [TableName("EAP_ENUM")]
    public class EapEnum
    {
        /// <summary>
        /// 枚举编号
        /// </summary>
        [Key]
        public string ENUM_ID { get; set; }
        /// <summary>
        /// 枚举类型
        /// </summary>
        public string ENUM_TYPE { get; set; }
        /// <summary>
        /// 枚举描述
        /// </summary>
        public string ENUM_DESC { get; set; }
    }
}
