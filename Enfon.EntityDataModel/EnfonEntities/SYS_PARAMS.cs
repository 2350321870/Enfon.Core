namespace Enfon.EntityDataModel
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
   

    public partial class SYS_PARAMS
    {
        [Key]
        [StringLength(32)]
        public string SYS_PARAM_ID { get; set; }

        [Required]
        [StringLength(32)]
        public string SYS_ID { get; set; }

        [Required]
        [StringLength(32)]
        public string PARAM_CODE { get; set; }

        [StringLength(32)]
        public string PARAM_NAME { get; set; }

        [StringLength(32)]
        public string PARAM_VALUE { get; set; }

        [StringLength(1000)]
        public string PARAM_DESC { get; set; }

        [StringLength(32)]
        public string USESTATE { get; set; }
    }
}
