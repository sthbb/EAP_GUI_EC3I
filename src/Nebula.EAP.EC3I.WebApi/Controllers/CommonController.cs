using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Nebula.EAP.EC3I.WebApi.BackgroundTask;
using Nebula.EAP.EC3I.WebApi.Services;
using Nebula.Next.Common.Model;
using System;
using System.Collections;
using System.Collections.Generic;

namespace Nebula.EAP.EC3I.WebApi.Controllers
{
    /// <summary>
    /// 公共接口
    /// </summary>
    [ApiController]
    [Route("api/[controller]/[action]")]
    //[Authorize()]
    public class CommonController : ControllerBase
    {

        private readonly ILogger<EptController> _logger;
        private readonly CommonService commonService;
        private readonly EESQueryToRedis eesQueryToRedis;
        /// <summary>
        /// 
        /// </summary>
        /// <param name="logger"></param>
        /// <param name="commonService"></param>
        /// <param name="eesQueryToRedis"></param>
        public CommonController(ILogger<EptController> logger, CommonService commonService, EESQueryToRedis eesQueryToRedis)
        {
            _logger = logger;
            this.commonService = commonService;
            this.eesQueryToRedis = eesQueryToRedis;
        }

        /// <summary>
        /// 一次性同步WebQuery数据到Redis
        /// </summary>
        /// <returns></returns>
        [AllowAnonymous]
        [HttpGet]
        public IEnumerable SyncWebQuery()
        {
            try
            {
                var sysName = "EC3I";
                this.eesQueryToRedis.InitWebQuery(sysName);
                return "WebQuery已经成功同步到Redis";
            }
            catch (Exception ex)
            {
                return ex.ToString();
            }
        }
        /// <summary>
        /// 获取设备工站
        /// </summary>
        /// <returns></returns>
        //[Authorize(Roles = "HOME|1,CONTROLLOT|1,EPTALARMREPORT|1,EPTGLRBBYHOURREPORT|1,WMMEWIVIEW|1,RECIPE_APPROVE|1")]
        [HttpGet]
        public IEnumerable GetEqpType()
        {
            var data = commonService.GetEqpType(null);
            return commonService.GetComboList(data, "EQP_TYPE");
        }
        /// <summary>
        /// 通过厂别获取设备工站
        /// </summary>
        /// <param name="facId"></param>
        /// <returns></returns>
        [Authorize(Roles = "OEEREPORT|1,EQPOEECHART|1")]
        [HttpGet]
        public IEnumerable GetEqpTypeByFacId(string facId)
        {
            var data = commonService.GetEqpType(facId);
            return commonService.GetComboList(data, "EQP_TYPE");
        }
        /// <summary>
        /// 通过设备工站获取设备
        /// </summary>
        /// <returns></returns>
        [Authorize(Roles = "EPTGLRBBYHOURREPORT|1")]
        [HttpGet]
        public IEnumerable GetEqpModelByType(string eqp_type)
        {
            var data = commonService.GetEqpModelByType(eqp_type, null, null, null);
            return commonService.GetComboList(data, "MODEL_ID");
        }
        /// <summary>
        /// 通过厂别站别获取设备
        /// </summary>
        /// <param name="facId"></param>
        /// <param name="eqpType"></param>
        /// <returns></returns>
        [Authorize(Roles = "HOME|1,EPTALARMREPORT|1,EPTEQPALARMREPORT|1,EQPOEECHART|1,OEEREPORT|1,EPTGLRBBYHOURREPORT|1")]
        [HttpGet]
        public IEnumerable GetEqpModelByTypeByFacId(string facId, string eqpType)
        {
            var data = commonService.GetEqpModelByType(eqpType, null, null, facId);
            return commonService.GetComboList(data, "MODEL_ID");
        }
        /// <summary>
        /// 获取设备
        /// </summary>
        /// <returns></returns>
        [Authorize(Roles = "EPTEQPALARMREPORT|1,EPTGLRBBYHOURREPORT|1")]
        [HttpGet]
        public IEnumerable GetEqpId(string facId, string eqpType, string modelId)
        {
            var data = commonService.GetEqpId(facId, eqpType, modelId);
            return commonService.GetComboList(data, "EQP_ID");
        }
        /// <summary>
        /// 获取设备厂别
        /// </summary>
        /// <returns></returns>
        [Authorize(Roles = "GREENRATE|1")]
        [HttpGet]
        public IEnumerable GetEqpFactory()
        {
            var data = commonService.GetEqpFactory("", "", "");
            return commonService.GetComboList(data, "FAC_ID");
        }

