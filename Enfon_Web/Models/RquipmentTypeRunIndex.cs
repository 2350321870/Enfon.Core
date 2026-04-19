using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Enfon_Web.Models
{
    /// <summary>
    /// 设备运营性指标按照类型汇总。
    /// </summary>
    public class RquipmentTypeRunIndex
    {
        /// <summary>
        /// 设备描述。
        /// </summary>
        public string EquipmentType { get; set; }

        /// <summary>
        /// 运行开始时间。
        /// </summary>
        public DateTime RunStartTime { get; set; }

        /// <summary>
        /// 运行结束时间。
        /// </summary>
        public DateTime RunEndTime { get; set; }

        /// <summary>
        /// 故障时间。
        /// </summary>
        public double EventTime { get; set; }

        /// <summary>
        /// 运行时间。
        /// </summary>
        public double RunTime { get; set; }

        /// <summary>
        /// 运行次数。
        /// </summary>
        public int EventNum { get; set; }

        /// <summary>
        /// 设备故障率。
        /// </summary>
        public double EFR { get; set; }

        /// <summary>
        /// 平均故障间隔。
        /// </summary>
        public double MTBF { get; set; }

        /// <summary>
        /// 平均恢复时间。
        /// </summary>
        public double MTTR { get; set; }
    }
}
