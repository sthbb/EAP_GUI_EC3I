using System;
using TNT.Engine.Entity;

namespace Nebula.EAP.EC3I.WebApi.Models
{
    /// <summary>
    /// 警报规格
    /// </summary>
    [DataBase("EAP")]
    [TableName("ALARM_SPEC")]
    public class AlarmSpec
    {
        /// <summary>
        /// 警报编号
        /// </summary>
        [Key]
        public string ALARM_ID { get; set; }
        /// <summary>
        /// 设备型号
        /// </summary>
        [Key]
        public string MODEL_ID { get; set; }
        /// <summary>
        /// 设备编号
        /// </summary>
        [Key]
        public string EQP_ID { get; set; }
        /// <summary>
        /// 警报等级
        /// </summary>
        public string ALARM_LEVEL { get; set; }
        /// <summary>
        /// 报警文本
        /// </summary>
        public string ALARM_TEXT { get; set; }
        /// <summary>
        /// 警报清除编码
        /// </summary>
        public string ALARM_CLEAR_CODE { get; set; }
        /// <summary>
        /// 编辑时间
        /// </summary>
        public DateTime? EDIT_TIME { get; set; }
        /// <summary>
        /// 编辑人
        /// </summary>
        public string EDIT_USER { get; set; }
        /// <summary>
        /// 警报时间段
        /// </summary>
        public string REPEAT_TIME { get; set; }
        /// <summary>
        /// 警报次数
        /// </summary>
        public string REPEAT_COUNT { get; set; }
        /// <summary>
        /// 重复报警时的执行动作：1、发送提示信息至设备；2、发送邮件；3、停止设备；4、添加锁信息，需要EAS解锁-动作（Notify、Send Email、Stop Eqp、Hold Lot)
        /// </summary>
        public string REPEAT_ACTION { get; set; }
        /// <summary>
        /// 通知邮件
        /// </summary>
        public string NOTIFY_EMAIL { get; set; }
        /// <summary>
        /// 单位
        /// </summary>
        public string REPEAT_UNIT { get; set; }


    }

    
}
