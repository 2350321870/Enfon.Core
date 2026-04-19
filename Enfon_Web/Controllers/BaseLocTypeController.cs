// ***********************************************************************
// Assembly         : Enfon_Web
// Author           : 顾勤超
// Created          : 05-27-2019
//
// Last Modified By : 顾勤超
// Last Modified On : 01-04-2019
// ***********************************************************************
// <copyright file="BaseLocTypeController.cs" company="Enfon_Web">
//     Copyright (c) 上海音锋机器人股份有限公司. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Enfon.Common;
using Enfon.EntityDataModel;
using Enfon.General.SysHelper;
using Enfon_Web.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;

namespace Enfon_Web.Controllers
{
    /// <summary>
    /// Class BaseLocTypeController.
    /// </summary>
    /// <seealso cref="Enfon_Web.BaseController{Enfon_Web.Models.ViewModel}" />
    public class BaseLocTypeController : BaseController<ViewModel>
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
        /// The loc type helper
        /// </summary>
        private ILocTypeHelper _locTypeHelper;
        /// <summary>
        /// The user data
        /// </summary>
        private UserData _userData;

        /// <summary>
        /// Initializes a new instance of the <see cref="BaseLocTypeController"/> class.
        /// </summary>
        /// <param name="dbContext">The database context.</param>
        /// <param name="dbValue">The database value.</param>
        /// <param name="locTypeHelper">The loc type helper.</param>
        /// <param name="userData">The user data.</param>
        public BaseLocTypeController(DBEntities dbContext, IDbValue dbValue, ILocTypeHelper locTypeHelper, UserData userData)
        {
            _dbContext = dbContext;
            _dbValue = dbValue;
            _locTypeHelper = locTypeHelper;
            _userData = userData;
        }

        /// <summary>
        /// 位置类型主界面
        /// </summary>
        /// <returns>Task&lt;IActionResult&gt;.</returns>
        public override async  Task<IActionResult> Index()
        {
            var LocState = await(from t in _dbContext.SYS_PARAMS
                                 join p in _dbContext.SYS_PARAM_CLASS on t.SYS_ID equals p.SYS_ID
                                 where p.PARAM_CLASS.Equals("LocState")
                                 select t
                           ).ToListAsync();
            ViewBag.LocState = LocState;

            var LocationType = await(from t in _dbContext.SYS_PARAMS
                                     join p in _dbContext.SYS_PARAM_CLASS on t.SYS_ID equals p.SYS_ID
                                     where p.PARAM_CLASS.Equals("LocationType")
                                     select t
                                ).ToListAsync();
            ViewBag.LocationType = LocationType;

            var LeftMenuData = await _userData.GetUserModulePermissionAsync(User.Identity.Name, "1205");
            return View(LeftMenuData);
        }

        /// <summary>
        /// 位置类型详细界面
        /// </summary>
        /// <param name="Id">The identifier.</param>
        /// <returns>Task&lt;IActionResult&gt;.</returns>
        /// <exception cref="NotImplementedException"></exception>
        public override Task<IActionResult> IndexDetail(string Id)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// 位置类型信息查询
        /// </summary>
        /// <param name="viewModel">The view model.</param>
        /// <returns>IActionResult.</returns>
        [HttpPost]
        public override IActionResult Query(ViewModel viewModel)
        {
            viewModel.PageSize = 20;
            int TotalCount = (from t in _dbContext.EFWMS_LOCATIONTYPE
                              join lp in _dbContext.SYS_PARAMS on t.LOCATION_TYPE equals lp.PARAM_CODE
                              join ls in _dbContext.SYS_PARAMS on t.USE_STATUS equals ls.PARAM_CODE
                              where ls.SYS_ID.Equals("109")
                              join pt in _dbContext.EFWMS_LOCATIONTYPE on t.TYPE_PARENT equals pt.TYPE_ID
                              into ptc
                              from ptci in ptc.DefaultIfEmpty()
                              where ptci.TYPE_ID == viewModel.Id && ls.SYS_ID.Equals("109") && lp.SYS_ID.Equals("115") 
                              select ptci
                              ).Count();


            var list = (from t in _dbContext.EFWMS_LOCATIONTYPE
                        join lp in _dbContext.SYS_PARAMS on t.LOCATION_TYPE equals lp.PARAM_CODE
                        join ls in _dbContext.SYS_PARAMS on t.USE_STATUS equals ls.PARAM_CODE
                        where ls.SYS_ID.Equals("109")
                        join pt in _dbContext.EFWMS_LOCATIONTYPE on t.TYPE_PARENT equals pt.TYPE_ID
                        into ptc
                        from ptci in ptc.DefaultIfEmpty()
                        where ptci.TYPE_ID == viewModel.Id && ls.SYS_ID.Equals("109") && lp.SYS_ID.Equals("115")
                        select new
                        {
                            LocType = t,
                            LocTypeName = lp.PARAM_NAME,
                            LocTypeStatus = ls.PARAM_NAME,
                            ParentName = ptci.TYPE_NAME,
                            OrderBySort = t.TYPE_CODE.Replace("HW_","")
                        }).OrderBy(t => t.OrderBySort).Skip((viewModel.Page - 1) * viewModel.PageSize).Take(viewModel.PageSize).ToList<dynamic>();

            QueryPageResult<dynamic> pageList = new QueryPageResult<dynamic> { List = list, PageSetting = new QueryPage(TotalCount, viewModel.Page, viewModel.PageSize) };
            return Json(pageList);
        }

