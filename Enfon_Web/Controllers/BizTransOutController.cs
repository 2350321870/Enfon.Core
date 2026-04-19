// ***********************************************************************
// Assembly         : Enfon_Web
// Author           : 顾勤超
// Created          : 05-27-2019
//
// Last Modified By : 顾勤超
// Last Modified On : 08-22-2019
// ***********************************************************************
// <copyright file="BizTransOutController.cs" company="Enfon_Web">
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
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Extensions.Options;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using Newtonsoft.Json;
using Enfon.Wms.General.SysHelper;

namespace Enfon_Web.Controllers
{
    /// <summary>
    /// Class BizTransOutController.
    /// </summary>
    /// <seealso cref="Enfon_Web.BaseController{Enfon_Web.Models.ViewModel}" />
    public class BizTransOutController : BaseController<ViewModel>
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
        /// The trans identifier
        /// </summary>
        private static string TransId = string.Empty;

        /// <summary>
        /// Initializes a new instance of the <see cref="BizTransOutController"/> class.
        /// </summary>
        /// <param name="dbContext">The database context.</param>
        /// <param name="dbValue">The database value.</param>
        /// <param name="appSettings">The application settings.</param>
        /// <param name="userData">The user data.</param>
        /// <param name="paramHelper">The parameter helper.</param>
        /// <param name="transHelper">The trans helper.</param>
        public BizTransOutController(DBEntities dbContext, IDbValue dbValue, IOptionsMonitor<AppSettings> appSettings, UserData userData, IParamHelper paramHelper,ITransHelper transHelper)
        {
            _dbContext = dbContext;
            _dbValue = dbValue;
            _appSettings = appSettings.CurrentValue;
            _userData = userData;
            _paramHelper = paramHelper;
            _transHelper = transHelper;
        }


        /// <summary>
        /// 出库工单主界面
        /// </summary>
        /// <returns>Task&lt;IActionResult&gt;.</returns>
        public override async Task<IActionResult> Index()
        {
            var Bussiness = _paramHelper.GetBussinessParams("Out");
            ViewBag.BussinessData = Bussiness;

            var BillState = _paramHelper.GetSysParams("BillState");

            ViewBag.BillState = BillState;

            var LeftMenuData = await _userData.GetUserModulePermissionAsync(User.Identity.Name, "1306");
            return View(LeftMenuData);
        }

        /// <summary>
        /// 出库工单详细界面
        /// </summary>
        /// <param name="Id">The identifier.</param>
        /// <returns>Task&lt;IActionResult&gt;.</returns>
        public override async Task<IActionResult> IndexDetail(string Id)
        {
            EFWMS_TRANS trans = new EFWMS_TRANS();
            //业务类型。
            ViewData["BussinessList"] = new SelectList(_paramHelper.GetBussinessParams("Out"), "BUSSINESS_ID", "BUSSINESS_NAME");

            //出库站台信息。
            var stationParams = _paramHelper.GetSysParams("OutSite").ToList();
            var stationList = (from station in stationParams select new { Code = station.PARAM_VALUE, Value = station.PARAM_VALUE }).ToList().Distinct();
            ViewData["StationList"] = new SelectList(stationList, "Code", "Value");

            if (!string.IsNullOrEmpty(Id))
            {
                trans = _dbContext.EFWMS_TRANS.FirstOrDefault(m=>m.TRANS_ID == Id);
            }
            return View(trans);
        }

        /// <summary>
        /// 出库工单查询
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

            Expression<Func<EFWMS_TRANS, bool>>
            predicate = t => t.INOUT_FLAG.Equals("Out")
            && t.TRANS_NO.Contains(TransModel.TRANS_NO)
            && t.DATE_CREATE <= ViewModel.EndDate
            && t.DATE_CREATE >= ViewModel.StartDate
            && t.BUSSINESS_ID.Contains(TransModel.BUSSINESS_ID)
            && (t.STATUS.Equals(TransModel.STATUS) || string.IsNullOrEmpty(TransModel.STATUS));

