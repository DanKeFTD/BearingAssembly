# -*- coding: utf-8 -*-
# 2026-12-23 重构 Form_SemiAutomatic.cs 的 19 个一键按钮点击处理器 -> 统一 ToggleOneKeyFlow / StopOneKeyFlow
# 旧处理器整段注释保留在各自新处理器上方。保持 UTF-8 BOM + CRLF。
import io, os

p = r'e:/1.项目/1、轴承组装机/BeraringAssmblyMathine1223/MainCode/05—FormCalibration/OneKeyMove/Form_SemiAutomatic.cs'
raw = open(p, 'rb').read()
assert raw.startswith(b'\xef\xbb\xbf')
text = raw.decode('utf-8-sig').replace('\r\n', '\n')
lines = text.split('\n')

MARK = '        //===== 2026-12-23 修改：整套重构，点击逻辑统一走 ToggleOneKeyFlow（旧代码整段注释保留在下方）====='

# name, btn, startConfirm, stepName, stopConfirm, init lines (list, or None), worker
SPEC = [
    ('btn_AutoShellpick_Click', 'btn_AutoShellpick', '是否启动取料？', '外壳取料', '确定结束外壳自动取料吗',
     ['OneKeyMoveProcess.g_AutoTrayPickStep = OneKeyMoveProcess.AutoTrayPickMainStep.Step0;',
      'MotPara.AShellTray.WrokingMatCount = iIn_LensCount.Value;',
      'MotPara.AShellTray.FeedTray.Status生产盘[MotPara.AShellTray.WrokingMatCount] = (int)LFMapUserControl.LFStatus.Init;'],
     'OneKeyShellPickAttach'),
    ('btn_AutoG2pick_Click', 'btn_AutoG2pick', '是否启动G2取料？', 'G2取料', '确定结束G2自动取料吗',
     ['OneKeyMoveProcess.g_AutoTrayPickStep = OneKeyMoveProcess.AutoTrayPickMainStep.Step0;',
      'MotPara.ALensTray.WrokingMatCount = iIn_ChipCount.Value;',
      'MotPara.ALensTray.FeedTray.Status生产盘[MotPara.ALensTray.WrokingMatCount] = (int)LFMapUserControl.LFStatus.Init;'],
     'OneKeyG2PickAttach'),
    ('btn_AutoG3pick_Click', 'btn_AutoG3pick', '是否启动G3取料？', 'G3取料', '确定结束G3自动取料吗',
     ['OneKeyMoveProcess.g_AutoTrayPickStep = OneKeyMoveProcess.AutoTrayPickMainStep.Step0;',
      'MotPara.ALensTray.WrokingMatCount = iIn_G3Count.Value;',
      'MotPara.ALensTray.FeedTray.Status生产盘[MotPara.ALensTray.WrokingMatCount] = (int)LFMapUserControl.LFStatus.Init;'],
     'OneKeyG3PickAttach'),
    ('btn_AutoOKProMaterialPut_Click', 'btn_AutoOKProMaterialPut', '是否启动OK成品下料？', 'OK成品下料', '确定结束OK成品下料',
     None, 'OneKeyOKProMaterialPut'),
    ('btn_AutoNGProMaterialPut_Click', 'btn_AutoNGProMaterialPut', '是否启动NG成品下料？', 'NG成品下料', '确定结束NG成品下料',
     None, 'OneKeyNGProMaterialPut'),
    ('btn_AutoOKProMaterialPik_Click', 'btn_AutoOKProMaterialPik', '是否启动OK成品治具取料？', 'OK成品治具取料', '确定结束OK成品治具取料',
     None, 'OneKeyOKProMaterialPik'),
    ('btn_AutoShellDownPositioning_Click', 'btn_AutoShellADownPos', '是否外壳下相机定位？', '外壳下相机定位', '确定结束芯片下相机定位吗',
     ['Memory.ATipStatueArry[(int)TrayMat.Shell] = (int)TipStaute.ScaneOK;',
      'MainProcess.g_AutoTipScanMainStep = MainProcess.AutoTipScanMainStep.StepDone;',
      'Memory.AAllTipScanDone = true;',
      'OneKeyMoveProcess.g_AutoTrayPickStep = OneKeyMoveProcess.AutoTrayPickMainStep.ShellPhotoStep50;'],
     'OneKeyShellDownPositioning'),
    ('btn_AutoShellFeed_Click', 'btn_AutoShellFeed', '确定A1一键上料？', '一键上料', '确定结束A1一键上料吗',
     ['OneKeyMoveProcess.SetA1Memory();',
      'MainProcess.g_AutoA1LoadStep = MainProcess.AutoStationStep.Step0;'],
     'OneKeyA1PutPos'),
    ('BtA3Dispense_Click', 'BtA3Dispense', '确定A3一键点胶？', '一键点胶', '确定结束A3一键涂脂',
     ['OneKeyMoveProcess.SetA3Memory();',
      'MainProcess.g_AutoA3GlueStep = MainProcess.AutoStationStep.Step0;'],
     'OneKeyA3DispensePos'),
    ('BtA4BallAttach_Click', 'BtA4BallAttach', '确定A4一键装珠子？', '一键装珠子', '确定结束A4一键装珠子',
     ['OneKeyMoveProcess.SetA4Memory();',
      'MainProcess.g_AutoA4BallStep = MainProcess.AutoStationStep.Step0;',
      'MainProcess.g_AutoA4FeedBallStep = MainProcess.AutoFeedBallStep.Step0;'],
     'OneKeyA4BallAttachPos'),
    ('Bt_G2LensAttach_Click', 'Bt_G2LensAttach', '确定A5一键G2镜头组装？', '一键组装G2', '确定结束A5 一键装G2镜头',
     ['OneKeyMoveProcess.SetA5Memory();',
      'MainProcess.g_AutoA5LensStep = MainProcess.AutoStationStep.Step0;'],
     'OneKeyA5G2AttachPos'),
    ('BtA6Dispense_Click', 'BtA6Dispense', '确定A6一键涂脂？', '一键涂脂', '确定结束A6一键点胶',
     ['OneKeyMoveProcess.SetA6Memory();',
      'MainProcess.g_AutoA6GreaseStep = MainProcess.AutoStationStep.Step0;'],
     'OneKeyA6DispensePos'),
    ('btAtoBMove_Click', 'btAtoBMove', '确定A7-B3一键搬运？', '一键A7-B3一键搬运', '确定结束A7-B3一键搬运',
     ['OneKeyMoveProcess.SetAToBMemory();',
      'MainProcess.g_AutoAtoBFeedStep = MainProcess.AutoAtoBFeedStep.Step0;'],
     'OneKeyAtoBMove'),
    ('BtB2CapFlip_Click', 'BtB2CapFlip', '确定B2一键翻转底盖？', '一键翻转底盖', '确定结束B2一键翻转底盖',
     ['OneKeyMoveProcess.SetB2Memory();',
      'MainProcess.g_AutoB2FlipStep = MainProcess.AutoStationStep.Step0;'],
     'OneKeyB2FlipCapPos'),
    ('BtB4BallAttach_Click', 'BtB4BallAttach', '确定B4一键装珠子？', '一键装珠子', '确定结束B4一键装珠子',
     ['OneKeyMoveProcess.SetB4Memory();',
      'MainProcess.g_AutoB4BallStep = MainProcess.AutoStationStep.Step0;',
      'MainProcess.g_AutoB4FeedBallStep = MainProcess.AutoFeedBallStep.Step0;'],
     'OneKeyB4BallAttachPos'),
    ('BtB5CapAttach_Click', 'BtB5CapAttach', '确定B5一键底盖组装？', '一键组装底盖', '确定结束B5一键底盖组装',
     ['OneKeyMoveProcess.SetB5Memory();',
      'MainProcess.g_AutoB5AssemblyStep = MainProcess.AutoStationStep.Step0;'],
     'OneKeyB5CapAttachPos'),
    ('BtB6Dispense_Click', 'BtB6Dispense', '确定B6一键涂胶？', '一键涂胶', '确定结束B6一键涂胶',
     ['OneKeyMoveProcess.SetB6Memory();',
      'MainProcess.g_AutoB6GreaseStep = MainProcess.AutoStationStep.Step0;'],
     'OneKeyB6DispensePos'),
    ('BtB7Baking_Click', 'BtB7Baking', '确定B7一键固化？', '一键固化', '确定结束B7一键固化',
     ['OneKeyMoveProcess.SetB7Memory();',
      'MainProcess.g_AutoB7BakingStep = MainProcess.AutoStationStep.Step0;'],
     'OneKeyB7BakingPos'),
    ('BtB8ProFlip_Click', 'BtB8ProFlip', '确定B8一键翻转？', '一键翻转', '确定结束B8一键翻转',
     ['OneKeyMoveProcess.SetB8Memory();',
      'MainProcess.g_AutoB8FlipStep = MainProcess.AutoStationStep.Step0;'],
     'OneKeyB8ProFlip'),
]


