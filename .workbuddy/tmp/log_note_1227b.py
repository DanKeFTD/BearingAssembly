note = """

## 新增：保存效果图 + 原图/效果图保存格式选择(.bmp/.jpeg)（2026-12-27）
- 需求：增加“保存效果图”功能；原图可选图片格式 .bmp / .jpeg，按所选格式保存。
- `ImagePosCheck.cs` 的 `ImageDataCheck` 新增字段 `UseSaveEffectImage`(默认false)、`ImageFormat`("bmp"/"jpeg"，读不到默认 bmp)，随 `ImageCheck.ini [ImageDataCheck]` 的 `UseSaveEffectImage/ImageFormat` 存取。
- `VisionAbstract.cs`：新增 `virtual UseSaveEffectImage(false)`、`virtual ImageSaveFormat("bmp")`；`Save识别图像/SaveNG识别图像` 按 `GetSaveImageFormat/GetSaveImageExtension` 决定 Halcon WriteImage 格式（bmp/jpeg）和扩展名（.bmp/.jpeg，旧固定 .bmp 行注释保留）；新增 `SaveOKEffectImage/SaveNGEffectImage(hWnd, "_效果图")`（私有 SaveEffectImage：按OK/NG路径建 yyyyMMdd/StrFuncName_CheckName 三级目录，`HOperatorSet.DumpWindowImage(out HObject, hWnd.hv_window)` 取当前显示窗口画面(含轮廓文字) → 后台 WriteImage，异常记 Logger）。
- `DealPosAlgo.cs` 四个算法类(DealPosAlgo/DealGlauAlgo/DealBallAlgo/DealDispenseCheckAlgo) 都 override UseSaveEffectImage => ImageDataCheck.UseSaveEffectImage、ImageSaveFormat => ImageDataCheck.ImageFormat。
- `CameraHK.AutoUiUpdate`：原图保存逻辑不变；新增独立判断 `if (l_Inspect.UseSaveEffectImage)` → !AlgoOK 存 `SaveNGEffectImage(hWnd,"_效果图")`，AlgoOK 存 `SaveOKEffectImage(hWnd,"_效果图")`（不依赖 OK/NG 原图开关）。
- UI（4 个窗体）：数据检测页/图像保存分组新增 `CB_UseSaveEffectImage`(启用效果图保存) + `labelX_ImgFormat`(图片格式：) + `cbx_ImageFormat`(ComboBoxEx，ComboItem bmp/jpeg，默认 bmp)。
  - `Form_PosCam.designer.cs`：放在「数据检测」页 `gp_ImageDataCheck` 底部(26,436)/(26,476)/(136,470)，gp 高 500 内。
  - `Form_BallCam/Form_GlauCam/Form_DispenseCheckCam.designer.cs`：放在 `gp_SaveImg` 分组(26,94)/(26,134)/(130,128)，分组高度 285×96 → 285×180（旧 Size 注释保留；三个 panel 高 527/528，340+180=520 贴底但未超）。
  - 4 个窗体 .cs 的 GetImageDataCheckPara/ShowImageDataCheckPara 读写新字段（格式只认 bmp/jpeg/jpg，其余回退 bmp）。
- 注意/局限：
  - “效果图”= `HOperatorSet.DumpWindowImage` 取当前显示窗口画面快照（缩放后的窗口分辨率、含叠加轮廓和结果文字），不是全分辨率渲染；且必须在 UI 线程调用（AutoUiUpdate 已 BeginInvoke 到 UI 线程，满足）。若窗口最小化/零尺寸可能 dump 失败，已 try/catch 记 Logger。
  - 效果图开关独立：勾了“启用效果图保存”即使没勾 OK/NG 原图保存也会存效果图（按结果 OK/NG 分路径）。
  - 无 VS/MSBuild 未编译验证；已做 BOM/CRLF/括号配平检查。补丁脚本 `.workbuddy/tmp/patch_saveeffect_1227.py`；备份 `.workbuddy/tmp/bak_saveeffect_1227/`（12 个文件）。
"""
import os
p = os.path.join(r"E:/1.项目/1、轴承组装机/BeraringAssmblyMathine1227", ".workbuddy/memory/2026-12-27.md")
with open(p, 'a', encoding='utf-8') as f:
    f.write(note)
print("ok")
