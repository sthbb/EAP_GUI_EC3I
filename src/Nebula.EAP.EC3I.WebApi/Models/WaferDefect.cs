using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TNT.Engine.Entity;

namespace Nebula.EAP.EC3I.WebApi.Models
{
    /// <summary>
    /// 表记录坏点信息
    /// </summary>
    [DataBase("EAP")]
    [TableName("WAFER_DEFECT")]
    public class WaferDefect
    {
        /// <summary>
        /// 晶圆ID
        /// </summary>
        [Key]
        public string WAFER_ID { get; set; }

        /// <summary>
        /// 客户编号
        /// </summary>
        [Key]
        public string CUST_ID { get; set; }

        /// <summary>
        /// WaferMap的版本号
        /// </summary>
        [Key]
        public int VERSION { get; set; }

        /// <summary>
        /// X坐标
        /// </summary>
        [Key]
        public string X_COORD { get; set; }

        /// <summary>
        /// Y坐标
        /// </summary>
        [Key]
        public string Y_COORD { get; set; }

        /// <summary>
        /// 不良CODE
        /// </summary>
        public string REASON_CODE { get; set; }

        /// <summary>
        /// 不良描述
        /// </summary>
        public string REASON_DESC { get; set; }

        /// <summary>
        /// 工厂ID
        /// </summary>
        public string FAC_ID { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime? CREATE_TIME { get; set; }

        /// <summary>
        /// 创建用户
        /// </summary>
        public string CREATE_USER { get; set; }

        /// <summary>
        /// 事件名称
        /// </summary>
        public string EVENT_Name { get; set; }

        /// <summary>
        /// 事件Key
        /// </summary>
        public string EVENT_KEY { get; set; }

        /// <summary>
        /// 事件发生时间
        /// </summary>
        public DateTime? EVENT_TIME { get; set; }

        /// <summary>
        /// 事件触发用户
        /// </summary>
        public string EVENT_USER { get; set; }

        /// <summary>
        /// 事件消息
        /// </summary>
        public string EVENT_MSG { get; set; }

    }
}
