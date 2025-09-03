using System;
using TNT.Engine.Entity;

namespace Nebula.EAP.EC3I.WebApi.Models
{
    /// <summary>
    /// 3DFMB报警数量
    /// </summary>
    [DataBase("RPT")]
    [TableName("RPT_ALARM_INFO")]
    public class RptAlarmInfo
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
        /// 统计日期
        /// </summary>
        public string DATE { get; set; }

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

    }
}
