namespace Enfon.EntityDataModel
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    //using System.Data.Entity.Spatial;

    public partial class EFWCS_EQUIPSCHEDULER
    {
        [Key]
        [Column(Order = 0)]
        [StringLength(32)]
        public string EQUIP_ID { get; set; }

        [Key]
        [Column(Order = 1)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int LINE_NUMBER { get; set; }

        [Required]
        [StringLength(64)]
        public string EQUIP_NAME { get; set; }

        [Required]
        [StringLength(32)]
        public string WAREHOUSE_ID { get; set; }

        [StringLength(32)]
        public string LAYOUT_ID { get; set; }

        [Required]
        [StringLength(32)]
        public string CONTROLLER_ID { get; set; }

        [Required]
        [StringLength(32)]
        public string CONTROLLER_TYPE { get; set; }

        [Required]
        [StringLength(32)]
        public string EQUIP_TYPE { get; set; }

        [Required]
        [StringLength(32)]
        public string STATUS { get; set; }

        [Required]
        [StringLength(32)]
        public string LOCATION_TYPE { get; set; }

        [StringLength(32)]
        public string RAIL_RANGE { get; set; }

        public int? LAYER_ID { get; set; }

        public int? CENTER_ROW { get; set; }

        public int? START_ROW { get; set; }

        public int? END_ROW { get; set; }

        [StringLength(32)]
        public string RAIL_NO { get; set; }

        [StringLength(128)]
        public string LOCCTRL_ID { get; set; }

        public int? PRIORITY { get; set; }

        [StringLength(256)]
        public string REMARK { get; set; }

        [StringLength(128)]
        public string EXTEND1 { get; set; }

        [StringLength(128)]
        public string EXTEND2 { get; set; }

        [StringLength(128)]
        public string EXTEND3 { get; set; }
    }
}
