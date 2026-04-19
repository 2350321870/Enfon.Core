// ***********************************************************************
// Assembly         : Enfon_Web
// Author           : 顾勤超
// Created          : 05-27-2019
//
// Last Modified By : 顾勤超
// Last Modified On : 06-26-2019
// ***********************************************************************
// <copyright file="BizCtnrController.cs" company="Enfon_Web">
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
using Enfon.Wms.Bussiness.Helper;
using Enfon.Wms.General.SysHelper;
using Enfon_Web.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;

namespace Enfon_Web.Controllers
{
    /// <summary>
    /// Class BizCtnrController.
    /// </summary>
    /// <seealso cref="Enfon_Web.BaseController{Enfon_Web.Models.ViewModel}" />
    public class BizCtnrController : BaseController<ViewModel>
    {
        private DBEntities _dbContext;
        private IDbValue _dbValue;
        private ILocTypeHelper _locTypeHelper;
        private UserData _userData;
        private IParamHelper _paramHelper;
        private IContainerHelper _containerHelper;

        /// <summary>
        /// 构造函数（初始化对象）
        /// </summary>
        /// <param name="dbContext">The database context.</param>
        /// <param name="paramHelper">The parameter helper.</param>
        /// <param name="dbValue">The database value.</param>
        /// <param name="locTypeHelper">The loc type helper.</param>
        /// <param name="userData">The user data.</param>
        public BizCtnrController(DBEntities dbContext, IParamHelper paramHelper, IDbValue dbValue, ILocTypeHelper locTypeHelper,IContainerHelper containerHelper, UserData userData)
        {
            _dbContext = dbContext;
            _dbValue = dbValue;
            _locTypeHelper = locTypeHelper;
            _userData = userData;
            _paramHelper = paramHelper;
            _containerHelper = containerHelper;
        }

        /// <summary>
        /// 容器管理主界面
        /// </summary>
        /// <returns>Task&lt;IActionResult&gt;.</returns>
        public override async Task<IActionResult> Index()
        {
            //容器类型List
            var CtnrTypeList = _paramHelper.GetSysParams("VesselType");
            ViewBag.CtnrTypeList = CtnrTypeList;

            return View();
        }


        /// <summary>
        /// 容器管理详细界面
        /// </summary>
        /// <param name="Id">The identifier.</param>
        /// <returns>Task&lt;IActionResult&gt;.</returns>
        public override async Task<IActionResult> IndexDetail(string Id)
        {
            //Y/N/List
            IList<SelectListItem> YNList = new List<SelectListItem>();
            YNList.Add(new SelectListItem { Value = "Y", Text = "是" });
            YNList.Add(new SelectListItem { Value = "N", Text = "否" });
            ViewBag.YNList = YNList;

            //容器类型List
            ViewData["CtnrTypeList"] = new SelectList(_paramHelper.GetSysParams("VesselType"), "PARAM_CODE", "PARAM_NAME");

            //容器状态List
            ViewData["CtnrStateList"] = new SelectList(_paramHelper.GetSysParams("CntrState"), "PARAM_CODE", "PARAM_NAME");

            //是否有任务List
            ViewData["CtnrHaveJobList"] = new SelectList(_paramHelper.GetSysParams("HaveJob"), "PARAM_CODE", "PARAM_NAME");

            var CtnrData = _containerHelper.GetCtnrForId(Id);

            return View(CtnrData);
        }

