using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AttachMachine
{
    public class PhotooffsetData
    {
        public double DX;
        public double DY;
    }

    public class ProCodeRecond
    {
        public string TableName { get; set; } = "";  //表明
        public string DataTime { get; set; } = "";   //记录日期
        public string SavePath { get; set; } = "";   //数据导出路径

        //数据

        public string FeedTime { get; set; } = "";    //入料时间

        public string StrLensCode { get; set; } = "";  //镜头码
        public string StrChipCode { get; set; } = "";  //芯片码

        public string ProStatue { get; set; } = "";   //生产状态

        public string BackTime { get; set; } = "";    //下料时间


        public ProCodeRecond(string tableName)
        {
            TableName = tableName;
            SavePath = Para_System.strPath_保存日志路径 + "\\" + tableName;
        }

        /// <summary>
        /// 增加数据
        /// </summary>
        /// <returns></returns>
        public bool AddDataToDB()
        {
            try
            {
                DataTime = DateTime.Now.ToString();
                bool bRet = false;
                string insertSql = $"insert into {TableName}([时间],[入料时间],[镜头码],[芯片码],[生产状态],[出料时间]) values (@DataTime, @FeedTime, @StrLensCode, @StrChipCode, @ProStatue, @BackTime)";
                var parameters = new Dictionary<string, object>
            {
                { "@DataTime", DataTime },
                { "@FeedTime", FeedTime  },
                { "@StrLensCode", StrLensCode  },
                { "@StrChipCode", StrChipCode  },
                { "@ProStatue", ProStatue },
                { "@BackTime", BackTime  }
            };
                bool res = MainData.SqlServerDB.Excute2(insertSql, parameters, out bRet);
                if (!bRet) return false;

                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
            finally
            {

            }

        }
        public DataTable SelectTable()
        {
            try
            {
                //排序
                string StrSQL = $"Select * from {TableName} order by ID DESC";//asc
                bool bRet = false;
                DataTable dt = MainData.SqlServerDB.GetDataTable(StrSQL, out bRet);
                return dt;
            }
            catch (Exception ex)
            {
                return new DataTable();
            }

        }
        /// <summary>
        /// 清除几天前的数据
        /// </summary>
        /// <param name="nDays"></param>
        public void ClearTableDate(int nDays)
        {
            try
            {
                //删除数据
                bool bRet = false;
                DateTime l_DataTime = DateTime.Now.AddDays(-1 * nDays);
                // 最关键的修改：
                // 1. 使用 ToString("yyyy-MM-dd HH:mm:ss") 格式化日期为 SQL Server 标准格式
                // 2. 使用单引号 ' 将日期字符串括起来，代替 #
                string formattedDate = l_DataTime.ToString("yyyy-MM-dd HH:mm:ss");
                string StrSQL = $"delete from {TableName} where [时间] <= '{formattedDate}'";
                int nRet = MainData.SqlServerDB.Excute(StrSQL, out bRet);
            }
            catch (Exception ex)
            {


            }


        }

        /// <summary>
        /// 清除数据并且重置ID
        /// </summary>
        public void ClearTableResetID()
        {
            try
            {
                bool bRet = false;
                string StrSQL = $"TRUNCATE TABLE {TableName}";
                int count = MainData.SqlServerDB.Excute(StrSQL, out bRet);
            }
            catch (Exception ex)
            {


            }
        }
        public void SaveData()
        {
            try
            {
                SavePath = Para_System.strPath_保存日志路径 + "\\" + TableName;
                if (Directory.Exists(SavePath) == false)
                {
                    Directory.CreateDirectory(SavePath);
                }

                bool bRet = false;
                string StrSQL = $"Select * From {TableName}";
                bool count = MainData.SqlServerDB.SaveData(StrSQL, SavePath, TableName);
            }
            catch (Exception ex)
            {

            }
        }



    }
    public class PhotoDateOffsetRecond
    {
        //======================三个相机与基准比较的偏差数据==============================

        /// <summary>
        /// 表名
        /// </summary>
        public string TableName { get; set; } = "";
        public string DataTime { get; set; } = "";

        public PhotooffsetData LenTrayUpPhtoData = new PhotooffsetData();   //Len料盘拍照数据偏差(与相机中心偏差)
        public PhotooffsetData LenDownPhtoData = new PhotooffsetData();     //Len下相机拍照数据偏差(与吸头中心偏差)
        public PhotooffsetData BarryTrayUpPhtoData = new PhotooffsetData(); //镜筒料盘拍照数据偏差(与相机中心偏差)
        public string SavePath { get; set; } = "";
        public PhotoDateOffsetRecond(string tableName)
        {
            TableName = tableName;
            SavePath = Para_System.strPath_保存日志路径 + "\\" + tableName;
        }
      
        /// <summary>
        /// 增加数据
        /// </summary>
        /// <returns></returns>
        public bool AddDataToDB()
        {

            try
            {
                DataTime = DateTime.Now.ToString();
                bool bRet = false;
                string insertSql = $"insert into {TableName}([时间],[LensTrayDX],[LensTrayDY],[LensDownDX],[LensDownDY],[BarryDX],[BarryDY]) values (@DataTime, @LensTrayDX, @LensTrayDY, @LensDownDX, @LensDownDY, @BarryDX, @BarryDY)";
                var parameters = new Dictionary<string, object>
            {
                { "@DataTime", DataTime },
                { "@LensTrayDX", LenTrayUpPhtoData.DX.ToString()  },
                { "@LensTrayDY", LenTrayUpPhtoData.DY.ToString()  },
                { "@LensDownDX", LenDownPhtoData.DX.ToString()  },
                { "@LensDownDY", LenDownPhtoData.DY.ToString()  },
                { "@BarryDX", BarryTrayUpPhtoData.DX.ToString()  },
                { "@BarryDY", BarryTrayUpPhtoData.DY.ToString()  }
            };

                bool res = MainData.SqlServerDB.Excute2(insertSql, parameters, out bRet);
                if (!bRet) return false;

                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
            finally
            {

            }

        }

        public async Task<bool> AddDataToDBAsync()
        {
            try
            {
                string insertSql = $"insert into {TableName}([时间],[LensTrayDX],[LensTrayDY],[LensDownDX],[LensDownDY],[BarryDX],[BarryDY]) values (@DataTime, @LensTrayDX, @LensTrayDY, @LensDownDX, @LensDownDY, @BarryDX, @BarryDY)";

                var parameters = new Dictionary<string, object>
        {
            { "@DataTime", DataTime },
            { "@LensTrayDX", LenTrayUpPhtoData.DX.ToString()  },
            { "@LensTrayDY", LenTrayUpPhtoData.DY.ToString()  },
            { "@LensDownDX", LenDownPhtoData.DX.ToString()  },
            { "@LensDownDY", LenDownPhtoData.DY.ToString()  },
            { "@BarryDX", BarryTrayUpPhtoData.DX.ToString()  },
            { "@BarryDY", BarryTrayUpPhtoData.DY.ToString()  }
        };

                // 假设存在异步版本的Excute2方法
                bool res = await MainData.SqlServerDB.Excute2Async(insertSql, parameters);

      
                return res;
            }
            catch (Exception ex)
            {
                // 建议在这里记录异常信息
                // Logger.Error(ex, "添加数据到数据库时发生错误");
                return false;
            }
        }
        public DataTable SelectTable()
        {
            try
            {
                //排序
                string StrSQL = $"Select * from {TableName} order by ID DESC";//asc
                bool bRet = false;
                DataTable dt = MainData.SqlServerDB.GetDataTable(StrSQL, out bRet);
                return dt;
            }
            catch (Exception ex)
            {
                return new DataTable();
            }

        }

        /// <summary>
        /// 清理数据
        /// </summary>
        public void ClearTable()
        {
            try
            {
                bool bRet = false;
                string StrSQL = $"Delete From {TableName}";
                int count = MainData.SqlServerDB.Excute(StrSQL, out bRet);
            }
            catch (Exception ex)
            {


            }
        }
        /// <summary>
        /// 清除几天前的数据
        /// </summary>
        /// <param name="nDays"></param>
        public void ClearTableDate(int nDays)
        {
            try
            {
                //删除数据
                bool bRet = false;
                DateTime l_DataTime = DateTime.Now.AddDays(-1 * nDays);
                // 最关键的修改：
                // 1. 使用 ToString("yyyy-MM-dd HH:mm:ss") 格式化日期为 SQL Server 标准格式
                // 2. 使用单引号 ' 将日期字符串括起来，代替 #
                string formattedDate = l_DataTime.ToString("yyyy-MM-dd HH:mm:ss");
                string StrSQL = $"delete from {TableName} where [时间] <= '{formattedDate}'";
                int nRet = MainData.SqlServerDB.Excute(StrSQL, out bRet);
            }
            catch (Exception ex)
            {


            }


        }

        /// <summary>
        /// 清除数据并且重置ID
        /// </summary>
        public void ClearTableResetID()
        {
            try
            {
                bool bRet = false;
                string StrSQL = $"TRUNCATE TABLE {TableName}";
                int count = MainData.SqlServerDB.Excute(StrSQL, out bRet);
            }
            catch (Exception ex)
            {


            }
        }
        public void SaveData()
        {
            try
            {
                SavePath = Para_System.strPath_保存日志路径 + "\\" + TableName;
                if (Directory.Exists(SavePath) == false)
                {
                    Directory.CreateDirectory(SavePath);
                }

                bool bRet = false;
                string StrSQL = $"Select * From {TableName}";
                bool count = MainData.SqlServerDB.SaveData(StrSQL, SavePath, TableName);
            }
            catch (Exception ex)
            {

            }
        }





    }






















}
