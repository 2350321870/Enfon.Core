// ***********************************************************************
// Assembly         : Enfon_Web
// Author           : 顾勤超
// Created          : 05-27-2019
//
// Last Modified By : 顾勤超
// Last Modified On : 05-14-2019
// ***********************************************************************
// <copyright file="BaseConnLocController.cs" company="Enfon_Web">
//     Copyright (c) 上海音锋机器人股份有限公司. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Enfon.EntityDataModel;
using Enfon.General.SysHelper;
using Enfon_Web.Models;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace Enfon_Web.Controllers
{
    /// <summary>
    /// 基础管理（接驳位置管理）控制器。
    /// </summary>
    public class BaseConnLocController : BaseController<ViewModel>
    {

        /// <summary>
        /// The database context
        /// </summary>
        private DBEntities _dbContext;
        /// <summary>
        /// The database value
        /// </summary>
        private IDbValue _dbValue;
        /// <summary>
        /// The parameter helper
        /// </summary>
        private IParamHelper _paramHelper;

        /// <summary>
        /// Initializes a new instance of the <see cref="BaseConnLocController"/> class.
        /// </summary>
        /// <param name="dbContext">The database context.</param>
        /// <param name="dbValue">The database value.</param>
        /// <param name="paramHelper">The parameter helper.</param>
        public BaseConnLocController(DBEntities dbContext,IDbValue dbValue,IParamHelper paramHelper)
        {
            _dbContext = dbContext;
            _dbValue = dbValue;
            _paramHelper = paramHelper;
        }


        /// <summary>
        /// 主页面
        /// </summary>
        /// <returns>Task&lt;IActionResult&gt;.</returns>
        public override async Task<IActionResult> Index()
        {
            IList<SYS_PARAMS> sysParams = new List<SYS_PARAMS> {
                new SYS_PARAMS{ PARAM_CODE = "Y",PARAM_NAME = "允许放货"},
                new SYS_PARAMS{ PARAM_CODE = "N",PARAM_NAME = "禁止放货"}
            };//Chengwei 2018-10-24
            ViewBag.UseList = sysParams;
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
        /// 获取接驳位置数据
        /// </summary>
        /// <param name="viewModel">The view model.</param>
        /// <returns>IActionResult.</returns>
        [HttpPost]
        public override IActionResult Query(ViewModel viewModel)
        {
            try {

                var pageDataList = (from cp in _dbContext.SYS_PARAM_CLASS.Where(m=>m.SYS_ID.Equals("130"))
                                    join p in _dbContext.SYS_PARAMS on cp.SYS_ID equals p.SYS_ID
                                    select new
                                    {
                                        cp.CLASS_NAME,
                                        cp.SYS_ID,
                                        PUSESTATE = cp.USESTATE,
                                        p.PARAM_CODE,
                                        p.PARAM_NAME,
                                        p.PARAM_VALUE,
                                        p.PARAM_DESC,
                                        p.USESTATE,
                                        p.SYS_PARAM_ID
                                    }).OrderBy(b => b.PARAM_CODE).ToList();
                
                return Json(pageDataList);

            }
            catch (Exception ex)
            {
                return null;
            }
        }

        /// <summary>
        /// 获取接驳位置更新的接口文件
        /// </summary>
        /// <param name="Id">The identifier.</param>
        /// <returns>IActionResult.</returns>
        [HttpPost]
        public IActionResult QueryLog(string Id)
        {
            try
            {
                var pageDataList = (from inter in  _dbContext.EFWMS_INTERFACEREQUEST
                                    where inter.INTERFACE_NAME.Equals("MLM") && inter.INTERFACE_PARAMVALUE.Contains(Id)
                                    select inter
                                    ).OrderByDescending(m=>m.DATE_CREATER).Skip(0).Take(18).ToList();

                return Json(pageDataList);
            }
            catch (Exception ex)
            {
                return null;
            }
        }


        /// <summary>
        /// 参数添加方法
        /// </summary>
        /// <param name="viewModel">The view model.</param>
        /// <returns>IActionResult.</returns>
        [HttpPost]
        public override IActionResult Add(ViewModel viewModel)
        {
            SYS_PARAMS ParamModel = new SYS_PARAMS();
            ParamModel = JsonConvert.DeserializeObject<SYS_PARAMS>(viewModel.JsonModel1);
            return Json(_paramHelper.AddNewParams(ParamModel));
        }

        /// <summary>
        /// 参数编辑方法
        /// </summary>
        /// <param name="viewModel">The view model.</param>
        /// <returns>IActionResult.</returns>
        [HttpPost]
        public override IActionResult Edit(ViewModel viewModel)
        {
            SYS_PARAMS ParamModel = new SYS_PARAMS();
            ParamModel = JsonConvert.DeserializeObject<SYS_PARAMS>(viewModel.JsonModel1);
            return Json(_paramHelper.UpdateParams(ParamModel));
        }
        /// <summary>
        /// 删除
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