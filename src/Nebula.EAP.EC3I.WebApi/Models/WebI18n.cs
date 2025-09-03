using System;
using TNT.Engine.Entity;

namespace Nebula.EAP.EC3I.WebApi.Models
{
   /// <summary>
   /// 多语言
   /// </summary>
    [DataBase("EAP")]
    [TableName("WEB_I18N")]
    public class WebI18n
    {
        /// <summary>
        /// key
        /// </summary>
        [Key]
        public string KEY { get; set; }
        /// <summary>
        /// 中文
        /// </summary>
        public string CN { get; set; }
        /// <summary>
        /// 英文
        /// </summary>
        public string EN { get; set; }
        /// <summary>
        /// 韩文
        /// </summary>
        public string KO { get; set; }
        /// <summary>
        /// 繁体中文
        /// </summary>
        public string TW { get; set; }
        /// <summary>
        /// 日语
        /// </summary>
        public string JP { get; set; }
        /// <summary>
        /// 备注
        /// </summary>
        public string REMARKS { get; set; }
        /// <summary>
        /// 更新人员
        /// </summary>
        public string UPDATE_BY { get; set; }
        /// <summary>
        /// 更新时间
        /// </summary>
        public DateTime? UPDATE_DATE { get; set; }
        /// <summary>
        /// 事件
        /// </summary>
        public string EVENT { get; set; }

    }
}
