namespace Enfon.EntityDataModel
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    

    public partial class SYS_ROLEFUN
    {
        [Key]
        [Column(Order = 0)]
        [StringLength(32)]
        public string ROLE_ID { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(32)]
        public string FUNC_ID { get; set; }

        [StringLength(32)]
        public string SYS_NAME { get; set; }

        [StringLength(512)]
        public string OPERATIONS { get; set; }

        /// <summary>
        /// 权限合值
        /// </summary>
        public int OperationCount { get; set; } = 0;
    }


}
