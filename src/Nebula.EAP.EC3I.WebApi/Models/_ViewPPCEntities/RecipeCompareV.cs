using System.Collections.Generic;

namespace Nebula.EAP.EC3I.WebApi.Models._ViewPPCEntities
{
    /// <summary>
    /// PPC手动校验 向EAP发送的比对对象
    /// </summary>
    public class RecipeCompareV
    {
        /// <summary>
        /// 设备型号
        /// </summary>
        public string MODEL_ID { get; set; }
       
        /// <summary>
        /// 需要比对的配方集合
        /// </summary>
        public List<RecipeCompareItem> RECIPES { get; set; }
    }

    /// <summary>
    /// 需要比对的配方集合
    /// </summary>
    public class RecipeCompareItem
    {
        /// <summary>
        /// 配方编号
        /// </summary>
        public string RECIPE_ID { get; set; }
        
        /// <summary>
        /// 配方版本
        /// </summary>
        public string VERSION { get; set; }

        /// <summary>
        /// 产品类型
        /// </summary>
        public string PROD_TYPE { get; set; }

        /// <summary>
        /// 是否GOLDEN程序 Y/N
        /// </summary>
        public string IS_GOLDEN { get; set; }
    }
}
