using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

using Enfon.EntityDataModel;
using Enfon.General.SysHelper;

using Enfon_Web.Models;

using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

using Newtonsoft.Json;

using OfficeOpenXml;

namespace Enfon_Web.Controllers
{
    /// <summary>
    /// 设备故障统计控制器。
    /// </summary>
    /// <seealso cref="ReportController{ViewModel}" />
    public class RptFaultboundController : ReportController<ViewModel>
    {

        private DBEntities _dbContext;
        private IDbValue _dbValue;
        private IDBHelper _dBHelper;
        private IHostingEnvironment _hostingEnvironment;

        /// <summary>
        /// 构造函数。
        /// </summary>
        public RptFaultboundController(DBEntities dbContext, IDbValue dbValue, IDBHelper dBHelper, IHostingEnvironment hostingEnvironment)
        {
            this._dbContext = dbContext;
            this._dbValue = dbValue;
            this._dBHelper = dBHelper;
            this._hostingEnvironment = hostingEnvironment;
        }


        /// <summary>
        /// 首页。
        /// </summary>
        /// <returns>Task&lt;IActionResult&gt;.</returns>
        public override async Task<IActionResult> Index()
        {
            //定义设备类型Option
            IList<SelectListItem> EquipmentType = new List<SelectListItem>
            {
                new SelectListItem { Value = "ConveyorLine", Text = "输送线" },
                new SelectListItem { Value = "Elevator", Text = "提升机" },
                new SelectListItem { Value = "Transporter", Text = "母车" },
                new SelectListItem { Value = "Shuttle", Text = "子车" },
                new SelectListItem { Value = "RGV", Text = "RGV" }
            };
            ViewBag.EquipmentType = EquipmentType;

            return View();
        }

        /// <summary>
        /// 设备运营性指标。
        /// </summary>
        /// <returns></returns>
        public IActionResult RunIndex()
        {
            //定义设备类型Option
            IList<SelectListItem> EquipmentType = new List<SelectListItem>
            {
                new SelectListItem { Value = "ConveyorLine", Text = "输送线" },
                new SelectListItem { Value = "Elevator", Text = "提升机" },
                new SelectListItem { Value = "Transporter", Text = "母车" },
                new SelectListItem { Value = "Shuttle", Text = "子车" },
                new SelectListItem { Value = "RGV", Text = "RGV" }
            };
            ViewBag.EquipmentType = EquipmentType;

            return View();
        }

        /// <summary>
        /// 查询方法。
        /// </summary>
        /// <param name="viewModel">交互viewModel.</param>
        /// <returns>返回Json数据。</returns>
        public override JsonResult Query(ViewModel viewModel)
        {
            EquipmentFault eqFault = new EquipmentFault();
            List<EquipmentFault> eqList = new List<EquipmentFault>();
            if (!string.IsNullOrEmpty(viewModel.JsonModel1))
            {
                eqFault = JsonConvert.DeserializeObject<EquipmentFault>(viewModel.JsonModel1);
            }
            var faultList = GetAlarmInfo(eqFault, viewModel.StartDate, viewModel.EndDate);

            foreach (var item in faultList)
            {
                EquipmentFault equipmentFault = new EquipmentFault
                {
                    FaultCode = item.Err_ID,
                    FaultName = item.Source,
                    EquipmentName = item.Area,
                    StartTime = item.ActiveTime,
                    EndTime = item.EventTime,
                    FaultDuration = item.TimeDuration,
                    AutoManual = item.AutoManual,
                    FaultFlag = item.CV,
                    Severity = item.Severity
                };
                eqList.Add(equipmentFault);
            }
            List<EquipmentFault> pageList = eqList.Skip((viewModel.Page - 1) * viewModel.PageSize).Take(viewModel.PageSize).ToList();
            QueryPageResult<EquipmentFault> result = new QueryPageResult<EquipmentFault> { List = pageList, PageSetting = new QueryPage(eqList.Count, viewModel.Page, viewModel.PageSize) };
            return Json(result);
        }

