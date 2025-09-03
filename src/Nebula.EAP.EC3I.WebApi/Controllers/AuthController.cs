using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Nebula.EAP.EC3I.WebApi.Authorization;
using Nebula.EAP.EC3I.WebApi.Models;
using Nebula.EAP.EC3I.WebApi.Services;
using Newtonsoft.Json;
using NPOI.SS.Formula.Functions;
using System;
using System.Data;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace Nebula.EAP.EC3I.WebApi.Controllers
{
    /// <summary>
    /// 权限验证相关
    /// </summary>
    [Authorize]
    [ApiController] 
    [Route("api/[controller]/[Action]")]
    [ApiExplorerSettings(GroupName = "SYS")]   
    public class AuthController : ControllerBase
    {
        private readonly TokenAuthenticationService _authService;
        
        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="authService"></param>
        public AuthController(TokenAuthenticationService authService)
        {
            this._authService = authService;
        }

        /// <summary>
        /// 18n翻译
        /// </summary>
        /// <param name="lang"></param>
        /// <returns></returns>
        [AllowAnonymous]
        [HttpGet]
        public async Task<ActionResult> GetI18n([FromQuery] string lang = "zh_CN")
        {
            try
            {
                //通过自定义的OAuth协议获取lang(多国语言)
                string tokenAndInfo = await _authService.GetI18nFromPlatform(lang);
                //输送给前端
                return Ok(tokenAndInfo);
            }
            catch (Exception ex)
            {
                return BadRequest(ex?.Message);
            }
        }

        /// <summary>
        /// 从配置文件读取OAuth登录的Url
        /// </summary>
        /// <returns></returns>
        [AllowAnonymous]
        [HttpGet]
        public ActionResult GetOpenAuthLoginUrl()
        {
            try
            {
                //获取登录的Url
                string loginUrl = _authService.GetOpenAuthLoginUrl();
                return Ok(loginUrl);
            }
            catch (Exception ex)
            {
                return BadRequest(ex?.Message);
            }
        }

        /// <summary>
        /// 接入DNO登录部分
        /// </summary>
        /// <param name="code"></param>
        /// <returns></returns>
        [AllowAnonymous]
        [HttpGet]
        public async Task<ActionResult> OpenAuthenticate(string code)
        {
            try
            {
                //没包含code,弹出错误
                if (string.IsNullOrWhiteSpace(code))
                {
                    return BadRequest("code can not be null");
                }
                //通过自定义的OAuth协议获取tokenAndInfo
                string tokenAndInfo = await _authService.GetOpenAuthTokenAndInfo(code);
                //输送给前端
                return Ok(tokenAndInfo);
            }
            catch (Exception ex)
            {
                return BadRequest(ex?.Message);
            }
        }

        /// <summary>
        /// 测试DNO的Api访问
        /// </summary>
        /// <param name="test"></param>
        /// <returns></returns>
        [Authorize(Roles = "HOME|1")]
        [HttpGet()]
        public ActionResult TestDNOToken(string test)
        {
            return Ok(test);
        }
        
        /// <summary>
        /// 认证用户
        /// 注意 1.请求只支持Post方式
        ///     2.请求头需要添加 : Content-Type application/json
        ///     3.请求内容使用Json格式 : {"uid":"admin","pwd":"1"}
        ///     4.token中会包含用户权限
        /// </summary>
        /// <param name="userService"></param>
        /// <param name="user"></param>
        /// <returns></returns>
        [AllowAnonymous]
        [HttpPost]
        public ActionResult Login([FromServices] UserService userService, PostUser user)
        {


            if (ModelState.IsValid && _authService.IsAuthenticated(user.Uid, user.Pwd, out string token))
            {
                userService.GetUser(user.Uid, out Users users);
                //组织路由
                var menuList = userService.GetMenus(user.Uid);
                var router = menuList
                    .Where(f => !string.IsNullOrWhiteSpace(f.VIEW_URL))
                    .Select(m => new
                    {
                        id = m.MENU_ID,
                        path = m.URL,
                        view = m.VIEW_URL,
                        i18n = m.I18N_KEY
                    });
                //组织菜单
                var menus = menuList.Where(f => f.PARENT_ID == 0).OrderBy(o => o.INDEX).Select(m => new
                {
                    id = m.MENU_ID,
                    url = m.URL,
                    icon = m.ICON,
                    name = m.NAME,
                    index = m.INDEX,
                    i18n_key = m.I18N_KEY,
                    form_name = m.FORM_NAME,
                    subs = menuList.Where(f => f.PARENT_ID == m.MENU_ID).OrderBy(o => o.INDEX)
                });
                //平铺的菜单·
                var menuTiles = menuList.Select(m => new
                {
                    menu_id = m.MENU_ID,
                    url = m.URL,
                    icon = m.ICON,
                    name = m.NAME,
                    index = m.INDEX,
                    i18n_key = m.I18N_KEY,
                    form_name = m.FORM_NAME,
                    parent_id = m.PARENT_ID,
                }).OrderBy(o => o.index);
                return Ok(new
                {
                    token,
                    user_name = users?.USER_NAME,
                    user_name_en = users?.USER_NAME_EN,
                    user_id = user.Uid,
                    lang = users?.LANG,
                    router,
                    menus,
                    menuTiles,
                    group_id = users?.GROUP_ID,
                    site_id = users?.SITE_ID,
                    email = users?.EMAIL_ID,
                    dept_name = users?.DEPT_ID,
                    event_time = users?.EVENT_TIME,
                });
            }
            else return BadRequest("密码或用户名不正确，请检查后重试！");

        }
    }
    /// <summary>
    /// 
    /// </summary>
    public class PostUser
    {
        /// <summary>
        /// 用户名
        /// </summary>
        public string Uid { get; set; }
        /// <summary>
        /// 密码
        /// </summary>
        public string Pwd { get; set; }
    }
}