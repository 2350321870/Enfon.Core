using Enfon.Common;
using Enfon.EntityDataModel;
using Enfon.General.SysHelper;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using Microsoft.EntityFrameworkCore;


namespace Enfon.Wms.General.SysHelper.EFwms
{
    public interface ICarryTaskHelper
    {
        ReturnMessage OverTask(int taskNum);
        ReturnMessage CancelTask(int taskNum);
    }
    public class CarryTaskHelper : ICarryTaskHelper
    {
        private DBEntities _dbc;
        private IDbValue _dbValue;
        private IMemoryCache _cache;
        private AppSettings _appSettings;
        private static readonly object _syncLock = new object();


        public CarryTaskHelper(DBEntities dbContext, IDbValue dbValue, IMemoryCache cache, IOptionsMonitor<AppSettings> appSettings)
        {
            _dbc = dbContext;
            _dbValue = dbValue;
            _cache = cache;
            _appSettings = appSettings.CurrentValue;
        }

        #region 结束任务的方法
        /// <summary>
        /// 结束任务
        /// </summary>
        /// <param name="carryTask">需要结束的任务信息</param>
        /// <returns>执行情况</returns>
        public  ReturnMessage OverTask( int taskNum)
        {
            lock (_syncLock)
            {
                try
                {
                    //获取当前任务信息
                    EFWMS_CARRYTASK carryTask = (from t in _dbc.EFWMS_CARRYTASK where t.TASKNUM == taskNum select t).FirstOrDefault();
                    if (carryTask == null)
                    {
                        return new ReturnMessage(false, "Method:MaintainTask.OverTask;Failure:Parameter \"taskNum:" + taskNum + "\" is invalid!");
                    }
                    //获取当前容器信息
                    EFWMS_CONTAINER container = (from c in _dbc.EFWMS_CONTAINER
                                                 where c.CONTAINER_ID == carryTask.CONTAINER_SEQ
                                                 select c).FirstOrDefault();
                    IList<EFWMS_CONTAINERDETAIL> ctnrDetailList = (from cd in _dbc.EFWMS_CONTAINERDETAIL
                                                                   where cd.CONTAINER_ID == carryTask.CONTAINER_SEQ
                                                                   select cd).ToList();
                    //获取当前业务信息
                    EFWMS_BUSSINESS bussiness = (from b in _dbc.EFWMS_BUSSINESS
                                                 where b.BUSSINESS_ID == carryTask.BUSSINESS_ID
                                                 select b).FirstOrDefault();

                    carryTask.END_TIME = _dbValue.GetDbTime();
                    //1 修改单据信息
                    if (bussiness.IFCREATETRANS == "Y")
                    {
                        //当前单据信息
                        EFWMS_TRANS trans = (from t in _dbc.EFWMS_TRANS
                                             where t.TRANS_ID == carryTask.BILL_NO
                                             select t).FirstOrDefault();
                        IList<EFWMS_TRANSDETAIL> transDetailList = (from td in _dbc.EFWMS_TRANSDETAIL
                                                                    where td.TRANS_ID == carryTask.BILL_NO
                                                                    select td).ToList();
                        //1.1 修改单据从表
                        foreach (EFWMS_CONTAINERDETAIL cd in ctnrDetailList.Where(t => t.HAVEJOB == "Y"))
                        {
                            EFWMS_TRANSDETAIL transDetail = (from td in transDetailList
                                                             where td.MATERIAL_ID == cd.MATERIAL_ID
                                                             //&& td.BATCH_NO == (td.BATCH_NO == "N" ? td.BATCH_NO : cd.BATCH_NO)
                                                             select td).FirstOrDefault();
                            if (carryTask.DIRECTION == "In")
                            {
                                transDetail.QTY_ACTUALITY = (transDetail.QTY_ACTUALITY ?? 0) + cd.QTY_STOCK;
                                transDetail.QTYSTAT_ACTUALITY = (transDetail.QTYSTAT_ACTUALITY ?? 0) + cd.QTYSTAT_STOCK;
                            }
                            else if (carryTask.DIRECTION == "Out")
                            {
                                transDetail.QTY_ACTUALITY = (transDetail.QTY_ACTUALITY ?? 0) + (cd.QTY_CHOOSE ?? 0);
                                transDetail.QTYSTAT_ACTUALITY = (transDetail.QTYSTAT_ACTUALITY ?? 0) + (cd.QTYSTAT_CHOOSE ?? 0);
                            }
                        }
                        //1.2 修改单据主表

                        EFWMS_TRANSDETAIL tempObj = (from td in transDetailList where td.QTY_TRANS > (td.QTY_ACTUALITY ?? 0) select td).FirstOrDefault();
                        if (tempObj == null)
                        {
                            trans.DATE_FINISH = _dbValue.GetDbTime();
                            trans.STATUS = "Over";
                        }
                    }

                    //先保存容器追溯
                    EFWMS_TRANS transl = (from t in _dbc.EFWMS_TRANS where t.TRANS_ID == carryTask.BILL_NO select t).FirstOrDefault();
                    ReturnMessage msg = new CtnrRelationHelper().TraceabilityContainer(_dbc, carryTask, container, ctnrDetailList, transl, "Over");
                    //2 修改容器信息
                    container.LOCATION_ID = container.DESTINATION_ID;
                    container.LOCATION_NO = container.DESTINATION_NO;
                    container.HAVEJOB = "N";
                    container.DATE_FINISH = _dbValue.GetDbTime();
                    container.EXTEND2 = "New";

                    if (bussiness.AUTOFLAG == "Y")
                    {
                        if (carryTask.DIRECTION == "In" || carryTask.DIRECTION == "LoadMove")
                        {
                            foreach (EFWMS_CONTAINERDETAIL cd in ctnrDetailList.Where(t => t.HAVEJOB == "Y"))
                            {
                                cd.HAVEJOB = "N";
                            }
                        }
                        else if (carryTask.DIRECTION == "Out")
                        {
                            //2.2 修改容器主表
                            IList<EFWMS_CONTAINERDETAIL> tempList = (from cd in ctnrDetailList where (cd.QTY_CHOOSE ?? 0) < cd.QTY_STOCK select cd).ToList();
                            if (tempList == null || tempList.Count() < 1)
                            {
                                _dbc.EFWMS_CONTAINER.Remove(container);
                            }
                            else
                            {
                                container.LOCATION_ID = "SortStock";
                                container.LOCATION_NO = "SortStock";
                                container.IFFULL = "N";
                            }
                            //2.1 修改容器明细
                            foreach (EFWMS_CONTAINERDETAIL cd in ctnrDetailList.Where(t => t.HAVEJOB == "Y"))
                            {
                                //若拣选数量小于实有数量，修改实有数量
                                if (cd.QTY_STOCK > (cd.QTY_CHOOSE ?? 0))
                                {
                                    IList<EFWMS_MATERIAL> currMaterial = (from m in _dbc.EFWMS_MATERIAL where m.MATERIAL_ID.Equals(cd.MATERIAL_ID) select m).ToList();
                                    cd.QTY_STOCK = cd.QTY_STOCK - Convert.ToDecimal(cd.QTY_CHOOSE ?? 0);
                                    cd.QTYSTAT_STOCK = cd.QTY_STOCK * Convert.ToDecimal(currMaterial.First().CONVERSION_RATE);
                                    cd.QTY_CHOOSE = 0;
                                    cd.QTYSTAT_CHOOSE = 0;
                                    cd.HAVEJOB = "N";
                                }
                                //否则，删除当前托盘明细
                                else
                                {
                                    _dbc.EFWMS_CONTAINERDETAIL.Remove(cd);
                                }
                            }
                        }
                    }
                    else if (bussiness.AUTOFLAG == "M")
                    {
                        //删除容器主表
                        _dbc.EFWMS_CONTAINER.Remove(container);
                        //删除容器从表
                        foreach (EFWMS_CONTAINERDETAIL cd in ctnrDetailList)
                        {
                            _dbc.EFWMS_CONTAINERDETAIL.Remove(cd);
                        }
                    }
                    else if (bussiness.AUTOFLAG == "N")
                    {
                        container.LOCATION_ID = "CheckStock";
                        container.LOCATION_NO = "CheckStock";
                        //删除容器从表
                        foreach (EFWMS_CONTAINERDETAIL cd in ctnrDetailList)
                        {
                            cd.QTY_CHOOSE = 0;
                            cd.QTYSTAT_CHOOSE = 0;
                            cd.HAVEJOB = "N";
                        }
                    }
                    //3 修改位置信息
                    EFWMS_LOCATION location = new EFWMS_LOCATION();
                    if (carryTask.DIRECTION == "In")
                    {
                        location = (from l in _dbc.EFWMS_LOCATION where l.LOCATION_ID == carryTask.DESTINATION select l).FirstOrDefault();
                        location.LOAD_STATUS = "Load";

                        //修改位置使用状态
                        IList<EFWMS_CARRYTASK> tempList = (from t in _dbc.EFWMS_CARRYTASK
                                                           where t.STATUS != "Over" && t.STATUS != "Cancel" && t.STATUS != "Abort"
                                                           && t.DIRECTION == "In" && t.DESTINATION == carryTask.DESTINATION
                                                           && t.TASKNUM != carryTask.TASKNUM
                                                           select t).ToList();
                        if (tempList.Count == 0)
                        {
                            location.USE_STATUS = "Normal";
                        }
                    }
                    else if (carryTask.DIRECTION == "Out")
                    {
                        location = (from l in _dbc.EFWMS_LOCATION where l.LOCATION_ID == carryTask.SOURCE select l).FirstOrDefault();
                        if (location.QTY_INUSED == location.QTY_OUTUSED)
                        {
                            //location.USE_STATUS = "Normal";
                            location.LOAD_STATUS = "Free";
                            location.QTY_INUSED = 0;
                            location.QTY_OUTUSED = 0;
                            location.QTY_USED = 0;
                            //解除预分配标识
                            location.ITEM_PREDIST = null;
                            location.TRANS_PREDIST = null;
                        }
                        else
                        {
                            location.LOAD_STATUS = "Load";
                            location.QTY_USED = location.QTY_USED - 1;
                        }
                        //修改位置使用状态
                        IList<EFWMS_CARRYTASK> tempList = (from t in _dbc.EFWMS_CARRYTASK
                                                           where t.STATUS != "Over" && t.STATUS != "Cancel" && t.STATUS != "Abort"
                                                           && t.DIRECTION == "Out" && t.SOURCE == carryTask.SOURCE
                                                           && t.TASKNUM != carryTask.TASKNUM
                                                           select t).ToList();
                        if (tempList.Count == 0)
                        {
                            location.USE_STATUS = "Normal";
                        }
                    }
                    else if (carryTask.DIRECTION == "LoadMove")
                    {
                        //修改源位置信息
                        location = (from l in _dbc.EFWMS_LOCATION where l.LOCATION_ID == carryTask.SOURCE select l).FirstOrDefault();
                        if (location.QTY_INUSED == location.QTY_OUTUSED)
                        {
                            location.LOAD_STATUS = "Free";
                            location.QTY_INUSED = 0;
                            location.QTY_OUTUSED = 0;
                        }
                        else
                        {
                            location.LOAD_STATUS = "Load";
                            location.QTY_USED = location.QTY_USED - 1;
                        }

                        //修改目标位置信息
                        EFWMS_LOCATION locationTemp = new EFWMS_LOCATION();
                        locationTemp = (from l in _dbc.EFWMS_LOCATION where l.LOCATION_ID == carryTask.DESTINATION select l).FirstOrDefault();
                        locationTemp.LOAD_STATUS = "Load";
                    }
                    //4 修改任务状态
                    carryTask.STATUS = "Over";
                    //提交更改到数据库
                    _dbc.SaveChanges();
                    return new ReturnMessage(true, "Method:MaintainTask.OverTask;Success:Current task:" + carryTask.TASKNUM);
                }
                catch (Exception ex)
                {
                    return new ReturnMessage(false, "Method:MaintainTask.OverTask;Excetion:" + ex.Message);
                }
            }
        }
        #endregion

