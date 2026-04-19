// ***********************************************************************
// Assembly         : Enfon_Web
// Author           : 顾勤超
// Created          : 05-27-2019
//
// Last Modified By : 顾勤超
// Last Modified On : 05-29-2019
// ***********************************************************************
// <copyright file="BizFormTrayController.cs" company="Enfon_Web">
//     Copyright (c) 上海音锋机器人股份有限公司. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;
using Enfon.Common;
using Enfon.EntityDataModel;
using Enfon.General.SysHelper;
using Enfon.Web.Utility;
using Enfon.Wms.General.SysHelper;
using Enfon_Web.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;

namespace Enfon_Web.Controllers
{
    /// <summary>
    /// Class BizFormTrayController.
    /// </summary>
    /// <seealso cref="Enfon_Web.BaseController{Enfon_Web.Models.ViewModel}" />
    public class BizFormTrayController : BaseController<ViewModel>
    {
        private DBEntities _dbContext;
        private IDbValue _dbValue;
        private ILocTypeHelper _locTypeHelper;
        private IParamHelper _paramHelper;
        private ICtnrHelper _ctnrHelper;
        private IConfiguration m_Config;

        /// <summary>
        /// Initializes a new instance of the <see cref="BizFormTrayController"/> class.
        /// </summary>
        /// <param name="dbContext">The database context.</param>
        /// <param name="dbValue">The database value.</param>
        /// <param name="locTypeHelper">The loc type helper.</param>
        /// <param name="paramHelper">The parameter helper.</param>
        /// <param name="ctnrHelper">The CTNR helper.</param>
        public BizFormTrayController(DBEntities dbContext,IDbValue dbValue,ILocTypeHelper locTypeHelper, IParamHelper paramHelper, ICtnrHelper ctnrHelper, IConfiguration config)
        {
            _dbContext = dbContext;
            _dbValue = dbValue;
            _locTypeHelper = locTypeHelper;
            _paramHelper = paramHelper;
            _ctnrHelper = ctnrHelper;
            m_Config = config;
        }

        /// <summary>
        /// 组盘信息
        /// </summary>
        public override async Task<IActionResult> Index()
        {

            //Y/N/List
            IList<SelectListItem> YNList = new List<SelectListItem>();
            YNList.Add(new SelectListItem { Value = "Y", Text = "是" });
            YNList.Add(new SelectListItem { Value = "N", Text = "否" });
            ViewData["YNList"] = YNList;

            //容器类型List
            ViewData["CtnrTypeList"] = new SelectList(_paramHelper.GetSysParams("VesselType"), "PARAM_CODE", "PARAM_NAME");

            //容器状态List
            ViewData["CtnrStateList"] = new SelectList(_paramHelper.GetSysParams("CntrState"), "PARAM_CODE", "PARAM_NAME");

            //是否有任务List
            ViewData["CtnrHaveJobList"] = new SelectList(_paramHelper.GetSysParams("HaveJob"), "PARAM_CODE", "PARAM_NAME");

            //var LeftMenuData = await _userData.GetUserModulePermissionAsync(User.Identity.Name, "SysParamMng");
            //ViewBag.LeftMenuData = LeftMenuData;

            return View();

        }

        /// <summary>
        /// 查询组盘详细信息
        /// </summary>
        /// <param name="Id">The identifier.</param>
        /// <returns>Task&lt;IActionResult&gt;.</returns>
        public override  Task<IActionResult> IndexDetail(string Id)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// Queries the specified view model.
        /// </summary>
        /// <param name="viewModel">The view model.</param>
        /// <returns>IActionResult.</returns>
        public override IActionResult Query(ViewModel viewModel)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// Queries the detail.
        /// </summary>
        /// <param name="Id">The identifier.</param>
        /// <returns>JsonResult.</returns>
        public JsonResult QueryDetail(string Id)
        {
            throw new NotImplementedException();
        }


