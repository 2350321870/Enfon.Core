// ***********************************************************************
// Assembly         : Enfon_Web
// Author           : 顾勤超
// Created          : 05-27-2019
//
// Last Modified By : 顾勤超
// Last Modified On : 10-08-2019
// ***********************************************************************
// <copyright file="BaseChargeLocController.cs" company="Enfon_Web">
//     Copyright (c) 上海音锋机器人股份有限公司. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Enfon.Common;
using Enfon.EntityDataModel;
using Enfon.General.SysHelper;
using Enfon_Web.Models;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace Enfon_Web.Controllers
{
    /// <summary>
    /// 基础管理（充电功能）控制器。
    /// </summary>
    /// <seealso cref="Enfon_Web.BaseController{Enfon_Web.Models.ViewModel}" />
    public class BaseChargeLocController : BaseController<ViewModel>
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
        /// Initializes a new instance of the <see cref="BaseChargeLocController"/> class.
        /// </summary>
        /// <param name="dbContext">The database context.</param>
        /// <param name="dbValue">The database value.</param>
        /// <param name="paramHelper">The parameter helper.</param>
        public BaseChargeLocController(DBEntities dbContext, IDbValue dbValue, IParamHelper paramHelper)
        {
            _dbContext = dbContext;
            _dbValue = dbValue;
            _paramHelper = paramHelper;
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
        /// 删除方法
        /// </summary>
        /// <param name="model">The model.</param>
        /// <returns>IActionResult.</returns>
        /// <exception cref="NotImplementedException"></exception>
        public override IActionResult Delete(ViewModel model)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// 编辑充电位置信息
        /// </summary>
        /// <param name="model">请求参数</param>
        /// <returns>IActionResult.</returns>

        public override IActionResult Edit(ViewModel model)
        {
            try {
                  var dbcModel = _dbContext.EFWMS_LOCATION.Where(m => m.LOCATION_ID.Equals(model.Id)).FirstOrDefault();
                  dbcModel.USE_STATUS = model.Status;
                  _dbContext.SaveChanges();
                  return Json(new ReturnMessage(true, "充电位状态更新成功！"));
            }
            catch (Exception ex)
            {
                return Json(new ReturnMessage(false, ex.Message));
            }
            
        }

        /// <summary>
        /// 充电位管理主界面
        /// </summary>
        /// <returns>Task&lt;IActionResult&gt;.</returns>
        public override async Task<IActionResult> Index()
        {
            IList<SYS_PARAMS> sysParams = _paramHelper.GetSysParams("ChargeLocStatus");//Chengwei 2018-10-24
            ViewBag.ChargeLocStatus = sysParams;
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
        /// 获取充电位置信息
        /// </summary>
        /// <param name="pagemodel">请求参数</param>
        /// <returns>IActionResult.</returns>
        public override IActionResult Query(ViewModel pagemodel)
        {
            var ChargeLocList = (from loc in _dbContext.EFWMS_LOCATION.Where(m => m.TYPE_ID.Equals("125") &&                                    m.LOCATION_ID.Contains("Charge"))
                                 join param in _dbContext.SYS_PARAMS.Where(m => m.SYS_ID.Equals("135")) on loc.USE_STATUS        equals param.PARAM_CODE
                                 select new
                                 {
                                     loc.LOCATION_ID,
                                     loc.LOCATION_NO,
                                     loc.LOCATION_NAME,
                                     loc.LOCATION_TYPE,
                                     loc.CONTROLLER_ID,
                                     loc.REMARK,
                                     loc.DATE_CHANGED,
                                     param.PARAM_CODE,
                                     param.PARAM_NAME
                                 }).OrderBy(m=>m.LOCATION_NO).ToList();
            //var ChargeLocList = _dbContext.EFWMS_LOCATION.Where(m => m.TYPE_ID.Equals("125") && m.LOCATION_ID.Contains("Charge")).ToList();

            return Json(ChargeLocList);
        }
    }
}