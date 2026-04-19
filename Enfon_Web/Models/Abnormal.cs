using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Enfon_Web.Models
{
    public class Abnormal
    {
        /// <summary>
        /// 异常模块。
        /// </summary>
        public string AbnormalModule { get; set; }

        /// <summary>
        /// 异常编码。
        /// </summary>
        public string AbnormalCode { get; set; }

        /// <summary>
        /// 异常消息。
        /// </summary>
        public string AbnormalMessage { get; set; }
    }
}
