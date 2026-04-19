namespace Enfon.EntityDataModel
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    

    public partial class EFWCS_LAYOUT_DEFINE
    {
        [Key]
        [Column(Order = 0)]
        [StringLength(32)]
        public string WAREHOUSE_ID { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(32)]
        public string LAYOUT_ID { get; set; }

        [Required]
        [StringLength(32)]
        public string CONTROLLER_ID { get; set; }

        [Required]
        [StringLength(32)]
        public string FUNCTION_TYPE { get; set; }

        [Required]
        [StringLength(2)]
        public string ISVALID { get; set; }

        [StringLength(32)]
        public string RESUME { get; set; }

        [StringLength(32)]
        public string EXTEQUIP { get; set; }
    }
}
