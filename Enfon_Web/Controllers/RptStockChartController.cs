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
using Enfon.Common;
using Enfon.EntityDataModel;
using Enfon.General.SysHelper;
using Enfon.Wms.General.SysHelper.EFwms;
using Enfon_Web.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Options;

namespace Enfon_Web.Controllers
{
    public class RptStockChartController : Controller
    {
        private DBEntities _dbContext;
        private IMemoryCache _cache;
        private IDbValue _dbValue;
        private IRequestHelper _requestHelper;
        private AppSettings _appSettings;

        public RptStockChartController(DBEntities dbContext, IMemoryCache cache, IDbValue dbValue, IRequestHelper requestHelper, IOptionsMonitor<AppSettings> appSettings)
        {
            _dbContext = dbContext;
            _cache = cache;
            _dbValue = dbValue;
            _requestHelper = requestHelper;
            _appSettings = appSettings.CurrentValue;
        }

        public IActionResult Index()
        {
            return View();
        }

        public JsonResult GetLocBaseData(string LayerCode)
        {
            if (string.IsNullOrEmpty(LayerCode))
            {
                LayerCode = "1";
            }
            IList<LocChartViewModel> LocChart = new List<LocChartViewModel>();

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

            return Json(LocChart);
        }

        [HttpPost]
        public JsonResult GetLocStatus(int Id)
        {
            var LocList = (from n in _dbContext.EFWMS_LOCATION.Where(m => m.LAYER_ID.Equals(Id))
                           join c in _dbContext.EFWMS_CONTAINER.Where(m => m.SORT >= 0) on n.LOCATION_ID equals (c.LOCATION_ID)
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

        [HttpPost]
        public JsonResult GetCtnrInfoByLocNo(string locationNo)
        {
            try
            {
                EFWMS_LOCATION location = null;
                int? containerSort = null;

                location = _dbContext.EFWMS_LOCATION
                    .Where(m => m.LOCATION_NO == locationNo)
                    .FirstOrDefault();

                if (location == null)
                {
                    var parsed = ParseLocLiid(locationNo);
                    if (parsed != null)
                    {
                        int lieId = parsed.Value.LieId;
                        int rowId = parsed.Value.RowId;
                        int sort = parsed.Value.Sort;

                        location = _dbContext.EFWMS_LOCATION
                            .Where(m => m.LIE_ID == lieId && m.ROW_ID == rowId)
                            .FirstOrDefault();

                        containerSort = sort;
                    }
                }

                if (location == null)
                {
                    return Json(new { isSuccess = false, message = "货位不存在" });
                }

                var ctnrQuery = from c in _dbContext.EFWMS_CONTAINER
                                join cd in _dbContext.EFWMS_CONTAINERDETAIL on c.CONTAINER_ID equals cd.CONTAINER_ID
                                where c.LOCATION_ID == location.LOCATION_ID && c.SORT >= 0
                                select new { c, cd };

                if (containerSort.HasValue)
                {
                    ctnrQuery = ctnrQuery.Where(x => x.c.SORT == containerSort.Value);
                }

                var ctnrList = ctnrQuery.Select(x => new LocCtnrInfoViewModel
                {
                    ContainerNo = x.c.CONTAINER_NO,
                    ContainerId = x.c.CONTAINER_ID,
                    MaterialId = x.cd.MATERIAL_ID,
                    MaterialCode = x.cd.MATERIAL_CODE,
                    MaterialName = x.cd.MATERIAL_NAME,
                    BatchNo = x.cd.BATCH_NO,
                    QtyStock = x.cd.QTY_STOCK,
                    LocationNo = location.LOCATION_NO,
                    LocationId = location.LOCATION_ID,
                    LocationName = location.LOCATION_NAME,
                    DateIn = x.c.DATE_IN,
                    RAIL_NO = location.RAIL_NO,
                    LIE_ID = location.LIE_ID
                }).ToList();

                if (ctnrList == null || ctnrList.Count == 0)
                {
                    var locInfo = new LocCtnrInfoViewModel
                    {
                        LocationNo = location.LOCATION_NO,
                        LocationId = location.LOCATION_ID,
                        LocationName = location.LOCATION_NAME,
                        RAIL_NO = location.RAIL_NO,
                        LIE_ID = location.LIE_ID
                    };
                    ctnrList.Add(locInfo);
                }

                return Json(new { isSuccess = true, data = ctnrList, locationId = location.LOCATION_ID });
            }
            catch (Exception ex)
            {
                return Json(new { isSuccess = false, message = ex.Message });
            }
        }

        private (int LieId, int RowId, int Sort)? ParseLocLiid(string locLiid)
        {
            if (string.IsNullOrEmpty(locLiid) || locLiid.Length < 5)
            {
                return null;
            }

            try
            {
                int sort = int.Parse(locLiid.Substring(locLiid.Length - 2, 2));

                int rowId = int.Parse(locLiid.Substring(locLiid.Length - 4, 2));

                int lieId = int.Parse(locLiid.Substring(0, locLiid.Length - 4));

                return (lieId, rowId, sort);
            }
            catch
            {
                return null;
            }
        }

        [HttpPost]
        public JsonResult GetEmptyLocations(string sourceLocId, int layerId)
        {
            try
            {
                var sourceLoc = _dbContext.EFWMS_LOCATION
                    .Where(m => m.LOCATION_ID == sourceLocId)
                    .FirstOrDefault();

                if (sourceLoc == null)
                {
                    return Json(new { isSuccess = false, message = "源货位不存在" });
                }

                int actualLayerId = sourceLoc.LAYER_ID ?? layerId;

                var query = from loc in _dbContext.EFWMS_LOCATION
                            where loc.LAYER_ID == actualLayerId
                                  && loc.LIE_ID != null
                                  && loc.LIE_ID != 65
                                  && loc.LIE_ID != 66
                                  && loc.ROW_ID != 0
                                  && loc.LOAD_STATUS == "Free"
                                  && loc.USE_STATUS == "Normal"
                            select loc;

                if (!string.IsNullOrEmpty(sourceLoc.RAIL_NO))
                {
                    query = query.Where(loc => loc.RAIL_NO == sourceLoc.RAIL_NO);
                }

                if (sourceLoc.LIE_ID.HasValue)
                {
                    int sourceLieId = sourceLoc.LIE_ID.Value;

                    if (sourceLieId == 1 || sourceLieId == 4)
                    {
                        query = query.Where(loc => loc.LIE_ID == 2 || loc.LIE_ID == 3);
                    }
                    else if (sourceLieId == 2 || sourceLieId == 3)
                    {
                        query = query.Where(loc => loc.LIE_ID == 1 || loc.LIE_ID == 4);
                    }
                    else
                    {
                        query = query.Where(loc => loc.LIE_ID != sourceLieId);
                    }
                }

                var emptyLocs = query.Select(loc => new EmptyLocationViewModel
                {
                    LocationId = loc.LOCATION_ID,
                    LocationNo = loc.LOCATION_NO,
                    LocationName = loc.LOCATION_NAME,
                    RAIL_NO = loc.RAIL_NO,
                    LIE_ID = loc.LIE_ID,
                    ROW_ID = loc.ROW_ID,
                    LAYER_ID = loc.LAYER_ID
                }).ToList();

                return Json(new { isSuccess = true, data = emptyLocs });
            }
            catch (Exception ex)
            {
                return Json(new { isSuccess = false, message = ex.Message });
            }
        }

        [HttpPost]
        public JsonResult CreateLoadMoveTask(string sourceLocId, string targetLocId)
        {
            try
            {
                string[] activeStatusArray = new string[] { "New", "ReadyStart", "SegmentNew", "SegmentDoing", "SegmentLoaded", "SegmentUnLoaded", "SegmentOver" };

                var sourceLoc = _dbContext.EFWMS_LOCATION
                    .Where(m => m.LOCATION_ID == sourceLocId)
                    .FirstOrDefault();

                var targetLoc = _dbContext.EFWMS_LOCATION
                    .Where(m => m.LOCATION_ID == targetLocId)
                    .FirstOrDefault();

                if (sourceLoc == null || targetLoc == null)
                {
                    return Json(new { isSuccess = false, message = "货位信息不存在" });
                }

                if (sourceLoc.RAIL_NO != targetLoc.RAIL_NO)
                {
                    return Json(new { isSuccess = false, message = "只能在相同RAIL_NO的货道之间进行倒库" });
                }

                if (sourceLoc.LIE_ID == targetLoc.LIE_ID)
                {
                    return Json(new { isSuccess = false, message = "源货道和目标货道不能相同" });
                }

                var ctnrList = _dbContext.EFWMS_CONTAINER
                    .Where(m => m.LOCATION_ID == sourceLocId && m.SORT >= 0)
                    .ToList();

                if (ctnrList == null || ctnrList.Count == 0)
                {
                    return Json(new { isSuccess = false, message = "源货位上没有托盘" });
                }

                var activeTasks = _dbContext.EFWMS_CARRYTASK
                    .Where(m => activeStatusArray.Contains(m.STATUS)
                        && (m.SOURCE == sourceLoc.LOCATION_NO || m.DESTINATION == sourceLoc.LOCATION_NO
                            || m.SOURCE == targetLoc.LOCATION_NO || m.DESTINATION == targetLoc.LOCATION_NO))
                    .ToList();

                if (activeTasks.Count > 0)
                {
                    return Json(new { isSuccess = false, message = "源货位或目标货位存在正在执行的任务，无法创建倒库任务" });
                }

                foreach (var ctnr in ctnrList)
                {
                    string taskNumStr = string.Empty;
                    var result = _dbValue.GetUniqueID("TASKNUM", out taskNumStr);
                    if (!result.isSuccess)
                    {
                        return Json(new { isSuccess = false, message = "获取任务号失败：" + result.Messgaes });
                    }
                    int taskNum = int.Parse(taskNumStr);

                    var carryTask = new EFWMS_CARRYTASK
                    {
                        WAREHOUSE_ID = _appSettings.WareHouseId,
                        TASKNUM = taskNum,
                        BUSSINESS_ID = "LoadMove",
                        SOURCE = sourceLoc.LOCATION_NO,
                        DESTINATION = targetLoc.LOCATION_NO,
                        BILL_NO = "LM" + DateTime.Now.ToString("yyyyMMddHHmmss"),
                        SEQ_IN_TRANS = "0",
                        DIRECTION = "LoadMove",
                        PRIORITY = 50,
                        CONTAINER_SEQ = ctnr.CONTAINER_ID,
                        CONTAINER_NUM = ctnr.CONTAINER_NO,
                        CONTAINER_TYPE = ctnr.CONTAINER_TYPE,
                        CREATE_TIME = _dbValue.GetDbTime(),
                        STATUS = "New",
                        TASKGROUPNUM = 0,
                        CONTROLLER_ID = sourceLoc.CONTROLLER_ID,
                        WCSSOURCE = sourceLoc.LOCATION_NO,
                        WCSDEST = targetLoc.LOCATION_NO,
                        CREATE_USER = User.Identity.Name
                    };

                    _dbContext.EFWMS_CARRYTASK.Add(carryTask);

                    targetLoc.QTY_USED = (targetLoc.QTY_USED ?? 0) + 1;
                    if (targetLoc.QTY_USED > 0)
                    {
                        targetLoc.LOAD_STATUS = "Load";
                    }

                    var request = new EFWCS_REQUEST
                    {
                        WAREHOUSE_ID = _appSettings.WareHouseId,
                        REQUEST_TYPE = "InstructCreate",
                        CONTROLLER_ID = sourceLoc.CONTROLLER_ID,
                        DIRECTION = "LoadMove",
                        TASKNUM = taskNum,
                        CONTAINER_NUM = ctnr.CONTAINER_NO,
                        CONTAINER_TYPE = ctnr.CONTAINER_TYPE,
                        FROM_POINT = sourceLoc.LOCATION_NO,
                        TO_POINT = targetLoc.LOCATION_NO,
                        PRIORITY = 50,
                        REQUEST_TIME = _dbValue.GetDbTime(),
                        RESPONDSTATE = "New",
                        ENTERBY = User.Identity.Name
                    };

                    _dbContext.EFWCS_REQUEST.Add(request);
                }

                _dbContext.SaveChanges();

                return Json(new { isSuccess = true, message = "倒库任务创建成功" });
            }
            catch (Exception ex)
            {
                return Json(new { isSuccess = false, message = "创建倒库任务失败：" + ex.Message });
            }
        }
    }
}
