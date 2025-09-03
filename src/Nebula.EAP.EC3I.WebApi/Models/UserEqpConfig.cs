using System;
using TNT.Engine.Entity;

namespace Nebula.EAP.EC3I.WebApi.Models
{
    /// <summary>
    /// 人员分配表
    /// </summary>
    [DataBase("EAP")]
    [TableName("USER_EQP_CONFIG")]
    public class UserEqpConfig
    {
        /// <summary>
        /// 用户编号
        /// </summary>
        [Key]
        public string USER_ID { get; set; }

        /// <summary>
        /// 配置类型
        /// </summary>
        [Key]
        public string CONFIG_TYPE { get; set; }

        /// <summary>
        /// 设备工站
        /// </summary>
        [Key]
        public string EQP_TYPE { get; set; }

        /// <summary>
        /// 设备型号
        /// </summary>
        [Key]
        public string MODEL_ID { get; set; }

        /// <summary>
        /// 设备编号
        /// </summary>
        [Key]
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
