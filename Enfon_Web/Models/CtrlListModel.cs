// ***********************************************************************
// Assembly         : Enfon_Web
// Author           : 顾勤超
// Created          : 05-27-2019
//
// Last Modified By : 顾勤超
// Last Modified On : 01-23-2019
// ***********************************************************************
// <copyright file="CtrlListModel.cs" company="Enfon_Web">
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
    /// Class CtrlListModel.
    /// </summary>
    public class CtrlListModel
    {
        /// <summary>
        /// 主控柜
        /// </summary>
        /// <value>The ecl control.</value>
        public IList<EFWCS_CONTROLLER> EclCtrl { get; set; } = new List<EFWCS_CONTROLLER>();

        /// <summary>
        /// 穿梭板
        /// </summary>
        /// <value>The shuttle control.</value>
        public IList<ShuttleCtrlViewModel> ShuttleCtrl { get; set; } =  new List<ShuttleCtrlViewModel>();

        /// <summary>
        /// 穿梭车
        /// </summary>
        /// <value>The RGV control.</value>
        public IList<EFWCS_CONTROLLER> RgvCtrl { get; set; } = new List<EFWCS_CONTROLLER>();

        /// <summary>
        /// Led
        /// </summary>
        /// <value>The led control.</value>
        public IList<EFWCS_CONTROLLER> LedCtrl { get; set; } = new List<EFWCS_CONTROLLER>();
    }
}
