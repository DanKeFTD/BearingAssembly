# A 侧 Tray 盘取料流程代码审查报告

## 一、审查概况

- 审查对象：`MainCode/08—MainLogicMotion/AutoRunProcess/SiloFeedAutoProcess/MainProcess.AutoRun.3.LoadMat.cs`（1503 行，文件时间 2026-12-07 22:34）
- 关联文件：`Signal_Memory.cs`、`MainProcess.Step.AutoRun.cs`、`MainProcess_RotaryStation_LogicA1.cs`
- 审查范围：外壳 / G2 / G3 三件料的「拍照定位 → 取料 → 扫码 → 下相机 → 判定 → 交接 / 抛料」主流程及四个子流程
- 审查方法：全文分段通读 + 跨文件交叉核对（状态复位点、交接时序、调用关系）+ 静态检查（括号配平、编码、枚举、不可达代码）
- 审查结论：编译层面无错误，主流程串联正确（Step20→21、Step30→31、Step54→55 等跳转均无误）；但存在 2 项 P0 级功能缺陷、5 项 P1 级问题，其中 P0-1 会导致从第二拍起整条质量判定链路形同虚设，必须在打件前处理。

**执行摘要**

- P0-1：交接完成后没有复位三件料的扫码/拍照状态，第二次取料起不扫码、不拍下相机，直接沿用上一拍的判定结果交料，追溯数据与质量拦截同时失效，且界面无任何提示。
- P0-2：下相机拍完后只「发出」回等待高度的指令就判定完成，主流程随即放行交接，三个头可能仍处于低位就被 XY 带着平移，属撞机隐患。
- P1 级 4 项：抛料会把同组好料一起扔掉、抛料位坐标仍是占位 0、扫码旋转量只有 1 度、扫码与取料两条流程没有互锁。
- 另有 12 项 P2 级问题（健壮性、死代码、口径不一致、一处编译告警），不影响当前动作但应在下一轮整理时一并处理。

## 二、致命问题（P0）

### （一）交接后未复位「三件状态」，第二拍起不扫码、不拍下相机、直接判 OK

| 要素 | 内容 |
| --- | --- |
| 位置 | `LoadMat.cs` L1051 `ResetAllMatStatus()`（全项目零调用）；`LogicA1.cs` L106 / L168 / L380-381 |
| 现状 | `Memory.ATipStatueArry` 置回 `intial` 的地方只有两处：抛料时的 `ClearHaveMatStatue`（L1413）与回零时的 `HomeResetLogicalMemory`（`Signal_Memory` L185）。正常交接路径下，A1 只清三个 `HaveMat` 标志和 `AFeedTipPutReady`，不碰状态数组，也不清 `AAllTipScanDone` 与 `g_TrayCode`。 |
| 失效链路 | 第二拍开始：① 扫码主流程 Step1 / Step5 / Step10（L77 / L108 / L139）判 `== intial` 不成立，三件全部跳过，Step20 又把 `AAllTipScanDone` 直接置 true；② 下相机 `Logic_SubTipPhoto` Step0（L888）判 `!= ScaneOK` 立即 StepDone，三件都不拍；③ Step60（L529）的 `ChckATipStatueOK()` 因状态值仍是 `DownPhotoOK(2)` 立刻为真，直接置 `AFeedTipPutReady`。 |
| 影响 | 从第二拍起设备「全速空跑」：不读码、不做下相机判定，二维码与判定结果全部沿用上一拍的旧值（甚至空码）。追溯数据与质量拦截同时失效，且无任何报警提示。 |
| 建议 | 在交接完成时（A1 清完 `AFeedTipPutReady` 之后）或 Step60 置 ready 之前调用一次完整复位：`ATipStatueArry[0..2] = intial`、`AAllTipScanDone = false`、`g_TrayCode[i] = ""`、`g_TrayScanRetry[i] = 0`、`g_TrayPhotoFail[i] = 0`。现成的 `ResetAllMatStatus()` 正是位置，但目前既无人调用，内部也漏了前两项。 |

