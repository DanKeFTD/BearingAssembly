using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
using DevComponents.DotNetBar.Controls;
using DevComponents.DotNetBar;

namespace AttachMachine
{
    public class SaveData
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="dgw">表格</param>
        /// <param name="FileName">文件名称（并非全路径）</param>
        /// <param name="FolderPath">文件夹全路径</param>
        /// <returns></returns>
        public static bool SaveDataGridToCSV(DataGridViewX dgw, string FileName, string 一级FolderName, string 二级FolderName)
        {
            try
            {
                //判断一级文件夹是否存在
                string str一级文件夹 = 一级FolderName;
                if (!Directory.Exists(str一级文件夹))
                {
                    Directory.CreateDirectory(str一级文件夹);
                }
                //判断二级文件夹是否存在
                string str二级文件夹 = str一级文件夹 + "\\" + 二级FolderName;
                if (!Directory.Exists(str二级文件夹))
                {
                    Directory.CreateDirectory(str二级文件夹);
                }
                //判断三级文件夹是否存在（以日期命名）
                string str三级文件夹 = str二级文件夹 + "\\" + DateTime.Now.Year.ToString() + "-" + DateTime.Now.Month.ToString() +"-"+ DateTime.Now.Day.ToString();
                if (Directory.Exists(str三级文件夹) == false)
                {
                    Directory.CreateDirectory(str三级文件夹);
                }

                StringBuilder strBulider = new StringBuilder();
                string str = "";
                //写标题     
                for (int index = 0; index < dgw.ColumnCount; index++)
                {
                    if (index > 0)
                    {
                        //str += "\t";  //制表符
                        str += ",";   //csv表格中，使用","来作为 间隔符
                    }
                    str += dgw.Columns[index].HeaderText;   
                }
                strBulider.Append(str);
                strBulider.AppendLine();

                //写内容   
                for (int j = 0; j < dgw.Rows.Count; j++)
                {
                    //if((string)dgw.Rows[j].Cells[5].Value == "ManualNoMat" || (string)dgw.Rows[j].Cells[5].Value == "DetectNoMat")

                    if ((string)dgw.Rows[j].Cells[5].Value != "MP" && (string)dgw.Rows[j].Cells[5].Value != "NPI" && (string)dgw.Rows[j].Cells[5].Value != "DOE")
                    {
                        continue;   //跳出当前循环
                    }

                    string tempStr = "";
                    for (int k = 0; k < dgw.Columns.Count; k++)
                    {
                        if (k > 0)
                        {
                            //tempStr += "\t";
                            tempStr += ",";
                        }
                        if (dgw.Rows[j].Cells[k].Value != null)
                        {
                            tempStr += dgw.Rows[j].Cells[k].Value.ToString();
                        }
                        else
                        {
                            tempStr += "";
                        }  
                    }
                    strBulider.Append(tempStr);
                    strBulider.AppendLine();
                }
                //创建文件
                string StrFilePath = str三级文件夹 + "\\" + FileName;
                File.WriteAllText(StrFilePath, strBulider.ToString(), System.Text.Encoding.GetEncoding("gb2312"));
                //清空dgv
                //dgw.Rows.Clear();
                ////打开文件
                //System.Diagnostics.Process.Start(FileName);
                return true;
            }
            catch(Exception ex)
            {
                return false;
            }
        }

