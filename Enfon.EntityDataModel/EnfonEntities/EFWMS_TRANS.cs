namespace Enfon.EntityDataModel
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    

    public partial class EFWMS_TRANS
    {
        [Key]
        [StringLength(32)]
        public string TRANS_ID { get; set; }

        [Required]
        [StringLength(32)]
        public string TRANS_NO { get; set; }

        [StringLength(128)]
        public string RELATE_NO { get; set; }

        [Required]
        [StringLength(32)]
        public string TRANS_TYPE { get; set; }

        [Required]
        [StringLength(32)]
        public string BUSSINESS_ID { get; set; }

        [Required]
        [StringLength(32)]
        public string INOUT_FLAG { get; set; }

        public DateTime DATE_TRANS { get; set; }

        public DateTime? DATE_START { get; set; }

        public DateTime? DATE_FINISH { get; set; }

        [StringLength(32)]
        public string DEPT_ID { get; set; }

        [Required]
        [StringLength(32)]
        public string WAREHOUSE_ID { get; set; }

        [StringLength(32)]
        public string CLIENT_ID { get; set; }

        [StringLength(32)]
        public string SUPPLIER_ID { get; set; }

        [StringLength(32)]
        public string CHANNEL_NO { get; set; }

        [StringLength(32)]
        public string SHIFT_ID { get; set; }

        [StringLength(32)]
        public string TEAM_ID { get; set; }

        public int? SORT { get; set; }

        [StringLength(256)]
        public string REMARK { get; set; }

        [Required]
        [StringLength(8)]
        public string STATUS { get; set; }

        public DateTime DATE_CREATE { get; set; }

        [Required]
        [StringLength(32)]
        public string CREATER_ID { get; set; }

        [Required]
        [StringLength(32)]
        public string CREATER_NAME { get; set; }

        public DateTime? DATE_AUDITOR { get; set; }

        [StringLength(32)]
        public string AUDITOR_ID { get; set; }

        [StringLength(32)]
        public string AUDITOR_NAME { get; set; }

        [StringLength(128)]
        public string EXTEND1 { get; set; }

        [StringLength(128)]
        public string EXTEND2 { get; set; }

        [StringLength(256)]
        public string EXTEND3 { get; set; }

        [StringLength(32)]
        public string WAREHOUSE_MODE { get; set; }
    }
}
