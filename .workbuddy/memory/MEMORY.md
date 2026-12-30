# 项目长期约定（BearingAssembly 轴承组装机）

## 改代码的规矩（用户明确要求）
- **旧代码不要直接删掉，一律注释掉保留**，并在改动处加一行标记：
  `//===== YYYY-MM-DD 修改：<改了什么/为什么>（旧代码保留在下面注释里）=====`
- 被注释掉的旧行保持原样（`//` + 原行，或 `// ` + `/// ` 形式的 XML 注释，避免产生孤立 doc comment）。
- 注释类内容也要“注明修改内容”：保留原文并标注【日期 修改前原文】，必要时解释手册口径与实测口径的差异。
- 改动说明用中文，写清“为什么改”，不只写“改成什么”。

## 环境限制
- 本机没有 VS / MSBuild，`dotnet build` 缺 DevComponents / Halcon 等引用，**无法编译验证**。
  只能做：括号配平、事件处理器↔方法、控件名、BOM(efbbbf)、CRLF 统一 等静态检查。
- 改完必须提醒用户：`x64\Debug\BearingAssembly.exe` 是旧 build，需重新生成才生效。

## 编码/换行
- 项目内多数 .cs 文件统一 **UTF-8 带 BOM + CRLF**，改动后要复核。
- 例外：`HWindow_Tool/Model/HWndCtrl.cs` 原文件为 **GBK 无 BOM**（2026-12-20 确认），编辑后保持原编码 + CRLF，不要整体转成 UTF-8。
- 例外：`MainCode/05—FormCalibration/GuideTeachFun2/Form_UpDownRelation - Load.cs` 也是 **GBK 无 BOM + CRLF**（2026-12-21 确认）。
- **坑**：Edit 工具改 GBK 文件时会吞掉大段纯注释块（12-21 实测丢了 94 行被注释的旧方法）。
  这类文件改用 Python 按 `gbk` 读写，改完核对行数、编码、花括号配平。

## 电爪（大寰 / 优易控 PDO）关键事实
- 一支电爪 = 一个从站，站号常量 `MainData.GRIP_ST_*`（51/52/53/54）。
- 控制 0x7000 子索引 01~0B → U<站>\G0~G10；反馈 0x6000 子索引 01~0C → G100~G111。
- **角度 0x7000:05/06 是两块独立 INT16**，驱动按 `G5 × 65536 + (G4 当有符号 16 位)` 组值，
  不是标准 32 位补码：负角度必须 G4 带符号、G5 = 0（写 G5=0xFFFF 会变成 -66436，转约 18 圈）。
- **角度单位实测 1 字 = 0.1°**（360° = 3600 字），手册写的 0.01° 是错的。
- `YKGripperRot.AngleUnit` 来自 `MachineParameter/GripperPara.ini`，四个 R 节点均为 0.1。

## 针头清洗（用户给的真实现场口径，别再按旧版 Y 往复擦洗理解）
1. 开擦洗气缸（让开）→ 2. XY 到清洗位 → 3. Z 降到插入深度 → 4. 气缸闭合 → 5. 延时后 Z 拔起 →
6. 气缸打开 → 7. **擦洗电机（R 轴）速度运动**，数 `Input_xxx擦脂计长` 上升沿，
   够「擦洗信号次数」就 `StopMove` 停电机，清洗结束。
- 参数只要：清洗 XYZ、清洗延时（HoldDelayS）、擦洗信号次数（WipeSignalCount）、电机速度、电机方向。
- 旧参数 WipeSpanY / SwapAngleR / WipeTimes / DropWaitS 字段与 ini 键保留但流程已不用。
- 清洗页（2026-12-24 改版）：**一份版面 + 顶部 btnStA3/btnStA6/btnStB6 切工位**（不再三页签三套控件），
  设计器由 `.workbuddy/tmp/gen_clean_layout_1224.py` 生成（旧 gen_clean_designer.py 作废）；预览脚本 `gen_clean_preview_1224.py`；
  逻辑直接写在 Form_NeedleCleanPara.cs 里（2026-12-24 三改：**NeedleCleanPage 类已删除并入窗体**，用户明确“不要这个 page 类”）；
  不再有 LoadControls()/C<T>()/_root/_suf，直接用设计器控件字段；NeedleCleanPage.cs 已从目录和 csproj 去掉，
  备份在 `.workbuddy/tmp/bak_cleanlayout_1224/NeedleCleanPage_before_merge.cs`；合并脚本 `merge_cleanpage_1224.py`；
  切工位前 CanSwitchStation()（流程忙不许切），切时 ReleaseEmbeddedForms() 拆旧轴窗/气缸窗 + ResetRunView()。
