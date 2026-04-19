namespace Enfon.EntityDataModel
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
 

    public partial class EFWCS_CONTROLLER
    {
        [Key]
        [Column(Order = 0)]
        [StringLength(32)]
        public string WAREHOUSE_ID { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(32)]
        public string CONTROLLER_ID { get; set; }

        [StringLength(32)]
        public string DESCRIPTION { get; set; }

        [StringLength(10)]
        public string ISVALID { get; set; }

        [StringLength(32)]
        public string INIT_PARAM { get; set; }

        [StringLength(100)]
        public string CLASS_NAME { get; set; }

        [StringLength(128)]
        public string COMMAND_POLICY { get; set; }

        [StringLength(32)]
        public string TYPE { get; set; }

        [StringLength(32)]
        public string EXCEPTION_MODE { get; set; }

        [StringLength(128)]
        public string REMARK { get; set; }

        [StringLength(32)]
        public string TYPE_NAME { get; set; }
    }
}
