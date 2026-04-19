    // ***********************************************************************
// Assembly         : Enfon_Web
// Author           : 顾勤超
// Created          : 10-08-2019
//
// Last Modified By : 顾勤超
// Last Modified On : 10-08-2019
// ***********************************************************************
// <copyright file="ScheCycleCountingController.cs" company="Enfon_Web">
//     Copyright (c) 上海音锋机器人股份有限公司. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;
using Enfon.Common;
using Enfon.EntityDataModel;
using Enfon.General.SysHelper;
using Enfon.Wms.Bussiness.Helper;
using Enfon.Wms.General.SysHelper;
using Enfon_Web.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;

namespace Enfon_Web.Controllers
{
    /// <summary>
    /// 表示循环盘点的业务逻辑。
    /// </summary>
    /// <seealso cref="Enfon_Web.BaseController{Enfon_Web.Models.ViewModel}" />
    public class ScheCycleCountingController : BaseController<ViewModel>
    {
        private DBEntities _dbContext;
        private IDbValue _dbValue;
        private ILocTypeHelper _locTypeHelper;
        private IParamHelper _paramHelper;
        private AppSettings _appSettings;
        private IContainerHelper _containerHelper;
        private IMaterialHelper _materialHelper;
        private readonly static object m_myLock = new object();
        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="dbContext">数据库上下文</param>
        /// <param name="paramHelper">参数操作接口</param>
        /// <param name="dbValue">获取参数</param>
        /// <param name="locTypeHelper">The loc type helper.</param>
        public ScheCycleCountingController(DBEntities dbContext, IMaterialHelper materialHelper, IContainerHelper containerHelper, IOptionsMonitor<AppSettings> appSettings, IParamHelper paramHelper, IDbValue dbValue, ILocTypeHelper locTypeHelper)
        {
            _dbContext = dbContext;
            _dbValue = dbValue;
            _locTypeHelper = locTypeHelper;
            _paramHelper = paramHelper;
            _appSettings = appSettings.CurrentValue;
            _containerHelper = containerHelper;
            _materialHelper = materialHelper;

        }

        /// <summary>
        /// 主页。
        /// </summary>
        /// <returns>Task&lt;IActionResult&gt;.</returns>
        public override async Task<IActionResult> Index()
        {
         
            //上报类型
            IList<SYS_PARAMS> ParamList = new List<SYS_PARAMS>();
            ParamList.Add(new SYS_PARAMS { PARAM_CODE = "40", PARAM_NAME = "叉取成功" });
            ParamList.Add(new SYS_PARAMS { PARAM_CODE = "70", PARAM_NAME = "叉取失败" });
            ParamList.Add(new SYS_PARAMS { PARAM_CODE = "50", PARAM_NAME = "任务结束" });
            ParamList.Add(new SYS_PARAMS { PARAM_CODE = "100", PARAM_NAME = "任务取消" });
            ViewData["ParamList"] = ParamList;

            //任务状态
            IList<SYS_PARAMS> ParamStatusList = new List<SYS_PARAMS>();
            ParamStatusList.Add(new SYS_PARAMS { PARAM_CODE = "Confirm", PARAM_NAME = "待确认" });
            ParamStatusList.Add(new SYS_PARAMS { PARAM_CODE = "New", PARAM_NAME = "已确认" });
            ParamStatusList.Add(new SYS_PARAMS { PARAM_CODE = "HangUp", PARAM_NAME = "挂起" });
            ParamStatusList.Add(new SYS_PARAMS { PARAM_CODE = "Exetas", PARAM_NAME = "盘点中" });
            ParamStatusList.Add(new SYS_PARAMS { PARAM_CODE = "Over", PARAM_NAME = "已盘点" });
            ParamStatusList.Add(new SYS_PARAMS { PARAM_CODE = "Exereq", PARAM_NAME = "请求创建" });
            ParamStatusList.Add(new SYS_PARAMS { PARAM_CODE = "Cancel", PARAM_NAME = "取消" });
            ViewData["ParamStatusList"] = ParamStatusList;

            //响应状态
            IList<SYS_PARAMS> RespondState = _paramHelper.GetSysParams("RespondState");
            ViewBag.RespondState = RespondState;

            return View();
        }

