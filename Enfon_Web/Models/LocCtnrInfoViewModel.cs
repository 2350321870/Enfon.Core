using System;
using System.Collections.Generic;

namespace Enfon_Web.Models
{
    public class LocCtnrInfoViewModel
    {
        public string ContainerNo { get; set; }
        public string ContainerId { get; set; }
        public string MaterialId { get; set; }
        public string MaterialCode { get; set; }
        public string MaterialName { get; set; }
        public string BatchNo { get; set; }
        public decimal QtyStock { get; set; }
        public string LocationNo { get; set; }
        public string LocationId { get; set; }
        public DateTime? DateIn { get; set; }
        public string LocationName { get; set; }
        public string RAIL_NO { get; set; }
        public int? LIE_ID { get; set; }
    }

    public class EmptyLocationViewModel
    {
        public string LocationId { get; set; }
        public string LocationNo { get; set; }
        public string LocationName { get; set; }
        public string RAIL_NO { get; set; }
        public int? LIE_ID { get; set; }
        public int? ROW_ID { get; set; }
        public int? LAYER_ID { get; set; }
    }
}