        /// <summary>
        /// 新增组盘信息
        /// </summary>
        /// <param name="viewModel">The view model.</param>
        /// <returns>IActionResult.</returns>
        [HttpPost]
        public override IActionResult Add(ViewModel viewModel)
        {
            EFWMS_CONTAINERDETAIL CtnrDetail = new EFWMS_CONTAINERDETAIL();
            EFWMS_CONTAINER CtnrModel = JsonConvert.DeserializeObject<EFWMS_CONTAINER>(viewModel.JsonModel1);
            IList<EFWMS_CONTAINERDETAIL> CtnrDetailList = JsonConvert.DeserializeObject<List<EFWMS_CONTAINERDETAIL>>(viewModel.JsonModel2);
            try
            {
                //如果没有添加物料信息，则
                if (CtnrDetailList.Count() == 0)
                {
                    //CtnrDetail = GetMaterInfo(CtnrModel.RELATE_NO);
                    CtnrDetail = GetMaterialCodeThroughAPI(CtnrModel.CONTAINER_NO, CtnrModel.RELATE_NO, out string msg);
                    if (string.IsNullOrEmpty(CtnrDetail?.MATERIAL_CODE))
                    {
                        return Json(new ReturnMessage(false, $"无法获取LPN物料信息：{msg}"));
                    }
                }
                else
                {
                    CtnrDetail = CtnrDetailList.First();
                }

                //判断密集库是否有该物料信息
                var MaterList = (from mat in _dbContext.EFWMS_MATERIAL
                            where mat.MATERIAL_CODE.Equals(CtnrDetail.MATERIAL_CODE)
                            select new
                            {
                                mat.MATERIAL_ID,
                                mat.MATERIAL_CODE,
                                mat.MATERIAL_NAME,
                                mat.SPECIFICATION,
                                mat.TYPE_ID,
                                mat.UNIT_ID,
                                mat.STATISTIC_UNIT,
                                mat.CONVERSION_RATE,
                                mat.HIGH
                            }
                     ).ToList();

                if (MaterList.Count() == 0)
                {
                    return Json(new ReturnMessage(false, $"入库失败，密集库无{CtnrDetail.MATERIAL_CODE}编码信息！"));
                }

                //查询是否有可用货位
                if (!GetIsAbleLocation(CtnrDetail.MATERIAL_CODE))
                {
                    return Json(new ReturnMessage(false, "入库失败，无可用货位！"));
                }

                var CtnrData = _dbContext.EFWMS_CONTAINER
                        .Where(m => m.CONTAINER_NO == CtnrModel.CONTAINER_NO || m.RELATE_NO == CtnrModel.RELATE_NO)
                        .FirstOrDefault();
                if (CtnrData != null)
                {
                    return Json(new ReturnMessage(false, $"仓库里已存在托盘{CtnrModel.CONTAINER_NO}或LPN={CtnrModel.RELATE_NO}的库存，请核对！"));
                }
                else
                {
                    //初始化容器主表信息
                    CtnrModel.CREATER_ID = User.Claims.ToList()[0].Value;
                    CtnrModel.DATE_CREATE = _dbValue.GetDbTime();
                    CtnrModel.CONTAINER_TYPE = "31";
                    CtnrModel.IFFULL = "Y";
                    CtnrModel.HAVEJOB = "Y";
                    CtnrModel.CREATER_NAME = User.Claims.ToList()[1].Value;
                    CtnrModel.STATUS = "Normal";
                    string whID = m_Config.GetSection("AppSettings").GetSection("WareHouseId").Value;
                    CtnrModel.WAREHOUSE_ID = whID;
                    CtnrModel.EXTEND2 = "New";
                    CtnrModel.EXTEND4 = DateTime.Parse(CtnrDetail.EXTEND4).ToString("yyyy-MM-dd");
                    CtnrModel.RELATE_NO = CtnrModel.RELATE_NO.Replace("dcs", "DCS").Replace("p", "P");

                    //添加容器详细信息
                    CtnrDetail.CONTAINER_ID = CtnrModel.CONTAINER_ID;
                    CtnrDetail.DATE_CREATE = _dbValue.GetDbTime();
                    CtnrDetail.HAVEJOB = "N";
                    CtnrDetail.SORT = 0;
                    CtnrDetail.MATERIAL_ID = MaterList.First().MATERIAL_ID;
                    CtnrDetail.MATERIAL_NAME = MaterList.First().MATERIAL_NAME;
                    CtnrDetail.UNIT_ID = MaterList.First().UNIT_ID;
                    CtnrDetail.STATISTIC_UNIT = MaterList.First().UNIT_ID;
                    CtnrDetail.QULITY_FLAG = "Normal";
                    CtnrDetail.QTY_STOCK = 1;

                    ReturnMessage Msg = _ctnrHelper.SaveCtnr(CtnrModel, CtnrDetail);

                    if (Msg.isSuccess)
                    {
                        string reqId = string.Empty;
                        _dbValue.GetUniqueID("REQUESTNUM", out reqId);
                        EFWCS_REQUEST req = new EFWCS_REQUEST
                        {
                            REQUESTNUM = int.Parse(reqId),
                            WAREHOUSE_ID = whID,
                            COMMAND_TYPE = "Normal",
                            REQUEST_TYPE = "SendCommand",
                            CONTROLLER_ID = "501",
                            TASKNUM = 901,
                            REQUEST_POINT = "133",
                            CONTAINER_NUM = "32",
                            CONTAINER_TYPE = "32",
                            FROM_POINT = "133",
                            TO_POINT = "100",
                            DIRECTION = "In",
                            ENTERBY = "WCS",
                            REQUEST_TIME = _dbValue.GetDbTime(),
                            RESPONDSTATE = "New"
                        };
                        _dbContext.EFWCS_REQUEST.Add(req);
                        _dbContext.SaveChanges();
                    }
                    else
                    {
                        return Json(new ReturnMessage(false, "托盘号【" + CtnrModel.CONTAINER_NO + "】入库失败"));
                    }
                    return Json(new ReturnMessage(true, "托盘号【" + CtnrModel.CONTAINER_NO + "】入库成功"));
                }
            }
            catch (Exception ex)
            {
                return Json(new ReturnMessage(false, ex.Message));
            }
        }


