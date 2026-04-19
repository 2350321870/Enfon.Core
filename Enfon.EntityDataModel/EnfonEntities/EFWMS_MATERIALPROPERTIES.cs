namespace Enfon.EntityDataModel
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    

    public partial class EFWMS_MATERIALPROPERTIES
    {
        [Key]
        [Column(Order = 0)]
        [StringLength(32)]
        public string MATERIAL_ID { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(32)]
        public string WAREHOUSE_ID { get; set; }

        [Key]
        [Column(Order = 2)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int LINE_NUMBER { get; set; }

        [Required]
        [StringLength(32)]
        public string PROPERTIES_TYPE { get; set; }

        [Required]
        [StringLength(256)]
        public string PROPERTIES { get; set; }

        [StringLength(256)]
        public string PROPERTIES1 { get; set; }

        [Column(TypeName = "numeric")]
        [DecimalPrecision(18, 5)]
        public decimal? PROPERTIES2 { get; set; }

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
        public string EXTEND1 { get; set; }

        [StringLength(128)]
        public string EXTEND2 { get; set; }

        [StringLength(128)]
        public string EXTEND3 { get; set; }
    }
}