        /// <summary>
        /// 获取厂别
        /// </summary>
        /// <returns></returns>
        [Authorize(Roles = "FACID|1")]
        [HttpGet]
        public IEnumerable GetFactory()
        {
            var data = commonService.GetAllFacID("");
            return commonService.GetComboList(data, "FAC_ID");
        }

        /// <summary>
        /// 获取设备工站信息
        /// </summary>
        /// <returns></returns>
        [Authorize(Roles = "EQPSTATIONINFO|1,EQPTYPE|1")]
        [HttpGet]
        public IEnumerable GetAllEqpTypeInfo()
        {
            var data = commonService.GetAllEqpTypeInfo("");
            return commonService.GetComboList(data, "EQP_TYPE");
        }
        /// <summary>
        /// 获取设备信息
        /// </summary>
        /// <param name="eqpType"></param>
        /// <param name="modelId"></param>
        /// <returns></returns>
        [Authorize(Roles = "EQPSTATIONINFO|1")]
        [HttpGet]
        public IEnumerable GetAllEqpIdInfo(string eqpType, string modelId)
        {
            var data = commonService.GetAllEqpIdInfo(eqpType, modelId);
            return commonService.GetComboList(data, "EQP_ID");
        }
        /// <summary>
        /// 获取报警等级
        /// </summary>
        /// <returns></returns>
        [Authorize(Roles = "EPTEQPALARMREPORT|1")]
        [HttpGet]
        public IEnumerable GetEqpAlarmLevel()
        {
            var data = commonService.GetEqpAlarmLevel();
            return commonService.GetComboList(data, "ALARM_LEVEL");
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="eqpType"></param>
        /// <param name="modelId"></param>
        /// <param name="facId"></param>
        /// <returns></returns>
        [HttpGet]
        public IEnumerable GetEqpFacId(string eqpType, string modelId, string facId)
        {     //组织路由
            var data = commonService.GetEqpFactory(eqpType, modelId, facId);
            if (data == null || data.Rows.Count == 0)
            {
                return new List<string>();
            }
            List<string> list = new List<string>();
            for (int i = 0; i < data.Rows.Count; i++)
            {
                string fac_id = data.Rows[i]["FAC_ID"].ToString();

                if (fac_id == ("FAC_2"))
                {
                    fac_id = "FAC_2_1";
                }
                if (!list.Contains(fac_id))
                {
                    list.Add(fac_id);
                }
            }
            return list;
        }
        /// <summary>
        /// 获取设备树
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public ActionResult GetEqpTree()
        {
            try
            {
                return Ok(commonService.GetEqpTree());
            }
            catch (Exception ex)
            {
                return BadRequest($"获取设备树错误:{ex.Message}");
            }
        }


        #region EAP_EnumDef
        /// <summary>
        /// 获取所有厂别
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public ActionResult GetAllEapFacIdFromEnumDef()
        {
            try
            {
                var res = commonService.GetEnumDefListByEnumId("FAC_ID");

                return Ok(res);
            }
            catch (Exception ex)
            {
                _logger.LogError("GetEnumDefVal Error: {ex}", ex);
                return BadRequest($"获取枚举数据发生异常：{ex}");
            }
        }

        #endregion

    }
}
