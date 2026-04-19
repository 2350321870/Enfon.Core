// ***********************************************************************
// Assembly         : Enfon_Web
// Author           : 顾勤超
// Created          : 05-27-2019
//
// Last Modified By : 顾勤超
// Last Modified On : 06-05-2019
// ***********************************************************************
// <copyright file="RptStockChartController.cs" company="Enfon_Web">
//     Copyright (c) 上海音锋机器人股份有限公司. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Enfon.EntityDataModel;
using Enfon_Web.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;

namespace Enfon_Web.Controllers
{
    /// <summary>
    /// Class RptStockChartController.
    /// </summary>
    /// <seealso cref="Microsoft.AspNetCore.Mvc.Controller" />
    public class RptStockChartController : Controller
    {
        /// <summary>
        /// The database context
        /// </summary>
        private DBEntities _dbContext;
        /// <summary>
        /// The cache
        /// </summary>
        private IMemoryCache _cache;

        /// <summary>
        /// Initializes a new instance of the <see cref="RptStockChartController"/> class.
        /// </summary>
        /// <param name="dbContext">The database context.</param>
        /// <param name="cache">The cache.</param>
        public RptStockChartController(DBEntities dbContext, IMemoryCache cache)
        {
            _dbContext = dbContext;
            _cache = cache;
        }

        /// <summary>
        /// Indexes this instance.
        /// </summary>
        /// <returns>IActionResult.</returns>
        public IActionResult Index()
        {
            return View();
        }

