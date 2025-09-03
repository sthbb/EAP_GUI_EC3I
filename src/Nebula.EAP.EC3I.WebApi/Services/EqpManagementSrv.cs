using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Nebula.EAP.EC3I.WebApi.Authorization;
using Nebula.EAP.EC3I.WebApi.Models;
using Nebula.EAP.EC3I.WebApi.Models._ViewEntities;
using Nebula.EAP.EC3I.WebApi.Models.Chart;
using Nebula.EAP.EC3I.WebApi.Utilities;
using Nebula.Next.Common.Model;
using Nebula.Next.Common.Utilities;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using TNT.Engine;
using TNT.Engine.Utilities;
using TNT.Engine.WebQuery;
using EqpConfig = Nebula.EAP.EC3I.WebApi.Models.EqpConfig;
using System.Text;
using static Nebula.EAP.EC3I.WebApi.Models.CommonConst;

namespace Nebula.EAP.EC3I.WebApi.Services
{
    /// <summary>
    /// 设备管理模块服务
    /// </summary>
    public class EqpManagementSrv
    {
        private readonly WebQueryCenter _dataCenter;
        private readonly AppSettings _settings;
        
        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="dataCenter"></param>
        /// <param name="settings"></param>
        public EqpManagementSrv([FromServices] WebQueryCenter dataCenter, IOptions<AppSettings> settings)
        {
            _dataCenter = dataCenter;
            _settings = settings.Value;
        }

        /// <summary>
        /// 保存/更新 设备类型
        /// </summary>
        /// <param name="eqpModel"></param>
        /// <returns></returns>
        public string SaveOrUpdateEqpModel(EqpModel eqpModel)
        {
            EqpModel model = tnt.Select<EqpModel>(("MODEL_ID", eqpModel.MODEL_ID))?.FirstOrDefault();
            bool result = false;
            string msg = "";
            if (model != null)
            {
                //MODEL_TYPE 、MODEL_TYPE 不更新
                eqpModel.MODEL_TYPE = model.MODEL_TYPE;
                eqpModel.MODEL_DESC = model.MODEL_DESC;
                result = tnt.Update<EqpModel>(eqpModel);
                msg = result ? "Update sucess" : "Update fail";
            }
            else
            {
                result = tnt.Insert<EqpModel>(eqpModel);
                msg = result ? "Insert sucess" : "Insertfail";
            }
            return msg;
        }

        /// <summary>
        /// 保存/更新 工厂信息
        /// </summary>
        /// <param name="fACTORY"></param>
        /// <param name="user"></param>
        /// <returns></returns>
        public string SaveOrUpdateFACTORY(Factory fACTORY,string user)
        {
            Factory factory = tnt.Select<Factory>(("FAC_ID", fACTORY.FAC_ID))?.FirstOrDefault();
            bool result = false;
            string msg = "";
            if (factory != null)
            {
                //FAC_ID  不更新
                fACTORY.FAC_ID = factory.FAC_ID;
                fACTORY.EVENT = "UPDATE";
                fACTORY.EDIT_TIME = DateTime.Now;
                fACTORY.EDIT_USER = user;
                result = tnt.Update<Factory>(fACTORY);
                msg = result ? "Update sucess" : "Update fail";
            }
            else
            {
                fACTORY.EVENT = "CREATE";
                fACTORY.CREATE_TIME = DateTime.Now;
                fACTORY.CREATE_USER = user;
                result = tnt.Insert<Factory>(fACTORY);
                msg = result ? "Insert sucess" : "Insertfail";
            }
            return msg;
        }

        /// <summary>
        /// 保存/更新 工站信息
        /// </summary>
        /// <param name="eQP_TYPE"></param>
        /// <param name="user"></param>
        /// <returns></returns>
        public string SaveOrUpdateEqpType(EqpTypeInfo eQP_TYPE, string user)
        {
            EqpTypeInfo eQP_TYPE_ = tnt.Select<EqpTypeInfo>(("EQP_TYPE", eQP_TYPE.EQP_TYPE))?.FirstOrDefault(); 
            bool result = false;
            string msg = "";
            if (eQP_TYPE_ != null)
            {
                //FAC_ID  不更新
                eQP_TYPE.EQP_TYPE = eQP_TYPE_.EQP_TYPE;
                eQP_TYPE.EVENT = "UPDATE";
                eQP_TYPE.EDIT_TIME = DateTime.Now;
                eQP_TYPE.EDIT_USER = user;
                result = tnt.Update<EqpTypeInfo>(eQP_TYPE);
                msg = result ? "Update sucess" : "Update fail";
            }
            else
            {
                eQP_TYPE.EVENT = "CREATE";
                eQP_TYPE.CREATE_TIME = DateTime.Now;
                eQP_TYPE.CREATE_USER = user;
                result = tnt.Insert<EqpTypeInfo>(eQP_TYPE);
                msg = result ? "Insert sucess" : "Insertfail";
            }
            return msg;
        }

        //public string SaveOrUpdateEqpStationInfo(EQP_STATION_INFO eQP_STATION, string user)
        //{//
        //    EQP_STATION_INFO eQP_STATION_ = tnt.Select<EQP_STATION_INFO>(("EQP_ID", eQP_STATION.EQP_ID), ("EQP_MODEL", eQP_STATION.EQP_MODEL),("EQP_TYPE", eQP_STATION.EQP_TYPE),("EQP_STATION", eQP_STATION.EQP_STATION))?.FirstOrDefault()
        //    bool result = false
        //    string msg = ""
        //    if //(eQP_STATION_ != null)
        //    {//
        //        //FAC_ID  不更新
        //        eQP_STATION.EQP_ID = eQP_STATION_.EQP_ID
        //        eQP_STATION.EQP_MODEL = eQP_STATION_.EQP_MODEL
        //        eQP_STATION.EQP_TYPE = eQP_STATION_.EQP_TYPE
        //        eQP_STATION.EQP_STATION = eQP_STATION_.EQP_STATION
        //        eQP_STATION.EVENT = "UPDATE"
        //        eQP_STATION.EDIT_TIME = DateTime.Now
        //        eQP_STATION.EDIT_USER = user
        //        result = tnt.Update<EQP_STATION_INFO>(eQP_STATION)
        //        msg = result ? "Update sucess" : "Update fail"
        //    }//
        //    else
        //    {//
        //        eQP_STATION.EVENT = "CREATE"
        //        eQP_STATION.CREATE_TIME = DateTime.Now
        //        eQP_STATION.CREATE_USER = user
        //        result = tnt.Insert<EQP_STATION_INFO>(eQP_STATION)
        //        msg = result ? "Insert sucess" : "Insertfail"
        //    }//
        //    return msg
        //}//

