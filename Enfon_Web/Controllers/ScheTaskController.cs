// ***********************************************************************
// Assembly         : Enfon_Web
// Author           : 顾勤超
// Created          : 05-27-2019
//
// Last Modified By : 顾勤超
// Last Modified On : 06-04-2019
// ***********************************************************************
// <copyright file="ScheTaskController.cs" company="Enfon_Web">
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
using Enfon.Wms.General.SysHelper;
using Enfon.Wms.General.SysHelper.EFwms;
using Enfon_Web.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;

namespace Enfon_Web.Controllers
{
    /// <summary>
    /// Class ScheTaskController.
    /// </summary>
    /// <seealso cref="Enfon_Web.BaseController{Enfon_Web.Models.ViewModel}" />
    public class ScheTaskController : BaseController<ViewModel>
    {
        /// <summary>
        /// The database context
        /// </summary>
        private DBEntities _dbContext;
        /// <summary>
        /// The database value
        /// </summary>
        private IDbValue _dbValue;
        /// <summary>
        /// The application settings
        /// </summary>
        private AppSettings _appSettings;
        /// <summary>
        /// The request helper
        /// </summary>
        private IRequestHelper _requestHelper;
        /// <summary>
        /// The carry task helper
        /// </summary>
        private ICarryTaskHelper _carryTaskHelper;
        /// <summary>
        /// The parameter helper
        /// </summary>
        private IParamHelper _paramHelper;
        /// <summary>
        /// The carry task
        /// </summary>
        private object carryTask;

        /// <summary>
        /// Initializes a new instance of the <see cref="ScheTaskController"/> class.
        /// </summary>
        /// <param name="dbContext">The database context.</param>
        /// <param name="dbValue">The database value.</param>
        /// <param name="appSettings">The application settings.</param>
        /// <param name="requestHelper">The request helper.</param>
        /// <param name="carryTaskHelper">The carry task helper.</param>
        /// <param name="paramHelper">The parameter helper.</param>
        public ScheTaskController(DBEntities dbContext, IDbValue dbValue, IOptionsMonitor<AppSettings> appSettings, IRequestHelper requestHelper,ICarryTaskHelper carryTaskHelper,IParamHelper paramHelper)
        {
            _dbContext = dbContext;
            _dbValue = dbValue;
            _appSettings = appSettings.CurrentValue;
            _requestHelper = requestHelper;
            _carryTaskHelper = carryTaskHelper;
            _paramHelper = paramHelper;
        }

        /// <summary>
        /// 任务维护主界面
        /// </summary>
        /// <returns>Task&lt;IActionResult&gt;.</returns>
        public override async Task<IActionResult> Index()
        {
            var BussinessData = await _dbContext.EFWMS_BUSSINESS.Where(t => t.STATUS == "Y").ToListAsync();
            ViewBag.BussinessData = BussinessData;

            //var TaskState = _paramHelper.GetSysParams("TaskState");
            //ViewBag.TaskState = TaskState;

            List<OptionModel> StateList = new List<OptionModel> {
                new OptionModel{ Code = "New",Name="新任务"},
                new OptionModel{ Code = "Doing",Name="处理中"},
                new OptionModel{ Code = "Cancel",Name="取消"},
                new OptionModel{ Code = "Abort",Name="终止"},
                new OptionModel{ Code = "Over",Name="结束"}
            };

            ViewBag.TaskState = StateList;

            return View();
        }

        /// <summary>
        /// 任务维护详细界面
        /// </summary>
        /// <param name="Id">The identifier.</param>
        /// <returns>Task&lt;IActionResult&gt;.</returns>
        public override async Task<IActionResult> IndexDetail(string Id)
        {
            var result = await _dbContext.EFWMS_CARRYTASK.Where(t => t.TASKNUM == int.Parse(Id)).FirstOrDefaultAsync();
            return View(result);
        }

