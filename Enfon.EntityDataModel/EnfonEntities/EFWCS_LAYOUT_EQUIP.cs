namespace Enfon.EntityDataModel
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    

    public partial class EFWCS_LAYOUT_EQUIP
    {
        [Key]
        [Column(Order = 0)]
        [StringLength(32)]
        public string WAREHOUSE_ID { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(32)]
        public string LAYOUT_ID { get; set; }

        [Key]
        [Column(Order = 2)]
        [StringLength(32)]
        public string CONTROLLER_ID { get; set; }

        [Required]
        [StringLength(32)]
        public string EQUIP_ID { get; set; }
    }
}
