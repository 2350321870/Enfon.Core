// ***********************************************************************
// Assembly         : Enfon_Web
// Author           : 顾勤超
// Created          : 05-27-2019
//
// Last Modified By : 顾勤超
// Last Modified On : 10-08-2019
// ***********************************************************************
// <copyright file="ScheReplenishmentOutStockController.cs" company="Enfon_Web">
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
using Enfon.Web.Utility;
using Enfon.Wms.General.SysHelper;
using Enfon_Web.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;

namespace Enfon_Web.Controllers
{
    /// <summary>
    /// 表示补货出库的业务逻辑。
    /// </summary>
    /// <seealso cref="Enfon_Web.BaseController{Enfon_Web.Models.ViewModel}" />
    public class ScheReplenishmentOutStockController : BaseController<ViewModel>
    {

        private DBEntities _dbContext;
        private IDbValue _dbValue;
        private ILocTypeHelper _locTypeHelper;
        private UserData _userData;
        private IParamHelper _paramHelper;
        private readonly IConfiguration m_Config;
        private static readonly object _syncLock = new object();

        private static readonly Dictionary<string, string> taskTypeDic = new Dictionary<string, string>
            {
                { "10", "MJ"},
                { "30", "PKMJ"},
                { "31", "YKMJ"},
                { "50", "COMJ"}
            };


        /// <summary>
        /// Initializes a new instance of the <see cref="ScheReplenishmentOutStockController"/> class.
        /// </summary>
        /// <param name="dbContext">The database context.</param>
        /// <param name="paramHelper">The parameter helper.</param>
        /// <param name="dbValue">The database value.</param>
        /// <param name="locTypeHelper">The loc type helper.</param>
        /// <param name="userData">The user data.</param>
        public ScheReplenishmentOutStockController(DBEntities dbContext, IParamHelper paramHelper,
            IDbValue dbValue, ILocTypeHelper locTypeHelper, UserData userData, IConfiguration config)
        {
            _dbContext = dbContext;
            _dbValue = dbValue;
            _locTypeHelper = locTypeHelper;
            _userData = userData;
            _paramHelper = paramHelper;
            m_Config = config;
        }

