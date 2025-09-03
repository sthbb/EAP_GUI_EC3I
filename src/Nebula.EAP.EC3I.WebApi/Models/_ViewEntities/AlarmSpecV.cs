namespace Nebula.EAP.EC3I.WebApi.Models._ViewEntities
{
    /// <summary>
    /// 
    /// </summary>
    public class AlarmSpecV : AlarmSpec
    {
        /// <summary>
        /// 设备工站
        /// </summary>
        public string EQP_TYPE  { get; set; }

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
