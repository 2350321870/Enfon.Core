// ***********************************************************************
// Assembly         : Enfon_Web
// Author           : 顾勤超
// Created          : 05-27-2019
//
// Last Modified By : 顾勤超
// Last Modified On : 04-08-2019
// ***********************************************************************
// <copyright file="RptStockStatsController.cs" company="Enfon_Web">
//     Copyright (c) 上海音锋机器人股份有限公司. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Enfon.Common;
using Enfon.EntityDataModel;
using Enfon_Web.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using OfficeOpenXml;

namespace Enfon_Web.Controllers
{
    /// <summary>
    /// Class RptStockStatsController.
    /// </summary>
    /// <seealso cref="Enfon_Web.ReportController{Enfon_Web.Models.ViewModel}" />
    public class RptStockStatsController : ReportController<ViewModel>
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
        /// Initializes a new instance of the <see cref="RptStockStatsController"/> class.
        /// </summary>
        /// <param name="dbContext">The database context.</param>
        /// <param name="hostingEnvironment">The hosting environment.</param>
        public RptStockStatsController(DBEntities dbContext, IHostingEnvironment hostingEnvironment)
        {
            _dbContext = dbContext;
            _hostingEnvironment = hostingEnvironment;
        }

        /// <summary>
        /// 库存统计主页面
        /// </summary>
        /// <returns>Task&lt;IActionResult&gt;.</returns>
        public override async Task<IActionResult> Index()
        {
            return View();
        }


        /// <summary>
        /// 库存统计查询
        /// </summary>
        /// <param name="viewModel">The view model.</param>
        /// <returns>JsonResult.</returns>
        [HttpPost]
        public override JsonResult Query(ViewModel viewModel)
        {

            //var CtnrRelate = _dbContext.EFWMS_CONTAINERRELATION.Where(m => m.BUSSINESS_ID.Equals("CarryIn") || m.BUSSINESS_ID.Equals("CarryOut")).ToList();

            EFWMS_CONTAINERDETAIL CtnrDetaillModel = new EFWMS_CONTAINERDETAIL();
            if (!string.IsNullOrEmpty(viewModel.JsonModel1))
            {
                CtnrDetaillModel = JsonConvert.DeserializeObject<EFWMS_CONTAINERDETAIL>(viewModel.JsonModel1);
            }
            try
            {
                if (string.IsNullOrEmpty(CtnrDetaillModel.MATERIAL_CODE))
                    CtnrDetaillModel.MATERIAL_CODE = "";
                if (string.IsNullOrEmpty(CtnrDetaillModel.MATERIAL_NAME))
                    CtnrDetaillModel.MATERIAL_NAME = "";
                //mssql 使用:CHARINDEX mysql使用:instr
                var totalCount = _dbContext.EFWMS_CONTAINERDETAIL.FromSql($"select t.MATERIAL_ID from EFWMS_CONTAINERDETAIL t left join EFWMS_CONTAINER c on t.CONTAINER_ID = c.CONTAINER_ID where t.QULITY_FLAG='Normal' and c.HAVEJOB = 'N' and ((instr({CtnrDetaillModel.MATERIAL_CODE}, t.MATERIAL_NAME) > 0) OR ({CtnrDetaillModel.MATERIAL_NAME} ='')) and ((instr({CtnrDetaillModel.MATERIAL_CODE}, t.MATERIAL_CODE) > 0) OR ({CtnrDetaillModel.MATERIAL_CODE} ='')) GROUP BY t.MATERIAL_ID,t.BATCH_NO").Count();
                var List = (from cd in _dbContext.EFWMS_CONTAINERDETAIL
                            join cm in _dbContext.EFWMS_CONTAINER on cd.CONTAINER_ID equals cm.CONTAINER_ID
                            where cm.HAVEJOB == "N" && cd.QULITY_FLAG == "Normal" && cd.MATERIAL_CODE.Contains(CtnrDetaillModel.MATERIAL_CODE) && cd.MATERIAL_NAME.Contains(CtnrDetaillModel.MATERIAL_NAME)
                            group cd by new { cd.MATERIAL_ID, cd.BATCH_NO } into g
                            join m in _dbContext.EFWMS_MATERIAL on g.Key.MATERIAL_ID equals m.MATERIAL_ID into md
                            from mdi in md.DefaultIfEmpty()
                            select new
                            {
                                g.Key.MATERIAL_ID,
                                g.Key.BATCH_NO,
                                mdi.MATERIAL_CODE,
                                mdi.MATERIAL_NAME,
                                QTY_STOCK = g.Sum(n => n.QTY_STOCK),
                                QTY_USEBLE = g.Where(c => c.MATERIAL_CODE.Equals(mdi.MATERIAL_CODE)).Count()
                                //CUMULAT_CARRYIN = CtnrRelate.Where(c => c.MATERIAL_CODE.Equals(mdi.MATERIAL_CODE) && c.BUSSINESS_ID.Equals("CarryIn")).Sum(n => n.QTY_STOCK),
                                //CUMULAT_CARRYOUT = CtnrRelate.Where(c => c.MATERIAL_CODE.Equals(mdi.MATERIAL_CODE) && c.BUSSINESS_ID.Equals("CarryOut")).Sum(n => n.QTY_CHOOSE)
                            });
                int trayCount = 0;
                foreach (var item in List)
                {
                    trayCount += item.QTY_USEBLE;
                }
                var tmpPageList= List.OrderByDescending(b => b.MATERIAL_ID).Skip((viewModel.Page - 1) * viewModel.PageSize).Take(viewModel.PageSize).ToList<dynamic>();
                QueryPageResult<dynamic> pageList = new QueryPageResult<dynamic> { List = tmpPageList, PageSetting = new QueryPage(totalCount, viewModel.Page,viewModel.PageSize) {  SumCount=trayCount} };
                return Json(pageList);
            }
            catch (Exception ex)
            {
                return Json(new ReturnMessage(false, ex.Message));
            }
        }


