namespace Enfon.EntityDataModel
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    

    public partial class EFWCS_REQUEST_EXTRA
    {
        [Key]
        [Column(Order = 0)]
        [StringLength(32)]
        public string REQUESTNUM { get; set; }

        [Key]
        [Column(Order = 1)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int LINENUM { get; set; }

        [StringLength(32)]
        public string PARAM_CODE { get; set; }

        [StringLength(2000)]
        public string PARAM_VALUE { get; set; }
    }
}
