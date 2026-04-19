// ***********************************************************************
// Assembly         : Enfon_Web
// Author           : 顾勤超
// Created          : 05-27-2019
//
// Last Modified By : 顾勤超
// Last Modified On : 02-28-2019
// ***********************************************************************
// <copyright file="ViewModel.cs" company="Enfon_Web">
//     Copyright (c) 上海音锋机器人股份有限公司. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Runtime.Serialization;

namespace Enfon_Web.Models
{
    /// <summary>
    /// Class ViewModel.
    /// </summary>
    [DataContract]
    public class ViewModel
    {
        /// <summary>
        /// Id
        /// </summary>
        /// <value>The identifier.</value>
        public string Id { get; set; }

        /// <summary>
        /// 当前页
        /// </summary>
        /// <value>The page.</value>
        public int Page { get; set; } = 1;

        /// <summary>
        /// 当前页行数
        /// </summary>
        /// <value>The size of the page.</value>
        public int PageSize { get; set; } = 20;

        /// <summary>
        /// 总行数
        /// </summary>
        /// <value>The count.</value>
        public int Count { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        /// <value>The status.</value>
        public string Status { get; set; }

        /// <summary>
        /// 开始时间
        /// </summary>
        /// <value>The start date.</value>
        public DateTime StartDate { get; set; }

        /// <summary>
        /// 结束时间
        /// </summary>
        /// <value>The end date.</value>
        public DateTime EndDate { get; set; }

        /// <summary>
        /// json字符串对象1
        /// </summary>
        /// <value>The json model1.</value>
        public string JsonModel1 { get; set; }

        /// <summary>
        /// json字符串对象2
        /// </summary>
        /// <value>The json model2.</value>
        public string JsonModel2 { get; set; }

    }
}
