using Enfon.Common;
using Microsoft.Extensions.Configuration;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Data.SqlClient;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace Enfon.EntityDataModel
{
    /// <summary>
    /// 定义SQL访问接口。
    /// </summary>
    public interface IDBHelper
    {
        /// <summary>
        /// 定义函数，执行SQL语句，返回受影响的行数。
        /// </summary>
        /// <param name="sqlText"></param>
        /// <param name="ps"></param>
        /// <returns></returns>
        int ExecNonQuery(string sqlText, params SqlParameter[] ps);

        /// <summary>
        /// 定义函数，执行sql语句，返回查询结果。
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="sqlText"></param>
        /// <param name="ps"></param>
        /// <returns></returns>
        List<T> ExecReader<T>(string sqlText, params SqlParameter[] ps)
            where T : new();

        DataTable ExecuteDataTable(string sqlText);

    }

    /// <summary>
    /// 定义SQL访问具体实现类。
    /// </summary>
    public class DBHelper : IDBHelper
    {
        private readonly string _connStr;
        private readonly string _mysqlString;


        public DBHelper(IConfiguration config)
        {
            _connStr = SystemInfo.sqlServerConnStr;
            _mysqlString = config.GetSection("ConnectionStrings").GetSection("MysqlUser").Value;
            if (!_mysqlString.Contains("huawei_db"))
            {
                _mysqlString = DESHelper.MD5Decrypt(_mysqlString);
            }
        }
        

        public static string connStr = string.Empty;

        #region 执行增删改操作  返回受影响行数
        public int ExecNonQuery(string sqlText, params SqlParameter[] ps)
        {
            int row = 0;
            try
            {
                using (SqlConnection conn = new SqlConnection(_connStr))
                {
                    SqlCommand cmd = new SqlCommand(sqlText, conn);
                    cmd.Parameters.AddRange(ps);
                    conn.Open();
                    row = cmd.ExecuteNonQuery();
                }
            }
            catch (SqlException sqlex) { throw sqlex; }
            catch (Exception ex) { throw ex; }
            return row;
        }
        #endregion


        #region 执行SQL语句，以List集合的方式返回结果集
        public List<T> ExecReader<T>(string sqlText, params SqlParameter[] ps)
            where T : new()
        {
            using (SqlConnection conn = new SqlConnection(_connStr))
            {
                SqlCommand cmd = new SqlCommand(sqlText, conn);
                conn.Open();
                cmd.Parameters.AddRange(ps);
                SqlDataReader reader = cmd.ExecuteReader();//当此reader对象被关闭时,它关联的连接对象也将被关闭                

                Type t = typeof(T);
                PropertyInfo[] pros = t.GetProperties();
                List<T> r = new List<T>();
                while (reader.Read())
                {
                    T one = new T();
                    for (int i = 0; i < pros.Length; i++)
                    {
                        if (pros[i].CanWrite)
                        {
                            string name = pros[i].Name;
                            object o = reader[name];
                            pros[i].SetValue(one, Convert.ChangeType(o, pros[i].PropertyType), null);
                        }
                    }
                    r.Add(one);
                }
                return r;
            }

        }
        #endregion

        public DataTable ExecuteDataTable(string sqlText)
        {
            using (MySqlConnection conn = new MySqlConnection(_mysqlString))
            {
                using (MySqlDataAdapter adapter = new MySqlDataAdapter(sqlText, conn))
                {
                    DataTable dt = new DataTable();
                    conn.Open();
                    adapter.Fill(dt);
                    return dt;
                }
            }
        }
    }
}
