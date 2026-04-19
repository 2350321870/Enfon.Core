using Enfon.Common;
using Enfon.EntityDataModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Options;

namespace Enfon.General.SysHelper
{

    public interface IFuncTreeHelper
    {
        IList<SYS_FUNTREE> SelectAll();
        IList<SYS_FUNTREE> GetPage(ref int TotalCount, int pageindx = 0, int pagesize = 15, Expression<Func<SYS_FUNTREE, bool>> predicate = null);
        //List<SYS_FUNTREE> SelectByUser(string userNo);
        //SYS_FUNTREE GetByUrl(string url);
        //SYS_FUNTREE GetByID(string id);
        List<SYS_FUNTREE> getGroup();
        ReturnMessage SaveFuncTree(SYS_FUNTREE item, bool isdel = false);
        ReturnMessage DeleteFuncTree(SYS_FUNTREE item);
        IList<SYS_ROLEFUN> SelectByRoleId(string roleId);
        ReturnMessage SaveRoleFunc(IList<SYS_ROLEFUN> RoleFunTemp, string roleId);
    }


    public class FuncTreeHelper: IFuncTreeHelper
    {
        private DBEntities _dbContext;
        private IDbValue _dbValue;
        private IMemoryCache _cache;
        private AppSettings _appSettings;

        public FuncTreeHelper(DBEntities dbContext, IDbValue dbValue, IMemoryCache cache, IOptionsMonitor<AppSettings> appSettings)
        {
            _dbContext = dbContext;
            _dbValue = dbValue;
            _cache = cache;
            _appSettings = appSettings.CurrentValue;
        }

        /// <summary>
        /// 条件查询
        /// </summary>
        /// <param name="roleId">岗位ID</param>
        /// <returns></returns>
        public IList<SYS_ROLEFUN> SelectByRoleId(string roleId)
        {
            List<SYS_ROLEFUN> RoleFun = (from r in _dbContext.SYS_ROLEFUN
                                         where roleId == r.ROLE_ID
                                         orderby r.ROLE_ID
                                         select r).ToList<SYS_ROLEFUN>();

            return RoleFun;
        }



        public IList<SYS_FUNTREE> SelectAll()
        {
            IList<SYS_FUNTREE> funcTreeList = (from ft in _dbContext.SYS_FUNTREE
                                               where ft.ISVISIBLE == "Y"
                                               orderby ft.SORTNO
                                               select ft).ToList<SYS_FUNTREE>();

            return funcTreeList;
        }

        /// <summary>
        /// 分页+筛选
        /// </summary>
        /// <param name="pageindx"></param>
        /// <param name="pagesize"></param>
        /// <param name="predicate">筛选参数可实现各种筛选查询</param>
        /// <returns></returns>
        public IList<SYS_FUNTREE> GetPage(ref int TotalCount, int pageindx = 0, int pagesize = 15, Expression<Func<SYS_FUNTREE, bool>> predicate = null)
        {
            //var orderExpression = string.Format("{0} {1}", sortName, sortType);
            IList<SYS_FUNTREE> funcTreeList = (from ft in _dbContext.SYS_FUNTREE.Where(predicate)
                                               orderby ft.SORTNO
                                               select ft).OrderBy(b=>b.FUNCNO).Skip((pageindx-1) * pagesize).Take(pagesize).ToList<SYS_FUNTREE>();

            IList<SYS_PARAMS> sysParams = (from pm in _dbContext.SYS_PARAMS
                                           join pc in _dbContext.SYS_PARAM_CLASS on pm.SYS_ID equals pc.SYS_ID
                                           where pc.PARAM_CLASS == "ValidState"
                                           select pm).ToList<SYS_PARAMS>();

            TotalCount = _dbContext.SYS_FUNTREE.Where(predicate).Count();

            foreach(SYS_PARAMS param in sysParams)
            {
                funcTreeList.Where(f => f.ISVISIBLE == param.PARAM_CODE).ToList().ForEach(f => f.ISVISIBLE = param.PARAM_NAME);
            }
            return funcTreeList;
        }

