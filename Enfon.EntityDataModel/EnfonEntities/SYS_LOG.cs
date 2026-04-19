namespace Enfon.EntityDataModel
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    

    public partial class SYS_LOG
    {
        [Key]
        [StringLength(32)]
        public string LOG_ID { get; set; }

        [StringLength(32)]
        public string LOG_TYPE { get; set; }

        [StringLength(32)]
        public string OPERATION_TYPE { get; set; }

        public DateTime? DATE_LOG { get; set; }

        [StringLength(32)]
        public string USERNO { get; set; }

        [StringLength(64)]
        public string USERNAME { get; set; }

        [StringLength(32)]
        public string USER_IP { get; set; }

        [StringLength(32)]
        public string FUNC_ID { get; set; }

        [StringLength(64)]
        public string FUNC_NAME { get; set; }

        [Column(TypeName = "text")]
        public string LOG_INFO { get; set; }
    }
}