        /// <summary>
        /// Edits the specified view model.
        /// </summary>
        /// <param name="viewModel">The view model.</param>
        /// <returns>IActionResult.</returns>
        /// <exception cref="NotImplementedException"></exception>
        public override IActionResult Edit(ViewModel viewModel)
        {
            throw new NotImplementedException();
        }


        /// <summary>
        /// Deletes the specified view model.
        /// </summary>
        /// <param name="viewModel">The view model.</param>
        /// <returns>IActionResult.</returns>
        /// <exception cref="NotImplementedException"></exception>
        public override IActionResult Delete(ViewModel viewModel)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// 获取物料信息
        /// </summary>
        /// <param name="page">The page.</param>
        /// <param name="PageSize">Size of the page.</param>
        /// <param name="MaterialCode">The material code.</param>
        /// <returns>JsonResult.</returns>
        [HttpPost]
        public JsonResult GetStockMaterialData(int page = 1, int PageSize = 20, string MaterialCode = "")
        {
            if (string.IsNullOrEmpty(MaterialCode))
                MaterialCode = "";
       

            int TotalCount = _dbContext.EFWMS_MATERIAL.Where(m=>m.MATERIAL_CODE.Contains(MaterialCode)).Count();

            var  List =  (from mat in _dbContext.EFWMS_MATERIAL
                              where mat.MATERIAL_CODE.Contains(MaterialCode)
                              select new
                              {
                                  mat.MATERIAL_ID,
                                  mat.MATERIAL_CODE,
                                  mat.MATERIAL_NAME,
                                  mat.SPECIFICATION,
                                  mat.TYPE_ID,
                                  mat.UNIT_ID,
                                  mat.STATISTIC_UNIT,
                                  mat.CONVERSION_RATE,
                                  mat.HIGH
                              }
                              ).OrderByDescending(b => b.MATERIAL_ID).Skip((page - 1) * PageSize).Take(PageSize).ToList<dynamic>();

            QueryPageResult<dynamic> pageList = new QueryPageResult<dynamic> { List = List, PageSetting = new QueryPage(TotalCount, page,PageSize) };
            return Json(pageList);

        }


