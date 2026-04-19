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
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;

namespace Enfon.Wms.Bussiness.Helper
{
    /// <summary>
    /// 定义容器帮助类。
    /// </summary>
    public interface IContainerHelper
    {
        EFWMS_CONTAINER GetCtnrForId(string Id);

        EFWMS_CONTAINER GetCtnrForLpn(string Lpn);

        List<EFWMS_CONTAINER> GetCtnrListForFunc(Expression<Func<EFWMS_CONTAINER, bool>> predicate);

        List<EFWMS_CONTAINERDETAIL> GetCtnrMaterialForLpn(string Lpn);

        IList<EFWMS_MATERIALBARCODE> GetMaterBarCodeForTaskIdArr(string[] taskIdArr);

        bool ModifyMaterBarCode(EFWMS_MATERIALBARCODE barcode);

        List<EFWMS_MATERIALBARCODE> GetHangUpBarCodeForCode(int BarCode);

    }


    /// <summary>
    /// 容器相关数据操作。
    /// </summary>
    public class ContainerHelper: IContainerHelper
    {
        private IDbValue _dbValue;
        private DBEntities _dbContext;

        public ContainerHelper(DBEntities dbContext, IDbValue dbValue)
        {
            _dbContext = dbContext;
            _dbValue = dbValue;
        }

        /// <summary>
        /// 通过Id获取容器信息。
        /// </summary>
        /// <param name="Id">Id</param>
        /// <returns></returns>
        public  EFWMS_CONTAINER GetCtnrForId(string Id)
        {
            try
            {
                var ctnrData = _dbContext.EFWMS_CONTAINER.FirstOrDefault(m => m.CONTAINER_ID.Equals(Id));
                return ctnrData;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        /// <summary>
        /// 通过Lpn获取容器信息。
        /// </summary>
        /// <param name="Lpn">Lpn</param>
        /// <returns></returns>
        public EFWMS_CONTAINER GetCtnrForLpn(string Lpn)
        {
            try
            {
                var ctnrData = _dbContext.EFWMS_CONTAINER.FirstOrDefault(m => m.RELATE_NO.Equals(Lpn));
                return ctnrData;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        /// <summary>
        /// 根据组合条件获取容器信息。
        /// </summary>
        /// <param name="predicate">组合查询条件。</param>
        /// <returns></returns>
        public List<EFWMS_CONTAINER> GetCtnrListForFunc(Expression<Func<EFWMS_CONTAINER, bool>> predicate)
        {
            try
            {
                var list = _dbContext.EFWMS_CONTAINER.Where(predicate).ToList();
                return list;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        /// <summary>
        /// 通过Lpn获取容器的详细信息。
        /// </summary>
        /// <param name="CtnrId">Lpn</param>
        /// <returns></returns>
        public List<EFWMS_CONTAINERDETAIL> GetCtnrMaterialForLpn(string Lpn)
        {
            try
            {
                var ctnrInfo = this.GetCtnrForLpn(Lpn);
                var list = _dbContext.EFWMS_CONTAINERDETAIL.Where(m=>m.CONTAINER_ID == ctnrInfo.CONTAINER_ID).ToList();
                return list;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        /// <summary>
        /// 通过任务号，获取接口数据。
        /// </summary>
        /// <param name="taskIdArr">任务Id数组。</param>
        /// <returns></returns>
        public IList<EFWMS_MATERIALBARCODE> GetMaterBarCodeForTaskIdArr(string[] taskIdArr)
        {
            try
            {
                var list = _dbContext.EFWMS_MATERIALBARCODE.Where(m => taskIdArr.Contains(m.BARCODE_ID)).OrderBy(m => m.BARCODE_ID).ToList();
                return list;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        /// <summary>
        /// 更新接口数据。
        /// </summary>
        /// <param name="barcode">更新实例。</param>
        /// <returns></returns>
        public bool ModifyMaterBarCode(EFWMS_MATERIALBARCODE barcode)
        {
            try
            {
                 _dbContext.Entry(barcode).State = EntityState.Modified;
                _dbContext.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        /// <summary>
        /// 根据BarCode获取还未盘点的货物。
        /// </summary>
        /// <returns></returns>
        public List<EFWMS_MATERIALBARCODE> GetHangUpBarCodeForCode(int BarCode)
        {
            try
            {
                var list = _dbContext.EFWMS_MATERIALBARCODE.Where(m => int.Parse(m.BARCODE_ID) <= BarCode && m.STATUS == "HangUp" && m.CONTAINER_TYPE == "50").ToList();
                return list;
            }
            catch (Exception ex)
            {
                return null;
            }
        }
    }
}
