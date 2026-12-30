# B 侧 Tray 上下料流程代码审查报告

## 一、审查概况

| 项目 | 内容 |
|------|------|
| 被审文件 | `MainCode/08—MainLogicMotion/AutoRunProcess/SiloFeedAutoProcess/MainProcess.AutoRun.4.UnloadMat.cs` |
| 文件规模 | 1243 行，含 7 个流程函数 |
| 审查基线 | 文件最后修改时间 2026-12-10 09:54:04 的版本 |
| 审查方式 | 静态逐行代码走查 + 跨文件交叉核对（B1 站、A 侧上料、参数类、轴对象定义） |
| 审查范围 | 主调度、底盖取料、成品下料、上方拍照、下方拍照、G3 与成品扫码、放料、复位 |
| 本轮性质 | 纯审查，未改动任何源文件 |

审查覆盖的 7 个函数为：`Logic_BTrayMainWork`、`Logic_BCapTrayFeed`、`Logic_BTrayProUnload`、`Logic_SubBTrayPhoto`、`Logic_SubBTipPhoto`、`Logic_SubBCapTrayPick`、`Logic_SubBTempTrayG3Pick`、`BTrayG3ScanStep`、`BTrayProScanStep`、`BTrayPutStep`。

## 二、结论摘要

本轮共发现 19 处问题，其中 10 处会直接导致流程卡死、动作不正确或功能失效，9 处为隐患与细节缺陷。

从影响面看，当前版本存在三条**必须优先处理**的硬阻塞：

1. 底盖下相机 NG 后没有任何处理分支，底盖供料会永久停在拍照步骤（L182–188）。
2. G3 扫码与成品扫码两个流程已经写好，但没有接入任何调用点，扫码结果与码配对校验全部失效（L782、L889）。
3. 放料位置读取的基准索引与拍照时使用的基准索引正好相反，并且完全没有使用视觉计算出的结果，导致视觉定位白做（L1008–1009、L1061–1062）。

这三处不修，B 侧 Tray 模块无法跑通完整节拍。

## 三、致命与功能性问题（10 处）

| 序号 | 行号 | 具体位置 | 问题描述 | 后果 |
|------|------|----------|----------|------|
| 1 | L182–188 | `Logic_BCapTrayFeed` Step11 的 `else` 分支 | 底盖下相机判 NG 后分支内只有注释「拍照NG准备抛料」，没有任何语句 | `g_AutoSubBTipPhoto` 已是 StepDone，Step11 的判断每周期都成立并进入空 else，底盖供料永久卡死；不抛料、不报警、不回 Step0 |
| 2 | L782、L889 | `BTrayG3ScanStep()`、`BTrayProScanStep()` 方法定义 | 两个扫码流程全项目没有任何调用点，也没有任何位置给 `g_AutoSubG3ProScan`、`g_AutoSubBProScan` 赋 Step0 | 扫码永不执行；`g_BG3Code`、`g_BProCode`、`g_BUnloadCodeMatched`、`g_BProCodeMatched` 始终为空，追溯与码配对校验形同虚设 |
| 3 | L683–687 | `Logic_SubBTipPhoto` Step0 | 判断 `BTipStatueArry[(int)mat] != ScaneOK` 时直接置 StepDone；但 B 侧从不写 ScaneOK（扫码未接入，见第 2 条） | G3 与成品的下相机拍照永远被跳过，L226、L237 的等待形同空转，成品不做外观判定 |
| 4 | L916 | `BTrayProScanStep` Step1 | `rotAxis.MoveAbsPosBaseAuto(BTrayScanRotateDeg)` 把「转一圈角度」当作绝对位置使用；同一参数在 L810 的 G3 流程中用的是 `MoveRelPosBaseAuto` | 参数配 360 时 R 轴绝对转到 360 度（约等于原位），实际不旋转，永远扫不到码 |
| 5 | L1008–1009、L1061–1062 | `BTrayPutStep` Step0、Step10 | 放 G3 读 `TargetXArry[0]`、放成品读 `TargetXArry[1]`；而拍照时 Pro 的基准索引是 0（L349）、G3 是 1（L355），索引正好相反；同时完全未使用 L460 算出的 `OutTaregtX`、`OutTaregtY`、`OutTargetDeg` | 两件料分别被放到对方的基准偏移上，视觉定位与角度修正全部失效，放料位置偏移 |
| 6 | L224、L277、L306 | `Logic_BTrayProUnload` Step2、Step15、Step20 | 三处都是 `if (true)` 占位；`g_BProDownOK` 在 L31 声明、L1225 复位，全项目从未被赋值 | NG 品与 OK 品走同一条放料路径，分拣逻辑不存在 |
| 7 | L718、L755 | `Logic_SubBTipPhoto` Step1、Step4 | Step1 把拍照轴 Z4 降到拍照高度，Step4 只回料头轴，Z4 未回位 | 后续带 Z4 在低位执行 XY 移动，存在撞料与干涉风险；B1 侧安全判断假设 Z4 驻留原位 0 |
| 8 | L1219–1239 | `Logic_ResetSignal_BTray()` | 只复位主步与码标志；`g_AutoBTrayUnloadStep`、`g_AutoBCapTrayPickStep`、`g_AutoSubBCapTrayPick`、`g_AutoSubTempPlatePickStep`、`g_AutoProTrayPutStep`、`g_AutoSubBTrayPhoto`、`g_AutoSubBTipPhoto`、`g_AutoSubG3ProScan`、`g_AutoSubBProScan`、`CurTempTray`、`CurTempIndex` 及全部 Timer 均未清零 | 中途停机再启动时从半截步序开始，例如直接跳去放料，状态与实物不符 |
| 9 | L504、L515 | `Logic_SubBTempTrayG3Pick` Step0 | `CurPickTemplate` 非 0/1 时静默 `return`；`FindTempPickNum` 返回 false 时没有 else 分支 | 中转盘分配异常、或找不到与成品码配对的 G3 时，流程静默死等，无报警无超时，现场无法定位 |
| 10 | L348、L354 | `Logic_SubBTrayPhoto` Pro、G3 分支 | `InspectPick` 取自 `MainData.ATrayUpCamDeal.ToolList[1]`、`[2]`（A 侧算法对象），但 L422 触发的是 `MainData.BTrayUpCam` | 算法对象与相机、标定不配套，定位结果可能整体偏移，疑似由 A 侧代码复制未替换 |

