using Microsoft.Extensions.Options;
using System.Data;
using Nebula.Next.Common.Model;
using Nebula.Next.Common.RedisCommon;
using Microsoft.AspNetCore.Mvc;
using Nebula.EAP.EC3I.WebApi.Models;
using Nebula.EAP.EC3I.WebApi.Authorization;
using Nebula.EAP.EC3I.WebApi.Services;
using Microsoft.AspNetCore.Authorization;
using System.Collections.Generic;

namespace Nebula.EAP.EC3I.WebApi.Controllers
{
    /// <summary>
    /// 枚举表相关接口
    /// </summary>
    [ApiController]
    [Route("api/[controller]/[action]")]
    public class EapEnumController : ControllerBase
    {
        private readonly EapEnumSrv _EapEnumSrv;
        /// <summary>
        /// 
        /// </summary>
        /// <param name="EapEnumSrv"></param>
        public EapEnumController(EapEnumSrv EapEnumSrv)
        {
            _EapEnumSrv = EapEnumSrv;

            /***设置数据中心服务名称 => DC-EC3I-01     dataCenter = new DataCenter(msg, log, "DC-EC3I-01");*/
        }

        /// <summary>
        /// 根据枚举的key 获取枚举
        /// 可以使用,分割 获取多个枚举
        /// </summary>
        /// <param name="ENUM_ID"></param>
        /// <returns></returns>
        [Authorize(Roles = "COLORSET|1")]
        [HttpGet]
        public ActionResult Query(string ENUM_ID)
        {
            //EAP_ENUMDEF
            List<EapEnumdef> dt = _EapEnumSrv.GetEnumforbincolor(ENUM_ID);
            return Ok(dt);
        }

    }
}
