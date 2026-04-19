// ***********************************************************************
// Assembly         : Enfon_Web
// Author           : 顾勤超
// Created          : 05-27-2019
//
// Last Modified By : 顾勤超
// Last Modified On : 11-01-2018
// ***********************************************************************
// <copyright file="RoleFuncModel.cs" company="Enfon_Web">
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
    /// Class RoleFuncModel.
    /// </summary>
    public class RoleFuncModel
    {
        /// <summary>
        /// Gets or sets the role identifier.
        /// </summary>
        /// <value>The role identifier.</value>
        public string Role_Id { get; set; }

        /// <summary>
        /// Gets or sets the data list.
        /// </summary>
        /// <value>The data list.</value>
        public IList<SYS_ROLEFUN> DataList { get; set; } = new List<SYS_ROLEFUN>();

    }

    /// <summary>
    /// Class ActionAuth.
    /// </summary>
    public class ActionAuth
    {
        /// <summary>
        /// 方法名
        /// </summary>
        /// <value>The action.</value>
        public string Action { get; set; }

        /// <summary>
        /// 是否有控制权限
        /// </summary>
        /// <value><c>true</c> if authentication; otherwise, <c>false</c>.</value>
        public bool Auth { get; set; }
    }
}
