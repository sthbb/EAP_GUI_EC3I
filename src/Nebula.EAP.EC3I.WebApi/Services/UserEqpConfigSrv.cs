using Microsoft.Extensions.Options;
using Nebula.EAP.EC3I.WebApi.Models;
using Nebula.EAP.EC3I.WebApi.Models._ViewEntities;
using Nebula.Next.Common.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using TNT.Engine;
using TNT.Engine.Utilities;

namespace Nebula.EAP.EC3I.WebApi.Services
{
    /// <summary>
    /// 用户设备配置服务类
    /// </summary>
    public class UserEqpConfigSrv
    {
        private readonly UserService _userService;
        private readonly AppSettings _settings;

        /// <summary>
        /// 带参构造
        /// </summary>
        /// <param name="userService"></param>
        /// <param name="settings"></param>
        public UserEqpConfigSrv(UserService userService, IOptions<AppSettings> settings)
        {
            _userService = userService;
            _settings = settings.Value;
        }

        /// <summary>
        /// 查询人员分配
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="configType"></param>
        /// <returns></returns>
        public List<UserEqpConfigDto> GetAll(string userId,string configType)
        {
            return UserEqpConfigs(userId,configType).Select(s => new UserEqpConfigDto
            {
                UserId = s.USER_ID,
                EqpType = s.EQP_TYPE,
                ModeId = s.MODEL_ID,
                EqpId = s.MODEL_ID,
                ConfigType=s.CONFIG_TYPE,
                CreateTime = s.CREATE_TIME,
                CreateUser = s.CREATE_USER
            }).ToList();
        }

        /// <summary>
        /// 获取用户对应的所有记录
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="configType"></param>
        /// <returns></returns>
        private static List<UserEqpConfig> UserEqpConfigs(string userId, string configType)
        {
            return tnt.Select<UserEqpConfig>(("USER_ID", userId), ("CONFIG_TYPE", configType));
        }