        /// <summary>
        /// 位置类型添加
        /// </summary>
        /// <param name="model">The model.</param>
        /// <returns>IActionResult.</returns>
        /// <exception cref="NotImplementedException"></exception>
        [HttpPost]
        public override IActionResult Add(ViewModel model)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// 位置类型编辑
        /// </summary>
        /// <param name="viewModel">The view model.</param>
        /// <returns>IActionResult.</returns>
        [HttpPost]
        public override IActionResult Edit(ViewModel viewModel)
        {
            EFWMS_LOCATIONTYPE LocTypeModel = JsonConvert.DeserializeObject<EFWMS_LOCATIONTYPE>(viewModel.JsonModel1);
            try
            {
                _dbContext.Entry(LocTypeModel).State = EntityState.Modified;
                _dbContext.SaveChanges();
                return Json(new ReturnMessage(true, "修改成功！"));
            }
            catch (Exception ex)
            {
                return Json(new ReturnMessage(false, ex.Message));
            }

        }

        /// <summary>
        /// 位置类型删除
        /// </summary>
        /// <param name="model">The model.</param>
        /// <returns>IActionResult.</returns>
        /// <exception cref="NotImplementedException"></exception>
        [HttpPost]
        public override IActionResult Delete(ViewModel model)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// 获取地址类型Tree
        /// </summary>
        /// <returns>IActionResult.</returns>
        [HttpPost]
        public IActionResult GetLocTypeTreeData()
        {
            StringBuilder result = new StringBuilder();
            var typeListData = _locTypeHelper.SelectAll().Where(m=>m.TYPE_PARENT != "5" && m.TYPE_PARENT != "6" && m.TYPE_PARENT != "7" && m.TYPE_PARENT != "8").ToList();
            var parentOrg = typeListData.Where(t => string.IsNullOrEmpty(t.TYPE_PARENT)).ToList();
            foreach (var item in parentOrg)
            {
                result.Append(string.Format("<li><a href='#' onclick=\"MenuInfo('" + item.TYPE_ID + "')\" ><span class='folder' >" + item.TYPE_NAME + "</span></a>"));
                result.Append(GetClassTreeChildData(item, typeListData));
                result.Append(string.Format("</li>"));
            }
            return Json(result.ToString());
        }

        /// <summary>
        /// Gets the class tree child data.
        /// </summary>
        /// <param name="item">The item.</param>
        /// <param name="orgListData">The org list data.</param>
        /// <returns>System.String.</returns>
        private string GetClassTreeChildData(EFWMS_LOCATIONTYPE item, IList<EFWMS_LOCATIONTYPE> orgListData)
        {
            StringBuilder result = new StringBuilder();

            var subList = orgListData.Where(o => o.TYPE_PARENT == item.TYPE_ID).ToList();
            if (subList != null && subList.Count > 0)
            {
                result.Append("<ul>");
                foreach (var org in subList)
                {
                    result.Append(string.Format("<li name='locationType_" + item.TYPE_ID + "' value='" + org.TYPE_ID + "'><a href='#' onclick=\"MenuInfo('" + org.TYPE_ID + "')\" ><span class='folder' >" + org.TYPE_NAME + "</span></a>"));
                    result.Append(GetClassTreeChildData(org, orgListData));
                    result.Append(string.Format("</li>"));
                }
                result.Append("</ul>");
            }
            return result.ToString();

        }

    }
}