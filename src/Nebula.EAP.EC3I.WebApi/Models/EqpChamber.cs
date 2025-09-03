using System;
using TNT.Engine.Entity;

namespace Nebula.EAP.EC3I.WebApi.Models
{
    /// <summary>
    /// 腔体管理
    /// </summary>
    [Serializable]
    [DataBase("EAP")]
    [TableName("EQP_CHAMBER")]
    public class EqpChamber
    {
        /// <summary>
        /// 设备编号
        /// </summary>
        [Key]
        public virtual string EQP_ID { get; set; }
        
        /// <summary>
        /// 腔体编号
        /// </summary>
        [Key]
        public virtual string CHAMBER_ID { get; set; }
        
        /// <summary>
        /// 腔体状态
        /// </summary>
        public virtual string CHAMBER_STATE { get; set; }
        
        /// <summary>
        /// 配方编号
        /// </summary>
        public virtual string RECIPE_ID { get; set; }
        
        /// <summary>
        /// 晶圆编号
        /// </summary>
        public virtual string SUBSTRATE_ID { get; set; }
        
        /// <summary>
        /// 事件名称
        /// </summary>
        public virtual string EVENT_NAME { get; set; }
        
        /// <summary>
        /// 事件时间
        /// </summary>
        public virtual DateTime EVENT_TIME { get; set; }
        
        /// <summary>
        /// 事件用户
        /// </summary>
        public virtual string EVENT_USER { get; set; }
        
        /// <summary>
        /// 腔体名称
        /// </summary>
        public virtual string CHAMBER_NAME { get; set; }
    }

    /// <summary>
    /// 
    /// </summary>
    public class EqpChamberQueryDto
    {
        /// <summary>
        /// 设备编号
        /// </summary>
        public virtual string EQP_ID { get; set; }
        
        /// <summary>
        /// 腔体编号
        /// </summary>
        public virtual string CHAMBER_ID { get; set; }
        
        /// <summary>
        /// 腔体状态
        /// </summary>
        public virtual string CHAMBER_STATE { get; set; }
        
        /// <summary>
        /// 当前页
        /// </summary>
        public virtual int CURR_PAGE { get; set; }
                
        /// <summary>
        /// 每页显示条数
        /// </summary>
        public virtual int PAGE_SIZE { get; set; }
    }

    /// <summary>
    /// 
    /// </summary>
    public class EqpRecipeChamberQueryDto
    {
        /// <summary>
        /// 设备型号
        /// </summary>
        public virtual string MODEL_ID { get; set; }
        
        /// <summary>
        /// 设备编号
        /// </summary>
        public virtual string EQP_ID { get; set; }

        /// <summary>
        /// 产品类型(P/E)
        /// </summary>
        public virtual string PROD_TYPE { get; set; }
        
        /// <summary>
        /// 配方编号
        /// </summary>
        public virtual string RECIPE_ID { get; set; }
        
        /// <summary>
        /// 
        /// </summary>
        public virtual string CHAMBER_LIST { get; set; }
        
        /// <summary>
        /// 当前页
        /// </summary>
        public virtual int CURR_PAGE { get; set; }
        
        /// <summary>
        /// 每页显示条数
        /// </summary>
        public virtual int PAGE_SIZE { get; set; }

        /// <summary>
        /// LOGICAL编号
        /// </summary>
        public virtual string LOGICAL_ID { get; set; }

        /// <summary>
        /// PHYSICAL编号
        /// </summary>
        public virtual string PHYSICAL_ID { get; set; }
        
        /// <summary>
        /// 腔体排序
        /// </summary>
        public virtual string SEQUENCE { get; set; }
        
        /// <summary>
        /// 优先级
        /// </summary>
        public virtual string PRIORITY { get; set; }
    }

    /// <summary>
    /// 
    /// </summary>
    public class RecipeChamberSbmt : Recipe
    {
        /// <summary>
        /// 
        /// </summary>
        public virtual string[] CHAMBER_LIST { get; set; }
    }

    /// <summary>
    /// 
    /// </summary>
    public class RecipeChamberName : Recipe
    {
        /// <summary>
        /// 
        /// </summary>
        public virtual string SEQUENCE_NAME { get; set; }
    }
}
