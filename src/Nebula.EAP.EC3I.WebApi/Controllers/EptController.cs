using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Nebula.EAP.Core.Common.Utilities;
using Nebula.EAP.EC3I.WebApi.Authorization;
using Nebula.EAP.EC3I.WebApi.Models;
using Nebula.EAP.EC3I.WebApi.Models._ViewEntities;
using Nebula.EAP.EC3I.WebApi.Services;
using Nebula.EAP.Models.EAP;
using Nebula.Next.Common.Model;
using Nebula.Next.Common.RedisCommon;
using Nebula.Next.Common.Utilities;
using Newtonsoft.Json.Linq;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using TNT.Engine.WebQuery;
using TNT.Engine;
using Microsoft.AspNetCore.Mvc.RazorPages;
using WebApiExtends.Logging;

namespace Nebula.EAP.EC3I.WebApi.Controllers
{
    /// <summary>
    /// 报表模块相关接口
    /// </summary>
    [ApiController]
    [Route("api/[controller]/[action]")]
    [ApiExplorerSettings(GroupName = "RPT")]
    public class EptController : ControllerBase
    {
        private readonly Log _logger;
        private readonly UserService _userService;
        private readonly EptSrv _eptSrv;
        private readonly CommonService _commonService;
        private readonly Basic _basic;

        /// <summary>
        /// Ept控制器类
        /// </summary>
        /// <param name="userService"></param>
        /// <param name="log"></param>
        /// <param name="eptSrv"></param>
        /// <param name="commonService"></param>
        /// <param name="basic"></param>
        public EptController( UserService userService, [FromServices] Log log, [FromServices] EptSrv eptSrv, 
            CommonService commonService, [FromServices] Basic basic)
        {
            _logger = log;
            _userService = userService;
            _eptSrv = eptSrv;
            _commonService = commonService;
            _basic = basic;
        }

        #region 重复报警锁机
        /// <summary>
        /// 获取报警信息 
        /// </summary>
        /// <param name="modelId"></param>
        /// <param name="alarmId"></param>
        /// <param name="alarmText"></param>
        /// <param name="isSetAction"></param>
        /// <param name="alarmState"></param>
        /// <returns></returns>
        [HttpGet]
        public JsonResult GetAlarmSpec(string modelId, string alarmId, string alarmText, string isSetAction, string alarmState)
        {
            var data = _eptSrv.GetAlarmSpec(modelId, alarmId, alarmText, isSetAction, alarmState)?.AsEnumerable();
            var query = (from x in data
                         select new
                         {
                             EQP_ID = x.EQP_ID,
                             ALARM_ID = x.ALARM_ID,
                             ALARM_TEXT = x.ALARM_TEXT,
                             REPEAT_TIME = x.REPEAT_TIME,
                             REPEAT_COUNT = x.REPEAT_COUNT,
                             REPEAT_UNIT = x.REPEAT_UNIT,
                             REPEAT_ACTION = x.REPEAT_ACTION,
                             APPROVE_STATE = x.APPROVE_STATE,
                             ALARM_VER = x.ALARM_VER,
                             MODEL_ID = x.MODEL_ID
                         });
            return new JsonResult(query);
        }
        /// <summary>
        /// 审核
        /// </summary>
        /// <param name="SPEC"></param>
        /// <returns></returns>
        [HttpGet]
        public ActionResult UpdateAlarmSpec(List<AlarmLockConfig> SPEC)
        {
            try
            {
                _eptSrv.UpdateAlarmSpec(SPEC);
                return Ok();
            }
            catch (Exception e)
            {
                _logger.AddError($"UpdateAlarmSpec Error: {e}");
                return BadRequest();
            }
        }
        /// <summary>
        /// 提出修改或者新增
        /// </summary>
        /// <param name="SPEC"></param>
        /// <returns></returns>
        [HttpGet]
        public ActionResult InsertAlarmSpec(List<AlarmLockConfig> SPEC)
        {
            try
            {
                _eptSrv.InsertAlarmSpec(SPEC);
                return Ok();
            }
            catch (Exception e)
            {
                _logger.AddError($"InsertAlarmSpec Error: {e}");
                return null;
            }
        }
        /// <summary>
        /// 驳回请求，删除审核数据
        /// </summary>
        /// <param name="SPEC"></param>
        /// <returns></returns>
        [HttpGet]
        public ActionResult RejectAlarmSpec(List<AlarmLockConfig> SPEC)
        {
            try
            {
                _eptSrv.RejectAlarmSpec(SPEC);
                return Ok();
            }
            catch (Exception e)
            {
                _logger.AddError($"RejectAlarmSpec Error: {e}");
                throw;
            }
        }
        /// <summary>
        /// 查询审核记录（已弃用）
        /// </summary>
        /// <param name="modelId"></param>
        /// <param name="alarmId"></param>
        /// <returns></returns>
        [HttpGet]
        public DataTable GetAuditState(string modelId, string alarmId)
        {
            var data = _eptSrv.GetAuditState(modelId, alarmId);
            return data;
        }
        /// <summary>
        /// 审核操作
        /// </summary>
        /// <param name="eqpType"></param>
        /// <param name="modelId"></param>
        /// <returns></returns>
        [HttpGet]
        public object AgreeEventPower(String eqpType, String modelId)
        {
            var data = _eptSrv.AgreeEventPower(eqpType, modelId, null)?.AsEnumerable();
            var info = (from x in data
                        select new
                        {
                            AUDIT_TYPE = x["AUDIT_TYPE"].ToString(),
                            AUDIT_MODE = x["AUDIT_MODE"].ToString(),
                            USER_ID = x["USER_ID"].ToString(),
                            USER_NAME = x["USER_NAME"].ToString(),
                            EVENT_USER = x["EVENT_USER"].ToString(),
                            ALARM_STATE = x["ALARM_STATE"].ToString(),
                        });
            var query = new
            {
                info = info.ToList(),
            };
            return query;
        }

