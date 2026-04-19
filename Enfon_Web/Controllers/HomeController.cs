// ***********************************************************************
// Assembly         : Enfon_Web
// Author           : 顾勤超
// Created          : 05-27-2019
//
// Last Modified By : 顾勤超
// Last Modified On : 11-09-2018
// ***********************************************************************
// <copyright file="HomeController.cs" company="Enfon_Web">
//     Copyright (c) 上海音锋机器人股份有限公司. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Enfon_Web.Models;
using Enfon.EntityDataModel;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Enfon.General.SysHelper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Enfon_Web.Controllers
{
    /// <summary>
    /// Class HomeController.
    /// </summary>
    /// <seealso cref="Microsoft.AspNetCore.Mvc.Controller" />
    [Authorize]
    public class HomeController : Controller
    {
        /// <summary>
        /// The user helper
        /// </summary>
        private IUserHelper _userHelper;
        /// <summary>
        /// The logger
        /// </summary>
        private ILogger<HomeController> _logger;

        /// <summary>
        /// Initializes a new instance of the <see cref="HomeController"/> class.
        /// </summary>
        /// <param name="userHelper">The user helper.</param>
        /// <param name="logger">The logger.</param>
        public HomeController(IUserHelper userHelper, ILogger<HomeController> logger)
        {
            _userHelper = userHelper;
            _logger = logger;
        }

        /// <summary>
        /// Indexes this instance.
        /// </summary>
        /// <returns>IActionResult.</returns>
        [Authorize]
        public IActionResult Index()
        {

            var Genres =new SelectList("");
            var loginUser=User.Identity.Name;
            //if (User == null)
            //{
            //    return RedirectToAction("Account", "Login");
            //}
            //var sysUser = _userHelper.SelectByUserNo("94");
            //_logger.LogInformation($"用户信息读取成功!用户名：{sysUser.NAME}!");
            //_logger.LogInformation($"读职Wcs的设备有：{efwcsController.Count}台!");
            return View();
        }

        /// <summary>
        /// Abouts this instance.
        /// </summary>
        /// <returns>IActionResult.</returns>
        public IActionResult About()
        {
            ViewData["Message"] = "Your application description page.";

            return View();
        }

        /// <summary>
        /// Wels the come.
        /// </summary>
        /// <returns>IActionResult.</returns>
        public IActionResult WelCome()
        {
            return View();
        }

        /// <summary>
        /// Errors this instance.
        /// </summary>
        /// <returns>IActionResult.</returns>
        public IActionResult Error()
        {
            //new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier }
            return View();
        }

        /// <summary>
        /// Requsts the error.
        /// </summary>
        /// <returns>IActionResult.</returns>
        public IActionResult RequstError()
        {
            //new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier }
            return View();
        }


    }
}
