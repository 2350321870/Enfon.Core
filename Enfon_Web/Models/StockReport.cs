// ***********************************************************************
// Assembly         : Enfon_Web
// Author           : 顾勤超
// Created          : 05-27-2019
//
// Last Modified By : 顾勤超
// Last Modified On : 12-26-2018
// ***********************************************************************
// <copyright file="StockReport.cs" company="Enfon_Web">
//     Copyright (c) 上海音锋机器人股份有限公司. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************
using System;
using System.Data;

namespace Enfon_Web
{
    /// <summary>
    /// 表示出库报表统计。
    /// </summary>
    public class StockReport
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="StockReport"/> class.
        /// </summary>
        public StockReport()
        {
            this.QTY_OUTFREQUENCY = 1;
        }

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

        /// <summary>
        /// 获取或者设置一个值，表示物料出库频率。
        /// </summary>
        /// <value>The qty outfrequency.</value>
        public Int32 QTY_OUTFREQUENCY { get; set; }

        /// <summary>
        /// 单号
        /// </summary>
        /// <value>The trans identifier.</value>
        public string TRANS_ID { get; set; }

        public static StockReport FromDataRow(DataRow row)
        {
            return new StockReport
            {
                MATERIAL_ID = row.IsNull(nameof(MATERIAL_ID)) ? string.Empty : (string)row[nameof(MATERIAL_ID)],
                MATERIAL_CODE = row.IsNull(nameof(MATERIAL_CODE)) ? string.Empty : (string)row[nameof(MATERIAL_CODE)],
                MATERIAL_NAME = row.IsNull(nameof(MATERIAL_NAME)) ? string.Empty : (string)row[nameof(MATERIAL_NAME)],
                QTY_ACTUALITY = Convert.ToInt32(row[nameof(QTY_ACTUALITY)]),
                QTY_TRAYCOUNT = Convert.ToInt32(row[nameof(QTY_TRAYCOUNT)])
            };
        }
    }
}