        /// <summary>
        /// 任务维护信息查询
        /// </summary>
        /// <param name="viewModel">The view model.</param>
        /// <returns>IActionResult.</returns>
        [HttpPost]
        public override IActionResult Query(ViewModel viewModel)
        {
            DateTime temptime = DateTime.Parse("0001/1/1 0:00:00");
            Expression<Func<EFWMS_CARRYTASK, bool>> predicate = ExpressionHelper.True<EFWMS_CARRYTASK>();

            ViewTaskModel TaskModel = new ViewTaskModel();
            if (!string.IsNullOrEmpty(viewModel.JsonModel1))
            {
                TaskModel = JsonConvert.DeserializeObject<ViewTaskModel>(viewModel.JsonModel1);
            }
            if (!string.IsNullOrEmpty(TaskModel.TASKNUM))
            {
                predicate = predicate.And(m => m.TASKNUM.Equals(int.Parse(TaskModel.TASKNUM)));
            }
            if (!string.IsNullOrEmpty(TaskModel.CONTAINER_NUM))
            {
                predicate = predicate.And(m => m.CONTAINER_NUM.Equals(TaskModel.CONTAINER_NUM));
            }

            if (!string.IsNullOrEmpty(TaskModel.BILL_NO))
            {
                predicate = predicate.And(m => m.BILL_NO.Equals(TaskModel.BILL_NO));
            }

            if (!string.IsNullOrEmpty(TaskModel.BUSSINESS_ID))
            {
                predicate = predicate.And(m => m.BUSSINESS_ID.Equals(TaskModel.BUSSINESS_ID));
            }

            if (!string.IsNullOrEmpty(TaskModel.SOURCE))
            {
                predicate = predicate.And(m => m.SOURCE.Equals(TaskModel.SOURCE));
            }
            if (!string.IsNullOrEmpty(TaskModel.DESTINATION))
            {
                predicate = predicate.And(m => m.DESTINATION.Equals(TaskModel.DESTINATION));
            }
            if (viewModel.StartDate != temptime && viewModel.EndDate != temptime)
            {
               predicate = predicate.And(m => m.CREATE_TIME >= DateTime.Parse(viewModel.StartDate.ToString("yyyy-MM-dd") + " 00:00:01") && m.CREATE_TIME <= DateTime.Parse(viewModel.EndDate.ToString("yyyy-MM-dd") + " 23:59:59"));
            }

            if (!string.IsNullOrEmpty(TaskModel.STATUS))
            {
                if (TaskModel.STATUS == "New")
                {
                    predicate = predicate.And(m => m.STATUS.Equals("New"));
                }
                else if (TaskModel.STATUS == "Doing")
                {
                    predicate = predicate.And(m => m.STATUS.Equals("ReadyStart") || m.STATUS.Equals("SegmentNew") || m.STATUS.Equals("SegmentDoing") || m.STATUS.Equals("SegmentLoaded") || m.STATUS.Equals("SegmentUnLoaded") || m.STATUS.Equals("SegmentOver"));
                }
                else
                {
                    predicate = predicate.And(m => m.STATUS.Equals(TaskModel.STATUS));
                }
            }

            int DoingCount = 0;
            int TotalCount = _dbContext.EFWMS_CARRYTASK.Where(predicate).Count();

            var pageDataList = (from t in _dbContext.EFWMS_CARRYTASK.Where(predicate)
                                join task_Status in _dbContext.SYS_PARAMS on t.STATUS equals task_Status.PARAM_CODE into md
                                from mdi in md.DefaultIfEmpty()
                                join bussiness in _dbContext.EFWMS_BUSSINESS on t.BUSSINESS_ID equals bussiness.BUSSINESS_ID into mb
                                from mbi in mb.DefaultIfEmpty()
                                where mdi.SYS_ID.Equals("101")
                                orderby t.CREATE_TIME
                                select new
                                {
                                   bussinessName = mbi.BUSSINESS_NAME,
                                   task_Status = mdi.PARAM_NAME,
                                   CarryTask = t,
                                }).OrderByDescending(b => b.CarryTask.CREATE_TIME).Skip((viewModel.Page - 1) * viewModel.PageSize).Take(viewModel.PageSize).ToList<dynamic>();
            TaskPageResult<dynamic> pageList = new TaskPageResult<dynamic> { DoingCount = DoingCount, List = pageDataList, PageSetting = new QueryPage(TotalCount, viewModel.Page, viewModel.PageSize) };
            return Json(pageList);
        }


        /// <summary>
        /// 获取请求详细信息
        /// </summary>
        /// <param name="Id">The identifier.</param>
        /// <returns>Task&lt;IActionResult&gt;.</returns>
        [HttpPost]
        public async Task<IActionResult> GetTaskRequetData(int Id)
        {
            var result = await (from e in _dbContext.EFWCS_REQUEST.Where(n=>n.TASKNUM.Equals(Id))
                          join p in _dbContext.SYS_PARAMS on e.REQUEST_TYPE equals p.PARAM_CODE
                          where p.SYS_ID.Equals("120")
                          join p2 in _dbContext.SYS_PARAMS on e.CONTAINER_TYPE equals p2.PARAM_CODE
                          where p2.SYS_ID.Equals("111")
                          select new
                          {
                              e,
                              REQUEST_TYPENAME = p.PARAM_NAME,
                              CONTAINER_TYPENAME = p2.PARAM_NAME
                          }).OrderBy(m=>m.e.REQUESTNUM).ToListAsync();
                         
            //var result = await _dbContext.EFWCS_REQUEST.Where(t => t.TASKNUM == Id).OrderBy(m=>m.REQUEST_TIME).ToListAsync();
            return Json(result);
        }

