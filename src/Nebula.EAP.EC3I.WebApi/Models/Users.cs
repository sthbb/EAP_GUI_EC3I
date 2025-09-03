using System;
using TNT.Engine.Entity;

namespace Nebula.EAP.EC3I.WebApi.Models
{
    /// <summary>
    /// 用户
    /// </summary>
    [DataBase("EAP")]
    [TableName("USERS")]
    public class Users
    {
        /// <summary>
        /// 用户编号
        /// </summary>
        [Key]
        public String USER_ID { get; set; }
        /// <summary>
        /// 用户类型
        /// </summary>
        public String USER_TYPE { get; set; }
        /// <summary>
        /// 密码
        /// </summary>
        public String PASSWORD { get; set; }
        /// <summary>
        /// 用户中文名
        /// </summary>
        public String USER_NAME { get; set; }
        /// <summary>
        /// 用户英文名
        /// </summary>
        public String USER_NAME_EN { get; set; }
        /// <summary>
        /// 默认语言
        /// </summary>
        public String LANG { get; set; }
        /// <summary>
        /// 工号
        /// </summary>
        public String EMP_ID { get; set; }
        /// <summary>
        /// 部门编号
        /// </summary>
        public String DEPT_ID { get; set; }
        /// <summary>
        /// 邮箱
        /// </summary>
        public String EMAIL_ID { get; set; }
        /// <summary>
        /// 电话1
        /// </summary>
        public String PHONE_NO_1 { get; set; }
        /// <summary>
        /// 电话2
        /// </summary>
        public String PHONE_NO_2 { get; set; }
        /// <summary>
        /// 职位
        /// </summary>
        public String POSITION { get; set; }
        /// <summary>
        /// 工站
        /// </summary>
        public String SITE_ID { get; set; }
        /// <summary>
        /// 厂别
        /// </summary>
        public String FAC_ID { get; set; }
        /// <summary>
        /// 用户说明
        /// </summary>
        public String USER_DESC { get; set; }
        /// <summary>
        /// 最近登录时间
        /// </summary>
        public DateTime? LAST_LOGIN_TIME { get; set; }
        /// <summary>
        /// 编辑状态
        /// </summary>
        public String EDIT_STATE { get; set; }
        /// <summary>
        /// 编辑时间
        /// </summary>
        public DateTime? EDIT_TIME { get; set; }
        /// <summary>
        /// 编辑人员
        /// </summary>
        public String EDIT_USER { get; set; }
        /// <summary>
        /// 事件
        /// </summary>
        public String EVENT { get; set; }
        /// <summary>
        /// 事件关键字
        /// </summary>
        public String EVENT_KEY { get; set; }
        /// <summary>
        /// 事件时间
        /// </summary>
        public DateTime? EVENT_TIME { get; set; }
        /// <summary>
        /// 事件人员
        /// </summary>
        public String EVENT_USER { get; set; }
        /// <summary>
        /// 事件信息
        /// </summary>
        public String EVENT_MSG { get; set; }
        /// <summary>
        /// 用户组
        /// </summary>
        public String GROUP_ID { get; set; }

    }
}