        /// <summary>
        /// 主页面
        /// </summary>
        /// <returns>Task&lt;IActionResult&gt;.</returns>
        public override async Task<IActionResult> Index()
        {
            //任务类型
            //Y/N/List
            IList<EFWMS_BUSSINESS> BussList = new List<EFWMS_BUSSINESS>();
            BussList.Add(new EFWMS_BUSSINESS { BUSSINESS_ID = "10", BUSSINESS_NAME = "自动入库" });
            BussList.Add(new EFWMS_BUSSINESS { BUSSINESS_ID = "20", BUSSINESS_NAME = "人工入库" });
            BussList.Add(new EFWMS_BUSSINESS { BUSSINESS_ID = "30", BUSSINESS_NAME = "补货出库" });
            BussList.Add(new EFWMS_BUSSINESS { BUSSINESS_ID = "31", BUSSINESS_NAME = "移库出库" });
            BussList.Add(new EFWMS_BUSSINESS { BUSSINESS_ID = "40", BUSSINESS_NAME = "发料出库" });
            ViewData["BussList"] = BussList;

            //上报类型
            IList<SYS_PARAMS> ParamList = new List<SYS_PARAMS>();
            ParamList.Add(new SYS_PARAMS { PARAM_CODE = "1", PARAM_NAME = "叉取成功" });
            ParamList.Add(new SYS_PARAMS { PARAM_CODE = "0", PARAM_NAME = "叉取失败" });
            ParamList.Add(new SYS_PARAMS { PARAM_CODE = "2", PARAM_NAME = "任务结束" });
            ViewData["ParamList"] = ParamList;

            //任务状态
            IList<SYS_PARAMS> ParamStatusList = new List<SYS_PARAMS>();
            ParamStatusList.Add(new SYS_PARAMS { PARAM_CODE = "New", PARAM_NAME = "新增" });
            ParamStatusList.Add(new SYS_PARAMS { PARAM_CODE = "Exepile", PARAM_NAME = "叉取" });
            ParamStatusList.Add(new SYS_PARAMS { PARAM_CODE = "Execut", PARAM_NAME = "正在入库" });
            ParamStatusList.Add(new SYS_PARAMS { PARAM_CODE = "Exetas", PARAM_NAME = "正在出库" });
            ParamStatusList.Add(new SYS_PARAMS { PARAM_CODE = "Exeerr", PARAM_NAME = "任务失败" });
            ParamStatusList.Add(new SYS_PARAMS { PARAM_CODE = "Exereq", PARAM_NAME = "请求创建" });
            ParamStatusList.Add(new SYS_PARAMS { PARAM_CODE = "Over", PARAM_NAME = "结束" });
            ParamStatusList.Add(new SYS_PARAMS { PARAM_CODE = "Hangup", PARAM_NAME = "挂起" });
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
            string a = viewModel.JsonModel1;
            try
            {
                Expression<Func<EFWMS_MATERIALBARCODE, bool>> predicate = ExpressionHelper.True<EFWMS_MATERIALBARCODE>();
                EFWMS_MATERIALBARCODE MaterBarModel = new EFWMS_MATERIALBARCODE();
                predicate = predicate.And(m => m.CONTAINER_TYPE != "50");
                if (!string.IsNullOrEmpty(viewModel.JsonModel1))
                {
                    MaterBarModel = JsonConvert.DeserializeObject<EFWMS_MATERIALBARCODE>(viewModel.JsonModel1);
                }
                if (!string.IsNullOrEmpty(MaterBarModel.CONTAINER_TYPE))
                {
                    predicate = predicate.And(m => m.CONTAINER_TYPE.Equals(MaterBarModel.CONTAINER_TYPE));
                }
                if (!string.IsNullOrEmpty(MaterBarModel.STATUS))
                {
                    predicate = predicate.And(m => m.STATUS.Equals(MaterBarModel.STATUS));
                }
                if (!string.IsNullOrEmpty(MaterBarModel.CONTAINER_ID))
                {
                    predicate = predicate.And(m => m.CONTAINER_ID.Contains(MaterBarModel.CONTAINER_ID));
                }
                if (!string.IsNullOrEmpty(MaterBarModel.CONTAINER_NO))
                {
                    predicate = predicate.And(m => m.CONTAINER_NO.Contains(MaterBarModel.CONTAINER_NO));
                }
                if (!string.IsNullOrEmpty(MaterBarModel.MATERIAL_CODE))
                {
                    predicate = predicate.And(m => m.MATERIAL_CODE.Contains(MaterBarModel.MATERIAL_CODE));
                }
                predicate = predicate.And(m => m.DATE_CREATE >= viewModel.StartDate && m.DATE_CREATE <= viewModel.EndDate);

                int TotalCount = _dbContext.EFWMS_MATERIALBARCODE.Where(predicate).Count();

                var materBarList = _dbContext.EFWMS_MATERIALBARCODE.Where(predicate).ToList();
                var taskList = _dbContext.EFWMS_CARRYTASK.Where(m => m.BEGIN_TIME > viewModel.StartDate && m.WCSSOURCE != "" && m.WCSSOURCE != null).ToList();
                var materBarInfos = (from materBar in materBarList
                                     join task in taskList on materBar.CONTAINER_ID equals task.WCSSOURCE into materTask
                                     from mater in materTask.DefaultIfEmpty()
                                     select new
                                     {
                                         materBar,
                                         TaskNum = mater == null ? "" : mater.TASKNUM.ToString()
                                     }).ToList();
                var ReqList = materBarInfos.OrderByDescending(b => b.materBar.DATE_CREATE).Skip((viewModel.Page - 1) * viewModel.PageSize).Take(viewModel.PageSize).ToList<dynamic>();
                QueryPageResult<dynamic> pageList = new QueryPageResult<dynamic> { List = ReqList, PageSetting = new QueryPage(TotalCount, viewModel.Page, viewModel.PageSize) };
                return Json(pageList);
            }
            catch (Exception ex)
            {
                return Json(new { exMsg = $"{ex.Message}\r\n{ex.StackTrace}", tag = a });
            }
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
            string[] TaskId = model.Id.Split(',');
            string OPMesg = model.JsonModel1;
            var MaterBarList = _dbContext.EFWMS_MATERIALBARCODE.Where(m => TaskId.Contains(m.BARCODE_ID)).ToList();

            foreach (EFWMS_MATERIALBARCODE macode in MaterBarList)
            {
                macode.STATUS = "New";
                macode.CHANGED_ID = User.Identity.Name;
                macode.CHANGED_NAME = User.Claims.ToList()[1].Value;
                macode.DATE_CHANGED = _dbValue.GetDbTime();
                macode.REMARK = OPMesg;
            }
            _dbContext.SaveChanges();

            return Json(new ReturnMessage(true, "任务状态更新成功！"));
        }

