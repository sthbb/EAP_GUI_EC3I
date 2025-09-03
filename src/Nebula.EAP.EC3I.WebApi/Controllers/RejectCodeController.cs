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
    /// 拒料代码(悬浮显示原因) 控制层
    /// </summary>
    [ApiController]
    [Authorize(Roles = "STRIP|1")]
    [Route("api/[controller]/[action]")]
    [ApiExplorerSettings(GroupName = "STRIP")]
    public class RejectCodeController : ControllerBase
    {
        private readonly RejectCodeSrv _rejectCodeSrv;

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="rejectCodeSrv"></param>
        public RejectCodeController(RejectCodeSrv rejectCodeSrv)
        {
            _rejectCodeSrv = rejectCodeSrv;
        }

        private string UserId { get { return HttpContext.User.Claims.SingleOrDefault(c => c.Type == ClaimTypes.NameIdentifier)?.Value; } }

        #region 查询
        /// <summary>
        /// 获取拒料代码信息列表
        /// </summary>
        /// <param name="modelId"></param>
        /// <param name="eventName"></param>
        /// <param name="pager"></param>
        /// <returns></returns>
        [HttpGet]
        [Authorize(Roles = "REJECT_CODE|1")]
        public ActionResult GetRejectCodeList(string modelId, string eventName, [FromQuery] Pager pager = default)
        {
            try
            {
                var res = _rejectCodeSrv.GetRejectCodeList(modelId, eventName, pager);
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
        /// 新增/编辑 拒料代码
        /// </summary>
        /// <param name="defectCode"></param>
        /// <returns></returns>
        [HttpPost]
        [Authorize(Roles = "REJECT_CODE|1")]
        public ActionResult SaveOrUpdateDefectCode(StripDefectCode defectCode)
        {
            Dictionary<string, object> dic = new Dictionary<string, object>
            {
                { CommonConst.ResultKey.IsOk, false},
                { CommonConst.ResultKey.Msg, null }
            };

            try
            {
                string msg = string.Empty;
                bool res = _rejectCodeSrv.SaveOrUpdateDefectCode(defectCode, UserId, ref msg);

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
        /// 删除 拒料代码
        /// </summary>
        /// <param name="defectCode"></param>
        /// <returns></returns>
        [HttpDelete]
        [Authorize(Roles = "REJECT_CODE|1")]
        public ActionResult DelRejectCode(StripDefectCode defectCode)
        {
            Dictionary<string, object> dic = new Dictionary<string, object>
            {
                { CommonConst.ResultKey.IsOk, false},
                { CommonConst.ResultKey.Msg, null }
            };

            try
            {
                string msg = string.Empty;
                bool res = _rejectCodeSrv.DelRejectCode(defectCode, ref msg);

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
