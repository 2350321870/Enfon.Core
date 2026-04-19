// ***********************************************************************
// Assembly         : Enfon_Web
// Author           : 顾勤超
// Created          : 05-27-2019
//
// Last Modified By : 顾勤超
// Last Modified On : 04-03-2019
// ***********************************************************************
// <copyright file="InOutStockModel.cs" company="Enfon_Web">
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
    /// 出入库统计表
    /// </summary>
    public class InoutStockData
    {
        /// <summary>
        /// 物料编码
        /// </summary>
        /// <value>The mater code.</value>
        public string MaterCode { get; set; }

        /// <summary>
        /// 出库数量
        /// </summary>
        /// <value>The out number.</value>
        public string OutNum { get; set; }

        /// <summary>
        /// 入库数量
        /// </summary>
        /// <value>The in number.</value>
        public string InNum { get; set; }

    }


    /// <summary>
    /// Class InoutStockDataForDate.
    /// </summary>
    public class InoutStockDataForDate
    {
        /// <summary>
        /// 物料编码
        /// </summary>
        /// <value>The date.</value>
        public string Date { get; set; }

        /// <summary>
        /// 白班出库数量
        /// </summary>
        /// <value>The day out number.</value>
        public string DayOutNum { get; set; }

        /// <summary>
        /// 白班入库数量
        /// </summary>
        /// <value>The day in number.</value>
        public string DayInNum { get; set; }

        /// <summary>
        /// 夜班出库数量
        /// </summary>
        /// <value>The night out number.</value>
        public string NightOutNum { get; set; }

        /// <summary>
        /// 夜班入库数量
        /// </summary>
        /// <value>The night in number.</value>
        public string NightInNum { get; set; }



    }

    /// <summary>
    /// 出入库详细统计表
    /// </summary>
    public class InoutStockDataForMater
    {
        /// <summary>
        /// 时间
        /// </summary>
        /// <value>The trans date.</value>
        public string TransDate { get; set; }

        /// <summary>
        /// 出库数量
        /// </summary>
        /// <value>The out number.</value>
        public string OutNum { get; set; }

        /// <summary>
        /// 入库数量
        /// </summary>
        /// <value>The in number.</value>
        public string InNum { get; set; }

    }
}