        #endregion

        #region 设备OEE查询
        /// <summary>
        /// 设备OEE查询
        /// </summary>
        /// <param name="eqpType"></param>
        /// <param name="modelId"></param>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <param name="facId"></param>
        /// <returns></returns>
        [HttpGet]
        public object GetEqpOeeChartInfo(string eqpType, string modelId, string startTime, string endTime, string facId)
        {
            (EqpDataV result, bool flag) = _eptSrv.GetEqpOeeChartInfo( eqpType, modelId, startTime, endTime, facId);
            Console.WriteLine(flag);
            return result;
        }

        /// <summary>
        /// 获取设备历史
        /// </summary>
        /// <param name="eqpType"></param>
        /// <param name="modelId"></param>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <param name="facId"></param>
        /// <returns></returns>
        [HttpGet]
        public object GetEqpHist(string eqpType, string modelId, string startTime, string endTime, string facId)
        {
            DateTimeFormatInfo dtFormat = new DateTimeFormatInfo();
            dtFormat.ShortDatePattern = "yyyy-MM-dd";
            DateTime start_time = Convert.ToDateTime(startTime, dtFormat);
            DateTime end_time = Convert.ToDateTime(endTime, dtFormat);
            List<EqpHist> eqpList = _commonService.GetEqpHist(eqpType, modelId, facId, start_time.ToString("yyyyMMdd") + "080000", end_time.AddDays(1).ToString("yyyyMMdd") + "080000").ToList<EqpHist>();
            return eqpList;
        }
        /// <summary>
        /// 获取详细设备oee信息
        /// </summary>
        /// <param name="eqpType"></param>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <param name="facId"></param>
        /// <param name="modelId"></param>
        /// <returns></returns>
        [HttpGet]
        public object GetOeeEqpStateHist(string eqpType, string startTime, string endTime, string facId,string modelId)
        {
            (DataTable table, bool flag) = _eptSrv.GetOeeEqpStateHist(eqpType, startTime, endTime, facId, modelId);
            if (!flag)  return BadRequest("没有数据!");
            return JsonUtil.getJson(table);
        }
        #endregion

        #region OEE报表
        /***
        [HttpGet]
        public IActionResult TestControl()
        {
            _eptSrv.TestSrv();
            return Ok();
        }
        **/
        /// <summary>
        /// 获取设备OEE
        /// </summary>
        /// <param name="facId"></param>
        /// <param name="eqpType"></param>
        /// <param name="modelId"></param>
        /// <param name="dataType"></param>
        /// <param name="endTime"></param>
        /// <returns></returns>
        [HttpGet]
        public object GetEqpOeeInfo(string facId, string eqpType, string modelId, ReportTimeRange dataType, string endTime)
        {
            try
            {
                (EqpDataV result, string msg) = _eptSrv.GetEqpOeeInfo(facId, eqpType, modelId, dataType, endTime);
                Console.WriteLine(msg);
                return result;
            }
            catch (Exception ex)
            {
                return BadRequest($"获取OEE报表数据错误{ex.Message}");
            }
        }
        #endregion

