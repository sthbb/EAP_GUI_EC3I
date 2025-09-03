using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TNT.Engine.Entity;

namespace Nebula.EAP.EC3I.WebApi.Models
{
    /// <summary>
    /// 
    /// </summary>
    [DataBase("EAP")]
    [TableName("OEE_STATE_HIST")]
    public class OeeStateHist
    {
        /// <summary>
        /// 唯一标识符
        /// </summary>
        [Key]
        public string GUID { get; set; }
        /// <summary>
        /// 设备编号
        /// </summary>
        [Key]
        public string EQP_ID { get; set; }
        /// <summary>
        /// mes状态
        /// </summary>
        [Key]
        public string MES_STATE { get; set; }
        /// <summary>
        /// 开始时间
        /// </summary>
        public DateTime START_TIME { get; set; }
        /// <summary>
        /// 结束时间
        /// </summary>
        public DateTime END_TIME { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string STATE_CAT { get; set; }

    }
}
