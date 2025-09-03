using Newtonsoft.Json.Linq;
using System.Collections.Generic;

namespace Nebula.EAP.EC3I.WebApi.Models._ViewPPCEntities
{
    /// <summary>
    /// 【程序内容修改】RECIPE文件参数修改
    /// </summary>
    public class RecipeConvertV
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
        /// 产品类型
        /// </summary>
        public string PROD_TYPE { get; set; }
        
        /// <summary>
        /// 配方版本
        /// </summary>
        public string VERSION { get; set; }

        /// <summary>
        /// 文件参数修改项集合
        /// </summary>
        public List<RecipeConvertItem> PARAMS { get; set; }
    }

    /// <summary>
    /// 文件参数修改项集合
    /// </summary>
    public class RecipeConvertItem
    {
        /// <summary>
        /// 参数组
        /// </summary>
        public string GROUP_NAME { get; set; }
        
        /// <summary>
        /// 参数名称
        /// </summary>
        public string PARA_NAME { get; set; }
        
        /// <summary>
        /// NEW参数值
        /// </summary>
        public string VALUE { get; set; }
    }
}
