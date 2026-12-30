# -*- coding: utf-8 -*-
# 2026-12-28 给 ABStationPara.cs 所有类的字段/属性补齐行尾中文注释，并按类统一对齐注释列
import re, os

root = r"E:\1.项目\1、轴承组装机\BeraringAssmblyMathine1228"
p = os.path.join(root, r"MainCode\03—FormStation\MovePara\FormABStationPara\ABStationPara.cs")

CM = {
 # ---------------- AStaionPos ----------------
 ("AStaionPos","A1Feed"): "A1上料工位（外壳上料）",
 ("AStaionPos","A3Glue"): "A3涂脂检测工位",
 ("AStaionPos","A4Ball"): "A4装珠子工位",
 ("AStaionPos","A5Lens"): "A5组装镜头工位",
 ("AStaionPos","A6Grease"): "A6组装涂脂工位",
 ("AStaionPos","AToBMove"): "A转盘到B转盘搬移工位",
 ("AStaionPos","GripLeftWaitZ"): "左外壳夹爪等待位置Z",
 ("AStaionPos","G2TipWaitZ"): "左G2吸头等待位置Z",
 ("AStaionPos","LensTipWaitZ"): "左镜片吸头等待位置Z",
 ("AStaionPos","LensTipPutTempZ"): "左镜片吸头临时放料Z（无关联轴）",
 ("AStaionPos","GripLeftSafeZ"): "左外壳夹爪(LeftCarryZ2)安全高度Z",
 ("AStaionPos","G2TipSafeZ"): "左G2吸头(LeftCarryZ3)安全高度Z",
 ("AStaionPos","LensTipSafeZ"): "左镜片吸头(LeftCarryZ4)安全高度Z",
 # ---------------- A1FeedPos ----------------
 ("A1FeedPos","ShellPutX"): "外壳放料位置X",
 ("A1FeedPos","ShellPutY"): "外壳放料位置Y",
 ("A1FeedPos","ShellPutZ"): "外壳放料位置Z",
 ("A1FeedPos","ShellPutR"): "外壳放料角度R",
 ("A1FeedPos","ShellOpenPos"): "外壳夹爪打开位置",
 ("A1FeedPos","ShellClosePos"): "外壳夹爪闭合位置",
 ("A1FeedPos","G2PutX"): "G2吸头放料位置X",
 ("A1FeedPos","G2PutY"): "G2吸头放料位置Y",
 ("A1FeedPos","G2PutZ"): "G2吸头放料位置Z",
 ("A1FeedPos","G2PutR"): "G2吸头放料角度R",
 # ---------------- A3GluePos ----------------
 ("A3GluePos","WaitZ"): "安全/等待高度Z（0 = 最高位，见 HomeA3）",
 ("A3GluePos","UpPhotoX"): "涂脂检测拍照位X（AEndCapDispenCam 视场内）",
 ("A3GluePos","UpPhotoY"): "涂脂检测拍照位Y",
 ("A3GluePos","UpPhotoZ"): "涂脂检测拍照位Z（对焦高度）",
 ("A3GluePos","HighMeasureList"): "10 个测高点参数（测高X/Y/Z、基准高度、偏差高度、启用）",
 # ---------------- MeasurePointPara ----------------
 ("MeasurePointPara","UseMeasure"): "是否启用该测高点",
 ("MeasurePointPara","MeasureX"): "测高位置X",
 ("MeasurePointPara","MeasureY"): "测高位置Y",
 ("MeasurePointPara","MeasureZ"): "测高位置Z",
 ("MeasurePointPara","BaseMeasureZ"): "测量基准值（基准高度）",
 ("MeasurePointPara","MeasureZLimit"): "允许偏差值（偏差高度）",
 # ---------------- A4BallPos ----------------
 ("A4BallPos","PickX"): "珠子取料位置X",
 ("A4BallPos","PickZ"): "珠子取料位置Z",
 ("A4BallPos","WaitZ"): "珠子取料等待位置Z",
 ("A4BallPos","PutX"): "珠子放料位置X",
 ("A4BallPos","PutZ"): "珠子放料位置Z",
 ("A4BallPos","FeedPhotoAvoidX"): "拍照避让位置X",
 ("A4BallPos","CheckPhotoX"): "珠子组装检测位置X",
 # ---------------- A5LensPos ----------------
 ("A5LensPos","PickX"): "G2取料位置X",
 ("A5LensPos","PickWaitY"): "G2取料等待位置Y",
 ("A5LensPos","PickY"): "G2取料位置Y",
 ("A5LensPos","PickZ"): "G2取料位置Z",
 ("A5LensPos","WaitZ"): "G2取料等待位置Z",
 ("A5LensPos","DownPhotoX"): "下方拍照位置X",
 ("A5LensPos","DownPhotoY"): "下方拍照位置Y",
 ("A5LensPos","DownPhotoZ"): "下方拍照位置Z",
 ("A5LensPos","UpPhotoX"): "上方拍照位置X",
 ("A5LensPos","UpPhotoY"): "上方拍照位置Y",
 ("A5LensPos","UpPhotoZ"): "上方拍照位置Z",
 ("A5LensPos","PutOffsetX"): "放料补偿X",
 ("A5LensPos","PutOffsetY"): "放料补偿Y",
 ("A5LensPos","PutZ"): "放料位置Z",
 # ---------------- A6GreasePos ----------------
 ("A6GreasePos","WaitZ"): "安全/等待高度Z",
 ("A6GreasePos","UpPhotoX"): "上方拍照位置X",
 ("A6GreasePos","UpPhotoZ"): "上方拍照位置Z",
 ("A6GreasePos","DispenseZ"): "点胶高度Z",
 ("A6GreasePos","HighMeasureList"): "10 个测高点参数（测高X/Y/Z、基准高度、偏差高度、启用）",
 # ---------------- AToBMovePos ----------------
 ("AToBMovePos","PickX"): "取料位置X",
 ("AToBMovePos","PickY"): "取料位置Y",
 ("AToBMovePos","PickR"): "取料角度R",
 ("AToBMovePos","GripOpenPos"): "电夹爪张开位置",
 ("AToBMovePos","GripClosePos"): "电夹爪闭合位置",
 ("AToBMovePos","PutX"): "放料位置X",
 ("AToBMovePos","PutY"): "放料位置Y",
 ("AToBMovePos","PutR"): "放料角度R",
 # ---------------- BStaionPos ----------------
 ("BStaionPos","B1Feed"): "B1上料工位",
 ("BStaionPos","B2Filp"): "B2翻转工位",
 ("BStaionPos","B4Ball"): "B4装珠子工位",
 ("BStaionPos","B5Assembly"): "B5组装底盖工位",
 ("BStaionPos","B6Grease"): "B6组装涂胶工位",
 ("BStaionPos","B8Filp"): "B8翻转工位",
 ("BStaionPos","GripWaitZ"): "右成品夹爪等待位置Z",
 ("BStaionPos","LensTipWaitZ"): "右镜片吸头等待位置Z",
 ("BStaionPos","CapTipWaitZ"): "右底盖吸头等待位置Z",
 ("BStaionPos","LensTipPutTempZ"): "右镜片吸头临时放料Z（无关联轴）",
 ("BStaionPos","CurTime"): "固化工站-固化时间",
 ("BStaionPos","GripSafeZ"): "右成品夹爪(RightCarryZ2)安全高度Z",
 ("BStaionPos","LensTipSafeZ"): "右镜片吸头(RightCarryZ1)安全高度Z",
 ("BStaionPos","CapTipSafeZ"): "右底盖吸头(RightCarryZ3)安全高度Z",
 # ---------------- B1FeedPos ----------------
 ("B1FeedPos","OKProPickX"): "成品取料位置X",
 ("B1FeedPos","OKProPickY"): "成品取料位置Y",
 ("B1FeedPos","OKProPickZ"): "成品取料位置Z",
 ("B1FeedPos","OKProPickR"): "成品取料角度R",
 ("B1FeedPos","CapPutX"): "底盖放料位置X",
 ("B1FeedPos","CapPutY"): "底盖放料位置Y",
 ("B1FeedPos","CapPutZ"): "底盖放料位置Z",
 ("B1FeedPos","CapPutR"): "底盖放料角度R",
 ("B1FeedPos","GripOpenPos"): "夹爪打开位置",
 ("B1FeedPos","GripClosePos"): "夹爪闭合位置",
 ("B1FeedPos","G2PutX"): "G2吸头放料位置X",
 ("B1FeedPos","G2PutY"): "G2吸头放料位置Y",
 ("B1FeedPos","G2PutZ"): "G2吸头放料位置Z",
 ("B1FeedPos","G2PutR"): "G2吸头放料角度R",
 # ---------------- B2FilpPos ----------------
 ("B2FilpPos","WaitZ"): "待料位置Z",
 ("B2FilpPos","GetMatZ"): "接料位置Z",
 ("B2FilpPos","PutZ"): "放料位置Z",
 ("B2FilpPos","CylDelay"): "气缸动作延时(s)",
 # ---------------- B4BallPos ----------------
 ("B4BallPos","PickX"): "珠子取料位置X",
 ("B4BallPos","PickZ"): "珠子取料位置Z",
 ("B4BallPos","WaitZ"): "珠子取料等待位置Z",
 ("B4BallPos","PutX"): "珠子放料位置X",
 ("B4BallPos","PutZ"): "珠子放料位置Z",
 ("B4BallPos","FeedPhotoAvoidX"): "拍照避让位置X",
 ("B4BallPos","CheckPhotoX"): "珠子组装检测位置X",
 ("B4BallPos","CheckPhotoZ"): "珠子组装检测位置Z",
 ("B4BallPos","GuidPhotoX"): "引导拍照位置X",
 ("B4BallPos","GuidPhotoZ"): "引导拍照位置Z",
 # ---------------- B5AssemblyPos ----------------
 ("B5AssemblyPos","WaitZ"): "等待位置Z",
 ("B5AssemblyPos","CapPickX"): "底盖取料位置X",
 ("B5AssemblyPos","CapPickY"): "底盖取料位置Y",
 ("B5AssemblyPos","CapPickR"): "底盖取料角度R",
 ("B5AssemblyPos","CapPickZ"): "底盖取料位置Z",
 ("B5AssemblyPos","DownPhotoX"): "下方拍照位置X",
 ("B5AssemblyPos","DownPhotoY"): "下方拍照位置Y",
 ("B5AssemblyPos","DownPhotoR"): "下方拍照角度R",
 ("B5AssemblyPos","DownPhotoZ"): "下方拍照位置Z",
 ("B5AssemblyPos","UpPhotoX"): "上方拍照位置X",
 ("B5AssemblyPos","UpPhotoY"): "上方拍照位置Y",
 ("B5AssemblyPos","UpPhotoZ"): "上方拍照位置Z",
 ("B5AssemblyPos","PutOffsetX"): "放料补偿X",
 ("B5AssemblyPos","PutOffsetY"): "放料补偿Y",
 ("B5AssemblyPos","PutZ"): "放料位置Z",
 ("B5AssemblyPos","PutOffsetR"): "放料补偿R",
 # ---------------- B6GreasePos ----------------
 ("B6GreasePos","WaitZ"): "安全/等待高度Z",
 ("B6GreasePos","UpPhotoX"): "上方拍照位置X",
 ("B6GreasePos","UpPhotoZ"): "上方拍照位置Z",
 ("B6GreasePos","DispenseZ"): "点胶高度Z",
 ("B6GreasePos","HighMeasureList"): "10 个测高点参数（测高X/Y/Z、基准高度、偏差高度、启用）",
 # ---------------- B8FilpPos ----------------
 ("B8FilpPos","WaitZ"): "等待位置Z",
 ("B8FilpPos","PickX"): "夹取物料位置X",
 ("B8FilpPos","PickY"): "夹取物料位置Y",
 ("B8FilpPos","PickZ"): "夹取物料位置Z",
 ("B8FilpPos","GripPickR"): "电夹爪取料角度R",
 ("B8FilpPos","GripOpenPos"): "电夹爪打开位置",
 ("B8FilpPos","GripClosePos"): "电夹爪闭合位置",
 ("B8FilpPos","GripPutR"): "电夹爪放料角度R（旋转）",
 ("B8FilpPos","PutX"): "旋转后的放料位置X",
 ("B8FilpPos","PutY"): "旋转后的放料位置Y",
 ("B8FilpPos","PutZ"): "旋转后的放料位置Z",
}

