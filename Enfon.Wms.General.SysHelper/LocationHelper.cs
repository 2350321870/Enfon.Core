using Enfon.Common;
using Enfon.EntityDataModel;
using Enfon.General.SysHelper;
using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace Enfon.Wms.General.SysHelper
{
    public interface ILocationHelper
    {
        IList<EFWMS_LOCATION> GetChargeLocList(string CtrlId);

        ReturnMessage ModifyLoc(string LocId);
    }
    public class LocationHelper : ILocationHelper
    {

        private IDbValue _dbValue;
        private DBEntities _dbContext;
        public LocationHelper(DBEntities dbContext, IDbValue dbValue)
        {
            _dbContext = dbContext;
            _dbValue = dbValue;
        }

        /// <summary>
        /// 获取充电货道集合
        /// </summary>
        /// <param name="CtrlId"></param>
        /// <returns></returns>
        public IList<EFWMS_LOCATION> GetChargeLocList(string CtrlId)
        {
            IList<EFWMS_LOCATION> LocList = new List<EFWMS_LOCATION>();
            try
            {
                 LocList = _dbContext.EFWMS_LOCATION.Where(l => l.CONTROLLER_ID.Contains(CtrlId) && l.CONTROLLER_ID.Contains(",") && (l.USE_STATUS.Equals("N") || l.USE_STATUS.Equals("M")) && l.TRANS_PREDIST == "").ToList();
            }
            catch (Exception ex)
            {
                LocList = null;
            }
            return LocList;
        }

        public ReturnMessage ModifyLoc(string LocId)
        {
            throw new NotImplementedException();
        }
    }
}
