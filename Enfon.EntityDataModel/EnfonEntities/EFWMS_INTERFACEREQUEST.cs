namespace Enfon.EntityDataModel
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    

    public partial class EFWMS_INTERFACEREQUEST
    {
        [Key]
        [Column(Order = 0)]
        [StringLength(32)]
        public string REQUESTNUM { get; set; }

        [Key]
        [Column(Order = 1)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int LINENUM { get; set; }

        [Required]
        [StringLength(32)]
        public string WAREHOUSE_ID { get; set; }

        [Required]
        [StringLength(32)]
        public string REQUES_TTYPE { get; set; }

        [Required]
        [StringLength(32)]
        public string SENDER { get; set; }

        [Required]
        [StringLength(32)]
        public string RECEIVER { get; set; }

        [Required]
        [StringLength(32)]
        public string STATUS { get; set; }

        public int PRIORITY { get; set; }

        [Required]
        [StringLength(2)]
        public string AUTOFLAG { get; set; }

        public int? RESPONSE_COUNT { get; set; }

        public DateTime? DATE_RESPONSESTART { get; set; }

        public DateTime? DATE_RESPONSEFINISH { get; set; }

        [StringLength(256)]
        public string RESPONSE_MESSAGE { get; set; }

        [Required]
        [StringLength(64)]
        public string INTERFACE_CODE { get; set; }

        [Required]
        [StringLength(128)]
        public string INTERFACE_NAME { get; set; }

        [Column(TypeName = "text")]
        public string INTERFACE_PARAMVALUE { get; set; }

        [StringLength(32)]
        public string CREATER_ID { get; set; }

        [StringLength(32)]
        public string CREATER_NAME { get; set; }

        public DateTime DATE_CREATER { get; set; }
    }
}
