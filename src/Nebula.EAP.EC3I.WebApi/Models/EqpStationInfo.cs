using System;
using TNT.Engine.Entity;

namespace Nebula.EAP.EC3I.WebApi.Models
{
    /// <summary>
    /// 设备工站基础表
    /// </summary>
    [DataBase("EAP")]
    [TableName("EQP_STATION_INFO")]
    public class EqpStationInfo
    {
        /// <summary>
        /// 设备工站
        /// </summary>
        [Key]
        public string EQP_TYPE { get; set; }

        /// <summary>
        /// 设备型号
        /// </summary>
        [Key]
        public string EQP_MODEL { get; set; }

        /// <summary>
        /// 设备占比(小工站)
        /// </summary>
        [Key]
        public string EQP_STATION { get; set; }

        /// <summary>
        /// 设备编号
        /// </summary>
        [Key]
        public string EQP_ID { get; set; }

        /// <summary>
        /// 数据编辑状态
        /// </summary>
        public string EDIT_STATE { get; set; }

        /// <summary>
        /// 数据编辑时间
        /// </summary>
        public DateTime EDIT_TIME { get; set; }

        /// <summary>
        /// 数据编辑用户
        /// </summary>
        public string EDIT_USER { get; set; }

        /// <summary>
        /// 事件
        /// </summary>
        public string EVENT { get; set; }

        /// <summary>
        /// 事件Key
        /// </summary>
        public string EVENT_KEY { get; set; }

        /// <summary>
        /// 事件发生时间
        /// </summary>
        public DateTime EVENT_TIME { get; set; }

        /// <summary>
        /// 用户
        /// </summary>
        public string EVENT_USER { get; set; }

        /// <summary>
        /// 事件消息
        /// </summary>
        public string EVENT_MSG { get; set; }

        /// <summary>
        /// 创建事件
        /// </summary>
        public DateTime CREATE_TIME { get; set; }

        /// <summary>
        /// 创建用户
        /// </summary>
        public string CREATE_USER { get; set; }

    }
}
