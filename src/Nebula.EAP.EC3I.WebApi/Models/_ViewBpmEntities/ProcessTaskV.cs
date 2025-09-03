namespace Nebula.EAP.EC3I.WebApi.Models._ViewBpmEntities
{
    /// <summary>
    /// BPM任务
    /// </summary>
    public class ProcessTaskV
    {
        /// <summary>
        /// 流程名称
        /// </summary>
        public string TL_NAME { get; set; }

        /// <summary>
        /// 发起人
        /// </summary>
        public string OWNER_NAME { get; set; }

        /// <summary>
        /// 开始日期
        /// </summary>
        public string FROM_DATE { get; set; }

        /// <summary>
        /// 结束日期
        /// </summary>
        public string END_DATE { get; set; }

        /// <summary>
        /// 流程状态
        /// </summary>
        public string STATUS { get; set; }

        /// <summary>
        /// 页数
        /// </summary>
        public int PAGE { get; set; }

        /// <summary>
        /// 页面展示数量
        /// </summary>
        public int PAGE_SIZE { get; set; }

        /// <summary>
        /// 是否当前人员
        /// </summary>
        public bool IS_OWN { get; set; }

        /// <summary>
        /// 是否个人申请
        /// </summary>
        public bool IS_PERSON_APPLY { get; set; }

        /// <summary>
        /// 客户端ID
        /// </summary>
        public string CLIENT_ID { get; set; }

    }

    /// <summary>
    /// 
    /// </summary>
    public class CustomProcessTaskV : ProcessTaskV
    {
        /// <summary>
        /// 
        /// </summary>
        public string TOKEN { get; set; }
    }
}
