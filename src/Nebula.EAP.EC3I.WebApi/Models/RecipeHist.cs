using System;
using TNT.Engine.Entity;

namespace Nebula.EAP.EC3I.WebApi.Models
{
    /// <summary>
    /// 程序履历表
    /// </summary>
    [Serializable]
    [DataBase("EAP")]
    [TableName("RECIPE_HIST")]
    public class RecipeHist
    {
        /// <summary>
        /// SYS_GUID()
        /// </summary>
        [Key]
        public virtual string GUID { get; set; }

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
        /// 设备型号
        /// </summary>
        [Key]
        public virtual string MODEL_ID { get; set; }
        
        /// <summary>
        /// 产品类型
        /// </summary>
        [Key]
        public virtual string PROD_TYPE { get; set; }
        
        /// <summary>
        /// 配方版本
        /// </summary>
        [Key]
        public virtual string RECIPE_VER { get; set; }
        
        /// <summary>
        /// 产品编号
        /// </summary>
        public virtual string PROD_ID { get; set; }
        
        /// <summary>
        /// 包装编号
        /// </summary>
        public virtual string PROC_PKG_ID { get; set; }
        
        /// <summary>
        /// 上传设备编号
        /// </summary>
        public virtual string UPLOAD_EQP_ID { get; set; }
        
        /// <summary>
        /// 配方数据
        /// </summary>
        public virtual byte[] RECIPE_DATA { get; set; }        
        
        /// <summary>
        /// 配方状态
        /// </summary>
        public virtual string RECIPE_STATE { get; set; }
        
        /// <summary>
        /// 更新人员
        /// </summary>
        public virtual string UPDATE_USER { get; set; }
        
        /// <summary>
        /// 事件名称
        /// </summary>
        public virtual string EVENT_NAME { get; set; }

        /// <summary>
        /// 事件时间
        /// </summary>
        public virtual DateTime? EVENT_TIME { get; set; } // DateTime.Now
        
        /// <summary>
        /// 事件描述
        /// </summary>
        public virtual string EVENT_DESC { get; set; }
        
        /// <summary>
        /// 客户编号
        /// </summary>
        public virtual string CUST_ID { get; set; }
        
        /// <summary>
        /// 优先级
        /// </summary>
        public virtual int PRIORITY { get; set; }

        /// <summary>
        /// 是否按次序
        /// </summary>
        public virtual string IS_SEQUENCE { get; set; }
        
        /// <summary>
        /// 腔体编号
        /// </summary>
        public virtual string CHAMBER_ID { get; set; }
        
        /// <summary>
        /// 主程序编号
        /// </summary>
        public virtual string MAIN_RECIPE_ID { get; set; }

        /// <summary>
        /// 上级配方编号
        /// </summary>
        public virtual string UPPER_RECIPE_ID { get; set; }

        /// <summary>
        /// chamber顺序
        /// </summary>
        public virtual string SEQUENCE { get; set; }

        /// <summary>
        /// PHYSICAL编号
        /// </summary>
        public virtual string PHYSICAL_ID { get; set; }

        /// <summary>
        /// LOGICAL编号
        /// </summary>
        public virtual string LOGICAL_ID { get; set; }

        /// <summary>
        /// 查询记录总数
        /// </summary>
        [NoField]
        public virtual int TOTAL { get; set; }
    }
}