        /// <summary>
        /// 删除任务
        /// </summary>
        /// <param name="model">The model.</param>
        /// <returns>IActionResult.</returns>
        /// <exception cref="NotImplementedException"></exception>
        public override IActionResult Delete(ViewModel model)
        {
            throw new NotImplementedException();
        }


        /// <summary>
        /// 添加任务
        /// </summary>
        /// <param name="model">The model.</param>
        /// <returns>IActionResult.</returns>
        /// <exception cref="NotImplementedException"></exception>
        public override IActionResult Add(ViewModel model)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// 任务变更。
        /// </summary>
        /// <param name="model">变更实例。</param>
        /// <returns>返回插入变更申请结果。</returns>
        [HttpPost]
        public override IActionResult Edit(ViewModel model)
        {
            try
            {
                var carryTask = _dbContext.EFWMS_CARRYTASK.Where(m => m.TASKNUM == int.Parse(model.Id)).FirstOrDefault();
                EFWCS_REQUEST newRequest = new EFWCS_REQUEST();
                newRequest.WAREHOUSE_ID = _appSettings.WareHouseId;
                newRequest.TASKNUM = carryTask.TASKNUM;
                newRequest.REQUEST_TYPE = "TaskChange";
                newRequest.TO_POINT = carryTask.TO_KEYPOINT;
                newRequest.FROM_POINT = carryTask.FROM_KEYPOINT;
                newRequest.DIRECTION = carryTask.DIRECTION;
                newRequest.CONTAINER_NUM = carryTask.CONTAINER_NUM;
                newRequest.CONTAINER_TYPE = carryTask.CONTAINER_TYPE;
                newRequest.ENTERBY = "WMS";
                this._requestHelper.AddRequst(newRequest);

                return Json(new ReturnMessage() { isSuccess = true, Messgaes = "" });
            }
            catch (Exception ex)
            {
                return Json(new ReturnMessage() { isSuccess = false, Messgaes = ex.Message });
            }
        }

        /// <summary>
        /// 取消任务
        /// </summary>
        /// <param name="viewModel">The view model.</param>
        /// <returns>IActionResult.</returns>
        [HttpPost]
        public override IActionResult Cancel(ViewModel viewModel)
        {
            var CarryTask = _dbContext.EFWMS_CARRYTASK.Where(m=>m.TASKNUM == int.Parse(viewModel.Id)).FirstOrDefault();
            try
            {
                ReturnMessage rtnMsg;
                EFWCS_REQUEST newRequest = new EFWCS_REQUEST();
                newRequest.WAREHOUSE_ID = _appSettings.WareHouseId;
                newRequest.TASKNUM = CarryTask.TASKNUM;
                newRequest.REQUEST_TYPE = "TaskCancel";
                newRequest.TO_POINT = CarryTask.TO_KEYPOINT;
                newRequest.FROM_POINT = CarryTask.FROM_KEYPOINT;
                newRequest.DIRECTION = CarryTask.DIRECTION;
                newRequest.CONTAINER_NUM = "0";
                newRequest.CONTAINER_TYPE = "0";
                newRequest.ENTERBY = "System";
                rtnMsg = _requestHelper.AddRequst(newRequest);

                ReturnMessage execResult = _carryTaskHelper.CancelTask(CarryTask.TASKNUM);
                CarryTask.STATUS = "Cancel";

                _dbContext.SaveChanges();
                return Json(new ReturnMessage(true, "保存成功！"));
            }
            catch (Exception ex)
            {
                return Json(new ReturnMessage(false, ex.Message));
            }
        }