        /// <summary>
        /// 保存人员配置
        /// </summary>
        /// <param name="saveData"></param>
        /// <returns></returns>
        public bool SaveUserEqpConfig(SaveUserEqpConfigDto saveData)
        {
            var currentTime = DateTime.Now;
            var currentUser = _userService.GetUser();
            var tableName = "USER_EQP_CONFIG";
            //查询历史记录
            var hisUserEqpConfigs = tnt.Select<UserEqpConfig>(("USER_ID", saveData.UserId), ("CONFIG_TYPE", saveData.ConfigType));
            List<EqpDataInfo> addEqpInfos = null;
            List<EqpDataInfo> updEqpInfos = null;
            List<EqpDataInfo> delEqpInfos = null;
            if (!hisUserEqpConfigs.Any())
            {
                addEqpInfos = saveData.EqpInfos;
            }
            else
            { 
                //需要更新的设备
                updEqpInfos = saveData.EqpInfos.Where(w=>hisUserEqpConfigs.Any(a=>a.EQP_TYPE==w.EqpType&&a.MODEL_ID==w.ModelId&&a.EQP_ID==w.EqpId)).ToList();
                //需要新增的设备
                addEqpInfos= saveData.EqpInfos.Where(w => !hisUserEqpConfigs.Any(a => a.EQP_TYPE == w.EqpType && a.MODEL_ID == w.ModelId && a.EQP_ID == w.EqpId)).ToList();
                //需要删除的设备
                delEqpInfos=hisUserEqpConfigs.Where(w=>!saveData.EqpInfos.Any(a=>a.EqpType==w.EQP_TYPE&&a.ModelId==w.MODEL_ID&&a.EqpId==w.EQP_ID)).Select(s=>new EqpDataInfo
                { 
                    EqpType=s.EQP_TYPE,
                    ModelId=s.MODEL_ID,
                    EqpId = s.EQP_ID,
                }).ToList();
            }
            TransactionHelper transactionHelper = new();
            if (updEqpInfos != null && updEqpInfos.Count > 0)
            {
                //更新人员分配
                updEqpInfos.ForEach(u =>
                {
                    //修改条件
                    var vWhere = new List<(string, object)>
                    {
                        ("USER_ID", saveData.UserId),
                        ("CONFIG_TYPE", saveData.ConfigType),
                        ("EQP_TYPE", u.EqpType),
                        ("MODEL_ID", u.ModelId),
                        ("EQP_ID", u.EqpId)
                    };
                    //修改
                    var updParam = new Dictionary<string, object>
                    {
                        { "UPDATE_TIME", currentTime },
                        { "UPDATE_USER", currentUser },
                        { "EVENT_KEY", CommonConst.OperateAction.Update },
                        { "EVENT_USER", currentUser },
                        { "EVENT_TIME", currentTime }
                    };
                    var sql = tnt.GetBean(_settings.ConnStr.DataBase.Key).GetSpliceUpdateSql(tableName, updParam, TntUtility.getEqualPar(vWhere.ToArray()));
                    transactionHelper.AddSqlTrans(_settings.ConnStr.DataBase.Key, sql, updParam.Select(a => ValueTuple.Create(a.Key, a.Value)).Concat(vWhere.Select(b => ValueTuple.Create(b.Item1, b.Item2))).ToArray());
                });
            }

            if (delEqpInfos != null && delEqpInfos.Count > 0)
            {
                //删除人员分配
                delEqpInfos.ForEach(d =>
                {
                    //修改条件
                    var vWhere = new ValueTuple<string, object>[] { ("USER_ID", saveData.UserId), ("CONFIG_TYPE", saveData.ConfigType), ("EQP_TYPE", d.EqpType), ("MODEL_ID", d.ModelId), ("EQP_ID", d.EqpId) };
                    var sql = tnt.GetBean(_settings.ConnStr.DataBase.Key).GetSpliceDeleteSql(tableName, TntUtility.getEqualPar(vWhere));
                    transactionHelper.AddSqlTrans(_settings.ConnStr.DataBase.Key, sql, vWhere);
                });
            }

            if (addEqpInfos != null && addEqpInfos.Count > 0)
            {

                //新增人员分配
                addEqpInfos.ForEach(a =>
                {
                    //新增设备开关设置
                    var insertParam = new List<(string, object)>
                    {
                        ("USER_ID", saveData.UserId),
                        ("CONFIG_TYPE", saveData.ConfigType),
                        ("EQP_TYPE", a.EqpType),
                        ("MODEL_ID", a.ModelId),
                        ("EQP_ID", a.EqpId),
                        ("CREATE_TIME", currentTime),
                        ("CREATE_USER", currentUser),
                        ("EVENT_KEY", CommonConst.OperateAction.Insert),
                        ("EVENT_USER", currentUser),
                        ("EVENT_TIME", currentTime)
                    };
                    var sql = tnt.GetBean(_settings.ConnStr.DataBase.Key).GetSpliceInsertSql(tableName, insertParam.ToArray());
                    transactionHelper.AddSqlTrans(_settings.ConnStr.DataBase.Key, sql, insertParam.ToArray());
                });
            }


            return transactionHelper.RunTransaction()>0;
        }

        /// <summary>
        /// 删除人员分配
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="configType"></param>
        /// <param name="eqpType"></param>
        /// <param name="modelId"></param>
        /// <param name="eqpId"></param>
        /// <returns></returns>
        public bool DelUserEqpConfig(string userId,string configType,string eqpType,string modelId,string eqpId)
        {
            return tnt.Del<SwitchConfig>(
                ("USER_ID", userId),
                ("CONFIG_TYPE", configType),
                ("EQP_TYPE", eqpType),
                ("MODEL_ID", modelId),
                ("EQP_ID", eqpId));
        }

        /// <summary>
        /// 获取用户对应配置类型已选择的设备
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="configType"></param>
        /// <returns></returns>
        public List<string> GetCheckedEqp(string userId,string configType)
        {
            return tnt.Select<UserEqpConfig>(("USER_ID", userId), ("CONFIG_TYPE", configType)).Select(s => s.EQP_ID).ToList();
            //return UserEqpConfigs(userId,configType).Select(s=>s.EQP_ID).ToList();
        }
    }
}
