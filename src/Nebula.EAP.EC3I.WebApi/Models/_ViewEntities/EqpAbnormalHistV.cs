namespace Nebula.EAP.EC3I.WebApi.Models._ViewEntities
{
    /// <summary>
    /// 设备异常历史
    /// </summary>
    public class EqpAbnormalHistV : EqpAbnormalHist
    {
        /// <summary>
        /// 设备工站
        /// </summary>
        public string EQP_TYPE { get; set; }
        /// <summary>
        /// 厂别
        /// </summary>
        public string FAC_ID { get; set; }
        /// <summary>
        /// 设备类型
        /// </summary>
        public string MODEL_ID { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string ABNORMAL_MODE { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string ABNORMAL_NAME { get; set; }
        /// <summary>
        /// 总数
        /// </summary>
        public int? TOTAL { get; set; }
        /// <summary>
        /// 总数
        /// </summary>
        public int COUNT { get; set; }
    }
}
