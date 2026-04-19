// ***********************************************************************
// Assembly         : Enfon_Web
// Author           : 顾勤超
// Created          : 05-27-2019
//
// Last Modified By : 顾勤超
// Last Modified On : 04-09-2019
// ***********************************************************************
// <copyright file="SysUserController.cs" company="Enfon_Web">
//     Copyright (c) 上海音锋机器人股份有限公司. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Enfon.EntityDataModel;
using Enfon.General.SysHelper;
using Enfon_Web.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Newtonsoft.Json;
using Microsoft.EntityFrameworkCore;
using Enfon.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Options;
using System.IO;
using Enfon.Wms.General.SysHelper;
using NPOI.SS.UserModel;
using System.Data;
using Microsoft.AspNetCore.Http;
using NPOI.HSSF.UserModel;
using NPOI.XSSF.UserModel;
using System.Web;
using Microsoft.AspNetCore.Hosting;

namespace Enfon_Web.Controllers
{
    /// <summary>
    /// Class SysUserController.
    /// </summary>
    public class SysUserController : BaseController<ViewModel>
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
        /// The cache
        /// </summary>
        private IMemoryCache _cache;
        /// <summary>
        /// The application settings
        /// </summary>
        private AppSettings _appSettings;
        /// <summary>
        /// The accessor
        /// </summary>
        private IHttpContextAccessor _accessor;
        /// <summary>
        /// The hosting environment
        /// </summary>
        private readonly IHostingEnvironment _hostingEnvironment;
        /// <summary>
        /// The database value
        /// </summary>
        private IDbValue _dbValue;


        /// <summary>
        /// Initializes a new instance of the <see cref="SysUserController"/> class.
        /// </summary>
        /// <param name="dbValue">The database value.</param>
        /// <param name="hostingEnvironment">The hosting environment.</param>
        /// <param name="dbContext">The database context.</param>
        /// <param name="appSettings">The application settings.</param>
        /// <param name="cache">The cache.</param>
        /// <param name="userHelper">The user helper.</param>
        /// <param name="accessor">The accessor.</param>
        public SysUserController(IDbValue dbValue, IHostingEnvironment hostingEnvironment,DBEntities dbContext, IOptionsMonitor<AppSettings> appSettings, IMemoryCache cache, IUserHelper userHelper, IHttpContextAccessor accessor)
        {
            _dbContext = dbContext;
            _userHelper = userHelper;
            _cache = cache;
            _appSettings = appSettings.CurrentValue;
            _accessor = accessor;
            _hostingEnvironment = hostingEnvironment;
            _dbValue = dbValue;
        }

        /// <summary>
        /// 用户管理主界面
        /// </summary>
        /// <returns>Task&lt;IActionResult&gt;.</returns>
        public override async Task<IActionResult> Index()
        {
            var OrgList = _dbContext.SYS_ORG.OrderBy(o => o.ORGCODE).ToList();
            ViewBag.OrgList = OrgList;

            return View();
        }

        /// <summary>
        /// 用户管理详细界面
        /// </summary>
        /// <param name="Id">The identifier.</param>
        /// <returns>Task&lt;IActionResult&gt;.</returns>
        /// <exception cref="NotImplementedException"></exception>
        public override  Task<IActionResult> IndexDetail(string Id)
        {
            throw new NotImplementedException();
        }


        /// <summary>
        /// 用户查询
        /// </summary>
        /// <param name="viewModel">The view model.</param>
        /// <returns>IActionResult.</returns>
        [HttpPost]
        public override IActionResult Query(ViewModel viewModel)
        {
            SYS_USER UserModel = new SYS_USER();

            if (!string.IsNullOrEmpty(viewModel.JsonModel1))
            {
                UserModel = JsonConvert.DeserializeObject<SYS_USER>(viewModel.JsonModel1);
            }
            if (string.IsNullOrEmpty(UserModel.LOGONID))
                UserModel.LOGONID = "";
            if (string.IsNullOrEmpty(UserModel.NAME))
                UserModel.NAME = "";
            if (string.IsNullOrEmpty(UserModel.ISVALID))
                UserModel.ISVALID = "";
            var Userlist = _dbContext.SYS_USER.Where(t => t.NAME.Contains(UserModel.NAME) && t.LOGONID.Contains(UserModel.LOGONID) && t.ISVALID.Contains(UserModel.ISVALID)).Join(_dbContext.SYS_ORG, u => u.ORGNO, o => o.ORGNO, (u, o) => new
            {
                u.USERNO,
                u.ORGNO,
                u.NAME,
                u.PASSWORD,
                u.LOGONID,
                u.VALIDDATE,
                u.ISVALID,
                u.ONLINEFLAG,
                o.ORGNAME
            });

            int totalCount = Userlist.Count();
            var PageList = Userlist.Skip((viewModel.Page - 1) * viewModel.PageSize).Take(viewModel.PageSize).ToList<dynamic>();
            TaskPageResult<dynamic> pageList = new TaskPageResult<dynamic> { DoingCount = totalCount, List = PageList, PageSetting = new QueryPage(totalCount, viewModel.Page, viewModel.PageSize) };
            return Json(pageList);

        }

