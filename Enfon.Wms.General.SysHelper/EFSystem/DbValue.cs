using System;
using System.Linq;
using Enfon.EntityDataModel;
using System.Data.SqlClient;
using System.Data;
using Enfon.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace Enfon.General.SysHelper
{
    public interface IDbValue
    {
        string GetSeqNum(string seqType, string seqModel);
        string GetSeqNum(string seqType);
        string GetSeqNum_old(string seqType);

        //获取主键
        ReturnMessage GetUniqueID(string seqType, out string primaryKey);
        //获取数据库时间
        DateTime GetDbTime();
    }
    public class DbValue: IDbValue
    {

        public DbValue(DBEntities dbContext, IOptionsMonitor<AppSettings> appSettings)
        {
            _dbContext = dbContext;
            _appSettings = appSettings.CurrentValue;
        }
        private AppSettings _appSettings;
        private DBEntities _dbContext;

        /// <summary>
        /// 产生各种类型的唯一序列号（主键）--从源方法中获取
        /// Zhangtie Update in 20161026
        /// </summary>
        /// <param name="seqType">序列号类型</param>
        /// <param name="seqModel">从源方法中获取</param>
        /// <returns></returns>    
        public  string GetSeqNum(string seqType,string seqModel)
        {
            
            SYS_SEQNUM seqNum = _dbContext.SYS_SEQNUM.FirstOrDefault(s => s.SEQTYPE == seqType);
            if (seqNum == null)
                return null;

            
            string format = "";
            for (int ii = 0; ii < seqNum.MAXNUM.ToString().Length; ii++)
                format += "0";

            int newCurrNum = seqNum.CURRNUM + seqNum.ADDNUM;
            if (newCurrNum > seqNum.MAXNUM || newCurrNum < seqNum.MINNUM)
                newCurrNum = seqNum.MINNUM;

            string rtnValue = newCurrNum.ToString(format);
            if (seqNum.HASDATE == "Y")
                rtnValue = DateTime.Now.ToString("yyMMdd") + rtnValue;
            if (string.IsNullOrEmpty(seqNum.STARTCHAR))
                rtnValue = seqNum.STARTCHAR + rtnValue;

            seqNum.CURRNUM = newCurrNum;
            _dbContext.SaveChanges();

            return rtnValue;
        }

        /// <summary>
        /// 获取数据库时间 
        /// Mayunlong add in Kunming on 2018.10.21
        /// </summary>
        /// <returns>数据库时间</returns>
        public DateTime GetDbTime()
        {
            try
            {
                DateTime dbTime = new DateTime();
                //EF Core下不支持SqlQuery()方法
                dbTime = _dbContext.Set<SYS_USER>().Select(s => DateTime.Now).First();
                return dbTime;
            }
            catch
            {
                return new DateTime();
            }
        }

        /// <summary>
        /// 获取主键方法
        ///  Mayunlong add in Kunming on 2018.10.21
        /// </summary>
        /// <param name="seqType">主键类型</param>
        /// <param name="primaryKey">主键值</param>
        /// <returns>执行情况</returns>
        public ReturnMessage GetUniqueID(string seqType, out string primaryKey)
        {
            lock (this)
            {
                try
                {
                    IQueryable<SYS_SEQNUM> seqTypeList = from s in _dbContext.SYS_SEQNUM
                                                         where s.SEQTYPE.Equals(seqType)
                                                         select s;
                    if (seqType == null)
                    {
                        primaryKey = null;
                        return new ReturnMessage(false, "Method:GetPrimaryKey.GetUniqueID;Failure:Parameter \"seqType:" + seqType + "\" is invalid!");
                    }
                    else
                    {
                        SYS_SEQNUM seqInfo = seqTypeList.FirstOrDefault();
                        int newCurrNum = seqInfo.CURRNUM + seqInfo.ADDNUM;
                        //若当前新主键值大于最大值或小于最小值，则折返从头计数
                        if (newCurrNum > seqInfo.MAXNUM || newCurrNum < seqInfo.MINNUM)
                        {
                            primaryKey = seqInfo.MINNUM.ToString();
                        }
                        //否则，取当前新主键
                        else
                        {
                            primaryKey = newCurrNum.ToString();
                        }
                        //主键是否包含头字符串
                        if (!string.IsNullOrEmpty(seqInfo.STARTCHAR))
                        {
                            primaryKey = seqInfo.STARTCHAR + primaryKey;
                        }
                        //主键是否包含日期
                        if (seqInfo.HASDATE == "Y")
                        {
                            primaryKey = GetDbTime().ToString() + primaryKey;
                        }
                        //修改当前主键值
                        seqInfo.CURRNUM = newCurrNum;
                        _dbContext.SaveChanges();
                        return new ReturnMessage(true, "Method:GetPrimaryKey.GetUniqueID;Success:Primary key:" + primaryKey);
                    }
                }
                catch (Exception ex)
                {
                    primaryKey = null;
                    return new ReturnMessage(false, "Method:GetPrimaryKey.GetUniqueID;Exception:" + ex.Message);
                }
            }
        }

        /// <summary>
        /// 产生各种类型的唯一序列号（主键）-从存储过程中获取
        /// Zhangtie Add in 20161026
        /// </summary>
        /// <param name="seqType">序列号类型</param>
        /// <returns></returns>
        public  string GetSeqNum(string seqType)
        {
            var outnum01 = new SqlParameter("@InWarehouseId", _appSettings.WareHouseId);
            var outnum02 = new SqlParameter("@InSeqType", seqType);
            var outnum03 = new SqlParameter("@OutseqStr", "");//与OutSeqNum对调位置后达到根据位数自动补0的效果
            var outnum04 = new SqlParameter("@OutSeqNum", 0);
            var outnum05 = new SqlParameter("@OutMsgId", "");
            var outnum06 = new SqlParameter("@OutMsg", "");
            _dbContext.Database.ExecuteSqlCommand("SP_GETSEQNUM(@p0,@p1,@p2,@p3,@p4,@p5)", parameters: new[] { outnum01, outnum02, outnum03, outnum04, outnum05, outnum06});

            return outnum03.Value.ToString();
        }

        /// <summary>
        /// 产生各种类型的唯一序列号（主键）-从存储过程中获取
        /// Zhangtie Add in 20161026
        /// </summary>
        /// <param name="seqType">序列号类型</param>
        /// <returns></returns>
        public string GetSeqNum_old(string seqType)
        {
            string rtnValue = null;
            SqlParameter[] parameters = {
                new SqlParameter("@InWarehouseId", _appSettings.WareHouseId),
                new SqlParameter("@InSeqType", seqType),
                new SqlParameter("@OutSeqNum", SqlDbType.Int),
                new SqlParameter("@OutseqStr", SqlDbType.VarChar,32),
                new SqlParameter("@OutMsgid", SqlDbType.VarChar,32),
                new SqlParameter("@OutMsg", SqlDbType.VarChar,256) };

            for (int i = 2; i < 6; i++)
            {
                parameters[i].Direction = ParameterDirection.Output;
            }
            using (var cmd = _dbContext.Database.GetDbConnection().CreateCommand())
            {
                cmd.CommandText = "SP_GETSEQNUM";
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddRange(parameters);
                _dbContext.Database.OpenConnection();
                var r = cmd.ExecuteNonQuery();
                _dbContext.Database.CloseConnection();
                rtnValue = parameters[3].Value.ToString();
            }
            return rtnValue;
        }

    }
}