def find_handler(name):
    sig = '        private void %s(object sender, EventArgs e)' % name
    hits = [i for i, l in enumerate(lines) if l == sig]
    assert len(hits) == 1, (name, hits)
    i = hits[0]
    depth = 0
    j = i
    while True:
        depth += lines[j].count('{') - lines[j].count('}')
        if j > i and depth == 0:
            break
        j += 1
        assert j < len(lines), name
    return i, j


# 从后往前替换，避免行号漂移
found = [(name, find_handler(name)) for name, *_ in SPEC]
for (name, (i, j)), spec in sorted(zip(found, SPEC), key=lambda x: -x[0][1][0]):
    _, btn, startConfirm, stepName, stopConfirm, init, worker = spec
    old_block = lines[i:j + 1]
    commented = ['//' + l for l in old_block]

    new = []
    new.append('        private void %s(object sender, EventArgs e)' % name)
    new.append('        {')
    new.append('            ToggleOneKeyFlow(')
    new.append('                %s,' % btn)
    new.append('                "%s",' % startConfirm)
    if name == 'BtB8ProFlip_Click':
        new.append('                "一键翻转", //===== 2026-12-23 修改：原代码流程名写成"一键固化"（从B7复制来的），B8是翻转工位，改为"一键翻转"（旧值见下方注释代码）=====')
    else:
        new.append('                "%s",' % stepName)
    new.append('                "%s",' % stopConfirm)
    if init is None:
        new.append('                null,')
    else:
        new.append('                () =>')
        new.append('                {')
        for l in init:
            new.append('                    ' + l)
        new.append('                },')
    new.append('                %s);' % worker)
    new.append('        }')

    repl = [MARK] + commented + [''] + new
    lines[i:j + 1] = repl
    print('refactored', name, 'old lines', len(old_block), '->', len(repl))