        /// <summary>
        /// 取消
        /// </summary>
        /// <param name="model">The model.</param>
        /// <returns>IActionResult.</returns>
        [HttpPost]
        public override IActionResult Cancel(ViewModel model)
        {
            lock (_syncLock)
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

                    //反馈DCS任务取消状态。
                    Dictionary<string, object> inParam = new Dictionary<string, object>();
                    inParam.Add("p_warehouse_loc_id", "WHZHN0001");
                    inParam.Add("p_task_num", macode.CONTAINER_ID);
                    inParam.Add("p_task_type", macode.CONTAINER_TYPE);
                    inParam.Add("p_lpn", macode.CONTAINER_NO);
                    inParam.Add("p_finishdatetime", DateTime.Now.ToString());
                    inParam.Add("p_location_no", "110");
                    inParam.Add("p_status", "100");
                    inParam.Add("p_carrier_id", "");
                    inParam.Add("p_errormessage", "");
                    inParam.Add("p_language_code", "ZH");
                    inParam.Add("p_user_id", "-1");

                    string[] sysParam = new string[] { "dcs.whm.enfon.webservice", "setTaskStatus" };
                    Dictionary<string, string> outParam = new Dictionary<string, string>();
                    outParam = DCSAPICallHelper.DCSAPICall(sysParam, inParam);
                    string status = outParam.ContainsKey("isSuccess") && outParam["isSuccess"] != null ? outParam["isSuccess"].ToString() : string.Empty;
                    string msg = outParam.ContainsKey("exMessage") && outParam["exMessage"] != null ? outParam["exMessage"].ToString() : string.Empty;

                    EFWCS_EQUIPLOG log = new EFWCS_EQUIPLOG();
                    string tempid = string.Empty;
                    _dbValue.GetUniqueID("LOG_ID", out tempid);
                    log.LOG_ID = tempid;
                    log.LOGINFO = outParam.ContainsKey("") + " " + msg;
                    log.LOG_TYPE = "EnfonMsg_0010";
                    log.DATE_START = _dbValue.GetDbTime();
                    log.DATE_END = _dbValue.GetDbTime();
                    log.EQUIP_ID = macode.CONTAINER_NO;
                    log.EQUIP_NAME = macode.CONTAINER_ID;
                    log.EQUIP_TYPE = macode.CONTAINER_TYPE;
                    log.OPERATOR_ID = "100";
                    log.LOCATION_NO = "";
                    _dbContext.EFWCS_EQUIPLOG.Add(log);
                }
                _dbContext.SaveChanges();
                return Json(new ReturnMessage(true, "任务状态更新成功！"));
            }
        }

        /// <summary>
        /// 完成
        /// </summary>
        /// <param name="model">The model.</param>
        /// <returns>IActionResult.</returns>
        [HttpPost]
        public override IActionResult Finish(ViewModel model)
        {
            lock (_syncLock)
            {
                string[] TaskId = model.Id.Split(',');
                string OPMesg = model.JsonModel1;
                var MaterBarList = _dbContext.EFWMS_MATERIALBARCODE.Where(m => TaskId.Contains(m.BARCODE)).ToList();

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
            if (viewModel.Status == "2") viewModel.Status = "";

            EFWMS_MATERIALBARCODE MaterBarModel = null;
            if (!string.IsNullOrEmpty(viewModel.JsonModel1))
            {
                MaterBarModel = JsonConvert.DeserializeObject<EFWMS_MATERIALBARCODE>(viewModel.JsonModel1) ?? new EFWMS_MATERIALBARCODE();
            }
            var currentMaterBar = _dbContext.EFWMS_MATERIALBARCODE.FirstOrDefault(m => m.CONTAINER_ID == MaterBarModel.CONTAINER_ID);
            if (viewModel.Status == "1")
            {
                currentMaterBar.STATUS = "Execut";
                currentMaterBar.CHANGED_ID = User.Identity.Name;
                currentMaterBar.CHANGED_NAME = User.Claims.ToList()[1].Value;
                currentMaterBar.DATE_CHANGED = _dbValue.GetDbTime();
                currentMaterBar.REMARK = "手动上报“叉取成功”。";
            }
            else if (viewModel.Status == "0")
            {
                currentMaterBar.STATUS = "Over";
                currentMaterBar.CHANGED_ID = User.Identity.Name;
                currentMaterBar.CHANGED_NAME = User.Claims.ToList()[1].Value;
                currentMaterBar.DATE_CHANGED = _dbValue.GetDbTime();
                currentMaterBar.REMARK = "手动上报“叉取失败”。";
            }
            else
            {
                currentMaterBar.STATUS = "Over";
                currentMaterBar.CHANGED_ID = User.Identity.Name;
                currentMaterBar.CHANGED_NAME = User.Claims.ToList()[1].Value;
                currentMaterBar.DATE_CHANGED = _dbValue.GetDbTime();
                currentMaterBar.REMARK = "手动上报“任务完成”。";
            }

            string location;
            if (viewModel.Status != "")//叉取成功为1，叉取失败为0，任务结束为空白字符串
            {
                location = m_Config.GetSection("AppSettings").GetSection("FeedbackPosition").Value;
            }
            else if (MaterBarModel.CONTAINER_TYPE == "10" || MaterBarModel.CONTAINER_TYPE == "50")
            {
                location = MaterBarModel.DESTINATION;
            }
            else
            {
                List<SYS_PARAMS> locations = _dbContext.SYS_PARAMS
                    .Where(p => p.SYS_ID == "130" && p.PARAM_VALUE == viewModel.Id)
                    .ToList();
                if (locations.Count != 1)
                {
                    return Json(new ReturnMessage(false, $"通过载具号{viewModel.Id}查到{locations.Count}条可用站台数据，请检查！"));
                }
                location = locations[0].PARAM_CODE;
                if (locations[0].USESTATE != "N") locations[0].USESTATE = "N";
            }

            LPNArrive lpnArrive = new LPNArrive
            {
                TaskNumber = MaterBarModel.CONTAINER_ID,
                TaskType = taskTypeDic[MaterBarModel.CONTAINER_TYPE],
                CarrierNumber = MaterBarModel.CONTAINER_NO,
                ExecuteStatus = viewModel.Status,
                Location = location
            };
            HuaweiBaseModel huaweiBaseModel = new HuaweiBaseModel
            {
                ReqCode = Guid.NewGuid().ToString(),
                ReqTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                WarehouseId = m_Config.GetSection("AppSettings").GetSection("WareHouseId").Value,
                Params = new List<LPNArrive> { lpnArrive }
            };
            try
            {
                string enfonApiLpnArriveUrl = (from t in _dbContext.SYS_PARAMS
                                               join n in _dbContext.SYS_PARAM_CLASS on t.SYS_ID equals n.SYS_ID
                                               orderby n.SYS_ID
                                               where "2000201" == t.SYS_PARAM_ID && t.USESTATE == "Y"
                                               select t.PARAM_VALUE).FirstOrDefault();
                string json = JsonConvert.SerializeObject(huaweiBaseModel);
                string result = HttpHelper.PostData(enfonApiLpnArriveUrl, json, "application/json;charset=UTF-8", null, null);
                HWResultBean resultBean = JsonConvert.DeserializeObject<HWResultBean>(result);


                _dbValue.GetUniqueID("LOG_ID", out string tempid);
                EFWCS_EQUIPLOG log = new EFWCS_EQUIPLOG
                {
                    LOG_ID = tempid,
                    LOG_TYPE = viewModel.Status == "1" ? "EnfonMsg_0010" :
                        viewModel.Status == "0" ? "EnfonMsg_0011" : "EnfonMsg_0012",
                    LOGINFO = $"{resultBean.ResultMsg}",
                    DATE_START = _dbValue.GetDbTime(),
                    DATE_END = _dbValue.GetDbTime(),
                    EQUIP_ID = MaterBarModel.CONTAINER_NO,
                    EQUIP_NAME = MaterBarModel.CONTAINER_ID,
                    EQUIP_TYPE = MaterBarModel.CONTAINER_TYPE,
                    OPERATOR_ID = viewModel.Status == "1" ? "40" : viewModel.Status == "0" ? "70" : "50",
                    LOCATION_NO = viewModel.Id == "undefined" ? "" : viewModel.Id
                };
                _dbContext.EFWCS_EQUIPLOG.Add(log);

                EFWMS_CARRYTASK task = _dbContext.EFWMS_CARRYTASK
                    .Where(c => c.WCSSOURCE == currentMaterBar.CONTAINER_ID).FirstOrDefault();
                if (task != null && task.DIRECTION == "Out" && viewModel.Status == "")
                {
                    task.STATUS = "Over";
                    task.REMARK = "WMS手动上报DCS任务结束，因而把WCS中的任务结束";
                }

                _dbContext.SaveChanges();
                return Json(new ReturnMessage(true, "手动上报状态成功"));
            }
            catch (Exception ex)
            {
                return Json(new ReturnMessage(true, $"手动上报状态失败：{ex.Message}"));
            }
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
        /// 编辑方法
        /// </summary>
        /// <param name="model">The model.</param>
        /// <returns>IActionResult.</returns>
        /// <exception cref="NotImplementedException"></exception>
        public override IActionResult Edit(ViewModel model)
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
    }
}