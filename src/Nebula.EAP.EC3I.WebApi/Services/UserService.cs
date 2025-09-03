using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Nebula.EAP.EC3I.WebApi.Models;
using System.Linq;
using System.Collections.Generic;
using System.Data;
using TNT.Engine;
using TNT.Engine.Utilities;
using TNT.Engine.WebQuery;
using Nebula.Next.Common.Model;
using System;

namespace Nebula.EAP.EC3I.WebApi.Services
{
    /// <summary>
    /// 用户验证相关Servic
    /// </summary>
    public class UserService
    {
        readonly WebQueryCenter _dataCenter;
        private readonly AppSettings _settings;
        private readonly IHttpContextAccessor _context;

        /// <summary>
        /// 无参构造
        /// </summary>
        public UserService()
        {

        }

        /// <summary>
        /// 带参构造
        /// </summary>
        /// <param name="context"></param>
        /// <param name="settings"></param>
        /// <param name="dataCenter"></param>
        public UserService(IHttpContextAccessor context, IOptions<AppSettings> settings, [FromServices] WebQueryCenter dataCenter)
        {
            _settings = settings.Value;
            _context = context;
            _dataCenter = dataCenter;
        }
        /// <summary>
        /// 验证用户名密码
        /// </summary>
        /// <param name="uid"></param>
        /// <param name="password"></param>
        /// <returns></returns>
        public bool IsValid(string uid, string password)
        {
            var pwd = CipherAes.Encrypt(password, _settings.PasswordSecretKey, _settings.PasswordSecretIV);
            return tnt.GetModel<Users>(("USER_ID", uid), ("PASSWORD", pwd)).Item1;
        }

        /// <summary>
        /// 获取权限
        /// </summary>
        /// <param name="uid"></param>
        /// <returns></returns>
        public DataTable GetPermission(string uid)
        {
            return _dataCenter.QueryDataTable("GetPermission", _dataCenter.GetDefaultVer(), ("USER_ID", uid), ("VIEW_TYPE", MenuType.API.ToString()));
        }

        /// <summary>
        /// 获取用户菜单
        /// </summary>
        /// <param name="uid"></param>
        /// <returns></returns>
        public List<WebMenu> GetMenus(string uid)
        {
            List<WebMenu> list = _dataCenter.QueryDataTable("GetMenus", _dataCenter.GetDefaultVer(), ("USER_ID", uid), ("VIEW_TYPE", MenuType.MENU.ToString())).ToList<WebMenu>();
            string menuTypes = _settings.LoadMenuTypes;
            if (!string.IsNullOrEmpty(menuTypes))
            {
                List<string> menuList =  menuTypes.Split(",").ToList();
                list = list?.Where(e => menuList.IndexOf(e.MENU_TYPE)!=-1).ToList();
            }
            return list;
        }

        /// <summary>
        /// 获取菜单权限
        /// </summary>
        /// <param name="uid"></param>
        /// <returns></returns>
        public DataTable GetMenusPermission(string uid)
        {
            return _dataCenter.QueryDataTable("GetMenusPermission", _dataCenter.GetDefaultVer(), ("USER_ID", uid));
        }

        /// <summary>
        /// 获取用户组菜单权限
        /// </summary>
        /// <param name="uid"></param>
        /// <returns></returns>
        public DataTable GetGroupMenusPermission(string uid)
        {
            return _dataCenter.QueryDataTable("GetGroupMenusPermission", _dataCenter.GetDefaultVer(), ("GROUP_ID", uid));
        }

        /// <summary>
        /// 获取用户组菜单
        /// </summary>
        /// <param name="uid"></param>
        /// <returns></returns>
        public DataTable GetUserGroupMenus(string uid)
        {
            return _dataCenter.QueryDataTable("GetUserGroupMenus", _dataCenter.GetDefaultVer(), ("USER_ID", uid));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="modelType"></param>
        /// <param name="modelId"></param>
        /// <returns></returns>
        public DataTable GetAllEqpModelApproverLinkEapModel(string modelType,string modelId)
        {
            return _dataCenter.QueryDataTable("GetAllEqpModelApproverLinkEapModel", _dataCenter.GetDefaultVer(), ("MODEL_TYPE", modelType), ("MODEL_ID", modelId)); 
        }

        /// <summary>
        /// 获取用户
        /// </summary>
        /// <param name="uid"></param>
        /// <param name="users"></param>
        /// <returns></returns>
        public bool GetUser(string uid, out Users users)
        {
            users = new Users() { USER_ID = uid };
            return tnt.GetModel(users);
        }

        /// <summary>
        /// 获取当前上下文的用户
        /// </summary>
        /// <returns></returns>
        public string GetUser()
        {
            return _context.HttpContext.User?.Identity?.Name;
        }
       


        #region 查询

        /// <summary>
        /// 直接返回当前的规则
        /// </summary>
        /// <param name="RoleName"></param>
        /// <param name="userid"></param>
        /// <returns>
        /// true:规则已经存在,外部做+1 updata 操作
        /// false:规则不存在,外部做insert操作
        /// </returns>
        public (bool, IdRuleState) getRule(string RoleName, string userid)
        {
            //每个月更新一次
            string Id_body = DateTime.Now.ToString("yyyyMM");
            try
            {
                (bool objExist, IdRuleState entity) = tnt.GetModel<IdRuleState>(("RULE_ID", RoleName), ("ID_BODY", Id_body));
                if (objExist)//如果存在就 做+1操作
                {
                    /***
                    //idRule.ID_BODY + idRule.SERIAL_VAL
                    //做更新操作
                    //entity.SERIAL_VAL = (Convert.ToInt32(entity.SERIAL_VAL.ToString()) + 1).ToString("#00000");
                    //entity.UPDATE_TIME = DateTime.Now;
                    //entity.EVENT_USER = userid;
                    //List<(string, object)> WherePara = new List<(string, object)>();
                    //WherePara.Add(("RULE_ID", entity.RULE_ID));
                    //WherePara.Add(("ID_BODY", entity.ID_BODY));
                    //result = tnt.Update<ID_RULE_STATE>(entity, GenParType.Other, WherePara.ToArray());
                    //RuleStr = entity.ID_BODY + entity.SERIAL_VAL;
                    */
                    return (objExist, entity);

                }
                else//不存在就插入
                {
                    entity = new IdRuleState();
                    entity.RULE_ID = RoleName;
                    entity.ID_BODY = DateTime.Now.ToString("yyyyMM");
                    entity.SERIAL_VAL = "00001";
                    entity.UPDATE_TIME = DateTime.Now;
                    entity.FAC_ID = "X";
                    entity.EVENT_KEY = DateTime.Now.ToString("yyyyMMddhhmmssffff");
                    entity.EVENT_USER = userid;
                    return (false, entity);
                }
            }
            catch (Exception)
            {
                return (false, null);
            }

        }

        #endregion
    }
}
