namespace Enfon.EntityDataModel
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
   
    public partial class EFWCS_JOBDETAIL
    {
        [Key]
        [StringLength(32)]
        public string JOBNAME { get; set; }

        [Required]
        [StringLength(128)]
        public string CLASSNAME { get; set; }

        [Required]
        [StringLength(32)]
        public string CRON { get; set; }

        [Required]
        [StringLength(2)]
        public string ISVALID { get; set; }

        [Required]
        [StringLength(32)]
        public string JOBGROUP { get; set; }

        [StringLength(32)]
        public string JOBTYPE { get; set; }
    }
}
