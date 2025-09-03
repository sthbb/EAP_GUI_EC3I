using System;
using TNT.Engine.Entity;

namespace Nebula.EAP.EC3I.WebApi.Models
{
    /// <summary>
    /// 基板履历
    /// </summary>
    [DataBase("EAP")]
    [TableName("STRIP_HIST")]
    public class StripHist
    {
        /// <summary>
        /// 
        /// </summary>
        [Key]
        public string GUID { get; set; }
        /// <summary>
        /// 
        /// </summary>
        [Key]
        public string TIME_KEY { get; set; }
        /// <summary>
        /// 基板编号
        /// </summary>
        [Key]
        public string STRIP_ID { get; set; }
        /// <summary>
        /// 批次编号
        /// </summary>
        public string LOT_ID { get; set; }
        /// <summary>
        /// 设备编号
        /// </summary>
        public string EQP_ID { get; set; }
        /// <summary>
        /// 好品数量
        /// </summary>
        public long? GOOD_QTY { get; set; }
        /// <summary>
        /// 坏品数量
        /// </summary>
        public long? REJECT_QTY { get; set; }
        /// <summary>
        /// 待料数量
        /// </summary>
        public long? DUMMY_QTY { get; set; }
        /// <summary>
        /// X-OUT数量
        /// </summary>
        public long? X_OUT_QTY { get; set; }
        /// <summary>
        /// 当前工步
        /// </summary>
        public string CURR_PASS { get; set; }
        /// <summary>
        /// 总工步
        /// </summary>
        public string TOTAL_PASS { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string EVENT_DESC { get; set; }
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
        /// <summary>
        /// 
        /// </summary>
        public string FILE_NAME { get; set; }
        /// <summary>
        /// 配方编号
        /// </summary>
        public string RECIPE_ID { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string PLASMA_COUNT { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public int? PLASMA_COUNT_FC { get; set; }
        /// <summary>
        /// /
        /// </summary>
        public int? PLASMA_COUNT_WB { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public int? WASH_COUNT_SMT { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string SPI_FLAG { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string VENDOR_ID { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public int? IN_REJECT_QTY { get; set; }
        /// <summary>
        /// /
        /// </summary>
        public string IN_DUMMY_QTY { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string DEVICE_NAME { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string DIE_PART { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public int? CURR_GOOD_QTY { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string MOVEOUT_MHZ_FLAG { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public int? CURR_STRIPOUT_COUNT { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string WORK_STATION { get; set; }
        /// <summary>
        /// 
        /// </summary>
        [NoField]
        public virtual int? TOTAL { get; set; }
        /// <summary>
        /// 
        /// </summary>
        [NoField]
        public virtual string RESULT { get; set; }

    }
}