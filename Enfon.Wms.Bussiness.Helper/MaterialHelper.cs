// ***********************************************************************
// Assembly         : Enfon.Wms.Bussiness.Helper
// Author           : 顾勤超
// Created          : 10-09-2019
//
// Last Modified By : 顾勤超
// Last Modified On : 10-09-2019
// ***********************************************************************
// <copyright file="ContainerHelper.cs" company="Enfon.Wms.Bussiness.Helper">
//     Copyright (c) 上海音锋机器人股份有限公司. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************
using Enfon.EntityDataModel;
using Enfon.General.SysHelper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;

namespace Enfon.Wms.Bussiness.Helper
{
    /// <summary>
    /// 定义物料帮助类。
    /// </summary>
    public interface IMaterialHelper
    {
        EFWMS_MATERIAL GetMaterForId(string Id);
    }
    
    /// <summary>
    /// 物料相关数据操作。
    /// </summary>
    public class MaterialHelper : IMaterialHelper
    {
        private IDbValue _dbValue;
        private DBEntities _dbContext;

        public MaterialHelper(DBEntities dbContext, IDbValue dbValue)
        {
            _dbContext = dbContext;
            _dbValue = dbValue;
        }

        /// <summary>
        /// 通过Id获取物料信息。
        /// </summary>
        /// <param name="Id">Id</param>
        /// <returns></returns>
        public EFWMS_MATERIAL GetMaterForId(string Id)
        {
            try
            {
                var materData = _dbContext.EFWMS_MATERIAL.FirstOrDefault(m => m.MATERIAL_ID.Equals(Id));
                return materData;
            }
            catch (Exception ex)
            {
                return null;
            }
        }
    }
}
