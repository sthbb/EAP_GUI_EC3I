using System;

namespace Nebula.EAP.EC3I.WebApi.Models._ViewEntities
{
    /// <summary>
    /// 
    /// </summary>
    public class DieTraceSearchEntityV
    {
        /// <summary>
        /// Die编号
        /// </summary>
        public string DIE_ID { get; set; }
        /// <summary>
        /// 基板编号
        /// </summary>
        public string STRIP_ID { get; set; }
        /// <summary>
        /// 来料基板编号
        /// </summary>
        public string SUBSTRATE_ID { get; set; }
        /// <summary>
        /// MK机台编号
        /// </summary>
        public string MK_EQP_ID { get; set; }
        /// <summary>
        /// 批次编号
        /// </summary>
        public string LOT_ID { get; set; }
        /// <summary>
        /// SMT机台编号
        /// </summary>
        public string SMT_EQP_ID { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string CP_LOT { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string CP_TYPE { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string WAFER_TYPE { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string WAFER_LOT { get; set; }
        /// <summary>
        /// Wafer编号
        /// </summary>
        public string WAFER_ID { get; set; }
        /// <summary>
        /// DB机台
        /// </summary>
        public string DB_EQP_ID { get; set; }
        /// <summary>
        /// DB当前工步
        /// </summary>
        public string DB_CURR_PASS { get; set; }
        /// <summary>
        /// DB总工步
        /// </summary>
        public string DB_TOTAL_PASS { get; set; }
        /// <summary>
        /// 基板块
        /// </summary>
        public string STRIP_BLOCK { get; set; }
        /// <summary>
        /// 转移记录
        /// </summary>
        public string TRANSFER_LIST { get; set; }
        /// <summary>
        /// 行
        /// </summary>
        public  int? ROWS { get; set; }
        /// <summary>
        /// 列
        /// </summary>
        public int? COLUMNS { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string CURR_PASS { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string TOTAL_PASS { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string STRIP_X { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string STRIP_Y { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string WAFER_X { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string WAFER_Y { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public DateTime? EVENT_TIME { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public int? ROWS_WAFER{ get; set; }
        /// <summary>
        /// 
        /// </summary>
        public int? COLUMNS_WAFER{ get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string FNLOC { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string MODEL_ID { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string MAP_WAFER { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string MAP_STRIP { get; set; }
    }
}