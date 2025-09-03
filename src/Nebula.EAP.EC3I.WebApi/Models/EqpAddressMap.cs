using TNT.Engine.Entity;

namespace Nebula.EAP.EC3I.WebApi.Models
{
    /// <summary>
    /// 
    /// </summary>
    [DataBase("EAP")]
    [TableName("EQP_ADDRESS_MAP")]
    public class EqpAddressMap
    {
        /// <summary>
        /// 设备型号
        /// </summary>
        [Key]
        public string MODEL_ID { get; set; } // = string.Empty
        /// <summary>
        /// 设备编号
        /// </summary>
        [Key]
        public string EQP_ID { get; set; } // = string.Empty
        /// <summary>
        /// 
        /// </summary>
        [Key]
        public string ITEM_ID { get; set; }// = string.Empty
        /// <summary>
        /// 
        /// </summary>
        public string PLC_MODEL { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string MEMORY_TYPE { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string MEMORY_ADD { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string VAL_TYPE { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string VAL_SIZE { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string VAL_SIZE_UNIT { get; set; }
    }
}
