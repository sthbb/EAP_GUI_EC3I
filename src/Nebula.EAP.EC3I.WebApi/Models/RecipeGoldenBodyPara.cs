using System;
using TNT.Engine.Entity;

namespace Nebula.EAP.EC3I.WebApi.Models
{
    /// <summary>
    /// Fab Recipe 参数基准表
    /// </summary>
    [Serializable]
    [DataBase("EAP")]
    [TableName("RECIPE_GOLDEN_BODY_PARA")]
    public class RecipeGoldenBodyPara
    {
        /// <summary>
        /// 配方编号
        /// </summary>
        [Key]
        public string RECIPE_ID { get; set; }
        
        /// <summary>
        /// 配方版本
        /// </summary>
        [Key]
        public string RECIPE_VER { get; set; }
        
        /// <summary>
        /// 设备编号
        /// </summary>
        [Key]
        public string EQP_ID { get; set; }
        
        /// <summary>
        /// 参数编号
        /// </summary>
        [Key]
        public string PARA_ID { get; set; }

        /// <summary>
        /// CCODE_PARA_INDEX
        /// </summary>
        public string CCODE { get; set; }
        
        /// <summary>
        /// 参数名称
        /// </summary>
        public string PARA_NAME { get; set; }

        /// <summary>
        /// SECS数据类型
        /// </summary>
        public string PARA_TYPE { get; set; }
        
        /// <summary>
        /// 单位
        /// </summary>
        public string PARA_UNITS { get; set; }
        
        /// <summary>
        /// 参数值
        /// </summary>
        public string PARA_VALUE { get; set; }
        
        /// <summary>
        /// 事件名称
        /// </summary>
        public string EVENT_NAME { get; set; }
        
        /// <summary>
        /// 事件时间
        /// </summary>
        public DateTime? EVENT_TIME { get; set; }

        /// <summary>
        /// 标志para在recipe中位置
        /// </summary>
        public string PARA_INDEX { get; set; }
        
        /// <summary>
        /// 主程序编号
        /// </summary>
        [Key]
        public string MAIN_RECIPE_ID { get; set; }
    }

    /// <summary>
    /// 
    /// </summary>
    public class RecipeGoldenBodyParaPrevious : RecipeGoldenBodyPara
    {
        /// <summary>
        /// 
        /// </summary>
        public string PRE_PARA_VALUE { get; set; }
    }

    /// <summary>
    /// Fab Recipe 参数履历表
    /// </summary>
    [Serializable]
    [DataBase("EAP")]
    [TableName("RECIPE_GOLDEN_BODY_PARA_HIST")]
    public class RecipeGoldenBodyParaHist
    {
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
        /// 参数编号
        /// </summary>
        [Key]
        public string PARA_ID { get; set; }

        /// <summary>
        /// CCODE_PARA_INDEX
        /// </summary>
        [Key]
        public string CCODE { get; set; }
        
        /// <summary>
        /// 参数名
        /// </summary>
        public string PARA_NAME { get; set; }

        /// <summary>
        /// SECS数据类型
        /// </summary>
        public string PARA_TYPE { get; set; }
        
        /// <summary>
        /// 单位
        /// </summary>
        public string PARA_UNITS { get; set; }
        
        /// <summary>
        /// 参数值
        /// </summary>
        public string PARA_VALUE { get; set; }

        /// <summary>
        /// defined at EES_ENUMDEF
        /// </summary>
        public string EVENT_NAME { get; set; }
        
        /// <summary>
        /// 事件时间
        /// </summary>
        public DateTime? EVENT_TIME { get; set; }

        /// <summary>
        /// 标志para在recipe中位置
        /// </summary>
        [Key]
        public string PARA_INDEX { get; set; }

        /// <summary>
        /// Recipe Version：上传新本版自动升版
        /// </summary>
        [Key]
        public string RECIPE_VER { get; set; }

        /// <summary>
        /// 时间戳 yyyyMMddHHmmssffffff(20位)
        /// </summary>
        [Key]
        public string TIME_KEY { get; set; }
        
        /// <summary>
        /// 主程序编号
        /// </summary>
        [Key]
        public string MAIN_RECIPE_ID { get; set; }
    }
}
