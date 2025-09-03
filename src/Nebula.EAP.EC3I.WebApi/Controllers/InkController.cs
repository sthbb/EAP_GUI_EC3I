using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Nebula.EAP.EC3I.WebApi.Models;
using Nebula.EAP.EC3I.WebApi.Models._ViewInkEntities;
using Nebula.EAP.EC3I.WebApi.Services;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using TNT.Engine.WebQuery;
using WebApiExtends.Logging;

namespace Nebula.EAP.EC3I.WebApi.Controllers
{
    /// <summary>
    /// Ink Controller
    /// </summary>
    [ApiController]
    [Authorize(Roles = "INK_MGMT|1")]
    [Route("api/[controller]/[action]")]
    public class InkController : ControllerBase
    {
        private readonly InkSrv _inkSrv;

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="inkSrv"></param>
        public InkController([FromServices] InkSrv inkSrv)
        {
            _inkSrv = inkSrv;
        }

        private string UserId { get { return HttpContext.User.Claims.SingleOrDefault(c => c.Type == ClaimTypes.NameIdentifier)?.Value; } }

        /// <summary>
        /// INK前Wafer数据查询
        /// </summary>
        /// <param name="lotId"></param>
        /// <param name="waferId"></param>
        /// <param name="scanSearch"></param>
        /// <returns></returns>
        [HttpGet]
        //[Authorize(Roles = "INK_CONVERT|1")]
        public ActionResult GetWaferInfo(string lotId, string waferId)
        {
            try
            {
                var res = _inkSrv.GetWaferInfo(lotId, waferId);
                return Ok(res);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        /// <summary>
        /// Ink预览
        /// </summary>
        /// <param name="inkV"></param>
        /// <returns></returns>
        [HttpPost]
        [Authorize(Roles = "INK_CONVERT|1")]
        public ActionResult InkPreview(InkV inkV)
        {
            try
            {
                var res = _inkSrv.InkPreview(inkV);
                return Ok(res);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        /// <summary>
        /// Ink保存
        /// </summary>
        /// <param name="waferMap"></param>
        /// <returns></returns>
        [HttpPost]
        [Authorize(Roles = "INK_CONVERT|1")]
        public ActionResult InkSave(WaferMap waferMap)
        {
            Dictionary<string, object> dic = new Dictionary<string, object>
            {
                { CommonConst.ResultKey.IsOk, false},
                { CommonConst.ResultKey.Msg, null }
            };
            try
            {
                string msg = string.Empty;
                bool res = _inkSrv.InkSave(waferMap, UserId, ref msg);
                dic[CommonConst.ResultKey.IsOk] = res;
                dic[CommonConst.ResultKey.Msg] = res ? "执行成功" : "执行失败," + msg;
            }
            catch (Exception ex)
            {
                dic[CommonConst.ResultKey.IsOk] = false;
                dic[CommonConst.ResultKey.Msg] = ex.Message;
            }
            return Ok(dic);
        }
        [HttpGet]
        public ActionResult GetWaferMapData(string lotId, string waferId)
        {
            return Ok(_inkSrv.GetWaferMapData(lotId, waferId));
        }
    }
}
