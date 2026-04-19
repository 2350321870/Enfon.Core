// ***********************************************************************
// Assembly         : Enfon_Web
// Author           : 顾勤超
// Created          : 05-27-2019
//
// Last Modified By : 顾勤超
// Last Modified On : 01-03-2019
// ***********************************************************************
// <copyright file="RptShiftStatsController.cs" company="Enfon_Web">
//     Copyright (c) 上海音锋机器人股份有限公司. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Enfon.EntityDataModel;
using Enfon.General.SysHelper;
using Enfon_Web.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;

namespace Enfon_Web.Controllers
{
    /// <summary>
    /// Class RptShiftStatsController.
    /// </summary>
    /// <seealso cref="Enfon_Web.ReportController{Enfon_Web.Models.ViewModel}" />
    public class RptShiftStatsController : ReportController<ViewModel>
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
        /// The parameter helper
        /// </summary>
        private IParamHelper _paramHelper;

        /// <summary>
        /// Initializes a new instance of the <see cref="RptShiftStatsController"/> class.
        /// </summary>
        /// <param name="dbContext">The database context.</param>
        /// <param name="hostingEnvironment">The hosting environment.</param>
        /// <param name="paramHelper">The parameter helper.</param>
        public RptShiftStatsController(DBEntities dbContext, IHostingEnvironment hostingEnvironment, IParamHelper paramHelper)
        {
            _dbContext = dbContext;
            _hostingEnvironment = hostingEnvironment;
            _paramHelper = paramHelper;
        }

        /// <summary>
        /// 主界面
        /// </summary>
        /// <returns>Task&lt;IActionResult&gt;.</returns>
        public override async Task<IActionResult> Index()
        {

            IList<SYS_PARAMS> ShiftList = _paramHelper.GetSysParams("ShiftState");//Chengwei 2018-10-22
            ViewBag.ShiftList = ShiftList;

            return View();
        }

