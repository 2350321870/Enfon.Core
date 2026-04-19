// ***********************************************************************
// Assembly         : Enfon_Web
// Author           : 顾勤超
// Created          : 05-27-2019
//
// Last Modified By : 顾勤超
// Last Modified On : 06-04-2019
// ***********************************************************************
// <copyright file="ScheRequestMngController.cs" company="Enfon_Web">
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
using Enfon_Web.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;

namespace Enfon_Web.Controllers
{
    /// <summary>
    /// Class ScheRequestMngController.
    /// </summary>
    /// <seealso cref="Enfon_Web.BaseController{Enfon_Web.Models.ViewModel}" />
    public class ScheRequestMngController : BaseController<ViewModel>
    {
        /// <summary>
        /// The database context
        /// </summary>
        private DBEntities _dbContext;
        /// <summary>
        /// The parameter helper
        /// </summary>
        private IParamHelper _paramHelper;

        /// <summary>
        /// Initializes a new instance of the <see cref="ScheRequestMngController"/> class.
        /// </summary>
        /// <param name="dbContext">The database context.</param>
        /// <param name="paramHelper">The parameter helper.</param>
        public ScheRequestMngController(DBEntities dbContext, IParamHelper paramHelper)
        {
            _dbContext = dbContext;
            _paramHelper = paramHelper;
        }
        /// <summary>
        /// 主页
        /// </summary>
        /// <returns>Task&lt;IActionResult&gt;.</returns>
        public override async Task<IActionResult> Index()
        {

            //请求状态列表
            IList<SYS_PARAMS> RequstState =  _paramHelper.GetSysParams("RequestType");
            ViewBag.RequstState = RequstState;

            //响应状态列表
            IList<SYS_PARAMS> ResponseState = _paramHelper.GetSysParams("RespondState");
            ViewBag.ResponseState = ResponseState;

            return View();
        }


