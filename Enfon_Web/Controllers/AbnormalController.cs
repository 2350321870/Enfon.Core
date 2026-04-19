// ***********************************************************************
// Assembly         : Enfon_Web
// Author           : 顾勤超
// Created          : 06-05-2019
//
// Last Modified By : 顾勤超
// Last Modified On : 10-08-2019
// ***********************************************************************
// <copyright file="AbnormalController.cs" company="Enfon_Web">
//     Copyright (c) 上海音锋机器人股份有限公司. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;

namespace Enfon_Web.Controllers
{
    /// <summary>
    /// 异常处理控制器。
    /// </summary>
    /// <seealso cref="Microsoft.AspNetCore.Mvc.Controller" />
    public class AbnormalController : Controller
    {
        /// <summary>
        /// Indexes this instance.
        /// </summary>
        /// <returns>IActionResult.</returns>
        public IActionResult Index()
        {
            return View();
        }

        /// <summary>
        /// 获取异常数据
        /// </summary>
        /// <returns>JsonResult.</returns>
        public JsonResult GetAbnDataList()
        {
            return Json("");
        }
    }
}