text = '\n'.join(lines)

# 在 Pause_Click 之前插入统一入口方法
anchor = '        private void Pause_Click(object sender, EventArgs e)'
assert text.count(anchor) == 1
helpers = '''        /// <summary>
        /// 一键流程统一的"启动/停止"点击入口：
        ///   空闲时：弹确认 -> 按钮置高亮 -> 置运行标志/流程名称 -> 执行该工位起始初始化 -> 启动工作线程；
        ///   运行中：弹确认 -> 停线程、清状态、复位按钮颜色。
        /// 各工位只传自己的确认语、流程名、初始化动作和工作线程入口，不再各自复制一份 try/catch/线程管理代码。
        /// </summary>
        /// <param name="btn">本次点击的一键按钮（启动时高亮，停止时随全部按钮一起复位）</param>
        /// <param name="startConfirm">启动确认提示文字</param>
        /// <param name="stepName">流程名称（显示在 label9 上）</param>
        /// <param name="stopConfirm">结束确认提示文字</param>
        /// <param name="initBeforeStart">启动前的工位初始化（没有就传 null）</param>
        /// <param name="worker">工作线程入口方法</param>
        private void ToggleOneKeyFlow(DevComponents.DotNetBar.ButtonX btn, string startConfirm, string stepName, string stopConfirm, Action initBeforeStart, ThreadStart worker)
        {
            try
            {
                if (!OneKeyPutCheckFlag && Thread_PutAndCheck == null)
                {
                    if (MessageBox.Show(startConfirm, "提示", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.No)
                    {
                        return;
                    }
                    btn.ColorTable = DevComponents.DotNetBar.eButtonColor.Office2007WithBackground;
                    OneKeyPutCheckFlag = true;
                    //设置起始步骤
                    OneKeyMoveProcess.StepStr = stepName;
                    OneKeyMoveProcess.ResultStr = "";
                    if (initBeforeStart != null)
                    {
                        initBeforeStart();
                    }
                    Thread_PutAndCheck = new Thread(worker);
                    Thread_PutAndCheck.Priority = ThreadPriority.Normal;
                    Thread_PutAndCheck.IsBackground = true;
                    Thread_PutAndCheck.Start();
                }
                else if (OneKeyPutCheckFlag || Thread_PutAndCheck != null)
                {
                    if (MessageBox.Show(stopConfirm, "提示", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                    {
                        //确定结束运动
                        return;
                    }
                    StopOneKeyFlow();
                }
            }
            catch
            {
                Form_Main.Instance().ShowMessage("程序出错catch!");
            }
        }

        /// <summary>
        /// 停止当前一键流程：清运行标志 -> 中止并释放工作线程 -> 复位全部一键按钮颜色。
        /// 说明：与重构前各处理器 else 分支的行为一致（Abort 后立刻清引用，可马上重新启动）；
        ///       原来只复位被点的那一个按钮，现在统一复位全部按钮，避免别处残留高亮。
        /// </summary>
        private void StopOneKeyFlow()
        {
            OneKeyPutCheckFlag = false;
            if (Thread_PutAndCheck != null)
            {
                Thread_PutAndCheck.Abort();
                Thread_PutAndCheck = null;
            }
            ResetAllOneKeyButtonColor();
            m_bIdleButtonColorReset = true;
        }

'''
text = text.replace(anchor, helpers + anchor, 1)

out = ('\ufeff' + text).replace('\n', '\r\n').encode('utf-8')
open(p, 'wb').write(out)
print('done, lines=', out.count(b'\r\n'))
