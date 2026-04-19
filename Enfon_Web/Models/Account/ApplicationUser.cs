// ***********************************************************************
// Assembly         : Enfon_Web
// Author           : 顾勤超
// Created          : 05-27-2019
//
// Last Modified By : 顾勤超
// Last Modified On : 10-16-2018
// ***********************************************************************
// <copyright file="ApplicationUser.cs" company="Enfon_Web">
//     Copyright (c) 上海音锋机器人股份有限公司. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace Enfon_Web.Models
{
    /// <summary>
    /// Class ApplicationUser.
    /// </summary>
    /// <seealso cref="Microsoft.AspNetCore.Identity.IdentityUser{System.String}" />
    public class ApplicationUser:IdentityUser<string>
    {
        /// <summary>
        /// Gets or sets the primary key for this user.
        /// </summary>
        /// <value>The identifier.</value>
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Key]
        public override string Id { get; set; }
        /// <summary>
        /// 机构代码
        /// </summary>
        /// <value>The org no.</value>
        public string OrgNO { get; set; }
        /// <summary>
        /// 机构名称
        /// </summary>
        /// <value>The name of the org.</value>
        public string OrgName { get; set; }
        /// <summary>
        /// 登录帐户
        /// </summary>
        /// <value>The logon identifier.</value>
        public string LogonId { get; set; }
        /// <summary>
        /// 登录密码
        /// </summary>
        /// <value>The password.</value>
        public string Password { get; set;}
    }
}