        #region 设备时序图
        /// <summary>
        /// 设备时序图数据
        /// </summary>
        /// <param name="facId"></param>
        /// <param name="eqpType"></param>
        /// <param name="modelId"></param>
        /// <param name="eqpId"></param>
        /// <param name="dateTime"></param>
        /// <param name="dateType"></param>
        /// <returns></returns>
        [Authorize(Roles = "EPTGLRBBYHOURREPORT|1")]
        [HttpGet]
        public object GetEqpRunTimePercentageInfo(string facId, string eqpType, string modelId, string eqpId, string dateTime, string dateType)
        {
            try
            {
                (EqpDataV result, string msg) = _eptSrv.GetEqpRunTimePercentageInfo(facId, eqpType, modelId, eqpId, dateTime, dateType);
                Console.WriteLine(msg);
                return result;
            }
            catch (Exception ex)
            {
                _logger.AddError("GetEqpRunTimePercentageInfo=>" + ex);
                return BadRequest("内部错误！" + ex);
            }

        }

        #endregion

        #region 程序参数比对
        /// <summary>
        /// 用RecipeID 查询 该Recipe PARA_ID 及 NG Count
        /// </summary>
        /// <returns></returns>
        [Authorize(Roles = "RECIPEPARACHECKREPORT|1")]
        [HttpGet]
        public IActionResult getRecipeNgListByRecipeId(string recipeId, string facId, string beginTime, string endTime)
        {
            var data = _eptSrv.getRecipeNgListByRecipeId(recipeId, facId, beginTime, endTime);
            return Ok(data);
        }
        /// <summary>
        /// 用RecipeID 查询 该Recipe PARA_ID 及 NG Count
        /// </summary>
        /// <returns></returns>
        [Authorize(Roles = "RECIPEPARACHECKREPORT|1")]
        [HttpGet]
        public IActionResult getRecipeNgListByRecipeIdModelId(string recipeId, string modelId, string facId, string beginTime, string endTime)
        {
            var data = _eptSrv.getRecipeNgListByRecipeIdModelId(recipeId, modelId, facId, beginTime, endTime);
            return Ok(data);
        }
        /// <summary>
        /// 用RecipeID 查询 该Recipe PARA_ID 及 NG Count
        /// </summary>
        /// <returns></returns>
        [Authorize(Roles = "RECIPEPARACHECKREPORT|1")]
        [HttpGet]
        public IEnumerable getRecipeNgListQueryByCriteria(string facId, string eqpType, string modelId, string eqpId, string beginTime, string endTime)
        {
            DateTimeFormatInfo dtFormat = new DateTimeFormatInfo();
            dtFormat.ShortTimePattern = "yy-MM-dd hh:mm:ss";
            beginTime = Convert.ToDateTime(beginTime, dtFormat).ToString("yyyy-MM-dd") + " 08:00:00";
            endTime = Convert.ToDateTime(endTime, dtFormat).AddDays(1).ToString("yyyy-MM-dd") + " 08:00:00";

            var data = _eptSrv.getRecipeNgListQueryByCriteria(facId, eqpType, modelId, eqpId, beginTime, endTime)?.AsEnumerable();
            var query = (from x in data
                         select new
                         {
                             RECIPE_ID = x["RECIPE_ID"].ToString(),
                             MODEL_ID = x["MODEL_ID"].ToString(),
                             COUNT = x["COUNT"].ToString(),
                         });
            return query.ToArray();
        }
        /// <summary>
        /// 程序参数对比导出
        /// </summary>
        /// <param name="facId"></param>
        /// <param name="eqpType"></param>
        /// <param name="modelId"></param>
        /// <param name="eqpId"></param>
        /// <param name="beginTime"></param>
        /// <param name="endTime"></param>
        /// <returns></returns>
        [Authorize(Roles = "RECIPEPARACHECKREPORT|1")]
        [HttpGet]
        public IEnumerable getRecipeNgListInfo(string facId, string eqpType, string modelId, string eqpId, string beginTime, string endTime)
        {
            var data = _eptSrv.getRecipeNgListInfo(facId, eqpType, modelId, eqpId, beginTime, endTime)?.AsEnumerable();
            var query = (from x in data
                         select new
                         {
                             RECIPE_ID = x["RECIPE_ID"].ToString(),
                             MODEL_ID = x["MODEL_ID"].ToString(),
                             EQP_ID = x["EQP_ID"].ToString(),
                             PROD_TYPE = x["PROD_TYPE"].ToString(),
                             PARA_ID = x["PARA_ID"].ToString(),
                             PARA_UNITS = x["PARA_UNITS"].ToString(),
                             PARA_MODE = x["PARA_MODE"].ToString(),
                             TARGET = x["TARGET"].ToString(),
                             LOWER_LIMIT = x["LOWER_LIMIT"].ToString(),
                             UPPER_LIMIT = x["UPPER_LIMIT"].ToString(),
                             CURR_VAL = x["CURR_VAL"].ToString(),
                             RECIPE_VER = x["RECIPE_VER"].ToString(),
                             EVENT_NAME = x["EVENT_NAME"].ToString(),
                             EVENT_TIME = x["EVENT_TIME"].ToString(),
                         });
            return query.ToArray();
        }
        #endregion

