// ***********************************************************************
// Assembly         : Enfon_Web
// Author           : 顾勤超
// Created          : 10-15-2019
//
// Last Modified By : 顾勤超
// Last Modified On : 10-15-2019
// ***********************************************************************
// <copyright file="RptInventoryController.cs" company="Enfon_Web">
//     Copyright (c) 上海音锋机器人股份有限公司. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;
using Enfon.Common;
using Enfon.EntityDataModel;
using Enfon.General.SysHelper;
using Enfon.Wms.General.SysHelper;
using Enfon_Web.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Newtonsoft.Json;
using OfficeOpenXml;

namespace Enfon_Web.Controllers
{
    /// <summary>
    /// 盘点统计控制器。
    /// </summary>
    /// <seealso cref="Enfon_Web.ReportController{Enfon_Web.Models.ViewModel}" />
    public class RptInventoryController : ReportController<ViewModel>
    {

        private DBEntities _dbContext;
        private IDbValue _dbValue;
        private IHostingEnvironment _hostingEnvironment;


        /// <summary>
        /// 构造函数。
        /// </summary>
        public RptInventoryController(DBEntities dbContext, IDbValue dbValue, IHostingEnvironment hostingEnvironment)
        {
            this._dbContext = dbContext;
            this._dbValue = dbValue;
            this._hostingEnvironment = hostingEnvironment;
        }


        /// <summary>
        /// 首页。
        /// </summary>
        /// <returns>Task&lt;IActionResult&gt;.</returns>
        public override async Task<IActionResult> Index()
        {
            return View();
        }

        /// <summary>
        /// 查询方法。
        /// </summary>
        /// <param name="viewModel">交互viewModel.</param>
        /// <returns>返回Json数据。</returns>
        public override JsonResult Query(ViewModel viewModel)
        {
            viewModel.PageSize = 30;
            Expression<Func<EFWMS_CARRYTASK, bool>> predicate = ExpressionHelper.True<EFWMS_CARRYTASK>();
            Expression<Func<EFWMS_CONTAINER, bool>> cpredicate = ExpressionHelper.True<EFWMS_CONTAINER>();


            EFWMS_CARRYTASK taskModel = new EFWMS_CARRYTASK();

            predicate = predicate.And(m => m.BUSSINESS_ID.Equals("InventoryOut"));
            predicate = predicate.And(m => m.STATUS.Equals("Over"));


            if (!string.IsNullOrEmpty(viewModel.JsonModel1))
            {
                taskModel = JsonConvert.DeserializeObject<EFWMS_CARRYTASK>(viewModel.JsonModel1);
            }
            
            if (!string.IsNullOrEmpty(taskModel.WCSDEST))
            {
                predicate = predicate.And(m => m.WCSDEST.Equals(taskModel.WCSDEST));
            }
            
            predicate = predicate.And(m => m.CREATE_TIME >= viewModel.StartDate && m.CREATE_TIME <= viewModel.EndDate);

            var taskInfo = _dbContext.EFWMS_CARRYTASK.Where(predicate);

            var taskList = (from task in _dbContext.EFWMS_CARRYTASK.Where(predicate)
                            join ctnr in _dbContext.EFWMS_CONTAINER.Where(m=>m.CONTAINER_TYPE != "21") on task.CONTAINER_NUM equals ctnr.CONTAINER_NO
                            join ctnrd in _dbContext.EFWMS_CONTAINERDETAIL on ctnr.CONTAINER_ID equals ctnrd.CONTAINER_ID
                            select new
                           {
                               task.TASKNUM,
                               ctnr.RELATE_NO,
                               ctnr.CONTAINER_NO,
                               ctnrd.MATERIAL_CODE,
                               ctnrd.BATCH_NO,
                               ctnrd.UNIT_ID,
                               ctnrd.QTY_STOCK,
                               task.CREATE_USER,
                               task.CREATE_TIME,
                               task.WCSDEST,
                               task.FROM_WCSPOINT,
                               task.TO_WCSPOINT,
                               task.REMARK
                           }).ToList();

            if (!string.IsNullOrEmpty(taskModel.CONTAINER_NUM))
            {
                taskList = taskList.Where(m => m.RELATE_NO.Contains(taskModel.CONTAINER_NUM)).ToList();
            }
            int TotalCount = taskList.Count();
            var ReqList = taskList.OrderByDescending(b => b.CREATE_TIME).Skip((viewModel.Page - 1) * viewModel.PageSize).Take(viewModel.PageSize).ToList<dynamic>();

            QueryPageResult<dynamic> pageList = new QueryPageResult<dynamic> { List = ReqList, PageSetting = new QueryPage(TotalCount, viewModel.Page, viewModel.PageSize) };
            return Json(pageList);
        }

        /// <summary>
        /// 确认盘点结果。
        /// </summary>
        /// <param name="viewModel"></param>
        /// <returns></returns>
        [HttpPost]
        public JsonResult Affirm(ViewModel viewModel)
        {
            try
            {
                List<string> taskIdList = viewModel.Id.Split(',').ToList();
                var taskInfo = _dbContext.EFWMS_CARRYTASK.Where(m => taskIdList.Contains(m.TASKNUM.ToString())).ToList(); ;

                foreach (var item in taskInfo)
                {
                    item.FROM_WCSPOINT = _dbValue.GetDbTime().ToString();
                    item.TO_WCSPOINT = User.Claims.ToList()[1].Value;
                    item.WCSDEST = viewModel.Status;
                    item.REMARK = viewModel.JsonModel1;
                }

                _dbContext.SaveChanges();
                return Json(new ReturnMessage(true, "信息保存成功！"));
            }
            catch (Exception ex)
            {
                return Json(new ReturnMessage(true,"信息保存失败！"));
            }
        }

