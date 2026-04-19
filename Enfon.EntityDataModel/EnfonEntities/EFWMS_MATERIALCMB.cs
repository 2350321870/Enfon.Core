namespace Enfon.EntityDataModel
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    

    public partial class EFWMS_MATERIALCMB
    {
        [Key]
        [Column(Order = 0)]
        [StringLength(32)]
        public string PMATERIAL_ID { get; set; }

        [Key]
        [Column(Order = 1)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int LINENUM { get; set; }

        [StringLength(32)]
        public string PMATERIAL_CODE { get; set; }

        [Required]
        [StringLength(64)]
        public string PMATERIAL_NAME { get; set; }


        [DecimalPrecision(10, 5)]
        public decimal? PRODUCT_QTY { get; set; }

        [StringLength(16)]
        public string PMATERIAL_UNIT { get; set; }

        [Required]
        [StringLength(32)]
        public string CMATERIAL_ID { get; set; }

        [StringLength(32)]
        public string CMATERIAL_CODE { get; set; }

        [Required]
        [StringLength(64)]
        public string CMATERIAL_NAME { get; set; }

        [DecimalPrecision(10, 5)]
        public decimal? CMATERIAL_QTY { get; set; }

        [StringLength(16)]
        public string CMATERIAL_UNIT { get; set; }

        [DecimalPrecision(10, 5)]
        public decimal? RATEQTY { get; set; }

        [StringLength(32)]
        public string CMBTYPE { get; set; }

        [StringLength(64)]
        public string EXTEND1 { get; set; }

        [StringLength(64)]
        public string EXTEND2 { get; set; }

        [StringLength(64)]
        public string EXTEND3 { get; set; }

        [StringLength(64)]
        public string EXTEND4 { get; set; }

        [StringLength(64)]
        public string EXTEND5 { get; set; }

        [StringLength(64)]
        public string EXTEND6 { get; set; }

        [StringLength(256)]
        public string REMARK { get; set; }
    }
}
