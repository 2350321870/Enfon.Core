// ***********************************************************************
// Assembly         : Enfon_Web
// Author           : 顾勤超
// Created          : 05-27-2019
//
// Last Modified By : 顾勤超
// Last Modified On : 01-01-2019
// ***********************************************************************
// <copyright file="RptStockInController.cs" company="Enfon_Web">
//     Copyright (c) 上海音锋机器人股份有限公司. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Enfon.EntityDataModel;
using Enfon_Web.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using OfficeOpenXml;

namespace Enfon_Web.Controllers
{
    /// <summary>
    /// Class RptStockInController.
    /// </summary>
    /// <seealso cref="Enfon_Web.ReportController{Enfon_Web.Models.ViewModel}" />
    public class RptStockInController : ReportController<ViewModel>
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

        private IDBHelper m_DBHelper;

        /// <summary>
        /// Initializes a new instance of the <see cref="RptStockInController"/> class.
        /// </summary>
        /// <param name="dbContext">The database context.</param>
        /// <param name="hostingEnvironment">The hosting environment.</param>
        /// <param name="userData">The user data.</param>
        public RptStockInController(DBEntities dbContext, IHostingEnvironment hostingEnvironment, UserData userData, IDBHelper dbHelper)
        {
            _dbContext = dbContext;
            _hostingEnvironment = hostingEnvironment;
            _userData = userData;
            m_DBHelper = dbHelper;
        }

        /// <summary>
        /// 入库界面
        /// </summary>
        /// <returns>Task&lt;IActionResult&gt;.</returns>
        public override async Task<IActionResult> Index()
        {
            return View();
        }

        /// <summary>
        /// 入库查询
        /// </summary>
        /// <param name="viewModel">The view model.</param>
        /// <returns>JsonResult.</returns>
        [HttpPost]
        public override JsonResult Query(ViewModel viewModel)
        {
            try
            {
                List<StockReport> fullList = QueryData(viewModel.Id, viewModel.StartDate, viewModel.EndDate);
                int sumCount = fullList.Sum(m => m.QTY_TRAYCOUNT);
                List<StockReport> pageList = fullList.Skip((viewModel.Page - 1) * viewModel.PageSize).Take(viewModel.PageSize).ToList();
                QueryPageResult<StockReport> result = new QueryPageResult<StockReport>
                {
                    List = pageList,
                    PageSetting = new QueryPage(fullList.Count, viewModel.Page, viewModel.PageSize) { SumCount = sumCount }
                };

                return Json(result);
            }
            catch (Exception ex)
            {
                return Json(new StockReport { MATERIAL_CODE = ex.Message, MATERIAL_NAME = ex.StackTrace });
            }
        }

        private List<StockReport> QueryData(string materialCode, DateTime from, DateTime to)
        {
            string andCode = string.IsNullOrEmpty(materialCode) ? string.Empty : $"AND m.MATERIAL_CODE LIKE '%{materialCode}%'";
            string sql = $@"SELECT m.MATERIAL_ID, m.MATERIAL_CODE, m.MATERIAL_NAME,
                SUM(td.QTY_ACTUALITY) AS QTY_ACTUALITY, COUNT(LINE_NUMBER) AS QTY_TRAYCOUNT
                FROM EFWMS_TRANS AS t
                JOIN EFWMS_TRANSDETAIL AS td ON td.TRANS_ID = t.TRANS_ID
                JOIN EFWMS_MATERIAL AS m ON m.MATERIAL_ID = td.MATERIAL_ID
                WHERE t.INOUT_FLAG = 'In' AND t.STATUS IN ('TransOver', 'Over')
                AND t.DATE_FINISH BETWEEN '{from:yyyy-MM-dd HH:mm:ss}' AND '{to:yyyy-MM-dd HH:mm:ss}' {andCode}
                GROUP BY m.MATERIAL_ID, m.MATERIAL_CODE, m.MATERIAL_NAME
                ORDER BY m.MATERIAL_ID;";
            DataTable data = m_DBHelper.ExecuteDataTable(sql);
            List<StockReport> list = new List<StockReport>();
            foreach (DataRow row in data.Rows) list.Add(StockReport.FromDataRow(row));
            return list;
        }

