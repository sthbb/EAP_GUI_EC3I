using Microsoft.AspNetCore.Http;
using System.Collections.Generic;

namespace Nebula.EAP.EC3I.WebApi.Models._ViewEntities
{
    public class ByoffInputDto : ByOffDto
    {
        /// <summary>
        /// 上传的文件
        /// </summary>
        public IFormFile UpFile { get; set; }
    }
}
