using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.FileProviders;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.IdentityModel.Logging;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using Nebula.EAP.EC3I.WebApi.Authorization;
using Nebula.EAP.EC3I.WebApi.BackgroundTask;
using Nebula.EAP.EC3I.WebApi.Services;
using Nebula.Next.Common.Model;
using Newtonsoft.Json;
using System;
using System.Threading.Tasks;
using TNT.Engine;
using WebApiExtends.Logging;
using Nebula.Next.Common;
using Nebula.EAP.EC3I.WebApi.ExternalInterface.Client;
using Nebula.EAP.EC3I.WebApi.ExternalInterface;
using Quartz;
using Quartz.Impl;
using Quartz.Spi;
using Nebula.EAP.EC3I.WebApi.Jobs;
using TNT.Engine.WebQuery;
using System.IO;
using System.Security.Cryptography;
using RSAExtensions;
using Microsoft.Extensions.Configuration;
using Swashbuckle.AspNetCore.SwaggerGen;
using System.Reflection;
using System.Linq;
using Microsoft.AspNetCore.Mvc;

namespace Nebula.EAP.EC3I.WebApi
{
    /// <summary>
    /// 启动类
    /// </summary>
    public class Program
    {
        /// <summary>
        /// Main 方法
        /// </summary>
        /// <param name="args"></param>
        public static void Main(string[] args)
        {
            var svrInfo = CommonStartup.InitServiceInfo(args[0], "EAP", "EC3I", true);
            var host = CommonStartup.GetDefaultHost(svrInfo)
                .ConfigureWebHostDefaults(webBuilder =>
                {
                    webBuilder
                    .UseKestrel((host, options) =>
                    {
                        options.Configure(host.Configuration.GetSection("Kestrel"));
                    })
                    .ConfigureServices((host, services) =>
                    {
                        //添加默认服务
                        AddDefaultServices(host, services, svrInfo);
                        services.AddSingleton<WebQueryCenter>();//注入WebQuery处理中心
                        services.AddSingleton<BackgroundServiceCtrl>();//注入后台服务控制服务
                        services.AddScoped<TokenAuthenticationService>();
                        services.AddScoped<UserService>();
                        services.AddSingleton<CommonService>();
                        services.AddSingleton<FdcSrv>();//FDC

                        #region StripMap
                        services
                        .AddScoped<StripMapSrv>()
                        .AddScoped<RejectCodeSrv>()
                        .AddScoped<RejectCodeColorSrv>()
                        #endregion
                        #region WaferMap
                        .AddScoped<WaferMapSrv>()
                        #endregion
                        #region Recipe
                        .AddScoped<RecipeSrv>()
                        #endregion
                        #region Ept
                        .AddSingleton<EptSrv>()
                        #endregion
                        #region interLock
                        .AddSingleton<InterLockSrv>()
                        #endregion
                        #region Board
                        .AddSingleton<BoardSrv>()
                        #endregion
                        #region Home
                        .AddScoped<HomeSrv>()
                        #endregion
                        #region EnumDef
                        .AddScoped<EnumDefService>()
                        #endregion
                        #region EqpListen
                        .AddScoped<EqpListenSrv>()
                        #endregion
                        #region SendEmail
                        .AddSingleton<SendMailSrv>()
                        #endregion
                        #region EESWinform
                        .AddScoped<EesWinformSrv>()
                        #endregion 
                        #region FabEqp
                        .AddSingleton<FabEqpSrv>()
                        #endregion
                        #region RMS
                        .AddSingleton<RmsSrv>()
                        #endregion
                        #region EapEnumSrv
                        .AddScoped<EapEnumSrv>()
                        #endregion
                        .AddSingleton<EqpManagementSrv>()
                        #region PPC Parameter Process Control
                        .AddScoped<PpcSrv>()
                        .AddScoped<WbAlarmSrv>()
                        .AddScoped<GoldenRecipeCompareSrv>()
                        #endregion
                        #region WMC Wafer Map Convert
                        .AddScoped<WmcRuleSrv>()
                        .AddScoped<WmcGroupSrv>()
                        .AddScoped<WmcRuleGroupSrv>()
                        .AddScoped<WmcModifySrv>()
                        #endregion
                        #region BPM Business Process Management
                        .AddScoped<DnoApiSrv>()
                        .AddScoped<BpmSrv>()
                        #endregion
                        #region INK
                        .AddScoped<InkRuleSrv>()
                        .AddScoped<InkSrv>()
                        #endregion
                        #region 自定义wafermap编码颜色
                        .AddScoped<WaferBinCodeSettingsSrv>()
                        #endregion
                        #region wafer实时作业预览
                        .AddSingleton<WaferInProcessSrv>()
                        .AddSingleton<WaferInProcessRealSrv>()
                        #endregion
                        .AddSingleton<MesService>()
                        .AddScoped<SwitchConfigSrv>()
                        .AddScoped<UserEqpConfigSrv>()
                        .AddScoped<FtpConfigSrv>()
                        .AddScoped<EqpFtpConfigSrv>()
                        .AddScoped<ThreedimensionalFmbSrv>();
                        //添加基本服务 载入配置
                        //var settings = services.AddBaseService(svrInfo, host.Configuration.GetSection("AppSettings"))
                        //添加外部接口服务
                        services.AddHttpClient<MesClient>();
                        services.AddSingleton<MesSrv>();

                        //注入工厂
                        services.AddSingleton<ISchedulerFactory, StdSchedulerFactory>();//注册ISchedulerFactory的实例
                        services.AddSingleton<IJobFactory, IOCJobFactory>();

                        // Add our job
                        services.AddSingleton<ReportSendJob>();


                        //SignalR 后台服务, 需要主动定时向前端发送的消息写在这里.
                        //services.AddHostedService<SignalR_PerformanceService>()
                        //services.AddHostedService<SignalR_CheckFailReport>()
                        //services.AddHostedService<SignalR_AlarmReport>()
                        //services.AddHostedService<SignalR_GreenRateDay>()
                        //services.AddHostedService<SignalR_EffReport>()
                        //services.AddHostedService<SignalR_MtbaReport>()
                        //services.AddHostedService<SignalR_AllOeeReport>()
                        //services.AddHostedService<SignalR_OutPutReport>()
                        //在Fab前道中使用该项目，需要开启SingalR_FabEqp服务
                        //services.AddHostedService<SingalR_FabEqp>()
                        //if (svrInfo.ServiceName.Equals("EC3I_WebApi"))
                        //{//
                            //services.AddHostedService<SignalR_Insert_Alarm>(
                            //services.AddHostedService<SignalR_Insert_OEE>()
                            //services.AddHostedService<SignalR_Insert_GreenRate>()
                            //services.AddHostedService<SignalR_Insert_CheckFail>()
                            //services.AddHostedService<SignalR_Insert_OutPut>()
                            //services.AddHostedService<Quartz_SendReportMail>()
                            //services.AddHostedService<Insert_RptAlarm>()
                            //services.AddHostedService<Insert_RptGreenRate>()
                        //}//
                        services.AddHostedService<SingalR_WaferInProcessPoints>();
                        services.AddHostedService<LoadRedisConfig>();
                        //与EES通信时才有可能需启用 EESQueryToRedis
                        //services.AddHostedService<EESQueryToRedis>()

                        //EESQuery 同步
                        services.AddSingleton<EESQueryToRedis>();
                        //添加跨域
                        services.AddCors(options =>
                        {
                            options.AddPolicy("cors", p => p.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod());
                        });

                    })
                    .Configure(Configure);
                })
                /*.UseServiceProviderFactory(new AutofacServiceProviderFactory())
                .ConfigureContainer((HostBuilderContext context,ContainerBuilder builder) => {
                    // 注册拦截器
                    builder.Register(c => new GlobalInterceptor(Console.Out)).AsSelf().As<IInterceptor>();

                    // 在当前正在运行的程序集中找 
                    var assembly = Assembly.GetExecutingAssembly();
                    // 找到所有的controller进行注册，并使用属性注入功能
                    var controllerTypesInassembly = assembly.GetExportedTypes().Where(t => typeof(ControllerBase).IsAssignableFrom(t) && t.IsInNamespace("Nebula.EAP.EC3I.WebApi.Controllers")).ToArray();
                    builder.RegisterTypes(controllerTypesInassembly)
                        .Where(t=>t.Name.EndsWith("Controller"))
                        .PropertiesAutowired()
                        .InstancePerLifetimeScope()
                        .EnableClassInterceptors()
                        .InterceptedBy(typeof(GlobalInterceptor));// 注册被拦截的类并启用类拦截(拦截器，可以指定多个)
                })*/
                .Build(); 

            WebQueryCenter center = host.Services.GetService<WebQueryCenter>();
            center.SetWebQuerySysName("EC3I");//与EES通信时设置为EES ，如果是服务于web版的EC3I,则需设置与EAP中导入redis的 SQL 栏位内容WEB_QUERY.SYS_NAME一致（通常是与系统名相同，即EC3I）
            host.Run();
        }
        static void Configure(IApplicationBuilder app)
        {
            //使用LogManager,方便普通类写日志
            app.UseLogManager();
            //if (env.IsDevelopment())
            //{//
            var svrInfo = app.ApplicationServices.GetService<ServiceInfo>();
            app.UseDeveloperExceptionPage();
            app.UseSwagger(c => {
                c.RouteTemplate = "swagger/{documentName}/swagger.json";
            });
            app.UseSwaggerUI(c => {
                c.SwaggerEndpoint("/swagger/v1/swagger.json", "Not In Group");
                c.SwaggerEndpoint("/swagger/RPT/swagger.json", "Report Management");
                c.SwaggerEndpoint("/swagger/EQP/swagger.json", "Equipment Management");
                c.SwaggerEndpoint("/swagger/RECIPE/swagger.json", "Recipe Management");
                c.SwaggerEndpoint("/swagger/STRIP/swagger.json", "Strip Management");
                c.SwaggerEndpoint("/swagger/SYS/swagger.json", "System Management");
                c.SwaggerEndpoint("/swagger/WMC/swagger.json", "Wafer Map Convert");
                c.SwaggerEndpoint("/swagger/PPC/swagger.json", "Parameter Process Control");
                c.SwaggerEndpoint("/swagger/BPM/swagger.json", "Business Process Management");
            });
            //}//
            app.UseStaticFiles(new StaticFileOptions
            {
                FileProvider = new PhysicalFileProvider(svrInfo.Path.WWW)
            });
            app.UseCors("cors");
            //首页拦截器
            app.Use(async (ctx, next) =>
            {
                if (ctx.Request.Path == "" || ctx.Request.Path == "/")
                {
                    ctx.Response.Redirect("index.html");
                    await Task.FromResult(0);
                }
                else await next.Invoke();
            });
            app.UseRouting();
            //JWT 认证 相关  =>小区门禁
            app.UseAuthentication();
            //权限 验证 相关  =>自己家门钥匙
            app.UseAuthorization();
            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllers();
                endpoints.MapHub<ChatHub>("/signalr/hubs");
            });
            //启用代理
            //app.UseApiProxy()
            IdentityModelEventSource.ShowPII = true;
            
        }

        /// <summary>
        /// 生成非对称解密签名凭证
        /// </summary>
        /// <param name="rsaPublicKey"></param>
        /// <returns></returns>
        private static SigningCredentials GetPublicCreds(string rsaPublicKey)
        {
            var rsa = RSA.Create();
            byte[] publickey = Convert.FromBase64String(rsaPublicKey); //公钥
            rsa.ImportPkcs8PublicKey(publickey);
            var key = new RsaSecurityKey(rsa);
            var creds = new SigningCredentials(key, SecurityAlgorithms.RsaPKCS1);
            return creds;
        }

        static void AddDefaultServices(WebHostBuilderContext host, IServiceCollection services, ServiceInfo svrInfo)
        {

            //添加基本服务 载入配置
            var settings = services.AddBaseService(svrInfo, host.Configuration.GetSection("AppSettings")); 

            //获取openAuthSection的配置项
            var openAuthSection = host.Configuration.GetSection("AppSettings").GetSection("OpenAuth");
            services.Configure<OpenAuth>(openAuthSection);
            var oauthSettings = openAuthSection.Get<OpenAuth>();

            //公钥
            string rsaPublicKey = oauthSettings.RSA_PUBLIC_KEY ?? string.Empty;
            //获取公钥
            var signingCredentials = GetPublicCreds(rsaPublicKey);



            //向TNT引擎设置数据库连接字符串 
            tnt.AddConnectInfo(settings.ConnStr.DataBase.Key, settings.ConnStr.DataBase.Value, settings.ConnStr.DataBase.Type);
            tnt.AddConnectInfo(settings.ConnStr.DataBase.IndexKey, settings.ConnStr.DataBase.IndexValue, settings.ConnStr.DataBase.IndexType);
            if (settings.ConnStr.DataBase.Type == TNT.Engine.Entity.TntDbType.ORACLE)
            {
                tnt.SetDateToDate();//统一设置日期保存数据格式（为了不同数据库统一日期格式，tnt默认是以字符串形式保存日期，但ORACLE 和POSTGRE如果数据库栏位是日期,则不能以字符串方式保存） 
            }
            services
             //配置日志文件地址及过滤器
             .AddLogManager(o =>
             {
                 o.LogFilePath = svrInfo.Path.Log;
                 o.LogFileLevel = settings.LogFileLevel;
             })             
             //Swagger Settings
             .AddSwaggerGen(c =>
             {
                 var securityScheme = new OpenApiSecurityScheme()
                 {
                     Description = "JWT Authorization header using the Bearer scheme. Example: \"Authorization: Bearer {token}\"",
                     Name = "Authorization",
                     //参数添加在头部
                     In = ParameterLocation.Header,
                     //使用Authorize头部
                     Type = SecuritySchemeType.Http,
                     //内容为以 bearer开头
                     Scheme = "bearer",
                     BearerFormat = "JWT"
                 };
                 //把所有方法配置为增加bearer头部信息
                 var securityRequirement = new OpenApiSecurityRequirement
                    {
                        {
                            new OpenApiSecurityScheme
                            {
                                Reference = new OpenApiReference
                                {
                                    Type = ReferenceType.SecurityScheme,
                                    Id = "bearerAuth"
                                }
                            },
                            new string[] {}
                        }
                    };

                 c.AddSecurityDefinition("bearerAuth", securityScheme);
                 c.AddSecurityRequirement(securityRequirement);

                 c.SwaggerDoc("v1", new OpenApiInfo { Title = "Nebula.EAP.EC3I.WebApi", Version = "v1" });
                 c.SwaggerDoc("RPT", new OpenApiInfo { Title = "Report Management API", Version = "v1" });
                 c.SwaggerDoc("EQP", new OpenApiInfo { Title = "Equipment Management API", Version = "v1" });
                 c.SwaggerDoc("STRIP", new OpenApiInfo { Title = "Strip Management API", Version = "v1" });
                 c.SwaggerDoc("RECIPE", new OpenApiInfo { Title = "Recipe Management API", Version = "v1" });
                 c.SwaggerDoc("SYS", new OpenApiInfo { Title = "System Management API", Version = "v1" });
                 c.SwaggerDoc("WMC", new OpenApiInfo { Title = "Wafer Map Convert API", Version = "v1" });
                 c.SwaggerDoc("PPC", new OpenApiInfo { Title = "Parameter Process Control API", Version = "v1" });
                 c.SwaggerDoc("BPM", new OpenApiInfo { Title = "Business Process Management", Version = "v1" });

                 //Use DocInclusionPredicate to show API
                 c.DocInclusionPredicate((docName, apiDesc) => {
                     if (!apiDesc.TryGetMethodInfo(out MethodInfo methodInfo)) return false;
                     var versions = methodInfo.DeclaringType
                                     .GetCustomAttributes(true)
                                     .OfType<ApiExplorerSettingsAttribute>()
                                     .Select(attr => attr.GroupName);
                     if (docName.ToLower() == "v1" && versions.FirstOrDefault() == null) {
                         return true;//Those without ApiExplorerSettings will be displayed in v1
                     }
                     return versions.Any(v=> v.ToString() == docName);
                 });

                 var file = Path.Combine(AppContext.BaseDirectory, "EC3I.xml");
                 var path = Path.Combine(AppContext.BaseDirectory, file);
                 c.IncludeXmlComments(path, true);
                 c.OrderActionsBy(o => o.RelativePath);
             }
             )
             .AddEndpointsApiExplorer()
            //通过注入HttpContext的访问器对象IHttpContextAccessor来获取当前的HttpContext
            .AddSingleton<IHttpContextAccessor, HttpContextAccessor>()
            //注册策略(Policy)过滤器
            .AddSingleton<IAuthorizationHandler, PermissionAuthorizationHandler>()
            //关联特性(Attribute)标签与验证过滤器(AuthorizationHandler)
            .AddAuthorization(options =>
            {
                //参数1 和属性里的 Policy 名相对应[Authorize("Permission")], 参数2 Requirements对应AuthorizationHandler
                options.AddPolicy("Permission", policy => policy.AddRequirements(new PolicyRequirement()));
            })
            .AddAuthentication(x =>
            {
                x.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                x.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            })
            .AddJwtBearer(x =>
            {
                x.RequireHttpsMetadata = false;
                x.SaveToken = true;
                x.TokenValidationParameters = new TokenValidationParameters
                {
                    //是否验证签名
                    ValidateIssuerSigningKey = true,
                    //IssuerSigningKey = new SymmetricSecurityKey(Encoding.ASCII.GetBytes(settings.Token.Secret)),
                    IssuerSigningKey = signingCredentials.Key,
                    //是否验证签发人 
                    ValidateIssuer = true,
                    ValidIssuer = settings.Token.Issuer,
                    //是否验证接收者
                    ValidateAudience = true,
                    ValidAudience = settings.Token.Issuer,
                    //用动态验证的方式，在重新登陆时，刷新token，旧token就强制失效了
                    //要验证多用户时, 只使当前用户的旧有token失效, 而其他用户的Token依旧有效
                    //AudienceValidator = (m, n, z) =>
                    //{//
                    //    //获取
                    //    return m != null && TokenValidAudience.GetValid(m.FirstOrDefault())
                    //}//,
                    //是否验证过期
                    ValidateLifetime = true,
                    //当设置exp和nbf时有效 同时启用ClockSkew 总的Token有效时间 = JwtRegisteredClaimNames.Exp + ClockSkew
                    ClockSkew = TimeSpan.FromSeconds(20)//缓冲时间 
                };
            });

            //替换创建控制器的类,控制器默认是有IControllerActivator创建的，替换成由容器创建
            //注意,替换的方法一定要在AddControllers之前。
            //services.Replace(ServiceDescriptor.Transient<IControllerActivator, ServiceBasedControllerActivator>());
            
            services.AddControllers()
            .AddNewtonsoftJson(o =>
            {
                var settings = o.SerializerSettings;
                //时间序列话格式
                settings.DateFormatHandling = DateFormatHandling.MicrosoftDateFormat;
                settings.DateFormatString = "yyyy-MM-dd HH:mm:ss";
                //允许空值
                settings.NullValueHandling = NullValueHandling.Ignore;
                //样式不做转换
                settings.ContractResolver = null;
                // 忽略循环引用
                settings.ReferenceLoopHandling = ReferenceLoopHandling.Ignore;
                // 不使用驼峰
                //settings.ContractResolver = new DefaultContractResolver()
            });
            services.AddSignalR();
        }
    }

}
