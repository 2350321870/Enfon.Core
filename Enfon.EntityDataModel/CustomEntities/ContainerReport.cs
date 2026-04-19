using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Enfon.EntityDataModel.CustomEntity
{
    public class ContainerReport
    {

        public string WAREHOUSE_ID { get; set; }        //仓库
        public string MATERIAL_ID { get; set; } //物料ID
        public string MATERIAL_CODE { get; set; }   //物料代码
        public string MATERIAL_NAME { get; set; }       //物料名称
        public string SPECIFICATION { get; set; }   //规格
        public string MODEL { get; set; }   //型号
        public string CHART { get; set; }       //图号
        public string SUPPLIER_ID { get; set; } //供应商
        public string BATCH_NO { get; set; } //批次
        public string UNIT_ID { get; set; } //单位
        public string STATISTIC_UNIT { get; set; }      //统计单位

        //统计(SUM)字段
        public decimal? QTY_STOCK { get; set; }     // 物料数量
        public decimal? QTYSTAT_STOCK { get; set; }    //物料统计数量


        public decimal? QTY_USEBLE { get; set; }
        public decimal? QTYSTAT_USEBLE { get; set; }
        public decimal? QTY_NOTUSE { get; set; }
        public decimal? QTYSTAT_NOTUSE { get; set; }

        public decimal? QTY_PROHIBIT { get; set; }        //禁用数量
        public decimal? QTYSTAT_PROHIBIT { get; set; }        //禁用统计数量
        public decimal? QTY_CHOOSE { get; set; }      //拣选数量
        public decimal? QTYSTAT_CHOOSE { get; set; }	//拣选统计数量



    }
}
