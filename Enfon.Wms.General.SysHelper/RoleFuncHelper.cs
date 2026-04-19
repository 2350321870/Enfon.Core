using Enfon.Common;
using Enfon.EntityDataModel;
using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;
using static Enfon.General.SysHelper.RoleFuncHelper;

namespace Enfon.General.SysHelper
{
    public interface IRoleFuncHelper
    {
        //ReturnMessage Save(List<SYS_ROLEFUN> RoleFunTemp, string roleId);

        bool VisitAuth(string UserName, string Ctorl, string Action);

        bool GetAuth(int OptionCount, string Action);

        IList<Permission> GetFunOptions(string FunId);
    }

    public static class EFPerm
    {
        public static readonly int Query = 2,
                                   Add = 4, 
                                   Edit = 8, 
                                   Delete = 16,
                                   Export = 32, 
                                   Affirm = 64, 
                                   Cancel = 128,
                                   Finish = 256;
                                   
        public static readonly string[] ActionArr = { "Index", "Query", "Add", "Edit", "Delete", "Export", "Affirm", "Cancel", "Finish" };
        public static readonly IList<Permission> CorrArr = new List<Permission>
        {
            //new Permission{Code="Index",Name="Index",Value=Index},
            new Permission{Code="Query",Name="查询",Value=Query},
            new Permission{Code="Add",Name="添加",Value=Add},
            new Permission{Code="Edit",Name="编辑",Value=Edit},
            new Permission{Code="Delete",Name="删除",Value=Delete},
            new Permission{Code="Export",Name="导出",Value=Export},
            new Permission{Code="Affirm",Name="确认",Value=Affirm},
            new Permission{Code="Cancel",Name="取消",Value=Cancel},
            new Permission{Code="Finish",Name="完成",Value=Finish}
        };
    }


    public class RoleFuncHelper: IRoleFuncHelper
    {
        private DBEntities _dbContext;
        public RoleFuncHelper(DBEntities dbContext)
        {
            _dbContext = dbContext;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="Ctorl"></param>
        /// <param name="Action"></param>
        /// <returns></returns>
        public bool VisitAuth(string UserName,string Ctorl, string Action)
        {
            bool auth = false;

            if (Array.IndexOf(EFPerm.ActionArr, Action) < 0 || Ctorl=="Home")
            {
                auth = true;
            }
            else {
                SYS_ROLEFUN RoleFun = (from rf in _dbContext.SYS_ROLEFUN
                                       join ru in _dbContext.SYS_USERROLE on rf.ROLE_ID equals ru.ROLE_ID
                                       join ft in _dbContext.SYS_FUNTREE on rf.FUNC_ID equals ft.FUNC_ID
                                       where ru.USER_ID.Equals(UserName) && ft.LINK_IMAGE.Contains(Ctorl)
                                       select rf).FirstOrDefault();

                if (RoleFun != null)
                {
                    return GetAuth(RoleFun.OperationCount,Action);
                }
        }
            return auth;
        }

        public bool GetAuth(int OptionCount, string Action)
        {
            bool f = false;

            switch (Action)
            {
                case "Index":
                    f = true;
                    break;
                case "Query":
                    if ((OptionCount & EFPerm.Query) > 0)
                    {
                        f = true;
                    };
                    break;
                case "Add":
                    if ((OptionCount & EFPerm.Add) > 0)
                    {
                        f = true;
                    };
                    break;
                case "Edit":
                    if ((OptionCount & EFPerm.Edit) > 0)
                    {
                        f = true;
                    };
                    break;
                case "Delete":
                    if ((OptionCount & EFPerm.Delete) > 0)
                    {
                        f = true;
                    };
                    break;
                case "Export":
                    if ((OptionCount & EFPerm.Export) > 0)
                    {
                        f = true;
                    };
                    break;
                case "Affirm":
                    if ((OptionCount & EFPerm.Affirm) > 0)
                    {
                        f = true;
                    };
                    break;
                case "Cancel":
                    if ((OptionCount & EFPerm.Cancel) > 0)
                    {
                        f = true;
                    };
                    break;
                case "Finish":
                    if ((OptionCount & EFPerm.Finish) > 0)
                    {
                        f = true;
                    };
                    break;
                default: break;
            }

            return f;
        }

        public IList<Permission> GetFunOptions(string FunId)
        {
            IList<Permission> permission = new List<Permission>();
            var Operation = _dbContext.SYS_FUNTREE.Where(m => m.FUNC_ID.Equals(FunId)).FirstOrDefault();
            int OptionCount = int.Parse(Operation.OPERATIONS);

            foreach (Permission item in EFPerm.CorrArr)
            {
                Permission perm = new Permission();
                if (GetAuth(OptionCount, item.Code))
                {
                    perm.Code = item.Code;
                    perm.Name = item.Name;
                    perm.Value = item.Value;
                    permission.Add(perm);
                }
              
            }
            return permission;
        }

        public class Permission
        {
            public string Code { get; set; }
            public string Name { get; set; }
            public int Value { get; set; }
   
        }
    }
}
