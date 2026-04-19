using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Enfon.Common
{
    public class MaterApiInfo
    {
        /// <summary>
        /// 主体
        /// </summary>
        public string entity_id { get; set; }

        /// <summary>
        /// 仓库
        /// </summary>
        public string warehouse_code { get; set; }

        /// <summary>
        /// 仓库id
        /// </summary>
        public string warehouse_id { get; set; }

        /// <summary>
        /// 箱子
        /// </summary>
        public string lpn_code { get; set; }

        /// <summary>
        /// 物料备注
        /// </summary>
        public string item_remark { get; set; }

        /// <summary>
        /// 物料id
        /// </summary>
        public string item_id { get; set; }

        /// <summary>
        /// 物料编码
        /// </summary>
        public string item_code { get; set; }

        /// <summary>
        /// 物料版本
        /// </summary>
        public string revision { get; set; }

        /// <summary>
        /// 库存数量
        /// </summary>
        public string inv_quantity { get; set; }

        /// <summary>
        /// 单位
        /// </summary>
        public string unit { get; set; }

        /// <summary>
        ///批次 
        /// </summary>
        public string lot_number { get; set; }

        /// <summary>
        /// 入库时间
        /// </summary>
        public string inbound_date { get; set; }

        /// <summary>
        /// 生产时间
        /// </summary>
        public string produce_date { get; set; }

        /// <summary>
        /// 供应商code
        /// </summary>
        public string supplier_code { get; set;}

        /// <summary>
        /// 供应商名称
        /// </summary>
        public string vendor_name { get; set; }

        /// <summary>
        /// 开箱标识
        /// </summary>
        public string open_flag { get; set; }

        /// <summary>
        /// 锁定标识
        /// </summary>
        public string locked_flag { get; set; }

        /// <summary>
        /// 保税标识
        /// </summary>
        public string bonded_flag { get; set; }

        /// <summary>
        /// 栈板
        /// </summary>
        public string board_code { get; set; }

        /// <summary>
        /// 发货批次
        /// </summary>
        public string ship_batch { get; set; }

        /// <summary>
        /// 原始dc
        /// </summary>
        public string orginal_dc_code { get; set; }

        /// <summary>
        /// 厂商品牌
        /// </summary>
        public string plant_brand { get; set; }

        /// <summary>
        /// 厂商型号
        /// </summary>
        public string plant_model { get; set; }

        /// <summary>
        /// 源场地
        /// </summary>
        public string country_of_original { get; set; }
    }
}
