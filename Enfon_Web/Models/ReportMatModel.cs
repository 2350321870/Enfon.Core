// ***********************************************************************
// Assembly         : Enfon_Web
// Author           : 顾勤超
// Created          : 05-27-2019
//
// Last Modified By : 顾勤超
// Last Modified On : 12-22-2018
// ***********************************************************************
// <copyright file="ReportMatModel.cs" company="Enfon_Web">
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
    /// Class ReportMatModel.
    /// </summary>
    public class ReportMatModel
    {
        /// <summary>
        /// 获取或者设置一个值，表示物料唯一标记。
        /// </summary>
        /// <value>The material identifier.</value>
        public String MATERIAL_ID { get; set; }

        /// <summary>
        /// 获取或者设置一个值，表示物料编码。
        /// </summary>
        /// <value>The material code.</value>
        public String MATERIAL_CODE { get; set; }

        /// <summary>
        /// 获取或者设置一个值，表示物料名称。
        /// </summary>
        /// <value>The name of the material.</value>
        public String MATERIAL_NAME { get; set; }

        /// <summary>
        /// 获取或者设置一个值，表示物料总数。
        /// </summary>
        /// <value>The qty actuality.</value>
        public Int32 QTY_ACTUALITY { get; set; }

        /// <summary>
        /// 获取或者设置一个值，表示物料的栈板数量。
        /// </summary>
        /// <value>The qty traycount.</value>
        public Int32 QTY_TRAYCOUNT { get; set; }
    }
}
