using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Nebula.EAP.EC3I.WebApi.Authorization;
using Nebula.EAP.EC3I.WebApi.Models;
using Nebula.EAP.EC3I.WebApi.Models._ViewEntities;
using Nebula.EAP.EC3I.WebApi.Services;
using Nebula.Next.Common.Model;
using Nebula.Next.Common.RedisCommon;
using Newtonsoft.Json.Linq;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net;
using System.Security.Claims;
using TNT.Engine;
using TNT.Engine.Utilities;
using TNT.Engine.WebQuery;
using WebApiExtends.Logging;
namespace Nebula.EAP.EC3I.WebApi.Controllers
{
    /// <summary>
    /// 系统管理相关api
    /// </summary>
    [ApiController]
    [Route("api/[controller]/[action]")]
    [ApiExplorerSettings(GroupName = "SYS")]
    public class SystemManagementController : ControllerBase
    {
        private const string V = "D:\\HISEMI\\HISEMI_EAP_src\\Nebula.Next.ControlCenter.WebUI\\public\\EC3I使用手册.pdf";
        private readonly AppSettings _settings;
        private readonly ILogger<SystemManagementController> _logger;
        private readonly UserService _userService;
        private readonly EnumDefService _enumDefService;
        private readonly WebQueryCenter _dataCenter;
        private readonly SwitchConfigSrv _switchConfigSrv;
        private readonly UserEqpConfigSrv _userEqpConfigSrv;
        private readonly FtpConfigSrv _ftpConfigSrv;
        private readonly EqpFtpConfigSrv _eqpFtpConfigSrv;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="logger"></param>
        /// <param name="settings"></param>
        /// <param name="userService"></param>
        /// <param name="dataCenter"></param>
        /// <param name="enumDefService"></param>
        /// <param name="switchConfigSrv"></param>
        /// <param name="userEqpConfigSrv"></param>
        /// <param name="ftpConfigSrv"></param>
        /// <param name="eqpFtpConfigSrv"></param>
        public SystemManagementController(
            ILogger<SystemManagementController> logger,
            IOptions<AppSettings> settings,
            UserService userService,
            [FromServices] WebQueryCenter dataCenter,
            EnumDefService enumDefService,
            [FromServices] SwitchConfigSrv switchConfigSrv,
            UserEqpConfigSrv userEqpConfigSrv,
            FtpConfigSrv ftpConfigSrv, 
            EqpFtpConfigSrv eqpFtpConfigSrv)
        {
            _logger = logger;
            _settings = settings.Value;
            _userService = userService;
            _enumDefService = enumDefService;
            _dataCenter = dataCenter;
            _switchConfigSrv = switchConfigSrv;
            _userEqpConfigSrv = userEqpConfigSrv;
            _ftpConfigSrv = ftpConfigSrv;
            _eqpFtpConfigSrv = eqpFtpConfigSrv;
        }

