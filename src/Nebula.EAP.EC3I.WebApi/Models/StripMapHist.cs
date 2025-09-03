using System;
using TNT.Engine.Entity;

namespace Nebula.EAP.EC3I.WebApi.Models
{
    /// <summary>
    /// 
    /// </summary>
    [DataBase("EAP")]
    [TableName("STRIP_MAP_HIST")]
    public class StripMapHist
    {
        /// <summary>
        /// 
        /// </summary>
        [Key]
        public string GUID { get; set; }
        /// <summary>
        /// 时间关键字
        /// </summary>
        [Key]
        public string TIME_KEY { get; set; }
        /// <summary>
        /// 基板编号
        /// </summary>
        [Key]
        public string STRIP_ID { get; set; }
        /// <summary>
        /// 设备编号
        /// </summary>
        public string EQP_ID { get; set; }
        /// <summary>
        /// 原始坐标
        /// </summary>
        public string ORIG_LOCATION { get; set; }
        /// <summary>
        /// 行
        /// </summary>
        public long ROWS { get; set; }
        /// <summary>
        /// 列
        /// </summary>
        public long COLUMNS { get; set; }
        /// <summary>
        /// 块
        /// </summary>
        public long BLOCK { get; set; }
        /// <summary>
        /// 基板块状态计划
        /// </summary>
        public string CELL_STATES { get; set; }
        /// <summary>
        /// 基板块状态计划
        /// </summary>
        public string CELL_GRADES { get; set; }
        /// <summary>
        /// 来料文件
        /// </summary>
        public string FILE_NAME { get; set; }
        /// <summary>
        /// 触发事件的人员
        /// </summary>
        public string EVENT_USER { get; set; }
        /// <summary>
        /// 事件名称
        /// </summary>
        public string EVENT_NAME { get; set; }
        /// <summary>
        /// 事件时间
        /// </summary>
        public DateTime? EVENT_TIME { get; set; }
        /// <summary>
        /// 当前工步
        /// </summary>
        public string CURR_PASS { get; set; }
        /// <summary>
        /// 总工步
        /// </summary>
        public string TOTAL_PASS { get; set; }


        /// <summary>
        /// 好品数量
        /// </summary>
        [NoField]
        public virtual long GOOD_QTY { get; set; }
        /// <summary>
        /// 坏品数量
        /// </summary>
        [NoField]
        public virtual long REJECT_QTY { get; set; }
        /// <summary>
        /// 待料数量
        /// </summary>
        [NoField]
        public virtual long DUMMY_QTY { get; set; }
        /// <summary>
        /// X-OUT数量
        /// </summary>
        [NoField]
        public virtual long X_OUT_QTY { get; set; }
        /// <summary>
        /// 批次编号
        /// </summary>
        [NoField]
        public virtual string LOT_ID { get; set; }
        /// <summary>
        /// 
        /// </summary>
        [NoField]
        public virtual string PLASMA_COUNT { get; set; }
        /// <summary>
        /// 事件描述
        /// </summary>
        [NoField]
        public virtual string EVENT_DESC { get; set; }
    }
}