using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TNT.Engine.Entity;

namespace Nebula.EAP.EC3I.WebApi.Models
{
    /// <summary>
    /// 看板报警数量
    /// </summary>
    [DataBase("EAP")]
    [TableName("BOARD_ALARM_REPORT")]
    public class BoardAlarmReport
    {
        /// <summary>
        /// 唯一标识符
        /// </summary>
        [DefaultValue(DefaultValue.AutoGuid)]
        public string GUID { get; set; }
        /// <summary>
        /// 时间关键字
        /// </summary>
        public string TIME_KEY { get; set; }
        /// <summary>
        /// 设备工站
        /// </summary>
        public string EQP_TYPE { get; set; }
        /// <summary>
        /// 报警次数统计
        /// </summary>
        public string ALARM_COUNT { get; set; }
        /// <summary>
        /// 开始时间
        /// </summary>
        public DateTime? START_TIME { get; set; }
        /// <summary>
        /// 结束时间
        /// </summary>
        public DateTime? END_TIME { get; set; }
        /// <summary>
        /// 统计时间
        /// </summary>
        public DateTime? EVENT_TIME { get; set; }
    }
}