        /// <summary>
        /// 查询MaterBar数据
        /// </summary>
        /// <param name="viewModel">The view model.</param>
        /// <returns>IActionResult.</returns>
        [HttpPost]
        public override IActionResult Query(ViewModel viewModel)
        {
            viewModel.PageSize = 100;
            Expression<Func<EFWMS_MATERIALBARCODE, bool>> predicate = ExpressionHelper.True<EFWMS_MATERIALBARCODE>();
            EFWMS_MATERIALBARCODE MaterBarModel = new EFWMS_MATERIALBARCODE();

            predicate = predicate.And(m => m.CONTAINER_TYPE.Equals("50"));
            
            if (!string.IsNullOrEmpty(viewModel.JsonModel1))
            {
                MaterBarModel = JsonConvert.DeserializeObject<EFWMS_MATERIALBARCODE>(viewModel.JsonModel1);
            }
            //if (string.IsNullOrEmpty(MaterBarModel.STATUS))
            //{
            //    predicate = predicate.And(m => m.STATUS.Equals("Confirm"));
            //}

            if (!string.IsNullOrEmpty(MaterBarModel.STATUS))
            {
                if (MaterBarModel.STATUS == "All")
                {

                }
                else
                {
                    predicate = predicate.And(m => m.STATUS.Equals(MaterBarModel.STATUS));
                }
            }
            if (!string.IsNullOrEmpty(MaterBarModel.CONTAINER_NO))
            {
                predicate = predicate.And(m => m.CONTAINER_NO.Contains(MaterBarModel.CONTAINER_NO));
            }
            if (!string.IsNullOrEmpty(MaterBarModel.CONTAINER_ID))
            {
                predicate = predicate.And(m => m.CONTAINER_ID.Contains(MaterBarModel.CONTAINER_ID));
            }
            if (!string.IsNullOrEmpty(MaterBarModel.MATERIAL_CODE))
            {
                predicate = predicate.And(m => m.MATERIAL_CODE.Contains(MaterBarModel.MATERIAL_CODE));
            }

            predicate = predicate.And(m => m.DATE_CREATE >= viewModel.StartDate && m.DATE_CREATE <= viewModel.EndDate);

            int TotalCount = _dbContext.EFWMS_MATERIALBARCODE.Where(predicate).Count();

            var materBarList = _dbContext.EFWMS_MATERIALBARCODE.Where(predicate).ToList();
            var container = _dbContext.EFWMS_CONTAINER.ToList();
            var taskList = _dbContext.EFWMS_CARRYTASK.Where(m => m.BEGIN_TIME > viewModel.StartDate && m.WCSSOURCE != "" && m.WCSSOURCE != null).ToList();
            var materBarInfos = (from materBar in materBarList
                                 join task in taskList on materBar.CONTAINER_ID equals task.WCSSOURCE into materTask
                                 from mater in materTask.DefaultIfEmpty()
                                 join con in container on materBar.CONTAINER_NO equals con.RELATE_NO into conmaterTask
                                 from conmater in conmaterTask.DefaultIfEmpty()
                                 select new
                                 {
                                     materBar,
                                     TaskNum = mater == null ? "" : mater.TASKNUM.ToString(),
                                     Location = conmater == null ? "0" : conmater.LOCATION_NO,
                                     Sort = conmater == null ? 0 : conmater.SORT
                                 }).ToList();


            var ReqList = materBarInfos.OrderBy(b => b.Location).ThenBy(m=>m.Sort).Skip((viewModel.Page - 1) * viewModel.PageSize).Take(viewModel.PageSize).ToList<dynamic>();
            QueryPageResult<dynamic> pageList = new QueryPageResult<dynamic> { List = ReqList, PageSetting = new QueryPage(TotalCount, viewModel.Page, viewModel.PageSize) };
            return Json(pageList);
        }


        /// <summary>
        /// 获取当前任务的交互日志信息
        /// </summary>
        /// <param name="TaskNo">The task no.</param>
        /// <returns>JsonResult.</returns>
        [HttpPost]
        public JsonResult QueryTaskLog(string TaskNo)
        {
            var LogList = (from log in _dbContext.EFWCS_EQUIPLOG
                           where log.EQUIP_NAME.Equals(TaskNo)
                           select log
                           ).ToList();

            return Json(LogList);
        }