        /// <summary>
        /// Gets the CTNR toasn.
        /// </summary>
        /// <param name="AsnCode">The asn code.</param>
        /// <returns>JsonResult.</returns>
        public JsonResult GetCtnrTOASN(string AsnCode)
        {
            if (string.IsNullOrEmpty(AsnCode))
            {
                return Json("");
            }
            var CtnrList = (from ct in _dbContext.EFWMS_CONTAINER
                            join cd in _dbContext.EFWMS_CONTAINERDETAIL
                            on ct.CONTAINER_ID equals cd.CONTAINER_ID
                            where ct.EXTEND3.Equals(AsnCode)
                            select new
                            {
                                ct.CONTAINER_NO,
                                ct.RELATE_NO,
                                ct.EXTEND3,
                                ct.EXTEND4,
                                cd.QTY_STOCK,
                                cd.MATERIAL_NAME,
                                cd.BATCH_NO,
                                cd.DATE_CREATE
                            }).OrderByDescending(m => m.DATE_CREATE).ToList<dynamic>();
            return Json(CtnrList);
        }

        /// <summary>
        /// 自动入库通过物料编码，查询是否有可用货位
        /// </summary>
        /// <param name="MaterCode">The mater code.</param>
        /// <returns><c>true</c> if XXXX, <c>false</c> otherwise.</returns>
        public bool GetIsAbleLocation(string MaterCode)
        {
            bool flag = false;
            string[] locStatus = new string[] { "Normal", "NoOut" };
            string[] locRange = new string[] { "Right", "Left" };

            //获取该物料所在货道未满货位
            var Location = (from Ctnr in _dbContext.EFWMS_CONTAINER
                            join Ctnrd in _dbContext.EFWMS_CONTAINERDETAIL on Ctnr.CONTAINER_ID equals Ctnrd.CONTAINER_ID
                            where Ctnrd.MATERIAL_CODE.Equals(MaterCode)
                            group Ctnr by new { Ctnr.LOCATION_NO } into Mt
                            join Loc in _dbContext.EFWMS_LOCATION.Where(m=>m.QTY_USED < m.QTY_CAPACITY && locStatus.Contains(m.USE_STATUS)) on  Mt.Key.LOCATION_NO equals Loc.LOCATION_NO
                            //from mdi in md.DefaultIfEmpty()
                            select new
                            {
                                Loc.LOCATION_NO
                            }
                            ).ToList();

            if (Location.Count() > 0)
            {
                flag = true;
            }
            else
            {
                var locationList = (from lo in _dbContext.EFWMS_LOCATION
                                    where locRange.Contains(lo.LOCATION_TYPE)
                                    && locStatus.Contains(lo.USE_STATUS)
                                    && lo.QTY_CAPACITY > 0
                                    && lo.QTY_USED == 0
                                    join lt in _dbContext.EFWMS_LOCATIONTYPE on lo.TYPE_ID equals lt.TYPE_ID
                                    where lt.LOCATION_TYPE != "Equipment"
                                    orderby lo.LAYER_ID, lo.SORT ascending
                                    select lo).ToList();

                if (locationList.Count() > 0)
                {
                    flag = true;
                }
                else
                {
                    flag = false;
                }
            }

            return flag;
        }