        public static bool SaveDataGridToCSVEx(DataGridViewX dgw, string FileName, string 一级FolderName, string 二级FolderName)
        {
            try
            {
                //判断一级文件夹是否存在
                string str一级文件夹 = 一级FolderName;
                if (!Directory.Exists(str一级文件夹))
                {
                    Directory.CreateDirectory(str一级文件夹);
                }
                //判断二级文件夹是否存在
                string str二级文件夹 = str一级文件夹 + "\\" + 二级FolderName;
                if (!Directory.Exists(str二级文件夹))
                {
                    Directory.CreateDirectory(str二级文件夹);
                }
                //判断三级文件夹是否存在（以日期命名）
                string str三级文件夹 = str二级文件夹 + "\\" + DateTime.Now.Year.ToString() + "-" + DateTime.Now.Month.ToString() + "-" + DateTime.Now.Day.ToString();
                if (Directory.Exists(str三级文件夹) == false)
                {
                    Directory.CreateDirectory(str三级文件夹);
                }

                StringBuilder strBulider = new StringBuilder();
                string str = "";
                //写标题     
                for (int index = 0; index < dgw.ColumnCount; index++)
                {
                    if (index > 0)
                    {
                        //str += "\t";  //制表符
                        str += ",";   //csv表格中，使用","来作为 间隔符
                    }
                    str += dgw.Columns[index].HeaderText;
                }
                strBulider.Append(str);
                strBulider.AppendLine();

                //写内容   
                for (int j = 0; j < dgw.Rows.Count; j++)
                {
                    //if ((string)dgw.Rows[j].Cells[5].Value != "Normal")
                    //{
                    //    continue;   //跳出当前循环
                    //}

                    string tempStr = "";
                    for (int k = 0; k < dgw.Columns.Count; k++)
                    {
                        if (k > 0)
                        {
                            //tempStr += "\t";
                            tempStr += ",";
                        }
                        if (dgw.Rows[j].Cells[k].Value != null)
                        {
                            tempStr += dgw.Rows[j].Cells[k].Value.ToString();
                        }
                        else
                        {
                            tempStr += "";
                        }
                    }
                    strBulider.Append(tempStr);
                    strBulider.AppendLine();
                }
                //创建文件
                string StrFilePath = str三级文件夹 + "\\" + FileName;
                File.WriteAllText(StrFilePath, strBulider.ToString(), System.Text.Encoding.GetEncoding("gb2312"));
                //清空dgv
                //dgw.Rows.Clear();
                ////打开文件
                //System.Diagnostics.Process.Start(FileName);
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public static bool SaveDataGridToCSVEx(DataGridViewX dgw, string FileName, string FolderPath)
        {
            //SaveFileDialog saveFileDialog = new SaveFileDialog();
            //saveFileDialog.Filter = "Execl   files   (*.xls)|*.xls";
            //saveFileDialog.FilterIndex = 0;
            //saveFileDialog.RestoreDirectory = true;
            //saveFileDialog.CreatePrompt = true;
            //saveFileDialog.Title = "导出Excel文件到";

            //DateTime now = DateTime.Now;
            //saveFileDialog.FileName = "D:\\" + now.Year.ToString().PadLeft(2)
            //+ now.Month.ToString().PadLeft(2, '0')
            //+ now.Day.ToString().PadLeft(2, '0') + "-"
            //+ now.Hour.ToString().PadLeft(2, '0')
            //+ now.Minute.ToString().PadLeft(2, '0')
            //+ now.Second.ToString().PadLeft(2, '0');

            //saveFileDialog.ShowDialog();

            //Stream myStream;
            //myStream = saveFileDialog.OpenFile();

            try
            {
                if (Directory.Exists(FolderPath) == false)
                {
                    Directory.CreateDirectory(FolderPath);
                }

                //创建新的文件夹
                string strPathDate;
                strPathDate = DateTime.Now.Year.ToString() + "-" + DateTime.Now.Month.ToString() + "-" + DateTime.Now.Day.ToString();
                if (Directory.Exists(strPathDate) == false)
                {
                    Directory.CreateDirectory(strPathDate);
                }

                FileStream myFileStream = new FileStream(FolderPath + FileName, FileMode.Append);
                StreamWriter sw = new StreamWriter(myFileStream, System.Text.Encoding.GetEncoding("gb2312"));
                string str = "";

                //写标题     
                for (int i = 0; i < dgw.ColumnCount; i++)
                {
                    if (i > 0)
                    {
                        str += ",";  //制表符
                    }
                    str += dgw.Columns[i].HeaderText;
                }
                sw.WriteLine(str);
                //写内容   
                for (int j = 0; j < dgw.Rows.Count; j++)
                {
                    string tempStr = "";
                    for (int k = 0; k < dgw.Columns.Count; k++)
                    {
                        if (k > 0)
                        {
                            tempStr += ",";
                        }
                        if (dgw.Rows[j].Cells[k].Value != null)
                        {
                            tempStr += dgw.Rows[j].Cells[k].Value.ToString();
                        }
                        //else
                        //{
                        //    tempStr += " ";
                        //}
                    }
                    sw.WriteLine(tempStr);
                }
                sw.Close();
                myFileStream.Close();
                return true;
            }
            catch (Exception ex)
            {
                return false;
                //MessageBox.Show(ex.ToString());
            }
        }

        public static bool SaveDataGridToExcel(DataGridViewX dgw, string FileName, string FolderPath)
        {
            //SaveFileDialog saveFileDialog = new SaveFileDialog();
            //saveFileDialog.Filter = "Execl   files   (*.xls)|*.xls";
            //saveFileDialog.FilterIndex = 0;
            //saveFileDialog.RestoreDirectory = true;
            //saveFileDialog.CreatePrompt = true;
            //saveFileDialog.Title = "导出Excel文件到";

            //DateTime now = DateTime.Now;
            //saveFileDialog.FileName = "D:\\" + now.Year.ToString().PadLeft(2)
            //+ now.Month.ToString().PadLeft(2, '0')
            //+ now.Day.ToString().PadLeft(2, '0') + "-"
            //+ now.Hour.ToString().PadLeft(2, '0')
            //+ now.Minute.ToString().PadLeft(2, '0')
            //+ now.Second.ToString().PadLeft(2, '0');

            //saveFileDialog.ShowDialog();

            //Stream myStream;
            //myStream = saveFileDialog.OpenFile();

            try
            {
                if (Directory.Exists(FolderPath) == false)
                {
                    Directory.CreateDirectory(FolderPath);
                }     
                //创建新的文件夹
                string strFolderPathDate;
                strFolderPathDate = FolderPath + "\\" + DateTime.Now.Year.ToString() + "-" + DateTime.Now.Month.ToString() + "-" + DateTime.Now.Day.ToString();            
                if (Directory.Exists(strFolderPathDate) == false)
                {
                    Directory.CreateDirectory(strFolderPathDate);
                }

                string strAllPath = strFolderPathDate + "\\" + FileName;
                FileStream myFileStream = new FileStream(strAllPath, FileMode.Append);
                StreamWriter sw = new StreamWriter(myFileStream, System.Text.Encoding.GetEncoding("gb2312"));
                string str = "";

                //写标题     
                for (int i = 0; i < dgw.ColumnCount; i++)
                {
                    if (i > 0)
                    {
                        str += "\t";  //制表符
                    }
                    str += dgw.Columns[i].HeaderText;
                }
                sw.WriteLine(str);
                //写内容   
                for (int j = 0; j < dgw.Rows.Count; j++)
                {
                    string tempStr = "";
                    for (int k = 0; k < dgw.Columns.Count; k++)
                    {
                        if (k > 0)
                        {
                            tempStr += "\t";   //制表符
                        }
                        if (dgw.Rows[j].Cells[k].Value != null)
                        {
                            tempStr += dgw.Rows[j].Cells[k].Value.ToString();
                        }
                        //else
                        //{
                        //    tempStr += " ";
                        //}
                    }
                    sw.WriteLine(tempStr);
                }
                sw.Close();
                myFileStream.Close();
                return true;
            }
            catch (Exception ex)
            {
                return false;
                //MessageBox.Show(ex.ToString());
            }
        }

        public static bool SaveDataGridToIni(DataGridViewX dgw, string FileName, string FolderPath)
        {
            try
            {
                if (Directory.Exists(FolderPath) == false)
                {
                    Directory.CreateDirectory(FolderPath);
                }
                //创建新的文件夹
                string strFolderPathDate;
                strFolderPathDate = FolderPath + "\\" + DateTime.Now.Year.ToString() + "-" + DateTime.Now.Month.ToString() + "-" + DateTime.Now.Day.ToString();
                if (Directory.Exists(strFolderPathDate) == false)
                {
                    Directory.CreateDirectory(strFolderPathDate);
                }

                string strAllPath = strFolderPathDate + "\\" + FileName;
                FileStream myFileStream = new FileStream(strAllPath, FileMode.Append);
                StreamWriter sw = new StreamWriter(myFileStream, System.Text.Encoding.GetEncoding("gb2312"));
                string str = "";

                //写标题     
                for (int i = 0; i < dgw.ColumnCount; i++)
                {
                    if (i > 0)
                    {
                        str += "\t";  //制表符
                    }
                    str += dgw.Columns[i].HeaderText;
                }
                sw.WriteLine(str);
                //写内容   
                for (int j = 0; j < dgw.Rows.Count; j++)
                {
                    string tempStr = "";
                    for (int k = 0; k < dgw.Columns.Count; k++)
                    {
                        if (k > 0)
                        {
                            tempStr += "\t";   //制表符
                        }
                        if (dgw.Rows[j].Cells[k].Value != null)
                        {
                            tempStr += dgw.Rows[j].Cells[k].Value.ToString();
                        }
                        //else
                        //{
                        //    tempStr += " ";
                        //}
                    }
                    sw.WriteLine(tempStr);
                }
                sw.Close();
                myFileStream.Close();
                return true;
            }
            catch (Exception ex)
            {
                return false;
                //MessageBox.Show(ex.ToString());
            }
        }
    }
}