        #region TOP10报警
        /// <summary>
        /// 获取Top10报警记录数据
        /// </summary>
        /// <param name="starttime"></param>
        /// <param name="endtime"></param>
        /// <param name="facId"></param>
        /// <param name="step"></param>
        /// <param name="mctype"></param>
        /// <returns></returns>
        [Authorize(Roles = "EPTALARMREPORT|1")]
        [HttpGet]
        public JsonResult GetAlarmReportRequest(string starttime, string endtime, string facId, string step, string mctype)
        {
            return new JsonResult(_eptSrv.GetAlarmReportRequest(starttime, endtime, facId, step, mctype));
        }
        /// <summary>
        /// 获取报警记录
        /// </summary>
        /// <param name="starttime"></param>
        /// <param name="endtime"></param>
        /// <param name="facId"></param>
        /// <param name="step"></param>
        /// <param name="mctype"></param>
        /// <returns></returns>
        [Authorize(Roles = "EPTALARMREPORT|1")]
        [HttpGet]
        public JsonResult GetAlarmReportList(string starttime, string endtime, string facId, string step, string mctype)
        {
            return new JsonResult(_eptSrv.GetAlarmReportList(starttime, endtime, facId, step, mctype));
        }

        /// <summary>
        ///主动获取看板数据
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public ActionResult GetAlarmReport4Board()
        {
            var AlarmData = _eptSrv.GetAlarmReportDate4Board().Values;
            return Ok(AlarmData);
        }



        #endregion

        #region 设备报警记录
        /// <summary>
        /// 获取设备报警记录报表数据
        /// </summary>
        /// <param name="facId"></param>
        /// <param name="eqpType"></param>
        /// <param name="modelId"></param>
        /// <param name="eqpId"></param>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <param name="alarmId"></param>
        /// <param name="alarmLevel"></param>
        /// <returns></returns>
        [HttpGet]
        public object GetEqpAlarmReportByEqp(string facId, string eqpType, string modelId, string eqpId, DateTime startTime, DateTime endTime, string alarmId, string alarmLevel)
        {/***
            string timeFormat = "yyyyMMddHHmmss";
            var data = _eptSrv.getEqpAlarmReportByEqp(facId, startTime.ToString(timeFormat), endTime.ToString(timeFormat), eqpType, modelId, eqpId, alarmId, alarmLevel)?.AsEnumerable(); ***/
            var query = new
            {
                alarm = GetEqpAlarmReportData(facId, eqpType, modelId, eqpId, startTime, endTime, alarmId, alarmLevel)
            };
            return query;
        }

        /// <summary>
        /// 获取设备报警记录报表数据
        /// </summary>
        /// <param name="facId"></param>
        /// <param name="eqpType"></param>
        /// <param name="modelId"></param>
        /// <param name="eqpId"></param>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <param name="alarmId"></param>
        /// <param name="alarmLevel"></param>
        /// <returns></returns>
        private object GetEqpAlarmReportData(string facId, string eqpType, string modelId, string eqpId, DateTime startTime, DateTime endTime, string alarmId, string alarmLevel)
        {
            string timeFormat = "yyyyMMddHHmmss";
            var data = _eptSrv.getEqpAlarmReportByEqp(facId, startTime.ToString(timeFormat), endTime.ToString(timeFormat), eqpType, modelId, eqpId, alarmId, alarmLevel)?.AsEnumerable();
            return data.Select(s => new
            {
                ALARM_ID = s["ALARM_ID"].ToString(),
                EQP_ID = s["EQP_ID"].ToString(),
                ALARM_LEVEL = s["ALARM_LEVEL"].ToString(),
                ALARM_STATE = s["ALARM_STATE"].ToString(),
                ALARM_TEXT = s["ALARM_TEXT"].ToString(),
                EVENT_TIME = s["EVENT_TIME"].ToString(),
                ALARM_DUR = s["ALARM_DUR"].ToString(),
                REPEAT_ALARM = s["REPEAT_ALARM"].ToString(),
                END_TIME = s["END_TIME"].ToString(),
            }).ToList();
        }
        /// <summary>
        /// 获取设备报警记录报表数据
        /// </summary>
        /// <param name="facId"></param>
        /// <param name="eqpType"></param>
        /// <param name="modelId"></param>
        /// <param name="eqpId"></param>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <param name="alarmId"></param>
        /// <param name="alarmLevel"></param>
        /// <returns></returns>
        [HttpGet]
        public object GetEqpAlarmReporChart(string facId, string eqpType, string modelId, string eqpId, DateTime startTime, DateTime endTime, string alarmId, string alarmLevel)
        {
            return GetEqpAlarmReportData(facId, eqpType, modelId, eqpId, startTime, endTime, alarmId, alarmLevel);
        }


