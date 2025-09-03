using System;
using TNT.Engine.Entity;

namespace Nebula.EAP.EC3I.WebApi.Models
{
    /// <summary>
    /// 配方参数履历
    /// </summary>
    [DataBase("EAP")]
    [TableName("RECIPE_PARA_HIST")]
    public class RecipeParaHist
    {
        /// <summary>
        /// 设备型号
        /// </summary>
        [Key]
        public string MODEL_ID { get; set; }

        /// <summary>
        /// 参数编号
        /// </summary>
        [Key]
        public string PARA_ID { get; set; }

        /// <summary>
        /// 参数类型
        /// </summary>
        public string PARA_TYPE { get; set; }

        /// <summary>
        /// 参数显示名称
        /// </summary>
        public string PARA_NAME { get; set; }

        /// <summary>
        /// 参数描述
        /// </summary>
        public string PARA_DESC { get; set; }
        
        /// <summary>
        /// 参数组
        /// </summary>
        public string PARA_GROUP { get; set; }

        /// <summary>
        /// 参数属性(SV/EC)
        /// </summary>
        public string PARA_ATTR { get; set; }

        /// <summary>
        /// 参数比较方式（Exact/Range/None)
        /// </summary>
        public string PARA_MODE { get; set; }

        /// <summary>
        /// 单位
        /// </summary>
        public string PARA_UNITS { get; set; }

        /// <summary>
        /// 参数Fixed值
        /// </summary>
        public string TARGET { get; set; }

        /// <summary>
        /// 参数下限
        /// </summary>
        public string LOWER_LIMIT { get; set; }

        /// <summary>
        /// 参数上限
        /// </summary>
        public string UPPER_LIMIT { get; set; }

        /// <summary>
        /// 优先级
        /// </summary>
        public string PRIORITY { get; set; }

        /// <summary>
        /// 设备读取值和维护人员的单位有差异，记录差异多少倍（读取值/维护值）
        /// </summary>
        public string UNIT_PROPORTION { get; set; }

        /// <summary>
        /// 产品编号
        /// </summary>
        public string PROD_ID { get; set; }

        /// <summary>
        /// 时间戳 yyyyMMddHHmmssffffff(20位)
        /// </summary>
        [Key]
        public string TIME_KEY { get; set; }

        /// <summary>
        /// SYS_GUID()
        /// </summary>
        [Key]
        public string GUID { get; set; }

        /// <summary>
        /// 事件时间
        /// </summary>
        public DateTime? EVENT_TIME { get; set; }

        /// <summary>
        /// 记录触发事件的用户
        /// </summary>
        public string EVENT_USER { get; set; }

        /// <summary>
        /// 事件名称
        /// </summary>
        public string EVENT_NAME { get; set; }

        /// <summary>
        /// 包装编号
        /// </summary>
        public string PROC_PKG_ID { get; set; }

        /// <summary>
        /// 客户编号
        /// </summary>
        public string CUST_ID { get; set; }
        
        /// <summary>
        /// 
        /// </summary>
        public string CRITICAL_PARA { get; set; }
        
    }
}
