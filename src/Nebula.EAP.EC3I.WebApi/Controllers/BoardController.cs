using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Nebula.EAP.EC3I.WebApi.Authorization;
using Nebula.EAP.EC3I.WebApi.Services;
using Nebula.Next.Common.Model;
using Nebula.Next.Common.RedisCommon;
using System;
using System.Linq;
using TNT.Engine.WebQuery;

namespace Nebula.EAP.EC3I.WebApi.Controllers {
    /// <summary>
    /// 看板模块相关接口
    /// </summary>
    [ApiController]
    [Route("api/[controller]/[action]")]
    public class BoardController : ControllerBase
    {
        private readonly EptSrv _eptSrv;
        private readonly BoardSrv _boardSrv;

      /// <summary>
      /// 
      /// </summary>
      /// <param name="eptSrv"></param>
      /// <param name="boardSrv"></param>
        public BoardController([FromServices] EptSrv eptSrv, [FromServices] BoardSrv boardSrv) {
            _eptSrv = eptSrv;
            _boardSrv = boardSrv;
        }

        #region 设备效率分析
        /// <summary>
        /// 获取报表模块 设备效率分析数据
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public ActionResult GetEqpTypeEffReport4Board()
        {
            if (_boardSrv.EffData!=null&&_boardSrv.EffData.Count>0&&DateTime.Now.Hour!=9)
            {
                _boardSrv.Eff = false;
                return Ok(_boardSrv.EffData);
            }
            else
            {
                if (_boardSrv.Eff)
                {
                    return Ok(_boardSrv.EffData);
                }
                else
                {
                    _boardSrv.EffData = _boardSrv.GetBoardEffData4Board();
                    _boardSrv.Eff = true;
                    return Ok(_boardSrv.EffData);
                }
              
            }
            
        }

        #endregion

        #region 设备MTBA/MTBF
        /// <summary>
        /// 设备MTBA/MTBF
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public ActionResult GetMtbaReport4Board()
        {
            if (_boardSrv.MtbaData != null && _boardSrv.MtbaData.Count > 0 && DateTime.Now.Hour != 9)
            {
                _boardSrv.Mtba = false;
                return Ok(_boardSrv.MtbaData);
            }
            else
            {
                if (_boardSrv.Mtba)
                {
                    return Ok(_boardSrv.MtbaData);
                }
                else
                {
                    _boardSrv.MtbaData = _boardSrv.GetBoardMTBAData4Board();
                    _boardSrv.Mtba = true;
                    return Ok(_boardSrv.MtbaData);
                }
                
            }
        }
        #endregion

        #region 设备报警统计分析
        /// <summary>
        /// 设备报警统计分析
        /// </summary>
        /// <returns></returns>
        [Authorize(Roles = "BORD_CENTER|1")]
        [HttpGet]
        public ActionResult GetAlarmReport4Board()
        {
            var AlarmData = _eptSrv.GetAlarmReportDate4Board().Values;
            return Ok(AlarmData);
        }

        #endregion

        #region 设备程序对比统计分析

        #endregion

        #region 综合稼动率趋势
        /// <summary>
        /// 综合稼动率趋势
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public ActionResult GetAllOeeReport4Board()
        {
            if (_boardSrv.AllOeeData != null && _boardSrv.AllOeeData.Count > 0 && DateTime.Now.Hour != 9)
            {
                _boardSrv.AllOee = false;
                return Ok(_boardSrv.AllOeeData);
            }
            else
            {
                if (_boardSrv.AllOee)
                {
                    return Ok(_boardSrv.AllOeeData);
                }
                else
                {
                    _boardSrv.AllOeeData = _boardSrv.GetBoardAllOeeData4Board();
                    _boardSrv.AllOee = true; 
                    return Ok(_boardSrv.AllOeeData);
                }
               
            }
        }

        #endregion

        #region 磨划键合装片区域产出分析及日别、年、月、周出货量
        /// <summary>
        /// 磨划键合装片区域产出分析及日别、年、月、周出货量
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public ActionResult GetOutPutReportBoard()
        {
            if(_boardSrv.OutPutSumData != null)
            {
                return Ok(_boardSrv.OutPutSumData);
            }
            else
            {
                _boardSrv.OutPutSumData = _boardSrv.GetOutPutSum();
                return Ok(_boardSrv.OutPutSumData);
            }
        }

        #endregion

        #region 绿灯率统计分析
        /// <summary>
        /// 绿灯率统计分析
        /// </summary>
        /// <returns></returns>
        [Authorize(Roles = "BORD_CENTER|1")]
        [HttpGet]
        public ActionResult GetGreenRateCount()
        {
            var GreenRate = _eptSrv.GetGreenRate4Board().Values;
                return Ok(GreenRate);
        }
        /// <summary>
        /// 绿灯率统计分析
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public ActionResult GetGreenRateDayCount()
        {
            var GreenRate = _eptSrv.GetGreenRateDay4Board().Values;
            return Ok(GreenRate);
        }

        #endregion

    }


}
