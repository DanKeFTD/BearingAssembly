note = """

### 存图文件名优化（2026-12-27 14:28）
- 用户反馈 `20261227-142644_效果图.bmp` 文件名不清晰。`VisionAbstract.cs` 三处存图（Save识别图像/SaveNG识别图像/SaveEffectImage）时间格式 `yyyyMMdd-HHmmss` → `yyyy-MM-dd_HH-mm-ss`，文件名变为 `2026-12-27_14-26-44_原图.bmp` / `2026-12-27_14-26-44_效果图.bmp`；旧行注释保留，备份 `.workbuddy/tmp/bak_nameopt_1227/`，补丁脚本 `.workbuddy/tmp/patch_nameopt_1227.py`。
- 目录层级（yyyyMMdd 二级目录）未改；窗体手动存图（Form_PosCam 等 `yyMMdd-HHmmss`）未动。
"""
import os
p = os.path.join(r"E:/1.项目/1、轴承组装机/BeraringAssmblyMathine1227", ".workbuddy/memory/2026-12-27.md")
with open(p, 'a', encoding='utf-8') as f:
    f.write(note)
print("ok")
