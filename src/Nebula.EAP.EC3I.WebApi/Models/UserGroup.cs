using System;
using TNT.Engine.Entity;

namespace Nebula.EAP.EC3I.WebApi.Models
{
    /// <summary>
    /// 用户组
    /// </summary>
    [DataBase("EAP")]
    [TableName("USER_GROUP")]
    public class UserGroup
    {
        /// <summary>
        /// 用户组编号
        /// </summary>
        [Key]
        public String GROUP_ID { get; set; }   
        /// <summary>
        /// 用户组名
        /// </summary>
        public String GROUP_NAME { get; set; }
        /// <summary>
        /// 厂别
        /// </summary>
        public String FAC_ID { get; set; }  
        /// <summary>
        /// 组描述
        /// </summary>
        public String GROUP_DESC { get; set; }
    }
}
