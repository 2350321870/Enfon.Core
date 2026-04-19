namespace Enfon.EntityDataModel
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    

    public partial class EFWCS_ROUTE_SEGMENT
    {
        [Key]
        [Column(Order = 0)]
        [StringLength(32)]
        public string ROUTE_ID { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(32)]
        public string WAREHOUSE_ID { get; set; }

        [Key]
        [Column(Order = 2)]
        [StringLength(32)]
        public string FROM_POINT { get; set; }

        [Key]
        [Column(Order = 3)]
        [StringLength(32)]
        public string TO_POINT { get; set; }

        [StringLength(64)]
        public string CHANGE_POINTS { get; set; }

        [StringLength(64)]
        public string ERRORABORT_POINTS { get; set; }
    }
}
