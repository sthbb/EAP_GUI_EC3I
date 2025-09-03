using System.Collections.Generic;

namespace Nebula.EAP.EC3I.WebApi.Models._ViewEntities
{
    /// <summary>
    /// 
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public class PageDto<T>
        where T : class
    {
        /// <summary>
        /// 数据集合
        /// </summary>
        public List<T> Datas { get; set; }

        /// <summary>
        /// 总数量
        /// </summary>
        public int TotalCount { get; set; }
    }
}
