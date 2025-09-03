using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Nebula.EAP.EC3I.WebApi.Models;
using Nebula.EAP.EC3I.WebApi.Models._ViewDieEntities;
using Nebula.EAP.EC3I.WebApi.Services;
using Nebula.Next.Common.RedisCommon;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using TNT.Engine.WebQuery;
using WebApiExtends.Logging;

namespace Nebula.EAP.EC3I.WebApi.Controllers
{
    /// <summary>
    /// 
    /// </summary>
    /// [ApiController]
    [ApiController]
    [Authorize(Roles = "WAFERMAP|1")]
    [Route("api/[controller]/[action]")]
    public class WaferBinCodeSettingsController : ControllerBase
    {
        private readonly WebQueryCenter _dataCenter;
        private readonly WaferBinCodeSettingsSrv _waferBinCodeSettingsSrv;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="dataCenter"></param>
        /// <param name="waferBinCodeSettingsSrv"></param>
        public WaferBinCodeSettingsController([FromServices] WebQueryCenter dataCenter, 
            [FromServices] WaferBinCodeSettingsSrv waferBinCodeSettingsSrv)
        {
            _dataCenter = dataCenter;
            _waferBinCodeSettingsSrv = waferBinCodeSettingsSrv;
        }
        private string UserId { get { return HttpContext.User.Claims.SingleOrDefault(c => c.Type == ClaimTypes.NameIdentifier)?.Value; } }