        private string UserId { get { return HttpContext.User.Claims.SingleOrDefault(c => c.Type == ClaimTypes.NameIdentifier)?.Value; } }
        /// <summary>
        /// 获得所有菜单
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        //[Authorize("Permission")]
        public IEnumerable GetAllMenue()
        {
            _logger.LogInformation("User:{UserId} GetAllMenue ",UserId);
            return tnt.Select<WebMenu>(("VIEW_TYPE", MenuType.MENU.ToString())).Select(s => (WebMenuV)s)?.ToArray();
        }
        /// <summary>
        /// 保存菜单
        /// </summary>
        /// <param name="menu"></param>
        /// <returns></returns>
        [HttpPost]
        //[Authorize("Permission")]
        public ActionResult SaveMenue(WebMenu menu)
        {
            menu.IS_SHOW = menu.IS_SHOW.Equals(bool.TrueString.ToLower()) ? "1" : "0";
            menu.UPDATE_BY = UserId;
            menu.UPDATE_DATE = DateTime.Now;
            if (tnt.Save(menu)) return Ok();
            else return BadRequest();
        }
        /// <summary>
        /// 获取单个用户
        /// </summary>
        /// <param name="userId"></param>
        /// <returns></returns>
        [Authorize(Roles = "APPROVERMANAGER|1")]
        [HttpGet]
        public IEnumerable GetUserByUserId(string userId)
        {
            var user = tnt.Select<Users>(("USER_ID", userId));
            var query = (from x in user
                             //where x["IsActive"] == "True"
                         select new
                         {
                             x.USER_ID,
                             x.USER_TYPE,
                             x.USER_NAME,
                             x.USER_NAME_EN,
                             x.LANG,
                             x.EMP_ID,
                             x.DEPT_ID,
                             x.EMAIL_ID,
                             x.PHONE_NO_1,
                             x.PHONE_NO_2,
                             x.POSITION,
                             x.SITE_ID,
                             x.FAC_ID,
                             x.USER_DESC,
                             x.LAST_LOGIN_TIME,
                             x.EDIT_STATE,
                             x.EDIT_TIME,
                             x.EDIT_USER,
                             x.EVENT,
                             x.EVENT_KEY,
                             x.EVENT_TIME,
                             x.EVENT_USER,
                             x.EVENT_MSG,
                             x.GROUP_ID
                         });
            return query.ToArray();
        }
        /// <summary>
        /// 用户管理，获得所有用户
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        //[Authorize("Permission")]
        public IEnumerable GetAllUser()
        {
            var data = tnt.Select<Users>();
            var query = (from x in data
                             //where x["IsActive"] == "True"
                         select new
                         {
                             x.USER_ID,
                             x.USER_TYPE,
                             x.USER_NAME,
                             x.USER_NAME_EN,
                             x.LANG,
                             x.EMP_ID,
                             x.DEPT_ID,
                             x.EMAIL_ID,
                             x.PHONE_NO_1,
                             x.PHONE_NO_2,
                             x.POSITION,
                             x.SITE_ID,
                             x.FAC_ID,
                             x.USER_DESC,
                             x.LAST_LOGIN_TIME,
                             x.EDIT_STATE,
                             x.EDIT_TIME,
                             x.EDIT_USER,
                             x.EVENT,
                             x.EVENT_KEY,
                             x.EVENT_TIME,
                             x.EVENT_USER,
                             x.EVENT_MSG,
                             x.GROUP_ID
                         });

            return query.ToArray();

        }

        /// <summary>
        /// 获取用户信息（分页）
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="facId"></param>
        /// <param name="deptId"></param>
        /// <param name="userGroupId"></param>
        /// <param name="currentPage"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        [Authorize(Roles = "EQPFTPCONFIG|1")]
        [HttpGet]
        public ActionResult getAllUserPage(string userId, string facId, string deptId,string userGroupId, string currentPage, string pageSize)
        {
            try
            {
                return Ok(_dataCenter.QueryDataTable("GetAllUserPage", _dataCenter.GetDefaultVer(), ("FAC_ID", facId), ("DEPT_ID", deptId), ("GROUP_ID", userGroupId), ("USER_ID", userId), ("CURR_PAGE", Convert.ToInt32(currentPage)), ("PAGE_SIZE", Convert.ToInt32(pageSize))).ToList());
            }
            catch (Exception ex)
            {
                return BadRequest($"获取用户数据错误:{ex.Message}");
            }
        }

        /// <summary>
        /// [HttpGet]获取所有的用户组详细信息
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public IEnumerable GetAllUserGroup()
        {
            var data = tnt.Select<UserGroup>();
            var query = from x in data
                        select new
                        {
                            x.GROUP_ID,
                            x.GROUP_NAME,
                            x.FAC_ID,
                            x.GROUP_DESC
                        };

            return query.ToArray();
        }

        /// <summary>
        /// 获取用户组选项数据
        /// </summary>
        /// <returns></returns>
        [Authorize(Roles = "USEREQPCONFIG|1")]
        [HttpGet]
        public ActionResult GetUserGroupOptions()
        {
            try
            {
                return Ok( tnt.Select<UserGroup>().Select(s => new SelectComboxVM
                {
                    label=s.GROUP_NAME,
                    value=s.GROUP_ID
                }).ToList());
            }
            catch (Exception ex)
            { 
                return BadRequest($"获取用户组选项数据错误:{ex.Message}");
            }
        }