        /// <summary>
        /// 库存统计导出
        /// </summary>
        /// <param name="viewModel">The view model.</param>
        /// <returns>FileResult.</returns>
        [HttpPost]
        public override FileResult Export(ViewModel viewModel)
        {
            EFWMS_CONTAINERDETAIL CtnrDetaillModel = new EFWMS_CONTAINERDETAIL();
            if (!string.IsNullOrEmpty(viewModel.JsonModel1))
            {
                CtnrDetaillModel = JsonConvert.DeserializeObject<EFWMS_CONTAINERDETAIL>(viewModel.JsonModel1);
            }
            try
            {
                if (string.IsNullOrEmpty(CtnrDetaillModel.MATERIAL_CODE))
                    CtnrDetaillModel.MATERIAL_CODE = "";
                if (string.IsNullOrEmpty(CtnrDetaillModel.MATERIAL_NAME))
                    CtnrDetaillModel.MATERIAL_NAME = "";
                //mssql 使用:CHARINDEX mysql使用:instr

                var CtnrRelate = _dbContext.EFWMS_CONTAINERRELATION.Where(m=>m.BUSSINESS_ID.Equals("CarryIn") || m.BUSSINESS_ID.Equals("CarryOut")).ToList();
                var List = (from cd in _dbContext.EFWMS_CONTAINERDETAIL
                            join cm in _dbContext.EFWMS_CONTAINER on cd.CONTAINER_ID equals cm.CONTAINER_ID
                            where cm.HAVEJOB == "N" && cd.QULITY_FLAG == "Normal" && cd.MATERIAL_CODE.Contains(CtnrDetaillModel.MATERIAL_CODE) && cd.MATERIAL_NAME.Contains(CtnrDetaillModel.MATERIAL_NAME)
                            group cd by new { cd.MATERIAL_ID, cd.BATCH_NO } into g
                            join m in _dbContext.EFWMS_MATERIAL on g.Key.MATERIAL_ID equals m.MATERIAL_ID into md
                            from mdi in md.DefaultIfEmpty()
                            select new
                            {
                                g.Key.MATERIAL_ID,
                                g.Key.BATCH_NO,
                                mdi.MATERIAL_CODE,
                                mdi.MATERIAL_NAME,
                                QTY_STOCK = g.Sum(n => n.QTY_STOCK),
                                QTY_USEBLE = g.Where(c => c.MATERIAL_CODE.Equals(mdi.MATERIAL_CODE)).Count(),
                                //CUMULAT_CARRYIN = CtnrRelate.Where(c=>c.MATERIAL_CODE.Equals(mdi.MATERIAL_CODE) && c.TRANS_TYPE.Equals("CarryIn")).Sum(n=>n.QTY_STOCK),
                                //CUMULAT_CARRYOUT = CtnrRelate.Where(c=>c.MATERIAL_CODE.Equals(mdi.MATERIAL_CODE) && c.TRANS_TYPE.Equals("OutTrans")).Sum(n=>n.QTY_CHOOSE)
                            });

                string sWebRootFolder = _hostingEnvironment.WebRootPath;
                string sFileName = $"{Guid.NewGuid()}.xlsx";
                FileInfo file = new FileInfo(Path.Combine(sWebRootFolder, sFileName));
                using (ExcelPackage package = new ExcelPackage(file))
                {
                    // 添加worksheet
                    ExcelWorksheet worksheet = package.Workbook.Worksheets.Add("库存物料统计");
                    //添加头
                    worksheet.Cells[1, 1].Value = "物料编码";
                    worksheet.Cells[1, 2].Value = "物料名称";
                    worksheet.Cells[1, 3].Value = "生产批次";
                    worksheet.Cells[1, 4].Value = "物料数量";
                    worksheet.Cells[1, 5].Value = "栈板数量";

                    int i = 2;
                    foreach (dynamic item in List)
                    {
                        worksheet.Cells[i, 1].Value = item.MATERIAL_CODE;
                        worksheet.Cells[i, 2].Value = item.MATERIAL_NAME;
                        worksheet.Cells[i, 3].Value = item.BATCH_NO;
                        worksheet.Cells[i, 4].Value = item.QTY_STOCK;
                        worksheet.Cells[i, 5].Value = item.QTY_USEBLE;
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