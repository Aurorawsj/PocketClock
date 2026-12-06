<div align="center">

# ⏱️ 云边小时钟 · PocketClock

**A zero-dependency, ~192 KB single-file C# desktop clock, stopwatch, countdown timer & ambient desktop effects suite for Windows.**

[English](README.md) · [简体中文](README.zh-CN.md)

[![Version](https://img.shields.io/badge/Version-V1.2-0078D6?style=flat-square)](#)
[![Platform](https://img.shields.io/badge/Platform-Windows%2010%2F11-0078D6?style=flat-square&logo=windows)](#)
[![Language](https://img.shields.io/badge/C%23-Single%20File-239120?style=flat-square&logo=csharp)](#)
[![Size](https://img.shields.io/badge/Binary-~192%20KB-16A34A?style=flat-square)](#)
[![License](https://img.shields.io/badge/License-MIT-blue?style=flat-square)](LICENSE)

<br/>

<img src="docs/images/hero-showcase.png" alt="PocketClock Hero Showcase" width="920"/>

</div>

---

## 📦 Download & Install (Windows PC)

- **Direct Download**: [**Download `PocketClock-Windows-v1.2.exe` (V1.2 · ~192 KB)**](https://github.com/Aurorawsj/PocketClock/releases/download/v1.2/PocketClock-Windows-v1.2.exe) (also available directly in the [repository root](PocketClock-Windows-v1.2.exe))
- **Usage**: Standalone portable binary with light minimalist brand icon — **double-click to run directly** on Windows 10 / 11 with zero external DLLs or installer. *(V1.2 adds visual grid galleries for fonts, textures & effects, curated display typefaces, background tray residence, 16 surface textures, and 28 refined full-screen animations.)*
- **All Releases**: Visit the [**Releases**](https://github.com/Aurorawsj/PocketClock/releases) page for version history.

---

## ✨ Why PocketClock?

Most desktop clock utilities are either bloated Electron apps consuming hundreds of megabytes of RAM, or dated WinForms tools with jagged borders and clunky native dialogs.

**PocketClock** is engineered in **a single pure C# source file (`桌面小时钟.cs`)** using native Win32/DWM/GDI+ APIs:
- **🪶 Ultra-Lightweight & Background Residence**: Compiles directly with Windows built-in `.NET Framework 4.x csc.exe` into a standalone **~192 KB** executable with a light minimalist brand icon — zero external DLLs, zero installer. Can hide cleanly to the system tray (optional *Launch in Background*) while alarms, countdowns, and full-screen effects continue running on schedule.
- **🖼️ Visual Grid Galleries (WYSIWYG)**: Pick from live rendered thumbnail galleries for **12 curated time fonts** (with automatic date-font pairing), **16 craft surface textures**, and **28 full-screen effects** with one-click live preview instead of blind scrolling.
- **🎨 Crafted Dual-Theme UI**: Hand-drawn high-DPI controls with **Obsidian Graphite & Glacier Blue** (Dark) and **Pure Alabaster & Cool Slate** (Light) themes, plus Windows 11 native DWM rounded corners, drop shadows, and smooth 120Hz-paced fade-in/fade-out animations.
- **✨ 28 Refined Full-Screen Effects**: Celebrate hourly chimes, alarms, or finished countdowns with tasteful, click-through 50–60fps light effects across your entire screen without interrupting your workflow.

---

## 📸 Interface & Highlights

### 1. Customizable Desktop Dial, Curated Display Fonts & 16 Surface Patterns
Choose via visual thumbnail galleries between a **vector 7-segment LED display**, **12 curated display fonts** (*Bahnschrift, Segoe UI Light, Century Gothic, Consolas, Cascadia Mono, Candara, Georgia, Palatino*, etc.), or any system font — date typography adapts automatically to match your chosen numeral style. Pair **10 neon/classic ink presets** (plus persistent custom color slots), fine-tune **Date & Time sizes and X/Y offsets**, switch between **Chinese / English** date & weekday formatting, enable optional **sub-millisecond microsecond ticks (`.ffff`)**, and layer **16 refined background textures** (*Solid, Satin Sheen, Polka Dots, Precision Grid, Carbon Twill, Brushed Metal, Geneva Stripes, Radial Glow, Clous de Paris, Sunburst, Honeycomb, Frosted Grain, Perlage, Herringbone Chevron, Aurora Glass, Concentric Vinyl*).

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

### 4. Glassmorphic Notification Cards & 28 Refined Full-Screen Effects
Pair **6 notification card animations** (*Quiet Rise, Glass Shimmer, Soft Glow Pulse, Orbital Rings, Water Ripples, Audio Bars*) with **28 tasteful, click-through full-screen ambient effects** (browseable via the 5×6 live thumbnail gallery with instant click-to-preview):

> *Refined Classics*: Edge Aura · Zen Ripples · Nordic Aurora · Meteor Shower · Silk Petals · Bokeh Fireflies · Lunar Halo · Cursor Stardust · Festival Fireworks · Neon Ribbons · Ink Wash · Snowfall · Nebula Pulse · Dandelion Seeds · Iridescent Bubbles · Prism Beams · Matrix Starlight · Luminous Butterflies
>
> *Added Elegant Effects in V1.2*: Perimeter Breathing Glow · Champagne Foil · Horizon Pulse · Pendulum Sweep · Corner Architecture Bloom · Piano Bar Glow · Sunlit Dust Motes · Astrolabe Rings · Dawn Curtain · Starlight Drift

<div align="center">
<img src="docs/images/effects-showcase.png" alt="Ambient Effects & Notification Card" width="920"/>
</div>

---

<details>
<summary><h2>🛠️ Build from Source (Zero External Dependencies)</h2></summary>

Requires only Windows 10 / 11 (uses the built-in .NET Framework 4.x compiler):

```bat
git clone https://github.com/Aurorawsj/PocketClock.git
cd PocketClock
build.bat
```

Or compile manually in PowerShell / CMD:
```powershell
& "$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /nologo /target:winexe /optimize+ /utf8output /win32icon:pocketclock.ico /out:桌面小时钟.exe 桌面小时钟.cs /r:System.dll /r:System.Core.dll /r:System.Drawing.dll /r:System.Windows.Forms.dll /r:System.Xml.dll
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
