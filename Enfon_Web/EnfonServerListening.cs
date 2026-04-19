using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Enfon.Common;

namespace Enfon_Web
{
    public class EnfonServerListening
    {

        private Task m_listeningTask;
        private readonly ManualResetEventSlim m_waitEvent;

        #region Ctors

        /// <summary>
        /// 构造函数。
        /// </summary>
        public EnfonServerListening()
        {
            this.m_waitEvent = new ManualResetEventSlim(false);
        }

        #endregion

        /// <summary>
        /// 监听线程启动方法。
        /// </summary>
        /// <returns>方法执行情况。</returns>
        public ReturnMessage OnStartListening()
        {
            this.m_waitEvent.Reset();
            this.m_listeningTask = new Task(WcsServerListening);
            this.m_listeningTask.Start();
            return new ReturnMessage(true, "服务监视线程已启动！");
        }

        #region Private Methods

        /// <summary>
        /// WCS服务监听方法。
        /// </summary>
        private static void WcsServerListening()
        {

        }

        #endregion
    }
}
