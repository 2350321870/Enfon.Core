namespace Enfon.EntityDataModel
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
  

    public partial class EFWCS_EQUIPLOG
    {
        [Key]
        [StringLength(32)]
        public string LOG_ID { get; set; }

        [Required]
        [StringLength(32)]
        public string LOG_TYPE { get; set; }

        public DateTime DATE_START { get; set; }

        public DateTime? DATE_END { get; set; }

        [Column(TypeName = "text")]
        [Required]
        public string LOGINFO { get; set; }

        [Required]
        [StringLength(32)]
        public string EQUIP_ID { get; set; }

        [Required]
        [StringLength(64)]
        public string EQUIP_NAME { get; set; }

        [Required]
        [StringLength(32)]
        public string EQUIP_TYPE { get; set; }

        [Required]
        [StringLength(32)]
        public string WAREHOUSE_ID { get; set; }

        [Required]
        [StringLength(32)]
        public string LAYOUT_ID { get; set; }

        [Required]
        [StringLength(32)]
        public string CONTROLLER_ID { get; set; }

        [StringLength(32)]
        public string CONTROLLER_TYPE { get; set; }

        [StringLength(32)]
        public string RAIL_NO { get; set; }

        [StringLength(128)]
        public string LOCATION_NO { get; set; }

        [StringLength(32)]
        public string OPERATOR_ID { get; set; }

        [StringLength(64)]
        public string OPERATOR_NAME { get; set; }

        public DateTime? DATE_OPERATOR { get; set; }

        [Column(TypeName = "text")]
        public string OPERATORINFO { get; set; }

        [StringLength(128)]
        public string EXTEND1 { get; set; }

        [StringLength(128)]
        public string EXTEND2 { get; set; }

        [StringLength(128)]
        public string EXTEND3 { get; set; }

        [StringLength(128)]
        public string EXTEND4 { get; set; }

        [StringLength(128)]
        public string EXTEND5 { get; set; }

        [StringLength(128)]
        public string EXTEND6 { get; set; }
    }
}
