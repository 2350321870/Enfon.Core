using System;
using System.Collections.Generic;
using System.Text;

namespace Enfon.Common
{
   public class AppSettings
    {
        /// <summary>
        /// 仓库编号
        /// </summary>
        public string WareHouseId { get; set; }
        /// <summary>
        /// 应用程序的缓存的前缀
        /// </summary>
        public string CachePrefix { get; set; }
    }
}
