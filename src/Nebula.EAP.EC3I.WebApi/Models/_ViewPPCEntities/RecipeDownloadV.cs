namespace Nebula.EAP.EC3I.WebApi.Models._ViewPPCEntities
{
    /// <summary>
    /// 【配方下载】从Minio下载recipe文件
    /// </summary>
    public class RecipeDownloadV
    { 
        /// <summary>
        /// 设备型号
        /// </summary>
        public string MODEL_ID { get; set; }

        /// <summary>
        /// 产品类型
        /// </summary>
        public string PROD_TYPE { get; set; }

        /// <summary>
        /// 配方编号
        /// </summary>
        public string RECIPE_ID { get; set; }

        /// <summary>
        /// 配方版本
        /// </summary>
        public string VERSION { get; set; }
    }
}
