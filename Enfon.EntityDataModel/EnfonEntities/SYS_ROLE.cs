namespace Enfon.EntityDataModel
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    

    public partial class SYS_ROLE
    {
        [Key]
        [StringLength(32)]
        public string ROLE_ID { get; set; }

        [Required]
        [StringLength(64)]
        public string NAME { get; set; }

        [Required]
        [StringLength(1)]
        public string ISVALID { get; set; }

        [StringLength(128)]
        public string DESCRIBE { get; set; }

        [StringLength(32)]
        public string ROLE_NO { get; set; }
    }
}
