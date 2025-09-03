namespace Nebula.EAP.EC3I.WebApi.Models.Chart {
    /// <summary>
    /// 这里面封装发送给看板的数据
    /// </summary>
    public class BoardCheckFailData {

        /// <summary>
        /// 设备工站
        /// </summary>
        public string EQP_TYPE { get; set; }
        /// <summary>
        /// 错误总数
        /// </summary>
        public string ERROR_COUNT { get; set; }
    }
}
