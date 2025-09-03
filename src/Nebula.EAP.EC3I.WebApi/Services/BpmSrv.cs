using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Nebula.Next.Common.Model;
using System.Data;
using System;
using TNT.Engine.WebQuery;
using WebApiExtends.Logging;
using System.Collections.Generic;
using Nebula.EAP.EC3I.WebApi.Models.Chart;
using Nebula.EAP.EC3I.WebApi.Models;
using Newtonsoft.Json;
using System.Net.Http;
using System.Text;
using Nebula.EAP.EC3I.WebApi.Authorization;
using System.Threading.Tasks;
using Nebula.EAP.EC3I.WebApi.Models._ViewBpmEntities;
using System.Net.Http.Json;
using Org.BouncyCastle.Ocsp;
using NPOI.SS.Formula.Functions;
using Newtonsoft.Json.Linq;
using Nancy.Json;
using System.Diagnostics;
using Microsoft.AspNetCore.Http;
using Nancy;
using Nancy.Diagnostics;
using static Nebula.EAP.EC3I.WebApi.Models.CommonConst;
using TNT.Engine;
using System.Linq;
using Microsoft.AspNetCore.Http.HttpResults;
using Nebula.EAP.EC3I.WebApi.Utilities;
using TNT.Engine.Utilities;
using Nebula.Next.Common.RedisCommon;
using static System.Runtime.InteropServices.JavaScript.JSType;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Nebula.EAP.EC3I.WebApi.Models._ViewEntities;
using NPOI.OpenXmlFormats.Dml.Diagram;
using Org.BouncyCastle.Asn1.X509;
using static NPOI.HSSF.Util.HSSFColor;
using FluentFTP.Helpers;
using Nebula.Next.Utilities.PPCHelper;
using NPOI.SS.Formula;
using System.IO;
using Nebula.Next.Common.Utilities;
using System.Globalization;
using Nebula.EAP.Models.EAP;
using NPOI.HSSF.Record;
using static NPOI.POIFS.Crypt.CryptoFunctions;

namespace Nebula.EAP.EC3I.WebApi.Services
{
    /// <summary>
    /// Business Process Management
    /// 业务流程管理
    /// </summary>
    public class BpmSrv
    {
        private readonly AppSettings _settings;
        private readonly Token _tokenSettings;
        private readonly OpenAuth _oauthSettings;
        private readonly WebQueryCenter _dataCenter;
        private readonly DnoApiSrv _dnoApiSrv;

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="settings"></param>
        /// <param name="oauthSettings">增加注入的配置oauth SSO认证配置项</param>
        /// <param name="dataCenter"></param>
        /// <param name="dnoApiSrv"></param>
        public BpmSrv(IOptions<AppSettings> settings, IOptions<OpenAuth> oauthSettings, 
            [FromServices] WebQueryCenter dataCenter, [FromServices] DnoApiSrv dnoApiSrv)
        {
            _settings = settings.Value;
            _tokenSettings = settings.Value.Token;
            _oauthSettings = oauthSettings.Value;
            _dataCenter = dataCenter;
            _dnoApiSrv = dnoApiSrv;
        }

        /// <summary>
        /// 封装函数 使用dataCenter查询SQL语句
        /// </summary>
        /// <param name="queryId"></param>
        /// <param name="ver"></param>
        /// <param name="vtPar"></param>
        /// <returns></returns>
        public DataTable GetWEBQueryData(string queryId, string ver, params ValueTuple<string, object>[] vtPar)
        {
            return _dataCenter.QueryDataTable(queryId, ver, vtPar);
        }