        /// <summary>
        /// 保存/更新 小工站信息信息
        /// </summary>
        /// <param name="EqpStation"></param>
        /// <param name="user"></param>
        /// <returns></returns>
        public string SaveOrUpdateEqpStationInfo(EqpStationInfo EqpStation, string user)
        {
            EqpStationInfo eqpStation = tnt.Select<EqpStationInfo>(("EQP_MODEL", EqpStation.EQP_MODEL), ("EQP_TYPE", EqpStation.EQP_TYPE),("EQP_ID",EqpStation.EQP_ID))?.FirstOrDefault();
            bool result = false;
            string msg = "";

            var eqpStationInfo = EqpStation;

            if (eqpStation == null)
            {
                //新增
                eqpStationInfo.EVENT = "CREATE";
                eqpStationInfo.CREATE_TIME = DateTime.Now;
                eqpStationInfo.CREATE_USER = user;
                result = tnt.Insert<EqpStationInfo>(eqpStationInfo);
                msg = result ? "Insert sucess" : "Insertfail";
            }
            else //if (eQP_STATION.EQP_MODEL == eqpStation.EQP_MODEL && eQP_STATION.EQP_TYPE == eqpStation.EQP_TYPE) 
            {
                var helper = new TransactionHelper();
        
                //编辑
 
                eqpStationInfo.EVENT = "UPDATE";
                eqpStationInfo.EDIT_TIME = DateTime.Now;
                eqpStationInfo.EDIT_USER = user;              


                helper.AddDeleteTrans<EqpStationInfo>(eqpStation);
                helper.AddInsertTrans<EqpStationInfo>(eqpStationInfo); 
                msg = helper.RunTransaction() > 0 ? "Update sucess" : "Update fail";
            }
            return msg;
        }

        /// <summary>
        /// 保存/更新 设备信息
        /// </summary>
        /// <param name="eqpInfo"></param>
        /// <returns></returns>
        public string SaveOrUpdateEqpInfo(WebEqpInfoV eqpInfo)
        {
            var _arrEqpInfo = TntUtility.ModelToValueTuple(eqpInfo, true);
            Eqp eqp = tnt.Select<Eqp>(("EQP_ID", eqpInfo.EQP_ID))?.FirstOrDefault();
            string msg = "";
            if (eqp != null)
            {
                //因WebEqpInfo里只传入了EQP小部分栏位，匹配更新EQP所有栏位稍麻烦点，所以在此不用tnt.Update<>()
                var _dicEqpInfo = TntUtility.ValueTupleToDictionary(_arrEqpInfo);
                _dicEqpInfo.Remove("EQP_ID");
                int result = TntExtend.ExecuteUpdate(_settings.ConnStr.DataBase.Key, "EQP", _dicEqpInfo, ("EQP_ID", eqpInfo.EQP_ID));
                msg = result > 0 ? "Update sucess" : "Update fail";
            }
            else
            {
                int result = TntExtend.ExecuteInsert(_settings.ConnStr.DataBase.Key, "EQP", _arrEqpInfo);
                msg = result > 0 ? "Insert sucess" : "Insertfail";
            }
            return msg;
        }

        /// <summary>
        /// 保存/更新 设备配置信息
        /// </summary>
        /// <param name="eqpConfig"></param>
        /// <param name="userId"></param>
        /// <returns></returns>
        public string SaveOrUpdateEqpConfig(EqpConfig eqpConfig ,string userId)
        {
            EqpConfig entity = tnt.Select<EqpConfig>(("EQP_ID", eqpConfig.EQP_ID),
                ("CONFIG_TYPE", eqpConfig.CONFIG_TYPE),
                ("CONFIG_ITEM", eqpConfig.CONFIG_ITEM))?.FirstOrDefault();

            string msg = "";
            eqpConfig.EVENT_USER=userId;
            eqpConfig.EVENT_TIME=DateTime.Now;
            if (entity != null)
            {
                //entity.CONFIG_DESC = eqpConfig.CONFIG_DESC
                //entity.CONFIG_VAL = eqpConfig.CONFIG_VAL
                bool result = tnt.Update<EqpConfig>(eqpConfig);
                msg = result ? "Update sucess" : "Update fail";
            }
            else
            {
                //新增时要判断配置项是否重复
                bool isExist = tnt.IsExits<EqpConfig>(("EQP_ID",eqpConfig.EQP_ID),("CONFIG_TYPE",eqpConfig.CONFIG_TYPE),("CONFIG_ITEM",eqpConfig.CONFIG_ITEM));
                if (isExist)
                {
                    msg = "一个设备只能配置一个IP、PORT、DEVICE值";
                }
                else
                {
                    bool result = tnt.Insert<EqpConfig>(eqpConfig);
                    msg = result ? "Insert sucess" : "Insertfail";
                }
            }
            return msg;
        }

        /// <summary>
        /// 保存/更新 设备控制器地址项
        /// </summary>
        /// <param name="eqpControlAddress"></param>
        /// <returns></returns>
        public string SaveOrUpdateEqpControlAddress(EqpAddressMap eqpControlAddress)
        {
            EqpAddressMap entity = tnt.Select<EqpAddressMap>(("EQP_ID", eqpControlAddress.EQP_ID),
                ("MODEL_ID", eqpControlAddress.MODEL_ID),
                ("ITEM_ID", eqpControlAddress.ITEM_ID))?.FirstOrDefault();
            string msg = "";
            if (entity != null)
            {
                bool result = tnt.Update<EqpAddressMap>(eqpControlAddress);
                msg = result ? "Update sucess" : "Update fail";
            }
            else
            {
                bool result = tnt.Insert<EqpAddressMap>(eqpControlAddress);
                msg = result ? "Insert sucess" : "Insertfail";
            }
            return msg;
        }

