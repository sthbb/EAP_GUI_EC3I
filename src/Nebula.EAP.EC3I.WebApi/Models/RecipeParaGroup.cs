using TNT.Engine.Entity;

namespace Nebula.EAP.EC3I.WebApi.Models
{
    /// <summary>
    /// 设备参数组
    /// </summary>
    [DataBase("EAP")]
    [TableName("RECIPE_PARA_GROUP")]
    public class RecipeParaGroup
    {
        /// <summary>
        /// 设备型号
        /// </summary>
        [Key]
        public  string MODEL_ID { get; set; }

        /// <summary>
        /// 参数类型
        /// </summary>
        [Key]
        public string PARA_TYPE { get; set; }

        /// <summary>
        /// 参数组
        /// </summary>
        [Key]
        public string PARA_GROUP { get; set; }

        /// <summary>
        /// 参数组描述
        /// </summary>
        public string PARA_GROUP_DESC { get; set; }

    }
}
