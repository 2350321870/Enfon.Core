// ***********************************************************************
// Assembly         : Enfon_Web
// Author           : 顾勤超
// Created          : 05-27-2019
//
// Last Modified By : 顾勤超
// Last Modified On : 01-08-2019
// ***********************************************************************
// <copyright file="RptStockOutController.cs" company="Enfon_Web">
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
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using NPOI.HSSF.Util;
using NPOI.SS.UserModel;
using NPOI.XWPF.UserModel;
using OfficeOpenXml;

namespace Enfon_Web.Controllers
{
    /// <summary>
    /// Class RptStockOutController.
    /// </summary>
    /// <seealso cref="Enfon_Web.ReportController{Enfon_Web.Models.ViewModel}" />
    public class RptStockOutController : ReportController<ViewModel>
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
        /// Initializes a new instance of the <see cref="RptStockOutController"/> class.
        /// </summary>
        /// <param name="dbContext">The database context.</param>
        /// <param name="hostingEnvironment">The hosting environment.</param>
        /// <param name="userData">The user data.</param>
        public RptStockOutController(DBEntities dbContext, IHostingEnvironment hostingEnvironment, UserData userData, IDBHelper dbHelper)
        {
            _dbContext = dbContext;
            _hostingEnvironment = hostingEnvironment;
            _userData = userData;
            m_DBHelper = dbHelper;
        }

        /// <summary>
        /// 出库统计
        /// </summary>
        /// <returns>Task&lt;IActionResult&gt;.</returns>
        public override async Task<IActionResult> Index()
        {
            return View();
        }

        /// <summary>
        /// 出库详细信息
        /// </summary>
        /// <returns>IActionResult.</returns>
        public IActionResult IndexDetail()
        {
            return View();
        }


        /// <summary>
        /// 出库查询
        /// </summary>
        /// <param name="viewModel">The view model.</param>
        /// <returns>JsonResult.</returns>
        [HttpPost]
        public override JsonResult Query(ViewModel viewModel)
        {
            try
            {
                //var ctnrRelation = _dbContext.EFWMS_CONTAINERRELATION.Where(m => (m.BUSSINESS_ID == "CarryOut" || m.BUSSINESS_ID == "InventoryOut" || m.BUSSINESS_ID == "ReplenishmentOut") && m.DATE_CREATE <= viewModel.EndDate.AddDays(1)).ToList();

                ////var transList1 = _dbContext.EFWMS_TRANS.Where(m => m.BUSSINESS_ID == "CarryOut" || m.BUSSINESS_ID == "InventoryOut" || m.BUSSINESS_ID == "ReplenishmentOut").ToList();
                //var transList = (from t in _dbContext.EFWMS_TRANS.Where(m => (m.BUSSINESS_ID == "CarryOut" || m.BUSSINESS_ID == "InventoryOut" || m.BUSSINESS_ID == "ReplenishmentOut") && m.DATE_FINISH >= viewModel.StartDate.AddDays(-1) && m.DATE_FINISH <= viewModel.EndDate.AddDays(1) && (m.STATUS.Equals("TransOver") || m.STATUS.Equals("Over")))
                //                 join td in _dbContext.EFWMS_TRANSDETAIL.Where(m=>m.MATERIAL_CODE != "21") on t.TRANS_ID equals td.TRANS_ID
                //                 join m in _dbContext.EFWMS_MATERIAL on td.MATERIAL_ID equals m.MATERIAL_ID
                //                 select new
                //                 {
                //                     t.TRANS_ID,
                //                     t.TRANS_NO,
                //                     td.MATERIAL_CODE,
                //                     td.MATERIAL_NAME,
                //                     td.MATERIAL_ID,
                //                     PlanOutNum = td.QTYSTAT_TRANS,
                //                     OutStockNum = td.QTY_ACTUALITY,
                //                     OutStockCount = ctnrRelation.Where(n => n.TRANS_NO.Equals(t.TRANS_NO) && n.MATERIAL_CODE.Equals(m.MATERIAL_CODE)).Count()
                //                 }).ToList();

                //var matStockList = new List<StockReport>();
                //Int32 containerSumCount = 0;
                //foreach (var item in transList)
                //{
                //    containerSumCount += item.OutStockCount;
                //    var selectedItem = matStockList.FirstOrDefault(m => m.MATERIAL_CODE.Equals(item.MATERIAL_CODE));
                //    if (selectedItem != null)
                //    {
                //        selectedItem.QTY_ACTUALITY += Convert.ToInt32(item.OutStockNum);
                //        selectedItem.QTY_TRAYCOUNT += item.OutStockCount;
                //        selectedItem.QTY_OUTFREQUENCY += 1;
                //        continue;
                //    }
                //    var ms = new StockReport()
                //    {
                //        MATERIAL_ID = item.MATERIAL_ID,
                //        MATERIAL_CODE = item.MATERIAL_CODE,
                //        MATERIAL_NAME = item.MATERIAL_NAME,
                //        QTY_ACTUALITY = Convert.ToInt32(item.OutStockNum),
                //        QTY_TRAYCOUNT = item.OutStockCount,
                //    };
                //    matStockList.Add(ms);
                //}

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
                WHERE t.BUSSINESS_ID IN ('CarryOut', 'InventoryOut', 'ReplenishmentOut') AND t.STATUS IN ('TransOver', 'Over')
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
                var carryTask = _dbContext.EFWMS_CARRYTASK.Where(t => t.END_TIME >= viewModel.StartDate.AddDays(-1) && t.END_TIME <= viewModel.EndDate.AddDays(1)).ToList();//&&t.STATUS.Equals("TransOver")
                var List = (from t in _dbContext.EFWMS_TRANS.Where(m =>(m.BUSSINESS_ID == "CarryOut" || m.BUSSINESS_ID == "InventoryOut" || m.BUSSINESS_ID == "ReplenishmentOut") && m.DATE_FINISH >= viewModel.StartDate.AddDays(-1) && m.DATE_FINISH <= viewModel.EndDate.AddDays(1) && (m.STATUS.Equals("TransOver") || m.STATUS.Equals("Over")))
                            join c in _dbContext.EFWMS_TRANSDETAIL.Where(m => m.MATERIAL_CODE != "21" && m.MATERIAL_CODE.Equals(viewModel.Id)) on t.TRANS_ID equals c.TRANS_ID
                            join ma in _dbContext.EFWMS_MATERIAL on c.MATERIAL_ID equals ma.MATERIAL_ID
                            select new
                            {
                                t.TRANS_NO,
                                c.QTY_TRANS,
                                ma.MATERIAL_CODE,
                                c.QTY_LOCK,
                                c.QTY_ACTUALITY,
                                QTY_TRAYCOUNT = carryTask.Where(t => t.BILL_NO.Equals(c.TRANS_ID)).Count(),
                                t.DATE_FINISH,
                            }).OrderByDescending(m => m.DATE_FINISH).ToList();
                return Json(List);
            }
            catch (Exception)
            {
                throw;
            }

        }

