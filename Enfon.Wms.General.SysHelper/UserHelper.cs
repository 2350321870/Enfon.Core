using Enfon.Common;
using Enfon.EntityDataModel;
using Enfon.Wms.General.SysHelper;
using Enfon.Wms.General.SysHelper.EFModels;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Linq.Expressions;

namespace Enfon.General.SysHelper
{
   
    public interface IUserHelper
    {
        UserInfo SelectByLogon(string logonId, string loginpwd);
        SYS_USER SelectByUserNo(string userNo);
        IList<SYS_USER> GetPage(ref int TotalCount, int pageindx = 0, int pagesize = 15, Expression<Func<SYS_USER, bool>> predicate = null);
        ReturnMessage Delete(SYS_USER userEntity);
        ReturnMessage Save(SYS_USER user);
    }
    public class UserHelper: IUserHelper
    {
        private IDbValue _dbValue;
        private DBEntities _dbContext;
        
        public UserHelper(DBEntities dbContext,IDbValue dbValue)
        {
            _dbContext = dbContext;
            _dbValue = dbValue;
        }

        /// <summary>
        /// 用户登录
        /// </summary>
        /// <param name="logonId">登陆ID</param>
        /// <param name="loginpwd">登陆密码</param>
        /// <returns></returns>
        public UserInfo SelectByLogon(string logonId, string loginpwd)
        {
            
            try
            {
                var userList = _dbContext.SYS_USER.Where(t => t.LOGONID.Equals(logonId) && t.PASSWORD.Equals(loginpwd)).Join(_dbContext.SYS_ORG, t => t.ORGNO, o => o.ORGNO, (t, o) => new UserInfo
                {
                    Id = t.USERNO,
                    UserName = t.NAME,
                    OrgNO = t.ORGNO,
                    OrgName = o.ORGNAME,
                    LogonId = t.LOGONID,
                    Password = t.PASSWORD
                }).ToList();
                if (userList.Count() > 0)
                {
                    return userList.First();
                }
                else
                {
                    return null;
                }
            }
            catch (Exception ex)
            {
                DCSAPICallHelper.WriteTextLog("logonId", ex.Message,DateTime.Now) ;
                return null;
            }
        }

        public List<SYS_USER> GetAllUser()
        {
            var users = _dbContext.SYS_USER.DefaultIfEmpty().ToList();
            return users;
        }

        /// <summary>
        /// WCS业务外观获取
        /// 张铁
        /// </summary>
        /// <param name="wareHouse_id"></param>
        /// <returns></returns>
        public DataTable SelectLayoutUI(string wareHouse_id)
        {
            return null;
            //var layOut = (from u in DbUtility.SysDBC.EFWCS_LAYOUT_UI where u.WAREHOUSE_ID == wareHouse_id select u).ToList();
            //if (layOut.Count > 0)
            //{
            //    return Tools.ListToTable(layOut);
            //}
            //else
            //{
            //    return null;
            //}
        }

        /// <summary>
        /// 分页+筛选
        /// </summary>
        /// <param name="pageindx"></param>
        /// <param name="pagesize"></param>
        /// <param name="predicate">筛选参数可实现各种筛选查询</param>
        /// <returns></returns>
        public IList<SYS_USER> GetPage(ref int TotalCount, int pageindx = 0, int pagesize = 15, Expression<Func<SYS_USER, bool>> predicate = null)
        {
            //var orderExpression = string.Format("{0} {1}", sortName, sortType);
            IList<SYS_USER> funcTreeList = (from ft in _dbContext.SYS_USER.Where(predicate)
                                               orderby ft.VALIDDATE
                                               select ft).OrderBy(b => b.VALIDDATE).Skip((pageindx - 1) * pagesize).Take(pagesize).ToList<SYS_USER>();
            TotalCount = _dbContext.SYS_USER.Where(predicate).Count();
            return funcTreeList;
        }

        public SYS_USER SelectByUserNo(string userNo)
        {
            var user = (from u in _dbContext.SYS_USER where u.USERNO == userNo select u).ToList();
            if (user.Count > 0)
            {
                return user[0];
            }
            else
            {
                return null;
            }
        }

