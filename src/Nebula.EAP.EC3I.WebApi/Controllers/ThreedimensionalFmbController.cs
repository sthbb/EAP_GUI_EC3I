using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Nebula.EAP.EC3I.WebApi.Models;
using Nebula.EAP.EC3I.WebApi.Models._ViewEntities.ThreedimensionalFmb;
using Nebula.EAP.EC3I.WebApi.Services;
using NPOI.SS.Formula.Functions;
using Org.BouncyCastle.Asn1.Cmp;
using System;
using static Nebula.EAP.EC3I.WebApi.Models.CommonConst;

namespace Nebula.EAP.EC3I.WebApi.Controllers
{
    /// <summary>
    /// 3DFM相关接口
    /// </summary>
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class ThreedimensionalFmbController : ControllerBase
    {
        private readonly ThreedimensionalFmbSrv _threedimenFmbSrv;

        /// <summary>
        /// 3DFM相关接口
        /// </summary>
        /// <param name="threedimenFmbSrv"></param>
        /// <param name="eptSrv"></param>
        public ThreedimensionalFmbController([FromServices] ThreedimensionalFmbSrv threedimenFmbSrv, EptSrv eptSrv)
        {
            _threedimenFmbSrv = threedimenFmbSrv;
        }

        /// <summary>
        /// 获取公司相关信息和工站数据
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public IActionResult GetFacAndEqpTypeInfo()
        { 
            try
            {
                return Ok(_threedimenFmbSrv.GetFacAndEqpTypeInfo());
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        /// <summary>
        /// 获取设备FMB数据
        /// </summary>
        /// <param name="companyCode"></param>
        /// <param name="facId"></param>
        /// <param name="eqpType"></param>
        /// <param name="modelId"></param>
        /// <param name="eqpId"></param>
        /// <returns></returns>
        [HttpGet]
        public IActionResult GetEqpFmbInfo(string companyCode,string facId,string eqpType, string modelId,string eqpId)
        {
            if (string.IsNullOrEmpty(companyCode) || string.IsNullOrEmpty(facId))
            { 
                return BadRequest("参数异常");
            }
            try
            {
                return Ok(_threedimenFmbSrv.GetEqpFmbInfo(companyCode, facId, eqpType, modelId, eqpId));
            }
            catch (Exception ex)
            { 
                return BadRequest(ex.Message);
            }
        }

        /// <summary>
        /// 获取设备状态统计图数据
        /// </summary>
        /// <param name="companyCode"></param>
        /// <param name="facId"></param>
        /// <param name="eqpType"></param>
        /// <param name="modelId"></param>
        /// <returns></returns>
        [HttpGet]
        public IActionResult GetEqpState(string companyCode,string facId,string eqpType, string modelId)
        {
            if (string.IsNullOrEmpty(companyCode) || string.IsNullOrEmpty(facId))
            {
                return BadRequest("参数异常");
            }
            try
            {
                return Ok(_threedimenFmbSrv.GetEqoState(companyCode,facId, eqpType, modelId));
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        /// <summary>
        /// 获取设备时序图数据
        /// </summary>
        /// <param name="companyCode"></param>
        /// <param name="facId"></param>
        /// <param name="eqpType"></param>
        /// <param name="modelId"></param>
        /// <param name="eqpId"></param>
        /// <param name="dateTime"></param>
        /// <param name="dateType"></param>
        /// <returns></returns>
        [HttpGet]
        public IActionResult GetEqpRunTimePercentageInfo(string companyCode,string facId, string eqpType, string modelId, string eqpId, string dateTime, string dateType)
        {
            if (string.IsNullOrEmpty(companyCode)
                || string.IsNullOrEmpty(facId) 
                || string.IsNullOrEmpty(eqpType) 
                || string.IsNullOrEmpty(modelId) 
                || string.IsNullOrEmpty(eqpId) 
                || string.IsNullOrEmpty(dateTime) 
                || string.IsNullOrEmpty(dateType))
            {
                return BadRequest("参数异常");
            }
            try
            {
                var res = _threedimenFmbSrv.GetEqpRunTimePercentageInfo(companyCode,facId, eqpType, modelId, eqpId, dateTime, dateType);
                return Ok(res);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        /// <summary>
        /// 获取单机设备稼动率
        /// </summary>
        /// <param name="companyCode"></param>
        /// <param name="facId"></param>
        /// <param name="eqpType"></param>
        /// <param name="modelId"></param>
        /// <param name="eqpId"></param>
        /// <param name="endTime"></param>
        /// <param name="dataType"></param>
        /// <returns></returns>
        [HttpGet]
        public IActionResult GetEqpOeeInfo(string companyCode,string facId, string eqpType, string modelId, string eqpId, string endTime, ReportTimeRange dataType)
        {
            if (string.IsNullOrEmpty(companyCode)
                ||string.IsNullOrEmpty(facId) 
                || string.IsNullOrEmpty(eqpType) 
                || string.IsNullOrEmpty(modelId) 
                || string.IsNullOrEmpty(eqpId) 
                || string.IsNullOrEmpty(endTime))
            {
                return BadRequest("参数异常");
            }
            try
            {
                var res = _threedimenFmbSrv.GetEqpOeeInfo(companyCode,facId, eqpType, modelId,eqpId,endTime, dataType);
                return Ok(res);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }


        /// <summary>
        /// 获取设备报警信息
        /// </summary>
        /// <param name="companyCode"></param>
        /// <param name="facId"></param>
        /// <param name="eqpType"></param>
        /// <param name="modelId"></param>
        /// <param name="eqpId"></param>
        /// <returns></returns>
        [HttpGet]
        public ActionResult GetEqpAlarmInfo(string companyCode,string facId, string eqpType, string modelId, string eqpId)
        {
            if (string.IsNullOrEmpty(companyCode)||string.IsNullOrEmpty(facId))
            {
                return BadRequest("参数异常");
            }
            try
            {
                return Ok(_threedimenFmbSrv.GetEqpAlarmInfo(companyCode,facId, eqpType, modelId, eqpId));
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        /// <summary>
        /// 获取设备效率分析
        /// </summary>
        /// <param name="companyCode"></param>
        /// <param name="facId"></param>
        /// <param name="eqpType"></param>
        /// <param name="modelId"></param>
        /// <returns></returns>
        [HttpGet]
        public ActionResult GetEqpEfficiency(string companyCode,string facId, string eqpType, string modelId)
        {
            if (string.IsNullOrEmpty(companyCode) || string.IsNullOrEmpty(facId))
            {
                return BadRequest("参数异常");
            }
            try
            {
                return Ok(_threedimenFmbSrv.GetEqpEfficiency(companyCode,facId, eqpType, modelId));
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        /// <summary>
        /// 获取设备MTBF/A
        /// </summary>
        /// <param name="companyCode"></param>
        /// <param name="facId"></param>
        /// <param name="eqpType"></param>
        /// <param name="modelId"></param>
        /// <returns></returns>
        [HttpGet]
        public ActionResult GetEqpMtbfa(string companyCode,string facId, string eqpType, string modelId)
        {
            if (string.IsNullOrEmpty(companyCode) || string.IsNullOrEmpty(facId))
            {
                return BadRequest("参数异常");
            }
            try
            {
                return Ok(_threedimenFmbSrv.GetEqpMtbfa(companyCode,facId, eqpType, modelId));
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        /// <summary>
        /// 获取综合稼动率
        /// </summary>
        /// <param name="companyCode"></param>
        /// <param name="facId"></param>
        /// <param name="eqpType"></param>
        /// <param name="modelId"></param>
        /// <returns></returns>
        [HttpGet]
        public ActionResult GetOee(string companyCode, string facId, string eqpType, string modelId)
        {
            if (string.IsNullOrEmpty(companyCode) || string.IsNullOrEmpty(facId))
            {
                return BadRequest("参数异常");
            }
            try
            {
                return Ok(_threedimenFmbSrv.GetOee(companyCode,facId, eqpType, modelId));
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        /// <summary>
        /// 获取报警统计
        /// </summary>
        /// <param name="companyCode"></param>
        /// <param name="facId"></param>
        /// <param name="eqpType"></param>
        /// <returns></returns>
        [HttpGet]
        public ActionResult GetEqpAlarm(string companyCode, string facId, string eqpType)
        {
            if (string.IsNullOrEmpty(companyCode) || string.IsNullOrEmpty(facId))
            {
                return BadRequest("参数异常");
            }
            try
            {
                return Ok(_threedimenFmbSrv.GetEqpAlarm(companyCode,facId, eqpType));
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        /// <summary>
        /// 获取绿灯率统计
        /// </summary>
        /// <param name="companyCode"></param>
        /// <param name="facId"></param>
        /// <param name="eqpType"></param>
        /// <returns></returns>
        [HttpGet]
        public ActionResult GetGreenLitghtRate(string companyCode, string facId, string eqpType)
        {
            if (string.IsNullOrEmpty(companyCode) || string.IsNullOrEmpty(facId))
            {
                return BadRequest("参数异常");
            }
            try
            {
                return Ok(_threedimenFmbSrv.GetGreenLitghtRate(companyCode,facId, eqpType));
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        /// <summary>
        /// 获取程序对比
        /// </summary>
        /// <param name="companyCode"></param>
        /// <param name="facId"></param>
        /// <param name="eqpType"></param>
        /// <param name="modelId"></param>
        /// <returns></returns>
        [HttpGet]
        public ActionResult GetEqpProgramCheck(string companyCode, string facId, string eqpType, string modelId)
        {
            if (string.IsNullOrEmpty(companyCode) || string.IsNullOrEmpty(facId))
            {
                return BadRequest("参数异常");
            }
            try
            {
                return Ok(_threedimenFmbSrv.GetEqpProgramCheck(companyCode, facId, eqpType, modelId));
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }


    }
}
