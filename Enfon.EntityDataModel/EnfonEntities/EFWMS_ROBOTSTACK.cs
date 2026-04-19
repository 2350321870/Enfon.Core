namespace Enfon.EntityDataModel
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    

    public partial class EFWMS_ROBOTSTACK
    {
        [Key]
        [Column(Order = 0)]
        public string LOCATION_NO { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(32)]
        public string WAREHOUSE_ID { get; set; }

        [Key]
        [Column(Order = 2)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int LINENUM { get; set; }

        [StringLength(32)]
        public string MATERIAL_ID { get; set; }

        [StringLength(512)]
        public string MATERIAL_NAME { get; set; }

        [StringLength(32)]
        public string BARCODE { get; set; }

        [StringLength(32)]
        public string STACKTYPE { get; set; }

        [StringLength(32)]
        public string STACK_STATUS { get; set; }

        public DateTime? DATE_CREATE { get; set; }

        public DateTime? DATE_START { get; set; }

        public DateTime? DATE_FINISH { get; set; }

        [StringLength(256)]
        public string REMARK { get; set; }

        [StringLength(128)]
        public string EXTEND1 { get; set; }

        [StringLength(128)]
        public string EXTEND2 { get; set; }

        public int? FULLQTY { get; set; }

        [StringLength(32)]
        public string PLAN_ID { get; set; }
    }
}
