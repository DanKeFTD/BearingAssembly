# -*- coding: utf-8 -*-
import re, io

p = r"MainCode/03—FormStation/MovePara/FormPickPutPar/Form_PickPutPara.Designer.cs"
lines = io.open(p, encoding="utf-8-sig").read().split("\n")

for name in ["tableLayoutPanelA","tableLayoutPanelB","tableLayoutPanelFeedPhoto","tableLayoutPanelUnFeedPhoto","tableLayoutPanelFeedScan","tableLayoutPanelUnFeedScan"]:
    idx = [i for i,l in enumerate(lines) if l.strip() == "// " + name]
    for i in idx:
        j = i+2
        print("="*20, name, "line", i+1)
        while j < len(lines):
            t = lines[j].strip()
            if t.startswith("//") or t == "":
                break
            print("   ", t)
            j += 1
