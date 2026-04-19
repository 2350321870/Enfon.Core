namespace Enfon.EntityDataModel
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    

    public partial class EFWMS_TRANSDETAIL
    {
        [Key]
        [Column(Order = 0)]
        [StringLength(32)]
        public string TRANS_ID { get; set; }

        [Key]
        [Column(Order = 1)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int LINE_NUMBER { get; set; }

        [Required]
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

        [StringLength(256)]
        public string SPECIFICATION { get; set; }

        [StringLength(256)]
        public string MODEL { get; set; }

        [StringLength(256)]
        public string CHART { get; set; }

        [StringLength(32)]
        public string DEPT_ID { get; set; }

        [StringLength(32)]
        public string WAREHOUSE_ID { get; set; }

        [StringLength(32)]
        public string SUPPLIER_ID { get; set; }

        [StringLength(128)]
        public string BATCH_NO { get; set; }

        [DecimalPrecision(10, 5)]
        public decimal QTY_TRANS { get; set; }

        [DecimalPrecision(10, 5)]
        public decimal QTYSTAT_TRANS { get; set; }

        [DecimalPrecision(10, 5)]
        public decimal? QTY_LOCK { get; set; }

        [DecimalPrecision(10, 5)]
        public decimal? QTYSTAT_LOCK { get; set; }

        [DecimalPrecision(10, 5)]
        public decimal? QTY_ACTUALITY { get; set; }

        [DecimalPrecision(10, 5)]
        public decimal? QTYSTAT_ACTUALITY { get; set; }

        [DecimalPrecision(10, 5)]
        public decimal? PRICE { get; set; }

        [DecimalPrecision(10, 5)]
        public decimal? TOTAL { get; set; }

        [Required]
        [StringLength(32)]
        public string UNIT_ID { get; set; }

        [Required]
        [StringLength(32)]
        public string STATISTIC_UNIT { get; set; }

        public int? SORT { get; set; }

        [Required]
        [StringLength(32)]
        public string QULITY_FLAG { get; set; }

        [StringLength(256)]
        public string REMARK { get; set; }

        [StringLength(32)]
        public string LOCATION_ID { get; set; }

        [StringLength(128)]
        public string LOCATION_NO { get; set; }

        [StringLength(128)]
        public string EXTEND1 { get; set; }

        [StringLength(128)]
        public string EXTEND2 { get; set; }

        [StringLength(128)]
        public string EXTEND3 { get; set; }

        [DecimalPrecision(10, 5)]
        public decimal? QTY_CONTAINER { get; set; }

        [DecimalPrecision(10, 5)]
        public decimal? QTYSTAT_CONTAINER { get; set; }
    }
}