- **流程显示照自动流程风格**（2026-12-24 二次改；**四改已删掉步骤条**）：
  - ~~19 格步骤条（lblFlow0..15/20/50/51）~~ → 2026-12-24 四改用户「不要这些步骤监控」，**19 格全部从设计器删除**，
    保留「当前步骤(`lblStep`=StepShow 枚举原话) / 擦洗信号 / 耗时 / 上次结果 / 消息」文字行 + 右侧清洗流程说明表。
    步骤条相关代码（FlowSteps、4 个配色常量、RefreshFlowBar、SetFlowCell、各调用点）已注释保留，恢复时取消注释+设计器加回控件。
    grpRun 高 376→240（信息行 84/122/144/166/188），grpStat 456→322、高 340（行距 30）。
  - 不许再自造 ①开缸②XY…⑦卷布 之类的阶段合并；配色曾照 `Form_Auto_Signal.SetStep`（白/黄/绿/红）。
  - **一键清洗用线程驱动，不在 timer 里推/刷流程**：`ManualCleanWorker`（while(_manualRunning){ Logic_NeedleClean; Sleep(5) }，
    照 Form_SemiAutomatic 一键流程 flag+Thread），步骤/信号/耗时变化时 `PostUi`(BeginInvoke) 回 UI 刷文字行；
    timer1 只刷轴坐标/灯/气缸窗。步骤线程跑时禁止切工位、复位、手动移动。

- **对针页 Form_NeedleAlignPara（2026-12-24 照清洗页同款改版）**：
  - 三页签（A3/A6/B6 各一套 `_A3/_A6/_B6` 控件）+ `NeedleAlignPage`×3 → **一份版面 + 顶部 btnStA3/btnStA6/btnStB6 切工位**；
    `NeedleAlignPage` 类已删除并入 `Form_NeedleAlignPara.cs`（无 `_pageA3/_pageA6/_pageB6`、无 `PageOf`/事件转发/LoadControls/C<T>/_root/_suf）。
  - 设计器由 `.workbuddy/tmp/gen_align_layout_1224.py` 从旧 A3 页原样搬（去后缀）、删 TabControl/A6/B6、加 3 按钮（590/750/910, y4, 154×30）、标题缩到 560 宽；
    `Font = 微软雅黑 9F` 补在 Form 上（原由 TabControl 继承）；预览脚本 `gen_align_preview_1224.py`。
  - 一键对针改**线程驱动**：`ManualAlignWorker`（while(_manualRunning){ TickFlow; Sleep(5) }）+ `PostUi`(BeginInvoke)，
    timer1 只调 RefreshStatus（轴/光纤/结果/基准）；`TickManualFlow` 整段注释停用。结束走 `ShowAlignFinished`。
  - 切工位 `SwitchStation`→`CanSwitchStation()`（AlignBusy/_manualRunning/线程在跑都拦）→`Bind(st)`：`ReleaseEmbeddedForms()` 拆旧轴操作窗、
    `ResetRunView()` 刷回该工位结果。右侧「基准/偏差」面板仍运行时 BuildBaselinePanel() 生成（grpBase 1206,62 288×372，lblNote 挪到 1206,442）。
  - 备份 `.workbuddy/tmp/bak_alignlayout_1224/`；合并脚本 `merge_alignpage_1224.py`；csproj 里 NeedleAlignPage Compile 项改注释。