### （二）Step60 在 Z 尚未回到等待高度时就置 AFeedTipPutReady

| 要素 | 内容 |
| --- | --- |
| 位置 | `LoadMat.cs` L943-961（`Logic_SubTipPhoto` Step4）、L527-540（Step60）；`LogicA1.cs` L71-82（A1 Step2） |
| 现状 | Step4 只要当前 Z 停稳就「发出」回等待高度的指令并立刻置 `StepDone`，不等到位；主流程同一拍进入 Step60 置 ready；A1 的 Step2 注释写着「Z 安全判断」，实际只查 `LeftCarryX`、`LeftCarryY`、`LeftCarryGripperR`，随后即发 X/Y 移动。 |
| 影响 | 三个头（Z2 / Z3 / Z4）还停在下相机拍照低位往上升时，XY 已经开始平移。低位头平移属于典型撞机 / 刮擦工况；本文件 L280 自身的注释也写过「扫完必须提回去，否则下一步 XY 会带着料刮枪」，此处等价于没有等。 |
| 建议 | Step4 改为「发出上升指令 → 新增一步判 Z 到位 → 再 StepDone」；或在 Step60 判定前加 `AllCarryAxisStop()`。 |

## 三、重要问题（P1）

### （一）抛料流程会把「好的那件」一起扔掉

| 要素 | 内容 |
| --- | --- |
| 位置 | `LoadMat.cs` L563-593（`Step75` → `G2ThrowStep76` → `G3ThrowStep77`） |
| 现状 | Step75 只有在 G2 且 G3 都是 `DownPhotoOK` 时才回 Step0；否则进 Step76 抛 G2，G2 抛完不重新判 G3 状态直接进 Step77 抛 G3。`ShellThrowStep71` 之后同样不会回头判 G2 / G3。 |
| 影响 | 只有 G3 判定 NG 时，合格的 G2 也被抛掉；只有 G2 NG 时合格 G3 也被抛掉。按现有写法，抛料实际是「一件 NG → 同组报废」。 |
| 建议 | 若工艺确实要求 G2 / G3 配对报废，请在注释中写明；若不是，Step76 完成后应先判 G3 状态再决定是否进 Step77，与 Step70 判外壳的写法保持一致。 |

### （二）抛料位坐标全是占位 0，未示教就上机必撞

| 要素 | 内容 |
| --- | --- |
| 位置 | `LoadMat.cs` L1463-1466 |
| 现状 | `RejectXArry` / `RejectYArry` / `RejectZArry` 三个数组全部初始化为 `{0,0,0}`，注释标着「TODO（审核点17）」。 |
| 影响 | 只要触发一次抛料，XY 就会开到坐标 0、Z 下到 0 位置，属直接撞机风险。 |
| 建议 | 上机前必须示教并填入；建议改为从参数页读取，并加「未示教（全 0）时禁止抛料并报警」的保护。 |

### （三）ScanRotateDeg = 1 与注释「转满一圈」矛盾

| 要素 | 内容 |
| --- | --- |
| 位置 | `LoadMat.cs` L1450-1451 |
| 现状 | 注释写「转满一圈让扫码枪找码」，常量值却是 `1`。 |
| 影响 | G2 / G3 的 R 轴单位为「度」，只转 1 度；外壳 R 是电爪旋转（单位 0.1 度），只转 0.1 度。实际效果是「静止读一次码」，`ScanRetryLimit = 3` 的三次重扫也随之失去意义，扫码成功率会明显偏低。 |
| 建议 | 按实际需求改成 360（或 3600，视该轴单位口径），并核对 `ScanRotateStartDeg` 的起点。 |

### （四）扫码流程与拍照 / 取料流程没有互锁

