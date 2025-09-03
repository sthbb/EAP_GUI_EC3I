using TNT.Engine.Entity;

namespace Nebula.EAP.EC3I.WebApi.Models
{
    /// <summary>
    /// 
    /// </summary>
    [DataBase("EAP")]
    [TableName("STRIP_DEFECTCODE_COLOR")]
    public class StripDefectCodeColor
    {
        /// <summary>
        /// 
        /// </summary>
        [Key]
        public string GUID { get; set; }
        /// <summary>
        /// 设备型号
        /// </summary>
        [Key]
        public string MODEL_ID { get; set; }
        /// <summary>
        /// 
        /// </summary>
        [Key]
        public string DEFECTCODE { get; set; }
        /// <summary>
        /// 
        /// </summary>
        [Key]
        public string DEFECTCODE_DESC { get; set; }
        /// <summary>
        /// 当前工步
        /// </summary>
        public string CURR_PASS { get; set; }
        /// <summary>
        /// 总工步
        /// </summary>
        public string TOTAL_PASS { get; set; }
        /// <summary>
        /// 对应的颜色
        /// </summary>
        public string DISPLAY_COLOR { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string LOT_ORDER_LINE { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string MULTI_MIX_FLAG { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string MULTI_FLAG { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string IS_TOTAL_PASS { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string IS_MODIFYCODE { get; set; }
       
    }
}