## 取放料参数口径（2026-12-18 确认）
- 下相机拍照 X/Y 唯一来源 = 旋转中心页 `C_RotateCenter.RPhototX/Y`（每吸头一份）；取放料页不再设 X/Y。
- 下拍照 Z / 拍照R 在 `PickPutPara.ini`：A 段 `FeedDownPhotoZ/R[1..3]`，B 段 `UnFeedDownPhotoZ/R[1..3]`
  （下标 0/1/2 = A:夹爪,G2,G3 = B:G3吸头,夹爪,盖子吸嘴）。
- 取料R = 固定值（A `PickShellR/PickG2R/PickG3R`、B `PickCapR`）；放料R = 该吸头下拍照R（运行期直接读）。
- 下料侧 UnFeed*/UnFeedScan* 在 `[BPickPutPara]`；旧 ini 把其存在 `[APickPutPara]` 的由 `PickPutParaFile.Read` 自动迁移。
- 取放料页设计器由 `.workbuddy/tmp/patch_pickput_r_1218.py` 打补丁（改 UI 改脚本）。

## Form_PosCam「数据检测」页（2026-12-21 补）
- 页签是 SuperTab 竖排 `数\r\n据\r\n检\r\n测`，面板 `superTabControlPanel5` 内 `panel4`，控件都在 `gp_ImageDataCheck`：3 个 CheckBoxX（`CB_UseImageDataCheck`/`CB_UseSaveOKImage`/`CB_UseSaveNgImage`）+ 6 个 DoubleInput（`din_BaseImageX/Y/R`、`din_LimitDX/DY/DR`）。
- 只有 `DealPosAlgo.ImageDataCheck` 换成了新 `ImageDataCheck` 类；DealGlauAlgo/DealBallAlgo/DealDispenseCheckAlgo 及 Form_BallCam/Form_GlauCam/Form_DispenseCheckCam 仍是旧 ImagePosCheck，后 3 个窗体的数据检测页为空。
- 该页读写走 `ShowImageDataCheckPara`/`GetImageDataCheckPara`，已挂进 `ShowAllVisionParaToUI`/`GetAllParaFromUI`；改该页 UI 参考 `.workbuddy/tmp/patch_imagedatacheck_ui_1221.py`。

## 自动流程日志约定（2026-12-21 用户要求）
- **任务里通过计算得到的取放料位置（基准+补偿、视觉 FindPutPos、Tray 盘穴位 TargetXArry/YArry 等），除固定示教位置外，移动前必须输出日志**（`Logger.GetInstance().Info(...)`），内容含最终 X/Y/R、基准值、补偿/计算来源、穴位号；固定位置（AStaionPos/BStaionPos 直取）不输出。

## 针头清洗/对针位置参数归属（2026-12-28 起）
- 清洗位置 `CleanX/Y/Z` 存 `NeedlePara.ini` 的 `[Clean_A3/A6/B6]`；对针位置 `CalbNeedleX/Y/Z` 存 `[Align_*]`。
- 工位类 `A3GluePos/A6GreasePos/B6GreasePos` 里的 `CleanNeedle*/CalbNeedle*` 6 字段已删（注释保留）；A6/B6 工位页的针头校验/清洗两张表也已注释停用。
- 首次读取新键不存在时自动从旧 `StationPara.ini` 的 `[xGluePos/xGreasePos]` 迁一次值；`WaitZ` 仍属工位类（`AStaionPos.A3Glue.WaitZ` 等）。

## 对针搜寻算法现状（2026-12-27 确认）
- X/Y 边界精化现为「二分法」（12-24~12-27 曾用「小步精化」，代码注释保留在 `MainProcess_NeedleAlign.cs` 6 处 case 内）；
  步骤号 Step15/16/17（Y 为 30/31/32）；状态字段 `RefineEdge/RefineIter/RefA/RefB/RefMid`（小步字段 Fine* 已注释）。
- 现场 `NeedlePara.ini`：`[Align_A3] RefineMaxIter=5`、`[Align_A6]/[Align_B6] =24`；粗扫默认 ±2、0.1 步距（41 点）。
- 详细说明文档：`output/对针搜寻细节说明_20261227.html`；改前后备份 `.workbuddy/tmp/bak_binary_1227/`、`bak_smallstep_1224/`。

