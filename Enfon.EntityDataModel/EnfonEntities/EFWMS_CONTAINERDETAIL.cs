using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


namespace Enfon.EntityDataModel
{

    public partial class EFWMS_CONTAINERDETAIL
    {
        [Key]
        [Column(Order = 0)]
        [StringLength(32)]
        public string CONTAINER_ID { get; set; }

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

        [StringLength(256)]
        public string SPECIFICATION { get; set; }

        [StringLength(256)]
        public string MODEL { get; set; }

        [StringLength(256)]
        public string CHART { get; set; }

        [StringLength(32)]
        public string SUPPLIER_ID { get; set; }

        [StringLength(128)]
        
        public string BATCH_NO { get; set; }

        [DecimalPrecision(10, 5)]
        public decimal QTY_STOCK { get; set; }

        [DecimalPrecision(10, 5)]
        public decimal QTYSTAT_STOCK { get; set; }

        [DecimalPrecision(10, 5)]
        public decimal? QTY_PROHIBIT { get; set; }

        [DecimalPrecision(10, 5)]
        public decimal? QTYSTAT_PROHIBIT { get; set; }

        [DecimalPrecision(10, 5)]
        public decimal? QTY_CHOOSE { get; set; }

        [DecimalPrecision(10, 5)]
        public decimal? QTYSTAT_CHOOSE { get; set; }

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


        [DecimalPrecision(10, 5)]
        public decimal? EXTEND2 { get; set; }

        [StringLength(128)]
        public string EXTEND3 { get; set; }

        [StringLength(128)]
        public string EXTEND4 { get; set; }

        [StringLength(256)]
        public string EXTEND5 { get; set; }

        [StringLength(32)]
        public string HAVEJOB { get; set; }

        
        public DateTime DATE_CREATE { get; set; }
    }
}