## 四、隐患与细节问题（9 处）

| 序号 | 行号 | 具体位置 | 问题描述 | 后果 |
|------|------|----------|----------|------|
| 11 | L45、L828、L844、L936、L953、L534、L542、L546、L1073 | 多个 Sub 流程 | 同一个 `BTrayTimer` 被扫码、中转取料、放料三处共用，各处自行 `ReSet()`；而扫码另有专属的 `BTrayG3ScaneTimer`、`BTrayProScaneTimer` 却只用于起速延时 | 流程交织时定时器互相踩踏，等待时间变短或变长 |
| 12 | L463、L465、L477 | `Logic_SubBTrayPhoto` Step6、Step5_1 | 状态盘写入使用 `trayPara.WrokingMatCount`，而非形参 `PhotoIndex` | 目前两者恰好相等；一旦调用方传入其他穴位号即写错格子 |
| 13 | L743–748 | `Logic_SubBTipPhoto` Step3 | `if (AlgoOK)` 与 `else` 两个分支代码完全相同，都置 Step4 | 下相机 OK 与 NG 无差别，NG 当 OK 继续走 |
| 14 | L566、L1105 | `LogicSubBTempTrayG3Pick` Step4、`BTrayPutStep` Step14 | `BG3TipHaveMat`、`BUnloadGripHaveMat` 的置位与 B1 站进入条件不在同一互锁内；B1 进入时不判断 `g_AutoBTrayStep` | 取完 G3、放完料瞬间 B1 可能同时申请右搬运，存在抢轴风险 |
| 15 | L1173–1180 | `AllRightCarryStop()` | 该函数判断全部 10 根轴（X、Y、Z1–Z4、R1、R3、夹爪、GripperR），却在 L681、L1006、L1018、L1059、L1070 等本流程从不动作 R1、R3、夹爪的位置被使用 | 任一无关轴动作即整段停等，节拍互相拖累；XY 判定宜改用 L1183 的 `RightXYRStop()` |
| 16 | L1198 | `BTrayReadCode()` | 判断中含 `|| Para_System.bSimulaiton`，仿真时恒为 true；随后 L823、L931 直接取 `OutCodeStr[0]` | 仿真环境下会把空串当成有效码继续执行 |
| 17 | L1236 | `Logic_ResetSignal_BTray()` | `Memory.BFeedTipDone = true;` 注释写「交给 B1」，但该标志除复位外无任何读写点 | 无效状态量，注释误导后续维护 |
| 18 | L517、L533 | `Logic_SubBTempTrayG3Pick` Step0、Step1 | `FindTrayTargetPos(CurTempIndex, 1)`、`BasePosList[1].PosZ` 硬编码索引 1 | 参数页若增加基准位，此处会静默取错 |
| 19 | L566–567 | `Logic_SubBTempTrayG3Pick` Step4 | Z1 停稳即置 `BG3TipHaveMat = true` 并清码，未做真空检知确认（同类判断在 B1 侧是注释状态） | 吸空时也按取到处理，后续放料与追溯均出错 |

## 五、修复优先级建议

| 优先级 | 涉及条目 | 处理思路 |
|--------|----------|----------|
| 第一优先 | 第 1、2、3 条 | 先补齐拍照 NG 的抛料与报警分支；再把两个扫码流程接入主流程，使 G3 与成品真正获得 ScaneOK 状态，否则下方拍照永远无法执行 |
| 第二优先 | 第 4、5 条 | 统一 R 轴旋转语义为相对转角；放料位置改为读取视觉计算结果，并与拍照基准索引保持一致 |
| 第三优先 | 第 6、7、8 条 | 补齐 NG 分拣；拍照后恢复 Z4；补全复位项，保证停机再启动状态一致 |
| 第四优先 | 第 9、10 条及其余细节 | 补异常兜底与报警、修正算法对象来源、清理共用定时器与魔法索引 |

## 六、说明与限制

**已确认修正的历史问题**：本轮核对时，L76 的补料条件取反、L683、L685 的侧别变量、L531 的门条件判断已在 09:54 的版本中修正，本报告不再重复列出。

**审查方式限制**：本机无 Visual Studio 与 MSBuild，且缺少 DevComponents、Halcon 等第三方引用，无法编译验证。以上结论均来自静态走查与跨文件交叉核对，未经过运行验证。

**生效条件**：项目内 `x64\Debug\BearingAssembly.exe` 为旧构建产物，任何改动须重新生成后才会生效。

**建议的验证顺序**：先以单站手动模式验证底盖取料与拍照，再验证成品下料与放料定位，最后联机验证 B1 与料盘模块的互锁。
