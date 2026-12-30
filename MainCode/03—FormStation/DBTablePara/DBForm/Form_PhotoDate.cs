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
    public partial class Form_PhotoDate : DevComponents.DotNetBar.Metro.MetroForm
    {

        private delegate void DelegateAddDate();

        private delegate void ExcuteSaveData();

        private delegate void DelegateDeletDate(int nDays);


        public ProCodeRecond Table1 = null;


        public Form_PhotoDate()
        {
            InitializeComponent();

            Table1 = MainData.ProCodeRecond;
            DataTable dt1 = MainData.ProCodeRecond.SelectTable();
            dgw_PhotoData.DataSource = dt1;
            dgw_PhotoData.AlternatingRowsDefaultCellStyle.BackColor = Color.Azure;
            InitialGridView(ref dgw_PhotoData);
            this.BackColor = Color.LightSteelBlue;
        }

        private void InitialGridView(ref DevComponents.DotNetBar.Controls.DataGridViewX dataGridViewX1)
        {
            SetColumnProperties(dataGridViewX1, 0, 40);
            SetColumnProperties(dataGridViewX1, 1, 140);
            SetColumnProperties(dataGridViewX1, 2, 140);
            SetColumnProperties(dataGridViewX1, 3, 160);
            SetColumnProperties(dataGridViewX1, 4, 160);
            SetColumnProperties(dataGridViewX1, 5, 100);
            SetColumnProperties(dataGridViewX1, 6, 140);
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

        private void Form_Auto_PhotoDate_Load(object sender, EventArgs e)
        {
            LoadSetGridView(ref dgw_PhotoData);
            this.BackColor = Color.LightSteelBlue;
        }
        public void LoadSetGridView(ref DevComponents.DotNetBar.Controls.DataGridViewX dataGridViewX1)
        {
            dataGridViewX1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            //单击单元格或列标题可以选中整列
            //dataGridViewX1.SelectionMode = DataGridViewSelectionMode.FullColumnSelect;
            //选中单个或多个单元格
            //dataGridViewX1.SelectionMode = DataGridViewSelectionMode.CellSelect;
            //不允许用户调整列的排列顺序
            dataGridViewX1.AllowUserToOrderColumns = false;
            //不允许用户调整列的大小
            dataGridViewX1.AllowUserToResizeColumns = false;
            //不允许用户调整行的大小
            dataGridViewX1.AllowUserToResizeRows = false;
            //不显示添加行的选项
            dataGridViewX1.AllowUserToAddRows = false;

        }
        private void BtClearAllData_Click(object sender, EventArgs e)
        {
            Table1.ClearTableResetID();
        }

        private void btn_AddData_Click(object sender, EventArgs e)
        {
            try
            {
                MainData.ProCodeRecond.FeedTime = DateTime.Now.ToString();
                MainData.ProCodeRecond.StrLensCode = "TEST1234567LENS";
                MainData.ProCodeRecond.StrChipCode = "TEST1234567CHIP";
                MainData.ProCodeRecond.ProStatue = "1";
                MainData.ProCodeRecond.BackTime = DateTime.Now.ToString();

                AddDate();
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        private void btn_Delete10DaysData_Click(object sender, EventArgs e)
        {
            try
            {
                DeleteDate(2);
            }
            catch
            {

            }
        }

        public void AddDate()
        {

            try
            {
                if (InvokeRequired)
                {
                    BeginInvoke(new DelegateAddDate(AddDate), new object[] { });
                    return;
                }
                //数据1

                //增加数据
                Table1.AddDataToDB();
                //查找
                DataTable dt = Table1.SelectTable();
                dgw_PhotoData.DataSource = dt;
                dgw_PhotoData.AlternatingRowsDefaultCellStyle.BackColor = Color.Azure;


            }
            catch
            {

            }


        }
        public void DeleteDate(int nDays)
        {
            try
            {
                if (InvokeRequired)
                {
                    BeginInvoke(new DelegateDeletDate(DeleteDate), new object[] { nDays });
                    return;
                }
                //1、删除几天前的数据
                Table1.ClearTableDate(nDays);

                //2、获取数据显示在UI
                DataTable dt = null;
                dt = Table1.SelectTable();
                dgw_PhotoData.DataSource = dt;
                dgw_PhotoData.AlternatingRowsDefaultCellStyle.BackColor = Color.Azure;
            }
            catch
            {

            }
        }


        public void ExcuetAndDelateDayData()
        {
            try
            {
                if (InvokeRequired)
                {
                    BeginInvoke(new ExcuteSaveData(ExcuetAndDelateDayData), new object[] { });
                    return;
                }
                //1、导出数据
                Table1.SaveData();

                //2、清空数据库
                Table1.ClearTableResetID();
            }
            catch
            {

            }

        }



        private void Bt_ExcuteData_Click(object sender, EventArgs e)
        {
            try
            {
                Table1.SaveData();
                C_MessageBoxTimeOut.Show("数据导出成功", "提示", 600);
            }
            catch (Exception ex )
            {

               
            }
        }
    }
}
