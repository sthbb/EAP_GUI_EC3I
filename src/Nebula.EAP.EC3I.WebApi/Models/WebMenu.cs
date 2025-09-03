using System;
using TNT.Engine.Entity;

namespace Nebula.EAP.EC3I.WebApi.Models
{
    /// <summary>
    /// 菜单
    /// </summary>
    [DataBase("EAP")]
    [TableName("WEB_MENU")]
    public class WebMenu
    {
        /// <summary>
        /// 菜单ID
        /// </summary>
        [Key]
        [DefaultValue(DefaultValue.Autoincrement)]
        public Int32 MENU_ID { get; set; }
        /// <summary>
        /// 父级菜单ID
        /// </summary>
        public Int32 PARENT_ID { get; set; }
        /// <summary>
        /// 类型，API或MENU
        /// </summary>
        public String VIEW_TYPE { get; set; }
        /// <summary>
        /// 菜单显示名称
        /// </summary>
        public String NAME { get; set; }
        /// <summary>
        /// 路由链接
        /// 当VIEW_TYPE是API时， 此项为Control
        /// </summary>
        public String URL { get; set; }
        /// <summary>
        /// 视图链接
        /// 当VIEW_TYPE是API时， 此项为ACTION
        /// </summary>
        public String VIEW_URL { get; set; }
        /// <summary>
        /// 图标
        /// </summary>
        public String ICON { get; set; }
        /// <summary>
        /// 修改者
        /// </summary>
        public String UPDATE_BY { get; set; }
        /// <summary>
        /// 更新时间
        /// </summary>
        public DateTime UPDATE_DATE { get; set; }
        /// <summary>
        /// 菜单序号
        /// </summary>
        public Int32 INDEX { get; set; }
        /// <summary>
        /// 是否显示页面，不显示的页面即使有权限查看也将不显示
        /// </summary>
        public string IS_SHOW { get; set; }
        /// <summary>
        /// 备注
        /// </summary>
        public String REMARKS { get; set; }

        /// <summary>
        /// 国际化Key
        /// </summary>
        public String I18N_KEY { get; set; }
        /// <summary>
        /// 菜单分类
        /// </summary>
        public String MENU_TYPE { get; set; }

        /// <summary>
        /// winform路径
        /// </summary>
        public string FORM_NAME { get; set; }

    }
}
