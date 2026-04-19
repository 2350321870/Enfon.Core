namespace Enfon.EntityDataModel
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;


    public partial class EFWCS_EQPSTATEDEF
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int LINENUM { get; set; }

        [StringLength(32)]
        public string CTRLTYPE { get; set; }

        public int? BITINDEX { get; set; }

        [StringLength(64)]
        public string EXPLAIN { get; set; }

        [StringLength(32)]
        public string CLASSIFY { get; set; }

        [StringLength(16)]
        public string PARAM { get; set; }
    }
}
