using System;
using TNT.Engine.Entity;

namespace Nebula.EAP.EC3I.WebApi.Models
{
    /// <summary>
    /// 设备配置
    /// </summary>
    [DataBase("EAP")]
    [TableName("EQP_CONFIG")]
    public class EqpConfig
    {
        /// <summary>
        /// 设备编号
        /// </summary>
        [Key]
        public string EQP_ID { get; set; }
        /// <summary>
        /// 配置类型
        /// </summary>
        [Key]
        public string CONFIG_TYPE { get; set; }
        /// <summary>
        /// 配置项
        /// </summary>
        [Key]
        public string CONFIG_ITEM { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string CONFIG_VAL{ get; set; }
        /// <summary>
        /// 配置描述
        /// </summary>
        public string CONFIG_DESC { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string EVENT_USER { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public DateTime EVENT_TIME { get; set; }
    }
}
