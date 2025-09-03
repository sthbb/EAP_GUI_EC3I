using System;
using TNT.Engine.Entity;

namespace Nebula.EAP.EC3I.WebApi.Models
{
    /// <summary>
    /// MES登录历史(AU LOGIN)
    /// </summary>
    [DataBase("EAP")]
    [TableName("MES_LOGIN_HIST")]
    public class MesLoginHist
    {
        /// <summary>
        /// 唯一标识符
        /// </summary>
        [Key]
        public string GUID { get; set; }
        /// <summary>
        /// 时间关键字
        /// </summary>
        [Key]
        public string TIME_KEY { get; set; }
        /// <summary>
        /// 腔体编号
        /// </summary>
        public string CARRIER_ID { get; set; }
        /// <summary>
        /// 设备编号
        /// </summary>
        public string EQP_ID { get; set; }
        /// <summary>
        /// Mes用户
        /// </summary>
        public string MES_USER { get; set; }
        /// <summary>
        /// mes密码
        /// </summary>
        public string MES_PASSWORD { get; set; }
        /// <summary>
        /// 事件人员
        /// </summary>
        public string EVENT_USER { get; set; }
        /// <summary>
        /// 事件名称
        /// </summary>
        public string EVENT_NAME { get; set; }
        /// <summary>
        /// 事件时间
        /// </summary>
        public DateTime? EVENT_TIME { get; set; }
    }
}