        /// <summary>
        /// 容器信息查询
        /// </summary>
        /// <param name="viewModel">The view model.</param>
        /// <returns>IActionResult.</returns>
        [HttpPost]
        public override IActionResult Query(ViewModel viewModel)
        {
            int totalCount = 0;
            Expression<Func<EFWMS_CONTAINER, bool>> predicate = ExpressionHelper.True<EFWMS_CONTAINER>();
            EFWMS_CONTAINER ctnrModel = new EFWMS_CONTAINER();
            List<EFWMS_CONTAINER> ctnrList = new List<EFWMS_CONTAINER>();

            if (!string.IsNullOrEmpty(viewModel.JsonModel1))
            {
                ctnrModel = JsonConvert.DeserializeObject<EFWMS_CONTAINER>(viewModel.JsonModel1);
            }
            if (!string.IsNullOrEmpty(ctnrModel.CONTAINER_NO))
            {
                predicate = predicate.And(m => m.CONTAINER_NO.Contains(ctnrModel.CONTAINER_NO));
            }
            if (!string.IsNullOrEmpty(ctnrModel.RELATE_NO))
            {
                predicate = predicate.And(m => m.RELATE_NO.Contains(ctnrModel.RELATE_NO));
            }
            if (!string.IsNullOrEmpty(ctnrModel.LOCATION_ID))
            {
                predicate = predicate.And(m => m.LOCATION_ID.Contains(ctnrModel.LOCATION_ID));
            }
            if (!string.IsNullOrEmpty(ctnrModel.SOURCE_ID))
            {
                predicate = predicate.And(m => m.SOURCE_ID.Contains(ctnrModel.SOURCE_ID));
            }
            if (!string.IsNullOrEmpty(ctnrModel.DESTINATION_ID))
            {
                predicate = predicate.And(m => m.DESTINATION_ID.Contains(ctnrModel.DESTINATION_ID));
            }
            if (!string.IsNullOrEmpty(ctnrModel.CONTAINER_TYPE))
            {
                predicate = predicate.And(m => m.CONTAINER_TYPE.Contains(ctnrModel.CONTAINER_TYPE));
            }
            if (!string.IsNullOrEmpty(ctnrModel.HAVEJOB))
            {
                predicate = predicate.And(m => m.HAVEJOB.Equals(ctnrModel.HAVEJOB));
            }
            ctnrList = this._containerHelper.GetCtnrListForFunc(predicate);
            totalCount = ctnrList.Count();
            
            var pagetemplist = (from sys_param_class in _dbContext.SYS_PARAM_CLASS
                                where
                                sys_param_class.PARAM_CLASS.Contains("HaveJob") ||
                                sys_param_class.PARAM_CLASS.Contains("ValidState") ||
                                sys_param_class.PARAM_CLASS.Contains("CntrState") ||
                                sys_param_class.PARAM_CLASS.Contains("VesselType")
                                join
                                sys_params in _dbContext.SYS_PARAMS on sys_param_class.SYS_ID equals sys_params.SYS_ID into md
                                from mdi in md.DefaultIfEmpty()
                                select new
                                {
                                    PARAMES_CLASS = sys_param_class.CLASS_NAME,
                                    PARAMES_CODE = mdi.PARAM_CODE,
                                    PARAMES_NAME = mdi.PARAM_NAME,
                                }
                                     ).ToList<dynamic>();


            
            var pageDataList = (from t in _dbContext.EFWMS_CONTAINER.Where(predicate)
                                select t).OrderByDescending(b => b.DATE_CREATE).Skip((viewModel.Page - 1) * viewModel.PageSize).Take(viewModel.PageSize).ToList<dynamic>();


            foreach (var data in pageDataList)
            {
                foreach (var temp in pagetemplist)
                {
                    if (data.CONTAINER_TYPE == temp.PARAMES_CODE)
                    {
                        data.CONTAINER_TYPE = temp.PARAMES_NAME;
                    }

                    if (data.HAVEJOB == temp.PARAMES_CODE)
                    {
                        data.HAVEJOB = temp.PARAMES_NAME;
                    }

                    if (data.STATUS == temp.PARAMES_CODE)
                    {
                        data.STATUS = temp.PARAMES_NAME;
                    }

                    if (data.IFFULL == temp.PARAMES_CODE)
                    {
                        data.IFFULL = temp.PARAMES_NAME;
                    }
                }

            }

            TaskPageResult < dynamic > pageList = new TaskPageResult<dynamic> { List = pageDataList, PageSetting = new QueryPage(totalCount, viewModel.Page, viewModel.PageSize) };

            return Json(pageList);
        }

