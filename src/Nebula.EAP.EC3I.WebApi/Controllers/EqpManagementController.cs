using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Nebula.EAP.EC3I.WebApi.Authorization;
using Nebula.EAP.EC3I.WebApi.Models;
using Nebula.EAP.EC3I.WebApi.Models._ViewEntities;
using Nebula.EAP.EC3I.WebApi.Models.Chart;
using Nebula.EAP.EC3I.WebApi.Services;
using Nebula.EAP.EC3I.WebApi.Utilities;
using Nebula.Next.Common.Model;
using Nebula.Next.Utilities;
using Newtonsoft.Json.Linq;
using NPOI.HSSF.UserModel;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using TNT.Engine;
using TNT.Engine.Utilities;
using TNT.Engine.WebQuery;
using EqpConfig = Nebula.EAP.EC3I.WebApi.Models.EqpConfig;
using Newtonsoft.Json;
using System.Security.Claims;
using WebApiExtends.Logging;
using MathNet.Numerics;

namespace Nebula.EAP.EC3I.WebApi.Controllers
{
    /// <summary>
    /// 设备管理相关接口
    /// </summary>
    [ApiController]
    [Route("api/[controller]/[action]")]
    [ApiExplorerSettings(GroupName = "EQP")]
    public class EqpManagementController : ControllerBase
    {
        private readonly WebQueryCenter _dataCenter;
        private readonly EqpManagementSrv _eqpSrv;
        private readonly UserService _userService;
       
        /// <summary>
        /// 
        /// </summary>
        /// <param name="dataCenter"></param>
        /// <param name="eqpSrv"></param>
        /// <param name="userService"></param>
        public EqpManagementController([FromServices] WebQueryCenter dataCenter, EqpManagementSrv eqpSrv, UserService userService)
        {
            _dataCenter = dataCenter;
            _eqpSrv = eqpSrv;
            _userService = userService;
        }
        /// <summary>
        /// 下拉列表 获得所有设备工站
        /// </summary>
        /// <returns></returns>
        [HttpGet]

        // [Authorize(Roles = "ALARMREPORT|1")]
        public IEnumerable GetAllEqpStation()
        {
            var data = _dataCenter.QueryDataTable("GetEqpType", _dataCenter.GetDefaultVer())?.AsEnumerable();
            var query = (from x in data
                         select new WebEqpStationV
                         {
                             ENUM_ID = x["EQP_TYPE"].ToString(),
                             ENUM_VAL = x["EQP_TYPE"].ToString()
                         });
            return query.ToArray();
        }
       
        /// <summary>
        /// 下拉列表 根据设备工站获取设备类型
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        //13个页面用到暂时注释
       // [Authorize(Roles = "EQPMODEL|1,EQPSTATIONINFO|1,LOCK_RELEASE|1,WB_SWITCH|1,RECIPE_VIEW|1,ABNORMAL_RECORD|1,CHAMBER|1")]
        public ActionResult GetAllEqpModel(String eqpType)
        {
            var replay = _dataCenter.QueryDataTable("GetEqpModelList", "V200_0001", ("MODEL_TYPE", eqpType));
            return Ok(replay);
        }

        /// <summary>
        /// 下拉列表 根据设备工站获取设备类型
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        // [Authorize(Roles = "ALARMREPORT|1")]
        public ActionResult GetAllFacID(string facID)
        {
            var replay = _dataCenter.QueryDataTable("GetAllFacIDList",_dataCenter.GetDefaultVer(), ("FAC_ID", facID));
            return Ok(replay);
        }

        /// <summary>
        /// 下拉列表 根据设备工站获取设备类型
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        //[Authorize("Permission")]
        public ActionResult GetAllEqpTypeInfo(string eqpType)
        {
            var replay = _dataCenter.QueryDataTable("GetEqpTypeList", _dataCenter.GetDefaultVer(), ("EQP_TYPE", eqpType)); 
            return Ok(replay);
        }

        /// <summary>
        /// 设备工站获取小工站数据
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Authorize(Roles = "EQPSTATIONINFO|1,EQPTYPE|1")]
        public ActionResult GetAllEqpStationInfo(string eqpType)
        {
            var replay = _dataCenter.QueryDataTable("GetAllEqpStationInfo", _dataCenter.GetDefaultVer(), ("EQP_TYPE", eqpType));
            return Ok(replay);
        }

        /// <summary>
        /// 保存小工站信息信息
        /// </summary>
        /// <param name="EqpStation"></param>
        /// <returns></returns>
        [Authorize(Roles = "EQPSTATIONINFO|1")]
        [HttpPost]
        public ActionResult SaveOrUpdateEqpStationInfo(EqpStationInfo EqpStation)
        {
            return Ok(_eqpSrv.SaveOrUpdateEqpStationInfo(EqpStation, UserId));
        }

        /// <summary>
        /// 保存工站信息信息
        /// </summary>
        /// <param name="EqpType"></param>
        /// <returns></returns>
        [Authorize(Roles = "EQPTYPE|1")]
        [HttpPost]
        public ActionResult SaveOrUpdateEqpType(EqpTypeInfo EqpType)
        {
            return Ok(_eqpSrv.SaveOrUpdateEqpType(EqpType, UserId));
        }
        /// <summary>
        /// 删除设备工站信息
        /// </summary>
        /// <param name="EqpType"></param>
        /// <returns></returns>
        [Authorize(Roles = "EQPTYPE|1")]
        [HttpPost]
        public ActionResult DeleteEqpTypeInfo(EqpTypeInfo EqpType)
        {
            bool result = tnt.Del<EqpTypeInfo>(("EQP_TYPE", EqpType.EQP_TYPE));
            string msg = result ? "Delete sucess" : "Delete fail";
            return Ok(msg);
        }

        /// <summary>
        /// 删除小工站信息
        /// </summary>
        /// <param name="EqpType"></param>
        /// <returns></returns>
        [Authorize(Roles = "EQPSTATIONINFO|1")]
        [HttpPost]
        public ActionResult DeleteEqpStationInfo(EqpStationInfo EqpType)
        {
            bool result = tnt.Del<EqpStationInfo>(("EQP_TYPE", EqpType.EQP_TYPE), ("EQP_MODEL", EqpType.EQP_MODEL), ("EQP_STATION", EqpType.EQP_STATION), ("EQP_ID", EqpType.EQP_ID));
            string msg = result ? "Delete sucess" : "Delete fail";
            return Ok(msg);
        }

