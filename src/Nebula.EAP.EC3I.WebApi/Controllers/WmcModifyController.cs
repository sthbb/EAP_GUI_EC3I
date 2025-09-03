using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Nebula.EAP.EC3I.WebApi.Services;
using System.Linq;
using System;
using WebApiExtends.Logging;
using System.Data;
using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using Nebula.EAP.EC3I.WebApi.Models;
using System.Collections.Generic;
using Newtonsoft.Json;
using System.Xml;
using System.Text;
using Nancy.Session;

namespace Nebula.EAP.EC3I.WebApi.Controllers
{
    /// <summary>
    /// WaferMapConvert 控制层
    /// </summary>
    [ApiController]
    [Authorize(Roles = "WMC_MGMT|1")]
    [Route("api/[controller]/[action]")]
    [ApiExplorerSettings(GroupName = "WMC")]
    public class WmcModifyController : ControllerBase
    {
        private readonly WmcModifySrv _wmcModifySrv;

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="wmcModifySrv"></param>
        public WmcModifyController(WmcModifySrv wmcModifySrv)
        {
            _wmcModifySrv = wmcModifySrv;
        }

        private string UserId { get { return HttpContext.User.Claims.SingleOrDefault(c => c.Type == ClaimTypes.NameIdentifier)?.Value; } }

        #region 查询
        /// <summary>
        /// 获取未经过MAP变更的Wafer ID集合
        /// </summary>
        /// <param name="custId"></param>
        /// <param name="ruleId"></param>
        /// <returns></returns>
        [HttpGet]
        [Authorize(Roles = "WMC_MAP_INFO_HIST|1")]
        public ActionResult GetBeforeWmcWaferIdList(string custId, string ruleId)
        {
            try
            {
                var res = _wmcModifySrv.GetBeforeWmcWaferIdList(custId, ruleId);
                return Ok(res);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        /// <summary>
        /// 获取MAP变更后的Wafer ID集合
        /// </summary>
        /// <param name="custId"></param>
        /// <param name="ruleId"></param>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <returns></returns>
        [HttpGet]
        [Authorize(Roles = "WMC_MAP_INFO_HIST|1")]
        public ActionResult GetAfterWmcWaferIdList(string custId, string ruleId, string startTime, string endTime)
        {
            try
            {
                var res = _wmcModifySrv.GetAfterWmcWaferIdList(custId, ruleId, startTime, endTime);
                return Ok(res);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        /// <summary>
        /// 获取 MAP变更前的文件内容 及 MAP变更后的WAFER图信息
        /// </summary>
        /// <param name="formCollection"></param>
        /// <returns></returns>
        [HttpPost]
        [Authorize(Roles = "WMC_MAP_INFO_HIST|1")]
        public ActionResult GetWmcAfterComparisonResult([FromForm] IFormCollection formCollection)
        {
            try
            {
                string custId = formCollection["custId"].ToString();
                string ruleId = formCollection["ruleId"].ToString();
                string mapFileId = formCollection["mapFileId"].ToString();
                string startTime = formCollection["startTime"].ToString();
                string endTime = formCollection["endTime"].ToString();
                string waferId = formCollection["waferId"].ToString();

                var res = _wmcModifySrv.GetWmcAfterComparisonResult(custId, ruleId, mapFileId, startTime, endTime, waferId);
                return Ok(res);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        /// <summary>
        /// 获取 单个 WaferId 文件内容
        /// MAP 信息查询
        /// </summary>
        /// <param name="formCollection"></param>
        /// <returns></returns>
        [HttpPost]
        [Authorize(Roles = "WMC_MAP_INFO_HIST|1")]
        public ActionResult GetWmcBeforeComparisonResult([FromForm] IFormCollection formCollection)
        {
            try
            {
                string custId = formCollection["custId"].ToString();
                string ruleId = formCollection["ruleId"].ToString();
                string mapFileId = formCollection["mapFileId"].ToString();
                string startTime = formCollection["startTime"].ToString();
                string endTime = formCollection["endTime"].ToString();
                string waferId = formCollection["waferId"].ToString();

                var res = _wmcModifySrv.GetWmcBeforeComparisonResult(custId, ruleId, mapFileId, startTime, endTime, waferId);
                return Ok(res);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        /// <summary>
        /// 预览 单个waferMap文件转换结果
        /// MAP 转换界面(预览)
        /// </summary>
        /// <param name="formCollection"></param>
        /// <returns></returns>
        [HttpPost]
        [Authorize(Roles = "WMC_MAP_INFO_HIST|1")]
        public ActionResult GetWmcPreComparisonResultByWaferId([FromForm] IFormCollection formCollection)
        {
            try
            {
                string custId = formCollection["custId"].ToString();
                string ruleId = formCollection["ruleId"].ToString();
                string waferId = formCollection["waferId"].ToString();

                var res = _wmcModifySrv.GetWmcPreComparisonResult(custId, ruleId, waferId, "");
                return Ok(res);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        /// <summary>
        /// 预览 单个waferMap文件转换结果
        /// 规则维护绑定时上传文件(临时预览)
        /// </summary>
        /// <param name="formCollection"></param>
        /// <returns></returns>
        [HttpPost]
        [Authorize(Roles = "WMC_MAP_INFO_HIST|1")]
        public ActionResult GetWmcPreComparisonResultByFile([FromForm] IFormCollection formCollection)
        {
            try
            {
                IFormFile file = formCollection.Files[0];
                if (null == file)
                {
                    Dictionary<string, object> dic = new Dictionary<string, object>
                    {
                        { CommonConst.ResultKey.RecordsTotal,0},
                        { CommonConst.ResultKey.RecordsFiltered, 0},
                        { CommonConst.ResultKey.List, null },
                        { CommonConst.ResultKey.Dict, null },
                        { CommonConst.ResultKey.IsOk, false },
                        { CommonConst.ResultKey.Msg, "请先上传文件！" }
                    };
                    return Ok(dic);
                }
                string custId = formCollection["custId"].ToString();
                string ruleId = formCollection["ruleId"].ToString();
                string waferId = formCollection["waferId"].ToString();

                byte[] bytes = new byte[file.Length];
                using (var stream = file.OpenReadStream())
                {
                    stream.Read(bytes, 0, bytes.Length);
                } 
                string waferMapFileLines = Encoding.Default.GetString(bytes); 
                var res = _wmcModifySrv.GetWmcPreComparisonResult(custId, ruleId, waferId, waferMapFileLines);
                return Ok(res);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        /// <summary>
        /// WMC转换失败查询界面 查询
        /// </summary>
        [HttpGet]
        [Authorize(Roles = "WAFER_MAP_CONVERT_FAILED|1")]
        public ActionResult GetAllWmcFailedHistory(string waferId, string failedPath, string failedCount, [FromQuery] Pager pager = default)
        {
            try
            {
                var res = _wmcModifySrv.GetAllWmcFailedHistory(waferId, failedPath, failedCount, pager);
                return Ok(res);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }


        #endregion
    }
}
