namespace Enfon.EntityDataModel
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    

    public partial class EFWMS_MATERIALBARCODE
    {
        [Key]
        [StringLength(32)]
        public string BARCODE_ID { get; set; }

        public int SORT { get; set; }

        [Required]
        [StringLength(128)]
        public string BARCODE { get; set; }

        [DecimalPrecision(10,5)]
        public decimal? WEIGHT { get; set; }

        [Required]
        [StringLength(32)]
        public string WAREHOUSE_ID { get; set; }

        [StringLength(32)]
        public string CONTAINER_ID { get; set; }

        [StringLength(32)]
        public string CONTAINER_NO { get; set; }

        [StringLength(32)]
        public string CONTAINER_TYPE { get; set; }

        [StringLength(32)]
        public string MATERIAL_ID { get; set; }

        [StringLength(32)]
        public string MATERIAL_CODE { get; set; }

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
        public decimal? QTY_STOCK { get; set; }

        [DecimalPrecision(10, 5)]
        public decimal? QTYSTAT_STOCK { get; set; }

        [StringLength(32)]
        public string UNIT_ID { get; set; }

        [StringLength(32)]
        public string STATISTIC_UNIT { get; set; }

        [Required]
        [StringLength(32)]
        public string QULITY_FLAG { get; set; }

        [Required]
        [StringLength(30)]
        public string BUSSINESS_ID { get; set; }

        [Required]
        [StringLength(30)]
        public string SOURCE { get; set; }

        [StringLength(30)]
        public string DESTINATION { get; set; }

        [Required]
        [StringLength(8)]
        public string STATUS { get; set; }

        public DateTime DATE_CREATE { get; set; }

        [StringLength(32)]
        public string CREATER_ID { get; set; }

        [StringLength(32)]
        public string CREATER_NAME { get; set; }

        public DateTime? DATE_AFFIRM { get; set; }

        [StringLength(32)]
        public string AFFIRM_ID { get; set; }

        [StringLength(32)]
        public string AFFIRM_NAME { get; set; }

        public DateTime? DATE_CHANGED { get; set; }

        [StringLength(32)]
        public string CHANGED_ID { get; set; }

        [StringLength(32)]
        public string CHANGED_NAME { get; set; }

        [StringLength(128)]
        public string EXTEND_ID { get; set; }

        [StringLength(256)]
        public string REMARK { get; set; }

        [StringLength(128)]
        public string EXTEND1 { get; set; }

        [StringLength(128)]
        public string EXTEND2 { get; set; }

        [StringLength(128)]
        public string EXTEND3 { get; set; }

        [StringLength(128)]
        public string EXTEND4 { get; set; }

        [StringLength(128)]
        public string EXTEND5 { get; set; }

        [StringLength(256)]
        public string EXTEND6 { get; set; }
    }
}
