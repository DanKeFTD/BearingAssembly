namespace AttachMachine
{

    partial class Form_Auto_TrayImageShow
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

            //===== 2026-11-26 修改：12 个图像窗口按「上层左侧 A 侧 Tray / 下层右侧 B 侧 Tray，各 3 路上相机 + 3 路下相机」重排 =====
            // 旧控件名 -> 新控件名（旧的可执行定义已删除，否则同名控件重复定义会让 VS 设计器打不开）：
            //   hATrayUp       (31,27,272x265)   -> hATrayUpShell      (15,10,278x320)    左 外壳 上相机   CheckHW[0]
            //   hWindow_Final1 (323,27,272x265)  -> hATrayUpG2         (305,10,278x320)   左 G2镜头 上相机 CheckHW[1]
            //   hWindow_Final2 (613,27,272x265)  -> hATrayUpG3         (595,10,278x320)   左 G3镜头 上相机 CheckHW[2]
            //   hATrayDown     (31,348,272x274)  -> hATrayDownShell    (913,10,278x320)   左 外壳 下相机   CheckHW[0]
            //   hWindow_Final6 (323,348,272x274) -> hATrayDownG2       (1203,10,278x320)  左 G2镜头 下相机 CheckHW[1]
            //   hWindow_Final7 (613,332,272x274) -> hATrayDownG3       (1493,10,278x320)  左 G3镜头 下相机 CheckHW[2]
            //   hWindow_Final3 (893,27,272x265)  -> hBTrayUpCap        (15,358,278x320)   右 底盖 上相机   CheckHW[0]
            //   hWindow_Final4 (1172,26,272x265) -> hBTrayUpProduct    (305,358,278x320)  右 成品 上相机   CheckHW[1]
            //   hWindow_Final5 (1452,27,272x265) -> hBTrayUpG3         (595,358,278x320)  右 G3镜头 上相机 CheckHW[2]
            //   hWindow_Final8 (892,332,272x274) -> hBTrayDownCap      (913,358,278x320)  右 底盖 下相机   CheckHW[0]
            //   hWindow_Final9 (1184,332,272x274)-> hBTrayDownProduct  (1203,358,278x320) 右 成品 下相机   CheckHW[1]
            //   hWindow_Final10(1464,322,272x274)-> hBTrayDownG3       (1493,358,278x320) 右 G3镜头 下相机 CheckHW[2]
            // 旧标签名 -> 新标签名（旧文本全部是复制粘贴残留的「左侧壳Up / 左侧壳Down」）：
            //   labelX2..labelX7 (上排) -> lblATrayUpShell / lblATrayUpG2 / lblATrayUpG3 / lblATrayDownShell / lblATrayDownG2 / lblATrayDownG3
            //   labelX8..labelX13(下排) -> lblBTrayUpCap / lblBTrayUpProduct / lblBTrayUpG3 / lblBTrayDownCap / lblBTrayDownProduct / lblBTrayDownG3
            // 布局规律：窗口统一 278x320，标签统一 76x20 贴在窗口内左上角；
            //          列 X = 15/305/595 | 913/1203/1493（列距 290，第 3、4 列之间多留 28 供分隔条）；
            //          上层 Y = 10，下层 Y = 358；上相机标签浅珊瑚(LightCoral)，下相机标签浅钢蓝(LightSteelBlue)。
            this.lblSepVertical = new DevComponents.DotNetBar.LabelX();
            this.lblSepHorizontal = new DevComponents.DotNetBar.LabelX();

            this.lblATrayUpShell = new DevComponents.DotNetBar.LabelX();
            this.lblATrayUpG2 = new DevComponents.DotNetBar.LabelX();
            this.lblATrayUpG3 = new DevComponents.DotNetBar.LabelX();
            this.lblATrayDownShell = new DevComponents.DotNetBar.LabelX();
            this.lblATrayDownG2 = new DevComponents.DotNetBar.LabelX();
            this.lblATrayDownG3 = new DevComponents.DotNetBar.LabelX();
            this.lblBTrayUpCap = new DevComponents.DotNetBar.LabelX();
            this.lblBTrayUpProduct = new DevComponents.DotNetBar.LabelX();
            this.lblBTrayUpG3 = new DevComponents.DotNetBar.LabelX();
            this.lblBTrayDownCap = new DevComponents.DotNetBar.LabelX();
            this.lblBTrayDownProduct = new DevComponents.DotNetBar.LabelX();
            this.lblBTrayDownG3 = new DevComponents.DotNetBar.LabelX();

            this.hATrayUpShell = new ChoiceTech.Halcon.Control.HWindow_Final();
            this.hATrayUpG2 = new ChoiceTech.Halcon.Control.HWindow_Final();
            this.hATrayUpG3 = new ChoiceTech.Halcon.Control.HWindow_Final();
            this.hATrayDownShell = new ChoiceTech.Halcon.Control.HWindow_Final();
            this.hATrayDownG2 = new ChoiceTech.Halcon.Control.HWindow_Final();
            this.hATrayDownG3 = new ChoiceTech.Halcon.Control.HWindow_Final();
            this.hBTrayUpCap = new ChoiceTech.Halcon.Control.HWindow_Final();
            this.hBTrayUpProduct = new ChoiceTech.Halcon.Control.HWindow_Final();
            this.hBTrayUpG3 = new ChoiceTech.Halcon.Control.HWindow_Final();
            this.hBTrayDownCap = new ChoiceTech.Halcon.Control.HWindow_Final();
            this.hBTrayDownProduct = new ChoiceTech.Halcon.Control.HWindow_Final();
            this.hBTrayDownG3 = new ChoiceTech.Halcon.Control.HWindow_Final();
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
            // lblSepVertical
            // 
            this.lblSepVertical.BackColor = System.Drawing.Color.Gainsboro;
            // 
            // 
            // 
            this.lblSepVertical.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.lblSepVertical.ForeColor = System.Drawing.Color.Black;
            this.lblSepVertical.Location = new System.Drawing.Point(893, 10);
            this.lblSepVertical.Name = "lblSepVertical";
            this.lblSepVertical.Size = new System.Drawing.Size(2, 668);
            this.lblSepVertical.TabIndex = 300;
            // 
            // lblSepHorizontal
            // 
            this.lblSepHorizontal.BackColor = System.Drawing.Color.Gainsboro;
            // 
            // 
            // 
            this.lblSepHorizontal.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.lblSepHorizontal.ForeColor = System.Drawing.Color.Black;
            this.lblSepHorizontal.Location = new System.Drawing.Point(15, 344);
            this.lblSepHorizontal.Name = "lblSepHorizontal";
            this.lblSepHorizontal.Size = new System.Drawing.Size(1756, 2);
            this.lblSepHorizontal.TabIndex = 301;
            // 
            // lblATrayUpShell
            // 
            this.lblATrayUpShell.BackColor = System.Drawing.Color.LightCoral;
            // 
            // 
            // 
            this.lblATrayUpShell.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.lblATrayUpShell.ForeColor = System.Drawing.Color.Black;
            this.lblATrayUpShell.Location = new System.Drawing.Point(15, 10);
            this.lblATrayUpShell.Name = "lblATrayUpShell";
            this.lblATrayUpShell.Size = new System.Drawing.Size(84, 20);
            this.lblATrayUpShell.TabIndex = 201;
            this.lblATrayUpShell.Text = "左外壳UP";
            this.lblATrayUpShell.TextAlignment = System.Drawing.StringAlignment.Center;
            // 
            // hATrayUpShell
            // 
            this.hATrayUpShell.BackColor = System.Drawing.Color.Transparent;
            this.hATrayUpShell.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.hATrayUpShell.brush_region = null;
            this.hATrayUpShell.DrawModel = false;
            this.hATrayUpShell.final_region = null;
            this.hATrayUpShell.Image = null;
            this.hATrayUpShell.Location = new System.Drawing.Point(15, 10);
            this.hATrayUpShell.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.hATrayUpShell.Name = "hATrayUpShell";
            this.hATrayUpShell.Size = new System.Drawing.Size(278, 320);
            this.hATrayUpShell.TabIndex = 101;
            // 
            // lblATrayUpG2
            // 
            this.lblATrayUpG2.BackColor = System.Drawing.Color.LightCoral;
            // 
            // 
            // 
            this.lblATrayUpG2.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.lblATrayUpG2.ForeColor = System.Drawing.Color.Black;
            this.lblATrayUpG2.Location = new System.Drawing.Point(305, 10);
            this.lblATrayUpG2.Name = "lblATrayUpG2";
            this.lblATrayUpG2.Size = new System.Drawing.Size(84, 20);
            this.lblATrayUpG2.TabIndex = 202;
            this.lblATrayUpG2.Text = "左G2UP";
            this.lblATrayUpG2.TextAlignment = System.Drawing.StringAlignment.Center;
            // 
            // hATrayUpG2
            // 
            this.hATrayUpG2.BackColor = System.Drawing.Color.Transparent;
            this.hATrayUpG2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.hATrayUpG2.brush_region = null;
            this.hATrayUpG2.DrawModel = false;
            this.hATrayUpG2.final_region = null;
            this.hATrayUpG2.Image = null;
            this.hATrayUpG2.Location = new System.Drawing.Point(305, 10);
            this.hATrayUpG2.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.hATrayUpG2.Name = "hATrayUpG2";
            this.hATrayUpG2.Size = new System.Drawing.Size(278, 320);
            this.hATrayUpG2.TabIndex = 102;
            // 
            // lblATrayUpG3
            // 
            this.lblATrayUpG3.BackColor = System.Drawing.Color.LightCoral;
            // 
            // 
            // 
            this.lblATrayUpG3.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.lblATrayUpG3.ForeColor = System.Drawing.Color.Black;
            this.lblATrayUpG3.Location = new System.Drawing.Point(595, 10);
            this.lblATrayUpG3.Name = "lblATrayUpG3";
            this.lblATrayUpG3.Size = new System.Drawing.Size(84, 20);
            this.lblATrayUpG3.TabIndex = 203;
            this.lblATrayUpG3.Text = "左G3UP";
            this.lblATrayUpG3.TextAlignment = System.Drawing.StringAlignment.Center;
            // 
            // hATrayUpG3
            // 
            this.hATrayUpG3.BackColor = System.Drawing.Color.Transparent;
            this.hATrayUpG3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.hATrayUpG3.brush_region = null;
            this.hATrayUpG3.DrawModel = false;
            this.hATrayUpG3.final_region = null;
            this.hATrayUpG3.Image = null;
            this.hATrayUpG3.Location = new System.Drawing.Point(595, 10);
            this.hATrayUpG3.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.hATrayUpG3.Name = "hATrayUpG3";
            this.hATrayUpG3.Size = new System.Drawing.Size(278, 320);
            this.hATrayUpG3.TabIndex = 103;
            // 
            // lblATrayDownShell
            // 
            this.lblATrayDownShell.BackColor = System.Drawing.Color.LightSteelBlue;
            // 
            // 
            // 
            this.lblATrayDownShell.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.lblATrayDownShell.ForeColor = System.Drawing.Color.Black;
            this.lblATrayDownShell.Location = new System.Drawing.Point(913, 10);
            this.lblATrayDownShell.Name = "lblATrayDownShell";
            this.lblATrayDownShell.Size = new System.Drawing.Size(84, 20);
            this.lblATrayDownShell.TabIndex = 204;
            this.lblATrayDownShell.Text = "左外壳DN";
            this.lblATrayDownShell.TextAlignment = System.Drawing.StringAlignment.Center;
            // 
            // hATrayDownShell
            // 
            this.hATrayDownShell.BackColor = System.Drawing.Color.Transparent;
            this.hATrayDownShell.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.hATrayDownShell.brush_region = null;
            this.hATrayDownShell.DrawModel = false;
            this.hATrayDownShell.final_region = null;
            this.hATrayDownShell.Image = null;
            this.hATrayDownShell.Location = new System.Drawing.Point(913, 10);
            this.hATrayDownShell.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.hATrayDownShell.Name = "hATrayDownShell";
            this.hATrayDownShell.Size = new System.Drawing.Size(278, 320);
            this.hATrayDownShell.TabIndex = 104;
            // 
            // lblATrayDownG2
            // 
            this.lblATrayDownG2.BackColor = System.Drawing.Color.LightSteelBlue;
            // 
            // 
            // 
            this.lblATrayDownG2.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.lblATrayDownG2.ForeColor = System.Drawing.Color.Black;
            this.lblATrayDownG2.Location = new System.Drawing.Point(1203, 10);
            this.lblATrayDownG2.Name = "lblATrayDownG2";
            this.lblATrayDownG2.Size = new System.Drawing.Size(84, 20);
            this.lblATrayDownG2.TabIndex = 205;
            this.lblATrayDownG2.Text = "左G2DN";
            this.lblATrayDownG2.TextAlignment = System.Drawing.StringAlignment.Center;
            // 
            // hATrayDownG2
            // 
            this.hATrayDownG2.BackColor = System.Drawing.Color.Transparent;
            this.hATrayDownG2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.hATrayDownG2.brush_region = null;
            this.hATrayDownG2.DrawModel = false;
            this.hATrayDownG2.final_region = null;
            this.hATrayDownG2.Image = null;
            this.hATrayDownG2.Location = new System.Drawing.Point(1203, 10);
            this.hATrayDownG2.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.hATrayDownG2.Name = "hATrayDownG2";
            this.hATrayDownG2.Size = new System.Drawing.Size(278, 320);
            this.hATrayDownG2.TabIndex = 105;
            // 
            // lblATrayDownG3
            // 
            this.lblATrayDownG3.BackColor = System.Drawing.Color.LightSteelBlue;
            // 
            // 
            // 
            this.lblATrayDownG3.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.lblATrayDownG3.ForeColor = System.Drawing.Color.Black;
            this.lblATrayDownG3.Location = new System.Drawing.Point(1493, 10);
            this.lblATrayDownG3.Name = "lblATrayDownG3";
            this.lblATrayDownG3.Size = new System.Drawing.Size(84, 20);
            this.lblATrayDownG3.TabIndex = 206;
            this.lblATrayDownG3.Text = "左G3DN";
            this.lblATrayDownG3.TextAlignment = System.Drawing.StringAlignment.Center;
            // 
            // hATrayDownG3
            // 
            this.hATrayDownG3.BackColor = System.Drawing.Color.Transparent;
            this.hATrayDownG3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.hATrayDownG3.brush_region = null;
            this.hATrayDownG3.DrawModel = false;
            this.hATrayDownG3.final_region = null;
            this.hATrayDownG3.Image = null;
            this.hATrayDownG3.Location = new System.Drawing.Point(1493, 10);
            this.hATrayDownG3.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.hATrayDownG3.Name = "hATrayDownG3";
            this.hATrayDownG3.Size = new System.Drawing.Size(278, 320);
            this.hATrayDownG3.TabIndex = 106;
            // 
            // lblBTrayUpCap
            // 
            this.lblBTrayUpCap.BackColor = System.Drawing.Color.LightCoral;
            // 
            // 
            // 
            this.lblBTrayUpCap.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.lblBTrayUpCap.ForeColor = System.Drawing.Color.Black;
            this.lblBTrayUpCap.Location = new System.Drawing.Point(15, 358);
            this.lblBTrayUpCap.Name = "lblBTrayUpCap";
            this.lblBTrayUpCap.Size = new System.Drawing.Size(84, 20);
            this.lblBTrayUpCap.TabIndex = 207;
            this.lblBTrayUpCap.Text = "右底盖UP";
            this.lblBTrayUpCap.TextAlignment = System.Drawing.StringAlignment.Center;
            // 
            // hBTrayUpCap
            // 
            this.hBTrayUpCap.BackColor = System.Drawing.Color.Transparent;
            this.hBTrayUpCap.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.hBTrayUpCap.brush_region = null;
            this.hBTrayUpCap.DrawModel = false;
            this.hBTrayUpCap.final_region = null;
            this.hBTrayUpCap.Image = null;
            this.hBTrayUpCap.Location = new System.Drawing.Point(15, 358);
            this.hBTrayUpCap.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.hBTrayUpCap.Name = "hBTrayUpCap";
            this.hBTrayUpCap.Size = new System.Drawing.Size(278, 320);
            this.hBTrayUpCap.TabIndex = 107;
            // 
            // lblBTrayUpProduct
            // 
            this.lblBTrayUpProduct.BackColor = System.Drawing.Color.LightCoral;
            // 
            // 
            // 
            this.lblBTrayUpProduct.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.lblBTrayUpProduct.ForeColor = System.Drawing.Color.Black;
            this.lblBTrayUpProduct.Location = new System.Drawing.Point(305, 358);
            this.lblBTrayUpProduct.Name = "lblBTrayUpProduct";
            this.lblBTrayUpProduct.Size = new System.Drawing.Size(84, 20);
            this.lblBTrayUpProduct.TabIndex = 208;
            this.lblBTrayUpProduct.Text = "右成品UP";
            this.lblBTrayUpProduct.TextAlignment = System.Drawing.StringAlignment.Center;
            // 
            // hBTrayUpProduct
            // 
            this.hBTrayUpProduct.BackColor = System.Drawing.Color.Transparent;
            this.hBTrayUpProduct.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.hBTrayUpProduct.brush_region = null;
            this.hBTrayUpProduct.DrawModel = false;
            this.hBTrayUpProduct.final_region = null;
            this.hBTrayUpProduct.Image = null;
            this.hBTrayUpProduct.Location = new System.Drawing.Point(305, 358);
            this.hBTrayUpProduct.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.hBTrayUpProduct.Name = "hBTrayUpProduct";
            this.hBTrayUpProduct.Size = new System.Drawing.Size(278, 320);
            this.hBTrayUpProduct.TabIndex = 108;
            // 
            // lblBTrayUpG3
            // 
            this.lblBTrayUpG3.BackColor = System.Drawing.Color.LightCoral;
            // 
            // 
            // 
            this.lblBTrayUpG3.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.lblBTrayUpG3.ForeColor = System.Drawing.Color.Black;
            this.lblBTrayUpG3.Location = new System.Drawing.Point(595, 358);
            this.lblBTrayUpG3.Name = "lblBTrayUpG3";
            this.lblBTrayUpG3.Size = new System.Drawing.Size(84, 20);
            this.lblBTrayUpG3.TabIndex = 209;
            this.lblBTrayUpG3.Text = "右G3UP";
            this.lblBTrayUpG3.TextAlignment = System.Drawing.StringAlignment.Center;
            // 
            // hBTrayUpG3
            // 
            this.hBTrayUpG3.BackColor = System.Drawing.Color.Transparent;
            this.hBTrayUpG3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.hBTrayUpG3.brush_region = null;
            this.hBTrayUpG3.DrawModel = false;
            this.hBTrayUpG3.final_region = null;
            this.hBTrayUpG3.Image = null;
            this.hBTrayUpG3.Location = new System.Drawing.Point(595, 358);
            this.hBTrayUpG3.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.hBTrayUpG3.Name = "hBTrayUpG3";
            this.hBTrayUpG3.Size = new System.Drawing.Size(278, 320);
            this.hBTrayUpG3.TabIndex = 109;
            // 
            // lblBTrayDownCap
            // 
            this.lblBTrayDownCap.BackColor = System.Drawing.Color.LightSteelBlue;
            // 
            // 
            // 
            this.lblBTrayDownCap.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.lblBTrayDownCap.ForeColor = System.Drawing.Color.Black;
            this.lblBTrayDownCap.Location = new System.Drawing.Point(913, 358);
            this.lblBTrayDownCap.Name = "lblBTrayDownCap";
            this.lblBTrayDownCap.Size = new System.Drawing.Size(84, 20);
            this.lblBTrayDownCap.TabIndex = 210;
            this.lblBTrayDownCap.Text = "右底盖DN";
            this.lblBTrayDownCap.TextAlignment = System.Drawing.StringAlignment.Center;
            // 
            // hBTrayDownCap
            // 
            this.hBTrayDownCap.BackColor = System.Drawing.Color.Transparent;
            this.hBTrayDownCap.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.hBTrayDownCap.brush_region = null;
            this.hBTrayDownCap.DrawModel = false;
            this.hBTrayDownCap.final_region = null;
            this.hBTrayDownCap.Image = null;
            this.hBTrayDownCap.Location = new System.Drawing.Point(913, 358);
            this.hBTrayDownCap.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.hBTrayDownCap.Name = "hBTrayDownCap";
            this.hBTrayDownCap.Size = new System.Drawing.Size(278, 320);
            this.hBTrayDownCap.TabIndex = 110;
            // 
            // lblBTrayDownProduct
            // 
            this.lblBTrayDownProduct.BackColor = System.Drawing.Color.LightSteelBlue;
            // 
            // 
            // 
            this.lblBTrayDownProduct.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.lblBTrayDownProduct.ForeColor = System.Drawing.Color.Black;
            this.lblBTrayDownProduct.Location = new System.Drawing.Point(1203, 358);
            this.lblBTrayDownProduct.Name = "lblBTrayDownProduct";
            this.lblBTrayDownProduct.Size = new System.Drawing.Size(84, 20);
            this.lblBTrayDownProduct.TabIndex = 211;
            this.lblBTrayDownProduct.Text = "右成品DN";
            this.lblBTrayDownProduct.TextAlignment = System.Drawing.StringAlignment.Center;
            // 
            // hBTrayDownProduct
            // 
            this.hBTrayDownProduct.BackColor = System.Drawing.Color.Transparent;
            this.hBTrayDownProduct.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.hBTrayDownProduct.brush_region = null;
            this.hBTrayDownProduct.DrawModel = false;
            this.hBTrayDownProduct.final_region = null;
            this.hBTrayDownProduct.Image = null;
            this.hBTrayDownProduct.Location = new System.Drawing.Point(1203, 358);
            this.hBTrayDownProduct.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.hBTrayDownProduct.Name = "hBTrayDownProduct";
            this.hBTrayDownProduct.Size = new System.Drawing.Size(278, 320);
            this.hBTrayDownProduct.TabIndex = 111;
            // 
            // lblBTrayDownG3
            // 
            this.lblBTrayDownG3.BackColor = System.Drawing.Color.LightSteelBlue;
            // 
            // 
            // 
            this.lblBTrayDownG3.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.lblBTrayDownG3.ForeColor = System.Drawing.Color.Black;
            this.lblBTrayDownG3.Location = new System.Drawing.Point(1493, 358);
            this.lblBTrayDownG3.Name = "lblBTrayDownG3";
            this.lblBTrayDownG3.Size = new System.Drawing.Size(84, 20);
            this.lblBTrayDownG3.TabIndex = 212;
            this.lblBTrayDownG3.Text = "右G3DN";
            this.lblBTrayDownG3.TextAlignment = System.Drawing.StringAlignment.Center;
            // 
            // hBTrayDownG3
            // 
            this.hBTrayDownG3.BackColor = System.Drawing.Color.Transparent;
            this.hBTrayDownG3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.hBTrayDownG3.brush_region = null;
            this.hBTrayDownG3.DrawModel = false;
            this.hBTrayDownG3.final_region = null;
            this.hBTrayDownG3.Image = null;
            this.hBTrayDownG3.Location = new System.Drawing.Point(1493, 358);
            this.hBTrayDownG3.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.hBTrayDownG3.Name = "hBTrayDownG3";
            this.hBTrayDownG3.Size = new System.Drawing.Size(278, 320);
            this.hBTrayDownG3.TabIndex = 112;
            // 
            // Form_Auto_TrayImageShow
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(1786, 698);
            //===== 2026-11-26 修改：控件添加顺序调整 = 先加标签/分隔条，再加图像窗口（WinForms 里先 Add 的在上层），保证短标签显示在图像之上 =====
            this.Controls.Add(this.labelX1);
            this.Controls.Add(this.lblSepVertical);
            this.Controls.Add(this.lblSepHorizontal);
            this.Controls.Add(this.lblATrayUpShell);
            this.Controls.Add(this.lblATrayUpG2);
            this.Controls.Add(this.lblATrayUpG3);
            this.Controls.Add(this.lblATrayDownShell);
            this.Controls.Add(this.lblATrayDownG2);
            this.Controls.Add(this.lblATrayDownG3);
            this.Controls.Add(this.lblBTrayUpCap);
            this.Controls.Add(this.lblBTrayUpProduct);
            this.Controls.Add(this.lblBTrayUpG3);
            this.Controls.Add(this.lblBTrayDownCap);
            this.Controls.Add(this.lblBTrayDownProduct);
            this.Controls.Add(this.lblBTrayDownG3);
            this.Controls.Add(this.hATrayUpShell);
            this.Controls.Add(this.hATrayUpG2);
            this.Controls.Add(this.hATrayUpG3);
            this.Controls.Add(this.hATrayDownShell);
            this.Controls.Add(this.hATrayDownG2);
            this.Controls.Add(this.hATrayDownG3);
            this.Controls.Add(this.hBTrayUpCap);
            this.Controls.Add(this.hBTrayUpProduct);
            this.Controls.Add(this.hBTrayUpG3);
            this.Controls.Add(this.hBTrayDownCap);
            this.Controls.Add(this.hBTrayDownProduct);
            this.Controls.Add(this.hBTrayDownG3);
            this.DoubleBuffered = true;
            this.ForeColor = System.Drawing.Color.Black;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "Form_Auto_TrayImageShow";
            //===== 2026-11-26 修改：窗体标题原为复制粘贴残留的「Form_B侧Tray盘显示」，改为实际内容 =====
            this.Text = "Tray 盘图像显示（左/右工位）";
            this.Load += new System.EventHandler(this.Form_Auto_BarryTray_Load);
            this.ResumeLayout(false);

        }

        #endregion
        private DevComponents.DotNetBar.LabelX labelX1;
        private System.Windows.Forms.Timer timer1;
        private DevComponents.DotNetBar.LabelX lblSepVertical;
        private DevComponents.DotNetBar.LabelX lblSepHorizontal;

        private DevComponents.DotNetBar.LabelX lblATrayUpShell;
        private DevComponents.DotNetBar.LabelX lblATrayUpG2;
        private DevComponents.DotNetBar.LabelX lblATrayUpG3;
        private DevComponents.DotNetBar.LabelX lblATrayDownShell;
        private DevComponents.DotNetBar.LabelX lblATrayDownG2;
        private DevComponents.DotNetBar.LabelX lblATrayDownG3;
        private DevComponents.DotNetBar.LabelX lblBTrayUpCap;
        private DevComponents.DotNetBar.LabelX lblBTrayUpProduct;
        private DevComponents.DotNetBar.LabelX lblBTrayUpG3;
        private DevComponents.DotNetBar.LabelX lblBTrayDownCap;
        private DevComponents.DotNetBar.LabelX lblBTrayDownProduct;
        private DevComponents.DotNetBar.LabelX lblBTrayDownG3;

        private ChoiceTech.Halcon.Control.HWindow_Final hATrayUpShell;
        private ChoiceTech.Halcon.Control.HWindow_Final hATrayUpG2;
        private ChoiceTech.Halcon.Control.HWindow_Final hATrayUpG3;
        private ChoiceTech.Halcon.Control.HWindow_Final hATrayDownShell;
        private ChoiceTech.Halcon.Control.HWindow_Final hATrayDownG2;
        private ChoiceTech.Halcon.Control.HWindow_Final hATrayDownG3;
        private ChoiceTech.Halcon.Control.HWindow_Final hBTrayUpCap;
        private ChoiceTech.Halcon.Control.HWindow_Final hBTrayUpProduct;
        private ChoiceTech.Halcon.Control.HWindow_Final hBTrayUpG3;
        private ChoiceTech.Halcon.Control.HWindow_Final hBTrayDownCap;
        private ChoiceTech.Halcon.Control.HWindow_Final hBTrayDownProduct;
        private ChoiceTech.Halcon.Control.HWindow_Final hBTrayDownG3;
    }
}
