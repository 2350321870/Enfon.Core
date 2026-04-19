// ***********************************************************************
// Assembly         : Enfon_Web
// Author           : 顾勤超
// Created          : 05-27-2019
//
// Last Modified By : 顾勤超
// Last Modified On : 04-17-2019
// ***********************************************************************
// <copyright file="SysParamController.cs" company="Enfon_Web">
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
    /// Class SysParamController.
    /// </summary>
    /// <seealso cref="Enfon_Web.BaseController{Enfon_Web.Models.ViewModel}" />
    public class SysParamController : BaseController<ViewModel>
    {

        /// <summary>
        /// The database context
        /// </summary>
        private DBEntities _dbContext;
        /// <summary>
        /// The user helper
        /// </summary>
        private IUserHelper _userHelper;
        /// <summary>
        /// The user data
        /// </summary>
        private UserData _userData;
        /// <summary>
        /// The parameter helper
        /// </summary>
        private IParamHelper _paramHelper;

        /// <summary>
        /// Initializes a new instance of the <see cref="SysParamController"/> class.
        /// </summary>
        /// <param name="dbContext">The database context.</param>
        /// <param name="paramHelper">The parameter helper.</param>
        /// <param name="userHelper">The user helper.</param>
        /// <param name="userData">The user data.</param>
        public SysParamController(DBEntities dbContext,IParamHelper paramHelper, IUserHelper userHelper, UserData userData)
        {
            _dbContext = dbContext;
            _userHelper = userHelper;
            _userData = userData;
            _paramHelper = paramHelper;
        }



        /// <summary>
        /// 参数维护主界面
        /// </summary>
        /// <returns>Task&lt;IActionResult&gt;.</returns>
        public override async Task<IActionResult> Index()
        {
            IList<SYS_PARAMS> sysParams = _paramHelper.GetSysParams("UseState");//Chengwei 2018-10-24
            ViewBag.UseList = sysParams;//Chengwei 2018-10-24


            var LeftMenuData = await _userData.GetUserModulePermissionAsync(User.Identity.Name, "SysParamMng");
            return View(LeftMenuData);
        }

        /// <summary>
        /// 参数维护详细界面
        /// </summary>
        /// <param name="Id">The identifier.</param>
        /// <returns>Task&lt;IActionResult&gt;.</returns>
        public override async Task<IActionResult> IndexDetail(string Id)
        {
            //使用状态下拉条
            ViewData["UseStateList"] = new SelectList(_paramHelper.GetSysParams("UseState"), "PARAM_CODE", "PARAM_NAME");

            var sysParamClass = _paramHelper.GetParamClassByid(Id);
            return View(sysParamClass);
        }

        /// <summary>
        /// Queries the specified view model.
        /// </summary>
        /// <param name="viewModel">The view model.</param>
        /// <returns>IActionResult.</returns>
        [HttpPost]
        public override IActionResult Query(ViewModel viewModel)
        {
            Expression<Func<SYS_PARAM_CLASS, bool>> predicate = ExpressionHelper.True<SYS_PARAM_CLASS>();
            SYS_PARAM_CLASS ParamClass = new SYS_PARAM_CLASS();
            
            if (!string.IsNullOrEmpty(viewModel.JsonModel1))
            {
                ParamClass = JsonConvert.DeserializeObject<SYS_PARAM_CLASS>(viewModel.JsonModel1);
            }
            if (!string.IsNullOrEmpty(ParamClass.CLASS_NAME))
            {
                predicate = predicate.And(m => m.CLASS_NAME.Contains(ParamClass.CLASS_NAME));
            }
            if (!string.IsNullOrEmpty(ParamClass.USESTATE))
            {
                predicate = predicate.And(m => m.USESTATE.Equals(ParamClass.USESTATE));
            }
            

            int TotalCount = (from cp in _dbContext.SYS_PARAM_CLASS.Where(predicate)
                             join p in _dbContext.SYS_PARAMS on cp.SYS_ID equals p.SYS_ID select p).Count();


            var pageDataList = (from cp in _dbContext.SYS_PARAM_CLASS.Where(predicate)
                                join p in _dbContext.SYS_PARAMS on cp.SYS_ID equals p.SYS_ID
                                where cp.SYS_ID != "130"
                                select new {
                                    cp.CLASS_NAME,
                                    cp.SYS_ID,
                                    cp.PARAM_CLASS,
                                    PARAMCLASS_STATUS = cp.USESTATE,
                                    p.PARAM_CODE,
                                    p.PARAM_NAME,
                                    p.PARAM_VALUE,
                                    p.PARAM_DESC,
                                    p.USESTATE
                                }).OrderBy(b => b.SYS_ID).Skip((viewModel.Page - 1) * viewModel.PageSize).Take(viewModel.PageSize).ToList<dynamic>();

           
            TaskPageResult<dynamic> pageList = new TaskPageResult<dynamic> { DoingCount = TotalCount, List = pageDataList, PageSetting = new QueryPage(TotalCount, viewModel.Page, viewModel.PageSize) };
            return Json(pageList);
        }

        /// <summary>
        /// 获取参数详细信息
        /// </summary>
        /// <param name="sys_Id">The system identifier.</param>
        /// <param name="paramName">Name of the parameter.</param>
        /// <param name="paramCode">The parameter code.</param>
        /// <returns>ActionResult.</returns>
        public ActionResult QueryDetail(string sys_Id, string paramName = "", string paramCode = "")
        {
            if (string.IsNullOrEmpty(paramName))
                paramName = "";
            if (string.IsNullOrEmpty(paramCode))
                paramCode = "";
            return Json(_paramHelper.GetParamsBysysid(sys_Id, paramName, paramCode));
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

            SYS_PARAMS paramModel = new SYS_PARAMS();
            SYS_PARAM_CLASS paramClass = new SYS_PARAM_CLASS();
            var _paramClass = JsonConvert.DeserializeObject<SysParamClass>(viewModel.JsonModel1);
            
            paramClass.SYS_ID = _paramClass.SYS_ID;
            paramClass.CLASS_NAME = _paramClass.CLASS_NAME;
            paramClass.USESTATE = _paramClass.ParamClass_Status;
            paramClass.PARAM_CLASS = _paramClass.PARAM_CLASS;

            paramModel = JsonConvert.DeserializeObject<SYS_PARAMS>(viewModel.JsonModel1);

            _paramHelper.UpdateParamclass(paramClass);
            ReturnMessage message =  _paramHelper.UpdateParams(paramModel);
            return Json(message);
        }

        /// <summary>
        /// 参数删除方法
        /// </summary>
        /// <param name="viewModel">The view model.</param>
        /// <returns>IActionResult.</returns>
        [HttpPost]
        public override IActionResult Delete(ViewModel viewModel)
        {
            return Json(_paramHelper.DeleteParams(viewModel.Id));
        }

        /// <summary>
        /// 更改ParamClass
        /// </summary>
        /// <param name="model">The model.</param>
        /// <returns>ActionResult.</returns>
        [HttpPost]
        public ActionResult SaveSysParamClass(SYS_PARAM_CLASS model)
        {
            return Json(_paramHelper.UpdateParamclass(model));
        }


        /// <summary>
        /// Affirm22s the specified view model.
        /// </summary>
        /// <param name="viewModel">The view model.</param>
        /// <returns>IActionResult.</returns>
        [HttpPost]
        public IActionResult Affirm22(ViewModel viewModel)
        {

            SYS_PARAMS ParamModel = new SYS_PARAMS();
            SYS_PARAM_CLASS ParamClassModel = new SYS_PARAM_CLASS();

            if (!string.IsNullOrEmpty(viewModel.JsonModel1))
            {
                ParamModel = JsonConvert.DeserializeObject<SYS_PARAMS>(viewModel.JsonModel1);
            }
            if (!string.IsNullOrEmpty(viewModel.JsonModel2))
            {
                ParamClassModel = JsonConvert.DeserializeObject<SYS_PARAM_CLASS>(viewModel.JsonModel2);
            }

            //return JavaScriptConvert.DeserializeObject(jsonString, obj.GetType());
            return Json(_paramHelper.GetAllParamClass(ParamModel.PARAM_NAME, ParamClassModel.PARAM_CLASS, ParamClassModel.USESTATE));
        }

    }
}