        /// <summary>
        /// 计算设备运行性指标。
        /// </summary>
        /// <returns></returns>
        public JsonResult QueryRunIndex(ViewModel viewModel)
        {
            EquipmentFault eqFault = new EquipmentFault();
            string orderby = string.Empty;
            string groupby = string.Empty;
            List<RquipmentRunIndex> rquipmentRunIndexs = new List<RquipmentRunIndex>();
            RquipmentRunIndex rquipmentRunIndex = new RquipmentRunIndex();
            List<EquipmentFault> eqList = new List<EquipmentFault>();

            List<AllRunIndex> allRunIndexs = new List<AllRunIndex>();
            List<TypeRunIndex> runTypeIndexs = new List<TypeRunIndex>();

            IList<SelectListItem> EquipmentType = new List<SelectListItem>
            {
                new SelectListItem { Value = "ConveyorLine", Text = "输送设备" },
                new SelectListItem { Value = "Elevator", Text = "提升机" },
                new SelectListItem { Value = "Transporter", Text = "母车" },
                new SelectListItem { Value = "Shuttle", Text = "子车" },
                new SelectListItem { Value = "RGV", Text = "RGV" }
            };


            if (!string.IsNullOrEmpty(viewModel.JsonModel1))
            {
                eqFault = JsonConvert.DeserializeObject<EquipmentFault>(viewModel.JsonModel1);
            }

            var faultList = GetAlarmInfo(eqFault, viewModel.StartDate, viewModel.EndDate);

            foreach (var item in faultList)
            {
                EquipmentFault equipmentFault = new EquipmentFault
                {
                    FaultCode = item.Err_ID,
                    FaultName = item.Source,
                    EquipmentName = item.Area,
                    StartTime = item.ActiveTime,
                    EndTime = item.EventTime,
                    FaultDuration = item.TimeDuration,
                    AutoManual = item.AutoManual,
                    FaultFlag = item.CV,
                    Severity = item.Severity
                };
                eqList.Add(equipmentFault);
            }

            //获取葛设备类型的运营指标。
            foreach (var item in EquipmentType)
            {
                TypeRunIndex typeRunIndex  = new TypeRunIndex();
                typeRunIndex.EquipmentType = item.Text;

                eqList = eqList.Where(m => m.EquipmentName.Contains(item.Text)).ToList();
                double eventTime = 0.00;
                int eventNum = 0;
                eventTime = eqList.Select(m => Convert.ToDouble(m.FaultDuration)).Sum() / 60;
                eventNum = eqList.Count();
                //if (!string.IsNullOrEmpty(eqFault.EquipmentName))
                //{
                //    EventTime = eqList.Where(m => m.FaultCode.Contains(item)).Select(m => m.FaultDuration).Sum();
                //    EventNum = eqList.Where(m => m.FaultCode.Contains(item)).Count();
                //}
                //else
                //{
                //    EventTime = eqList.Where(m => m.EquipmentName.Contains(item)).Select(m => m.FaultDuration).Sum();
                //    EventNum = eqList.Where(m => m.EquipmentName.Contains(item)).Count();
                //}

                TimeSpan tinterval = viewModel.EndDate - viewModel.StartDate;
                double runTime = tinterval.TotalMinutes;
                double e_erp = Math.Round((eventTime / (runTime * 95)) * 100, 2);

                typeRunIndex.RunStartTime = viewModel.StartDate;
                typeRunIndex.RunEndTime = viewModel.EndDate;
                typeRunIndex.EventTime = Math.Round(eventTime, 2);
                typeRunIndex.RunTime = Math.Round((runTime * 95) / 60, 0);
                typeRunIndex.EventNum = eventNum;
                typeRunIndex.EFR = e_erp == 0 ? 0.00 : e_erp;
                typeRunIndex.MTBF = Math.Round(((runTime * 95) / eventNum) / 60, 2);
                typeRunIndex.MTTR = Math.Round(eventTime / eventNum, 2);

                runTypeIndexs.Add(typeRunIndex);
            }
            double EventTime = 0.00;

            int EventNum = 0;
            EventTime = eqList.Select(m => Convert.ToDouble(m.FaultDuration)).Sum() / 60;
            EventNum = eqList.Count();
            //if (!string.IsNullOrEmpty(eqFault.EquipmentName))
            //{
            //    EventTime = eqList.Where(m => m.FaultCode.Contains(item)).Select(m => m.FaultDuration).Sum();
            //    EventNum = eqList.Where(m => m.FaultCode.Contains(item)).Count();
            //}
            //else
            //{
            //    EventTime = eqList.Where(m => m.EquipmentName.Contains(item)).Select(m => m.FaultDuration).Sum();
            //    EventNum = eqList.Where(m => m.EquipmentName.Contains(item)).Count();
            //}

            TimeSpan interval = viewModel.EndDate - viewModel.StartDate;
            double RunTime = interval.TotalMinutes;
            double m_erp = Math.Round((EventTime / (RunTime * 95)) * 100, 2);

            AllRunIndex allRunIndex = new AllRunIndex
            {
                RunStartTime = viewModel.StartDate,
                RunEndTime = viewModel.EndDate,
                EventTime = Math.Round(EventTime, 2),
                RunTime = Math.Round((RunTime * 95) / 60,0),
                EventNum = EventNum,
                EFR = m_erp==0?0.00:m_erp,
                MTBF = Math.Round(((RunTime * 95) / EventNum) / 60,2),
                MTTR = Math.Round(EventTime / EventNum,2)
            };
            allRunIndexs.Add(allRunIndex);
            rquipmentRunIndex.allRunIndexs = allRunIndexs;
            rquipmentRunIndex.typeRunIndexs = runTypeIndexs;
            rquipmentRunIndexs.Add(rquipmentRunIndex);

            QueryPageResult<dynamic> pageList = new QueryPageResult<dynamic> { List = rquipmentRunIndexs.ToList<dynamic>(), PageSetting = new QueryPage(faultList.Count, viewModel.Page, viewModel.PageSize) };
            return Json(pageList);
        }

