// ***********************************************************************
// Assembly         : Enfon_Web
// Author           : 顾勤超
// Created          : 05-27-2019
//
// Last Modified By : 顾勤超
// Last Modified On : 01-11-2019
// ***********************************************************************
// <copyright file="SysMenuController.cs" company="Enfon_Web">
//     Copyright (c) 上海音锋机器人股份有限公司. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Enfon.Common;
using Enfon.EntityDataModel;
using Enfon.General.SysHelper;
using Enfon_Web.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Newtonsoft.Json;

namespace Enfon_Web.Controllers
{
    /// <summary>
    /// Class SysMenuController.
    /// </summary>
    /// <seealso cref="Enfon_Web.BaseController{Enfon_Web.Models.ViewModel}" />
    public class SysMenuController:BaseController<ViewModel>
    {
        /// <summary>
        /// The database context
        /// </summary>
        private DBEntities _dbContext;
        /// <summary>
        /// The user helper
        /// </summary>
        private IUserHelper _userHelper;
        /// <summary>
        /// The user data
        /// </summary>
        private UserData _userData;
        /// <summary>
        /// The fun tree helper
        /// </summary>
        private IFuncTreeHelper _funTreeHelper;
        /// <summary>
        /// The parameter helper
        /// </summary>
        private IParamHelper _paramHelper;

        /// <summary>
        /// Initializes a new instance of the <see cref="SysMenuController"/> class.
        /// </summary>
        /// <param name="dbContext">The database context.</param>
        /// <param name="userHelper">The user helper.</param>
        /// <param name="userData">The user data.</param>
        /// <param name="funcTreeHelper">The function tree helper.</param>
        /// <param name="paramHelper">The parameter helper.</param>
        public SysMenuController(DBEntities dbContext, IUserHelper userHelper, UserData userData, IFuncTreeHelper funcTreeHelper, IParamHelper paramHelper)
        {
            _dbContext = dbContext;
            _userHelper = userHelper;
            _userData = userData;
            _funTreeHelper = funcTreeHelper;
            _paramHelper = paramHelper;
        }

        /// <summary>
        /// 菜单管理主界面
        /// </summary>
        /// <returns>Task&lt;IActionResult&gt;.</returns>
        public override async Task<IActionResult> Index()
        {
            var DataList = _funTreeHelper.getGroup();
            ViewBag.DataList = DataList;

            IList<SYS_PARAMS> sysParams = _paramHelper.GetSysParams("ValidState");//Chengwei 2018-10-22
            ViewBag.ValidList = sysParams;//Chengwei 2018-10-22

            var LeftMenuData = await _userData.GetUserModulePermissionAsync(User.Identity.Name, "1105");
            return View(LeftMenuData);
        }

        /// <summary>
        /// 菜单管理详细界面
        /// </summary>
        /// <param name="Id">The identifier.</param>
        /// <returns>Task&lt;IActionResult&gt;.</returns>
        /// <exception cref="NotImplementedException"></exception>
        public override Task<IActionResult> IndexDetail(string Id)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// 菜单查询方法
        /// </summary>
        /// <param name="viewModel">The view model.</param>
        /// <returns>IActionResult.</returns>
        [HttpPost]
        public override IActionResult Query(ViewModel viewModel)
        {
            SYS_FUNTREE FunModel = new SYS_FUNTREE();
            if (!string.IsNullOrEmpty(viewModel.JsonModel1))
            {
                FunModel = JsonConvert.DeserializeObject<SYS_FUNTREE>(viewModel.JsonModel1);
            }
            if (string.IsNullOrEmpty(FunModel.NAME))
                FunModel.NAME = "";
            if (string.IsNullOrEmpty(FunModel.LINK_IMAGE))
                FunModel.LINK_IMAGE = "";
            if (string.IsNullOrEmpty(FunModel.ISVISIBLE))
                FunModel.ISVISIBLE = "";

            int totalCount = 0;
            var list = _funTreeHelper.GetPage(ref totalCount, viewModel.Page, viewModel.PageSize, t => t.NAME.Contains(FunModel.NAME) && (t.LINK_IMAGE.Contains(FunModel.LINK_IMAGE) || string.IsNullOrEmpty(t.LINK_IMAGE)) && t.ISVISIBLE.Contains(FunModel.ISVISIBLE));

            QueryPageResult<SYS_FUNTREE> pageList = new QueryPageResult<SYS_FUNTREE>
            {
                List = list,
                PageSetting = new QueryPage(totalCount, viewModel.Page,viewModel.PageSize)
            };

            return Json(pageList);

        }


        /// <summary>
        /// 菜单添加方法
        /// </summary>
        /// <param name="viewModel">The view model.</param>
        /// <returns>IActionResult.</returns>
        public override IActionResult Add(ViewModel viewModel)
        {
            SYS_FUNTREE FunModel = new SYS_FUNTREE();
            try
            {
                if (!string.IsNullOrEmpty(viewModel.JsonModel1))
                {
                    FunModel = JsonConvert.DeserializeObject<SYS_FUNTREE>(viewModel.JsonModel1);
                }
                if (!string.IsNullOrEmpty(viewModel.Id))
                {
                    string fun_id = _dbContext.SYS_FUNTREE.Where(m => m.FUNCNO.Contains(viewModel.Id) && m.FUNC_ID != "SysParamMng").Select(m => m.FUNC_ID).Max();
                    FunModel.FUNC_ID = (int.Parse(fun_id) + 1).ToString();

                    if (string.IsNullOrEmpty(FunModel.LINK_IMAGE))
                        FunModel.LINK_IMAGE = "";
                }
                FunModel.RELEASEDATE = DateTime.Now;
                FunModel.SUB_SYSTEM = "WMS";
                FunModel.FUNCIDEFINE = FunModel.FUNCNO;
                this._dbContext.SYS_FUNTREE.Add(FunModel);
                this._dbContext.SaveChanges();
                return Json(new ReturnMessage() { isSuccess = true, Messgaes = "新增菜单成功！" }) ;
            }
            catch (Exception ex)
            {
                return Json(new ReturnMessage() { isSuccess = false, Messgaes = "新增菜单失败！" });
            }
        }



        /// <summary>
        /// 菜单编辑方法
        /// </summary>
        /// <param name="viewModel">The view model.</param>
        /// <returns>IActionResult.</returns>
        public override IActionResult Edit(ViewModel viewModel)
        {

            SYS_FUNTREE FunModel = new SYS_FUNTREE();

            if (!string.IsNullOrEmpty(viewModel.JsonModel1))
            {
                FunModel = JsonConvert.DeserializeObject<SYS_FUNTREE>(viewModel.JsonModel1);
            }

            if (string.IsNullOrEmpty(FunModel.LINK_IMAGE))
                FunModel.LINK_IMAGE = "";
            return Json(_funTreeHelper.SaveFuncTree(FunModel));
        }


        /// <summary>
        /// 菜单删除方法
        /// </summary>
        /// <param name="viewModel">The view model.</param>
        /// <returns>IActionResult.</returns>
        public override IActionResult Delete(ViewModel viewModel)
        {
            SYS_FUNTREE FunModel = new SYS_FUNTREE();
            if (!string.IsNullOrEmpty(viewModel.JsonModel1))
            {
                FunModel = JsonConvert.DeserializeObject<SYS_FUNTREE>(viewModel.JsonModel1);
            }
            return Json(_funTreeHelper.DeleteFuncTree(FunModel));
        }

    }
}