        #endregion

        #region 绿灯率时序图
        /// <summary>
        /// 获取绿灯率数据
        /// </summary>
        /// <param name="eqpType"></param>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <param name="pager"></param>
        /// <returns></returns>
        [Authorize(Roles = "GREENRATE|1")]
        [HttpGet]
        public object GetEqpGreenRate(string eqpType, string startTime, string endTime, [FromQuery] Pager pager = default)
        {     //组织路由
            DateTimeFormatInfo dtFormat = new DateTimeFormatInfo();

            dtFormat.ShortDatePattern = "yyyy-MM-dd hh:mm:ss";
            /*** endTime = Convert.ToDateTime(endTime, dtFormat).AddDays(1).ToString("yyyy-MM-dd hh:mm:ss");***/
            string startTimeKey = startTime.Replace("-", "");
            string endTimeKey = endTime.Replace("-", "");

            string startTimeKeya = startTimeKey.Replace(":", "");
            string endTimeKeya = endTimeKey.Replace(":", "");

            string startTimeKeyb = startTimeKeya.Replace(" ", "");
            string endTimeKeyb = endTimeKeya.Replace(" ", "");

            List<BoardGreenRate> data = _eptSrv.getEqpGreenRate(startTimeKeyb, endTimeKeyb, eqpType)?.ToList<BoardGreenRate>();
            var GreenRate = (from x in data
                             select new
                             {
                                 EQP_TYPE = x.EQP_TYPE,
                                 GREEN_RATE = x.GREEN_RATE,
                                 EVENT_TIME = x.EVENT_TIME,
                                 EQP_COUNT = x.EQP_COUNT,
                                 GREEN_COUNT = x.GREEN_COUNT,
                             }) ;
            int total = GreenRate.Count();
            GreenRate = GreenRate.Skip((pager.Page - 1) * pager.Size).Take(pager.Size).ToList();
            return new Dictionary<string, object>
            {
                { CommonConst.ResultKey.IsOk, true },
                { CommonConst.ResultKey.Msg, "查询成功" },
                { CommonConst.ResultKey.RecordsTotal, total},
                { CommonConst.ResultKey.List, GreenRate },
            };
        }

        /// <summary>
        /// 绿灯率时序图数据
        /// </summary>
        /// <param name="eqpType"></param>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <returns></returns>
        [Authorize(Roles = "GREENRATE|1")]
        [HttpGet]
        public IEnumerable GetEqpGreenRateChart(string eqpType, string startTime, string endTime)
        {     //组织路由
            DateTimeFormatInfo dtFormat = new DateTimeFormatInfo();
            dtFormat.ShortDatePattern = "yyyy-MM-dd hh:mm:ss";
            string startTimeKey = startTime.Replace("-", "");
            string endTimeKey = endTime.Replace("-", "");

            string startTimeKeya = startTimeKey.Replace(":", "");
            string endTimeKeya = endTimeKey.Replace(":", "");

            string startTimeKeyb = startTimeKeya.Replace(" ", "");
            string endTimeKeyb = endTimeKeya.Replace(" ", "");

            List<BoardGreenRate> data = _eptSrv.getEqpGreenRate(startTimeKeyb, endTimeKeyb, eqpType)?.ToList<BoardGreenRate>();
            var query = (from x in data select new
                         {
                             EQP_TYPE = x.EQP_TYPE,
                             GREEN_RATE = x.GREEN_RATE,
                             EVENT_TIME = x.EVENT_TIME,
                             EQP_COUNT = x.EQP_COUNT,
                             GREEN_COUNT = x.GREEN_COUNT,
                         });
            return query.ToArray();
        }
        #endregion

