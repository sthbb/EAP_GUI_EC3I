using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Nancy;
using Nebula.EAP.EC3I.WebApi.Models;
using Nebula.EAP.EC3I.WebApi.Models._ViewBpmEntities;
using Nebula.EAP.EC3I.WebApi.Models._ViewEntities;
using Nebula.EAP.EC3I.WebApi.Services;
using Nebula.Next.Common.Model;
using Nebula.Next.Common.RedisCommon;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using NPOI.OpenXmlFormats.Dml.Diagram;
using Org.BouncyCastle.Asn1.X509;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using WebApiExtends.Logging;
using static Nebula.EAP.EC3I.WebApi.Models.CommonConst;

namespace Nebula.EAP.EC3I.WebApi.Controllers
{
    /// <summary>
    /// Business Process Management
    /// 业务流程管理
    /// </summary>
    [ApiController]
    [Route("api/[controller]/[action]")]
    [ApiExplorerSettings(GroupName = "BPM")]
    public class BpmController : ControllerBase
    {
        private readonly BpmSrv _bpmSrv;
        private readonly DnoApiSrv _dnoApiSrv;

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="bpmSrv"></param>
        /// <param name="dnoApiSrv"></param>
        public BpmController([FromServices] BpmSrv bpmSrv, [FromServices] DnoApiSrv dnoApiSrv)
        {
            _bpmSrv = bpmSrv;
            _dnoApiSrv = dnoApiSrv;
        }
        private string UserId { get { return HttpContext.User.Claims.SingleOrDefault(c => c.Type == ClaimTypes.NameIdentifier)?.Value; } }

