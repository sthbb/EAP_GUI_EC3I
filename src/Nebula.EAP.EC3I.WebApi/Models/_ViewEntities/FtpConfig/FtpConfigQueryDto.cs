namespace Nebula.EAP.EC3I.WebApi.Models._ViewEntities
{
    /// <summary>
    /// ftp配置获取
    /// </summary>
    public class FtpConfigQueryDto
    {
        /// <summary>
        /// 编码
        /// </summary>
        public string FtpId { get; set; }

        /// <summary>
        /// Ftp名称
        /// </summary>
        public string FtpName { get; set; }

        /// <summary>
        /// ip地址
        /// </summary>
        public string Ip { get; set; }

        /// <summary>
        /// 用户名
        /// </summary>
        public string UserName { get; set; }

        /// <summary>
        /// 路径
        /// </summary>
        public string Path { get; set; }
    }
}