        #region OEE查询
        /// <summary>
        /// 获取设备OEE信息
        /// </summary>
        /// <param name="facId"></param>
        /// <param name="eqpType"></param>
        /// <param name="modelId"></param>
        /// <param name="eqpId"></param>
        /// <param name="dataType"></param>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <param name="dataMode"></param>
        /// <returns></returns>
        [HttpGet]
        public object GetEqpOeeInfoC(string facId, string eqpType, string modelId, string eqpId, int dataType,string startTime, string endTime,int dataMode)
        {
            (DataTable tblDatas, bool flag) = _eptSrv.GetEqpOeeInfoC(facId,  eqpType,  modelId,  eqpId,  dataType,  startTime,  endTime,  dataMode);
            if (!flag) return tblDatas;
            JArray table = JsonUtil.getJson(tblDatas);
            EqpDataV result = new EqpDataV()
            {
                TABLE = table,
            };
            return result;
        }
        #endregion

        #region 异常卡控报表
        /// <summary>
        /// 获取异常卡控报表数据
        /// </summary>
        /// <param name="starttime"></param>
        /// <param name="endtime"></param>
        /// <param name="facId"></param>
        /// <param name="eqpType"></param>
        /// <param name="modelId"></param>
        /// <returns></returns>
        [Authorize(Roles = "CHEAKFAILREPORT|1")]
        [HttpGet]
        public IActionResult GetCheckFailReport(string starttime, string endtime, string facId, string eqpType, string modelId)
        {
            return Ok(_eptSrv.GetCheckFailReport( starttime,  endtime,  facId,  eqpType,  modelId));
        }
        /// <summary>
        /// 导出异常卡控报表数据
        /// </summary>
        /// <param name="starttime"></param>
        /// <param name="endtime"></param>
        /// <param name="facId"></param>
        /// <param name="eqpType"></param>
        /// <param name="modelId"></param>
        /// <returns></returns>
        [Authorize(Roles = "CHEAKFAILREPORT|1")]
        [HttpGet]
        public IEnumerable GetCheckFailNameInfoList(string starttime, string endtime, string facId, string eqpType, string modelId)
        {
            var data = _eptSrv.GetCheckFailNameInfoList(CommUtilities.DateTimeToStr8(starttime, 0) + "083000", CommUtilities.DateTimeToStr8(endtime, 3600 * 24) + "083000", eqpType, modelId)?.AsEnumerable();
            var query = (from x in data
                         select new
                         {
                             EQP_ID = x["EQP_ID"].ToString(),
                             MODEL_ID = x["MODEL_ID"].ToString(),
                             EQP_TYPE = x["EQP_TYPE"].ToString(),
                             ABNORMAL_DESC = x["ABNORMAL_DESC"].ToString(),
                             ABNORMAL_MSG = x["ABNORMAL_MSG"].ToString(),
                             ABNORMAL_ID = x["ABNORMAL_ID"].ToString(),
                             LOT_ID = x["LOT_ID"].ToString(),
                             EVENT_TIME = x["EVENT_TIME"].ToString(),
                         });
            return query.ToArray();
        }
        #endregion

        #region 锁机状态
        /// <summary>
        /// 获取设备型号或者设备开关设置信息
        /// </summary>
        /// <param name="eqpType"></param>
        /// <param name="modelId"></param>
        /// <param name="eqpId"></param>
        /// <param name="facId"></param>
        /// <returns></returns>
        [HttpGet]
        public ActionResult GetEqpFunManager(string eqpType, string modelId,string eqpId, string facId)
        {
            try
            {
                var res = _eptSrv.GetEqpFunManager(eqpType, modelId, eqpId, facId).Select(s => new EqpFuncManagerDto
                {
                    EqpType = s.EQP_TYPE,
                    EqpModel = s.MODEL_ID,
                    EqpId = s.EQP_ID,
                    SwitchId = s.SWITCH_ID,
                    SwitchValue = s.SWITCH_VAL
                }).ToList();
                return Ok(res);
            }
            catch (Exception ex)
            {
                return BadRequest($"获取设备型号或者设备开关设置信息错误:{ex.Message}");
            }
            
        }
        /// <summary>
        /// 保存设备开关设置
        /// </summary>
        /// <param name="saveData"></param>
        /// <returns></returns>
        [HttpPost]
        [Authorize(Roles = "EPTLOCKSTATUS|1")]
        public ActionResult SaveEqpLockInfo(EqpFuncManagerSaveDto saveData)
        {
            try
            {
                int eqpCount = _commonService.GetEqpInfo(saveData.EqpId).ToList<Eqp>().Count;
                if (eqpCount == 0)
                {
                    return BadRequest("设备信息不存在，不可修改");
                }
                return Ok(_eptSrv.SaveEqpLockInfo(saveData, _userService.GetUser()) > 0);
            }
            catch (Exception ex)
            {
                return BadRequest($"保存设备开关设置错误:{ex.Message}");
            }
            
        }
        /// <summary>
        /// 批量保存设备开关设置
        /// </summary>
        /// <param name="batchSaveData"></param>
        /// <returns></returns>
        [HttpPost]
        [Authorize(Roles = "EPTLOCKSTATUS|1")]
        public ActionResult SaveBatchEqpLockInfo(EqpFuncManagerBatchSaveDto batchSaveData)
        {
            if (batchSaveData.EqpIds == null || batchSaveData.EqpIds.Count == 0)
            {
                return BadRequest("未添加锁机设备");
            }
            try
            {
                return Ok(_eptSrv.SaveBatchEqpLockInfo(batchSaveData, _userService.GetUser()) > 0);
            }
            catch (Exception ex)
            {
                return BadRequest($"批量保存设备开关设置错误:{ex.Message}");
            }
            
            
        }