## 快捷操作页（2026-12-28 三次改版后口径：3 个页签，按工位「拍照 + 回待料位」合一张卡）
- 布局**设计器静态摆放**（`Control_QuickOpe.Designer.cs`，脚本 `.workbuddy/tmp/gen_quickope_station_1228.py` 生成，运行时不再造控件）；卡片 540×112、3 列/行、flow 1700×250；卡片底部按钮按个数均分 516 宽（间隔 10：2 个 253/253、3 个 165/165/166、4 个 121/121/121/123）；单组页（左/右）`lblNote*` 在 y=314，Tray 页 588，`lblStatus*` 623。
- 页签 1「左工位（A 转盘 · A3~A6 各工位）」4 张工位卡：A3(到拍照位/回待料位)、A4(复检拍照/装后检测拍照/回待料位)、A5(上相机拍照/下相机拍照/回待料位)、A6(到拍照位/回待料位)。
- 页签 2「右工位（B 转盘 · B2/B4/B5/B6/B8 各工位）」5 张：B2(仅回待料位)、B4(复检/引导/装后检测/回待料位)、B5(上/下相机拍照/回待料位)、B6(到拍照位/回待料位)、B8(仅回待料位)。
- 页签 3「左右 Tray 盘上料」（`tabPage_QuickTray`）：每吸嘴卡=到拍照位+回待料高度（`btnLTray1Wait..`/`btnRTray1Wait..`）；`LTrayPhoto/RTrayPhoto`（Tray 拍照，控件名仍是 `cmbLTray/numLTray/lblLTrayPhotoT`，无待料位故单按钮）；`LTraySafe/RTraySafe`=三吸头回安全高度。
- 绑定下标关键：`waitLeft`=[0]安全高度、[1..4]=A3/A4/A5/A6（三吸头「回等待高度」合并卡已注释停用，改由 `BuildNozzleWaitShortcuts` 生成 `nozzleWaitLeft/Right[0..2]` 各吸嘴回待料高度）；`waitRight`=[0]安全高度、[1..5]=B2/B4/B5/B6/B8；`photoLeft/Right`=[0..2]三吸嘴、[3]=Tray（Tray 由 `BuildTrayPhotoShortcut` 追加）。
- 各工位相机卡统一用 `BuildStationPhotoShortcut`（①Z 当前<WaitZ 才抬到 WaitZ ②X(/Y/R)到拍照位 ③Z 下到拍照 Z；参数每次点击现读）；A4 无 CheckPhotoZ→Z 送 WaitZ；A6/B6 无 UpPhotoY→Y 送 0；B4 装后检测按参数表送 CheckPhotoZ。回待料位用 `BuildStationWaitShortcut`。
- B7 固化检测相机为固定相机（无运动轴），不做按钮，只在说明标签注明。`SetStatus` 同步刷 `lblStatusLeft/Right/Tray`。改前的 33 行旧 Bind 全部按规矩以「//【修改前原文】」注释保留在 `RegisterShortcuts` 里。
## 四个相机参数窗体「数据检测」页（2026-12-28 统一）
- Form_PosCam / Form_BallCam / Form_GlauCam / Form_DispenseCheckCam 四者现在都有侧边「数据检测」页签（PosCam 原有，另三个 12-28 照搬）：
  `superTabItem2` + `superTabControlPanel5` + `panel4` + `gp_ImageDataCheck`，控件同名同坐标（CB_UseImageDataCheck、存图三勾选+格式下拉、基准 X/Y/R、上限 X/Y/R、`btn_SetBaseFromTest`「取测试结果为基准」）。
- 另三个窗体原「图像参数」页的 `gp_SaveImg` 分组已整块注释停用，存图控件全部并进 gp_ImageDataCheck（与 PosCam 一致，存图设置只在数据检测页）。
- 代码：`_hasTestResult`（总体测试后 Score[0]>0 才允许取基准）、`btn_SetBaseFromTest_Click`、Get/ShowImageDataCheckPara 读写全部 11 个字段——四个窗体一致。
- 改这三个窗体数据检测页照 `.workbuddy/tmp/patch_datacheck_1228.py` 做法（锚点唯一，可复跑需先还备份 bak_datacheck_1228）。