        /// <summary>
        /// 用户添加
        /// </summary>
        /// <param name="viewModel">The view model.</param>
        /// <returns>IActionResult.</returns>
        [HttpPost]
        public override IActionResult Add(ViewModel viewModel)
        {

            SYS_USER UserModel = new SYS_USER();
            UserModel = JsonConvert.DeserializeObject<SYS_USER>(viewModel.JsonModel1);
            string Menu_Key = string.Format("{1}-UserMenu-{0}", UserModel.USERNO, _appSettings.CachePrefix);
            string Permission_Key = string.Format("{1}-Permission-{0}", UserModel.USERNO, _appSettings.CachePrefix);
            _cache.Remove(Menu_Key);
            _cache.Remove(Permission_Key);

            return Json(_userHelper.Save(UserModel));
        }


        /// <summary>
        /// 用户编辑
        /// </summary>
        /// <param name="viewModel">The view model.</param>
        /// <returns>IActionResult.</returns>
        [HttpPost]
        public override IActionResult Edit(ViewModel viewModel)
        {
            SYS_USER UserModel = new SYS_USER();

            UserModel = JsonConvert.DeserializeObject<SYS_USER>(viewModel.JsonModel1);

            string Menu_Key = string.Format("{1}-UserMenu-{0}", UserModel.USERNO, _appSettings.CachePrefix);
            string Permission_Key = string.Format("{1}-Permission-{0}", UserModel.USERNO, _appSettings.CachePrefix);
            _cache.Remove(Menu_Key);
            _cache.Remove(Permission_Key);

            return Json(_userHelper.Save(UserModel));
        }

        /// <summary>
        /// 用户删除
        /// </summary>
        /// <param name="viewModel">The view model.</param>
        /// <returns>IActionResult.</returns>

        [HttpPost]
        public override IActionResult Delete(ViewModel viewModel)
        {
            SYS_USER UserModel = new SYS_USER();
            if (!string.IsNullOrEmpty(viewModel.JsonModel1))
            {
                UserModel = JsonConvert.DeserializeObject<SYS_USER>(viewModel.JsonModel1);
            }
            try
            {
                _dbContext.Remove(UserModel);
                _dbContext.SaveChanges();
                return Json(new ReturnMessage(true, "删除成功！"));
            }
            catch (Exception ex)
            {
                return Json(new ReturnMessage(false, ex.Message));
            }
        }

        /// <summary>
        /// 修改密码
        /// </summary>
        /// <param name="newpwd">The newpwd.</param>
        /// <returns>ActionResult.</returns>
        public ActionResult UpdatePwd(string newpwd)
        {
            try
            {
                var CurrentUser = _dbContext.SYS_USER.Where(m => m.USERNO.Equals(User.Identity.Name)).FirstOrDefault();
                CurrentUser.PASSWORD = newpwd;
                _dbContext.SaveChanges();
                return Json(new ReturnMessage(true, "密码修改成功！"));
            }
            catch (Exception ex)
            {
                return Json(new ReturnMessage(false, ex.Message));
            }

        }

        /// <summary>
        /// 批量添加用户
        /// </summary>
        /// <returns>Task&lt;IActionResult&gt;.</returns>
        [HttpPost]
        public async Task<IActionResult> BatchAddUser()
        {
            try
            {
                var oFile = _accessor.HttpContext.Request.Form.Files["userfile"];
                string webRootPath = _hostingEnvironment.WebRootPath;
                string contentRootPath = _hostingEnvironment.ContentRootPath;
                string fileExt = oFile.FileName; //文件扩展名，不含“.”
                long fileSize = oFile.Length; //获得文件大小，以字节为单位
                string newFileName = System.Guid.NewGuid().ToString()+".xlsx"; //随机生成新的文件名
                var filePath = webRootPath + "\\upload\\" + newFileName;

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await oFile.CopyToAsync(stream);
                }
                
                DataTable dt = ExcelHelper.ExcelToDataTable(filePath);
                IList<UserModel> UserModelList = ConvertHelper.DataTableToList<UserModel>(dt);
                IList<SYS_USERROLE> UserRoleList = new List<SYS_USERROLE>();
                IList<SYS_USER> UserList = new List<SYS_USER>();
                IList<SYS_USER> dbUserList = _dbContext.SYS_USER.ToList();

                foreach (UserModel user in UserModelList)
                {
                    if (dbUserList.Where(m => m.LOGONID.Equals(user.Logonid)).Count() > 0)
                    {
                        continue;
                    }

                    user.UserNO = _dbValue.GetSeqNum("USER", null);

                    SYS_USER _user = new SYS_USER()
                    {
                        USERNO = user.UserNO,
                        ORGNO = int.Parse(user.OrgNo)<10?"0"+user.OrgNo:user.OrgNo,
                        NAME = user.Name,
                        LOGONID = user.Logonid,
                        PASSWORD = user.Password,
                        VALIDDATE = _dbValue.GetDbTime(),
                        ISVALID = user.IsValid,
                        ONLINEFLAG = user.OnlineFlag
                    };

                    SYS_USERROLE userRole = new SYS_USERROLE()
                    {
                        ROLE_ID = user.Role_Id,
                        USER_ID = user.UserNO
                    };
                    UserList.Add(_user);
                    UserRoleList.Add(userRole);

                }

                _dbContext.AddRange(UserList);
                _dbContext.AddRange(UserRoleList);
                _dbContext.SaveChanges();
                return Json(new ReturnMessage(true, "上传成功！"));
            }
            catch (Exception ex)
            {
                return Json(new ReturnMessage(false, "上传失败！"));
            }
        }
    }
}