// ***********************************************************************
// Assembly         : Enfon_Web
// Author           : 顾勤超
// Created          : 05-27-2019
//
// Last Modified By : 顾勤超
// Last Modified On : 03-16-2019
// ***********************************************************************
// <copyright file="RptOnLineInventController.cs" company="Enfon_Web">
//     Copyright (c) 上海音锋机器人股份有限公司. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Enfon.EntityDataModel;
using Enfon.General.SysHelper;
using Enfon_Web.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Newtonsoft.Json;
using OfficeOpenXml;

namespace Enfon_Web.Controllers
{
    /// <summary>
    /// Class RptOnLineInventController.
    /// </summary>
    /// <seealso cref="Enfon_Web.ReportController{Enfon_Web.Models.ViewModel}" />
    public class RptOnLineInventController : ReportController<ViewModel>
    {
       
        private DBEntities _dbContext;
        private IHostingEnvironment _hostingEnvironment;
        private IParamHelper _paramHelper;

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="dbContext">数据库上下文。</param>
        /// <param name="hostingEnvironment"></param>
        /// <param name="paramHelper">参数管理接口。</param>
        public RptOnLineInventController(DBEntities dbContext, IHostingEnvironment hostingEnvironment, IParamHelper paramHelper)
        {
            _dbContext = dbContext;
            _hostingEnvironment = hostingEnvironment;
            _paramHelper = paramHelper;
        }

        /// <summary>
        /// 在线库存界面
        /// </summary>
        /// <returns>Task&lt;IActionResult&gt;.</returns>

        public override async  Task<IActionResult> Index()
        {
            ViewData["CtnrTypeList"] = _paramHelper.GetSysParams("VesselType");
            return View();
        }

        /// <summary>
        /// 在线库存异常。
        /// </summary>
        /// <returns>Task&lt;IActionResult&gt;.</returns>
        public async Task<IActionResult> AboormalIndex()
        {
            return View();
        }


        /// <summary>
        /// 查询界面
        /// </summary>
        /// <param name="viewModel">The view model.</param>
        /// <returns>JsonResult.</returns>
        public override JsonResult Query(ViewModel viewModel)
        {

            EFWMS_CONTAINER CtnrModel = new EFWMS_CONTAINER();
            if (string.IsNullOrEmpty(viewModel.Id))
            {
                viewModel.Id = "";
            }
            if (!string.IsNullOrEmpty(viewModel.JsonModel1))
            {
                CtnrModel = JsonConvert.DeserializeObject<EFWMS_CONTAINER>(viewModel.JsonModel1);
            }
            if (string.IsNullOrEmpty(CtnrModel.RELATE_NO))
            {
                CtnrModel.RELATE_NO = "";
            }
            if (string.IsNullOrEmpty(CtnrModel.CONTAINER_NO))
            {
                CtnrModel.CONTAINER_NO = "";
            }
            if (string.IsNullOrEmpty(CtnrModel.CONTAINER_TYPE))
            {
                CtnrModel.CONTAINER_TYPE = "";
            }
            if (string.IsNullOrEmpty(CtnrModel.LOCATION_NO))
            {
                CtnrModel.LOCATION_NO = "";
            }
            var OnLineInventData = (from cn in _dbContext.EFWMS_CONTAINER.Where(m => m.RELATE_NO.Contains(CtnrModel.RELATE_NO) && m.SORT != 0 && m.LOCATION_NO.Contains(CtnrModel.LOCATION_NO) && m.CONTAINER_NO.Contains(CtnrModel.CONTAINER_NO) && m.CONTAINER_TYPE.Contains(CtnrModel.CONTAINER_TYPE))
                                    join cnd in _dbContext.EFWMS_CONTAINERDETAIL.Where(m => m.MATERIAL_CODE.Contains(viewModel.Id)) on cn.CONTAINER_ID equals cnd.CONTAINER_ID
                                    //join mat in _dbContext.EFWMS_MATERIAL.Where(m=>m.MATERIAL_CODE.Contains(viewModel.Id)) on cnd.MATERIAL_CODE equals mat.MATERIAL_CODE
                                    join unit in _dbContext.EFWMS_UNIT on cnd.UNIT_ID equals unit.UNIT_ID
                                    join parm in _dbContext.SYS_PARAMS.Where(m=>m.SYS_ID.Equals("124")) on cn.HAVEJOB equals parm.PARAM_CODE
                                    join param2 in _dbContext.SYS_PARAMS.Where(m => m.SYS_ID.Equals("111")) on cn.CONTAINER_TYPE equals param2.PARAM_CODE

                                    select new
                                    {
                                        cnd.MATERIAL_ID,
                                        cnd.MATERIAL_CODE,
                                        cnd.MATERIAL_NAME,
                                        CONTAINER_TYPE = param2.PARAM_NAME,
                                        cn.CONTAINER_NO,
                                        cn.RELATE_NO,
                                        cn.LOCATION_NO,
                                        cnd.BATCH_NO,
                                        cnd.QTY_STOCK,
                                        unit.UNITE_NAME,
                                        cnd.QTY_CHOOSE,
                                        HAVEJOB = parm.PARAM_NAME,
                                        cn.DATE_CREATE,
                                        cn.DATE_IN,
                                        cn.DATE_FINISH,
                                        cn.SORT
                                    }).OrderBy(m=>m.LOCATION_NO).ThenBy(m=>m.SORT).ToList();

            var TotalCount = OnLineInventData.Count();


            var PationData = OnLineInventData.Skip((viewModel.Page - 1) * viewModel.PageSize).Take(viewModel.PageSize).ToList<dynamic>();

            TaskPageResult<dynamic> pageList = new TaskPageResult<dynamic> { List = PationData, PageSetting = new QueryPage(TotalCount, viewModel.Page, viewModel.PageSize) };

            return Json(pageList);
        }

