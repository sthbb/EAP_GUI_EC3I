using System;
using TNT.Engine.Entity;

namespace Nebula.EAP.EC3I.WebApi.Models
{
    /// <summary>
    /// 参数校验规格履历
    /// </summary>
    [DataBase("EAP")]
    [TableName("RECIPE_PARA_SPEC_HIST")]
    public class RecipeParaSpecHist
    {
        /// <summary>
        /// 时间戳 yyyyMMddHHmmssffffff(20位)
        /// </summary>
        [Key]
        public virtual string TIME_KEY { get; set; }
        
        /// <summary>
        /// 配方编号
        /// </summary>
        [Key]
        public virtual string RECIPE_ID { get; set; }
   
        /// <summary>
        /// 配方版本
        /// </summary>
        public virtual string RECIPE_VER { get; set; }
        
        /// <summary>
        /// 设备型号
        /// </summary>
        [Key]
        public virtual string MODEL_ID { get; set; }
        
        /// <summary>
        /// 设备编号
        /// </summary>
        [Key]
        public virtual string EQP_ID { get; set; }
        
        /// <summary>
        /// 产品类型
        /// </summary>
        [Key]
        public virtual string PROD_TYPE { get; set; }
        
        /// <summary>
        /// 参数组
        /// </summary>
        [Key]
        public virtual string PARA_GROUP { get; set; }
        
        /// <summary>
        /// 参数类型
        /// </summary>
        [Key]
        public virtual string PARA_TYPE { get; set; }
        
        /// <summary>
        /// 参数编号
        /// </summary>
        [Key]
        public virtual string PARA_ID { get; set; }
        
        /// <summary>
        /// 参数名称
        /// </summary>
        public virtual string PARA_NAME { get; set; }
        
        /// <summary>
        /// 参数描述
        /// </summary>
        [NoField]
        public virtual string PARA_DESC { get; set; }
        
        /// <summary>
        /// 参数属性
        /// </summary>
        public virtual string PARA_ATTR { get; set; }

        /// <summary>
        /// 参数比较方式（Exact/Range/None)
        /// </summary>
        public virtual string PARA_MODE { get; set; }
        
        /// <summary>
        /// 单位
        /// </summary>
        public virtual string PARA_UNITS { get; set; }

        /// <summary>
        /// 参数Fixed值
        /// </summary>
        public virtual string TARGET { get; set; }
        
        /// <summary>
        /// 参数比较下限
        /// </summary>
        public virtual string LOWER_LIMIT { get; set; }
        
        /// <summary>
        /// 参数比较上限
        /// </summary>
        public virtual string UPPER_LIMIT { get; set; }
        
        /// <summary>
        /// 更新人员
        /// </summary>
        public virtual string UPDATE_USER { get; set; }
        
        /// <summary>
        /// 更新时间
        /// </summary>
        public DateTime? UPDATE_TIME { get; set; }
        
        /// <summary>
        /// 优先级
        /// </summary>
        public virtual int PRIORITY { get; set; }
        
        /// <summary>
        /// 产品编号
        /// </summary>
        public virtual string PROD_ID { get; set; }
        
        /// <summary>
        /// 包装编号
        /// </summary>
        public virtual string PROC_PKG_ID { get; set; }
        
        /// <summary>
        /// 客户编号
        /// </summary>
        public virtual string CUST_ID { get; set; }
    }
}
