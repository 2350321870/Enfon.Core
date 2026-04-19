// ***********************************************************************
// Assembly         : Enfon_Web
// Author           : 顾勤超
// Created          : 05-27-2019
//
// Last Modified By : 顾勤超
// Last Modified On : 12-23-2018
// ***********************************************************************
// <copyright file="CtnrViewModel.cs" company="Enfon_Web">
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
    /// Class CtnrViewModel.
    /// </summary>
    public class CtnrViewModel
    {

        /// <summary>
        /// Gets or sets the page.
        /// </summary>
        /// <value>The page.</value>
        public int Page { get; set; } = 1;

        /// <summary>
        /// Gets or sets the size of the page.
        /// </summary>
        /// <value>The size of the page.</value>
        public int PageSize { get; set; } = 20;


        /// <summary>
        /// 容器ID
        /// </summary>
        /// <value>The container identifier.</value>
        public string Container_Id { get; set; }


        /// <summary>
        /// 容器编号
        /// </summary>
        /// <value>The container no.</value>
        public string Container_No { get; set; }

        /// <summary>
        /// 关联容器编号
        /// </summary>
        /// <value>The relate no.</value>
        public string Relate_No { get; set; }

        /// <summary>
        /// 容器类型
        /// </summary>
        /// <value>The type of the container.</value>
        public string Container_Type { get; set; }

        /// <summary>
        /// 当前容器位置
        /// </summary>
        /// <value>The location identifier.</value>
        public string Location_Id { get; set; }

        /// <summary>
        /// 容器的源位置
        /// </summary>
        /// <value>The source identifier.</value>
        public string Source_Id { get; set; }

        /// <summary>
        /// 容器的目标位置
        /// </summary>
        /// <value>The destination identifier.</value>
        public string Destination_Id { get; set; }

        /// <summary>
        /// 是否工作
        /// </summary>
        /// <value>The have job.</value>
        public string HaveJob { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        /// <value>The date create.</value>
        public DateTime? Date_Create { get; set; }

        /// <summary>
        /// 结束时间
        /// </summary>
        /// <value>The date finish.</value>
        public DateTime? Date_Finish { get; set; }

        /// <summary>
        /// 容器状态
        /// </summary>
        /// <value>The status.</value>
        public string Status { get; set; }

        /// <summary>
        /// 仓库编码
        /// </summary>
        /// <value>The warehouse identifier.</value>
        public string Warehouse_Id { get; set; }

        /// <summary>
        /// 创建人ID
        /// </summary>
        /// <value>The create identifier.</value>
        public string Create_Id { get; set; }

        /// <summary>
        /// 创建人名称
        /// </summary>
        /// <value>The name of the create.</value>
        public string Create_Name { get; set; }

        /// <summary>
        /// 更新时间
        /// </summary>
        /// <value>The date changed.</value>
        public DateTime? Date_Changed { get; set; }

        /// <summary>
        /// Gets or sets the start date.
        /// </summary>
        /// <value>The start date.</value>
        public DateTime? StartDate { get; set; }

        /// <summary>
        /// Gets or sets the end date.
        /// </summary>
        /// <value>The end date.</value>
        public DateTime? EndDate { get; set; }


    }


    /// <summary>
    /// Class CtnrDataViewModel.
    /// </summary>
    public class CtnrDataViewModel
    {
        /// <summary>
        /// Gets or sets the CTNR data.
        /// </summary>
        /// <value>The CTNR data.</value>
        public EFWMS_CONTAINER ctnrData { get; set; }

        /// <summary>
        /// Gets or sets the CTNR detail data.
        /// </summary>
        /// <value>The CTNR detail data.</value>
        public IList<EFWMS_CONTAINERDETAIL> ctnrDetailData { get; set; }

        /// <summary>
        /// Initializes a new instance of the <see cref="CtnrDataViewModel"/> class.
        /// </summary>
        public CtnrDataViewModel()
        {
            ctnrData = new EFWMS_CONTAINER();
            ctnrDetailData = new List<EFWMS_CONTAINERDETAIL>();
        }

    }

    /// <summary>
    /// 容器详细信息实体
    /// </summary>
    public class Ctnr_ContainerModel
    {
        /// <summary>
        /// 物料ID
        /// </summary>
        /// <value>The material identifier.</value>
        public string MATERIAL_ID { get; set; }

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
        /// 规格
        /// </summary>
        /// <value>The specification.</value>
        public string SPECIFICATION { get; set; }

        /// <summary>
        /// 批次号
        /// </summary>
        /// <value>The batch no.</value>
        public string BATCH_NO { get; set; }

        /// <summary>
        /// 数量
        /// </summary>
        /// <value>The qty stock.</value>
        public string QTY_STOCK { get; set; }

        /// <summary>
        /// 拣选数量
        /// </summary>
        /// <value>The qty choose.</value>
        public string QTY_CHOOSE { get; set; }

        /// <summary>
        /// 单位
        /// </summary>
        /// <value>The unit identifier.</value>
        public string UNIT_ID { get; set; }

        /// <summary>
        /// 统计单位
        /// </summary>
        /// <value>The statistic unit.</value>
        public string STATISTIC_UNIT { get; set; }

        /// <summary>
        /// 质量标识
        /// </summary>
        /// <value>The qulity flag.</value>
        public string QULITY_FLAG { get; set; }

    }

}