raw = open(p, 'rb').read()
assert raw[:3] == b'\xef\xbb\xbf'
lines = raw.decode('utf-8-sig').split('\r\n')

re_prop = re.compile(r'^(\s*)public\s+(static\s+)?(double|bool|int)\s+(\w+)\s*\{\s*get;\s*set;\s*\}(\s*=\s*[^;/]+;)?\s*(//.*)?$')
re_list = re.compile(r'^(\s*)public\s+List<MeasurePointPara>\s+(\w+)\s*=\s*new\s+List<MeasurePointPara>\(\);\s*(//.*)?$')
re_ref  = re.compile(r'^(\s*)public\s+static\s+(\w+Pos)\s+(\w+)\s*=\s*new\s+\w+\(\);\s*(//.*)?$')
re_cls  = re.compile(r'^\s*public\s+class\s+(\w+)')

cur_cls = None
recs = []   # (idx, cls, name, code)
used = set()
for i, ln in enumerate(lines):
    m = re_cls.match(ln)
    if m:
        cur_cls = m.group(1); continue
    m = re_list.match(ln)
    if m:
        indent, name = m.group(1), m.group(2)
        code = f"{indent}public List<MeasurePointPara> {name} = new List<MeasurePointPara>();"
        recs.append((i, cur_cls, name, code)); used.add((cur_cls, name)); continue
    m = re_ref.match(ln)
    if m:
        indent, typ, name = m.group(1), m.group(2), m.group(3)
        code = f"{indent}public static {typ} {name} = new {typ}();"
        recs.append((i, cur_cls, name, code)); used.add((cur_cls, name)); continue
    m = re_prop.match(ln)
    if m:
        indent, static, typ, name, init = m.group(1), m.group(2) or '', m.group(3), m.group(4), m.group(5) or ''
        init = re.sub(r'\s+', ' ', init).strip()
        init = (' ' + init) if init else ''
        code = f"{indent}public {static}{typ} {name} {{ get; set; }}{init}"
        recs.append((i, cur_cls, name, code)); used.add((cur_cls, name))

# 校验：每个字段都有注释，CM 里没有多余的键
missing = [(c,n) for (_,c,n,_) in recs if (c,n) not in CM]
extra = [k for k in CM if k not in used]
assert not missing, f"missing comments: {missing}"
assert not extra, f"unused comment keys: {extra}"

# 按类对齐：常规字段对齐到 max_len+2；超长字段（HighMeasureList）单独 2 空格
from collections import defaultdict
by_cls = defaultdict(list)
for r in recs: by_cls[r[1]].append(r)

for cls, items in by_cls.items():
    normal = [code for (_,_,_,code) in items if len(code) <= 70]
    target = max(len(c) for c in normal) + 2 if normal else 0
    for (idx, c, name, code) in items:
        cmt = "//" + CM[(c, name)]
        if len(code) <= 70:
            lines[idx] = code.ljust(target) + cmt
        else:
            lines[idx] = code + "  " + cmt
    print(f"{cls}: fields={len(items)} alignCol={target}")

out = '\r\n'.join(lines)
open(p, 'wb').write(b'\xef\xbb\xbf' + out.encode('utf-8'))
print('total fields', len(recs), 'lines', len(lines), 'braces', out.count('{'), out.count('}'))
