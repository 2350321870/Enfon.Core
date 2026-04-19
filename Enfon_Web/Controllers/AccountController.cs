// ***********************************************************************
// Assembly         : Enfon_Web
// Author           : 顾勤超
// Created          : 05-27-2019
//
// Last Modified By : 顾勤超
// Last Modified On : 10-08-2019
// ***********************************************************************
// <copyright file="AccountController.cs" company="Enfon_Web">
//     Copyright (c) 上海音锋机器人股份有限公司. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using Enfon_Web.Models;
using Enfon.EntityDataModel;
using Microsoft.AspNetCore.Mvc;
using Enfon.Common;
using Microsoft.AspNetCore.Authentication;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication.Cookies;
using Enfon.General.SysHelper;

namespace Enfon_Web.Controllers
{
    /// <summary>
    /// 账户控制器。
    /// </summary>
    /// <seealso cref="Microsoft.AspNetCore.Mvc.Controller" />
    public class AccountController :Controller
    {
        /// <summary>
        /// The database context
        /// </summary>
        private DBEntities _dbContext;
        /// <summary>
        /// The user data
        /// </summary>
        private UserData _userData;
        /// <summary>
        /// The user helper
        /// </summary>
        private IUserHelper _userHelper;

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="dbContext">The database context.</param>
        /// <param name="userData">The user data.</param>
        /// <param name="paramHelper">The parameter helper.</param>
        /// <param name="userHelper">The user helper.</param>
        public AccountController(DBEntities dbContext, UserData userData, IParamHelper paramHelper,IUserHelper userHelper)
        {
            _dbContext = dbContext;
            _userData = userData;
            _userHelper = userHelper;
        }

        /// <summary>
        /// 登陆界面
        /// </summary>
        /// <param name="returnUrl">The return URL.</param>
        /// <returns>IActionResult.</returns>
        public IActionResult Login(string returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;
            return View();
        }

        /// <summary>
        /// 登陆验证
        /// </summary>
        /// <param name="model">验证数据</param>
        /// <returns>Task&lt;IActionResult&gt;.</returns>
        [HttpPost]
        public async  Task<IActionResult> Login(LoginViewModel model)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    var loginUser = _userHelper.SelectByLogon(model.UserNO, model.Password);
                    if (loginUser == null)
                    {
                        ModelState.AddModelError(nameof(model.UserNO), "输入的用户名或者密码错误！");
                    }
                    else
                    {
                        var claims = new List<Claim>
                        {
                          new Claim(ClaimTypes.Name,loginUser.Id),
                          new Claim(ClaimTypes.Actor, loginUser.UserName),
                          new Claim(ClaimTypes.Role, loginUser.OrgName),
                          new Claim(ClaimTypes.Sid, loginUser.LogonId),
                          new Claim(ClaimTypes.UserData, loginUser.OrgNO)
                        };
                        var claimIdentity = new ClaimsIdentity(claims,CookieAuthenticationDefaults.AuthenticationScheme);
                        var props = new AuthenticationProperties
                            {
                                IsPersistent = true,
                                ExpiresUtc = DateTimeOffset.Now.Add(TimeSpan.FromHours(3))
                            };
                        
                        await HttpContext.SignInAsync(
                            CookieAuthenticationDefaults.AuthenticationScheme,
                            new ClaimsPrincipal(claimIdentity), 
                            props);
                        return RedirectToAction(nameof(HomeController.Index), "Home");
                    }
                   
                }
                return View(model);
            }
            catch(Exception ex)
            {
                return Json(new ReturnMessage(false, ex.Message));
            } 
        }

        /// <summary>
        /// 登陆超时
        /// </summary>
        /// <returns>Task&lt;IActionResult&gt;.</returns>
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync();
            return RedirectToAction(nameof(HomeController.Index), "Home");
        }

        /// <summary>
        /// 页面重定向
        /// </summary>
        /// <param name="returnUrl">重定项URL</param>
        /// <returns>IActionResult.</returns>
        private IActionResult RedirectToLocal(string returnUrl)
        {
            if (Url.IsLocalUrl(returnUrl))
            {
                return Redirect(returnUrl);
            }
            return RedirectToAction(nameof(HomeController.Index), "Home");
        }

    }
}
