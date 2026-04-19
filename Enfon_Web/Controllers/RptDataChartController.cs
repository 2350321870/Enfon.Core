// ***********************************************************************
// Assembly         : Enfon_Web
// Author           : 顾勤超
// Created          : 05-27-2019
//
// Last Modified By : 顾勤超
// Last Modified On : 04-12-2019
// ***********************************************************************
// <copyright file="RptDataChartController.cs" company="Enfon_Web">
//     Copyright (c) 上海音锋机器人股份有限公司. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Enfon.EntityDataModel;
using Enfon_Web.Models.Charts;
using Microsoft.AspNetCore.Mvc;

namespace Enfon_Web.Controllers
{
    /// <summary>
    /// Class RptDataChartController.
    /// </summary>
    /// <seealso cref="Microsoft.AspNetCore.Mvc.Controller" />
    public class RptDataChartController : Controller
    {

        /// <summary>
        /// The database context
        /// </summary>
        private DBEntities _dbContext;

        /// <summary>
        /// Initializes a new instance of the <see cref="RptDataChartController"/> class.
        /// </summary>
        /// <param name="dbContext">The database context.</param>
        public RptDataChartController(DBEntities dbContext)
        {
            _dbContext = dbContext;
        }

        /// <summary>
        /// 获取班次出入库信息
        /// </summary>
        /// <param name="STime">The s time.</param>
        /// <param name="ETime">The e time.</param>
        /// <param name="MaterCode">The mater code.</param>
        /// <returns>JsonResult.</returns>
        public JsonResult GetShiftInoutData(string STime, string ETime, string MaterCode)
        {
            DateTime _STime = DateTime.Now;
            DateTime _ETime = DateTime.Now;

            if (string.IsNullOrEmpty(MaterCode))
            {
                MaterCode = "";
            }

        

            if (!string.IsNullOrEmpty(STime) && !string.IsNullOrEmpty(ETime))
            {
               // DateTime.Parse(STime).AddDays(-1).ToString("yyyy-MM-dd")
                _STime = DateTime.Parse(STime + " 00:00:01");
                _ETime = DateTime.Parse(ETime + " 23:59:59");
            }

            if (STime == ETime)
            {
                _STime = _STime.AddDays(-7);
            }

            IList<InoutStockDataForDate> DataList = new List<InoutStockDataForDate>();
            if (string.IsNullOrEmpty(STime) || string.IsNullOrEmpty(ETime))
            {
                _STime = DateTime.Parse(DateTime.Now.AddDays(-7).ToString("yyyy-MM-dd") + " 00:00:01");
                _ETime = DateTime.Parse(DateTime.Now.ToString("yyyy-MM-dd") + " 23:59:59");
            }
            try
            {
                IList<EFWMS_CONTAINERRELATION> ctnrionList = (from ctnrion in _dbContext.EFWMS_CONTAINERRELATION
                                                           where ctnrion.MATERIAL_CODE.Contains(MaterCode) &&
                                                               ctnrion.BEGIN_TIME >= _STime && ctnrion.END_TIME <= _ETime &&
                                                               ctnrion.BUSSINESS_ID != "InventoryOut"
                                                           select ctnrion).ToList();


                for (int i = 0; i < (_ETime - _STime).Days+1; i++)
                {
                    string tempDate = _STime.AddDays(i).ToString("yyyy-MM-dd");
                    string addTempDate = _STime.AddDays(i + 1).ToString("yyyy-MM-dd");

                    //白班开始  结束时间
                    DateTime _dSTime = DateTime.Parse(tempDate + " 08:30:00");
                    DateTime _dETime = DateTime.Parse(tempDate + " 21:00:00");
                    
                    //晚班开始 结束时间
                    DateTime _nSTime = DateTime.Parse(tempDate + " 21:00:00");
                    DateTime _nETime = DateTime.Parse(addTempDate + " 08:30:00");

                    InoutStockDataForDate tempStock = new InoutStockDataForDate()
                    {
                        Date = tempDate,
                        DayInNum = ctnrionList.Where(m => m.BUSSINESS_ID.Equals("CarryIn") && m.BEGIN_TIME >= _dSTime && m.END_TIME <= _dETime).Sum(t => t.QTY_STOCK).ToString(),
                        DayOutNum = ctnrionList.Where(m => (m.BUSSINESS_ID.Equals("ReplenishmentOut") || m.BUSSINESS_ID.Equals("CarryOut"))  && m.BEGIN_TIME >= _dSTime && m.END_TIME <= _dETime).Sum(t => t.QTY_STOCK).ToString(),
                        NightInNum = ctnrionList.Where(m => m.BUSSINESS_ID.Equals("CarryIn") && m.BEGIN_TIME >= _nSTime && m.END_TIME <= _nETime).Sum(t => t.QTY_STOCK).ToString(),
                        NightOutNum = ctnrionList.Where(m => (m.BUSSINESS_ID.Equals("ReplenishmentOut") || m.BUSSINESS_ID.Equals("CarryOut")) && m.BEGIN_TIME >= _nSTime && m.END_TIME <= _nETime).Sum(t => t.QTY_STOCK).ToString()
                    };

                    DataList.Add(tempStock);

                }

                return Json(DataList);

            }
            catch (Exception ex)
            {
                return null;
            }
        }

