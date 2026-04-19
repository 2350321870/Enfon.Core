namespace Enfon.EntityDataModel
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    

    public partial class EFWCS_ROUTE
    {
        [Key]
        [Column(Order = 0)]
        [StringLength(32)]
        public string ROUTE_ID { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(32)]
        public string WAREHOUSE_ID { get; set; }

        [Required]
        [StringLength(32)]
        public string SOURCE { get; set; }

        [Required]
        [StringLength(32)]
        public string DESTINATION { get; set; }

        [StringLength(32)]
        public string BUSINESS_ID { get; set; }

        [Required]
        [StringLength(2)]
        public string ISVALID { get; set; }
    }
}