        #region 流程绑定
        /// <summary>
        /// 获取流程模板下拉框
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Authorize(Roles = "BPM_MGMT|1")]
        public async Task<ActionResult> GetProcessKindCombList(bool isShowAll)
        {
            try
            {
                string token = _dnoApiSrv.GetTokenFromRequest(HttpContext.Request);
                var res = await _bpmSrv.GetProcessKindCombList(token, isShowAll);
                return Ok(res);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        /// <summary>
        /// 获取流程模板列表
        /// </summary>
        /// <param name="templateId"></param>
        /// <param name="pager"></param>
        /// <returns></returns>
        [HttpGet]
        [Authorize(Roles = "BPM_MGMT|1")]
        public async Task<ActionResult> GetProcessKindList(string templateId, [FromQuery] Pager pager = default)
        {
            try
            {
                string token = _dnoApiSrv.GetTokenFromRequest(HttpContext.Request);
                var res = await _bpmSrv.GetProcessKindList(templateId, token, pager);
                return Ok(res);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        /// <summary>
        /// 获取流程模板绑定列表
        /// </summary>
        /// <param name="approveType">审核类型</param>
        /// <param name="templateId">绑定流程</param>
        /// <param name="facId">厂别</param>
        /// <param name="eqpType">设备工站</param>
        /// <param name="modelId">设备型号</param>
        /// <returns></returns>
        [HttpGet]
        [Authorize(Roles = "BPM_MGMT|1")]
        public ActionResult GetProcessBindList(string approveType, string templateId, string facId, string eqpType, string modelId)
        {
            try
            {
                var res = _bpmSrv.GetProcessBindList(approveType, templateId, facId, eqpType, modelId);
                return Ok(res);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        /// <summary>
        /// 获取流程的步骤信息及当前节点
        /// </summary>
        /// <param name="processId">流程实例ID</param>
        /// <returns></returns>
        [HttpGet]
        [Authorize(Roles = "BPM_MGMT|1")]
        public async Task<ActionResult> GetProcessTraceInfo(string processId)
        {
            try
            {
                var res = await _bpmSrv.GetProcessTraceInfo(processId);
                return Ok(res);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        /// <summary>
        /// 获取人员节点审批信息（审批人、审批时间、审批备注）
        /// </summary>
        /// <param name="processId"></param>
        /// <returns></returns>
        [HttpGet]
        [Authorize(Roles = "BPM_TASK_LIST|1")]
        public async Task<ActionResult> GetApproveInfoGroupByNode(string processId)
        {
            try
            {
                var res = await _bpmSrv.GetApproveInfoGroupByNode(processId);
                return Ok(res);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        /// <summary>
        /// 绑定流程
        /// </summary>
        /// <param name="approveConfigBpm"></param>
        /// <returns></returns>
        [HttpPost]
        [Authorize(Roles = "BPM_MGMT|1")]
        public ActionResult BindBpmProcess(ApproveConfigBpm approveConfigBpm)
        {
            Dictionary<string, object> dic = new Dictionary<string, object>
            {
                { CommonConst.ResultKey.IsOk, false},
                { CommonConst.ResultKey.Msg, null }
            };
            try
            {
                string msg = string.Empty;
                bool res = _bpmSrv.SaveOrUpdateApproveConfigBpm(approveConfigBpm, UserId, ref msg);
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

        /// <summary>
        /// 创建流程
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        [HttpPost]        
        [Authorize(Roles = "BPM_MGMT|1")]
        public async Task<ActionResult> CreateBpmProcess([FromBody] JObject data)
        {
            try
            {
                string token = _dnoApiSrv.GetTokenFromRequest(HttpContext.Request);
                string approveType = data["approveType"]?.ToObject<string>();
                JObject approveData = data["approveData"]?.ToObject<JObject>();
                ApproveConfigBpm bpmConfig = data["bpmConfig"]?.ToObject<ApproveConfigBpm>(); 
                var res = await _bpmSrv.CreateBpmProcess(approveType, approveData, bpmConfig, UserId, token);
                return Ok(res);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        #endregion

        #region BPM待办事项
        /// <summary>
        /// 获取获BPM待办事项
        /// </summary>
        /// <param name="bpmTaskType"></param>
        /// <param name="processName"></param>
        /// <param name="ownerName"></param>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <param name="pager"></param>
        /// <returns></returns>
        [HttpGet]
        [Authorize(Roles = "BPM_TASK_LIST|1")]
        public async Task<ActionResult> GetProcessTaskList(string bpmTaskType, string processName, string ownerName,
            string startTime, string endTime, [FromQuery] Pager pager = default)
        {
            try
            {
                string token = _dnoApiSrv.GetTokenFromRequest(HttpContext.Request);
                var res = await _bpmSrv.GetProcessTaskList(token, bpmTaskType, processName, ownerName, startTime, endTime, pager);
                return Ok(res);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        /// <summary>
        /// 流程实例-处理（同意）
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        [HttpPost]
        [Authorize(Roles = "BPM_MGMT|1")]
        public async Task<ActionResult> ExecuteBpmProcessApprove([FromBody] JObject data)
        {
            try
            {
                string processId = data["processId"]?.ToObject<string>();
                string executeRemark = data["executeRemark"]?.ToObject<string>();
                executeRemark = string.IsNullOrEmpty(executeRemark) ? "同意" : executeRemark;
                string token = _dnoApiSrv.GetTokenFromRequest(HttpContext.Request);
                var res = await _bpmSrv.ExecuteBpmProcess(processId, executeRemark, BpmProcessExecuteType.APPROVE, UserId, token);
                return Ok(res);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        /// <summary>
        /// 流程实例-处理（拒绝）
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        [HttpPost]
        [Authorize(Roles = "BPM_MGMT|1")]
        public async Task<ActionResult> ExecuteBpmProcessRefuse([FromBody] JObject data)
        {
            try
            {
                string processId = data["processId"]?.ToObject<string>();
                string executeRemark = data["executeRemark"]?.ToObject<string>();
                executeRemark = string.IsNullOrEmpty(executeRemark) ? "拒绝" : executeRemark;
                string token = _dnoApiSrv.GetTokenFromRequest(HttpContext.Request);
                var res = await _bpmSrv.ExecuteBpmProcess(processId, executeRemark, BpmProcessExecuteType.REFUSE, UserId,token);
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
