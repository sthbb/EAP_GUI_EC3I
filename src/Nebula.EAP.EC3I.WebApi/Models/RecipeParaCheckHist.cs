using System;
using TNT.Engine.Entity;

namespace Nebula.EAP.EC3I.WebApi.Models
{
    /// <summary>
    /// 参数校验履历表
    /// </summary>
    [Serializable]
    [DataBase("EAP")]
    [TableName("RECIPE_PARA_CHECK_HIST")]
    public class RecipeParaCheckHist
    {
        /// <summary>
        /// SYS_GUID()
        /// </summary>
        [Key]
        public string GUID { get; set; }

        /// <summary>
        /// 时间戳 yyyyMMddHHmmssffffff(20位)
        /// </summary>
        [Key]
        public string TIME_KEY { get; set; }
        
        /// <summary>
        /// 配方编号
        /// </summary>
        [Key]
        public string RECIPE_ID { get; set; }
        
        /// <summary>
        /// 设备编号
        /// </summary>
        [Key]
        public string EQP_ID { get; set; }
        
        /// <summary>
        /// 设备型号
        /// </summary>
        [Key]
        public string MODEL_ID { get; set; }
        
        /// <summary>
        /// 产品类型
        /// </summary>
        public string PROD_TYPE { get; set; }
        
        /// <summary>
        /// 参数组
        /// </summary>
        public string PARA_GROUP { get; set; }
        
        /// <summary>
        /// 参数分类
        /// </summary>
        public string PARA_TYPE { get; set; }
        
        /// <summary>
        /// 参数编号
        /// </summary>
        [Key]
        public string PARA_ID { get; set; }
        
        /// <summary>
        /// 参数单位
        /// </summary>
        public string PARA_UNITS { get; set; }

        /// <summary>
        /// 参数比较方式（Exact/Range/None)
        /// </summary>
        public string PARA_MODE { get; set; }
        
        /// <summary>
        /// 参数值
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
        /// 参数当前值
        /// </summary>
        public string CURR_VAL { get; set; }

        /// <summary>
        /// 配方版本
        /// </summary>
        public string RECIPE_VER { get; set; }

        /// <summary>
        /// check 状态结果
        /// </summary>
        public string IS_RESULT { get; set; }

        /// <summary>
        /// 事件名称
        /// </summary>
        public string EVENT_NAME { get; set; }

        /// <summary>
        /// 事件时间
        /// </summary>
        public DateTime? EVENT_TIME { get; set; }

        /// <summary>
        /// 产品编号
        /// </summary>
        public string PROD_ID { get; set; }

        /// <summary>
        /// 包装编号
        /// </summary>
        public string PROC_PKG_ID { get; set; }

        /// <summary>
        /// 客户编号
        /// </summary>
        public string CUST_ID { get; set; }

        /// <summary>
        /// 优先级
        /// </summary>
        public string PRIORITY { get; set; }
        
        /// <summary>
        /// 参数名
        /// </summary>
        public string PARA_NAME { get; set; }
        
        /// <summary>
        /// 主配方编号
        /// </summary>
        public string MAIN_RECIPE_ID { get; set; }

        /// <summary>
        /// 
        /// </summary>
        [NoField]
        public int? TOTAL { get; set; }
        
        /// <summary>
        /// 
        /// </summary>
        [NoField]
        public string UNIT_PROPORTION { get; set; }
        
        /// <summary>
        /// 
        /// </summary>
        [NoField]
        public string PRE_VAL { get; set; }

        /// <summary>
        /// 
        /// </summary>
        [NoField]
        public int? COUNT { get; set; }
    }
}