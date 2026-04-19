namespace Enfon.EntityDataModel
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    

    public partial class SYS_ORG
    {
        [Key]
        [StringLength(32)]
        public string ORGNO { get; set; }

        [StringLength(32)]
        public string ORGCODE { get; set; }

        [Required]
        [StringLength(64)]
        public string ORGNAME { get; set; }

        [StringLength(64)]
        public string ORGRESUME { get; set; }

        [StringLength(32)]
        public string PARENTNO { get; set; }
    }
}
