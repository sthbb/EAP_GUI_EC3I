using System;
using TNT.Engine.Entity;

namespace Nebula.EAP.EC3I.WebApi.Models
{
    /// <summary>
    /// mes登录
    /// </summary>
    [DataBase("EAP")]
    [TableName("MES_LOGIN")]
    public class MesLogin
    {
        /// <summary>
        /// 腔体编号
        /// </summary>
        [Key]
        public string CARRIER_ID { get; set; }
        /// <summary>
        /// 设备编号
        /// </summary>
        [Key]
        public string EQP_ID { get; set; }
        /// <summary>
        /// mes用户
        /// </summary>
        public string MES_USER { get; set; }
        /// <summary>
        /// mes密码
        /// </summary>
        public string MES_PASSWORD { get; set; }
        /// <summary>
        /// 事件人员
        /// </summary>
        public string EVENT_USER { get; set; }
        /// <summary>
        /// 事件名称
        /// </summary>
        public string EVENT_NAME { get; set; }
        /// <summary>
        /// 事件时间
        /// </summary>
        public DateTime? EVENT_TIME { get; set; }
    }
}
