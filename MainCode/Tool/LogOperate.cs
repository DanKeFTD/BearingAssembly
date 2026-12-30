using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace Tool
{
    class LogOperate
    {
        public static bool WriteLog(string strFilepath, string strlog)
        {
            StreamWriter writer = null;
            try
            {
                //if (File.Exists(strFilepath))
                //{
                writer = new StreamWriter(strFilepath, true, System.Text.Encoding.GetEncoding("UTF-8"));   //文件存在，true：表示追加 ，false :表示覆盖
                //}
                //else
                //{
                //    writer = new StreamWriter(strFilepath, false, System.Text.Encoding.GetEncoding("UTF-8"));
                //}
                writer.WriteLine(strlog);
            }
            catch (IOException e)
            {
                return false;
            }
            finally
            {
                if (writer != null)
                    writer.Close();
            }
            return true;
        }


        public static bool WriteProductData(string strFilepath, string strlog)
        {
            StreamWriter writer = null;
            try
            {
                //if (File.Exists(strFilepath))
                //{
                writer = new StreamWriter(strFilepath, false, System.Text.Encoding.GetEncoding("UTF-8"));   //文件存在，true：表示追加 ，false :表示覆盖
                //}
                //else
                //{
                //    writer = new StreamWriter(strFilepath, false, System.Text.Encoding.GetEncoding("UTF-8"));
                //}
                writer.WriteLine(strlog);
            }
            catch (IOException e)
            {
                return false;
            }
            finally
            {
                if (writer != null)
                    writer.Close();
            }
            return true;
        }



        //删除指定文件夹目录中的"指定时间"前的过期文件
        public static void DeleteFile(string strFolderpath, int nDayCount)
        {
            try
            {
                DirectoryInfo dir = new DirectoryInfo(strFolderpath);
                FileInfo[] files = dir.GetFiles();
                foreach (FileInfo file in files)
                {
                    if (file.LastWriteTime < DateTime.Now.AddDays(-nDayCount))
                    {
                        file.Delete();
                    }
                }
            }
            catch
            {

            }
        }

        //删除指定文件夹目录中的"指定时间"前的过期文件夹以及其内部的文件
        public static void DeleteFolder(string strfolderPath, int nDayCount)
        {
            try
            {
                DirectoryInfo folderInfo = new DirectoryInfo(strfolderPath); //一级文件夹
                //去除文件夹的只读属性
                folderInfo.Attributes = FileAttributes.Normal & FileAttributes.Directory;
                //去除文件的只读属性
                File.SetAttributes(strfolderPath, FileAttributes.Normal);

                //获取所有“子文件夹”
                DirectoryInfo[] folderInfos = folderInfo.GetDirectories(); //二级文件夹
                foreach (DirectoryInfo folder in folderInfos)
                {
                    //删除过期的文件夹
                    if (folder.CreationTime < DateTime.Now.AddDays(- nDayCount))
                    {
                        DeleteDir(strfolderPath + "\\" + folder.ToString());
                    }
                }
            }
            catch
            {

            }
        }

        //删除指定目录中的文件和所有子目录
        public static void DeleteDir(string folderPath)
        {
            try
            {
                DirectoryInfo folderInfo = new DirectoryInfo(folderPath); //一级文件夹
                //去除文件夹的只读属性
                folderInfo.Attributes = FileAttributes.Normal & FileAttributes.Directory;
                //去除文件的只读属性
                File.SetAttributes(folderPath, FileAttributes.Normal);

                //判断文件夹是否还存在
                if (Directory.Exists(folderPath))
                {
                    //先删除文件夹中的文件
                    foreach (string f in Directory.GetFileSystemEntries(folderPath))
                    {
                        if (File.Exists(f))
                        {
                            //如果有子文件删除文件
                            File.Delete(f);
                        }
                        else
                        {
                            //循环递归删除子文件夹
                            DeleteDir(f);
                        }
                    }
                    //然后再删除"空文件夹"
                    Directory.Delete(folderPath);
                }
            }
            catch (Exception ex) // 异常处理
            {

            }
        }
    }
}