        public List<SYS_USER> GetUserByOrg(string orgNO)
        {
            List<SYS_USER> seleUser = (from u in _dbContext.SYS_USER where  u.ORGNO == orgNO orderby u.USERNO select u).ToList();
            List<SYS_ORG> childUser = (from u in _dbContext.SYS_ORG where u.PARENTNO == orgNO orderby u.ORGNO select u).ToList();
                                        
            foreach (var u in childUser)
            {
                List<SYS_USER> tempUser = GetUserByOrg(u.ORGNO);   //递归遍历当前节点的所有子节点分类信息
                //若父节点和子节点的分类信息同时不为空，则执行
                if (seleUser != null && tempUser != null)
                {
                    seleUser.AddRange(tempUser);
                }
                //若父节点分类信息为空，且子节点分类信息不为空，则执行
                else if (seleUser == null && tempUser != null)
                {
                    seleUser = tempUser;
                }
            }
            if (seleUser.Count() > 0)
            {
                return seleUser;
            }
            else
            {
                return null;
            }
        }

        //凯安项目优化2017.12.22--吴向东
        public ReturnMessage SaveUandUs(SYS_USER user, SYS_USERROLE userrole)
        {
            try
            {
                
                if (user.USERNO == null)
                {
                    user.USERNO = _dbValue.GetSeqNum_old("USER");
                    userrole.USER_ID = user.USERNO;
                    _dbContext.SYS_USER.Add(user);
                    _dbContext.SYS_USERROLE.Add(userrole);
                }
                else
                {
                    _dbContext.Entry(user).State = EntityState.Modified;
                    var roleu = _dbContext.SYS_USERROLE.Where(t => t.USER_ID == user.USERNO).FirstOrDefault();
                    _dbContext.Entry(roleu).State =EntityState.Deleted;
                    _dbContext.SYS_USERROLE.Add(userrole);
                }
                _dbContext.SaveChanges();
                return new ReturnMessage(true, "保存成功！");
            }
            catch (Exception ex)
            {
                return new ReturnMessage(false, ex.Message);
            }
        }

        public ReturnMessage Save(SYS_USER user)
        {
            try
            {
                
                if (user.USERNO == "")
                {
                    user.USERNO = _dbValue.GetSeqNum("USER",null);
                    _dbContext.SYS_USER.Add(user);
                }
                else
                {
                    _dbContext.Entry(user).State = EntityState.Modified;
                }
                _dbContext.SaveChanges();
                return new ReturnMessage(true, "保存成功！");
            }
            catch (Exception ex)
            {
                return new ReturnMessage(false, ex.Message);
            }
        }

        public ReturnMessage Delete(SYS_USER userEntity)
        {
            try
            {

                _dbContext.Entry(userEntity).State = EntityState.Deleted;
                _dbContext.SaveChanges();
                return new ReturnMessage(true, "删除成功！");
            }
            catch (Exception ex)
            {
                return new ReturnMessage(false, ex.Message);
            }
        }

        public IList<SYS_USER> SelectByUser(SYS_USER user)
        {
            IList<SYS_USER> userList = new List<SYS_USER>();
            //string sql = "SELECT * FROM SYS_USER WHERE userno! = ''";
            //string[] equalsUser = { "orgno", "name", "logonid", "isvalid" };
            //sql =   SqlTextHelper<SYS_USER>.GetSqlTextForType(user, sql);
            //userList = DbUtility.SysDBC.Database.SqlQuery<SYS_USER>(sql).ToList<SYS_USER>();


            userList = (from u in _dbContext.SYS_USER
                        where (
                                (user.ORGNO == u.ORGNO || user.ORGNO == null)
                                 && (user.NAME == u.ORGNO || user.NAME == null)
                                 && (user.LOGONID == u.LOGONID || user.LOGONID == null)
                                 && (user.ISVALID == u.ISVALID || user.ISVALID == null)
                                )
                               select u).ToList();
            return userList;
        }
    }
}
