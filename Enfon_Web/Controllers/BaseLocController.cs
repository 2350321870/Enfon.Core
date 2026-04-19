// ***********************************************************************
// Assembly         : Enfon_Web
// Author           : 顾勤超
// Created          : 05-27-2019
//
// Last Modified By : 顾勤超
// Last Modified On : 04-19-2019
// ***********************************************************************
// <copyright file="BaseLocController.cs" company="Enfon_Web">
//     Copyright (c) 上海音锋机器人股份有限公司. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using Enfon.Common;
using Enfon.EntityDataModel;
using Enfon.General.SysHelper;
using Enfon.Wms.General.SysHelper;
using Enfon_Web.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;

namespace Enfon_Web.Controllers
{
    /// <summary>
    /// Class BaseLocController.
    /// </summary>
    /// <seealso cref="Enfon_Web.BaseController{Enfon_Web.Models.ViewModel}" />
    public class BaseLocController : BaseController<ViewModel>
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
        /// Initializes a new instance of the <see cref="BaseLocController"/> class.
        /// </summary>
        /// <param name="dbContext">The database context.</param>
        /// <param name="dbValue">The database value.</param>
        /// <param name="locTypeHelper">The loc type helper.</param>
        /// <param name="userData">The user data.</param>
        public BaseLocController(DBEntities dbContext, IDbValue dbValue, ILocTypeHelper locTypeHelper, UserData userData)
        {
            _dbContext = dbContext;
            _dbValue = dbValue;
            _locTypeHelper = locTypeHelper;
            _userData = userData;
        }

        /// <summary>
        /// 位置管理主界面
        /// </summary>
        /// <returns>Task&lt;IActionResult&gt;.</returns>
        public override async Task<IActionResult> Index()
        {

            var LocationType = await(from t in _dbContext.SYS_PARAMS
                                     join p in _dbContext.SYS_PARAM_CLASS on t.SYS_ID equals p.SYS_ID
                                     where p.PARAM_CLASS.Equals("LocationType")
                                     select t
                                ).ToListAsync();
            ViewBag.LocationType = LocationType;

            var LoadState = await(from t in _dbContext.SYS_PARAMS
                                  join p in _dbContext.SYS_PARAM_CLASS on t.SYS_ID equals p.SYS_ID
                                  where p.PARAM_CLASS.Equals("LoadState")
                                  select t
                            ).ToListAsync();
            ViewBag.LoadState = LoadState;

            var LocState = await(from t in _dbContext.SYS_PARAMS
                                 join p in _dbContext.SYS_PARAM_CLASS on t.SYS_ID equals p.SYS_ID
                                 where p.PARAM_CLASS.Equals("LocState")
                                 select t
                                ).ToListAsync();
            ViewBag.LocState = LocState;

            var LeftMenuData = await _userData.GetUserModulePermissionAsync(User.Identity.Name, "1206");
            return View(LeftMenuData);
        }

        /// <summary>
        /// 位置管理详细界面
        /// </summary>
        /// <param name="Id">The identifier.</param>
        /// <returns>Task&lt;IActionResult&gt;.</returns>
        /// <exception cref="NotImplementedException"></exception>
        public override Task<IActionResult> IndexDetail(string Id)
        {
            throw new NotImplementedException();
        }



