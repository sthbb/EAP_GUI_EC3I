using System;
using TNT.Engine.Entity;

namespace Nebula.EAP.EC3I.WebApi.Models
{
    /// <summary>
    /// 所有版本程序
    /// </summary>
    [Serializable]
    [DataBase("EAP")]
    [TableName("RECIPE_DRAFT")]
    public class RecipeDraft
    {
        /// <summary>
        /// 配方编号
        /// </summary>
        [Key]
        public string RECIPE_ID { get; set; }

        /// <summary>
        /// 设备编号-LINE_ID/EQP_ID/UNIT_ID
        /// </summary>
        [Key]
        public string EQP_ID { get; set; }

        /// <summary>
        /// 设备型号-EQP MODEL ID
        /// </summary>
        [Key]
        public string MODEL_ID { get; set; }

        /// <summary>
        /// 产品类型(P/E)
        /// </summary>
        [Key]
        public string PROD_TYPE { get; set; }

        /// <summary>
        /// 配方版本
        /// </summary>
        [Key]
        public string RECIPE_VER { get; set; }

        /// <summary>
        /// 产品编码
        /// </summary>
        public string PROD_ID { get; set; }

        /// <summary>
        /// 包装编码
        /// </summary>
        public string PROC_PKG_ID { get; set; }

        /// <summary>
        /// 上传设备
        /// </summary>
        public string UPLOAD_EQP_ID { get; set; }

        /// <summary>
        /// 配方数据
        /// </summary>
        public byte[] RECIPE_DATA { get; set; }
        
        /// <summary>
        /// 配方状态
        /// </summary>
        public string RECIPE_STATE { get; set; }
        
        /// <summary>
        /// 备注
        /// </summary>
        public string REMARK { get; set; }
        
        /// <summary>
        /// 更新人员
        /// </summary>
        public string UPDATE_USER { get; set; }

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
        /// byOff审核人员
        /// </summary>
        public string BYOFF_APPROVE_USER { get; set; }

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
        /// byOff审核时间
        /// </summary>
        public DateTime? BYOFF_APPROVE_TIME { get; set; }

        /// <summary>
        /// 一级审核时间
        /// </summary>
        public DateTime? F_APPROVE_TIME { get; set; }

        /// <summary>
        /// 二级审核时间
        /// </summary>
        public DateTime? S_APPROVE_TIME { get; set; }

        /// <summary>
        /// 三级审核时间
        /// </summary>
        public DateTime? T_APPROVE_TIME { get; set; }

        /// <summary>
        /// 更新时间
        /// </summary>
        public DateTime? UPDATE_TIME { get; set; }
        
        /// <summary>
        /// 子配方
        /// </summary>
        public string SUB_RECIPES { get; set; }

        /// <summary>
        /// 上级程序编号
        /// </summary>
        public string UPPER_RECIPE_ID { get; set; }

        /// <summary>
        /// 主程序编号
        /// </summary>
        public string MAIN_RECIPE_ID { get; set; }
        
        /// <summary>
        /// 腔体编号
        /// </summary>
        public string CHAMBER_ID { get; set; }

        /// <summary>
        /// 是否按次序
        /// </summary>
        public string IS_SEQUENCE { get; set; }

        /// <summary>
        /// LOGICAL编号
        /// </summary>
        public string LOGICAL_ID { get; set; }

        /// <summary>
        /// PHYSICAL编号
        /// </summary>
        public string PHYSICAL_ID { get; set; }

        /// <summary>
        /// chamber排序
        /// </summary>
        public string SEQUENCE { get; set; }

        /// <summary>
        /// 优先级
        /// </summary>
        public int PRIORITY { get; set; }

        /// <summary>
        /// BPM流程实例id
        /// </summary>
        public virtual string BPM_PROC_ID { get; set; }

        //public virtual string NEW_RECIPE_STATE  
        //public virtual string EVENT_NAME  
        //public virtual int RNUM 
    }
}