        /// <summary>
        /// 结束任务
        /// </summary>
        /// <param name="viewModel">The view model.</param>
        /// <returns>IActionResult.</returns>
        [HttpPost]
        public override IActionResult Finish(ViewModel viewModel)
        {
            ReturnMessage msg = new ReturnMessage();
            var CarryTask = _dbContext.EFWMS_CARRYTASK.Where(m => m.TASKNUM == int.Parse(viewModel.Id)).FirstOrDefault();
            try
            {
                msg = _carryTaskHelper.OverTask(CarryTask.TASKNUM);
                if (msg.isSuccess)
                {
                    return Json(new ReturnMessage(true, "任务结束成功!"));
                }
                else
                {
                    //4 修改任务状态
                    CarryTask.STATUS = "Over";
                    CarryTask.END_TIME = _dbValue.GetDbTime();
                    _dbContext.SaveChanges();
                    return Json(new ReturnMessage(false, "任务异常结束,请核对货道信息和容器信息!"));
                }
            }
            catch (Exception ex)
            {
                return Json(new ReturnMessage(false, ex.Message));
            }
        }

        /// <summary>
        /// 终止任务
        /// </summary>
        /// <param name="modelView">The model view.</param>
        /// <returns>IActionResult.</returns>
        [HttpPost]
        public  IActionResult CarryTaskAbort(EFWMS_CARRYTASK modelView)
        {
            try
            {
                modelView.STATUS = "Abort";
                _dbContext.Entry(modelView).State = EntityState.Modified;
                 _dbContext.SaveChanges();
                return Json(new ReturnMessage(true, "保存成功！"));
            }
            catch (Exception ex)
            {
                return Json(new ReturnMessage(false, ex.Message));
            }
        }


        /// <summary>
        /// 更新绑定的接驳位置信息
        /// </summary>
        /// <param name="TaskNum">任务号</param>
        /// <param name="InnLoc">接驳位置</param>
        /// <returns>JsonResult.</returns>
        public JsonResult UpdateInnLoc(string TaskNum, string InnLoc)
        {
            try
            {
                var TaskModel = _dbContext.EFWMS_CARRYTASK.Where(m => m.TASKNUM == int.Parse(TaskNum)).FirstOrDefault();
                TaskModel.EXTEND_INFO = InnLoc;
                _dbContext.SaveChanges();
                return Json(new ReturnMessage(true, "接驳位置更新成功！"));
            }
            catch (Exception ex)
            {
                return Json(new ReturnMessage(false, ex.Message));
            }
        }

        /// <summary>
        /// 调整任务优先级
        /// </summary>
        /// <param name="TaskNum">任务号</param>
        /// <param name="NewPriority">新优先级</param>
        /// <returns>JsonResult.</returns>
        [HttpPost]
        public JsonResult EditPriority(int TaskNum, int NewPriority)
        {
            try
            {
                // 1. 找到当前任务
                var currentTask = _dbContext.EFWMS_CARRYTASK.Where(m => m.TASKNUM == TaskNum).FirstOrDefault();
                if (currentTask == null)
                {
                    return Json(new ReturnMessage(false, "任务不存在！"));
                }

                // 2. 验证优先级范围
                if (NewPriority < -2 || NewPriority > 10)
                {
                    return Json(new ReturnMessage(false, "优先级必须在-2到10之间！"));
                }

                // 3. 获取当前托盘编号和源位置（货道）
                string containerNum = currentTask.CONTAINER_NUM;
                string sourceLocation = currentTask.SOURCE;

                // 4. 定义未完成的任务状态
                string[] unfinishedStatuses = new string[] { 
                    "New", "ReadyStart", "SegmentNew", "SegmentDoing", 
                    "SegmentLoaded", "SegmentUnLoaded", "SegmentOver" 
                };

                // 5. 找到该货道内所有未完成的任务（同一源位置的任务）
                var tasksToUpdate = _dbContext.EFWMS_CARRYTASK
                    .Where(m => m.SOURCE == sourceLocation 
                             && m.CONTAINER_NUM == containerNum
                             && unfinishedStatuses.Contains(m.STATUS))
                    .ToList();

                // 6. 如果没有找到任务，只更新当前任务
                if (tasksToUpdate.Count == 0)
                {
                    currentTask.PRIORITY = NewPriority;
                }
                else
                {
                    // 7. 同步更新所有相关任务的优先级
                    foreach (var task in tasksToUpdate)
                    {
                        task.PRIORITY = NewPriority;
                    }
                }

                // 8. 保存更改
                _dbContext.SaveChanges();

                return Json(new ReturnMessage(true, $"优先级调整成功！共更新了 {Math.Max(tasksToUpdate.Count, 1)} 个任务的优先级。"));
            }
            catch (Exception ex)
            {
                return Json(new ReturnMessage(false, ex.Message));
            }
        }


    }
}