using System;
using System.Collections.Generic;

namespace Nebula.EAP.EC3I.WebApi.Models._ViewEntities
{
    /// <summary>
    /// 
    /// </summary>
    public class StripMapV
    {
        /// <summary>
        /// 基板编号
        /// </summary>
        public string STRIP_ID { get; set; }
        /// <summary>
        /// 设备编号
        /// </summary>
        public string EQP_ID { get; set; }
        /// <summary>
        /// 批次编号
        /// </summary>
        public string LOT_ID { get; set; }
        /// <summary>
        /// 行
        /// </summary>
        public long  ROWS { get; set; }
        /// <summary>
        /// 列
        /// </summary>
        public long  COLUMNS { get; set; }
        /// <summary>
        /// 块
        /// </summary>
        public long BLOCK { get; set; }
        /// <summary>
        /// 基板块状态集合
        /// </summary>
        public string CELL_GRADES { get; set; }
        /// <summary>
        /// 待料数量
        /// </summary>
        public string DUMMY_QTY { get; set; }
        /// <summary>
        /// 事件人
        /// </summary>
        public string EVENT_USER { get; set; }

        /// <summary>
        /// 批量生成的基板号列表
        /// </summary>
        public List<string> stripIdList { get; set; }
        /// <summary>
        /// 当前工步
        /// </summary>
        public virtual string CURR_PASS { get; set; }
        /// <summary>
        /// 总工步
        /// </summary>
        public virtual string TOTAL_PASS { get; set; }
        /// <summary>
        /// 事件名称
        /// </summary>
        public virtual string EVENT_NAME { get; set; }
        /// <summary>
        /// 触发事件时间
        /// </summary>
        public virtual DateTime? EVENT_TIME { get; set; }
    }
}