        /// <summary>
        /// 确认
        /// </summary>
        /// <param name="model">The model.</param>
        /// <returns>IActionResult.</returns>
        [HttpPost]
        public override IActionResult Affirm(ViewModel model)
        {
            lock (m_myLock)
            {
                string[] taskIdArr = model.Id.Split(',');
                try
                {
                    var materBarList = this._containerHelper.GetMaterBarCodeForTaskIdArr(taskIdArr).OrderBy(m => m.BARCODE_ID);
                    foreach (var item in materBarList)
                    {
                        if (item.STATUS == "New")
                        {
                            continue;
                        }
                        item.STATUS = "New";
                        item.CHANGED_ID = User.Identity.Name;
                        item.CHANGED_NAME = User.Claims.ToList()[1].Value;
                        item.DATE_CHANGED = _dbValue.GetDbTime();
                        item.REMARK = "WMSInventory";
                    }
                    this._dbContext.SaveChanges();
                    return Json(new ReturnMessage(true, "已启动任务执行！"));

                }
                catch (Exception ex)
                {
                    return Json(new ReturnMessage(true, ex.Message));
                }
            }
        }

        /// <summary>
        /// 取消
        /// </summary>
        /// <param name="model">The model.</param>
        /// <returns>IActionResult.</returns>
        [HttpPost]
        public override IActionResult Cancel(ViewModel model)
        {
            string[] TaskId = model.Id.Split(',');
            string OPMesg = model.JsonModel1;
            var MaterBarList = _dbContext.EFWMS_MATERIALBARCODE.Where(m => TaskId.Contains(m.BARCODE_ID)).ToList();

            foreach (EFWMS_MATERIALBARCODE macode in MaterBarList)
            {
                macode.STATUS = "Cancel";
                macode.CHANGED_ID = User.Identity.Name;
                macode.CHANGED_NAME = User.Claims.ToList()[1].Value;
                macode.DATE_CHANGED = _dbValue.GetDbTime();
                macode.REMARK = OPMesg;
            }
            _dbContext.SaveChanges();
            return Json(new ReturnMessage(true, "任务状态更新成功！"));
        }

        /// <summary>
        /// 完成
        /// </summary>
        /// <param name="model">The model.</param>
        /// <returns>IActionResult.</returns>
        [HttpPost]
        public override IActionResult Finish(ViewModel model)
        {
            string[] TaskId = model.Id.Split(',');
            string OPMesg = model.JsonModel1;
            var MaterBarList = _dbContext.EFWMS_MATERIALBARCODE.Where(m => TaskId.Contains(m.BARCODE_ID)).ToList();

            foreach (EFWMS_MATERIALBARCODE macode in MaterBarList)
            {
                macode.STATUS = "Over";
                macode.CHANGED_ID = User.Identity.Name;
                macode.CHANGED_NAME = User.Claims.ToList()[1].Value;
                macode.DATE_CHANGED = _dbValue.GetDbTime();
                macode.REMARK = OPMesg;
            }
            _dbContext.SaveChanges();
            return Json(new ReturnMessage(true, "任务状态更新成功！"));
        }

        /// <summary>
        /// 子页面
        /// </summary>
        /// <param name="Id">The identifier.</param>
        /// <returns>Task&lt;IActionResult&gt;.</returns>
        public override async Task<IActionResult> IndexDetail(string Id)
        {
            return View();
        }


