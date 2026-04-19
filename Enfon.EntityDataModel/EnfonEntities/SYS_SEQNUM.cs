namespace Enfon.EntityDataModel
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    
    public partial class SYS_SEQNUM
    {
        [Key]
        [StringLength(32)]
        public string SEQTYPE { get; set; }

        public int CURRNUM { get; set; }

        public int ADDNUM { get; set; }

        public int MINNUM { get; set; }

        public int MAXNUM { get; set; }

        [StringLength(2)]
        public string STARTCHAR { get; set; }

        [Required]
        [StringLength(2)]
        public string HASDATE { get; set; }

        [StringLength(128)]
        public string REMARK { get; set; }
    }
}
