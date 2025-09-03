using System;
using TNT.Engine.Entity;

namespace Nebula.EAP.EC3I.WebApi.Models
{
    /// <summary>
    /// 设备SVID/ECID参数比较履历
    /// </summary>
    [DataBase("EAP")]
    [TableName("EQP_PARA_SPEC_HIST")]
    public class EqpParaSpecHist
    {
        /// <summary>
        /// 时间戳 yyyyMMddHHmmssffffff(20位)
        /// </summary>
        [Key]
        public string TIME_KEY { get; set; }
        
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
        /// 参数编号
        /// </summary>
        [Key]
        public string PARA_ID { get; set; }

        /// <summary>
        /// 参数属性（SVID/ECID）
        /// </summary>
        public string PARA_ATTR { get; set; }
        
        /// <summary>
        /// 参数模式
        /// </summary>
        public string PARA_MODE { get; set; }
        
        /// <summary>
        /// 参数单位
        /// </summary>
        public string PARA_UNITS { get; set; }
        
        /// <summary>
        /// 参数固定值
        /// </summary>
        public string TARGET { get; set; }
        
        /// <summary>
        /// 参数下限
        /// </summary>
        public string LOWER_LIMIT { get; set; }

        /// <summary>
        /// 参数上限
        /// </summary>
        public string UPPER_LIMIT { get; set; }
        
        /// <summary>
        /// 更新用户
        /// </summary>
        public string UPDATE_USER { get; set; }
        
        /// <summary>
        /// 更新时间
        /// </summary>
        public DateTime? UPDATE_TIME { get; set; }
        
        /// <summary>
        /// 参数名称
        /// </summary>
        public string PARA_NAME { get; set; }
        
        /// <summary>
        /// 事件名称
        /// </summary>
        public string EVENT_NAME { get; set; }
    }
}
