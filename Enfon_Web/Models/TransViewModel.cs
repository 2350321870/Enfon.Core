// ***********************************************************************
// Assembly         : Enfon_Web
// Author           : 顾勤超
// Created          : 05-27-2019
//
// Last Modified By : 顾勤超
// Last Modified On : 12-23-2018
// ***********************************************************************
// <copyright file="TransViewModel.cs" company="Enfon_Web">
//     Copyright (c) 上海音锋机器人股份有限公司. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************
using Enfon.EntityDataModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Enfon_Web.Models
{
    /// <summary>
    /// Class ProductOutView.
    /// </summary>
    public class ProductOutView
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
        /// Gets or sets the trans no.
        /// </summary>
        /// <value>The trans no.</value>
        public string TransNO { get; set; }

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

    /// <summary>
    /// Class TransViewModel.
    /// </summary>
    public class TransViewModel
    {
        /// <summary>
        /// Gets or sets the trans data.
        /// </summary>
        /// <value>The trans data.</value>
        public EFWMS_TRANS transData { get; set;}

        /// <summary>
        /// Gets or sets the trans detail data.
        /// </summary>
        /// <value>The trans detail data.</value>
        public IList<EFWMS_TRANSDETAIL> transDetailData { get; set; }

        /// <summary>
        /// Initializes a new instance of the <see cref="TransViewModel"/> class.
        /// </summary>
        public TransViewModel()
        {
            transData = new EFWMS_TRANS();
            transDetailData = new List<EFWMS_TRANSDETAIL>();
        }
    }

    //public class TransViewTable
    //{
    //    public 
    //}

    /// <summary>
    /// Class ProductOutReportView.
    /// </summary>
    public class ProductOutReportView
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
