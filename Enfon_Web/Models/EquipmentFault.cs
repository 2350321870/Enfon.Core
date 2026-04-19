using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Enfon_Web.Models
{
    /// <summary>
    /// 定义设备故障对象。
    /// </summary>
    public class EquipmentFault
    {
        /// <summary>
        /// 故障代码。
        /// </summary>
        public string FaultCode { get; set; }

        /// <summary>
        /// 故障名称。
        /// </summary>
        public string FaultName { get; set; }

        /// <summary>
        /// 设备名称。
        /// </summary>
        public string EquipmentName { get; set; }

        /// <summary>
        /// 故障开始时间。
        /// </summary>
        public DateTime StartTime { get; set; }

        /// <summary>
        ///故障解除时间。
        /// </summary>
        public DateTime EndTime { get; set; }

        /// <summary>
        /// 故障持续时间。
        /// </summary>
        public string FaultDuration { get; set; }

        /// <summary>
        /// 手动自动。。
        /// </summary>
        public string AutoManual { get; set; }

        /// <summary>
        /// 故障标识。
        /// </summary>
        public string FaultFlag { get; set; }

        /// <summary>
        /// 严重等级。
        /// </summary>
        public int Severity { get; set; }


    }
}
