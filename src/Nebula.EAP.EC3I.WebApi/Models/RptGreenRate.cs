using System;
using TNT.Engine.Entity;

namespace Nebula.EAP.EC3I.WebApi.Models
{
   /// <summary>
   /// 3DFMB计算绿灯率
   /// </summary>
    [DataBase("EAP")]
    [TableName("RPT_GREEN_RATE")]
    public class RptGreenRate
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
        /// 厂别
        /// </summary>
        public string FAC_ID { get; set; }
        /// <summary>
        /// 设备工站
        /// </summary>
        public string EQP_TYPE { get; set; }
        /// <summary>
        /// 绿灯率
        /// </summary>
        public string GREEN_RATE { get; set; }
        /// <summary>
        /// 绿灯数量
        /// </summary>
        public string GREEN_COUNT { get; set; }
        /// <summary>
        /// 设备数量
        /// </summary>
        public string EQP_COUNT { get; set; }
        /// <summary>
        /// 事件时间
        /// </summary>
        public DateTime EVENT_TIME { get; set; }
        /// <summary>
        /// 结束时间
        /// </summary>
        public string END_TIME { get; set; }
        /// <summary>
        /// 开始时间
        /// </summary>
        public string SATRT_TIME { get; set; }
    }
}
