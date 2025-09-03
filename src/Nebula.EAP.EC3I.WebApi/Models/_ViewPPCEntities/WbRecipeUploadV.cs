namespace Nebula.EAP.EC3I.WebApi.Models._ViewPPCEntities
{
    /// <summary>
    /// 【WB配方上传】模块调用EAP接口传参使用
    /// </summary>
    public class WbRecipeUploadV
    {
        /// <summary>
        /// 配方编号
        /// </summary>
        public string RECIPE_ID { get; set; }

        /// <summary>
        /// 设备型号
        /// </summary>
        public string MODEL_ID { get; set; }

        /// <summary>
        /// 设备编号
        /// </summary>
        public string EQP_ID { get; set; }

        /// <summary>
        /// 产品类型
        /// </summary>
        public string PROD_TYPE { get; set; }

        /// <summary>
        /// 离线文件内容
        /// </summary>
        public string PP_BODY { get; set; }
    }
}
