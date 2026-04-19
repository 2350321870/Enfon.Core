namespace Enfon.EntityDataModel
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    
    public partial class SYS_USERROLE
    {
        [Key]
        [Column(Order = 0)]
        [StringLength(32)]
        public string ROLE_ID { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(32)]
        public string USER_ID { get; set; }
    }
}
