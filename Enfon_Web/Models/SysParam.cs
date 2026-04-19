// ***********************************************************************
// Assembly         : Enfon_Web
// Author           : 顾勤超
// Created          : 05-27-2019
//
// Last Modified By : 顾勤超
// Last Modified On : 04-17-2019
// ***********************************************************************
// <copyright file="SysParam.cs" company="Enfon_Web">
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
    /// Class SysParamClass.
    /// </summary>
    public class SysParamClass
    {

        /// <summary>
        /// Gets or sets the system identifier.
        /// </summary>
        /// <value>The system identifier.</value>
        public string SYS_ID { get; set; }
        /// <summary>
        /// Gets or sets the name of the class.
        /// </summary>
        /// <value>The name of the class.</value>
        public string CLASS_NAME { get; set; }

        /// <summary>
        /// Gets or sets the parameter class.
        /// </summary>
        /// <value>The parameter class.</value>
        public string PARAM_CLASS { get; set; }
        /// <summary>
        /// Gets or sets the parameter class status.
        /// </summary>
        /// <value>The parameter class status.</value>
        public string ParamClass_Status { get; set; }
    }
}
