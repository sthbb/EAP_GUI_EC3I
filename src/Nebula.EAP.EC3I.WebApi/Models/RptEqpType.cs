using System;
using TNT.Engine.Entity;

namespace Nebula.EAP.EC3I.WebApi.Models
{
    /// <summary>
    /// 
    /// </summary>
    [DataBase("RPT")]
    [TableName("RPT_EQP_TYPE")]
    public class RptEqpType
    {
        /// <summary>
        /// 公司编码
        /// </summary>
        [Key]
        public string COMPANY_CODE { get; set; }

        /// <summary>
        /// 设备工站
        /// </summary>
        public string NAME { get; set; }

        /// <summary>
        /// 设备工站描述
        /// </summary>
        public string DESC { get; set; }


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