        #region 流程绑定
        /// <summary>
        /// 获取流程模板下拉框
        /// </summary>
        /// <param name="isShowAll"></param>
        /// <param name="token"></param>
        /// <returns></returns>
        public async Task<string> GetProcessKindCombList(string token, bool isShowAll = false)
        {
            var bindKindList = "";
            // 将 对象序列化为 JSON 字符串
            string json = JsonConvert.SerializeObject(new
            {
                isshowall = isShowAll,
                TOKEN = token
            });
            bindKindList = await _dnoApiSrv.RequestDnoClient(_oauthSettings.BPM_TEMPLATE_URL, JObject.Parse(json));
            /*if (isShowAll)
            {
                bindKindList = "[{\"id\":\"22d18002-1b7e-4334-8a49-ec6f74ac152a\",\"label\":\"无锡芯享流程库\",\"is_enabled\":true,\"is_kind\":true,\"is_current\":true,\"version\":0,\"current_version\":0,\"children\":[{\"id\":\"3a0a5c27-56cc-9a57-0482-120d88898a57\",\"pid\":\"22d18002-1b7e-4334-8a49-ec6f74ac152a\",\"label\":\"财务管理\",\"is_enabled\":true,\"is_kind\":true,\"is_current\":true,\"version\":0,\"current_version\":0,\"children\":[{\"id\":\"3a0bc4aa-f040-a81e-c8e0-664ff47d6776\",\"pid\":\"3a0a5c27-56cc-9a57-0482-120d88898a57\",\"label\":\"流程test01-V1\",\"is_enabled\":true,\"is_kind\":false,\"is_current\":false,\"version\":1,\"current_version\":0,\"children\":[]},{\"id\":\"3a0c31a6-ab5c-524e-347a-79d549029305\",\"pid\":\"3a0a5c27-56cc-9a57-0482-120d88898a57\",\"label\":\"bpm_api测试-V1\",\"is_enabled\":false,\"is_kind\":false,\"is_current\":true,\"version\":1,\"current_version\":1,\"children\":[]}]},{\"id\":\"3a0c2d0d-9526-e534-63ab-040c8e1ac6c5\",\"pid\":\"22d18002-1b7e-4334-8a49-ec6f74ac152a\",\"label\":\"测试使用0703\",\"is_enabled\":true,\"is_kind\":true,\"is_current\":true,\"version\":0,\"current_version\":0,\"children\":[{\"id\":\"3a0c2d1c-e8e6-281f-baa9-f0bab6f6b144\",\"pid\":\"3a0c2d0d-9526-e534-63ab-040c8e1ac6c5\",\"label\":\"测试用0703-V1\",\"is_enabled\":true,\"is_kind\":false,\"is_current\":true,\"version\":1,\"current_version\":1,\"children\":[]},{\"id\":\"3a0c2d13-2075-3ca0-465a-f4e04750cf6b\",\"pid\":\"3a0c2d0d-9526-e534-63ab-040c8e1ac6c5\",\"label\":\"测试流程0703-V1\",\"is_enabled\":true,\"is_kind\":false,\"is_current\":true,\"version\":1,\"current_version\":1,\"children\":[]}]},{\"id\":\"3a0c4fa6-f1cf-bd36-6a61-f4b9db3554ea\",\"pid\":\"22d18002-1b7e-4334-8a49-ec6f74ac152a\",\"label\":\"测试同级流程\",\"is_enabled\":true,\"is_kind\":true,\"is_current\":true,\"version\":0,\"current_version\":0,\"children\":[{\"id\":\"3a0c4fa7-1d54-a5f7-0171-7dd8764a81a7\",\"pid\":\"3a0c4fa6-f1cf-bd36-6a61-f4b9db3554ea\",\"label\":\"测试子级流程\",\"is_enabled\":true,\"is_kind\":true,\"is_current\":true,\"version\":0,\"current_version\":0,\"children\":[{\"id\":\"3a0c4fae-66b3-8ed4-d0d3-91149acec61d\",\"pid\":\"3a0c4fa7-1d54-a5f7-0171-7dd8764a81a7\",\"label\":\"测试流程-V1\",\"is_enabled\":true,\"is_kind\":false,\"is_current\":true,\"version\":1,\"current_version\":1,\"children\":[]},{\"id\":\"3a0c4fb4-e8e4-5cf4-4687-7438fbe298fb\",\"pid\":\"3a0c4fa7-1d54-a5f7-0171-7dd8764a81a7\",\"label\":\"测试流程-V2\",\"is_enabled\":true,\"is_kind\":false,\"is_current\":false,\"version\":2,\"current_version\":1,\"children\":[]}]}]},{\"id\":\"3a0babb4-e3bc-1b10-5bf2-cf0823344837\",\"pid\":\"22d18002-1b7e-4334-8a49-ec6f74ac152a\",\"label\":\"流程测试(勿删)\",\"is_enabled\":true,\"is_kind\":true,\"is_current\":true,\"version\":0,\"current_version\":0,\"children\":[{\"id\":\"3a0c2cf2-ed4e-af4b-e015-dc6c47946689\",\"pid\":\"3a0babb4-e3bc-1b10-5bf2-cf0823344837\",\"label\":\"test01-V1\",\"is_enabled\":true,\"is_kind\":false,\"is_current\":false,\"version\":1,\"current_version\":2,\"children\":[]},{\"id\":\"3a0c2d53-945b-df04-a62c-96f17f2cf0af\",\"pid\":\"3a0babb4-e3bc-1b10-5bf2-cf0823344837\",\"label\":\"test01-V2\",\"is_enabled\":true,\"is_kind\":false,\"is_current\":true,\"version\":2,\"current_version\":2,\"children\":[]}]},{\"id\":\"3a0ad299-9d6d-4f7c-f008-ae07002a0d87\",\"pid\":\"22d18002-1b7e-4334-8a49-ec6f74ac152a\",\"label\":\"CICD流程管理\",\"is_enabled\":true,\"is_kind\":true,\"is_current\":true,\"version\":0,\"current_version\":0,\"children\":[{\"id\":\"3a0ad366-4aea-b584-8a3b-14a95e1a1914\",\"pid\":\"3a0ad299-9d6d-4f7c-f008-ae07002a0d87\",\"label\":\"CICD流程测试-V1\",\"is_enabled\":true,\"is_kind\":false,\"is_current\":true,\"version\":1,\"current_version\":1,\"children\":[]},{\"id\":\"3a0ad29d-eaf4-79c6-996a-8b634e013c72\",\"pid\":\"3a0ad299-9d6d-4f7c-f008-ae07002a0d87\",\"label\":\"CICD发布流程-V1\",\"is_enabled\":true,\"is_kind\":false,\"is_current\":true,\"version\":1,\"current_version\":1,\"children\":[]}]},{\"id\":\"3a0c3b00-f9bf-7a20-cefc-e075ba2b905e\",\"pid\":\"22d18002-1b7e-4334-8a49-ec6f74ac152a\",\"label\":\"EC3I流程管理\",\"is_enabled\":true,\"is_kind\":true,\"is_current\":true,\"version\":0,\"current_version\":0,\"children\":[{\"id\":\"3a0c55ac-292f-4cbb-88c2-ffa460fedf6a\",\"pid\":\"3a0c3b00-f9bf-7a20-cefc-e075ba2b905e\",\"label\":\"EC3I流程管理测试用例\",\"is_enabled\":true,\"is_kind\":true,\"is_current\":true,\"version\":0,\"current_version\":0,\"children\":[{\"id\":\"3a0c55ad-fa20-f389-3f06-dc7526e6ca78\",\"pid\":\"3a0c55ac-292f-4cbb-88c2-ffa460fedf6a\",\"label\":\"EC3I流程管理测试用例流程模板-V1\",\"is_enabled\":true,\"is_kind\":false,\"is_current\":false,\"version\":1,\"current_version\":3,\"children\":[]},{\"id\":\"3a0c55bd-7b77-e3be-b753-a7d83ca88949\",\"pid\":\"3a0c55ac-292f-4cbb-88c2-ffa460fedf6a\",\"label\":\"EC3I流程管理测试用例流程模板-V2\",\"is_enabled\":true,\"is_kind\":false,\"is_current\":false,\"version\":2,\"current_version\":3,\"children\":[]},{\"id\":\"3a0c6072-6aae-ceb2-874e-caf1db66371e\",\"pid\":\"3a0c55ac-292f-4cbb-88c2-ffa460fedf6a\",\"label\":\"EC3I流程管理测试用例流程模板-V3\",\"is_enabled\":true,\"is_kind\":false,\"is_current\":true,\"version\":3,\"current_version\":3,\"children\":[]}]},{\"id\":\"3a0c5b00-beed-323b-3ae1-41fcd115ad9c\",\"pid\":\"3a0c3b00-f9bf-7a20-cefc-e075ba2b905e\",\"label\":\"三级审核-V1\",\"is_enabled\":true,\"is_kind\":false,\"is_current\":true,\"version\":1,\"current_version\":1,\"children\":[]}]}]}]";
            }
            else 
            {
                bindKindList = "[{\"id\":\"22d18002-1b7e-4334-8a49-ec6f74ac152a\",\"label\":\"无锡芯享流程库\",\"is_enabled\":true,\"is_kind\":true,\"is_current\":true,\"version\":0,\"current_version\":0,\"children\":[{\"id\":\"3a0a5c27-56cc-9a57-0482-120d88898a57\",\"pid\":\"22d18002-1b7e-4334-8a49-ec6f74ac152a\",\"label\":\"财务管理\",\"is_enabled\":true,\"is_kind\":true,\"is_current\":true,\"version\":0,\"current_version\":0,\"children\":[{\"id\":\"3a0c31a6-ab5c-524e-347a-79d549029305\",\"pid\":\"3a0a5c27-56cc-9a57-0482-120d88898a57\",\"label\":\"bpm_api测试-V1\",\"is_enabled\":false,\"is_kind\":false,\"is_current\":true,\"version\":0,\"current_version\":1,\"children\":[]}]},{\"id\":\"3a0c2d0d-9526-e534-63ab-040c8e1ac6c5\",\"pid\":\"22d18002-1b7e-4334-8a49-ec6f74ac152a\",\"label\":\"测试使用0703\",\"is_enabled\":true,\"is_kind\":true,\"is_current\":true,\"version\":0,\"current_version\":0,\"children\":[{\"id\":\"3a0c2d1c-e8e6-281f-baa9-f0bab6f6b144\",\"pid\":\"3a0c2d0d-9526-e534-63ab-040c8e1ac6c5\",\"label\":\"测试用0703-V1\",\"is_enabled\":true,\"is_kind\":false,\"is_current\":true,\"version\":0,\"current_version\":1,\"children\":[]},{\"id\":\"3a0c2d13-2075-3ca0-465a-f4e04750cf6b\",\"pid\":\"3a0c2d0d-9526-e534-63ab-040c8e1ac6c5\",\"label\":\"测试流程0703-V1\",\"is_enabled\":true,\"is_kind\":false,\"is_current\":true,\"version\":0,\"current_version\":1,\"children\":[]}]},{\"id\":\"3a0c4fa6-f1cf-bd36-6a61-f4b9db3554ea\",\"pid\":\"22d18002-1b7e-4334-8a49-ec6f74ac152a\",\"label\":\"测试同级流程\",\"is_enabled\":true,\"is_kind\":true,\"is_current\":true,\"version\":0,\"current_version\":0,\"children\":[{\"id\":\"3a0c4fa7-1d54-a5f7-0171-7dd8764a81a7\",\"pid\":\"3a0c4fa6-f1cf-bd36-6a61-f4b9db3554ea\",\"label\":\"测试子级流程\",\"is_enabled\":true,\"is_kind\":true,\"is_current\":true,\"version\":0,\"current_version\":0,\"children\":[{\"id\":\"3a0c4fae-66b3-8ed4-d0d3-91149acec61d\",\"pid\":\"3a0c4fa7-1d54-a5f7-0171-7dd8764a81a7\",\"label\":\"测试流程-V1\",\"is_enabled\":true,\"is_kind\":false,\"is_current\":true,\"version\":0,\"current_version\":1,\"children\":[]}]}]},{\"id\":\"3a0babb4-e3bc-1b10-5bf2-cf0823344837\",\"pid\":\"22d18002-1b7e-4334-8a49-ec6f74ac152a\",\"label\":\"流程测试(勿删)\",\"is_enabled\":true,\"is_kind\":true,\"is_current\":true,\"version\":0,\"current_version\":0,\"children\":[{\"id\":\"3a0c2d53-945b-df04-a62c-96f17f2cf0af\",\"pid\":\"3a0babb4-e3bc-1b10-5bf2-cf0823344837\",\"label\":\"test01-V2\",\"is_enabled\":true,\"is_kind\":false,\"is_current\":true,\"version\":0,\"current_version\":2,\"children\":[]}]},{\"id\":\"3a0ad299-9d6d-4f7c-f008-ae07002a0d87\",\"pid\":\"22d18002-1b7e-4334-8a49-ec6f74ac152a\",\"label\":\"CICD流程管理\",\"is_enabled\":true,\"is_kind\":true,\"is_current\":true,\"version\":0,\"current_version\":0,\"children\":[{\"id\":\"3a0ad366-4aea-b584-8a3b-14a95e1a1914\",\"pid\":\"3a0ad299-9d6d-4f7c-f008-ae07002a0d87\",\"label\":\"CICD流程测试-V1\",\"is_enabled\":true,\"is_kind\":false,\"is_current\":true,\"version\":0,\"current_version\":1,\"children\":[]},{\"id\":\"3a0ad29d-eaf4-79c6-996a-8b634e013c72\",\"pid\":\"3a0ad299-9d6d-4f7c-f008-ae07002a0d87\",\"label\":\"CICD发布流程-V1\",\"is_enabled\":true,\"is_kind\":false,\"is_current\":true,\"version\":0,\"current_version\":1,\"children\":[]}]},{\"id\":\"3a0c3b00-f9bf-7a20-cefc-e075ba2b905e\",\"pid\":\"22d18002-1b7e-4334-8a49-ec6f74ac152a\",\"label\":\"EC3I流程管理\",\"is_enabled\":true,\"is_kind\":true,\"is_current\":true,\"version\":0,\"current_version\":0,\"children\":[{\"id\":\"3a0c55ac-292f-4cbb-88c2-ffa460fedf6a\",\"pid\":\"3a0c3b00-f9bf-7a20-cefc-e075ba2b905e\",\"label\":\"EC3I流程管理测试用例\",\"is_enabled\":true,\"is_kind\":true,\"is_current\":true,\"version\":0,\"current_version\":0,\"children\":[{\"id\":\"3a0c6072-6aae-ceb2-874e-caf1db66371e\",\"pid\":\"3a0c55ac-292f-4cbb-88c2-ffa460fedf6a\",\"label\":\"EC3I流程管理测试用例流程模板-V3\",\"is_enabled\":true,\"is_kind\":false,\"is_current\":true,\"version\":0,\"current_version\":3,\"children\":[]}]},{\"id\":\"3a0c5b00-beed-323b-3ae1-41fcd115ad9c\",\"pid\":\"3a0c3b00-f9bf-7a20-cefc-e075ba2b905e\",\"label\":\"三级审核-V1\",\"is_enabled\":true,\"is_kind\":false,\"is_current\":true,\"version\":0,\"current_version\":1,\"children\":[]}]}]}]";
            }*/
            return bindKindList; 
        }

