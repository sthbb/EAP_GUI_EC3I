using System;
using TNT.Engine.Entity;

namespace Nebula.EAP.EC3I.WebApi.Models
{
    /// <summary>
    /// 看板RECIPE比对失败次数
    /// </summary>
    [DataBase("EAP")]
    [TableName("BOARD_CHECKFAIL_REPORT")]
    public class BoardCheckFailReport
    {
        /// <summary>
        /// 唯一标识符
        /// </summary>
        [Key]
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
        /// 异常失败次数
        /// </summary>
        public string ERROR_COUNT { get; set; }
        /// <summary>
        /// 开始时间
        /// </summary>
        public DateTime? START_TIME { get; set; }
        /// <summary>
        /// 结束时间统计时间
        /// </summary>
        public DateTime? END_TIME { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public DateTime? EVENT_TIME { get; set; } 
    }
}
