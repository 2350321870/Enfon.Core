using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Enfon_Web.Models;
using Microsoft.AspNetCore.Mvc;

namespace Enfon_Web
{
    public abstract class ReportController<T>: Controller
    {
        /// <summary>
        /// 子页面
        /// </summary>
        /// <returns></returns>
        public abstract Task<IActionResult> Index();

        /// <summary>
        /// 查询
        /// </summary>
        /// <param name="pagemodel"></param>
        /// <returns></returns>
        public abstract JsonResult Query(T viewModel);

        /// <summary>
        /// 导出
        /// </summary>
        /// <param name="viewModel"></param>
        /// <returns></returns>
        public abstract FileResult Export(T viewModel);

    }
}