        /// <summary>
        /// 保存/更新 参数组
        /// </summary>
        /// <param name="eqpParamGroup"></param>
        /// <returns></returns>
        public string SaveOrUpdateEqpParamGroup(RecipeParaGroup eqpParamGroup)
        {
            RecipeParaGroup entity = tnt.Select<RecipeParaGroup>(("MODEL_ID", eqpParamGroup.MODEL_ID),
                ("PARA_TYPE", eqpParamGroup.PARA_TYPE),
                ("PARA_GROUP", eqpParamGroup.PARA_GROUP))?.FirstOrDefault();

            bool result = false;
            string msg = "";
            if (entity != null)
            {
                result = tnt.Update<RecipeParaGroup>(eqpParamGroup);
                msg = result ? "Update sucess" : "Update fail";
            }
            else
            {
                result = tnt.Insert<RecipeParaGroup>(eqpParamGroup);
                msg = result ? "Insert sucess" : "Insertfail";
            }
            return msg;
        }

        /// <summary>
        /// 保存/更新 参数信息
        /// </summary>
        /// <param name="eqpParamInfo"></param>
        /// <returns></returns>
        public string SaveOrUpdateEqpParamInfo(RecipePara eqpParamInfo)
        {
            var _arrEqpParamInfo = TntUtility.ModelToValueTuple(eqpParamInfo, true);

            RecipePara entity = tnt.Select<RecipePara>(("MODEL_ID", eqpParamInfo.MODEL_ID),
                ("PARA_ID", eqpParamInfo.PARA_ID),
                ("PARA_TYPE", eqpParamInfo.PARA_TYPE),
                ("PARA_GROUP", eqpParamInfo.PARA_GROUP))?.FirstOrDefault();

            int result = 0;
            string msg = "";
            if (entity != null)
            {
                Dictionary<string, object> dicWhere = new Dictionary<string, object>();
                dicWhere.Add("MODEL_ID", eqpParamInfo.MODEL_ID);
                dicWhere.Add("PARA_TYPE", eqpParamInfo.PARA_TYPE);
                dicWhere.Add("PARA_GROUP", eqpParamInfo.PARA_GROUP);
                dicWhere.Add("PARA_ID", eqpParamInfo.PARA_ID);
                var _arrWhere = TntUtility.DictionaryToValueTuple(dicWhere);

                var _dicEqpParamInfo = TntUtility.ValueTupleToDictionary(_arrEqpParamInfo);
                _dicEqpParamInfo.Remove("MODEL_ID");
                _dicEqpParamInfo.Remove("PARA_TYPE");
                _dicEqpParamInfo.Remove("PARA_GROUP");
                _dicEqpParamInfo.Remove("PARA_ID");

                result = TntExtend.ExecuteUpdate(_settings.ConnStr.DataBase.Key, "RECIPE_PARA", _dicEqpParamInfo, _arrWhere);
                msg = result > 0 ? "Update sucess" : "Update fail";
            }
            else
            {
                result = TntExtend.ExecuteInsert(_settings.ConnStr.DataBase.Key, "RECIPE_PARA", _arrEqpParamInfo);
                msg = result > 0 ? "Insert sucess" : "Insertfail";
            }
            return msg;
        }

