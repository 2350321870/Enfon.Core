namespace Enfon.EntityDataModel
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    

    public partial class SYS_PARAM_CLASS
    {
        [Key]
        [StringLength(32)]
        public string SYS_ID { get; set; }

        [Required]
        [StringLength(32)]
        public string PARAM_CLASS { get; set; }

        [Required]
        [StringLength(32)]
        public string CLASS_NAME { get; set; }

        [StringLength(8)]
        public string USESTATE { get; set; }
    }
}