        /// <summary>
        /// 查询
        /// </summary>
        /// <param name="viewModel">The view model.</param>
        /// <returns>IActionResult.</returns>
        [HttpPost]
        public override IActionResult Query(ViewModel viewModel)
        {
            Expression<Func<EFWCS_REQUEST, bool>> predicate = ExpressionHelper.True<EFWCS_REQUEST>();

            EFWCS_REQUEST ReqModel = new EFWCS_REQUEST();

            if (!string.IsNullOrEmpty(viewModel.JsonModel1))
            {
                ReqModel = JsonConvert.DeserializeObject<EFWCS_REQUEST>(viewModel.JsonModel1);
            }
            if (ReqModel.TASKNUM > 0)
            {
                predicate = predicate.And(m =>m.TASKNUM.Equals(ReqModel.TASKNUM));
            }
            if (!string.IsNullOrEmpty(ReqModel.REQUEST_TYPE))
            {
                predicate = predicate.And(m => m.REQUEST_TYPE.Equals(ReqModel.REQUEST_TYPE));
            }
            if (!string.IsNullOrEmpty(ReqModel.RESPONDSTATE))
            {
                predicate = predicate.And(m => m.RESPONDSTATE.Equals(ReqModel.RESPONDSTATE));
            }
            if (int.Parse(ReqModel.REQUESTNUM.ToString())>0)
            {
                predicate = predicate.And(m => m.REQUESTNUM.Equals(ReqModel.REQUESTNUM));
            }
            if (!string.IsNullOrEmpty(ReqModel.CONTAINER_NUM))
            {
                predicate = predicate.And(m => m.CONTAINER_NUM.Equals(ReqModel.CONTAINER_NUM));
            }
            if (!string.IsNullOrEmpty(viewModel.StartDate.ToString()) && !string.IsNullOrEmpty(viewModel.EndDate.ToString()))
            {
                predicate = predicate.And(m => m.REQUEST_TIME >= DateTime.Parse(viewModel.StartDate.ToString("yyyy-MM-dd")+" 00:00:01") && m.REQUEST_TIME <= DateTime.Parse(viewModel.EndDate.ToString("yyyy-MM-dd") + " 23:59:59"));
            }

            int TotalCount = (from req in _dbContext.EFWCS_REQUEST.Where(predicate)
                              join pa in _dbContext.SYS_PARAMS on req.REQUEST_TYPE equals pa.PARAM_CODE
                              where pa.SYS_ID.Equals("120")
                              join pa2 in _dbContext.SYS_PARAMS on req.RESPONDSTATE equals pa2.PARAM_CODE
                              where pa2.SYS_ID.Equals("119")
                              //join ma in _dbContext.EFWMS_MATERIAL on req.CONTAINER_TYPE equals ma.MATERIAL_CODE
                              orderby req.REQUEST_TIME descending
                              select new
                              {
                                  Reqdata = req,
                                  ReqState = pa.PARAM_NAME,
                                  ResState = pa2.PARAM_NAME
                                  //MaterName = ma.MATERIAL_NAME
                              }).Count();

            var ReqList = (from req in _dbContext.EFWCS_REQUEST.Where(predicate)
                           join pa in _dbContext.SYS_PARAMS on req.REQUEST_TYPE equals pa.PARAM_CODE
                           where pa.SYS_ID.Equals("120")
                           join pa2 in _dbContext.SYS_PARAMS on req.RESPONDSTATE equals pa2.PARAM_CODE
                           where pa2.SYS_ID.Equals("119")
                           //join ma in _dbContext.EFWMS_MATERIAL on req.CONTAINER_TYPE equals ma.MATERIAL_CODE
                           orderby req.REQUEST_TIME descending
                           select new
                           {
                               Reqdata = req,
                               ReqState = pa.PARAM_NAME,
                               ResState = pa2.PARAM_NAME,
                               //MaterName = ma.MATERIAL_NAME
                           }).OrderByDescending(b => b.Reqdata.REQUEST_TIME).Skip((viewModel.Page - 1) * viewModel.PageSize).Take(viewModel.PageSize).ToList<dynamic>();

            QueryPageResult<dynamic> pageList = new QueryPageResult<dynamic> { List = ReqList, PageSetting = new QueryPage(TotalCount, viewModel.Page, viewModel.PageSize) };
            return Json(pageList);
        }


        /// <summary>
        /// 确认
        /// </summary>
        /// <param name="model">The model.</param>
        /// <returns>IActionResult.</returns>
        [HttpPost]
        public override IActionResult Affirm(ViewModel model)
        {
            string[] ReqId = model.Id.Split(',');
            var RequestList = _dbContext.EFWCS_REQUEST.Where(m => ReqId.Contains(m.REQUESTNUM.ToString())).ToList();

            foreach (EFWCS_REQUEST req in RequestList)
            {
                req.RESPONDSTATE = "New";
            }
            _dbContext.SaveChanges();

            return Json(new ReturnMessage(true, "请求状态更新成功！"));
        }

        /// <summary>
        /// 结束
        /// </summary>
        /// <param name="model">The model.</param>
        /// <returns>IActionResult.</returns>
        [HttpPost]
        public override IActionResult Finish(ViewModel model)
        {

            string[] ReqId = model.Id.Split(',');
            var RequestList = _dbContext.EFWCS_REQUEST.Where(m => ReqId.Contains(m.REQUESTNUM.ToString())).ToList();

            foreach (EFWCS_REQUEST req in RequestList)
            {
                req.RESPONDSTATE = "Respond";
            }
            _dbContext.SaveChanges();

            return Json(new ReturnMessage(true, "请求状态更新成功！"));
        }



        /// <summary>
        /// 子页面
        /// </summary>
        /// <param name="Id">The identifier.</param>
        /// <returns>Task&lt;IActionResult&gt;.</returns>
        /// <exception cref="NotImplementedException"></exception>
        public override Task<IActionResult> IndexDetail(string Id)
        {
            throw new NotImplementedException();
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