        /// <summary>
        /// 保存权限
        /// </summary>
        /// <param name="Permission"></param>
        /// <returns></returns>
        [HttpPost]
        //[Authorize("Permission")]
        public ActionResult SavePermissionTree(UpdatePermissionTree Permission)
        {
            bool isOk = true;
            foreach (PermissionTree tree in Permission.PermissionList)
            {
                if (tree.CHECKED)
                {
                    if (!tnt.Save(new WebMenuUser()
                    {
                        MENU_ID = tree.MENU_ID,
                        USER_ID = Permission.UserId,
                        UPDATE_BY = UserId,
                        UPDATE_DATE = DateTime.Now
                    }))
                    {
                        isOk = false;
                    }
                }
                else
                {
                    if (!tnt.Del(new WebMenuUser()
                    {
                        MENU_ID = tree.MENU_ID,
                        USER_ID = Permission.UserId
                    }))
                    {
                        isOk = false;
                    }
                }
            }
            if (isOk) return Ok();
            else return BadRequest();
        }
        /// <summary>
        /// 保存用户组权限
        /// </summary>
        /// <param name="Permission"></param>
        /// <returns></returns>
        [HttpPost]
        public ActionResult SaveGroupPermissionTree(UpdateGroupPermissionTree Permission)
        {
            bool isOk = true;
            foreach (PermissionTree tree in Permission.PermissionList)
            {
                if (tree.CHECKED)
                {
                    if (!tnt.Save(new WebMenuGroup()
                    {
                        MENU_ID = tree.MENU_ID,
                        GROUP_ID = Permission.GroupId,
                        UPDATE_BY = UserId,
                        UPDATE_DATE = DateTime.Now
                    }))
                    {
                        isOk = false;
                    }
                }
                else
                {
                    if (!tnt.Del(new WebMenuGroup()
                    {
                        MENU_ID = tree.MENU_ID,
                        GROUP_ID = Permission.GroupId
                    }))
                    {
                        isOk = false;
                    }
                }
            }
            if (isOk) return Ok();
            else return BadRequest();
        }

        /// <summary>
        /// 新建用户组
        /// </summary>
        /// <param name="para"></param>
        /// <returns></returns>
        [HttpPost]
        public ActionResult SaveUserGroup(UserGroup para)
        {
            try
            {
                return Ok(tnt.Save(para));
            }
            catch
            {
                return BadRequest();
            }
        }

        /// <summary>
        /// 创建新用户   初始密码 123456
        /// </summary>
        /// <param name="user"></param>
        /// <returns></returns>
        [HttpPost]
        public ActionResult SaveNewUser(Users user)
        {
            try
            {
                bool isOk = false;
                var dbUser = tnt.Select<Users>(("USER_ID", user.USER_ID)).FirstOrDefault();
                if (dbUser != null)
                {
                    dbUser.EVENT = "Update";
                    dbUser.EVENT_TIME = DateTime.Now;
                    dbUser.EVENT_USER = UserId;
                    dbUser.USER_TYPE = user.USER_TYPE;
                    dbUser.USER_NAME = user.USER_NAME;
                    dbUser.USER_NAME_EN = user.USER_NAME_EN;
                    dbUser.GROUP_ID = user.GROUP_ID;
                    dbUser.LANG = user.LANG;
                    dbUser.DEPT_ID = user.DEPT_ID;
                    dbUser.FAC_ID = user.FAC_ID;
                    isOk = tnt.Update(dbUser);
                }
                else
                {
                    //初始密码123456
                    user.PASSWORD = CipherAes.Encrypt("123456", _settings.PasswordSecretKey, _settings.PasswordSecretIV);
                    user.EVENT = "Add";
                    user.EVENT_TIME = DateTime.Now;
                    user.EVENT_USER = UserId;
                    isOk = tnt.Save(user);
                }
                if (isOk) return Ok();
                else return BadRequest();
            }
            catch
            {
                return BadRequest();
            }
        }

        /// <summary>
        /// 删除用户
        /// </summary>
        /// <param name="user"></param>
        /// <returns></returns>
        [HttpPost]
        public ActionResult DelUser(Users user)
        {
            try
            {
                if (tnt.Del(user)) return Ok();
                else return BadRequest();
            }
            catch
            {
                return BadRequest();
            }
        }

        /// <summary>
        /// 删除用户组
        /// </summary>
        /// <param name="group"></param>
        /// <returns></returns>
        [HttpPost]
        public ActionResult DelGroup(UserGroup group)
        {
            try
            {
                if (tnt.Del(group)) return Ok();
                else return BadRequest();
            }
            catch
            {
                return BadRequest();
            }
        }

