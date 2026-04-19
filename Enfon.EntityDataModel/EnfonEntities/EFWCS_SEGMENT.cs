namespace Enfon.EntityDataModel
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    

    public partial class EFWCS_SEGMENT
    {
        [Key]
        [StringLength(32)]
        public string SEGMENT_ID { get; set; }

        [Required]
        [StringLength(32)]
        public string STRATEGY_TYPE { get; set; }

        [Required]
        [StringLength(32)]
        public string WAREHOUSE_ID { get; set; }

        [Required]
        [StringLength(32)]
        public string FROM_POINT { get; set; }

        [Required]
        [StringLength(32)]
        public string TO_POINT { get; set; }

        [Required]
        [StringLength(32)]
        public string CONTROLLER_ID { get; set; }

        public int CAPACITY { get; set; }

        [Required]
        [StringLength(2)]
        public string CLEAR_FLAG { get; set; }

        [Required]
        [StringLength(2)]
        public string WRITE_FLAG { get; set; }

        [Required]
        [StringLength(2)]
        public string ISVALID { get; set; }

        [StringLength(32)]
        public string PARAM { get; set; }

        [StringLength(32)]
        public string PARAM2 { get; set; }

        [StringLength(128)]
        public string EXTEND1 { get; set; }

        [StringLength(128)]
        public string EXTEND2 { get; set; }

        [StringLength(256)]
        public string EXTEND3 { get; set; }
    }
}