        /// <summary>
        /// 手动上报任务状态
        /// </summary>
        /// <param name="viewModel">The view model.</param>
        /// <returns>JsonResult.</returns>
        [HttpPost]
        public JsonResult ManualReportTaskState(ViewModel viewModel)
        {
            EFWMS_MATERIALBARCODE MaterBarModel = new EFWMS_MATERIALBARCODE();
            if (!string.IsNullOrEmpty(viewModel.JsonModel1))
            {
                MaterBarModel = JsonConvert.DeserializeObject<EFWMS_MATERIALBARCODE>(viewModel.JsonModel1);
            }

            var currentMaterBar = _dbContext.EFWMS_MATERIALBARCODE.FirstOrDefault(m => m.CONTAINER_ID == MaterBarModel.CONTAINER_ID);

            if (viewModel.Status == "40")
            {
                currentMaterBar.STATUS = "Execut";
                currentMaterBar.CHANGED_ID = User.Identity.Name;
                currentMaterBar.CHANGED_NAME = User.Claims.ToList()[1].Value;
                currentMaterBar.DATE_CHANGED = _dbValue.GetDbTime();
                currentMaterBar.REMARK = "手动上报叉取成功。";
            }

            if (viewModel.Status == "70")
            {
                currentMaterBar.STATUS = "Over";
                currentMaterBar.CHANGED_ID = User.Identity.Name;
                currentMaterBar.CHANGED_NAME = User.Claims.ToList()[1].Value;
                currentMaterBar.DATE_CHANGED = _dbValue.GetDbTime();
                currentMaterBar.REMARK = "手动上报叉取失败。";
            }

            if (viewModel.Status == "50")
            {
                currentMaterBar.STATUS = "Over";
                currentMaterBar.CHANGED_ID = User.Identity.Name;
                currentMaterBar.CHANGED_NAME = User.Claims.ToList()[1].Value;
                currentMaterBar.DATE_CHANGED = _dbValue.GetDbTime();
                currentMaterBar.REMARK = "手动上报任务完成。";
            }

            if (viewModel.Status == "100")
            {
                currentMaterBar.STATUS = "Cancel";
                currentMaterBar.CHANGED_ID = User.Identity.Name;
                currentMaterBar.CHANGED_NAME = User.Claims.ToList()[1].Value;
                currentMaterBar.DATE_CHANGED = _dbValue.GetDbTime();
                currentMaterBar.REMARK = "手动上报取消。";
            }

            Dictionary<string, object> inParam = new Dictionary<string, object>();
            inParam.Add("p_warehouse_loc_id", "WHZHN0001");
            inParam.Add("p_task_num", MaterBarModel.CONTAINER_ID);
            inParam.Add("p_task_type", MaterBarModel.CONTAINER_TYPE);
            inParam.Add("p_lpn", MaterBarModel.CONTAINER_NO);
            inParam.Add("p_finishdatetime", DateTime.Now.ToString());
            inParam.Add("p_location_no", "110");
            inParam.Add("p_status", viewModel.Status);
            inParam.Add("p_carrier_id", viewModel.Id);
            inParam.Add("p_errormessage", "");
            inParam.Add("p_language_code", "ZH");
            inParam.Add("p_user_id", "-1");
            try
            {
                string[] sysParam = new string[] { "dcs.whm.enfon.webservice", "setTaskStatus" };
                Dictionary<string, string> outParam = new Dictionary<string, string>();
                outParam = DCSAPICallHelper.DCSAPICall(sysParam, inParam);
                string status = outParam.ContainsKey("x_status") && outParam["x_status"] != null ? outParam["x_status"].ToString() : string.Empty;
                string msg = outParam.ContainsKey("x_message") && outParam["x_message"] != null ? outParam["x_message"].ToString() : string.Empty;

                EFWCS_EQUIPLOG log = new EFWCS_EQUIPLOG();
                if (viewModel.Status == "40")
                    log.LOG_TYPE = "EnfonMsg_0010";
                if (viewModel.Status == "50")
                    log.LOG_TYPE = "EnfonMsg_0012";
                if (viewModel.Status == "70")
                    log.LOG_TYPE = "EnfonMsg_0011";

                if (string.IsNullOrEmpty(viewModel.Id))
                {
                    viewModel.Id = "";
                }

                string tempid = string.Empty;
                _dbValue.GetUniqueID("LOG_ID", out tempid);
                log.LOG_ID = tempid;
                log.LOGINFO = status + " " + msg;
                log.DATE_START = _dbValue.GetDbTime();
                log.DATE_END = _dbValue.GetDbTime();
                log.EQUIP_ID = MaterBarModel.CONTAINER_NO;
                log.EQUIP_NAME = MaterBarModel.CONTAINER_ID;
                log.EQUIP_TYPE = MaterBarModel.CONTAINER_TYPE;
                log.OPERATOR_ID = viewModel.Status;
                log.LOCATION_NO = viewModel.Id == "undefined" ? "":viewModel.Id;
                _dbContext.EFWCS_EQUIPLOG.Add(log);
                _dbContext.SaveChanges();

                return Json(new ReturnMessage(bool.Parse(outParam["isSuccess"]), outParam["exMessage"]));

            }
            catch (Exception ex)
            {
                return Json(new ReturnMessage(true, "手动上报状态失败"));
            }
        }

        /// <summary>
        /// 新增数据。
        /// </summary>
        /// <param name="model">新增数据实体。</param>
        /// <returns>返回操作结果。</returns>
        /// <exception cref="NotImplementedException"></exception>
        public override IActionResult Add(ViewModel model)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// 编辑数据。
        /// </summary>
        /// <param name="model">编辑数据实体。</param>
        /// <returns>返回操作结果。</returns>
        /// <exception cref="NotImplementedException"></exception>
        public override IActionResult Edit(ViewModel model)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// 删除数据。
        /// </summary>
        /// <param name="model">删除数据实体。</param>
        /// <returns>返回操作结果。</returns>
        /// <exception cref="NotImplementedException"></exception>
        public override IActionResult Delete(ViewModel model)
        {
            throw new NotImplementedException();
        }
    }
}