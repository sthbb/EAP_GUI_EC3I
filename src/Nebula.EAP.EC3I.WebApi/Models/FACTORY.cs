using System;
using TNT.Engine.Entity;

namespace Nebula.EAP.EC3I.WebApi.Models
{
    /// <summary>
    /// 厂别管理
    /// </summary>
    [DataBase("EAP")]
    [TableName("FACTORY")]
    public class Factory
    {
        /// <summary>
        /// 工厂名
        /// </summary>
        [Key]
        public string FAC_ID { get; set; }

        /// <summary>
        /// 说明
        /// </summary>
        public string FAC_DESC { get; set; }

        /// <summary>
        /// 工厂种类
        /// </summary>
        public string FAC_TYPE { get; set; }

        /// <summary>
        /// 分部ID
        /// </summary>
        public string SITE_ID { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string SHIFT1_TIME { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string SHIFT2_TIME { get; set; }

        /// <summary>
        ///
        /// </summary>
        public string SHIFT3_TIME { get; set; }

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
        /// 创建时间
        /// </summary>
        public DateTime CREATE_TIME { get; set; }

        /// <summary>
        /// 创建用户
        /// </summary>
        public string CREATE_USER { get; set; }

    }
}
