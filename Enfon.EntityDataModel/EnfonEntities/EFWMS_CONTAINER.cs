using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Enfon.EntityDataModel
{
    public partial class EFWMS_CONTAINER
    {
        [Key]
        [StringLength(32)]
        public string CONTAINER_ID { get; set; }

        [StringLength(32)]
        public string CONTAINER_NO { get; set; }

        [StringLength(32)]
        public string PARENT_ID { get; set; }

        [StringLength(128)]
        public string RELATE_NO { get; set; }

        [Required]
        [StringLength(32)]
        public string CONTAINER_TYPE { get; set; }

        [Required]
        [StringLength(32)]
        public string LOCATION_ID { get; set; }

        [Required]
        [StringLength(128)]
        public string LOCATION_NO { get; set; }

        [Required]
        [StringLength(32)]
        public string SOURCE_ID { get; set; }

        [Required]
        [StringLength(128)]
        public string SOURCE_NO { get; set; }

        [Required]
        [StringLength(32)]
        public string DESTINATION_ID { get; set; }

        [Required]
        [StringLength(128)]
        public string DESTINATION_NO { get; set; }

        [Required]
        [StringLength(32)]
        public string HAVEJOB { get; set; }

        public DateTime DATE_CREATE { get; set; }

        public DateTime? DATE_START { get; set; }

        public DateTime? DATE_FINISH { get; set; }

        public DateTime? DATE_OUT { get; set; }

        public DateTime? DATE_IN { get; set; }

        public int? PRIORITY { get; set; }

        [Required]
        [StringLength(8)]
        public string IFFULL { get; set; }

        [StringLength(256)]
        public string REMARK { get; set; }

        [Required]
        [StringLength(8)]
        public string STATUS { get; set; }

        [StringLength(32)]
        public string DEPT_ID { get; set; }

        [Required]
        [StringLength(32)]
        public string WAREHOUSE_ID { get; set; }

        [Required]
        [StringLength(32)]
        public string CREATER_ID { get; set; }

        [Required]
        [StringLength(32)]
        public string CREATER_NAME { get; set; }

        public DateTime? DATE_CHANGED { get; set; }

        [StringLength(32)]
        public string CHANGED_ID { get; set; }

        [StringLength(32)]
        public string CHANGED_NAME { get; set; }

        [StringLength(256)]
        public string CHANGED_CAUSE { get; set; }

        [Required]
        public int SORT { get; set; }

        [StringLength(128)]
        public string EXTEND2 { get; set; }

        [StringLength(128)]
        public string EXTEND3 { get; set; }

        [StringLength(256)]
        public string EXTEND4 { get; set; }

        [StringLength(256)]
        public string EXTEND5 { get; set; }

        [StringLength(256)]
        public string EXTEND6 { get; set; }
    }
}