| 要素 | 内容 |
| --- | --- |
| 位置 | `LoadMat.cs` L199-213（扫码子流程 Step0）、L310-332（取料主流程 Step0） |
| 现状 | 扫码 Step0 只判 `ScanAxisStop() && headZ.m_bNormalStop && RStopped(mat)` 就把该头 Z 下到扫码高度，不判 `LeftCarryX / Y` 是否停稳；取料 Step0 只判 `AllCarryAxisStop()`，不判扫码流程是否正在占用。两条流程在同一拍内顺序调用。 |
| 影响 | 典型窗口：外壳取完 → 扫码把 Z2 降到扫码高度 → Z2 停稳后取料流程立刻进 Step20 拍 G2、发 XY 移动，而扫码可能仍在 Step3 等结果（最长 3 × 0.5 秒）。此时 Z2 处于低位被 XY 带着平移，会刮扫码枪或镜头盘。 |
| 建议 | 扫码 Step0 改用 `AllCarryAxisStop()`；取料 Step0 增加「扫码流程空闲（`g_AutoTipScanMainStep == Step0` 或 `AAllTipScanDone`）」条件。 |

### （五）取料角度 OutTargetDeg 从未被赋值，R 轴恒去 0 度

| 要素 | 内容 |
| --- | --- |
| 位置 | `MainAlgo.cs` L96（字段声明）；`LoadMat.cs` L732（日志）、L801（取料时读取） |
| 现状 | 全项目搜索 `OutTargetDeg` 只有「声明 + 两处读取」，没有任何一处赋值。`FindPickPos()` 走的 `GetTargetpos()` 只计算 `OutTaregtX / OutTaregtY`，不计算角度；Step0_1（L801）却把该值直接用于 `headR.MoveAbs(PickR)`。 |
| 影响 | G2 / G3 的 R3 / R4 轴与外壳电爪旋转每次都走到 0 度，取料时的角度补偿实际从未生效；而 Step6 的日志仍在打印「取料角度:R0.000」，现场看图会误以为已经做了角度对准。若下道工序依赖镜头朝向，将直接表现为装配角度不良。 |
| 建议 | 若 v1 确实不做角度补偿，至少在注释与日志里写明「本版不补偿，恒为 0」；若需要补偿，应在 `GetTargetpos` 里由视觉结果算出 `OutTargetDeg` 并回写，再在 Step0_1 使用。注意外壳电爪旋转单位为 0.1 度，与 R 轴的「度」不同，换算口径要分开。 |

## 四、一般问题（P2）

| 编号 | 位置 | 问题 | 建议 |
| --- | --- | --- | --- |
| P2-7 | L250 / L822、L838 | 扫码子流程 Step3 用 `TrayPickTimer`，与取料子流程 Step2 / Step3 共用同一个 `TimeDelay` 实例，两条并行流程会互相把对方延时提前判超时。 | 扫码改用自己的 `TipScannerTimer`，不借用 `TrayPickTimer`。 |
| P2-8 | L914-918 | `InspectDonwn == null` 时只 `break`，没有失败出口，每拍报警一次且流程永久卡在 Step2。 | 报警后置明确失败状态退出，并加限次。 |
| P2-9 | L75 / L106 / L137 | Step1 / Step5 / Step10 外层 `if (该件有料)` 都没有 `else`，该件不在手上时流程原地停住，`AAllTipScanDone` 也推不上去。 | 补 `else` 直接跳下一件，做防呆。 |
| P2-10 | L1294-1297 | `GetPickZ` 三种料都已 `return`，尾部 `BasePosList` 分支为不可达代码，编译告警 CS0162。 | 删除或补 `default` 路径。 |
| P2-11 | L1051、L1420、L1395、L1076、L1301、L1313 | 六处 `private` 方法全项目零调用：`ResetAllMatStatus`、`CheckTrayAllPicked`、`OnDownPhotoOK`、`MatHave`、`GetPickPosX`、`GetPickPosY`。其中 `ResetAllMatStatus` 正是 P0-1 缺的那一环。 | 该接的接上（见 P0-1），确认无用的删除，避免误读。 |
| P2-12 | L1135 | `int pocket = pocket = para.WrokingMatCount;` 自赋值写法，能编译但明显是笔误。 | 改为 `int pocket = para.WrokingMatCount;`。 |
| P2-13 | L1391 / L1137 | `OnMatPicked` 对 G2 也写 `Done`，`OnPickedStatue` 却对 G2 跳过；同一穴位（G2 / G3 共用）被两处按不同口径写状态。 | 统一口径，只保留一处写 Done。 |
| P2-14 | L736 / L748 | `Logic_SubTrayPhoto` 写状态用 `trayPara.WrokingMatCount`，判断却用传入的 `PhotoIndex`；当前调用点两者恒等，接口上不一致。 | 统一用 `PhotoIndex`。 |
| P2-15 | L1029 / L1469 | 抛料松料后延时硬编码 `DelayS(2)`；`RejectDelay = 0.2` 定义了却没人用。 | 改为读参数或统一用 `RejectDelay`。 |
| P2-16 | L316-329 | 取料 Step0 三个 `if` 顺序：三件全空时 Step10（外壳）先被赋值，随后被 Step20（镜头）覆盖，实际总是先取镜头再取外壳。 | 确认是否符合工艺意图；若不是，改成 `else if`。 |
| P2-17 | L1484 | `Logic_ResetSignal_SiloWork` 只复位 `g_AutoSiloWork`，本模块 6 个子步骤变量未复位；实际影响小（各入口步都会显式置 Step0），但职责不统一。 | 一并复位，保持「复位即干净」。 |
| P2-18 | L764-767 | 注释写「由主流程 Step15 / Step30 / Step35 启动」，实际 Step15 / Step30 只是设子步后跳转到 Step16 / Step31 再调用。 | 修正注释，避免误导后续维护。 |

