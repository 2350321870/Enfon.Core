using Enfon.Common;
using Enfon.EntityDataModel;
using Enfon.General.SysHelper;
using System;
using System.Collections.Generic;
using System.Text;

namespace Enfon.Wms.General.SysHelper
{
    public interface ICtnrHelper
    {
         ReturnMessage SaveCtnr(EFWMS_CONTAINER Ctnr,EFWMS_CONTAINERDETAIL CtnrDetail);
    }

    public class CtnrHelper : ICtnrHelper
    {
        private IDbValue _dbValue;
        private DBEntities _dbContext;
        private AppSettings _appSettings;

        public CtnrHelper(DBEntities dbContext, IDbValue dbValue)
        {
            _dbContext = dbContext;
            _dbValue = dbValue;
        }

        public ReturnMessage SaveCtnr(EFWMS_CONTAINER Ctnr, EFWMS_CONTAINERDETAIL CtnrDetail)
        {
            try
            {
                string CtnrId = string.Empty;
                _dbValue.GetUniqueID("ContainerID", out CtnrId);

                Ctnr.CONTAINER_ID = CtnrId;
                CtnrDetail.CONTAINER_ID = CtnrId;

                _dbContext.EFWMS_CONTAINER.Add(Ctnr);
                _dbContext.EFWMS_CONTAINERDETAIL.AddRange(CtnrDetail);
                _dbContext.SaveChanges();

                return new ReturnMessage(true, "保存成功！");
            }
            catch (Exception ex)
            {
                return new ReturnMessage(false, ex.Message);
            }
        }

    }
}
