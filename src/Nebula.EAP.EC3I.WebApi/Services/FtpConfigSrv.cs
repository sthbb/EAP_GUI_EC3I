using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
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
    /// Ftp配置服务类
    /// </summary>
    [Authorize]
    public class FtpConfigSrv
    {
        private readonly UserService _userService;

        /// <summary>
        /// 带参构造
        /// </summary>
        /// <param name="userService"></param>
        public FtpConfigSrv(UserService userService)
        {
            _userService = userService;
        }

        /// <summary>
        /// 查询配置
        /// </summary>
        /// <param name="query"></param>
        /// <returns></returns>
        public List<FtpConfigDto> GetAll(FtpConfigQueryDto query)
        {
            var paras = new List<ValueTuple<string, OperatorType, object>>();
            if (!string.IsNullOrWhiteSpace(query.FtpId))
            {
                paras.Add(("FTP_ID", OperatorType.Like, "%" + query.FtpId + "%"));
            }
            if (!string.IsNullOrWhiteSpace(query.FtpName))
            {
                paras.Add(("FTP_NAME", OperatorType.Like, "%" + query.FtpName + "%"));
            }
            if (!string.IsNullOrWhiteSpace(query.Ip))
            {
                paras.Add(("IP", OperatorType.Like, "%" + query.Ip + "%"));
            }
            if (!string.IsNullOrWhiteSpace(query.UserName))
            {
                paras.Add(("USER_NAME", OperatorType.Like, "%" + query.UserName + "%"));
            }
            if (!string.IsNullOrWhiteSpace(query.Path))
            {
                paras.Add(("PATH", OperatorType.Like, "%" + query.Path + "%"));
            }
            return tnt.SelectByOperator<FtpConfig>(paras.ToArray()).Select(s => (FtpConfigDto)s).ToList();
        }


        /// <summary>
        /// 保存Ftp配置
        /// </summary>
        /// <param name="saveData"></param>
        /// <returns></returns>
        public bool SaveFtpConfig(FtpConfigBaseDto saveData)
        {
            //查询Ftp配置
            (var isExists, var ftpConfig) = tnt.GetModel<FtpConfig>(("FTP_ID", saveData.FtpId));
            var currentTime = DateTime.Now;
            var currentUser = _userService.GetUser();
            var saveFtpConfig = (FtpConfig)saveData;
            //开关存在则修改
            if (isExists)
            {
                saveFtpConfig.CREATE_TIME = ftpConfig.CREATE_TIME;
                saveFtpConfig.CREATE_USER = ftpConfig.CREATE_USER;
                saveFtpConfig.UPDATE_TIME = currentTime;
                saveFtpConfig.UPDATE_USER = currentUser;
                saveFtpConfig.EVENT_KEY = CommonConst.OperateAction.Update;
                saveFtpConfig.EVENT_TIME = currentTime;
                saveFtpConfig.EVENT_USER = currentUser;
                return tnt.Update(saveFtpConfig);
            }
            else
            {
                //不存在则新增
                saveFtpConfig.CREATE_TIME = currentTime;
                saveFtpConfig.CREATE_USER = currentUser;
                saveFtpConfig.EVENT_KEY = CommonConst.OperateAction.Insert;
                saveFtpConfig.EVENT_TIME = currentTime;
                saveFtpConfig.EVENT_USER = currentUser;
                return tnt.Insert(saveFtpConfig);
            }
        }

        /// <summary>
        /// 删除Ftp配置
        /// </summary>
        /// <param name="ftpId"></param>
        /// <returns></returns>
        public bool DelFtpConfig(string ftpId)
        {
            return tnt.Del<FtpConfig>(("FTP_ID", ftpId));
        }

        /// <summary>
        /// 获取Ftp配置选项
        /// </summary>
        /// <returns></returns>
        public List<SelectComboxVM> GetFtpConfigOptions()
        {
            return tnt.Select<FtpConfig>().Select(s => new SelectComboxVM
            {
                label = s.FTP_ID,
                value = s.FTP_NAME,
            }).ToList();
        }
    }
}
