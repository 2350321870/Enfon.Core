// ***********************************************************************
// Assembly         : Enfon_Web
// Author           : 顾勤超
// Created          : 05-27-2019
//
// Last Modified By : 顾勤超
// Last Modified On : 05-29-2019
// ***********************************************************************
// <copyright file="UserModel.cs" company="Enfon_Web">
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
    /// Class UserModel.
    /// </summary>
    public class UserModel
    {
        /// <summary>
        /// 角色Id
        /// </summary>
        /// <value>The role identifier.</value>
        public string Role_Id { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        /// <value>The user no.</value>
        public string UserNO { get; set; }
        /// <summary>
        /// 机构名称
        /// </summary>
        /// <value>The org no.</value>
        public string OrgNo { get; set; }

        /// <summary>
        /// 名字
        /// </summary>
        /// <value>The name.</value>
        public string Name { get; set; }

        /// <summary>
        /// 登录ID
        /// </summary>
        /// <value>The logonid.</value>
        public string Logonid { get; set; }

        /// <summary>
        /// 密码
        /// </summary>
        /// <value>The password.</value>
        public string Password { get; set; }


        /// <summary>
        /// 是否可用
        /// </summary>
        /// <value>The is valid.</value>
        public string IsValid { get; set; }

        /// <summary>
        /// 在线标识
        /// </summary>
        /// <value>The online flag.</value>
        public string OnlineFlag { get; set; }
    }
}