        /// <summary>
        /// 根据LPN获取物料信息
        /// </summary>
        /// <param name="LpnCode">The LPN code.</param>
        /// <returns>EFWMS_CONTAINERDETAIL.</returns>
        public EFWMS_CONTAINERDETAIL GetMaterInfo(string LpnCode)
        {
            EFWMS_CONTAINERDETAIL CtnrDetail1 = new EFWMS_CONTAINERDETAIL();
            EFWMS_CONTAINERDETAIL CtnrDetail2 = new EFWMS_CONTAINERDETAIL();
            Dictionary<string, object> inParam = new Dictionary<string, object>();
            inParam.Add("lpn_code", LpnCode);
            try
            {
                string[] enfon_sysParam = new string[] { "dcs.whm.inbound.enfon", "getMaterialInformation" };
                string[] web_sysParam = new string[] { "dcs.whm.enfon.webservice", "queryLpnData" };

                LoginService.WriteLog("开始请求接口数据：模块名：[dcs.whm.inbound.enfon]、方法名：[getMaterialInformation]");
                var outParam1 =  DCSAPICallHelper.DCSAPICall(enfon_sysParam, inParam);

                string Result1 = string.Empty;
                foreach (KeyValuePair<string, string> kvp in outParam1)
                {
                    Result1 += kvp.Key + ":" + kvp.Value + "\n";
                }
                LoginService.WriteLog("结束请求接口数据：模块名：[dcs.whm.inbound.enfon]、方法名：[getMaterialInformation]、出参："+Result1);

                LoginService.WriteLog("开始请求接口数据：模块名：[dcs.whm.enfon.webservice]、方法名：[queryLpnData]");
                var outParam2 = DCSAPICallHelper.DCSAPICall(web_sysParam, inParam);
                string Result2 = string.Empty;
                foreach (KeyValuePair<string, string> kvp in outParam2)
                {
                    Result2 += kvp.Key + ":" + kvp.Value + "\n";
                }
                LoginService.WriteLog("结束请求接口数据：模块名：[dcs.whm.enfon.webservice]、方法名：[queryLpnData]、出参：" + Result2);

                string lpn_code = string.Empty;
                string item_code = string.Empty;
                string inv_quantity = string.Empty;
                string inbound_date = string.Empty;
                string batch_no = string.Empty;
                string supplier_code = string.Empty;

                outParam1.TryGetValue("item_code", out item_code);
                outParam1.TryGetValue("inv_quantity", out inv_quantity);
                outParam1.TryGetValue("inbound_date", out inbound_date);
                outParam1.TryGetValue("lot_number", out batch_no);
                outParam1.TryGetValue("supplier_code", out supplier_code);

                CtnrDetail1.MATERIAL_CODE = item_code;
                CtnrDetail1.QTY_STOCK += int.Parse(inv_quantity);
                CtnrDetail1.EXTEND4 = inbound_date;
                CtnrDetail1.BATCH_NO = batch_no;
                CtnrDetail1.SUPPLIER_ID = supplier_code;
            }
            catch (Exception ex)
            {
                return null;
            }
            return CtnrDetail1;
        }

        public EFWMS_CONTAINERDETAIL GetMaterialCodeThroughAPI(string containerNo, string lpnCode, out string msg)
        {
            msg = null;
            string lpnDetailUrl = (from p in _dbContext.SYS_PARAMS
                                   join pc in _dbContext.SYS_PARAM_CLASS on p.SYS_ID equals pc.SYS_ID
                                   where pc.PARAM_CLASS == "API" && p.PARAM_CODE == "LPNDetail" && p.USESTATE == "Y"
                                   select p.PARAM_VALUE).FirstOrDefault();
            EFWMS_CONTAINERDETAIL detail = null;
            try
            {
                string json = JsonConvert.SerializeObject(new { carrierNumber = containerNo, subcarrierNumber = lpnCode });
                string result = HttpHelper.PostData(lpnDetailUrl, json, "application/json;charset=UTF-8", null, null);
                WMSLPNModel returnModel = JsonConvert.DeserializeObject<WMSLPNModel>(result);
                if (returnModel.Successful)
                {
                    detail = new EFWMS_CONTAINERDETAIL
                    {
                        MATERIAL_CODE = returnModel.ItemCode,
                        EXTEND4 = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
                    };
                }
                else msg = returnModel.Message;
            }
            catch (Exception ex)
            {
                msg = ex.Message;
            }
            return detail;
        }
    }
}