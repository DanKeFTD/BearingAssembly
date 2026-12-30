# -*- coding: utf-8 -*-
import io,re,os,collections

ROOT = r"MainCode"
def read(p):
    raw=open(p,'rb').read()
    for enc in ("utf-8-sig","gbk"):
        try: return raw.decode(enc)
        except: pass
    return raw.decode("utf-8",errors="ignore")

def strip_comments(s):
    # remove // comments and /* */ blocks, keep strings roughly
    s=re.sub(r"/\*.*?\*/","",s,flags=re.S)
    out=[]
    for line in s.splitlines():
        # naive: remove // outside strings
        res=[];inq=False;q=''
        i=0
        while i<len(line):
            c=line[i]
            if inq:
                res.append(c)
                if c=='\\': 
                    if i+1<len(line): res.append(line[i+1]); i+=2; continue
                elif c==q: inq=False
            else:
                if c=='"' or c=="'": inq=True; q=c; res.append(c)
                elif c=='/' and i+1<len(line) and line[i+1]=='/': break
                else: res.append(c)
            i+=1
        out.append("".join(res))
    return "\n".join(out)

files=[]
for dp,dn,fn in os.walk(ROOT):
    dn[:]=[d for d in dn if d not in ("obj","bin","packages")]
    for f in fn:
        if f.endswith(".cs"): files.append(os.path.join(dp,f))
raw={f:read(f) for f in files}
code={f:strip_comments(s) for f,s in raw.items()}
allsrc="\n".join(code.values())

SIG=os.path.join(ROOT,"01—FormAutoRun","Form_Auto_Signal.cs")
DES=os.path.join(ROOT,"01—FormAutoRun","Form_Auto_Signal.Designer.cs")
sig=raw[SIG]; des=raw[DES]
# page-bound memory labels
bound_mem=set(re.findall(r"Memory\.(\w+)", code[SIG]))
# page used tbx vars
used_tbx=set(re.findall(r"SetStep\((tbx\w+|\w+Box\[i\])", code[SIG]))
bound_stepvars=set(re.findall(r"MainProcess\.(g_\w+)", code[SIG]))
print("=== Memory fields ===")
mem=os.path.join(ROOT,"07—GlobalVariable","Signal_Memory.cs")
msrc=code[mem]
for m in re.finditer(r"public\s+static\s+([\w\[\]]+)\s+(\w+)\s*(?:=|\{)", msrc):
    t,n=m.group(1),m.group(2)
    if n in ("HomeResetLogicalMemory","ChckATipStatueOK"): continue
    refs=len(re.findall(r"\bMemory\.%s\b"%n,"\n".join(v for k,v in code.items() if k not in (mem,SIG))))
    onpage = n in bound_mem
    print("%-26s %-10s refs=%-4d page=%s" % (n,t,refs,"YES" if onpage else "**NO**"))

print()
print("=== Step vars (MainProcess g_*) ===")
steps=collections.OrderedDict()
for f,c in code.items():
    for m in re.finditer(r"public\s+static\s+(\w+(?:\[\])?)\s+(g_\w+)\s*=", c):
        steps[m.group(2)]=(m.group(1),f)
rest="\n".join(v for k,v in code.items() if k!=SIG)
for n,(t,f) in steps.items():
    writes=len(re.findall(r"(?<![\w.])%s\s*(?:\[[^\]]*\])?\s*=\s*[^=]"%n, rest))
    reads=len(re.findall(r"\b%s\b"%n, rest))
    onpage = n in bound_stepvars
    print("%-30s %-24s refs=%-4d writes=%-4d page=%s" % (n,t,reads,writes,"YES" if onpage else "**NO**"))
