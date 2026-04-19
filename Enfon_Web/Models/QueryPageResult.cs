// ***********************************************************************
// Assembly         : Enfon_Web
// Author           : 顾勤超
// Created          : 05-27-2019
//
// Last Modified By : 顾勤超
// Last Modified On : 02-28-2019
// ***********************************************************************
// <copyright file="QueryPageResult.cs" company="Enfon_Web">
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
    /// Class TaskPageResult.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public class TaskPageResult<T>
    {
        /// <summary>
        /// Gets or sets the doing count.
        /// </summary>
        /// <value>The doing count.</value>
        public int DoingCount { get; set; } = 0;
        /// <summary>
        /// Gets or sets the list.
        /// </summary>
        /// <value>The list.</value>
        public IList<T> List { get; set; }
        /// <summary>
        /// Gets or sets the page setting.
        /// </summary>
        /// <value>The page setting.</value>
        public QueryPage PageSetting { get; set; }
    }

    /// <summary>
    /// Class QueryPageResult.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public class QueryPageResult<T>
    {
        //public System.Data.DataTable Table { get; set; }
        /// <summary>
        /// Gets or sets the list.
        /// </summary>
        /// <value>The list.</value>
        public IList<T> List { get; set; }
        /// <summary>
        /// Gets or sets the page setting.
        /// </summary>
        /// <value>The page setting.</value>
        public QueryPage PageSetting {get; set; }
    }

    /// <summary>
    /// Class QueryPage.
    /// </summary>
    public class QueryPage
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="QueryPage"/> class.
        /// </summary>
        /// <param name="totalRowsCount">The total rows count.</param>
        /// <param name="pageNO">The page no.</param>
        public QueryPage(int totalRowsCount,int pageNO)
        {
            TotalRowsCount = totalRowsCount;
            PageNo = pageNO;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="QueryPage"/> class.
        /// </summary>
        /// <param name="totalRowsCount">The total rows count.</param>
        /// <param name="pageNO">The page no.</param>
        /// <param name="pageSize">Size of the page.</param>
        public QueryPage(int totalRowsCount, int pageNO,int pageSize)
        {
            TotalRowsCount = totalRowsCount;
            PageNo = pageNO;
            PageSize = pageSize;
        }
        /// <summary>
        /// 第几页
        /// </summary>
        public int PageNo = 1;
        /// <summary>
        /// 每页记录数
        /// </summary>
        public int PageSize = 30;
        /// <summary>
        /// 总记录数
        /// </summary>
        public int TotalRowsCount = 0;
        /// <summary>
        /// Gets the total page.
        /// </summary>
        /// <value>The total page.</value>
        public int TotalPage
        {
            get
            {
                return Convert.ToInt32(Math.Ceiling((double)((double)TotalRowsCount / (double)PageSize)));
            }
        }

        /// <summary>
        /// 获取或者设置一个值，表示合计数量。----by lizixin 2018-12-13
        /// </summary>
        /// <value>The sum count.</value>
        public Int32 SumCount { get; set; }
    }
}