## 五、已确认修复与本轮更正

1. 孤立 `</summary>` 已修：L1444 原文档注释已改为普通 `//` 注释，XML 告警消失。
2. 回零残留已修：`Signal_Memory.HomeResetLogicalMemory()` L227 已补 `AAllTipScanDone = false;`，回零后不会再被「已扫完」标志拦住。
3. 扫码流程入口已补：`ResetAutoStep` 置 `None`、`SetAutoStartStep` 置 `Step0`，扫码主流程入口正常，此前「扫码流程从未执行」的结论作废。
4. 上一轮 6 条误报作废：`Step20→Step21`（L393）、`Step30→Step31`（L447）、`Step54→Step55`（L513）、`Step15` 设子步 `Step0`（L368）、`Step10` 判 `AG3TipHaveMat`（L137）、`g_AutoTipScanMainStep` 未初始化。经逐行核对，这几处代码本身正确。

## 六、静态检查结果

- 括号 `{}`、`()`、`[]` 全部配平；`switch` 无重复 `case`；引用的枚举成员（`Step21 / 31 / 35 / 51~55`、`ATipStaute`、`AutoStepTipPhoto.StepDone` 等）全部存在。
- 文件为 UTF-8 带 BOM 且全 CRLF，符合项目约定。
- `Status生产盘` 为 `new int[100*100]` 固定长度，`PhotoIndex` 不会越界。
- `PickPutPos` / `TrayPara` 是 class（引用语义），子流程对 `UpImageX`、`UpPhotoX` 等字段的赋值能够保存住。
- 无编译错误；唯一编译告警为 L1294-1297 的不可达代码（CS0162）。
- 本机缺 DevComponents / Halcon 引用，无法实际编译验证，以上为静态结论。

## 七、修复优先级建议

1. P0-1 交接后复位三件状态，决定质量拦截是否有效，优先级最高。
2. P0-2 Step60 等 Z 回到等待高度，属撞机风险。
3. P1-2 抛料位示教并加「未示教禁止抛料」保护，是上机前的硬性门槛。
4. P1-3 修正 `ScanRotateDeg`，决定扫码成功率。
5. P1-1、P1-4 及 P2 系列，按现场表现排期。

修改后需重新生成 `x64\Debug\BearingAssembly.exe`，当前 exe 为旧 build，直接运行不会生效。