        /// <summary>
        /// 保存/更新 参数规格
        /// </summary>
        /// <param name="eqpParamScale"></param>
        /// <returns></returns>
        public string SaveOrUpdateEqpParamScale(RecipeParaSpec eqpParamScale)
        {
            var _arrEqpParamScale = TntUtility.ModelToValueTuple(eqpParamScale, true);
            var _dicEqpParamScale = TntUtility.ValueTupleToDictionary(_arrEqpParamScale);

            RecipeParaSpec entity = tnt.Select<RecipeParaSpec>(
                ("RECIPE_ID", eqpParamScale.RECIPE_ID),
                ("MODEL_ID", eqpParamScale.MODEL_ID),
                ("EQP_ID", eqpParamScale.EQP_ID),
                ("PARA_ID", eqpParamScale.PARA_ID),
                ("PROD_TYPE", eqpParamScale.PROD_TYPE))?.FirstOrDefault();

             RecipeParaSpecHist recipe_para_spec_hist = new RecipeParaSpecHist();
                    recipe_para_spec_hist.TIME_KEY = TimeUtil.GetNowDateTime_20();
                    recipe_para_spec_hist.RECIPE_ID = eqpParamScale.RECIPE_ID;
                    recipe_para_spec_hist.MODEL_ID = eqpParamScale.MODEL_ID;//默认值，可修改
                    recipe_para_spec_hist.EQP_ID = eqpParamScale.EQP_ID;//默认值，可修改
                    recipe_para_spec_hist.PROD_TYPE = eqpParamScale.PROD_TYPE;//默认值，可修改
                    recipe_para_spec_hist.PARA_GROUP = eqpParamScale.PARA_GROUP;
                    recipe_para_spec_hist.PARA_TYPE = eqpParamScale.PARA_TYPE;
                    recipe_para_spec_hist.PARA_NAME = eqpParamScale.PARA_NAME;
                    recipe_para_spec_hist.PARA_ID = eqpParamScale.PARA_ID;
                    recipe_para_spec_hist.PARA_ATTR = eqpParamScale.PARA_ATTR;
                    recipe_para_spec_hist.PARA_MODE = eqpParamScale.PARA_MODE;
                    recipe_para_spec_hist.PARA_UNITS = eqpParamScale.PARA_UNITS;
                    recipe_para_spec_hist.TARGET = eqpParamScale.TARGET ;
                    recipe_para_spec_hist.LOWER_LIMIT = eqpParamScale.LOWER_LIMIT;
                    recipe_para_spec_hist.UPPER_LIMIT = eqpParamScale.UPPER_LIMIT;
                    recipe_para_spec_hist.RECIPE_VER =  eqpParamScale.RECIPE_VER;
                    recipe_para_spec_hist.UPDATE_USER = eqpParamScale.UPDATE_USER;
                    recipe_para_spec_hist.UPDATE_TIME = DateTime.Now;
                    recipe_para_spec_hist.PROD_ID = eqpParamScale.PROD_ID ?? "ALL";
                    recipe_para_spec_hist.PROC_PKG_ID = eqpParamScale.PROC_PKG_ID ?? "ALL";
                    recipe_para_spec_hist.CUST_ID = eqpParamScale.CUST_ID ?? "ALL";
            string msg;
            if (entity != null)
            {
                Dictionary<string, object> dicWhere = new()
                {
                    { "RECIPE_ID", eqpParamScale.RECIPE_ID },
                    { "MODEL_ID", eqpParamScale.MODEL_ID },
                    { "EQP_ID", eqpParamScale.EQP_ID },
                    { "PARA_ID", eqpParamScale.PARA_ID },
                    { "PROD_TYPE", eqpParamScale.PROD_TYPE }
                };
                var _arrWhere = TntUtility.DictionaryToValueTuple(dicWhere);
                //主键信息不需要更新，去除
                _dicEqpParamScale.Remove("RECIPE_ID");
                _dicEqpParamScale.Remove("MODEL_ID");
                _dicEqpParamScale.Remove("EQP_ID");
                _dicEqpParamScale.Remove("PARA_ID");
                _dicEqpParamScale.Remove("PROD_TYPE");
                _dicEqpParamScale["UPDATE_TIME"] = DateTime.Now;

                int resultData = TntExtend.ExecuteUpdate(_settings.ConnStr.DataBase.Key, "RECIPE_PARA_SPEC", _dicEqpParamScale, _arrWhere);


                msg = resultData > 0 ? "Update sucess" : "Update fail";

            }
            else
            {
                var paramData = tnt.Select<RecipePara>(("MODEL_ID", eqpParamScale.MODEL_ID), ("PARA_ID", eqpParamScale.PARA_ID));
                if (paramData == null || paramData.Count < 1)
                {
                    msg = "Insertfail,参数管理中没有此参数的基础数据";
                }
                else
                {
                    RecipeParaSpec recipe_para_spec = new()
                    {
                        RECIPE_ID = eqpParamScale.RECIPE_ID,
                        MODEL_ID = eqpParamScale.MODEL_ID,//默认值，可修改
                        EQP_ID = eqpParamScale.EQP_ID,//默认值，可修改
                        PROD_TYPE = eqpParamScale.PROD_TYPE,//默认值，可修改
                        PARA_GROUP = paramData[0].PARA_GROUP,
                        PARA_TYPE = paramData[0].PARA_TYPE,
                        PARA_NAME = paramData[0].PARA_NAME,
                        PARA_ID = paramData[0].PARA_ID,
                        PARA_ATTR = paramData[0].PARA_ATTR,
                        PARA_MODE = eqpParamScale.PARA_MODE ?? paramData[0].PARA_MODE,
                        PARA_UNITS = paramData[0].PARA_UNITS,
                        TARGET = eqpParamScale.TARGET ?? paramData[0].TARGET,
                        LOWER_LIMIT = eqpParamScale.LOWER_LIMIT ?? paramData[0].LOWER_LIMIT,
                        UPPER_LIMIT = eqpParamScale.UPPER_LIMIT ?? paramData[0].UPPER_LIMIT,
                        RECIPE_VER = eqpParamScale.RECIPE_VER,
                        UPDATE_USER = eqpParamScale.UPDATE_USER,
                        UPDATE_TIME = DateTime.Now
                    };
                    bool flag = tnt.Insert<RecipeParaSpec>(recipe_para_spec);
                    msg = flag ? "Insert sucess" : "Insertfail";
                    //历史表数据更新
                    recipe_para_spec_hist.PARA_GROUP = paramData[0].PARA_GROUP;
                    recipe_para_spec_hist.PARA_TYPE = paramData[0].PARA_TYPE;
                    recipe_para_spec_hist.PARA_NAME = paramData[0].PARA_NAME;
                    recipe_para_spec_hist.PARA_ID = paramData[0].PARA_ID;
                    recipe_para_spec_hist.PARA_ATTR = paramData[0].PARA_ATTR;
                    recipe_para_spec_hist.PARA_MODE = eqpParamScale.PARA_MODE ?? paramData[0].PARA_MODE;
                    recipe_para_spec_hist.PARA_UNITS = paramData[0].PARA_UNITS;
                    recipe_para_spec_hist.TARGET = eqpParamScale.TARGET ?? paramData[0].TARGET;
                    recipe_para_spec_hist.LOWER_LIMIT = eqpParamScale.LOWER_LIMIT ?? paramData[0].LOWER_LIMIT;
                    recipe_para_spec_hist.UPPER_LIMIT = eqpParamScale.UPPER_LIMIT ?? paramData[0].UPPER_LIMIT;

                }
            }
            if (msg.Contains("success")|| msg.Contains("sucess")){
                tnt.Insert<RecipeParaSpecHist>(recipe_para_spec_hist);
            }
            return msg;
        }

        /// <summary>
        /// 批量保存参数规格
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        public StringBuilder BatchInsertRecipeParamSpec(JObject data)
        {
            StringBuilder msg = new StringBuilder("");
            List<RecipeParaSpec> recipeParamSpecList = data["importData"].ToObject<List<RecipeParaSpec>>();
            //数据库WEB_QUERY中没有BatchInsertRecipeParaSpec相关sql
            for (int i = 0; i < recipeParamSpecList.Count; i++)
            {
                string result = SaveOrUpdateEqpParamScale(recipeParamSpecList[i]);
                if (result.Contains("fail"))
                {
                    if (msg.Length != 0)
                    {
                        msg.Append("以下参数导入失败:\r\n");
                    }
                   msg.Append("RECIPE = ").Append(recipeParamSpecList[i].RECIPE_ID).Append(";PARA_NAME=").Append(recipeParamSpecList[i].PARA_NAME).Append(",错误原因:").Append(result).Append("\r\n");
                }
            }
            return msg;
        }

