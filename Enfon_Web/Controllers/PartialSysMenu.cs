// ***********************************************************************
// Assembly         : Enfon_Web
// Author           : 顾勤超
// Created          : 05-27-2019
//
// Last Modified By : 顾勤超
// Last Modified On : 10-08-2019
// ***********************************************************************
// <copyright file="PartialSysMenu.cs" company="Enfon_Web">
//     Copyright (c) 上海音锋机器人股份有限公司. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************
using Enfon.EntityDataModel;
using Enfon.General.SysHelper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Enfon.Common;
using Enfon_Web.Models;
using Microsoft.Extensions.Options;

namespace Enfon_Web.Controllers
{
    /// <summary>
    /// Class LeftMenu.
    /// </summary>
    /// <seealso cref="Microsoft.AspNetCore.Mvc.ViewComponent" />
    public class LeftMenu : ViewComponent
    {
        /// <summary>
        /// The database context
        /// </summary>
        private DBEntities _dbContext;
        /// <summary>
        /// The logger
        /// </summary>
        private ILogger<HomeController> _logger;
        /// <summary>
        /// The cache
        /// </summary>
        private IMemoryCache _cache;
        /// <summary>
        /// The application settings
        /// </summary>
        private AppSettings _appSettings;

        /// <summary>
        /// Initializes a new instance of the <see cref="LeftMenu"/> class.
        /// </summary>
        /// <param name="dbContext">The database context.</param>
        /// <param name="logger">The logger.</param>
        /// <param name="cache">The cache.</param>
        /// <param name="appSettings">The application settings.</param>
        public LeftMenu(DBEntities dbContext, ILogger<HomeController> logger, IMemoryCache cache, IOptionsMonitor<AppSettings> appSettings)
        {
            _dbContext = dbContext;
            _logger = logger;
            _cache = cache;
            _appSettings = appSettings.CurrentValue;
        }

        /// <summary>
        /// invoke as an asynchronous operation.
        /// </summary>
        /// <returns>Task&lt;IViewComponentResult&gt;.</returns>
        public async Task<IViewComponentResult> InvokeAsync()
        {
            var leftMenuData = await Get_UserMenuAsync();
            return View(leftMenuData);
        }

        /// <summary>
        /// get user menu as an asynchronous operation.
        /// </summary>
        /// <returns>Task&lt;LeftMenuViewModels&gt;.</returns>
        private async Task<LeftMenuViewModels> Get_UserMenuAsync()
        {
            LeftMenuViewModels result = null;
            string Key = string.Format("{1}-UserMenu-{0}", User.Identity.Name, _appSettings.CachePrefix);
            if (_cache.TryGetValue<LeftMenuViewModels>(Key, out result))
            {
                return result;
            }
            else
            {
                result = await Get_UserMenuDataAsync();
                _cache.Set(Key, result);
                return result;
            }
        }

        /// <summary>
        /// get user menu data as an asynchronous operation.
        /// </summary>
        /// <returns>Task&lt;LeftMenuViewModels&gt;.</returns>
        private async Task<LeftMenuViewModels> Get_UserMenuDataAsync()
        {

            var result = new LeftMenuViewModels();
            var moduleDataList = await _dbContext.SYS_FUNTREE.Where(t => t.NODETYPE == "GROUP").OrderBy(o => o.SORTNO).ToListAsync();
            var menuDataList = await Get_UserPermissionAsync();
            foreach (var module in moduleDataList)
            {
                var moduleData = new LeftModuleData { Func_Id = module.FUNC_ID, MenuNO = module.FUNCNO, MenuName = module.NAME, MenuIcon = module.LINK_IMAGE };
                var subMenuData = menuDataList.Where(t => t.MenuNO.StartsWith(module.FUNCNO + ".")).ToList();
                if (subMenuData != null && subMenuData.Count > 0)
                {
                    result.ModuleDataList.Add(moduleData);
                    moduleData.MeunDataList = subMenuData;
                }
            }
            return result;
        }

        /// <summary>
        /// get user permission as an asynchronous operation.
        /// </summary>
        /// <returns>Task&lt;List&lt;LeftMenuData&gt;&gt;.</returns>
        private async Task<List<LeftMenuData>> Get_UserPermissionAsync()
        {
            List<LeftMenuData> result = null;
            string Key = string.Format("{1}-Permission-{0}", User.Identity.Name, _appSettings.CachePrefix);
            if (_cache.TryGetValue<List<LeftMenuData>>(Key, out result))
            {
                return result;
            }
            else
            {
                result = await SltUserPermissionDataAsync();
                _cache.Set(Key, result);
                return result;
            }
        }

        /// <summary>
        /// SLT user permission data as an asynchronous operation.
        /// </summary>
        /// <returns>Task&lt;List&lt;LeftMenuData&gt;&gt;.</returns>
        private async Task<List<LeftMenuData>> SltUserPermissionDataAsync()
        {

         var roleIdList = await (from ur in _dbContext.SYS_USERROLE where ur.USER_ID == User.Identity.Name select ur.ROLE_ID).ToArrayAsync();
         var funcTreeList = await (from rf in _dbContext.SYS_ROLEFUN
                                   where roleIdList.Contains(rf.ROLE_ID)
                                   join fr in _dbContext.SYS_FUNTREE on rf.FUNC_ID equals fr.FUNC_ID
                                   select new LeftMenuData
                                   {
                                       Func_Id = fr.FUNC_ID,
                                       MenuNO = fr.FUNCNO,
                                       MenuName = fr.NAME,
                                       NodeType = fr.NODETYPE,
                                       LinkUrl = fr.LINK_IMAGE,
                                       SortNO = fr.SORTNO,
                                       OptionCount = rf.OperationCount
                                   }).ToListAsync();
         var result = new List<LeftMenuData>();
         IList<string> PermissionList = new List<string>();
         //去重合拼权限
         foreach (var item in funcTreeList)
         {
             if (!PermissionList.Contains(item.Func_Id))
             {
                 var itemList = funcTreeList.Where(t => t.Func_Id == item.Func_Id).ToList();
                 foreach (var subItem in itemList)
                 {
                     item.OptionCount = item.OptionCount | subItem.OptionCount;
                 }
                 result.Add(item);
                 PermissionList.Add(item.Func_Id);
             }
         }
         return result;
        }
    }
}
