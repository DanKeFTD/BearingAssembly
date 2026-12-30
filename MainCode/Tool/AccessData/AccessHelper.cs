using System;
using System.Collections.Generic;
using System.Data;
using System.Data.OleDb;
using System.Text;
using System.Windows.Forms;
using System.IO;

namespace Tool
{
    public class AccessHelper
    {
        protected static OleDbConnection conn = new OleDbConnection();
        protected static OleDbCommand comm = new OleDbCommand();
        public AccessHelper()
        {
        }
        /// <summary>
        /// 打开数据库
        /// </summary>
        public void openConnection()
        {
            if (conn.State == ConnectionState.Closed)
            {
                string connectionString = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Application.StartupPath + "\\Data.accdb ;";
                conn.ConnectionString = connectionString;
                comm.Connection = conn;

                try
                {
                    conn.Open();
                }
                catch (Exception e)
                {
                    throw new Exception(e.Message);
                }
            }
        }

        /// <summary>
        /// datatable
        /// </summary>
        /// <param name="sqlstr"></param>
        /// <returns></returns>
        public DataTable GetDataTable(string sqlstr)
        {
            DataTable dt = new DataTable();
            OleDbDataAdapter da = new OleDbDataAdapter();
            try
            {
                openConnection();
                comm.CommandType = CommandType.Text;
                comm.CommandText = sqlstr;
                da.SelectCommand = comm;
                da.Fill(dt);
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }
            return dt;
        }
        /// <summary>
        /// 返回指定sql语句的datatable
        /// </summary>
        /// <param name="sqlstr"></param>
        /// <param name="dt"></param>
        //public void GetDataTable(string sqlstr, ref DataTable dt)
        //{
        //    OleDbDataAdapter da = new OleDbDataAdapter();
        //    try
        //    {
        //        openConnection();
        //        comm.CommandType = CommandType.Text;
        //        comm.CommandText = sqlstr;
        //        da.SelectCommand = comm;
        //        da.Fill(dt);
        //    }
        //    catch (Exception e)
        //    {
        //        throw new Exception(e.Message);
        //    }
        //}

        //public int Excute(string sqlstr)
        //{
        //    int count = -1;

        //    try
        //    {
        //        openConnection();
        //        comm.CommandType = CommandType.Text;
        //        comm.CommandText = sqlstr;
        //        count = comm.ExecuteNonQuery();
        //    }
        //    catch (Exception e)
        //    {
        //        throw new Exception(e.Message);
        //    }

        //    return count;
        //}

        /// <summary>
        /// 执行sql语句
        /// </summary>
        /// <param name="sqlstr"></param>
        //public int Excute(List<string> sqlstr)
        //{
        //    int count = -1;
        //    OleDbTransaction trans = null;

        //    try
        //    {
        //        openConnection();
        //        trans = conn.BeginTransaction();
        //        comm.CommandType = CommandType.Text;
        //        comm.Transaction = trans;

        //        foreach (String str in sqlstr)
        //        {
        //            comm.CommandText = str;
        //            comm.ExecuteNonQuery();
        //            count++;
        //        }
        //        trans.Commit();
        //    }
        //    catch (Exception e)
        //    {
        //        if (trans != null) trans.Rollback();
        //        throw new Exception(e.Message);
        //    }
        //    return count;
        //}

        //public bool DeleteData(string sqlstr)//删除表
        //{
        //    bool deleteok = false;
        //    openConnection();
        //    try
        //    {
        //        Excute(sqlstr);
        //        deleteok = true;
        //    }
        //    catch
        //    {
        //        deleteok = false;
        //        MessageBox.Show("ERROR");
        //    }
        //    return deleteok;
        //}



        //public bool SaveData(string sqlstr, string path)//保存数据
        //{
        //    bool saveok = false;
        //    DataTable dt = GetDataTable(sqlstr);
        //    if (dt.Rows.Count > 0)
        //    {
        //        try
        //        {
        //            string FileName = "" + path + "\\" + System.DateTime.Now.ToString("yyyy-MM-dd-HH-mm-ss") + ".xls";
        //            FileStream objFileStream;
        //            StreamWriter objStreamWriter;
        //            string strline = "";
        //            objFileStream = new FileStream(FileName, FileMode.OpenOrCreate, FileAccess.Write);
        //            objStreamWriter = new StreamWriter(objFileStream, System.Text.Encoding.Unicode);

        //            for (int i = 0; i < dt.Rows.Count; i++)
        //            {
        //                for (int j = 0; j < dt.Columns.Count; j++)
        //                {
        //                    strline = strline + dt.Rows[i][j].ToString() + Convert.ToChar(9);//加上Tab键
        //                }
        //                objStreamWriter.WriteLine(strline);
        //                strline = "";
        //            }

        //            objStreamWriter.Close();
        //            objFileStream.Close();
        //            conn.Close();
        //            saveok = true;
        //        }
        //        catch
        //        {
        //            saveok = false;
        //            MessageBox.Show("ERROR");
        //        }
        //    }
        //    return saveok;
        //}


        /// <summary>
        /// 
        /// </summary>
        /// <param name="sqlstr"></param>
        /// <param name="path"></param>
        /// <returns></returns>
        //记录错误日志
        //public static void WriteLog(string strErrCode)
        //{
        //    try
        //    {
        //        string strTempPath = AppDomain.CurrentDomain.BaseDirectory.ToString() + "\\Log";
        //        if (!Directory.Exists(strTempPath))
        //        {
        //            Directory.CreateDirectory(strTempPath);
        //        }
        //        string strFileName = strTempPath + "\\ErrorLog" + System.DateTime.Now.ToString("yyyyMMdd") + ".txt";
        //        StreamWriter sw = File.AppendText(strFileName);
        //        sw.WriteLine(System.DateTime.Now.ToString() + "," + strErrCode);
        //        sw.Flush();
        //        sw.Close();
        //    }
        //    catch
        //    {
        //        return;
        //    }
        //}
    }
}
