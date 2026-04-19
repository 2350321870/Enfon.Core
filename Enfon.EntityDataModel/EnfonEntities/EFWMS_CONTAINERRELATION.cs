namespace Enfon.EntityDataModel
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    

    public partial class EFWMS_CONTAINERRELATION
    {
        [Key]
        [Column(Order = 0)]
        [StringLength(32)]
        public string CONTAINER_RID { get; set; }

        [Key]
        [Column(Order = 1)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int RLINE_NUMBER { get; set; }

        public DateTime DATE_RECORD { get; set; }

        [StringLength(32)]
        public string TRANS_ID { get; set; }

        [StringLength(32)]
        public string TRANS_NO { get; set; }

        [StringLength(32)]
        public string TRANS_TYPE { get; set; }

        [Required]
        [StringLength(32)]
        public string INOUT_FLAG { get; set; }

        [StringLength(32)]
        public string DEPT_ID { get; set; }

        [Required]
        [StringLength(32)]
        public string WAREHOUSE_ID { get; set; }

        [Required]
        [StringLength(32)]
        public string CONTAINER_ID { get; set; }

        [Required]
        [StringLength(32)]
        public string CONTAINER_NO { get; set; }

        [StringLength(32)]
        public string PARENT_ID { get; set; }

        [StringLength(128)]
        public string RELATE_NO { get; set; }

        [Required]
        [StringLength(32)]
        public string CONTAINER_TYPE { get; set; }

        [Required]
        [StringLength(32)]
        public string SOURCE_ID { get; set; }

        [Required]
        [StringLength(128)]
        public string SOURCE_NO { get; set; }

        [Required]
        [StringLength(32)]
        public string DESTINATION_ID { get; set; }

        [Required]
        [StringLength(128)]
        public string DESTINATION_NO { get; set; }

        public DateTime DATE_CREATE { get; set; }

        [Required]
        [StringLength(8)]
        public string IFFULL { get; set; }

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

        [Required]
        [StringLength(32)]
        public string QULITY_FLAG { get; set; }

        public int TASKGROUPNUM { get; set; }

        public int TASKNUM { get; set; }

        public DateTime BEGIN_TIME { get; set; }

        public DateTime? END_TIME { get; set; }

        [StringLength(30)]
        public string BUSSINESS_ID { get; set; }

        [Required]
        [StringLength(30)]
        public string SOURCE { get; set; }

        [Required]
        [StringLength(30)]
        public string DESTINATION { get; set; }

        [StringLength(256)]
        public string REMARK { get; set; }
    }
}