        public List<SYS_FUNTREE> SelectByUser(string userNo)
        {
            //增加系统管理员帐号：SYSTEM，供开发、测试使用，无需授权。//zhangtie Add in 20161014
            if (userNo == "SYSTEM")
            {

                List<SYS_FUNTREE> funcTreeList = (from fr in _dbContext.SYS_FUNTREE
                                                  where fr.ISVISIBLE == "Y"
                                                  orderby fr.SORTNO
                                                  select fr).ToList<SYS_FUNTREE>();
                //string sql = "select * from SYS_FUNTREE where isvisible='Y' order by sortno";
                //funcTreeList = DbUtility.SysDBC.SYS_FUNTREE.SqlQuery(sql, userNo).ToList();
                return funcTreeList;
            }
            else
            {
                var roleIdList = (from ur in _dbContext.SYS_USERROLE where ur.USER_ID == userNo select ur.ROLE_ID).ToArray();
                var funcIdList = (from rf in _dbContext.SYS_ROLEFUN where roleIdList.Contains(rf.ROLE_ID) select rf.FUNC_ID).ToList();
                List<SYS_FUNTREE> funcTreeList = (from fr in _dbContext.SYS_FUNTREE
                                                  where
          fr.ISVISIBLE == "Y" && funcIdList.Contains(fr.FUNC_ID)
                                                  select fr).ToList();
                //string sql =  
                //    "select * from SYS_FUNTREE where isvisible='Y' and "
                //    +"func_id in (select func_id from SYS_ROLEFUN where "+
                //    "role_id in(select role_id from SYS_USERROLE where user_id={0})) order by sortno";
                //funcTreeList = DbUtility.SysDBC.SYS_FUNTREE.SqlQuery(sql, userNo).ToList();
                return funcTreeList;
            }
        }

        public SYS_FUNTREE GetByUrl(string url)
        {
            return _dbContext.SYS_FUNTREE.Where(t => t.LINK_IMAGE == url).SingleOrDefault();
        }

        public SYS_FUNTREE GetByID(string id)
        {
            var item = _dbContext.SYS_FUNTREE.Where(t => t.FUNC_ID == id).SingleOrDefault();
            return item;
        }

        public List<SYS_FUNTREE> getGroup()
        {
            var item = _dbContext.SYS_FUNTREE.Where(t => t.NODETYPE == "GROUP").ToList();
            return item;
        }

        public ReturnMessage SaveFuncTree(SYS_FUNTREE item, bool isdel = false)
        {
            ReturnMessage flag = new ReturnMessage();
            try
            {
                if (item.FUNC_ID != null && item.FUNC_ID != "")
                {
                    if (isdel)
                    {
                        _dbContext.Entry(item).State = EntityState.Deleted;
                    }
                    else
                    {
                        _dbContext.Entry(item).State = EntityState.Modified;
                    }
                }
                else
                {
                    _dbContext.SYS_FUNTREE.Add(item);
                }

                _dbContext.SaveChanges();
                flag.Messgaes = "操作成功!";
                flag.isSuccess = true;
            }
            catch (Exception ex)
            {
                flag.isSuccess = false;
                flag.Messgaes = ex.Message;
            }
            return flag;
        }

        public ReturnMessage DeleteFuncTree(SYS_FUNTREE item)
        {
            ReturnMessage flag = new ReturnMessage();
            try
            {
                _dbContext.SYS_FUNTREE.Attach(item);
                _dbContext.SYS_FUNTREE.Remove(item);
                _dbContext.SaveChanges();
                flag.Messgaes = "操作成功!";
                flag.isSuccess = true;
            }
            catch (Exception ex)
            {
                flag.isSuccess = false;
                flag.Messgaes = ex.Message;
            }
            return flag;
        }

        public ReturnMessage SaveRoleFunc(IList<SYS_ROLEFUN> RoleFunTemp, string roleId)
        {
            try
            {
                using (var tran = _dbContext.Database.BeginTransaction())
                {
                    foreach (SYS_ROLEFUN sys in RoleFunTemp)
                    {
                        var EditRoleFun = _dbContext.SYS_ROLEFUN.Where(t => t.ROLE_ID == roleId && t.FUNC_ID == sys.FUNC_ID ).FirstOrDefault();
                        //修改权限
                        if (EditRoleFun != null)
                        {
                            if (sys.OperationCount > 0)
                            {
                                if (EditRoleFun.OperationCount == sys.OperationCount)
                                {
                                    continue;
                                }
                                else
                                {
                                    EditRoleFun.OperationCount = sys.OperationCount;
                                }
                            }
                            else
                            {
                                _dbContext.SYS_ROLEFUN.Remove(EditRoleFun);
                            }
                        }
                        //添加权限
                        else
                        {
                            _dbContext.SYS_ROLEFUN.Add(sys);
                        }

                    }
                    _dbContext.SaveChanges();
                    tran.Commit();
                }

                var userList = _dbContext.SYS_USERROLE.Where(t => t.ROLE_ID == roleId).ToList();
                foreach (var item in userList)
                { 
                  string Menu_Key = string.Format("{1}-UserMenu-{0}", item.USER_ID, _appSettings.CachePrefix);
                  string Permission_Key = string.Format("{1}-Permission-{0}", item.USER_ID, _appSettings.CachePrefix);
                  _cache.Remove(Menu_Key);
                  _cache.Remove(Permission_Key);
                }
                return new ReturnMessage(true, "权限已更改");
            }
            catch (Exception ex)
            {
                return new ReturnMessage(false, ex.Message);
            }
        }

      
    }
}