        /// <summary>
        /// 获取容器相信信息
        /// </summary>
        /// <param name="Id">The identifier.</param>
        /// <returns>JsonResult.</returns>
        [HttpPost]
        public JsonResult QueryDetail(string Id)
        {
            Expression<Func<EFWMS_CONTAINERDETAIL, bool>> predicate = ExpressionHelper.True<EFWMS_CONTAINERDETAIL>();
            int DoingCount = 10;
            int TotalCount = 10;
            DoingCount = TotalCount;

            int Page = 1;
            int PageSize = 20;

            if (!string.IsNullOrEmpty(Id))
            {
                predicate = predicate.And(m => m.CONTAINER_ID.Equals(Id));
                var pageDataList = (from ctnrd in _dbContext.EFWMS_CONTAINERDETAIL.Where(predicate)
                                    join unit1 in _dbContext.EFWMS_UNIT on ctnrd.UNIT_ID equals unit1.UNIT_ID
                                    join unit2 in _dbContext.EFWMS_UNIT on ctnrd.STATISTIC_UNIT equals unit2.UNIT_ID
                                    into md
                                    from mdi in md.DefaultIfEmpty()
                                    select new
                                    {
                                        ctnrd.MATERIAL_ID,
                                        ctnrd.MATERIAL_CODE,
                                        ctnrd.MATERIAL_NAME,
                                        ctnrd.SPECIFICATION,
                                        ctnrd.BATCH_NO,
                                        ctnrd.QTY_STOCK,
                                        ctnrd.QTY_CHOOSE,
                                        unit1.UNITE_NAME,
                                        STATISTIC_UNIT_NAME = mdi.UNITE_NAME,
                                        ctnrd.UNIT_ID,
                                        ctnrd.STATISTIC_UNIT,
                                        ctnrd.QULITY_FLAG,
                                        ctnrd.HAVEJOB,
                                        ctnrd.EXTEND3
                                    }).ToList<dynamic>();

                //).OrderBy(b => b.BATCH_NO).ToListAsync<dynamic>();

                QueryPageResult<dynamic> pageList = new QueryPageResult<dynamic> { List = pageDataList, PageSetting = new QueryPage(TotalCount, Page, PageSize) };
                return Json(pageList);

            }
            else
            {
                return Json("");
            }
        }

        /// <summary>
        /// 容器信息添加
        /// </summary>
        /// <param name="viewModel">The view model.</param>
        /// <returns>IActionResult.</returns>
        [HttpPost]
        public override IActionResult Add(ViewModel viewModel)
        {
            EFWMS_CONTAINER CtnrModel = JsonConvert.DeserializeObject<EFWMS_CONTAINER>(viewModel.JsonModel1);
            IList<EFWMS_CONTAINERDETAIL> CtnrDetailList = JsonConvert.DeserializeObject<List<EFWMS_CONTAINERDETAIL>>(viewModel.JsonModel2);
            try
            {
                string CntrId = "";
                _dbValue.GetUniqueID("ContainerID", out CntrId);
                //如果model.ctnrData.CONTAINER_ID 为空，则判断为添加容器信息
                if (string.IsNullOrEmpty(CtnrModel.CONTAINER_ID))
                {
                    CtnrModel.CONTAINER_ID = CntrId;
                    CtnrModel.CREATER_ID = User.Identity.Name;
                    CtnrModel.CREATER_NAME = User.Claims.ToList()[1].Value;
                    CtnrModel.DATE_CREATE = _dbValue.GetDbTime();
                    CtnrModel.DATE_FINISH = _dbValue.GetDbTime();
                    CtnrModel.DATE_CHANGED = _dbValue.GetDbTime();
                    CtnrModel.LOCATION_ID = CtnrModel.LOCATION_ID;
                    CtnrModel.LOCATION_NO = CtnrModel.LOCATION_ID;
                    CtnrModel.DESTINATION_ID = CtnrModel.DESTINATION_ID;
                    CtnrModel.DESTINATION_NO = CtnrModel.DESTINATION_ID;
                    CtnrModel.SOURCE_ID = CtnrModel.SOURCE_ID;
                    CtnrModel.SOURCE_NO = CtnrModel.SOURCE_ID;
                    CtnrModel.WAREHOUSE_ID = CtnrModel.WAREHOUSE_ID;
                    CtnrModel.DATE_IN = _dbValue.GetDbTime();
                    CtnrModel.DATE_START = _dbValue.GetDbTime();
                    CtnrModel.CHANGED_ID = User.Claims.ToList()[1].Value;
                    CtnrModel.DATE_CHANGED = _dbValue.GetDbTime();
                    CtnrModel.EXTEND2 = "New";
                    CtnrModel.EXTEND4 = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                    CtnrModel.STATUS = "Normal";

                    //添加容器信息
                    _dbContext.EFWMS_CONTAINER.Add(CtnrModel);

                    //添加容器详细信息
                    foreach (EFWMS_CONTAINERDETAIL item in CtnrDetailList)
                    {
                        item.CONTAINER_ID = CtnrModel.CONTAINER_ID;
                        item.HAVEJOB = "N";
                        item.DATE_CREATE = _dbValue.GetDbTime();
                        _dbContext.EFWMS_CONTAINERDETAIL.Add(item);
                    }

                }
                _dbContext.SaveChanges();
                return Json(new ReturnMessage(true, "容器信息保存成功！"));
            }

            catch (Exception ex)
            {
                return Json(new ReturnMessage(false, ex.Message));
            }

        }