        /// <summary>
        /// 保存/更新 Auto参数
        /// </summary>
        /// <param name="recipeParam"></param>
        /// <returns></returns>
        public string SaveOrUpdateAutoParam(RecipeParamV recipeParam)
        {
            var _arrAutoParam = TntUtility.ModelToValueTuple(recipeParam, true);
            var _dicAutoParam = TntUtility.ValueTupleToDictionary(_arrAutoParam);

            RecipePara entity = tnt.Select<RecipePara>(("MODEL_ID", recipeParam.MODEL_ID), ("PARA_ID", recipeParam.PARA_ID))?.FirstOrDefault();
            int result = 0;
            string msg = "";
            if (entity != null)
            {
                Dictionary<string, object> dicWhere = new Dictionary<string, object>();
                dicWhere.Add("MODEL_ID", recipeParam.MODEL_ID);
                dicWhere.Add("PARA_ID", recipeParam.PARA_ID);
                var _arrWhere = TntUtility.DictionaryToValueTuple(dicWhere);

                result = TntExtend.ExecuteUpdate(_settings.ConnStr.DataBase.Key, "RECIPE_PARA", _dicAutoParam, _arrWhere);
                msg = result > 0 ? "Update sucess" : "Update fail";
            }
            else
            {
                result = TntExtend.ExecuteInsert(_settings.ConnStr.DataBase.Key, "RECIPE_PARA", _arrAutoParam);
                msg = result > 0 ? "Insert sucess" : "Insertfail";
            }
            return msg;
        }

        /// <summary>
        /// 保存/更新 关键报警属性
        /// </summary>
        /// <param name="alarmAttr"></param>
        /// <returns></returns>
        public string SaveOrUpdateAlarmAttr(AlarmAttr alarmAttr)
        {
            alarmAttr.EDIT_TIME = DateTime.Now;
            var _arrAlarmAttr = TntUtility.ModelToValueTuple(alarmAttr, true);
            var _dicAlarmAttr = TntUtility.ValueTupleToDictionary(_arrAlarmAttr);

            var entity = tnt.Select<AlarmAttr>(("MODEL_ID", alarmAttr.MODEL_ID), ("ALARM_ID", alarmAttr.ALARM_ID))?.FirstOrDefault();

            int result = 0;
            string msg = "";
            if (entity != null)
            {
                Dictionary<string, object> dicWhere = new Dictionary<string, object>();
                _dicAlarmAttr.Remove("MODEL_ID");
                _dicAlarmAttr.Remove("ALARM_ID");
                dicWhere.Add("MODEL_ID", alarmAttr.MODEL_ID);
                dicWhere.Add("ALARM_ID", alarmAttr.ALARM_ID);
                var _arrWhere = TntUtility.DictionaryToValueTuple(dicWhere);

                result = TntExtend.ExecuteUpdate(_settings.ConnStr.DataBase.Key, "ALARM_ATTR", _dicAlarmAttr, _arrWhere);
                msg = result > 0 ? "Update sucess" : "Update fail";

            }
            else
            {
                result = TntExtend.ExecuteInsert(_settings.ConnStr.DataBase.Key, "ALARM_ATTR", _arrAlarmAttr);
                msg = result > 0 ? "Insert sucess" : "Insertfail";
            }
            return msg;
        }

        /// <summary>
        /// 保存/更新 关键报警属性
        /// </summary>
        /// <param name="alarmspec"></param>
        /// <returns></returns>
        public string SaveOrUpdateAlarmSpec(AlarmSpec alarmspec)
        {
            var _alarmspec = TntUtility.ModelToValueTuple(alarmspec, true);
            var _dicAlarmSpec = TntUtility.ValueTupleToDictionary(_alarmspec);

            var entity = tnt.Select<AlarmSpec>(("MODEL_ID", alarmspec.MODEL_ID), ("ALARM_ID", alarmspec.ALARM_ID))?.FirstOrDefault();

            int result = 0;
            string msg = "";
            if (entity != null)
            {
                Dictionary<string, object> dicWhere = new Dictionary<string, object>();
                _dicAlarmSpec.Remove("MODEL_ID");
                _dicAlarmSpec.Remove("ALARM_ID");
                dicWhere.Add("MODEL_ID", alarmspec.MODEL_ID);
                dicWhere.Add("ALARM_ID", alarmspec.ALARM_ID);
                var _arrWhere = TntUtility.DictionaryToValueTuple(dicWhere);

                result = TntExtend.ExecuteUpdate(_settings.ConnStr.DataBase.Key, "ALARM_SPEC", _dicAlarmSpec, _arrWhere);
                msg = result > 0 ? "Update sucess" : "Update fail";
            }
            else
            {
                result = TntExtend.ExecuteInsert(_settings.ConnStr.DataBase.Key, "ALARM_SPEC", _alarmspec);
                msg = result > 0 ? "Insert sucess" : "Insertfail";
            }
            return msg;
        }

        /// <summary>
        /// 保存/更新 警报规格
        /// </summary>
        /// <param name="alarmspec"></param>
        /// <returns></returns>
        public string InsertOrUpdateAlarmSpec(AlarmSpec alarmspec)
        {
            var _alarmspec = TntUtility.ModelToValueTuple(alarmspec, true);
            var _dicAlarmSpec = TntUtility.ValueTupleToDictionary(_alarmspec);

            var entity = tnt.Select<AlarmSpec>(("MODEL_ID", alarmspec.MODEL_ID), ("EQP_ID", alarmspec.EQP_ID), ("ALARM_ID", alarmspec.ALARM_ID))?.FirstOrDefault();

            int result = 0;
            string msg = "";
            if (entity != null)
            {
                Dictionary<string, object> dicWhere = new Dictionary<string, object>();
                _dicAlarmSpec.Remove("MODEL_ID");
                _dicAlarmSpec.Remove("ALARM_ID");
                _dicAlarmSpec.Remove("EQP_ID");
                dicWhere.Add("MODEL_ID", alarmspec.MODEL_ID);
                dicWhere.Add("ALARM_ID", alarmspec.ALARM_ID);
                dicWhere.Add("EQP_ID", alarmspec.EQP_ID);
                var _arrWhere = TntUtility.DictionaryToValueTuple(dicWhere);

                result = TntExtend.ExecuteUpdate(_settings.ConnStr.DataBase.Key, "ALARM_SPEC", _dicAlarmSpec, _arrWhere);
                msg = result > 0 ? "Update sucess" : "Update fail";
            }
            else
            {
                result = TntExtend.ExecuteInsert(_settings.ConnStr.DataBase.Key, "ALARM_SPEC", _alarmspec);
                msg = result > 0 ? "Insert sucess" : "Insertfail";
            }
            return msg;
        }

