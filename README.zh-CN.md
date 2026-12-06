<div align="center">

# ⏱️ 云边小时钟 · PocketClock

**轻量极简 · 单文件零依赖 · 高雅双主题 Windows 桌面悬浮时钟、计时器与全屏光影套件**

[English](README.md) · [简体中文](README.zh-CN.md)

[![Version](https://img.shields.io/badge/版本-V1.2-0078D6?style=flat-square)](#)
[![Platform](https://img.shields.io/badge/支持平台-Windows%2010%2F11-0078D6?style=flat-square&logo=windows)](#)
[![Language](https://img.shields.io/badge/C%23-单文件源码-239120?style=flat-square&logo=csharp)](#)
[![Size](https://img.shields.io/badge/体积-~192%20KB-16A34A?style=flat-square)](#)
[![License](https://img.shields.io/badge/License-MIT-blue?style=flat-square)](LICENSE)

<br/>

<img src="docs/images/hero-showcase.png" alt="PocketClock 桌面钟面展示" width="920"/>

</div>

---

## 📦 下载与安装（Windows 电脑版）

- **一键下载安装包**：[**点击下载 `PocketClock-Windows-v1.2.exe`（V1.2 · 约 192 KB）**](https://github.com/Aurorawsj/PocketClock/releases/download/v1.2/PocketClock-Windows-v1.2.exe)（仓库根目录也已直接放入 [`PocketClock-Windows-v1.2.exe`](PocketClock-Windows-v1.2.exe)）
- **安装说明**：免安装绿色单文件，自带浅色极简品牌图标，下载后**直接双击即可运行**，无需任何额外运行库（支持 Windows 10 / 11，支持**隐藏驻留后台**、**可视化网格画廊选款**、12 款精选展示字体、16 款底纹质感与 28 款高雅全屏提醒动画）。
- **历史版本**：前往 [**Releases 发布页面**](https://github.com/Aurorawsj/PocketClock/releases) 查看更新记录。

---

## ✨ 核心特性

- **🪶 极致轻量、零外部依赖**：整个程序仅 **一个 C# 源码文件（`桌面小时钟.cs`）**，直接调用 Windows 系统自带 `csc.exe` 即可编译出带**浅色简约风品牌图标**的 **~192 KB** 独立 `.exe`，秒开运行、极低内存占用；支持**隐藏至系统托盘后台驻留**（可选「启动时驻留后台」），后台照常触发闹钟、倒计时与全屏提醒。
- **🖼️ 所见即所得·可视化画廊选择器**：告别纯文字下拉盲选！**时间字体（12 款精选）**、**日期字体（8 款精选）**、**底纹质感（16 款）** 与 **全屏光影特效（28 款）** 全部支持点开弹出网格缩略图画廊，一屏尽览真实效果图，选中即刻实时预览对比。
- **🎨 清冷高级双主题 UI**：全套高 DPI 抗锯齿自绘控件，提供 **深空石墨 & 冰川冷蓝（深色）** 与 **极简瓷白 & 冷感石墨（浅色）** 双主题（支持跟随系统自动切换），接入 Win11 原生 DWM 圆角与柔和阴影，设置窗口支持 120Hz 级丝滑弹出/收起与点击外部自动收起。
- **🕰️ 工艺级表盘自定义**：
  - **精选展示字体与荧光色**：内置矢量七段数码管 + **12 款精选展示型时间字体**（Bahnschrift、Segoe UI Light、Century Gothic、Consolas、Cascadia Mono、Candara、Georgia、Palatino 等）与 **8 款精选日期字体**（并支持任意系统字体）；提供 10 款荧光高辨识提醒色与自定义色盘持久化。
  - **日期与微秒**：支持 **中文 / 英文（月份+星期同步）**，支持日期与时间**独立字体、独立字号、上下左右偏移微调**与**独立加粗**；支持开启小数点后 4 位微秒级跳动（`.ffff`）。
  - **16 款工艺底纹**：`纯色`、`丝缎光泽`、`波点阵列`、`精工网格`、`碳纤斜纹`、`拉丝金属`、`日内瓦波纹`、`径向光晕`、`巴黎钉纹`、`太阳放射纹`、`蜂巢晶格`、`磨砂微粒`、`鱼鳞珍珠纹`、`几何人字纹`、`极光玻璃渐变`、`黑胶同心纹`。
- **🎛️ 方块化图形悬浮控制中心**：右键点击钟面即可呼出，集成三联模式切换大方块、动态微操药丸条、`3×2` 快捷开关矩阵及底部三联操作（设置 / 后台 / 退出），支持连续点选不自动关闭。
- **⏱️ 专业计时、闹钟与网络校时**：
  - **正计时**：大表盘微秒跳动 + 分段「时间节点」记录与增量统计。
  - **倒计时**：支持自定义 **右键默认倒计时时长** 与一键预设。
  - **多闹钟管理**：独立卡片列表，支持每日重复与一键启停。
  - **高精度校时**：内置 NTP（阿里云 / Windows / Cloudflare）+ HTTPS 兜底，启动校准并每 30 分钟后台静默同步。
- **✨ 28 款高雅全屏光影 + 6 款玻璃提示卡**：清冷雅致、明晰不刺眼，播放时鼠标完全穿透，绝不打断你的工作。

---

## 📸 界面与效果一览

### 1. 深浅双主题设置中心
<div align="center">
<img src="docs/images/settings-dark-light.png" alt="深色与浅色设置主界面" width="920"/>
</div>

### 2. 方块化图形悬浮控制中心（右键钟面呼出）
<div align="center">
<img src="docs/images/control-center.png" alt="深浅双主题方块化控制中心" width="660"/>
</div>

### 3. 正计时时间节点 & 倒计时默认时长
<div align="center">
<img src="docs/images/stopwatch-countdown.png" alt="正计时节点与倒计时设置" width="920"/>
</div>

### 4. 28 款高雅全屏光影特效 × 6 款玻璃质感提示卡（可视化画廊即点即看）
> 原有经典 18 款（优化清冷光泽与明晰度）：**流光边框 · 静谧涟漪 · 北欧极光幕 · 鎏金流星 · 微风花瓣 · 散景萤火 · 天体月晕 · 光尘随行 · 盛典烟花 · 霓虹丝带 · 水墨晕染 · 初雪纷飞 · 星云脉冲 · 蒲公英絮 · 浮光气泡 · 棱镜光束 · 矩阵星雨 · 蝶影翩跹**
>
> V1.2 新增 10 款高雅光影：**环屏呼吸光 · 落金纸屑 · 光脉律动 · 钟摆光影 · 四角流辉 · 琴键微光 · 暖阳浮尘 · 几何光轮 · 晨光掠影 · 星芒聚散**

<div align="center">
<img src="docs/images/effects-showcase.png" alt="全屏光影与玻璃提示卡" width="920"/>
</div>

---

<details>
<summary><h2>🛠️ 从源码编译（Windows 零依赖一键编译）</h2></summary>

无需安装 Visual Studio 或 .NET SDK，Windows 10 / 11 开箱即编：

```bat
git clone https://github.com/Aurorawsj/PocketClock.git
cd PocketClock
build.bat
```

</details>

---

## ⌨️ 快捷操作指南

| 操作 | 方式 / 快捷键 |
| :--- | :--- |
| **打开设置面板** | 左键单击钟面 / 单击系统托盘图标 |
| **呼出方块控制中心** | 右键单击钟面任意位置 |
| **自由缩放大小** | 拖动钟面四边或四角 |
| **鼠标穿透时打开设置** | 将鼠标移至钟面右上角点击 `···` 浮标 |
| **全屏时钟** | `F11`（按 `Esc` 或 `F11` 退出） |
| **自动收起设置** | 点击设置窗口外部任意区域或按 `Esc` |
| **开机自动启动** | 在「显示」页底部开启 `开机自动启动`（写入当前用户注册表，无需管理员权限） |

---

## 📄 开源协议

基于 [MIT License](LICENSE) 开源。
