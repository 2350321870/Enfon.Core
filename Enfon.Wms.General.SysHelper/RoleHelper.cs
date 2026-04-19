using Enfon.Common;
using Enfon.EntityDataModel;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Options;

namespace Enfon.General.SysHelper
{

    public interface IRoleHelper
    {
        ReturnMessage Save(SYS_ROLE role);
        ReturnMessage Delete(SYS_ROLE role);
        SYS_ROLE SelectById(string RoleId);
        IList<SYS_ROLE> SelectByRole(SYS_ROLE role);

        IList<SYS_ROLE> SelectAll();
        IList<SYS_ROLE> SelectAll(string Name = "", string IsValid = "");
    }

    public class RoleHelper: IRoleHelper
    {
        private IDbValue _dbValue;
        private DBEntities _dbContext;
        private IMemoryCache _cache;
        private AppSettings _appSettings;

        public RoleHelper(DBEntities dbContext, IDbValue dbValue, IMemoryCache cache, IOptionsMonitor<AppSettings> appSettings)
        {
            _dbContext = dbContext;
            _dbValue = dbValue;
            _cache = cache;
            _appSettings = appSettings.CurrentValue;
        }
        /// <summary>
        /// 查询所有数据
        /// </summary>
        public IList<SYS_ROLE> SelectAll(string Name = "", string IsValid = "")
        {
            var roleList = _dbContext.SYS_ROLE.Where(t => t.NAME.Contains(Name) && t.ISVALID.Contains(IsValid)).ToList();
            return roleList;
        }

        /// <summary>
        /// 查询所有数据
        /// </summary>
        public IList<SYS_ROLE> SelectAll()
        {
            IList<SYS_ROLE> roleList = (from r in _dbContext.SYS_ROLE
                                        orderby r.ROLE_ID
                                        select r).ToList<SYS_ROLE>();
            return roleList;
        }

        /// <summary>
        /// 查询角色信息
        /// </summary>
        /// <param name="RoleId">角色ID</param>
        /// <returns>角色信息</returns>
        public SYS_ROLE SelectById(string RoleId)
        {
            SYS_ROLE role = _dbContext.SYS_ROLE.Where(o => o.ROLE_ID == RoleId).FirstOrDefault();
            return role;
        }

        /// <summary>
        /// 角色SQL语句查询
        /// </summary>
        /// <param name="role">查询条件</param>
        /// <returns>符合条件</returns>
        public IList<SYS_ROLE> SelectByRole(SYS_ROLE role)
        {
            //IList<SYS_ROLE> roleList = new List<SYS_ROLE>();
            IList<SYS_ROLE> roleList = (from r in _dbContext.SYS_ROLE
                                        where ((r.ROLE_ID != null && r.ROLE_ID.Contains(role.ROLE_ID))
                                                && (r.DESCRIBE.Contains(role.DESCRIBE) || role.DESCRIBE == null)
                                                && (r.NAME.Contains(role.NAME) || role.NAME == null)
                                                && (r.ROLE_NO.Contains(role.ROLE_NO) || role.ROLE_NO == null)
                                                && (r.ISVALID == role.ISVALID) || role.ISVALID == null)
                                        orderby r.ROLE_ID
                                        select r).ToList<SYS_ROLE>();
            // string sql = "SELECT * FROM SYS_ROLE WHERE ";
            // if (role.ROLE_ID == null)
            // {
            //     sql += "role_id != ''";
            // }
            // else
            // {
            //     sql += "role_id like '%" + role.ROLE_ID + "%'";
            // }

            //string[] likeType = {"name","isvalid","describe","role_no" };
            // sql = SqlTextHelper<SYS_ROLE>.GetSqlTextForType(role,sql,likeType);
            //if (role.name != null) { sql += " AND name like '%" + role.name + "%'"; }
            //if (role.isvalid != null) { sql += " AND isvalid = '" + role.isvalid + "'"; }
            //if (role.describe != null) { sql += " AND describe like '%" + role.describe + "%'"; }
            //if (role.role_no != null) { sql += " AND role_no like '%" + role.role_no + "%'"; }

            //roleList = DbUtility.SysDBC.Database.SqlQuery<SYS_ROLE>(sql).ToList<SYS_ROLE>();
            return roleList;
        }

        /// <summary>
        /// 保存添加
        /// </summary>
        /// <param name="role">角色数据</param>
        /// <returns>是否成功</returns>
        public ReturnMessage Save(SYS_ROLE role)
        {
            try
            {
                if (string.IsNullOrEmpty(role.ROLE_ID))
                {
                    //role.ROLE_ID = "role_" + _dbValue.GetSeqNum("ROLE");
                    role.ROLE_ID = role.ROLE_NO;
                    _dbContext.SYS_ROLE.Add(role);
                }
                else
                {
                    _dbContext.Entry(role).State = EntityState.Modified;
                }
                _dbContext.SaveChanges();
                return new ReturnMessage(true, "保存成功！");
            }
            catch (Exception ex)
            {
                return new ReturnMessage(false, ex.Message);
            }
        }

        /// <summary>
        /// 根据role_id删除表ROLEFUN和表USERROLE的关于role_id的数据删除
        /// </summary>
        /// <param name="role"></param>
        /// <returns></returns>
        public ReturnMessage Delete(SYS_ROLE role)
        {
            try
            {
                _dbContext.Entry(role).State = EntityState.Deleted;
                _dbContext.SaveChanges();
                List<SYS_ROLEFUN> RoleFun = (from r in _dbContext.SYS_ROLEFUN
                                             where role.ROLE_ID == r.ROLE_ID
                                             orderby r.ROLE_ID
                                             select r).ToList<SYS_ROLEFUN>();
                if (RoleFun != null)
                {
                    foreach (SYS_ROLEFUN rf in RoleFun)
                    {
                        _dbContext.Entry(rf).State = EntityState.Deleted;
                        _dbContext.SaveChanges();
                    }
                }
                List<SYS_USERROLE> UserRole = (from r in _dbContext.SYS_USERROLE
                                               where role.ROLE_ID == r.ROLE_ID
                                               orderby r.ROLE_ID
                                               select r).ToList<SYS_USERROLE>();

                if (UserRole != null)
                {
                    foreach (SYS_USERROLE ur in UserRole)
                    {
                       string Menu_Key = string.Format("{1}-UserMenu-{0}", ur.USER_ID, _appSettings.CachePrefix);
                       string Permission_Key = string.Format("{1}-Permission-{0}", ur.USER_ID, _appSettings.CachePrefix);
                       _cache.Remove(Menu_Key);
                       _cache.Remove(Permission_Key);
                       _dbContext.Entry(ur).State = EntityState.Deleted;
                       _dbContext.SaveChanges();
                    }
                }
                return new ReturnMessage(true, "删除成功");
            }
            catch (Exception ex)
            {
                return new ReturnMessage(false, ex.Message);
            }
        }
    }
}
