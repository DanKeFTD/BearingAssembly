using System;
using System.Collections.Generic;
using System.Data;
using System.Data.OleDb;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Tool
{
    public class AccessData
    {
        OleDbConnection conn = new OleDbConnection();
        OleDbCommand comm = new OleDbCommand();
        string connectionString;


        public AccessData()
        {
           
        }

        public AccessData(string ConnectString)
        {
            connectionString = ConnectString;
        }

        private bool openConnection()
        {
            string connectionString = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Application.StartupPath + "\\Data.accdb;";
            conn.ConnectionString = connectionString;
            comm.Connection = conn;
            try
            {
                conn.Open();
                return true;
            }
            catch (Exception e)
            {
                return false;
            }
        }
        private void closeConnection()    //数据库释放资源
        {
            if (conn.State == ConnectionState.Open)
            {
                conn.Close();
                conn.Dispose();
                comm.Dispose();
            }
        }

        public DataTable GetDataTable(string sql,out bool bRet)   //查询并返回一个类型datatable
        {
            DataTable dt = new DataTable();
            OleDbDataAdapter da = new OleDbDataAdapter();
            openConnection();
            try
            {
                comm.CommandType = CommandType.Text;
                comm.CommandText = sql;
                da.SelectCommand = comm;
                da.Fill(dt);
            }
            catch (Exception e)
            {
                bRet = false;
            }
            finally
            {
                closeConnection();
                bRet = true;
            }
            return dt;
        }

        public DataSet GetDataSet(string sql, out bool bRet)  //查询并返回一个类型datataset
        {
            DataSet ds = new DataSet();
            OleDbDataAdapter da = new OleDbDataAdapter();
            openConnection();
            try
            {
                comm.CommandType = CommandType.Text;
                comm.CommandText = sql;
                da.SelectCommand = comm;
                da.Fill(ds);
            }
            catch (Exception e)
            {
                bRet = false;
            }
            finally
            {
                closeConnection();
                bRet = true;
            }
            return ds;
        }
        public int Excute(string sql, out bool bRet)   //增加删除修改
        {
            int count = -1;
            try
            {
                openConnection();
                comm.CommandType = CommandType.Text;
                comm.CommandText = sql;
                count = comm.ExecuteNonQuery();
            }
            catch (Exception e)
            {
                bRet = false;
            }
            finally
            {
                closeConnection();
                bRet = true;
            }
            return count;
        }

        public object ExcuteScalar(string sql, out bool bRet)   //查询并返回一个对象
        {
            object obj = null;
            try
            {
                openConnection();
                comm.CommandType = CommandType.Text;
                comm.CommandText = sql;
                obj = comm.ExecuteScalar();
            }
            catch (Exception e)
            {
                bRet = false;
            }
            finally
            {
                closeConnection();
                bRet = true;
            }
            return obj;
        }


        public bool SaveData(string sqlstr, string path, string Savename)//查询并保存数据
        {
            bool saveok = false;
            bool bRet = false;
            DataTable dt = GetDataTable(sqlstr, out bRet);
            if (dt.Rows.Count > 0)
            {
                try
                {
                    string FileName = "" + path + "\\" + Savename + System.DateTime.Now.ToString("yyyy-MM-dd-HH-mm-ss") + ".xls";
                    FileStream objFileStream;
                    StreamWriter objStreamWriter;
                    string strline = "";
                    objFileStream = new FileStream(FileName, FileMode.OpenOrCreate, FileAccess.Write);
                    objStreamWriter = new StreamWriter(objFileStream, System.Text.Encoding.Unicode);
                    for (int j = 0; j < dt.Columns.Count; j++)
                    {
                        strline = strline + dt.Columns[j].ColumnName.ToString() + Convert.ToChar(9);
                    }
                    objStreamWriter.WriteLine(strline);
                    strline = "";

                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        for (int j = 0; j < dt.Columns.Count; j++)
                        {
                            strline = strline + dt.Rows[i][j].ToString() + Convert.ToChar(9);//加上Tab键
                        }
                        objStreamWriter.WriteLine(strline);
                        strline = "";
                    }

                    objStreamWriter.Close();
                    objFileStream.Close();
                    conn.Close();
                    saveok = true;
                }
                catch
                {
                    saveok = false;
                    MessageBox.Show("ERROR");
                }
            }
            return saveok;
        }












    }
}
