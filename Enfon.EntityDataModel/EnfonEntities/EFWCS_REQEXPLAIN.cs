namespace Enfon.EntityDataModel
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    

    public partial class EFWCS_REQEXPLAIN
    {
        [Key]
        [StringLength(64)]
        public string REQUEST_ID { get; set; }

        [StringLength(32)]
        public string REQUEST_NAME { get; set; }

        [StringLength(32)]
        public string REQUEST_GROUP { get; set; }
    }
}
