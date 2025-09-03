using System;

namespace Nebula.EAP.EC3I.WebApi.Models._ViewEntities
{
    /// <summary>
    /// 
    /// </summary>
    public class CommonInputV
    {
        /// <summary>
        /// 配方编号
        /// </summary>
        public string RECIPE_ID { get; set; }
        /// <summary>
        /// 设备编号
        /// </summary>
        public string EQP_ID { get; set; }
        /// <summary>
        /// 设备型号
        /// </summary>
        public string MODEL_ID { get; set; }
        /// <summary>
        /// 产品类型
        /// </summary>
        public string PROD_TYPE { get; set; }
        /// <summary>
        /// 当前页码
        /// </summary>
        public int Page { get; set; }
        /// <summary>
        /// 每页条数
        /// </summary>
        public int Size { get; set; }
        /// <summary>
        /// 参数编号
        /// </summary>
        public string PARA_ID { get; set; }
        /// <summary>
        /// 参数类型
        /// </summary>
        public string PARA_TYPE { get; set; }
        /// <summary>
        /// 参数组
        /// </summary>
        public string PARA_GROUP { get; set; }
        /// <summary>
        /// 开始时间
        /// </summary>
        public DateTime BEGIN_DATE { get; set; } = default(DateTime);
        /// <summary>
        /// 结束时间
        /// </summary>
        public DateTime END_DATE { get; set; } = default(DateTime);
        /// <summary>
        /// 
        /// </summary>
        public string EQP_ID2 { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string MODEL_ID2 { get; set; }
        /// <summary>
        /// 腔体编号
        /// </summary>
        public string CHAMBER_ID { get; set; }
        /// <summary>
        /// 编号
        /// </summary>
        public string RULE_ID { get; set; }
        /// <summary>
        /// 载具编号
        /// </summary>
        public string CARRIER_ID { get; set; }
        /// <summary>
        /// 配方版本
        /// </summary>
        public string RECIPE_VER { get; set; }
    }
}
