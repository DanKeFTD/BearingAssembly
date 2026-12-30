using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using System.Data;
using System.Windows.Forms;
using System.IO;
using OfficeOpenXml; // EPPlus核心命名空间
namespace Tool
{
    public class SqlServerData
    {

        SqlConnection conn = new SqlConnection();
        SqlCommand comm = new SqlCommand();
        string connectionString;
        public SqlServerData()
        {
            string strConnect = "Data Source=.;Initial Catalog=LensAssmblyDB;User ID=sa;Password=1";
            connectionString = strConnect;
        }
        private bool openConnection()
        {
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

        public DataTable GetDataTable(string sql, out bool bRet)   //查询并返回一个类型datatable
        {
            DataTable dt = new DataTable();
            SqlDataAdapter da = new SqlDataAdapter();
            try
            {
                openConnection();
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
            SqlDataAdapter da = new SqlDataAdapter();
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
                bRet = true;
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


        public bool Excute2(string sql, Dictionary<string, object> parameters, out bool bRet)
        {
            bRet = false;
            try
            {

                openConnection();
                comm.CommandText = sql;
                comm.Parameters.Clear(); // 清除之前的参数
                // 添加参数到命令对象
                foreach (var parameter in parameters)
                {
                    comm.Parameters.AddWithValue(parameter.Key, parameter.Value);
                }
                // 执行非查询语句
                int rowsAffected = comm.ExecuteNonQuery();
                bRet = rowsAffected > 0;
                return bRet;

            }
            catch (Exception ex)
            {
                // 处理异常，例如记录日志
                Console.WriteLine($"执行 SQL 语句出错: {ex.Message}");
                return false;

            }
            finally
            {

                closeConnection();

            }
        }


        public async Task<bool> Excute2Async(string sql, Dictionary<string, object> parameters)
        {
           bool  bRet = false;
            try
            {
                //await openConnectionAsync(); // 确保有异步的连接打开方法

                openConnection();
                comm.CommandText = sql;
                comm.Parameters.Clear(); // 清除之前的参数

                // 添加参数到命令对象
                foreach (var parameter in parameters)
                {
                    comm.Parameters.AddWithValue(parameter.Key, parameter.Value);
                }

                // 执行异步非查询语句
                int rowsAffected = await comm.ExecuteNonQueryAsync();
                bRet = rowsAffected > 0;
                return true; // 表示执行过程无异常
            }
            catch (Exception ex)
            {
                // 处理异常，例如记录日志
                Console.WriteLine($"执行 SQL 语句出错: {ex.Message}");
                return false; // 表示执行过程出现异常
            }
            finally
            {
                closeConnection(); // 关闭连接可以保持同步，也可以实现异步版本
            }
        }

        // 需要添加异步打开连接的方法
        private async Task openConnectionAsync()
        {
            if (conn.State != System.Data.ConnectionState.Open)
            {
                await conn.OpenAsync(); // 使用异步打开连接
            }
        }

        public bool SaveData2(string sqlstr, string path, string Savename)//查询并保存数据
        {
            try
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
            catch (Exception ex)
            {

                return false;
            }




        }



        /// <summary>
        /// 查询SQL数据并导出为Excel文件（自动适配列宽）
        /// </summary>
        /// <param name="sqlstr">查询SQL语句</param>
        /// <param name="path">导出文件保存路径</param>
        /// <param name="Savename">导出文件前缀名称</param>
        /// <returns>导出成功返回true，失败返回false</returns>
        public bool SaveData(string sqlstr, string path, string Savename)
        {
            // 初始化返回结果
            bool isSaveSuccess = false;

            try
            {
                // 1. 执行SQL查询获取数据
                bool isQuerySuccess = false;
                DataTable dataTable = GetDataTable(sqlstr, out isQuerySuccess);

                // 2. 检查查询结果有效性
                if (!isQuerySuccess || dataTable == null || dataTable.Rows.Count == 0)
                {
                    //MessageBox.Show("查询失败或无数据可导出！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return false;
                }

                try
                {
                    // 3. 拼接导出文件路径（避免路径拼接错误）
                    string fileName = Path.Combine(path, $"{Savename}_{DateTime.Now:yyyy-MM-dd-HH-mm-ss}.xlsx");

                    // 5. 创建Excel包并写入数据（using自动释放资源）
                    using (ExcelPackage excelPackage = new ExcelPackage())
                    {
                        // 5.1 添加工作表并命名
                        ExcelWorksheet worksheet = excelPackage.Workbook.Worksheets.Add("数据导出");

                        // 5.2 写入表头（第一行）
                        for (int colIndex = 0; colIndex < dataTable.Columns.Count; colIndex++)
                        {
                            // Excel行列索引从1开始，表头加粗提升可读性
                            worksheet.Cells[1, colIndex + 1].Value = dataTable.Columns[colIndex].ColumnName;
                            worksheet.Cells[1, colIndex + 1].Style.Font.Bold = true;
                        }

                        // 5.3 写入数据行（从第二行开始）
                        for (int rowIndex = 0; rowIndex < dataTable.Rows.Count; rowIndex++)
                        {
                            for (int colIndex = 0; colIndex < dataTable.Columns.Count; colIndex++)
                            {
                                // 行：rowIndex+2（跳过表头），列：colIndex+1
                                worksheet.Cells[rowIndex + 2, colIndex + 1].Value = dataTable.Rows[rowIndex][colIndex].ToString();
                            }
                        }

                        // 5.4 核心：自动适配所有列宽（解决手动拖动问题）
                        worksheet.Cells.AutoFitColumns();

                        // 5.5 保存Excel文件
                        FileInfo excelFile = new FileInfo(fileName);
                        excelPackage.SaveAs(excelFile);
                    }

                    // 6. 关闭数据库连接（建议移到GetDataTable内统一管理）
                    conn?.Close();

                    // 7. 标记导出成功
                    isSaveSuccess = true;
                    //MessageBox.Show($"数据导出成功！\n文件路径：{fileName}", "成功", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception exportEx)
                {
                    // 导出环节异常捕获
                    isSaveSuccess = false;
                   // MessageBox.Show($"Excel导出失败：{exportEx.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                // 整体流程异常捕获
                isSaveSuccess = false;
                //MessageBox.Show($"程序执行异常：{ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            return isSaveSuccess;
        }





    }
}
