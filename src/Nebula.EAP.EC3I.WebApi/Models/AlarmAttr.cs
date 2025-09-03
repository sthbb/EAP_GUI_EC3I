using System;
using TNT.Engine.Entity;

namespace Nebula.EAP.EC3I.WebApi.Models
{
    /// <summary>
    /// 关键报警属性
    /// </summary>
    [DataBase("EAP")]
    [TableName("ALARM_ATTR")]
    public class AlarmAttr
    {
        /// <summary>
        /// 警报编号
        /// </summary>
        [Key]
        public string ALARM_ID { get; set; }
        /// <summary>
        /// 设备编号
        /// </summary>
        [Key]
        public string EQP_ID { get; set; }
        /// <summary>
        /// 设备型号
        /// </summary>
        [Key]
        public string MODEL_ID { get; set; }
        /// <summary>
        /// 厂别
        /// </summary>
        public string FAC_ID { get; set; }
        /// <summary>
        /// 包装编码
        /// </summary>
        public string PROC_PKG_ID { get; set; }
        /// <summary>
        /// 产品编码
        /// </summary>
        public string PROD_ID { get; set; }
        /// <summary>
        /// 客户编码
        /// </summary>
        public string CUST_ID { get; set; }
        /// <summary>
        /// 警报限制
        /// </summary>
        public int ALARM_LIMIT { get; set; }
        /// <summary>
        /// 是否通知
        /// </summary>
        public string IS_NOTIFY { get; set; }
        /// <summary>
        /// 收件人
        /// </summary>
        public string MAIL_TO { get; set; }
        /// <summary>
        /// 抄送人
        /// </summary>
        public string MAIL_CC { get; set; }
        /// <summary>
        /// 优先级
        /// </summary>
        public int PRIORITY { get; set; }
        /// <summary>
        /// 编辑时间
        /// </summary>
        public DateTime EDIT_TIME { get; set; }
        /// <summary>
        /// 编辑人
        /// </summary>
        public string EDIT_USER { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string ALARM_DURATION { get; set; }
        /// <summary>
        /// 警报持续时间
        /// </summary>
        public string IS_SEND_EMAIL { get; set; }
        /// <summary>
        /// 是否停机
        /// </summary>
        public string IS_STOP_EQP { get; set; }
        /// <summary>
        /// 是否锁机
        /// </summary>
        public string IS_HOLD_LOT { get; set; }
        /// <summary>
        /// 2020-4-18
        /// </summary>
        public string DO_ACTION { get; set; }
    }
}
