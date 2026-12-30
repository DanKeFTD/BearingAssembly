# -*- coding: utf-8 -*-
"""生成 上料/下料 扫码位 两块表（Designer + 代码隐藏）。"""
import io, re, os

BASE = os.path.dirname(os.path.abspath(__file__))
DIR = os.path.join(BASE, '..', 'MainCode', '03\u2014FormStation', 'MovePara', 'FormPickPutPar')
D = os.path.join(DIR, 'Form_PickPutPara.Designer.cs')
C = os.path.join(DIR, 'Form_PickPutPara.cs')

# 列定义：(序号, 轴, 吸头名)
FEED = [(1, 'X', '夹爪'), (1, 'Y', '夹爪'), (1, 'Z', '夹爪'),
        (2, 'X', 'G2吸头'), (2, 'Y', 'G2吸头'), (2, 'Z', 'G2吸头'),
        (3, 'X', 'G3吸头'), (3, 'Y', 'G3吸头'), (3, 'Z', 'G3吸头')]
UNFEED = [(1, 'X', 'G3吸头'), (1, 'Y', 'G3吸头'), (1, 'Z', 'G3吸头'),
          (2, 'X', '夹爪'), (2, 'Y', '夹爪'), (2, 'Z', '夹爪')]


def ctrl(side, n, ax, kind):
    """side: FeedScan / UnFeedScan ; kind: lbl / din / bt"""
    prefix = {'lbl': 'lbl', 'din': 'din', 'bt': 'bt'}[kind]
    return '%s%s%d%s' % (prefix, side, n, ax)


def col_x(c):
    return 131 + (c - 1) * 97


