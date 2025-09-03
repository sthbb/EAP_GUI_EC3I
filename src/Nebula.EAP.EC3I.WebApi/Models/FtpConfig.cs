using Nebula.EAP.EC3I.WebApi.Models._ViewEntities;
using System;
using TNT.Engine.Entity;

namespace Nebula.EAP.EC3I.WebApi.Models
{
    /// <summary>
    /// ftp配置
    /// </summary>
    [DataBase("EAP")]
    [TableName("FTP_CONFIG")]
    public class FtpConfig
    {
        /// <summary>
        /// Ftp编号
        /// </summary>
        [Key]
        public string FTP_ID { get; set; }

        /// <summary>
        /// ftp 名称
        /// </summary>
        public string FTP_NAME { get; set; }
        
        /// <summary>
        /// ftp 描述
        /// </summary>
        public string FTP_DESC { get; set; }

        /// <summary>
        /// 设备
        /// </summary>
        public string DEVICE { get; set; }

        /// <summary>
        /// IP地址
        /// </summary>
        public string IP { get; set; }

        /// <summary>
        /// 端口
        /// </summary>
        public string PORT { get; set; }

        /// <summary>
        /// 用户名
        /// </summary>
        public string USER_NAME { get; set; }

        /// <summary>
        /// 密码
        /// </summary>
        public string PASSWORD { get; set; }

        /// <summary>
        /// 路径
        /// </summary>
        public string PATH { get; set; }

        /// <summary>
        /// 备份路径
        /// </summary>
        public string BACKUP_PATH { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime CREATE_TIME { get; set; }

        /// <summary>
        /// 创建用户
        /// </summary>
        public string CREATE_USER { get; set; }

        /// <summary>
        /// 更新时间
        /// </summary>
        public DateTime? UPDATE_TIME { get; set; }

        /// <summary>
        /// 更新人
        /// </summary>
        public string UPDATE_USER { get; set; }

        /// <summary>
        /// 事件key
        /// </summary>
        public string EVENT_KEY { get; set; }

        /// <summary>
        /// 事件操作人
        /// </summary>
        public string EVENT_USER { get; set; }

        /// <summary>
        /// 事件时间
        /// </summary>
        public DateTime EVENT_TIME { get; set; }

        /// <summary>
        /// 时间消息
        /// </summary>
        public string EVENT_MSG { get; set; }

        /// <summary>
        /// 显示将FtpConfig转换为FtpDto
        /// </summary>
        /// <param name="ftpConfig"></param>
        public static explicit operator FtpConfigDto(FtpConfig ftpConfig)
        {
            return new FtpConfigDto
            {
                FtpId= ftpConfig.FTP_ID,
                FtpName= ftpConfig.FTP_NAME,
                FtpDesc= ftpConfig.FTP_DESC,
                Device= ftpConfig.DEVICE,
                Ip= ftpConfig.IP,
                Port= ftpConfig.PORT,
                UserName= ftpConfig.USER_NAME,
                Password= ftpConfig.PASSWORD,
                Path= ftpConfig.PATH,
                BackPath= ftpConfig.BACKUP_PATH,
                CreateTime=ftpConfig.CREATE_TIME,
                CreateUser=ftpConfig.CREATE_USER,
                UpdateTime=ftpConfig.UPDATE_TIME,
                UpdateUser=ftpConfig.UPDATE_USER,
            };
        }
    }
}