        /// <summary>
        /// 容器信息编辑
        /// </summary>
        /// <param name="viewModel">The view model.</param>
        /// <returns>IActionResult.</returns>
        [HttpPost]
        public override IActionResult Edit(ViewModel viewModel)
        {
            EFWMS_CONTAINER CtnrModel = JsonConvert.DeserializeObject<EFWMS_CONTAINER>(viewModel.JsonModel1);
            IList<EFWMS_CONTAINERDETAIL> CtnrDetailList = JsonConvert.DeserializeObject<List<EFWMS_CONTAINERDETAIL>>(viewModel.JsonModel2);
            try
            {
                if (!string.IsNullOrEmpty(CtnrModel.CONTAINER_ID))
                {
                    EFWMS_CONTAINER DbEditCtnr = _dbContext.EFWMS_CONTAINER.Where(t => t.CONTAINER_ID == CtnrModel.CONTAINER_ID).FirstOrDefault();
                    DbEditCtnr.CONTAINER_NO = CtnrModel.CONTAINER_NO;
                    DbEditCtnr.CONTAINER_TYPE = CtnrModel.CONTAINER_TYPE;
                    DbEditCtnr.STATUS = CtnrModel.STATUS;
                    DbEditCtnr.LOCATION_ID = CtnrModel.LOCATION_ID;
                    DbEditCtnr.LOCATION_NO = CtnrModel.LOCATION_ID;
                    DbEditCtnr.DESTINATION_ID = CtnrModel.DESTINATION_ID;
                    DbEditCtnr.DESTINATION_NO = CtnrModel.DESTINATION_ID;
                    DbEditCtnr.SOURCE_ID = CtnrModel.SOURCE_ID;
                    DbEditCtnr.SOURCE_NO = CtnrModel.SOURCE_ID;
                    DbEditCtnr.HAVEJOB = CtnrModel.HAVEJOB;
                    DbEditCtnr.IFFULL = CtnrModel.IFFULL;
                    DbEditCtnr.DATE_CHANGED = _dbValue.GetDbTime();
                    DbEditCtnr.RELATE_NO = CtnrModel.RELATE_NO;
                    DbEditCtnr.SORT = CtnrModel.SORT;
                    DbEditCtnr.WAREHOUSE_ID = CtnrModel.WAREHOUSE_ID;
                    DbEditCtnr.CHANGED_ID = User.Claims.ToList()[1].Value;
                    DbEditCtnr.DATE_CHANGED = _dbValue.GetDbTime();

                    var DbCtnrDetail = _dbContext.EFWMS_CONTAINERDETAIL.Where(t => t.CONTAINER_ID.Equals(CtnrModel.CONTAINER_ID)).ToList();

                    //删除原有详细数据
                    foreach (EFWMS_CONTAINERDETAIL item in DbCtnrDetail)
                    {
                        _dbContext.EFWMS_CONTAINERDETAIL.Remove(item);
                    }
                    //添加目前编辑的详细数据
                    foreach (var item in CtnrDetailList)
                    {
                        item.DATE_CREATE = _dbValue.GetDbTime();
                        item.CONTAINER_ID = CtnrModel.CONTAINER_ID;
                        _dbContext.EFWMS_CONTAINERDETAIL.Add(item);
                    }
                }
                _dbContext.SaveChanges();
                return Json(new ReturnMessage(true, "容器信息保存成功！"));
            }

            catch (Exception ex)
            {
                return Json(new ReturnMessage(false, ex.Message));
            }

        }