        /// <summary>
        /// 获取设备型号对应的开关设置汇总
        /// </summary>
        /// <param name="eqpType"></param>
        /// <param name="modelId"></param>
        /// <param name="facId"></param>
        /// <returns></returns>
        [HttpGet]
        public ActionResult GetModelFunManagerSummary(string eqpType, string modelId, string facId)
        {
            try
            {
                return Ok(_eptSrv.GetModelFunManagerSummary(eqpType, modelId, facId));
            }
            catch (Exception ex)
            {
                return BadRequest($"获取设备型号对应的开关设置汇总:{ex.Message}");
            }
            
        }

        /// <summary>
        /// 获取设备对应的开关设置汇总
        /// </summary>
        /// <param name="eqpType"></param>
        /// <param name="modelId"></param>
        /// <param name="eqpId"></param>
        /// <param name="facId"></param>
        /// <returns></returns>
        [HttpGet]
        public ActionResult GetEqpFunManagerSummary(string eqpType, string modelId, string eqpId, string facId)
        {
            try
            {
                return Ok(_eptSrv.GetEqpFunManagerSummary(eqpType, modelId, eqpId, facId));
            }
            catch (Exception ex)
            {
                return BadRequest($"获取设备对应的开关设置汇总错误:{ex.Message}");
            }
            
        }
        /// <summary>
        /// 删除设备开关设置
        /// </summary>
        /// <param name="eqpId"></param>
        /// <returns></returns>
        [HttpDelete]
        public ActionResult DeleteEqpFuncManager(string eqpId)
        {
            try
            {
                var eqp = _commonService.GetEqpInfo(eqpId).ToList<Eqp>().FirstOrDefault();
                if (eqp != null)
                {
                    return BadRequest("设备真实存在，不可删除");
                }
                return Ok(_eptSrv.DeleteEqpFuncManager(eqpId));
            }
            catch (Exception ex)
            {
                return BadRequest($"删除设备开关设置错误:{ex.Message}");
            }
            
        }

        ///<summary>
        /// 查询已设置指定开关的设备
        /// </summary>
        /// <param name="switchId"></param>
        /// <returns></returns>
        [HttpGet]
        public ActionResult GetSetEqpIds(string switchId)
        {
            try
            {
                return Ok(_eptSrv.GetSetEqpIds(switchId));
            }
            catch (Exception ex)
            {
                return BadRequest($"查询已设置指定开关的设备错误:{ex.Message}");
            }
            
        }

        #endregion

