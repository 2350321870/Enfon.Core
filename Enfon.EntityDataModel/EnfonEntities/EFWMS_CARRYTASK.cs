namespace Enfon.EntityDataModel
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    
    public partial class EFWMS_CARRYTASK
    {
        [Key]
        [Column(Order = 0)]
        [StringLength(32)]
        public string WAREHOUSE_ID { get; set; }

        [Key]
        [Column(Order = 1)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int TASKNUM { get; set; }

        [Required]
        [StringLength(32)]
        public string BUSSINESS_ID { get; set; }

        [Required]
        [StringLength(32)]
        public string SOURCE { get; set; }

        [Required]
        [StringLength(32)]
        public string DESTINATION { get; set; }

        [StringLength(32)]
        public string BILL_NO { get; set; }

        [StringLength(32)]
        public string SEQ_IN_TRANS { get; set; }

        [Required]
        [StringLength(32)]
        public string DIRECTION { get; set; }

        public int PRIORITY { get; set; }

        [StringLength(32)]
        public string CONTAINER_SEQ { get; set; }

        [Required]
        [StringLength(32)]
        public string CONTAINER_NUM { get; set; }

        [Required]
        [StringLength(32)]
        public string CONTAINER_TYPE { get; set; }

        public DateTime? BEGIN_TIME { get; set; }

        public DateTime? END_TIME { get; set; }

        [StringLength(32)]
        public string ROUTE_ID { get; set; }

        [StringLength(32)]
        public string FROM_KEYPOINT { get; set; }

        [StringLength(32)]
        public string TO_KEYPOINT { get; set; }

        [StringLength(32)]
        public string CONTROLLER_ID { get; set; }

        [Required]
        [StringLength(32)]
        public string STATUS { get; set; }

        [StringLength(32)]
        public string EXTEND_INFO { get; set; }

        [StringLength(128)]
        public string REMARK { get; set; }

        public int TASKGROUPNUM { get; set; }

        public DateTime CREATE_TIME { get; set; }

        [StringLength(32)]
        public string WCSSOURCE { get; set; }

        [StringLength(32)]
        public string WCSDEST { get; set; }

        [StringLength(32)]
        public string FROM_WCSPOINT { get; set; }

        [StringLength(32)]
        public string TO_WCSPOINT { get; set; }

        [StringLength(32)]
        public string CREATE_USER { get; set; }

    }
}
