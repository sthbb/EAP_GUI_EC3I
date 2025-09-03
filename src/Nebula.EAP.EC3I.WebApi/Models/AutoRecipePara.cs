using System;
using TNT.Engine.Entity;

namespace Nebula.EAP.EC3I.WebApi.Models
{
    /// <summary>
    /// PPC参数校验(暂时没有用到)
    /// </summary>
    [DataBase("EAP")]
    [TableName("AUTO_RECIPE_PARA")]
    public class AutoRecipePara
    {
        /// <summary>
        /// 设备型号
        /// </summary>
        [Key]
        public string MODEL_ID { get; set; }
        
        /// <summary>
        /// 参数编号
        /// </summary>
        [Key]
        public string PARA_ID { get; set; }
        
        /// <summary>
        /// 参数排序
        /// </summary>
        [Key]
        public string PARA_SORT { get; set; }
        
        /// <summary>
        /// 参数模式
        /// </summary>
        public string PARA_MODE { get; set; }
        
        /// <summary>
        /// 参数下限
        /// </summary>
        public string LOWER_LIMIT { get; set; }
        
        /// <summary>
        /// 参数上线
        /// </summary>
        public string UPPER_LIMIT { get; set; }

        /// <summary>
        /// UV Y/N
        /// </summary>
        public string PARA1 { get; set; }

        /// <summary>
        /// GaAs Y/N
        /// </summary>
        public string PARA2 { get; set; }

        /// <summary>
        /// 芯片短边（≤2）
        /// </summary>
        public string PARA3 { get; set; }

        /// <summary>
        /// 厚度
        /// </summary>
        public string PARA4 { get; set; }

        /// <summary>
        /// FILM/Epoxy/ASP-295
        /// </summary>
        public string PARA5 { get; set; }

        /// <summary>
        /// 平面（P）/堆叠（D）/外延（O）
        /// </summary>
        public string PARA6 { get; set; }

        /// <summary>
        /// 面积S（需计算）
        /// </summary>
        public string PARA7 { get; set; }

        /// <summary>
        /// 点胶头（Write/Print）
        /// </summary>
        public string PARA8 { get; set; }

        /// <summary>
        /// 事件时间
        /// </summary>
        public DateTime? EVENT_TIME { get; set; } 

    }
}
