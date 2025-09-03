using System;

namespace Nebula.EAP.EC3I.WebApi.Models._ViewEntities.ThreedimensionalFmb
{
    /// <summary>
    /// 
    /// </summary>
    public class EqpAlarmInfoDto
    {
        /// <summary>
        /// 设备编号
        /// </summary>
        public string EQP_ID { get; set; }

        /// <summary>
        /// 警报文本
        /// </summary>
        public string ALARM_ID { get; set; }

        /// <summary>
        /// 警报内容
        /// </summary>
        public string ALARM_TEXT { get; set; }

        /// <summary>
        /// 本班次数
        /// </summary>
        public int ALARM_COUNT { get; set; }

        /// <summary>
        /// 最新时间
        /// </summary>
        public DateTime LATEST_TIME { get; set; }

        /// <summary>
        /// 警报级别
        /// </summary>
        public string ALARM_LEVEL { get; set; }

        /// <summary>
        /// 设备型号
        /// </summary>
        public string MODEL_ID { get; set; }

        /// <summary>
        ///设备工站
        /// </summary>
        public string EQP_TYPE { get; set; }

        /// <summary>
        /// 是否处理
        /// </summary>
        public bool IS_PROCESSED { get; set; }
    }
}
