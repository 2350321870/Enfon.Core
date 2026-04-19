using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Enfon.EntityDataModel;
using Microsoft.Extensions.Options;
using Microsoft.EntityFrameworkCore;
using Enfon.General.SysHelper;
using Microsoft.AspNetCore.Authentication.Cookies;
using Enfon_Web.Models;
using Microsoft.AspNetCore.Authentication;
using Enfon.Common;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Enfon.Wms.General.SysHelper;
using Enfon.Wms.General.SysHelper.EFwms;
using Newtonsoft.Json.Serialization;
using Enfon.Wms.Bussiness.Helper;

namespace Enfon_Web
{
    public class Startup
    {
        public Startup(IConfiguration configuration)
        {
            Configuration = configuration;
        }

        public IConfiguration Configuration { get; }

        // This method gets called by the runtime. Use this method to add services to the container.
        public void ConfigureServices(IServiceCollection services)
        {

            services.Configure<AppSettings>(Configuration.GetSection("AppSettings"));

            services.AddMvc().AddJsonOptions(options =>
            {
                //options.SerializerSettings.ContractResolver = new DefaultContractResolver();
                options.SerializerSettings.DateFormatString = "yyyy-MM-dd HH:mm:ss";

            });
            string connectionString = Configuration.GetConnectionString("MysqlUser");
            if (!connectionString.Contains("huawei_db"))
            {
                connectionString = DESHelper.MD5Decrypt(connectionString);
            }
            services.AddDbContext<DBEntities>(options => options.UseMySql(connectionString));

            SystemInfo.sqlServerConnStr = Configuration.GetConnectionString("SqlServerDb");

            services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
                .AddCookie();

            //注册缓存依赖
            services.AddMemoryCache();
            //注册系统用户帮助类依赖
            services.AddScoped<IUserHelper, UserHelper>();
            //注册系统菜单帮助类依赖
            services.AddScoped<IFuncTreeHelper, FuncTreeHelper>();
            //注册序列号帮助类依赖
            services.AddScoped<IDbValue, DbValue>();
            //注册角色帮助类依赖
            services.AddScoped<IRoleHelper,RoleHelper>();
            //注册参数的帮助类依赖
            services.AddScoped<IParamHelper, ParamHelper>();
            //注册参数的帮助类依赖
            services.AddScoped<ITransHelper, TransHelper>();
            //注册参数的帮助类依赖
            services.AddScoped<IOrgHelper, OrgHelper>();
            //注册地址类型帮助类依赖
            services.AddScoped<ILocTypeHelper, LocTypeHelper>();
            //注册地址类型帮助类依赖
            services.AddScoped<ILocationHelper, LocationHelper>();
            //注册地址类型帮助类依赖
            services.AddScoped<ICtnrHelper, CtnrHelper>();

            //注册请求操作帮助类依赖
            services.AddScoped<IRequestHelper, RequestHelper>();

            //注册容器帮助类依赖。
            services.AddScoped<IContainerHelper, ContainerHelper>();

            //注册物料帮助类依赖。
            services.AddScoped<IMaterialHelper, MaterialHelper>();

            //注册角色方法帮助类依赖
            services.AddScoped<IRoleFuncHelper, RoleFuncHelper>();
            //注册任务操作帮助类依赖
            services.AddScoped<ICarryTaskHelper, CarryTaskHelper>();

            services.AddScoped<ISysLogHelper, SysLogHelper>();
            //SQLServer操作帮助类。
            services.AddScoped<IDBHelper, DBHelper>();
            
            services.TryAddSingleton<IHttpContextAccessor, HttpContextAccessor>();
            services.TryAddSingleton<IServiceProvider,ServiceProvider>();
            
            //注册用户权限控制的值类
            services.AddScoped<UserData, UserData>();
            services.AddMvc(options => { options.Filters.Add<EnfonGlobalFilter>(); });
        }

        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        public void Configure(IApplicationBuilder app, IHostingEnvironment env)
        {
            if (env.IsDevelopment())
            {
                app.UseBrowserLink();
                app.UseDeveloperExceptionPage();
            }
            else
            {
                app.UseExceptionHandler("/Home/Error");
            }
            app.UseStaticFiles();

            app.UseAuthentication();

            app.UseMvc(routes =>
            {
                routes.MapRoute(
                    name: "default",
                    template: "{controller=Home}/{action=Index}/{id?}");
            });
        }
    }
}
