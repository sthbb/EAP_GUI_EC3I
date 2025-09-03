using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Nebula.EAP.EC3I.WebApi.Models;
using Nebula.EAP.EC3I.WebApi.Services;
using System;
using System.Linq;
using TNT.Engine;
using TNT.Engine.WebQuery;

namespace Nebula.EAP.EC3I.WebApi.Controllers
{
    /// <summary>
    /// 锁定管理模块相关接口
    /// </summary>
    [ApiController]
    [Route("api/[controller]/[action]")]
    public class InterLockManagementController : ControllerBase
    {
        readonly InterLockSrv _interLockService;
        readonly WebQueryCenter _dataCenter;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="interLockService"></param>
        /// <param name="dataCenter"></param>
        public InterLockManagementController(InterLockSrv interLockService,
            [FromServices] WebQueryCenter dataCenter)
        {

            _dataCenter = dataCenter;
            _interLockService = interLockService;
        }

        /// <summary>
        /// 获取 设备锁定明细
        /// </summary>
        /// <returns></returns>
        [Authorize(Roles = "LOCK_RELEASE|1")]
        [HttpGet]
        public ActionResult GetHoldList(String modelId, String eqpId, String eventTimeStart, String eventTimeEnd)
        {
            var replay = _dataCenter.QueryDataTable("GetHoldInfoList", _dataCenter.GetDefaultVer(),
                ("MODEL_ID", modelId),
                ("EQP_ID", eqpId),
                ("EVENT_TIME_START", eventTimeStart),
                ("EVENT_TIME_END", eventTimeEnd));
            return Ok(replay);
        }

        /// <summary>
        /// 获取 设备锁定历史明细
        /// </summary>
        /// <returns></returns>
        [Authorize(Roles = "LOCK_HIST|1")]
        [HttpGet]
        public ActionResult GetHoldHistoryList(String facId, String eqpType, String modelId, String eqpId, String eventTimeStart, String eventTimeEnd)
        {
            var replay = _dataCenter.QueryDataTable("GetHoldHistList", _dataCenter.GetDefaultVer(),
                ("FAC_ID", facId),
                ("EQP_TYPE", eqpType),
                ("MODEL_ID", modelId),
                ("EQP_ID", eqpId),
                ("EVENT_TIME_START", eventTimeStart),
                ("EVENT_TIME_END", eventTimeEnd));
            return Ok(replay);
        }

        /// <summary>
        /// 解锁
        /// </summary>
        /// <param name="modelId"></param>
        /// <param name="eqpId"></param>
        /// <param name="holdCode"></param>
        /// <param name="alarmId"></param>
        /// <param name="rootCause"></param>
        /// <param name="userName"></param>
        /// <returns></returns>
        [Authorize(Roles = "LOCK_RELEASE|1")]
        [HttpGet]
        public ActionResult ReleaseEqpHoldInfo(string modelId, string eqpId, string holdCode, string alarmId, string rootCause, string userName)
        {
            var replay = _dataCenter.QueryDataTable("GetHoldInfoByHoldCode", _dataCenter.GetDefaultVer(),
                ("EQP_ID", eqpId),
                ("HOLD_CODE", holdCode),
                ("ALARM_ID", alarmId)).ToList<EqpHoldInfo>();
            string result = string.Empty;
            string resultDetail = string.Empty;

            if (replay.Count > 0)
            {
                EqpHoldHist epqHoldHist = FullEqpHoldHist(replay[0], userName, rootCause);
                //先进行解锁再进行将数据更新掉，并生成记录
                _interLockService.SendNormalMessage(eqpId, "ReleaseEqp", "", epqHoldHist, ref result, ref resultDetail);
                return Ok(result == null ? "TimeOut, No Data!" : resultDetail);
            }
            else
            {
                return Ok("此条锁机已被解锁！");
            }
        }

        private static EqpHoldHist FullEqpHoldHist(EqpHoldInfo eqpHoldInfo, string userName, string rootCause)
        {
            EqpHoldHist hist = new()
            {
                EQP_ID = eqpHoldInfo.EQP_ID,
                HOLD_CODE = eqpHoldInfo.HOLD_CODE,
                ALARM_ID = eqpHoldInfo.ALARM_ID,
                LOT_ID = eqpHoldInfo.LOT_ID,
                STRIP_ID = eqpHoldInfo.STRIP_ID,
                ITEM_TYPE = eqpHoldInfo.ITEM_TYPE,
                ITEM_ID = eqpHoldInfo.ITEM_ID,
                EVENT_USER = userName,
                ROOT_CAUSE = rootCause
            };
            /*** 暂时不需要
            //hist.ROOT_ACTION = string.Empty;
            //hist.TIME_KEY = TimeUtil.GetNowDateTime_20();
            //hist.EVENT_NAME = CommonUtil.EVENT_NAME.Release;
            //hist.EVENT_TIME = DateTime.Now;
            */
            return hist;
        }
    }

}