        /// <summary>
        /// 获取流程模板列表
        /// </summary>
        /// <param name="templateId"></param>
        /// <param name="token"></param>
        /// <param name="pager"></param>
        /// <returns></returns>
        public async Task<Dictionary<string, object>> GetProcessKindList(string templateId, string token, Pager pager)
        {
            List<ProcessTemplateV> list;
            
            // 将 对象序列化为 JSON 字符串
            string json = JsonConvert.SerializeObject(new
            {
                isshowall = true,
                TOKEN = token
            });
            var bindKindList = await _dnoApiSrv.RequestDnoClient(_oauthSettings.BPM_TEMPLATE_URL, JObject.Parse(json));
            //var bindKindList = "[{\"id\":\"22d18002-1b7e-4334-8a49-ec6f74ac152a\",\"label\":\"无锡芯享流程库\",\"is_enabled\":true,\"is_kind\":true,\"is_current\":true,\"version\":0,\"current_version\":0,\"children\":[{\"id\":\"3a0a5c27-56cc-9a57-0482-120d88898a57\",\"pid\":\"22d18002-1b7e-4334-8a49-ec6f74ac152a\",\"label\":\"财务管理\",\"is_enabled\":true,\"is_kind\":true,\"is_current\":true,\"version\":0,\"current_version\":0,\"children\":[{\"id\":\"3a0bc4aa-f040-a81e-c8e0-664ff47d6776\",\"pid\":\"3a0a5c27-56cc-9a57-0482-120d88898a57\",\"label\":\"流程test01-V1\",\"is_enabled\":true,\"is_kind\":false,\"is_current\":false,\"version\":1,\"current_version\":0,\"children\":[]},{\"id\":\"3a0c31a6-ab5c-524e-347a-79d549029305\",\"pid\":\"3a0a5c27-56cc-9a57-0482-120d88898a57\",\"label\":\"bpm_api测试-V1\",\"is_enabled\":false,\"is_kind\":false,\"is_current\":true,\"version\":1,\"current_version\":1,\"children\":[]}]},{\"id\":\"3a0c2d0d-9526-e534-63ab-040c8e1ac6c5\",\"pid\":\"22d18002-1b7e-4334-8a49-ec6f74ac152a\",\"label\":\"测试使用0703\",\"is_enabled\":true,\"is_kind\":true,\"is_current\":true,\"version\":0,\"current_version\":0,\"children\":[{\"id\":\"3a0c2d1c-e8e6-281f-baa9-f0bab6f6b144\",\"pid\":\"3a0c2d0d-9526-e534-63ab-040c8e1ac6c5\",\"label\":\"测试用0703-V1\",\"is_enabled\":true,\"is_kind\":false,\"is_current\":true,\"version\":1,\"current_version\":1,\"children\":[]},{\"id\":\"3a0c2d13-2075-3ca0-465a-f4e04750cf6b\",\"pid\":\"3a0c2d0d-9526-e534-63ab-040c8e1ac6c5\",\"label\":\"测试流程0703-V1\",\"is_enabled\":true,\"is_kind\":false,\"is_current\":true,\"version\":1,\"current_version\":1,\"children\":[]}]},{\"id\":\"3a0c4fa6-f1cf-bd36-6a61-f4b9db3554ea\",\"pid\":\"22d18002-1b7e-4334-8a49-ec6f74ac152a\",\"label\":\"测试同级流程\",\"is_enabled\":true,\"is_kind\":true,\"is_current\":true,\"version\":0,\"current_version\":0,\"children\":[{\"id\":\"3a0c4fa7-1d54-a5f7-0171-7dd8764a81a7\",\"pid\":\"3a0c4fa6-f1cf-bd36-6a61-f4b9db3554ea\",\"label\":\"测试子级流程\",\"is_enabled\":true,\"is_kind\":true,\"is_current\":true,\"version\":0,\"current_version\":0,\"children\":[{\"id\":\"3a0c4fae-66b3-8ed4-d0d3-91149acec61d\",\"pid\":\"3a0c4fa7-1d54-a5f7-0171-7dd8764a81a7\",\"label\":\"测试流程-V1\",\"is_enabled\":true,\"is_kind\":false,\"is_current\":true,\"version\":1,\"current_version\":1,\"children\":[]},{\"id\":\"3a0c4fb4-e8e4-5cf4-4687-7438fbe298fb\",\"pid\":\"3a0c4fa7-1d54-a5f7-0171-7dd8764a81a7\",\"label\":\"测试流程-V2\",\"is_enabled\":true,\"is_kind\":false,\"is_current\":false,\"version\":2,\"current_version\":1,\"children\":[]}]}]},{\"id\":\"3a0babb4-e3bc-1b10-5bf2-cf0823344837\",\"pid\":\"22d18002-1b7e-4334-8a49-ec6f74ac152a\",\"label\":\"流程测试(勿删)\",\"is_enabled\":true,\"is_kind\":true,\"is_current\":true,\"version\":0,\"current_version\":0,\"children\":[{\"id\":\"3a0c2cf2-ed4e-af4b-e015-dc6c47946689\",\"pid\":\"3a0babb4-e3bc-1b10-5bf2-cf0823344837\",\"label\":\"test01-V1\",\"is_enabled\":true,\"is_kind\":false,\"is_current\":false,\"version\":1,\"current_version\":2,\"children\":[]},{\"id\":\"3a0c2d53-945b-df04-a62c-96f17f2cf0af\",\"pid\":\"3a0babb4-e3bc-1b10-5bf2-cf0823344837\",\"label\":\"test01-V2\",\"is_enabled\":true,\"is_kind\":false,\"is_current\":true,\"version\":2,\"current_version\":2,\"children\":[]}]},{\"id\":\"3a0ad299-9d6d-4f7c-f008-ae07002a0d87\",\"pid\":\"22d18002-1b7e-4334-8a49-ec6f74ac152a\",\"label\":\"CICD流程管理\",\"is_enabled\":true,\"is_kind\":true,\"is_current\":true,\"version\":0,\"current_version\":0,\"children\":[{\"id\":\"3a0ad366-4aea-b584-8a3b-14a95e1a1914\",\"pid\":\"3a0ad299-9d6d-4f7c-f008-ae07002a0d87\",\"label\":\"CICD流程测试-V1\",\"is_enabled\":true,\"is_kind\":false,\"is_current\":true,\"version\":1,\"current_version\":1,\"children\":[]},{\"id\":\"3a0ad29d-eaf4-79c6-996a-8b634e013c72\",\"pid\":\"3a0ad299-9d6d-4f7c-f008-ae07002a0d87\",\"label\":\"CICD发布流程-V1\",\"is_enabled\":true,\"is_kind\":false,\"is_current\":true,\"version\":1,\"current_version\":1,\"children\":[]}]},{\"id\":\"3a0c3b00-f9bf-7a20-cefc-e075ba2b905e\",\"pid\":\"22d18002-1b7e-4334-8a49-ec6f74ac152a\",\"label\":\"EC3I流程管理\",\"is_enabled\":true,\"is_kind\":true,\"is_current\":true,\"version\":0,\"current_version\":0,\"children\":[{\"id\":\"3a0c55ac-292f-4cbb-88c2-ffa460fedf6a\",\"pid\":\"3a0c3b00-f9bf-7a20-cefc-e075ba2b905e\",\"label\":\"EC3I流程管理测试用例\",\"is_enabled\":true,\"is_kind\":true,\"is_current\":true,\"version\":0,\"current_version\":0,\"children\":[{\"id\":\"3a0c55ad-fa20-f389-3f06-dc7526e6ca78\",\"pid\":\"3a0c55ac-292f-4cbb-88c2-ffa460fedf6a\",\"label\":\"EC3I流程管理测试用例流程模板-V1\",\"is_enabled\":true,\"is_kind\":false,\"is_current\":false,\"version\":1,\"current_version\":3,\"children\":[]},{\"id\":\"3a0c55bd-7b77-e3be-b753-a7d83ca88949\",\"pid\":\"3a0c55ac-292f-4cbb-88c2-ffa460fedf6a\",\"label\":\"EC3I流程管理测试用例流程模板-V2\",\"is_enabled\":true,\"is_kind\":false,\"is_current\":false,\"version\":2,\"current_version\":3,\"children\":[]},{\"id\":\"3a0c6072-6aae-ceb2-874e-caf1db66371e\",\"pid\":\"3a0c55ac-292f-4cbb-88c2-ffa460fedf6a\",\"label\":\"EC3I流程管理测试用例流程模板-V3\",\"is_enabled\":true,\"is_kind\":false,\"is_current\":true,\"version\":3,\"current_version\":3,\"children\":[]}]},{\"id\":\"3a0c5b00-beed-323b-3ae1-41fcd115ad9c\",\"pid\":\"3a0c3b00-f9bf-7a20-cefc-e075ba2b905e\",\"label\":\"三级审核-V1\",\"is_enabled\":true,\"is_kind\":false,\"is_current\":true,\"version\":1,\"current_version\":1,\"children\":[]}]}]}]";
            
            List<ProcessTemplateV> bindKindJsonList = JsonConvert.DeserializeObject<List<ProcessTemplateV>>(bindKindList);
            list = FilterChildTemplateNodes(bindKindJsonList).Where(x=>string.IsNullOrEmpty(templateId) || x.id == templateId)?.ToList();

            int total = null == list? 0: list.Count;
            list = list.Skip((pager.Page - 1) * pager.Size).Take(pager.Size).ToList(); 

            return new Dictionary<string, object>
            {
                { CommonConst.ResultKey.IsOk, true },
                { CommonConst.ResultKey.Msg, "查询成功" },
                { CommonConst.ResultKey.RecordsTotal, total},
                { CommonConst.ResultKey.List, list },
            };
        }

        /// <summary>
        /// 处理获取到的流程模板数据
        /// 过滤掉流程类别，只保留模板数据
        /// </summary>
        /// <param name="nodes"></param>
        /// <returns></returns>
        public static List<ProcessTemplateV> FilterChildTemplateNodes(List<ProcessTemplateV> nodes)
        {
            List<ProcessTemplateV> filteredNodes = new List<ProcessTemplateV>();

            foreach (ProcessTemplateV node in nodes)
            {
                //is_kind 是否类别
                if (node.is_kind == "false")
                {
                    filteredNodes.Add(node);
                }

                if (node.children != null)
                {
                    filteredNodes.AddRange(FilterChildTemplateNodes(node.children));
                }
            }

            return filteredNodes;
        }

        /// <summary>
        /// 获取流程模板绑定列表
        /// </summary>
        /// <param name="approveType">审核类型</param>
        /// <param name="templateId">绑定流程</param>
        /// <param name="facId">厂别</param>
        /// <param name="eqpType">设备工站</param>
        /// <param name="modelId">设备型号</param>
        /// <returns></returns>
        public Dictionary<string, object> GetProcessBindList(string approveType, string templateId, string facId, string eqpType, string modelId)
        {
            var list = GetWEBQueryData("GetProcessList", _dataCenter.GetDefaultVer(),
                                        ("APPROVE_TYPE", approveType),
                                        ("BPM_PROC_TL_ID", templateId),
                                        ("FAC_ID", facId),
                                        ("EQP_TYPE", eqpType),
                                        ("MODEL_ID", modelId)).ToList();
            int total = null == list ? 0 : list.Count;
            return new Dictionary<string, object>
            {
                { CommonConst.ResultKey.IsOk, true },
                { CommonConst.ResultKey.Msg, "查询成功" },
                { CommonConst.ResultKey.RecordsTotal, total},
                { CommonConst.ResultKey.List, list },
            };
        }

