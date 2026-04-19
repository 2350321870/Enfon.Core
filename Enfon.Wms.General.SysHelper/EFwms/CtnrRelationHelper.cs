using Enfon.Common;
using Enfon.EntityDataModel;
using System;
using System.Collections.Generic;
using System.Text;

namespace Enfon.Wms.General.SysHelper.EFwms
{
    /// <summary>
    /// 容器追溯信息帮助类
    /// </summary>
    public class CtnrRelationHelper
    {
        /// <summary>
        /// 添加容器追溯
        /// </summary>
        /// <param name="dbc">上下文实例</param>
        /// <param name="task">任务信息</param>
        /// <param name="container">容器信息</param>
        /// <param name="ctnrDetailList">容器详细信息</param>
        /// <param name="trans">单据信息</param>
        /// <param name="remark">备注信息</param>
        /// <returns></returns>
        public virtual ReturnMessage TraceabilityContainer(DBEntities dbc, EFWMS_CARRYTASK task, EFWMS_CONTAINER container, IList<EFWMS_CONTAINERDETAIL> ctnrDetailList, EFWMS_TRANS trans, string remark = null)
        {
            try
            {
                EFWMS_CONTAINERRELATION ctnrRel;
                DateTime currTime = DateTime.Now;
                foreach (EFWMS_CONTAINERDETAIL cd in ctnrDetailList)
                {
                    ctnrRel = new EFWMS_CONTAINERRELATION
                    {
                        CONTAINER_RID = currTime.ToString("yyyyMMddHHmmssffff"),
                        RLINE_NUMBER = ctnrDetailList.IndexOf(cd),
                        DATE_RECORD = currTime,
                        TRANS_ID = trans.TRANS_ID,
                        TRANS_NO = trans.TRANS_NO,
                        TRANS_TYPE = trans.TRANS_TYPE,
                        INOUT_FLAG = task.DESTINATION,
                        DEPT_ID = trans.DEPT_ID,
                        WAREHOUSE_ID = task.WAREHOUSE_ID,
                        CONTAINER_ID = container.CONTAINER_ID,
                        CONTAINER_NO = container.CONTAINER_NO,
                        PARENT_ID = container.PARENT_ID,
                        RELATE_NO = container.RELATE_NO,
                        CONTAINER_TYPE = container.CONTAINER_TYPE,
                        SOURCE_ID = container.SOURCE_ID,
                        SOURCE_NO = container.SOURCE_NO,
                        DESTINATION_ID = container.DESTINATION_ID,
                        DESTINATION_NO = container.DESTINATION_NO,
                        DATE_CREATE = container.DATE_CREATE,
                        IFFULL = container.IFFULL,
                        LINE_NUMBER = cd.LINE_NUMBER,
                        MATERIAL_ID = cd.MATERIAL_ID,
                        MATERIAL_CODE = cd.MATERIAL_CODE,
                        MATERIAL_NAME = cd.MATERIAL_NAME,
                        SPECIFICATION = cd.SPECIFICATION,
                        MODEL = cd.MODEL,
                        CHART = cd.CHART,
                        SUPPLIER_ID = cd.SUPPLIER_ID,
                        BATCH_NO = cd.BATCH_NO,
                        QTY_STOCK = cd.QTY_STOCK,
                        QTYSTAT_STOCK = cd.QTYSTAT_STOCK,
                        QTY_PROHIBIT = cd.QTY_PROHIBIT,
                        QTYSTAT_PROHIBIT = cd.QTYSTAT_PROHIBIT,
                        QTY_CHOOSE = cd.QTY_CHOOSE,
                        QTYSTAT_CHOOSE = cd.QTYSTAT_CHOOSE,
                        UNIT_ID = cd.UNIT_ID,
                        STATISTIC_UNIT = cd.STATISTIC_UNIT,
                        QULITY_FLAG = cd.QULITY_FLAG,
                        TASKNUM = task.TASKNUM,
                        TASKGROUPNUM = task.TASKGROUPNUM,
                        BEGIN_TIME = task.BEGIN_TIME ?? Convert.ToDateTime(task.BEGIN_TIME),
                        END_TIME = task.END_TIME ?? Convert.ToDateTime(task.END_TIME),
                        BUSSINESS_ID = task.BUSSINESS_ID,
                        SOURCE = task.SOURCE,
                        DESTINATION = task.DESTINATION,
                        REMARK = remark
                    };

                    dbc.EFWMS_CONTAINERRELATION.Add(ctnrRel);
                }
                return new ReturnMessage(true, "Method:EstablishContainer.TraceabilityContainer;Success:");
            }
            catch (Exception ex)
            {
                return new ReturnMessage(false, "Method:EstablishContainer.TraceabilityContainer;Exception:" + ex.Message);
            }
        }
    }
}
