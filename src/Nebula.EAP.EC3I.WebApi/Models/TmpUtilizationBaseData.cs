using System;
using TNT.Engine.Entity;

namespace Nebula.EAP.EC3I.WebApi.Models
{
    /// <summary>
    /// 
    /// </summary>
    [DataBase("EAP")]
    [TableName("TMP_UTILIZATION_BASEDATA")]
    public class TmpUtilizationBaseData
    {
        /// <summary>
        /// 百分率
        /// </summary>
        public string IP { get; set; }

        /// <summary>
        /// 设备编号
        /// </summary>
        public string EQP_ID { get; set; }

        /// <summary>
        /// 设备型号
        /// </summary>
        public string MODEL_ID { get; set; }

        /// <summary>
        /// 工站
        /// </summary>
        public string EQP_TYPE { get; set; }

        /// <summary>
        /// MES状态
        /// </summary>
        public string MES_STATE { get; set; }

        /// <summary>
        /// 状态总时间
        /// </summary>
        public int TOTAL_TIME { get; set; }

        /// <summary>
        /// 计算开始时间
        /// </summary>
        [Key]
        public DateTime SUM_START_TIME { get; set; }

        /// <summary>
        /// 计算结束时间
        /// </summary>
        [Key]
        public DateTime SUM_END_TIME { get; set; }

        /// <summary>
        /// 执行次数
        /// </summary>
        public int SUM_COUNT { get; set; }
    }
}
