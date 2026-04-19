using Enfon.EntityDataModel;
using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;
using Enfon.Common;
using Microsoft.Extensions.Options;
using Microsoft.EntityFrameworkCore;

namespace Enfon.General.SysHelper
{

   public interface ILocTypeHelper
   {
        IList<EFWMS_LOCATIONTYPE> SelectAll();
        ReturnMessage Update(EFWMS_LOCATIONTYPE newType);
        EFWMS_LOCATIONTYPE GetLocType(string typeId);
   }

  public class LocTypeHelper: ILocTypeHelper
    {
        private DBEntities _dbContext;
        private AppSettings _appSettings;

        public LocTypeHelper(DBEntities dbContext, IOptionsMonitor<AppSettings> appSettings)
        {
            _dbContext = dbContext;
            _appSettings = appSettings.CurrentValue;
        }

        public IList<EFWMS_LOCATIONTYPE> SelectAll()
        {
            IList<EFWMS_LOCATIONTYPE> typeTreeList =
                (from lt in _dbContext.EFWMS_LOCATIONTYPE
                 where lt.WAREHOUSE_ID == _appSettings.WareHouseId
                 orderby lt.SORT
                 select lt).ToList();
            return typeTreeList;
        }

        /// <summary>
        /// 编辑数据
        /// </summary>
        /// <param name="newType">编辑后的对象</param>
        /// <returns>执行情况</returns>
        public ReturnMessage Update(EFWMS_LOCATIONTYPE newType)
        {
            try
            {
                _dbContext.Entry(newType).State = EntityState.Modified;
                _dbContext.SaveChanges();
                return new ReturnMessage(true, "修改成功！");
            }
            catch (Exception ex)
            {
                return new ReturnMessage(false, ex.Message);
            }
        }

        /// <summary>
        /// Chengwei Modify In Kunming On 2017-02-25
        /// </summary>
        /// <param name="typeId">位置分类ID</param>
        /// <returns>唯一实体对象</returns>
        public EFWMS_LOCATIONTYPE GetLocType(string typeId)
        {
            EFWMS_LOCATIONTYPE locType =
                _dbContext.EFWMS_LOCATIONTYPE.FirstOrDefault
                (lt => lt.WAREHOUSE_ID == _appSettings.WareHouseId && lt.TYPE_ID == typeId);
            return locType;
        }
    }
}
