using System;
using TNT.Engine.Entity;

namespace Nebula.EAP.EC3I.WebApi.Models
{
    /// <summary>
    /// Fab Recipe 参数基准表(待审核状态)
    /// </summary>
    [Serializable]
    [DataBase("EAP")]
    [TableName("RECIPE_GOLDEN_BODY_PARA_DRAFT")]
    public class RecipeGoldenBodyParaDraft
    {
        /// <summary>
        /// 配方编号
        /// </summary>
        [Key]
        public string RECIPE_ID { get; set; }

        /// <summary>
        /// Recipe Version：上传新本版自动升版
        /// </summary>
        [Key]
        public string RECIPE_VER { get; set; }
        
        /// <summary>
        /// 设备编号
        /// </summary>
        [Key]
        public string EQP_ID { get; set; }

        /// <summary>
        /// CCODE_PARA_INDEX
        /// </summary>
        [Key]
        public string PARA_ID { get; set; }

        /// <summary>
        /// CCODE
        /// </summary>
        [Key]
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
        public DateTime EVENT_TIME { get; set; }
        
        /// <summary>
        /// 备注
        /// </summary>
        public string REMARK { get; set; }

        /// <summary>
        /// 一级审核描述
        /// </summary>
        public string F_APPROVE_DESC { get; set; }

        /// <summary>
        /// 二级审核描述
        /// </summary>
        public string S_APPROVE_DESC { get; set; }

        /// <summary>
        /// 三级审核描述
        /// </summary>
        public string T_APPROVE_DESC { get; set; }

        /// <summary>
        /// 一级审核用户
        /// </summary>
        public string F_APPROVE_USER { get; set; }

        /// <summary>
        /// 二级审核用户
        /// </summary>
        public string S_APPROVE_USER { get; set; }

        /// <summary>
        /// 三级审核用户
        /// </summary>
        public string T_APPROVE_USER { get; set; }

        /// <summary>
        /// 一级审核时间
        /// </summary>
        public DateTime F_APPROVE_TIME { get; set; }

        /// <summary>
        /// 二级审核时间
        /// </summary>
        public DateTime S_APPROVE_TIME { get; set; }

        /// <summary>
        /// 三级审核时间
        /// </summary>
        public DateTime T_APPROVE_TIME { get; set; }

        /// <summary>
        /// BYOFF审核时间
        /// </summary>
        public DateTime BYOFF_APPROVE_TIME { get; set; }

        /// <summary>
        /// BYOFF审核用户
        /// </summary>
        public string BYOFF_APPROVE_USER { get; set; }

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
    public class RecipeGoldenBodyParaDraftPrevious : RecipeGoldenBodyParaDraft
    {
        /// <summary>
        /// 
        /// </summary>
        public string PRE_PARA_VALUE { get; set; }
    }
}
