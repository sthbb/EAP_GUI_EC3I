using System;
using TNT.Engine.Entity;

namespace Nebula.EAP.EC3I.WebApi.Models
{
    /// <summary>
    /// 设备ftp配置
    /// </summary>
    [DataBase("EAP")]
    [TableName("EQP_FTP_CONFIG")]
    public class EqpFtpConfig
    {
        /// <summary>
        /// Ftp编号
        /// </summary>
        public string FTP_ID { get; set; }

        /// <summary>
        /// 设备编号
        /// </summary>
        public string EQP_ID { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime CREATE_TIME { get; set; }

        /// <summary>
        /// 创建用户
        /// </summary>
        public string CREATE_USER { get; set; }

        /// <summary>
        /// 更新时间
        /// </summary>
        public DateTime? UPDATE_TIME { get; set; }

        /// <summary>
        /// 更新人
        /// </summary>
        public string UPDATE_USER { get; set; }

        /// <summary>
        /// 事件key
        /// </summary>
        public string EVENT_KEY { get; set; }

        /// <summary>
        /// 事件操作人
        /// </summary>
        public string EVENT_USER { get; set; }

        /// <summary>
        /// 事件时间
        /// </summary>
        public DateTime EVENT_TIME { get; set; }

        /// <summary>
        /// 时间消息
        /// </summary>
        public string EVENT_MSG { get; set; }
    }
}
