using System;
using TNT.Engine.Entity;

namespace Nebula.EAP.EC3I.WebApi.Models
{
    /// <summary>
    /// 调用EAP接口 获取waferId列表
    /// </summary>
    //[DataBase("EAP")]
    public class WaferMapConvertHistDemo
    {
        /// <summary>
        /// 客户编号
        /// </summary>
        public virtual string CUST_ID { get; set; }
        /// <summary>
        /// 客户规则
        /// </summary>
        public virtual string CUST_RULE { get; set; }
        /// <summary>
        /// 开始时间
        /// </summary>
        public virtual string START_TIME_KEY { get; set; }
        /// <summary>
        /// 结束时间
        /// </summary>
        public virtual string END_TIME_KEY { get; set; }
        /// <summary>
        /// wafer编号
        /// </summary>
        public virtual string WAFER_ID { get; set; }

    }
}
