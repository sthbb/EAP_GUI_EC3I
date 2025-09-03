using System;
using TNT.Engine.Entity;

namespace Nebula.EAP.EC3I.WebApi.Models
{
    /// <summary>
    /// 枚举表
    /// </summary>
    [DataBase("EAP")]
    [TableName("EAP_ENUMDEF")]
    public class EapEnumdef
    {
        /// <summary>
        /// 枚举编号
        /// </summary>
        [Key]
        public string ENUM_ID { get; set; }
        /// <summary>
        /// 枚举值
        /// </summary>
        [Key]
        public string ENUM_VAL { get; set; }
        /// <summary>
        /// 枚举值描述
        /// </summary>
        public string ENUM_VAL_DESC { get; set; }
        /// <summary>
        /// 默认标记
        /// </summary>
        public string DEFAULT_FLAG { get; set; }
        /// <summary>
        /// 颜色
        /// </summary>
        public string DISPLAY_COLOR { get; set; }
        /// <summary>
        /// 父枚举
        /// </summary>
        public string SUPER { get; set; }
        /// <summary>
        /// 顺序
        /// </summary>
        public string SEQ { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string ACTION_STR { get; set; }
        

    }
    /// <summary>
    /// 用于接收从EAP_ENUMDEF表中  DEFAULT_FLAG字段为COLOR的数据（用在Strip追溯页面）
    /// </summary>
    public class StripColorMap
    {
        /// <summary>
        /// 枚举编号
        /// </summary>
        public string ENUM_ID { get; set; }
        /// <summary>
        /// 设备编号
        /// </summary>
        public string EQP_ID { get; set; }
        /// <summary>
        /// 枚举值
        /// </summary>
        public string ENUM_VAL { get; set; }
        /// <summary>
        /// 枚举值描述
        /// </summary>
        public string ENUM_VAL_DESC { get; set; }
        /// <summary>
        /// 颜色
        /// </summary>
        public string DISPLAY_COLOR { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string ACTION_STR { get; set; }
    }
}