def main():
    s = io.open(D, encoding='utf-8-sig', newline='').read()
    lines = s.split('\n')

    def block_of(name):
        i = next(k for k, ln in enumerate(lines) if ln.strip() == '// ' + name)
        j = i + 1
        while j < len(lines):
            t = lines[j].strip()
            if re.match(r'^// [A-Za-z_\u4e00-\u9fa5][\w\u4e00-\u9fa5]*$', t):
                break
            j += 1
        return i - 1, j - 1

    def clone(name, newname, x=None, text=None, tip=None):
        a, b = block_of(name)
        t = '\n'.join(lines[a:b])
        t = t.replace(name + '_Click', newname + '_Click')   # 必须先替换带下划线的事件名，\b 不认 X_ 之间的边界
        t = re.sub(r'\b' + re.escape(name) + r'\b', newname, t)
        if x is not None:
            t = re.sub(r'(this\.' + newname + r'\.Location = new System\.Drawing\.Point\()\d+',
                       lambda m: m.group(1) + str(x), t)
        if text is not None:
            t, k = re.subn(r'(this\.' + newname + r'\.Text = ")[^"]*(";)',
                           lambda m: m.group(1) + text + m.group(2), t)
            assert k == 1, (newname, k)
        if tip is not None:
            t, k = re.subn(r'(this\.toolTip1\.SetToolTip\(this\.' + newname + r', ")[^"]*("\);)',
                           lambda m: m.group(1) + tip + m.group(2), t)
            assert k == 1, (newname, k)
        return t.split('\n')

    cfg = []      # 属性配置块
    create = []   # new 语句
    begin = []    # BeginInit
    end = []      # EndInit
    fields = []   # 字段声明
    cell = []     # 表格单元格挂载

    def emit_label(newname, x, text, tip=None):
        cfg.extend(clone('lblFeed1X', newname, x, text, tip))
        create.append('            this.%s = new DevComponents.DotNetBar.LabelX();' % newname)
        fields.append('        private DevComponents.DotNetBar.LabelX %s;' % newname)

    def emit_din(newname, x):
        cfg.extend(clone('dinFeed1X', newname, x))
        create.append('            this.%s = new DevComponents.Editors.DoubleInput();' % newname)
        begin.append('            ((System.ComponentModel.ISupportInitialize)(this.%s)).BeginInit();' % newname)
        end.append('            ((System.ComponentModel.ISupportInitialize)(this.%s)).EndInit();' % newname)
        fields.append('        private DevComponents.Editors.DoubleInput %s;' % newname)

    def emit_bt(newname, x):
        cfg.extend(clone('btFeed1X', newname, x))
        create.append('            this.%s = new DevComponents.DotNetBar.ButtonX();' % newname)
        fields.append('        private DevComponents.DotNetBar.ButtonX %s;' % newname)

    tables = []   # (tableName, title lbl, side, cols, location, width, tabIndex)

    def build_table(tableName, side, cols, loc_y, tabidx, title, titleName, dataName, getName, sideCN):
        # 标题/数据/获取 三个行标题
        for nm, txt in ((titleName, title), (dataName, '数据'), (getName, '获取当前位置')):
            a, b = block_of({'lblFeedTitle': 'lblFeedTitle',
                             'lblFeedData': 'lblFeedData',
                             'lblFeedGet': 'lblFeedGet'}[nm])
            t = '\n'.join(lines[a:b])
            t = re.sub(r'\b' + nm + r'\b', nm.replace('Feed', side + ''), t)
            newname = nm.replace('lblFeed', 'lbl' + side)
            t = t.replace(nm, newname)
            t, k = re.subn(r'(this\.' + newname + r'\.Text = ")[^"]*(";)',
                           lambda m: m.group(1) + txt + m.group(2), t)
            assert k == 1, (nm, k)
            cfg.extend(t.split('\n'))
            create.append('            this.%s = new DevComponents.DotNetBar.LabelX();' % newname)
            fields.append('        private DevComponents.DotNetBar.LabelX %s;' % newname)

        cell.append('            this.%s.Controls.Add(this.%s, 0, 0);' % (tableName, titleName))
        cell.append('            this.%s.Controls.Add(this.%s, 0, 1);' % (tableName, dataName))
        cell.append('            this.%s.Controls.Add(this.%s, 0, 2);' % (tableName, getName))

        for i, (n, ax, head) in enumerate(cols, start=1):
            x = col_x(i)
            lbl, din, bt = ctrl(side, n, ax, 'lbl'), ctrl(side, n, ax, 'din'), ctrl(side, n, ax, 'bt')
            emit_label(lbl, x, head + ax,
                       '%s%d号吸嘴（%s）· %s轴：点此让选中轴走到该值' % (sideCN, n, head, ax))
            emit_din(din, x)
            emit_bt(bt, x)
            cell.append('            this.%s.Controls.Add(this.%s, %d, 0);' % (tableName, lbl, i))
            cell.append('            this.%s.Controls.Add(this.%s, %d, 1);' % (tableName, din, i))
            cell.append('            this.%s.Controls.Add(this.%s, %d, 2);' % (tableName, bt, i))

        ncol = len(cols) + 1
        width = 126 + len(cols) * 96 + 4
        tb = []
        tb.append('            // ')
        tb.append('            // %s' % tableName)
        tb.append('            // ')
        tb.append('            this.%s.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(211)))), ((int)(((byte)(211)))), ((int)(((byte)(211)))));' % tableName)
        tb.append('            this.%s.CellBorderStyle = System.Windows.Forms.TableLayoutPanelCellBorderStyle.Single;' % tableName)
        tb.append('            this.%s.ColumnCount = %d;' % (tableName, ncol))
        tb.append('            this.%s.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 126F));' % tableName)
        for _ in range(len(cols)):
            tb.append('            this.%s.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 96F));' % tableName)
        tb.append('            this.%s.ForeColor = System.Drawing.Color.Black;' % tableName)
        tb.append('            this.%s.Location = new System.Drawing.Point(6, %d);' % (tableName, loc_y))
        tb.append('            this.%s.Name = "%s";' % (tableName, tableName))
        tb.append('            this.%s.RowCount = 3;' % tableName)
        tb.append('            this.%s.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 23F));' % tableName)
        tb.append('            this.%s.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 29F));' % tableName)
        tb.append('            this.%s.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));' % tableName)
        tb.append('            this.%s.Size = new System.Drawing.Size(%d, 78);' % (tableName, width))
        tb.append('            this.%s.TabIndex = %d;' % (tableName, tabidx))
        create.append('            this.%s = new System.Windows.Forms.TableLayoutPanel();' % tableName)
        begin.append('            this.%s.SuspendLayout();' % tableName)
        fields.append('        private System.Windows.Forms.TableLayoutPanel %s;' % tableName)
        tables.append(tb)

    build_table('tableLayoutPanelFeedScan', 'FeedScan', FEED, 400, 276,
                '上料扫码位', 'lblFeedTitle', 'lblFeedData', 'lblFeedGet', '上料')
    build_table('tableLayoutPanelUnFeedScan', 'UnFeedScan', UNFEED, 490, 277,
                '下料扫码位', 'lblFeedTitle', 'lblFeedData', 'lblFeedGet', '下料')

    # ---------- 写回 Designer ----------
    def insert_after(pred, payload, tag):
        idx = next(i for i, ln in enumerate(lines) if pred(ln))
        lines[idx + 1:idx + 1] = payload
        assert payload, tag

    # 1) new 语句
    insert_after(lambda ln: ln.strip() == 'this.timer1 = new System.Windows.Forms.Timer(this.components);', create, 'create')
    # 2) BeginInit / SuspendLayout
    insert_after(lambda ln: ln.strip() == 'this.SuspendLayout();', begin, 'begin')
    # 3) 属性配置块（放在窗体自身块之前）
    fi = next(i for i, ln in enumerate(lines) if ln.strip() == '// Form_PickPutPara')
    lines[fi - 1:fi - 1] = cfg + [ln for tb in tables for ln in tb]
    # 4) 单元格挂载
    insert_after(lambda ln: ln.strip().startswith('this.tableLayoutPanelUnFeedPhoto.Controls.Add(this.btUnFeed3Z'), cell, 'cell')
    # 5) 挂到窗体
    insert_after(lambda ln: ln.strip() == 'this.Controls.Add(this.tableLayoutPanelUnFeedPhoto);',
                 ['            this.Controls.Add(this.tableLayoutPanelFeedScan);',
                  '            this.Controls.Add(this.tableLayoutPanelUnFeedScan);'], 'mount')
    # 6) EndInit / ResumeLayout
    insert_after(lambda ln: ln.strip() == 'this.tableLayoutPanelUnFeedPhoto.ResumeLayout(false);', [
        '            this.tableLayoutPanelFeedScan.ResumeLayout(false);',
        '            this.tableLayoutPanelUnFeedScan.ResumeLayout(false);'], 'resume')
    # 6b) 数值框的 EndInit（与 BeginInit 一一对应，漏了会让控件停在"初始化中"状态）
    insert_after(lambda ln: ln.strip() == '((System.ComponentModel.ISupportInitialize)(this.dinUnFeed3Z)).EndInit();', end, 'end')
    # 7) 字段
    insert_after(lambda ln: ln.strip() == 'private DevComponents.DotNetBar.ButtonX btUnFeed3Z;', fields, 'fields')

    out = '\n'.join(lines)
    # 8) 底部按钮下移，给两块新表腾位置
    for a, b in [('this.btnRead.Location = new System.Drawing.Point(6, 400);',
                  'this.btnRead.Location = new System.Drawing.Point(6, 580);'),
                 ('this.btnDefault.Location = new System.Drawing.Point(110, 400);',
                  'this.btnDefault.Location = new System.Drawing.Point(110, 580);'),
                 ('this.lblPath.Location = new System.Drawing.Point(216, 408);',
                  'this.lblPath.Location = new System.Drawing.Point(216, 588);')]:
        assert a in out, a
        out = out.replace(a, b)
    io.open(D, 'w', encoding='utf-8-sig', newline='').write(out)
    print('Designer: cfg=%d create=%d begin=%d fields=%d cell=%d' % (len(cfg), len(create), len(begin), len(fields), len(cell)))

    # ---------- 代码隐藏 ----------
    c = io.open(C, encoding='utf-8-sig', newline='').read()

    def arr(side, ax):
        return 'APickPutPara.%s%s' % (side, ax)

    # ShowParaToUI
    show = ['', '                // 上料扫码位（下标 0~2 = 1夹爪 / 2G2吸头 / 3G3吸头）']
    for n, ax, head in FEED:
        show.append('                %s.Value = APickPutPara.FeedScan%s[%d];' % (ctrl('FeedScan', n, ax, 'din'), ax, n - 1))
    show.append('')
    show.append('                // 下料扫码位（下标 0 = G3吸头 / 1 = 夹爪）')
    for n, ax, head in UNFEED:
        show.append('                %s.Value = APickPutPara.UnFeedScan%s[%d];' % (ctrl('UnFeedScan', n, ax, 'din'), ax, n - 1))
    anchor = '                dinUnFeed3Z.Value = APickPutPara.UnFeedDownPhotoZ[2];\n'
    i = c.index(anchor)
    c = c[:i + len(anchor)] + '\n'.join(show) + '\n' + c[i + len(anchor):]

    # GetPhotoParaFromUI 末尾调用
    tail = '            RecordArrayChange("取放料—下料盖子吸嘴拍照Z", APickPutPara.UnFeedDownPhotoZ, 2, (double)dinUnFeed3Z.Value);\n'
    assert tail in c
    c = c.replace(tail, tail + '\n            // 上料/下料各吸头的扫码位置\n            GetScanParaFromUI();\n', 1)

    # 新增 GetScanParaFromUI
    body = ['        /// <summary>界面 → 扫码位数组（上料 3 支吸头、下料 2 支吸头，每个 X/Y/Z）</summary>',
            '        private void GetScanParaFromUI()',
            '        {',
            '            APickPutPara.EnsureArrays();',
            '',
            '            // 上料']
    for n, ax, head in FEED:
        body.append('            RecordArrayChange("取放料—上料%s扫码%s", APickPutPara.FeedScan%s, %d, (double)%s.Value);'
                    % (head, ax, ax, n - 1, ctrl('FeedScan', n, ax, 'din')))
    body.append('')
    body.append('            // 下料')
    for n, ax, head in UNFEED:
        body.append('            RecordArrayChange("取放料—下料%s扫码%s", APickPutPara.UnFeedScan%s, %d, (double)%s.Value);'
                    % (head, ax, ax, n - 1, ctrl('UnFeedScan', n, ax, 'din')))
    body.append('        }')
    body.append('')

    anchor2 = '        /// <summary>记录参数变更并更新静态参数（与其它参数页一致）</summary>'
    i2 = c.index(anchor2)
    c = c[:i2] + '\n'.join(body) + '\n' + c[i2:]

    # 事件处理
    ev = ['        #region 扫码位表头点击（让选中的轴走到该扫码位）']
    for side, cols, cn in (('FeedScan', FEED, '上料'), ('UnFeedScan', UNFEED, '下料')):
        ev.append('        // ' + cn)
        for n, ax, head in cols:
            nm = ctrl(side, n, ax, 'lbl')
            ev.append('        private void %s_Click(object sender, EventArgs e) { MoveSelectedAxisTo(%s, "%s%s扫码%s"); }'
                      % (nm, ctrl(side, n, ax, 'din'), cn, head, ax))
    ev.append('        #endregion')
    ev.append('')
    ev.append('        #region 扫码位写入按钮（取轴当前位置）')
    for side, cols, cn in (('FeedScan', FEED, '上料'), ('UnFeedScan', UNFEED, '下料')):
        ev.append('        // ' + cn)
        for n, ax, head in cols:
            nm = ctrl(side, n, ax, 'bt')
            ev.append('        private void %s_Click(object sender, EventArgs e) { WriteAxisPosTo(%s, "%s%s扫码%s"); }'
                      % (nm, ctrl(side, n, ax, 'din'), cn, head, ax))
    ev.append('        #endregion')
    ev.append('')
    i3 = c.index('        #region 到位高亮（当前选中轴在该参数位置上就变绿）')
    c = c[:i3] + '\n'.join(ev) + '\n' + c[i3:]

    # 到位高亮
    hl = ['', '            // 上料扫码位']
    for n, ax, head in FEED:
        hl.append('            SetLabelInPos(%s, bHasAxis && IsAxisAt(axis, (double)%s.Value));'
                  % (ctrl('FeedScan', n, ax, 'lbl'), ctrl('FeedScan', n, ax, 'din')))
    hl.append('')
    hl.append('            // 下料扫码位')
    for n, ax, head in UNFEED:
        hl.append('            SetLabelInPos(%s, bHasAxis && IsAxisAt(axis, (double)%s.Value));'
                  % (ctrl('UnFeedScan', n, ax, 'lbl'), ctrl('UnFeedScan', n, ax, 'din')))
    hl.append('')
    tail2 = '            SetLabelInPos(lblUnFeed3Z, bHasAxis && IsAxisAt(axis, (double)dinUnFeed3Z.Value));\n'
    assert tail2 in c
    c = c.replace(tail2, tail2 + '\n'.join(hl), 1)

    io.open(C, 'w', encoding='utf-8-sig', newline='').write(c)
    print('Code: show=%d scan=%d ev=%d hl=%d' % (len(show), len(body), len(ev), len(hl)))


main()
