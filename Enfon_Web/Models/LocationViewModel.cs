// ***********************************************************************
// Assembly         : Enfon_Web
// Author           : 顾勤超
// Created          : 05-27-2019
//
// Last Modified By : 顾勤超
// Last Modified On : 12-23-2018
// ***********************************************************************
// <copyright file="LocationViewModel.cs" company="Enfon_Web">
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
    /// Class LocationViewModel.
    /// </summary>
    public class LocationViewModel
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
        /// Gets or sets the loc type ids.
        /// </summary>
        /// <value>The loc type ids.</value>
        public List<string> LocTypeIds { get; set; }

        /// <summary>
        /// Gets or sets the loc no.
        /// </summary>
        /// <value>The loc no.</value>
        public string LocNO { get; set; }

        /// <summary>
        /// Gets or sets the name of the loc.
        /// </summary>
        /// <value>The name of the loc.</value>
        public string LocName { get; set; }

        /// <summary>
        /// Gets or sets the load status.
        /// </summary>
        /// <value>The load status.</value>
        public string Load_Status { get; set; }

        /// <summary>
        /// Gets or sets the use status.
        /// </summary>
        /// <value>The use status.</value>
        public string Use_Status { get; set; }

        /// <summary>
        /// Gets or sets the layer identifier.
        /// </summary>
        /// <value>The layer identifier.</value>
        public string Layer_Id { get; set; }

        /// <summary>
        /// Gets or sets the row identifier.
        /// </summary>
        /// <value>The row identifier.</value>
        public string Row_Id { get; set; }

        /// <summary>
        /// Initializes a new instance of the <see cref="LocationViewModel"/> class.
        /// </summary>
        public LocationViewModel()
        {
            LocTypeIds = new List<string>();
        }
    }
}
