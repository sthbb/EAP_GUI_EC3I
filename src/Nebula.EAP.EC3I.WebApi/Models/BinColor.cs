using System;
using TNT.Engine.Entity;
namespace Nebula.EAP.EC3I.WebApi.Models
{
    /// <summary>
    /// 颜色定义
    /// </summary>
    [DataBase("EAP")]
    [TableName("BIN_COLOR")]
    public class BinColor
    {
        /// <summary>
        /// 规则id
        /// </summary>
        [Key]
        public string ROULE_ID { get; set; }
        /// <summary>
        /// bin种类
        /// </summary>
        [Key]
        public string BIN_KEY { get; set; }
        /// <summary>
        /// 备注
        /// </summary>

        public string DETAIL { get; set; }
        /// <summary>
        /// 颜色
        /// </summary>

        public string COLOR { get; set; }
        /// <summary>
        /// 客户
        /// </summary>

        public string CUST { get; set; }
        /// <summary>
        /// 事件名称
        /// </summary>

        public string EVENT_NAME { get; set; }
        /// <summary>
        /// 事件时间
        /// </summary>

        public DateTime EVENT_TIME { get; set; }
        /// <summary>
        /// 时间关键字
        /// </summary>

        public string TIME_KEY { get; set; }
        /// <summary>
        /// 事件人员
        /// </summary>

        public string EVENT_USER { get; set; }

    }
}
