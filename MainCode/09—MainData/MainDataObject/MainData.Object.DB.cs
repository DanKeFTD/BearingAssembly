using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tool;
namespace AttachMachine
{
    public static partial class MainData
    {
        //=======================SqlServeer数据库=====================================
        public static SqlServerData SqlServerDB = new SqlServerData();
        //表对象
        public static AlarmReondTable AlarmRecond = new AlarmReondTable("AlarmRecond");                       //设备报警
        public static ParModifyTable ParModifyRecond = new ParModifyTable("ParaModifyRecond");                //参数修改
        public static ProCodeRecond ProCodeRecond = new ProCodeRecond("ProCodeRecond");                       //产品二维码数据
        public static OperateRecondTable OperateRecond = new OperateRecondTable("OperateRecond");             //操作记录记录
        public static ClasseProTable ClassePro = new ClasseProTable("整天");                                  //生产记录
        
        //=====================Access数据库操作(读取相机设置参数)===================
        public static AccessData AccessDB = new AccessData();
        public static DataTable dt = new DataTable();
    }
}
