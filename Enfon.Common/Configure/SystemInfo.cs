using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Extensions.Options;


namespace Enfon.Common
{
   public class SystemInfo
    {
        public SystemInfo(IOptionsMonitor<AppSettings> appSettings)
        {
            _appSettings = appSettings.CurrentValue;
        }

        private  AppSettings _appSettings;

        private  string _wareHouseId;

        /// <summary>
        /// 仓库号
        /// </summary>
        public string wareHouseId
        {
            get
            {
                if (string.IsNullOrEmpty(_wareHouseId))
                    _wareHouseId = _appSettings.WareHouseId;
                return _wareHouseId;
            }
        }

        public static string userNo;
        public static string userName;


        /// <summary>
        /// 记录当前菜单id
        /// </summary>
        public static string funId;

        /// <summary>
        /// 记录当前菜单全名
        /// </summary>
        public static string funName;


        /// <summary>
        /// 菜单标题 
        /// </summary>
        public static string funTitle;

        /// <summary>
        /// 关闭系统是否提示
        /// </summary>
        public static bool isShowCloseMsg = false;

        public static string sqlServerConnStr;
    }
}
