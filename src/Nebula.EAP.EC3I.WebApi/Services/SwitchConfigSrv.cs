using Nebula.EAP.EC3I.WebApi.Models;
using Nebula.EAP.EC3I.WebApi.Models._ViewEntities;
using System;
using System.Collections.Generic;
using System.Linq;
using TNT.Engine;
using TNT.Engine.Entity;

namespace Nebula.EAP.EC3I.WebApi.Services
{
    /// <summary>
    /// 开关配置服务类
    /// </summary>
    public class SwitchConfigSrv
    {
        private readonly UserService _userService;

        /// <summary>
        /// 带参构造
        /// </summary>
        /// <param name="userService"></param>
        public SwitchConfigSrv(UserService userService)
        {
            _userService = userService;
        }

        /// <summary>
        /// 查询配置
        /// </summary>
        /// <param name="query"></param>
        /// <returns></returns>
        public List<SwitchConfigDto> GetAll(SwitchConfigQueryDto query)
        {
            var paras=new List<ValueTuple<string,OperatorType,object>>();
            if (!string.IsNullOrWhiteSpace(query.SwitchId))
            {
                paras.Add(("SWITCH_ID",OperatorType.Like, "%"+query.SwitchId+"%"));
            }
            if (!string.IsNullOrWhiteSpace(query.SwitchName))
            {
                paras.Add(("SWITCH_NAME",OperatorType.Like, "%"+query.SwitchName+"%"));
            }
            return tnt.SelectByOperator<SwitchConfig>(paras.ToArray()).Select(s=>((SwitchConfigDto)s)).ToList();
        }


        /// <summary>
        /// 保存开关配置
        /// </summary>
        /// <param name="switchConfigDto"></param>
        /// <returns></returns>
        public bool SaveSwitchConfig(SwitchConfigBaseDto switchConfigDto)
        {
            //查询开关配置
            (var isExists,var  switchConfig) = tnt.GetModel<SwitchConfig>(("SWITCH_ID", switchConfigDto.SwitchId));
            var currentTime = DateTime.Now;
            var currentUser = _userService.GetUser();
            var saveSwitchConfig = (SwitchConfig)switchConfigDto;
            //开关存在则修改
            if (isExists)
            {
                saveSwitchConfig.CREATE_TIME = switchConfig.CREATE_TIME;
                saveSwitchConfig.CREATE_USER = switchConfig.CREATE_USER;
                saveSwitchConfig.UPDATE_TIME = currentTime;
                saveSwitchConfig.UPDATE_USER = currentUser;
                saveSwitchConfig.EVENT_KEY = CommonConst.OperateAction.Update;
                saveSwitchConfig.EVENT_TIME = currentTime;
                saveSwitchConfig.EVENT_USER = switchConfig.UPDATE_USER;
                return tnt.Update(saveSwitchConfig);
            }
            else
            {
                //不存在则新增
                saveSwitchConfig.CREATE_TIME = currentTime;
                saveSwitchConfig.CREATE_USER = currentUser;
                saveSwitchConfig.EVENT_KEY = CommonConst.OperateAction.Insert;
                saveSwitchConfig.EVENT_TIME = currentTime;
                saveSwitchConfig.EVENT_USER = currentUser;
                return tnt.Insert(saveSwitchConfig);
            }
        }

        /// <summary>
        /// 删除开关配置
        /// </summary>
        /// <param name="switchId"></param>
        /// <returns></returns>
        public bool DelSwitchConfig(string switchId)
        { 
            return tnt.Del<SwitchConfig>(("SWITCH_ID",switchId));
        }

        /// <summary>
        /// 获取开关配置选项
        /// </summary>
        /// <returns></returns>
        public List<SelectComboxVM> GetSwitchConfigOptions()
        {
            return tnt.Select<SwitchConfig>().Select(s => new SelectComboxVM{ 
                label=s.SWITCH_NAME,
                value=s.SWITCH_ID,
            }).ToList();
        }
    }
}
