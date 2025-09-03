namespace Nebula.EAP.EC3I.WebApi.Models._ViewEntities
{
    /// <summary>
    /// 
    /// </summary>
    public class AlarmHistV : AlarmHist
    {
        /// <summary>
        /// 开始时间
        /// </summary>
        public string EVENT_TIME_START { get; set; }
        /// <summary>
        /// 结束时间
        /// </summary>
        public string EVENT_TIME_END { get; set; }
        /// <summary>
        /// 页码
        /// </summary>
        public int RN { get; set; }
        /// <summary>
        /// 设备工站
        /// </summary>
        public virtual string EQP_TYPE { get; set; }
        /// <summary>
        /// 设备类型
        /// </summary>
        public string MODEL_ID { get; set; }
        /// <summary>
        /// 当前页
        /// </summary>
        public int CURR_PAGE { get; set; }
        /// <summary>
        /// 每页条数
        /// </summary>
        public int PAGE_SIZE { get; set; }
    }
}