        /// <summary>
        /// 下载手册
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public ActionResult downLoadManual()
        {
            try
            {
                string pdfUrl = V;
                return File(new FileStream(pdfUrl, FileMode.Open), "application/octet-stream", "EC3I使用手册.pdf");
            }
            catch
            {
                return BadRequest();
            }
        }

        /// <summary>
        /// 修改密码
        /// </summary>
        /// <param name="user"></param>
        /// <returns></returns>
        [HttpPost]
        public ActionResult ChangePwd(PostUser user)
        {
            try
            {
                var dbUser = tnt.Select<Users>(("USER_ID", user.Uid)).FirstOrDefault();
                if (dbUser == null) return BadRequest();
                dbUser.PASSWORD = CipherAes.Encrypt(user.Pwd, _settings.PasswordSecretKey, _settings.PasswordSecretIV);

                if (tnt.Save(dbUser)) return Ok();
                else return BadRequest();
            }
            catch
            {
                return BadRequest();
            }
        }

        /// <summary>
        /// 权限设置页面使用
        /// </summary>
        /// <param name="user_id"></param>
        /// <returns></returns>
        [HttpGet]
        //[Authorize("Permission")]
        public IEnumerable GetPermissionTree(string user_id)
        {
            var data = _userService.GetMenusPermission(user_id)?.AsEnumerable();
            var query = (from x in data
                             //where x["IsActive"] == "True"
                         select new PermissionTree
                         {
                             NAME = x["NAME"].ToString(),
                             MENU_ID = int.Parse(x["MENU_ID"].ToString()),
                             PARENT_ID = int.Parse(x["PARENT_ID"].ToString()),
                             CHECKED = bool.Parse(x["CHECKED"].ToString()),
                             VIEW_TYPE = x["VIEW_TYPE"].ToString()
                         });
            return query.ToArray();
        }

        /// <summary>
        /// 获取用户组权限管理
        /// </summary>
        /// <param name="group_id"></param>
        /// <returns></returns>
        [HttpGet]
        public IEnumerable getUserGroupPermission(string group_id)
        {
            var data = _userService.GetGroupMenusPermission(group_id)?.AsEnumerable();
            var query = (from x in data
                             //where x["IsActive"] == "True"
                         select new PermissionTree
                         {
                             NAME = x["NAME"].ToString(),
                             MENU_ID = int.Parse(x["MENU_ID"].ToString()),
                             PARENT_ID = int.Parse(x["PARENT_ID"].ToString()),
                             CHECKED = bool.Parse(x["CHECKED"].ToString()),
                             VIEW_TYPE = x["VIEW_TYPE"].ToString()
                         });
            return query.ToArray();
        }

        /// <summary>
        /// 获取所有的用户组
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public ActionResult GetAllGroupId()
        {
            var groupList = tnt.Select<UserGroup>();
            var query = (from x in groupList
                         select new
                         {
                             label = x.GROUP_ID,
                             value = x.GROUP_ID
                         }).ToList();
            return Ok(query);
        }

        /// <summary>
        /// 获得所有语言字段
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        //[Authorize("Permission")]
        public IEnumerable GetAllI18n()
        {
            _logger.LogInformation("User:{UserId} GetAllI18n ",UserId);
            var list = tnt.Select<WebI18n>().ToList<WebI18n>()?.OrderByDescending(o => o.UPDATE_DATE);

            return list?.ToArray();
        }
        /// <summary>
        ///获取多语言
        /// </summary>
        /// <param name="codeOrName"></param>
        /// <param name="Page"></param>
        /// <param name="Size"></param>
        /// <returns></returns>
        [HttpGet]
        //[Authorize("Permission")]
        public ActionResult GetI18nByPage(string codeOrName, string Page, string Size)
        {
            _logger.LogInformation("User:{UserId} GetI18nByPage ",UserId);

            try
            {
                var list = _dataCenter.QueryDataTable("GetI18nByPage", _dataCenter.GetDefaultVer(),("CODE_NAME", codeOrName),("CURR_PAGE", Convert.ToInt32(Page)),("PAGE_SIZE", Convert.ToInt32(Size)))?.ToList();
                return Ok(list);
            }
            catch (Exception ex)
            {
                _logger.LogInformation("User:{UserId} GetI18nByPage ",UserId);
                return BadRequest($"查询多语言列表异常.异常内容:{ex.Message}");
            }
        }

