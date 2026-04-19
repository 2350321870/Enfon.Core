using Enfon.EntityDataModel;
using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;
using Enfon.Common;
using Microsoft.EntityFrameworkCore;

namespace Enfon.General.SysHelper
{


    public interface IParamHelper
    {
        List<SYS_PARAM_CLASS> GetAllParamClass(string ParamName = "", string ParamClass = "", string UseState = "");

        SYS_PARAM_CLASS GetParamClassByid(string SYS_ID);

        IList<SYS_PARAMS>  GetSysParams(string ParamClass);

        IList<EFWMS_BUSSINESS> GetBussinessParams(string Product_Type);

        IList<SYS_PARAMS> GetParamsBysysid(string SYS_ID, string paramName = "", string paramCode = "");

        ReturnMessage SaveParamclass(SYS_PARAM_CLASS newParam);
        ReturnMessage UpdateParamclass(SYS_PARAM_CLASS newObj);
        ReturnMessage AddNewParams(SYS_PARAMS newParam);
        ReturnMessage UpdateParams(SYS_PARAMS newObj);
        ReturnMessage DeleteParams(string Id);

    }

    public class ParamHelper : IParamHelper
    {

        private IDbValue _dbValue;
        private DBEntities _dbContext;
        public ParamHelper(DBEntities dbContext, IDbValue dbValue)
        {
            _dbContext = dbContext;
            _dbValue = dbValue;
        }


        /// <summary>
        /// 获取所有的参数类型列表
        /// </summary>
        /// <returns></returns>
        public List<SYS_PARAM_CLASS> GetAllParamClass(string ParamName = "", string ParamClass = "", string UseState = "")
        {
            if (string.IsNullOrEmpty(ParamName))
            {
                ParamName = "";
            }
            if (string.IsNullOrEmpty(ParamClass))
            {
                ParamClass = "";
            }
            if (string.IsNullOrEmpty(UseState))
            {
                UseState = "";
            }
            return _dbContext.SYS_PARAM_CLASS.Where(t => t.CLASS_NAME.Contains(ParamName) && t.PARAM_CLASS.Contains(ParamClass) && t.USESTATE.Contains(UseState)).ToList();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="SYS_ID"></param>
        /// <returns></returns>
        public SYS_PARAM_CLASS GetParamClassByid(string SYS_ID)
        {
            SYS_PARAM_CLASS parclass = _dbContext.SYS_PARAM_CLASS.Where(o => o.SYS_ID == SYS_ID).FirstOrDefault();
            return parclass;
        }

        /// <summary>
        /// 获取出入库业务类型
        /// </summary>
        /// <param name="Product_Type">工单类型</param>
        /// <returns></returns>
        public IList<EFWMS_BUSSINESS> GetBussinessParams(string Product_Type)
        {
            IList<EFWMS_BUSSINESS> paramlist = _dbContext.EFWMS_BUSSINESS.Where(t => t.STATUS == "Y" && t.INOUT_FLAG.Contains(Product_Type)).ToList();

            return paramlist;
        }

        /// <summary>
        /// 通过ParamClass获取数据集
        /// </summary>
        /// <param name="ParamClass"></param>
        /// <returns></returns>
        public IList<SYS_PARAMS> GetSysParams(string ParamClass)
        {
            IList<SYS_PARAMS> listParams;

            listParams = (from t in _dbContext.SYS_PARAMS
                          join n in _dbContext.SYS_PARAM_CLASS on t.SYS_ID equals n.SYS_ID
                          orderby n.SYS_ID
                          where ParamClass == n.PARAM_CLASS && n.USESTATE == "Y"
                          select t).ToList<SYS_PARAMS>();
            return listParams;
        }


        /// <summary>
        /// 
        /// </summary>
        /// <param name="SYS_ID"></param>
        /// <param name="paramName"></param>
        /// <param name="paramCode"></param>
        /// <returns></returns>
        public IList<SYS_PARAMS> GetParamsBysysid(string SYS_ID, string paramName = "", string paramCode = "")
        {
            var listParams = (from t in _dbContext.SYS_PARAMS
                              where t.SYS_ID == SYS_ID && t.PARAM_NAME.Contains(paramName) && t.PARAM_CODE.Contains(paramCode)
                              orderby t.SYS_ID
                              select t).ToList<SYS_PARAMS>();
            return listParams;
        }


        /// <summary>
        /// 
        /// </summary>
        /// <param name="newParam"></param>
        /// <returns></returns>
        public ReturnMessage SaveParamclass(SYS_PARAM_CLASS newParam)
        {
            try
            {
                _dbContext.SYS_PARAM_CLASS.Add(newParam);
                _dbContext.SaveChanges();
                return new ReturnMessage(true, "添加成功！");
            }
            catch (Exception ex)
            {
                return new ReturnMessage(false, ex.Message);
            }
        }


        /// <summary>
        /// 添加数据
        /// </summary>
        /// <param name="newParam"></param>
        /// <param name="SYS_ID"></param>
        /// <returns></returns>
        public ReturnMessage AddNewParams(SYS_PARAMS newParam)
        {
            try
            {
                _dbContext.SYS_PARAMS.Add(newParam);
                _dbContext.SaveChanges();
                return new ReturnMessage(true, "添加成功！");
            }
            catch (Exception ex)
            {
                return new ReturnMessage(false, ex.Message);
            }
        }


        /// <summary>
        /// 
        /// </summary>
        /// <param name="newObj"></param>
        /// <returns></returns>
        public ReturnMessage UpdateParams(SYS_PARAMS newObj)
        {
            try
            {
                var EditParam = _dbContext.SYS_PARAMS.Where(m => m.SYS_ID.Equals(newObj.SYS_ID) && m.PARAM_CODE.Equals(newObj.PARAM_CODE)).FirstOrDefault();
                EditParam.USESTATE = newObj.USESTATE;
                EditParam.PARAM_VALUE = newObj.PARAM_VALUE;
                EditParam.PARAM_DESC = newObj.PARAM_DESC;
                EditParam.PARAM_NAME = newObj.PARAM_NAME;
                _dbContext.SaveChanges();
                return new ReturnMessage(true, "修改成功！");
            }
            catch (Exception ex)
            {
                return new ReturnMessage(false, ex.Message);
            }
        }


        /// <summary>
        /// 删除数据
        /// </summary>
        /// <param name="seleRow"></param>
        /// <returns></returns>
        public ReturnMessage DeleteParams(string Id)
        {
            try
            {
                var seleRow = _dbContext.SYS_PARAMS.Where(m => m.SYS_PARAM_ID.Equals(Id)).FirstOrDefault();
                _dbContext.Entry(seleRow).State = EntityState.Deleted;
                _dbContext.SaveChanges();
                return new ReturnMessage(true, "删除成功！");
            }
            catch (Exception ex)
            {
                return new ReturnMessage(false, ex.Message);
            }
        }

    
        /// <summary>
        /// 
        /// </summary>
        /// <param name="newObj"></param>
        /// <returns></returns>
        public ReturnMessage UpdateParamclass(SYS_PARAM_CLASS newObj)
        {
            try
            {
                _dbContext.Entry(newObj).State = EntityState.Modified;
                _dbContext.SaveChanges();
                return new ReturnMessage(true, "修改成功！");
            }
            catch (Exception ex)
            {
                return new ReturnMessage(false, ex.Message);
            }
        }
    }
}
