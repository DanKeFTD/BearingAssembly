
namespace AttachMachine
{
    partial class Form_SiloParAll
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.tabControl_Silo = new DevComponents.DotNetBar.TabControl();
            this.tabPage_Shell = new DevComponents.DotNetBar.TabControlPanel();
            this.tabPage_Lens = new DevComponents.DotNetBar.TabControlPanel();
            this.tabPage_OKPro = new DevComponents.DotNetBar.TabControlPanel();
            this.tabPage_Cap = new DevComponents.DotNetBar.TabControlPanel();
            //===== 2026-12-29 修改：取放料Z参数页签删除（UI已搬到 A1/B1 工位参数页），旧行注释保留 =====
            //this.tabPage_PickPut = new DevComponents.DotNetBar.TabControlPanel();
            this.tabItem_Shell = new DevComponents.DotNetBar.TabItem(this.components);
            this.tabItem_Lens = new DevComponents.DotNetBar.TabItem(this.components);
            this.tabItem_OKPro = new DevComponents.DotNetBar.TabItem(this.components);
            this.tabItem_Cap = new DevComponents.DotNetBar.TabItem(this.components);
            //this.tabItem_PickPut = new DevComponents.DotNetBar.TabItem(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.tabControl_Silo)).BeginInit();
            this.tabControl_Silo.SuspendLayout();
            this.tabPage_Shell.SuspendLayout();
            this.tabPage_Lens.SuspendLayout();
            this.tabPage_OKPro.SuspendLayout();
            this.tabPage_Cap.SuspendLayout();
            //this.tabPage_PickPut.SuspendLayout();
            this.SuspendLayout();
            // 
            // timer1
            // 
            this.timer1.Enabled = true;
            this.timer1.Interval = 400;
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // tabControl_Silo
            // 
            this.tabControl_Silo.BackColor = System.Drawing.Color.Transparent;
            this.tabControl_Silo.Controls.Add(this.tabPage_Shell);
            this.tabControl_Silo.Controls.Add(this.tabPage_Lens);
            this.tabControl_Silo.Controls.Add(this.tabPage_OKPro);
            this.tabControl_Silo.Controls.Add(this.tabPage_Cap);
            //===== 2026-12-29 修改：不再加入取放料Z参数页（页签删除）=====
            //this.tabControl_Silo.Controls.Add(this.tabPage_PickPut);
            this.tabControl_Silo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl_Silo.Font = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.tabControl_Silo.ForeColor = System.Drawing.Color.Black;
            this.tabControl_Silo.Location = new System.Drawing.Point(0, 0);
            this.tabControl_Silo.Name = "tabControl_Silo";
            this.tabControl_Silo.SelectedTabIndex = 0;
            this.tabControl_Silo.Size = new System.Drawing.Size(1895, 869);
            this.tabControl_Silo.TabLayoutType = DevComponents.DotNetBar.eTabLayoutType.FixedWithNavigationBox;
            this.tabControl_Silo.TabIndex = 0;
            this.tabControl_Silo.Tabs.Add(this.tabItem_Shell);
            this.tabControl_Silo.Tabs.Add(this.tabItem_Lens);
            this.tabControl_Silo.Tabs.Add(this.tabItem_OKPro);
            this.tabControl_Silo.Tabs.Add(this.tabItem_Cap);
            //this.tabControl_Silo.Tabs.Add(this.tabItem_PickPut);
            // 
            // tabPage_Shell
            // 
            this.tabPage_Shell.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabPage_Shell.Location = new System.Drawing.Point(0, 0);
            this.tabPage_Shell.Name = "tabPage_Shell";
            this.tabPage_Shell.Size = new System.Drawing.Size(1895, 838);
            this.tabPage_Shell.TabIndex = 0;
            this.tabPage_Shell.TabItem = this.tabItem_Shell;
            // 
            // tabPage_Lens
            // 
            this.tabPage_Lens.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabPage_Lens.Location = new System.Drawing.Point(0, 0);
            this.tabPage_Lens.Name = "tabPage_Lens";
            this.tabPage_Lens.Size = new System.Drawing.Size(1895, 838);
            this.tabPage_Lens.TabIndex = 0;
            this.tabPage_Lens.TabItem = this.tabItem_Lens;
            // 
            // tabPage_OKPro
            // 
            this.tabPage_OKPro.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabPage_OKPro.Location = new System.Drawing.Point(0, 0);
            this.tabPage_OKPro.Name = "tabPage_OKPro";
            this.tabPage_OKPro.Size = new System.Drawing.Size(1895, 838);
            this.tabPage_OKPro.TabIndex = 0;
            this.tabPage_OKPro.TabItem = this.tabItem_OKPro;
            // 
            // tabPage_Cap
            // 
            this.tabPage_Cap.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabPage_Cap.Location = new System.Drawing.Point(0, 0);
            this.tabPage_Cap.Name = "tabPage_Cap";
            this.tabPage_Cap.Size = new System.Drawing.Size(1895, 838);
            this.tabPage_Cap.TabIndex = 0;
            this.tabPage_Cap.TabItem = this.tabItem_Cap;
//            // 
//            // tabPage_PickPut
//            // 
//            this.tabPage_PickPut.Dock = System.Windows.Forms.DockStyle.Fill;
//            this.tabPage_PickPut.Location = new System.Drawing.Point(0, 0);
//            this.tabPage_PickPut.Name = "tabPage_PickPut";
//            this.tabPage_PickPut.Size = new System.Drawing.Size(1895, 838);
//            this.tabPage_PickPut.TabIndex = 0;
//            this.tabPage_PickPut.TabItem = this.tabItem_PickPut;
            // 
            // tabItem_Shell
            // 
            this.tabItem_Shell.AttachedControl = this.tabPage_Shell;
            this.tabItem_Shell.Name = "tabItem_Shell";
            this.tabItem_Shell.Text = "外壳料仓";
            // 
            // tabItem_Lens
            // 
            this.tabItem_Lens.AttachedControl = this.tabPage_Lens;
            this.tabItem_Lens.Name = "tabItem_Lens";
            this.tabItem_Lens.Text = "镜头料仓";
            // 
            // tabItem_OKPro
            // 
            this.tabItem_OKPro.AttachedControl = this.tabPage_OKPro;
            this.tabItem_OKPro.Name = "tabItem_OKPro";
            this.tabItem_OKPro.Text = "成品料仓";
            // 
            // tabItem_Cap
            // 
            this.tabItem_Cap.AttachedControl = this.tabPage_Cap;
            this.tabItem_Cap.Name = "tabItem_Cap";
            this.tabItem_Cap.Text = "盖子料仓";
//            // 
//            // tabItem_PickPut
//            // 
//            this.tabItem_PickPut.AttachedControl = this.tabPage_PickPut;
//            this.tabItem_PickPut.Name = "tabItem_PickPut";
//            this.tabItem_PickPut.Text = "取放料Z参数";
            // 
            // Form_SiloParAll
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.LightSteelBlue;
            this.ClientSize = new System.Drawing.Size(1895, 869);
            this.Controls.Add(this.tabControl_Silo);
            this.DoubleBuffered = true;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "Form_SiloParAll";
            this.Text = "Form_仓储";
            this.Load += new System.EventHandler(this.Form_AllSIlo_Load);
            this.tabPage_Shell.ResumeLayout(false);
            this.tabPage_Lens.ResumeLayout(false);
            this.tabPage_OKPro.ResumeLayout(false);
            this.tabPage_Cap.ResumeLayout(false);
            //this.tabPage_PickPut.ResumeLayout(false);
            this.tabControl_Silo.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.tabControl_Silo)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Timer timer1;
        private DevComponents.DotNetBar.TabControl tabControl_Silo;
        private DevComponents.DotNetBar.TabControlPanel tabPage_Shell;
        private DevComponents.DotNetBar.TabControlPanel tabPage_Lens;
        private DevComponents.DotNetBar.TabControlPanel tabPage_OKPro;
        private DevComponents.DotNetBar.TabControlPanel tabPage_Cap;
        //===== 2026-12-29 修改：页签删除，字段保留注释（旧行在下面）=====
        //private DevComponents.DotNetBar.TabControlPanel tabPage_PickPut;
        private DevComponents.DotNetBar.TabItem tabItem_Shell;
        private DevComponents.DotNetBar.TabItem tabItem_Lens;
        private DevComponents.DotNetBar.TabItem tabItem_OKPro;
        private DevComponents.DotNetBar.TabItem tabItem_Cap;
        //private DevComponents.DotNetBar.TabItem tabItem_PickPut;
    }
}