        /// <summary>
        /// 查询方法
        /// </summary>
        /// <param name="viewModel">The view model.</param>
        /// <returns>JsonResult.</returns>
        [HttpPost]
        public override JsonResult Query(ViewModel viewModel)
        {

            IList<ShiftStatisModel> ShiftData = new List<ShiftStatisModel>();

            DateTime start = Convert.ToDateTime(viewModel.StartDate.ToShortDateString());
            DateTime end = Convert.ToDateTime(viewModel.EndDate.ToShortDateString());

            int DateDiff = end.Subtract(start).Days;

            for (int i = 0; i < DateDiff + 1; i++)
            {
                ShiftStatisModel Outmodel = new ShiftStatisModel
                {
                    OpTime = DateTime.Parse(viewModel.StartDate.AddDays(i).ToString("yyyy-MM-dd")),
                    OpType = "In",
                    DayTimeQty = 0,
                    DayTimeSalver = 0,
                    NightQty = 0,
                    NightSalver = 0,
                    style = ""
                };
                ShiftData.Add(Outmodel);

                ShiftStatisModel Inmodel = new ShiftStatisModel
                {
                    OpTime = DateTime.Parse(viewModel.StartDate.AddDays(i).ToString("yyyy-MM-dd")),
                    OpType = "Out",
                    DayTimeQty = 0,
                    DayTimeSalver = 0,
                    NightQty = 0,
                    NightSalver = 0,
                    style = "display:none;"
                };
                ShiftData.Add(Inmodel);
            }

            var carryTask = _dbContext.EFWMS_CARRYTASK.Where(t => t.BEGIN_TIME != null && t.STATUS.Equals("Over") && t.END_TIME != null && t.BEGIN_TIME >= viewModel.StartDate && t.END_TIME <= viewModel.EndDate.AddDays(1)).ToList();

            List<TransModel> TransData = (from tr in _dbContext.EFWMS_TRANS.Where(m => m.DATE_FINISH >= viewModel.StartDate && m.DATE_FINISH <= viewModel.EndDate.AddDays(1) && m.STATUS.Equals("Over") && m.DATE_FINISH != null)
                                          join trd in _dbContext.EFWMS_TRANSDETAIL on tr.TRANS_ID equals trd.TRANS_ID
                                          //join car in _dbContext.EFWMS_CARRYTASK on tr.TRANS_ID equals car.BILL_NO
                                          select new TransModel
                                          {
                                              TRANS_ID = tr.TRANS_ID,
                                              DATE_FINISH = DateTime.Parse(tr.DATE_FINISH.ToString()),
                                              STATUS = tr.STATUS,
                                              INOUT_FLAG = tr.INOUT_FLAG,
                                              MATERIAL_CODE = trd.MATERIAL_CODE,
                                              MATERIAL_NAME = trd.MATERIAL_NAME,
                                              QTY_TRANS = trd.QTY_TRANS.ToString() == null ? 0 : int.Parse(trd.QTY_TRANS.ToString()),
                                              QTY_LOCK = trd.QTY_LOCK.ToString() == null ? 0 : int.Parse(trd.QTY_LOCK.ToString()),
                                              QTY_ACTUALITY = trd.QTY_ACTUALITY.ToString() == null ? 0 : int.Parse(trd.QTY_ACTUALITY.ToString())
                                          }).OrderBy(M=>M.TRANS_ID).ToList();

            foreach (ShiftStatisModel shif in ShiftData)
            {
                foreach (TransModel tran in TransData)
                {

                    if (tran.DATE_FINISH >= DateTime.Parse(shif.OpTime.ToString("yyyy-MM-dd") + " 08:30:00") && tran.DATE_FINISH <= DateTime.Parse(shif.OpTime.ToString("yyyy-MM-dd") + " 21:00:00"))
                    {
                        if (tran.INOUT_FLAG == shif.OpType)
                        {
                            shif.DayTimeQty += tran.QTY_ACTUALITY;
                            if (TransData.IndexOf(tran) == 0)
                            {
                                shif.DayTimeSalver += carryTask.Where(m => m.BILL_NO.Equals(tran.TRANS_ID)).Count();
                            }
                            else
                            {
                                if (TransData[TransData.IndexOf(tran)].TRANS_ID == TransData[TransData.IndexOf(tran) - 1].TRANS_ID)
                                {
                                    continue;
                                }
                                else
                                {
                                    shif.DayTimeSalver += carryTask.Where(m => m.BILL_NO.Equals(tran.TRANS_ID)).Count();
                                }
                            }
                           
                        }
                    }
                    if (tran.DATE_FINISH >= DateTime.Parse(shif.OpTime.ToString("yyyy-MM-dd") + " 21:00:00") && tran.DATE_FINISH <= DateTime.Parse(shif.OpTime.AddDays(1).ToString("yyyy-MM-dd") + " 08:30:00"))
                    {
                        if (tran.INOUT_FLAG == shif.OpType)
                        {
                            shif.NightQty += tran.QTY_ACTUALITY;
                            if (TransData.IndexOf(tran) == 0)
                            {
                                shif.DayTimeSalver += carryTask.Where(m => m.BILL_NO.Equals(tran.TRANS_ID)).Count();
                            }
                            else {
                                if (TransData[TransData.IndexOf(tran)].TRANS_ID == TransData[TransData.IndexOf(tran) - 1].TRANS_ID)
                                {
                                    continue;
                                }
                                else
                                {
                                    shif.NightSalver += carryTask.Where(m => m.BILL_NO.Equals(tran.TRANS_ID)).Count();
                                }
                            }
                          
                        }
                    }
                }
            }

            var outdatas = ShiftData.Where(m => m.OpType == "Out").ToList();
            foreach (var item in ShiftData)
            {
                if (item.OpType == "Out")
                {
                    continue;
                }
                var outdata = outdatas.FirstOrDefault(m => m.OpTime == item.OpTime);
                item.Load = ((item.NightSalver + item.DayTimeSalver + outdata.DayTimeSalver + outdata.NightSalver) / 2400d) * 100;
            }
            return Json(ShiftData);
        }