        #region 取消任务的方法
        public  ReturnMessage CancelTask(int taskNum)
        {
            try
            {
                //获取当前任务信息
                EFWMS_CARRYTASK carryTask = (from t in _dbc.EFWMS_CARRYTASK where t.TASKNUM == taskNum select t).FirstOrDefault();
                if (carryTask == null)
                {
                    return new ReturnMessage(false, "Method:MaintainTask.CancelTask;Failure:Parameter \"taskNum:" + taskNum + "\" is invalid!");
                }
                //获取当前容器信息
                EFWMS_CONTAINER container = (from c in _dbc.EFWMS_CONTAINER where c.CONTAINER_ID == carryTask.CONTAINER_SEQ select c).FirstOrDefault();
                IList<EFWMS_CONTAINERDETAIL> ctnrDetailList = (from cd in _dbc.EFWMS_CONTAINERDETAIL where cd.CONTAINER_ID == carryTask.CONTAINER_SEQ select cd).ToList();
                //获取当前业务信息
                EFWMS_BUSSINESS bussiness = (from b in _dbc.EFWMS_BUSSINESS where b.BUSSINESS_ID == carryTask.BUSSINESS_ID select b).FirstOrDefault();
                if (bussiness.IFCREATETRANS == "Y")
                {
                    //当前单据信息
                    EFWMS_TRANS trans = (from t in _dbc.EFWMS_TRANS where t.TRANS_ID == carryTask.BILL_NO select t).FirstOrDefault();
                    IList<EFWMS_TRANSDETAIL> transDetailList = (from td in _dbc.EFWMS_TRANSDETAIL where td.TRANS_ID == carryTask.BILL_NO select td).ToList();

                    if (carryTask.DIRECTION == "In")
                    {
                        //修改单据信息
                        trans.STATUS = "Cancel";
                    }
                    else if (carryTask.DIRECTION == "Out")
                    {
                        foreach (EFWMS_CONTAINERDETAIL cd in ctnrDetailList.Where(t => t.HAVEJOB == "Y"))
                        {
                            EFWMS_TRANSDETAIL transDetail = (from td in transDetailList where td.MATERIAL_ID == cd.MATERIAL_ID select td).FirstOrDefault();//&& td.BATCH_NO == cd.BATCH_NO 
                            transDetail.QTY_LOCK = transDetail.QTY_LOCK == null ? 0 : transDetail.QTY_LOCK - cd.QTY_CHOOSE;
                            transDetail.QTYSTAT_LOCK = transDetail.QTYSTAT_LOCK == null ? 0 : transDetail.QTYSTAT_LOCK - cd.QTYSTAT_CHOOSE;
                        }
                    }
                }

                //先保存容器追溯
                //EFWMS_TRANS transl = (from t in _dbc.EFWMS_TRANS where t.TRANS_ID == carryTask.BILL_NO select t).FirstOrDefault();
                //ReturnMessage msg = new EstablishContainer().TraceabilityContainer(_dbc, carryTask, container, ctnrDetailList, transl, "Cancel");
                //2 修改容器信息
                container.LOCATION_ID = container.SOURCE_ID;
                container.LOCATION_NO = container.SOURCE_NO;
                container.HAVEJOB = "N";
                if (bussiness.AUTOFLAG == "N")
                {
                    if (carryTask.DIRECTION == "In")
                    {
                        //删除托盘信息
                        _dbc.EFWMS_CONTAINER.Remove(container);
                        foreach (EFWMS_CONTAINERDETAIL cd in ctnrDetailList)
                        {
                            _dbc.EFWMS_CONTAINERDETAIL.Remove(cd);
                        }
                    }
                    else if (carryTask.DIRECTION == "Out")
                    {
                        //2.1 修改容器明细
                        foreach (EFWMS_CONTAINERDETAIL cd in ctnrDetailList.Where(t => t.HAVEJOB == "Y"))
                        {
                            cd.QTY_CHOOSE = 0;
                            cd.QTYSTAT_CHOOSE = 0;
                            cd.HAVEJOB = "N";
                        }
                    }
                    else if (carryTask.DIRECTION == "LoadMove")
                    {
                        foreach (EFWMS_CONTAINERDETAIL cd in ctnrDetailList.Where(t => t.HAVEJOB == "Y"))
                        {
                            cd.HAVEJOB = "N";
                        }
                    }
                }
                //3 修改位置信息
                EFWMS_LOCATION location = new EFWMS_LOCATION();
                if (carryTask.DIRECTION == "In" || carryTask.DIRECTION == "LoadMove")
                {
                    location = (from l in _dbc.EFWMS_LOCATION where l.LOCATION_ID == carryTask.DESTINATION select l).FirstOrDefault();
                    location.QTY_USED -= 1;
                    if (location.QTY_USED == 0)
                    {
                        location.LOAD_STATUS = "Free";
                    }
                }
                else if (carryTask.DIRECTION == "Out")
                {
                    location = (from l in _dbc.EFWMS_LOCATION where l.LOCATION_ID == carryTask.SOURCE select l).FirstOrDefault();
                }
                //4 修改任务状态
                carryTask.STATUS = "Cancel";
                //提交更改到数据库
                _dbc.SaveChanges();
                return new ReturnMessage(true, "Method:MaintainTask.CancelTask;Success:Current task:" + carryTask.TASKNUM);
            }
            catch (Exception ex)
            {
                return new ReturnMessage(false, "取消任务异常：" + ex.Message);
            }
        }
        #endregion


        #region 更改任务状态
        /// <summary>
        /// 
        /// </summary>
        /// <param name="task"></param>
        /// <returns></returns>
        public ReturnMessage SaveTask(EFWMS_CARRYTASK task)
        {
            try
            {
                var TaskModel = _dbc.EFWMS_CARRYTASK.Where(m => m.TASKNUM.Equals(task.TASKNUM)).FirstOrDefault();
                TaskModel.STATUS = task.STATUS;
                _dbc.SaveChanges();
                return new ReturnMessage(true, "保存成功！");
            }
            catch (Exception ex)
            {
                return new ReturnMessage(false, ex.Message);
            }
        }
        #endregion

    }
}