        /// <summary>
        /// 导出方法。
        /// </summary>
        /// <param name="viewModel">The view model.</param>
        /// <returns>FileResult.</returns>
        /// <exception cref="NotImplementedException"></exception>
        public override FileResult Export(ViewModel viewModel)
        {
            Expression<Func<EFWMS_CARRYTASK, bool>> predicate = ExpressionHelper.True<EFWMS_CARRYTASK>();
            Expression<Func<EFWMS_CONTAINER, bool>> cpredicate = ExpressionHelper.True<EFWMS_CONTAINER>();
            
            EFWMS_CARRYTASK taskModel = new EFWMS_CARRYTASK();

            predicate = predicate.And(m => m.BUSSINESS_ID.Equals("InventoryOut"));
            predicate = predicate.And(m => m.STATUS.Equals("Over"));


            if (!string.IsNullOrEmpty(viewModel.JsonModel1))
            {
                taskModel = JsonConvert.DeserializeObject<EFWMS_CARRYTASK>(viewModel.JsonModel1);
            }

            if (!string.IsNullOrEmpty(taskModel.WCSDEST))
            {
                predicate = predicate.And(m => m.WCSDEST.Equals(taskModel.WCSDEST));
            }

            predicate = predicate.And(m => m.CREATE_TIME >= viewModel.StartDate && m.CREATE_TIME <= viewModel.EndDate);

            var taskInfo = _dbContext.EFWMS_CARRYTASK.Where(predicate);

            var taskList = (from task in _dbContext.EFWMS_CARRYTASK.Where(predicate)
                            join ctnr in _dbContext.EFWMS_CONTAINER.Where(m => m.CONTAINER_TYPE != "21") on task.CONTAINER_NUM equals ctnr.CONTAINER_NO
                            join ctnrd in _dbContext.EFWMS_CONTAINERDETAIL on ctnr.CONTAINER_ID equals ctnrd.CONTAINER_ID
                            select new
                            {
                                task.TASKNUM,
                                ctnr.RELATE_NO,
                                ctnr.CONTAINER_NO,
                                ctnrd.MATERIAL_CODE,
                                ctnrd.BATCH_NO,
                                ctnrd.UNIT_ID,
                                ctnrd.QTY_STOCK,
                                task.CREATE_USER,
                                task.CREATE_TIME,
                                task.WCSDEST,
                                task.FROM_WCSPOINT,
                                task.TO_WCSPOINT,
                                task.REMARK
                            }).ToList();

            if (!string.IsNullOrEmpty(taskModel.CONTAINER_NUM))
            {
                taskList = taskList.Where(m => m.RELATE_NO.Contains(taskModel.CONTAINER_NUM)).ToList();
            }
            taskList = taskList.OrderByDescending(b => b.CREATE_TIME).ToList();

            string sWebRootFolder = _hostingEnvironment.WebRootPath;
            string sFileName = $"{Guid.NewGuid()}.xlsx";
            FileInfo file = new FileInfo(Path.Combine(sWebRootFolder, sFileName));

            using (ExcelPackage package = new ExcelPackage(file))
            {
                // 添加worksheet
                ExcelWorksheet worksheet = package.Workbook.Worksheets.Add("盘点历史记录表");
                //添加头
                worksheet.Cells[1, 1].Value = "LPN";
                worksheet.Cells[1, 2].Value = "托盘号";
                worksheet.Cells[1, 3].Value = "物料编码";
                worksheet.Cells[1, 4].Value = "单位";
                worksheet.Cells[1, 5].Value = "数量";
                worksheet.Cells[1, 6].Value = "盘点发起点";
                worksheet.Cells[1, 7].Value = "盘点时间";
                worksheet.Cells[1, 8].Value = "确认人";
                worksheet.Cells[1, 9].Value = "确认时间";
                worksheet.Cells[1, 10].Value = "盘点结果";
                worksheet.Cells[1, 11].Value = "备注";

                int i = 2;
                foreach (var item in taskList)
                {
                    worksheet.Cells[i, 1].Value = item.RELATE_NO;
                    worksheet.Cells[i, 2].Value = item.CONTAINER_NO;
                    worksheet.Cells[i, 3].Value = item.MATERIAL_CODE;
                    worksheet.Cells[i, 4].Value = item.UNIT_ID;
                    worksheet.Cells[i, 5].Value = item.QTY_STOCK;
                    worksheet.Cells[i, 6].Value = item.CREATE_USER;
                    worksheet.Cells[i, 7].Value = item.CREATE_TIME.ToString();
                    worksheet.Cells[i, 8].Value = item.TO_WCSPOINT;
                    worksheet.Cells[i, 9].Value = item.FROM_WCSPOINT;
                    worksheet.Cells[i, 10].Value = item.WCSDEST;
                    worksheet.Cells[i, 11].Value = item.REMARK;
                    i++;
                }
                package.Save();
            }
            return File(sFileName, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet");

        }
    }
}