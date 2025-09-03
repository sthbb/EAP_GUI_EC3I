using System.Collections.Generic;
using System.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Logging;
using Nebula.EAP.EC3I.WebApi.Services;
using Microsoft.Extensions.Options;
using Nebula.EAP.EC3I.WebApi.Models;
using System.Linq;
using System;
using Nebula.Next.Common.Model;
using Nebula.EAP.EC3I.WebApi.Models._ViewEntities;
using TNT.Engine.WebQuery;
using TNT.Engine;
using Nebula.Next.Common.RedisCommon;
using TNT.Engine.Entity;

namespace Nebula.EAP.EC3I.WebApi.Controllers
{
    /// <summary>
    /// 
    /// </summary>
    [ApiController]
    [Route("api/[controller]/[action]")]
    public class EqpListenController : ControllerBase
    {
        private readonly AppSettings _settings;
        private readonly EqpListenSrv _eqpService;
        private readonly WebQueryCenter _dataCenter;
        /// <summary>
        /// 设备监控相关接口
        /// </summary>
        /// <param name="settings"></param>
        /// <param name="eqpService"></param>
        /// <param name="dataCenter"></param>
        public EqpListenController(
            IOptions<AppSettings> settings, EqpListenSrv eqpService,
            [FromServices] WebQueryCenter dataCenter)
        {
            _settings = settings.Value;
            _eqpService = eqpService;
            _dataCenter = dataCenter;
        }
        /// <summary>
        /// 获取设备Fmb数据
        /// </summary>
        /// <param name="eqpType"></param>
        /// <param name="modelId"></param>
        /// <param name="facId"></param>
        /// <returns></returns>
        [Authorize(Roles = "HOME|1")]
        [HttpGet]
        public IActionResult GetFMBQueryData(string eqpType, string modelId, string facId)
        {
            Dictionary<string, object> dic = new Dictionary<string, object>
            {
                { "list", null },
                { CommonConst.ResultKey.IsOk, false },
                { CommonConst.ResultKey.Msg, "" }
            };
            (List<EqpVM> list, List<SelectComboxVM> pieData) = _eqpService.GetFMBQueryData(eqpType, modelId, facId);
            dic["list"] = list;
            dic["pieData"] = pieData;
            dic[CommonConst.ResultKey.IsOk] = true;
            return Ok(dic);
        }
        /// <summary>
        /// 计算OEE
        /// </summary>
        /// <param name="facId"></param>
        /// <param name="eqpType"></param>
        /// <param name="modelId"></param>
        /// <returns></returns>
        [Authorize(Roles = "HOME|1")]
        [HttpGet]
        public IActionResult SearchOEEByModel(string facId,string eqpType,string modelId)
        {
            Dictionary<string, object> dic = new Dictionary<string, object>
            {
                { "list", null },
                { CommonConst.ResultKey.IsOk, false },
                { CommonConst.ResultKey.Msg, "" }
            };
            //查询工站下的设备编号
            var eqpIds = tnt.Select<Eqp>(("EQP_TYPE", eqpType), ("FAC_ID", facId),("MODEL_ID", modelId))?.Select(eqp => eqp.EQP_ID).ToList()??new () ;
            if(eqpIds.Count == 0)
            {
                dic[CommonConst.ResultKey.IsOk] = true;
                dic[CommonConst.ResultKey.Msg] = "OnLine：" + 0 + "台     OEE：0%";
            }
            else
            {
                var list = _eqpService.CalcOEE(facId, eqpType, modelId, eqpIds);
                double? oee = 0;
                double? eqpCount = 0;
                if (list?.Count > 0)
                {
                    oee = list[0].OEE;
                    eqpCount = list[0].DUR_TIME;
                }
                dic[CommonConst.ResultKey.IsOk] = true;
                dic[CommonConst.ResultKey.Msg] = "OnLine：" + eqpCount + "台     OEE：" + ((oee * 100)?.ToString("0.00") ?? "0") + "%";
            }

            return Ok(dic);
        }
        /// <summary>
        /// 获取设备报警记录
        /// </summary>
        /// <param name="eqpId"></param>
        /// <param name="modelId"></param>
        /// <returns></returns>
        [Authorize(Roles = "HOME|1")]
        [HttpGet]
        public IActionResult GetAlarmInfo(string eqpId,string modelId)
        {
            Dictionary<string, object> dic = new Dictionary<string, object>
            {
                { "list", null },
                { CommonConst.ResultKey.IsOk, false },
                { CommonConst.ResultKey.Msg, "" }
            };
            List<AlarmV> list = _eqpService.GetAlarmInfo(eqpId, modelId);
            dic["list"] = list;
            dic[CommonConst.ResultKey.IsOk] = true;
            return Ok(dic);
        }

        /// <summary>
        /// 原TMS监控页面查询接口
        /// </summary>
        /// <param name="eqpType"></param>
        /// <param name="modelId"></param>
        /// <param name="facId"></param>
        /// <returns></returns>
        [HttpGet]
        public IActionResult GetTMSQueryData(string eqpType, string modelId, string facId)
        {
            Dictionary<string, object> dic = new Dictionary<string, object>
            {
                { "list", null },
                { "pieData", null },
                { CommonConst.ResultKey.IsOk, false },
                { CommonConst.ResultKey.Msg, "" }
            };

            (List<EqpLinkEntity> Tmsinfolist, List<SelectComboxVM> pieData1) = _eqpService.GetTMSQueryData(eqpType, modelId, facId);

            dic["list"] = Tmsinfolist;
            dic["pieData"] = pieData1;
            dic[CommonConst.ResultKey.IsOk] = true;
            return Ok(dic);
        }

        /// <summary>
        /// 原TMS查询接口（计算OEE）
        /// </summary>
        /// <param name="eqpType"></param>
        /// <param name="modelId"></param>
        /// <param name="facId"></param>
        /// <returns></returns>
        [HttpGet]
        public IActionResult SearchOEE_TMS(string eqpType, string modelId, string facId)
        {
            Dictionary<string, object> dic = new Dictionary<string, object>
            {
                { "list", null },
                { CommonConst.ResultKey.IsOk, false },
                { CommonConst.ResultKey.Msg, "" }
            };
            List<CustReportTimeV> list = _dataCenter.ProcedureDataTable("UINIT_CHART_CYCLE_TMS", _settings.ConnStr.DataBase.Key,("EQP_TYPE", eqpType), ("MODEL_ID", modelId), ("FAC_ID", string.IsNullOrWhiteSpace(facId) ? "Null" : facId))?.ToList<CustReportTimeV>();
            double? oee = 0;
            double? durTime = 0;
            if (list?.Count > 0)
            {
                oee = list[0].OEE;
                durTime = list[0].DUR_TIME;
            }
            dic["list"] = list;
            dic[CommonConst.ResultKey.IsOk] = true;
            dic[CommonConst.ResultKey.Msg] = "OnLine：" + durTime + "台     OEE：" + ((oee * 100)?.ToString("0.00") ?? "0") + "%";
            return Ok(dic);
        }
    }
}