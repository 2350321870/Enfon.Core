using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace Enfon.Common
{
    public static class LoginService
    {
        /// <summary>
        /// 写入调试日志
        /// </summary>
        /// <param name="strLog">日志信息</param>
        public static void WriteLog(string strLog)
        {
            try
            {
                string sFilePath = "..\\EnfonProgram\\WMS日志\\" + DateTime.Now.ToString("yyyyMM");
                string sFileName = DateTime.Now.ToString("dd") + "日.log";
                sFileName = sFilePath + "\\" + sFileName; //文件的绝对路径
                if (!Directory.Exists(sFilePath))//验证路径是否存在
                {
                    Directory.CreateDirectory(sFilePath);
                    //不存在则创建
                }
                FileStream fs;
                StreamWriter sw;
                if (System.IO.File.Exists(sFileName))
                //验证文件是否存在，有则追加，无则创建
                {
                    fs = new FileStream(sFileName, FileMode.Append, FileAccess.Write);
                }
                else
                {
                    fs = new FileStream(sFileName, FileMode.Create, FileAccess.Write);
                }
                sw = new StreamWriter(fs);
                sw.WriteLine(DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss") + "   ---   " + strLog);
                sw.Close();
                fs.Close();
            }
            catch { }
        }
    }
}
