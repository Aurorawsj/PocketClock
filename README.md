<div align="center">

# ⏱️ 云边小时钟 · PocketClock

**A minimalist desktop & mobile timepiece, stopwatch, countdown timer & ambient light suite — native apps for Windows (~140 KB single-file C#), Android (`.apk`), iOS / iPadOS (`.ipa`), and Offline Web PWA.**

[English](README.md) · [简体中文](README.zh-CN.md)

[![Version](https://img.shields.io/badge/Version-V1.2-0078D6?style=flat-square)](#)
[![Platform](https://img.shields.io/badge/Platforms-Windows%20%7C%20Android%20%7C%20iOS%20%7C%20iPadOS%20%7C%20PWA-0078D6?style=flat-square)](#)
[![Language](https://img.shields.io/badge/Stack-C%23%20%7C%20Kotlin%20%7C%20SwiftUI%20%7C%20PWA-239120?style=flat-square)](#)
[![Size](https://img.shields.io/badge/Windows%20Binary-~140%20KB-16A34A?style=flat-square)](#)
[![License](https://img.shields.io/badge/License-MIT-blue?style=flat-square)](LICENSE)

[**🌐 Launch Live Web / PWA**](https://aurorawsj.github.io/PocketClock/) · [**📦 Download All Platforms (Releases)**](https://github.com/Aurorawsj/PocketClock/releases)

<br/>

<img src="docs/images/hero-showcase.png" alt="PocketClock Hero Showcase" width="920"/>

</div>

---

## 📦 Download & Install (Choose by Device)

| Your Device | Direct Download / Entry | How to Install & Use |
| :--- | :--- | :--- |
| **💻 Windows PC**<br/>*(Win10 / Win11)* | [**Download `PocketClock-Windows.exe`**](https://github.com/Aurorawsj/PocketClock/releases/latest/download/PocketClock-Windows.exe)<br/><sub>~140 KB · Portable single binary</sub> | **Double-click to run directly** — no installer, no extra DLLs needed. *(Fixed accidental title-bar double-click maximize in settings dialogs.)* |
| **🤖 Android Phone / Tablet** | [**Download `PocketClock-Android.apk`**](https://github.com/Aurorawsj/PocketClock/releases/latest/download/PocketClock-Android.apk)<br/><sub>Signed native APK installer</sub> | Download and **tap to install** directly on your phone or tablet (allow "Install from unknown sources" if prompted).<br/>*Zero-install alternative*: Open the [**Live Web PWA**](https://aurorawsj.github.io/PocketClock/) in Chrome → **Add to Home Screen**. |
| **🍎 iPhone / iPad**<br/>*(iOS / iPadOS)* | **Option 1 (Easiest · No Signing)**:<br/>[**Open Live Safari PWA**](https://aurorawsj.github.io/PocketClock/)<br/><br/>**Option 2 (Native `.ipa`)**:<br/>[**Download `PocketClock-iOS-iPadOS.ipa`**](https://github.com/Aurorawsj/PocketClock/releases/latest/download/PocketClock-iOS-iPadOS.ipa) | **Option 1 (Recommended)**: Open in **Safari** → **Share** → **Add to Home Screen** — launches full-screen offline with screen wake-lock and no Apple certificate required.<br/>**Option 2 (Sideload `.ipa`)**: Unsigned native iOS/iPadOS package; install via **AltStore / Sideloadly / TrollStore**. |
| **🌐 All Releases** | [**Browse GitHub Releases**](https://github.com/Aurorawsj/PocketClock/releases) | View release notes and all platform assets. |

---

## ✨ Why PocketClock?

Most desktop clock utilities are either bloated Electron apps consuming hundreds of megabytes of RAM, or dated WinForms tools with jagged borders and clunky native dialogs.

**PocketClock** is engineered in **a single pure C# source file (`桌面小时钟.cs`)** using native Win32/DWM/GDI+ APIs:
- **🪶 Ultra-Lightweight**: Compiles directly with Windows built-in `.NET Framework 4.x csc.exe` into a standalone **~140 KB** executable — zero external DLLs, zero installer.
- **🎨 Crafted Dual-Theme UI**: Hand-drawn high-DPI controls with **Obsidian Graphite & Glacier Blue** (Dark) and **Pure Alabaster & Cool Slate** (Light) themes, plus Windows 11 native DWM rounded corners, drop shadows, and smooth 120Hz-paced fade-in/fade-out animations.
- **✨ 18 Full-Screen Ambient Effects**: Celebrate hourly chimes, alarms, or finished countdowns with click-through 50–60fps light effects across your entire screen without interrupting your workflow.

---

## 📸 Interface & Highlights

### 1. Customizable Desktop Dial & 8 Craft Surface Patterns
Choose between a **vector 7-segment LED display** or any installed system font (`Segoe UI`, `Consolas`, `Georgia`, custom fonts), pick from **10 neon/classic ink presets** (plus persistent custom color slots), fine-tune **Date & Time sizes and X/Y offsets**, switch between **Chinese / English** date & weekday formatting, enable optional **sub-millisecond microsecond ticks (`.ffff`)**, and layer **8 refined background textures** (*Solid, Satin Sheen, Polka Dots, Precision Grid, Carbon Twill, Brushed Metal, Geneva Stripes, Radial Glow*).

<div align="center">
<img src="docs/images/settings-dark-light.png" alt="Dark & Light Settings Panel" width="920"/>
</div>

---

### 2. Tile-Based Floating Control Center (Right-Click Menu)
Right-click anywhere on the desktop dial to summon a compact, tactile **Control Center**:
- **Mode Tiles**: One-click switch between *Clock*, *Stopwatch*, and *Countdown* (auto-launches with your saved default duration).
- **Contextual Action Pills**: Start/Pause, Record Lap, Reset, or quick-launch timers right from the floating card.
- **3 × 2 Quick Toggle Matrix**: *Always on Top*, *Lock Position & Size*, *Mouse Click-Through*, *Minimal Time-Only*, *Microsecond Ticks*, and *Fullscreen (`F11`)* — toggle multiple options continuously without dismissing the panel.

<div align="center">
<img src="docs/images/control-center.png" alt="Tile Control Center" width="660"/>
</div>

---

### 3. Precision Stopwatch with Laps & Smart Countdown
- **Stopwatch**: High-resolution `Stopwatch` timing with live sub-millisecond readout and a scrollable **Lap History** panel showing both split deltas and cumulative timestamps.
- **Countdown**: Visual stepper cards (`HH : MM : SS`), one-tap presets (`5m / 15m / 25m / 60m`), and a customizable **Default Right-Click Duration** button.
- **Alarms & NTP Sync**: Multi-alarm card manager with daily repeat toggles, plus automatic **NTP + HTTPS fallback** network time synchronization every 30 minutes.

<div align="center">
<img src="docs/images/stopwatch-countdown.png" alt="Stopwatch & Countdown" width="920"/>
</div>

---

### 4. Glassmorphic Notification Cards & 18 Full-Screen Effects
Pair **6 notification card animations** (*Quiet Rise, Glass Shimmer, Soft Glow Pulse, Orbital Rings, Water Ripples, Audio Bars*) with **18 click-through full-screen ambient effects**:

> *Edge Aura · Zen Ripples · Nordic Aurora · Meteor Shower · Silk Petals · Bokeh Fireflies · Lunar Halo · Cursor Stardust · Festival Fireworks · Neon Ribbons · Ink Wash · Snowfall · Nebula Pulse · Dandelion Seeds · Iridescent Bubbles · Prism Beams · Matrix Starlight · Luminous Butterflies*

<div align="center">
<img src="docs/images/effects-showcase.png" alt="Ambient Effects & Notification Card" width="920"/>
</div>

---

### 5. Cross-Platform Mobile & Tablet Adaptation (Android · iOS / iPadOS · Web PWA)
Take **PocketClock** onto your phone or tablet as a bedside / desk stand timepiece:
- **Responsive Phone & Tablet Layouts**: Automatically scales 7-segment LED digits and craft textures for portrait phones (`iPhone` / `Android`) and landscape tablets (`iPad` / `Android Tablet`).
- **Touch Control Center & Bottom-Sheet Settings**: Tap anywhere on the dial to summon the 3-mode tile control center, toggle Screen Always-On (native `FLAG_KEEP_SCREEN_ON` / `isIdleTimerDisabled` / Wake Lock), microseconds, themes, alarms, and all **18 full-screen ambient effects**.
- **Native Bridges + 100% Offline Bundle**: Both Android (Kotlin `WebView` + `PocketClockNative`) and iOS/iPadOS (SwiftUI `WKWebView` + `pocketClock` haptic/wakelock handler) package the complete UI offline inside the binary.

<div align="center">
<img src="docs/images/mobile-showcase.png" alt="PocketClock Mobile and Tablet Showcase" width="920"/>
</div>

---

---

<details>
<summary><h2>🛠️ For Developers: Build from Source (Windows / Android / iOS)</h2></summary>

### Windows (Zero External Dependencies)
Requires only Windows 10 / 11 (uses the built-in .NET Framework 4.x compiler):

```bat
git clone https://github.com/Aurorawsj/PocketClock.git
cd PocketClock
build.bat
```

Or compile manually in PowerShell / CMD:
```powershell
& "$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /nologo /target:winexe /optimize+ /utf8output /out:桌面小时钟.exe 桌面小时钟.cs /r:System.dll /r:System.Core.dll /r:System.Drawing.dll /r:System.Windows.Forms.dll /r:System.Xml.dll
```

### Android (`android/`)
Requires JDK 17 + Gradle 8.7 (or Android Studio):
```bash
gradle -p android assembleRelease
```

### iOS / iPadOS (`ios/`)
Requires macOS with Xcode & [XcodeGen](https://github.com/yonaskolb/XcodeGen):
```bash
cd ios
xcodegen generate
open PocketClock.xcodeproj
# Or CLI unsigned device build:
xcodebuild -project PocketClock.xcodeproj -scheme PocketClock -configuration Release -sdk iphoneos CODE_SIGNING_ALLOWED=NO build
```

</details>

---

## ⌨️ Quick Controls & Shortcuts

| Action | Gesture / Shortcut |
| :--- | :--- |
| **Open Settings** | Left-click the dial (or tray icon) |
| **Open Control Center** | Right-click anywhere on the dial |
| **Resize Dial Proportionally** | Drag any edge or corner of the dial |
| **Move Dial** | Drag the dial body (when unlocked) |
| **Recover from Click-Through** | Hover top-right corner `···` badge, or use tray menu |
| **Toggle Fullscreen** | `F11` (press `Esc` or `F11` to exit) |
| **Auto-Hide Settings** | Click anywhere outside the settings window (or `Esc`) |
| **Launch at Windows Startup** | Toggle `开机自动启动` in *Display* settings (`HKCU\...\Run`, no admin needed) |

---

## 📄 License

This project is licensed under the [MIT License](LICENSE).
