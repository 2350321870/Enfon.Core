namespace Enfon.EntityDataModel
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    

    public partial class EFWMS_MATERIAL
    {
        [Key]
        [StringLength(32)]
        public string MATERIAL_ID { get; set; }

        [Required]
        [StringLength(32)]
        public string MATERIAL_CODE { get; set; }

        [Required]
        [StringLength(512)]
        public string MATERIAL_NAME { get; set; }

        [Required]
        [StringLength(32)]
        public string TYPE_ID { get; set; }

        [Required]
        [StringLength(32)]
        public string UNIT_ID { get; set; }

        [StringLength(128)]
        public string BARCODE { get; set; }

        [Column(TypeName = "numeric")]
        [DecimalPrecision(18, 5)]
        public decimal? CONVERSION_RATE { get; set; }

        [StringLength(32)]
        public string STATISTIC_UNIT { get; set; }

        [StringLength(256)]
        public string SPECIFICATION { get; set; }

        [StringLength(256)]
        public string MODEL { get; set; }

        [StringLength(256)]
        public string CHART { get; set; }

        [StringLength(256)]
        public string PICTURE { get; set; }

        [Column(TypeName = "numeric")]
        [DecimalPrecision(18, 5)]
        public decimal? LENGTH { get; set; }

        [Column(TypeName = "numeric")]
        [DecimalPrecision(18, 5)]
        public decimal? WIDTH { get; set; }

        [Column(TypeName = "numeric")]
        [DecimalPrecision(18, 5)]
        public decimal? HIGH { get; set; }

        [Column(TypeName = "numeric")]
        [DecimalPrecision(18, 5)]
        public decimal? WEIGHT { get; set; }

        [StringLength(32)]
        public string ABC { get; set; }

        [Column(TypeName = "numeric")]
        [DecimalPrecision(18, 5)]
        public decimal? SAFE_STOCK { get; set; }

        [Column(TypeName = "numeric")]
        [DecimalPrecision(18, 5)]
        public decimal? WEIGHT_STOCK { get; set; }

        [Column(TypeName = "numeric")]
        [DecimalPrecision(18, 5)]
        public decimal? LOW_STOCK { get; set; }

        [Column(TypeName = "numeric")]
        [DecimalPrecision(18, 5)]
        public decimal? DAY_STOCK { get; set; }

        public int? SORT { get; set; }

        [Required]
        [StringLength(8)]
        public string STATUS { get; set; }

        public DateTime DATE_CREATE { get; set; }

        [StringLength(32)]
        public string CREATER_ID { get; set; }

        [StringLength(32)]
        public string CREATER_NAME { get; set; }

        public DateTime? DATE_CHANGED { get; set; }

        [StringLength(32)]
        public string CHANGED_ID { get; set; }

        [StringLength(32)]
        public string CHANGED_NAME { get; set; }

        [StringLength(128)]
        public string EXTEND_ID { get; set; }

        [DecimalPrecision(18, 2)]
        public decimal? DIAMETER { get; set; }

        public int? QTY_CTRN { get; set; }

        [StringLength(128)]
        public string REGION { get; set; }

        [StringLength(128)]
        public string EXTEND4 { get; set; }

        [StringLength(128)]
        public string EXTEND5 { get; set; }

        [StringLength(256)]
        public string EXTEND6 { get; set; }

        [StringLength(32)]
        public string SUPPLIER_ID { get; set; }
    }
}
