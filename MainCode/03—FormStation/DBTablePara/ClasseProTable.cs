using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AttachMachine
{
    //班次生产记录;
    //2小时生产记录;
    public class ClasseProTable
    {
        /// <summary>
        /// 表名
        /// </summary>
        public string TableName { get; set; } = ""; //表明
        public string DataTime { get; set; } = "";  //时间段
        public string ClassName { get; set; } = ""; //班次
        public string 楼层 { get; set; } = "";
        public string 机台号 { get; set; } = "";
        public string 产品名称 { get; set; } = "";
        public string 单品名称 { get; set; } = "";
        public string 模具穴数 { get; set; } = "";
        public string 收料穴数 { get; set; } = "";
        public string 模具次数 { get; set; } = "";
        public string 料盘次数 { get; set; } = "";
        public string 料盘穴数 { get; set; } = "";
        public string 镜片数量 { get; set; } = "";
        public string 剪刀1镜片数 { get; set; } = "";
        public string 剪刀2镜片数 { get; set; } = "";
        public string 剪刀3镜片数 { get; set; } = "";
        public string 剪刀4镜片数 { get; set; } = "";





        public string StartTime { get; set; } = "";   //开始时间
        public string AutoTime { get; set; } = "";    //生产时间

        public string AlarmTime { get; set; } = "";   //报警时间
        public string AlarmNum { get; set; } = "";    //报警次数

        public string CTPro { get; set; } = "";        //平均CT
        public string 时间稼动率{ get; set; } = "";    //时间稼动率=生产时间/开机时间
        public string 收穴率 { get; set; } = "";       //收穴率=收穴次数/模具次数
        public string 剪切良率 { get; set; } = "";     //剪切良率=镜片数量/模具次数*收料穴数

 
        public void GetChangePara()
        {
            StartTime = Global.开机运行时间.Hours.ToString() + "时" + Global.开机运行时间.Minutes.ToString() + "分" + Global.开机运行时间.Seconds.ToString() + "秒";
            AutoTime = Global.报警持续时间_白.Hours.ToString() + "时" + Global.报警持续时间_白.Minutes.ToString() + "分" + Global.报警持续时间_白.Seconds.ToString() + "秒";
            AlarmTime = Global.自动运行持续时间_白.Hours.ToString() + "时" + Global.自动运行持续时间_白.Minutes.ToString() + "分" + Global.自动运行持续时间_白.Seconds.ToString() + "秒";
            时间稼动率 = (Math.Round((Global.自动运行持续时间_白.TotalSeconds / Global.开机运行时间.TotalSeconds) * 100,2)).ToString();
        }





        public void GetSteadyPara()
        {
          

          
        }


        public ClasseProTable(string tbaleName)
        {
            TableName = tbaleName;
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
                string insertSql = $"insert into {TableName}([时间段],[班次],[楼层],[机台号],[产品名称],[单品名称]," +
                    $"[模具穴数],[收料穴数],[模具次数],[料盘次数],[料盘穴数]," +
                    $"[镜片数量],[剪刀1镜片数量],[剪刀2镜片数量],[剪刀3镜片数量],[剪刀4镜片数量]," +
                    $"[开机时间],[生产时间],[报警时间],[报警次数]," +
                    $"[机台节拍],[时间稼动率],[收穴率],[剪切良率]) values " +
                    "(@时间段, @班次, @楼层,@机台号, @产品名称, @单品名称," +
                    " @模具穴数, @收料穴数, @模具次数, @料盘次数,@料盘穴数," +
                    "@镜片数量,@剪刀1镜片数量,@剪刀2镜片数量,@剪刀3镜片数量,@剪刀4镜片数量," +
                    "@开机时间,@生产时间,@报警时间,@报警次数," +
                    "@机台节拍,@时间稼动率,@收穴率,@剪切良率)";
                var parameters = new Dictionary<string, object>
            {
                { "@时间段", DataTime },
                { "@班次", ClassName },
                { "@楼层", 楼层 },
                { "@机台号", 机台号 },
                { "@产品名称", 产品名称 },
                { "@单品名称", 单品名称 },
                { "@模具穴数", 模具穴数 },
                { "@收料穴数", 收料穴数 },
                { "@模具次数", 模具次数 },
                { "@料盘次数", 料盘次数 },
                { "@料盘穴数", 料盘穴数 },
                { "@镜片数量", 镜片数量 },
                { "@剪刀1镜片数量", 剪刀1镜片数 },
                { "@剪刀2镜片数量", 剪刀2镜片数 },
                { "@剪刀3镜片数量", 剪刀3镜片数 },
                { "@剪刀4镜片数量", 剪刀4镜片数 },
                { "@开机时间", StartTime },
                { "@生产时间", AutoTime },
                { "@报警时间", AlarmTime },
                { "@报警次数", AlarmNum },
                { "@机台节拍", CTPro },
                { "@时间稼动率", 时间稼动率 },
                { "@收穴率", 收穴率 },
                { "@剪切良率", 剪切良率 },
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