        /// <summary>
        /// 保存语言修改
        /// </summary>
        /// <param name="i18n"></param>
        /// <returns></returns>
        [HttpPost]
        //[Authorize("Permission")]
        public ActionResult SaveI18n(WebI18n i18n)
        {
            i18n.UPDATE_BY = UserId;
            i18n.UPDATE_DATE = DateTime.Now;
            if (tnt.Save(i18n)) return Ok();
            else return BadRequest();
        }
        /// <summary>
        /// 删除多语言
        /// </summary>
        /// <param name="i18n"></param>
        /// <returns></returns>
        [HttpPost]
        public ActionResult DelI18n(WebI18n i18n)
        {
            if (tnt.Del(i18n)) return Ok();
            else return BadRequest();
        }
        /// <summary>
        /// 根据语言选项获得i18n描述信息
        /// </summary>
        /// <param name="lang"></param>
        /// <returns></returns>
        [HttpGet]
        //[Authorize("Permission")]
        [AllowAnonymous]
        public IEnumerable GetI18nByLang(string lang)
        {
            _logger.LogInformation("User:{UserId} GetI18nByLang ",UserId);

            var col = string.Empty;
            switch (lang.ToLower())
            {
                case "zh_tw":
                    col = "TW";
                    break;
                case "ja":
                    col = "JP";
                    break;
                case "ko":
                    col = "KO";
                    break;
                case "en_us":
                    col = "EN";
                    break;
                default:
                    col = "CN";
                    break;
            }
            var i18 = tnt.Select<WebI18n>();

            JObject jsonObject = new JObject();
            i18.ForEach(i =>
            {
                jsonObject.Add(i.KEY, TntUtility.GetVal(i, col)?.ToString());
            });
            return jsonObject;
        }
        /// <summary>
        /// 获取当前进程ID
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public int GetCurrentProcessID()
        {
            return Environment.ProcessId;
        }

        /// <summary>
        /// 删除菜单
        /// </summary>
        /// <param name="menu"></param>
        /// <returns></returns>
        [HttpPost]
        [Authorize]
        public ActionResult DelMenue(WebMenu menu)
        {
            string name = menu.NAME;
            _logger.LogInformation("DelMenue:{name},操作 人员ID：{UserId}", name, UserId);
            if (tnt.Del(menu)) return Ok();
            else return BadRequest();
        }

        /// <summary>
        /// 获取枚举对象的enumVal 
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public ActionResult GetMenuType()
        {
            try
            {
                var res = _enumDefService.GetEnumDef("MENU_TYPE");
                var resOpt = from n in res
                             select new
                             {
                                 label = n.ENUM_VAL,
                                 value = n.ENUM_VAL
                             };
                Dictionary<string, Object> result = new Dictionary<string, Object>();
                result.Add("MENU_TYPE", resOpt);
                result.Add("SHOW_MENU_TYPE", _settings.LoadMenuTypes);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest($"获取枚举数据Ids发生异常：{ex}");
            }
        }

        /// <summary>
        /// 获取所有机型管理人员分配
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Authorize(Roles = "APPROVERMANAGER|1")]
        public ActionResult GetAllEqpModelApproverLinkEapModel(string modelType, string modelId)
        {
            var replay = _userService.GetAllEqpModelApproverLinkEapModel(modelType, modelId);
            return Ok(replay);
        }