        /// <summary>
        /// 获取货位状态
        /// </summary>
        /// <param name="LayerCode">The layer code.</param>
        /// <returns>JsonResult.</returns>
        public JsonResult GetLocBaseData(string LayerCode)
        {
            if (string.IsNullOrEmpty(LayerCode))
            {
                LayerCode = "1";
            }
            IList<LocChartViewModel> LocChart = new List<LocChartViewModel>();
            List<CtnrModel> ctnrList = new List<CtnrModel>();

            var LocList = _dbContext.EFWMS_LOCATION.ToList();

            LocChart = (from lo in _dbContext.EFWMS_LOCATION.Where(m => m.LIE_ID != null && m.LIE_ID != 65 && m.LIE_ID != 66 && m.ROW_ID != 0 && m.LAYER_ID == int.Parse(LayerCode))
                        select new LocChartViewModel
                        {
                            AreaCode = int.Parse(lo.LIE_ID.ToString()),
                            RowCode = int.Parse(lo.ROW_ID.ToString()),
                            RowCount = int.Parse(lo.QTY_CAPACITY.ToString()),
                            AreaDirection = lo.LOCATION_TYPE,
                            LocId = lo.LOCATION_NO,
                            LocRelate = lo.RELATE_LOCATION,
                            RelCount = 0
                        }).OrderBy(m => m.AreaCode).ThenByDescending(m => m.RowCode).ToList();


            foreach (LocChartViewModel loc in LocChart)
            {
                if (loc.LocId == loc.LocRelate)
                {
                    continue;
                }
                else
                {
                    LocChartViewModel model = LocChart.Where(m => m.LocId.Equals(loc.LocRelate)).FirstOrDefault();
                    loc.RelCount = model.RowCount;
                }
            }

            LocChart = LocChart.Where(m => m.AreaCode != 3).ToList();

            foreach (LocChartViewModel loc2 in LocChart)
            {
                if (loc2.AreaCode == 4)
                {
                    loc2.AreaCode = 3;
                }
            }


            //List<CtnrModel> CtnrList = (from ctnr in _dbContext.EFWMS_CONTAINER
            //                            join ctnrd in _dbContext.EFWMS_CONTAINERDETAIL
            //                            on ctnr.CONTAINER_ID equals ctnrd.CONTAINER_ID
            //                            where ctnr.LOCATION_ID != null
            //                            select new CtnrModel
            //                            {
            //                                CtnrCode = ctnr.CONTAINER_NO,
            //                                MatCode = ctnrd.MATERIAL_CODE,
            //                                MatName = ctnrd.MATERIAL_NAME,
            //                                Qty = ctnrd.QTY_STOCK.ToString(),
            //                                Sort = ctnr.SORT,
            //                                LocId = ctnr.LOCATION_NO
            //                            }).ToList();

            //foreach (LocChartViewModel Loc in LocChart)
            //{
            //    Loc.CtnrList = CtnrList.Where(m => m.LocId.Contains(Loc.LocId)).ToList();
            //}


            //LocChartViewModel LocChart = new LocChartViewModel();
            //IList<AreaToCount> Arealist = new List<AreaToCount>();

            //var ChartData = (from c in _dbContext.EFWMS_LOCATIONTYPE
            //                 join d in _dbContext.EFWMS_LOCATION on c.TYPE_ID equals d.TYPE_ID
            //                 where c.LOCATION_TYPE.Equals("Auto")
            //                 select new
            //                 {
            //                     RowCount = int.Parse(d.ROW_ID),
            //                     LayerCount = int.Parse(d.LAYER_ID)
            //                 }).Distinct().ToList();

            //LocChart.RowCount = ChartData.Select(m => m.RowCount).Max();
            //LocChart.LayerCount = ChartData.Select(m => m.LayerCount).Max();

            //var CloumCount = (from c in _dbContext.EFWMS_LOCATIONTYPE
            //                  join d in _dbContext.EFWMS_LOCATION on c.TYPE_ID equals d.TYPE_ID
            //                  where c.LOCATION_TYPE.Equals("Auto")
            //                  group d by new { d.LIE_ID, d.QTY_CAPACITY, d.LOCATION_TYPE } into g
            //                  select new
            //                  {
            //                      AreaCode = int.Parse(g.Key.LIE_ID),
            //                      AreaCount = g.Key.QTY_CAPACITY,
            //                      AreaRec = g.Key.LOCATION_TYPE,
            //                  }
            //                  ).ToList();

            //int AreaCode = 0;
            //int AreaCount = 0;
            //string AreaRec = string.Empty;
            //for (int i = 0; i < CloumCount.Count(); i++)
            //{
            //    AreaToCount Area = new AreaToCount();
            //    if (CloumCount[i].AreaCode == AreaCode)
            //    {
            //        if (CloumCount[i].AreaCount > AreaCount)
            //        {
            //            LocChart.ColumnCount = LocChart.ColumnCount - AreaCount;
            //            AreaCount = Convert.ToInt32(CloumCount[i].AreaCount);
            //            AreaToCount aa = Arealist.Where(m => m.AreaCode.Equals(AreaCode)).FirstOrDefault();
            //            Arealist.Remove(aa);
            //        }
            //        else
            //        {
            //            continue;
            //        }
            //    }
            //    else
            //    {
            //        AreaCode = CloumCount[i].AreaCode;
            //        AreaCount = Convert.ToInt32(CloumCount[i].AreaCount);
            //        AreaRec = CloumCount[i].AreaRec;
            //    }
            //    Area.AreaCode = AreaCode;
            //    Area.AreaCount = AreaCount;
            //    Area.AreaRec = AreaRec;
            //    Arealist.Add(Area);
            //    LocChart.ColumnCount += Area.AreaCount;
            //}

            //LocChart.AreaToCountData = Arealist;
            //return Json(LocChart);

            return Json(LocChart);
        }

        /// <summary>
        /// 获取容器状态
        /// </summary>
        /// <param name="Id">当前显示层数</param>
        /// <returns>JsonResult.</returns>
        [HttpPost]
        public JsonResult GetLocStatus(int Id)
        {
            var LocList =  (from n in _dbContext.EFWMS_LOCATION.Where(m => m.LAYER_ID.Equals(Id))
                           join c in _dbContext.EFWMS_CONTAINER.Where(m => m.SORT >=0) on n.LOCATION_ID equals (c.LOCATION_ID)
                           join cd in _dbContext.EFWMS_CONTAINERDETAIL on c.CONTAINER_ID equals cd.CONTAINER_ID
                           orderby n.LOCATION_ID
                           select new
                           {
                               n.LIE_ID,
                               n.ROW_ID,
                               n.SORT,
                               staId = n.LIE_ID + (n.ROW_ID > 9 ? n.ROW_ID.ToString() : "0" + n.ROW_ID).ToString() + (c.SORT > 9 ? c.SORT.ToString() : "0" + c.SORT.ToString())
                           }).ToList();

            return Json(LocList);
        }
    }
}