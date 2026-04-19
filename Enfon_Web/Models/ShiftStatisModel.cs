// ***********************************************************************
// Assembly         : Enfon_Web
// Author           : 顾勤超
// Created          : 05-27-2019
//
// Last Modified By : 顾勤超
// Last Modified On : 12-21-2018
// ***********************************************************************
// <copyright file="ShiftStatisModel.cs" company="Enfon_Web">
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
    /// 单据数据
    /// </summary>
    public class TransModel
    {
        /// <summary>
        /// 单据号
        /// </summary>
        /// <value>The trans identifier.</value>
        public string TRANS_ID { get; set; }


        /// <summary>
        /// 完成时间
        /// </summary>
        /// <value>The date finish.</value>
        public DateTime DATE_FINISH { get; set; }


        /// <summary>
        /// 状态
        /// </summary>
        /// <value>The status.</value>
        public string STATUS { get; set; }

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
        /// 计划数量
        /// </summary>
        /// <value>The qty trans.</value>
        public int QTY_TRANS { get; set; }

        /// <summary>
        /// 锁定数量
        /// </summary>
        /// <value>The qty lock.</value>
        public int QTY_LOCK { get; set; }

        /// <summary>
        /// 实际出库量
        /// </summary>
        /// <value>The qty actuality.</value>
        public int QTY_ACTUALITY { get; set; }

        /// <summary>
        /// 出入库标识
        /// </summary>
        /// <value>The inout flag.</value>
        public string INOUT_FLAG { get; set; }
    }
    /// <summary>
    /// 班组统计报表
    /// </summary>
    public class ShiftStatisModel
    {

        /// <summary>
        /// 统计时间
        /// </summary>
        /// <value>The op time.</value>
        public DateTime OpTime { get; set; }

        /// <summary>
        /// 操作类型
        /// </summary>
        /// <value>The type of the op.</value>
        public string OpType { get; set; }

        /// <summary>
        /// 白班出库数量
        /// </summary>
        /// <value>The day time qty.</value>
        public int DayTimeQty { get; set; }

        /// <summary>
        /// 白班出库托数
        /// </summary>
        /// <value>The day time salver.</value>
        public int DayTimeSalver { get; set; }

        /// <summary>
        /// 晚班出库数量
        /// </summary>
        /// <value>The night qty.</value>
        public int NightQty { get; set; }

        /// <summary>
        /// 晚班出库托数
        /// </summary>
        /// <value>The night salver.</value>
        public int NightSalver { get; set; }

        /// <summary>
        /// 数量汇总
        /// </summary>
        /// <value>The qty collect.</value>
        public int QtyCollect { get; set; }

        /// <summary>
        /// 托数汇总
        /// </summary>
        /// <value>The salver collect.</value>
        public int SalverCollect { get; set; }

        /// <summary>
        /// 样式。
        /// </summary>
        public string style { get; set; }

        /// <summary>
        /// 负荷。
        /// </summary>
        public double Load { get; set; }
    }
}