        /// <summary>
        /// 下拉列表 非SECS设备型号
        /// </summary>
        /// <returns></returns>
        [HttpGet]
         [Authorize(Roles = "OVENPARAM|1")]
        public ActionResult GetOvenModeId()
        {
            var replay = _dataCenter.QueryDataTable("GetOvenModeId", _dataCenter.GetDefaultVer());
            return Ok(replay);
        }

        /// <summary>
        /// 下拉列表 获取参数类型
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        //[Authorize(Roles = "ALARMREPORT|1")]
        public ActionResult GetAllEqpParamType(String queryVersion)
        {
            var replay = _dataCenter.QueryDataTable("GetParaType", queryVersion);
            return Ok(replay);
        }
        /// <summary>
        /// 下拉列表 获取参数类型 RECIPE_PARA
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Authorize(Roles = "EQPPARAM|1")]
        public ActionResult GetParamTypeByModelId(String modelId)
        {
            var replay = _dataCenter.QueryDataTable("GetParamTypeByModelId", "V200_0001", ("MODEL_ID", modelId));
            return Ok(replay);
        }
        /// <summary>
        /// 下拉列表 获取参数类型 RECIPE_PARA_GROUP
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Authorize(Roles = "PARAMGROUP|1")]
        public ActionResult GetParamGroupTypeByModelId(String modelId)
        {
            var replay = _dataCenter.QueryDataTable("GetParamTypeByModelId", "V200_0002", ("MODEL_ID", modelId));
            return Ok(replay);
        }

        /// <summary>
        /// 下拉列表 获取参数ID
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Authorize(Roles = "EQPPARAM|1,OVENPARAM|1")]
        public ActionResult GetAllEqpParamId(String modelId)
        {
            var replay = _dataCenter.QueryDataTable("GetParaID", _dataCenter.GetDefaultVer(), ("MODEL_ID", modelId));
            return Ok(replay);
        }

        /// <summary>
        /// 下拉列表 获取产品型号
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        //公共接口
        //[Authorize("Permission")]
        public ActionResult GetProdTypeList()
        {
            var replay = _dataCenter.QueryDataTable("GetProdTypeList", _dataCenter.GetDefaultVer());
            return Ok(replay);
        }

        /// <summary>
        /// 下拉列表 获取参数组
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        //[Authorize("Permission")]
        [Authorize(Roles = "ALARMREPORT|1,PARAMSCALE|1,PARAMSCALEFC|1")]
        public ActionResult GetParamGroupList(String modelId)
        {
            var replay = _dataCenter.QueryDataTable("GetParaGroup", _dataCenter.GetDefaultVer(), ("MODEL_ID", modelId));
            return Ok(replay);
        }

        /// <summary>
        /// 下拉列表 获取配方编号
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Authorize(Roles = "OVENPARAM|1")]
       
        public ActionResult GetOvenRecipeID(String modelId)
        {
            var replay = _dataCenter.QueryDataTable("GetOvenRecpeID", _dataCenter.GetDefaultVer(), ("MODEL_ID", modelId));
            return Ok(replay);
        }

        /// <summary>
        /// 下拉列表 获取配方编号
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Authorize(Roles = "PARAM_CHECKHIST|1")]
        public ActionResult GetRecipeIDList(String modelId)
        {
            var replay = _dataCenter.QueryDataTable("GetRecipeIDDataFromRecipeParaSpec", _dataCenter.GetDefaultVer(), ("MODEL_ID", modelId));
            return Ok(replay);
        }

        /// <summary>
        /// 下拉列表 获取配方状态
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Authorize(Roles = "RECIPE_DOWNLOAD_HIST|1,RECIPE_SETTING_HIST|1")]
        public ActionResult GetRecipeStateList()
        {
            var replay = _dataCenter.QueryDataTable("GetRecipeStateList", _dataCenter.GetDefaultVer(), ("ENUM_ID", "RECIPE_STATE"));
            return Ok(replay);
        }

        /// <summary>
        /// 下拉列表 获取设备错误编码
        /// </summary>
        /// <returns></returns>
        [Authorize(Roles = "ABNORMAL_RECORD|1")]
        [HttpGet]
        public ActionResult GetAbnormalSpec()
        {
            var replay = _dataCenter.QueryDataTable("GetAbnormalSpec", _dataCenter.GetDefaultVer());
            return Ok(replay);
        }
        /// <summary>
        /// 获取所有设备
        /// </summary>
        /// <returns></returns>
        [Authorize(Roles = "RECIPE_VIEW|1,WARMUP_RULE_MGMT|1")]
        [HttpGet]
        public ActionResult GetAllEqp()
        {
            var table = _dataCenter.QueryDataTable("GetAllEqp", _dataCenter.GetDefaultVer());
            return Ok(table);
        }

        /// <summary>
        /// 根据设备类型获取设备列表
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        //[Authorize("")]
        public ActionResult GetAllEqpInfo(String eqpType, String eqpModel)
        {

            var replay = _dataCenter.QueryDataTable("GetEqpList", "V200_0002",
                ("MODEL_ID", eqpModel),
                ("EQP_ID", null));
            return Ok(replay);
        }

        /// <summary>
        /// 根据设备获取设备配置信息列表
        /// </summary>
        /// <returns></returns>
        [Authorize(Roles = "EQPINFO|1")]
        [HttpGet]
        public ActionResult GetAllEqpConfig(String eqpId)
        {
            try
            {
                var replay = _dataCenter.QueryDataTable("GetEqpConfigList", _dataCenter.GetDefaultVer(), ("EQP_ID", eqpId));
                return Ok(replay);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }

        }

        /// <summary>
        /// 根据设备获取控制器地址项列表
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        //[Authorize("Permission")]
        public ActionResult GetAllEqpControlAddress(String eqpId, String modelId)
        {
            var replay = _dataCenter.QueryDataTable("GetEqpAddressMapList", "0002", ("MODEL_ID", modelId), ("EQP_ID", eqpId));

            return Ok(replay);
        }

        /// <summary>
        /// 获取参数组列表
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Authorize(Roles = "EQPPARAM|1,PARAMGROUP|1,PARAMSCALE|1")]
        public ActionResult GetEqpParamGroup(String eqpType, String modelId, String paramType)
        {
            var replay = _dataCenter.QueryDataTable("GetRecipeParaGroupList", _dataCenter.GetDefaultVer(),
            ("EQP_TYPE", eqpType),  ("MODEL_ID", modelId),  ("PARA_TYPE", paramType));
            return Ok(replay);

        }

        /// <summary>
        /// 获取参数信息列表
        /// </summary>
        /// <returns></returns>
        [Authorize(Roles = "EQPPARAM|1")]
        [HttpPost]
        public ActionResult GetAllEqpParamInfo(RecipePara recipePara)
        {
            StringBuilder sb = new StringBuilder();
            sb.Append('%');
            sb.Append(recipePara.PARA_MODE);
            sb.Append('%');

            var replay = _dataCenter.QueryDataTable("GetRecipeParaList", _dataCenter.GetDefaultVer(),
                ("MODEL_ID", recipePara.MODEL_ID), 
                ("PARA_ID", recipePara.PARA_ID), 
                ("PARA_TYPE", recipePara.PARA_TYPE), 
                ("PARA_MODE", sb.ToString()));
            return Ok(replay);
        }


        /// <summary>
        /// 导入参数
        /// </summary>
        /// <returns></returns>
        [Authorize(Roles = "EQPPARAM|1")]
        [HttpPost]

        public ActionResult ImportEqpParamInfo()
        {
            var res = new List<List<string>>();
            var file=Request.Form.Files[0];
            if (file != null)
            { 
                var extesion=Path.GetExtension(file.FileName);
                var stream =file.OpenReadStream();
                res =ExcelUtil.GetExcelData(stream, extesion,1);
                if (res != null && res.Count > 0)
                {
                    //TODO后续再优化批量插入，判断值
                    res.ForEach(r =>
                    {
                        _eqpSrv.SaveOrUpdateEqpParamInfo(new RecipePara
                        {
                            MODEL_ID=r[0],
                            PARA_ID =r[1],
                            PARA_TYPE =r[2],
                            PARA_GROUP =r[3],
                            PARA_NAME =r[4],
                            PARA_DESC =r[5],
                            PARA_ATTR =r[6],
                            PARA_MODE =r[7],
                            PARA_UNITS =r[8],
                            TARGET =r[9],
                            LOWER_LIMIT =r[10],
                            UPPER_LIMIT =r[11],
                            PRIORITY =r[12],
                        });
                    });
                }
            }
            return Ok(res);
        }

        /// <summary>
        /// 获取参数规格列表
        /// </summary>
        /// <returns></returns>
        [Authorize(Roles = "PARAMSCALE|1,PARAMSCALEFC|1,")]
        [HttpPost]
        public ActionResult GetAllEqpParamScale(RecipeParamV recipeParam)
        {
            var replay = _dataCenter.QueryDataTable("GetRecipeParaSpecList", _dataCenter.GetDefaultVer(),
                ("MODEL_ID", recipeParam.MODEL_ID), 
                ("EQP_ID", recipeParam.EQP_ID), 
                ("PROD_TYPE", recipeParam.PROD_TYPE), 
                ("RECIPE_ID", recipeParam.RECIPE_ID), 
                ("PARA_GROUP", recipeParam.PARA_GROUP), 
                ("PARA_ID", recipeParam.PARA_ID), 
                ("PARA_TYPE", recipeParam.PARA_TYPE));
            var res = JsonConvert.SerializeObject(replay, new JsonSerializerSettings { NullValueHandling = NullValueHandling.Include });
            return Ok(res);
        }

        /// <summary>
        /// 获取参数规格绑定的参数信息列表
        /// </summary>
        /// <returns></returns>
        [Authorize(Roles = "EQP_PARAM_MGMT|1,OVENPARAM|1,RECIPE_APPROVE_PRE|1")]
        [HttpGet]
        public ActionResult GetRecipeParamData(String modelId,int currPage,int pagesize)
        {  
            var replay = _eqpSrv.GetRecipeParamData(modelId, currPage, pagesize);
            return Ok(replay);
        }

        /// <summary>
        /// 获取参数规格绑定的参数模板列表
        /// </summary>
        /// <returns></returns> 
        [Authorize(Roles = "PARAMSCALE|1,PARAMSCALEFC|1")]
        [HttpGet]
      
        public ActionResult GetRecipeIDData(String modelId)
        {
            var replay = _dataCenter.QueryDataTable("GetRecipeIDDataFromRecipe", _dataCenter.GetDefaultVer(), ("MODEL_ID", modelId));
            return Ok(replay);
        }

        /// <summary>
        /// 获取Auto参数列表
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        //[Authorize("Permission")]
        public ActionResult GetAutoRecipeParamList(String eqpType, String modelId)
        {
            var replay = _dataCenter.QueryDataTable("GetAutoRecipeParaList", _dataCenter.GetDefaultVer(),
                ("MODEL_ID", modelId));
            return Ok(replay);
        }

        /// <summary>
        /// 获取Auto参数列表
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        //[Authorize("Permission")]
        public ActionResult GetRecipeParamGroupList(String modelId, String paramType)
        {
            var replay = _dataCenter.QueryDataTable("GetRecipeParaGroupList", "0002",("MODEL_ID", modelId),("PARA_TYPE", paramType));
            return Ok(replay);
        }

        /// <summary>
        /// 获取 关键报警属性 attr列表
        /// </summary>
        /// <returns></returns>
        [Authorize(Roles = "ALARMPROPS|1,")]
        [HttpGet]
   
        public ActionResult GetAlarmAttrList(String modelId)
        {
            var replay = _dataCenter.QueryDataTable("GetAlarmAttrList", _dataCenter.GetDefaultVer(), ("MODEL_ID", modelId));
            return Ok(replay);
        }

        /// <summary>
        /// 获取 关键报警属性 alarm列表
        /// </summary>
        /// <returns></returns>
        [Authorize(Roles = "ALARMPROPS|1,PARAMSCALE|1,ALARM_CONFIG|1")]
        [HttpGet]
        public ActionResult GetAlarmSpec(String eqpType, String modelId, String eqpId)
        {
            var replay = _dataCenter.QueryDataTable("GetAlarmSpec", _dataCenter.GetDefaultVer(), ("MODEL_ID", modelId));
            return Ok(replay);
        }

        /// <summary>
        /// 获取 警报规格管理 警报明细列表
        /// </summary>
        /// <returns></returns>
        [Authorize(Roles = "ALARMSCALE|1,")]
        [HttpPost]
        public ActionResult GetAlarmSpecDefine(AlarmSpecV alarmSpecParams)
        {
            var replay = _dataCenter.QueryDataTable("GetAlarmSpecDefine", _dataCenter.GetDefaultVer(),
                ("MODEL_ID", alarmSpecParams.MODEL_ID),
                ("EQP_ID", alarmSpecParams.EQP_ID), 
                ("ALARM_ID", alarmSpecParams.ALARM_ID), 
                ("ALARM_LEVEL", alarmSpecParams.ALARM_LEVEL),
                ("CURR_PAGE", alarmSpecParams.CURR_PAGE),
                ("PAGE_SIZE", alarmSpecParams.PAGE_SIZE));
            return Ok(replay);
        }

        /// <summary>
        /// 获取 烤箱参数管理 oven列表
        /// </summary>
        /// <returns></returns>
        [Authorize(Roles = "OVENPARAM|1,")]
        [HttpGet]
        public ActionResult GetOVENData(String modelId, String recipeId)
        {
            var replay = _dataCenter.QueryDataTable("GetOVENData", _dataCenter.GetDefaultVer(),
                ("MODEL_ID", modelId), ("RECIPE_ID", recipeId));
            return Ok(replay);
        }

        /// <summary>
        /// 获取 设备锁定明细
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        //[Authorize("Permission")]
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
        [HttpGet]
        //[Authorize("Permission")]
        public ActionResult GetHoldHistoryList(String eqpId, String eventTimeStart, String eventTimeEnd)
        {
            var replay = _dataCenter.QueryDataTable("GetHoldHistList", _dataCenter.GetDefaultVer(),
                ("EQP_ID", eqpId), 
                ("EVENT_TIME_START", eventTimeStart),
                ("EVENT_TIME_END", eventTimeEnd));
            return Ok(replay);
        }
        /***
        /// <summary>
        /// 解锁
        /// </summary>
        /// <param name="eqpId"></param>
        /// <param name="eventTimeStart"></param>
        /// <param name="eventTimeEnd"></param>
        /// <returns></returns>
        [HttpPost]
        //[Authorize("Permission")]
        public ActionResult ReleaseEqpHoldInfo(String eqpId, String eventTimeStart, String eventTimeEnd)
        {
            var replay = _dataCenter.QueryDataTable("GetHoldHistList", _dataCenter.GetDefaultVer(),
                ("EQP_ID", eqpId), 
                ("EVENT_TIME_START", eventTimeStart),
                ("EVENT_TIME_END", eventTimeEnd));
            //先进行解锁再进行将数据更新掉，并生成记录，此处缺方法

            return Ok(replay);
        }***/

        /// <summary>
        /// 获取 卡控拦截记录
        /// </summary>
        /// <returns></returns>
        [Authorize(Roles = "ABNORMAL_RECORD|1")]
        [HttpPost]
        public ActionResult GetAbnormalRecordList(RecipePv recipeParams)
        {
            var replay = _dataCenter.QueryDataTable("GetAbnormalRecordList", _dataCenter.GetDefaultVer(),
                ("FAC_ID", recipeParams.FAC_ID), 
                ("EQP_ID", recipeParams.EQP_ID), 
                ("MODEL_ID", recipeParams.MODEL_ID), 
                ("ABNORMAL_TYPE", recipeParams.ABNORMAL_TYPE), 
                ("WORK_FLOW", recipeParams.WORK_FLOW), 
                ("EVENT_TIME_START", recipeParams.EVENT_TIME_START), ("EVENT_TIME_END", recipeParams.EVENT_TIME_END),
                ("CURR_PAGE", recipeParams.CURR_PAGE),
                ("PAGE_SIZE", recipeParams.PAGE_SIZE));
            return Ok(replay);
        }
        /// <summary>
        /// 用于卡控拦截记录页面的数据导出
        /// </summary>
        /// <param name="recipeParams"></param>
        /// <returns></returns>
        [Authorize(Roles = "PARAM_CHECKHIST|1")]
        [HttpPost]
        public ActionResult GetAbnormalRecordListExportData(RecipePv recipeParams)
        {
            var replay = _dataCenter.QueryDataTable("GetAbnormalRecordListExportData", _dataCenter.GetDefaultVer(),
                ("FAC_ID", recipeParams.FAC_ID), 
                ("EQP_ID", recipeParams.EQP_ID), 
                ("MODEL_ID", recipeParams.MODEL_ID), 
                ("ABNORMAL_TYPE", recipeParams.ABNORMAL_TYPE), 
                ("WORK_FLOW", recipeParams.WORK_FLOW), 
                ("EVENT_TIME_START", recipeParams.EVENT_TIME_START), ("EVENT_TIME_END", recipeParams.EVENT_TIME_END));
            return Ok(replay);
        }

        /// <summary>
        /// 获取 参数校验履历列表
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        //[Authorize("Permission")]
        public ActionResult GetRecipeParaCheckHistList(RecipeParamV recipeParam)
        {
            var replay = _dataCenter.QueryDataTable("GetRecipeParaCheckHistList", _dataCenter.GetDefaultVer()
             , ("MODEL_ID", recipeParam.MODEL_ID)
             , ("EQP_ID", recipeParam.EQP_ID)
             , ("RECIPE_ID", recipeParam.RECIPE_ID)
             , ("RECIPE_VER", recipeParam.RECIPE_VER)
             , ("PARA_ID", recipeParam.PARA_ID)
             , ("PARA_TYPE", recipeParam.PARA_TYPE)
             , ("IS_RESULT", recipeParam.IS_RESULT)
             , ("EVENT_TIME_START", recipeParam.EVENT_TIME_START)
             , ("EVENT_TIME_END", recipeParam.EVENT_TIME_END)
             , ("RN", recipeParam.RN)
             , ("PAGE_COUNT", recipeParam.PAGE_COUNT));
            return Ok(replay);
        }
        /// <summary>
        /// 获取 参数校验履历列表 用于报表数据导出
        /// </summary>
        /// <returns></returns>
        [Authorize(Roles = "PARAM_CHECKHIST|1")]
        [HttpPost]
        public ActionResult GetRecipeParaCheckHistListExportData(RecipeParamV recipeParam)
        {
            var replay = _dataCenter.QueryDataTable("GetRecipeParaCheckHistListExportData", _dataCenter.GetDefaultVer()
             , ("MODEL_ID", recipeParam.MODEL_ID)
             , ("EQP_ID", recipeParam.EQP_ID)
             , ("RECIPE_ID", recipeParam.RECIPE_ID)
             , ("RECIPE_VER", recipeParam.RECIPE_VER)
             , ("PARA_ID", recipeParam.PARA_ID)
             , ("PARA_TYPE", recipeParam.PARA_TYPE)
             , ("IS_RESULT", recipeParam.IS_RESULT)
             , ("EVENT_TIME_START", recipeParam.EVENT_TIME_START)
             , ("EVENT_TIME_END", recipeParam.EVENT_TIME_END));
            return Ok(replay);
        }


        /// <summary>
        /// 获取 配方上传履历列表/下载履历列表/配方审核履历列表/配方设置履历列表
        /// </summary>
        /// <returns></returns>
        [Authorize(Roles = "RECIPE_DOWNLOAD_HIST|1,RECIPE_SETTING_HIST|1,RECIPE_UPLOAD_HIST|1")]
        [HttpPost]
        public ActionResult GetRecipeHistList(RecipeParamV recipeParam)
        {
            var hists = _dataCenter.QueryDataTable("GetRecipeHistList", _dataCenter.GetDefaultVer(),
                ("MODEL_ID", recipeParam.MODEL_ID),("EQP_ID", recipeParam.EQP_ID),("RECIPE_ID", recipeParam.RECIPE_ID),("RECIPE_VER", recipeParam.RECIPE_VER),
                ("RECIPE_STATE", recipeParam.RECIPE_STATE),("EVENT_TIME_START", recipeParam.EVENT_TIME_START), ("EVENT_TIME_END", recipeParam.EVENT_TIME_END),
                ("EVENT_NAME", recipeParam.EVENT_NAME),("CURR_PAGE", recipeParam.CURR_PAGE),("PAGE_SIZE", recipeParam.PAGE_SIZE));

            return Ok(hists);
        }
        /// <summary>
        /// 获取 配方上传履历列表/下载履历列表/配方审核履历列表/配方设置履历列表
        /// </summary>
        /// <returns></returns>
        [Authorize(Roles = "RECIPE_DOWNLOAD_HIST|1,RECIPE_SETTING_HIST|1,RECIPE_UPLOAD_HIST|1")]
        [HttpPost]
        public ActionResult GetRecipeHistListExportData(RecipeParamV recipeParam)
        {
            var hists = _dataCenter.QueryDataTable("GetRecipeHistListExportData", _dataCenter.GetDefaultVer(),
                ("MODEL_ID", recipeParam.MODEL_ID), ("EQP_ID", recipeParam.EQP_ID),
                ("RECIPE_ID", recipeParam.RECIPE_ID),  ("RECIPE_VER", recipeParam.RECIPE_VER),
                ("RECIPE_STATE", recipeParam.RECIPE_STATE),("EVENT_TIME_START", recipeParam.EVENT_TIME_START), ("EVENT_TIME_END", recipeParam.EVENT_TIME_END),("EVENT_NAME", recipeParam.EVENT_NAME));
            return Ok(hists);
        }

        /// <summary>
        /// 保存设备类型
        /// </summary>
        /// <param name="eqpModel"></param>
        /// <returns></returns>
        [Authorize(Roles = "EQPMODEL|1")]
        [HttpPost]
        public ActionResult SaveOrUpdateEqpModel(EqpModel eqpModel)
        {
            return Ok(_eqpSrv.SaveOrUpdateEqpModel(eqpModel));
        }

        /// <summary>
        /// 保存设备信息
        /// </summary>
        /// <param name="eqpInfo"></param>
        /// <returns></returns>
        [HttpPost]
        public ActionResult SaveOrUpdateEqpInfo(WebEqpInfoV eqpInfo)
        {
            return Ok(_eqpSrv.SaveOrUpdateEqpInfo(eqpInfo));
        }
        private string UserId { get { return HttpContext.User.Claims.SingleOrDefault(c => c.Type == ClaimTypes.NameIdentifier)?.Value; } }
        /// <summary>
        /// 保存工厂信息
        /// </summary>
        /// <param name="facInfo"></param>
        /// <returns></returns>
        [Authorize(Roles = "FACID|1")]
        [HttpPost]
        public ActionResult SaveOrUpdateFACTORY(Factory facInfo)
        {
            return Ok(_eqpSrv.SaveOrUpdateFACTORY(facInfo, UserId));
        }

        /// <summary>
        /// 保存设备配置信息
        /// </summary>
        /// <param name="eqpConfig"></param>
        /// <returns></returns>
        [Authorize(Roles = "EQPINFO|1")]
        [HttpPost]
        public ActionResult SaveOrUpdateEqpConfig(EqpConfig eqpConfig)
        {
            string userId = _userService.GetUser();
            return Ok(_eqpSrv.SaveOrUpdateEqpConfig(eqpConfig, userId));
        }

        /// <summary>
        /// 保存设备控制器地址项
        /// </summary>
        /// <param name="eqpControlAddress"></param>
        /// <returns></returns>
        [HttpPost]
        public ActionResult SaveOrUpdateEqpControlAddress(EqpAddressMap eqpControlAddress)
        {
            return Ok(_eqpSrv.SaveOrUpdateEqpControlAddress(eqpControlAddress));
        }

        /// <summary>
        /// 保存参数组
        /// </summary>
        /// <param name="eqpParamGroup"></param>
        /// <returns></returns>
        [Authorize(Roles = "PARAMGROUP|1")]
        [HttpPost]
        public ActionResult SaveOrUpdateEqpParamGroup(RecipeParaGroup eqpParamGroup)
        {
            return Ok(_eqpSrv.SaveOrUpdateEqpParamGroup(eqpParamGroup));
        }

        /// <summary>
        /// 保存参数信息
        /// </summary>
        /// <param name="eqpParamInfo"></param>
        /// <returns></returns>
        [Authorize(Roles = "EQPPARAM|1")]
        [HttpPost]
        public ActionResult SaveOrUpdateEqpParamInfo(RecipePara eqpParamInfo)
        {   
            return Ok(_eqpSrv.SaveOrUpdateEqpParamInfo(eqpParamInfo));
        }

        /// <summary>
        /// 保存参数规格
        /// </summary>
        /// <param name="eqpParamScale"></param>
        /// <returns></returns>
        [Authorize(Roles = "PARAMSCALE|1,PARAMSCALEFC|1")]
        [HttpPost]
        public ActionResult SaveOrUpdateEqpParamScale(RecipeParaSpec eqpParamScale)
        {
            return Ok(_eqpSrv.SaveOrUpdateEqpParamScale(eqpParamScale));
        }

        /// <summary>
        /// 批量保存参数规格
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        [Authorize(Roles = "PARAMSCALE|1")]
        [HttpPost]
        public ActionResult BatchInsertRecipeParamSpec(JObject data)
        {
            return Ok(_eqpSrv.BatchInsertRecipeParamSpec(data));
        }

        /// <summary>
        /// 保存Auto参数
        /// </summary>
        /// <param name="recipeParam"></param>
        /// <returns></returns>
        [HttpPost]
        public ActionResult SaveOrUpdateAutoParam(RecipeParamV recipeParam)
        {
            return Ok(_eqpSrv.SaveOrUpdateAutoParam(recipeParam));
        }

        /// <summary>
        /// 保存关键报警属性
        /// </summary>
        /// <param name="alarmAttr"></param>
        /// <returns></returns>
        [Authorize(Roles = "ALARMPROPS|1")]
        [HttpPost]
        public ActionResult SaveOrUpdateAlarmAttr(AlarmAttr alarmAttr)
        {
            return Ok(_eqpSrv.SaveOrUpdateAlarmAttr(alarmAttr));
        }
        /// <summary>
        /// 保存关键报警属性
        /// </summary>
        /// <param name="alarmspec"></param>
        /// <returns></returns>
        [Authorize(Roles = "ALARMSCALE|1")]
        [HttpPost]
        public ActionResult SaveOrUpdateAlarmSpec(AlarmSpec alarmspec)
        {
            alarmspec.EDIT_TIME= DateTime.Now;
            alarmspec.EDIT_USER= _userService.GetUser();
            return Ok(_eqpSrv.SaveOrUpdateAlarmSpec(alarmspec));
        }
        /// <summary>
        /// 保存警报规格
        /// </summary>
        /// <param name="alarmspec"></param>
        /// <returns></returns>
        [Authorize(Roles = "ALARM_CONFIG|1")]
        [HttpPost]
        public ActionResult InsertOrUpdateAlarmSpec(AlarmSpec alarmspec)
        {
            return Ok(_eqpSrv.InsertOrUpdateAlarmSpec(alarmspec));
        }
        /// <summary>
        /// 保存烤箱配方参数
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        [Authorize(Roles = "OVENPARAM|1")]
        [HttpPost]
        public ActionResult SaveOrUpdateOvenData(JObject data)
        {
            return Ok(_eqpSrv.SaveOrUpdateOvenData(data,_userService.GetUser()));
        }

        /// <summary>
        /// 删除设备类型
        /// </summary>
        /// <param name="eqpModel"></param>
        /// <returns></returns>
        [Authorize(Roles = "EQPMODEL|1")]
        [HttpPost]
        public ActionResult DeleteEqpModel(EqpModel eqpModel)
        {
            bool result = tnt.Del<EqpModel>(("MODEL_ID", eqpModel.MODEL_ID));
            string msg = result ? "Delete sucess" : "Delete fail";
            return Ok(msg);
        }

        /// <summary>
        /// 删除厂别相关信息
        /// </summary>
        /// <param name="fACTORY"></param>
        /// <returns></returns>
        [Authorize(Roles = "FACID|1")]
        [HttpPost]
        public ActionResult DeleteFACTORY(Factory fACTORY)
        {
            bool result = tnt.Del<Factory>(("FAC_ID", fACTORY.FAC_ID));
            string msg = result ? "Delete sucess" : "Delete fail";
            return Ok(msg);
        }

        /// <summary>
        /// 删除设备相关信息
        /// </summary>
        /// <param name="eqp"></param>
        /// <returns></returns>
        [HttpPost]
        public ActionResult DeleteEqpInfo(Eqp eqp)
        {
            bool result = tnt.Del<Eqp>(("EQP_ID", eqp.EQP_ID));
            string msg = result ? "Delete sucess" : "Delete fail";
            return Ok(msg);
        }

        /// <summary>
        /// 删除设备配置相关信息
        /// </summary>
        /// <param name="eqpConfig"></param>
        /// <returns></returns>
        [Authorize(Roles = "EQPINFO|1")]
        [HttpPost]
        public ActionResult DeleteEqpConfig(EqpConfig eqpConfig)
        {
            bool result = tnt.Del<EqpConfig>(
                ("EQP_ID", eqpConfig.EQP_ID),
                ("CONFIG_TYPE", eqpConfig.CONFIG_TYPE),
                ("CONFIG_ITEM", eqpConfig.CONFIG_ITEM));
            string msg = result ? "Delete sucess" : "Delete fail";

            return Ok(msg);
        }

        /// <summary>
        /// 删除控制器地址项
        /// </summary>
        /// <param name="eqpAddressMap"></param>
        /// <returns></returns>
        [HttpPost]
        public ActionResult DeleteEqpControlAddress(EqpAddressMap eqpAddressMap)
        {
            bool result = tnt.Del<EqpAddressMap>(
               ("EQP_ID", eqpAddressMap.EQP_ID),
                ("MODEL_ID", eqpAddressMap.MODEL_ID),
                ("ITEM_ID", eqpAddressMap.ITEM_ID));
            string msg = result ? "Delete sucess" : "Delete fail";
            return Ok(msg);
        }

        /// <summary>
        /// 删除参数组信息
        /// </summary>
        /// <param name="recipeParaGroup"></param>
        /// <returns></returns>
        [Authorize(Roles = "PARAMGROUP|1")]
        [HttpPost]
        public ActionResult DeleteParamGroupInfo(RecipeParaGroup recipeParaGroup)
        {
            bool result = tnt.Del<RecipeParaGroup>(
              ("MODEL_ID", recipeParaGroup.MODEL_ID),
                ("PARA_TYPE", recipeParaGroup.PARA_TYPE),
                ("PARA_GROUP", recipeParaGroup.PARA_GROUP));
            string msg = result? "Delete sucess" : "Delete fail";
            return Ok(msg);
        }

        /// <summary>
        /// 删除参数信息
        /// </summary>
        /// <param name="recipeParam"></param>
        /// <returns></returns>
        [Authorize(Roles = "EQPPARAM|1")]
        [HttpPost]
        public ActionResult DeleteParamInfo(RecipePara recipeParam)
        {
            bool result = tnt.Del<RecipePara>(
              ("MODEL_ID", recipeParam.MODEL_ID),
                ("PARA_ID", recipeParam.PARA_ID));
            string msg = result  ? "Delete sucess" : "Delete fail";
            return Ok(msg);
        }

        /// <summary>
        /// 删除参数规格
        /// </summary>
        /// <param name="recipeParamSpec"></param>
        /// <returns></returns>
        [Authorize(Roles = "PARAMSCALE|1,PARAMSCALEFC|1")]
        [HttpPost]
        public ActionResult DeleteParamScale(RecipeParaSpec recipeParamSpec)
        {
            bool result = tnt.Del<RecipeParaSpec>(
             ("RECIPE_ID", recipeParamSpec.RECIPE_ID),
                ("MODEL_ID", recipeParamSpec.MODEL_ID),
                ("EQP_ID", recipeParamSpec.EQP_ID),
                ("PARA_ID", recipeParamSpec.PARA_ID));
            string msg = result ? "Delete sucess" : "Delete fail";
            return Ok(msg);
        }
        /// <summary>
        /// auto参数管理删除参数规格
        /// </summary>
        /// <param name="recipeParam"></param>
        /// <returns></returns>
        [HttpPost]
        public ActionResult DeleteAutoParam(RecipeParamV recipeParam)
        {
            bool result = tnt.Del<RecipePara>(
            ("MODEL_ID", recipeParam.MODEL_ID),
              ("PARA_ID", recipeParam.PARA_ID));
            string msg = result ? "Delete sucess" : "Delete fail";

            return Ok(msg);
        }

        /// <summary>
        /// 删除警报规格
        /// </summary>
        /// <param name="alarmspec"></param>
        /// <returns></returns>
        [Authorize(Roles = "ALARMSCALE|1")]
        [HttpPost]
        public ActionResult DeleteAlarmSpec(AlarmSpec alarmspec)
        {
            bool result = tnt.Del<AlarmSpec>(
             ("ALARM_ID", alarmspec.ALARM_ID),
             ("MODEL_ID", alarmspec.MODEL_ID),
             ("EQP_ID", alarmspec.EQP_ID));
            string msg = result ?"Delete sucess" : "Delete fail";
            return Ok(msg);
        }
        /// <summary>
        /// 删除警报信息
        /// </summary>
        /// <param name="alarm"></param>
        /// <returns></returns>
        [Authorize(Roles = "ALARMSCALE|1")]
        [HttpPost]
        public ActionResult DeleteAlarmInfo(Alarm alarm)
        {
            bool result = tnt.Del<Alarm>(("ALARM_ID", alarm.ALARM_ID),("EQP_ID", alarm.EQP_ID));
            string msg = result ? "Delete sucess" : "Delete fail";
            return Ok(msg);
        }
        /// <summary>
        /// 删除关键报警属性
        /// </summary>
        /// <param name="alarmAttr"></param>
        /// <returns></returns>
        [Authorize(Roles = "ALARMPROPS|1")]
        [HttpPost]
        public ActionResult DeleteAlarmAttrInfo(AlarmAttr alarmAttr)
        {
            bool result = tnt.Del<AlarmAttr>(("MODEL_ID", alarmAttr.MODEL_ID), ("ALARM_ID", alarmAttr.ALARM_ID));
            string msg = result  ? "Delete sucess" : "Delete fail";
            return Ok(msg);
        }

        /// <summary>
        /// 删除烤箱相关参数规格
        /// </summary>
        /// <param name="recipeParamSpec"></param>
        /// <returns></returns>
        [Authorize(Roles = "OVENPARAM|1")]
        [HttpPost]
        public ActionResult DeleteOvenDataInfo(RecipeParaSpec recipeParamSpec)
        {
            bool result = tnt.Del<RecipeParaSpec>(("RECIPE_ID", recipeParamSpec.RECIPE_ID),
                ("MODEL_ID", recipeParamSpec.MODEL_ID),
                ("PARA_ID", recipeParamSpec.PARA_ID));
            //删除配方草稿表信息   
            _ = tnt.Del<RecipeDraft>(("RECIPE_ID", recipeParamSpec.RECIPE_ID),
                ("MODEL_ID", recipeParamSpec.MODEL_ID),
                ("EQP_ID", recipeParamSpec.EQP_ID),
                ("PROD_TYPE", recipeParamSpec.PROD_TYPE),
                ("RECIPE_VER", recipeParamSpec.RECIPE_VER)
                );
            string msg = result ? "Delete sucess" : "Delete fail";
            return Ok(msg);
        }


        /// <summary>
        /// 设备报警记录
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [Authorize(Roles = "ALARMREPORT|1")]
        [HttpPost]
        public ActionResult GetAlarmHistList(AlarmHistV param)
        {
            Dictionary<string, object> dic = new Dictionary<string, object>
            {
                { CommonConst.ResultKey.IsOk,false },
                { CommonConst.ResultKey.Msg, null},
                { "list", null },
                { "total" , null }
            };
            try
            {
                var list = _dataCenter.QueryDataTable("GetAlarmHistList", _dataCenter.GetDefaultVer(),
                    ("EQP_ID", param.EQP_ID), 
                    ("EQP_TYPE", param.EQP_TYPE), ("MODEL_ID", param.MODEL_ID),
                    ("EVENT_TIME_START", param.EVENT_TIME_START),
                    ("EVENT_TIME_END", param.EVENT_TIME_END)
                    ).ToList<AlarmHistV>();

                dic[CommonConst.ResultKey.IsOk] = true;
                dic["list"] = list;
            }
            catch
            {
                dic[CommonConst.ResultKey.IsOk] = false;
            }
            return Ok(dic);
        }

        /// <summary>
        /// 设备状态历史记录
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [Authorize(Roles = "EQPSTATEHIST|1")]
        [HttpPost]
        public ActionResult GetEQPHistList(EqpHist param)
        {
            Dictionary<string, object> dic = new Dictionary<string, object>
            {
                { CommonConst.ResultKey.IsOk, false },
                { CommonConst.ResultKey.Msg, null },
                { "list" , null },
                { "total" , 0 }
            };
            try
            {
                var list = _dataCenter.QueryDataTable("GetEQPHistList", "V200_0002",
                    ("MODEL_ID", param.MODEL_ID), 
                    ("EQP_TYPE", param.EQP_TYPE), 
                    ("EQP_ID", param.EQP_ID), 
                    ("EVENT_TIME_START", param.EVENT_TIME_START), ("EVENT_TIME_END", param.EVENT_TIME_END),
                    ("CURR_PAGE", param.CURR_PAGE), ("PAGE_SIZE", param.PAGE_SIZE))?.ToList<EqpHist>();

                if (list?.Count > 0)
                    dic["total"] = list[0].TOTAL;

                dic["list"] = list;
                dic[CommonConst.ResultKey.IsOk] = true;
            }
            catch
            {
                dic[CommonConst.ResultKey.IsOk] = false;
            }
            return Ok(dic);
        }

        /// <summary>
        /// 看板报警统计
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public JsonResult GetCurBoardAlarm()
        {
            Dictionary<string, TodayAlarmCount> dicBoardChartData = _eqpSrv.GetCurBoardAlarm();
            return new JsonResult(dicBoardChartData.Select(d => d.Value).ToArray());
        }

        #region 新增方法 配方上传-前道
        /// <summary>
        /// 通过厂别获取设备工站信息
        /// </summary>
        /// <returns></returns>
        [Authorize(Roles = "ALARMPROPS|1,RECIPE_APPROVE_PRE|1")]
        [HttpGet]
        public IEnumerable GetAllEqpTypeInFact()
        {
            var eqpTypeCmbx = tnt.Select<EqpModel>().Select(o => new { o.MODEL_TYPE }).Distinct().AsEnumerable().Select(eqpMdl => new SelectComboxVM() { value = eqpMdl.MODEL_TYPE, label = eqpMdl.MODEL_TYPE }).Distinct().ToList();
            return eqpTypeCmbx;
        }
        /// <summary>
        /// 获取设备类型信息
        /// </summary>
        /// <param name="eqpType"></param>
        /// <returns></returns>
        [Authorize(Roles = "RECIPE_APPROVE_PRE|1")]
        [HttpGet]
        public IEnumerable GetAllEqpModelInFact(string eqpType)
        {
            var eqpModelCmbx = tnt.Select<EqpModel>().ToList();
            return eqpModelCmbx.Where<EqpModel>(eqpMdl => eqpMdl.MODEL_TYPE == eqpType).Select(eqpMdl => new SelectComboxVM() { value = eqpMdl.MODEL_ID, label = eqpMdl.MODEL_ID }).Distinct().ToList();

        }
        /// <summary>
        /// 获取设备信息
        /// </summary>
        /// <param name="eqpType"></param>
        /// <param name="modelId"></param>
        /// <returns></returns>
        [Authorize(Roles = "RECIPE_APPROVE_PRE|1")]
        [HttpGet]
        public IEnumerable GetAllEqpIdInFact(string eqpType, string modelId)
        {
            var eqpIdCmbx = tnt.Select<Eqp>(("EQP_TYPE", eqpType), ("MODEL_ID", modelId)).ToList();
            return eqpIdCmbx.Select(eqp => new SelectComboxVM() { value = eqp.EQP_ID, label = eqp.EQP_ID }).Distinct().ToList();

        }
        #endregion

        #region 设备版本管理
        /// <summary>
        /// 下拉列表 获得部分设备工站 设备版本管理
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Authorize(Roles = "EQPUPGRADELIST|1")]
        public ActionResult GetPartEqpStation()
        {
            var data = _dataCenter.QueryDataTable("GetEqpType", "V200_0003");
            return Ok(data);
        }
        /// <summary>
        /// 下拉列表 获得部分设备工站 设备版本管理
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Authorize(Roles = "EQPUPGRADELIST|1")]
        public ActionResult GetPartSoftVersion(string modelId, string eqpId)
        {
            var data = _dataCenter.QueryDataTable("GetPartSoftVersion", "V200_0001", ("MODEL_ID", modelId), ("EQP_ID", eqpId));
            return Ok(data);
        }
        /// <summary>
        ///  设备版本管理 上表数据获取
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Authorize(Roles = "EQPUPGRADELIST|1")]
        public ActionResult GetEQPLatestUpgrade(string modelId,string eqpId ,string softVersion)
        {
            var data = _dataCenter.QueryDataTable("GetEQPLatestUpgrade", "V200_0001", ("MODEL_ID", modelId), ("EQP_ID", eqpId), ("SOFT_VERSION", softVersion));
            return Ok(data);
        }
        /// <summary>
        ///  设备版本管理 下表数据获取
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Authorize(Roles = "EQPUPGRADELIST|1")]
        public ActionResult GetEQPUpgradeHist(string modelId, string eqpId)
        {
            var data = _dataCenter.QueryDataTable("GetEQPUpgradeHist", "V200_0001", ("MODEL_ID", modelId), ("EQP_ID", eqpId));
            var eqpUpgradeHist = data.ToList().OrderByDescending(o => o.EVENT_TIME).ToList();
            return Ok(eqpUpgradeHist);
        }
        /// <summary>
        /// 更新设备版本数据
        /// </summary>
        /// <param name="eqpUpgradeHist"></param>
        /// <returns></returns>
        [Authorize(Roles = "EQPUPGRADELIST|1")]
        [HttpPost]
        public ActionResult updateEqpUpgradeHist(EqpUpgradeHist eqpUpgradeHist)
        {
            eqpUpgradeHist.EVENT_TIME = DateTime.Now;
            eqpUpgradeHist.EVENT_USER= _userService.GetUser();
            return Ok(_eqpSrv.updateEqpUpgradeHist(eqpUpgradeHist));
        }
        /// <summary>
        /// 批量 更新设备版本数据
        /// </summary>
        /// <param name="eqpUpgradeHist"></param>
        /// <returns></returns>
        [Authorize(Roles = "EQPUPGRADELIST|1")]
        [HttpPost]

        public IActionResult batchUpdateEqpUpgradeHist(List<EqpUpgradeHist> eqpUpgradeHist)
        {
            string userId= _userService.GetUser();
            return Ok(_eqpSrv.batchUpdateEqpUpgradeHist(eqpUpgradeHist,userId));
        }
        #endregion
        #region controlLot修改
        /// <summary>
        /// 表 获得设备controlLot相关信息 
        /// </summary>
        /// <returns></returns>
        [Authorize(Roles = "CONTROLLOT|1")]
        [HttpGet]
        public ActionResult GetEqpInfo(string modelId, string eqpId, [FromQuery] Pager pager = default)
        {
            var list = _dataCenter.QueryDataTable("GetEQPList", "V200_0003",
                ("EQP_ID", eqpId),
                ("MODEL_ID", modelId))?.ToList();
            int total = list.Count;
            list = list.Skip((pager.Page - 1) * pager.Size).Take(pager.Size).ToList();
            return Ok(new Dictionary<string, object>
            { 
                { CommonConst.ResultKey.IsOk, true },
                { CommonConst.ResultKey.Msg, "查询成功" },
                { CommonConst.ResultKey.RecordsTotal, total },
                { CommonConst.ResultKey.List, list },
            });
        }
        /// <summary>
        /// 更新controlLot信息
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [Authorize(Roles = "CONTROLLOT|1")]
        [HttpPost]
        public IActionResult UpdateEqpInfo(Eqp param)
        {
            return Ok(_eqpSrv.UpdateEqpInfo(param));
        }

        #endregion



    }

}