        /// <summary>
        /// 保存/更新 烤箱配方参数
        /// </summary>
        /// <param name="data"></param>
        /// <param name="user"></param>
        /// <returns></returns>
        public string SaveOrUpdateOvenData(JObject data, string user)
        {
            RecipeParaSpec recipeParamSpec = data["recipeParamSpec"].ToObject<RecipeParaSpec>();
            RecipeDraftV recipeDraftParams = data["recipeDraftParams"].ToObject<RecipeDraftV>();

            //数据库少字段导致单表操作报错，暂时不考虑相关字段
            recipeParamSpec.PARA_NAME = null;
            recipeParamSpec.PARA_DESC = null;

            RecipeParaSpecHist recipe_para_spec_hist = new RecipeParaSpecHist();
            recipe_para_spec_hist.TIME_KEY = TimeUtil.GetNowDateTime_20();
            recipe_para_spec_hist.RECIPE_ID = recipeParamSpec.RECIPE_ID;
            recipe_para_spec_hist.MODEL_ID = recipeParamSpec.MODEL_ID;//默认值，可修改
            recipe_para_spec_hist.EQP_ID = recipeParamSpec.EQP_ID;//默认值，可修改
            recipe_para_spec_hist.PROD_TYPE = recipeParamSpec.PROD_TYPE;//默认值，可修改
            recipe_para_spec_hist.PARA_GROUP = recipeParamSpec.PARA_GROUP;
            recipe_para_spec_hist.PARA_TYPE = recipeParamSpec.PARA_TYPE;
            recipe_para_spec_hist.PARA_NAME = recipeParamSpec.PARA_NAME;
            recipe_para_spec_hist.PARA_ID = recipeParamSpec.PARA_ID;
            recipe_para_spec_hist.PARA_ATTR = recipeParamSpec.PARA_ATTR;
            recipe_para_spec_hist.PARA_MODE = recipeParamSpec.PARA_MODE;
            recipe_para_spec_hist.PARA_UNITS = recipeParamSpec.PARA_UNITS;
            recipe_para_spec_hist.TARGET = recipeParamSpec.TARGET;
            recipe_para_spec_hist.LOWER_LIMIT = recipeParamSpec.LOWER_LIMIT;
            recipe_para_spec_hist.UPPER_LIMIT = recipeParamSpec.UPPER_LIMIT;
            recipe_para_spec_hist.RECIPE_VER = recipeParamSpec.RECIPE_VER;
            recipe_para_spec_hist.UPDATE_USER = recipeDraftParams.UPDATE_USER;
            recipe_para_spec_hist.UPDATE_TIME = DateTime.Now;
            recipe_para_spec_hist.PROD_ID = recipeParamSpec.PROD_ID ?? "ALL";
            recipe_para_spec_hist.PROC_PKG_ID = recipeParamSpec.PROC_PKG_ID ?? "ALL";
            recipe_para_spec_hist.CUST_ID = recipeParamSpec.CUST_ID ?? "ALL";

            var _arrRecipeParamSpec = TntUtility.ModelToValueTuple(recipeParamSpec, true);
            var _dicRecipeParamSpec = TntUtility.ValueTupleToDictionary(_arrRecipeParamSpec);

            var _arrRecipeDraftParams = TntUtility.ModelToValueTuple(recipeDraftParams, true);
            var _dicRecipeDraftParams = TntUtility.ValueTupleToDictionary(_arrRecipeDraftParams);

            var entity = tnt.Select<RecipeParaSpec>(
                ("RECIPE_ID", recipeParamSpec.RECIPE_ID),
                ("MODEL_ID", recipeParamSpec.MODEL_ID),
                ("EQP_ID", recipeParamSpec.EQP_ID),
                ("PARA_ID", recipeParamSpec.PARA_ID),
                ("PROD_TYPE", recipeParamSpec.PROD_TYPE))?.FirstOrDefault();

            int result = 0;
            string msg = "";
            if (entity != null)
            {
                Dictionary<string, object> dicWhere = new Dictionary<string, object>();
                dicWhere.Add("RECIPE_ID", recipeParamSpec.RECIPE_ID);
                dicWhere.Add("MODEL_ID", recipeParamSpec.MODEL_ID);
                dicWhere.Add("EQP_ID", recipeParamSpec.EQP_ID);
                dicWhere.Add("PARA_ID", recipeParamSpec.PARA_ID);
                dicWhere.Add("PROD_TYPE", recipeParamSpec.PROD_TYPE);
                var _arrWhere = TntUtility.DictionaryToValueTuple(dicWhere);
                _dicRecipeParamSpec.Remove("RECIPE_ID");
                _dicRecipeParamSpec.Remove("MODEL_ID");
                _dicRecipeParamSpec.Remove("EQP_ID");
                _dicRecipeParamSpec.Remove("PARA_ID");
                _dicRecipeParamSpec.Remove("PROD_TYPE");
                if (_dicRecipeParamSpec.ContainsKey("UPDATE_USER"))
                {
                    _dicRecipeParamSpec["UPDATE_USER"] =user;
                }
                else
                {
                    _dicRecipeParamSpec.Add("UPDATE_USER", user);
                }
                if (_dicRecipeParamSpec.ContainsKey("UPDATE_TIME"))
                {
                    _dicRecipeParamSpec["UPDATE_TIME"]= DateTime.Now;
                }
                else
                {
                    _dicRecipeParamSpec.Add("UPDATE_TIME", DateTime.Now);
                }
                
                

                result = TntExtend.ExecuteUpdate(_settings.ConnStr.DataBase.Key, "RECIPE_PARA_SPEC", _dicRecipeParamSpec, _arrWhere);
                tnt.Insert<RecipeParaSpecHist>(recipe_para_spec_hist);
                msg = result > 0 ? "Update sucess" : "Update fail";
            }
            else
            {
                int linkResult = 0;
                result = TntExtend.ExecuteInsert(_settings.ConnStr.DataBase.Key, "RECIPE_PARA_SPEC", _arrRecipeParamSpec);
                tnt.Insert<RecipeParaSpecHist>(recipe_para_spec_hist);
                //关联表操作 保存/更新
                var draft = tnt.Select<RecipeDraft>(_arrRecipeDraftParams)?.FirstOrDefault();
                if (draft != null)
                {
                    //添加更新时间、更新用户
                    Dictionary<string, object> dicWhere = new Dictionary<string, object>();
                    dicWhere.Add("RECIPE_ID", recipeParamSpec.RECIPE_ID);
                    dicWhere.Add("MODEL_ID", recipeParamSpec.MODEL_ID);
                    dicWhere.Add("EQP_ID", recipeParamSpec.EQP_ID);
                    dicWhere.Add("RECIPE_VER", recipeParamSpec.RECIPE_VER);
                    dicWhere.Add("PROD_TYPE", recipeParamSpec.PROD_TYPE);
                    var _arrWhere2 = TntUtility.DictionaryToValueTuple(dicWhere);
                    _dicRecipeDraftParams.Remove("RECIPE_ID");
                    _dicRecipeDraftParams.Remove("MODEL_ID");
                    _dicRecipeDraftParams.Remove("EQP_ID");
                    _dicRecipeDraftParams.Remove("PARA_ID");
                    _dicRecipeDraftParams.Remove("PROD_TYPE");
                    _dicRecipeDraftParams.Add("UPDATE_TIME", DateTime.Now);
                    // _dicRecipeDraftParams.Add("UPDATE_USER", recipeParamSpec.UPDATE_USER)
                    linkResult = TntExtend.ExecuteUpdate(_settings.ConnStr.DataBase.Key, "RECIPE_DRAFT", _dicRecipeDraftParams, _arrWhere2);
                }
                else
                {
                    linkResult = TntExtend.ExecuteInsert(_settings.ConnStr.DataBase.Key, "RECIPE_DRAFT", _arrRecipeDraftParams);
                }

                msg = (result > 0 && linkResult > 0) ? "Insert sucess" : "Insertfail";
            }
            return msg;
        }