        /// <summary>
        /// 保存机型管理人员分配
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Authorize(Roles = "APPROVERMANAGER|1")]
        public ActionResult SaveEqpModelApprover(EqpModelApprover eapModelApprover)
        {
            eapModelApprover.UPDATE_USER = UserId;
            eapModelApprover.UPDATE_TIME = DateTime.Now;
            if (tnt.Save(eapModelApprover)) return Ok();
            else return BadRequest("Insert Fail");
        }
        #region 枚举数据维护
        /// <summary>
        /// 获取枚举数据全部列
        /// </summary>
        /// <param name="enumId"></param>
        /// <param name="start"></param>
        /// <param name="slen"></param>
        /// <returns></returns>
        [Authorize(Roles = "ENUMPARACONFIG|1,RECIPE_UPLOAD|1")]
        [HttpGet]
        public ActionResult GetEnumDefValFull(string enumId, int start, int slen)
        {
            try
            {
                var res = _enumDefService.GetEnumDefFull(enumId);
                if (null == res) return BadRequest("File Not Found");
                var resOpt = from n in res
                             select new
                             {
                                 n.ENUM_ID,
                                 n.ENUM_VAL,
                                 n.ENUM_VAL_DESC,
                                 n.DEFAULT_FLAG,
                                 n.DISPLAY_COLOR,
                                 n.SUPER,
                                 n.SEQ,
                                 n.ACTION_STR
                             };
                var data = resOpt.Skip(start).Take(slen).ToList();
                var count = resOpt.Count();
                Dictionary<string, object> dic = new Dictionary<string, object>
                        {
                            { "recordsTotal",count},
                            { "recordsFiltered", count},
                            { "list", data }
                        };
                return Ok(dic);
            }
            catch (Exception ex)
            {
                return BadRequest($"获取枚举数据全部列发生异常：{ex}");
            }
        }

        /// <summary>
        /// 获取枚举对象的enumIds
        /// </summary>
        /// <returns></returns>
        [Authorize(Roles = "ENUMPARACONFIG|1")]
        [HttpGet]
        public ActionResult GetEnumIds()
        {
            try
            {
                var res = _enumDefService.GetEnumIds();
                var resOpt = from n in res
                             select new
                             {
                                 label = n.ENUM_ID,
                                 value = n.ENUM_ID
                             };
                return Ok(resOpt);
            }
            catch (Exception ex)
            {
                return BadRequest($"获取枚举数据Ids发生异常：{ex}");
            }
        }



        /// <summary>
        /// 保存枚举数据
        /// </summary>
        /// <param name="eapEnumDef"></param>
        /// <returns></returns>
        [Authorize(Roles = "ENUMPARACONFIG|1,STRIPEDITBYLOT|1")]
        [HttpPost]
        public ActionResult SaveEnumDefVal(EapEnumdef eapEnumDef)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(eapEnumDef.ENUM_VAL))
                {
                    return Ok(new JsonMessage() { isOk = false, status = Status.Fail, message = $"保存枚举数据发生错误.错误内容:枚举值不能为空" });
                }
                _enumDefService.SaveEnum(eapEnumDef);

                return Ok(new JsonMessage() { isOk = true, status = Status.Succeed });
            }
            catch (Exception ex)
            {
                return Ok(new JsonMessage() { isOk = false, status = Status.Abnormity, message = $"更新枚举数据发生异常.异常内容:{ex}" });
            }
        }

        /// <summary>
        /// 更新枚举数据
        /// </summary>
        /// <param name="eapEnumDef"></param>
        /// <returns></returns>
        [Authorize(Roles = "ENUMPARACONFIG|1")]
        [HttpPost]
        public ActionResult EditEnumDefVal(EapEnumdef eapEnumDef)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(eapEnumDef.ENUM_VAL))
                {
                    _logger.LogError($"EditEnumDefVal Fail:更新枚举数据发生错误.错误内容:枚举值不能为空");
                    return Ok(new JsonMessage() { isOk = false, status = Status.Fail, message = $"更新枚举数据发生错误.错误内容:枚举类值不能为空" });
                }
                _enumDefService.EditEnum(eapEnumDef);
                return Ok(new JsonMessage() { isOk = true, status = Status.Succeed });
            }
            catch (Exception ex)
            {
                _logger.LogError("SaveEnum Error:{ex}",ex);
                return Ok(new JsonMessage() { isOk = false, status = Status.Abnormity, message = $"更新枚举数据发生异常.异常内容:{ex.Message}" });
            }
        }

        /// <summary>
        /// 删除枚举数据
        /// </summary>
        /// <param name="eapEnumDef"></param>
        /// <returns></returns>
        [Authorize(Roles = "ENUMPARACONFIG|1,STRIPEDITBYLOT|1")]
        [HttpPost]
        public ActionResult DelEnumDefVal(EapEnumdef eapEnumDef)
        {
            try
            {
                _enumDefService.DelEnum(eapEnumDef);
                return Ok(new JsonMessage() { isOk = true, status = Status.Succeed });
            }
            catch (Exception ex)
            {
                return Ok(new JsonMessage() { isOk = false, status = Status.Abnormity, message = $"更新枚举数据发生异常.异常内容:{ex}" });
            }
        }
        #endregion

        #region 开关管理

        /// <summary>
        /// 获取开关配置数据
        /// </summary>
        /// <param name="switchId"></param>
        /// <param name="switchName"></param>
        /// <returns></returns>
        [Authorize(Roles = "SWITCH|1")]
        [HttpGet]
        public ActionResult GetSwitchConfigs(string switchId, string switchName)
        {
            try
            {
                return Ok(_switchConfigSrv.GetAll(new SwitchConfigQueryDto { 
                    SwitchId = switchId,
                    SwitchName = switchName
                }));
            }
            catch (Exception ex)
            {
                return BadRequest($"获取开关配置数据错误：{ex}");
            }
        }

        /// <summary>
        /// 保存开关数据
        /// </summary>
        /// <param name="switchConfigDto"></param>
        /// <returns></returns>
        [Authorize(Roles = "SWITCH|1")]
        [HttpPost]
        public ActionResult SaveSwitchConfig(SwitchConfigBaseDto switchConfigDto)
        {
            try
            {
                return Ok(_switchConfigSrv.SaveSwitchConfig(switchConfigDto));
            }
            catch (Exception ex)
            {
                return BadRequest($"保存开关配置错误：{ex}");
            }
        }

        /// <summary>
        /// 删除开关数据
        /// </summary>
        /// <param name="switchId"></param>
        /// <returns></returns>
        [Authorize(Roles = "SWITCH|1")]
        [HttpGet]
        public ActionResult DelSwitchConfig(string switchId)
        {
            try
            {
                //判断是否被使用
                if (tnt.IsExits<EqpFuncManager>(("SWITCH_ID", switchId)))
                {
                    return BadRequest("该开关已被使用，不能删除");
                }
                return Ok(_switchConfigSrv.DelSwitchConfig(switchId));
            }
            catch (Exception ex)
            {
                return BadRequest($"删除开关配置错误：{ex}");
            }
        }

        /// <summary>
        /// 获取开关选项
        /// </summary>
        /// <returns></returns>
        [Authorize(Roles = "EPTLOCKSTATUS|1")]
        [HttpGet]
        public ActionResult GetSwitchConfigOptions()
        {
            try
            {
                return Ok(_switchConfigSrv.GetSwitchConfigOptions());
            }
            catch (Exception ex)
            {
                return BadRequest($"获取开关配置选项错误：{ex}");
            }
        }

        #endregion

        #region 人员分配
        /// <summary>
        ///  获取已选择的设备
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="configType"></param>
        /// <returns></returns>
        [Authorize(Roles = "USEREQPCONFIG|1")]
        [HttpGet]
        public ActionResult GetCheckedEqp(string userId,string configType)
        {
            try
            {
                return Ok(_userEqpConfigSrv.GetCheckedEqp(userId,configType));
            }
            catch (Exception ex)
            {
                return BadRequest($"获取已选择的设备错误：{ex}");
            }
        }

        /// <summary>
        /// 保存人员分配
        /// </summary>
        /// <param name="saveData"></param>
        /// <returns></returns>
        [Authorize(Roles = "USEREQPCONFIG|1")]
        [HttpPost]
        public ActionResult SaveUserEqpConfig(SaveUserEqpConfigDto saveData)
        {
            try
            {
                return Ok(_userEqpConfigSrv.SaveUserEqpConfig(saveData));
            }
            catch (Exception ex)
            {
                return BadRequest($"保存人员错误：{ex}");
            }
        }


        #endregion

        #region FTP设置
        /// <summary>
        /// 获取FTP配置数据
        /// </summary>
        /// <param name="ftpId"></param>
        /// <param name="ftpName"></param>
        /// <param name="ip"></param>
        /// <param name="userName"></param>
        /// <param name="path"></param>
        /// <returns></returns>
        [Authorize(Roles = "FTPCONFIG|1,EQPFTPCONFIG|1")]
        [HttpGet]
        public ActionResult GetFtpConfigs(string ftpId,string ftpName,string ip,string userName,string path)
        {
            try
            {

                return Ok(_ftpConfigSrv.GetAll(new FtpConfigQueryDto { 
                    FtpId = ftpId,
                    FtpName = ftpName,
                    Ip = ip,
                    UserName = userName,
                    Path = path
                }));
            }
            catch (Exception ex)
            {
                return BadRequest($"获取FTP配置数据错误：{ex}");
            }
        }

        /// <summary>
        /// 保存FTP数据
        /// </summary>
        /// <param name="saveData"></param>
        /// <returns></returns>
        [Authorize(Roles = "FTPCONFIG|1")]
        [HttpPost]
        public ActionResult SaveFtpConfig(FtpConfigBaseDto saveData)
        {
            try
            {
                return Ok(_ftpConfigSrv.SaveFtpConfig(saveData));
            }
            catch (Exception ex)
            {
                return BadRequest($"保存FTP配置错误：{ex}");
            }
        }

        /// <summary>
        /// 删除FTP数据
        /// </summary>
        /// <param name="ftpId"></param>
        /// <returns></returns>
        [Authorize(Roles = "FTPCONFIG|1")]
        [HttpGet]
        public ActionResult DelFtpConfig(string ftpId)
        {
            try
            {
                //判断是否被使用
                if (tnt.IsExits<EqpFtpConfig>(("FTP_ID", ftpId)))
                {
                    return BadRequest("该FTP已被使用，不能删除");
                }
                return Ok(_ftpConfigSrv.DelFtpConfig(ftpId));
            }
            catch (Exception ex)
            {
                return BadRequest($"删除FTP配置错误：{ex}");
            }
        }

        /// <summary>
        /// 获取FTP选项
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public ActionResult GetFtpConfigOptions()
        {
            try
            {
                return Ok(_ftpConfigSrv.GetFtpConfigOptions());
            }
            catch (Exception ex)
            {
                return BadRequest($"获取FTP配置选项错误：{ex}");
            }
        }

        #endregion
        #region 设备FTP设置
        /// <summary>
        /// 保存设备FTP数据
        /// </summary>
        /// <param name="saveData"></param>
        /// <returns></returns>
        [Authorize(Roles = "EQPFTPCONFIG|1")]
        [HttpPost]
        public ActionResult SaveEqpFtpConfig(SaveEqpConfigDto saveData)
        {
            try
            {
                return Ok(_eqpFtpConfigSrv.SaveEqpFtpConfig(saveData));
            }
            catch (Exception ex)
            {
                return BadRequest($"保存设备FTP设置错误：{ex}");
            }
        }
        /// <summary>
        /// 获取设置指定FTP的设备集合
        /// </summary>
        /// <param name="ftpId"></param>
        /// <returns></returns>
        [Authorize(Roles = "EQPFTPCONFIG|1")]
        [HttpGet]
        public ActionResult GetEqpIds(string ftpId)
        {
            try
            {
                return Ok(_eqpFtpConfigSrv.GetEqpIds(ftpId));
            }
            catch (Exception ex)
            {
                return BadRequest($"获取设置指定FTP的设备集合错误：{ex}");
            }
        }

        #endregion
    }
    /// <summary>
    /// 
    /// </summary>
    public class UpdatePermissionTree
    {
        /// <summary>
        /// 
        /// </summary>
        public List<PermissionTree> PermissionList { get; set; }
        /// <summary>
        /// 用户编号
        /// </summary>
        public string UserId { get; set; }
    }

    /// <summary>
    /// 
    /// </summary>
    public class UpdateGroupPermissionTree
    {
        /// <summary>
        /// 
        /// </summary>
        public List<PermissionTree> PermissionList { get; set; }
        /// <summary>
        /// 用户组编号
        /// </summary>
        public string GroupId { get; set; }
    }
    /// <summary>
    /// 
    /// </summary>
    public class PermissionTree
    {
        /// <summary>
        /// 名称
        /// </summary>
        public string NAME { get; set; }
        /// <summary>
        /// 菜单编号
        /// </summary>
        public int MENU_ID { get; set; }
        /// <summary>
        /// 父节点
        /// </summary>
        public int PARENT_ID { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public bool CHECKED { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string VIEW_TYPE { get; set; }
    }

}


