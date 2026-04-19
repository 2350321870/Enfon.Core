using System;
using System.Collections.Generic;
using System.Text;

namespace Enfon.Wms.General.SysHelper.EFModels
{
    public class UserInfo
    {
        /// <summary>
        /// ID
        /// </summary>
        public string Id { get; set; }
        /// <summary>
        /// 用户名
        /// </summary>
        public string UserName { get; set; }

        /// <summary>
        /// 分组NO
        /// </summary>
        public string OrgNO { get; set; }

        /// <summary>
        /// 分组名称
        /// </summary>
        public string OrgName { get; set; }

        /// <summary>
        /// 登陆ID
        /// </summary>
        public string LogonId { get; set; }

        /// <summary>
        /// 密码
        /// </summary>
        public string Password { get; set; }
    }
}
