using System.Collections.Generic;

namespace Nebula.EAP.EC3I.WebApi.Models._ViewEntities
{
    /// <summary>
    /// 
    /// </summary>
    public class StripPageV
    {
        /// <summary>
        /// 基板编号
        /// </summary>
        public  string STRIP_ID { get; set; }
        /// <summary>
        /// 批次编号
        /// </summary>
        public string LOT_ID { get; set; }
        /// <summary>
        /// 设备编号
        /// </summary>
        public string EQP_ID { get; set; }
        /// <summary>
        /// 开始时间
        /// </summary>
        public string EVENT_TIME_START { get; set; }
        /// <summary>
        /// 结束时间
        /// </summary>
        public  string EVENT_TIME_END { get; set; }
        /// <summary>
        /// 设备工站
        /// </summary>
        public string EQP_TYPE { get; set; }
        /// <summary>
        /// 设备型号
        /// </summary>
        public string MODEL_ID { get; set; }
        /// <summary>
        /// 起始页
        /// </summary>
        public  int START { get; set; }
        /// <summary>
        /// 页面大小
        /// </summary>
        public int PAGE_SIZE { get; set; }
        /// <summary>
        /// 当前工步
        /// </summary>
        public string CURR_PASS { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string EVENT_NAME { get; set; }
        /// <summary>
        /// 总工步
        /// </summary>
        public string TOTAL_PASS { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string LOT_ORDERLINE { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string EVENT_USER { get; set; }
        /// <summary>
        /// 基板块状态集合
        /// </summary>
        public string CELL_GRADES { get; set; }
        /// <summary>
        /// 好品编码
        /// </summary>
        public string GOODCODE { get; set; }
        /// <summary>
        /// 待料编码
        /// </summary>
        public string DUMMYCODE { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public int CURR_PAGE { get; set; }
        /// <summary>
        /// 来料文件
        /// </summary>
        public string FILE_NAME { get; set; }
        /// <summary>
        /// 上一站的CellGrades
        /// </summary>
        public string CELL_GRADES_LAST { get; set; }
        /// <summary>
        /// LASER生成的CellGrades
        /// </summary>
        public string CELL_GRADES_LASER { get; set; }

    }
}