        /// <summary>
        /// 获取详细信息
        /// </summary>
        /// <param name="opTime">The op time.</param>
        /// <param name="opType">Type of the op.</param>
        /// <param name="dayType">Type of the day.</param>
        /// <returns>JsonResult.</returns>
        [HttpPost]
        public JsonResult QueryDetail(string opTime, string opType, string dayType)
        {
            DateTime StartTime = DateTime.Now;
            DateTime EndTime = DateTime.Now;

            if (dayType == "night")
            {
                StartTime = DateTime.Parse(DateTime.Parse(opTime).ToString("yyyy-MM-dd") + " 21:00:00");
                EndTime = DateTime.Parse(DateTime.Parse(opTime).AddDays(1).ToString("yyyy-MM-dd") + " 08:30:00");
            }
            else
            {
                StartTime = DateTime.Parse(DateTime.Parse(opTime).ToString("yyyy-MM-dd") + " 08:30:00");
                EndTime = DateTime.Parse(DateTime.Parse(opTime).ToString("yyyy-MM-dd") + " 21:00:00");
            }

            var ctnrRelation = _dbContext.EFWMS_CONTAINERRELATION.Where(m =>  m.BEGIN_TIME >= StartTime && m.END_TIME <= EndTime).ToList();

            //var carryTask = _dbContext.EFWMS_CARRYTASK.Where(t => t.BEGIN_TIME >= StartTime && t.END_TIME <= EndTime).ToList();
            //&&t.STATUS.Equals("TransOver")
            var QtyList = (from t in _dbContext.EFWMS_TRANSDETAIL
                           join c in _dbContext.EFWMS_TRANS on t.TRANS_ID equals c.TRANS_ID
                           where ((c.STATUS.Equals("TransOver") || c.STATUS.Equals("Over")) && c.DATE_FINISH >= StartTime && c.DATE_FINISH < EndTime && c.INOUT_FLAG.Equals(opType))
                           join m in _dbContext.EFWMS_MATERIAL on t.MATERIAL_ID equals m.MATERIAL_ID
                           where m.MATERIAL_CODE != "21"
                           select new StockReport
                           {
                               MATERIAL_ID = t.MATERIAL_ID,
                               MATERIAL_CODE = m.MATERIAL_CODE,
                               MATERIAL_NAME = m.MATERIAL_NAME,
                               QTY_ACTUALITY = Convert.ToInt32(t.QTY_ACTUALITY),
                               QTY_TRAYCOUNT = ctnrRelation.Where(n => n.TRANS_ID.Equals(t.TRANS_ID) && n.MATERIAL_CODE.Equals(t.MATERIAL_CODE)).Count()
                           }).ToList();

            var queryResult = new List<StockReport>();
            foreach (var item in QtyList)
            {
                var selectedItem = queryResult.FirstOrDefault(m => m.MATERIAL_CODE.Equals(item.MATERIAL_CODE));
                if (selectedItem != null)
                {
                    selectedItem.QTY_ACTUALITY += item.QTY_ACTUALITY;
                    selectedItem.QTY_TRAYCOUNT += item.QTY_TRAYCOUNT;
                    continue;
                }
                queryResult.Add(item);
            }

            return Json(queryResult.OrderByDescending(m => m.QTY_ACTUALITY).ToList<dynamic>());
        }


        /// <summary>
        /// 获取详细信息
        /// </summary>
        /// <returns>JsonResult.</returns>
        public JsonResult QueryDetail()
        {
            return Json("");
        }


        /// <summary>
        /// 导出方法
        /// </summary>
        /// <param name="viewModel">The view model.</param>
        /// <returns>FileResult.</returns>
        /// <exception cref="NotImplementedException"></exception>
        public override FileResult Export(ViewModel viewModel)
        {
            throw new NotImplementedException();
        }

    }
}