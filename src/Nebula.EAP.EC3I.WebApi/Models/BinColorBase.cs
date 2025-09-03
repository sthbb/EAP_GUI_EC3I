using System;
using TNT.Engine.Entity;
using static Nebula.EAP.EC3I.WebApi.Models.CommonConst;

namespace Nebula.EAP.EC3I.WebApi.Models
{
    /// <summary>
    /// 
    /// </summary>
    [DataBase("EAP")]
    [TableName("BIN_COLOR_BASE")]
    public class BinColorBase
    {
        /// <summary>
        /// 
        /// </summary>
        [Key]
        public string ROULE_ID { get; set; }

        /// <summary>
        /// 
        /// </summary>
        [Key]
        public string CUST_ID { get; set; }

        /// <summary>
        /// 
        /// </summary>
        [Key]
        public string CODE_TYPE { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string BIN_CODE { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string BIN_COLOR { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string CODE_DESC { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string IS_DEFAULT { get; set; }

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
