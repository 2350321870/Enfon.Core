using Enfon.Common;
using Enfon.EntityDataModel;
using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Enfon.General.SysHelper
{
    public interface IOrgHelper
    {
        List<SYS_ORG> GetOrgList();
        ReturnMessage Delete(SYS_ORG org);
        ReturnMessage Save(SYS_ORG org);
        SYS_ORG SelectSysOrgById(string orgNO);
    }

    public class OrgHelper : IOrgHelper
    {
        private IDbValue _dbValue;
        private DBEntities _dbContext;
        public OrgHelper(DBEntities dbContext, IDbValue dbValue)
        {
            _dbContext = dbContext;
            _dbValue = dbValue;
        }

        /// <summary>
        /// 查询已启用的部门
        /// </summary>
        /// <returns></returns>
        public List<SYS_ORG> GetOrgList()
        {
            List<SYS_ORG> funcTreeList = (from ft in _dbContext.SYS_ORG
                                          orderby ft.ORGNO
                                          select ft).ToList<SYS_ORG>();

            return funcTreeList;
        }

        public ReturnMessage Delete(SYS_ORG org)
        {
            try
            {
                if (_dbContext.SYS_USER.Where(s => s.ORGNO == org.ORGNO).Count() > 0)
                {
                    return new ReturnMessage(false, "删除失败，该部门下有用户存在！");
                }

                _dbContext.Entry(org).State = EntityState.Deleted;
                if (_dbContext.SaveChanges() > 0)
                {
                    return new ReturnMessage(true, "删除成功！");
                }
                else
                {
                    return new ReturnMessage(false, "删除失败！");
                }
            }
            catch (Exception ex)
            {
                return new ReturnMessage(false, "删除失败，原因：" + ex.ToString());
            }
        }

        public ReturnMessage Save(SYS_ORG org)
        {
            try
            {
                if (string.IsNullOrEmpty(org.ORGNO))
                {
                    org.ORGNO = _dbValue.GetSeqNum("ORGNUM", null);
                    _dbContext.SYS_ORG.Add(org);
                }
                else
                {
                    _dbContext.Entry(org).State = EntityState.Modified;
                }
                _dbContext.SaveChanges();
                return new ReturnMessage(true, "保存成功！");
            }
            catch (Exception ex)
            {
                return new ReturnMessage(false, ex.Message);
            }
        }

        public SYS_ORG SelectSysOrgById(string orgNO)
        {
            var user = (from u in _dbContext.SYS_ORG where u.ORGNO == orgNO select u).ToList();
            if (user.Count > 0)
            {
                return user[0];
            }
            else
            {
                return null;
            }
        }
    }
}
