// ***********************************************************************
// Assembly         : Enfon_Web
// Author           : 顾勤超
// Created          : 05-27-2019
//
// Last Modified By : 顾勤超
// Last Modified On : 10-31-2018
// ***********************************************************************
// <copyright file="UserData.cs" company="Enfon_Web">
//     Copyright (c) 上海音锋机器人股份有限公司. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************
using Enfon.Common;
using Enfon.EntityDataModel;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace Enfon_Web.Models
{
    /// <summary>
    /// Class UserData.
    /// </summary>
    public class UserData
    {
        /// <summary>
        /// The database context
        /// </summary>
        private DBEntities _dbContext;
        /// <summary>
        /// The logger
        /// </summary>
        private ILogger<UserData> _logger;
        /// <summary>
        /// The cache
        /// </summary>
        private IMemoryCache _cache;
        /// <summary>
        /// The application settings
        /// </summary>
        private AppSettings _appSettings;
        /// <summary>
        /// Initializes a new instance of the <see cref="UserData"/> class.
        /// </summary>
        /// <param name="dbContext">The database context.</param>
        /// <param name="logger">The logger.</param>
        /// <param name="cache">The cache.</param>
        /// <param name="appSettings">The application settings.</param>
        public UserData(DBEntities dbContext, ILogger<UserData> logger, IMemoryCache cache, IOptionsMonitor<AppSettings> appSettings)
        {
            _dbContext = dbContext;
            _logger = logger;
            _cache = cache;
            _appSettings = appSettings.CurrentValue;
        }
        /// <summary>
        /// get user module permission as an asynchronous operation.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="funId">The fun identifier.</param>
        /// <returns>Task&lt;LeftMenuData&gt;.</returns>
        public async Task<LeftMenuData> GetUserModulePermissionAsync(string userId,string funId)
        {
            var UserPermissionList = await Get_UserPermissionAsync(userId);
            var result = UserPermissionList.Where(t => t.Func_Id == funId).FirstOrDefault();
            return result;
        }
        /// <summary>
        /// get user permission as an asynchronous operation.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>Task&lt;List&lt;LeftMenuData&gt;&gt;.</returns>
        public async Task<List<LeftMenuData>> Get_UserPermissionAsync(string userId)
        {
            List<LeftMenuData> result = null;
            string Key = string.Format("{1}-Permission-{0}", userId, _appSettings.CachePrefix);
            if (_cache.TryGetValue<List<LeftMenuData>>(Key, out result))
            {
                return result;
            }
            else
            {
                result = await SltUserPermissionDataAsync(userId);
                _cache.Set(Key, result);
                return result;
            }
        }

        /// <summary>
        /// SLT user permission data as an asynchronous operation.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>Task&lt;List&lt;LeftMenuData&gt;&gt;.</returns>
        private async Task<List<LeftMenuData>> SltUserPermissionDataAsync(string userId)
        {
            //增加系统管理员帐号：SYSTEM，供开发、测试使用，无需授权。//lzh Add in 20180716
            if (userId == "SYSTEM")
            {
                List<LeftMenuData> funcTreeList = await (from fr in _dbContext.SYS_FUNTREE
                                                         where fr.ISVISIBLE == "Y"
                                                         orderby fr.SORTNO
                                                         select new LeftMenuData
                                                         {
                                                             Func_Id = fr.FUNC_ID,
                                                             MenuNO = fr.FUNCNO,
                                                             MenuName = fr.NAME,
                                                             NodeType = fr.NODETYPE,
                                                             LinkUrl = fr.LINK_IMAGE,
                                                             SortNO = fr.SORTNO,
                                                             OptionCount = 1048575
                                                         }).ToListAsync();
                return funcTreeList;
            }
            else
            {
                var roleIdList = await (from ur in _dbContext.SYS_USERROLE where ur.USER_ID == userId select ur.ROLE_ID).ToArrayAsync();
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

        /// <summary>
        /// 获取用户权限Count
        /// </summary>
        /// <param name="UserName">Name of the user.</param>
        /// <param name="CurFun">The current fun.</param>
        /// <returns>System.Int32.</returns>
        public int Get_UserOptionCount(string UserName, string CurFun)
        {
            int result = 0;
            var RoleModel =  _dbContext.SYS_USERROLE.Where(m => m.USER_ID.Equals(UserName)).FirstOrDefault();
            var FunModel =  _dbContext.SYS_FUNTREE.Where(m => m.LINK_IMAGE.Contains(CurFun)).FirstOrDefault();
            SYS_ROLEFUN RoleFunModel =  _dbContext.SYS_ROLEFUN.Where(m => m.FUNC_ID.Equals(FunModel.FUNC_ID) && m.ROLE_ID.Equals(RoleModel.ROLE_ID)).FirstOrDefault();
            if(RoleFunModel != null)
            {
                result = RoleFunModel.OperationCount;
            }
            return result;
        }
    }   

}