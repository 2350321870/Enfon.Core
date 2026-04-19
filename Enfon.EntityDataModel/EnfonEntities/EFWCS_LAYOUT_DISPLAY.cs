namespace Enfon.EntityDataModel
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    
    public partial class EFWCS_LAYOUT_DISPLAY
    {
        [Key]
        [Column(Order = 0)]
        [StringLength(32)]
        public string WAREHOUSE_ID { get; set; }

        [StringLength(32)]
        public string FLOOR { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(32)]
        public string LAYOUT_ID { get; set; }

        public int? HEIGHT { get; set; }

        public int? WIDTH { get; set; }

        public int? X_AXIS { get; set; }

        public int? Y_AXIS { get; set; }

        [StringLength(32)]
        public string DISPLAYNAME { get; set; }

        [StringLength(32)]
        public string EQUIP_TYPE { get; set; }

        [StringLength(32)]
        public string DIRECT { get; set; }

        [StringLength(128)]
        public string PICPATH { get; set; }

        [StringLength(2)]
        public string IFVISIBLE { get; set; }

        [StringLength(32)]
        public string DISPLAYID { get; set; }

        [StringLength(32)]
        public string CONTROLLER_ID { get; set; }
    }
}
