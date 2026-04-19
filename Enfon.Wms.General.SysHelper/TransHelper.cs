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
    public interface ITransHelper
    {
        ReturnMessage UpdateTransState(string Id,string State,string UserId);
        ReturnMessage DeteteTrans(string Id);
    }

    public class TransHelper : ITransHelper
    {

        private IDbValue _dbValue;
        private DBEntities _dbContext;
        public TransHelper(DBEntities dbContext, IDbValue dbValue)
        {
            _dbContext = dbContext;
            _dbValue = dbValue;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="Id"></param>
        /// <param name="State"></param>
        /// <returns></returns>
        public ReturnMessage UpdateTransState(string Id,string State,string UserID)
        {
            try
            {
                var UserModel = _dbContext.SYS_USER.Where(m => m.USERNO.Equals(UserID)).FirstOrDefault();
                var TransModel = _dbContext.EFWMS_TRANS.Where(m => m.TRANS_ID.Equals(Id)).FirstOrDefault();
                TransModel.STATUS = State;
                if (State == "Over")
                {
                    TransModel.DATE_FINISH = _dbValue.GetDbTime();
                }
                TransModel.DATE_AUDITOR = _dbValue.GetDbTime();
                TransModel.AUDITOR_ID = UserID;
                TransModel.AUDITOR_NAME = UserModel.NAME;
                
                _dbContext.SaveChanges();
                return new ReturnMessage(true, "修改成功！");
            }
            catch (Exception ex)
            {
                return new ReturnMessage(false, ex.Message);
            }
        }

        /// <summary>
        /// 删除Trans
        /// </summary>
        /// <param name="Id"></param>
        /// <returns></returns>
        public ReturnMessage DeteteTrans(string Id)
        {

            try
            {
                var TransModel = _dbContext.EFWMS_TRANS.Where(m => m.TRANS_ID.Equals(Id)).FirstOrDefault();
                var TransDetailList = _dbContext.EFWMS_TRANSDETAIL.Where(m => m.TRANS_ID.Equals(Id)).ToList();
                _dbContext.Remove(TransModel);
                _dbContext.RemoveRange(TransDetailList);
                _dbContext.SaveChanges();
                return new ReturnMessage(true, "删除成功！");
            }
            catch (Exception ex)
            {
                return new ReturnMessage(false, ex.Message);
            }
        }
    }
}
