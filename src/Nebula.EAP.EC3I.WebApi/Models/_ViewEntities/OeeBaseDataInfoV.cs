namespace Nebula.EAP.EC3I.WebApi.Models._ViewEntities
{
    /// <summary>
    /// 存放OEE各个状态的时间数量等参数
    /// </summary>
    public class OeeBaseDataInfoV
    {
        /// <summary>
        /// 
        /// </summary>
        public string MES_STATE { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public int TOTAL_TIME { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string DATE_TIME { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public int TOTAL_EQP_COUNT { get; set; }
    }
}
