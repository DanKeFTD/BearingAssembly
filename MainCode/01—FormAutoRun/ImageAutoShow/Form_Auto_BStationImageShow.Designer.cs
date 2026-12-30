
namespace AttachMachine
{

    partial class Form_Auto_BStationImageShow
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
            this.hBBallFeedCheck = new ChoiceTech.Halcon.Control.HWindow_Final();
            this.labelX3 = new DevComponents.DotNetBar.LabelX();
            this.hBBallPutGuide = new ChoiceTech.Halcon.Control.HWindow_Final();
            this.labelX4 = new DevComponents.DotNetBar.LabelX();
            this.hBTopCapDown = new ChoiceTech.Halcon.Control.HWindow_Final();
            this.labelX7 = new DevComponents.DotNetBar.LabelX();
            this.hBTopCapUp = new ChoiceTech.Halcon.Control.HWindow_Final();
            this.labelX6 = new DevComponents.DotNetBar.LabelX();
            this.hBBallPutCheck = new ChoiceTech.Halcon.Control.HWindow_Final();
            this.labelX2 = new DevComponents.DotNetBar.LabelX();
            this.hBCrueInspect = new ChoiceTech.Halcon.Control.HWindow_Final();
            this.hBDispense = new ChoiceTech.Halcon.Control.HWindow_Final();
            this.labelX5 = new DevComponents.DotNetBar.LabelX();
            this.labelX8 = new DevComponents.DotNetBar.LabelX();
            this.hBBallFeedDoneCheck = new ChoiceTech.Halcon.Control.HWindow_Final();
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
            // hBBallFeedCheck
            // 
            this.hBBallFeedCheck.BackColor = System.Drawing.Color.Transparent;
            this.hBBallFeedCheck.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.hBBallFeedCheck.brush_region = null;
            this.hBBallFeedCheck.DrawModel = false;
            this.hBBallFeedCheck.final_region = null;
            this.hBBallFeedCheck.Image = null;
            this.hBBallFeedCheck.Location = new System.Drawing.Point(8, 3);
            this.hBBallFeedCheck.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.hBBallFeedCheck.Name = "hBBallFeedCheck";
            this.hBBallFeedCheck.Size = new System.Drawing.Size(351, 336);
            this.hBBallFeedCheck.TabIndex = 321;
            // 
            // labelX3
            // 
            this.labelX3.BackColor = System.Drawing.Color.LightCoral;
            // 
            // 
            // 
            this.labelX3.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.labelX3.ForeColor = System.Drawing.Color.Black;
            this.labelX3.Location = new System.Drawing.Point(211, 6);
            this.labelX3.Name = "labelX3";
            this.labelX3.Size = new System.Drawing.Size(148, 23);
            this.labelX3.TabIndex = 320;
            this.labelX3.Text = "B珠子供料检测";
            this.labelX3.TextAlignment = System.Drawing.StringAlignment.Center;
            // 
            // hBBallPutGuide
            // 
            this.hBBallPutGuide.BackColor = System.Drawing.Color.Transparent;
            this.hBBallPutGuide.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.hBBallPutGuide.brush_region = null;
            this.hBBallPutGuide.DrawModel = false;
            this.hBBallPutGuide.final_region = null;
            this.hBBallPutGuide.Image = null;
            this.hBBallPutGuide.Location = new System.Drawing.Point(717, 2);
            this.hBBallPutGuide.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.hBBallPutGuide.Name = "hBBallPutGuide";
            this.hBBallPutGuide.Size = new System.Drawing.Size(351, 336);
            this.hBBallPutGuide.TabIndex = 321;
            // 
            // labelX4
            // 
            this.labelX4.BackColor = System.Drawing.Color.LightCoral;
            // 
            // 
            // 
            this.labelX4.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.labelX4.ForeColor = System.Drawing.Color.Black;
            this.labelX4.Location = new System.Drawing.Point(916, 4);
            this.labelX4.Name = "labelX4";
            this.labelX4.Size = new System.Drawing.Size(148, 23);
            this.labelX4.TabIndex = 320;
            this.labelX4.Text = "B珠子安装引导";
            this.labelX4.TextAlignment = System.Drawing.StringAlignment.Center;
            // 
            // hBTopCapDown
            // 
            this.hBTopCapDown.BackColor = System.Drawing.Color.Transparent;
            this.hBTopCapDown.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.hBTopCapDown.brush_region = null;
            this.hBTopCapDown.DrawModel = false;
            this.hBTopCapDown.final_region = null;
            this.hBTopCapDown.Image = null;
            this.hBTopCapDown.Location = new System.Drawing.Point(368, 347);
            this.hBTopCapDown.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.hBTopCapDown.Name = "hBTopCapDown";
            this.hBTopCapDown.Size = new System.Drawing.Size(351, 336);
            this.hBTopCapDown.TabIndex = 321;
            // 
            // labelX7
            // 
            this.labelX7.BackColor = System.Drawing.Color.LightCoral;
            // 
            // 
            // 
            this.labelX7.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.labelX7.ForeColor = System.Drawing.Color.Black;
            this.labelX7.Location = new System.Drawing.Point(570, 347);
            this.labelX7.Name = "labelX7";
            this.labelX7.Size = new System.Drawing.Size(148, 23);
            this.labelX7.TabIndex = 320;
            this.labelX7.Text = "B侧底盖引导下相机";
            this.labelX7.TextAlignment = System.Drawing.StringAlignment.Center;
            // 
            // hBTopCapUp
            // 
            this.hBTopCapUp.BackColor = System.Drawing.Color.Transparent;
            this.hBTopCapUp.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.hBTopCapUp.brush_region = null;
            this.hBTopCapUp.DrawModel = false;
            this.hBTopCapUp.final_region = null;
            this.hBTopCapUp.Image = null;
            this.hBTopCapUp.Location = new System.Drawing.Point(10, 347);
            this.hBTopCapUp.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.hBTopCapUp.Name = "hBTopCapUp";
            this.hBTopCapUp.Size = new System.Drawing.Size(351, 336);
            this.hBTopCapUp.TabIndex = 321;
            // 
            // labelX6
            // 
            this.labelX6.BackColor = System.Drawing.Color.LightCoral;
            // 
            // 
            // 
            this.labelX6.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.labelX6.ForeColor = System.Drawing.Color.Black;
            this.labelX6.Location = new System.Drawing.Point(213, 347);
            this.labelX6.Name = "labelX6";
            this.labelX6.Size = new System.Drawing.Size(148, 23);
            this.labelX6.TabIndex = 320;
            this.labelX6.Text = "B侧底盖引导上相机";
            this.labelX6.TextAlignment = System.Drawing.StringAlignment.Center;
            // 
            // hBBallPutCheck
            // 
            this.hBBallPutCheck.BackColor = System.Drawing.Color.Transparent;
            this.hBBallPutCheck.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.hBBallPutCheck.brush_region = null;
            this.hBBallPutCheck.DrawModel = false;
            this.hBBallPutCheck.final_region = null;
            this.hBBallPutCheck.Image = null;
            this.hBBallPutCheck.Location = new System.Drawing.Point(1072, 2);
            this.hBBallPutCheck.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.hBBallPutCheck.Name = "hBBallPutCheck";
            this.hBBallPutCheck.Size = new System.Drawing.Size(351, 336);
            this.hBBallPutCheck.TabIndex = 321;
            // 
            // labelX2
            // 
            this.labelX2.BackColor = System.Drawing.Color.LightCoral;
            // 
            // 
            // 
            this.labelX2.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.labelX2.ForeColor = System.Drawing.Color.Black;
            this.labelX2.Location = new System.Drawing.Point(1274, 4);
            this.labelX2.Name = "labelX2";
            this.labelX2.Size = new System.Drawing.Size(148, 23);
            this.labelX2.TabIndex = 320;
            this.labelX2.Text = "B珠子装后检测";
            this.labelX2.TextAlignment = System.Drawing.StringAlignment.Center;
            // 
            // hBCrueInspect
            // 
            this.hBCrueInspect.BackColor = System.Drawing.Color.Transparent;
            this.hBCrueInspect.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.hBCrueInspect.brush_region = null;
            this.hBCrueInspect.DrawModel = false;
            this.hBCrueInspect.final_region = null;
            this.hBCrueInspect.Image = null;
            this.hBCrueInspect.Location = new System.Drawing.Point(1426, 348);
            this.hBCrueInspect.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.hBCrueInspect.Name = "hBCrueInspect";
            this.hBCrueInspect.Size = new System.Drawing.Size(351, 336);
            this.hBCrueInspect.TabIndex = 321;
            // 
            // hBDispense
            // 
            this.hBDispense.BackColor = System.Drawing.Color.Transparent;
            this.hBDispense.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.hBDispense.brush_region = null;
            this.hBDispense.DrawModel = false;
            this.hBDispense.final_region = null;
            this.hBDispense.Image = null;
            this.hBDispense.Location = new System.Drawing.Point(1426, 3);
            this.hBDispense.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.hBDispense.Name = "hBDispense";
            this.hBDispense.Size = new System.Drawing.Size(351, 336);
            this.hBDispense.TabIndex = 321;
            // 
            // labelX5
            // 
            this.labelX5.BackColor = System.Drawing.Color.LightCoral;
            // 
            // 
            // 
            this.labelX5.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.labelX5.ForeColor = System.Drawing.Color.Black;
            this.labelX5.Location = new System.Drawing.Point(1628, 348);
            this.labelX5.Name = "labelX5";
            this.labelX5.Size = new System.Drawing.Size(148, 23);
            this.labelX5.TabIndex = 320;
            this.labelX5.Text = "B侧面固化检测";
            this.labelX5.TextAlignment = System.Drawing.StringAlignment.Center;
            // 
            // labelX8
            // 
            this.labelX8.BackColor = System.Drawing.Color.LightCoral;
            // 
            // 
            // 
            this.labelX8.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.labelX8.ForeColor = System.Drawing.Color.Black;
            this.labelX8.Location = new System.Drawing.Point(1629, 3);
            this.labelX8.Name = "labelX8";
            this.labelX8.Size = new System.Drawing.Size(148, 23);
            this.labelX8.TabIndex = 320;
            this.labelX8.Text = "B侧点胶引导";
            this.labelX8.TextAlignment = System.Drawing.StringAlignment.Center;
            // 
            // hBBallFeedDoneCheck
            // 
            this.hBBallFeedDoneCheck.BackColor = System.Drawing.Color.Transparent;
            this.hBBallFeedDoneCheck.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.hBBallFeedDoneCheck.brush_region = null;
            this.hBBallFeedDoneCheck.DrawModel = false;
            this.hBBallFeedDoneCheck.final_region = null;
            this.hBBallFeedDoneCheck.Image = null;
            this.hBBallFeedDoneCheck.Location = new System.Drawing.Point(362, 3);
            this.hBBallFeedDoneCheck.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.hBBallFeedDoneCheck.Name = "hBBallFeedDoneCheck";
            this.hBBallFeedDoneCheck.Size = new System.Drawing.Size(351, 336);
            this.hBBallFeedDoneCheck.TabIndex = 321;
            // 
            // labelX9
            // 
            this.labelX9.BackColor = System.Drawing.Color.LightCoral;
            // 
            // 
            // 
            this.labelX9.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.labelX9.ForeColor = System.Drawing.Color.Black;
            this.labelX9.Location = new System.Drawing.Point(565, 4);
            this.labelX9.Name = "labelX9";
            this.labelX9.Size = new System.Drawing.Size(148, 23);
            this.labelX9.TabIndex = 320;
            this.labelX9.Text = "B珠子取料后检测";
            this.labelX9.TextAlignment = System.Drawing.StringAlignment.Center;
            // 
            // Form_Auto_BStationImageShow
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(1786, 698);
            this.Controls.Add(this.labelX2);
            this.Controls.Add(this.labelX4);
            this.Controls.Add(this.labelX9);
            this.Controls.Add(this.labelX3);
            this.Controls.Add(this.labelX8);
            this.Controls.Add(this.labelX6);
            this.Controls.Add(this.labelX5);
            this.Controls.Add(this.labelX7);
            this.Controls.Add(this.hBDispense);
            this.Controls.Add(this.hBTopCapUp);
            this.Controls.Add(this.hBBallPutCheck);
            this.Controls.Add(this.hBBallPutGuide);
            this.Controls.Add(this.hBCrueInspect);
            this.Controls.Add(this.hBBallFeedDoneCheck);
            this.Controls.Add(this.hBBallFeedCheck);
            this.Controls.Add(this.hBTopCapDown);
            this.Controls.Add(this.labelX1);
            this.DoubleBuffered = true;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "Form_Auto_BStationImageShow";
            this.Text = "Form_B侧Tray盘显示";
            this.ResumeLayout(false);

        }

        #endregion
        private DevComponents.DotNetBar.LabelX labelX1;
        private System.Windows.Forms.Timer timer1;
        private ChoiceTech.Halcon.Control.HWindow_Final hBBallFeedCheck;
        private DevComponents.DotNetBar.LabelX labelX3;
        private ChoiceTech.Halcon.Control.HWindow_Final hBBallPutGuide;
        private DevComponents.DotNetBar.LabelX labelX4;
        private ChoiceTech.Halcon.Control.HWindow_Final hBTopCapDown;
        private DevComponents.DotNetBar.LabelX labelX7;
        private ChoiceTech.Halcon.Control.HWindow_Final hBTopCapUp;
        private DevComponents.DotNetBar.LabelX labelX6;
        private ChoiceTech.Halcon.Control.HWindow_Final hBBallPutCheck;
        private DevComponents.DotNetBar.LabelX labelX2;
        private ChoiceTech.Halcon.Control.HWindow_Final hBCrueInspect;
        private ChoiceTech.Halcon.Control.HWindow_Final hBDispense;
        private DevComponents.DotNetBar.LabelX labelX5;
        private DevComponents.DotNetBar.LabelX labelX8;
        private ChoiceTech.Halcon.Control.HWindow_Final hBBallFeedDoneCheck;
        private DevComponents.DotNetBar.LabelX labelX9;
    }
}