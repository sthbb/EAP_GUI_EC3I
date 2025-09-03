using System.Collections.Generic;

namespace Nebula.EAP.EC3I.WebApi.Models._ViewBpmEntities
{
    /// <summary>
    /// 流程模板
    /// </summary>
    public class ProcessTemplateV 
    {
        /// <summary>
        /// 模板id
        /// </summary>
        public string id { get; set; }

        /// <summary>
        /// 父模板id
        /// </summary>
        public string pid { get; set; }

        /// <summary>
        /// 模板名称
        /// </summary>
        public string label { get; set; }

        /// <summary>
        /// 是否启用
        /// </summary>
        public string is_enabled { get; set; }

        /// <summary>
        /// 是否类别
        /// </summary>
        public string is_kind { get; set; }

        /// <summary>
        /// 是否是当前版本
        /// </summary>
        public string is_current { get; set; }

        /// <summary>
        /// 版本号
        /// </summary>
        public string version { get; set; }

        /// <summary>
        /// 当前版本
        /// </summary>
        public string current_version { get; set; }

        /// <summary>
        /// 子模板
        /// </summary>
        public List<ProcessTemplateV> children { get; set; }

    }
}
