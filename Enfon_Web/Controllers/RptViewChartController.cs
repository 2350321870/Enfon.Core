// ***********************************************************************
// Assembly         : Enfon_Web
// Author           : 顾勤超
// Created          : 05-27-2019
//
// Last Modified By : 顾勤超
// Last Modified On : 03-31-2019
// ***********************************************************************
// <copyright file="RptViewChartController.cs" company="Enfon_Web">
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
    /// Class RptViewChartController.
    /// </summary>
    /// <seealso cref="Microsoft.AspNetCore.Mvc.Controller" />
    public class RptViewChartController : Controller
    {
        /// <summary>
        /// 利用率主界面
        /// </summary>
        /// <returns>IActionResult.</returns>
        public IActionResult UtilizationIndex()
        {
            return View();
        }

        /// <summary>
        /// 出入库统计
        /// </summary>
        /// <returns>IActionResult.</returns>
        public IActionResult InOutStockIndex()
        {
            return View();
        }



    }
}