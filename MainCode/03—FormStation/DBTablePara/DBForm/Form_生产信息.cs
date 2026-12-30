using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
using Tool;


namespace AttachMachine
{
    public partial class Form_生产信息 : DevComponents.DotNetBar.Metro.MetroForm
    {

        public delegate void DelegateAdd分时产能(int n产能, int n报警次数,int PlateIndex);
        public delegate void DelegateAdd班次产能(string str班次, string  时间段);
        public delegate void DelegateUpdate单个Tray盘的结束时间(double d耗时);


        private short NumberIndex = 0;     //序号
        private short TimeIndex = 1;       //时间
        private short RecordIndex = 2;     //项目名称
        public bool bRet = false;
        DataTable dt = new DataTable();
        public ClasseProTable Table = null;
        public Form_生产信息()
        {
            InitializeComponent();

            

            Table = MainData.ClassePro;
            DataTable dt = MainData.ClassePro.SelectTable();

            ProDateGrieView.DataSource = dt;
            ProDateGrieView.AlternatingRowsDefaultCellStyle.BackColor = Color.Azure;
            SetColumnProperties(ProDateGrieView, NumberIndex, 40);
            SetColumnProperties(ProDateGrieView, TimeIndex, 140);
            SetColumnProperties(ProDateGrieView, RecordIndex, 500);
            ProDateGrieView.AllowUserToAddRows = false;

            this.BackColor = Color.LightSteelBlue;
            ProDateGrieView.DataSource = dt;
            ProDateGrieView.AlternatingRowsDefaultCellStyle.BackColor = Color.Azure;
            //不显示添加行的选项
            ProDateGrieView.AllowUserToAddRows = false;
           
  
          
        }
        private void SetColumnProperties(DevComponents.DotNetBar.Controls.DataGridViewX dataGridViewX1, int columnIndex, int width)
        {
            if (dataGridViewX1.Columns.Count > columnIndex)
            {
                dataGridViewX1.Columns[columnIndex].SortMode = DataGridViewColumnSortMode.NotSortable;
                dataGridViewX1.Columns[columnIndex].Width = width;
                dataGridViewX1.Columns[columnIndex].DefaultCellStyle.NullValue = "";
            }
        }

        private void Form_生产信息_Load(object sender, EventArgs e)
        {
            this.BackColor = Color.AliceBlue;
        }


       


 
        public void Add班次产能(string str班次, string 时间段)
        {
            try
            {
                if (InvokeRequired)
                {
                    BeginInvoke(new DelegateAdd班次产能(Add班次产能), new object[] { str班次, 时间段});
                    return;
                }
                Table.GetChangePara();
                Table.GetSteadyPara();
                Table.DataTime = DateTime.Now.ToString();
                Table.ClassName = str班次;


                Table.AddDataToDB();

                //2、获取数据显示在UI
                DataTable dt = null;
                dt = Table.SelectTable();


                ProDateGrieView.DataSource = dt;
                ProDateGrieView.AlternatingRowsDefaultCellStyle.BackColor = Color.Azure;


  
            }
            catch (Exception ex)
            {

            }
        }






        #region  班次生产数据测试
        private void btn_AClassPro_Click(object sender, EventArgs e)
        {
            try
            {
                string str班次 = "白班";
                int n产能 = 1000;
                int n报警 = 10;
                string 运行时长 = "3时5分6秒";
                string 暂停时长 = "3时5分6秒";
                string 报警时长 = "3时5分6秒";
                string 待料时长 = "3时5分6秒";

                //Add班次产能(str班次, n产能, 11 * 3600, 运行时长, 暂停时长, 报警时长, 待料时长, n报警, 0);
                
            }
            catch (Exception ex)
            {


            }
        }

        private void btn_BClassPro_Click(object sender, EventArgs e)
        {
            try
            {
                string str班次 = "白班";
                int n产能 = 2000;
                int n报警 = 20;
                string 运行时长 = "3时5分6秒";
                string 暂停时长 = "3时5分6秒";
                string 报警时长 = "3时5分6秒";
                string 待料时长 = "3时5分6秒";

               // Add班次产能(str班次, n产能, 11 * 3600, 运行时长, 暂停时长, 报警时长, 待料时长, n报警,1);

            }
            catch (Exception ex)
            {


            }
        }




        #endregion

        private void btn_增加_Click(object sender, EventArgs e)
        {
            Add班次产能("白班", "08:00:00");
        }
    }
}
