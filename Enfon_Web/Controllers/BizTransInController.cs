// ***********************************************************************
// Assembly         : Enfon_Web
// Author           : 顾勤超
// Created          : 05-27-2019
//
// Last Modified By : 顾勤超
// Last Modified On : 01-04-2019
// ***********************************************************************
// <copyright file="BizTransInController.cs" company="Enfon_Web">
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
using Enfon_Web.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Extensions.Options;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using Enfon.Wms.General.SysHelper;

namespace Enfon_Web.Controllers
{
    /// <summary>
    /// Class BizTransInController.
    /// </summary>
    /// <seealso cref="Enfon_Web.BaseController{Enfon_Web.Models.ViewModel}" />
    public class BizTransInController : BaseController<ViewModel>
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
        /// The application settings
        /// </summary>
        private AppSettings _appSettings;
        /// <summary>
        /// The user data
        /// </summary>
        private UserData _userData;
        /// <summary>
        /// The parameter helper
        /// </summary>
        private IParamHelper _paramHelper;
        /// <summary>
        /// The trans helper
        /// </summary>
        private ITransHelper _transHelper;

        /// <summary>
        /// Initializes a new instance of the <see cref="BizTransInController"/> class.
        /// </summary>
        /// <param name="dbContext">The database context.</param>
        /// <param name="dbValue">The database value.</param>
        /// <param name="appSettings">The application settings.</param>
        /// <param name="userData">The user data.</param>
        /// <param name="paramHelper">The parameter helper.</param>
        /// <param name="transHelper">The trans helper.</param>
        public BizTransInController(DBEntities dbContext, IDbValue dbValue, IOptionsMonitor<AppSettings> appSettings, UserData userData, IParamHelper paramHelper, ITransHelper transHelper)
        {
            _dbContext = dbContext;
            _dbValue = dbValue;
            _appSettings = appSettings.CurrentValue;
            _userData = userData;
            _paramHelper = paramHelper;
            _transHelper = transHelper;
        }

        /// <summary>
        /// 入库工单主界面
        /// </summary>
        /// <returns>Task&lt;IActionResult&gt;.</returns>
        public override async Task<IActionResult> Index()
        {

            var Bussiness = _paramHelper.GetBussinessParams("in");
            ViewBag.BussinessData = Bussiness;

            var BillState = _paramHelper.GetSysParams("BillState");

            ViewBag.BillState = BillState;

            var LeftMenuData = await _userData.GetUserModulePermissionAsync(User.Identity.Name, "1306");
            return View(LeftMenuData);

        }


        /// <summary>
        /// 入库工单详细界面
        /// </summary>
        /// <param name="Id">The identifier.</param>
        /// <returns>Task&lt;IActionResult&gt;.</returns>
        public override async Task<IActionResult> IndexDetail(string Id)
        {

            //业务类型
            ViewData["BussinessList"] = new SelectList(_paramHelper.GetBussinessParams("in"), "BUSSINESS_ID", "BUSSINESS_NAME");


            var ProductInData = await(from t in _dbContext.EFWMS_TRANS
                                      where t.TRANS_ID.Equals(Id)
                                      select t).FirstOrDefaultAsync();
            return View(ProductInData);
        }


        /// <summary>
        /// 入库工单查询
        /// </summary>
        /// <param name="ViewModel">The view model.</param>
        /// <returns>IActionResult.</returns>
        [HttpPost]
        public override IActionResult Query(ViewModel ViewModel)
        {
            EFWMS_TRANS TransModel = new EFWMS_TRANS();

            if (!string.IsNullOrEmpty(ViewModel.JsonModel1))
            {
                TransModel = JsonConvert.DeserializeObject<EFWMS_TRANS>(ViewModel.JsonModel1);
            }
            if (string.IsNullOrEmpty(TransModel.TRANS_NO))
                TransModel.TRANS_NO = "";
            if (string.IsNullOrEmpty(TransModel.BUSSINESS_ID))
                TransModel.BUSSINESS_ID = "";
            if (string.IsNullOrEmpty(TransModel.STATUS))
                TransModel.STATUS = "";

            Expression<Func<EFWMS_TRANS, bool>> predicate = t => t.INOUT_FLAG.Equals("In")
            && t.TRANS_NO.Contains(TransModel.TRANS_NO)
            && t.DATE_TRANS <= ViewModel.EndDate
            && t.DATE_TRANS >= ViewModel.StartDate
            && t.BUSSINESS_ID.Contains(TransModel.BUSSINESS_ID)
            && t.STATUS.Contains(TransModel.STATUS);

            int TotalCount = _dbContext.EFWMS_TRANS.Where(predicate).Count();
            var pageDataList = (from t in _dbContext.EFWMS_TRANS.Where(predicate)
                                where t.INOUT_FLAG == "In"
                                orderby t.DATE_TRANS
                                select t
                                      ).OrderBy(b => b.DATE_TRANS).Skip((ViewModel.Page - 1) * ViewModel.PageSize).Take(ViewModel.PageSize).ToList<dynamic>();

            QueryPageResult<dynamic> pageList = new QueryPageResult<dynamic> { List = pageDataList, PageSetting = new QueryPage(TotalCount, ViewModel.Page, ViewModel.PageSize) };
            return Json(pageList);
        }


