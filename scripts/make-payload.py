#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""把桥接运行载荷打成 payload.zip，供 VerseMFD-Bridge.csproj 以嵌入资源编进单文件 exe。

载荷内容（首次启动时 GUI 自解压到 %LOCALAPPDATA%\\VerseMFD\\BridgeEngine 并启动 node）：
  runtime/node.exe        Node.js 运行时（Windows x64，推荐 v20 / v22 / v24 LTS）
  bridge/**               桥接源码：index.js / mapping.js / keyinject.exe / package.json / proto/**
  bridge/node_modules/**  生产依赖（先在 bridge/ 执行 npm install --omit=dev）

用法：
  python scripts/make-payload.py
  python scripts/make-payload.py --node "C:\\Program Files\\nodejs\\node.exe"

可选环境变量 NODE_EXE 指定 node.exe 路径。
"""
import argparse
import os
import sys
import zipfile
from pathlib import Path

ROOT = Path(__file__).resolve().parent.parent


def main():
    ap = argparse.ArgumentParser(description="Build payload.zip (node.exe + bridge + node_modules)")
    ap.add_argument("--node", default=os.environ.get("NODE_EXE", str(ROOT / "runtime" / "node.exe")),
                    help="node.exe 路径（默认 runtime/node.exe，或环境变量 NODE_EXE）")
    ap.add_argument("--bridge", default=str(ROOT / "bridge"), help="桥接源码目录（默认 bridge/）")
    ap.add_argument("--out", default=str(ROOT / "payload.zip"), help="输出 zip（默认仓库根 payload.zip）")
    a = ap.parse_args()

    node = Path(a.node)
    bridge = Path(a.bridge)
    out = Path(a.out)

    if not node.is_file():
        sys.exit("[payload] 找不到 node.exe: %s\n"
                 "  下载 Node.js Windows x64 后把 node.exe 放到 runtime/node.exe，或用 --node 指定。" % node)
    if not (bridge / "index.js").is_file():
        sys.exit("[payload] 桥接源码不在: %s" % bridge)
    nm = bridge / "node_modules"
    if not nm.is_dir():
        sys.exit("[payload] 缺少 %s\n  请先在 bridge/ 目录执行：npm install --omit=dev" % nm)

    count = 0
    with zipfile.ZipFile(out, "w", zipfile.ZIP_DEFLATED, compresslevel=9) as z:
        z.write(node, "runtime/node.exe")
        count += 1
        # 只打包运行所需源码（跳过 node_modules / *.bak 等）
        for name in ("index.js", "mapping.js", "package.json", "bridge-config.json", "keyinject.exe"):
            p = bridge / name
            if p.is_file():
                z.write(p, "bridge/" + name)
                count += 1
        proto = bridge / "proto"
        if proto.is_dir():
            for p in sorted(proto.rglob("*")):
                if p.is_file():
                    z.write(p, "bridge/proto/" + p.relative_to(proto).as_posix())
                    count += 1
        for p in sorted(nm.rglob("*")):
            if p.is_file():
                z.write(p, "bridge/node_modules/" + p.relative_to(nm).as_posix())
                count += 1

    print("[payload] %s  %.1f MB  %d files" % (out, out.stat().st_size / 1048576.0, count))
    print("[payload] node: %s" % node)


if __name__ == "__main__":
    main()