        /// <summary>
        /// 容器信息删除
        /// </summary>
        /// <param name="viewModel">The view model.</param>
        /// <returns>IActionResult.</returns>
        [HttpPost]
        public override IActionResult Delete(ViewModel viewModel)
        {
            try
            {
                EFWMS_CONTAINER delCtnr = _dbContext.EFWMS_CONTAINER.Where(t => t.CONTAINER_ID == viewModel.Id).FirstOrDefault();
                _dbContext.EFWMS_CONTAINER.Remove(delCtnr);

                var delCtnrDetail = _dbContext.EFWMS_CONTAINERDETAIL.Where(t => t.CONTAINER_ID == viewModel.Id).ToList();

                foreach (EFWMS_CONTAINERDETAIL item in delCtnrDetail)
                {
                    _dbContext.EFWMS_CONTAINERDETAIL.Remove(item);
                }
                _dbContext.SaveChanges();
                return Json(new ReturnMessage(true, "容器信息删除成功！"));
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
                        join unit in _dbContext.EFWMS_UNIT on mat.UNIT_ID equals unit.UNIT_ID
                        join sunit in _dbContext.EFWMS_UNIT on mat.STATISTIC_UNIT equals sunit.UNIT_ID
                        where mat.MATERIAL_CODE.Contains(MaterialCode) && mat.MATERIAL_NAME.Contains(MaterialName)
                        select new
                        {
                            mat.MATERIAL_ID,
                            mat.MATERIAL_CODE,
                            mat.MATERIAL_NAME,
                            mat.SPECIFICATION,
                            mat.UNIT_ID,
                            mat.STATISTIC_UNIT,
                            mat.SUPPLIER_ID,
                            mat.TYPE_ID,
                            mat.WEIGHT,
                            mat.WEIGHT_STOCK,
                            mat.WIDTH,
                            mat.CREATER_ID,
                            mat.CREATER_NAME,
                            UNIT_NAME = unit.UNITE_NAME,
                            STATISTIC_UNIT_NAME = sunit.UNITE_NAME,
                        }
                              ).OrderByDescending(b => b.MATERIAL_ID).Skip((page - 1) * PageSize).Take(PageSize).ToList<dynamic>();

            QueryPageResult<dynamic> pageList = new QueryPageResult<dynamic> { List = List, PageSetting = new QueryPage(TotalCount, page,PageSize) };
            return Json(pageList);
        }


        ///// <summary>
        ///// 查看托盘是否重入
        ///// </summary>
        ///// <param name="CtnrCode"></param>
        ///// <returns></returns>
        /// <summary>
        /// CTNRs the dup check.
        /// </summary>
        /// <param name="mLPN">The m LPN.</param>
        /// <returns>JsonResult.</returns>
        public JsonResult CtnrDupCheck(string mLPN)
        {
            ReturnMessage Message = new ReturnMessage();
            var CtnrData = _dbContext.EFWMS_CONTAINER.Where(m => m.CONTAINER_ID.Equals(mLPN)).FirstOrDefault();
            if (CtnrData != null)
            {
                Message.isSuccess = false;
                Message.Messgaes = "仓库里已经存在该托盘数据,请核对后再存入！";
            }
            else
            {
                Message.isSuccess = true;
            }
            return Json(Message);
        }
    }
}