        /// <summary>
        /// 获取出入库单详细信息
        /// </summary>
        /// <param name="ViewModel">The view model.</param>
        /// <returns>JsonResult.</returns>
        [HttpPost]
        public JsonResult QueryDetail(ViewModel ViewModel)
        {
            Expression<Func<EFWMS_TRANSDETAIL, bool>> predicate = ExpressionHelper.True<EFWMS_TRANSDETAIL>();
            if (!string.IsNullOrEmpty(ViewModel.Id))
            {
                predicate = predicate.And(m => m.TRANS_ID.Contains(ViewModel.Id));
            }
            var resultList = _dbContext.EFWMS_TRANSDETAIL.Where(predicate).ToList();
            return Json(resultList);
        }

        /// <summary>
        /// 入库工单添加
        /// </summary>
        /// <param name="viewModel">The view model.</param>
        /// <returns>IActionResult.</returns>
        [HttpPost]
        public override IActionResult Add(ViewModel viewModel)
        {

            EFWMS_TRANS TransModel = JsonConvert.DeserializeObject<EFWMS_TRANS>(viewModel.JsonModel1);
            IList<EFWMS_TRANSDETAIL> TransDetailList = JsonConvert.DeserializeObject<List<EFWMS_TRANSDETAIL>>(viewModel.JsonModel2);
            string trans_Id = "";
            try
            {
                _dbValue.GetUniqueID("TRANS", out trans_Id);
                using (var tran = _dbContext.Database.BeginTransaction())
                {
                    //如果TRANS_ID为空，则判断为添加工单信息
                    if (string.IsNullOrEmpty(TransModel.TRANS_ID))
                    {
                        TransModel.WAREHOUSE_ID = _appSettings.WareHouseId;
                        TransModel.DATE_TRANS = _dbValue.GetDbTime();
                        TransModel.DATE_CREATE = _dbValue.GetDbTime();
                        TransModel.CREATER_ID = User.Identity.Name;
                        TransModel.CREATER_NAME = User.Claims.ToList()[1].Value;
                        TransModel.TRANS_ID = trans_Id;
                        TransModel.TRANS_TYPE = "InTrans";
                        TransModel.INOUT_FLAG = "In";
                        TransModel.STATUS = "New";
                        _dbContext.EFWMS_TRANS.Add(TransModel);

                        foreach (var item in TransDetailList)
                        {
                            item.TRANS_ID = trans_Id;
                            TransModel.WAREHOUSE_ID = _appSettings.WareHouseId;
                            _dbContext.EFWMS_TRANSDETAIL.Add(item);
                        }

                    }
                    _dbContext.SaveChanges();
                }
                return Json(new ReturnMessage(true, "入库工单保存成功！"));
            }
            catch (Exception ex)
            {
                return Json(new ReturnMessage(false, ex.Message));
            }
        }