        /// <summary>
        /// 导出方法。
        /// </summary>
        /// <param name="viewModel">The view model.</param>
        /// <returns>FileResult.</returns>
        [HttpPost]
        public override FileResult Export(ViewModel viewModel)
        {
            EquipmentFault eqFault = new EquipmentFault();
            List<EquipmentFault> eqList = new List<EquipmentFault>();

            if (!string.IsNullOrEmpty(viewModel.JsonModel1))
            {
                eqFault = JsonConvert.DeserializeObject<EquipmentFault>(viewModel.JsonModel1);
            }

            var faultList = GetAlarmInfo(eqFault, viewModel.StartDate, viewModel.EndDate);

            foreach (var item in faultList)
            {
                EquipmentFault equipmentFault = new EquipmentFault
                {
                    FaultCode = item.Err_ID,
                    FaultName = item.Source,
                    EquipmentName = item.Area,
                    StartTime = item.ActiveTime,
                    EndTime = item.EventTime,
                    FaultDuration = item.TimeDuration,
                    AutoManual = item.AutoManual,
                    FaultFlag = item.CV,
                    Severity = item.Severity
                };
                eqList.Add(equipmentFault);
            }

            string sWebRootFolder = _hostingEnvironment.WebRootPath;
            string sFileName = "设备故障历史记录：" + $"{Guid.NewGuid()}.xlsx";
            FileInfo file = new FileInfo(Path.Combine(sWebRootFolder, sFileName));

            using (ExcelPackage package = new ExcelPackage(file))
            {
                // 添加worksheet
                ExcelWorksheet worksheet = package.Workbook.Worksheets.Add("故障统计表");
                //添加头
                worksheet.Cells[1, 1].Value = "故障代码";
                worksheet.Cells[1, 2].Value = "故障名称";
                worksheet.Cells[1, 3].Value = "设备名称";
                worksheet.Cells[1, 4].Value = "故障开始时间";
                worksheet.Cells[1, 5].Value = "故障解除时间";
                worksheet.Cells[1, 6].Value = "持续时间(秒)";
                worksheet.Cells[1, 7].Value = "手动自动";
                worksheet.Cells[1, 8].Value = "故障标识";
                worksheet.Cells[1, 9].Value = "严重等级";

                int i = 2;
                foreach (var item in eqList)
                {
                    worksheet.Cells[i, 1].Value = item.FaultCode;
                    worksheet.Cells[i, 2].Value = item.FaultName;
                    worksheet.Cells[i, 3].Value = item.EquipmentName;
                    worksheet.Cells[i, 4].Value = item.StartTime;
                    worksheet.Cells[i, 5].Value = item.EndTime;
                    worksheet.Cells[i, 6].Value = item.FaultDuration;
                    worksheet.Cells[i, 7].Value = item.AutoManual;
                    worksheet.Cells[i, 8].Value = item.FaultFlag;
                    worksheet.Cells[i, 9].Value = item.Severity;
                    i++;
                }
                package.Save();
            }
            return File(sFileName, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet");

        }


        #region Private Methods

        /// <summary>
        /// 获取Sql信息。
        /// </summary>
        /// <param name="equipmentFault"></param>
        /// <returns></returns>
        public List<AlarmLog> GetAlarmInfo(EquipmentFault eqFault, DateTime sTime, DateTime nTime)
        {
            //删除三维数据库特定记录。
            try
            {
                _dBHelper.ExecReader<AlarmLog>("EXEC dbo.AutoDelete").ToList();
            }
            catch { }

            string predicate = string.Empty;
            if (!string.IsNullOrEmpty(eqFault.EquipmentName))
            {
                predicate += "and t.Area like ('%" + eqFault.EquipmentName + "%')";
            }

            //if (!string.IsNullOrEmpty(eqFault.FaultCode))
            //{
            //    predicate += "and t.Source like ('%" + eqFault.FaultCode + "%')";
            //}

            if (sTime.Year != 0001 || nTime.Year != 0001)
            {
                predicate += " and t.ActiveTime between '" + sTime + "' and  '" + nTime + "'";
            }
            string sqlstring = "select * from AlarmLog t where t.AutoManual=20 and t.CV =0 and t.ChangeMask<>8 and t.ChangeMask<>2 and t.ChangeMask<>12 and t.Severity=500 and t.TimeDuration >120 " + predicate + " order by t.ActiveTime desc ";
            //string sqlstring = "select * from AlarmLog t where 1 = 1 " + predicate + " order by t.ActiveTime desc ";
            var faultList = _dBHelper.ExecReader<AlarmLog>(sqlstring).ToList();


            return faultList;
        }

        /// <summary>
        /// 获取单个设备的设备运营性指标。
        /// </summary>
        /// <param name="equpType">设备类型。</param>
        /// <returns></returns
        [HttpPost]
        public JsonResult GetSingAlarmInfo(string equpType,string stimeString,string etimeString)
        {
            try
            {
                EquipmentFault equipment = new EquipmentFault();
                equipment.EquipmentName = equpType;
                List<SingRunIndex> singRunIndices = new List<SingRunIndex>();
                List<EquipmentFault> eqList = new List<EquipmentFault>();
                DateTime stime = DateTime.Parse(stimeString);
                DateTime etime = DateTime.Parse(etimeString);
                var alarms = this.GetAlarmInfo(equipment, stime, etime);
                foreach (var item in alarms)
                {
                    EquipmentFault equipmentFault = new EquipmentFault
                    {
                        FaultCode = item.Err_ID,
                        FaultName = item.Source,
                        EquipmentName = item.Area,
                        StartTime = item.ActiveTime,
                        EndTime = item.EventTime,
                        FaultDuration = item.TimeDuration,
                        AutoManual = item.AutoManual,
                        FaultFlag = item.CV,
                        Severity = item.Severity
                    };
                    eqList.Add(equipmentFault);
                }

                if (eqList.Count() > 0)
                {
                    List<string> alarmCodes = eqList.Select(m => m.EquipmentName).Distinct().ToList();
                    foreach (var item in alarmCodes)
                    {
                        SingRunIndex singRunIndex = new SingRunIndex();
                        singRunIndex.EquipmentCode = item;

                        var currentEquip = eqList.Where(m => m.EquipmentName.Equals(item)).ToList();
                        double eventTime = 0.00;
                        int eventNum = 0;
                        eventTime = currentEquip.Select(m => Convert.ToDouble(m.FaultDuration)).Sum() / 60;
                        eventNum = currentEquip.Count();
                       
                        TimeSpan tinterval = etime - stime;
                        double runTime = tinterval.TotalMinutes;
                        double e_erp = Math.Round((eventTime / (runTime * 95)) * 100, 2);

                        singRunIndex.RunStartTime = stime;
                        singRunIndex.RunEndTime = etime;
                        singRunIndex.EventTime = Math.Round(eventTime, 2);
                        singRunIndex.RunTime = Math.Round((runTime * 95) / 60, 0);
                        singRunIndex.EventNum = eventNum;
                        singRunIndex.EFR = e_erp == 0 ? 0.00 : e_erp;
                        singRunIndex.MTBF = Math.Round(((runTime * 95) / eventNum) / 60, 2);
                        singRunIndex.MTTR = Math.Round(eventTime / eventNum, 2);
                        singRunIndices.Add(singRunIndex);
                    }
                }
                return Json(singRunIndices);

            }
            catch (Exception ex)
            {
                return null;
            }
        }
        #endregion
    }
}