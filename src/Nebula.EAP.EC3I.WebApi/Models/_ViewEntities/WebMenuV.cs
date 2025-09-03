using System;

namespace Nebula.EAP.EC3I.WebApi.Models._ViewEntities
{
    /// <summary>
    /// 
    /// </summary>
    public class WebMenuV
    {
        /// <summary>
        /// 菜单编号
        /// </summary>
        public int MENU_ID { get; set; }

        /// <summary>
        /// 父级菜单ID
        /// </summary>
        public int PARENT_ID { get; set; }

        /// <summary>
        /// 类型，API或MENU
        /// </summary>
        public string VIEW_TYPE { get; set; }

        /// <summary>
        /// 菜单显示名称
        /// </summary>
        public string NAME { get; set; }
        /// <summary>
        /// 路由链接
        /// 当VIEW_TYPE是API时， 此项为Control
        /// </summary>
        public string URL { get; set; }

        /// <summary>
        /// 视图链接
        /// 当VIEW_TYPE是API时， 此项为ACTION
        /// </summary>
        public string VIEW_URL { get; set; }

        /// <summary>
        /// 图标
        /// </summary>
        public string ICON { get; set; }

        /// <summary>
        /// 菜单序号
        /// </summary>
        public int INDEX { get; set; }

        /// <summary>
        /// 是否显示页面，不显示的页面即使有权限查看也将不显示
        /// </summary>
        public bool IS_SHOW { get; set; }
        /// <summary>
        /// 备注
        /// </summary>
        public string REMARKS { get; set; }

        /// <summary>
        /// 国际化Key
        /// </summary>
        public string I18N_KEY { get; set; }

        /// <summary>
        /// 菜单分类
        /// </summary>
        public string MENU_TYPE { get; set; }

        /// <summary>
        /// winform路径
        /// </summary>
        public string FORM_NAME { get; set; }

        /// <summary>
        /// 显示转换
        /// </summary>
        /// <param name="menu"></param>
        public static explicit operator WebMenuV(WebMenu menu)
        {
            return new WebMenuV
            {
                MENU_ID = menu.MENU_ID,
                PARENT_ID = menu.PARENT_ID,
                VIEW_TYPE = menu.VIEW_TYPE,
                NAME = menu.NAME,
                URL = menu.URL,
                VIEW_URL = menu.VIEW_URL,
                ICON = menu.ICON,
                INDEX = menu.INDEX,
                IS_SHOW = menu.IS_SHOW.Equals("1"),
                REMARKS = menu.REMARKS,
                I18N_KEY = menu.I18N_KEY,
                MENU_TYPE = menu.MENU_TYPE,
                FORM_NAME = menu.FORM_NAME
            };
        }
    }
}
