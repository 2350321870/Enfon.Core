namespace Enfon.EntityDataModel
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    

    public partial class SYS_USERFAVORITE
    {
        [Key]
        [Column(Order = 0)]
        [StringLength(32)]
        public string USERNO { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(64)]
        public string FUNCNAME { get; set; }

        [Required]
        [StringLength(128)]
        public string FUNCIDEFINE { get; set; }
    }
}