        #region 查询
        /// <summary>
        /// 查询WaferMap BIN规则列表（以CUST_ID、ROULE_ID分组）
        /// </summary>
        /// <param name="custId"></param>
        /// <param name="pager"></param>
        /// <returns></returns>
        [HttpGet]
        [Authorize(Roles = "WAFERMAP_BIN|1")]
        public ActionResult GetList(string custId, [FromQuery] Pager pager = default)
        {
            try
            {
                var res = _waferBinCodeSettingsSrv.GetList(custId, pager);
                return Ok(res);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        /// <summary>
        /// 查询WaferMap BIN规则详情
        /// </summary>
        /// <param name="custId"></param>
        /// <param name="ruleId"></param>
        /// <returns></returns>
        [HttpGet]
        [Authorize(Roles = "WAFERMAP_BIN|1")]
        public ActionResult GetBinRuleDetails(string custId, string ruleId)
        {
            try
            {
                var res = _waferBinCodeSettingsSrv.GetBinRuleDetails(custId, ruleId);
                return Ok(res);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        /// <summary>
        /// 获取WaferMap的颜色设置，默认显示第一条颜色配置
        /// 1.该wafer的颜色配置 
        /// 2.该批次的颜色配置 
        /// 3.该批次母批的颜色配置 
        /// 4.该客户的默认颜色配置 
        /// 5.该客户的非默认颜色配置
        /// 6.没有颜色配置时，默认显示系统颜色配置（前端实现，空白:white-好品:green-坏品:red）
        /// </summary>
        /// <param name="lotId"></param>
        /// <param name="waferId"></param>
        /// <param name="waferVersion"></param>
        /// <param name="custId"></param>
        /// <returns></returns>
        [HttpGet]
        [Authorize(Roles = "WAFERMAP_BIN|1")]
        public ActionResult GetWaferMapColorSettings(string lotId, string waferId, string waferVersion, string custId)
        {
            Dictionary<string, object> dic = new Dictionary<string, object>
            {
                { CommonConst.ResultKey.IsOk, true },
                { CommonConst.ResultKey.Msg, "" },
                { CommonConst.ResultKey.List, null },
                { CommonConst.ResultKey.RecordsTotal, 0 }
            };
            try
            {
                var waferMapCodeList = _waferBinCodeSettingsSrv.GetWaferMapColorSettings(lotId, waferId, waferVersion, custId);
                int total = null == waferMapCodeList ? 0 : waferMapCodeList.Count;
                dic[CommonConst.ResultKey.IsOk] = true;
                dic[CommonConst.ResultKey.Msg] = "查询成功！";
                dic[CommonConst.ResultKey.List] = waferMapCodeList;
                dic[CommonConst.ResultKey.RecordsTotal] = total;
            }
            catch (Exception ex)
            {
                dic[CommonConst.ResultKey.IsOk] = false;
                dic[CommonConst.ResultKey.Msg] = ex.Message;
            }
            return Ok(dic);
        }
        #endregion

        #region 编辑保存
        /// <summary>
        /// 新增/编辑规则(客户)
        /// </summary>
        /// <param name="waferMapCodeList"></param>
        /// <returns></returns>
        [HttpPost]
        [Authorize(Roles = "WAFERMAP_BIN|1")]
        public ActionResult SaveOrUpdateBinColorBase(List<BinColorBase> waferMapCodeList)
        {
            Dictionary<string, object> dic = new Dictionary<string, object>
            {
                { CommonConst.ResultKey.IsOk, false},
                { CommonConst.ResultKey.Msg, null }
            };
            try
            {
                string msg = string.Empty;
                bool res = _waferBinCodeSettingsSrv.SaveOrUpdateBinColorBase(waferMapCodeList, UserId, ref msg);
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
        /// 新增/编辑规则(Wafer)
        /// </summary>
        /// <param name="binColorToV"></param>
        /// <returns></returns>
        [HttpPost]
        [Authorize(Roles = "WAFERMAP_BIN|1")]
        public ActionResult SaveOrUpdateBinColorWafer(BinColorToV binColorToV)
        {
            Dictionary<string, object> dic = new Dictionary<string, object>
            {
                { CommonConst.ResultKey.IsOk, false},
                { CommonConst.ResultKey.Msg, null }
            };
            try
            {
                string msg = string.Empty;
                bool res = _waferBinCodeSettingsSrv.SaveOrUpdateBinColorWafer(binColorToV.binColorWafer, UserId, ref msg);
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
        /// 新增/编辑规则(Lot)
        /// </summary>
        /// <param name="binColorToV"></param>
        /// <returns></returns>
        [HttpPost]
        [Authorize(Roles = "WAFERMAP_BIN|1")]
        public ActionResult SaveOrUpdateBinColorLot(BinColorToV binColorToV)
        {
            Dictionary<string, object> dic = new Dictionary<string, object>
            {
                { CommonConst.ResultKey.IsOk, false},
                { CommonConst.ResultKey.Msg, null }
            };
            try
            {
                string msg = string.Empty;
                bool res = _waferBinCodeSettingsSrv.SaveOrUpdateBinColorLot(binColorToV, UserId, ref msg);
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
        /// 
        /// </summary>
        /// <param name="waferMapCode"></param>
        /// <returns></returns>
        [HttpPost]
        [Authorize(Roles = "WAFERMAP_BIN|1")]
        public ActionResult EnableBinRule(BinColorBase waferMapCode)
        {
            Dictionary<string, object> dic = new Dictionary<string, object>
            {
                { CommonConst.ResultKey.IsOk, false},
                { CommonConst.ResultKey.Msg, null }
            };
            try
            {
                string msg = string.Empty;
                bool res = _waferBinCodeSettingsSrv.EnableBinRule(waferMapCode, UserId, ref msg);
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
        #endregion

        #region 删除
        /// <summary>
        /// 
        /// </summary>
        /// <param name="waferMapCode"></param>
        /// <returns></returns>
        [HttpDelete]
        [Authorize(Roles = "WAFERMAP_BIN|1")]
        public ActionResult DelBinRule(BinColorBase waferMapCode)
        {
            Dictionary<string, object> dic = new Dictionary<string, object>
            {
                { CommonConst.ResultKey.IsOk, false},
                { CommonConst.ResultKey.Msg, null }
            };

            try
            {
                string msg = string.Empty;
                bool res = _waferBinCodeSettingsSrv.DelBinRule(waferMapCode, ref msg);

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