## 生产统计口径（2026-12-29 改版）
- 主界面 Form_Auto_MainDisplay 的 groupBox4「生产统计」10 个标签：外壳计数/外壳盘数、G2计数、G3计数、G2G3盘数(共用)、底盖计数/底盖盘数、OK成品计数/OK盘数、NG成品计数（旧 5 项全注释保留）。
- 计数时机：物料取到吸嘴完成时（LoadMat.OnPickedStatue 外壳/G2/G3、UnloadMat 底盖 Step6）；盘数在 SiloWork Step11/Step22 `InitialTrayData()` 后 `CountTrayUsed(仓号)`；成品在 B1 取成品按 `Memory.BUnloadGripMatOK` 分 OK/NG 计数。
- 料仓：0外壳 1镜头(G2G3共用) 2 OK成品 3底盖；NG 无独立料仓不记盘数。所有入口在 `MainData.ProductOpe`，ini 键为中文。

## 取放料参数 UI 搬到 A1/B1 工位页（2026-12-29）
- `Form_PickPutPara` 的 6 张表拆到 A1（`Form_A1FeedPos`：tableLayoutPanelA/FeedPhoto/FeedScan，y=196/280/362）
  和 B1（`Form_B1FeedPos`：tableLayoutPanelB/UnFeedPhoto/UnFeedScan，y=368/450/532）；红字 note 跟着表走。
- **数据仍是 `APickPutPara`/`BPickPutPara`（PickPutPara.ini），流程代码没改**；两页各自的「保存」按钮
  追加 `PickPutParaFile.Write(CPath.TrayParaFolderPath)`，保存后 `ShowParaToUI()` 回显。
- 原料仓参数窗体的「取放料Z参数」页签已删（Form_SiloParAll 里 tabPage_PickPut/tabItem_PickPut 注释停用，
  `Form_PickPutPara.cs` 文件保留但不再被创建）。
- B1 页 `tabControl_Cyl`（气缸窗）挪到 (740,8) 并缩到 240×175 给新表让位（内部 Form_DoublyCylOpe 才 221×120）。
- 改前备份 `.workbuddy/tmp/bak_pickputmove_1229/`；脚本 move_pickput_ui_1229.py / patch_a1_code_1229.py / patch_b1_code_1229.py / patch_siloparall_1229.py。


## 清料（结束生产）口径（2026-12-29 实现）
- 触发：主界面 Form_Auto_MainDisplay 的 `btnClearOut`「清料」按钮（在 groupBox4 生产统计左下，groupBox3 操作区是隐藏的）→ `Logic.StopOfSotfware=true` → `Logic.MachineStopFlag=true`（清料总标志）。
- 流程：`MainProcess.AutoRun.6.ClearOut.cs` 的 `Logic_AutoClearOut()`（AutoRunFuntion 末尾调）：
  Step10 等排空 → Step20 退还 4 仓上下料盘 → Step30 复位并置 `MachineRunStep=WaitHome`（待复位，需重新复位才能启动）。
- 冻结规则：`IsSiloFrozenByClear(i)`，左仓 0/1 清料一开始冻结，右仓 2/3 到 Step20 才冻结；A1 Step0 清料且 `!IsA1NozzleHaveMat()` → StepWait（有料则把这一轮放完）；
  `Logic_ATrayPickMain` Step0 清料且 `!IsA1InLoadRound()` 冻结；SiloFeed 冻结仓只走 WaitTaskStep2→Step40/50 还盘；SiloWork 冻结仓不分配新盘。
- 节拍机 `Logic_AutoTakt` StepWait：清料且 TableA/B 全空时原地保持不空转。
- 不改：A3~A6、AtoB、B1~B8、珠子供料、NG 盘、中转盘（靠 A1 停料 + B1 依赖 A5 自然排空）。
- 清料期间 CountTrayUsed 不计数；冻结仓检层空仓不报警。
