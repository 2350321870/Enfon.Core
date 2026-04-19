using Enfon.Common;
using Enfon.EntityDataModel;
using Enfon.General.SysHelper;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Text;

namespace Enfon.Wms.General.SysHelper.EFwms
{
    public interface IRequestHelper
    {
        ReturnMessage AddRequst(EFWCS_REQUEST reQuest);
    }
    public class RequestHelper: IRequestHelper
    {
        private DBEntities _dbContext;
        private IDbValue _dbValue;
        private IMemoryCache _cache;
        private AppSettings _appSettings;

        public RequestHelper(DBEntities dbContext, IDbValue dbValue, IMemoryCache cache, IOptionsMonitor<AppSettings> appSettings)
        {
            _dbContext = dbContext;
            _dbValue = dbValue;
            _cache = cache;
            _appSettings = appSettings.CurrentValue;
        }

        /// <summary>
        /// 新增请求
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public ReturnMessage AddRequst(EFWCS_REQUEST reQuest)
        {
            string REQUESTNUM = string.Empty;
            try
            {
                _dbValue.GetUniqueID("REQUESTNUM", out REQUESTNUM);
                reQuest.REQUESTNUM = int.Parse(REQUESTNUM);
                reQuest.REQUEST_TIME = DateTime.Now;
                reQuest.RESPONDSTATE = "New";
                _dbContext.EFWCS_REQUEST.Add(reQuest);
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
