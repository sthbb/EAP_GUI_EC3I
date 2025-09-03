using TNT.Engine.Entity; 

namespace Nebula.EAP.EC3I.WebApi.Models
{
    /// <summary>
    /// 拒料代码维护
    /// </summary>
    [DataBase("EAP")]
    [TableName("STRIP_DEFECT_CODE")]
    public class StripDefectCode
    {
        /// <summary>
        /// 
        /// </summary>
        public string GUID { get; set; }

        /// <summary>
        /// 设备型号
        /// </summary>
        [Key]
        public string MODEL_ID { get; set; }

        /// <summary>
        /// 事件名称
        /// </summary>
        [Key]
        public string EVENT_NAME { get; set; }

        /// <summary>
        /// 2D code
        /// </summary>
        [Key] 
        public string DEFECT_CODE { get; set; }
        
        /// <summary>
        /// gem code
        /// </summary>
        public string GEM_DEFECT_CODE { get; set; }
        
        /// <summary>
        /// 
        /// </summary>
        public string PRE_DEFECT_CODE { get; set; }
        
        /// <summary>
        /// code描述
        /// </summary>
        public string CODE_NAME { get; set; }
        
        /// <summary>
        /// 工单line类型
        /// </summary>
        public string LOT_ORDER_LINE { get; set; }
        
        /// <summary>
        /// 
        /// </summary>
        public string REWORK_FLAG { get; set; }
        
        /// <summary>
        /// 
        /// </summary>
        public string MULTI_MIX_FLAG { get; set; }
        
        /// <summary>
        /// 当前工步
        /// </summary>
        public string CURR_PASS { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        public string REMARK { get; set; }

        /// <summary>
        /// 
        /// </summary>
        [NoField]
        public int? TOTAL { get; set; }
    }
}
