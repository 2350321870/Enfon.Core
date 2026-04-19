namespace Enfon.EntityDataModel
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    
    public partial class EFWMS_LOCATIONTYPE
    {
        [Key]
        [StringLength(32)]
        public string TYPE_ID { get; set; }

        [Required]
        [StringLength(32)]
        public string TYPE_CODE { get; set; }

        [Required]
        [StringLength(128)]
        public string TYPE_NAME { get; set; }

        [Required]
        [StringLength(32)]
        public string TYPE_PARENT { get; set; }

        [Required]
        [StringLength(32)]
        public string LOCATION_TYPE { get; set; }

        [Required]
        [StringLength(32)]
        public string WAREHOUSE_ID { get; set; }

        public int? SORT { get; set; }

        [Required]
        [StringLength(8)]
        public string USE_STATUS { get; set; }

        public DateTime DATE_CREATE { get; set; }

        [Required]
        [StringLength(32)]
        public string CREATER_ID { get; set; }

        [Required]
        [StringLength(32)]
        public string CREATER_NAME { get; set; }

        public DateTime? DATE_CHANGED { get; set; }

        [StringLength(32)]
        public string CHANGED_ID { get; set; }

        [StringLength(32)]
        public string CHANGED_NAME { get; set; }

        [StringLength(128)]
        public string EXTEND_ID { get; set; }

        [StringLength(128)]
        public string EXTEND1 { get; set; }

        [StringLength(128)]
        public string EXTEND2 { get; set; }

        [StringLength(256)]
        public string EXTEND3 { get; set; }

        [DecimalPrecision(12, 2)]
        public decimal? QTY_CAPACITY { get; set; }

        [DecimalPrecision(12, 2)]
        public decimal? QTY_USED { get; set; }
    }
}
