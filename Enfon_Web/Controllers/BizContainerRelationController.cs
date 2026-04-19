// ***********************************************************************
// Assembly         : Enfon_Web
// Author           : 顾勤超
// Created          : 05-27-2019
//
// Last Modified By : 顾勤超
// Last Modified On : 06-04-2019
// ***********************************************************************
// <copyright file="BizContainerRelationController.cs" company="Enfon_Web">
//     Copyright (c) 上海音锋机器人股份有限公司. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************
using Enfon.Common;
using Enfon.EntityDataModel;
using Enfon.General.SysHelper;
using Enfon.Wms.General.SysHelper;
using Enfon_Web.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using OfficeOpenXml;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace Enfon_Web.Controllers
{
    /// <summary>
    /// 表示容器映射关系追述控制器实现
    /// </summary>
    /// <seealso cref="Enfon_Web.BaseController{Enfon_Web.Models.ViewModel}" />
    public class BizContainerRelationController : BaseController<ViewModel>
    {
        /// <summary>
        /// The database context
        /// </summary>
        private DBEntities _dbContext;
        /// <summary>
        /// The hosting environment
        /// </summary>
        private IHostingEnvironment _hostingEnvironment;
        /// <summary>
        /// The user data
        /// </summary>
        private UserData _userData;
        /// <summary>
        /// The parameter helper
        /// </summary>
        private IParamHelper _paramHelper;

        /// <summary>
        /// Initializes a new instance of the <see cref="BizContainerRelationController"/> class.
        /// </summary>
        /// <param name="dbContext">The database context.</param>
        /// <param name="hostingEnvironment">The hosting environment.</param>
        /// <param name="userData">The user data.</param>
        /// <param name="paramHelper">The parameter helper.</param>
        public BizContainerRelationController(DBEntities dbContext, IHostingEnvironment hostingEnvironment, UserData userData,IParamHelper paramHelper)
        {
            _dbContext = dbContext;
            _hostingEnvironment = hostingEnvironment;
            _userData = userData;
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
        /// 入库工单主界面
        /// </summary>
        /// <returns>Task&lt;IActionResult&gt;.</returns>
        public override async Task<IActionResult> Index()
        {
            var Bussiness = _paramHelper.GetBussinessParams("");
            ViewBag.BussinessData = Bussiness;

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
        /// 入库查询
        /// </summary>
        /// <param name="viewModel">The view model.</param>
        /// <returns>IActionResult.</returns>
        [HttpPost]
        public override IActionResult Query(ViewModel viewModel)
        {
            var condition = new EFWMS_CONTAINERRELATION();
            Expression<Func<EFWMS_CONTAINERRELATION, bool>> predicate = ExpressionHelper.True<EFWMS_CONTAINERRELATION>();
            if (!string.IsNullOrEmpty(viewModel.JsonModel1))
            {
                condition = JsonConvert.DeserializeObject<EFWMS_CONTAINERRELATION>(viewModel.JsonModel1);
            }
            //按托盘编码查询
            if (!string.IsNullOrEmpty(condition.CONTAINER_NO))
            {
                predicate = predicate.And(m => m.CONTAINER_NO.Contains(condition.CONTAINER_NO));
            }
            //按LPN查询
            if (!string.IsNullOrEmpty(condition.RELATE_NO))
            {
                predicate = predicate.And(m => m.RELATE_NO.Contains(condition.RELATE_NO));
            }
            //按物料查询
            if (!string.IsNullOrEmpty(condition.MATERIAL_CODE))
            {
                predicate = predicate.And(m => m.MATERIAL_CODE.Contains(condition.MATERIAL_CODE));
            }
            if (condition.TASKNUM != 0)
            {
                predicate = predicate.And(m => m.TASKNUM.Equals(condition.TASKNUM));
            }
            if (!string.IsNullOrEmpty(condition.BUSSINESS_ID))
            {
                predicate = predicate.And(m => m.BUSSINESS_ID.Equals(condition.BUSSINESS_ID));
            }
            if (!string.IsNullOrEmpty(condition.SOURCE))
            {
                predicate = predicate.And(m => m.SOURCE.Contains(condition.SOURCE));
            }
            if (!string.IsNullOrEmpty(condition.DESTINATION))
            {
                predicate = predicate.And(m => m.DESTINATION.Contains(condition.DESTINATION));
            }

            predicate = predicate.And(m => m.BEGIN_TIME >= viewModel.StartDate);
            predicate = predicate.And(m => m.END_TIME <= viewModel.EndDate);
            try
            {
                var relations = (from cr in _dbContext.EFWMS_CONTAINERRELATION.Where(predicate) select cr).ToList();
                var tempPageList = relations.OrderByDescending(cr => cr.END_TIME).Skip((viewModel.Page - 1) * viewModel.PageSize).Take(viewModel.PageSize).ToList<dynamic>();
                TaskPageResult<dynamic> pageList = new TaskPageResult<dynamic> { List = tempPageList, PageSetting = new QueryPage(relations.Count(), viewModel.Page, viewModel.PageSize) { SumCount = relations.Count() } };
                return Json(pageList);
            }
            catch (Exception)
            {
                return Json("");
            }
        }

        /// <summary>
        /// 库存统计导出
        /// </summary>
        /// <param name="viewModel">The view model.</param>
        /// <returns>FileResult.</returns>
        [HttpPost]
        public FileResult Export(ViewModel viewModel)
        {
            var condition = new EFWMS_CONTAINERRELATION();
            Expression<Func<EFWMS_CONTAINERRELATION, bool>> predicate = ExpressionHelper.True<EFWMS_CONTAINERRELATION>();
            if (!string.IsNullOrEmpty(viewModel.JsonModel1))
            {
                condition = JsonConvert.DeserializeObject<EFWMS_CONTAINERRELATION>(viewModel.JsonModel1);
            }
            //按托盘编码查询
            if (!string.IsNullOrEmpty(condition.CONTAINER_NO))
            {
                predicate = predicate.And(m => m.CONTAINER_NO.Contains(condition.CONTAINER_NO));
            }
            //按LPN查询
            if (!string.IsNullOrEmpty(condition.RELATE_NO))
            {
                predicate = predicate.And(m => m.RELATE_NO.Contains(condition.RELATE_NO));
            }
            //按物料查询
            if (!string.IsNullOrEmpty(condition.MATERIAL_CODE))
            {
                predicate = predicate.And(m => m.MATERIAL_CODE.Contains(condition.MATERIAL_CODE));
            }
            if (condition.TASKNUM != 0)
            {
                predicate = predicate.And(m => m.TASKNUM.Equals(condition.TASKNUM));
            }
            if (!string.IsNullOrEmpty(condition.BUSSINESS_ID))
            {
                predicate = predicate.And(m => m.BUSSINESS_ID.Equals(condition.BUSSINESS_ID));
            }
            if (!string.IsNullOrEmpty(condition.SOURCE))
            {
                predicate = predicate.And(m => m.SOURCE.Contains(condition.SOURCE));
            }
            if (!string.IsNullOrEmpty(condition.DESTINATION))
            {
                predicate = predicate.And(m => m.DESTINATION.Contains(condition.DESTINATION));
            }
            predicate = predicate.And(m => m.BEGIN_TIME >= viewModel.StartDate);
            predicate = predicate.And(m => m.END_TIME <= viewModel.EndDate);

            try
            {
                var relations = (from cr in _dbContext.EFWMS_CONTAINERRELATION.Where(predicate)
                                 select new
                                 {
                                     cr.WAREHOUSE_ID,
                                     cr.CONTAINER_NO,
                                     cr.RELATE_NO,
                                     cr.SOURCE_NO,
                                     cr.DESTINATION_NO,
                                     cr.DEPT_ID,
                                     cr.DATE_CREATE,
                                     cr.DATE_RECORD,
                                     cr.QULITY_FLAG,
                                     cr.MATERIAL_CODE,
                                     cr.MATERIAL_NAME,
                                     cr.BATCH_NO,
                                     cr.QTY_STOCK,
                                     cr.QTY_CHOOSE,
                                     cr.TASKNUM,
                                     cr.BEGIN_TIME,
                                     cr.END_TIME,
                                     cr.BUSSINESS_ID,
                                     cr.SOURCE,
                                     cr.DESTINATION,
                                     cr.REMARK
                                 }).ToList();

                string sWebRootFolder = _hostingEnvironment.WebRootPath;
                string sFileName = "容器追溯信息_" + Guid.NewGuid() +".xlsx";
                FileInfo file = new FileInfo(Path.Combine(sWebRootFolder, sFileName));
                using (ExcelPackage package = new ExcelPackage(file))
                {
                    // 添加worksheet
                    ExcelWorksheet worksheet = package.Workbook.Worksheets.Add("库存物料统计");
                    //添加头
                    worksheet.Cells[1, 1].Value = "仓库编号";
                    worksheet.Cells[1, 2].Value = "容器编号";
                    worksheet.Cells[1, 3].Value = "LPN";
                    worksheet.Cells[1, 4].Value = "源位置";
                    worksheet.Cells[1, 5].Value = "目标位置";
                    worksheet.Cells[1, 6].Value = "货道位置";
                    worksheet.Cells[1, 7].Value = "状态";
                    worksheet.Cells[1, 8].Value = "物料编码";
                    worksheet.Cells[1, 9].Value = "物料名称";
                    worksheet.Cells[1, 10].Value = "批次";
                    worksheet.Cells[1, 11].Value = "库存数量";
                    worksheet.Cells[1, 12].Value = "拣选数量";
                    worksheet.Cells[1, 13].Value = "开始时间";
                    worksheet.Cells[1, 14].Value = "结束时间";
                    worksheet.Cells[1, 15].Value = "业务代号";
                    worksheet.Cells[1, 16].Value = "源位置";
                    worksheet.Cells[1, 17].Value = "目标位置";
                    worksheet.Cells[1, 18].Value = "备注";


                    int i = 2;
                    foreach (dynamic item in relations)
                    {
                        worksheet.Cells[i, 1].Value = item.WAREHOUSE_ID;
                        worksheet.Cells[i, 2].Value = item.CONTAINER_NO;
                        worksheet.Cells[i, 3].Value = item.RELATE_NO;
                        worksheet.Cells[i, 4].Value = item.SOURCE_NO;
                        worksheet.Cells[i, 5].Value = item.DESTINATION_NO;
                        worksheet.Cells[i, 6].Value = item.DEPT_ID;
                        worksheet.Cells[i, 7].Value = item.DATE_CREATE;
                        worksheet.Cells[i, 8].Value = item.DATE_RECORD;
                        worksheet.Cells[i, 9].Value = item.QULITY_FLAG;
                        worksheet.Cells[i, 10].Value = item.MATERIAL_CODE;
                        worksheet.Cells[i, 11].Value = item.MATERIAL_NAME;
                        worksheet.Cells[i, 12].Value = item.BATCH_NO;
                        worksheet.Cells[i, 13].Value = item.QTY_STOCK;
                        worksheet.Cells[i, 14].Value = item.QTY_CHOOSE;
                        worksheet.Cells[i, 15].Value = item.TASKNUM;
                        worksheet.Cells[i, 16].Value = item.BEGIN_TIME;
                        worksheet.Cells[i, 17].Value = item.END_TIME;
                        worksheet.Cells[i, 18].Value = item.REMARK;
                        i++;
                    }
                    package.Save();
                }
                return File(sFileName, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet");

            }
            catch (Exception)
            {
                //Ajax调用读取不到二进制流，环城form的Submit调用
                return null;
            }
        }
    }
}
