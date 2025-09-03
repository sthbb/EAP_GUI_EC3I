using System;
using TNT.Engine.Entity; 

namespace Nebula.EAP.EC3I.WebApi.Models
{
    /// <summary>
    /// 
    /// </summary>
    [DataBase("EAP")]
    [TableName("STRIP_DEFECTCODE_MAP")]
    public class StripDefectCodeMap
    {
        /// <summary>
        /// 唯一标识符
        /// </summary>
        [Key]
        [DefaultValue(DefaultValue.AutoGuid)]
        public string GUID { get; set; }

        /// <summary>
        /// 时间关键字
        /// </summary>
        public string TIME_KEY { get; set; }
        
        /// <summary>
        /// 
        /// </summary>
        public string STRIP_ID { get; set; }
        
        /// <summary>
        /// 
        /// </summary>
        public string LOT_ID { get; set; }
        
        /// <summary>
        /// 
        /// </summary>
        public string EQP_ID { get; set; }
        
        /// <summary>
        /// 
        /// </summary>
        public string CURR_PASS_NAME { get; set; }
        
        /// <summary>
        /// 
        /// </summary>
        public string CELL_DEFECTCODE { get; set; }
        
        /// <summary>
        /// 
        /// </summary>
        public string EVENT_USER { get; set; }
        
        /// <summary>
        /// 
        /// </summary>
        public string EVENT_NAME { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public DateTime? EVENT_TIME { get; set; }
    }
}
