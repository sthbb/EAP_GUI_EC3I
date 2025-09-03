using System;
using TNT.Engine.Entity;

namespace Nebula.EAP.EC3I.WebApi.Models
{
    /// <summary>
    /// 
    /// </summary>
    [DataBase("EAP")]
    [TableName("BIN_COLOR_WAFER")]
    public class BinColorWafer
    {
        /// <summary>
        /// 
        /// </summary>
        [Key]
        public string CUST_ID { get; set; }

        /// <summary>
        /// 
        /// </summary>
        [Key]
        public string WAFER_ID { get; set; }

        /// <summary>
        /// 
        /// </summary>
        [Key]
        public string WAFER_VERSION { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string ROULE_ID { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string EVENT_NAME { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public DateTime? EVENT_TIME { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string EVENT_USER { get; set; }
    }
}
