using System;
using TNT.Engine.Entity;
namespace Nebula.EAP.EC3I.WebApi.Models
{
    /// <summary>
    /// WMC_CONVERT_HIST
    /// </summary>
    [DataBase("EAP")]
    [TableName("WMC_CONVERT_HIST")]
    public class WaferMapConvertFailed
    {
        /// <summary>
        /// 
        /// </summary>
        public string ID { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string TIME_KEY { get; set; }
        /// <summary>
        /// 
        /// </summary>
        [Key]
        public string WAFER_ID { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string CUST_ID { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string MAPFILE_ID { get; set; }
        /// <summary>
        /// 
        /// </summary>
        [Key]
        public string FAILED_PATH { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string FAILED_LINE_NO { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string FAILED_LINE { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string FAILED_REASON { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string FAILED_TIME { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string FAILED_REG_ID { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string FAILED_REG_DETAIL { get; set; }
        /// <summary>
        /// 
        /// </summary>
        [Key]
        public string FAILED_COUNT { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string FAILED_ID { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string FAILED_LEVEL { get; set; }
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
        public string EVENT_TIME { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string APP_NAME { get; set; }
        /// <summary>
        /// 
        /// </summary>
        [NoField]
        public virtual int? TOTAL { get; set; }
    }

    /// <summary>
    /// 
    /// </summary>
    public class WmcWaferId_V
    {
        /// <summary>
        /// 枚举ID
        /// </summary>
        public String ENUM_ID { get; set; }
        /// <summary>
        /// 枚举值
        /// </summary>
        public String ENUM_VAL { get; set; }
        /// <summary>
        /// 枚举序号
        /// </summary>
        public String SEQ { get; set; }

    }
    /// <summary>
    /// 
    /// </summary>
    public class WmcFailed_Query
    {

        /// <summary>
        /// 
        /// </summary>
        public string ID { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string TIME_KEY { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string WAFER_ID { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string CUST_ID { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string MAPFILE_ID { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string FAILED_PATH { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string FAILED_LINE_NO { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string FAILED_LINE { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string FAILED_REASON { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string FAILED_TIME { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string FAILED_REG_ID { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string FAILED_REG_DETAIL { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string FAILED_COUNT { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string FAILED_ID { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string FAILED_LEVEL { get; set; }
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
        public string EVENT_TIME { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string APP_NAME { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public virtual string CURR_PAGE { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public virtual string PAGE_SIZE { get; set; }
        /// <summary>
        /// 
        /// </summary>
        [NoField]
        public virtual int? TOTAL { get; set; }
    }
}