        /// <summary>
        /// 获取利用率数据
        /// </summary>
        /// <returns>JsonResult.</returns>
        [HttpPost]
        public JsonResult GetUtilizationData()
        {
            try
            {

                var Loc = (from loc in _dbContext.EFWMS_LOCATION
                           join loct in _dbContext.EFWMS_LOCATIONTYPE on loc.TYPE_ID equals loct.TYPE_ID
                           where loct.LOCATION_TYPE.Equals("Auto")
                           select loc).ToList();

                IList<UtilizationModel> UtilizationDataList = (from ctnr in _dbContext.EFWMS_CONTAINER
                                        join loc in _dbContext.EFWMS_LOCATION on ctnr.LOCATION_ID equals loc.LOCATION_ID
                                        join loct in _dbContext.EFWMS_LOCATIONTYPE on loc.TYPE_ID equals loct.TYPE_ID
                                        where loct.LOCATION_TYPE.Equals("Auto")
                                        select new {
                                            loc.LAYER_ID,
                                            loc.LOCATION_ID,
                                            ctnr.CONTAINER_NO,
                                            ctnr.RELATE_NO,
                                            ctnr.CONTAINER_TYPE,
                                            loc.QTY_CAPACITY
                                        }
                                        into actnr
                                        group actnr by new { actnr.LAYER_ID} into g
                                        select new UtilizationModel
                                        {
                                            Layid = g.Key.LAYER_ID.ToString(),
                                            Lloc = Loc.Where(t=>t.LAYER_ID.Equals(g.Key.LAYER_ID)).Sum(m=>m.QTY_CAPACITY).ToString(),
                                            Ectnr = g.Where(t=>t.CONTAINER_TYPE.Equals("21")).Count().ToString(),
                                            Mctnr = g.Where(t => t.CONTAINER_TYPE.Equals("32") || t.CONTAINER_TYPE.Equals("31")).Count().ToString(),
                                            Eloc = "",
                                        }).ToList();


                foreach (UtilizationModel u in UtilizationDataList)
                {
                    u.Eloc = (int.Parse(u.Lloc) - (int.Parse(u.Ectnr) + int.Parse(u.Mctnr))).ToString();
                }

                return Json(UtilizationDataList);
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        /// <summary>
        /// 获取出入库统计数据
        /// </summary>
        /// <returns>JsonResult.</returns>
        public JsonResult GetStatisData()
        {

            DateTime _STime = DateTime.Now;
            DateTime _ETime = DateTime.Now;
            _STime = DateTime.Parse(_STime.ToString("yyyy-MM-dd") + " 00:00:01");
            _ETime = DateTime.Parse(_ETime.ToString("yyyy-MM-dd") + " 23:59:59");

            try
            {
                IList<InoutStockData> DataList = (from ctnrion in _dbContext.EFWMS_CONTAINERRELATION
                                                  where ctnrion.BEGIN_TIME >= _STime.AddDays(-1) && ctnrion.END_TIME <= _ETime &&
                                                        ctnrion.BUSSINESS_ID != "InventoryOut"
                                                  group ctnrion by new { ctnrion.MATERIAL_CODE } into g
                                                  select new InoutStockData
                                                  {
                                                      MaterCode = g.Key.MATERIAL_CODE,
                                                      InNum = g.Where(m=>m.BUSSINESS_ID.Equals("ReplenishmentOut") || m.BUSSINESS_ID.Equals("CarryOut")).Sum(t=>t.QTY_STOCK).ToString(),
                                                      OutNum = g.Where(m => m.BUSSINESS_ID.Equals("CarryIn")).Sum(t => t.QTY_STOCK).ToString()
                                                  }).ToList();
                return Json(DataList);
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        /// <summary>
        /// 获取物料一个月内的出入库情况
        /// </summary>
        /// <param name="MaterCode">The mater code.</param>
        /// <returns>JsonResult.</returns>
        public JsonResult GetStatisDataForMater(string MaterCode)
        {
            try
            {
                DateTime _STime = DateTime.Parse(DateTime.Now.AddMonths(-1).ToString("yyyy-MM-dd") + "00:00:01");
                DateTime _ETime = DateTime.Parse(DateTime.Now.ToString("yyyy-MM-dd") + "23:59:59");

                IList<InoutStockDataForMater> DatdList = (from ctnrion in _dbContext.EFWMS_CONTAINERRELATION
                                                  where ctnrion.MATERIAL_CODE.Contains(MaterCode) &&
                                                        ctnrion.BEGIN_TIME >= _STime && ctnrion.END_TIME <= _ETime &&
                                                        ctnrion.BUSSINESS_ID != "InventoryOut"
                                                  select new
                                                  {
                                                      TransTime = ctnrion.BEGIN_TIME.ToString("yyyy-MM-dd"),
                                                      MaterCode = ctnrion.MATERIAL_CODE,
                                                      QtyStock = ctnrion.QTY_STOCK,
                                                      BussinessId = ctnrion.BUSSINESS_ID

                                                  } into ctnr
                                                  group ctnr by new { ctnr.TransTime } into g
                                                  select new InoutStockDataForMater
                                                  {
                                                      TransDate = g.Key.TransTime,
                                                      InNum = g.Where(m => m.BussinessId.Equals("ReplenishmentOut") || m.BussinessId.Equals("CarryOut")).Sum(t => t.QtyStock).ToString(),
                                                      OutNum = g.Where(m => m.BussinessId.Equals("CarryIn")).Sum(t => t.QtyStock).ToString()
                                                  }).ToList();

                return Json(DatdList);

            }
            catch (Exception ex)
            {
                return null;
            }
        }
    }
}