using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace Enfon.Common
{
    public class HuaweiBaseModel
    {
        [JsonProperty("reqCode")]
        public string ReqCode { get; set; }

        [JsonProperty("reqTime")]
        public string ReqTime { get; set; }

        [JsonProperty("warehouseId")]
        public string WarehouseId { get; set; }

        [JsonProperty("params")]
        public List<LPNArrive> Params { get; set; }
    }

    public class LPNArrive
    {
        [JsonProperty("reason")]
        public string Reason { get; set; }

        [JsonProperty("taskType")]
        public string TaskType { get; set; }

        [JsonProperty("executeStatus")]
        public string ExecuteStatus { get; set; }

        [JsonProperty("carrierNumber")]
        public string CarrierNumber { get; set; }


        [JsonProperty("location")]
        public string Location { get; set; }

        [JsonProperty("comment")]
        public string Comment { get; set; }

        [JsonProperty("taskNumber")]
        public string TaskNumber { get; set; }
    }

    public class HWResultBean
    {
        [JsonProperty("reqCode")]
        public string ReqCode { get; set; }

        [JsonProperty("resultCode")]
        public string ResultCode { get; set; }

        [JsonProperty("resultMsg")]
        public string ResultMsg { get; set; }

        [JsonProperty("data")]
        public List<string> Data { get; set; }
    }
}
