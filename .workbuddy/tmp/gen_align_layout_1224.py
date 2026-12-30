# -*- coding: utf-8 -*-
# 2026-12-24：对针页照清洗页改版 —— 三页签三套控件(_A3/_A6/_B6) → 一份版面 + 顶部三个工位按钮
#   从旧 Designer 的 A3 页原样搬一份版面（去后缀），删掉 TabControl / A6 / B6 两页；
#   标题改成通用样式（时间运行期 Bind 时再填），加 btnStA3/btnStA6/btnStB6。
import io, re

SRC = r"MainCode/03—FormStation/NeedlePara/Form_NeedleAlignPara.Designer.cs"
OUT = SRC
NEWLINE = "\r\n"

s = io.open(SRC, encoding="utf-8-sig").read().replace("\r\n", "\n")

m0 = s.index("            // ==================== A3 页：A3 左下层涂脂针 ====================")
m1 = s.index("            // ==================== A6 页：A6 左上层涂脂针 ====================")
blk = s[m0:m1]

# 1) 去掉页签自己的 Suspend/ResumeLayout
blk = blk.replace("            this.tabPage_AlignA3.SuspendLayout();\n", "")
blk = blk.replace("            this.tabPage_AlignA3.ResumeLayout(false);\n", "")
# 2) 去掉一段遗留的 timer1 空注释块
blk = blk.replace("            //\n            // timer1\n            //\n", "")
# 3) 控件挂到窗体（原 tabPage_AlignA3.Controls.Add —— 注意页签名字是 AlignA3，不是 Align_A3）+ 去后缀
blk = blk.replace("this.tabPage_AlignA3.Controls.Add(this.", "this.Controls.Add(this.")
blk = blk.replace("_A3", "")

# 4) 标题：改成通用文案 + 缩窄宽度给顶部工位按钮让位
old_t = '            this.lblTitle.Text = "A3 左下层涂脂针 —— 针头对针";'
new_t = '            this.lblTitle.Text = "针头对针 —— A3 左下层涂脂针";'
assert blk.count(old_t) == 1
blk = blk.replace(old_t, new_t)
old_sz = "            this.lblTitle.Size = new System.Drawing.Size(760, 26);"
assert blk.count(old_sz) == 1
blk = blk.replace(old_sz, "            this.lblTitle.Size = new System.Drawing.Size(560, 26);")

# 5) 顶部三个工位按钮（与清洗页同一风格：选中深蓝底白字粗体，其余系统默认）
btns_props = '''            //
            // btnStA3
            //
            this.btnStA3.BackColor = System.Drawing.Color.FromArgb(46, 98, 158);
            this.btnStA3.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Bold);
            this.btnStA3.ForeColor = System.Drawing.Color.White;
            this.btnStA3.Location = new System.Drawing.Point(590, 4);
            this.btnStA3.Name = "btnStA3";
            this.btnStA3.Size = new System.Drawing.Size(154, 30);
            this.btnStA3.TabIndex = 9;
            this.btnStA3.Text = "A3 下层涂脂针";
            this.btnStA3.UseVisualStyleBackColor = false;
            this.btnStA3.Click += new System.EventHandler(this.btnStA3_Click);
            //
            // btnStA6
            //
            this.btnStA6.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.btnStA6.Location = new System.Drawing.Point(750, 4);
            this.btnStA6.Name = "btnStA6";
            this.btnStA6.Size = new System.Drawing.Size(154, 30);
            this.btnStA6.TabIndex = 10;
            this.btnStA6.Text = "A6 上层涂脂针";
            this.btnStA6.UseVisualStyleBackColor = true;
            this.btnStA6.Click += new System.EventHandler(this.btnStA6_Click);
            //
            // btnStB6
            //
            this.btnStB6.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.btnStB6.Location = new System.Drawing.Point(910, 4);
            this.btnStB6.Name = "btnStB6";
            this.btnStB6.Size = new System.Drawing.Size(154, 30);
            this.btnStB6.TabIndex = 11;
            this.btnStB6.Text = "B6 右点胶针";
            this.btnStB6.UseVisualStyleBackColor = true;
            this.btnStB6.Click += new System.EventHandler(this.btnStB6_Click);
'''
anchor = "            //\n            this.Controls.Add(this.lblTitle);\n"
assert blk.count(anchor) == 1, blk.count(anchor)
blk = blk.replace(anchor, btns_props + anchor)
# Controls.Add 三个按钮（放在 lblNote 之后）
old_add = "            this.Controls.Add(this.lblNote);\n"
assert blk.count(old_add) == 1
blk = blk.replace(old_add, old_add +
                  "            this.Controls.Add(this.btnStA3);\n"
                  "            this.Controls.Add(this.btnStA6);\n"
                  "            this.Controls.Add(this.btnStB6);\n")