        #region WebQuery管理
        /// <summary>
        /// 查询WEB_QUERY表中的SQL数据
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public IEnumerable getWebQueryList()
        {
            try
            {
                var data = _eptSrv.GetWebQueryList()?.AsEnumerable();
                var query = (from x in data
                             select new
                             {
                                 QueryID = x["QUERY_ID"].ToString(),
                                 QueryStr = x["QUERY_STR"].ToString(),
                                 Version = x["VERSION"].ToString()
                             });
                return query.ToArray();
            }
            catch
            {
                return "";
            }
        }
        /// <summary>
        /// 获取指定QueryId和版本的查询语句
        /// </summary>
        /// <param name="WebQKey"></param>
        /// <param name="Version"></param>
        /// <returns></returns>
        [HttpPost]
        public ActionResult expWebQFun(string WebQKey, string Version)
        {
            try
            {
                var data = _eptSrv.GetWebQuery(WebQKey, Version)?.AsEnumerable();
                var query = (from x in data
                             select new
                             {
                                 QueryID = x["QUERY_ID"].ToString(),
                                 QueryStr = x["QUERY_STR"].ToString(),
                                 Version = x["VERSION"].ToString()
                             });
                return Ok(query);
            }
            catch 
            {
                return null;
            }
        }
        /// <summary>
        /// 删除WebQuery
        /// </summary>
        /// <param name="QueryId"></param>
        /// <param name="Version"></param>
        /// <returns></returns>
        [HttpPost]
        public ActionResult DelWebQuery(string QueryId, string Version)
        {
            try
            {
                _eptSrv.DelWebQuery(QueryId, Version);
                string Key = QueryId + "_" + Version;
                _basic.DelWEBQueryList(Key);
                return Ok();
            }
            catch
            {
                return null;
            }
        }
        /// <summary>
        /// 更新WebQuery
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public ActionResult SaveWebQList()
        {
            try
            {
                string fileKey = Request.Form["fileKey"];
                string fileContent = Request.Form["fileContent"];
                string fileVersion = Request.Form["fileVersion"];
                _eptSrv.UpDateWebQ(fileKey, fileContent);
                fileKey = fileKey + "_" + fileVersion;
                _basic.SetCacheWEBQueryStr(fileKey, fileContent);
                return Ok();

            }
            catch 
            {
                return BadRequest();
            }
        }
        /// <summary>
        /// 根据QueryId查询WEB_QUERY表中的sql语句
        /// </summary>
        /// <param name="QueryId"></param>
        /// <returns></returns>
        [HttpGet]
        public IEnumerable getWebQueryListByQueryId(string QueryId)
        {
            try
            {
                var data = _eptSrv.GetWebQueryListByQueryId(QueryId)?.AsEnumerable();
                var query = (from x in data
                             select new
                             {
                                 QueryID = x["QUERY_ID"].ToString(),
                                 QueryStr = x["QUERY_STR"].ToString(),
                                 Version = x["VERSION"].ToString(),
                                 SqlType = x["SQL_TYPE"].ToString()
                             });
                return query.ToArray();

            }
            catch
            {
                return "";
            }
        }
        #endregion

        #region 新重复报警锁机审核
        /// <summary>
        /// 获取ALARM_SPEC数据
        /// </summary>
        /// <param name="modelId"></param>
        /// <param name="alarmId"></param>
        /// <param name="alarmText"></param>
        /// <param name="start"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        [Authorize(Roles = "ALARM_CONFIG|1")]
        [HttpGet]
        public IActionResult GetInfoFromAlarmSpec(string modelId,string alarmId,string alarmText, int start, int pageSize)
        {
            return  Ok(_eptSrv.getInfoFromAlarmSpec( modelId, alarmId, alarmText, start, pageSize));
        }
        /// <summary>
        ///  获取ALARM_LCK_CONFIG数据
        /// </summary>
        /// <param name="modelId"></param>
        /// <param name="alarmId"></param>
        /// <param name="alarmText"></param>
        /// <param name="approveState"></param>
        /// <param name="start"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        [Authorize(Roles = "ALARM_CONFIG|1")]
        [HttpGet]
        public IActionResult GetInfoFromAlarmLockconfig(string modelId, string alarmId, string alarmText, string approveState, int start, int pageSize)
        {
            return Ok(_eptSrv.GetInfoAlarmLockconfig(modelId, alarmId, alarmText, approveState, start, pageSize));
        }
        /// <summary>
        /// 创建新审核数据
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [Authorize(Roles = "ALARM_CONFIG|1")]
        [HttpPost]
        public IActionResult InsertInfoFromAlarmLockconfig(AlarmLockConfig param)
        {
            return Ok(_eptSrv.InsertInfoFromAlarmLockconfig(param, _userService.GetUser()));
        }
        /// <summary>
        ///获取详细信息
        /// </summary>
        /// <param name="modelId"></param>
        /// <param name="alarmId"></param>
        /// <param name="eqpId"></param>
        /// <param name="alarmVer"></param>
        /// <returns></returns>
        [Authorize(Roles = "ALARM_CONFIG|1")]
        [HttpGet]
        public IActionResult GetAllInfoFromAlarmLockconfig(string modelId, string alarmId, string eqpId, string alarmVer)
        {
            return Ok(_eptSrv.GetAllInfoAlarmLockconfig(modelId, alarmId, eqpId, alarmVer));
        }
        /// <summary>
        /// 审核/锁定重复报警数据
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [Authorize(Roles = "ALARM_CONFIG|1")]
        [HttpPost]
        public IActionResult UpdataAlarmLockconfig(AlarmLockConfig param)
        {
            return Ok(_eptSrv.UpdataAlarmLockconfig(param, _userService.GetUser()));
        }
        /// <summary>
        /// 删除报警信息
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [HttpPost]
        public IActionResult DeleteAlarmLockconfig(AlarmLockConfig param)
        {
            return Ok(_eptSrv.DeleteAlarmLockconfig(param, _userService.GetUser()));
        }
        #endregion
    }


}
