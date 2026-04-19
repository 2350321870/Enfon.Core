// ***********************************************************************
// Assembly         : Enfon_Web
// Author           : 顾勤超
// Created          : 05-27-2019
//
// Last Modified By : 顾勤超
// Last Modified On : 10-16-2018
// ***********************************************************************
// <copyright file="SysRoleViewModel.cs" company="Enfon_Web">
//     Copyright (c) 上海音锋机器人股份有限公司. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Enfon.EntityDataModel;
namespace Enfon_Web.Models
{
    /// <summary>
    /// Class SysRoleViewModel.
    /// </summary>
    public class SysRoleViewModel
    {
        /// <summary>
        /// Gets or sets the system role.
        /// </summary>
        /// <value>The system role.</value>
        public SYS_ROLE sysRole { get; set; }
        /// <summary>
        /// Gets or sets the module data list.
        /// </summary>
        /// <value>The module data list.</value>
        public IList<ModuleData> ModuleDataList { get; set; }

        /// <summary>
        /// Initializes a new instance of the <see cref="SysRoleViewModel"/> class.
        /// </summary>
        public SysRoleViewModel()
        {
            ModuleDataList = new List<ModuleData>();
        }
    }
    /// <summary>
    /// Class ModuleData.
    /// </summary>
    public class ModuleData
    {
        /// <summary>
        /// Gets or sets the function identifier.
        /// </summary>
        /// <value>The function identifier.</value>
        public string Func_Id { get; set; }
        /// <summary>
        /// Gets or sets the menu no.
        /// </summary>
        /// <value>The menu no.</value>
        public string MenuNO { get; set; }
        /// <summary>
        /// Gets or sets the name of the menu.
        /// </summary>
        /// <value>The name of the menu.</value>
        public string MenuName { get; set; }
        /// <summary>
        /// Gets or sets the meun data list.
        /// </summary>
        /// <value>The meun data list.</value>
        public IList<MenuData> MeunDataList { get; set; }
        /// <summary>
        /// Initializes a new instance of the <see cref="ModuleData"/> class.
        /// </summary>
        public ModuleData()
        {
            MeunDataList = new List<MenuData>();
        }
    }

    /// <summary>
    /// Class MenuData.
    /// </summary>
    public class MenuData
    {
        /// <summary>
        /// Gets or sets the function identifier.
        /// </summary>
        /// <value>The function identifier.</value>
        public string Func_Id { get; set; }
        /// <summary>
        /// Gets or sets the menu no.
        /// </summary>
        /// <value>The menu no.</value>
        public string MenuNO { get; set; }
        /// <summary>
        /// Gets or sets the name of the menu.
        /// </summary>
        /// <value>The name of the menu.</value>
        public string MenuName { get; set; }
        /// <summary>
        /// Gets or sets the option count.
        /// </summary>
        /// <value>The option count.</value>
        public int OptionCount { get; set; } = 0;
        /// <summary>
        /// Gets or sets the option funs.
        /// </summary>
        /// <value>The option funs.</value>
        public IList<OptioFun> OptionFuns { get; set;}

        /// <summary>
        /// Initializes a new instance of the <see cref="MenuData"/> class.
        /// </summary>
        public MenuData()
        {
            OptionFuns = new List<OptioFun>();
        }
    }

    /// <summary>
    /// Class OptioFun.
    /// </summary>
    public class OptioFun
    {
        /// <summary>
        /// Gets or sets the name of the option.
        /// </summary>
        /// <value>The name of the option.</value>
        public string OptionName { get; set; }
        /// <summary>
        /// Gets or sets the option code.
        /// </summary>
        /// <value>The option code.</value>
        public string OptionCode { get; set; }
        /// <summary>
        /// Gets or sets the option number.
        /// </summary>
        /// <value>The option number.</value>
        public int OptionNum { get; set; }
        /// <summary>
        /// Gets or sets a value indicating whether this instance is checked.
        /// </summary>
        /// <value><c>true</c> if this instance is checked; otherwise, <c>false</c>.</value>
        public bool IsChecked{ get; set;} = false;
    }
    
}