        /// <summary>
        /// 查询出库详细信息。
        /// </summary>
        /// <param name="viewModel">The view model.</param>
        /// <returns>JsonResult.</returns>
        [HttpPost]
        public JsonResult QueryDetail(ViewModel viewModel)
        {
            string MaterCode = string.Empty;
            if (string.IsNullOrEmpty(viewModel.Id))
            {
                viewModel.Id = "";
            }
            try
            {
                var carryTask = _dbContext.EFWMS_CARRYTASK.Where(t => t.DIRECTION.Equals("In")).ToList();//&&t.STATUS.Equals("TransOver")
                var List = (from t in _dbContext.EFWMS_TRANSDETAIL
                            join c in _dbContext.EFWMS_TRANS on t.TRANS_ID equals c.TRANS_ID
                            where t.MATERIAL_CODE.Contains(viewModel.Id) && c.INOUT_FLAG.Equals("In") && (c.STATUS.Equals("TransOver") || c.STATUS.Equals("Over"))
                            && c.DATE_FINISH >= DateTime.Parse(viewModel.StartDate.ToString("yyyy-MM-dd HH:mm")) && c.DATE_FINISH < DateTime.Parse(viewModel.EndDate.ToString("yyyy-MM-dd HH:mm"))
                            join m in _dbContext.EFWMS_MATERIAL on t.MATERIAL_ID equals m.MATERIAL_ID
                            where m.MATERIAL_CODE != "21"
                            select new
                            {
                                c.TRANS_NO,
                                t.QTY_TRANS,
                                t.MATERIAL_CODE,
                                t.QTY_LOCK,
                                t.QTY_ACTUALITY,
                                QTY_TRAYCOUNT = carryTask.Where(t => t.BILL_NO.Equals(c.TRANS_ID)).Count(),
                                c.DATE_FINISH,
                            }).OrderByDescending(m => m.DATE_FINISH).ToList();
                return Json(List);
            }
            catch (Exception)
            {
                throw;
            }

        }

        /// <summary>
        /// 入库导出
        /// </summary>
        /// <param name="viewModel">The view model.</param>
        /// <returns>FileResult.</returns>
        [HttpPost]
        public override FileResult Export(ViewModel viewModel)
        {
            try
            {
                List<StockReport> fullList = QueryData(viewModel.Id, viewModel.StartDate, viewModel.EndDate);
                string sWebRootFolder = _hostingEnvironment.WebRootPath;
                string sFileName = $"{Guid.NewGuid()}【入库统计】.xlsx";
                FileInfo file = new FileInfo(Path.Combine(sWebRootFolder, sFileName));
                using (ExcelPackage package = new ExcelPackage(file))
                {
                    // 添加worksheet
                    ExcelWorksheet worksheet = package.Workbook.Worksheets.Add("入库统计");
                    //添加头
                    worksheet.Cells[1, 1].Value = "物料编码";
                    worksheet.Cells[1, 2].Value = "物料名称";
                    worksheet.Cells[1, 3].Value = "生产批次";
                    worksheet.Cells[1, 4].Value = "物料数量";
                    worksheet.Cells[1, 5].Value = "栈板数量";

                    int i = 2;
                    foreach (StockReport item in fullList)
                    {
                        worksheet.Cells[i, 1].Value = item.MATERIAL_CODE;
                        worksheet.Cells[i, 2].Value = item.MATERIAL_NAME;
                        worksheet.Cells[i, 3].Value = string.Empty;
                        worksheet.Cells[i, 4].Value = item.QTY_ACTUALITY;
                        worksheet.Cells[i, 5].Value = item.QTY_TRAYCOUNT;
                        i++;
                    }
                    package.Save();
                }
                return File(sFileName, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet");
            }
            catch
            {
                return null;
            }
        }
    }
}