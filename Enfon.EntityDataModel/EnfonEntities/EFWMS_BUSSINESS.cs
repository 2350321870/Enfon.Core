namespace Enfon.EntityDataModel
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    

    public partial class EFWMS_BUSSINESS
    {
        [Key]
        [Column(Order = 0)]
        [StringLength(32)]
        public string BUSSINESS_ID { get; set; }

        [Key]
        [Column(Order = 1)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int LINE_NUMBER { get; set; }

        [Required]
        [StringLength(32)]
        public string WAREHOUSE_ID { get; set; }

        [Required]
        [StringLength(128)]
        public string BUSSINESS_NAME { get; set; }

        [Required]
        [StringLength(2)]
        public string AUTOFLAG { get; set; }

        [Required]
        [StringLength(32)]
        public string INOUT_FLAG { get; set; }

        [StringLength(2)]
        public string IFCREATEJOB { get; set; }

        [StringLength(2)]
        public string IFCREATETRANS { get; set; }

        [StringLength(2)]
        public string IFCREATECONTAINER { get; set; }

        [StringLength(32)]
        public string RBUSSINESS_ID { get; set; }

        public int? RLINE_NUMBER { get; set; }

        public int PRIORITY { get; set; }

        [Required]
        [StringLength(32)]
        public string STATUS { get; set; }

        [StringLength(256)]
        public string REMARK { get; set; }

        [StringLength(128)]
        public string EXTEND1 { get; set; }

        [StringLength(128)]
        public string EXTEND2 { get; set; }

        [StringLength(128)]
        public string EXTEND3 { get; set; }
    }
}
