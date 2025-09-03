using System;
using TNT.Engine.Entity;


namespace Nebula.EAP.EC3I.WebApi.Models
{
    /// <summary>
    /// 锁机管理表
    /// </summary>
    [DataBase("EAP")]
    [TableName("EQP_FUNC_MANAGER")]
    public class EqpFuncManager
    {
        /// <summary>
        /// 设备编号
        /// </summary>
        [Key]
        public string EQP_ID { get; set; }
        /// <summary>
        /// 开关编号
        /// </summary>
        [Key]
        public string SWITCH_ID { get; set; }
        /// <summary>
        /// 设备工站
        /// </summary>
        public string EQP_TYPE { get; set; }
        /// <summary>
        /// 设备类型
        /// </summary>
        public string MODEL_ID { get; set; }
        /// <summary>
        /// 开关值
        /// </summary>
        public string SWITCH_VAL { get; set; }
        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime CREATE_TIME { get; set; }
        /// <summary>
        /// 创建人员
        /// </summary>
        public string CREATE_USER { get; set; }
        /// <summary>
        /// 更新时间
        /// </summary>
        public DateTime UPDATE_TIME { get; set; }
        /// <summary>
        /// 更新人员
        /// </summary>
        public string UPDATE_USER { get; set; }
    }
}