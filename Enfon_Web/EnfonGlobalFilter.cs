using Enfon.Common;
using Enfon.EntityDataModel;
using Enfon.General.SysHelper;
using Enfon.Wms.General.SysHelper;
using Enfon_Web.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Newtonsoft.Json;
using System;
using System.Linq;

namespace Enfon_Web
{
    public class EnfonGlobalFilter: IActionFilter
    {
        private IHostingEnvironment _env;
        private DBEntities _dbContext;
        private IDbValue _dbValue;
        private IRoleFuncHelper _rolefunc;

        private ISysLogHelper _sysLogHelper;


        public EnfonGlobalFilter(IHostingEnvironment env, DBEntities dbContext, IDbValue dbValue, IRoleFuncHelper rolefunc,ISysLogHelper sysLogHelper)
        {
            _env = env;
            _dbContext = dbContext;
            _dbValue = dbValue;
            _rolefunc = rolefunc;
            _sysLogHelper = sysLogHelper;
        }

        
        void IActionFilter.OnActionExecuted(ActionExecutedContext context)
        {

        }

        void IActionFilter.OnActionExecuting(ActionExecutingContext context)
        {

             //当前用户
             var Current_UserName = context.HttpContext.User.Identity.Name;
             //当前Controller
             var Current_UrlContr = context.RouteData.Values["Controller"].ToString();
             //当前Action
             var Current_UrlAction = context.RouteData.Values["Action"].ToString();

            if (Current_UrlAction == "Login")
            {
                SYS_LOG log = new SYS_LOG();
                var opModel = context.ActionArguments.FirstOrDefault().Value as LoginViewModel;
                if (opModel != null)
                {
                    log.LOG_TYPE = "UserLogin";
                    log.OPERATION_TYPE = Current_UrlContr;
                    log.USERNO = opModel.UserNO;
                    log.USERNAME = opModel.UserNO;
                    log.FUNC_NAME = Current_UrlAction;
                    log.USER_IP = this._sysLogHelper.GetNetIP();
                    log.LOG_INFO = "系统登陆操作。";
                    ReturnMessage remsg = this._sysLogHelper.WriteLog(log);
                }
            }

            //在此添加监视，保存所有的操作信息。
            if (Current_UrlAction == "Add" || Current_UrlAction == "Edit" || Current_UrlAction == "Delete" || Current_UrlAction == "Cancel" || Current_UrlAction == "Finish" || Current_UrlAction == "Affirm")
            {
                SYS_LOG log = new SYS_LOG();
                log.LOG_TYPE = "DataOperator";
                log.OPERATION_TYPE = Current_UrlContr;
                log.USERNO = context.HttpContext.User.Claims.ToList()[1].Value;
                log.USERNAME = Current_UserName;
                log.FUNC_NAME = Current_UrlAction;
                log.USER_IP = this._sysLogHelper.GetNetIP();
                log.LOG_INFO = string.Empty;
                var opModel = context.ActionArguments.FirstOrDefault().Value as ViewModel;
                if (opModel != null)
                {
                    if (!string.IsNullOrEmpty(opModel.Id))
                    {
                        log.LOG_INFO += "Id:" + opModel.Id;
                    }
                    if (!string.IsNullOrEmpty(opModel.Status))
                    {
                        log.LOG_INFO += "Status:" + opModel.Status;
                    }
                    if (!string.IsNullOrEmpty(opModel.JsonModel1))
                    {
                        log.LOG_INFO += "操作实例:" + opModel.JsonModel1.Replace("\"", "").Replace(",", "，");
                        if (log.LOG_INFO.Length > 250)
                        {
                            log.LOG_INFO = log.LOG_INFO.Substring(0, 250) + "……";
                        }
                        int aaa = log.LOG_INFO.Length;
                    }
                    if (!string.IsNullOrEmpty(opModel.JsonModel2))
                    {
                        // log.LOG_INFO += "Model2:" + opModel.JsonModel2;
                    }
                }
                ReturnMessage remsg = this._sysLogHelper.WriteLog(log);
            }

            try
             {
                if (Current_UrlContr == "RptViewChart" || Current_UrlContr == "RptDataChart")
                {

                }
                else
                {
                    if (Current_UserName == "")
                    {
                        context.ModelState.AddModelError("tips", "登录信息异常1");
                        context.Result = new RedirectResult("/Account/Login");
                    }
                    else
                    {
                        if (!_rolefunc.VisitAuth(Current_UserName, Current_UrlContr, Current_UrlAction))
                        {
                            //context.ModelState.AddModelError("tips", "登录信息异常2");
                            context.Result = new RedirectResult("/Home/RequstError");
                        }
                    }
                }
              }
              catch (Exception ex)
              {
                 context.Result = new RedirectResult("/Home/RequstError");
              }
        }
    }
}