            int TotalCount = _dbContext.EFWMS_TRANS.Where(predicate).Count();
            var pageDataList = (from t in _dbContext.EFWMS_TRANS.Where(predicate)
                                //where t.INOUT_FLAG == "Out"
                                select t
                                      ).OrderByDescending(b => b.DATE_CREATE).Skip((ViewModel.Page - 1) * ViewModel.PageSize).Take(ViewModel.PageSize).ToList<dynamic>();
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
            string a = ViewModel.Id;
            try
            {
                Expression<Func<EFWMS_TRANSDETAIL, bool>> predicate = ExpressionHelper.True<EFWMS_TRANSDETAIL>();
                if (!string.IsNullOrEmpty(ViewModel.Id))
                {
                    predicate = predicate.And(m => m.TRANS_ID.Equals(ViewModel.Id));
                }
                var resultList = _dbContext.EFWMS_TRANSDETAIL.Where(predicate).ToList();
                return Json(resultList);
            }
            catch (Exception ex)
            {
                return Json(new { exMsg = $"{ex.Message}\r\n{ex.StackTrace}", tag = a });
            }
        }

        /// <summary>
        /// 出库工单添加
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
                TransId = trans_Id;
               //如果TRANS_ID为空，则判断为添加工单信息
               if (string.IsNullOrEmpty(TransModel.TRANS_ID))
               {
                   TransModel.TRANS_NO = TransModel.TRANS_NO == "" ? trans_Id : TransModel.TRANS_NO;
                   TransModel.WAREHOUSE_ID = _appSettings.WareHouseId;
                   TransModel.DATE_TRANS = _dbValue.GetDbTime();
                   TransModel.DATE_CREATE = _dbValue.GetDbTime();
                   TransModel.CREATER_ID = User.Identity.Name;
                   TransModel.CREATER_NAME = User.Claims.ToList()[1].Value;
                   TransModel.TRANS_ID = trans_Id;
                   TransModel.TRANS_TYPE = "OutTrans";
                   TransModel.INOUT_FLAG = "Out";
                   TransModel.STATUS = "New";
                   _dbContext.EFWMS_TRANS.Add(TransModel);
                   foreach (var item in TransDetailList)
                   {
                       item.TRANS_ID = trans_Id;
                       item.WAREHOUSE_ID = _appSettings.WareHouseId;
                       item.BATCH_NO = "N";
                       _dbContext.EFWMS_TRANSDETAIL.Add(item);
                   }

               }
               _dbContext.SaveChanges();
                return Json(new ReturnMessage(true, trans_Id));
            }
            catch (Exception ex)
            {
                return Json(new ReturnMessage(false, ex.Message));
            }

        }


        /// <summary>
        /// 出库工单编辑
        /// </summary>
        /// <param name="viewModel">The view model.</param>
        /// <returns>IActionResult.</returns>
        [HttpPost]
        public override IActionResult Edit(ViewModel viewModel)
        {
            string Message = string.Empty;
            EFWMS_TRANS TransModel = JsonConvert.DeserializeObject<EFWMS_TRANS>(viewModel.JsonModel1);
            IList<EFWMS_TRANSDETAIL> TransDetailList = JsonConvert.DeserializeObject<List<EFWMS_TRANSDETAIL>>(viewModel.JsonModel2);

            try
            {
                using (var tran = _dbContext.Database.BeginTransaction())
                {
                    if (viewModel.Status == "New" && !string.IsNullOrEmpty(TransModel.TRANS_ID))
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
                        _dbContext.SaveChanges();

                        Message = "出库工单编辑成功!";

                    }

                    else
                    {
                        Message = "工单确认或结束,无法编辑！";
                    }
                }
                return Json(new ReturnMessage(true, Message));
            }
            catch (Exception ex)
            {
                return Json(new ReturnMessage(false, ex.Message));
            }
        }

        /// <summary>
        /// 出库工单删除
        /// </summary>
        /// <param name="model">The model.</param>
        /// <returns>IActionResult.</returns>
        [HttpPost]
        public override IActionResult Delete(ViewModel model)
        {
            ReturnMessage Message = new ReturnMessage();
            if (model.Status == "New")
            {
                Message = _transHelper.DeteteTrans(model.Id);
            }
            else
            {
                Message.isSuccess = false;
                Message.Messgaes = "工单已确认或结束,无法删除！";
            }
            return Json(Message);
        }

        /// <summary>
        /// 获取库存信息
        /// </summary>
        /// <param name="page">The page.</param>
        /// <param name="PageSize">Size of the page.</param>
        /// <param name="MaterialCode">The material code.</param>
        /// <returns>JsonResult.</returns>
        [HttpPost]
        public JsonResult GetStockMaterialData(int page = 1, int PageSize = 20, string MaterialCode = "")
        {
            if (string.IsNullOrEmpty(MaterialCode))
                MaterialCode = "";
            //if (string.IsNullOrEmpty(MaterialName))
            //    MaterialName = "";
            //if (string.IsNullOrEmpty(Batch_No))
            //    Batch_No = "";

            var dataList = (from cd in _dbContext.EFWMS_CONTAINERDETAIL
                              join cm in _dbContext.EFWMS_CONTAINER on cd.CONTAINER_ID equals cm.CONTAINER_ID
                              join loc in _dbContext.EFWMS_LOCATION on cm.LOCATION_ID equals loc.LOCATION_ID 
                              where cm.HAVEJOB == "N" && cd.QULITY_FLAG == "Normal" && cd.MATERIAL_CODE.Contains(MaterialCode) && cm.LOCATION_NO != "SortStock" && cm.LOCATION_ID != "CheckStock" && loc.USE_STATUS == "Normal"
                            //&& cd.MATERIAL_NAME.Contains(MaterialName) && cd.BATCH_NO.Contains(Batch_No)
                            group cd by new { cd.MATERIAL_ID} into g
                            join m in _dbContext.EFWMS_MATERIAL on g.Key.MATERIAL_ID equals m.MATERIAL_ID into md
                              from mdi in md.DefaultIfEmpty()
                              select new
                              {
                                  g.Key.MATERIAL_ID,
                                  Qty_StockCount = g.Sum(t => t.QTY_STOCK),
                                  Material = mdi
                              }).ToList();

            var TotalCount = dataList.Count();

            var List = (from cd in _dbContext.EFWMS_CONTAINERDETAIL
                        join cm in _dbContext.EFWMS_CONTAINER on cd.CONTAINER_ID equals cm.CONTAINER_ID
                        join loc in _dbContext.EFWMS_LOCATION on cm.LOCATION_ID equals loc.LOCATION_ID
                        where cm.HAVEJOB == "N" && cd.QULITY_FLAG == "Normal" && cd.MATERIAL_CODE.Contains(MaterialCode) && cm.LOCATION_NO != "SortStock" && cm.LOCATION_ID != "CheckStock" && loc.USE_STATUS == "Normal"
                        //&& cd.MATERIAL_NAME.Contains(MaterialName) && cd.BATCH_NO.Contains(Batch_No)
                        group cd by new { cd.MATERIAL_ID} into g
                        join m in _dbContext.EFWMS_MATERIAL on g.Key.MATERIAL_ID equals m.MATERIAL_ID into md
                        from mdi in md.DefaultIfEmpty()
                        select new
                        {
                            g.Key.MATERIAL_ID,
                            Qty_StockCount = g.Sum(t => t.QTY_STOCK),
                            Material = mdi
                        }).OrderByDescending(b => b.MATERIAL_ID).Skip((page - 1) * PageSize).Take(PageSize).ToList<dynamic>();

            QueryPageResult<dynamic> pageList = new QueryPageResult<dynamic> { List = List, PageSetting = new QueryPage(TotalCount, page,PageSize) };
            return Json(pageList);
        }

        /// <summary>
        /// 确认
        /// </summary>
        /// <param name="model">The model.</param>
        /// <returns>IActionResult.</returns>
        [HttpPost]
        public override IActionResult Affirm(ViewModel model)
        {
            return Json(_transHelper.UpdateTransState(model.Id, model.Status,User.Identity.Name));
        }

        /// <summary>
        /// 取消
        /// </summary>
        /// <param name="model">The model.</param>
        /// <returns>IActionResult.</returns>
        [HttpPost]
        public override IActionResult Cancel(ViewModel model)
        {
            return Json(_transHelper.UpdateTransState(model.Id, model.Status, User.Identity.Name));
        }

        /// <summary>
        /// 完成
        /// </summary>
        /// <param name="model">The model.</param>
        /// <returns>IActionResult.</returns>
        [HttpPost]
        public override IActionResult Finish(ViewModel model)
        {
            return Json(_transHelper.UpdateTransState(model.Id, model.Status, User.Identity.Name));
        }

        /// <summary>
        /// 通过lpn查询物料信息
        /// </summary>
        /// <param name="lpn">The LPN.</param>
        /// <returns>JsonResult.</returns>
        [HttpPost]
        public JsonResult GetLpnMatData(string lpn)
        {
            var LpnMat = (from con in _dbContext.EFWMS_CONTAINER
                          join dcon in _dbContext.EFWMS_CONTAINERDETAIL
                          on con.CONTAINER_ID equals dcon.CONTAINER_ID
                          where con.RELATE_NO.Equals(lpn)
                          select new
                          {
                              dcon.MATERIAL_ID,
                              dcon.MATERIAL_CODE,
                              dcon.MATERIAL_NAME,
                              dcon.SPECIFICATION,
                              dcon.BATCH_NO,
                              dcon.QTY_STOCK,
                              QTY_TRANS = dcon.QTY_STOCK,
                              QTY_LOCK = "",
                              QTY_CHOOSE = "",
                          }).ToList();

            return Json(LpnMat);
        }

        /// <summary>
        /// 获取系统确认单据的任务数
        /// </summary>
        /// <returns>JsonResult.</returns>
        [HttpPost]
        public JsonResult GetAffirTransNum()
        {
            bool flag = true;

            var TransList = _dbContext.EFWMS_TRANS.Where(m => m.BUSSINESS_ID.Equals("InventoryOut") && m.STATUS.Equals("Affirm")).ToList();

            if (TransList.Count() > 0)
            {
                flag = false;
            }
            else
            {
                flag = true;
            }
            return Json(flag);
        }
    }
}