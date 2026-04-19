// ***********************************************************************
// Assembly         : Enfon_Web
// Author           : 顾勤超
// Created          : 05-27-2019
//
// Last Modified By : 顾勤超
// Last Modified On : 12-28-2018
// ***********************************************************************
// <copyright file="LocChartViewModel.cs" company="Enfon_Web">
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
    /// 货位图表信息
    /// </summary>
    public class LocChartViewModel
    {
        /// <summary>
        /// 区域号
        /// </summary>
        /// <value>The area code.</value>
        public int AreaCode { get; set; }

        /// <summary>
        /// 行号
        /// </summary>
        /// <value>The row code.</value>
        public int RowCode { get; set; }

        /// <summary>
        /// 行数
        /// </summary>
        /// <value>The row count.</value>
        public int RowCount { get; set; }


        /// <summary>
        /// 方向
        /// </summary>
        /// <value>The area direction.</value>
        public string AreaDirection { get; set; }

        /// <summary>
        /// 位置编码
        /// </summary>
        /// <value>The loc identifier.</value>
        public string LocId { get; set; }

        /// <summary>
        /// 关联位置编码
        /// </summary>
        /// <value>The loc relate.</value>
        public string LocRelate { get; set; }

        /// <summary>
        /// 关联长度
        /// </summary>
        /// <value>The relative count.</value>
        public int RelCount { get; set; }

        /// <summary>
        /// 理论行长度
        /// </summary>
        /// <value>The theory row count.</value>
        public int TheoryRowCount { get; set; }

        /// <summary>
        /// 理论列数
        /// </summary>
        /// <value>The theory colum count.</value>
        public int TheoryColumCount { get; set; }
        /// <summary>
        /// 容器信息
        /// </summary>
        //public List<CtnrModel> CtnrList { get; set; }
    }

    /// <summary>
    /// 容器信息
    /// </summary>
    public class CtnrModel
    {
        /// <summary>
        /// 容器编码
        /// </summary>
        /// <value>The LPN code.</value>
        public string LpnCode { get; set; }

        /// <summary>
        /// 深度
        /// </summary>
        /// <value>The sort.</value>
        public int Sort { get; set; }

        /// <summary>
        /// 物料编码
        /// </summary>
        /// <value>The mat code.</value>
        public string MatCode { get; set; }

        /// <summary>
        /// 物料名称
        /// </summary>
        /// <value>The name of the mat.</value>
        public string MatName { get; set; }

        /// <summary>
        /// 数量
        /// </summary>
        /// <value>The qty.</value>
        public string Qty { get; set; }
        
    }

    /// <summary>
    /// 统计数据
    /// </summary>
    public class StatisticsData
    {
        /// <summary>
        /// 层号
        /// </summary>
        /// <value>The area code.</value>
        public string AreaCode { get; set; }

        /// <summary>
        /// 总货位数
        /// </summary>
        /// <value>All rate.</value>
        public string AllRate { get; set; }


        /// <summary>
        /// 占用货位数
        /// </summary>
        /// <value>The occ rate.</value>
        public string OccRate { get; set; }
        
       
    }


}