        /// <summary>
        /// 看板报警统计
        /// </summary>
        /// <returns></returns>
        public Dictionary<string, TodayAlarmCount> GetCurBoardAlarm()
        {
            Dictionary<string, TodayAlarmCount> dicBoardChartData = new Dictionary<string, TodayAlarmCount>();

            for (var i = 0; i < 7; i++)
            {
                DateTime dt = DateTime.Now.AddDays(-1 * i);
                string dt2 = dt.ToString("yyyy-MM-dd");
                var dts = dt2 + " 00:00:00";
                var dte = dt2 + " 23:59:59";

                List<TodayAlarmCount> datatable = _dataCenter.QueryDataTable("GetBoardAlarmReport", _dataCenter.GetDefaultVer(), ("START_TIME", dts), ("END_TIME", dte)).ToList<TodayAlarmCount>();
                if (datatable.Count != 0)
                {
                    foreach (TodayAlarmCount todayAlarmCount in datatable)
                    {
                        dicBoardChartData.Add(todayAlarmCount.EQP_TYPE + i, todayAlarmCount);
                    }
                }
            }

            return dicBoardChartData;
        }

        /// <summary>
        /// 获取参数规格绑定的参数信息列表
        /// </summary>
        /// <param name="modelId"></param>
        /// <param name="currPage"></param>
        /// <param name="pagesize"></param>
        /// <returns></returns>
        public Dictionary<string, object> GetRecipeParamData(String modelId, int currPage, int pagesize)
        {
            Dictionary<string, object> dicRecipeParamData = new Dictionary<string, object>
            {
                  
                { "IsOk",false},
                { "list",""},
                {"count",0 }
            };
            int start = (currPage - 1) * pagesize;
            var dt = _dataCenter.QueryDataTable("GetRecipeParaData", _dataCenter.GetDefaultVer(), ("MODEL_ID", modelId)).ToList<RecipePara>();
            if (dt.Count != 0)
            {
                var list = dt.Skip(start).Take(pagesize).ToList();
                dicRecipeParamData["list"]=list;
                dicRecipeParamData["IsOk"] = true;
                dicRecipeParamData["count"] = dt.Count;
            }
            return dicRecipeParamData;
        }

        /// <summary>
        /// 更新设备版本数据
        /// </summary>
        /// <param name="eqpUpgradeHist"></param>
        /// <returns></returns>
        public string updateEqpUpgradeHist(EqpUpgradeHist eqpUpgradeHist)
        {
            var _eqpUpgradeHist = TntUtility.ModelToValueTuple(eqpUpgradeHist, true);
            var _dicData = TntUtility.ValueTupleToDictionary(_eqpUpgradeHist);

            int result = 0;
            string msg = "";
           
            _dicData.Remove("EQP_ID");
            _dicData.Remove("TIME_KEY");
            _dicData["EVENT_USER"] = eqpUpgradeHist.EVENT_USER;
            _dicData["EQP_UPGRADE_DESC"] = eqpUpgradeHist.EQP_UPGRADE_DESC;
            if (eqpUpgradeHist.isLock)
            {
                _dicData["APPROVE_STATE"] = CommonConst.EWI_STATE.N;
            }
            else
            {
                _dicData["APPROVE_STATE"] = CommonConst.EWI_STATE.Y;
            }
            _dicData.Remove("isLock");
            _dicData["EVENT_NAME"] = CommonConst.OperateAction.Update;
            _dicData["EVENT_TIME"] = DateTime.Now;

            Dictionary<string, object> dicWhere = new Dictionary<string, object>();
            dicWhere.Add("TIME_KEY", eqpUpgradeHist.TIME_KEY);
            dicWhere.Add("EQP_ID", eqpUpgradeHist.EQP_ID);
            var _arrWhere = TntUtility.DictionaryToValueTuple(dicWhere);
            result = TntExtend.ExecuteUpdate(_settings.ConnStr.DataBase.Key, "EQP_UPGRADE_HIST", _dicData, _arrWhere);
            msg = result > 0 ? "Update sucess" : "Update fail";

            return msg;
        }
        