        /// <summary>
        /// 位置信息查询
        /// </summary>
        /// <param name="viewModel">The view model.</param>
        /// <returns>IActionResult.</returns>
        [HttpPost]
        public override IActionResult Query(ViewModel viewModel)
        {
            viewModel.PageSize = 20;

            string[] TypeList = viewModel.Id.Split(",");
            Expression<Func<EFWMS_LOCATION, bool>> predicate = ExpressionHelper.True<EFWMS_LOCATION>();

            EFWMS_LOCATION LocModel = new EFWMS_LOCATION();

            if (!string.IsNullOrEmpty(viewModel.JsonModel1))
            {
                LocModel = JsonConvert.DeserializeObject<EFWMS_LOCATION>(viewModel.JsonModel1);
            }
            if (!string.IsNullOrEmpty(viewModel.Id))
            {
                predicate = predicate.And(m => TypeList.Contains(m.TYPE_ID));
            }
            if (!string.IsNullOrEmpty(LocModel.LOCATION_NO))
            {
                predicate = predicate.And(m => m.LOCATION_NO.Contains(LocModel.LOCATION_NO));
            }
            if (!string.IsNullOrEmpty(LocModel.LOCATION_NAME))
            {
                predicate = predicate.And(m => m.LOCATION_NAME.Contains(LocModel.LOCATION_NAME));
            }
            if (!string.IsNullOrEmpty(LocModel.LOAD_STATUS))
            {
                predicate = predicate.And(m => m.LOAD_STATUS.Contains(LocModel.LOAD_STATUS));
            }
            if (!string.IsNullOrEmpty(LocModel.USE_STATUS))
            {
                predicate = predicate.And(m => m.USE_STATUS.Contains(LocModel.USE_STATUS));
            }
            if (!string.IsNullOrEmpty(LocModel.ITEM_PREDIST))
            {
                predicate = predicate.And(m => m.ITEM_PREDIST.Contains(LocModel.ITEM_PREDIST));
            }
            //if (LocModel.ROW_ID != 0 )
            //{
            //    predicate = predicate.And(m => m.ROW_ID.Equals(LocModel.USE_STATUS));
            //}
            //if (LocModel.LAYER_ID != 0)
            //{
            //    predicate = predicate.And(m => m.LAYER_ID.Equals(LocModel.LAYER_ID));
            //}

            try
            {

                int TotalCount = _dbContext.EFWMS_LOCATION.Where(predicate).Count();

                var pageDataList = (from t in _dbContext.EFWMS_LOCATION.Where(predicate)
                                    join load_Status in _dbContext.SYS_PARAMS on t.LOAD_STATUS equals load_Status.PARAM_CODE
                                    join use_Status in _dbContext.SYS_PARAMS on t.USE_STATUS equals use_Status.PARAM_CODE
                                    join type_Id in _dbContext.EFWMS_LOCATIONTYPE on t.TYPE_ID equals type_Id.TYPE_ID
                                    join location_Type in _dbContext.SYS_PARAMS on t.LOCATION_TYPE equals location_Type.PARAM_CODE
                                    where load_Status.SYS_ID.Equals("108") && use_Status.SYS_ID.Equals("109") && location_Type.SYS_ID.Equals("115")
                                    orderby t.LOCATION_ID
                                    select new
                                    {
                                        Location = t,
                                        Load_Status_Name = load_Status.PARAM_NAME,
                                        Use_Status_Name = use_Status.PARAM_NAME,
                                        Type_Id_Name = type_Id.TYPE_NAME,
                                        Location_Type_Name = location_Type.PARAM_NAME
                                    }).OrderBy(b => b.Location.LOCATION_ID).Skip((viewModel.Page - 1) * viewModel.PageSize).Take(viewModel.PageSize).ToList<dynamic>();
                QueryPageResult<dynamic> pageList = new QueryPageResult<dynamic> { List = pageDataList, PageSetting = new QueryPage(TotalCount, viewModel.Page, viewModel.PageSize) };
                return Json(pageList);
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// 位置添加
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
        /// 位置编辑
        /// </summary>
        /// <param name="viewModel">The view model.</param>
        /// <returns>IActionResult.</returns>
        [HttpPost]
        public override IActionResult Edit(ViewModel viewModel)
        {
            EFWMS_LOCATION LocModel = JsonConvert.DeserializeObject<EFWMS_LOCATION>(viewModel.JsonModel1);
            string[] taskStatusArray = new string[] { "New", "ReadyStart", "SegmentNew", "SegmentDoing", "SegmentLoaded", "SegmentUnLoaded", "SegmentOver" };
            try
            {
                //判断当前位置是否有出入库任务。
                var inTaskInfos = this._dbContext.EFWMS_CARRYTASK.Where(m => m.DESTINATION == LocModel.LOCATION_NO && taskStatusArray.Contains(m.STATUS)).ToList();
                if (inTaskInfos.Count() > 0)
                {
                    
                }

                _dbContext.Entry(LocModel).State = EntityState.Modified;
                _dbContext.SaveChanges();
                return Json(new ReturnMessage(true, "修改成功！"));
            }
            catch (Exception ex)
            {
                return Json(new ReturnMessage(false, ex.Message));
            }
    }


        /// <summary>
        /// 位置删除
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
            var typeListData = _locTypeHelper.SelectAll();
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

        /// <summary>
        /// 任务验证。
        /// </summary>
        /// <param name="LocationNo"></param>
        /// <returns></returns>
        public JsonResult TaskVerification(string LocationNo)
        {
            string[] taskStatusArray = new string[] { "New", "ReadyStart", "SegmentNew", "SegmentDoing", "SegmentLoaded", "SegmentUnLoaded", "SegmentOver" };
            try
            {
                //判断当前位置是否有出入库任务。
                var inTaskInfos = this._dbContext.EFWMS_CARRYTASK.Where(m => m.DESTINATION == LocationNo && taskStatusArray.Contains(m.STATUS)).ToList();
                if (inTaskInfos.Count() > 0)
                {
                    return Json(new ReturnMessage(false, "当前货道已有其他入库任务锁定，修改可能导致任务非法，请谨慎修改！"));
                }

                var outTaskInfos = this._dbContext.EFWMS_CARRYTASK.Where(m => m.SOURCE == LocationNo && taskStatusArray.Contains(m.STATUS)).ToList();
                if (outTaskInfos.Count() > 0)
                {
                    return Json(new ReturnMessage(false, "当前货道已有其他货物锁定出库库，修改可能导致任务非法，请谨慎修改！"));
                }

                return Json(new ReturnMessage(true, ""));
            }
            catch (Exception ex)
            {
                return Json(new ReturnMessage(false, ex.Message));
            }
        }
    }
}