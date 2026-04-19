namespace Enfon.EntityDataModel
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    

    public partial class SYS_FUNTREE
    {
        [Key]
        [StringLength(32)]
        public string FUNC_ID { get; set; }

        [StringLength(128)]
        public string FUNCNO { get; set; }

        [Required]
        [StringLength(64)]
        public string NAME { get; set; }

        [Required]
        [StringLength(32)]
        public string NODETYPE { get; set; }

        [Column(TypeName = "date")]
        public DateTime? RELEASEDATE { get; set; }

        [StringLength(128)]
        public string FUNCIDEFINE { get; set; }

        public int SORTNO { get; set; }

        [Required]
        [StringLength(10)]
        public string ISVISIBLE { get; set; }

        [StringLength(32)]
        public string SUB_SYSTEM { get; set; }

        [StringLength(64)]
        public string OPERATIONS { get; set; }

        [StringLength(256)]
        public string LINK_IMAGE { get; set; }
    }
}
