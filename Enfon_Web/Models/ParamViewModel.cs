// ***********************************************************************
// Assembly         : Enfon_Web
// Author           : 顾勤超
// Created          : 05-27-2019
//
// Last Modified By : 顾勤超
// Last Modified On : 11-01-2018
// ***********************************************************************
// <copyright file="ParamViewModel.cs" company="Enfon_Web">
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
    /// Class ParamViewModel.
    /// </summary>
    public class ParamViewModel
    {
        /// <summary>
        /// Gets or sets the parameter.
        /// </summary>
        /// <value>The parameter.</value>
        public SYS_PARAMS Param { get; set; }

        /// <summary>
        /// Gets or sets the parameter class.
        /// </summary>
        /// <value>The parameter class.</value>
        public SYS_PARAM_CLASS Param_Class { get; set; }

        /// <summary>
        /// Initializes a new instance of the <see cref="ParamViewModel"/> class.
        /// </summary>
        public ParamViewModel()
        {
            Param = new SYS_PARAMS();
            Param_Class = new SYS_PARAM_CLASS();
        }
    }
}
