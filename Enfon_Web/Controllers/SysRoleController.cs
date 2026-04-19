// ***********************************************************************
// Assembly         : Enfon_Web
// Author           : 顾勤超
// Created          : 05-27-2019
//
// Last Modified By : 顾勤超
// Last Modified On : 11-12-2018
// ***********************************************************************
// <copyright file="SysRoleController.cs" company="Enfon_Web">
//     Copyright (c) 上海音锋机器人股份有限公司. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************
using System;
using System.Threading.Tasks;
using System.Linq;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Options;
using Enfon.Common;
using Enfon.EntityDataModel;
using Enfon.General.SysHelper;
using Enfon_Web.Models;
using Newtonsoft.Json;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace Enfon_Web.Controllers
{
    /// <summary>
    /// Class SysRoleController.
    /// </summary>
    /// <seealso cref="Enfon_Web.BaseController{Enfon_Web.Models.ViewModel}" />
    public class SysRoleController : BaseController<ViewModel>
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
        /// The role helper
        /// </summary>
        private IRoleHelper _roleHelper;
        /// <summary>
        /// The fun tree helper
        /// </summary>
        private IFuncTreeHelper _funTreeHelper;
        /// <summary>
        /// The role function helper
        /// </summary>
        private IRoleFuncHelper _roleFuncHelper;
        /// <summary>
        /// The cache
        /// </summary>
        private IMemoryCache _cache;
        /// <summary>
        /// The application settings
        /// </summary>
        private AppSettings _appSettings;
        /// <summary>
        /// Initializes a new instance of the <see cref="SysRoleController"/> class.
        /// </summary>
        /// <param name="dbContext">The database context.</param>
        /// <param name="cache">The cache.</param>
        /// <param name="roleHelper">The role helper.</param>
        /// <param name="userHelper">The user helper.</param>
        /// <param name="userData">The user data.</param>
        /// <param name="funTreeHelper">The fun tree helper.</param>
        /// <param name="roleFuncHelper">The role function helper.</param>
        /// <param name="appSettings">The application settings.</param>
        public SysRoleController(DBEntities dbContext, IMemoryCache cache,IRoleHelper roleHelper, IUserHelper userHelper, UserData userData, IFuncTreeHelper funTreeHelper, IRoleFuncHelper roleFuncHelper, IOptionsMonitor<AppSettings> appSettings)
        {
            _dbContext = dbContext;
            _userHelper = userHelper;
            _userData = userData;
            _roleHelper = roleHelper;
            _funTreeHelper = funTreeHelper;
            _roleFuncHelper = roleFuncHelper;
            _cache = cache;
            _appSettings = appSettings.CurrentValue;
        }

        /// <summary>
        /// 角色维护主界面
        /// </summary>
        /// <returns>Task&lt;IActionResult&gt;.</returns>
        public override async Task<IActionResult> Index()
        {
            var LeftMenuData = await _userData.GetUserModulePermissionAsync(User.Identity.Name, "1101");
            return View(LeftMenuData);
        }

        /// <summary>
        /// 角色维护详细界面
        /// </summary>
        /// <param name="Id">The identifier.</param>
        /// <returns>Task&lt;IActionResult&gt;.</returns>
        /// <exception cref="NotImplementedException"></exception>
        public override Task<IActionResult> IndexDetail(string Id)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// 权限管理
        /// </summary>
        /// <param name="Id">角色ID</param>
        /// <returns>IActionResult.</returns>
        public IActionResult RoleAssign(string Id)
        {
            var roleData = new SysRoleViewModel();
            //通过ID获取角色对象
            roleData.sysRole = _roleHelper.SelectById(Id);
            //获取所有的方法信息
            var sysFuns = _funTreeHelper.SelectAll();
            //获取该角色下的所有方法信息
            var SysRoleFuncs = _funTreeHelper.SelectByRoleId(Id);

            //var options = _dbContext.SYS_PARAMS.Where(t => t.SYS_ID == "OperationalRole").OrderBy(t => t.PARAM_VALUE).ToList();

            //获取模块目录信息
            var moduleList = sysFuns.Where(t => t.NODETYPE.Equals("GROUP") && t.ISVISIBLE.Equals("Y"));

            foreach (var module in moduleList)
            {
                var moduleData = new ModuleData();
                //初始化模块信息
                roleData.ModuleDataList.Add(moduleData);
                moduleData.Func_Id = module.FUNC_ID;
                moduleData.MenuName = module.NAME;
                moduleData.MenuNO = module.FUNCNO;

                //获取模块下的所有方法
                var menuList = sysFuns.Where(t => t.FUNCNO.Contains(module.FUNCNO + ".") && (t.NODETYPE.Equals("ITEM") || t.NODETYPE.Equals("WEBFORM")) && t.ISVISIBLE.Contains("Y"));
                foreach (var menu in menuList)
                {
                    var menuData = new MenuData();
                    moduleData.MeunDataList.Add(menuData);
                    menuData.Func_Id = menu.FUNC_ID;
                    menuData.MenuNO = menu.FUNCNO;
                    menuData.MenuName = menu.NAME;
                    //功能下的方法
                    var roleFunc = SysRoleFuncs.Where(t => t.FUNC_ID.Equals(menu.FUNC_ID) && t.ROLE_ID.Equals(Id)).FirstOrDefault();
                    if (roleFunc != null)
                    {
                        menuData.OptionCount = roleFunc.OperationCount;
                    }
                    var options = _roleFuncHelper.GetFunOptions(menu.FUNC_ID);

                    foreach (var option in options)
                    {
                        var optioFun = new OptioFun();
                        menuData.OptionFuns.Add(optioFun);
                        optioFun.OptionName = option.Name;
                        optioFun.OptionCode = option.Code;
                        optioFun.OptionNum = option.Value;
                        if ((menuData.OptionCount & optioFun.OptionNum) == optioFun.OptionNum)
                        {
                            optioFun.IsChecked = true;
                        }
                    }
                }
            }
            return View(roleData);
        }

        /// <summary>
        /// 角色用户管理
        /// </summary>
        /// <param name="Id">The identifier.</param>
        /// <returns>Task&lt;IActionResult&gt;.</returns>
        public async Task<IActionResult> RoleUserList(string Id)
        {
            var LeftMenuData = await  _userData.GetUserModulePermissionAsync(User.Identity.Name, "1104");
            ViewBag.LeftMenuData = LeftMenuData;

            var Role = _roleHelper.SelectById(Id);
            return View(Role);
        }


        /// <summary>
        /// 新增角色权限管理
        /// </summary>
        /// <param name="roleId">The role identifier.</param>
        /// <param name="userName">Name of the user.</param>
        /// <returns>ActionResult.</returns>
        [HttpPost]
        public ActionResult GetNoNUserByRoleId(string roleId, string userName)
        {
            if (string.IsNullOrEmpty(userName))
            {
                userName = "";
            }
            var userList = (from u in _dbContext.SYS_USER
                            where u.NAME.Contains(userName) && !(from r in _dbContext.SYS_USERROLE where r.ROLE_ID.Equals(roleId) select r.USER_ID).Contains(u.USERNO)
                            join t in _dbContext.SYS_ORG on u.ORGNO equals t.ORGNO
                            select new
                            {
                                t.ORGNAME,
                                u.USERNO,
                                u.ORGNO,
                                u.NAME,
                                u.PASSWORD,
                                u.LOGONID,
                                u.VALIDDATE,
                                u.ISVALID,
                                u.ONLINEFLAG,
                            }).ToList();

            return Json(userList);
        }


        /// <summary>
        /// 获取当前角色的用户列表
        /// </summary>
        /// <param name="roleId">The role identifier.</param>
        /// <returns>ActionResult.</returns>
        [HttpPost]
        public ActionResult GetRoleUserListData(string roleId)
        {
            var roleUserList = from o in _dbContext.SYS_USERROLE
                               where o.ROLE_ID.Equals(roleId)
                               join u in _dbContext.SYS_USER on o.USER_ID equals u.USERNO
                               join t in _dbContext.SYS_ORG on u.ORGNO equals t.ORGNO
                               select new
                               {
                                   t.ORGNAME,
                                   u.USERNO,
                                   u.ORGNO,
                                   u.NAME,
                                   u.PASSWORD,
                                   u.LOGONID,
                                   u.VALIDDATE,
                                   u.ISVALID,
                                   u.ONLINEFLAG,
                               };
            return Json(roleUserList);
        }


        /// <summary>
        /// 角色查询方法
        /// </summary>
        /// <param name="viewModel">The view model.</param>
        /// <returns>IActionResult.</returns>
        public override IActionResult Query(ViewModel viewModel)
        {
            SYS_ROLE RoleModel = new SYS_ROLE();
            if (!string.IsNullOrEmpty(viewModel.JsonModel1))
            {
                RoleModel = JsonConvert.DeserializeObject<SYS_ROLE>(viewModel.JsonModel1);
            }
            if (string.IsNullOrEmpty(RoleModel.NAME))
                RoleModel.NAME = "";
            if (string.IsNullOrEmpty(RoleModel.ISVALID))
                RoleModel.ISVALID = "";
            var list = _roleHelper.SelectAll(RoleModel.NAME, RoleModel.ISVALID);

            return Json(list);

        }


        /// <summary>
        /// 角色添加方法
        /// </summary>
        /// <param name="viewModel">The view model.</param>
        /// <returns>IActionResult.</returns>
        [HttpPost]
        public override IActionResult Add(ViewModel viewModel)
        {
            SYS_ROLE RoleModel = JsonConvert.DeserializeObject<SYS_ROLE>(viewModel.JsonModel1);
            return Json(_roleHelper.Save(RoleModel));
        }

        /// <summary>
        /// 角色编辑方法
        /// </summary>
        /// <param name="viewModel">The view model.</param>
        /// <returns>IActionResult.</returns>
        [HttpPost]
        public override IActionResult Edit(ViewModel viewModel)
        {
            SYS_ROLE RoleModel = JsonConvert.DeserializeObject<SYS_ROLE>(viewModel.JsonModel1);
            return Json(_roleHelper.Save(RoleModel));
        }

        /// <summary>
        /// 角色删除方法
        /// </summary>
        /// <param name="viewModel">The view model.</param>
        /// <returns>IActionResult.</returns>
        [HttpPost]
        public override IActionResult Delete(ViewModel viewModel)
        {
            SYS_ROLE RoleModel = JsonConvert.DeserializeObject<SYS_ROLE>(viewModel.JsonModel1);
            return Json(_roleHelper.Delete(RoleModel));
        }



        /// <summary>
        /// 获取当前用户、当前操作菜单界面的操作权限
        /// </summary>
        /// <param name="current_url">The current URL.</param>
        /// <returns>JsonResult.</returns>
        [HttpPost]
        public JsonResult GetOptionAuth(string current_url)
        {
            var OptionCount = _userData.Get_UserOptionCount(User.Identity.Name, current_url);
            IList<ActionAuth> auth = new List<ActionAuth>
            {
                new ActionAuth{Action="Query",Auth=false},
                new ActionAuth{Action="Add",Auth=false},
                new ActionAuth{Action="Edit",Auth=false},
                new ActionAuth{Action="Delete",Auth=false},
                new ActionAuth{Action="Export",Auth=false},
                new ActionAuth{Action="Affirm",Auth=false},
                new ActionAuth{Action="Cancel",Auth=false},
                new ActionAuth{Action="Finish",Auth=false}
            };

            foreach (ActionAuth item in auth)
            {
                item.Auth = _roleFuncHelper.GetAuth(OptionCount, item.Action);
            }

            return Json(auth);
        }

        /// <summary>
        /// 新增角色用户
        /// </summary>
        /// <param name="model">The model.</param>
        /// <returns>IActionResult.</returns>
        public override IActionResult Affirm(ViewModel model)
        {
            return base.Affirm(model);
        }

        /// <summary>
        /// 删除角色用户
        /// </summary>
        /// <param name="model">The model.</param>
        /// <returns>IActionResult.</returns>
        public override IActionResult Cancel(ViewModel model)
        {
            return base.Cancel(model);
        }

        /// <summary>
        /// 编辑角色权限信息
        /// </summary>
        /// <param name="viewModel">The view model.</param>
        /// <returns>IActionResult.</returns>
        [HttpPost]
        public override IActionResult Finish(ViewModel viewModel)
        {
            RoleFuncModel RoleFuncModel = JsonConvert.DeserializeObject<RoleFuncModel>(viewModel.JsonModel1);
            IList<SYS_ROLEFUN> items = new List<SYS_ROLEFUN>();
            items = RoleFuncModel.DataList;
            return Json(_funTreeHelper.SaveRoleFunc(items, RoleFuncModel.Role_Id));
        }


        /// <summary>
        /// 添加用户到角色里
        /// </summary>
        /// <param name="item">The item.</param>
        /// <returns>ActionResult.</returns>
        [HttpPost]
        public ActionResult Affirm(SYS_USERROLE item)
        {
            try
            {
                string Menu_Key = string.Format("{1}-UserMenu-{0}", item.USER_ID, _appSettings.CachePrefix);
                string Permission_Key = string.Format("{1}-Permission-{0}", item.USER_ID, _appSettings.CachePrefix);
                _cache.Remove(Menu_Key);
                _cache.Remove(Permission_Key);

                _dbContext.SYS_USERROLE.Add(item);
                _dbContext.SaveChanges();
                return Json(new ReturnMessage(true, "保存成功！"));
            }
            catch (Exception ex)
            {
                return Json(new ReturnMessage(false, ex.Message));
            }
        }

        /// <summary>
        /// 移除角色下的用户
        /// </summary>
        /// <param name="item">The item.</param>
        /// <returns>ActionResult.</returns>

        [HttpPost]
        public ActionResult Cancel(SYS_USERROLE item)
        {
            try
            {
                string Menu_Key = string.Format("{1}-UserMenu-{0}", item.USER_ID, _appSettings.CachePrefix);
                string Permission_Key = string.Format("{1}-Permission-{0}", item.USER_ID, _appSettings.CachePrefix);
                _cache.Remove(Menu_Key);
                _cache.Remove(Permission_Key);

                _dbContext.Entry(item).State = EntityState.Deleted;
                _dbContext.SaveChanges();
                return Json(new ReturnMessage(true, "删除成功！"));
            }
            catch (Exception ex)
            {
                return Json(new ReturnMessage(false, ex.Message));
            }
        }

    }
}