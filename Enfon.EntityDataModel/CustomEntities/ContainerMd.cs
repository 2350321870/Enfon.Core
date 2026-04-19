using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Enfon.EntityDataModel
{
    public class ContainerMd
    {

        public string CONTAINER_NO { get; set; }


        public string CONTAINER_TYPE { get; set; }

        public string LOCALTION_NO { get; set; }

        public string HAVEJOB { get; set; }


        public string STATUS { get; set; }

        public string MATRIAL_CODE { get; set; }

        public string MATRIAL_NAME { get; set; }
        public string SPECIFIATION { get; set; }
        public string BACH_NO { get; set; }
        public decimal? QTY_STOCK { get; set; }
        public decimal? QTYSTAT_STOCK { get; set; }
    }


}
