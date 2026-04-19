// ***********************************************************************
// Assembly         : Enfon_Web
// Author           : 顾勤超
// Created          : 05-27-2019
//
// Last Modified By : 顾勤超
// Last Modified On : 03-30-2019
// ***********************************************************************
// <copyright file="UtilizationModel.cs" company="Enfon_Web">
//     Copyright (c) 上海音锋机器人股份有限公司. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Enfon_Web.Models.Charts
{
    /// <summary>
    /// Class UtilizationModel.
    /// </summary>
    public class UtilizationModel
    {
        /// <summary>
        /// 层Id
        /// </summary>
        /// <value>The layid.</value>
        public string Layid { get; set; }

        /// <summary>
        /// 总货位数
        /// </summary>
        /// <value>The lloc.</value>
        public string Lloc { get; set; }

        /// <summary>
        /// 空托盘数
        /// </summary>
        /// <value>The ectnr.</value>
        public string Ectnr { get; set; }

        /// <summary>
        /// 实托盘数
        /// </summary>
        /// <value>The MCTNR.</value>
        public string Mctnr { get; set; }

        /// <summary>
        /// 空货位
        /// </summary>
        /// <value>The eloc.</value>
        public string Eloc { get; set; }
    }
}
