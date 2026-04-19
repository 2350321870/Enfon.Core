// ***********************************************************************
// Assembly         : Enfon_Web
// Author           : 顾勤超
// Created          : 05-27-2019
//
// Last Modified By : 顾勤超
// Last Modified On : 11-13-2018
// ***********************************************************************
// <copyright file="SysLogController.cs" company="Enfon_Web">
//     Copyright (c) 上海音锋机器人股份有限公司. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Enfon.EntityDataModel;
using Enfon.General.SysHelper;
using Enfon_Web.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Newtonsoft.Json;
using Microsoft.EntityFrameworkCore;
using Enfon.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Options;
using System.Linq.Expressions;
using Enfon.Wms.General.SysHelper;

namespace Enfon_Web.Controllers
{
    /// <summary>
    /// Class SysLogController.
    /// </summary>
    /// <seealso cref="Enfon_Web.BaseController{Enfon_Web.Models.ViewModel}" />
    public class SysLogController : BaseController<ViewModel>
    {
        private DBEntities _dbContext;

        /// <summary>
        /// 构造函数。
        /// </summary>
        public SysLogController(DBEntities dbContext)
        {
            this._dbContext = dbContext;
        }
        /// <summary>
        /// 主页面
        /// </summary>
        /// <returns>Task&lt;IActionResult&gt;.</returns>
        public override async  Task<IActionResult> Index()
        {
            List<OptionModel> opTypeList = new List<OptionModel> {
                new OptionModel{ Code = "DataOperator",Name="数据操作"},
                new OptionModel{ Code = "UserLogin",Name="用户登录"},
                new OptionModel{ Code = "WCSRunTime",Name="调度系统"}
            };
            ViewBag.opTypeList = opTypeList;

            var funlist = (from fun in _dbContext.SYS_FUNTREE.Where(m => m.ISVISIBLE == "Y" && m.NODETYPE == "ITEM")
                           select new OptionModel
                           {
                               Name = fun.NAME,
                               Code = fun.LINK_IMAGE.Substring(1, (fun.LINK_IMAGE.Substring(1, fun.LINK_IMAGE.Length).IndexOf('/'))),
                           }).ToList();
            ViewBag.funList = funlist;

            return View();
        }

        /// <summary>
        /// 子页面
        /// </summary>
        /// <param name="Id">The identifier.</param>
        /// <returns>Task&lt;IActionResult&gt;.</returns>
        /// <exception cref="NotImplementedException"></exception>
        public override Task<IActionResult> IndexDetail(string Id)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// 查询方法
        /// </summary>
        /// <param name="pagemodel">The pagemodel.</param>
        /// <returns>IActionResult.</returns>
        [HttpPost]
        public override IActionResult Query(ViewModel viewModel)
        {
            Expression<Func<SYS_LOG, bool>> predicate = ExpressionHelper.True<SYS_LOG>();
            Expression<Func<SYS_FUNTREE, bool>> fpredicate = ExpressionHelper.True<SYS_FUNTREE>();
            SYS_LOG Param = new SYS_LOG();

            if (!string.IsNullOrEmpty(viewModel.JsonModel1))
            {
                Param = JsonConvert.DeserializeObject<SYS_LOG>(viewModel.JsonModel1);
            }
            if (!string.IsNullOrEmpty(Param.LOG_TYPE))
            {
                predicate = predicate.And(m => m.LOG_TYPE.Contains(Param.LOG_TYPE));
            }
            if (!string.IsNullOrEmpty(Param.OPERATION_TYPE))
            {
                predicate = predicate.And(m => m.OPERATION_TYPE.Equals(Param.OPERATION_TYPE));
            }
            if (!string.IsNullOrEmpty(viewModel.StartDate.ToString()) && !string.IsNullOrEmpty(viewModel.EndDate.ToString()))
            {
                predicate = predicate.And(m => m.DATE_LOG >= viewModel.StartDate && m.DATE_LOG <= viewModel.EndDate);
            }
            if (!string.IsNullOrEmpty(Param.OPERATION_TYPE))
            {
                fpredicate = fpredicate.And(m => m.LINK_IMAGE.Contains(Param.OPERATION_TYPE));
            }

            var funlist = (from fun in _dbContext.SYS_FUNTREE.Where(m => m.ISVISIBLE == "Y" && m.NODETYPE == "ITEM").Where(fpredicate)
                           select new OptionModel{
                               Name =fun.NAME,
                               Code = fun.LINK_IMAGE.Substring(1, (fun.LINK_IMAGE.Substring(1, fun.LINK_IMAGE.Length).IndexOf('/'))),
                           }).ToList();

            funlist.Add(new OptionModel() { Name = "用户登陆", Code = "Account" });
            funlist.Add(new OptionModel() { Name = "过期数据自动清除", Code = "DataAutoDelete" });
            funlist.Add(new OptionModel() { Name = "调度驱动异常", Code = "DriveException" });

            var logInfos = (from log in this._dbContext.SYS_LOG.Where(predicate)  join fun in funlist on log.OPERATION_TYPE equals fun.Code 
                            select new{
                                fun,
                                log
                            }).ToList();

            int TotalCount = logInfos.Count();
            var pageDataList = logInfos.OrderByDescending(b => b.log.DATE_LOG).Skip((viewModel.Page - 1) * viewModel.PageSize).Take(viewModel.PageSize).ToList<dynamic>();

            QueryPageResult<dynamic> pageList = new QueryPageResult<dynamic> { List = pageDataList, PageSetting = new QueryPage(TotalCount, viewModel.Page, viewModel.PageSize) };
            return Json(pageList);
        }

        /// <summary>
        /// Queries the detail.
        /// </summary>
        /// <param name="pagemodel">The pagemodel.</param>
        /// <returns>IActionResult.</returns>
        public IActionResult QueryDetail(ViewModel pagemodel)
        {
            return Json("");
        }


        /// <summary>
        /// 添加方法
        /// </summary>
        /// <param name="model">The model.</param>
        /// <returns>IActionResult.</returns>
        /// <exception cref="NotImplementedException"></exception>
        public override IActionResult Add(ViewModel model)
        {
            throw new NotImplementedException();
        }


        /// <summary>
        /// 编辑方法
        /// </summary>
        /// <param name="model">The model.</param>
        /// <returns>IActionResult.</returns>
        /// <exception cref="NotImplementedException"></exception>
        public override IActionResult Edit(ViewModel model)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// 删除方法
        /// </summary>
        /// <param name="model">The model.</param>
        /// <returns>IActionResult.</returns>
        /// <exception cref="NotImplementedException"></exception>
        public override IActionResult Delete(ViewModel model)
        {
            throw new NotImplementedException();
        }

    }
}