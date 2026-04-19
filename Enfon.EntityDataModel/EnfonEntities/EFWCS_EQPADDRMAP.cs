namespace Enfon.EntityDataModel
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
   

    public partial class EFWCS_EQPADDRMAP
    {
        [Key]
        [Column(Order = 0)]
        [StringLength(32)]
        public string WAREHOUSE_ID { get; set; }

        [Key]
        [Column(Order = 1)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int LINENUM { get; set; }

        [StringLength(32)]
        public string CONTROLLER_ID { get; set; }

        [StringLength(32)]
        public string SYSPARAM { get; set; }

        [StringLength(128)]
        public string SYSPARAMNAME { get; set; }

        [StringLength(32)]
        public string GROUPNUM { get; set; }

        public int? SORTNUM { get; set; }

        public int? BEGIN_EQPID { get; set; }

        public int? END_EQPID { get; set; }

        [Required]
        [StringLength(128)]
        public string DBNUM { get; set; }

        public int? BEGINADDR { get; set; }

        public int? BYTECOUNT { get; set; }

        [StringLength(10)]
        public string ISVALID { get; set; }
    }
}
