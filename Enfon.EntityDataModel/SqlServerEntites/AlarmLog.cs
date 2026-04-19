using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Enfon.EntityDataModel
{
    public class AlarmLog
    {
        public int ChangeMask { get; set; }
        public string EventType { get; set; }
        [StringLength(255)]
        public string EventCategory { get; set; }
        public int Severity { get; set; }
        public string AckComment { get; set; }
        public string CV { get; set; }
        public string LimitExceeded { get; set; }
        public string Quality { get; set; }
        public string Area { get; set; }
        public string ActorID { get; set; }
        public DateTime EventTimeUTC { get; set; }
        public DateTime ActiveTime { get; set; }
        public DateTime ActiveTimeUTC { get; set; }
        public string ActiveTimeMsecs { get; set; }
        public string ServerNode { get; set; }
        public string AutoManual { get; set; }
        public string TimeDuration { get; set; }
        public string Err_ID { get; set; }
        public string Acked_Mid { get; set; }
        public string _EventType { get; set; }
        public string _CategoryID { get; set; }
        public string _SubconditionName { get; set; }
        public string _Quality { get; set; }
        public string _AckRequired { get; set; }
        public string _Enabled { get; set; }
        public string _ServerProgID { get; set; }
        public string _SourceTimeZoneId { get; set; }
        public string _SourceTimeOffset { get; set; }
        public DateTime _SourceLocalActiveTime { get; set; }
        public DateTime _SourceLocalEventTime { get; set; }
        public DateTime EventTime { get; set; }
        public string EventTimeMsecs { get; set; }
        public string Source { get; set; }
        public string ConditionName { get; set; }
        public string Acked { get; set; }
        public string ConditionActive { get; set; }
        public string Message { get; set; }

    }
}
