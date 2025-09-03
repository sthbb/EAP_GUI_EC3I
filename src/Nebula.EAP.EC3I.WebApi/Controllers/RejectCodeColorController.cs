using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Nebula.EAP.EC3I.WebApi.Models;
using Nebula.EAP.EC3I.WebApi.Services;
using System.Collections.Generic;
using System.Linq;
using System;
using WebApiExtends.Logging;
using System.Security.Claims;

namespace Nebula.EAP.EC3I.WebApi.Controllers
{
    /// <summary>
    /// 拒料代码(不同工步BIN颜色) 控制层
    /// </summary>
    [ApiController]
    [Authorize(Roles = "STRIP|1")]
    [Route("api/[controller]/[action]")]
    [ApiExplorerSettings(GroupName = "STRIP")]
    public class RejectCodeColorController : ControllerBase
    {
        private readonly RejectCodeColorSrv _rejectCodeColorSrv;

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="RejectCodeColorSrv"></param>
        public RejectCodeColorController(RejectCodeColorSrv RejectCodeColorSrv)
        {
            _rejectCodeColorSrv = RejectCodeColorSrv;
        }

        private string UserId { get { return HttpContext.User.Claims.SingleOrDefault(c => c.Type == ClaimTypes.NameIdentifier)?.Value; } }

        #region 查询
        /// <summary>
        /// 获取拒料代码信息列表(不同工步BIN颜色)
        /// </summary>
        /// <param name="modelId"></param>
        /// <param name="pager"></param>
        /// <returns></returns>
        [HttpGet]
        [Authorize(Roles = "STRIP_BIN|1")]
        public ActionResult GetRejectCodeColorList(string modelId, [FromQuery] Pager pager = default)
        {
            try
            {
                var res = _rejectCodeColorSrv.GetRejectCodeColorList(modelId, pager);
                return Ok(res);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        #endregion

        #region 编辑保存
        /// <summary>
        /// 新增/编辑 拒料代码(不同工步BIN颜色)
        /// </summary>
        /// <param name="defectCodeColor"></param>
        /// <returns></returns>
        [HttpPost]
        [Authorize(Roles = "STRIP_BIN|1")]
        public ActionResult SaveOrUpdateDefectCodeColor(StripDefectCodeColor defectCodeColor)
        {
            Dictionary<string, object> dic = new Dictionary<string, object>
            {
                { CommonConst.ResultKey.IsOk, false},
                { CommonConst.ResultKey.Msg, null }
            };

            try
            {
                string msg = string.Empty;
                bool res = _rejectCodeColorSrv.SaveOrUpdateDefectCodeColor(defectCodeColor, UserId, ref msg);

                dic[CommonConst.ResultKey.IsOk] = res;
                dic[CommonConst.ResultKey.Msg] = msg;
            }
            catch (Exception ex)
            {
                dic[CommonConst.ResultKey.IsOk] = false;
                dic[CommonConst.ResultKey.Msg] = ex.Message;
            }
            return Ok(dic);
        }
        #endregion

        #region 删除
        /// <summary>
        /// 删除 拒料代码(不同工步BIN颜色)
        /// </summary>
        /// <param name="defectCodeColor"></param>
        /// <returns></returns>
        [HttpDelete]
        [Authorize(Roles = "STRIP_BIN|1")]
        public ActionResult DelRejectCodeColor(StripDefectCodeColor defectCodeColor)
        {
            Dictionary<string, object> dic = new Dictionary<string, object>
            {
                { CommonConst.ResultKey.IsOk, false},
                { CommonConst.ResultKey.Msg, null }
            };

            try
            {
                string msg = string.Empty;
                bool res = _rejectCodeColorSrv.DelRejectCodeColor(defectCodeColor, ref msg);

                dic[CommonConst.ResultKey.IsOk] = res;
                dic[CommonConst.ResultKey.Msg] = msg;
            }
            catch (Exception ex)
            {
                dic[CommonConst.ResultKey.IsOk] = false;
                dic[CommonConst.ResultKey.Msg] = ex.Message;
            }
            return Ok(dic);
        }
        #endregion
    }
}
