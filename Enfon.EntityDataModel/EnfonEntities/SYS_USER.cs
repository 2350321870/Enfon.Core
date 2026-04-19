namespace Enfon.EntityDataModel
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    

    public partial class SYS_USER
    {
        [Key]
        [StringLength(32)]
        public string USERNO { get; set; }

        [StringLength(32)]
        public string ORGNO { get; set; }

        [Required]
        [StringLength(64)]
        public string NAME { get; set; }

        [Required]
        [StringLength(32)]
        public string LOGONID { get; set; }

        [Required]
        [StringLength(64)]
        public string PASSWORD { get; set; }

        public DateTime? VALIDDATE { get; set; }

        [Required]
        [StringLength(2)]
        public string ISVALID { get; set; }

        [StringLength(2)]
        public string ONLINEFLAG { get; set; }
    }
}
