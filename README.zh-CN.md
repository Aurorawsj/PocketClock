<div align="center">

# ⏱️ 云边小时钟 · PocketClock

**轻量极简 · 多端协同 · 高雅双主题桌面立钟、计时器与全屏光影套件（原生支持 Windows ~140 KB 单文件 / Android `.apk` / iOS & iPadOS `.ipa` / 离线 Web PWA）**

[English](README.md) · [简体中文](README.zh-CN.md)

[![Platform](https://img.shields.io/badge/支持平台-Windows%20%7C%20Android%20%7C%20iOS%20%7C%20iPadOS%20%7C%20PWA-0078D6?style=flat-square)](#)
[![Language](https://img.shields.io/badge/技术栈-C%23%20%7C%20Kotlin%20%7C%20SwiftUI%20%7C%20PWA-239120?style=flat-square)](#)
[![Size](https://img.shields.io/badge/Windows%20体积-~140%20KB-16A34A?style=flat-square)](#)
[![License](https://img.shields.io/badge/License-MIT-blue?style=flat-square)](LICENSE)

[**🌐 在线体验 / 添加至主屏幕 (PWA)**](https://aurorawsj.github.io/PocketClock/) · [**📦 前往 Releases 下载全端安装包**](https://github.com/Aurorawsj/PocketClock/releases)

<br/>

<img src="docs/images/hero-showcase.png" alt="PocketClock 桌面钟面展示" width="920"/>

</div>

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

## 🚀 全平台下载与安装指南

| 平台 | 安装包 / 入口 | 获取与使用说明 |
| :--- | :--- | :--- |
| **Windows 10 / 11** | `桌面小时钟.exe` / `PocketClock-Windows.exe`（约 140 KB） | 前往 [**Releases 页面**](https://github.com/Aurorawsj/PocketClock/releases) 下载后双击直接运行，零外部依赖。*`v10.1` 已屏蔽设置窗体顶栏双击意外最大化，彻底避免全屏缩放变形。* |
| **iPhone / iPad & Android（立即可用）** | **离线 Web PWA** | 使用 Safari / Chrome 打开 [**aurorawsj.github.io/PocketClock**](https://aurorawsj.github.io/PocketClock/) → 点击「分享 / 菜单」→「**添加到主屏幕**」，无需开发者证书或安装包即可全屏离线运行并支持防熄屏。 |
| **Android 原生端（`.apk`）** | `android/` Kotlin 工程 | 仓库已包含完整 `android/` 原生 Kotlin 工程（`WebView` + `PocketClockNative` 桥接），支持 Android Studio / Gradle 8.7 本地打包 `assembleRelease` 或接入云端 Actions 发布至 Releases。 |
| **iPhone / iPad 原生端（`.ipa`）** | `ios/` SwiftUI 工程 | 仓库已包含完整 `ios/` SwiftUI + XcodeGen 通用工程（适配 iPhone 与 iPad），支持 macOS 本地 `xcodegen generate` 编译真机运行或打包 `.ipa`。 |

---

## 🛠️ 从源码编译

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