        /// <summary>
        /// 获取流程的步骤信息及当前节点
        /// </summary>
        /// <param name="processId"></param>
        /// <returns></returns>
        public async Task<Dictionary<string, object>> GetProcessTraceInfo(string processId)
        {
            var procTraceInfo = await _dnoApiSrv.GetBpmProcessTrace(processId);
            //var procTraceInfo = "{\"PROC_DATA\":{\"ID\":\"3a0c608f-3ff1-d168-9f9b-98abbc97ee6a\",\"BPM_PROC_TL_ID\":\"3a0c5b00-beed-323b-3ae1-41fcd115ad9c\",\"OWNER\":\"3a0b7899-e99a-5b30-ef0c-ab0332dc72ba\",\"CREATE_TIME\":\"2023-07-13 16:33:39\",\"FINISH_TIME\":\"0001-01-01 00:00:00\",\"USED_DAYS\":0,\"MODIFY_BY\":\"zhuj\",\"MODIFY_TIME\":\"2023-07-13 16:33:39\",\"DELETE_TIME\":\"0001-01-01 00:00:00\",\"IS_DELETE\":false,\"STATUS\":1,\"IS_TEST\":false},\"PROC_TEMPALTE\":{\"ID\":\"3a0c5b00-beed-323b-3ae1-41fcd115ad9c\",\"NAME\":\"三级审核\",\"KIND_ID\":\"3a0c3b00-f9bf-7a20-cefc-e075ba2b905e\",\"VERSION\":1,\"CURRENT_VERSION\":0,\"PBPM_PROC_TL_ID\":\"3a0c3b01-c6a4-2dd4-4fe1-585ca426ef78\",\"DESCRIPTIONS\":\"第一次测试\",\"PROC_MAIN\":\"{\\\"stageConfig\\\":{\\\"width\\\":1300,\\\"height\\\":913,\\\"zoom\\\":100},\\\"wfNodeList\\\":[{\\\"wType\\\":\\\"wf-action-node\\\",\\\"id\\\":\\\"f25fb6eb3e674d7fa4507287f4aa4709\\\",\\\"name\\\":\\\"f25fb6eb3e674d7fa4507287f4aa4709\\\",\\\"title\\\":\\\"开始\\\",\\\"caption\\\":\\\"Start\\\",\\\"label\\\":\\\"开始\\\",\\\"x\\\":599.05,\\\"y\\\":112.55,\\\"imageWidth\\\":50,\\\"imageHeight\\\":50,\\\"icon\\\":\\\"start.png\\\",\\\"draggable\\\":true,\\\"disable\\\":false,\\\"lightColor\\\":null,\\\"nodetype\\\":\\\"begin\\\",\\\"isIn\\\":false,\\\"isOut\\\":false,\\\"remark\\\":\\\"\\\",\\\"endpoints\\\":[{\\\"id\\\":\\\"0f14b97f77564ad2bed8161d4eba8682\\\",\\\"condition\\\":\\\"\\\",\\\"color\\\":\\\"#409EFF\\\",\\\"x\\\":568,\\\"y\\\":119}],\\\"isvertical\\\":true,\\\"varName\\\":\\\"result1\\\",\\\"setting\\\":{\\\"normal\\\":{\\\"nodetype\\\":\\\"开始\\\",\\\"nodename\\\":\\\"发起流程\\\",\\\"allowoperation\\\":[1,2,3,8,9],\\\"label\\\":\\\"核准\\\",\\\"options\\\":{\\\"back\\\":1,\\\"retreat\\\":{\\\"mode\\\":1,\\\"ismultiselect\\\":true,\\\"users\\\":[]}}},\\\"candidate\\\":{\\\"users\\\":[],\\\"normal_rule\\\":1,\\\"nocandidate_rule\\\":1,\\\"multicandidate_rule\\\":{\\\"mode\\\":1,\\\"resultmode\\\":1,\\\"selectresult\\\":1}},\\\"outdate\\\":{\\\"parameter\\\":1,\\\"duringtime\\\":10,\\\"remind\\\":{\\\"mode\\\":[1,2],\\\"beforeminutes\\\":10,\\\"intervalminutes\\\":10},\\\"handle\\\":{\\\"mode\\\":1,\\\"retreatnode\\\":2},\\\"templateid\\\":\\\"\\\"},\\\"notice\\\":{\\\"allowoperation\\\":[2],\\\"templateid\\\":\\\"3a026505-aa35-f035-84cb-30e799e0a6d8\\\",\\\"ischoosesponsor\\\":true,\\\"ischooseothers\\\":false,\\\"others\\\":[]},\\\"rule\\\":{\\\"mode\\\":1,\\\"passcount\\\":1},\\\"expression\\\":[]}},{\\\"wType\\\":\\\"wf-action-node\\\",\\\"id\\\":\\\"d18d40695c1d49cca888add4b8bb6e32\\\",\\\"name\\\":\\\"d18d40695c1d49cca888add4b8bb6e32\\\",\\\"title\\\":\\\"人员\\\",\\\"caption\\\":\\\"Action\\\",\\\"label\\\":\\\"人员\\\",\\\"x\\\":599,\\\"y\\\":262.5,\\\"imageWidth\\\":50,\\\"imageHeight\\\":50,\\\"icon\\\":\\\"person.png\\\",\\\"draggable\\\":true,\\\"disable\\\":false,\\\"lightColor\\\":null,\\\"nodetype\\\":\\\"normal\\\",\\\"isIn\\\":false,\\\"isOut\\\":false,\\\"remark\\\":\\\"\\\",\\\"endpoints\\\":[{\\\"id\\\":\\\"0f14b97f77564ad2bed8161d4eba8681\\\",\\\"condition\\\":\\\"\\\",\\\"color\\\":\\\"#409EFF\\\",\\\"x\\\":498,\\\"y\\\":253}],\\\"isvertical\\\":true,\\\"varName\\\":\\\"result2\\\",\\\"setting\\\":{\\\"normal\\\":{\\\"nodetype\\\":\\\"普通\\\",\\\"nodename\\\":\\\"一级审核\\\",\\\"allowoperation\\\":[1,2,3,8,9,4,5,6],\\\"label\\\":\\\"核准\\\",\\\"options\\\":{\\\"back\\\":2,\\\"retreat\\\":{\\\"mode\\\":1,\\\"ismultiselect\\\":true,\\\"users\\\":[]}}},\\\"candidate\\\":{\\\"users\\\":[{\\\"mode\\\":\\\"2\\\",\\\"modename\\\":\\\"直接指定\\\",\\\"username\\\":\\\"朱进\\\",\\\"userid\\\":\\\"3a0b7899-e99a-5b30-ef0c-ab0332dc72ba\\\"}],\\\"normal_rule\\\":2,\\\"nocandidate_rule\\\":2,\\\"multicandidate_rule\\\":{\\\"mode\\\":1,\\\"resultmode\\\":1,\\\"selectresult\\\":1,\\\"allowcount\\\":\\\"1\\\"}},\\\"outdate\\\":{\\\"parameter\\\":1,\\\"duringtime\\\":10,\\\"remind\\\":{\\\"mode\\\":[1,2],\\\"beforeminutes\\\":10,\\\"intervalminutes\\\":10},\\\"handle\\\":{\\\"mode\\\":1,\\\"retreatnode\\\":2},\\\"templateid\\\":\\\"3a0a8545-749e-b525-f8eb-afc52ce64f49\\\"},\\\"notice\\\":{\\\"allowoperation\\\":[2,1],\\\"templateid\\\":\\\"3a0a8542-bd62-5d88-8a0c-0ca8c8debf15\\\",\\\"ischoosesponsor\\\":true,\\\"ischooseothers\\\":true,\\\"others\\\":[]},\\\"rule\\\":{\\\"mode\\\":1,\\\"passcount\\\":1},\\\"expression\\\":[]}},{\\\"wType\\\":\\\"wf-action-node\\\",\\\"id\\\":\\\"521b5db140184e0dba9ea32af84330b9\\\",\\\"name\\\":\\\"521b5db140184e0dba9ea32af84330b9\\\",\\\"title\\\":\\\"人员\\\",\\\"caption\\\":\\\"Action\\\",\\\"label\\\":\\\"人员\\\",\\\"x\\\":599.29,\\\"y\\\":412.79,\\\"imageWidth\\\":50,\\\"imageHeight\\\":50,\\\"icon\\\":\\\"person.png\\\",\\\"draggable\\\":true,\\\"disable\\\":false,\\\"lightColor\\\":null,\\\"nodetype\\\":\\\"normal\\\",\\\"isIn\\\":false,\\\"isOut\\\":false,\\\"remark\\\":\\\"\\\",\\\"endpoints\\\":[{\\\"id\\\":\\\"0f14b97f77564ad2bed8161d4eba8681\\\",\\\"condition\\\":\\\"\\\",\\\"color\\\":\\\"#409EFF\\\",\\\"x\\\":579,\\\"y\\\":423}],\\\"isvertical\\\":true,\\\"varName\\\":\\\"result3\\\",\\\"setting\\\":{\\\"normal\\\":{\\\"nodetype\\\":\\\"普通\\\",\\\"nodename\\\":\\\"二级审核\\\",\\\"allowoperation\\\":[1,2,3,8,9,4,5,6],\\\"label\\\":\\\"核准\\\",\\\"options\\\":{\\\"back\\\":2,\\\"retreat\\\":{\\\"mode\\\":1,\\\"ismultiselect\\\":true,\\\"users\\\":[]}}},\\\"candidate\\\":{\\\"users\\\":[{\\\"mode\\\":\\\"2\\\",\\\"modename\\\":\\\"直接指定\\\",\\\"username\\\":\\\"朱进\\\",\\\"userid\\\":\\\"3a0b7899-e99a-5b30-ef0c-ab0332dc72ba\\\"}],\\\"normal_rule\\\":2,\\\"nocandidate_rule\\\":1,\\\"multicandidate_rule\\\":{\\\"mode\\\":1,\\\"resultmode\\\":1,\\\"selectresult\\\":1,\\\"allowcount\\\":\\\"1\\\"}},\\\"outdate\\\":{\\\"parameter\\\":1,\\\"duringtime\\\":10,\\\"remind\\\":{\\\"mode\\\":[1,2],\\\"beforeminutes\\\":10,\\\"intervalminutes\\\":10},\\\"handle\\\":{\\\"mode\\\":1,\\\"retreatnode\\\":2},\\\"templateid\\\":\\\"3a0a8545-749e-b525-f8eb-afc52ce64f49\\\"},\\\"notice\\\":{\\\"allowoperation\\\":[2,1],\\\"templateid\\\":\\\"3a0a8542-bd62-5d88-8a0c-0ca8c8debf15\\\",\\\"ischoosesponsor\\\":true,\\\"ischooseothers\\\":true,\\\"others\\\":[]},\\\"rule\\\":{\\\"mode\\\":1,\\\"passcount\\\":1},\\\"expression\\\":[]}},{\\\"wType\\\":\\\"wf-action-node\\\",\\\"id\\\":\\\"10bbb816176a40bd88c535cb518c22f0\\\",\\\"name\\\":\\\"10bbb816176a40bd88c535cb518c22f0\\\",\\\"title\\\":\\\"人员\\\",\\\"caption\\\":\\\"Action\\\",\\\"label\\\":\\\"人员\\\",\\\"x\\\":599.09,\\\"y\\\":562.59,\\\"imageWidth\\\":50,\\\"imageHeight\\\":50,\\\"icon\\\":\\\"person.png\\\",\\\"draggable\\\":true,\\\"disable\\\":false,\\\"lightColor\\\":null,\\\"nodetype\\\":\\\"normal\\\",\\\"isIn\\\":false,\\\"isOut\\\":false,\\\"remark\\\":\\\"\\\",\\\"endpoints\\\":[{\\\"id\\\":\\\"0f14b97f77564ad2bed8161d4eba8681\\\",\\\"condition\\\":\\\"\\\",\\\"color\\\":\\\"#409EFF\\\",\\\"x\\\":586,\\\"y\\\":547}],\\\"isvertical\\\":true,\\\"varName\\\":\\\"result4\\\",\\\"setting\\\":{\\\"normal\\\":{\\\"nodetype\\\":\\\"普通\\\",\\\"nodename\\\":\\\"三级审核\\\",\\\"allowoperation\\\":[1,2,3,8,9,4,5,6],\\\"label\\\":\\\"核准\\\",\\\"options\\\":{\\\"back\\\":2,\\\"retreat\\\":{\\\"mode\\\":1,\\\"ismultiselect\\\":true,\\\"users\\\":[]}}},\\\"candidate\\\":{\\\"users\\\":[],\\\"normal_rule\\\":2,\\\"nocandidate_rule\\\":1,\\\"multicandidate_rule\\\":{\\\"mode\\\":1,\\\"resultmode\\\":1,\\\"selectresult\\\":1,\\\"allowcount\\\":\\\"1\\\"}},\\\"outdate\\\":{\\\"parameter\\\":1,\\\"duringtime\\\":10,\\\"remind\\\":{\\\"mode\\\":[1,2],\\\"beforeminutes\\\":10,\\\"intervalminutes\\\":10},\\\"handle\\\":{\\\"mode\\\":1,\\\"retreatnode\\\":2},\\\"templateid\\\":\\\"3a0a8545-749e-b525-f8eb-afc52ce64f49\\\"},\\\"notice\\\":{\\\"allowoperation\\\":[2,1],\\\"templateid\\\":\\\"3a0a8542-bd62-5d88-8a0c-0ca8c8debf15\\\",\\\"ischoosesponsor\\\":true,\\\"ischooseothers\\\":true,\\\"others\\\":[]},\\\"rule\\\":{\\\"mode\\\":1,\\\"passcount\\\":1},\\\"expression\\\":[]}},{\\\"wType\\\":\\\"wf-action-node\\\",\\\"id\\\":\\\"203c36afc81040519277aa207311992f\\\",\\\"name\\\":\\\"203c36afc81040519277aa207311992f\\\",\\\"title\\\":\\\"结束\\\",\\\"caption\\\":\\\"End\\\",\\\"label\\\":\\\"结束\\\",\\\"x\\\":599.3,\\\"y\\\":712.8,\\\"imageWidth\\\":50,\\\"imageHeight\\\":50,\\\"icon\\\":\\\"end.png\\\",\\\"draggable\\\":true,\\\"disable\\\":false,\\\"lightColor\\\":null,\\\"nodetype\\\":\\\"end\\\",\\\"isIn\\\":false,\\\"isOut\\\":false,\\\"remark\\\":\\\"\\\",\\\"endpoints\\\":[{\\\"id\\\":\\\"0f14b97f77564ad2bed8161d4eba8683\\\",\\\"condition\\\":\\\"\\\",\\\"color\\\":\\\"#409EFF\\\",\\\"x\\\":600,\\\"y\\\":683}],\\\"isvertical\\\":true,\\\"varName\\\":\\\"result5\\\",\\\"setting\\\":{\\\"normal\\\":{\\\"nodetype\\\":\\\"结束\\\",\\\"nodename\\\":\\\"流程结束\\\",\\\"allowoperation\\\":[1,2,3,8,9],\\\"label\\\":\\\"核准\\\",\\\"options\\\":{\\\"back\\\":1,\\\"retreat\\\":{\\\"mode\\\":1,\\\"ismultiselect\\\":true,\\\"users\\\":[]}}},\\\"candidate\\\":{\\\"users\\\":[],\\\"normal_rule\\\":1,\\\"nocandidate_rule\\\":1,\\\"multicandidate_rule\\\":{\\\"mode\\\":1,\\\"resultmode\\\":1,\\\"selectresult\\\":1}},\\\"outdate\\\":{\\\"parameter\\\":1,\\\"duringtime\\\":10,\\\"remind\\\":{\\\"mode\\\":[1,2],\\\"beforeminutes\\\":10,\\\"intervalminutes\\\":10},\\\"handle\\\":{\\\"mode\\\":1,\\\"retreatnode\\\":2},\\\"templateid\\\":\\\"\\\"},\\\"notice\\\":{\\\"allowoperation\\\":[2],\\\"templateid\\\":\\\"\\\",\\\"ischoosesponsor\\\":true,\\\"ischooseothers\\\":true,\\\"others\\\":[]},\\\"rule\\\":{\\\"mode\\\":1,\\\"passcount\\\":1},\\\"expression\\\":[]}}],\\\"wfConnectorList\\\":[{\\\"id\\\":\\\"f24cf6ac31794ff5bae5311ff7245ee7\\\",\\\"name\\\":\\\"f24cf6ac31794ff5bae5311ff7245ee7\\\",\\\"points\\\":[599.05,167.55,599.05,177.55,599.05,186.525,599,186.525,599,195.5,599,205.5],\\\"fromWFNode\\\":{\\\"x\\\":599.05,\\\"y\\\":167.55,\\\"wfNodeId\\\":\\\"f25fb6eb3e674d7fa4507287f4aa4709\\\",\\\"wfEndPointId\\\":\\\"0f14b97f77564ad2bed8161d4eba8682\\\"},\\\"toWFNode\\\":{\\\"x\\\":599,\\\"y\\\":205.5,\\\"wfNodeId\\\":\\\"d18d40695c1d49cca888add4b8bb6e32\\\",\\\"wfEndPointId\\\":\\\"TOP_BE_DIRECTED\\\"},\\\"pointerLength\\\":5,\\\"pointerWidth\\\":5,\\\"fill\\\":\\\"#409EFF\\\",\\\"stroke\\\":\\\"#409EFF\\\",\\\"dashed\\\":false,\\\"strokeWidth\\\":2,\\\"isvertical\\\":true},{\\\"id\\\":\\\"4b6f6c52f1a640e99b6d4567d4aecc2b\\\",\\\"name\\\":\\\"4b6f6c52f1a640e99b6d4567d4aecc2b\\\",\\\"points\\\":[599.29,467.79,599.29,477.79,599.29,486.69000000000005,599.09,486.69000000000005,599.09,495.59000000000003,599.09,505.59000000000003],\\\"fromWFNode\\\":{\\\"x\\\":599.29,\\\"y\\\":467.79,\\\"wfNodeId\\\":\\\"521b5db140184e0dba9ea32af84330b9\\\",\\\"wfEndPointId\\\":\\\"0f14b97f77564ad2bed8161d4eba8681\\\"},\\\"toWFNode\\\":{\\\"x\\\":599.09,\\\"y\\\":505.59000000000003,\\\"wfNodeId\\\":\\\"10bbb816176a40bd88c535cb518c22f0\\\",\\\"wfEndPointId\\\":\\\"TOP_BE_DIRECTED\\\"},\\\"pointerLength\\\":5,\\\"pointerWidth\\\":5,\\\"fill\\\":\\\"#409EFF\\\",\\\"stroke\\\":\\\"#409EFF\\\",\\\"dashed\\\":false,\\\"strokeWidth\\\":2,\\\"isvertical\\\":true},{\\\"id\\\":\\\"0582226be55744eca1c9cd4f4bcb1651\\\",\\\"name\\\":\\\"0582226be55744eca1c9cd4f4bcb1651\\\",\\\"points\\\":[599,317.5,599,327.5,599,336.645,599.29,336.645,599.29,345.79,599.29,355.79],\\\"fromWFNode\\\":{\\\"x\\\":599,\\\"y\\\":317.5,\\\"wfNodeId\\\":\\\"d18d40695c1d49cca888add4b8bb6e32\\\",\\\"wfEndPointId\\\":\\\"0f14b97f77564ad2bed8161d4eba8681\\\"},\\\"toWFNode\\\":{\\\"x\\\":599.29,\\\"y\\\":355.79,\\\"wfNodeId\\\":\\\"521b5db140184e0dba9ea32af84330b9\\\",\\\"wfEndPointId\\\":\\\"TOP_BE_DIRECTED\\\"},\\\"pointerLength\\\":5,\\\"pointerWidth\\\":5,\\\"fill\\\":\\\"#409EFF\\\",\\\"stroke\\\":\\\"#409EFF\\\",\\\"dashed\\\":false,\\\"strokeWidth\\\":2,\\\"isvertical\\\":true},{\\\"id\\\":\\\"88f0b6a5bc454b8d9c6414813101abba\\\",\\\"name\\\":\\\"88f0b6a5bc454b8d9c6414813101abba\\\",\\\"points\\\":[599.09,617.59,599.09,627.59,599.09,636.6949999999999,599.3,636.6949999999999,599.3,645.8,599.3,655.8],\\\"fromWFNode\\\":{\\\"x\\\":599.09,\\\"y\\\":617.59,\\\"wfNodeId\\\":\\\"10bbb816176a40bd88c535cb518c22f0\\\",\\\"wfEndPointId\\\":\\\"0f14b97f77564ad2bed8161d4eba8681\\\"},\\\"toWFNode\\\":{\\\"x\\\":599.3,\\\"y\\\":655.8,\\\"wfNodeId\\\":\\\"203c36afc81040519277aa207311992f\\\",\\\"wfEndPointId\\\":\\\"TOP_BE_DIRECTED\\\"},\\\"pointerLength\\\":5,\\\"pointerWidth\\\":5,\\\"fill\\\":\\\"#409EFF\\\",\\\"stroke\\\":\\\"#409EFF\\\",\\\"dashed\\\":false,\\\"strokeWidth\\\":2,\\\"isvertical\\\":true}]}\",\"IS_ENABLED\":true,\"CREATE_BY\":\"admin\",\"CREATE_TIME\":\"2023-07-12 14:39:54\",\"MODIFY_BY\":\"admin\",\"MODIFY_TIME\":\"2023-07-12 14:39:54\",\"DELETE_TIME\":\"0001-01-01 00:00:00\",\"IS_DELETE\":false},\"PROC_STEPS\":[{\"STEP_ID\":\"3a0c608f-3ff6-f3fe-3fd3-2d4191d7ec94\",\"STEP_NAME\":\"开始\",\"ACTION_NAME\":\"开始\",\"HANDLER_NAME\":\"朱进\",\"CREATE_TIME\":\"2023-07-13 16:33:39\",\"FINISH_TIME\":\"2023-07-13 16:33:39\",\"IS_HANDLE\":true,\"COMMENTS\":\"创建流程实例\",\"USED_MINS\":0,\"WFNODE_ID\":\"f25fb6eb3e674d7fa4507287f4aa4709\",\"OPERATION_NAME\":\"提交\",\"OPERATION_KIND\":1,\"IS_IN_USE\":true,\"IS_AUTO_BUILD\":true},{\"STEP_ID\":\"3a0c608f-3fff-5800-3c87-f902787bdc84\",\"STEP_NAME\":\"人员\",\"ACTION_NAME\":\"人员\",\"HANDLER_NAME\":\"朱进\",\"CREATE_TIME\":\"2023-07-13 16:33:39\",\"IS_HANDLE\":false,\"USED_MINS\":0,\"WFNODE_ID\":\"d18d40695c1d49cca888add4b8bb6e32\",\"OPERATION_NAME\":\"开始登记\",\"OPERATION_KIND\":0,\"IS_IN_USE\":true,\"IS_AUTO_BUILD\":false}]}";
            return new Dictionary<string, object>
            {
                { CommonConst.ResultKey.IsOk, true },
                { CommonConst.ResultKey.Msg, "查询成功" }, 
                { CommonConst.ResultKey.Dict, procTraceInfo },
            };
        }

