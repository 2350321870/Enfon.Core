namespace Enfon.EntityDataModel
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    

    public partial class EFWMS_LOCATION
    {
        [Key]
        [StringLength(32)]
        public string LOCATION_ID { get; set; }

        [Required]
        [StringLength(128)]
        public string LOCATION_NO { get; set; }

        [StringLength(128)]
        public string RELATE_LOCATION { get; set; }

        [Required]
        [StringLength(32)]
        public string CONTROLLER_ID { get; set; }

        [Required]
        [StringLength(64)]
        public string LOCATION_NAME { get; set; }

        [StringLength(128)]
        public string LOCATION_LONGNAME { get; set; }

        [Required]
        [StringLength(32)]
        public string TYPE_ID { get; set; }

        [Required]
        [StringLength(32)]
        public string LOCATION_TYPE { get; set; }

        [Required]
        [StringLength(32)]
        public string WAREHOUSE_ID { get; set; }

        public int? LAYER_ID { get; set; }

        public int? LIE_ID { get; set; }

        public int? ROW_ID { get; set; }

        [Required]
        [StringLength(32)]
        public string LOAD_STATUS { get; set; }

        [StringLength(32)]
        public string PREDISTRIBUTION { get; set; }


        [DecimalPrecision(12,2)]
        public int? LENGTH { get; set; }

        [DecimalPrecision(12, 2)]
        public int? WIDTH { get; set; }

        [DecimalPrecision(12, 2)]
        public int? HIGH { get; set; }

        [DecimalPrecision(12, 2)]
        public int? WEIGHT { get; set; }

        public int? SORT { get; set; }

        [Required]
        [StringLength(32)]
        public string USE_STATUS { get; set; }

        [StringLength(256)]
        public string REMARK { get; set; }

        public DateTime? DATE_CHANGED { get; set; }

        [StringLength(32)]
        public string CHANGED_ID { get; set; }

        [StringLength(32)]
        public string CHANGED_NAME { get; set; }

        [StringLength(256)]
        public string CHANGED_CAUSE { get; set; }

        [StringLength(128)]
        public string ITEM_PREDIST { get; set; }

        [StringLength(128)]
        public string TRANS_PREDIST { get; set; }

        [StringLength(256)]
        public string EXTEND3 { get; set; }

        public int? DEPTH_FLG { get; set; }

        [DecimalPrecision(12, 2)]
        public int? QTY_CAPACITY { get; set; }

        [DecimalPrecision(12, 2)]
        public int? QTY_USED { get; set; }

        [StringLength(32)]
        public string RAIL_NO { get; set; }

        [DecimalPrecision(12, 2)]
        public int? QTY_OUTUSED { get; set; }

        [DecimalPrecision(12, 2)]
        public int? QTY_INUSED { get; set; }


        public string QTY_PREDIST { get; set; }
    }
}
