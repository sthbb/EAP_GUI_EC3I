namespace Nebula.EAP.EC3I.WebApi.Models._ViewWmcEntities
{
    /// <summary>
    /// WaferMapConvert MAP 信息查询
    /// 向EAP发送的查询对象
    /// 查询单个 WaferId 文件内容
    /// </summary>
    public class WaferMapConvertFileV
    {
        /// <summary>
        /// 晶圆编号
        /// </summary>
        public string WAFER_ID { get; set; }
        /// <summary>
        /// 文件路径
        /// </summary>
        public string MAPFILE_ID { get; set; }
        /// <summary>
        /// 文件内容
        /// </summary>
        public string WAFER_MAP_FILE_LINES { get; set; }
        /// <summary>
        /// 客户编号
        /// </summary>
        public string CUST_ID { get; set; }
        /// <summary>
        /// 规则
        /// </summary>
        public string CUST_RULE { get; set; }
        /// <summary>
        /// 开始时间
        /// </summary>
        public string START_TIME_KEY { get; set; }
        /// <summary>
        /// 结束时间
        /// </summary>
        public string END_TIME_KEY { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string SUBSTRATE_TYPE { get; set; }
    }
}
