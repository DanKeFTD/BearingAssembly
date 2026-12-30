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
using DevComponents.DotNetBar.Controls;


namespace AttachMachine
{
    public partial class Form_AlarmQuery : DevComponents.DotNetBar.Metro.MetroForm
    {
        private delegate void Delegate删除n天前数据(int nDays);

        AlarmReondTable Table = null;
        
        public Form_AlarmQuery()
        {
            InitializeComponent();
            Table = MainData.AlarmRecond;

            DataTable dt = MainData.AlarmRecond.SelectTable();
            dataGridViewX1.DataSource = dt;
            dataGridViewX1.AlternatingRowsDefaultCellStyle.BackColor = Color.Azure;

            SetColumnProperties(0, 40);
            SetColumnProperties(1, 130);
            SetColumnProperties(2, 580);
            SetColumnProperties(3, 160);
            dataGridViewX1.AllowUserToAddRows = false;

            this.BackColor = Color.LightSteelBlue;
        }
        private void SetColumnProperties(int columnIndex, int width)
        {
            if (dataGridViewX1.Columns.Count > columnIndex)
            {
                dataGridViewX1.Columns[columnIndex].SortMode = DataGridViewColumnSortMode.NotSortable;
                dataGridViewX1.Columns[columnIndex].Width = width;
                //dataGridViewX1.Columns[columnIndex].DefaultCellStyle.NullValue = "";
            }
        }
        private void Form_AlarmQuery_Load(object sender, EventArgs e)
        {
            //设置控件选中选中的模式
            //单击单元格或行标题可以选中 整行
            this.dataGridViewX1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            //单击单元格或列标题可以选中整列
            //this.dataGridView1.SelectionMode = DataGridViewSelectionMode.FullColumnSelect;
            //选中单个或多个单元格
            //this.dataGridView1.SelectionMode = DataGridViewSelectionMode.CellSelect;

            //不允许用户调整列的排列顺序
            this.dataGridViewX1.AllowUserToOrderColumns = false;
            //不允许用户调整列的大小
            this.dataGridViewX1.AllowUserToResizeColumns = false;
            //不允许用户调整行的大小
            this.dataGridViewX1.AllowUserToResizeRows = false;
            //禁止修改

            if (this.dataGridViewX1.RowCount > 0)
            {
            this.dataGridViewX1.Columns[0].ReadOnly = true;
            this.dataGridViewX1.Columns[1].ReadOnly = true;
            this.dataGridViewX1.Columns[2].ReadOnly = true;

            }


            this.BackColor = Color.LightSteelBlue;
        }

        public void AddAlarmMessage(string strAlarm, int PlateIndex = 0)
        {
            try
            {
                //增加数据
                Table.ProName = CPath.ProductName;
                Table.DataTime = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss");
                Table.AlarmString = strAlarm;
                Table.AddDataToDB();

                //2、获取数据显示在UI
                DataTable dt = null;
                dt = Table.SelectTable();
                dataGridViewX1.DataSource = dt;
                dataGridViewX1.AlternatingRowsDefaultCellStyle.BackColor = Color.Azure;
                dataGridViewX1.Columns["时间"].DefaultCellStyle.Format = "yyyy/MM/dd HH:mm:ss";

            }
            catch (Exception ex)
            {


            }


        }


        private void SaveAlarmLog(string strAlarm)
        {
            //一级文件夹
            string str一级文件夹 = Para_System.strPath_保存日志路径;
            if (Directory.Exists(str一级文件夹) == false)
            {
                Directory.CreateDirectory(str一级文件夹);
            }
            //二级文件夹
            string str二级文件夹 = Para_System.strPath_保存日志路径 + "\\报警日志";
            if (Directory.Exists(str二级文件夹) == false)
            {
                Directory.CreateDirectory(str二级文件夹);
            }
            string strFilePathDate = str二级文件夹 + "\\" + DateTime.Now.Year.ToString() + "-" + DateTime.Now.Month.ToString() + "-" + DateTime.Now.Day.ToString() + ".ini";
            if (File.Exists(strFilePathDate) == false)
            {
                File.Create(strFilePathDate).Dispose();
            }

            string strLog = DateTime.Now.ToString("HH:mm:ss") + ">> " + strAlarm;
            LogOperate.WriteLog(strFilePathDate, strLog);
            // IniOperate.Write("报警记录", "", strAlarm, strFilePathDate);
        }

        private void btn_增加_Click(object sender, EventArgs e)
        {
            try
            {
                AddAlarmMessage("A报警记录测试", 0);
            }
            catch (Exception ex)
            {


            }
        }

        private void btn_Clear_Click(object sender, EventArgs e)
        {
            try
            {
                //1、删除数据
                Table.ClearTableResetID();

                //2、获取数据显示在UI
                DataTable dt = null;
                dt = Table.SelectTable();
                dataGridViewX1.DataSource = dt;
                dataGridViewX1.AlternatingRowsDefaultCellStyle.BackColor = Color.Azure;
            }
            catch (Exception ex)
            {

            }
        }


        public void Delete删除n天前的数据(int nDays)
        {
            try
            {
                if (InvokeRequired)
                {
                    BeginInvoke(new Delegate删除n天前数据(Delete删除n天前的数据), new object[] { nDays });
                    return;
                }
                //1、删除几天前的数据
                Table.ClearTableDate(nDays);

                //2、获取数据显示在UI
                DataTable dt = null;
                dt = Table.SelectTable();
                dataGridViewX1.DataSource = dt;
                dataGridViewX1.AlternatingRowsDefaultCellStyle.BackColor = Color.Azure;

            }
            catch
            {

            }
        }

        private void bt_WarmReset_Click(object sender, EventArgs e)
        {
            MainData.MotionCard0.WarmReset();
        }
    }
}
