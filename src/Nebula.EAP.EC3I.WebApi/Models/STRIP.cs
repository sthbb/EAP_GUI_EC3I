using System;
using System.Collections.Generic;
using TNT.Engine.Entity;

namespace Nebula.EAP.EC3I.WebApi.Models
{
    /// <summary>
    /// 
    /// </summary>
    [DataBase("EAP")]
    [TableName("STRIP")]
    public class Strip
    {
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
        /// X_OUT数量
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
        public string PLASMA_COUNT { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string FILE_NAME { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string MOVEOUT_MHZ_FLAG { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public long? CURR_STRIPOUT_COUNT { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public long? PLASMA_COUNT_FC { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public long? PLASMA_COUNT_WB { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string WORK_STATION { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public int? WASH_COUNT_SMT { get; set; }
        /// <summary>
        /// /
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
        /// 
        /// </summary>
        public int? IN_DUMMY_QTY { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string DEVICE_NAME { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string DIE_PART { get; set; }

        /// <summary>
        /// 设备型号
        /// </summary>
        [NoField]
        public virtual string MODEL_ID { get; set; }
        /// <summary>
        /// 设备工站
        /// </summary>
        [NoField]
        public virtual string EQP_TYPE { get; set; }
        /// <summary>
        /// 
        /// </summary>
        [NoField]
        public virtual string CURR_SITE { get; set; }
        /// <summary>
        /// 
        /// </summary>
        [NoField]
        public virtual string LOT_ORDER_LINE { get; set; }
        /// <summary>
        /// 
        /// </summary>
        [NoField]
        public virtual int? TOTAL { get; set; }
        /// <summary>
        /// 
        /// </summary>
        [NoField]
        public virtual int? REAYD_QTY { get; set; } //待料Code数量
        /// <summary>
        /// 
        /// </summary>
        [NoField]
        public virtual int? NODIE_QTY { get; set; }
        /// <summary>
        /// 
        /// </summary>
        [NoField]
        public virtual string TIME_KEY { get; set; }
        /// <summary>
        /// 
        /// </summary>
        [NoField]
        public virtual string MES_STATE { get; set; }
        /// <summary>
        /// 
        /// </summary>
        [NoField]
        public virtual bool IS_MULTI_MIX { get; set; }
    }
    /// <summary>
    /// 该类用于接收strip生成页面的MK文件生成并上传功能的传过来的数据
    /// </summary>
    public class StripMapFileUpload
    {
        /// <summary>
        /// stripMap 数据列表
        /// </summary>
        public List<StripMap> stripMap { get; set; }
        /// <summary>
        /// MK类型
        /// </summary>
        public string MKType { get; set; }
    }
}