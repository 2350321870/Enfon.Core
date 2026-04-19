// ***********************************************************************
// Assembly         : Enfon_Web
// Author           : 顾勤超
// Created          : 05-27-2019
//
// Last Modified By : 顾勤超
// Last Modified On : 05-13-2019
// ***********************************************************************
// <copyright file="ScheMonitorController.cs" company="Enfon_Web">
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
using Enfon.Wms.General.SysHelper;
using Enfon_Web.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;

namespace Enfon_Web.Controllers
{
    /// <summary>
    /// 调度监控后台处理逻辑。
    /// </summary>
    /// <seealso cref="Enfon_Web.BaseController{Enfon_Web.Models.ViewModel}" />
    public class ScheMonitorController : BaseController<ViewModel>
    {
        private DBEntities _dbContext;
        private ILocationHelper _locationHelper;

        /// <summary>
        /// 构造函数。
        /// </summary>
        /// <param name="dbContext">数据库上下文。</param>
        /// <param name="locationHelper">货位信息帮助类。</param>
        public ScheMonitorController(DBEntities dbContext, ILocationHelper locationHelper)
        {
            _dbContext = dbContext;
            _locationHelper = locationHelper;
        }

        /// <summary>
        /// 调度监控主界面
        /// </summary>
        /// <returns></returns>
        public override async Task<IActionResult> Index()
        {
            return View();
        }

        /// <summary>
        /// 调度监控
        /// </summary>
        /// <param name="Id">The identifier.</param>
        /// <returns>Task&lt;IActionResult&gt;.</returns>
        public override async Task<IActionResult> IndexDetail(string Id)
        {
            return View();
        }

        /// <summary>
        /// 查询数据
        /// </summary>
        /// <param name="viewModel">The view model.</param>
        /// <returns>IActionResult.</returns>
        public override IActionResult Query(ViewModel viewModel)
        {
            CtrlListModel CtrlList = new CtrlListModel();
            var dbCtrlList = _dbContext.EFWCS_CONTROLLER.OrderBy(m => m.CONTROLLER_ID).ToList();

            CtrlList.EclCtrl = dbCtrlList.Where(m => m.TYPE.Equals("ElecCtrl")).ToList();
            CtrlList.RgvCtrl = dbCtrlList.Where(m => m.TYPE.Equals("RgvCtrl")).OrderBy(m => m.CONTROLLER_ID).ToList();
            CtrlList.LedCtrl = dbCtrlList.Where(m => m.TYPE.Equals("LEDCtrl")).OrderBy(m => m.CONTROLLER_ID).ToList();

            var shuttleCtrlList = dbCtrlList.Where(m => m.TYPE.Equals("ShuttleCtrl")).OrderBy(m => m.CONTROLLER_ID).ToList();
            var equipSchedulerList = _dbContext.EFWCS_EQUIPSCHEDULER.ToList();
            var locationList = _dbContext.EFWMS_LOCATION.ToList();

            CtrlList.ShuttleCtrl = (from ctrl in shuttleCtrlList
                                     join es in equipSchedulerList on ctrl.CONTROLLER_ID equals es.CONTROLLER_ID into esJoin
                                     from es in esJoin.DefaultIfEmpty()
                                     join loc in locationList on es.LOCCTRL_ID equals loc.LOCATION_ID into locJoin
                                     from loc in locJoin.DefaultIfEmpty()
                                     select new ShuttleCtrlViewModel
                                     {
                                         WAREHOUSE_ID = ctrl.WAREHOUSE_ID,
                                         CONTROLLER_ID = ctrl.CONTROLLER_ID,
                                         DESCRIPTION = ctrl.DESCRIPTION,
                                         ISVALID = ctrl.ISVALID,
                                         INIT_PARAM = ctrl.INIT_PARAM,
                                         CLASS_NAME = ctrl.CLASS_NAME,
                                         COMMAND_POLICY = ctrl.COMMAND_POLICY,
                                         TYPE = ctrl.TYPE,
                                         EXCEPTION_MODE = ctrl.EXCEPTION_MODE,
                                         REMARK = ctrl.REMARK,
                                         TYPE_NAME = ctrl.TYPE_NAME,
                                         CurrentLocation = GetCurrentLocation(es, loc)
                                     }).ToList();

            return Json(CtrlList);
        }

