using Nebula.EAP.EC3I.WebApi.Models._ViewEntities;
using System;
using TNT.Engine.Entity;

namespace Nebula.EAP.EC3I.WebApi.Models
{
    /// <summary>
    /// 开关配置
    /// </summary>
    [DataBase("EAP")]
    [TableName("SWITCH_CONFIG")]
    public class SwitchConfig
    {
        /// <summary>
        /// 开关编号
        /// </summary>
        [Key]
        public string SWITCH_ID { get; set; }

        /// <summary>
        /// 开关名称
        /// </summary>
        public string SWITCH_NAME { get; set; }

        /// <summary>
        /// 开关描述
        /// </summary>
        public string SWITCH_DESC { get; set; }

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

        /// <summary>
        /// 将SwitchConfigBaseDto转换为SwitchConfig
        /// </summary>
        /// <param name="switchConfig"></param>
        public static explicit operator SwitchConfigDto(SwitchConfig switchConfig)
        {
            return new SwitchConfigDto
            {
                SwitchId = switchConfig.SWITCH_ID,
                SwitchName = switchConfig.SWITCH_NAME,
                SwitchDesc = switchConfig.SWITCH_DESC,
                CreateTime = switchConfig.CREATE_TIME,
                CreateUser = switchConfig.CREATE_USER,
            };
        }
    }
}