        /// <summary>
        /// 导出数据
        /// </summary>
        /// <param name="viewModel">The view model.</param>
        /// <returns>FileResult.</returns>
        public override FileResult Export(ViewModel viewModel)
        {
            //创建Excel文件的对象
            NPOI.HSSF.UserModel.HSSFWorkbook workbook = new NPOI.HSSF.UserModel.HSSFWorkbook();
            //添加一个sheet
            ISheet sheet1 = workbook.CreateSheet("Sheet1");
            
            //设置表格样式
            ICellStyle style = workbook.CreateCellStyle();//创建样式对象
            IFont font = workbook.CreateFont(); //创建一个字体样式对象
            style.Alignment = HorizontalAlignment.Center;
            font.FontName = "黑体"; //和excel里面的字体对应
            font.FontHeightInPoints = 14;//字体大小

            //font.Boldweight = short.MaxValue;//字体加粗

            style.SetFont(font); //将字体样式赋给样式对象
            //style.FillPattern = FillPattern.SolidForeground;
            //style.FillBackgroundColor = HSSFColor.Red.Index;

            sheet1.SetColumnWidth(0, 20 * 256);
            sheet1.SetColumnWidth(1, 20 * 256);
            sheet1.SetColumnWidth(2, 20 * 256);
            sheet1.SetColumnWidth(3, 20 * 256);
            sheet1.SetColumnWidth(4, 20 * 256);

        
            IRow row1 = sheet1.CreateRow(0);
            //给sheet1添加第一行的头部标题
            row1.CreateCell(0).SetCellValue("物料编码");
            row1.CreateCell(1).SetCellValue("物料名称");
            row1.CreateCell(2).SetCellValue("生产批次");
            row1.CreateCell(3).SetCellValue("物料数量");
            row1.CreateCell(4).SetCellValue("栈板数量");

            row1.GetCell(0).CellStyle = style;
            row1.GetCell(1).CellStyle = style;
            row1.GetCell(2).CellStyle = style;
            row1.GetCell(3).CellStyle = style;
            row1.GetCell(4).CellStyle = style;

            List<StockReport> fullList = QueryData(viewModel.Id, viewModel.StartDate, viewModel.EndDate);
            int i = 1;
            foreach (dynamic item in fullList)
            {
                IRow rowtemp = sheet1.CreateRow(i);
                rowtemp.CreateCell(0).SetCellValue(item.MATERIAL_CODE);
                rowtemp.CreateCell(1).SetCellValue(item.MATERIAL_NAME);
                rowtemp.CreateCell(2).SetCellValue(string.Empty);
                rowtemp.CreateCell(3).SetCellValue(item.QTY_ACTUALITY);
                rowtemp.CreateCell(4).SetCellValue(item.QTY_TRAYCOUNT);
                i++;
            }
            
            // 写入到客户端 
            MemoryStream ms = new MemoryStream();
            workbook.Write(ms);
            ms.Seek(0, SeekOrigin.Begin);
            return File(ms, "application/vnd.ms-excel", "出库数据导出.xls");
        }
    }
}