        /// <summary>
        /// 入库工单编辑
        /// </summary>
        /// <param name="viewModel">The view model.</param>
        /// <returns>IActionResult.</returns>
        [HttpPost]
        public override IActionResult Edit(ViewModel viewModel)
        {
            EFWMS_TRANS TransModel = JsonConvert.DeserializeObject<EFWMS_TRANS>(viewModel.JsonModel1);
            IList<EFWMS_TRANSDETAIL> TransDetailList = JsonConvert.DeserializeObject<List<EFWMS_TRANSDETAIL>>(viewModel.JsonModel2);
  
            try
            {
                using (var tran = _dbContext.Database.BeginTransaction())
                {
                    if (!string.IsNullOrEmpty(TransModel.TRANS_ID))
                    {
                        var EditTrans = _dbContext.EFWMS_TRANS.Where(t => t.TRANS_ID == TransModel.TRANS_ID).FirstOrDefault();
                        EditTrans.TRANS_NO = TransModel.TRANS_NO;
                        EditTrans.BUSSINESS_ID = TransModel.BUSSINESS_ID;
                        EditTrans.CHANNEL_NO = TransModel.CHANNEL_NO;
                        EditTrans.CLIENT_ID = TransModel.CLIENT_ID;
                        EditTrans.DATE_TRANS = TransModel.DATE_TRANS;
                        EditTrans.SORT = TransModel.SORT;
                        EditTrans.REMARK = TransModel.REMARK;
                        var moveItem = _dbContext.EFWMS_TRANSDETAIL.Where(t => t.TRANS_ID == TransModel.TRANS_ID).ToList();
                        foreach (EFWMS_TRANSDETAIL item in TransDetailList)
                        {
                            item.TRANS_ID = TransModel.TRANS_ID;
                        }
                        _dbContext.EFWMS_TRANSDETAIL.RemoveRange(moveItem);
                        _dbContext.EFWMS_TRANSDETAIL.AddRange(TransDetailList);

                    }
                    _dbContext.SaveChanges();

                }
                return Json(new ReturnMessage(true, "入库工单编辑成功！"));
            }
            catch (Exception ex)
            {
                return Json(new ReturnMessage(false, ex.Message));
            }

        }

        /// <summary>
        /// 确认
        /// </summary>
        /// <param name="model">The model.</param>
        /// <returns>IActionResult.</returns>
        [HttpPost]
        public override IActionResult Affirm(ViewModel model)
        {
            ReturnMessage message = _transHelper.UpdateTransState(model.Id, model.Status, User.Identity.Name);
            if (message.isSuccess)
            {
                message.Messgaes = "Affirm";
            }
            return Json(message);
        }

        /// <summary>
        /// 取消
        /// </summary>
        /// <param name="model">The model.</param>
        /// <returns>IActionResult.</returns>
        [HttpPost]
        public override IActionResult Cancel(ViewModel model)
        {
            ReturnMessage message = _transHelper.UpdateTransState(model.Id, model.Status, User.Identity.Name);
            if (message.isSuccess)
            {
                message.Messgaes = "Cancel";
            }
            return Json(message);
        }

        /// <summary>
        /// 完成
        /// </summary>
        /// <param name="model">The model.</param>
        /// <returns>IActionResult.</returns>
        [HttpPost]
        public override IActionResult Finish(ViewModel model)
        {
            ReturnMessage message = _transHelper.UpdateTransState(model.Id, model.Status, User.Identity.Name);
            if (message.isSuccess)
            {
                message.Messgaes = "Over";
            }
            return Json(message);
        }



        /// <summary>
        /// 获取物料信息
        /// </summary>
        /// <param name="page">The page.</param>
        /// <param name="PageSize">Size of the page.</param>
        /// <param name="MaterialCode">The material code.</param>
        /// <param name="MaterialName">Name of the material.</param>
        /// <returns>JsonResult.</returns>
        [HttpPost]
        public JsonResult GetStockMaterialData(int page = 1, int PageSize = 20, string MaterialCode = "", string MaterialName = "")
        {
            if (string.IsNullOrEmpty(MaterialCode))
                MaterialCode = "";
            if (string.IsNullOrEmpty(MaterialName))
                MaterialName = "";

            int TotalCount = _dbContext.EFWMS_MATERIAL.Where(m => m.MATERIAL_CODE.Contains(MaterialCode) && m.MATERIAL_NAME.Contains(MaterialName)).Count();

            var List = (from mat in _dbContext.EFWMS_MATERIAL
                        where mat.MATERIAL_CODE.Contains(MaterialCode) && mat.MATERIAL_NAME.Contains(MaterialName)
                        select new
                           {
                               Material = mat
                           }
                        ).OrderByDescending(b => b.Material.MATERIAL_ID).Skip((page - 1) * PageSize).Take(PageSize).ToList<dynamic>();

            QueryPageResult<dynamic> pageList = new QueryPageResult<dynamic> { List = List, PageSetting = new QueryPage(TotalCount, page,PageSize) };
            return Json(pageList);

        }

        /// <summary>
        /// 删除数据
        /// </summary>
        /// <param name="model">The model.</param>
        /// <returns>IActionResult.</returns>
        public override IActionResult Delete(ViewModel model)
        {
            return Json(_transHelper.DeteteTrans(model.Id));
        }
    }
}