        /// <summary>
        /// 导出界面
        /// </summary>
        /// <param name="viewModel">The view model.</param>
        /// <returns>FileResult.</returns>

        public override FileResult Export(ViewModel viewModel)
        {
            try {
                EFWMS_CONTAINER CtnrModel = new EFWMS_CONTAINER();
                if (string.IsNullOrEmpty(viewModel.Id))
                {
                    viewModel.Id = "";
                }
                if (!string.IsNullOrEmpty(viewModel.JsonModel1))
                {
                    CtnrModel = JsonConvert.DeserializeObject<EFWMS_CONTAINER>(viewModel.JsonModel1);
                }
                if (string.IsNullOrEmpty(CtnrModel.RELATE_NO))
                {
                    CtnrModel.RELATE_NO = "";
                }
                if (string.IsNullOrEmpty(CtnrModel.CONTAINER_TYPE))
                {
                    CtnrModel.CONTAINER_TYPE = "";
                }
                if (string.IsNullOrEmpty(CtnrModel.LOCATION_NO))
                {
                    CtnrModel.LOCATION_NO = "";
                }
                var OnLineInventData = (from cn in _dbContext.EFWMS_CONTAINER.Where(m => m.RELATE_NO.Contains(CtnrModel.RELATE_NO) && m.SORT != 0 && m.LOCATION_NO.Contains(CtnrModel.LOCATION_NO) && m.CONTAINER_TYPE.Contains(CtnrModel.CONTAINER_TYPE))
                                        join cnd in _dbContext.EFWMS_CONTAINERDETAIL.Where(m => m.MATERIAL_CODE.Contains(viewModel.Id)) on cn.CONTAINER_ID equals cnd.CONTAINER_ID
                                        //join mat in _dbContext.EFWMS_MATERIAL.Where(m=>m.MATERIAL_CODE.Contains(viewModel.Id)) on cnd.MATERIAL_CODE equals mat.MATERIAL_CODE
                                        join unit in _dbContext.EFWMS_UNIT on cnd.UNIT_ID equals unit.UNIT_ID
                                        join parm in _dbContext.SYS_PARAMS.Where(m => m.SYS_ID.Equals("124")) on cn.HAVEJOB equals parm.PARAM_CODE
                                        join param2 in _dbContext.SYS_PARAMS.Where(m=>m.SYS_ID.Equals("111")) on cn.CONTAINER_TYPE equals param2.PARAM_CODE
                                        select new
                                        {
                                            cnd.MATERIAL_ID,
                                            cnd.MATERIAL_CODE,
                                            cnd.MATERIAL_NAME,
                                            cn.CONTAINER_NO,
                                            CONTAINER_TYPE = param2.PARAM_NAME,
                                            cn.RELATE_NO,
                                            cn.LOCATION_NO,
                                            cnd.BATCH_NO,
                                            cnd.QTY_STOCK,
                                            unit.UNITE_NAME,
                                            cnd.QTY_CHOOSE,
                                            HAVEJOB = parm.PARAM_NAME,
                                            cn.DATE_CREATE,
                                            cn.DATE_IN,
                                            cn.DATE_FINISH,
                                            cn.SORT
                                        }).OrderBy(m => m.LOCATION_NO).ThenBy(m => m.SORT).ToList();

                string sWebRootFolder = _hostingEnvironment.WebRootPath;
                string sFileName = "在线库存_"+$"{Guid.NewGuid()}.xlsx";
                FileInfo file = new FileInfo(Path.Combine(sWebRootFolder, sFileName));
                using (ExcelPackage package = new ExcelPackage(file))
                {
                    // 添加worksheet
                    ExcelWorksheet worksheet = package.Workbook.Worksheets.Add("在线库存数据");
                    //添加头
                    worksheet.Cells[1, 1].Value = "物料编码";
                    worksheet.Cells[1, 2].Value = "物料名称";
                    worksheet.Cells[1, 3].Value = "托盘条码";
                    worksheet.Cells[1, 4].Value = "托盘类型";
                    worksheet.Cells[1, 5].Value = "LPN";
                    worksheet.Cells[1, 6].Value = "当前位置";
                    worksheet.Cells[1, 7].Value = "生产批次";
                    worksheet.Cells[1, 8].Value = "物料数量";
                    worksheet.Cells[1, 9].Value = "单位";
                    worksheet.Cells[1, 10].Value = "拣选数量";
                    worksheet.Cells[1, 11].Value = "是否工作";
                    worksheet.Cells[1, 12].Value = "创建时间";
                    worksheet.Cells[1, 13].Value = "入库时间";
                    worksheet.Cells[1, 14].Value = "完成时间";
                    worksheet.Cells[1, 15].Value = "所在深度";
                    int i = 2;
                    foreach (dynamic item in OnLineInventData)
                    {
                        worksheet.Cells[i, 1].Value = item.MATERIAL_CODE;
                        worksheet.Cells[i, 2].Value = item.MATERIAL_NAME;
                        worksheet.Cells[i, 3].Value = item.CONTAINER_NO;
                        worksheet.Cells[i, 4].Value = item.CONTAINER_TYPE;
                        worksheet.Cells[i, 5].Value = item.RELATE_NO;
                        worksheet.Cells[i, 6].Value = item.LOCATION_NO;
                        worksheet.Cells[i, 7].Value = item.BATCH_NO;
                        worksheet.Cells[i, 8].Value = item.QTY_STOCK;
                        worksheet.Cells[i, 9].Value = item.UNITE_NAME;
                        worksheet.Cells[i, 10].Value = item.QTY_CHOOSE;
                        worksheet.Cells[i, 11].Value = item.HAVEJOB;
                        worksheet.Cells[i, 12].Value = item.DATE_CREATE.ToString("yyyy-MM-dd HH:mm:ss");
                        worksheet.Cells[i, 13].Value = item.DATE_IN.ToString("yyyy-MM-dd HH:mm:ss");
                        worksheet.Cells[i, 14].Value = item.DATE_FINISH.ToString("yyyy-MM-dd HH:mm:ss");
                        worksheet.Cells[i, 15].Value = item.SORT;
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

        /// <summary>
        /// 获取库存异常信息。
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public JsonResult GetAboormalData()
        {
            List<Abnormal> abnormals = new List<Abnormal>();
            string[] chargeStation = new string[] { "309801", "209802", "309802", "209801" };
            //获取位置列表。
            var locations = (from loc in this._dbContext.EFWMS_LOCATION
                                            where loc.LOCATION_TYPE != "Equipment" && !chargeStation.Contains(loc.LOCATION_NO)
                                            select loc).ToList();
            //获取任务列表。
            var taskInfons = (from r in this._dbContext.EFWMS_CARRYTASK
                                             where r.STATUS != "Over" && r.STATUS != "Cancel" && r.STATUS != "Abort"
                                             select r).ToList();

            foreach (var item in locations)
            {
                //当前货道的入库任务。
                var currentInTaskInfos = taskInfons.Where(m=>m.DESTINATION == item.LOCATION_NO).ToList();

                //当前货道的出库信息。
                var currentOutTaskInfos = taskInfons.Where(m => m.SOURCE == item.LOCATION_NO).ToList();

                //判断货位状态为禁入，且没有正在执行的出库任务的，视为异常。
                if (item.USE_STATUS == "NoIn" && currentOutTaskInfos.Count() == 0)
                {
                    abnormals.Add(new Abnormal() { AbnormalModule = "货位异常", AbnormalCode = item.LOCATION_NO, AbnormalMessage = "货位异常禁入。" });
                }

                //判断货位状态为禁入，且没有正在执行的出库任务的，视为异常。
                if (item.USE_STATUS == "NoOut" && currentInTaskInfos.Count() == 0)
                {
                    abnormals.Add(new Abnormal() { AbnormalModule = "货位异常", AbnormalCode = item.LOCATION_NO, AbnormalMessage = "货位异常禁出。" });
                }

                //判断货位使用状态为正常，但是已入库量和已用容量不相同，视为异常。
                if (item.USE_STATUS == "Normal" && item.QTY_USED != item.QTY_INUSED)
                {
                    abnormals.Add(new Abnormal() { AbnormalModule = "货位异常", AbnormalCode = item.LOCATION_NO, AbnormalMessage = "已入库量和已用容量不相同。" });
                }

                //判断同一货道是否有相同深度的物料信息。
                var containers = this._dbContext.EFWMS_CONTAINER.Where(m => m.LOCATION_NO == item.LOCATION_NO).ToList();
                if (containers.Count() > 0)
                {
                    var containerIndexs = containers.Select(m => m.SORT).ToList() ;
                    if (containerIndexs.Distinct().Count() != containerIndexs.Count())
                    {
                        abnormals.Add(new Abnormal() { AbnormalModule = "托盘深度异常", AbnormalCode = item.LOCATION_NO, AbnormalMessage = "货道存在相同深度托盘。" });
                    }
                }
                if (item.USE_STATUS == "Normal" && item.QTY_USED != containers.Count())
                {
                    abnormals.Add(new Abnormal() { AbnormalModule = "货位异常", AbnormalCode = item.LOCATION_NO, AbnormalMessage = "已用容量不等于库存量。" });
                }
            }

            return Json(abnormals);
        }
    }
}