# 6) 头部声明
head = '''namespace AttachMachine
{
    partial class Form_NeedleAlignPara
    {
        /// <summary>
        /// 必需的设计器变量。
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// 清理所有正在使用的资源。
        /// </summary>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows 窗体设计器生成的代码

        /// <summary>
        /// 设计器支持所需的方法 - 不要修改
        /// 使用代码编辑器修改此方法的内容。
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            //===== 2026-12-24 修改：新增顶部三个工位按钮（一份版面三个工位共用）=====
            this.btnStA3 = new System.Windows.Forms.Button();
            this.btnStA6 = new System.Windows.Forms.Button();
            this.btnStB6 = new System.Windows.Forms.Button();
            this.SuspendLayout();

            // ==================== 单版面（原 A3 页，去 _A3 后缀） ====================
'''

# 7) 取 A3 块里的声明段（this.X = new ...）后，把属性段之前插入 SuspendLayout
#    原 A3 块开头是 83 行 new 声明，接着是 SuspendLayout/BeginInit 行；
#    在 "            this.grpPos.SuspendLayout();" 前就是声明结束 + BeginInit 开始，已经保留在块里。
# 8) 尾部：窗体属性 + 控件挂载
tail_form = '''            //
            // Form_NeedleAlignPara
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(243, 248, 253);
            this.ClientSize = new System.Drawing.Size(1514, 686);
            //===== 2026-12-24 修改：去掉 TabControl 后补上它原来继承下来的字体（TabControl.Font = 微软雅黑 9F），避免没单独设字体的控件变回宋体 =====
            this.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "Form_NeedleAlignPara";
            this.Text = "针头对针参数";
            this.ResumeLayout(false);
        }

        #endregion

        //===== 2026-12-24 修改：三页签（TabControl 及 A3/A6/B6 三个 TabPage）和 A6/B6 两套控件已删除 =====
        //  下面是原 A3 页控件的字段声明（去掉 _A3 后缀），三个工位共用这一份控件。
'''

# 9) 字段声明：从旧 designer 底部摘出 A3 的字段声明
decl_src = s[s.index("        // ---- A3 页控件 ----"):]
decls = re.findall(r"        private ([\w\.<>]+) (\w+)_A3;\n", decl_src)
assert len(decls) == 83, len(decls)
decl_lines = ["        private %s %s;\n" % (t, n) for t, n in decls]
decl_lines.append("        private System.Windows.Forms.Button btnStA3;\n")
decl_lines.append("        private System.Windows.Forms.Button btnStA6;\n")
decl_lines.append("        private System.Windows.Forms.Button btnStB6;\n")

out = head + blk + tail_form + "".join(decl_lines) + "    }\n}\n"

# 校验残留
noncomment = "\n".join(l for l in out.split("\n") if not l.lstrip().startswith("//"))
for bad in ["tabPage_Align", "tabControl_Align", "_A3", "_A6", "_B6", "tabPage"]:
    assert bad not in noncomment, (bad, noncomment.count(bad))

io.open(OUT, "w", encoding="utf-8-sig", newline="").write(out.replace("\n", NEWLINE))
b = open(OUT, "rb").read()
t = b.decode("utf-8-sig")
print("ok lines", t.count("\n"), "controls", len(set(re.findall(r"this\.(\w+) = new ", t))),
      "BOM", b[:3] == b"\xef\xbb\xbf", "CRLF", b.count(b"\r\n"), "bareLF", b.count(b"\n") - b.count(b"\r\n"),
      "braces", t.count("{") - t.count("}"))