        private string GetCurrentLocation(EFWCS_EQUIPSCHEDULER equipScheduler, EFWMS_LOCATION location)
        {
            if (equipScheduler == null || string.IsNullOrEmpty(equipScheduler.LOCCTRL_ID))
            {
                return string.Empty;
            }

            if (location == null || string.IsNullOrEmpty(location.LOCATION_NAME))
            {
                return $"在母车{equipScheduler.LOCCTRL_ID}";
            }

            if (location.LOCATION_NAME.Length < 3)
            {
                return $"在母车{equipScheduler.LOCCTRL_ID}";
            }

            return location.LOCATION_NAME;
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
        /// 更改设备状态。
        /// </summary>
        /// <param name="model">选中的参数实体。</param>
        /// <returns>返回更改执行结果。</returns>
        public override IActionResult Edit(ViewModel model)
        {
            string[] controllerIds = model.Id.Split(",");
            string status = model.Status;
            try
            {
                var controllerInfos = this._dbContext.EFWCS_CONTROLLER.Where(m => controllerIds.Contains(m.CONTROLLER_ID)).ToList();
                if (controllerInfos.Count() > 0)
                {
                    foreach (var item in controllerInfos)
                    {
                        item.TYPE_NAME = status;
                    }
                }
                this._dbContext.SaveChanges();
                return Json(new ReturnMessage() { isSuccess = true, Messgaes = "控制器状态更新成功！" });
            }
            catch (Exception ex)
            {
                return Json(new ReturnMessage() { isSuccess = false, Messgaes = "控制器状态更新失败："+ex.Message });
            }


        }

        /// <summary>
        /// 故障复位
        /// </summary>
        /// <param name="model">The model.</param>
        /// <returns>JsonResult.</returns>
        public JsonResult FaultReset(ViewModel model)
        {
            ReturnMessage rtnMsg = new ReturnMessage();
            try
            {
                string[] CtrlData = model.Id.Split(',');
                var CtrlDataList = (from ctnr in _dbContext.EFWCS_CONTROLLER
                                    where CtrlData.Contains(ctnr.CONTROLLER_ID)
                                    select ctnr
                                   ).ToList();

            }
            catch (Exception ex)
            {
                rtnMsg.Messgaes = ("指令下达失败:"+ex.Message+"");
            }
            return Json(rtnMsg);
        }

        /// <summary>
        /// 一键充电
        /// </summary>
        /// <param name="viewModel">The view model.</param>
        /// <returns>ActionResult.</returns>
        [HttpPost]
        public ActionResult InstantChanger(ViewModel viewModel)
        {
            ReturnMessage rtnMsg;
            EFWCS_CONTROLLER ctrl = new EFWCS_CONTROLLER();
            if (!string.IsNullOrEmpty(viewModel.JsonModel1))
            {
                ctrl = JsonConvert.DeserializeObject<EFWCS_CONTROLLER>(viewModel.JsonModel1);
            }
            try
            {
                IList<EFWMS_LOCATION> LocList = _locationHelper.GetChargeLocList(ctrl.CONTROLLER_ID);
                if (LocList.Count() > 0)
                {
                    LocList.First().TRANS_PREDIST = ctrl.CONTROLLER_ID;
                    _dbContext.SaveChanges();
                    rtnMsg = new ReturnMessage(true, "充电指令下达成功！");
                }
                else
                {
                    rtnMsg = new ReturnMessage(false, "无可用空闲充电位！");
                }
            }
            catch (Exception ex)
            {
                rtnMsg = new ReturnMessage(false,"充电指令下达异常！");
            }
            return Json(rtnMsg);
        }


        /// <summary>
        /// 充电复位
        /// </summary>
        public void InstantChangerReset()
        {
            var SelLocationList = (from location in _dbContext.EFWMS_LOCATION
                                   where location.TYPE_ID.Equals("125") && location.LOCATION_ID.Contains("Charge")
                                   select location).ToList();

            foreach (EFWMS_LOCATION Loc in SelLocationList)
            {
                Loc.EXTEND3 = "";
            }

            var InstantParam = _dbContext.SYS_PARAMS.Where(m => m.PARAM_CODE.Equals("LowPowerValue")).FirstOrDefault();

            InstantParam.PARAM_VALUE = "30";

            _dbContext.SaveChanges();
        }

        /// <summary>
        /// 任务清除
        /// </summary>
        /// <param name="model">The model.</param>
        /// <returns>JsonResult.</returns>
        public JsonResult TaskClear(ViewModel model)
        {

            ReturnMessage rtnMsg = new ReturnMessage();
            try
            {
                string[] CtrlData = model.Id.Split(',');
                var CtrlDataList = (from ctnr in _dbContext.EFWCS_CONTROLLER
                                    where CtrlData.Contains(ctnr.CONTROLLER_ID)
                                    select ctnr
                                   ).ToList();
            }
            catch (Exception ex)
            {
                rtnMsg.Messgaes = ("指令下达失败:" + ex.Message + "");
            }
            return Json(rtnMsg);
        }


    }
}