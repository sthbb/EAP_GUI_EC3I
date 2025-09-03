using System;
using TNT.Engine.Entity;

namespace Nebula.EAP.EC3I.WebApi.Models
{
    /// <summary>
    /// Applicable to some WB EQP-PPC
    /// </summary>
    [DataBase("EAP")]
    [TableName("RECIPE_COORDINATE_CHECK")]
    public class RecipeCoordinateCheck
    {
        /// <summary>
        /// 时间戳 yyyyMMddHHmmssffffff(20位)
        /// </summary>
        public virtual string TIME_KEY { get; set; }
        
        /// <summary>
        /// 配方编号
        /// </summary>
        public virtual string RECIPE_ID { get; set; }
        
        /// <summary>
        /// 设备编号
        /// </summary>
        public virtual string EQP_ID { get; set; }
        
        /// <summary>
        /// 
        /// </summary>
        public virtual string WIRE_ID { get; set; }
        
        /// <summary>
        /// 
        /// </summary>
        public virtual string START_POINT_ATTRIBUTE { get; set; }

        /// <summary>
        /// Golden程序
        /// </summary>
        public virtual double? GOLDEN_START_POINT_X { get; set; }

        /// <summary>
        /// 目标程序
        /// </summary>
        public virtual double? CURRENT_START_POINT_X { get; set; }

        /// <summary>
        /// 距离差
        /// </summary>
        public virtual double? START_POINT_X_OVER { get; set; }
        
        /// <summary>
        /// 
        /// </summary>
        public virtual double? GOLDEN_START_POINT_Y { get; set; }
                
        /// <summary>
        /// 
        /// </summary>
        public virtual double? CURRENT_START_POINT_Y { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public virtual double? START_POINT_Y_OVER { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public virtual string END_POINT_ATTRIBUTE { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public virtual double? GOLDEN_END_POINT_X { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public virtual double? CURRENT_END_POINT_X { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public virtual double? END_POINT_X_OVER { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public virtual double? GOLDEN_END_POINT_Y { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public virtual double? CURRENT_END_POINT_Y { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public virtual double? END_POINT_Y_OVER { get; set; }

        /// <summary>
        /// 是否通过
        /// </summary>
        public virtual string IS_PASS { get; set; }
        
        /// <summary>
        /// 事件时间
        /// </summary>
        public virtual DateTime? EVENT_TIME { get; set; }

        /// <summary>
        /// 目标程序版本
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

        //public virtual string DIE_TOLERANCE
        //public virtual string LEAD_TOLERANCE

        /// <summary>
        /// 查询记录的总数
        /// </summary>
        [NoField]
        public virtual int? TOTAL { get; set; }    
   
    }
}
