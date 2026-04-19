// ***********************************************************************
// Assembly         : Enfon_Web
// Author           : 顾勤超
// Created          : 05-27-2019
//
// Last Modified By : 顾勤超
// Last Modified On : 10-16-2018
// ***********************************************************************
// <copyright file="LeftMenuViewModels.cs" company="Enfon_Web">
//     Copyright (c) 上海音锋机器人股份有限公司. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Enfon_Web.Models
{
    /// <summary>
    /// Class LeftMenuViewModels.
    /// </summary>
    public class LeftMenuViewModels
    {
        /// <summary>
        /// Gets or sets the module data list.
        /// </summary>
        /// <value>The module data list.</value>
        public IList<LeftModuleData> ModuleDataList { get; set; }
        /// <summary>
        /// Gets or sets the first leven menus.
        /// </summary>
        /// <value>The first leven menus.</value>
        public String FirstLevenMenus { get; set; }
        /// <summary>
        /// Gets or sets the sub leven menus.
        /// </summary>
        /// <value>The sub leven menus.</value>
        public String SubLevenMenus { get; set; }
        /// <summary>
        /// Initializes a new instance of the <see cref="LeftMenuViewModels"/> class.
        /// </summary>
        public LeftMenuViewModels()
        {
            ModuleDataList = new List<LeftModuleData>();
        }
    }

    /// <summary>
    /// Class LeftModuleData.
    /// </summary>
    public class LeftModuleData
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
        /// Gets or sets the menu icon.
        /// </summary>
        /// <value>The menu icon.</value>
        public string MenuIcon { get; set; }
        /// <summary>
        /// Gets or sets the meun data list.
        /// </summary>
        /// <value>The meun data list.</value>
        public IList<LeftMenuData> MeunDataList { get; set; }
        /// <summary>
        /// Initializes a new instance of the <see cref="LeftModuleData"/> class.
        /// </summary>
        public LeftModuleData()
        {
            MeunDataList = new List<LeftMenuData>();
        }
    }

    /// <summary>
    /// Class LeftMenuData.
    /// </summary>
    public class LeftMenuData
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
        /// Gets or sets the type of the node.
        /// </summary>
        /// <value>The type of the node.</value>
        public string NodeType { get; set; }
        /// <summary>
        /// Gets or sets the link URL.
        /// </summary>
        /// <value>The link URL.</value>
        public string LinkUrl { get; set; }
        /// <summary>
        /// Gets or sets the sort no.
        /// </summary>
        /// <value>The sort no.</value>
        public int SortNO { get; set; }
        /// <summary>
        /// Gets or sets the option count.
        /// </summary>
        /// <value>The option count.</value>
        public int OptionCount { get; set; } = 0;
    }
}
