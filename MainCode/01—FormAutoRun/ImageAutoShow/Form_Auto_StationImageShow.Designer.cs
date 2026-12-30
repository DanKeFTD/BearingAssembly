
namespace AttachMachine
{

    partial class Form_Auto_StationImageShow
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
            this.labelX1 = new DevComponents.DotNetBar.LabelX();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.labelX2 = new DevComponents.DotNetBar.LabelX();
            this.hAEndCapDispen = new ChoiceTech.Halcon.Control.HWindow_Final();
            this.hABallFeedCheck = new ChoiceTech.Halcon.Control.HWindow_Final();
            this.labelX3 = new DevComponents.DotNetBar.LabelX();
            this.hABallPutCheck = new ChoiceTech.Halcon.Control.HWindow_Final();
            this.labelX4 = new DevComponents.DotNetBar.LabelX();
            this.hAG2PutDown = new ChoiceTech.Halcon.Control.HWindow_Final();
            this.labelX7 = new DevComponents.DotNetBar.LabelX();
            this.hAG2PutUp = new ChoiceTech.Halcon.Control.HWindow_Final();
            this.labelX6 = new DevComponents.DotNetBar.LabelX();
            this.hAG2OilGuide = new ChoiceTech.Halcon.Control.HWindow_Final();
            this.labelX5 = new DevComponents.DotNetBar.LabelX();
            this.hAG2OilCheck = new ChoiceTech.Halcon.Control.HWindow_Final();
            this.labelX8 = new DevComponents.DotNetBar.LabelX();
            this.hABallFeedDoneCheck = new ChoiceTech.Halcon.Control.HWindow_Final();
            this.labelX9 = new DevComponents.DotNetBar.LabelX();
            this.SuspendLayout();
            // 
            // labelX1
            // 
            this.labelX1.BackColor = System.Drawing.Color.White;
            // 
            // 
            // 
            this.labelX1.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.labelX1.ForeColor = System.Drawing.Color.Black;
            this.labelX1.Location = new System.Drawing.Point(6, 3);
            this.labelX1.Name = "labelX1";
            this.labelX1.Size = new System.Drawing.Size(20, 20);
            this.labelX1.TabIndex = 291;
            // 
            // timer1
            // 
            this.timer1.Enabled = true;
            this.timer1.Interval = 400;
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // labelX2
            // 
            this.labelX2.BackColor = System.Drawing.Color.LightCoral;
            // 
            // 
            // 
            this.labelX2.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.labelX2.ForeColor = System.Drawing.Color.Black;
            this.labelX2.Location = new System.Drawing.Point(262, 5);
            this.labelX2.Name = "labelX2";
            this.labelX2.Size = new System.Drawing.Size(148, 23);
            this.labelX2.TabIndex = 320;
            this.labelX2.Text = "A底盖涂油检测：";
            this.labelX2.TextAlignment = System.Drawing.StringAlignment.Center;
            // 
            // hAEndCapDispen
            // 
            this.hAEndCapDispen.BackColor = System.Drawing.Color.Transparent;
            this.hAEndCapDispen.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.hAEndCapDispen.brush_region = null;
            this.hAEndCapDispen.DrawModel = false;
            this.hAEndCapDispen.final_region = null;
            this.hAEndCapDispen.Image = null;
            this.hAEndCapDispen.Location = new System.Drawing.Point(59, 5);
            this.hAEndCapDispen.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.hAEndCapDispen.Name = "hAEndCapDispen";
            this.hAEndCapDispen.Size = new System.Drawing.Size(351, 336);
            this.hAEndCapDispen.TabIndex = 321;
            // 
            // hABallFeedCheck
            // 
            this.hABallFeedCheck.BackColor = System.Drawing.Color.Transparent;
            this.hABallFeedCheck.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.hABallFeedCheck.brush_region = null;
            this.hABallFeedCheck.DrawModel = false;
            this.hABallFeedCheck.final_region = null;
            this.hABallFeedCheck.Image = null;
            this.hABallFeedCheck.Location = new System.Drawing.Point(420, 5);
            this.hABallFeedCheck.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.hABallFeedCheck.Name = "hABallFeedCheck";
            this.hABallFeedCheck.Size = new System.Drawing.Size(351, 336);
            this.hABallFeedCheck.TabIndex = 321;
            // 
            // labelX3
            // 
            this.labelX3.BackColor = System.Drawing.Color.LightCoral;
            // 
            // 
            // 
            this.labelX3.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.labelX3.ForeColor = System.Drawing.Color.Black;
            this.labelX3.Location = new System.Drawing.Point(623, 5);
            this.labelX3.Name = "labelX3";
            this.labelX3.Size = new System.Drawing.Size(148, 23);
            this.labelX3.TabIndex = 320;
            this.labelX3.Text = "A珠子供料检测";
            this.labelX3.TextAlignment = System.Drawing.StringAlignment.Center;
            // 
            // hABallPutCheck
            // 
            this.hABallPutCheck.BackColor = System.Drawing.Color.Transparent;
            this.hABallPutCheck.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.hABallPutCheck.brush_region = null;
            this.hABallPutCheck.DrawModel = false;
            this.hABallPutCheck.final_region = null;
            this.hABallPutCheck.Image = null;
            this.hABallPutCheck.Location = new System.Drawing.Point(1140, 5);
            this.hABallPutCheck.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.hABallPutCheck.Name = "hABallPutCheck";
            this.hABallPutCheck.Size = new System.Drawing.Size(351, 336);
            this.hABallPutCheck.TabIndex = 321;
            // 
            // labelX4
            // 
            this.labelX4.BackColor = System.Drawing.Color.LightCoral;
            // 
            // 
            // 
            this.labelX4.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.labelX4.ForeColor = System.Drawing.Color.Black;
            this.labelX4.Location = new System.Drawing.Point(1343, 7);
            this.labelX4.Name = "labelX4";
            this.labelX4.Size = new System.Drawing.Size(148, 23);
            this.labelX4.TabIndex = 320;
            this.labelX4.Text = "A珠子装后检测";
            this.labelX4.TextAlignment = System.Drawing.StringAlignment.Center;
            // 
            // hAG2PutDown
            // 
            this.hAG2PutDown.BackColor = System.Drawing.Color.Transparent;
            this.hAG2PutDown.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.hAG2PutDown.brush_region = null;
            this.hAG2PutDown.DrawModel = false;
            this.hAG2PutDown.final_region = null;
            this.hAG2PutDown.Image = null;
            this.hAG2PutDown.Location = new System.Drawing.Point(417, 347);
            this.hAG2PutDown.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.hAG2PutDown.Name = "hAG2PutDown";
            this.hAG2PutDown.Size = new System.Drawing.Size(351, 336);
            this.hAG2PutDown.TabIndex = 321;
            // 
            // labelX7
            // 
            this.labelX7.BackColor = System.Drawing.Color.LightCoral;
            // 
            // 
            // 
            this.labelX7.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.labelX7.ForeColor = System.Drawing.Color.Black;
            this.labelX7.Location = new System.Drawing.Point(614, 347);
            this.labelX7.Name = "labelX7";
            this.labelX7.Size = new System.Drawing.Size(148, 23);
            this.labelX7.TabIndex = 320;
            this.labelX7.Text = "A侧G2镜头下相机";
            this.labelX7.TextAlignment = System.Drawing.StringAlignment.Center;
            // 
            // hAG2PutUp
            // 
            this.hAG2PutUp.BackColor = System.Drawing.Color.Transparent;
            this.hAG2PutUp.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.hAG2PutUp.brush_region = null;
            this.hAG2PutUp.DrawModel = false;
            this.hAG2PutUp.final_region = null;
            this.hAG2PutUp.Image = null;
            this.hAG2PutUp.Location = new System.Drawing.Point(59, 347);
            this.hAG2PutUp.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.hAG2PutUp.Name = "hAG2PutUp";
            this.hAG2PutUp.Size = new System.Drawing.Size(351, 336);
            this.hAG2PutUp.TabIndex = 321;
            // 
            // labelX6
            // 
            this.labelX6.BackColor = System.Drawing.Color.LightCoral;
            // 
            // 
            // 
            this.labelX6.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.labelX6.ForeColor = System.Drawing.Color.Black;
            this.labelX6.Location = new System.Drawing.Point(262, 347);
            this.labelX6.Name = "labelX6";
            this.labelX6.Size = new System.Drawing.Size(148, 23);
            this.labelX6.TabIndex = 320;
            this.labelX6.Text = "A侧G2镜头上相机";
            this.labelX6.TextAlignment = System.Drawing.StringAlignment.Center;
            // 
            // hAG2OilGuide
            // 
            this.hAG2OilGuide.BackColor = System.Drawing.Color.Transparent;
            this.hAG2OilGuide.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.hAG2OilGuide.brush_region = null;
            this.hAG2OilGuide.DrawModel = false;
            this.hAG2OilGuide.final_region = null;
            this.hAG2OilGuide.Image = null;
            this.hAG2OilGuide.Location = new System.Drawing.Point(777, 349);
            this.hAG2OilGuide.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.hAG2OilGuide.Name = "hAG2OilGuide";
            this.hAG2OilGuide.Size = new System.Drawing.Size(351, 336);
            this.hAG2OilGuide.TabIndex = 321;
            // 
            // labelX5
            // 
            this.labelX5.BackColor = System.Drawing.Color.LightCoral;
            // 
            // 
            // 
            this.labelX5.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.labelX5.ForeColor = System.Drawing.Color.Black;
            this.labelX5.Location = new System.Drawing.Point(980, 350);
            this.labelX5.Name = "labelX5";
            this.labelX5.Size = new System.Drawing.Size(148, 23);
            this.labelX5.TabIndex = 320;
            this.labelX5.Text = "A侧G2镜头涂油引导";
            this.labelX5.TextAlignment = System.Drawing.StringAlignment.Center;
            // 
            // hAG2OilCheck
            // 
            this.hAG2OilCheck.BackColor = System.Drawing.Color.Transparent;
            this.hAG2OilCheck.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.hAG2OilCheck.brush_region = null;
            this.hAG2OilCheck.DrawModel = false;
            this.hAG2OilCheck.final_region = null;
            this.hAG2OilCheck.Image = null;
            this.hAG2OilCheck.Location = new System.Drawing.Point(1140, 347);
            this.hAG2OilCheck.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.hAG2OilCheck.Name = "hAG2OilCheck";
            this.hAG2OilCheck.Size = new System.Drawing.Size(351, 336);
            this.hAG2OilCheck.TabIndex = 321;
            // 
            // labelX8
            // 
            this.labelX8.BackColor = System.Drawing.Color.LightCoral;
            // 
            // 
            // 
            this.labelX8.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.labelX8.ForeColor = System.Drawing.Color.Black;
            this.labelX8.Location = new System.Drawing.Point(1342, 347);
            this.labelX8.Name = "labelX8";
            this.labelX8.Size = new System.Drawing.Size(148, 23);
            this.labelX8.TabIndex = 320;
            this.labelX8.Text = "A侧G2镜头涂油检测";
            this.labelX8.TextAlignment = System.Drawing.StringAlignment.Center;
            // 
            // hABallFeedDoneCheck
            // 
            this.hABallFeedDoneCheck.BackColor = System.Drawing.Color.Transparent;
            this.hABallFeedDoneCheck.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.hABallFeedDoneCheck.brush_region = null;
            this.hABallFeedDoneCheck.DrawModel = false;
            this.hABallFeedDoneCheck.final_region = null;
            this.hABallFeedDoneCheck.Image = null;
            this.hABallFeedDoneCheck.Location = new System.Drawing.Point(779, 7);
            this.hABallFeedDoneCheck.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.hABallFeedDoneCheck.Name = "hABallFeedDoneCheck";
            this.hABallFeedDoneCheck.Size = new System.Drawing.Size(351, 336);
            this.hABallFeedDoneCheck.TabIndex = 321;
            // 
            // labelX9
            // 
            this.labelX9.BackColor = System.Drawing.Color.LightCoral;
            // 
            // 
            // 
            this.labelX9.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.labelX9.ForeColor = System.Drawing.Color.Black;
            this.labelX9.Location = new System.Drawing.Point(982, 9);
            this.labelX9.Name = "labelX9";
            this.labelX9.Size = new System.Drawing.Size(148, 23);
            this.labelX9.TabIndex = 320;
            this.labelX9.Text = "A珠子供料后检测";
            this.labelX9.TextAlignment = System.Drawing.StringAlignment.Center;
            // 
            // Form_Auto_StationImageShow
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(1786, 698);
            this.Controls.Add(this.labelX9);
            this.Controls.Add(this.labelX4);
            this.Controls.Add(this.labelX3);
            this.Controls.Add(this.labelX6);
            this.Controls.Add(this.labelX8);
            this.Controls.Add(this.labelX5);
            this.Controls.Add(this.labelX7);
            this.Controls.Add(this.labelX2);
            this.Controls.Add(this.hAG2PutUp);
            this.Controls.Add(this.hABallFeedDoneCheck);
            this.Controls.Add(this.hABallPutCheck);
            this.Controls.Add(this.hABallFeedCheck);
            this.Controls.Add(this.hAG2OilCheck);
            this.Controls.Add(this.hAG2OilGuide);
            this.Controls.Add(this.hAG2PutDown);
            this.Controls.Add(this.hAEndCapDispen);
            this.Controls.Add(this.labelX1);
            this.DoubleBuffered = true;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "Form_Auto_StationImageShow";
            this.Text = "Form_B侧Tray盘显示";
            this.Load += new System.EventHandler(this.Form_Auto_BarryTray_Load);
            this.ResumeLayout(false);

        }

        #endregion
        private DevComponents.DotNetBar.LabelX labelX1;
        private System.Windows.Forms.Timer timer1;
        private DevComponents.DotNetBar.LabelX labelX2;
        private ChoiceTech.Halcon.Control.HWindow_Final hAEndCapDispen;
        private ChoiceTech.Halcon.Control.HWindow_Final hABallFeedCheck;
        private DevComponents.DotNetBar.LabelX labelX3;
        private ChoiceTech.Halcon.Control.HWindow_Final hABallPutCheck;
        private DevComponents.DotNetBar.LabelX labelX4;
        private ChoiceTech.Halcon.Control.HWindow_Final hAG2PutDown;
        private DevComponents.DotNetBar.LabelX labelX7;
        private ChoiceTech.Halcon.Control.HWindow_Final hAG2PutUp;
        private DevComponents.DotNetBar.LabelX labelX6;
        private ChoiceTech.Halcon.Control.HWindow_Final hAG2OilGuide;
        private DevComponents.DotNetBar.LabelX labelX5;
        private ChoiceTech.Halcon.Control.HWindow_Final hAG2OilCheck;
        private DevComponents.DotNetBar.LabelX labelX8;
        private ChoiceTech.Halcon.Control.HWindow_Final hABallFeedDoneCheck;
        private DevComponents.DotNetBar.LabelX labelX9;
    }
}