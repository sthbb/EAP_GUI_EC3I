using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc; 
using Nebula.EAP.EC3I.WebApi.Models; 
using Nebula.EAP.EC3I.WebApi.Services;
using Nebula.EAP.EC3I.WebApi.Utilities; 
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Security.Claims;
using TNT.Engine;
using TNT.Engine.WebQuery;
using WebApiExtends.Logging; 

namespace Nebula.EAP.EC3I.WebApi.Controllers
{
    /// <summary>
    /// WaferMapConvert Rule 控制层
    /// </summary>
    [ApiController]
    [Authorize(Roles = "WMC_MGMT|1")]
    [Route("api/[controller]/[action]")]
    [ApiExplorerSettings(GroupName = "WMC")]
    public class WmcRuleController : ControllerBase
    {
        private readonly WebQueryCenter _dataCenter;
        private readonly WmcRuleSrv _wmcRuleSrv;

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="dataCenter"></param>
        /// <param name="wmcRuleSrv"></param>
        public WmcRuleController([FromServices] WebQueryCenter dataCenter, [FromServices] WmcRuleSrv wmcRuleSrv)
        {
            _dataCenter = dataCenter;
            _wmcRuleSrv = wmcRuleSrv;
        }
        private string UserId { get { return HttpContext.User.Claims.SingleOrDefault(c => c.Type == ClaimTypes.NameIdentifier)?.Value; } }

        #region 查询
        /// <summary>
        /// 下拉列表 获取所有WaferMap转换规则
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Authorize(Roles = "WMC_RULE|1")]
        public IEnumerable GetAllRuleIdList()
        {
            var data = tnt.Select<WmcRule>().AsEnumerable();
            var query = (from x in data
                         select new 
                         {
                             ENUM_ID = x.REGULATION_ID,
                             ENUM_VAL = x.REG_NAME
                         });
            return query.ToArray();
        }

        /// <summary>
        /// 获取WaferMap转换规则信息列表
        /// </summary>
        /// <param name="custId"></param>
        /// <param name="groupId"></param>
        /// <param name="version"></param>
        /// <param name="regSearch"></param>
        /// <param name="pager"></param>
        /// <returns></returns>
        [HttpGet]
        [Authorize(Roles = "WMC_RULE|1")]
        public ActionResult GetWmcRuleList(string custId, string groupId, string version, string regSearch, [FromQuery] Pager pager = default)
        {
            try
            {
                var res = _wmcRuleSrv.GetWmcRuleList(custId, groupId, version, regSearch, pager);
                return Ok(res);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        /// <summary>
        /// 获取WaferMap转换规则更新列表
        /// </summary>
        /// <param name="ruleId"></param>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <param name="pager"></param>
        /// <returns></returns>
        [HttpGet]
        [Authorize(Roles = "WMC_RULE|1")]
        public ActionResult GetWmcRuleHistory(string ruleId, string startTime, string endTime, [FromQuery] Pager pager = default)
        {
            try
            {
                var res = _wmcRuleSrv.GetWmcRuleHistory(ruleId, startTime, endTime, pager);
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
        /// 新增/编辑 WaferMap转换规则
        /// </summary>
        /// <param name="wmcRule"></param>
        /// <returns></returns>
        [HttpPost]
        [Authorize(Roles = "WMC_RULE|1")]
        public ActionResult SaveOrUpdateRule(WmcRule wmcRule)
        {
            Dictionary<string, object> dic = new Dictionary<string, object>
            {
                { CommonConst.ResultKey.IsOk, false},
                { CommonConst.ResultKey.Msg, null }
            };

            try
            {
                bool res = _wmcRuleSrv.SaveOrUpdateWmcRule(wmcRule, UserId);

                dic[CommonConst.ResultKey.IsOk] = res;
                dic[CommonConst.ResultKey.Msg] = res ? "操作成功！":"操作失败！";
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
        /// 删除 WaferMap转换规则
        /// </summary>
        /// <param name="ruleId"></param>
        /// <returns></returns>
        [HttpDelete]
        [Authorize(Roles = "WMC_RULE|1")]
        public ActionResult DelWmsRule(string ruleId)
        {
            Dictionary<string, object> dic = new Dictionary<string, object>
            {
                { CommonConst.ResultKey.IsOk, false},
                { CommonConst.ResultKey.Msg, null }
            };

            try
            {
                bool res = _wmcRuleSrv.DelWmsRule(ruleId, UserId);

                dic[CommonConst.ResultKey.IsOk] = res;
                dic[CommonConst.ResultKey.Msg] = res ? "操作成功！":"操作失败！";
            }
            catch (Exception ex)
            {
                dic[CommonConst.ResultKey.IsOk] = false;
                dic[CommonConst.ResultKey.Msg] = ex.Message;
            }
            return Ok(dic);
        }
        #endregion

        #region 导入
        /// <summary>
        /// 导入WaferMap转换规则
        /// </summary>
        /// <param name="formCollection"></param>
        /// <returns></returns>
        [HttpPost]
        [Authorize(Roles = "WMC_RULE|1")]
        public ActionResult ImportWmcRule([FromForm] IFormCollection formCollection)
        {
            Dictionary<string, object> dic = new Dictionary<string, object>
            {
                { CommonConst.ResultKey.IsOk, false},
                { CommonConst.ResultKey.Msg, null }
            };
            try
            {
                string msg = string.Empty;
                IFormFile file = formCollection.Files[0];
                if (null == file)
                { 
                    dic[CommonConst.ResultKey.IsOk] = false;
                    dic[CommonConst.ResultKey.Msg] = "请先上传文件！";
                    return Ok(dic);
                }
                
                var fileSuffix = Path.GetExtension(file.FileName);
                var fileStream = file.OpenReadStream();
                List<List<string>> rowList = ExcelUtil.GetExcelData(fileStream, fileSuffix, 1);
                bool res = _wmcRuleSrv.BatchImportWmcRule(rowList, UserId, ref msg); 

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
