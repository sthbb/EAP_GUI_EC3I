using System;
using TNT.Engine.Entity;

namespace Nebula.EAP.EC3I.WebApi.Models
{
    /// <summary>
    /// 
    /// </summary>
    [DataBase("RPT")]
    [TableName("RPT_EQP")]
    public class RptEqp
    {
        /// <summary>
        /// 公司编码
        /// </summary>
        [Key]
        public string COMPANY_CODE { get; set; }

        /// <summary>
        /// 设备工站
        /// </summary>
        public string EQP_TYPE { get; set; }

        /// <summary>
        /// 设备型号
        /// </summary>
        public string MODEL_ID { get; set; }

        /// <summary>
        /// 设备编号
        /// </summary>
        public string EQP_ID { get; set; }

        /// <summary>
        /// 设备位置
        /// </summary>
        public int LOC_INDEX { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime CREATE_TIME { get; set; }

        /// <summary>
        /// 创建用户
        /// </summary>
        public string CREATE_USER { get; set; }

        /// <summary>
        /// 更新时间
        /// </summary>
        public DateTime? UPDATE_TIME { get; set; }

        /// <summary>
        /// 更新人
        /// </summary>
        public string UPDATE_USER { get; set; }
    }
}