        /// <summary>
        /// 设备版本管理 批量提交  新接口暂时适配 后续可以优化掉
        /// </summary>
        /// <param name="eqpUpgradeHist"></param>
        /// <param name="userId"></param>
        /// <returns></returns>
        public Dictionary<string, object> batchUpdateEqpUpgradeHist(List<EqpUpgradeHist> eqpUpgradeHist , string userId)
        {
            Dictionary<string, object> dic = new Dictionary<string, object>
            {
                { "IsOk",false},
                { "Msg", ""}
            };

            try 
            {
                TransactionHelper th = new TransactionHelper();

                //修改数据
                var updEqp = new Dictionary<string, object>();
                updEqp.Add("EVENT_USER", userId);
                updEqp.Add("EVENT_TIME", DateTime.Now);
                updEqp.Add("APPROVE_STATE", CommonConst.EWI_STATE.Y);
                eqpUpgradeHist.ForEach(e =>
                {
                    updEqp.Remove("EQP_UPGRADE_DESC");
                    updEqp.Add("EQP_UPGRADE_DESC", e.EQP_UPGRADE_DESC);

                    //修改条件
                    var vWhere = new List<(string, object)>();
                    vWhere.Add(("TIME_KEY", e.TIME_KEY));
                    vWhere.Add(("EQP_ID", e.EQP_ID));
                    string sql = tnt.GetBean(_settings.ConnStr.DataBase.Key).GetSpliceUpdateSql("EQP_UPGRADE_HIST", updEqp, TntUtility.getEqualPar(vWhere.ToArray()));
                    th.AddSqlTrans(_settings.ConnStr.DataBase.Key, sql, updEqp.Select(a => ValueTuple.Create(a.Key, a.Value)).Concat(vWhere.Select(b => ValueTuple.Create(b.Item1, b.Item2))).ToArray());

                });

                int result = th.RunTransaction();
                if (result > 0)
                {
                    dic["IsOk"] = true;
                    dic["Msg"] = "执行成功";
                }
                return dic;

            }
            catch (Exception ex)
            {
                dic["IsOk"] = false;
                dic["Msg"] = ex.Message;
            }
            return dic;
        }

        /// <summary>
        /// 设备版本管理 批量提交
        /// </summary>
        /// <param name="eqpUpgradeList"></param>
        /// <param name="userId"></param>
        /// <returns></returns>
        public Dictionary<string, object> batchUpdateEqpUpgradeHist(EqpUpgradeHistV eqpUpgradeList, string userId)
        {
            Dictionary<string, object> dic = new()
            {
                { "IsOk",false},
                { "Msg", ""}
            };

            try
            {
                TransactionHelper th = new TransactionHelper();

                //修改数据
                var updEqp = new Dictionary<string, object>();
                updEqp.Add("EVENT_USER", userId);
                updEqp.Add("EVENT_TIME", DateTime.Now);
                updEqp.Add("APPROVE_STATE", CommonConst.EWI_STATE.Y);
                eqpUpgradeList.list.ForEach(e =>
                {
                    updEqp.Remove("EQP_UPGRADE_DESC");
                    updEqp.Add("EQP_UPGRADE_DESC", e.EQP_UPGRADE_DESC);

                    //修改条件
                    var vWhere = new List<(string, object)>();
                    vWhere.Add(("TIME_KEY", e.TIME_KEY));
                    vWhere.Add(("EQP_ID", e.EQP_ID));
                    string sql = tnt.GetBean(_settings.ConnStr.DataBase.Key).GetSpliceUpdateSql("EQP_UPGRADE_HIST", updEqp, TntUtility.getEqualPar(vWhere.ToArray()));
                    th.AddSqlTrans(_settings.ConnStr.DataBase.Key, sql, updEqp.Select(a => ValueTuple.Create(a.Key, a.Value)).Concat(vWhere.Select(b => ValueTuple.Create(b.Item1, b.Item2))).ToArray());

                });

                int result = th.RunTransaction();
                if (result > 0)
                {
                    dic["IsOk"] = true;
                    dic["Msg"] = "执行成功";
                }
                return dic;

            }
            catch (Exception ex)
            {
                dic["IsOk"] = false;
                dic["Msg"] = ex.Message;
            }
            return dic;
        }
        /// <summary>
        /// 更新controlLot信息
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public string UpdateEqpInfo(Eqp param)
        {
            var _eqpInfo = TntUtility.ModelToValueTuple(param, true);
            var _dicData = TntUtility.ValueTupleToDictionary(_eqpInfo);
            _dicData.Add("EVENT_TIME", DateTime.Now);

            var entity = tnt.Select<Eqp>(("EQP_ID", param.EQP_ID));
      
            string msg = "";
            if (entity != null)
            {
                Dictionary<string, object> dicWhere = new Dictionary<string, object>();
                _dicData.Remove("EQP_ID");
                dicWhere.Add("EQP_ID", param.EQP_ID);
                var _arrWhere = TntUtility.DictionaryToValueTuple(dicWhere);

                int result = TntExtend.ExecuteUpdate(_settings.ConnStr.DataBase.Key, "EQP", _dicData, _arrWhere);
                msg = result > 0 ? "Update sucess" : "Update fail";
            }
            return msg;
        }
    }
}
