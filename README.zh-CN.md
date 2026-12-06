<div align="center">

# ⏱️ 云边小时钟 · PocketClock

**轻量极简 · 多端协同 · 高雅双主题桌面立钟、计时器与全屏光影套件（原生支持 Windows ~140 KB 单文件 / Android `.apk` / iOS & iPadOS `.ipa` / 离线 Web PWA）**

[English](README.md) · [简体中文](README.zh-CN.md)

[![Version](https://img.shields.io/badge/版本-V1.2-0078D6?style=flat-square)](#)
[![Platform](https://img.shields.io/badge/支持平台-Windows%20%7C%20Android%20%7C%20iOS%20%7C%20iPadOS%20%7C%20PWA-0078D6?style=flat-square)](#)
[![Language](https://img.shields.io/badge/技术栈-C%23%20%7C%20Kotlin%20%7C%20SwiftUI%20%7C%20PWA-239120?style=flat-square)](#)
[![Size](https://img.shields.io/badge/Windows%20体积-~140%20KB-16A34A?style=flat-square)](#)
[![License](https://img.shields.io/badge/License-MIT-blue?style=flat-square)](LICENSE)

[**🌐 在线体验 / 添加至主屏幕 (PWA)**](https://aurorawsj.github.io/PocketClock/) · [**📦 前往 Releases 下载全端安装包**](https://github.com/Aurorawsj/PocketClock/releases)

<br/>

<img src="docs/images/hero-showcase.png" alt="PocketClock 桌面钟面展示" width="920"/>

</div>

---

## 📦 下载与安装（请根据设备直接选择）

> **小白也能一眼看懂**：直接点击下方对应设备的一键下载链接即可获取安装包；若使用苹果手机/平板，最省心的方式是直接在 Safari 添加到主屏幕，完全无需电脑或签名。

| 您的设备 | 安装包 / 入口（点击直链下载） | 怎么安装与使用 |
| :--- | :--- | :--- |
| **💻 Windows 电脑**<br/>*(Win10 / Win11)* | [**下载 `PocketClock-Windows.exe`**](https://github.com/Aurorawsj/PocketClock/releases/latest/download/PocketClock-Windows.exe)<br/><sub>约 140 KB · 免安装绿色版</sub> | 下载后**直接双击打开**即可使用（无需安装任何运行库；已修复设置窗体顶栏双击意外全屏的问题）。 |
| **🤖 安卓手机 / 平板**<br/>*(Android)* | [**下载 `PocketClock-Android.apk`**](https://github.com/Aurorawsj/PocketClock/releases/latest/download/PocketClock-Android.apk)<br/><sub>原生独立安装包（或下方网页版）</sub> | 下载后在手机上**点击安装**（若系统提示「允许安装未知来源应用」，允许即可）。<br/>*免安装替代方案*：手机浏览器打开 [**在线网页版**](https://aurorawsj.github.io/PocketClock/) → 菜单 →「添加到主屏幕」。 |
| **🍎 苹果手机 / 平板**<br/>*(iPhone / iPad)* | **方式 1（强烈推荐·免签名免电脑）**：<br/>[**用 Safari 打开在线版 (PWA)**](https://aurorawsj.github.io/PocketClock/)<br/><br/>**方式 2（原生包）**：<br/>[**下载 `PocketClock-iOS-iPadOS.ipa`**](https://github.com/Aurorawsj/PocketClock/releases/latest/download/PocketClock-iOS-iPadOS.ipa) | **方式 1（3 秒完成）**：用系统自带 **Safari 浏览器**打开链接 → 点底部「分享 ↑」→「**添加到主屏幕**」，桌面即生成独立图标，全屏、常亮且**断网离线也能用**。<br/>**方式 2（自签安装）**：由于苹果系统安全限制，未签名的 `.ipa` 需通过电脑上的 **AltStore / Sideloadly / 爱思助手** 或设备上的 **巨魔商店（TrollStore）** 安装。 |
| **🌐 全部安装包历史版本** | [**查看 Releases 发布列表**](https://github.com/Aurorawsj/PocketClock/releases) | 查看所有版本更新日志与全部历史构建包。 |

---

## ✨ 核心特性

- **🪶 极致轻量、零外部依赖**：整个程序仅 **一个 C# 源码文件（`桌面小时钟.cs`）**，直接调用 Windows 系统自带 `csc.exe` 即可编译出 **~140 KB** 独立 `.exe`，秒开运行、极低内存占用。
- **🎨 清冷高级双主题 UI**：全套高 DPI 抗锯齿自绘控件，提供 **深空石墨 & 冰川冷蓝（深色）** 与 **极简瓷白 & 冷感石墨（浅色）** 双主题（支持跟随系统自动切换），接入 Win11 原生 DWM 圆角与柔和阴影，设置窗口支持 120Hz 级丝滑弹出/收起与点击外部自动收起。
- **🕰️ 工艺级表盘自定义**：
  - **字形与荧光色**：内置矢量七段数码管与系统字体切换，提供 10 款荧光高辨识提醒色与自定义色盘持久化。
  - **日期与微秒**：支持 **中文 / 英文（月份+星期同步）**，支持日期与时间**独立字体、独立字号、上下左右偏移微调**与**独立加粗**；支持开启小数点后 4 位微秒级跳动（`.ffff`）。
  - **8 款工艺底纹**：`纯色`、`丝缎光泽`、`波点阵列`、`精工网格`、`碳纤斜纹`、`拉丝金属`、`日内瓦波纹`、`径向光晕`。
- **🎛️ 方块化图形悬浮控制中心**：右键点击钟面即可呼出，集成三联模式切换大方块、动态微操药丸条与 `3×2` 快捷开关矩阵（置顶、固定、穿透、极简、微秒、全屏），支持连续点选不自动关闭。
- **⏱️ 专业计时、闹钟与网络校时**：
  - **正计时**：大表盘微秒跳动 + 分段「时间节点」记录与增量统计。
  - **倒计时**：支持自定义 **右键默认倒计时时长** 与一键预设。
  - **多闹钟管理**：独立卡片列表，支持每日重复与一键启停。
  - **高精度校时**：内置 NTP（阿里云 / Windows / Cloudflare）+ HTTPS 兜底，启动校准并每 30 分钟后台静默同步。
- **✨ 18 款全屏轻量化光影 + 6 款玻璃提示卡**：播放时鼠标完全穿透，绝不打断你的工作。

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

### 4. 18 款全屏光影特效 × 6 款玻璃质感提示卡
> 内置：**流光边框 · 静谧涟漪 · 北欧极光幕 · 鎏金流星 · 微风花瓣 · 散景萤火 · 天体月晕 · 光尘随行 · 盛典烟花 · 霓虹丝带 · 水墨晕染 · 初雪纷飞 · 星云脉冲 · 蒲公英絮 · 浮光气泡 · 棱镜光束 · 矩阵星雨 · 蝶影翩跹**

<div align="center">
<img src="docs/images/effects-showcase.png" alt="全屏光影与玻璃提示卡" width="920"/>
</div>

---

### 5. 跨端手机与平板适配（Android · iOS / iPadOS · 离线 Web PWA）
将 **云边小时钟** 带到手机与平板桌面立钟 / 床头钟场景：
- **竖屏手机 & 横屏平板自适应**：自动适配 iPhone、Android 手机竖屏，以及 iPad、Android 平板横屏宽幅表盘与七段数码管缩放。
- **触控方块控制中心 & 抽屉设置页**：轻触屏幕任意位置即可呼出三联模式与快捷开关方块中心；支持原生防熄屏（`FLAG_KEEP_SCREEN_ON` / `isIdleTimerDisabled` / Wake Lock）、微秒跳动、闹钟管理与全部 **18 款全屏光影特效**。
- **纯本地离线运行**：Android（Kotlin 原生 `WebView` + `PocketClockNative`）与 iOS / iPadOS（SwiftUI `WKWebView` + `pocketClock` 触觉反馈/常亮桥接）均完整内置离线前端包，断网秒开。

<div align="center">
<img src="docs/images/mobile-showcase.png" alt="PocketClock 手机与平板全端适配展示" width="920"/>
</div>

---

---

<details>
<summary><h2>🛠️ 开发者专区：从源码自行编译（Windows / Android / iOS）</h2></summary>

### Windows 端一键编译（零外部依赖）
无需安装 Visual Studio 或 .NET SDK，Windows 10 / 11 开箱即编：

```bat
git clone https://github.com/Aurorawsj/PocketClock.git
cd PocketClock
build.bat
```

### Android 端编译（`android/`）
需要 JDK 17 与 Gradle 8.7（或直接使用 Android Studio 打开 `android/` 目录）：
```bash
gradle -p android assembleRelease
```

### iOS / iPadOS 端编译（`ios/`）
需要 macOS、Xcode 与 [XcodeGen](https://github.com/yonaskolb/XcodeGen)：
```bash
cd ios
xcodegen generate
open PocketClock.xcodeproj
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
