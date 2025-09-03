using System;
using TNT.Engine.Entity;

namespace Nebula.EAP.EC3I.WebApi.Models
{
    /// <summary>
    /// Applicable to some WB EQP-PPC
    /// </summary>
    [DataBase("EAP")]
    [TableName("RECIPE_PLATE_ALIGN_POINT_CHECK")]
    public class RecipePlateAlignPointCheck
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
        /// 设备编号
        /// </summary>
        [Key]
        public virtual string EQP_ID { get; set; }
        
        /// <summary>
        /// 
        /// </summary>
        public virtual string PLATE_ID { get; set; }
       
        /// <summary>
        /// 
        /// </summary>
        public virtual string ATTRIBUTE { get; set; }
        
        /// <summary>
        /// 
        /// </summary>
        public virtual double? GOLDEN_ALIGN_X1 { get; set; }
        
        /// <summary>
        /// 
        /// </summary>
        public virtual double? GOLDEN_ALIGN_Y1 { get; set; }
        
        /// <summary>
        /// 
        /// </summary>
        public virtual double? GOLDEN_ALIGN_X2 { get; set; }
        
        /// <summary>
        /// 
        /// </summary>
        public virtual double? GOLDEN_ALIGN_Y2 { get; set; }
        
        /// <summary>
        /// 
        /// </summary>
        public virtual double? GOLDEN_ACCUMULATE_INSTANCE_X { get; set; }
        
        /// <summary>
        /// 
        /// </summary>
        public virtual double? GOLDEN_ACCUMULATE_INSTANCE_Y { get; set; }
        
        /// <summary>
        /// 
        /// </summary>
        public virtual double? CURRENT_ALIGN_X1 { get; set; }
        
        /// <summary>
        /// 
        /// </summary>
        public virtual double? CURRENT_ALIGN_Y1 { get; set; }
        
        /// <summary>
        /// 
        /// </summary>
        public virtual double? CURRENT_ALIGN_X2 { get; set; }
        
        /// <summary>
        /// 
        /// </summary>
        public virtual double? CURRENT_ALIGN_Y2 { get; set; }
        
        /// <summary>
        /// 
        /// </summary>
        public virtual double? CURRENT_ACCUMULATE_INSTANCE_X { get; set; }
        
        /// <summary>
        /// 
        /// </summary>
        public virtual double? CURRENT_ACCUMULATE_INSTANCE_Y { get; set; }
        
        /// <summary>
        /// 事件时间
        /// </summary>
        public virtual DateTime? EVENT_TIME { get; set; }
        
        /// <summary>
        /// 配方版本
        /// </summary>
        public virtual string RECIPE_VER { get; set; }
        
        /// <summary>
        /// 事件名称
        /// </summary>
        public virtual string EVENT_NAME { get; set; }

        /// <summary>
        /// SYS_GUID()
        /// </summary>
        public virtual string GUID { get; set; } 
  
    }

}
