namespace Enfon.EntityDataModel
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    

    public partial class EFWCS_REQUEST
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long REQUESTNUM { get; set; }

        [Required]
        [StringLength(32)]
        public string WAREHOUSE_ID { get; set; }

        [Required]
        [StringLength(64)]
        public string REQUEST_TYPE { get; set; }

        [StringLength(32)]
        public string CONTROLLER_ID { get; set; }

        [StringLength(32)]
        public string RELATECTRLLER_ID { get; set; }

        [StringLength(32)]
        public string DIRECTION { get; set; }

        [StringLength(32)]
        public string REQUEST_POINT { get; set; }

        [StringLength(32)]
        public string COMMAND_TYPE { get; set; }

        public int TASKNUM { get; set; }

        [StringLength(32)]
        public string CONTAINER_NUM { get; set; }

        [StringLength(32)]
        public string CONTAINER_TYPE { get; set; }

        [StringLength(32)]
        public string FROM_POINT { get; set; }

        [StringLength(32)]
        public string TO_POINT { get; set; }

        [StringLength(2000)]
        public string PARAM { get; set; }

        [StringLength(32)]
        public string HASEXTRAPARAM { get; set; }

        public int? LOTSORTNUM { get; set; }

        public int? PRIORITY { get; set; }

        public DateTime REQUEST_TIME { get; set; }

        [StringLength(32)]
        public string RESPONDSTATE { get; set; }

        public DateTime? RESPOND_TIME { get; set; }

        [StringLength(256)]
        public string RESPONDMESSAGE { get; set; }

        [Required]
        [StringLength(32)]
        public string ENTERBY { get; set; }

        [StringLength(32)]
        public string RESPONDBY { get; set; }
    }
}
