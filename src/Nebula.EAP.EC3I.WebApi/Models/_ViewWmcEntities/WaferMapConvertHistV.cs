using System;

namespace Nebula.EAP.EC3I.WebApi.Models._ViewWmcEntities
{
    /// <summary>
    /// WaferMapConvert MAP变更履历
    /// 向EAP发送的查询对象
    /// 查询单个 WaferId 文件内容和 BIN_LIST 
    /// </summary>
    public class WaferMapConvertHistV
    {
        /// <summary>
        /// 晶圆编号
        /// </summary>
        public string WAFER_ID { get; set; }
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
    }
}
