// ***********************************************************************
// Assembly         : Enfon_Web
// Author           : 顾勤超
// Created          : 05-27-2019
//
// Last Modified By : 顾勤超
// Last Modified On : 06-04-2019
// ***********************************************************************
// <copyright file="BaseMatController.cs" company="Enfon_Web">
//     Copyright (c) 上海音锋机器人股份有限公司. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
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
    /// Class BaseMatController.
    /// </summary>
    /// <seealso cref="Enfon_Web.BaseController{Enfon_Web.Models.ViewModel}" />
    public class BaseMatController : BaseController<ViewModel>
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
        /// Initializes a new instance of the <see cref="BaseMatController"/> class.
        /// </summary>
        /// <param name="dbContext">The database context.</param>
        /// <param name="dbValue">The database value.</param>
        /// <param name="locTypeHelper">The loc type helper.</param>
        /// <param name="userData">The user data.</param>
        public BaseMatController(DBEntities dbContext, IDbValue dbValue, ILocTypeHelper locTypeHelper, UserData userData)
        {
            _dbContext = dbContext;
            _dbValue = dbValue;
            _locTypeHelper = locTypeHelper;
            _userData = userData;
        }

        /// <summary>
        /// 物料管理主界面
        /// </summary>
        /// <returns>Task&lt;IActionResult&gt;.</returns>
        public override async Task<IActionResult> Index()
        {
            var unitData = await _dbContext.EFWMS_UNIT.Where(t => t.STATUS.Equals("Y")).OrderBy(o => o.SORT).ToListAsync();
            ViewBag.UnitData = unitData;

            //加载物料类型
            var MaterialTypeData = await _dbContext.EFWMS_MATERIALTYPE.ToListAsync();

            ViewBag.MaterialTypeData = MaterialTypeData;
            //return View(MaterialTypeData);

            var LeftMenuData = await _userData.GetUserModulePermissionAsync(User.Identity.Name, "1205");
            return View(LeftMenuData);
        }


        /// <summary>
        /// 物料管理详细界面
        /// </summary>
        /// <param name="Id">The identifier.</param>
        /// <returns>Task&lt;IActionResult&gt;.</returns>
        /// <exception cref="NotImplementedException"></exception>
        public override Task<IActionResult> IndexDetail(string Id)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// 物料查询
        /// </summary>
        /// <param name="viewModel">The view model.</param>
        /// <returns>IActionResult.</returns>
        public override IActionResult Query(ViewModel viewModel)
        {
            int pagesize = 20;

            EFWMS_MATERIAL MatModel = new EFWMS_MATERIAL();
            if (!string.IsNullOrEmpty(viewModel.JsonModel1))
            {
                MatModel = JsonConvert.DeserializeObject<EFWMS_MATERIAL>(viewModel.JsonModel1);
            }

            Expression<Func<EFWMS_MATERIAL, bool>> predicate = ExpressionHelper.True<EFWMS_MATERIAL>();

            if (!string.IsNullOrEmpty(MatModel.MATERIAL_CODE))
            {
                if (MatModel.MATERIAL_CODE.StartsWith("="))
                    predicate = predicate.And(m => m.MATERIAL_CODE == MatModel.MATERIAL_CODE.Substring(1));
                else predicate = predicate.And(m => m.MATERIAL_CODE.Contains(MatModel.MATERIAL_CODE));
            }
            if (!string.IsNullOrEmpty(MatModel.MATERIAL_NAME))
            {
                predicate = predicate.And(m => m.MATERIAL_NAME.Contains(MatModel.MATERIAL_NAME));
            }

            if (!string.IsNullOrEmpty(MatModel.TYPE_ID))
            {
                predicate = predicate.And(m => m.TYPE_ID.Contains(MatModel.TYPE_ID));
            }

            if (!string.IsNullOrEmpty(MatModel.ABC))
            {
                predicate = predicate.And(m => m.ABC.Contains(MatModel.ABC));
            }

            if (!string.IsNullOrEmpty(MatModel.STATUS))
            {
                predicate = predicate.And(m => m.STATUS.Contains(MatModel.STATUS));
            }

            int TotalCount = _dbContext.EFWMS_MATERIAL.Where(predicate).Count();

            var pageDataList = (from ft in _dbContext.EFWMS_MATERIAL.Where(predicate)
                                //join user in _dbContext.SYS_USER on ft.CHANGED_ID equals user.LOGONID
                                //orderby ft.SORT
                                select ft).OrderBy(b => b.MATERIAL_CODE).Skip((viewModel.Page - 1) * pagesize).Take(pagesize).ToList();
            QueryPageResult<EFWMS_MATERIAL> pageList = new QueryPageResult<EFWMS_MATERIAL> { List = pageDataList, PageSetting = new QueryPage(TotalCount, viewModel.Page, viewModel.PageSize) };
            return Json(pageList);
        }

        /// <summary>
        /// 物料添加
        /// </summary>
        /// <param name="viewModel">The view model.</param>
        /// <returns>IActionResult.</returns>
        public override IActionResult Add(ViewModel viewModel)
        {

            EFWMS_MATERIAL MateModel = JsonConvert.DeserializeObject<EFWMS_MATERIAL>(viewModel.JsonModel1);

            try
            {
                string MatId = string.Empty;
                _dbValue.GetUniqueID("ItemMainInfoNum", out MatId);

                var MatModel = _dbContext.EFWMS_MATERIAL.Where(m => m.MATERIAL_CODE.Equals(MateModel.MATERIAL_CODE)).FirstOrDefault();
                if (MatModel != null)
                {
                    return Json(new ReturnMessage(false, string.Format("物料编码已存在，错误编码：{0}", MateModel.MATERIAL_CODE)));
                }
                if (string.IsNullOrEmpty(MateModel.MATERIAL_ID))
                {
                    MateModel.DATE_CREATE = _dbValue.GetDbTime();
                    MateModel.CREATER_NAME = User.Claims.ToList()[1].Value;
                    MateModel.DATE_CHANGED = _dbValue.GetDbTime();
                    MateModel.CHANGED_ID = User.Claims.ToList()[1].Value;
                    MateModel.MATERIAL_NAME = MateModel.MATERIAL_CODE;
                    MateModel.MATERIAL_ID = MatId;
                    MateModel.WEIGHT = 0;
                    MateModel.STATISTIC_UNIT = MateModel.UNIT_ID;
                    _dbContext.EFWMS_MATERIAL.Add(MateModel);
                }

                _dbContext.SaveChanges();
                return Json(new ReturnMessage(true, "添加成功！"));
            }
            catch (Exception ex)
            {
                return Json(new ReturnMessage(false, ex.Message));
            }
        }

        /// <summary>
        /// 物料编辑
        /// </summary>
        /// <param name="viewModel">The view model.</param>
        /// <returns>IActionResult.</returns>
        public override IActionResult Edit(ViewModel viewModel)
        {

            EFWMS_MATERIAL MateModel = JsonConvert.DeserializeObject<EFWMS_MATERIAL>(viewModel.JsonModel1);
            try
            {
                if (!string.IsNullOrEmpty(MateModel.MATERIAL_ID))
                {
                    MateModel.DATE_CHANGED = _dbValue.GetDbTime();
                    MateModel.CHANGED_ID = User.Claims.ToList()[1].Value;
                    _dbContext.Entry(MateModel).State = EntityState.Modified;
                }

                _dbContext.SaveChanges();
                return Json(new ReturnMessage(true, "编辑成功！"));
            }
            catch (Exception ex)
            {
                return Json(new ReturnMessage(false, ex.Message));
            }

        }

        /// <summary>
        /// 物料删除
        /// </summary>
        /// <param name="viewModel">The view model.</param>
        /// <returns>IActionResult.</returns>
        public override IActionResult Delete(ViewModel viewModel)
        {
            EFWMS_MATERIAL MateModel = new EFWMS_MATERIAL();
            MateModel = JsonConvert.DeserializeObject<EFWMS_MATERIAL>(viewModel.JsonModel1);
            try
            {
                _dbContext.Entry(MateModel).State = EntityState.Deleted;
                _dbContext.SaveChanges();
                return Json(new ReturnMessage(true, "删除成功！"));
            }
            catch (Exception ex)
            {
                return Json(new ReturnMessage(false, ex.Message));
            }
        }


        /// <summary>
        /// 获取物料信息
        /// </summary>
        /// <param name="page">The page.</param>
        /// <param name="PageSize">Size of the page.</param>
        /// <param name="MaterialCode">The material code.</param>
        /// <param name="MaterialName">Name of the material.</param>
        /// <returns>Task&lt;IActionResult&gt;.</returns>
        [HttpPost]
        public async Task<IActionResult> GetStockMaterialData(int page = 1, int PageSize = 20, string MaterialCode = "", string MaterialName = "")
        {
            if (string.IsNullOrEmpty(MaterialCode))
                MaterialCode = "";
            if (string.IsNullOrEmpty(MaterialName))
                MaterialName = "";

            var TotalCount = 100;
            //var TotalCount = await _dbContext.EFWMS_CONTAINERDETAIL.FromSql($"select t.MATERIAL_ID from EFWMS_CONTAINERDETAIL t left join EFWMS_CONTAINER c on t.CONTAINER_ID = c.CONTAINER_ID where t.QULITY_FLAG='Normal' and c.HAVEJOB = 'N' and ((CHARINDEX({MaterialName}, t.MATERIAL_NAME) > 0) OR ({MaterialName} ='')) and ((CHARINDEX({MaterialCode}, t.MATERIAL_CODE) > 0) OR ({MaterialCode} ='')) GROUP BY t.MATERIAL_ID,t.BATCH_NO").CountAsync();
            
            var List = await (from cd in _dbContext.EFWMS_CONTAINERDETAIL
                              join cm in _dbContext.EFWMS_CONTAINER on cd.CONTAINER_ID equals cm.CONTAINER_ID
                              where cm.HAVEJOB == "N" && cd.QULITY_FLAG == "Normal" && cd.MATERIAL_CODE.Contains(MaterialCode) && cd.MATERIAL_NAME.Contains(MaterialName)
                              group cd by new { cd.MATERIAL_ID, cd.BATCH_NO } into g
                              join m in _dbContext.EFWMS_MATERIAL on g.Key.MATERIAL_ID equals m.MATERIAL_ID into md
                              from mdi in md.DefaultIfEmpty()
                              select new
                              {
                                  g.Key.MATERIAL_ID,
                                  g.Key.BATCH_NO,
                                  Qty_StockCount = g.Sum(t => t.QTY_STOCK),
                                  Material = mdi
                              }).OrderByDescending(b => b.MATERIAL_ID).Skip((page - 1) * PageSize).Take(PageSize).ToListAsync<dynamic>();



            QueryPageResult<dynamic> pageList = new QueryPageResult<dynamic> { List = List, PageSetting = new QueryPage(TotalCount, page,PageSize) };
            return Json(pageList);

        }


        
    }
}