        /// <summary>
        /// 获取人员节点审批信息（审批人、审批时间、审批备注）
        /// </summary>
        /// <param name="processId"></param>
        /// <returns></returns>
        public async Task<Dictionary<string, object>> GetApproveInfoGroupByNode(string processId)
        {
            Dictionary<string, List<ProcessNodeResultV>> approveList = new();

            //查询流程追踪数据
            var procTraceInfo = await _dnoApiSrv.GetBpmProcessTrace(processId);
            JObject procTraceObj = JObject.Parse(procTraceInfo);

            //2.过滤出当前处理人的步骤信息
            var stepHandleList = procTraceObj["PROC_STEPS"].ToList();
            var currentHandleStep = stepHandleList.Where(v => "true".Equals(v["IS_HANDLE"].ToString().ToLower())
                                                                   && "true".Equals(v["IS_IN_USE"].ToString().ToLower())
                                                                   && !"true".Equals(v["IS_AUTO_BUILD"].ToString().ToLower()))
                                                  .OrderByDescending(v => v["FINISH_TIME"].ToString())
                                                  .FirstOrDefault();
            if (null == currentHandleStep) {
                return new Dictionary<string, object>
                {
                    { CommonConst.ResultKey.IsOk, false },
                    { CommonConst.ResultKey.Msg, "未查询到审批详细信息！" },
                    { CommonConst.ResultKey.Dict, null },
                };
            }

            //3.获取所有caption为action的NODE节点（人员节点）
            JObject procWfNodeObj = JObject.Parse(procTraceObj["PROC_TEMPALTE"]["PROC_MAIN"].ToString());
            var wfNodeAllList = procWfNodeObj["wfNodeList"].ToList();
            var wfNodeToHandleList = wfNodeAllList.Where(v => null != v && v["caption"].ToString().ToLower() == "action").ToList(); 

            //5.获取每一个人员NODE节点的审批状态、审批人、审批时间（需要理解NODE节点与STETP节点的区别）
            // 获取每一级人员审批详细信息(当前NODE节点记录到最新的审批结果（非最终结果）即可)   
            int wfNodeToHandleLength = wfNodeToHandleList.Count > 0 ? wfNodeToHandleList.Count : 0;
            int currentHandleNodeIndex = wfNodeToHandleList.FindIndex(v => v["id"].ToString() == currentHandleStep["WFNODE_ID"].ToString());
            for (int index = 0; index < wfNodeToHandleLength; index++)
            {
                if (index > currentHandleNodeIndex) break;
                var wfNodeId = wfNodeToHandleList[index]["id"].ToString();
                var wfNodeLastHandleStepList = stepHandleList.Where(step => step["WFNODE_ID"].ToString() == wfNodeId
                                                                    && "true".Equals(step["IS_HANDLE"].ToString().ToLower())
                                                                    && "true".Equals(step["IS_IN_USE"].ToString().ToLower())
                                                                    && !"true".Equals(step["IS_AUTO_BUILD"].ToString().ToLower()))
                                                        .OrderBy(v => v["FINISH_TIME"].ToString())
                                                        .ToList();
                List<ProcessNodeResultV> processNodeResultList = new();
                foreach (var wfNodeLastHandleStep in wfNodeLastHandleStepList) {
                    var hander = wfNodeLastHandleStep["HANDLER_NAME"]?.ToString();
                    var comments = wfNodeLastHandleStep["COMMENTS"]?.ToString();
                    var handerTime = wfNodeLastHandleStep["FINISH_TIME"]?.ToString();
                    DateTime.TryParseExact(handerTime, "yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime handerDateTime);
                    processNodeResultList.Add(
                    new ProcessNodeResultV
                    {
                        HANDLER_NAME = hander,
                        COMMENTS = comments,
                        FINISH_TIME = handerDateTime,
                    });
                }
                approveList.Add(wfNodeId, processNodeResultList);
            }
            return new Dictionary<string, object>
            {
                { CommonConst.ResultKey.IsOk, true },
                { CommonConst.ResultKey.Msg, "查询成功" },
                { CommonConst.ResultKey.Dict, approveList },
            };
        }

        /// <summary>
        /// 创建流程实例
        /// </summary>
        /// <param name="approveType"></param>
        /// <param name="approveData"></param>
        /// <param name="bpmConfig"></param>
        /// <param name="userId"></param>
        /// <param name="token"></param>
        /// <returns></returns>
        public async Task<Dictionary<string, object>> CreateBpmProcess(string approveType,
            JObject approveData, ApproveConfigBpm bpmConfig, string userId, string token)
        {
            Dictionary<string, object> dic = new Dictionary<string, object>
            {
                { CommonConst.ResultKey.IsOk, null},
                { CommonConst.ResultKey.Msg , null },
            }; 
            if (null == bpmConfig || string.IsNullOrEmpty(bpmConfig.BPM_PROC_TL_ID)) {
                dic[CommonConst.ResultKey.IsOk] = false;
                dic[CommonConst.ResultKey.Msg] = "请先绑定流程！";
                return dic;
            }

            // 创建流程实例 
            string bpmConfigJson = JsonConvert.SerializeObject(bpmConfig); // 将 bpmConfig 序列化为 JSON 字符串 
            JObject bpmConfigJObject = JObject.Parse(bpmConfigJson); // 将 JSON 字符串转换为 JObject
            // 将 bpmConfigJObject 的属性合并到 approveData 中
            approveData.Merge(bpmConfigJObject, new JsonMergeSettings
            {
                MergeArrayHandling = MergeArrayHandling.Union
            });
            approveData["approveType"] = approveType;
            var bpmAddRes = await _dnoApiSrv.CreateBpmProcess(bpmConfig.BPM_PROC_TL_ID, approveType, approveData.ToString(), token);
            ProcessCreateResultV bpmAddObj = JsonConvert.DeserializeObject<ProcessCreateResultV>(bpmAddRes);
            if (!"true".Equals(bpmAddObj.IS_SUCCESS))
            {
                dic[CommonConst.ResultKey.IsOk] = false;
                dic[CommonConst.ResultKey.Msg] = "流程实例创建失败！";
                return dic;
            }

            //更新流程实例相关业务逻辑
            int result = 0;
            bool bpmLink = false;
            switch (approveType) {
                case ApproveType.Recipe:
                    Dictionary<string, object> _dicInfo = new Dictionary<string, object>() {
                        { "RECIPE_STATE", "A" },
                        { "BPM_PROC_ID", bpmAddObj.BPM_PROC_ID},
                        { "F_APPROVE_DESC", null },
                        { "S_APPROVE_DESC", null },
                        { "T_APPROVE_DESC", null },
                        { "F_APPROVE_USER", null },
                        { "S_APPROVE_USER", null },
                        { "T_APPROVE_USER", null },
                        { "F_APPROVE_TIME", null },
                        { "S_APPROVE_TIME", null },
                        { "T_APPROVE_TIME", null },
                        { "UPDATE_USER", userId },
                        { "UPDATE_TIME", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") },
                        { "REMARK", "发起审批流程" }
                    };
                    Dictionary<string, object> _dicWhere = new Dictionary<string, object>
                    {
                        { "RECIPE_ID", approveData["RECIPE_ID"].ToString() },
                        { "EQP_ID", approveData["EQP_ID"].ToString() },
                        { "MODEL_ID", approveData["MODEL_ID"].ToString() },
                        { "PROD_TYPE", approveData["PROD_TYPE"].ToString()},
                        { "RECIPE_VER", approveData["RECIPE_VER"].ToString()}
                    };                    
                    var _arrWhere = TntUtility.DictionaryToValueTuple(_dicWhere);
                    result = TntExtend.ExecuteUpdate(_settings.ConnStr.DataBase.Key, "RECIPE_DRAFT", _dicInfo, _arrWhere);
                    bpmLink = result > 0;
                    break;
                case ApproveType.Ewi:
                    Dictionary<string, object> _dicEwiInfo = new Dictionary<string, object>() {
                        { "EWI_STATE", "A" },
                        { "BPM_PROC_ID", bpmAddObj.BPM_PROC_ID},
                        { "CHECK_USER", null },
                        { "CONFIRM_USER", null },
                        { "CHECK_TIME", null },
                        { "CONFIRM_TIME", null },
                        { "EVENT_USER", userId },
                        { "EVENT_TIME", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") },
                        { "REMARK", "发起审批流程" }
                    };
                    Dictionary<string, object> _dicEwiWhere = new Dictionary<string, object>
                    {
                        { "EQP_TYPE", approveData["EQP_TYPE"].ToString()},
                        { "FAC_ID", approveData["FAC_ID"].ToString()},
                        { "VENDER_ID", approveData["VENDER_ID"].ToString()},
                        { "WAFER_TYPE", approveData["WAFER_TYPE"].ToString() },
                        { "DIE_TYPE", approveData["DIE_TYPE"].ToString() },
                        { "ROWCT", approveData["ROWCT"].ToString() },
                        { "COLCT", approveData["COLCT"].ToString() },
                        { "FNLOC", approveData["FNLOC"].ToString() },
                        { "EWI_VER", approveData["EWI_VER"].ToString() }
                    };
                    var _arrEwiWhere = TntUtility.DictionaryToValueTuple(_dicEwiWhere);
                    result = TntExtend.ExecuteUpdate(_settings.ConnStr.DataBase.Key, "WAFER_EWI", _dicEwiInfo, _arrEwiWhere);
                    bpmLink = result > 0;
                    break;
                case ApproveType.AlarmRepeat:
                    Dictionary<string, object> _dicAlarmInfo = new Dictionary<string, object>() {
                        { "APPROVE_STATE", "A" },
                        { "BPM_PROC_ID", bpmAddObj.BPM_PROC_ID},
                        { "FIRST_AUDIT_USER", null },
                        { "SECOND_AUDIT_USER", null },
                        { "FIRST_AUDIT_TIME", null },
                        { "SECOND_AUDIT_TIME", null },
                        { "EDIT_USER", userId },
                        { "EDIT_TIME", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") },
                        { "REMARK", "发起审批流程" }
                    };
                    Dictionary<string, object> _dicAlarmWhere = new Dictionary<string, object>
                    {
                        { "MODEL_ID", approveData["MODEL_ID"].ToString()},
                        { "EQP_ID", approveData["EQP_ID"].ToString()},
                        { "ALARM_ID", approveData["ALARM_ID"].ToString()},
                        { "ALARM_VER", approveData["ALARM_VER"].ToString() }
                    };
                    var _arrAlarmWhere = TntUtility.DictionaryToValueTuple(_dicAlarmWhere);
                    result = TntExtend.ExecuteUpdate(_settings.ConnStr.DataBase.Key, "ALARM_LOCK_CONFIG", _dicAlarmInfo, _arrAlarmWhere);
                    bpmLink = result > 0;
                    break;
            } 
            if (!bpmLink) {
                dic[CommonConst.ResultKey.IsOk] = false;
                dic[CommonConst.ResultKey.Msg] = "流程与业务信息关联失败！";
                return dic;
            }
            dic[CommonConst.ResultKey.IsOk] = true;
            dic[CommonConst.ResultKey.Msg] = "流程绑定成功！";
            return dic;
        } 

        /// <summary>
        /// 绑定流程
        /// </summary>
        /// <param name="approveConfigBpm"></param> 
        /// <param name="userId"></param>
        /// <param name="msg"></param>
        /// <returns></returns>
        public bool SaveOrUpdateApproveConfigBpm(ApproveConfigBpm approveConfigBpm, string userId, ref string msg)
        {
            bool result = false;
            try
            {
                if (tnt.IsExits(approveConfigBpm))
                {
                    approveConfigBpm.EVENT_USER = userId;
                    approveConfigBpm.EVENT_NAME = CommonConst.EVENT_NAME.Update;
                    approveConfigBpm.EVENT_TIME = DateTime.Now;
                    result = tnt.Update(approveConfigBpm);
                    msg = result ? "Update sucess" : "Update fail"; 
                }
                else
                {
                    approveConfigBpm.EVENT_USER = userId;
                    approveConfigBpm.EVENT_NAME = CommonConst.EVENT_NAME.Insert;
                    approveConfigBpm.EVENT_TIME = DateTime.Now;
                    result = tnt.Insert(approveConfigBpm);
                    msg = result ? "Insert sucess" : "Insert fail";
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            return result;
        }
        #endregion

        #region BPM待办事项
        /// <summary>
        /// 获取获BPM待办事项
        /// </summary>
        /// <param name="token"></param>
        /// <param name="bpmTaskType"></param>
        /// <param name="processName"></param>
        /// <param name="ownerName"></param>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <param name="pager"></param>
        /// <returns></returns>
        public async Task<Dictionary<string, object>> GetProcessTaskList(string token, string bpmTaskType, string processName, 
            string ownerName, string startTime, string endTime, [FromQuery] Pager pager)
        {
            var procTaskList = await _dnoApiSrv.GetBpmTaskList(token, bpmTaskType, processName, ownerName, startTime, endTime, pager.Page, pager.Size);
            //var procTaskList = "{\"Item1\":[{\"BPM_PROC_ID\":\"3a0c608f-3ff1-d168-9f9b-98abbc97ee6a\",\"TL_NAME\":\"三级审核\",\"OWNER_NAME\":\"朱进\",\"CREATE_TIME\":\"2023-07-13 16:33:39\",\"CURRENT_STEP\":\"人员(朱进)\",\"CLIENT_NAME\":\"DNO\",\"STATUS\":1,\"VERSION\":1,\"REF_TYPE\":0}],\"Item2\":1}";
            JObject procTaskListFmt = JsonConvert.DeserializeObject<JObject>(procTaskList);

            int total = procTaskListFmt.ContainsKey("Item2") ? (int)procTaskListFmt["Item2"] : 0;
            return new Dictionary<string, object>
            {
                { CommonConst.ResultKey.IsOk, true },
                { CommonConst.ResultKey.Msg, "查询成功" },
                { CommonConst.ResultKey.RecordsTotal, total},
                { CommonConst.ResultKey.List, procTaskListFmt["Item1"].ToString() },
            };
        }

        /// <summary>
        /// 流程实例-处理
        /// </summary>
        /// <param name="processId"></param>
        /// <param name="executeRemark"></param>
        /// <param name="executeType"></param>
        /// <param name="userId"></param>
        /// <param name="token"></param>
        /// <returns></returns>
        public async Task<Dictionary<string, object>> ExecuteBpmProcess(string processId, string executeRemark, 
            string executeType, string userId, string token)
        {
            //声明变量
            bool bpmLink = false;
            TransactionHelper transHelper = new TransactionHelper();
            Dictionary<string, object> dic = new Dictionary<string, object>
            {
                { CommonConst.ResultKey.IsOk, null},
                { CommonConst.ResultKey.Msg , null }
            };
            List<(string, object)> _dicWhere = new List<(string, object)>
            {
                ("BPM_PROC_ID", processId)
            };

            //流程实例处理
            ProcessExecuteV processExecuteV = new ProcessExecuteV
            {
                BPM_PROC_ID = processId,
                OPERATION_KIND = executeType,
                OPINION = executeRemark
            };
            var res = await _dnoApiSrv.ExecuteBpmProcess(token, processExecuteV);
            JObject resParse = JObject.Parse(res);
            var resFlag = resParse["IS_SUCCESS"].ToString().ToLower();
            if (!"true".Equals(resFlag))
            {
                dic[CommonConst.ResultKey.IsOk] = false;
                dic[CommonConst.ResultKey.Msg] = "审核失败！";
                return dic;
            }

            //流程处理成功，更新相关业务信息
            try {
                //获取流程追踪详情数据
                var procTraceInfo = await _dnoApiSrv.GetBpmProcessTrace(processId);
                JObject procTraceObj = JObject.Parse(procTraceInfo);

                //1.获取整个流程的处理状态（1=审批中 2=审批通过 3=审批拒绝）
                var bpmProcessStatus = procTraceObj["PROC_DATA"]["STATUS"].ToString(); 

                //2.过滤出当前处理人的步骤信息
                var stepHandleList = procTraceObj["PROC_STEPS"].ToList();
                var currentHandleStep = stepHandleList.Where(v => "true".Equals(v["IS_HANDLE"].ToString().ToLower()) 
                                                                       && "true".Equals(v["IS_IN_USE"].ToString().ToLower())
                                                                       && !"true".Equals(v["IS_AUTO_BUILD"].ToString().ToLower()))
                                                      .OrderByDescending(v => v["FINISH_TIME"].ToString())
                                                      .FirstOrDefault();

                //3.获取所有caption为action的NODE节点（人员节点）
                JObject procWfNodeObj = JObject.Parse(procTraceObj["PROC_TEMPALTE"]["PROC_MAIN"].ToString());
                var wfNodeAllList = procWfNodeObj["wfNodeList"].ToList();
                var wfNodeToHandleList = wfNodeAllList.Where(v => null != v && v["caption"].ToString().ToLower() == "action").ToList();

                //4.过滤出下一Node节点处理人的步骤信息 
                string nextHandleNodeId = stepHandleList.Select(v => v["WFNODE_ID"].ToString()).Distinct().LastOrDefault();
                nextHandleNodeId = nextHandleNodeId.Equals(currentHandleStep["WFNODE_ID"].ToString()) ? "" : nextHandleNodeId; 

                //5.获取每一个人员NODE节点的最终审批状态、审批人、审批时间（需要理解NODE节点与STETP节点的区别）
                // 获取每一级审批的最终结果(当前NODE节点记录最新的审批结果（非最终结果）即可) 
                List<ProcessNodeResultV> processNodeResultList = new();
                int wfNodeToHandleLength = wfNodeToHandleList.Count > 0 ? wfNodeToHandleList.Count : 0;
                int currentHandleNodeIndex = wfNodeToHandleList.FindIndex(v => v["id"].ToString() == currentHandleStep["WFNODE_ID"].ToString());
                for (int index = 0; index < wfNodeToHandleLength; index++) {                    
                    var wfNodeLastHandleStep = stepHandleList.Where(step => step["WFNODE_ID"].ToString() == wfNodeToHandleList[index]["id"].ToString()
                                                                        && "true".Equals(step["IS_HANDLE"].ToString().ToLower())
                                                                        && "true".Equals(step["IS_IN_USE"].ToString().ToLower())
                                                                        && !"true".Equals(step["IS_AUTO_BUILD"].ToString().ToLower()))
                                                            .OrderByDescending(v => v["FINISH_TIME"].ToString())
                                                            .FirstOrDefault();
                    if (null == wfNodeLastHandleStep || index > currentHandleNodeIndex) break; 

                    var hander = wfNodeLastHandleStep["HANDLER_NAME"]?.ToString();
                    var comments = wfNodeLastHandleStep["COMMENTS"]?.ToString();
                    var handerTime = wfNodeLastHandleStep["FINISH_TIME"]?.ToString();
                    DateTime.TryParseExact(handerTime, "yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime handerDateTime);
                    processNodeResultList.Add(
                    new ProcessNodeResultV
                    {
                        HANDLER_NAME = hander,
                        COMMENTS = comments,
                        FINISH_TIME = handerDateTime,
                    });
                } 

                // 二级审核 A-O1-Y
                // 三级审核 A-O1-O2-Y
                string approveState = string.Empty;
                switch (bpmProcessStatus)
                {
                    case BpmProcessStatus.INAPPROVAL:
                        int statusSeq = processNodeResultList.Count > 0 ? processNodeResultList.Count : 0;
                        // 出现下一步人员Node信息，说明当前Node节点已处理完成
                        if (string.IsNullOrEmpty(nextHandleNodeId))
                        {
                            approveState = statusSeq - 1 > 0 ? "O" + (statusSeq - 1) : "A"; 
                        }
                        else 
                        {
                            approveState = "O" + statusSeq;
                        }              
                        break;
                    case BpmProcessStatus.APPROVE:
                        approveState = "Y";
                        break;
                    case BpmProcessStatus.REFUSE:
                        approveState = "N";
                        break;
                } 

                //获取当前处理步骤的备注信息
                string stepHandleRemark = currentHandleStep["COMMENTS"]?.ToString();
                //获取业务类型
                var approveType = stepHandleList[0]["COMMENTS"].ToString();
                switch (approveType)
                {
                    case ApproveType.Recipe:
                        RecipeDraft recipeDraft = tnt.Select<RecipeDraft>(("BPM_PROC_ID", processId)).FirstOrDefault();
                        if (null == recipeDraft) break;

                        /*Dictionary<string, object> _dicInfo = new Dictionary<string, object>() {
                            { "RECIPE_STATE", approveState },
                            { "F_APPROVE_TIME", fDateTime},
                            { "S_APPROVE_TIME", sDateTime },
                            { "T_APPROVE_TIME", tDateTime },
                            { "F_APPROVE_DESC", fComments },
                            { "S_APPROVE_DESC", sComments },
                            { "T_APPROVE_DESC", tComments },
                            { "F_APPROVE_USER", fHander},
                            { "S_APPROVE_USER", sHander},
                            { "T_APPROVE_USER", tHander}
                        };
                        var updateSql = tnt.GetBean(_settings.ConnStr.DataBase.Key).GetSpliceUpdateSql("RECIPE_DRAFT", _dicInfo, TntUtility.getEqualPar(_dicWhere.ToArray()));
                        transHelper.AddSqlTrans(_settings.ConnStr.DataBase.Key, updateSql, _dicWhere.ToArray());*/
                        recipeDraft.RECIPE_STATE = approveState;
                        recipeDraft.F_APPROVE_TIME = processNodeResultList.Count > 0 ? processNodeResultList[0].FINISH_TIME : null;
                        recipeDraft.S_APPROVE_TIME = processNodeResultList.Count > 1 ? processNodeResultList[1].FINISH_TIME : null;
                        recipeDraft.T_APPROVE_TIME = processNodeResultList.Count > 2 ? processNodeResultList[2].FINISH_TIME : null;
                        recipeDraft.F_APPROVE_USER = processNodeResultList.Count > 0 ? processNodeResultList[0].HANDLER_NAME : null;
                        recipeDraft.S_APPROVE_USER = processNodeResultList.Count > 1 ? processNodeResultList[1].HANDLER_NAME : null;
                        recipeDraft.T_APPROVE_USER = processNodeResultList.Count > 2 ? processNodeResultList[2].HANDLER_NAME : null;
                        recipeDraft.F_APPROVE_DESC = processNodeResultList.Count > 0 ? processNodeResultList[0].COMMENTS : null;
                        recipeDraft.S_APPROVE_DESC = processNodeResultList.Count > 1 ? processNodeResultList[1].COMMENTS : null;
                        recipeDraft.T_APPROVE_DESC = processNodeResultList.Count > 2 ? processNodeResultList[2].COMMENTS : null;

                        //不添加改行会报错，如不允许从数据类型 nvarchar 到 varbinary(max) 的隐式转换。请使用 CONVERT 函数来运行此查询。
                        //已测试，添加该行不更新此【RECIPE_DATA】字段的数据
                        recipeDraft.RECIPE_DATA = Array.Empty<byte>(); 

                        transHelper.AddUpdateTrans(recipeDraft);

                        if ("Y".Equals(approveState)) {//审核通过，生成正式配方                            
                            Recipe recipe = new Recipe()
                            {
                                RECIPE_ID = recipeDraft.RECIPE_ID,
                                EQP_ID = recipeDraft.EQP_ID,
                                MODEL_ID = recipeDraft.MODEL_ID,
                                PROD_TYPE = recipeDraft.PROD_TYPE,
                                PROD_ID = recipeDraft.PROD_ID,
                                PROC_PKG_ID = recipeDraft.PROC_PKG_ID,
                                UPLOAD_EQP_ID = recipeDraft.UPLOAD_EQP_ID,
                                RECIPE_VER = recipeDraft.RECIPE_VER,
                                RECIPE_STATE = "Y",
                                UPDATE_USER = userId,
                                UPDATE_TIME = DateTime.Now,
                                REMARK = "审批通过",
                                MAIN_RECIPE_ID = recipeDraft.MAIN_RECIPE_ID,
                                LOGICAL_ID = recipeDraft.LOGICAL_ID,
                                PHYSICAL_ID = recipeDraft.PHYSICAL_ID,
                                SEQUENCE = recipeDraft.SEQUENCE,
                                PRIORITY = recipeDraft.PRIORITY,
                                UPPER_RECIPE_ID = recipeDraft.UPPER_RECIPE_ID,
                                CHAMBER_ID = recipeDraft.CHAMBER_ID,
                                IS_SEQUENCE = recipeDraft.IS_SEQUENCE
                            };
                            Recipe oldRecipe= tnt.Select<Recipe>(("RECIPE_ID", recipeDraft.RECIPE_ID),
                                            ("EQP_ID", recipeDraft.EQP_ID),
                                            ("MODEL_ID", recipeDraft.MODEL_ID),
                                            ("PROD_TYPE", recipeDraft.PROD_TYPE)).FirstOrDefault();
                            if (null == oldRecipe)
                            {
                                transHelper.AddInsertTrans(recipe);                                                                      
                            }
                            else {
                                //Recipe表中MAIN_RECIPE_ID不是主键，但是实体类Recipe中MAIN_RECIPE_ID却是主键？？？？？
                                /*string mainRecipeId = string.IsNullOrEmpty(recipeDraft.MAIN_RECIPE_ID) ? recipeDraft.RECIPE_ID : recipeDraft.MAIN_RECIPE_ID;
                                var _arrRecipeInfo = TntUtility.ModelToValueTuple(recipe,true);
                                var _dicRecipeInfo = TntUtility.ValueTupleToDictionary(_arrRecipeInfo);
                                var updateSql = tnt.GetBean(_settings.ConnStr.DataBase.Key).GetSpliceUpdateSql("RECIPE", _dicRecipeInfo, TntUtility.getEqualPar(_dicWhere.ToArray()));
                                
                                transHelper.AddSqlTrans(_settings.ConnStr.DataBase.Key, updateSql, _dicWhere.ToArray()); 
                                        bool isExits = tnt.IsExits<Recipe>(("RECIPE_ID", recipeDraft.RECIPE_ID),
                                            ("EQP_ID", recipeDraft.EQP_ID),
                                            ("MODEL_ID", recipeDraft.MODEL_ID),
                                            ("PROD_TYPE", recipeDraft.PROD_TYPE)，
                                            （"MAIN_RECIPE_ID"）);

                                transHelper.AddUpdateTrans(recipe);*/
                            }                            
                        } 
                        bpmLink = transHelper.RunTransaction() > 0;
                        break;
                    case ApproveType.Ewi:
                        WaferEwi ewiItem = tnt.Select<WaferEwi>(("BPM_PROC_ID", processId)).FirstOrDefault();
                        if (null == ewiItem) break;
                         
                        Dictionary<string, object> _dicEwiInfo = new Dictionary<string, object>() {
                            { "EWI_STATE", approveState },
                            { "REMARK", stepHandleRemark},
                            { "CHECK_TIME",  processNodeResultList.Count > 0 ? processNodeResultList[0].FINISH_TIME : null },
                            { "CONFIRM_TIME",  processNodeResultList.Count > 1 ? processNodeResultList[1].FINISH_TIME : null  },
                            { "CHECK_USER",  processNodeResultList.Count > 0 ? processNodeResultList[0].HANDLER_NAME : null  },
                            { "CONFIRM_USER",  processNodeResultList.Count > 1 ? processNodeResultList[1].HANDLER_NAME : null  }
                        };
                        var updateEwiSql = tnt.GetBean(_settings.ConnStr.DataBase.Key).GetSpliceUpdateSql("WAFER_EWI", _dicEwiInfo, TntUtility.getEqualPar(_dicWhere.ToArray()));
                        //拼接参数合并(按顺序拼接)
                        var parms = _dicEwiInfo.Select(a => ValueTuple.Create(a.Key, a.Value)).Concat(_dicWhere.Select(b => ValueTuple.Create(b.Item1, b.Item2))).ToArray();
                        transHelper.AddSqlTrans(_settings.ConnStr.DataBase.Key, updateEwiSql, parms);

                        WaferEwiHist ewiItemHist = new WaferEwiHist()
                        {
                            TIME_KEY = TimeUtil.GetNowDateTime_20(),
                            EQP_TYPE = ewiItem.EQP_TYPE,
                            FAC_ID = ewiItem.FAC_ID,
                            VENDER_ID = ewiItem.VENDER_ID,
                            WAFER_TYPE = ewiItem.WAFER_TYPE,
                            DIE_TYPE = ewiItem.DIE_TYPE,
                            ROWCT = ewiItem.ROWCT,
                            COLCT = ewiItem.COLCT,
                            FNLOC = ewiItem.FNLOC,
                            EWI_STATE = approveState,
                            EWI_VER = ewiItem.EWI_VER,
                            REFP_INFO = ewiItem.REFP_INFO,
                            REFP1_X = ewiItem.REFP1_X,
                            REFP1_Y = ewiItem.REFP1_Y,
                            REFP2_X = ewiItem.REFP2_X,
                            REFP2_Y = ewiItem.REFP2_Y,
                            REFP3_X = ewiItem.REFP3_X,
                            REFP3_Y = ewiItem.REFP3_Y,
                            REFP4_X = ewiItem.REFP4_X,
                            REFP4_Y = ewiItem.REFP4_Y,
                            FILE_ROT = ewiItem.FILE_ROT,
                            FILE_NO = ewiItem.FILE_NO,
                            FILE_VER = ewiItem.FILE_VER,
                            CREATE_USER = userId,
                            CREATE_TIME = DateTime.Now,
                            CHECK_USER = processNodeResultList[0]?.HANDLER_NAME,
                            CHECK_TIME = processNodeResultList[0]?.FINISH_TIME,
                            CONFIRM_USER = processNodeResultList[1]?.HANDLER_NAME,
                            CONFIRM_TIME = processNodeResultList[1]?.FINISH_TIME,
                            EVENT_USER = userId,
                            EVENT_TIME = DateTime.Now,
                            REMARK = ewiItem.REMARK,
                            DEPT_ID = ewiItem.DEPT_ID
                        };
                        transHelper.AddInsertTrans(ewiItemHist);

                        bpmLink = transHelper.RunTransaction() > 0;
                        break;
                    case ApproveType.AlarmRepeat:
                        AlarmLockConfig alarmItem = tnt.Select<AlarmLockConfig>(("BPM_PROC_ID", processId)).FirstOrDefault();
                        if (null == alarmItem) break;
                         
                        Dictionary<string, object> _dicAlarmInfo = new Dictionary<string, object>() {
                            { "APPROVE_STATE", approveState },
                            { "REMARK", stepHandleRemark },
                            { "FIRST_AUDIT_TIME", processNodeResultList.Count > 0 ? processNodeResultList[0].FINISH_TIME : null   },
                            { "SECOND_AUDIT_TIME", processNodeResultList.Count > 1 ? processNodeResultList[1].FINISH_TIME : null   },
                            { "FIRST_AUDIT_USER", processNodeResultList.Count > 0 ? processNodeResultList[0].HANDLER_NAME : null   },
                            { "SECOND_AUDIT_USER", processNodeResultList.Count > 1 ? processNodeResultList[1].HANDLER_NAME : null   },
                        };  
                        int result = TntExtend.ExecuteUpdate(_settings.ConnStr.DataBase.Key, "ALARM_LOCK_CONFIG", _dicAlarmInfo, _dicWhere.ToArray());
                        bpmLink = result > 0;
                        break;
                }
            }
            catch (Exception ex)
            {
                dic[CommonConst.ResultKey.IsOk] = false;
                dic[CommonConst.ResultKey.Msg] = "审核结果与业务信息关联失败:" + ex.Message;
                return dic;
            }
            if (!bpmLink)
            {
                dic[CommonConst.ResultKey.IsOk] = false;
                dic[CommonConst.ResultKey.Msg] = "审核结果与业务信息关联失败！";
                return dic;
            }
            dic[CommonConst.ResultKey.IsOk] = true;
            dic[CommonConst.ResultKey.Msg] = "操作成功！";
            return dic;
        }
        #endregion
    }
}
