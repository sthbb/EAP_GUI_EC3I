using System;
using TNT.Engine.Entity;

namespace Nebula.EAP.EC3I.WebApi.Models
{
    /// <summary>
    /// 用户菜单表
    /// </summary>
    [DataBase("EAP")]
    [TableName("WEB_MENU_USER")]
    public class WebMenuUser
    {
        /// <summary>
        /// 菜单编号
        /// </summary>
        [Key]
        public Int32 MENU_ID { get; set; }
        /// <summary>
        /// 用户
        /// </summary>
        [Key]
        public String USER_ID { get; set; }

        /// <summary>
        /// 更新时间
        /// </summary>
        public DateTime UPDATE_DATE { get; set; }

        /// <summary>
        /// 修改者
        /// </summary>
        public String UPDATE_BY { get; set; }
    }
}
