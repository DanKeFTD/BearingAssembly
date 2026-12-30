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
    public partial class Form_OperateRecond : DevComponents.DotNetBar.Metro.MetroForm
    {
        private delegate void Delegate删除n天前数据(int nDays);
        private delegate void DelegateAddMessage(string str操作记录);
        private short NumberIndex = 0;     //序号
        private short TimeIndex = 1;       //时间
        private short RecordIndex = 2;     //项目名称
        public OperateRecondTable Table = null;

        public Form_OperateRecond()
        {
            InitializeComponent();
            Table = MainData.OperateRecond;

            DataTable dt = MainData.OperateRecond.SelectTable();
            dataGridViewX1.DataSource = dt;
            dataGridViewX1.AlternatingRowsDefaultCellStyle.BackColor = Color.Azure;
            SetColumnProperties(dataGridViewX1, NumberIndex, 40);
            SetColumnProperties(dataGridViewX1, TimeIndex, 140);
            SetColumnProperties(dataGridViewX1, RecordIndex, 500);
            dataGridViewX1.AllowUserToAddRows = false;

            this.BackColor = Color.LightSteelBlue;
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
        private void Form_操作记录_Load(object sender, EventArgs e)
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
            this.dataGridViewX1.Columns[0].ReadOnly = true;
            this.dataGridViewX1.Columns[1].ReadOnly = true;
            this.dataGridViewX1.Columns[2].ReadOnly = true;
        }

        private void btn_增加_Click(object sender, EventArgs e)
        {
            try
            {
                AddMessage("模拟操作");
            }
            catch (Exception ex)
            {
                MessageBox.Show("出错了");
            }
        }



        public void AddMessage(string str操作记录)
        {
            try
            {
                if (InvokeRequired)
                {
                    BeginInvoke(new DelegateAddMessage(AddMessage), new object[] { str操作记录 });
                    return;
                }

                Table.DataTime= DateTime.Now.ToString();
                Table.OpreateStr = str操作记录;

                //增加数据
                Table.AddDataToDB();

                //显示数据
                DataTable dt = Table.SelectTable();
                dataGridViewX1.DataSource = dt;
                dataGridViewX1.AlternatingRowsDefaultCellStyle.BackColor = Color.Azure;
     
            }
            catch (Exception ex)
            {
                //===== 2026-12-27 修改：日志统一改走 Logger.GetInstance()，旧 UpdateAutoRunLog 调用改为 Logger.GetInstance().Error（旧代码保留在下面注释里）=====
                //Form_Main.Instance().UpdateAutoRunLog("增加操作记录出错catch");
                Logger.GetInstance().Error("增加操作记录出错catch");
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
            catch(Exception ex)
            {

            }
        }

       
    }
}
