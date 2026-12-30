using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Data;

namespace AttachMachine
{
   public  class ParModifyTable
    {
        /// <summary>
        /// 表名
        /// </summary>
        public string TableName { get; set; } = "";
        public string DataTime { get; set; } = "";

        public string ProName { get; set; } = "";

        public string ParaName { get; set; } = "";
        public string OldData { get; set; } = "";

        public string NewData { get; set; } = "";


        public ParModifyTable(string tableName)
        {
            TableName = tableName;
        }

        /// <summary>
        /// 增加数据
        /// </summary>
        /// <returns></returns>
        public bool AddDataToDB()
        {

            try
            {
                bool bRet = false;
                string insertSql = $"insert into {TableName}([时间],[项目名称],[参数名称],[旧值],[新值]) values (@DataTime, @ProName, @ParaName, @OldData, @NewData)";
                var parameters = new Dictionary<string, object>
            {
                { "@DataTime", DataTime },
                { "@ProName", ProName },
                { "@ParaName", ParaName },
                { "@OldData", OldData },
                { "@NewData", NewData }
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
                string StrSQL = $"Select * from {TableName} order by ID asc";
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
                //string StrSQL = $"delete from {TableName} where [时间] <= #{l_DataTime}#";       //时间前后加#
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


    }
}
