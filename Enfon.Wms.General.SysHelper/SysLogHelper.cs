using Enfon.Common;
using Enfon.EntityDataModel;
using Enfon.General.SysHelper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;

namespace Enfon.Wms.General.SysHelper
{
    /// <summary>
    /// 定义接口写入系统日志。
    /// </summary>
    public interface ISysLogHelper
    {
        ReturnMessage WriteLog(SYS_LOG log);

        string GetNetIP();

    }

    /// <summary>
    /// 写入系统日志实现。
    /// </summary>
    public class SysLogHelper : ISysLogHelper
    {
        private IDbValue _dbValue;
        private DBEntities _dbContext;
        private readonly object m_syncLock = new object();

        /// <summary>
        /// 构造函数
        /// </summary>
        public SysLogHelper(IDbValue dbValue, DBEntities dbContext)
        {
            this._dbValue = dbValue;
            this._dbContext = dbContext;
        }

        /// <summary>
        /// 写入系统日志。
        /// </summary>
        /// <param name="log">日志上下文</param>
        /// <returns></returns>
        public ReturnMessage WriteLog(SYS_LOG log)
        {
            lock (m_syncLock)
            {
                try
                {
                    string logId = "";
                    _dbValue.GetUniqueID("MaterialId", out logId);

                    log.LOG_ID = logId;
                    log.DATE_LOG = _dbValue.GetDbTime();

                    _dbContext.SYS_LOG.Add(log);
                    _dbContext.SaveChanges();
                    return new ReturnMessage() { isSuccess = true, Messgaes = "" };
                }
                catch (Exception ex)
                {
                    return new ReturnMessage() { isSuccess = false, Messgaes = "" };
                }
            }
        }

        /// <summary>
        /// 获取本机ip地址
        /// </summary>
        public string GetNetIP()
        {
            string ip = "";
            string hostName = Dns.GetHostName();
            ip = Dns.GetHostEntry(hostName).AddressList.FirstOrDefault(d => d.AddressFamily.ToString().Equals("InterNetwork")).ToString();
            return ip;
        }
    }
}
