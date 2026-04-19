using System;
using System.Collections.Generic;
using System.Text;

namespace Enfon.Wms.Bussiness.Helper.Models
{
    /// <summary>
    /// 定义容器和物料加载关系。
    /// </summary>
    public class CintainerMaterModel
    {
        //容器Id。
        public string ContainerId { get; set; }

        //容器编码。
        public string ContainerNo { get; set; }

        //Lpn。
        public string ContainerLpn { get; set; }

        //物料Id
        public string MaterialId { get; set; }

        //物料编码。
        public string MaterialCode { get; set; }
    }
}
