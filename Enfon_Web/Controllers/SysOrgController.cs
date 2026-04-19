// ***********************************************************************
// Assembly         : Enfon_Web
// Author           : 顾勤超
// Created          : 05-27-2019
//
// Last Modified By : 顾勤超
// Last Modified On : 11-12-2018
// ***********************************************************************
// <copyright file="SysOrgController.cs" company="Enfon_Web">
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
using System.Text;
using Newtonsoft.Json;
using System.Collections.Generic;

namespace Enfon_Web.Controllers
{
    /// <summary>
    /// Class SysOrgController.
    /// </summary>
    /// <seealso cref="Enfon_Web.BaseController{Enfon_Web.Models.ViewModel}" />
    public class SysOrgController : BaseController<ViewModel>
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
        /// The org helper
        /// </summary>
        private IOrgHelper _orgHelper;

        /// <summary>
        /// Initializes a new instance of the <see cref="SysOrgController"/> class.
        /// </summary>
        /// <param name="dbContext">The database context.</param>
        /// <param name="orgHelper">The org helper.</param>
        /// <param name="userHelper">The user helper.</param>
        /// <param name="userData">The user data.</param>
        public SysOrgController(DBEntities dbContext, IOrgHelper orgHelper, IUserHelper userHelper, UserData userData)
        {
            _dbContext = dbContext;
            _userHelper = userHelper;
            _userData = userData;
            _orgHelper = orgHelper;
        }


        /// <summary>
        /// 机构维护主界面
        /// </summary>
        /// <returns>Task&lt;IActionResult&gt;.</returns>
        public override async Task<IActionResult> Index()
        {
            var LeftMenuData = await _userData.GetUserModulePermissionAsync(User.Identity.Name, "1101");
            return View(LeftMenuData);
        }

        /// <summary>
        /// 机构维护详细界面
        /// </summary>
        /// <param name="Id">The identifier.</param>
        /// <returns>Task&lt;IActionResult&gt;.</returns>
        /// <exception cref="NotImplementedException"></exception>
        public override Task<IActionResult> IndexDetail(string Id)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// 机构查询方法
        /// </summary>
        /// <param name="viewModel">The view model.</param>
        /// <returns>IActionResult.</returns>
        public override IActionResult Query(ViewModel viewModel)
        {

            StringBuilder result = new StringBuilder();
            var orgListData = _orgHelper.GetOrgList();
            var parentOrg = orgListData.Where(t => string.IsNullOrEmpty(t.PARENTNO)).ToList();
            foreach (var item in parentOrg)
            {
                result.Append(string.Format("<li><a href='#'><span class='folder' onclick=\"MenuInfo('" + item.ORGNO + "','" + item.ORGCODE + "','" + item.ORGNAME + "','" + item.ORGRESUME + "','" + item.PARENTNO + "')\">" + item.ORGNAME + "</span></a>"));
                result.Append(GetClassTreeChildData(item, orgListData));
                result.Append(string.Format("</li>"));
            }
            return Json(result.ToString());
        }

        /// <summary>
        /// 获取机构目录
        /// </summary>
        /// <param name="item">The item.</param>
        /// <param name="orgListData">The org list data.</param>
        /// <returns>System.String.</returns>
        [HttpPost]
        private string GetClassTreeChildData(SYS_ORG item, List<SYS_ORG> orgListData)
        {
            StringBuilder result = new StringBuilder();

            var subList = orgListData.Where(o => o.PARENTNO == item.ORGNO).ToList();
            if (subList != null && subList.Count > 0)
            {
                result.Append("<ul>");
                foreach (var org in subList)
                {

                    var json = JsonConvert.SerializeObject(org);
                    result.Append(string.Format("<li><a href='#'><span class='folder' onclick=\"MenuInfo('" + org.ORGNO + "','" + org.ORGCODE + "','" + org.ORGNAME + "','" + org.ORGRESUME + "','" + org.PARENTNO + "')\">" + org.ORGNAME + "</span></a>"));
                    result.Append(GetClassTreeChildData(org, orgListData));
                    result.Append(string.Format("</li>"));
                }
                result.Append("</ul>");
            }
            return result.ToString();

        }


        /// <summary>
        /// 机构添加方法
        /// </summary>
        /// <param name="viewModel">The view model.</param>
        /// <returns>IActionResult.</returns>
        [HttpPost]
        public override IActionResult Add(ViewModel viewModel)
        {
            SYS_ORG OrgModel = new SYS_ORG();
            OrgModel = JsonConvert.DeserializeObject<SYS_ORG>(viewModel.JsonModel1);
            return Json(_orgHelper.Save(OrgModel));
        }


        /// <summary>
        /// 机构编辑方法
        /// </summary>
        /// <param name="viewModel">The view model.</param>
        /// <returns>IActionResult.</returns>
        [HttpPost]
        public override IActionResult Edit(ViewModel viewModel)
        {
            SYS_ORG OrgModel = new SYS_ORG();
            OrgModel = JsonConvert.DeserializeObject<SYS_ORG>(viewModel.JsonModel1);
            return Json(_orgHelper.Save(OrgModel));
        }

        /// <summary>
        /// 机构删除方法
        /// </summary>
        /// <param name="viewModel">The view model.</param>
        /// <returns>IActionResult.</returns>
        [HttpPost]
        public override IActionResult Delete(ViewModel viewModel)
        {
            SYS_ORG OrgModel = new SYS_ORG();
            OrgModel = JsonConvert.DeserializeObject<SYS_ORG>(viewModel.JsonModel1);
            return (Json(_orgHelper.Delete(OrgModel)));
        }


    }
}