// ***********************************************************************
// Assembly         : Enfon_Web
// Author           : 顾勤超
// Created          : 05-27-2019
//
// Last Modified By : 顾勤超
// Last Modified On : 12-14-2018
// ***********************************************************************
// <copyright file="ExportModel.cs" company="Enfon_Web">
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
    /// Class StockIn.
    /// </summary>
    public class StockIn
    {
        /// <summary>
        /// Gets or sets the material identifier.
        /// </summary>
        /// <value>The material identifier.</value>
        public string MATERIAL_ID { get; set; } //物料ID

        /// <summary>
        /// Gets or sets the batch no.
        /// </summary>
        /// <value>The batch no.</value>
        public string BATCH_NO { get; set; } //批次号


        /// <summary>
        /// Gets or sets the material code.
        /// </summary>
        /// <value>The material code.</value>
        public string MATERIAL_CODE { get; set; } //物料编码


        /// <summary>
        /// Gets or sets the name of the material.
        /// </summary>
        /// <value>The name of the material.</value>
        public string MATERIAL_NAME { get; set; }  //物料名称


        /// <summary>
        /// Gets or sets the qty actuality.
        /// </summary>
        /// <value>The qty actuality.</value>
        public decimal? QTY_ACTUALITY { get; set; }  //数量


        /// <summary>
        /// Gets or sets the qtystat actuality.
        /// </summary>
        /// <value>The qtystat actuality.</value>
        public decimal? QTYSTAT_ACTUALITY { get; set; }  //统计数量

    }

    /// <summary>
    /// 出库统计
    /// </summary>
    public class StockOut
    {
        /// <summary>
        /// 物料ID
        /// </summary>
        /// <value>The material identifier.</value>
        public string MATERIAL_ID { get; set; }

        /// <summary>
        /// 批次号
        /// </summary>
        /// <value>The batch no.</value>
        public string BATCH_NO { get; set; }

        /// <summary>
        /// 物料编码
        /// </summary>
        /// <value>The material code.</value>
        public string MATERIAL_CODE { get; set; }

        /// <summary>
        /// 物料名称
        /// </summary>
        /// <value>The name of the material.</value>
        public string MATERIAL_NAME { get; set; }

        /// <summary>
        /// 出库数量
        /// </summary>
        /// <value>The qty actuality.</value>
        public Decimal? QTY_ACTUALITY { get; set; }

        /// <summary>
        /// 任务编码
        /// </summary>
        /// <value>The tasknum.</value>
        public Int32 TASKNUM { get; set; }

        /// <summary>
        /// 托盘数
        /// </summary>
        /// <value>The tray count.</value>
        public Int32 TrayCount { get; set; }
    }
}
