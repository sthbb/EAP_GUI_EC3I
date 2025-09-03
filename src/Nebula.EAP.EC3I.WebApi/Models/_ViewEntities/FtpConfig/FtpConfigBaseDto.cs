
namespace Nebula.EAP.EC3I.WebApi.Models._ViewEntities
{
    /// <summary>
    /// ftp
    /// </summary>
    public class FtpConfigBaseDto
    {
        /// <summary>
        /// Ftp编号
        /// </summary>
        public string FtpId { get; set; }

        /// <summary>
        /// ftp 名称
        /// </summary>
        public string FtpName { get; set; }

        /// <summary>
        /// ftp 描述
        /// </summary>
        public string FtpDesc { get; set; }

        /// <summary>
        /// 设备
        /// </summary>
        public string Device { get; set; }

        /// <summary>
        /// IP地址
        /// </summary>
        public string Ip { get; set; }

        /// <summary>
        /// 端口
        /// </summary>
        public string Port { get; set; }

        /// <summary>
        /// 用户名
        /// </summary>
        public string UserName { get; set; }

        /// <summary>
        /// 密码
        /// </summary>
        public string Password { get; set; }

        /// <summary>
        /// 路径
        /// </summary>
        public string Path { get; set; }

        /// <summary>
        /// 备份路径
        /// </summary>
        public string BackPath { get; set; }

        /// <summary>
        /// 将FtpConfigDto转换为FtpConfig
        /// </summary>
        /// <param name="ftpConfigDto"></param>
        public static explicit operator FtpConfig(FtpConfigBaseDto ftpConfigDto)
        {
            return new FtpConfig
            {
                FTP_ID = ftpConfigDto.FtpId,
                FTP_NAME = ftpConfigDto.FtpName,
                FTP_DESC = ftpConfigDto.FtpDesc,
                DEVICE = ftpConfigDto.Device,
                IP = ftpConfigDto.Ip,
                PORT = ftpConfigDto.Port,
                USER_NAME = ftpConfigDto.UserName,
                PASSWORD = ftpConfigDto.Password,
                PATH = ftpConfigDto.Path,
                BACKUP_PATH = ftpConfigDto.BackPath,
            };
        }
    }
}
