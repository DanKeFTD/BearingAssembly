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
    public partial class Form_ModifyRecord : DevComponents.DotNetBar.Metro.MetroForm
    {
        private delegate void Delegate删除n天前数据(int nDays);

        private short NumberIndex = 0;     //序号
        private short TimeIndex = 1;       //时间
        private short ProjectIndex = 2;    //项目名称
        private short ParaNameIndex = 3;   //参数名称内容
        private short 原值Index = 4;       //原值
        private short 当前值Index = 5;     //当前值

        ParModifyTable Table = null;




        public Form_ModifyRecord()
        {
            InitializeComponent();
            Table = MainData.ParModifyRecond;

            DataTable dt = MainData.ParModifyRecond.SelectTable();
            dataGridViewX1.DataSource = dt;
            dataGridViewX1.AlternatingRowsDefaultCellStyle.BackColor = Color.Azure;
            InitialDataGridView(dataGridViewX1);
            //不显示添加行的选项
            dataGridViewX1.AllowUserToAddRows = false;
            this.BackColor = Color.LightSteelBlue;
        }
        public void InitialDataGridView(DevComponents.DotNetBar.Controls.DataGridViewX dataGridViewX1)
        {

            SetColumnProperties(dataGridViewX1, NumberIndex, 40);
            SetColumnProperties(dataGridViewX1, TimeIndex, 160);
            SetColumnProperties(dataGridViewX1, ProjectIndex, 160);
            SetColumnProperties(dataGridViewX1, ParaNameIndex, 400);
            SetColumnProperties(dataGridViewX1, 原值Index, 100);
            SetColumnProperties(dataGridViewX1, 当前值Index, 100);
            SetColumnProperties(dataGridViewX1, NumberIndex, 40);

            //不显示添加行的选项
            dataGridViewX1.AllowUserToAddRows = false;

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
            //禁止用户编辑
            this.dataGridViewX1.Columns[0].ReadOnly = true;
            this.dataGridViewX1.Columns[1].ReadOnly = true;
            this.dataGridViewX1.Columns[2].ReadOnly = true;
            this.dataGridViewX1.Columns[3].ReadOnly = true;
            this.dataGridViewX1.Columns[4].ReadOnly = true;
            this.dataGridViewX1.Columns[5].ReadOnly = true;

            this.BackColor = Color.LightSteelBlue;
        }


        private void btn_增加_Click(object sender, EventArgs e)
        {
            try
            {
                try
                {
                    AddMessage<double>("测试修改参数", 4.0, 3.0, 0);
                }
                catch (Exception ex)
                {


                }
            }
            catch(Exception ex)
            {
                MessageBox.Show("出错了");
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
        private void SaveLog(string strParaModifyRecord)
        {
            //一级文件夹
            string str一级文件夹 = Para_System.strPath_保存日志路径;
            if (Directory.Exists(str一级文件夹) == false)
            {
                Directory.CreateDirectory(str一级文件夹);
            }
            //二级文件夹
            string str二级文件夹 = Para_System.strPath_保存日志路径 + "\\数据修改记录";
            if (Directory.Exists(str二级文件夹) == false)
            {
                Directory.CreateDirectory(str二级文件夹);
            }
            string strFilePathDate = str二级文件夹 + "\\" + DateTime.Now.Year.ToString() + "-" + DateTime.Now.Month.ToString() + "-" + DateTime.Now.Day.ToString() + ".ini";
            if (File.Exists(strFilePathDate) == false)
            {
                File.Create(strFilePathDate).Dispose();
            }

            string strLog = DateTime.Now.ToString("HH:mm:ss") + ">> " + strParaModifyRecord;
            LogOperate.WriteLog(strFilePathDate, strLog);
            // IniOperate.Write("报警记录", "", strAlarm, strFilePathDate);
        }

        public void AddMessage<T>(string strDataName, T OldData, T NewData, int WorkStation = 0)
        {
            // 使用 Equals 方法进行值比较
            if (Equals(OldData, NewData))
            {
                return;
            }
            //增加数据
            try
            {
                Table.ProName = CPath.ProductName;
                Table.DataTime = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss");
                Table.ParaName = strDataName;
                Table.OldData = OldData.ToString();
                Table.NewData = NewData.ToString();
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


    }
}
