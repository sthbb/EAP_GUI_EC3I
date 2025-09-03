using Microsoft.Extensions.Options;
using Nebula.EAP.EC3I.WebApi.Authorization;
using Nebula.EAP.EC3I.WebApi.Models._ViewBpmEntities;
using Newtonsoft.Json.Linq;
using Newtonsoft.Json;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System;
using Microsoft.AspNetCore.Http;

namespace Nebula.EAP.EC3I.WebApi.Services
{
    /// <summary>
    /// 调用DNO接口
    /// </summary>
    public class DnoApiSrv
    {
        private readonly OpenAuth _oauthSettings;

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="oauthSettings">增加注入的配置oauth SSO认证配置项</param>
        public DnoApiSrv(IOptions<OpenAuth> oauthSettings)
        {

            _oauthSettings = oauthSettings.Value;
        }

        /// <summary>
        /// 流程实例-发起
        /// </summary>
        /// <param name="templateId">流程模板</param>
        /// <param name="approveType">审核类型（Recipe、EWI、AlarmRepeat）</param>
        /// <param name="description">业务详情描述</param>
        /// <param name="token">登录凭证</param>
        /// <returns></returns>
        public async Task<string> CreateBpmProcess(string templateId, string approveType, string description, string token)
        {
            // 将 对象序列化为 JSON 字符串
            string json = JsonConvert.SerializeObject(new
            {
                TOKEN = token,
                BPM_PROC_TL_ID = templateId,
                IS_BPM_APPROVE = false,
                OPINION = approveType,
                DESCRIPTION = description
            });
            // 调用 DNO 接口
            var res = await RequestDnoClient(_oauthSettings.BPM_CREATE_URL, JObject.Parse(json));
            return res;
        }

        /// <summary>
        /// 流程实例-获取实例明细
        /// </summary>
        /// <param name="processId"></param>
        /// <param name="token"></param>
        /// <returns></returns>
        public async Task<string> GetBpmProcess(string processId, string token)
        {
            // 将 对象序列化为 JSON 字符串
            string json = JsonConvert.SerializeObject(new
            {
                TOKEN = token
            });
            // 调用 DNO 接口
            var requestUrl = _oauthSettings.BPM_GET_URL;
            requestUrl = requestUrl.Replace("{id}", processId);
            var res = await RequestDnoClient(requestUrl, JObject.Parse(json), true);
            return res;
        }

        /// <summary>
        /// 流程追踪-获取实例明细
        /// </summary>
        /// <param name="processId"></param>
        /// <returns></returns>
        public async Task<string> GetBpmProcessTrace(string processId)
        {
            // 调用 DNO 接口
            var requestUrl = _oauthSettings.BPM_TRACE_URL;
            requestUrl = requestUrl.Replace("{id}", processId);
            var res = await RequestDnoClient(requestUrl, new JObject(), false);
            return res;
        }

        /// <summary>
        /// 获取获BPM待办事项
        /// </summary>
        /// <param name="token"></param>
        /// <param name="bpmTaskType"></param>
        /// <param name="processName"></param>
        /// <param name="ownerName"></param>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <param name="page"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<string> GetBpmTaskList(string token, string bpmTaskType, string processName,
            string ownerName, string startTime, string endTime, int page, int pageSize)
        {
            CustomProcessTaskV processTaskV = new CustomProcessTaskV
            {
                TOKEN = token,
                TL_NAME = processName,
                OWNER_NAME = ownerName,
                FROM_DATE = startTime,
                END_DATE = endTime,
                IS_OWN = true,
                IS_PERSON_APPLY = false,
                PAGE = page,
                PAGE_SIZE = pageSize
            }; 
            // 调用 DNO 接口
            var requestUrl = string.Empty;
            switch (bpmTaskType) {
                case "ALL":
                    processTaskV.CLIENT_ID = "3a081b95-0cd6-6df9-011b-aee51553330e";
                    processTaskV.IS_PERSON_APPLY = false;
                    requestUrl = _oauthSettings.BPM_TASK_ALL_URL;
                    break;
                case "APPLY":
                    processTaskV.CLIENT_ID = "3a081b95-0cd6-6df9-011b-aee51553330e";
                    processTaskV.IS_PERSON_APPLY = true;
                    requestUrl = _oauthSettings.BPM_TASK_ALL_URL;                    
                    break;
                case "TODO":
                    processTaskV.IS_PERSON_APPLY = false;
                    requestUrl = _oauthSettings.BPM_TASK_PEDDING_URL;
                    break;

            }
            string json = JsonConvert.SerializeObject(processTaskV);
            var res = await RequestDnoClient(requestUrl, JObject.Parse(json), true);
            return res;
        }

        /// <summary>
        /// 流程实例-处理
        /// </summary>
        /// <param name="token"></param>
        /// <param name="processExecuteV"></param>
        /// <returns></returns>
        public async Task<string> ExecuteBpmProcess(string token, ProcessExecuteV processExecuteV)
        {
            string json = JsonConvert.SerializeObject(processExecuteV);
            JObject jsonParse = JObject.Parse(json);
            jsonParse["TOKEN"] = token;
            // 调用 DNO 接口
            var res = await RequestDnoClient(_oauthSettings.BPM_TASK_EXECUTE_URL, jsonParse, true);
            return res;
        }

        /// <summary>
        /// 从请求头获取token
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public string GetTokenFromRequest(HttpRequest request)
        {
            var token = "";
            // 检查是否存在Authorization头
            if (request.Headers.ContainsKey("Authorization"))
            {
                // 获取Authorization头的值
                string authorizationHeader = request.Headers["Authorization"];

                // 判断token是否有效
                if (!string.IsNullOrEmpty(authorizationHeader) && authorizationHeader.StartsWith("Bearer "))
                {
                    // 提取token值
                    token = authorizationHeader.Substring("Bearer ".Length);
                }
            }
            return token;
        }

        /// <summary>
        /// 调用 DNO 接口
        /// </summary>
        /// <param name="requestUrl"></param>
        /// <param name="requestData"></param>
        /// <param name="isPostRequest"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentNullException"></exception>
        public async Task<string> RequestDnoClient(string requestUrl, JObject requestData, bool isPostRequest = true)
        {
            // 获取token
            var token = requestData["TOKEN"]?.ToString();
            // 请求的数据
            requestData["appKey"] = _oauthSettings.APP_KEY;
            requestData["appSecret"] = _oauthSettings.APP_SECRET;
            using StringContent jsonContent = new(
                     JsonConvert.SerializeObject(requestData),
                     Encoding.UTF8,
                     OpenAuth.CONTENT_TYPE
                 );

            // httpClient
            using HttpClient httpClient = new HttpClient();
            // 添加Authorization头
            if (!string.IsNullOrWhiteSpace(token))
            {
                //token = _oauthSettings.BPM_TOKEN;//此为临时token，有效期9个小时
                httpClient.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
            }
            HttpResponseMessage response = null;
            if (isPostRequest)
            {
                response = await httpClient.PostAsync(requestUrl, jsonContent);
            }
            else
            {
                response = await httpClient.GetAsync(requestUrl);
            }
            if (!response.IsSuccessStatusCode)
            {
                string error1 = "bad request";
                throw new ArgumentNullException(error1);
            }

            //拿到请求的结果
            var res = await response.Content.ReadAsStringAsync();
            return res;
        } 
    }
}
