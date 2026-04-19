using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Enfon.EntityDataModel
{
    /// <summary>
    /// 移库 管理所需要的类
    /// </summary>
    public class TransferEntity
    {
        public EFWMS_LOCATION BeginLocation { get; set; }

        public List<EFWMS_LOCATION> AimsLocationList { get; set; }

        public EFWMS_CONTAINERDETAIL ContainerDetail { get; set; }

        public EFWMS_CONTAINER Container { get; set; }


        /// <summary>
        /// 各个存储道剩余空间容量    
        /// </summary>
        private static Dictionary<string, decimal> StockCount = new Dictionary<string, decimal>();



        private  Dictionary<string, decimal> materialStockCount = new Dictionary<string, decimal>();

        /// <summary>
        /// 标志位
        /// </summary>
        public int AimsLocationIndex { get; set; }

        //展现需要的字段
        public string BeginAdress { get; set; }
        public string AimsAdress { get; set; }
        public string MarterialInfo { get; set; }
        public string AimsAdressInfo { get; set; }
        public string AimsAdressName { get; set; }

        public bool IsCheck { get; set; }
        public TransferEntity()
        {
            BeginLocation = new EFWMS_LOCATION();
            AimsLocationList = new List<EFWMS_LOCATION>();
            ContainerDetail = new EFWMS_CONTAINERDETAIL();
            Container = new EFWMS_CONTAINER();
        }

        /// <summary>
        /// 初始化数据  调用此初始化之前  AimsLocationList 应该先被初始化
        /// </summary>
        public void InitDate()
        {

            ///初始化的时候 一起初始化dictionary
            foreach (EFWMS_LOCATION item in AimsLocationList)
            {
                InintStockCount(item);
            }
            string   chooseLocationId =         DicRangeAndGetLocation();

            this.BeginAdress = this.BeginLocation.LOCATION_ID;
            ///取权重最高的    按照字典里面来排 
            ///
            
            this.AimsAdress = AimsLocationList.FirstOrDefault().LOCATION_ID;
            this.MarterialInfo = ContainerDetail.MATERIAL_NAME;
            this.AimsAdressInfo ="总容量"+AimsLocationList.FirstOrDefault().QTY_CAPACITY+ ",已使用"+ AimsLocationList.FirstOrDefault().QTY_USED + "";
            this.AimsAdressName = AimsLocationList.FirstOrDefault().LOCATION_NAME;

            ///一开始选择是第零项
            this.AimsLocationIndex = 0;
            //是否选中  默认不选中
            this.IsCheck = false;


        }

     

        /// <summary>
        ///将各个location存储情况用dictionary存起来
        /// </summary>
        /// <param name="location"></param>
        private void InintStockCount(EFWMS_LOCATION location)
        {
            if (!materialStockCount.Keys.Contains(location.LOCATION_ID))
            {
                materialStockCount.Add(location.LOCATION_ID, Convert.ToDecimal(location.QTY_USED));
            }
        }



        /// <summary>
        /// 将  本物料的字典内容 加进到静态全局的dic中 并且返回选出的存储道 id
        /// </summary>
        private string DicRangeAndGetLocation()
        {
            ///默认形况下应该选择字典里的第一项  但是有在之前的处理中已经添加了货物 导致空间不够
            foreach (var item in materialStockCount)
            {
               EFWMS_LOCATION location =  AimsLocationList.Find(a=>a.LOCATION_ID ==item.Key);
                if (StockCount.Keys.Contains(item.Key))
                {
                    ///如果stockcount里面的库存比较大  代表该位置在其他的地方被引用
                    if (StockCount[item.Key]<item.Value)
                    {
                        StockCount[item.Key] = item.Value;
                    }
                }
            }

            return "";
        }
    }
    /// <summary>
    /// location 排序
    /// </summary>
    public class LocationCompare : IComparer<EFWMS_LOCATION>
    {
        public int Compare(EFWMS_LOCATION x, EFWMS_LOCATION y)
        {

            ///首先有不为空的优先排序()
            ///
            if (x.QTY_USED == 0 && y.QTY_USED != 0)
            {
                return 1;
            }
            if (x.QTY_USED != 0 && y.QTY_USED == 0)
            {
                return -1;
            }
            if (x.QTY_CAPACITY - x.QTY_USED > y.QTY_CAPACITY - y.QTY_USED)
            {
                return 1;
            }
            else   if(x.QTY_CAPACITY - x.QTY_USED < y.QTY_CAPACITY - y.QTY_USED)
            {
                return -1;
            }

            return 0;
        }
    }
 
}
