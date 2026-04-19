// ***********************************************************************
// Assembly         : Enfon_Web
// Author           : 顾勤超
// Created          : 05-27-2019
//
// Last Modified By : 顾勤超
// Last Modified On : 05-13-2019
// ***********************************************************************
// <copyright file="ViewTaskModel.cs" company="Enfon_Web">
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
    /// Class ViewTaskModel.
    /// </summary>
    public class ViewTaskModel
    {
        /// <summary>
        /// Gets or sets the warehouse identifier.
        /// </summary>
        /// <value>The warehouse identifier.</value>
        public string WAREHOUSE_ID { get; set; }

        /// <summary>
        /// Gets or sets the tasknum.
        /// </summary>
        /// <value>The tasknum.</value>
        public string TASKNUM { get; set; }

        /// <summary>
        /// Gets or sets the bussiness identifier.
        /// </summary>
        /// <value>The bussiness identifier.</value>
        public string BUSSINESS_ID { get; set; }

        /// <summary>
        /// Gets or sets the source.
        /// </summary>
        /// <value>The source.</value>
        public string SOURCE { get; set; }

        /// <summary>
        /// Gets or sets the destination.
        /// </summary>
        /// <value>The destination.</value>
        public string DESTINATION { get; set; }

        /// <summary>
        /// Gets or sets the bill no.
        /// </summary>
        /// <value>The bill no.</value>
        public string BILL_NO { get; set; }

        /// <summary>
        /// Gets or sets the seq in trans.
        /// </summary>
        /// <value>The seq in trans.</value>
        public string SEQ_IN_TRANS { get; set; }

        /// <summary>
        /// Gets or sets the direction.
        /// </summary>
        /// <value>The direction.</value>
        public string DIRECTION { get; set; }

        /// <summary>
        /// Gets or sets the priority.
        /// </summary>
        /// <value>The priority.</value>
        public int PRIORITY { get; set; }

        /// <summary>
        /// Gets or sets the container seq.
        /// </summary>
        /// <value>The container seq.</value>
        public string CONTAINER_SEQ { get; set; }

        /// <summary>
        /// Gets or sets the container number.
        /// </summary>
        /// <value>The container number.</value>
        public string CONTAINER_NUM { get; set; }

        /// <summary>
        /// Gets or sets the type of the container.
        /// </summary>
        /// <value>The type of the container.</value>
        public string CONTAINER_TYPE { get; set; }

        /// <summary>
        /// Gets or sets the begin time.
        /// </summary>
        /// <value>The begin time.</value>
        public DateTime? BEGIN_TIME { get; set; }

        /// <summary>
        /// Gets or sets the end time.
        /// </summary>
        /// <value>The end time.</value>
        public DateTime? END_TIME { get; set; }

        /// <summary>
        /// Gets or sets the route identifier.
        /// </summary>
        /// <value>The route identifier.</value>
        public string ROUTE_ID { get; set; }

        /// <summary>
        /// Gets or sets from keypoint.
        /// </summary>
        /// <value>From keypoint.</value>
        public string FROM_KEYPOINT { get; set; }

        /// <summary>
        /// Gets or sets to keypoint.
        /// </summary>
        /// <value>To keypoint.</value>
        public string TO_KEYPOINT { get; set; }

        /// <summary>
        /// Gets or sets the controller identifier.
        /// </summary>
        /// <value>The controller identifier.</value>
        public string CONTROLLER_ID { get; set; }

        /// <summary>
        /// Gets or sets the status.
        /// </summary>
        /// <value>The status.</value>
        public string STATUS { get; set; }

        /// <summary>
        /// Gets or sets the extend information.
        /// </summary>
        /// <value>The extend information.</value>
        public string EXTEND_INFO { get; set; }

        /// <summary>
        /// Gets or sets the remark.
        /// </summary>
        /// <value>The remark.</value>
        public string REMARK { get; set; }

        /// <summary>
        /// Gets or sets the taskgroupnum.
        /// </summary>
        /// <value>The taskgroupnum.</value>
        public int TASKGROUPNUM { get; set; }

        /// <summary>
        /// Gets or sets the create time.
        /// </summary>
        /// <value>The create time.</value>
        public DateTime CREATE_TIME { get; set; }

        /// <summary>
        /// Gets or sets the wcssource.
        /// </summary>
        /// <value>The wcssource.</value>
        public string WCSSOURCE { get; set; }

        /// <summary>
        /// Gets or sets the wcsdest.
        /// </summary>
        /// <value>The wcsdest.</value>
        public string WCSDEST { get; set; }

        /// <summary>
        /// Gets or sets from wcspoint.
        /// </summary>
        /// <value>From wcspoint.</value>
        public string FROM_WCSPOINT { get; set; }

        /// <summary>
        /// Gets or sets to wcspoint.
        /// </summary>
        /// <value>To wcspoint.</value>
        public string TO_WCSPOINT { get; set; }
    }
}
