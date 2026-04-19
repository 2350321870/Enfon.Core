// ***********************************************************************
// Assembly         : Enfon_Web
// Author           : 顾勤超
// Created          : 05-27-2019
//
// Last Modified By : 顾勤超
// Last Modified On : 12-23-2018
// ***********************************************************************
// <copyright file="CarryTaskViewModel.cs" company="Enfon_Web">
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
    /// Class CarryTaskViewModel.
    /// </summary>
    public class CarryTaskViewModel
    {
        /// <summary>
        /// Gets or sets the page.
        /// </summary>
        /// <value>The page.</value>
        public int Page { get; set; } = 1;

        /// <summary>
        /// Gets or sets the size of the page.
        /// </summary>
        /// <value>The size of the page.</value>
        public int PageSize { get; set; } = 20;

        /// <summary>
        /// Gets or sets the task number.
        /// </summary>
        /// <value>The task number.</value>
        public string TaskNum { get; set; }

        /// <summary>
        /// Gets or sets the container number.
        /// </summary>
        /// <value>The container number.</value>
        public string Container_Num { get; set; }

        /// <summary>
        /// Gets or sets the bussiness identifier.
        /// </summary>
        /// <value>The bussiness identifier.</value>
        public string Bussiness_Id { get; set; }

        /// <summary>
        /// Gets or sets the status.
        /// </summary>
        /// <value>The status.</value>
        public string Status { get; set; }

        /// <summary>
        /// Gets or sets the start date.
        /// </summary>
        /// <value>The start date.</value>
        public DateTime? StartDate { get; set; }

        /// <summary>
        /// Gets or sets the end date.
        /// </summary>
        /// <value>The end date.</value>
        public DateTime? EndDate { get; set; }
    }
}
