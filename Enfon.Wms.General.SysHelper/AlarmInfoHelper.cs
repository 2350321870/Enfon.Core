using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Text;
using Enfon.Common;
using Microsoft.Extensions.Configuration;

namespace Enfon.Wms.General.SysHelper
{
    public interface IAlarmInfoHelper
    {
        DataSet GetAlarmInfo(string sqlStr);
    }

    public class AlarmInfoHelper: IAlarmInfoHelper
    {

        public DataSet GetAlarmInfo(string sqlStr)
        {
            SqlConnection conn = new SqlConnection(SystemInfo.sqlServerConnStr);
            SqlCommand cmd = new SqlCommand()
            {
                Connection = conn,
                CommandText = sqlStr
            };
            conn.Open();
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataSet ds = new DataSet();
            da.Fill(ds);
            conn.Close();
            return ds;

        }


    }
}
