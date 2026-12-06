using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Drawing.Text;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Media;
using System.Net;
using System.Net.Sockets;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Serialization;

[assembly: AssemblyTitle("云边小时钟 · PocketClock")]
[assembly: AssemblyProduct("云边小时钟 · PocketClock")]
[assembly: AssemblyVersion("1.2.0.0")]
[assembly: AssemblyFileVersion("1.2.0.0")]

// ============================================================================
// 1. 数据模型（100% 兼容旧版 settings-v4.xml）
// ============================================================================
public class AlarmEntry {
    public bool Enabled = true, Daily;
    public DateTime Next;
    public string Message = "该休息一下了";
}

public class Preferences {
    public int InterfaceTheme;
    public bool BoldDigits;
    public int AlarmScreenEffect = 1, HourScreenEffect = 1;
    public List<AlarmEntry> Alarms = new List<AlarmEntry>();
    public bool Migrated, Locked, Pass, Hourly = true;
    public int Pattern, BackgroundPercent = 100, AlarmMotion = 1, HourMotion = 2;
    public string Foreground, Background, Typeface = "Segoe UI";
    public int Weight, WidthDip;
    public bool Minimal = true;
    public bool Digital = true, Compact, TwelveHour;
    public int Weekday = 1;
    public int Theme, SizeIndex = 1, X = int.MinValue, Y;
    public bool Seconds = true, Date = true, Pin = true, Sound = true;
    public bool Alarm, Daily;
    public DateTime NextAlarm;
    public string Message = "该休息一下了";
    public int Duration = 300;
    public int[] CustomColors;
    public bool Microseconds;
    public string DateTypeface = "Segoe UI";
    public int DateWeight;
    public int DateFontScale = 100;
    public int TimeFontScale = 100;
    public bool BoldDate;
    public int DatePosition;
    public int DateAlign = 1;
    public int DateOffsetX;
    public int DateOffsetY;
    public int DefaultDuration = 1500;
    public bool StartInBackground;
}

// ============================================================================
// 2. 清冷极简高雅视觉系统（深空石墨冰川蓝 / 极简瓷白冷石墨）
// ============================================================================
static class AtelierTheme {
    public static bool IsLight;
    public static Color WindowBg;
    public static Color RailBg;
    public static Color CardBg;
    public static Color CardBorder;
    public static Color ControlBg;
    public static Color ControlHover;
    public static Color ControlBorder;
    public static Color Ink;
    public static Color Muted;
    public static Color Subtle;
    public static Color Accent;
    public static Color AccentHover;
    public static Color AccentInk;
    public static Color PrimaryBg;
    public static Color PrimaryHover;
    public static Color PrimaryInk;
    public static Color AccentSoftBg;
    public static Color AccentSoftBorder;
    public static Color Danger;
    public static Color DangerSoft;
    public static Color Success;

    public static void Apply(int mode) {
        IsLight = mode == 1;
        if (mode == 0) {
            try {
                using (var key = Microsoft.Win32.Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Themes\Personalize"))
                    IsLight = key != null && Convert.ToInt32(key.GetValue("AppsUseLightTheme", 1)) != 0;
            } catch (System.Security.SecurityException) { IsLight = false; }
        }
        if (IsLight) {
            // 极简瓷白与冷感石墨 · Pure Alabaster & Cool Slate
            WindowBg = Color.FromArgb(247, 248, 250);
            RailBg = Color.FromArgb(240, 242, 245);
            CardBg = Color.FromArgb(255, 255, 255);
            CardBorder = Color.FromArgb(229, 232, 238);
            ControlBg = Color.FromArgb(243, 245, 248);
            ControlHover = Color.FromArgb(234, 237, 242);
            ControlBorder = Color.FromArgb(218, 223, 232);
            Ink = Color.FromArgb(17, 19, 24);
            Muted = Color.FromArgb(102, 109, 122);
            Subtle = Color.FromArgb(154, 162, 176);
            Accent = Color.FromArgb(37, 99, 235);
            AccentHover = Color.FromArgb(29, 78, 216);
            AccentInk = Color.FromArgb(255, 255, 255);
            PrimaryBg = Color.FromArgb(20, 23, 31);
            PrimaryHover = Color.FromArgb(38, 43, 56);
            PrimaryInk = Color.FromArgb(255, 255, 255);
            AccentSoftBg = Color.FromArgb(239, 246, 255);
            AccentSoftBorder = Color.FromArgb(191, 219, 254);
            Danger = Color.FromArgb(220, 68, 68);
            DangerSoft = Color.FromArgb(254, 242, 242);
            Success = Color.FromArgb(22, 163, 74);
        } else {
            // 深空石墨与冰川冷蓝 · Deep Graphite & Glacier Blue
            WindowBg = Color.FromArgb(17, 19, 24);
            RailBg = Color.FromArgb(12, 14, 18);
            CardBg = Color.FromArgb(23, 26, 33);
            CardBorder = Color.FromArgb(37, 42, 53);
            ControlBg = Color.FromArgb(30, 34, 43);
            ControlHover = Color.FromArgb(39, 44, 56);
            ControlBorder = Color.FromArgb(50, 56, 70);
            Ink = Color.FromArgb(243, 245, 249);
            Muted = Color.FromArgb(142, 150, 165);
            Subtle = Color.FromArgb(94, 102, 117);
            Accent = Color.FromArgb(96, 165, 250);
            AccentHover = Color.FromArgb(125, 184, 252);
            AccentInk = Color.FromArgb(12, 14, 18);
            PrimaryBg = Color.FromArgb(243, 245, 249);
            PrimaryHover = Color.FromArgb(226, 232, 240);
            PrimaryInk = Color.FromArgb(15, 17, 22);
            AccentSoftBg = Color.FromArgb(26, 35, 51);
            AccentSoftBorder = Color.FromArgb(49, 68, 99);
            Danger = Color.FromArgb(248, 113, 113);
            DangerSoft = Color.FromArgb(48, 26, 30);
            Success = Color.FromArgb(74, 222, 128);
        }
    }
}

static class DwmHelper {
    [DllImport("dwmapi.dll")]
    static extern int DwmSetWindowAttribute(IntPtr hwnd, int attr, ref int attrValue, int attrSize);

    public static bool TryStyleWindow(IntPtr hwnd, bool isLight, Color borderColor) {
        try {
            int dark = isLight ? 0 : 1;
            DwmSetWindowAttribute(hwnd, 20, ref dark, sizeof(int));
            int corner = 2; // DWMWCP_ROUND
            int hr = DwmSetWindowAttribute(hwnd, 33, ref corner, sizeof(int));
            int colorRef = borderColor.R | (borderColor.G << 8) | (borderColor.B << 16);
            DwmSetWindowAttribute(hwnd, 34, ref colorRef, sizeof(int));
            return hr == 0;
        } catch {
            return false;
        }
    }
}

static class UiDraw {
    public static GraphicsPath RoundedRect(RectangleF r, float radius) {
        var path = new GraphicsPath();
        if (radius <= 0.5f) { path.AddRectangle(r); return path; }
        float d = Math.Min(radius * 2f, Math.Min(r.Width, r.Height));
        if (d <= 0.5f) { path.AddRectangle(r); return path; }
        path.AddArc(r.Left, r.Top, d, d, 180, 90);
        path.AddArc(r.Right - d, r.Top, d, d, 270, 90);
        path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
        path.AddArc(r.Left, r.Bottom - d, d, d, 90, 90);
        path.CloseFigure();
        return path;
    }

    public static void FillRoundRect(Graphics g, Brush brush, RectangleF r, float radius) {
        using (var path = RoundedRect(r, radius)) g.FillPath(brush, path);
    }

    public static void DrawRoundRect(Graphics g, Pen pen, RectangleF r, float radius) {
        using (var path = RoundedRect(r, radius)) g.DrawPath(pen, path);
    }

    public static Color Blend(Color a, Color b, float t) {
        t = Math.Max(0f, Math.Min(1f, t));
        return Color.FromArgb(
            (int)(a.A + (b.A - a.A) * t),
            (int)(a.R + (b.R - a.R) * t),
            (int)(a.G + (b.G - a.G) * t),
            (int)(a.B + (b.B - a.B) * t));
    }

    public static void DrawIcon(Graphics g, string kind, RectangleF box, Color color, float stroke) {
        using (var pen = new Pen(color, stroke) { StartCap = LineCap.Round, EndCap = LineCap.Round, LineJoin = LineJoin.Round })
        using (var brush = new SolidBrush(color)) {
            float cx = box.Left + box.Width / 2f, cy = box.Top + box.Height / 2f;
            float r = Math.Min(box.Width, box.Height) * 0.44f;
            if (kind == "clock" || kind == "display") {
                g.DrawEllipse(pen, cx - r, cy - r, r * 2f, r * 2f);
                g.DrawLine(pen, cx, cy, cx, cy - r * 0.52f);
                g.DrawLine(pen, cx, cy, cx + r * 0.38f, cy + r * 0.22f);
            } else if (kind == "stopwatch") {
                g.DrawEllipse(pen, cx - r * 0.88f, cy - r * 0.72f, r * 1.76f, r * 1.76f);
                g.DrawLine(pen, cx - r * 0.32f, cy - r * 1.05f, cx + r * 0.32f, cy - r * 1.05f);
                g.DrawLine(pen, cx, cy - r * 1.05f, cx, cy - r * 0.74f);
                g.DrawLine(pen, cx, cy + r * 0.16f, cx + r * 0.38f, cy - r * 0.22f);
            } else if (kind == "timer") {
                g.DrawLine(pen, cx - r * 0.65f, cy - r * 0.9f, cx + r * 0.65f, cy - r * 0.9f);
                g.DrawLine(pen, cx - r * 0.65f, cy + r * 0.9f, cx + r * 0.65f, cy + r * 0.9f);
                g.DrawLine(pen, cx - r * 0.52f, cy - r * 0.9f, cx + r * 0.52f, cy + r * 0.9f);
                g.DrawLine(pen, cx + r * 0.52f, cy - r * 0.9f, cx - r * 0.52f, cy + r * 0.9f);
            } else if (kind == "alarm") {
                g.DrawArc(pen, cx - r * 0.72f, cy - r * 0.78f, r * 1.44f, r * 1.44f, 180, 180);
                g.DrawLine(pen, cx - r * 0.72f, cy - r * 0.06f, cx - r * 0.85f, cy + r * 0.56f);
                g.DrawLine(pen, cx + r * 0.72f, cy - r * 0.06f, cx + r * 0.85f, cy + r * 0.56f);
                g.DrawLine(pen, cx - r * 0.92f, cy + r * 0.56f, cx + r * 0.92f, cy + r * 0.56f);
                g.DrawArc(pen, cx - r * 0.26f, cy + r * 0.42f, r * 0.52f, r * 0.45f, 0, 180);
            } else if (kind == "sparkle") {
                var pts = new PointF[] {
                    new PointF(cx, cy - r), new PointF(cx + r * 0.24f, cy - r * 0.24f),
                    new PointF(cx + r, cy), new PointF(cx + r * 0.24f, cy + r * 0.24f),
                    new PointF(cx, cy + r), new PointF(cx - r * 0.24f, cy + r * 0.24f),
                    new PointF(cx - r, cy), new PointF(cx - r * 0.24f, cy - r * 0.24f)
                };
                g.DrawPolygon(pen, pts);
            } else if (kind == "sync") {
                g.DrawArc(pen, cx - r * 0.86f, cy - r * 0.86f, r * 1.72f, r * 1.72f, -35, 165);
                g.DrawArc(pen, cx - r * 0.86f, cy - r * 0.86f, r * 1.72f, r * 1.72f, 145, 165);
                g.FillEllipse(brush, cx - stroke, cy - stroke, stroke * 2f, stroke * 2f);
            } else if (kind == "close") {
                float d = r * 0.62f;
                g.DrawLine(pen, cx - d, cy - d, cx + d, cy + d);
                g.DrawLine(pen, cx + d, cy - d, cx - d, cy + d);
            } else if (kind == "plus") {
                float d = r * 0.72f;
                g.DrawLine(pen, cx - d, cy, cx + d, cy);
                g.DrawLine(pen, cx, cy - d, cx, cy + d);
            } else if (kind == "flag") {
                g.DrawLine(pen, cx - r * 0.55f, cy - r * 0.85f, cx - r * 0.55f, cy + r * 0.85f);
                var pts = new PointF[] {
                    new PointF(cx - r * 0.55f, cy - r * 0.8f),
                    new PointF(cx + r * 0.7f, cy - r * 0.45f),
                    new PointF(cx - r * 0.55f, cy + r * 0.05f)
                };
                g.DrawPolygon(pen, pts);
            } else if (kind == "edit") {
                g.DrawLine(pen, cx - r * 0.65f, cy + r * 0.65f, cx + r * 0.52f, cy - r * 0.52f);
                g.DrawLine(pen, cx + r * 0.22f, cy - r * 0.82f, cx + r * 0.82f, cy - r * 0.22f);
                g.DrawLine(pen, cx - r * 0.75f, cy + r * 0.75f, cx - r * 0.35f, cy + r * 0.65f);
            } else if (kind == "trash") {
                g.DrawLine(pen, cx - r * 0.75f, cy - r * 0.52f, cx + r * 0.75f, cy - r * 0.52f);
                g.DrawLine(pen, cx - r * 0.32f, cy - r * 0.85f, cx + r * 0.32f, cy - r * 0.85f);
                g.DrawRectangle(pen, cx - r * 0.55f, cy - r * 0.52f, r * 1.1f, r * 1.32f);
            } else if (kind == "play") {
                var pts = new PointF[] {
                    new PointF(cx - r * 0.42f, cy - r * 0.62f),
                    new PointF(cx + r * 0.68f, cy),
                    new PointF(cx - r * 0.42f, cy + r * 0.62f)
                };
                g.FillPolygon(brush, pts);
            } else if (kind == "chevron") {
                g.DrawLine(pen, cx - r * 0.55f, cy - r * 0.22f, cx, cy + r * 0.35f);
                g.DrawLine(pen, cx, cy + r * 0.35f, cx + r * 0.55f, cy - r * 0.22f);
            } else if (kind == "fullscreen") {
                float d = r * 0.75f, k = r * 0.32f;
                g.DrawLines(pen, new[] { new PointF(cx - d, cy - d + k), new PointF(cx - d, cy - d), new PointF(cx - d + k, cy - d) });
                g.DrawLines(pen, new[] { new PointF(cx + d - k, cy - d), new PointF(cx + d, cy - d), new PointF(cx + d, cy - d + k) });
                g.DrawLines(pen, new[] { new PointF(cx + d, cy + d - k), new PointF(cx + d, cy + d), new PointF(cx + d - k, cy + d) });
                g.DrawLines(pen, new[] { new PointF(cx - d + k, cy + d), new PointF(cx - d, cy + d), new PointF(cx - d, cy + d - k) });
            } else if (kind == "power") {
                g.DrawArc(pen, cx - r * 0.75f, cy - r * 0.75f, r * 1.5f, r * 1.5f, -55, 290);
                g.DrawLine(pen, cx, cy - r * 0.92f, cx, cy - r * 0.15f);
            } else if (kind == "pause") {
                float w = r * 0.25f, h = r * 0.68f;
                g.DrawLine(pen, cx - r * 0.34f, cy - h, cx - r * 0.34f, cy + h);
                g.DrawLine(pen, cx + r * 0.34f, cy - h, cx + r * 0.34f, cy + h);
                if (w < 0) g.FillEllipse(brush, cx, cy, 1, 1);
            } else if (kind == "reset") {
                g.DrawArc(pen, cx - r * 0.78f, cy - r * 0.78f, r * 1.56f, r * 1.56f, -45, 290);
                g.DrawLine(pen, cx + r * 0.25f, cy - r * 0.85f, cx + r * 0.65f, cy - r * 0.55f);
                g.DrawLine(pen, cx + r * 0.28f, cy - r * 0.25f, cx + r * 0.65f, cy - r * 0.55f);
            } else if (kind == "pin") {
                g.DrawLine(pen, cx - r * 0.55f, cy - r * 0.75f, cx + r * 0.55f, cy - r * 0.75f);
                g.DrawLine(pen, cx - r * 0.38f, cy - r * 0.75f, cx - r * 0.5f, cy + r * 0.05f);
                g.DrawLine(pen, cx + r * 0.38f, cy - r * 0.75f, cx + r * 0.5f, cy + r * 0.05f);
                g.DrawLine(pen, cx - r * 0.7f, cy + r * 0.05f, cx + r * 0.7f, cy + r * 0.05f);
                g.DrawLine(pen, cx, cy + r * 0.05f, cx, cy + r * 0.88f);
            } else if (kind == "lock") {
                g.DrawArc(pen, cx - r * 0.45f, cy - r * 0.9f, r * 0.9f, r * 0.9f, 180, 180);
                g.DrawRectangle(pen, cx - r * 0.68f, cy - r * 0.22f, r * 1.36f, r * 1.02f);
            } else if (kind == "ghost") {
                g.DrawArc(pen, cx - r * 0.68f, cy - r * 0.82f, r * 1.36f, r * 1.36f, 180, 180);
                g.DrawLine(pen, cx - r * 0.68f, cy - r * 0.14f, cx - r * 0.68f, cy + r * 0.78f);
                g.DrawLine(pen, cx + r * 0.68f, cy - r * 0.14f, cx + r * 0.68f, cy + r * 0.78f);
                g.DrawLine(pen, cx - r * 0.68f, cy + r * 0.78f, cx - r * 0.22f, cy + r * 0.48f);
                g.DrawLine(pen, cx - r * 0.22f, cy + r * 0.48f, cx + r * 0.22f, cy + r * 0.78f);
                g.DrawLine(pen, cx + r * 0.22f, cy + r * 0.78f, cx + r * 0.68f, cy + r * 0.48f);
            } else if (kind == "eye") {
                g.DrawArc(pen, cx - r * 0.9f, cy - r * 0.55f, r * 1.8f, r * 1.1f, 195, 150);
                g.DrawArc(pen, cx - r * 0.9f, cy - r * 0.55f, r * 1.8f, r * 1.1f, 15, 150);
                g.DrawEllipse(pen, cx - r * 0.28f, cy - r * 0.28f, r * 0.56f, r * 0.56f);
            } else if (kind == "pulse") {
                g.DrawLines(pen, new[] {
                    new PointF(cx - r * 0.9f, cy), new PointF(cx - r * 0.45f, cy),
                    new PointF(cx - r * 0.18f, cy - r * 0.68f), new PointF(cx + r * 0.18f, cy + r * 0.68f),
                    new PointF(cx + r * 0.45f, cy), new PointF(cx + r * 0.9f, cy)
                });
            } else if (kind == "gear") {
                g.DrawEllipse(pen, cx - r * 0.42f, cy - r * 0.42f, r * 0.84f, r * 0.84f);
                for (int k = 0; k < 6; k++) {
                    double ang = k * Math.PI / 3.0;
                    g.DrawLine(pen, cx + (float)Math.Cos(ang) * r * 0.58f, cy + (float)Math.Sin(ang) * r * 0.58f,
                        cx + (float)Math.Cos(ang) * r * 0.88f, cy + (float)Math.Sin(ang) * r * 0.88f);
                }
            } else if (kind == "tray") {
                g.DrawLine(pen, cx - r * 0.82f, cy + r * 0.35f, cx - r * 0.82f, cy + r * 0.72f);
                g.DrawLine(pen, cx - r * 0.82f, cy + r * 0.72f, cx + r * 0.82f, cy + r * 0.72f);
                g.DrawLine(pen, cx + r * 0.82f, cy + r * 0.72f, cx + r * 0.82f, cy + r * 0.35f);
                g.DrawLine(pen, cx, cy - r * 0.82f, cx, cy + r * 0.32f);
                g.DrawLine(pen, cx - r * 0.42f, cy - r * 0.08f, cx, cy + r * 0.34f);
                g.DrawLine(pen, cx + r * 0.42f, cy - r * 0.08f, cx, cy + r * 0.34f);
            }
        }
    }
}

// ============================================================================
// 3. 开机自启工具 & 高雅清冷菜单 / 方块化悬浮控制中心
// ============================================================================
static class StartupHelper {
    const string RunPath = @"Software\Microsoft\Windows\CurrentVersion\Run";
    const string AppKey = "PocketDesktopClock";
    public static bool IsEnabled() {
        try {
            using (var key = Microsoft.Win32.Registry.CurrentUser.OpenSubKey(RunPath, false)) {
                if (key == null) return false;
                string val = key.GetValue(AppKey) as string;
                if (string.IsNullOrEmpty(val)) return false;
                val = val.Trim().Trim('"');
                return string.Equals(val, Application.ExecutablePath, StringComparison.OrdinalIgnoreCase);
            }
        } catch { return false; }
    }
    public static bool SetEnabled(bool enable) {
        try {
            using (var key = Microsoft.Win32.Registry.CurrentUser.OpenSubKey(RunPath, true)) {
                if (key == null) return false;
                if (enable) key.SetValue(AppKey, "\"" + Application.ExecutablePath + "\"");
                else key.DeleteValue(AppKey, false);
                return true;
            }
        } catch { return false; }
    }
}

enum TileKind { ModeTile, ActionPill, ToggleTile, FooterTile, Separator }

sealed class ControlTile {
    public TileKind Kind;
    public Rectangle Bounds;
    public string Text, SubText, IconKind;
    public bool Active, Enabled = true, KeepOpen, IsDanger;
    public Action Click;
}

sealed class AtelierContextMenu : Form {
    readonly Func<float, List<ControlTile>> buildTiles;
    readonly float s;
    List<ControlTile> tiles;
    int hoverIdx = -1;
    bool closing, executing;
    System.Windows.Forms.Timer fadeTimer;

    public AtelierContextMenu(Func<float, List<ControlTile>> tileBuilder, float dpiScale) {
        buildTiles = tileBuilder;
        s = Math.Max(1f, dpiScale);
        FormBorderStyle = FormBorderStyle.None;
        StartPosition = FormStartPosition.Manual;
        ShowInTaskbar = false;
        TopMost = true;
        DoubleBuffered = true;
        BackColor = AtelierTheme.CardBg;
        Font = new Font("Microsoft YaHei UI", 8.8f);
        tiles = buildTiles(s);
        ClientSize = new Size((int)Math.Round(292 * s), (int)Math.Round(322 * s));
        KeyPreview = true;
    }

    public void ShowAt(Point screenPos) {
        var area = Screen.FromPoint(screenPos).WorkingArea;
        int x = Math.Max(area.Left + 6, Math.Min(screenPos.X, area.Right - Width - 6));
        int y = Math.Max(area.Top + 6, Math.Min(screenPos.Y, area.Bottom - Height - 6));
        Location = new Point(x, y);
        Opacity = 0;
        Show();
        Activate();
        var sw = Stopwatch.StartNew();
        fadeTimer = new System.Windows.Forms.Timer { Interval = 8 };
        fadeTimer.Tick += delegate {
            if (IsDisposed || closing) { fadeTimer.Stop(); fadeTimer.Dispose(); fadeTimer = null; return; }
            double p = Math.Min(1.0, sw.Elapsed.TotalMilliseconds / 120.0);
            Opacity = 1.0 - Math.Pow(1.0 - p, 3.0);
            if (p >= 1.0) { fadeTimer.Stop(); fadeTimer.Dispose(); fadeTimer = null; }
        };
        fadeTimer.Start();
    }

    protected override void OnHandleCreated(EventArgs e) {
        base.OnHandleCreated(e);
        DwmHelper.TryStyleWindow(Handle, AtelierTheme.IsLight, AtelierTheme.CardBorder);
    }
    protected override void OnDeactivate(EventArgs e) {
        base.OnDeactivate(e);
        if (!closing && !executing && !IsDisposed) { closing = true; Close(); }
    }
    protected override void OnKeyDown(KeyEventArgs e) {
        base.OnKeyDown(e);
        if (e.KeyCode == Keys.Escape && !closing) { closing = true; Close(); }
    }
    protected override void OnFormClosed(FormClosedEventArgs e) {
        if (fadeTimer != null) { fadeTimer.Stop(); fadeTimer.Dispose(); fadeTimer = null; }
        base.OnFormClosed(e);
    }

    int HitIndex(Point pt) {
        for (int i = 0; i < tiles.Count; i++) {
            if (tiles[i].Kind != TileKind.Separator && tiles[i].Enabled && tiles[i].Bounds.Contains(pt)) return i;
        }
        return -1;
    }
    protected override void OnMouseMove(MouseEventArgs e) {
        int idx = HitIndex(e.Location);
        if (idx != hoverIdx) {
            hoverIdx = idx;
            Cursor = idx >= 0 ? Cursors.Hand : Cursors.Default;
            Invalidate();
        }
        base.OnMouseMove(e);
    }
    protected override void OnMouseLeave(EventArgs e) {
        if (hoverIdx != -1) { hoverIdx = -1; Cursor = Cursors.Default; Invalidate(); }
        base.OnMouseLeave(e);
    }
    protected override void OnMouseUp(MouseEventArgs e) {
        base.OnMouseUp(e);
        if (e.Button != MouseButtons.Left) return;
        int idx = HitIndex(e.Location);
        if (idx < 0) return;
        var tile = tiles[idx];
        Action act = tile.Click;
        if (tile.KeepOpen) {
            executing = true;
            try {
                if (act != null) act();
                if (!IsDisposed && Visible) {
                    tiles = buildTiles(s);
                    hoverIdx = HitIndex(PointToClient(Cursor.Position));
                    Invalidate();
                    BringToFront();
                    Activate();
                }
            } finally { executing = false; }
        } else {
            closing = true;
            Close();
            if (act != null) act();
        }
    }

    protected override void OnPaint(PaintEventArgs e) {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
        using (var bg = new SolidBrush(AtelierTheme.CardBg)) g.FillRectangle(bg, ClientRectangle);

        using (var titleFont = new Font("Microsoft YaHei UI", 8.8f))
        using (var subFont = new Font("Microsoft YaHei UI", 7.4f))
        using (var smallFont = new Font("Microsoft YaHei UI", 8.3f))
        using (var sepPen = new Pen(AtelierTheme.CardBorder, 1f)) {
            for (int i = 0; i < tiles.Count; i++) {
                var tile = tiles[i];
                var r = tile.Bounds;
                if (tile.Kind == TileKind.Separator) {
                    int sy = r.Top + r.Height / 2;
                    g.DrawLine(sepPen, r.Left, sy, r.Right, sy);
                    continue;
                }

                bool hov = i == hoverIdx && tile.Enabled;
                bool act = tile.Active;
                float rad = (tile.Kind == TileKind.ActionPill || tile.Kind == TileKind.FooterTile) ? 9f * s : 11f * s;
                var rf = new RectangleF(r.Left + 0.5f, r.Top + 0.5f, r.Width - 1f, r.Height - 1f);

                Color fill = act ? AtelierTheme.AccentSoftBg : (hov ? (tile.IsDanger ? AtelierTheme.DangerSoft : AtelierTheme.ControlHover) : AtelierTheme.ControlBg);
                Color border = act ? AtelierTheme.AccentSoftBorder : (hov ? (tile.IsDanger ? AtelierTheme.Danger : AtelierTheme.AccentSoftBorder) : AtelierTheme.ControlBorder);
                if (!tile.Enabled) {
                    fill = Color.FromArgb(115, AtelierTheme.ControlBg);
                    border = Color.FromArgb(115, AtelierTheme.ControlBorder);
                }

                using (var br = new SolidBrush(fill))
                using (var pen = new Pen(border, 1f)) {
                    UiDraw.FillRoundRect(g, br, rf, rad);
                    UiDraw.DrawRoundRect(g, pen, rf, rad);
                }

                Color iconCol = !tile.Enabled ? AtelierTheme.Subtle
                    : (tile.IsDanger && hov ? AtelierTheme.Danger
                    : (act ? AtelierTheme.Accent : (hov ? AtelierTheme.Ink : AtelierTheme.Muted)));
                Color textCol = !tile.Enabled ? AtelierTheme.Subtle
                    : (tile.IsDanger && hov ? AtelierTheme.Danger
                    : (act ? AtelierTheme.Ink : (hov ? AtelierTheme.Ink : UiDraw.Blend(AtelierTheme.Ink, AtelierTheme.Muted, 0.15f))));

                if (tile.Kind == TileKind.ModeTile) {
                    if (act) {
                        using (var dot = new SolidBrush(AtelierTheme.Accent))
                            g.FillEllipse(dot, r.Right - 11f * s, r.Top + 6.5f * s, 4.8f * s, 4.8f * s);
                    }
                    float isz = 17f * s;
                    UiDraw.DrawIcon(g, tile.IconKind, new RectangleF(r.Left + (r.Width - isz) / 2f, r.Top + 10f * s, isz, isz), iconCol, 1.55f * s);
                    TextRenderer.DrawText(g, tile.Text, titleFont, new Rectangle(r.Left + 2, r.Top + (int)(29 * s), r.Width - 4, (int)(18 * s)), textCol, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
                    Color subCol = act ? AtelierTheme.Accent : AtelierTheme.Subtle;
                    TextRenderer.DrawText(g, tile.SubText ?? "", subFont, new Rectangle(r.Left + 2, r.Top + (int)(46 * s), r.Width - 4, (int)(16 * s)), subCol, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
                } else if (tile.Kind == TileKind.ToggleTile) {
                    if (act) {
                        using (var dot = new SolidBrush(AtelierTheme.Accent))
                            g.FillEllipse(dot, r.Right - 10.5f * s, r.Top + 6f * s, 4.5f * s, 4.5f * s);
                    }
                    float isz = 15.5f * s;
                    UiDraw.DrawIcon(g, tile.IconKind, new RectangleF(r.Left + (r.Width - isz) / 2f, r.Top + 10f * s, isz, isz), iconCol, 1.5f * s);
                    TextRenderer.DrawText(g, tile.Text, smallFont, new Rectangle(r.Left + 2, r.Top + (int)(30 * s), r.Width - 4, (int)(19 * s)), textCol, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
                } else {
                    float isz = 13f * s;
                    Size tsz = TextRenderer.MeasureText(tile.Text ?? "", smallFont);
                    float gap = 5f * s;
                    float totalW = isz + gap + tsz.Width;
                    float sx = r.Left + (r.Width - totalW) / 2f;
                    UiDraw.DrawIcon(g, tile.IconKind, new RectangleF(sx, r.Top + (r.Height - isz) / 2f, isz, isz), iconCol, 1.45f * s);
                    TextRenderer.DrawText(g, tile.Text ?? "", smallFont, new Rectangle((int)(sx + isz + gap), r.Top, tsz.Width + 4, r.Height), textCol, TextFormatFlags.VerticalCenter | TextFormatFlags.Left | TextFormatFlags.NoPadding);
                }
            }
        }
        using (var bd = new Pen(AtelierTheme.CardBorder, 1f))
            g.DrawRectangle(bd, 0, 0, Width - 1, Height - 1);
    }
}

sealed class AtelierMenuColorTable : ProfessionalColorTable {
    public override Color MenuBorder { get { return AtelierTheme.CardBorder; } }
    public override Color MenuItemBorder { get { return Color.Transparent; } }
    public override Color MenuItemSelected { get { return AtelierTheme.ControlHover; } }
    public override Color MenuItemSelectedGradientBegin { get { return AtelierTheme.ControlHover; } }
    public override Color MenuItemSelectedGradientEnd { get { return AtelierTheme.ControlHover; } }
    public override Color ToolStripDropDownBackground { get { return AtelierTheme.CardBg; } }
    public override Color ImageMarginGradientBegin { get { return AtelierTheme.CardBg; } }
    public override Color ImageMarginGradientMiddle { get { return AtelierTheme.CardBg; } }
    public override Color ImageMarginGradientEnd { get { return AtelierTheme.CardBg; } }
    public override Color SeparatorDark { get { return AtelierTheme.CardBorder; } }
    public override Color SeparatorLight { get { return AtelierTheme.CardBorder; } }
}

sealed class AtelierMenuRenderer : ToolStripProfessionalRenderer {
    public AtelierMenuRenderer() : base(new AtelierMenuColorTable()) { RoundedEdges = true; }
    protected override void OnRenderToolStripBorder(ToolStripRenderEventArgs e) {
        using (var pen = new Pen(AtelierTheme.CardBorder, 1f))
            e.Graphics.DrawRectangle(pen, 0, 0, e.AffectedBounds.Width - 1, e.AffectedBounds.Height - 1);
    }
    protected override void OnRenderMenuItemBackground(ToolStripItemRenderEventArgs e) {
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        var rect = new RectangleF(5, 2, e.Item.Width - 10, e.Item.Height - 4);
        if (e.Item.Selected && e.Item.Enabled) {
            using (var br = new SolidBrush(AtelierTheme.ControlHover))
                UiDraw.FillRoundRect(e.Graphics, br, rect, 6f);
        }
    }
    protected override void OnRenderItemCheck(ToolStripItemImageRenderEventArgs e) {
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        var r = e.ImageRectangle;
        float cx = r.Left + r.Width / 2f, cy = r.Top + r.Height / 2f;
        using (var pen = new Pen(AtelierTheme.Accent, 1.8f) { StartCap = LineCap.Round, EndCap = LineCap.Round, LineJoin = LineJoin.Round }) {
            e.Graphics.DrawLines(pen, new[] {
                new PointF(cx - 4.5f, cy), new PointF(cx - 1.2f, cy + 3.4f), new PointF(cx + 4.8f, cy - 3.4f)
            });
        }
    }
    protected override void OnRenderItemText(ToolStripItemTextRenderEventArgs e) {
        e.TextColor = e.Item.Enabled ? AtelierTheme.Ink : AtelierTheme.Subtle;
        base.OnRenderItemText(e);
    }
    protected override void OnRenderSeparator(ToolStripSeparatorRenderEventArgs e) {
        int y = e.Item.Height / 2;
        using (var pen = new Pen(AtelierTheme.CardBorder, 1f))
            e.Graphics.DrawLine(pen, 10, y, e.Item.Width - 10, y);
    }
}

// ============================================================================
// 4. 高雅自绘控件库（零原生违和感 + 彻底消除卡片边缘黑线）
// ============================================================================
enum ButtonVariant { Secondary, Primary, Ghost, DangerGhost }

sealed class AtelierCard : Panel {
    public float Radius = 12f;
    public AtelierCard() {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        DoubleBuffered = true;
        BackColor = AtelierTheme.WindowBg;
    }
    protected override void OnPaintBackground(PaintEventArgs e) {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        using (var winBg = new SolidBrush(AtelierTheme.WindowBg))
            g.FillRectangle(winBg, ClientRectangle);
        float s = Math.Max(1f, g.DpiX / 96f);
        var rect = new RectangleF(0.5f, 0.5f, Width - 1.5f, Height - 1.5f);
        using (var bg = new SolidBrush(AtelierTheme.CardBg))
            UiDraw.FillRoundRect(g, bg, rect, Radius * s);
    }
    protected override void OnPaint(PaintEventArgs e) {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        float s = Math.Max(1f, g.DpiX / 96f);
        var rect = new RectangleF(0.5f, 0.5f, Width - 1.5f, Height - 1.5f);
        using (var border = new Pen(AtelierTheme.CardBorder, 1f))
            UiDraw.DrawRoundRect(g, border, rect, Radius * s);
    }
}

sealed class AtelierButton : Control {
    public ButtonVariant Variant = ButtonVariant.Secondary;
    public string IconKind;
    public float Radius = 8f;
    public bool Pill;
    bool hover, down;

    public AtelierButton() {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.SupportsTransparentBackColor | ControlStyles.ResizeRedraw, true);
        DoubleBuffered = true;
        Cursor = Cursors.Hand;
        BackColor = Color.Transparent;
    }

    protected override void OnMouseEnter(EventArgs e) { hover = true; Invalidate(); base.OnMouseEnter(e); }
    protected override void OnMouseLeave(EventArgs e) { hover = false; down = false; Invalidate(); base.OnMouseLeave(e); }
    protected override void OnMouseDown(MouseEventArgs e) { if (e.Button == MouseButtons.Left) { down = true; Invalidate(); } base.OnMouseDown(e); }
    protected override void OnMouseUp(MouseEventArgs e) { down = false; Invalidate(); base.OnMouseUp(e); }
    protected override void OnTextChanged(EventArgs e) { base.OnTextChanged(e); Invalidate(); }
    protected override void OnEnabledChanged(EventArgs e) { base.OnEnabledChanged(e); Invalidate(); }

    protected override void OnPaint(PaintEventArgs e) {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
        float s = Math.Max(1f, g.DpiX / 96f);
        float rad = Pill ? (Height - 2f) / 2f : Radius * s;
        var rect = new RectangleF(0.5f, 0.5f, Width - 1.5f, Height - 1.5f);

        Color bg = Color.Transparent, border = Color.Transparent, fg = AtelierTheme.Ink;
        if (Variant == ButtonVariant.Primary) {
            bg = down ? UiDraw.Blend(AtelierTheme.PrimaryBg, AtelierTheme.Accent, 0.2f) : (hover ? AtelierTheme.PrimaryHover : AtelierTheme.PrimaryBg);
            fg = AtelierTheme.PrimaryInk;
        } else if (Variant == ButtonVariant.Secondary) {
            bg = down ? UiDraw.Blend(AtelierTheme.ControlHover, Color.Black, 0.08f) : (hover ? AtelierTheme.ControlHover : AtelierTheme.ControlBg);
            border = hover ? AtelierTheme.AccentSoftBorder : AtelierTheme.ControlBorder;
            fg = AtelierTheme.Ink;
        } else if (Variant == ButtonVariant.DangerGhost) {
            bg = hover ? AtelierTheme.DangerSoft : Color.Transparent;
            fg = hover ? AtelierTheme.Danger : AtelierTheme.Muted;
        } else {
            bg = hover ? AtelierTheme.ControlHover : Color.Transparent;
            fg = hover ? AtelierTheme.Ink : AtelierTheme.Muted;
        }
        if (!Enabled) {
            bg = Color.FromArgb(95, bg);
            fg = AtelierTheme.Subtle;
        }

        if (bg.A > 0) using (var br = new SolidBrush(bg)) UiDraw.FillRoundRect(g, br, rect, rad);
        if (border.A > 0) using (var pen = new Pen(border, 1f)) UiDraw.DrawRoundRect(g, pen, rect, rad);

        bool hasIcon = !string.IsNullOrEmpty(IconKind);
        bool hasText = !string.IsNullOrEmpty(Text);
        float iconSz = Math.Min(Height * 0.44f, 14f * s);
        if (hasIcon && !hasText) {
            UiDraw.DrawIcon(g, IconKind, new RectangleF((Width - iconSz) / 2f, (Height - iconSz) / 2f, iconSz, iconSz), fg, 1.5f * s);
        } else if (hasIcon && hasText) {
            Size textSz = TextRenderer.MeasureText(Text, Font);
            float gap = 5f * s;
            float totalW = iconSz + gap + textSz.Width;
            float startX = (Width - totalW) / 2f;
            UiDraw.DrawIcon(g, IconKind, new RectangleF(startX, (Height - iconSz) / 2f, iconSz, iconSz), fg, 1.45f * s);
            TextRenderer.DrawText(g, Text, Font, new Rectangle((int)(startX + iconSz + gap), 0, textSz.Width + 4, Height), fg, TextFormatFlags.VerticalCenter | TextFormatFlags.Left | TextFormatFlags.NoPadding);
        } else if (hasText) {
            TextRenderer.DrawText(g, Text, Font, ClientRectangle, fg, TextFormatFlags.VerticalCenter | TextFormatFlags.HorizontalCenter | TextFormatFlags.EndEllipsis);
        }
    }
}

sealed class AtelierNavButton : Control {
    public string IconKind;
    bool selected, hover;
    public bool Selected {
        get { return selected; }
        set { if (selected != value) { selected = value; Invalidate(); } }
    }
    public AtelierNavButton() {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.SupportsTransparentBackColor | ControlStyles.ResizeRedraw, true);
        DoubleBuffered = true;
        Cursor = Cursors.Hand;
        BackColor = Color.Transparent;
    }
    protected override void OnMouseEnter(EventArgs e) { hover = true; Invalidate(); base.OnMouseEnter(e); }
    protected override void OnMouseLeave(EventArgs e) { hover = false; Invalidate(); base.OnMouseLeave(e); }
    protected override void OnPaint(PaintEventArgs e) {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        float s = Math.Max(1f, g.DpiX / 96f);
        var rect = new RectangleF(0.5f, 0.5f, Width - 1.5f, Height - 1.5f);
        if (selected) {
            using (var bg = new SolidBrush(AtelierTheme.AccentSoftBg))
            using (var border = new Pen(AtelierTheme.AccentSoftBorder, 1f)) {
                UiDraw.FillRoundRect(g, bg, rect, 9f * s);
                UiDraw.DrawRoundRect(g, border, rect, 9f * s);
            }
            using (var bar = new SolidBrush(AtelierTheme.Accent)) {
                float bh = Height * 0.42f;
                UiDraw.FillRoundRect(g, bar, new RectangleF(4f * s, (Height - bh) / 2f, 2.8f * s, bh), 1.4f * s);
            }
        } else if (hover) {
            using (var bg = new SolidBrush(AtelierTheme.ControlBg))
                UiDraw.FillRoundRect(g, bg, rect, 9f * s);
        }
        Color iconColor = selected ? AtelierTheme.Accent : (hover ? AtelierTheme.Ink : AtelierTheme.Muted);
        Color textColor = selected ? AtelierTheme.Ink : (hover ? AtelierTheme.Ink : AtelierTheme.Muted);
        float iconSz = 15f * s;
        UiDraw.DrawIcon(g, IconKind, new RectangleF(15f * s, (Height - iconSz) / 2f, iconSz, iconSz), iconColor, 1.5f * s);
        var textRect = new Rectangle((int)(38f * s), 0, Width - (int)(44f * s), Height);
        TextRenderer.DrawText(g, Text, Font, textRect, textColor, TextFormatFlags.VerticalCenter | TextFormatFlags.Left | TextFormatFlags.EndEllipsis);
    }
}

sealed class AtelierToggle : Control {
    bool isChecked, hover;
    public event Action<bool> CheckedChanged;
    public bool Checked {
        get { return isChecked; }
        set {
            if (isChecked == value) return;
            isChecked = value;
            Invalidate();
            if (CheckedChanged != null) CheckedChanged(isChecked);
        }
    }
    public bool CompactSwitchOnly;

    public AtelierToggle() {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.SupportsTransparentBackColor | ControlStyles.ResizeRedraw, true);
        DoubleBuffered = true;
        Cursor = Cursors.Hand;
        BackColor = Color.Transparent;
    }
    protected override void OnMouseEnter(EventArgs e) { hover = true; Invalidate(); base.OnMouseEnter(e); }
    protected override void OnMouseLeave(EventArgs e) { hover = false; Invalidate(); base.OnMouseLeave(e); }
    protected override void OnClick(EventArgs e) { base.OnClick(e); Checked = !Checked; }

    protected override void OnPaint(PaintEventArgs e) {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        float s = Math.Max(1f, g.DpiX / 96f);
        float tw = 36f * s, th = 20f * s;
        float ty = (Height - th) / 2f;
        float tx = CompactSwitchOnly ? (Width - tw) / 2f : Width - tw - 2f * s;

        if (!CompactSwitchOnly && !string.IsNullOrEmpty(Text)) {
            var tr = new Rectangle(0, 0, Math.Max(10, (int)(tx - 8f * s)), Height);
            TextRenderer.DrawText(g, Text, Font, tr, hover ? AtelierTheme.Ink : UiDraw.Blend(AtelierTheme.Ink, AtelierTheme.Muted, 0.12f), TextFormatFlags.VerticalCenter | TextFormatFlags.Left | TextFormatFlags.EndEllipsis);
        }

        var track = new RectangleF(tx, ty, tw, th);
        Color trackBg = isChecked ? AtelierTheme.Accent : (hover ? AtelierTheme.ControlHover : AtelierTheme.ControlBg);
        Color trackBorder = isChecked ? AtelierTheme.Accent : AtelierTheme.ControlBorder;
        using (var br = new SolidBrush(trackBg))
        using (var pen = new Pen(trackBorder, 1f)) {
            UiDraw.FillRoundRect(g, br, track, th / 2f);
            UiDraw.DrawRoundRect(g, pen, track, th / 2f);
        }

        float pad = 2.8f * s;
        float knob = th - pad * 2f;
        float kx = isChecked ? (tx + tw - knob - pad) : (tx + pad);
        Color knobColor = isChecked ? AtelierTheme.AccentInk : (AtelierTheme.IsLight ? Color.White : Color.FromArgb(208, 212, 220));
        using (var kbr = new SolidBrush(knobColor))
            g.FillEllipse(kbr, kx, ty + pad, knob, knob);
    }
}

sealed class AtelierSegmented : Control {
    readonly string[] items;
    int selectedIndex;
    int hoverIndex = -1;
    public event Action<int> SelectedIndexChanged;
    public int SelectedIndex {
        get { return selectedIndex; }
        set {
            int clamped = Math.Max(0, Math.Min(items.Length - 1, value));
            if (selectedIndex == clamped) return;
            selectedIndex = clamped;
            Invalidate();
            if (SelectedIndexChanged != null) SelectedIndexChanged(selectedIndex);
        }
    }

    public AtelierSegmented(string[] labels, int initial) {
        items = labels;
        selectedIndex = Math.Max(0, Math.Min(labels.Length - 1, initial));
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.SupportsTransparentBackColor | ControlStyles.ResizeRedraw, true);
        DoubleBuffered = true;
        Cursor = Cursors.Hand;
        BackColor = Color.Transparent;
    }

    int IndexAt(int x) {
        if (items.Length == 0 || Width <= 0) return -1;
        return Math.Max(0, Math.Min(items.Length - 1, x * items.Length / Width));
    }
    protected override void OnMouseMove(MouseEventArgs e) {
        int idx = IndexAt(e.X);
        if (idx != hoverIndex) { hoverIndex = idx; Invalidate(); }
        base.OnMouseMove(e);
    }
    protected override void OnMouseLeave(EventArgs e) { hoverIndex = -1; Invalidate(); base.OnMouseLeave(e); }
    protected override void OnMouseClick(MouseEventArgs e) {
        base.OnMouseClick(e);
        if (e.Button != MouseButtons.Left) return;
        int idx = IndexAt(e.X);
        if (idx >= 0) SelectedIndex = idx;
    }

    protected override void OnPaint(PaintEventArgs e) {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        float s = Math.Max(1f, g.DpiX / 96f);
        var outer = new RectangleF(0.5f, 0.5f, Width - 1.5f, Height - 1.5f);
        float rad = Math.Min(9f * s, (Height - 2f) / 2f);
        using (var bg = new SolidBrush(AtelierTheme.ControlBg))
        using (var bd = new Pen(AtelierTheme.ControlBorder, 1f)) {
            UiDraw.FillRoundRect(g, bg, outer, rad);
            UiDraw.DrawRoundRect(g, bd, outer, rad);
        }
        float pad = 2.5f * s;
        float segW = (Width - pad * 2f) / items.Length;
        for (int i = 0; i < items.Length; i++) {
            var seg = new RectangleF(pad + i * segW, pad, segW, Height - pad * 2f);
            if (i == selectedIndex) {
                using (var sb = new SolidBrush(AtelierTheme.CardBg))
                using (var sbd = new Pen(AtelierTheme.AccentSoftBorder, 1f)) {
                    UiDraw.FillRoundRect(g, sb, seg, Math.Max(4f, rad - 2f * s));
                    UiDraw.DrawRoundRect(g, sbd, seg, Math.Max(4f, rad - 2f * s));
                }
            } else if (i == hoverIndex) {
                using (var hb = new SolidBrush(AtelierTheme.ControlHover))
                    UiDraw.FillRoundRect(g, hb, seg, Math.Max(4f, rad - 2f * s));
            }
            Color fg = i == selectedIndex ? AtelierTheme.Ink : (i == hoverIndex ? AtelierTheme.Ink : AtelierTheme.Muted);
            TextRenderer.DrawText(g, items[i], Font, Rectangle.Round(seg), fg, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
        }
    }
}

sealed class AtelierDropdown : Control {
    readonly List<string> items = new List<string>();
    int selectedIndex;
    bool hover, open;
    public event Action<int> SelectedIndexChanged;

    public int SelectedIndex {
        get { return selectedIndex; }
        set {
            if (items.Count == 0) return;
            int next = Math.Max(0, Math.Min(items.Count - 1, value));
            bool changed = next != selectedIndex;
            selectedIndex = next;
            Invalidate();
            if (changed && SelectedIndexChanged != null) SelectedIndexChanged(selectedIndex);
        }
    }
    public void SetItemText(int index, string text) {
        if (index >= 0 && index < items.Count) { items[index] = text; Invalidate(); }
    }
    public void SetSelectedSilent(int index) {
        if (items.Count == 0) return;
        selectedIndex = Math.Max(0, Math.Min(items.Count - 1, index));
        Invalidate();
    }

    public AtelierDropdown(IEnumerable<string> initialItems, int initialIndex) {
        items.AddRange(initialItems);
        selectedIndex = items.Count > 0 ? Math.Max(0, Math.Min(items.Count - 1, initialIndex)) : -1;
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.SupportsTransparentBackColor | ControlStyles.ResizeRedraw, true);
        DoubleBuffered = true;
        Cursor = Cursors.Hand;
        BackColor = Color.Transparent;
    }

    protected override void OnMouseEnter(EventArgs e) { hover = true; Invalidate(); base.OnMouseEnter(e); }
    protected override void OnMouseLeave(EventArgs e) { hover = false; Invalidate(); base.OnMouseLeave(e); }
    protected override void OnClick(EventArgs e) { base.OnClick(e); ShowPopup(); }

    void ShowPopup() {
        if (items.Count == 0) return;
        var shell = FindForm() as SettingsShell;
        if (shell != null) shell.SuspendAutoHide++;
        open = true; Invalidate();
        var popup = new DropdownPopup(this, items, selectedIndex, Font, delegate(int idx) {
            SelectedIndex = idx;
        }, delegate {
            open = false; Invalidate();
            if (shell != null) {
                shell.SuspendAutoHide = Math.Max(0, shell.SuspendAutoHide - 1);
                if (!shell.IsDisposed && shell.Visible) {
                    if (shell.Bounds.Contains(Cursor.Position)) {
                        shell.Activate();
                    } else {
                        var t = new System.Windows.Forms.Timer { Interval = 45 };
                        t.Tick += delegate {
                            t.Stop(); t.Dispose();
                            if (!shell.IsDisposed && shell.ShouldAutoClose()) shell.CloseAnimated();
                        };
                        t.Start();
                    }
                }
            }
        });
        var pt = PointToScreen(new Point(0, Height + 4));
        var area = Screen.FromControl(this).WorkingArea;
        if (pt.Y + popup.Height > area.Bottom) pt.Y = PointToScreen(new Point(0, -popup.Height - 4)).Y;
        popup.Location = new Point(Math.Max(area.Left, Math.Min(pt.X, area.Right - popup.Width)), Math.Max(area.Top, pt.Y));
        popup.Show(FindForm());
    }

    protected override void OnPaint(PaintEventArgs e) {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        float s = Math.Max(1f, g.DpiX / 96f);
        var rect = new RectangleF(0.5f, 0.5f, Width - 1.5f, Height - 1.5f);
        Color bg = open || hover ? AtelierTheme.ControlHover : AtelierTheme.ControlBg;
        Color bd = open ? AtelierTheme.Accent : (hover ? AtelierTheme.AccentSoftBorder : AtelierTheme.ControlBorder);
        using (var br = new SolidBrush(bg))
        using (var pen = new Pen(bd, 1f)) {
            UiDraw.FillRoundRect(g, br, rect, 8f * s);
            UiDraw.DrawRoundRect(g, pen, rect, 8f * s);
        }
        string label = (selectedIndex >= 0 && selectedIndex < items.Count) ? items[selectedIndex] : "";
        var tr = new Rectangle((int)(11f * s), 0, Width - (int)(32f * s), Height);
        TextRenderer.DrawText(g, label, Font, tr, AtelierTheme.Ink, TextFormatFlags.VerticalCenter | TextFormatFlags.Left | TextFormatFlags.EndEllipsis);
        float iconSz = 11f * s;
        UiDraw.DrawIcon(g, "chevron", new RectangleF(Width - 20f * s, (Height - iconSz) / 2f, iconSz, iconSz), open ? AtelierTheme.Accent : AtelierTheme.Muted, 1.5f * s);
    }

    sealed class DropdownPopup : Form {
        readonly List<string> list;
        readonly int current;
        readonly Action<int> choose;
        readonly Action closed;
        readonly int rowH;
        int hover = -1;
        int scrollY;

        public DropdownPopup(Control anchor, List<string> items, int selected, Font font, Action<int> onChoose, Action onClosed) {
            list = items; current = selected; choose = onChoose; closed = onClosed; Font = font;
            FormBorderStyle = FormBorderStyle.None;
            StartPosition = FormStartPosition.Manual;
            ShowInTaskbar = false;
            TopMost = true;
            DoubleBuffered = true;
            BackColor = AtelierTheme.CardBg;
            float s = Math.Max(1f, anchor.DeviceDpi / 96f);
            rowH = (int)Math.Round(30 * s);
            int pad = (int)Math.Round(6 * s);
            int visible = Math.Min(items.Count, 9);
            Width = anchor.Width;
            Height = visible * rowH + pad * 2;
            if (current >= 0) {
                int maxScroll = Math.Max(0, list.Count * rowH - (Height - pad * 2));
                scrollY = Math.Max(0, Math.Min(maxScroll, (current - visible / 2) * rowH));
            }
            Deactivate += delegate { Close(); };
            FormClosed += delegate { closed(); };
        }
        protected override void OnHandleCreated(EventArgs e) {
            base.OnHandleCreated(e);
            DwmHelper.TryStyleWindow(Handle, AtelierTheme.IsLight, AtelierTheme.CardBorder);
        }
        int TotalContentHeight { get { return list.Count * rowH; } }
        int Pad { get { return (int)Math.Round(6 * Math.Max(1f, DeviceDpi / 96f)); } }

        protected override void OnMouseWheel(MouseEventArgs e) {
            base.OnMouseWheel(e);
            int maxScroll = Math.Max(0, TotalContentHeight - (Height - Pad * 2));
            if (maxScroll <= 0) return;
            scrollY = Math.Max(0, Math.Min(maxScroll, scrollY - Math.Sign(e.Delta) * rowH));
            Invalidate();
        }
        protected override void OnMouseMove(MouseEventArgs e) {
            int idx = (e.Y - Pad + scrollY) / rowH;
            if (idx < 0 || idx >= list.Count) idx = -1;
            if (idx != hover) { hover = idx; Invalidate(); }
            base.OnMouseMove(e);
        }
        protected override void OnMouseClick(MouseEventArgs e) {
            base.OnMouseClick(e);
            int idx = (e.Y - Pad + scrollY) / rowH;
            if (idx >= 0 && idx < list.Count) {
                choose(idx);
                Close();
            }
        }
        protected override void OnPaint(PaintEventArgs e) {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            float s = Math.Max(1f, g.DpiX / 96f);
            int pad = Pad;
            using (var bg = new SolidBrush(AtelierTheme.CardBg)) g.FillRectangle(bg, ClientRectangle);
            int innerH = Height - pad * 2;
            bool scrollable = TotalContentHeight > innerH;
            int rightMargin = scrollable ? (int)(10 * s) : 0;

            g.SetClip(new Rectangle(0, pad, Width, innerH));
            for (int i = 0; i < list.Count; i++) {
                int y = pad + i * rowH - scrollY;
                if (y + rowH < pad || y > Height - pad) continue;
                var row = new RectangleF(pad, y + 1, Width - pad * 2 - rightMargin, rowH - 2);
                if (i == current) {
                    using (var br = new SolidBrush(AtelierTheme.AccentSoftBg)) UiDraw.FillRoundRect(g, br, row, 6f * s);
                } else if (i == hover) {
                    using (var br = new SolidBrush(AtelierTheme.ControlHover)) UiDraw.FillRoundRect(g, br, row, 6f * s);
                }
                Color fg = i == current ? AtelierTheme.Accent : AtelierTheme.Ink;
                var tr = new Rectangle((int)(pad + 10 * s), y, Width - (int)(pad * 2 + 24 * s + rightMargin), rowH);
                TextRenderer.DrawText(g, list[i], Font, tr, fg, TextFormatFlags.VerticalCenter | TextFormatFlags.Left | TextFormatFlags.EndEllipsis);
                if (i == current) {
                    using (var dot = new SolidBrush(AtelierTheme.Accent))
                        g.FillEllipse(dot, Width - pad - rightMargin - 13f * s, y + (rowH - 5f * s) / 2f, 5f * s, 5f * s);
                }
            }
            if (scrollable) {
                float thumbH = Math.Max(20f * s, innerH * ((float)innerH / TotalContentHeight));
                float maxScroll = TotalContentHeight - innerH;
                float thumbY = pad + (innerH - thumbH) * (scrollY / Math.Max(1f, maxScroll));
                using (var sb = new SolidBrush(AtelierTheme.ControlBorder))
                    UiDraw.FillRoundRect(g, sb, new RectangleF(Width - 7f * s, thumbY, 3f * s, thumbH), 1.5f * s);
            }
            g.ResetClip();
            using (var bd = new Pen(AtelierTheme.CardBorder, 1f))
                g.DrawRectangle(bd, 0, 0, Width - 1, Height - 1);
        }
    }
}

sealed class AtelierVisualPicker : Control {
    readonly List<string> items = new List<string>();
    readonly int cols;
    readonly string galleryTitle;
    readonly bool showPreviewToggle;
    readonly Action<int, Graphics, Rectangle> paintThumb;
    int selectedIndex;
    bool hover, open;
    bool previewOnClick = true;
    string customLabel;

    public event Action<int> SelectedIndexChanged;
    public event Action<int> PreviewRequested;

    public int SelectedIndex {
        get { return selectedIndex; }
        set {
            if (items.Count == 0) return;
            int clamped = Math.Max(0, Math.Min(items.Count - 1, value));
            if (selectedIndex == clamped && string.IsNullOrEmpty(customLabel)) return;
            selectedIndex = clamped;
            customLabel = null;
            Invalidate();
            if (SelectedIndexChanged != null) SelectedIndexChanged(selectedIndex);
        }
    }

    public void SetCustomLabel(string text) {
        selectedIndex = -1;
        customLabel = text;
        Invalidate();
    }

    public void SetSelectedSilent(int index) {
        if (items.Count == 0) return;
        selectedIndex = Math.Max(0, Math.Min(items.Count - 1, index));
        customLabel = null;
        Invalidate();
    }

    public AtelierVisualPicker(IEnumerable<string> initialItems, int initialIndex, int columns, string title, bool allowPreviewToggle, Action<int, Graphics, Rectangle> thumbPainter) {
        items.AddRange(initialItems);
        selectedIndex = items.Count > 0 ? Math.Max(0, Math.Min(items.Count - 1, initialIndex)) : 0;
        cols = Math.Max(2, columns);
        galleryTitle = title;
        showPreviewToggle = allowPreviewToggle;
        paintThumb = thumbPainter;
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.SupportsTransparentBackColor | ControlStyles.ResizeRedraw, true);
        DoubleBuffered = true;
        Cursor = Cursors.Hand;
        BackColor = Color.Transparent;
    }

    protected override void OnMouseEnter(EventArgs e) { hover = true; Invalidate(); base.OnMouseEnter(e); }
    protected override void OnMouseLeave(EventArgs e) { hover = false; Invalidate(); base.OnMouseLeave(e); }
    protected override void OnClick(EventArgs e) { base.OnClick(e); ShowGallery(); }

    internal VisualGalleryPopup CreateGalleryForTest() {
        return new VisualGalleryPopup(this, items, selectedIndex, cols, galleryTitle, showPreviewToggle, previewOnClick, paintThumb, delegate(int idx, bool doPrev) {
            SelectedIndex = idx;
            previewOnClick = doPrev;
        }, delegate { });
    }

    void ShowGallery() {
        if (items.Count == 0) return;
        var shell = FindForm() as SettingsShell;
        if (shell != null) shell.SuspendAutoHide++;
        open = true; Invalidate();
        var popup = new VisualGalleryPopup(this, items, selectedIndex, cols, galleryTitle, showPreviewToggle, previewOnClick, paintThumb, delegate(int idx, bool doPrev) {
            previewOnClick = doPrev;
            SelectedIndex = idx;
            if (showPreviewToggle && doPrev && idx > 0 && PreviewRequested != null) PreviewRequested(idx);
        }, delegate {
            open = false; Invalidate();
            if (shell != null) {
                shell.SuspendAutoHide = Math.Max(0, shell.SuspendAutoHide - 1);
                if (!shell.IsDisposed && shell.Visible) {
                    if (shell.Bounds.Contains(Cursor.Position)) {
                        shell.Activate();
                    } else {
                        var t = new System.Windows.Forms.Timer { Interval = 45 };
                        t.Tick += delegate {
                            t.Stop(); t.Dispose();
                            if (!shell.IsDisposed && shell.ShouldAutoClose()) shell.CloseAnimated();
                        };
                        t.Start();
                    }
                }
            }
        });
        var pt = PointToScreen(new Point(0, Height + 4));
        var area = Screen.FromControl(this).WorkingArea;
        if (pt.Y + popup.Height > area.Bottom) pt.Y = Math.Max(area.Top + 6, PointToScreen(new Point(0, -popup.Height - 4)).Y);
        popup.Location = new Point(Math.Max(area.Left + 6, Math.Min(pt.X, area.Right - popup.Width - 6)), Math.Max(area.Top + 6, Math.Min(pt.Y, area.Bottom - popup.Height - 6)));
        popup.Show(FindForm());
    }

    protected override void OnPaint(PaintEventArgs e) {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        float s = Math.Max(1f, g.DpiX / 96f);
        var rect = new RectangleF(0.5f, 0.5f, Width - 1.5f, Height - 1.5f);
        Color bg = open || hover ? AtelierTheme.ControlHover : AtelierTheme.ControlBg;
        Color bd = open ? AtelierTheme.Accent : (hover ? AtelierTheme.AccentSoftBorder : AtelierTheme.ControlBorder);
        using (var br = new SolidBrush(bg))
        using (var pen = new Pen(bd, 1f)) {
            UiDraw.FillRoundRect(g, br, rect, 8f * s);
            UiDraw.DrawRoundRect(g, pen, rect, 8f * s);
        }

        int pad = Math.Max(4, (int)Math.Round(5f * s));
        int thumbH = Math.Max(14, Height - pad * 2);
        int thumbW = (int)Math.Round(thumbH * 1.75f);
        var thumbRect = new Rectangle(pad + 1, pad, thumbW, thumbH);
        using (var gp = new GraphicsPath()) {
            float d = Math.Max(4f, 8f * s);
            gp.AddArc(thumbRect.X, thumbRect.Y, d, d, 180, 90);
            gp.AddArc(thumbRect.Right - d, thumbRect.Y, d, d, 270, 90);
            gp.AddArc(thumbRect.Right - d, thumbRect.Bottom - d, d, d, 0, 90);
            gp.AddArc(thumbRect.X, thumbRect.Bottom - d, d, d, 90, 90);
            gp.CloseFigure();
            var st = g.Save();
            g.SetClip(gp);
            if (paintThumb != null) paintThumb(selectedIndex, g, thumbRect);
            g.Restore(st);
            using (var rim = new Pen(AtelierTheme.CardBorder, 1f)) g.DrawPath(rim, gp);
        }

        string label = !string.IsNullOrEmpty(customLabel) ? customLabel : ((selectedIndex >= 0 && selectedIndex < items.Count) ? items[selectedIndex] : "");
        int textLeft = thumbRect.Right + (int)Math.Round(8f * s);
        int textRightSpace = (int)Math.Round(30f * s);
        var tr = new Rectangle(textLeft, 0, Math.Max(20, Width - textLeft - textRightSpace), Height);
        TextRenderer.DrawText(g, label, Font, tr, AtelierTheme.Ink, TextFormatFlags.VerticalCenter | TextFormatFlags.Left | TextFormatFlags.EndEllipsis);

        float gx = Width - 22f * s, gy = Height / 2f - 4f * s, sz = 3f * s, sp = 5f * s;
        using (var gb = new SolidBrush(open ? AtelierTheme.Accent : AtelierTheme.Muted)) {
            g.FillRectangle(gb, gx, gy, sz, sz);
            g.FillRectangle(gb, gx + sp, gy, sz, sz);
            g.FillRectangle(gb, gx, gy + sp, sz, sz);
            g.FillRectangle(gb, gx + sp, gy + sp, sz, sz);
        }
    }

    internal sealed class VisualGalleryPopup : Form {
        readonly List<string> list;
        readonly int cols;
        readonly string titleText;
        readonly bool showPreview;
        readonly Action<int, Graphics, Rectangle> paintThumb;
        readonly Action<int, bool> onPick;
        readonly Action onClosed;
        readonly float s;
        readonly int cardW, cardH, gap, pad, headerH;
        int current;
        bool previewOn;
        int hoverIdx = -1;
        bool hoverClose, hoverPreview;
        int scrollY;

        public VisualGalleryPopup(Control anchor, List<string> items, int selected, int columns, string title, bool showPreviewToggle, bool initialPreviewOn, Action<int, Graphics, Rectangle> thumbPainter, Action<int, bool> pickCb, Action closedCb) {
            list = items; current = selected; cols = columns; titleText = title;
            showPreview = showPreviewToggle; previewOn = initialPreviewOn;
            paintThumb = thumbPainter; onPick = pickCb; onClosed = closedCb;
            Font = anchor.Font;
            FormBorderStyle = FormBorderStyle.None;
            StartPosition = FormStartPosition.Manual;
            ShowInTaskbar = false;
            TopMost = true;
            DoubleBuffered = true;
            BackColor = AtelierTheme.WindowBg;

            s = Math.Max(1f, anchor.DeviceDpi / 96f);
            cardW = (int)Math.Round((cols <= 4 ? 114 : 116) * s);
            cardH = (int)Math.Round((cols <= 4 ? 78 : 82) * s);
            gap = (int)Math.Round(8 * s);
            pad = (int)Math.Round(12 * s);
            headerH = (int)Math.Round(42 * s);

            int rows = (int)Math.Ceiling(list.Count / (double)cols);
            var area = Screen.FromControl(anchor).WorkingArea;
            int desiredW = pad * 2 + cols * cardW + (cols - 1) * gap;
            int desiredH = headerH + pad + rows * cardH + Math.Max(0, rows - 1) * gap + pad;
            Width = Math.Min(desiredW, area.Width - 20);
            Height = Math.Min(desiredH, area.Height - 24);

            int innerH = Height - headerH - pad;
            int curRow = current / cols;
            int curTop = curRow * (cardH + gap);
            int maxScroll = Math.Max(0, TotalContentHeight - innerH);
            if (maxScroll > 0 && curTop > innerH - cardH) scrollY = Math.Min(maxScroll, curTop - cardH);

            Deactivate += delegate { Close(); };
            FormClosed += delegate { onClosed(); };
        }

        protected override void OnHandleCreated(EventArgs e) {
            base.OnHandleCreated(e);
            DwmHelper.TryStyleWindow(Handle, AtelierTheme.IsLight, AtelierTheme.CardBorder);
        }

        int TotalContentHeight {
            get {
                int rows = (int)Math.Ceiling(list.Count / (double)cols);
                return rows * cardH + Math.Max(0, rows - 1) * gap;
            }
        }

        Rectangle CloseBtnRect {
            get { int sz = (int)Math.Round(26 * s); return new Rectangle(Width - pad - sz, (headerH - sz) / 2, sz, sz); }
        }
        Rectangle PreviewPillRect {
            get {
                int pw = (int)Math.Round(104 * s), ph = (int)Math.Round(24 * s);
                return new Rectangle(CloseBtnRect.Left - pw - (int)Math.Round(8 * s), (headerH - ph) / 2, pw, ph);
            }
        }

        int CardIndexAt(Point pt) {
            if (pt.Y < headerH || pt.Y > Height - pad / 2) return -1;
            int rx = pt.X - pad;
            int ry = pt.Y - headerH + scrollY;
            if (rx < 0 || ry < 0) return -1;
            int col = rx / (cardW + gap);
            int row = ry / (cardH + gap);
            if (col < 0 || col >= cols) return -1;
            if ((rx % (cardW + gap)) > cardW || (ry % (cardH + gap)) > cardH) return -1;
            int idx = row * cols + col;
            return idx >= 0 && idx < list.Count ? idx : -1;
        }

        protected override void OnMouseWheel(MouseEventArgs e) {
            base.OnMouseWheel(e);
            int innerH = Height - headerH - pad;
            int maxScroll = Math.Max(0, TotalContentHeight - innerH);
            if (maxScroll <= 0) return;
            scrollY = Math.Max(0, Math.Min(maxScroll, scrollY - Math.Sign(e.Delta) * (int)(cardH * 0.65f)));
            Invalidate();
        }

        protected override void OnMouseMove(MouseEventArgs e) {
            int idx = CardIndexAt(e.Location);
            bool hc = CloseBtnRect.Contains(e.Location);
            bool hp = showPreview && PreviewPillRect.Contains(e.Location);
            if (idx != hoverIdx || hc != hoverClose || hp != hoverPreview) {
                hoverIdx = idx; hoverClose = hc; hoverPreview = hp;
                Cursor = (idx >= 0 || hc || hp) ? Cursors.Hand : Cursors.Default;
                Invalidate();
            }
            base.OnMouseMove(e);
        }

        protected override void OnMouseLeave(EventArgs e) {
            if (hoverIdx != -1 || hoverClose || hoverPreview) {
                hoverIdx = -1; hoverClose = false; hoverPreview = false; Invalidate();
            }
            base.OnMouseLeave(e);
        }

        protected override void OnMouseClick(MouseEventArgs e) {
            base.OnMouseClick(e);
            if (e.Button != MouseButtons.Left) return;
            if (CloseBtnRect.Contains(e.Location)) { Close(); return; }
            if (showPreview && PreviewPillRect.Contains(e.Location)) { previewOn = !previewOn; Invalidate(); return; }
            int idx = CardIndexAt(e.Location);
            if (idx >= 0) {
                current = idx;
                Invalidate();
                onPick(idx, previewOn);
            }
        }

        protected override void OnPaint(PaintEventArgs e) {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            using (var bg = new SolidBrush(AtelierTheme.WindowBg)) g.FillRectangle(bg, ClientRectangle);

            using (var hbg = new SolidBrush(AtelierTheme.RailBg)) g.FillRectangle(hbg, 0, 0, Width, headerH);
            using (var div = new Pen(AtelierTheme.CardBorder, 1f)) g.DrawLine(div, 0, headerH - 1, Width, headerH - 1);
            using (var tf = new Font("Microsoft YaHei UI", 9.5f, FontStyle.Bold)) {
                int rightLimit = showPreview ? PreviewPillRect.Left - 8 : CloseBtnRect.Left - 8;
                TextRenderer.DrawText(g, titleText, tf, new Rectangle(pad, 0, Math.Max(60, rightLimit - pad), headerH), AtelierTheme.Ink, TextFormatFlags.VerticalCenter | TextFormatFlags.Left | TextFormatFlags.EndEllipsis);
            }

            if (showPreview) {
                var pr = PreviewPillRect;
                var prf = new RectangleF(pr.X, pr.Y, pr.Width, pr.Height);
                using (var pbg = new SolidBrush(previewOn ? AtelierTheme.AccentSoftBg : (hoverPreview ? AtelierTheme.ControlHover : AtelierTheme.ControlBg)))
                using (var pbd = new Pen(previewOn ? AtelierTheme.AccentSoftBorder : AtelierTheme.ControlBorder, 1f)) {
                    UiDraw.FillRoundRect(g, pbg, prf, pr.Height / 2f);
                    UiDraw.DrawRoundRect(g, pbd, prf, pr.Height / 2f);
                }
                float dotSz = 6f * s;
                using (var dbr = new SolidBrush(previewOn ? AtelierTheme.Accent : AtelierTheme.Subtle))
                    g.FillEllipse(dbr, pr.X + 9f * s, pr.Y + (pr.Height - dotSz) / 2f, dotSz, dotSz);
                using (var pf = new Font("Microsoft YaHei UI", 8f))
                    TextRenderer.DrawText(g, "点击即预览", pf, new Rectangle(pr.X + (int)(17 * s), pr.Y, pr.Width - (int)(20 * s), pr.Height), previewOn ? AtelierTheme.Accent : AtelierTheme.Muted, TextFormatFlags.VerticalCenter | TextFormatFlags.Left);
            }

            var cr = CloseBtnRect;
            if (hoverClose) {
                using (var cbg = new SolidBrush(AtelierTheme.ControlHover))
                    UiDraw.FillRoundRect(g, cbg, new RectangleF(cr.X, cr.Y, cr.Width, cr.Height), 6f * s);
            }
            float cs = 10f * s;
            UiDraw.DrawIcon(g, "close", new RectangleF(cr.X + (cr.Width - cs) / 2f, cr.Y + (cr.Height - cs) / 2f, cs, cs), hoverClose ? AtelierTheme.Ink : AtelierTheme.Muted, 1.5f * s);

            int clipTop = headerH + (int)Math.Round(6 * s);
            int innerH = Height - clipTop - pad / 2;
            g.SetClip(new Rectangle(0, clipTop, Width, Math.Max(10, innerH)));
            using (var lf = new Font("Microsoft YaHei UI", 8.2f)) {
                for (int i = 0; i < list.Count; i++) {
                    int row = i / cols, col = i % cols;
                    int x = pad + col * (cardW + gap);
                    int y = clipTop + row * (cardH + gap) - scrollY;
                    if (y + cardH < clipTop || y > Height) continue;

                    bool sel = i == current, hov = i == hoverIdx;
                    var cf = new RectangleF(x + 0.5f, y + 0.5f, cardW - 1f, cardH - 1f);
                    Color cBg = sel ? AtelierTheme.AccentSoftBg : (hov ? AtelierTheme.ControlHover : AtelierTheme.CardBg);
                    Color cBd = sel ? AtelierTheme.Accent : (hov ? AtelierTheme.AccentSoftBorder : AtelierTheme.CardBorder);
                    using (var br = new SolidBrush(cBg))
                    using (var pen = new Pen(cBd, sel ? 1.6f : 1f)) {
                        UiDraw.FillRoundRect(g, br, cf, 9f * s);
                        UiDraw.DrawRoundRect(g, pen, cf, 9f * s);
                    }

                    int tPad = (int)Math.Round(6 * s);
                    int labelH = (int)Math.Round(21 * s);
                    var thumbRect = new Rectangle(x + tPad, y + tPad, cardW - tPad * 2, Math.Max(16, cardH - tPad * 2 - labelH));
                    using (var gp = new GraphicsPath()) {
                        float d = Math.Max(4f, 10f * s);
                        gp.AddArc(thumbRect.X, thumbRect.Y, d, d, 180, 90);
                        gp.AddArc(thumbRect.Right - d, thumbRect.Y, d, d, 270, 90);
                        gp.AddArc(thumbRect.Right - d, thumbRect.Bottom - d, d, d, 0, 90);
                        gp.AddArc(thumbRect.X, thumbRect.Bottom - d, d, d, 90, 90);
                        gp.CloseFigure();
                        var st = g.Save();
                        g.SetClip(gp);
                        if (paintThumb != null) paintThumb(i, g, thumbRect);
                        g.Restore(st);
                        using (var trim = new Pen(Color.FromArgb(45, AtelierTheme.Ink), 1f)) g.DrawPath(trim, gp);
                    }

                    if (sel) {
                        float ds = 6f * s;
                        using (var dot = new SolidBrush(AtelierTheme.Accent))
                            g.FillEllipse(dot, thumbRect.Right - ds - 4f * s, thumbRect.Y + 4f * s, ds, ds);
                    }

                    TextRenderer.DrawText(g, list[i], lf, new Rectangle(x + 3, thumbRect.Bottom + 2, cardW - 6, labelH),
                        sel ? AtelierTheme.Accent : AtelierTheme.Ink, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
                }
            }
            if (TotalContentHeight > innerH) {
                float thumbH = Math.Max(22f * s, innerH * ((float)innerH / TotalContentHeight));
                float maxScroll = TotalContentHeight - innerH;
                float thumbY = clipTop + (innerH - thumbH) * (scrollY / Math.Max(1f, maxScroll));
                using (var sb = new SolidBrush(AtelierTheme.ControlBorder))
                    UiDraw.FillRoundRect(g, sb, new RectangleF(Width - 6f * s, thumbY, 3f * s, thumbH), 1.5f * s);
            }
            g.ResetClip();
            using (var bd = new Pen(AtelierTheme.CardBorder, 1f))
                g.DrawRectangle(bd, 0, 0, Width - 1, Height - 1);
        }
    }
}

sealed class AtelierSlider : Control {
    int val, min, max = 100;
    bool dragging, hover;
    public event Action<int> ValueChanged;
    public int Value {
        get { return val; }
        set {
            int c = Math.Max(min, Math.Min(max, value));
            if (val == c) return;
            val = c;
            Invalidate();
            if (ValueChanged != null) ValueChanged(val);
        }
    }
    public AtelierSlider(int minimum, int maximum, int initial) {
        min = minimum; max = maximum; val = Math.Max(min, Math.Min(max, initial));
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.SupportsTransparentBackColor | ControlStyles.ResizeRedraw, true);
        DoubleBuffered = true;
        Cursor = Cursors.Hand;
        BackColor = Color.Transparent;
    }
    void UpdateFromX(int x) {
        float s = Math.Max(1f, DeviceDpi / 96f);
        float pad = 9f * s;
        float ratio = Math.Max(0f, Math.Min(1f, (x - pad) / Math.Max(1f, Width - pad * 2f)));
        Value = (int)Math.Round(min + ratio * (max - min));
    }
    protected override void OnMouseEnter(EventArgs e) { hover = true; Invalidate(); base.OnMouseEnter(e); }
    protected override void OnMouseLeave(EventArgs e) { hover = false; Invalidate(); base.OnMouseLeave(e); }
    protected override void OnMouseDown(MouseEventArgs e) { if (e.Button == MouseButtons.Left) { dragging = true; Capture = true; UpdateFromX(e.X); } base.OnMouseDown(e); }
    protected override void OnMouseMove(MouseEventArgs e) { if (dragging) UpdateFromX(e.X); base.OnMouseMove(e); }
    protected override void OnMouseUp(MouseEventArgs e) { dragging = false; Capture = false; Invalidate(); base.OnMouseUp(e); }

    protected override void OnPaint(PaintEventArgs e) {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        float s = Math.Max(1f, g.DpiX / 96f);
        float pad = 9f * s;
        float trackH = 3.2f * s;
        float cy = Height / 2f;
        float span = Math.Max(1f, Width - pad * 2f);
        float ratio = max == min ? 0f : (float)(val - min) / (max - min);
        float knobX = pad + span * ratio;

        using (var bg = new SolidBrush(AtelierTheme.ControlBorder))
            UiDraw.FillRoundRect(g, bg, new RectangleF(pad, cy - trackH / 2f, span, trackH), trackH / 2f);
        if (ratio > 0.001f) {
            using (var fg = new SolidBrush(AtelierTheme.Accent))
                UiDraw.FillRoundRect(g, fg, new RectangleF(pad, cy - trackH / 2f, span * ratio, trackH), trackH / 2f);
        }

        float r = (dragging || hover ? 7f : 6f) * s;
        using (var halo = new SolidBrush(Color.FromArgb(dragging ? 50 : (hover ? 28 : 0), AtelierTheme.Accent)))
            g.FillEllipse(halo, knobX - r * 1.65f, cy - r * 1.65f, r * 3.3f, r * 3.3f);
        using (var fill = new SolidBrush(AtelierTheme.CardBg))
        using (var ring = new Pen(AtelierTheme.Accent, 2.2f * s)) {
            g.FillEllipse(fill, knobX - r, cy - r, r * 2f, r * 2f);
            g.DrawEllipse(ring, knobX - r, cy - r, r * 2f, r * 2f);
        }
    }
}

sealed class AtelierColorBar : Control {
    readonly string[] palette;
    readonly string[] names;
    readonly ToolTip tip = new ToolTip();
    string current;
    int hoverIdx = -1;
    public event Action<string> ColorSelected;

    public string CurrentColor {
        get { return current; }
        set { current = value; Invalidate(); }
    }
    public AtelierColorBar(string[] hexes, string[] labels, string initial) {
        palette = hexes; names = labels; current = initial;
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.SupportsTransparentBackColor | ControlStyles.ResizeRedraw, true);
        DoubleBuffered = true;
        Cursor = Cursors.Hand;
        BackColor = Color.Transparent;
    }
    protected override void Dispose(bool disposing) {
        if (disposing) tip.Dispose();
        base.Dispose(disposing);
    }
    int HitTest(Point pt) {
        float step = (float)Width / palette.Length;
        int idx = (int)(pt.X / step);
        if (idx >= 0 && idx < palette.Length) return idx;
        return -1;
    }
    protected override void OnMouseMove(MouseEventArgs e) {
        int idx = HitTest(e.Location);
        if (idx != hoverIdx) {
            hoverIdx = idx;
            if (idx >= 0 && idx < names.Length) tip.SetToolTip(this, names[idx] + "  " + palette[idx]);
            else tip.SetToolTip(this, "");
            Invalidate();
        }
        base.OnMouseMove(e);
    }
    protected override void OnMouseLeave(EventArgs e) { hoverIdx = -1; Invalidate(); base.OnMouseLeave(e); }
    protected override void OnMouseClick(MouseEventArgs e) {
        base.OnMouseClick(e);
        if (e.Button != MouseButtons.Left) return;
        int idx = HitTest(e.Location);
        if (idx >= 0 && idx < palette.Length) {
            current = palette[idx];
            Invalidate();
            if (ColorSelected != null) ColorSelected(current);
        }
    }

    protected override void OnPaint(PaintEventArgs e) {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        float s = Math.Max(1f, g.DpiX / 96f);
        float step = (float)Width / palette.Length;
        float cy = Height / 2f;
        float d = Math.Min(19f * s, step - 9f * s);
        for (int i = 0; i < palette.Length; i++) {
            float cx = i * step + step / 2f;
            Color c = ColorTranslator.FromHtml(palette[i]);
            bool sel = string.Equals(palette[i], current, StringComparison.OrdinalIgnoreCase);
            bool hov = i == hoverIdx;
            if (sel || hov) {
                float od = d + 6f * s;
                using (var ring = new Pen(sel ? AtelierTheme.Accent : AtelierTheme.ControlBorder, sel ? 1.8f * s : 1.2f * s))
                    g.DrawEllipse(ring, cx - od / 2f, cy - od / 2f, od, od);
            }
            using (var br = new SolidBrush(c))
            using (var bd = new Pen(Color.FromArgb(48, AtelierTheme.Ink), 1f)) {
                g.FillEllipse(br, cx - d / 2f, cy - d / 2f, d, d);
                g.DrawEllipse(bd, cx - d / 2f, cy - d / 2f, d, d);
            }
        }
    }
}

sealed class AtelierTextBox : Control {
    readonly TextBox inner;
    bool focused;
    public override string Text { get { return inner.Text; } set { inner.Text = value; } }
    public int MaxLength { get { return inner.MaxLength; } set { inner.MaxLength = value; } }

    public AtelierTextBox() {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.SupportsTransparentBackColor | ControlStyles.ResizeRedraw, true);
        DoubleBuffered = true;
        BackColor = Color.Transparent;
        inner = new TextBox {
            BorderStyle = BorderStyle.None,
            BackColor = AtelierTheme.ControlBg,
            ForeColor = AtelierTheme.Ink
        };
        inner.GotFocus += delegate { focused = true; Invalidate(); };
        inner.LostFocus += delegate { focused = false; Invalidate(); };
        Controls.Add(inner);
        Resize += delegate { LayoutInner(); };
        FontChanged += delegate { inner.Font = Font; LayoutInner(); };
    }
    void LayoutInner() {
        int px = (int)Math.Round(12 * Math.Max(1f, DeviceDpi / 96f));
        int th = inner.PreferredHeight;
        inner.Bounds = new Rectangle(px, Math.Max(2, (Height - th) / 2), Math.Max(20, Width - px * 2), th);
    }
    protected override void OnPaint(PaintEventArgs e) {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        float s = Math.Max(1f, g.DpiX / 96f);
        var rect = new RectangleF(0.5f, 0.5f, Width - 1.5f, Height - 1.5f);
        using (var bg = new SolidBrush(AtelierTheme.ControlBg))
        using (var bd = new Pen(focused ? AtelierTheme.Accent : AtelierTheme.ControlBorder, 1f)) {
            UiDraw.FillRoundRect(g, bg, rect, 8f * s);
            UiDraw.DrawRoundRect(g, bd, rect, 8f * s);
        }
    }
}

sealed class AtelierNumericCard : Control {
    readonly int min, max;
    readonly string caption;
    int val;
    bool hoverUp, hoverDown, hoverCard;
    public event Action<int> ValueChanged;
    public int Value {
        get { return val; }
        set {
            int next = value;
            if (next < min) next = max;
            if (next > max) next = min;
            if (val == next) return;
            val = next;
            Invalidate();
            if (ValueChanged != null) ValueChanged(val);
        }
    }

    public AtelierNumericCard(string label, int minimum, int maximum, int initial) {
        caption = label; min = minimum; max = maximum;
        val = Math.Max(min, Math.Min(max, initial));
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.SupportsTransparentBackColor | ControlStyles.Selectable | ControlStyles.ResizeRedraw, true);
        DoubleBuffered = true;
        Cursor = Cursors.Hand;
        BackColor = Color.Transparent;
    }

    protected override void OnMouseWheel(MouseEventArgs e) {
        base.OnMouseWheel(e);
        if (!Enabled) return;
        Value = val + (e.Delta > 0 ? 1 : -1);
    }
    protected override void OnMouseMove(MouseEventArgs e) {
        hoverCard = true;
        bool up = e.Y < Height * 0.34f;
        bool dn = e.Y > Height * 0.66f;
        if (up != hoverUp || dn != hoverDown) { hoverUp = up; hoverDown = dn; Invalidate(); }
        base.OnMouseMove(e);
    }
    protected override void OnMouseLeave(EventArgs e) { hoverCard = hoverUp = hoverDown = false; Invalidate(); base.OnMouseLeave(e); }
    protected override void OnMouseClick(MouseEventArgs e) {
        base.OnMouseClick(e);
        if (!Enabled || e.Button != MouseButtons.Left) return;
        Focus();
        if (e.Y < Height * 0.45f) Value = val + 1;
        else if (e.Y > Height * 0.55f) Value = val - 1;
    }
    protected override void OnKeyDown(KeyEventArgs e) {
        base.OnKeyDown(e);
        if (!Enabled) return;
        if (e.KeyCode == Keys.Up) { Value = val + 1; e.Handled = true; }
        else if (e.KeyCode == Keys.Down) { Value = val - 1; e.Handled = true; }
    }

    protected override void OnPaint(PaintEventArgs e) {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
        float s = Math.Max(1f, g.DpiX / 96f);
        var rect = new RectangleF(0.5f, 0.5f, Width - 1.5f, Height - 1.5f);
        Color bd = Focused ? AtelierTheme.Accent : (hoverCard && Enabled ? AtelierTheme.AccentSoftBorder : AtelierTheme.ControlBorder);
        using (var bg = new SolidBrush(AtelierTheme.ControlBg))
        using (var pen = new Pen(bd, 1f)) {
            UiDraw.FillRoundRect(g, bg, rect, 10f * s);
            UiDraw.DrawRoundRect(g, pen, rect, 10f * s);
        }

        if (Enabled && hoverCard) {
            float aw = 5f * s, ah = 3f * s, cx = Width / 2f;
            using (var upPen = new Pen(hoverUp ? AtelierTheme.Accent : AtelierTheme.Subtle, 1.4f * s) { StartCap = LineCap.Round, EndCap = LineCap.Round })
            using (var dnPen = new Pen(hoverDown ? AtelierTheme.Accent : AtelierTheme.Subtle, 1.4f * s) { StartCap = LineCap.Round, EndCap = LineCap.Round }) {
                float uy = 9f * s;
                g.DrawLine(upPen, cx - aw, uy + ah, cx, uy);
                g.DrawLine(upPen, cx, uy, cx + aw, uy + ah);
                float dy = Height - 25f * s;
                g.DrawLine(dnPen, cx - aw, dy, cx, dy + ah);
                g.DrawLine(dnPen, cx, dy + ah, cx + aw, dy);
            }
        }

        using (var numFont = new Font("Segoe UI Light", 21f, FontStyle.Regular))
        using (var capFont = new Font("Microsoft YaHei UI", 8.2f, FontStyle.Regular)) {
            Color fg = Enabled ? AtelierTheme.Ink : AtelierTheme.Subtle;
            TextRenderer.DrawText(g, val.ToString("00"), numFont, new Rectangle(0, (int)(10 * s), Width, (int)(44 * s)), fg, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            TextRenderer.DrawText(g, caption, capFont, new Rectangle(0, Height - (int)(22 * s), Width, (int)(18 * s)), AtelierTheme.Muted, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        }
    }
}

sealed class DurationStepper : Panel {
    readonly AtelierNumericCard[] cards = new AtelierNumericCard[3];
    bool updating;
    public event EventHandler ValueChanged;

    public DurationStepper(DateTime initial) {
        BackColor = AtelierTheme.CardBg;
        Size = new Size(316, 86);
        string[] labels = { "小时", "分钟", "秒钟" };
        int[] maxes = { 23, 59, 59 };
        for (int i = 0; i < 3; i++) {
            var card = new AtelierNumericCard(labels[i], 0, maxes[i], 0) {
                Bounds = new Rectangle(i * 110, 0, 96, 86)
            };
            card.ValueChanged += delegate {
                if (!updating && ValueChanged != null) ValueChanged(this, EventArgs.Empty);
            };
            cards[i] = card;
            Controls.Add(card);
        }
        Value = initial;
    }

    public DateTime Value {
        get { return DateTime.Today.AddHours(cards[0].Value).AddMinutes(cards[1].Value).AddSeconds(cards[2].Value); }
        set {
            updating = true;
            cards[0].Value = value.Hour;
            cards[1].Value = value.Minute;
            cards[2].Value = value.Second;
            updating = false;
            if (ValueChanged != null) ValueChanged(this, EventArgs.Empty);
        }
    }

    protected override void OnEnabledChanged(EventArgs e) {
        base.OnEnabledChanged(e);
        foreach (var c in cards) c.Enabled = Enabled;
    }
}

// ============================================================================
// 5. 正计时时间节点（计次）列表 & 闹钟卡片列表
// ============================================================================
sealed class LapListPanel : Panel {
    readonly List<TimeSpan> laps;
    int scrollY;

    public LapListPanel(List<TimeSpan> lapSource) {
        laps = lapSource;
        DoubleBuffered = true;
        BackColor = AtelierTheme.CardBg;
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
    }

    public void RefreshLaps() {
        scrollY = 0;
        Invalidate();
    }

    static string FormatLap(TimeSpan ts) {
        long ms = Math.Max(0, (long)Math.Floor(ts.TotalMilliseconds));
        long sec = ms / 1000;
        return string.Format("{0:00}:{1:00}:{2:00}.{3:000}", sec / 3600, (sec / 60) % 60, sec % 60, ms % 1000);
    }

    protected override void OnMouseWheel(MouseEventArgs e) {
        base.OnMouseWheel(e);
        float s = Math.Max(1f, DeviceDpi / 96f);
        int rowH = (int)Math.Round(34 * s);
        int maxScroll = Math.Max(0, laps.Count * rowH - Height);
        if (maxScroll <= 0) return;
        scrollY = Math.Max(0, Math.Min(maxScroll, scrollY - Math.Sign(e.Delta) * rowH));
        Invalidate();
    }

    protected override void OnPaint(PaintEventArgs e) {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
        float s = Math.Max(1f, g.DpiX / 96f);
        using (var bg = new SolidBrush(AtelierTheme.CardBg)) g.FillRectangle(bg, ClientRectangle);

        if (laps.Count == 0) {
            using (var f = new Font("Microsoft YaHei UI", 9f))
                TextRenderer.DrawText(g, "暂无时间节点 · 计时中点击「记节点」记录此刻", f, ClientRectangle, AtelierTheme.Subtle, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            return;
        }

        int rowH = (int)Math.Round(34 * s);
        using (var idxFont = new Font("Consolas", 9f, FontStyle.Bold))
        using (var valFont = new Font("Consolas", 10.5f))
        using (var subFont = new Font("Microsoft YaHei UI", 8.5f))
        using (var sep = new Pen(AtelierTheme.CardBorder, 1f)) {
            int pos = 0;
            for (int idx = laps.Count - 1; idx >= 0; idx--) {
                int y = pos * rowH - scrollY;
                pos++;
                if (y + rowH < 0 || y > Height) continue;
                TimeSpan total = laps[idx];
                TimeSpan delta = idx == 0 ? total : (total - laps[idx - 1]);
                if (delta < TimeSpan.Zero) delta = TimeSpan.Zero;

                var badgeRect = new RectangleF(4 * s, y + 6 * s, 44 * s, 22 * s);
                using (var bbr = new SolidBrush(AtelierTheme.AccentSoftBg))
                    UiDraw.FillRoundRect(g, bbr, badgeRect, 6f * s);
                TextRenderer.DrawText(g, string.Format("#{0:00}", idx + 1), idxFont, Rectangle.Round(badgeRect), AtelierTheme.Accent, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);

                TextRenderer.DrawText(g, "分段  +" + FormatLap(delta), subFont,
                    new Rectangle((int)(60 * s), y, (int)(220 * s), rowH), AtelierTheme.Muted, TextFormatFlags.VerticalCenter | TextFormatFlags.Left);

                TextRenderer.DrawText(g, FormatLap(total), valFont,
                    new Rectangle(Width - (int)(175 * s), y, (int)(160 * s), rowH), AtelierTheme.Ink, TextFormatFlags.VerticalCenter | TextFormatFlags.Right);

                if (idx > 0) g.DrawLine(sep, 4 * s, y + rowH - 1, Width - 14 * s, y + rowH - 1);
            }
        }
        int totalH = laps.Count * rowH;
        if (totalH > Height) {
            float thumbH = Math.Max(18f * s, Height * ((float)Height / totalH));
            float thumbY = (Height - thumbH) * ((float)scrollY / Math.Max(1, totalH - Height));
            using (var sb = new SolidBrush(AtelierTheme.ControlBorder))
                UiDraw.FillRoundRect(g, sb, new RectangleF(Width - 5f * s, thumbY, 3f * s, thumbH), 1.5f * s);
        }
    }
}

sealed class AlarmCardList : Panel {
    readonly List<AlarmEntry> source;
    readonly Action<int, bool> onToggle;
    readonly Action<int> onEdit;
    readonly Action<int> onDelete;

    public AlarmCardList(List<AlarmEntry> alarms, Action<int, bool> toggle, Action<int> edit, Action<int> delete) {
        source = alarms; onToggle = toggle; onEdit = edit; onDelete = delete;
        AutoScroll = true;
        DoubleBuffered = true;
        BackColor = AtelierTheme.WindowBg;
    }

    public void Rebuild(float scale) {
        SuspendLayout();
        Controls.Clear();
        if (source.Count == 0) {
            Invalidate();
            ResumeLayout();
            return;
        }
        int pad = (int)Math.Round(2 * scale);
        int cardH = (int)Math.Round(70 * scale);
        int gap = (int)Math.Round(10 * scale);
        int innerW = ClientSize.Width - (source.Count * (cardH + gap) > ClientSize.Height ? (int)Math.Round(22 * scale) : pad * 2);
        for (int i = 0; i < source.Count; i++) {
            int idx = i;
            var item = new AlarmRowCard(source[i], scale,
                delegate(bool en) { onToggle(idx, en); },
                delegate { onEdit(idx); },
                delegate { onDelete(idx); }) {
                Bounds = new Rectangle(pad, pad + i * (cardH + gap), Math.Max(200, innerW), cardH)
            };
            Controls.Add(item);
        }
        Invalidate();
        ResumeLayout();
    }

    protected override void OnPaint(PaintEventArgs e) {
        base.OnPaint(e);
        if (source.Count > 0) return;
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        float s = Math.Max(1f, g.DpiX / 96f);
        var box = new RectangleF(1, 1, Width - 2, Height - 2);
        using (var bg = new SolidBrush(AtelierTheme.CardBg))
        using (var pen = new Pen(AtelierTheme.CardBorder, 1f) { DashStyle = DashStyle.Dash }) {
            UiDraw.FillRoundRect(g, bg, box, 12f * s);
            UiDraw.DrawRoundRect(g, pen, box, 12f * s);
        }
        float iconSz = 34f * s;
        UiDraw.DrawIcon(g, "alarm", new RectangleF((Width - iconSz) / 2f, Height * 0.34f - iconSz / 2f, iconSz, iconSz), AtelierTheme.Subtle, 1.5f * s);
        using (var f1 = new Font("Microsoft YaHei UI", 10f))
        using (var f2 = new Font("Microsoft YaHei UI", 8.5f)) {
            TextRenderer.DrawText(g, "暂无闹钟", f1, new Rectangle(0, (int)(Height * 0.49f), Width, (int)(26 * s)), AtelierTheme.Muted, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            TextRenderer.DrawText(g, "点击右上角「添加闹钟」，在重要时刻轻声提醒", f2, new Rectangle(0, (int)(Height * 0.61f), Width, (int)(24 * s)), AtelierTheme.Subtle, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        }
    }

    sealed class AlarmRowCard : Panel {
        readonly AlarmEntry entry;
        bool hover;

        public AlarmRowCard(AlarmEntry alarm, float dpiScale, Action<bool> toggle, Action edit, Action delete) {
            entry = alarm;
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            DoubleBuffered = true;
            BackColor = AtelierTheme.WindowBg;

            var sw = new AtelierToggle {
                CompactSwitchOnly = true,
                Checked = alarm.Enabled,
                Size = new Size((int)Math.Round(44 * dpiScale), (int)Math.Round(28 * dpiScale)),
                Anchor = AnchorStyles.Right | AnchorStyles.Top
            };
            sw.CheckedChanged += delegate(bool b) { toggle(b); Invalidate(); };

            var editBtn = new AtelierButton {
                Variant = ButtonVariant.Ghost, IconKind = "edit",
                Size = new Size((int)Math.Round(30 * dpiScale), (int)Math.Round(30 * dpiScale)),
                Anchor = AnchorStyles.Right | AnchorStyles.Top
            };
            editBtn.Click += delegate { edit(); };

            var delBtn = new AtelierButton {
                Variant = ButtonVariant.DangerGhost, IconKind = "trash",
                Size = new Size((int)Math.Round(30 * dpiScale), (int)Math.Round(30 * dpiScale)),
                Anchor = AnchorStyles.Right | AnchorStyles.Top
            };
            delBtn.Click += delegate { delete(); };

            Controls.Add(sw); Controls.Add(editBtn); Controls.Add(delBtn);

            Resize += delegate {
                int cy = Height / 2;
                delBtn.Location = new Point(Width - (int)Math.Round(44 * dpiScale), cy - delBtn.Height / 2);
                editBtn.Location = new Point(delBtn.Left - (int)Math.Round(34 * dpiScale), cy - editBtn.Height / 2);
                sw.Location = new Point(editBtn.Left - (int)Math.Round(56 * dpiScale), cy - sw.Height / 2);
            };
            MouseEnter += delegate { hover = true; Invalidate(); };
            MouseLeave += delegate { hover = false; Invalidate(); };
            DoubleClick += delegate { edit(); };
        }

        protected override void OnPaintBackground(PaintEventArgs e) {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            using (var winBg = new SolidBrush(AtelierTheme.WindowBg)) g.FillRectangle(winBg, ClientRectangle);
            float s = Math.Max(1f, g.DpiX / 96f);
            var rect = new RectangleF(0.5f, 0.5f, Width - 1.5f, Height - 1.5f);
            using (var bg = new SolidBrush(hover ? UiDraw.Blend(AtelierTheme.CardBg, AtelierTheme.ControlHover, 0.45f) : AtelierTheme.CardBg))
                UiDraw.FillRoundRect(g, bg, rect, 11f * s);
        }

        protected override void OnPaint(PaintEventArgs e) {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
            float s = Math.Max(1f, g.DpiX / 96f);
            var rect = new RectangleF(0.5f, 0.5f, Width - 1.5f, Height - 1.5f);
            using (var bd = new Pen(hover ? AtelierTheme.AccentSoftBorder : AtelierTheme.CardBorder, 1f))
                UiDraw.DrawRoundRect(g, bd, rect, 11f * s);

            if (entry.Enabled) {
                using (var bar = new SolidBrush(AtelierTheme.Accent))
                    UiDraw.FillRoundRect(g, bar, new RectangleF(6f * s, Height * 0.24f, 3f * s, Height * 0.52f), 1.5f * s);
            }

            Color timeFg = entry.Enabled ? AtelierTheme.Ink : AtelierTheme.Subtle;
            Color msgFg = entry.Enabled ? AtelierTheme.Muted : AtelierTheme.Subtle;
            using (var timeFont = new Font("Segoe UI Light", 20f))
            using (var tagFont = new Font("Microsoft YaHei UI", 8f))
            using (var msgFont = new Font("Microsoft YaHei UI", 9.5f)) {
                TextRenderer.DrawText(g, entry.Next.ToString("HH:mm"), timeFont,
                    new Rectangle((int)(20 * s), 0, (int)(92 * s), Height), timeFg,
                    TextFormatFlags.VerticalCenter | TextFormatFlags.Left);

                string badge = entry.Daily ? "每天" : "一次";
                var badgeRect = new RectangleF(118f * s, (Height - 22f * s) / 2f, 44f * s, 22f * s);
                Color badgeBg = entry.Enabled ? AtelierTheme.AccentSoftBg : AtelierTheme.ControlBg;
                Color badgeFg = entry.Enabled ? AtelierTheme.Accent : AtelierTheme.Subtle;
                using (var bbr = new SolidBrush(badgeBg)) UiDraw.FillRoundRect(g, bbr, badgeRect, 11f * s);
                TextRenderer.DrawText(g, badge, tagFont, Rectangle.Round(badgeRect), badgeFg, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);

                int msgLeft = (int)(174 * s);
                int msgW = Math.Max(40, Width - msgLeft - (int)(168 * s));
                string msg = string.IsNullOrWhiteSpace(entry.Message) ? "闹钟提醒" : entry.Message;
                TextRenderer.DrawText(g, msg, msgFont, new Rectangle(msgLeft, 0, msgW, Height), msgFg,
                    TextFormatFlags.VerticalCenter | TextFormatFlags.Left | TextFormatFlags.EndEllipsis);
            }
        }
    }
}

// ============================================================================
// 6. 主程序：桌面悬浮小时钟
// ============================================================================
public class DeskClock : Form {
    readonly string config;
    Preferences p = new Preferences();
    readonly Stopwatch watch = new Stopwatch();
    readonly Stopwatch elapsed = Stopwatch.StartNew();
    readonly List<TimeSpan> laps = new List<TimeSpan>();
    TimeSpan deadline;
    DateTime anchorUtc, lastSync, lastHour, lastPanelClosed = DateTime.MinValue;
    TimeSpan anchorAt, nextSync;
    bool fetching;
    string source = "", syncStatus = "等待首次校时";
    Label syncTitleLabel, syncDetailLabel;
    Panel syncDotPanel;
    NotifyIcon tray;
    MenuTab menuTab;
    Icon trayBadge;
    bool closing, hiddenToTray, hideTipShown;
    ToolStripMenuItem trayToggleHideItem;
    AlarmCardList alarmCards;
    LapListPanel lapPanel;
    Label alarmCountLabel;
    readonly Queue<Action> notices = new Queue<Action>();
    Form notice;
    bool showingPreview;

    static readonly string[] motions = { "静谧浮现", "玻璃流光", "柔光呼吸", "星轨环绕", "水波扩散", "轻盈律动" };
    static readonly string[] screenEffects = {
        "关闭",
        "流光边框", "静谧涟漪", "北欧极光幕", "鎏金流星",
        "微风花瓣", "散景萤火", "天体月晕", "光尘随行",
        "盛典烟花", "霓虹丝带", "水墨晕染", "初雪纷飞",
        "星云脉冲", "蒲公英絮", "浮光气泡", "棱镜光束",
        "矩阵星雨", "蝶影翩跹",
        "环屏呼吸光", "落金纸屑", "光脉律动", "钟摆光影",
        "四角流辉", "琴键微光", "暖阳浮尘", "几何光轮",
        "晨光掠影", "星芒聚散"
    };

    DateTime Now { get { return anchorUtc == DateTime.MinValue ? DateTime.Now : (anchorUtc + (elapsed.Elapsed - anchorAt)).ToLocalTime(); } }
    TimeSpan remaining;
    bool counting, dragging, pressed;
    Point origin, start;
    Rectangle dragBounds;
    int edgeX, edgeY;
    int mode;
    bool full;
    Rectangle floating;

    [DllImport("user32.dll")] static extern bool SetProcessDpiAwarenessContext(IntPtr context);
    [DllImport("user32.dll")] static extern bool SetProcessDPIAware();
    [DllImport("user32.dll")] static extern uint GetDpiForWindow(IntPtr hwnd);
    float WindowScale() {
        try { return Math.Max(1f, GetDpiForWindow(Handle) / 96f); }
        catch (EntryPointNotFoundException) { using (var g = CreateGraphics()) return Math.Max(1f, g.DpiX / 96f); }
    }

    SettingsShell panel;
    AtelierVisualPicker patPickerRef, timeFontPickerRef, dateFontPickerRef;
    Label swDisplay, swMicroDisplay, cdDisplay, swStateLabel, cdStateLabel;
    AtelierButton swAction, swLapBtn, cdAction;
    DurationStepper duration;

    readonly System.Windows.Forms.Timer ticker = new System.Windows.Forms.Timer();
    string previous = "";
    static readonly CultureInfo zh = CultureInfo.GetCultureInfo("zh-CN");
    static readonly string[,] palettes = {
        { "#111318", "#E2E8F0", "#94A3B8", "#60A5FA" },
        { "#FAFBFD", "#181B22", "#64748B", "#2563EB" },
        { "#141D2B", "#C8DCF4", "#98A9BE", "#60A5FA" }
    };
    Color Ink(int i) { return ColorTranslator.FromHtml(i == 0 ? p.Background : p.Foreground); }
    static bool ValidColor(string html) {
        int value;
        return html != null && html.Length == 7 && html[0] == '#' && int.TryParse(html.Substring(1), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out value);
    }
    Font DialFont() {
        try { return new Font(p.Typeface, 14, (FontStyle)((p.Weight & 3) | (p.BoldDigits ? 1 : 0)), GraphicsUnit.Pixel); }
        catch (ArgumentException) { return new Font("Segoe UI", 14, GraphicsUnit.Pixel); }
    }
    Font DateDialFont(float px) {
        try { return new Font(p.DateTypeface, Math.Max(8f, px), (FontStyle)((p.DateWeight & 3) | (p.BoldDate ? 1 : 0)), GraphicsUnit.Pixel); }
        catch (ArgumentException) { return new Font("Segoe UI", Math.Max(8f, px), (FontStyle)(p.BoldDate ? 1 : 0), GraphicsUnit.Pixel); }
    }

    public DeskClock() : this(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "PocketDesktopClock", "settings-v4.xml"), true) { }
    internal DeskClock(string settingsFile) : this(settingsFile, false) { }
    DeskClock(string settingsFile, bool importPrevious) {
        config = settingsFile;
        string readFile = importPrevious && !File.Exists(config) ? Path.Combine(Path.GetDirectoryName(config), "settings.xml") : config;
        try { using (var f = File.OpenRead(readFile)) p = (Preferences)new XmlSerializer(typeof(Preferences)).Deserialize(f); }
        catch (IOException) { } catch (InvalidOperationException) { } catch (UnauthorizedAccessException) { }
        if (p.Alarms == null) p.Alarms = new List<AlarmEntry>();
        if (!p.Migrated) {
            if (p.NextAlarm != DateTime.MinValue) p.Alarms.Add(new AlarmEntry { Enabled = p.Alarm, Daily = p.Daily, Next = p.NextAlarm, Message = p.Message });
            p.Migrated = true; p.Alarm = false;
        }
        p.BackgroundPercent = Math.Max(0, Math.Min(100, p.BackgroundPercent));
        p.Pattern = Math.Max(0, Math.Min(15, p.Pattern));
        p.AlarmMotion = Math.Max(0, Math.Min(motions.Length - 1, p.AlarmMotion));
        p.HourMotion = Math.Max(0, Math.Min(motions.Length - 1, p.HourMotion));
        p.AlarmScreenEffect = Math.Max(0, Math.Min(screenEffects.Length - 1, p.AlarmScreenEffect));
        p.HourScreenEffect = Math.Max(0, Math.Min(screenEffects.Length - 1, p.HourScreenEffect));
        p.Theme = Math.Max(0, Math.Min(2, p.Theme));
        p.Weekday = Math.Max(0, Math.Min(2, p.Weekday));
        p.SizeIndex = Math.Max(0, Math.Min(2, p.SizeIndex));
        if (string.IsNullOrEmpty(p.DateTypeface)) p.DateTypeface = "Segoe UI";
        if (p.DateFontScale <= 0) p.DateFontScale = 100;
        if (p.TimeFontScale <= 0) p.TimeFontScale = 100;
        p.DateFontScale = Math.Max(60, Math.Min(160, p.DateFontScale));
        p.TimeFontScale = Math.Max(65, Math.Min(125, p.TimeFontScale));
        p.DateOffsetX = Math.Max(-60, Math.Min(60, p.DateOffsetX));
        p.DateOffsetY = Math.Max(-20, Math.Min(40, p.DateOffsetY));
        if (p.DefaultDuration <= 0) p.DefaultDuration = p.Duration > 0 ? p.Duration : 1500;
        p.DefaultDuration = Math.Max(1, Math.Min(359999, p.DefaultDuration));
        if (!ValidColor(p.Foreground)) p.Foreground = palettes[p.Theme, 1];
        if (!ValidColor(p.Background)) p.Background = palettes[p.Theme, 0];
        if (p.WidthDip <= 0) p.WidthDip = new int[] { 150, 200, 300 }[p.SizeIndex];
        p.WidthDip = Math.Max(88, Math.Min(8000, p.WidthDip));
        p.Duration = Math.Max(1, Math.Min(359999, p.Duration));
        remaining = TimeSpan.FromSeconds(p.Duration);

        Text = "云边小时钟"; FormBorderStyle = FormBorderStyle.None; DoubleBuffered = true; ShowInTaskbar = false;
        Icon = trayBadge = CreateAppIcon();
        StartPosition = FormStartPosition.Manual;
        ApplyStyle();
        var area = Screen.PrimaryScreen.WorkingArea;
        Location = p.X == int.MinValue ? new Point(area.Right - Width - 28, area.Top + 28) : new Point(p.X, p.Y);
        FitScreen();
        ticker.Interval = 200; ticker.Tick += delegate { UpdateClock(); }; ticker.Start();
        FormClosing += delegate { closing = true; notices.Clear(); if (panel != null && !panel.IsDisposed) panel.CloseImmediate(); p.X = full ? floating.X : Left; p.Y = full ? floating.Y : Top; Save(); ticker.Stop(); };
        Shown += delegate { InitTray(); ApplyStyle(); SyncTime(); if (p.StartInBackground) HideToBackground(false); };
        FormClosed += delegate { ticker.Dispose(); if (tray != null) { tray.Visible = false; tray.ContextMenuStrip.Dispose(); tray.Dispose(); } if (trayBadge != null) { trayBadge.Dispose(); trayBadge = null; } };
    }

    void FitScreen() {
        var a = Screen.FromRectangle(Bounds).WorkingArea;
        Location = new Point(Math.Max(a.Left, Math.Min(Left, a.Right - Width)), Math.Max(a.Top, Math.Min(Top, a.Bottom - Height)));
    }

    sealed class Sample { public DateTime Utc; public string Host; public TimeSpan At; }
    static uint ReadWord(byte[] data, int at) { return ((uint)data[at] << 24) | ((uint)data[at + 1] << 16) | ((uint)data[at + 2] << 8) | data[at + 3]; }
    static DateTime Stamp(byte[] data, int at, DateTime near) {
        var epoch = new DateTime(1900, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        double seconds = ReadWord(data, at) + ReadWord(data, at + 4) / 4294967296.0;
        seconds += 4294967296.0 * Math.Round(((near - epoch).TotalSeconds - seconds) / 4294967296.0);
        return epoch.AddTicks((long)(seconds * TimeSpan.TicksPerSecond));
    }
    Sample NetworkSample() {
        foreach (string host in new[] { "ntp.aliyun.com", "time.windows.com", "time.cloudflare.com" }) {
            try {
                using (var udp = new UdpClient()) {
                    udp.Client.ReceiveTimeout = 2200; udp.Connect(host, 123);
                    var req = new byte[48]; req[0] = 35;
                    ulong stamp = (ulong)((DateTime.UtcNow - new DateTime(1900, 1, 1)).Ticks / TimeSpan.TicksPerSecond) << 32;
                    stamp |= (uint)((DateTime.UtcNow.Ticks % TimeSpan.TicksPerSecond) * 4294967296L / TimeSpan.TicksPerSecond);
                    for (int i = 0; i < 8; i++) req[47 - i] = (byte)(stamp >> (8 * i));
                    var sent = elapsed.Elapsed; udp.Send(req, req.Length);
                    IPEndPoint peer = null; byte[] r = udp.Receive(ref peer); var arrived = elapsed.Elapsed;
                    if (r.Length < 48 || (r[0] & 7) != 4 || (r[0] >> 6) == 3 || r[1] < 1 || r[1] > 15 || ReadWord(r, 40) == 0) continue;
                    if (!req.Skip(40).SequenceEqual(r.Skip(24).Take(8))) continue;
                    var t2 = Stamp(r, 32, DateTime.UtcNow); var t3 = Stamp(r, 40, t2);
                    var transit = (arrived - sent) - (t3 - t2);
                    if (t3 < t2 || transit.TotalMilliseconds < -5 || transit.TotalSeconds > 3) continue;
                    return new Sample { Utc = t3.AddTicks(Math.Max(0, transit.Ticks) / 2), At = arrived, Host = host + " · NTP" };
                }
            } catch (SocketException) { } catch (ArgumentException) { }
        }
        ServicePointManager.SecurityProtocol |= SecurityProtocolType.Tls12;
        foreach (string host in new[] { "www.microsoft.com", "www.cloudflare.com" }) {
            try {
                var req = (HttpWebRequest)WebRequest.Create("https://" + host + "/?clock=" + Guid.NewGuid().ToString("N"));
                req.Method = "HEAD"; req.Timeout = 4000; req.CachePolicy = new System.Net.Cache.RequestCachePolicy(System.Net.Cache.RequestCacheLevel.NoCacheNoStore);
                var sent = elapsed.Elapsed;
                using (var r = (HttpWebResponse)req.GetResponse()) {
                    var at = elapsed.Elapsed; DateTimeOffset dt; int age;
                    if (at - sent > TimeSpan.FromSeconds(4) || (int.TryParse(r.Headers["Age"], out age) && age > 0)) continue;
                    if (DateTimeOffset.TryParse(r.Headers["Date"], CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal, out dt))
                        return new Sample { Utc = dt.UtcDateTime.AddMilliseconds(500 + (at - sent).TotalMilliseconds / 2), At = at, Host = host + " · HTTPS（秒级）" };
                }
            } catch (WebException) { }
        }
        return null;
    }
    async void SyncTime() {
        if (fetching || IsDisposed) return;
        fetching = true; syncStatus = "正在校准网络时间…";
        try {
            Sample s = await Task.Run(() => NetworkSample());
            if (IsDisposed) return;
            if (s != null) { anchorUtc = s.Utc; anchorAt = s.At; lastSync = Now; source = s.Host; syncStatus = "已与网络时间同步"; nextSync = elapsed.Elapsed + TimeSpan.FromMinutes(30); }
            else { syncStatus = source == "" ? "网络不可用，暂用系统时间" : "网络不可用，沿用上次校时"; nextSync = elapsed.Elapsed + TimeSpan.FromMinutes(2); }
        } catch (Exception) { syncStatus = "校时失败，稍后自动重试"; nextSync = elapsed.Elapsed + TimeSpan.FromMinutes(2); }
        finally { fetching = false; }
        if (!IsDisposed) UpdateClock();
    }

    internal static Icon CreateAppIcon() {
        using (var badge = new Bitmap(32, 32, PixelFormat.Format32bppArgb))
        using (var g = Graphics.FromImage(badge)) {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Color.Transparent);
            using (var gp = new GraphicsPath()) {
                float d = 14f;
                gp.AddArc(1.5f, 1.5f, d, d, 180, 90);
                gp.AddArc(30.5f - d, 1.5f, d, d, 270, 90);
                gp.AddArc(30.5f - d, 30.5f - d, d, d, 0, 90);
                gp.AddArc(1.5f, 30.5f - d, d, d, 90, 90);
                gp.CloseFigure();
                using (var bg = new LinearGradientBrush(new PointF(1.5f, 1.5f), new PointF(30.5f, 30.5f), Color.FromArgb(255, 255, 255), Color.FromArgb(237, 242, 250)))
                    g.FillPath(bg, gp);
                using (var rim = new Pen(Color.FromArgb(230, 200, 213, 232), 1f))
                    g.DrawPath(rim, gp);
            }
            using (var dial = new SolidBrush(Color.FromArgb(246, 249, 255)))
                g.FillEllipse(dial, 6.5f, 6.5f, 19f, 19f);
            using (var ring = new Pen(Color.FromArgb(37, 99, 235), 2.1f))
                g.DrawEllipse(ring, 6.5f, 6.5f, 19f, 19f);
            using (var hand = new Pen(Color.FromArgb(30, 41, 59), 2f) { StartCap = LineCap.Round, EndCap = LineCap.Round }) {
                g.DrawLine(hand, 16f, 16f, 12f, 13.7f);
                g.DrawLine(hand, 16f, 16f, 21.5f, 12.8f);
            }
            using (var dot = new SolidBrush(Color.FromArgb(37, 99, 235)))
                g.FillEllipse(dot, 14.4f, 14.4f, 3.2f, 3.2f);
            IntPtr icon = badge.GetHicon();
            try { using (var original = Icon.FromHandle(icon)) return (Icon)original.Clone(); }
            finally { DestroyIcon(icon); }
        }
    }

    void UpdateTrayHideLabel() {
        if (trayToggleHideItem != null) trayToggleHideItem.Text = hiddenToTray ? "显示桌面钟面" : "隐藏到后台";
    }

    void HideToBackground(bool showTip = true) {
        if (full) ToggleFull();
        if (menuTab != null && menuTab.Visible) menuTab.Hide();
        if (panel != null && !panel.IsDisposed) panel.CloseImmediate();
        hiddenToTray = true;
        Hide();
        UpdateTrayHideLabel();
        if (showTip && !hideTipShown && tray != null) {
            hideTipShown = true;
            tray.ShowBalloonTip(2400, "云边小时钟", "已隐藏至系统托盘并驻留后台，闹钟、倒计时与全屏提醒照常运行。", ToolTipIcon.Info);
        }
    }

    void ShowFromBackground() {
        hiddenToTray = false;
        Show();
        FitScreen();
        ApplyStyle();
        Activate();
        UpdateTrayHideLabel();
    }

    void ToggleBackground() {
        if (hiddenToTray || !Visible) ShowFromBackground();
        else HideToBackground(false);
    }

    void InitTray() {
        if (tray != null) return;
        AtelierTheme.Apply(p.InterfaceTheme);
        var menu = new ContextMenuStrip { Renderer = new AtelierMenuRenderer(), ShowImageMargin = true };
        trayToggleHideItem = new ToolStripMenuItem(hiddenToTray ? "显示桌面钟面" : "隐藏到后台", null, delegate { ToggleBackground(); });
        menu.Items.Add(trayToggleHideItem);
        menu.Items.Add("打开时钟设置", null, delegate { OpenPanel(); });
        menu.Items.Add("恢复鼠标操作", null, delegate { p.Pass = false; p.Locked = false; if (panel != null) panel.CloseImmediate(); ShowFromBackground(); OpenPanel(); });
        menu.Items.Add(new ToolStripSeparator());
        menu.Items.Add("退出云边小时钟", null, delegate { Close(); });
        if (trayBadge == null) trayBadge = CreateAppIcon();
        tray = new NotifyIcon { Text = "云边小时钟 · PocketClock", Icon = trayBadge, ContextMenuStrip = menu, Visible = true };
        tray.MouseClick += delegate(object o, MouseEventArgs e) {
            if (e.Button != MouseButtons.Left) return;
            if (hiddenToTray || !Visible) ShowFromBackground();
            else OpenPanel();
        };
        tray.MouseDoubleClick += delegate(object o, MouseEventArgs e) {
            if (e.Button == MouseButtons.Left) ToggleBackground();
        };
    }

    static string FormatDurationBadge(int seconds) {
        seconds = Math.Max(1, seconds);
        if (seconds < 3600) return string.Format("{0:00}:{1:00}", seconds / 60, seconds % 60);
        return string.Format("{0:00}:{1:00}:{2:00}", seconds / 3600, (seconds / 60) % 60, seconds % 60);
    }

    void StartCountdownFromQuickMenu() {
        mode = 2;
        if (counting) {
            remaining = LeftTime();
            if (remaining < TimeSpan.Zero) remaining = TimeSpan.Zero;
            counting = false;
        } else {
            if (remaining <= TimeSpan.Zero || remaining == TimeSpan.FromSeconds(p.Duration))
                remaining = TimeSpan.FromSeconds(p.DefaultDuration);
            deadline = elapsed.Elapsed + remaining;
            counting = true;
        }
        ApplyStyle(); UpdateClock();
    }

    List<ControlTile> BuildControlTiles(float s) {
        int pad = (int)Math.Round(12 * s), gap = (int)Math.Round(8 * s);
        int colW = (int)Math.Round(84 * s);
        int modeH = (int)Math.Round(68 * s);
        int pillH = (int)Math.Round(32 * s);
        int togH = (int)Math.Round(56 * s);
        int footH = (int)Math.Round(34 * s);
        int innerW = colW * 3 + gap * 2;

        var list = new List<ControlTile>();

        // 区域 A：三联模式大方块
        list.Add(new ControlTile {
            Kind = TileKind.ModeTile,
            Bounds = new Rectangle(pad, pad, colW, modeH),
            Text = "时钟", SubText = mode == 0 ? "当前显示" : "切换时钟",
            IconKind = "clock", Active = mode == 0, KeepOpen = true,
            Click = delegate { mode = 0; ApplyStyle(); }
        });
        list.Add(new ControlTile {
            Kind = TileKind.ModeTile,
            Bounds = new Rectangle(pad + colW + gap, pad, colW, modeH),
            Text = "正计时", SubText = watch.IsRunning ? "计时中" : (watch.Elapsed > TimeSpan.Zero ? "已暂停" : "点击开始"),
            IconKind = watch.IsRunning ? "pause" : "stopwatch", Active = mode == 1 || watch.IsRunning, KeepOpen = true,
            Click = delegate { mode = 1; if (watch.IsRunning) watch.Stop(); else watch.Start(); ApplyStyle(); UpdateClock(); }
        });
        list.Add(new ControlTile {
            Kind = TileKind.ModeTile,
            Bounds = new Rectangle(pad + (colW + gap) * 2, pad, colW, modeH),
            Text = "倒计时", SubText = counting ? "倒计时中" : FormatDurationBadge(p.DefaultDuration),
            IconKind = counting ? "pause" : "timer", Active = mode == 2 || counting, KeepOpen = true,
            Click = delegate { StartCountdownFromQuickMenu(); }
        });

        // 区域 B：紧凑微操药丸条
        int pillY = pad + modeH + gap;
        if (mode == 1 || watch.IsRunning || watch.Elapsed > TimeSpan.Zero) {
            int pw = (innerW - gap * 2) / 3;
            list.Add(new ControlTile {
                Kind = TileKind.ActionPill, Bounds = new Rectangle(pad, pillY, pw, pillH),
                Text = watch.IsRunning ? "暂停" : "继续", IconKind = watch.IsRunning ? "pause" : "play", KeepOpen = true,
                Click = delegate { mode = 1; if (watch.IsRunning) watch.Stop(); else watch.Start(); ApplyStyle(); UpdateClock(); }
            });
            list.Add(new ControlTile {
                Kind = TileKind.ActionPill, Bounds = new Rectangle(pad + pw + gap, pillY, pw, pillH),
                Text = "记节点", IconKind = "flag", Enabled = watch.IsRunning || watch.Elapsed > TimeSpan.Zero, KeepOpen = true,
                Click = delegate { RecordLap(); }
            });
            list.Add(new ControlTile {
                Kind = TileKind.ActionPill, Bounds = new Rectangle(pad + (pw + gap) * 2, pillY, innerW - (pw + gap) * 2, pillH),
                Text = "归零", IconKind = "reset", Enabled = watch.Elapsed > TimeSpan.Zero || laps.Count > 0, KeepOpen = true,
                Click = delegate { ResetStopwatch(); }
            });
        } else if (mode == 2 || counting) {
            int pw = (innerW - gap) / 2;
            list.Add(new ControlTile {
                Kind = TileKind.ActionPill, Bounds = new Rectangle(pad, pillY, pw, pillH),
                Text = counting ? "暂停倒计时" : "开始倒计时", IconKind = counting ? "pause" : "play", KeepOpen = true,
                Click = delegate { StartCountdownFromQuickMenu(); }
            });
            list.Add(new ControlTile {
                Kind = TileKind.ActionPill, Bounds = new Rectangle(pad + pw + gap, pillY, innerW - pw - gap, pillH),
                Text = "重置 " + FormatDurationBadge(p.DefaultDuration), IconKind = "reset", KeepOpen = true,
                Click = delegate { mode = 2; counting = false; remaining = TimeSpan.FromSeconds(p.DefaultDuration); ApplyStyle(); UpdateClock(); }
            });
        } else {
            int pw = (innerW - gap) / 2;
            list.Add(new ControlTile {
                Kind = TileKind.ActionPill, Bounds = new Rectangle(pad, pillY, pw, pillH),
                Text = "启动正计时", IconKind = "play", KeepOpen = true,
                Click = delegate { mode = 1; watch.Start(); ApplyStyle(); UpdateClock(); }
            });
            list.Add(new ControlTile {
                Kind = TileKind.ActionPill, Bounds = new Rectangle(pad + pw + gap, pillY, innerW - pw - gap, pillH),
                Text = "倒计时 " + FormatDurationBadge(p.DefaultDuration), IconKind = "timer", KeepOpen = true,
                Click = delegate { StartCountdownFromQuickMenu(); }
            });
        }

        // 分隔线 1
        int sep1Y = pillY + pillH + (int)Math.Round(7 * s);
        list.Add(new ControlTile { Kind = TileKind.Separator, Bounds = new Rectangle(pad, sep1Y, innerW, (int)Math.Round(3 * s)) });

        // 区域 C：3 × 2 快捷开关方块矩阵
        int togY = sep1Y + (int)Math.Round(9 * s);
        list.Add(new ControlTile {
            Kind = TileKind.ToggleTile, Bounds = new Rectangle(pad, togY, colW, togH),
            Text = "置顶", IconKind = "pin", Active = p.Pin, KeepOpen = true,
            Click = delegate { p.Pin = !p.Pin; bool wantTop = full || p.Pin; if (TopMost != wantTop) TopMost = wantTop; Save(); }
        });
        list.Add(new ControlTile {
            Kind = TileKind.ToggleTile, Bounds = new Rectangle(pad + colW + gap, togY, colW, togH),
            Text = "固定", IconKind = "lock", Active = p.Locked, KeepOpen = true,
            Click = delegate { p.Locked = !p.Locked; Save(); }
        });
        list.Add(new ControlTile {
            Kind = TileKind.ToggleTile, Bounds = new Rectangle(pad + (colW + gap) * 2, togY, colW, togH),
            Text = "穿透", IconKind = "ghost", Active = p.Pass, KeepOpen = true,
            Click = delegate { p.Pass = !p.Pass; ApplyStyle(); Save(); }
        });
        int togY2 = togY + togH + gap;
        list.Add(new ControlTile {
            Kind = TileKind.ToggleTile, Bounds = new Rectangle(pad, togY2, colW, togH),
            Text = "极简", IconKind = "eye", Active = p.Minimal, KeepOpen = true,
            Click = delegate { p.Minimal = !p.Minimal; ApplyStyle(); if (!full) FitScreen(); Save(); }
        });
        list.Add(new ControlTile {
            Kind = TileKind.ToggleTile, Bounds = new Rectangle(pad + colW + gap, togY2, colW, togH),
            Text = "微秒", IconKind = "pulse", Active = p.Microseconds, KeepOpen = true,
            Click = delegate { p.Microseconds = !p.Microseconds; UpdateClock(); Save(); }
        });
        list.Add(new ControlTile {
            Kind = TileKind.ToggleTile, Bounds = new Rectangle(pad + (colW + gap) * 2, togY2, colW, togH),
            Text = full ? "退全屏" : "全屏", IconKind = "fullscreen", Active = full, KeepOpen = false,
            Click = delegate { ToggleFull(); }
        });

        // 分隔线 2
        int sep2Y = togY2 + togH + (int)Math.Round(7 * s);
        list.Add(new ControlTile { Kind = TileKind.Separator, Bounds = new Rectangle(pad, sep2Y, innerW, (int)Math.Round(3 * s)) });

        // 区域 D：底部三联操作条（设置 / 后台 / 退出）
        int footY = sep2Y + (int)Math.Round(9 * s);
        int footW = (innerW - gap * 2) / 3;
        list.Add(new ControlTile {
            Kind = TileKind.FooterTile, Bounds = new Rectangle(pad, footY, footW, footH),
            Text = "设置", IconKind = "gear", KeepOpen = false,
            Click = delegate { OpenPanel(); }
        });
        list.Add(new ControlTile {
            Kind = TileKind.FooterTile, Bounds = new Rectangle(pad + footW + gap, footY, footW, footH),
            Text = "后台", IconKind = "tray", KeepOpen = false,
            Click = delegate { HideToBackground(); }
        });
        list.Add(new ControlTile {
            Kind = TileKind.FooterTile, Bounds = new Rectangle(pad + (footW + gap) * 2, footY, innerW - (footW + gap) * 2, footH),
            Text = "退出", IconKind = "power", IsDanger = true, KeepOpen = false,
            Click = delegate { Close(); }
        });

        return list;
    }

    AtelierContextMenu BuildQuickContextMenu() {
        AtelierTheme.Apply(p.InterfaceTheme);
        return new AtelierContextMenu(BuildControlTiles, WindowScale());
    }

    void ShowQuickContextMenu(Point screenPos) {
        var menu = BuildQuickContextMenu();
        menu.ShowAt(screenPos);
    }

    void RecordLap() {
        laps.Add(watch.Elapsed);
        if (lapPanel != null && !lapPanel.IsDisposed) lapPanel.RefreshLaps();
    }

    void ResetStopwatch() {
        watch.Reset();
        laps.Clear();
        if (lapPanel != null && !lapPanel.IsDisposed) lapPanel.RefreshLaps();
        UpdateClock();
    }

    void Save() {
        try {
            Directory.CreateDirectory(Path.GetDirectoryName(config));
            string temp = config + ".tmp";
            using (var f = File.Create(temp)) new XmlSerializer(typeof(Preferences)).Serialize(f, p);
            if (File.Exists(config)) File.Replace(temp, config, null); else File.Move(temp, config);
        } catch (IOException) { } catch (UnauthorizedAccessException) { }
    }

    void ApplyStyle() {
        Color bg = Ink(0);
        if (BackColor != bg) BackColor = bg;
        bool wantTop = full || p.Pin;
        if (TopMost != wantTop) TopMost = wantTop;
        SetLayerMode();
        if (full) { RefreshDial(); return; }
        int w = Math.Min(Screen.FromControl(this).WorkingArea.Width, (int)Math.Round(p.WidthDip * WindowScale()));
        ClientSize = new Size(w, (int)Math.Round(w * Aspect()));
        using (var path = new GraphicsPath()) {
            int d = Math.Max(4, (int)Math.Round(Math.Min(w * 0.08, 22 * WindowScale())));
            path.AddArc(0, 0, d, d, 180, 90); path.AddArc(Width - d, 0, d, d, 270, 90);
            path.AddArc(Width - d, Height - d, d, d, 0, 90); path.AddArc(0, Height - d, d, d, 90, 90); path.CloseFigure();
            var old = Region; Region = new Region(path); if (old != null) old.Dispose();
        }
        RefreshDial();
    }
    bool HasCaption() { return (!p.Minimal || full) && (mode != 0 || p.Date || p.Weekday != 0); }
    double Aspect() { return HasCaption() ? 0.54 : (mode == 0 && !p.Seconds ? 0.42 : 0.36); }
    static string Span(TimeSpan t, bool ceil) {
        long s = (long)(ceil ? Math.Ceiling(t.TotalSeconds) : Math.Floor(t.TotalSeconds));
        s = Math.Max(0, s); return string.Format("{0:00}:{1:00}:{2:00}", s / 3600, s / 60 % 60, s % 60);
    }
    TimeSpan LeftTime() { return counting ? deadline - elapsed.Elapsed : remaining; }
    string Digits() { return mode == 1 ? Span(watch.Elapsed, false) : mode == 2 ? Span(LeftTime(), true) : Now.ToString((p.TwelveHour ? "hh" : "HH") + (p.Seconds ? ":mm:ss" : ":mm"), CultureInfo.InvariantCulture); }
    string MicroText() {
        if (mode == 0 && p.Seconds && p.Microseconds) {
            int val = (Now.Millisecond * 10 + (int)((elapsed.ElapsedTicks / 1000) % 10)) % 10000;
            return "." + val.ToString("0000", CultureInfo.InvariantCulture);
        }
        return "";
    }
    string Detail() {
        if (mode == 1) return watch.IsRunning ? "计时中" : watch.Elapsed == TimeSpan.Zero ? "准备就绪" : "已暂停";
        if (mode == 2) return counting ? "倒计时中" : remaining == TimeSpan.Zero ? "时间到" : remaining == TimeSpan.FromSeconds(p.Duration) ? "准备就绪" : "已暂停";
        DateTime now = Now;
        if (p.Weekday == 2) {
            string datePart = p.Date ? now.ToString("MMM d", CultureInfo.InvariantCulture).ToUpperInvariant() : "";
            string dayPart = now.ToString("ddd", CultureInfo.InvariantCulture).ToUpperInvariant();
            return (datePart + "   " + dayPart).Trim();
        }
        string zhDay = p.Weekday == 1 ? now.ToString("ddd", zh) : "";
        return ((p.Date ? now.ToString("M月d日", zh) : "") + "   " + zhDay).Trim();
    }

    static readonly byte[] segments = { 63, 6, 91, 79, 102, 109, 125, 7, 127, 111 };
    static PointF[] Bar(float x, float y, float dx, float dy) {
        float length = (float)Math.Sqrt(dx * dx + dy * dy);
        float u = dx / length, v = dy / length, tip = 2.1f;
        return new PointF[] {
            new PointF(x, y), new PointF(x + tip * (u - v), y + tip * (v + u)),
            new PointF(x + dx - tip * (u + v), y + dy + tip * (u - v)), new PointF(x + dx, y + dy),
            new PointF(x + dx - tip * (u - v), y + dy - tip * (u + v)), new PointF(x + tip * (u + v), y + tip * (v - u)) };
    }
    static readonly PointF[][] bars = {
        Bar(3, 2, 20, 0), Bar(24, 3, 0, 19), Bar(24, 24, 0, 19), Bar(3, 44, 20, 0),
        Bar(2, 24, 0, 19), Bar(2, 3, 0, 19), Bar(3, 23, 20, 0) };
    static int GlyphWidth(char c) { return c == ':' ? 10 : c == '.' ? 8 : 31; }
    static RectangleF[] MeasureDigits() {
        var result = new RectangleF[10];
        for (int digit = 0; digit < 10; digit++) using (var outline = new GraphicsPath()) {
            for (int j = 0; j < 7; j++) if ((segments[digit] & (1 << j)) != 0) outline.AddPolygon(bars[j]);
            result[digit] = outline.GetBounds();
        }
        return result;
    }
    static readonly RectangleF[] digitInk = MeasureDigits();
    static void Strip(Graphics g, string value, Brush ink, Pen weight) {
        foreach (char c in value) {
            if (c == ':') { g.FillEllipse(ink, 3, 13, 4, 4); g.FillEllipse(ink, 3, 31, 4, 4); }
            else if (c == '.') { g.FillEllipse(ink, 2, 39, 4, 4); }
            else {
                int digit = c - '0'; var bounds = digitInk[digit];
                var state = g.Save();
                g.TranslateTransform((31 - bounds.Width) / 2 - bounds.Left, 0);
                for (int j = 0; j < 7; j++) if ((segments[digit] & (1 << j)) != 0) {
                    g.FillPolygon(ink, bars[j]); if (weight != null) g.DrawPolygon(weight, bars[j]);
                }
                g.Restore(state);
            }
            g.TranslateTransform(GlyphWidth(c), 0);
        }
    }
    static void Typeset(Graphics g, Brush ink, string value, FontFamily family, FontStyle style) {
        using (var glyph = new GraphicsPath())
        using (var matrix = new Matrix()) {
            var zero = PointF.Empty;
            float nominal = family.GetEmHeight(style), baseline = family.GetCellAscent(style) * 40 / nominal;
            float cap = 0, widest = 0;
            for (char c = '0'; c <= '9'; c++) {
                glyph.Reset(); glyph.AddString(c.ToString(), family, (int)style, 40, zero, StringFormat.GenericTypographic);
                var b = glyph.GetBounds(); cap = Math.Max(cap, baseline - b.Top); widest = Math.Max(widest, b.Width);
            }
            float scale = Math.Min(40 / Math.Max(1, cap), 26 / Math.Max(1, widest));
            foreach (char c in value) {
                if (c == '.') {
                    g.FillEllipse(ink, 2, 41 - 4.5f, 4.2f, 4.2f);
                    g.TranslateTransform(GlyphWidth(c), 0);
                    continue;
                }
                glyph.Reset(); glyph.AddString(c.ToString(), family, (int)style, 40, zero, StringFormat.GenericTypographic);
                var b = glyph.GetBounds();
                matrix.Reset(); matrix.Translate(GlyphWidth(c) / 2 - (b.Left + b.Width / 2) * scale, 43 - baseline * scale); matrix.Scale(scale, scale);
                glyph.Transform(matrix); g.FillPath(ink, glyph); g.TranslateTransform(GlyphWidth(c), 0);
            }
        }
    }

    [DllImport("user32.dll")] static extern int GetWindowLong(IntPtr hwnd, int index);
    [DllImport("user32.dll")] static extern bool DestroyIcon(IntPtr icon);
    [DllImport("user32.dll")] static extern int SetWindowLong(IntPtr hwnd, int index, int value);
    [DllImport("gdi32.dll")] static extern IntPtr CreateCompatibleDC(IntPtr dc);
    [DllImport("gdi32.dll")] static extern bool DeleteDC(IntPtr dc);
    [DllImport("gdi32.dll")] static extern IntPtr SelectObject(IntPtr dc, IntPtr obj);
    [DllImport("gdi32.dll")] static extern bool DeleteObject(IntPtr obj);
    [StructLayout(LayoutKind.Sequential)] struct DibHeader {
        public int Size, Width, Height;
        public short Planes, Bits;
        public int Compression, ImageSize, Xppm, Yppm, Used, Important;
    }
    [DllImport("gdi32.dll")] static extern IntPtr CreateDIBSection(IntPtr dc, ref DibHeader info, uint usage, out IntPtr bits, IntPtr section, uint offset);
    [DllImport("kernel32.dll", EntryPoint = "RtlMoveMemory")] static extern void CopyMemory(IntPtr dst, IntPtr src, UIntPtr bytes);
    [StructLayout(LayoutKind.Sequential, Pack = 1)] struct Blend { public byte Op, Flags, Alpha, Format; }
    [DllImport("user32.dll")] static extern bool UpdateLayeredWindow(IntPtr hwnd, IntPtr dst, ref Point pos, ref Size size, IntPtr src, ref Point origin, uint key, ref Blend blend, uint flags);

    bool Layered { get { return !full && (p.Pass || p.BackgroundPercent < 100); } }
    void SetLayerMode() {
        int style = GetWindowLong(Handle, -20), flags = style & ~(0x80000 | 0x20);
        if (Layered) flags |= 0x80000;
        if (!full && p.Pass) flags |= 0x20;
        if (style != flags) SetWindowLong(Handle, -20, flags);
    }
    void RefreshDial() {
        if (patPickerRef != null && !patPickerRef.IsDisposed) patPickerRef.Invalidate();
        if (timeFontPickerRef != null && !timeFontPickerRef.IsDisposed) timeFontPickerRef.Invalidate();
        if (dateFontPickerRef != null && !dateFontPickerRef.IsDisposed) dateFontPickerRef.Invalidate();
        if (!Layered || !Visible || Width < 1 || Height < 1) { Invalidate(); return; }
        using (var bmp = new Bitmap(Width, Height, PixelFormat.Format32bppPArgb)) {
            using (var g = Graphics.FromImage(bmp)) {
                g.Clear(Color.FromArgb(Math.Max(1, p.BackgroundPercent * 255 / 100), Ink(0)));
                DrawFace(g);
            }
            PresentLayer(this, bmp);
        }
    }
    internal static bool PresentLayer(Form window, Bitmap bitmap) {
        IntPtr dc = CreateCompatibleDC(IntPtr.Zero);
        if (dc == IntPtr.Zero) return false;
        var header = new DibHeader { Size = Marshal.SizeOf(typeof(DibHeader)), Width = bitmap.Width, Height = -bitmap.Height, Planes = 1, Bits = 32 };
        IntPtr pixels;
        IntPtr image = CreateDIBSection(dc, ref header, 0, out pixels, IntPtr.Zero, 0);
        if (image == IntPtr.Zero) { DeleteDC(dc); return false; }
        IntPtr old = SelectObject(dc, image);
        try {
            int row = bitmap.Width * 4;
            var data = bitmap.LockBits(new Rectangle(Point.Empty, bitmap.Size), ImageLockMode.ReadOnly, PixelFormat.Format32bppPArgb);
            try {
                if (data.Stride == row) CopyMemory(pixels, data.Scan0, (UIntPtr)(uint)(row * bitmap.Height));
                else for (int y = 0; y < bitmap.Height; y++) CopyMemory(IntPtr.Add(pixels, y * row), IntPtr.Add(data.Scan0, y * data.Stride), (UIntPtr)(uint)row);
            } finally { bitmap.UnlockBits(data); }
            var point = window.Location; var size = bitmap.Size; var zero = Point.Empty; var blend = new Blend { Alpha = 255, Format = 1 };
            return UpdateLayeredWindow(window.Handle, IntPtr.Zero, ref point, ref size, dc, ref zero, 0, ref blend, 2);
        } finally { SelectObject(dc, old); DeleteObject(image); DeleteDC(dc); }
    }

    // 可复用工艺底纹绘制（主钟面与设置画廊实时共享）
    internal static void DrawPatternSample(Graphics g, Rectangle rect, int pattern, Color bgCol, Color fg, int alpha, float scale, bool drawRim) {
        if (rect.Width < 4 || rect.Height < 4) return;
        if (!drawRim) {
            using (var bgBrush = new SolidBrush(bgCol)) g.FillRectangle(bgBrush, rect);
        }
        if (alpha <= 0) return;

        bool lightBg = bgCol.GetBrightness() > .55f;
        Color tint = lightBg ? Color.Black : Color.White;
        var saved = g.Save();
        g.SetClip(rect);

        if (pattern == 1) {
            // 丝缎光泽：斜向高级玻璃高光 + 柔光渐变
            using (var b = new LinearGradientBrush(rect, Color.FromArgb((int)(alpha * 0.22), fg), Color.Transparent, 32f))
                g.FillRectangle(b, rect);
            float topH = Math.Max(2f, rect.Height * 0.52f);
            using (var b2 = new LinearGradientBrush(new PointF(rect.X, rect.Y), new PointF(rect.X, rect.Y + topH), Color.FromArgb((int)(alpha * 0.14), Color.White), Color.Transparent))
                g.FillRectangle(b2, rect.X, rect.Y, rect.Width, topH);
        } else if (pattern == 2) {
            // 波点阵列：清晰几何圆点阵
            int s = Math.Max(6, (int)(11 * scale));
            using (var tile = new Bitmap(s, s)) using (var tg = Graphics.FromImage(tile))
            using (var br = new SolidBrush(Color.FromArgb((int)(alpha * 0.30), tint))) {
                tg.SmoothingMode = SmoothingMode.AntiAlias;
                tg.FillEllipse(br, s * 0.35f, s * 0.35f, Math.Max(1.6f, 2.3f * scale), Math.Max(1.6f, 2.3f * scale));
                using (var tb = new TextureBrush(tile)) g.FillRectangle(tb, rect);
            }
        } else if (pattern == 3) {
            // 精工网格：双层制图网格
            int s = Math.Max(8, (int)(14 * scale));
            using (var tile = new Bitmap(s, s)) using (var tg = Graphics.FromImage(tile))
            using (var pen = new Pen(Color.FromArgb((int)(alpha * 0.20), tint), 1f)) {
                tg.DrawLine(pen, 0, 0, s, 0); tg.DrawLine(pen, 0, 0, 0, s);
                using (var tb = new TextureBrush(tile)) g.FillRectangle(tb, rect);
            }
        } else if (pattern == 4) {
            // 碳纤斜纹：腕表 45° 双色编织斜纹
            int s = Math.Max(6, (int)(10 * scale));
            using (var tile = new Bitmap(s, s)) using (var tg = Graphics.FromImage(tile))
            using (var p1 = new Pen(Color.FromArgb((int)(alpha * 0.24), tint), 1.4f))
            using (var p2 = new Pen(Color.FromArgb((int)(alpha * 0.10), fg), 1f)) {
                tg.SmoothingMode = SmoothingMode.AntiAlias;
                tg.DrawLine(p1, 0, s, s, 0);
                tg.DrawLine(p2, -s / 2f, s / 2f, s / 2f, -s / 2f);
                using (var tb = new TextureBrush(tile)) g.FillRectangle(tb, rect);
            }
        } else if (pattern == 5) {
            // 拉丝金属：水平金属微拉丝 + 中央垂直柔光
            int s = Math.Max(3, (int)(4 * scale));
            using (var tile = new Bitmap(4, s)) using (var tg = Graphics.FromImage(tile))
            using (var pen = new Pen(Color.FromArgb((int)(alpha * 0.16), tint), 1f)) {
                tg.DrawLine(pen, 0, 0, 4, 0);
                using (var tb = new TextureBrush(tile)) g.FillRectangle(tb, rect);
            }
            using (var sheen = new LinearGradientBrush(rect, Color.Transparent, Color.FromArgb((int)(alpha * 0.16), Color.White), 0f)) {
                sheen.SetBlendTriangularShape(0.5f);
                g.FillRectangle(sheen, rect);
            }
        } else if (pattern == 6) {
            // 日内瓦波纹：垂直高级制表条纹
            int w = Math.Max(8, (int)(16 * scale));
            using (var tile = new Bitmap(w, 4)) using (var tg = Graphics.FromImage(tile))
            using (var grad = new LinearGradientBrush(new Rectangle(0, 0, w, 4), Color.FromArgb((int)(alpha * 0.20), tint), Color.Transparent, 0f)) {
                grad.SetBlendTriangularShape(0.35f);
                tg.FillRectangle(grad, 0, 0, w, 4);
                using (var tb = new TextureBrush(tile)) g.FillRectangle(tb, rect);
            }
        } else if (pattern == 7) {
            // 径向光晕：中心聚光与柔和暗角
            using (var path = new GraphicsPath()) {
                path.AddEllipse(rect.X - rect.Width * 0.15f, rect.Y - rect.Height * 0.15f, rect.Width * 1.3f, rect.Height * 1.3f);
                using (var pgb = new PathGradientBrush(path) {
                    CenterColor = Color.FromArgb((int)(alpha * 0.26), fg),
                    SurroundColors = new[] { Color.FromArgb(0, fg) }
                }) g.FillRectangle(pgb, rect);
            }
        } else if (pattern == 8) {
            // 巴黎钉纹：高级机械表盘立体交叉微锥格
            int s = Math.Max(6, (int)(10 * scale));
            using (var tile = new Bitmap(s, s)) using (var tg = Graphics.FromImage(tile))
            using (var hi = new Pen(Color.FromArgb((int)(alpha * 0.24), tint), 1f))
            using (var lo = new Pen(Color.FromArgb((int)(alpha * 0.12), fg), 1f)) {
                tg.SmoothingMode = SmoothingMode.AntiAlias;
                tg.DrawLine(hi, 0, 0, s, s);
                tg.DrawLine(hi, s, 0, 0, s);
                tg.DrawLine(lo, s / 2f, 0, s / 2f, s);
                using (var tb = new TextureBrush(tile)) g.FillRectangle(tb, rect);
            }
        } else if (pattern == 9) {
            // 太阳放射纹：中心辐射金属光影扇面
            float cx = rect.X + rect.Width / 2f, cy = rect.Y + rect.Height / 2f;
            float rad = (float)Math.Sqrt(rect.Width * rect.Width + rect.Height * rect.Height) * 0.55f + 8f;
            int rays = 24;
            for (int i = 0; i < rays; i++) {
                double a0 = i * (Math.PI * 2.0 / rays);
                double a1 = a0 + Math.PI / (rays * 1.15);
                var pts = new PointF[] {
                    new PointF(cx, cy),
                    new PointF(cx + (float)Math.Cos(a0) * rad, cy + (float)Math.Sin(a0) * rad),
                    new PointF(cx + (float)Math.Cos(a1) * rad, cy + (float)Math.Sin(a1) * rad)
                };
                int ra = i % 2 == 0 ? (int)(alpha * 0.14) : (int)(alpha * 0.05);
                using (var br = new SolidBrush(Color.FromArgb(ra, i % 2 == 0 ? tint : fg))) g.FillPolygon(br, pts);
            }
        } else if (pattern == 10) {
            // 蜂巢晶格：六边形精密蜂窝纹理
            float r = Math.Max(5f, 9f * scale);
            int tw = Math.Max(8, (int)Math.Round(r * 3f));
            int th = Math.Max(8, (int)Math.Round(r * 1.732f));
            using (var tile = new Bitmap(tw, th)) using (var tg = Graphics.FromImage(tile))
            using (var pen = new Pen(Color.FromArgb((int)(alpha * 0.22), tint), 1f)) {
                tg.SmoothingMode = SmoothingMode.AntiAlias;
                float hx = tw / 3f, hy = th / 2f;
                tg.DrawLine(pen, 0, hy, hx * 0.5f, 0);
                tg.DrawLine(pen, hx * 0.5f, 0, hx * 1.5f, 0);
                tg.DrawLine(pen, hx * 1.5f, 0, hx * 2f, hy);
                tg.DrawLine(pen, hx * 2f, hy, tw, hy);
                tg.DrawLine(pen, 0, hy, hx * 0.5f, th);
                tg.DrawLine(pen, hx * 1.5f, th, hx * 2f, hy);
                using (var tb = new TextureBrush(tile)) g.FillRectangle(tb, rect);
            }
        } else if (pattern == 11) {
            // 磨砂微粒：细腻喷砂哑光颗粒感
            int s = 32;
            using (var tile = new Bitmap(s, s)) using (var tg = Graphics.FromImage(tile)) {
                for (int i = 0; i < 64; i++) {
                    int px = (i * 17 + 5) % s;
                    int py = (i * 29 + 11) % s;
                    int pa = (int)(alpha * (0.12 + (i % 4) * 0.05));
                    using (var br = new SolidBrush(Color.FromArgb(pa, i % 3 == 0 ? fg : tint)))
                        tg.FillRectangle(br, px, py, 1.5f, 1.5f);
                }
                using (var tb = new TextureBrush(tile)) g.FillRectangle(tb, rect);
            }
        } else if (pattern == 12) {
            // 鱼鳞珍珠纹：腕表机芯经典 Perlage 重叠圆弧打磨纹
            int s = Math.Max(10, (int)(18 * scale));
            using (var tile = new Bitmap(s, s)) using (var tg = Graphics.FromImage(tile))
            using (var pen = new Pen(Color.FromArgb((int)(alpha * 0.20), tint), 1f)) {
                tg.SmoothingMode = SmoothingMode.AntiAlias;
                float hs = s / 2f;
                tg.DrawEllipse(pen, 0, 0, s, s);
                tg.DrawEllipse(pen, -hs, -hs, s, s);
                tg.DrawEllipse(pen, hs, -hs, s, s);
                tg.DrawEllipse(pen, -hs, hs, s, s);
                tg.DrawEllipse(pen, hs, hs, s, s);
                using (var tb = new TextureBrush(tile)) g.FillRectangle(tb, rect);
            }
        } else if (pattern == 13) {
            // 几何人字纹：现代建筑感 V 字折线编织纹理
            int s = Math.Max(8, (int)(14 * scale));
            using (var tile = new Bitmap(s, s)) using (var tg = Graphics.FromImage(tile))
            using (var pen = new Pen(Color.FromArgb((int)(alpha * 0.22), tint), 1.3f)) {
                tg.SmoothingMode = SmoothingMode.AntiAlias;
                tg.DrawLine(pen, 0, s * 0.7f, s * 0.5f, s * 0.2f);
                tg.DrawLine(pen, s * 0.5f, s * 0.2f, s, s * 0.7f);
                using (var tb = new TextureBrush(tile)) g.FillRectangle(tb, rect);
            }
        } else if (pattern == 14) {
            // 极光玻璃渐变：通透双色斜向极光棱镜反光
            Color c2 = Color.FromArgb((int)(alpha * 0.26), 90, 195, 255);
            Color c1 = Color.FromArgb((int)(alpha * 0.22), fg);
            using (var b = new LinearGradientBrush(rect, c1, c2, 135f))
                g.FillRectangle(b, rect);
            using (var edge = new LinearGradientBrush(new PointF(rect.X, rect.Y), new PointF(rect.Right, rect.Y), Color.Transparent, Color.FromArgb((int)(alpha * 0.34), Color.White))) {
                edge.SetBlendTriangularShape(0.35f);
                g.FillRectangle(edge, rect.X, rect.Y, rect.Width, Math.Max(2f, rect.Height * 0.08f));
            }
        } else if (pattern == 15) {
            // 黑胶同心纹：自表盘中心逐圈荡开的细密同心唱片槽纹
            float cx = rect.X + rect.Width / 2f, cy = rect.Y + rect.Height / 2f;
            float maxR = (float)Math.Sqrt(rect.Width * rect.Width + rect.Height * rect.Height) * 0.55f;
            float step = Math.Max(2.5f, 4.5f * scale);
            using (var pen = new Pen(Color.FromArgb((int)(alpha * 0.19), tint), 1f)) {
                for (float r = step; r <= maxR; r += step) g.DrawEllipse(pen, cx - r, cy - r, r * 2f, r * 2f);
            }
            using (var sheen = new LinearGradientBrush(rect, Color.Transparent, Color.FromArgb((int)(alpha * 0.14), Color.White), 35f)) {
                sheen.SetBlendTriangularShape(0.5f);
                g.FillRectangle(sheen, rect);
            }
        }

        g.Restore(saved);

        // 钟面细腻玻璃内边框
        if (drawRim && alpha >= 35) {
            using (var rim = new Pen(Color.FromArgb((int)(alpha * 0.18), tint), 1f))
                g.DrawRectangle(rim, rect.X, rect.Y, rect.Width - 1, rect.Height - 1);
        }
    }

    void DrawPattern(Graphics g) {
        if (ClientSize.Width < 4 || ClientSize.Height < 4) return;
        int alpha = full ? 255 : p.BackgroundPercent * 255 / 100;
        DrawPatternSample(g, ClientRectangle, p.Pattern, Ink(0), Ink(1), alpha, WindowScale(), !full);
    }

    protected override void OnPaint(PaintEventArgs e) {
        base.OnPaint(e); if (Layered) RefreshDial(); else DrawFace(e.Graphics);
    }

    void DrawFace(Graphics g) {
        DrawPattern(g);
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;
        bool detail = HasCaption();
        float canvasHeight = (float)(256 * Aspect());
        float scale = Math.Min(ClientSize.Width / (full ? 340f : 256f), ClientSize.Height / (full ? 175f : canvasHeight));
        if (scale <= 0) return;
        g.TranslateTransform((ClientSize.Width - 256 * scale) / 2, (ClientSize.Height - canvasHeight * scale) / 2);
        g.ScaleTransform(scale, scale);

        string value = Digits();
        bool smallSeconds = mode == 0 && p.Seconds;
        string main = smallSeconds ? value.Substring(0, value.Length - 3) : value;
        string seconds = smallSeconds ? value.Substring(value.Length - 3) : "";
        string micro = MicroText();

        float datePx = 15.5f * p.DateFontScale / 100f;
        float top = detail ? Math.Max(46f, 15f + datePx * 1.48f) : 14f;
        float height = Math.Max(26f, canvasHeight - top - 14f);

        using (var ink = new SolidBrush(Ink(1)))
        using (var microInk = new SolidBrush(Color.FromArgb(185, Ink(1))))
        using (var muted = new SolidBrush(Color.FromArgb(195, Ink(1))))
        using (var label = DateDialFont(datePx))
        using (var right = new StringFormat { Alignment = StringAlignment.Far }) {
            const float tailScale = .55f;
            const float microScale = .34f;
            float width = main.Sum(c => GlyphWidth(c)) + seconds.Sum(c => GlyphWidth(c)) * tailScale + micro.Sum(c => GlyphWidth(c)) * microScale;
            float maxW = detail ? 236f : 244f;
            float timeUserScale = p.TimeFontScale / 100f;
            float baseSx = maxW / width;
            float sx = Math.Min(maxW / width, baseSx * timeUserScale);
            float sy = Math.Min(sx, height / 46f);
            sx = sy;
            if (width * sx > maxW) { sx = maxW / width; sy = sx; }

            var saved = g.Save();
            g.TranslateTransform((256 - width * sx) / 2, top + (height - 46 * sy) / 2);
            g.ScaleTransform(sx, sy);
            using (var font = p.Digital ? null : DialFont())
            using (var weight = p.Digital && p.BoldDigits ? new Pen(ink, 1.25f) { LineJoin = LineJoin.Round } : null)
            using (var family = font == null ? null : font.FontFamily) {
                if (p.Digital) Strip(g, main, ink, weight); else Typeset(g, ink, main, family, font.Style);
                if (seconds.Length > 0) {
                    var stSec = g.Save();
                    g.TranslateTransform(0, 46 * (1 - tailScale)); g.ScaleTransform(tailScale, tailScale);
                    if (p.Digital) Strip(g, seconds, ink, weight); else Typeset(g, ink, seconds, family, font.Style);
                    g.Restore(stSec);
                    g.TranslateTransform(seconds.Sum(c => GlyphWidth(c)) * tailScale, 0);
                }
                if (micro.Length > 0) {
                    g.TranslateTransform(2f, 46 * (1 - microScale)); g.ScaleTransform(microScale, microScale);
                    if (p.Digital) Strip(g, micro, microInk, null); else Typeset(g, microInk, micro, family, font.Style);
                }
            }
            g.Restore(saved);

            string period = mode == 0 && p.TwelveHour ? Now.ToString("tt", CultureInfo.InvariantCulture) : "";
            if (detail) {
                string left = mode == 0 ? Detail() : (mode == 1 ? "正计时" : "倒计时") + "   " + Detail();
                using (var center = new StringFormat { Alignment = StringAlignment.Center }) g.DrawString(left, label, muted, 128f + p.DateOffsetX, 10f + p.DateOffsetY, center);
                if (period.Length > 0) g.DrawString(period, label, muted, 246f, 10f + p.DateOffsetY, right);
            } else if (period.Length > 0) { g.DrawString(period, label, muted, 249, 0, right); }
        }
    }

    void ToggleFull() {
        if (panel != null && !panel.IsDisposed) panel.CloseImmediate();
        if (full) { full = false; Bounds = floating; ApplyStyle(); FitScreen(); }
        else {
            floating = Bounds; full = true; var old = Region; Region = null; if (old != null) old.Dispose();
            Bounds = Screen.FromRectangle(floating).Bounds; ApplyStyle();
        }
        Activate();
    }
    protected override bool ProcessCmdKey(ref Message msg, Keys key) {
        if (key == Keys.F11 || (full && key == Keys.Escape)) { ToggleFull(); return true; }
        return base.ProcessCmdKey(ref msg, key);
    }
    protected override void WndProc(ref Message msg) {
        base.WndProc(ref msg);
        if (msg.Msg == 0x02E0 && !full && IsHandleCreated) ApplyStyle();
    }
    bool hadPanelOnDown;
    protected override void OnMouseDown(MouseEventArgs e) {
        base.OnMouseDown(e); if (e.Button != MouseButtons.Left) return;
        hadPanelOnDown = panel != null && !panel.IsDisposed;
        Edges(e.Location, out edgeX, out edgeY); dragBounds = Bounds;
        origin = PointToScreen(e.Location); start = Location; dragging = false; pressed = true; Capture = true;
    }
    void Edges(Point pt, out int x, out int y) {
        int zone = (int)Math.Ceiling(5 * WindowScale());
        x = full || p.Locked ? 0 : pt.X < zone ? -1 : pt.X >= Width - zone ? 1 : 0;
        y = full || p.Locked ? 0 : pt.Y < zone ? -1 : pt.Y >= Height - zone ? 1 : 0;
    }
    protected override void OnMouseMove(MouseEventArgs e) {
        base.OnMouseMove(e);
        if (!pressed) {
            int x, y; Edges(e.Location, out x, out y);
            Cursor = x * y > 0 ? Cursors.SizeNWSE : x * y < 0 ? Cursors.SizeNESW : x != 0 ? Cursors.SizeWE : y != 0 ? Cursors.SizeNS : Cursors.Default;
            return;
        }
        var pos = PointToScreen(e.Location);
        int dx = pos.X - origin.X, dy = pos.Y - origin.Y;
        if (Math.Abs(dx) >= SystemInformation.DragSize.Width / 2 || Math.Abs(dy) >= SystemInformation.DragSize.Height / 2) dragging = true;
        if (!dragging || full || p.Locked) return;
        if (edgeX == 0 && edgeY == 0) { Location = new Point(start.X + dx, start.Y + dy); return; }
        double ratio = Aspect();
        double change = (edgeX * dx + edgeY * dy * ratio) / (edgeX * edgeX + edgeY * edgeY * ratio * ratio);
        var area = Screen.FromRectangle(dragBounds).WorkingArea;
        float dpi = WindowScale();
        p.WidthDip = Math.Max(88, (int)Math.Round(Math.Min(area.Width, Math.Min(area.Height / ratio, dragBounds.Width + change)) / dpi));
        ApplyStyle();
        int left = edgeX < 0 ? dragBounds.Right - Width : edgeX > 0 ? dragBounds.Left : dragBounds.Left + (dragBounds.Width - Width) / 2;
        int top = edgeY < 0 ? dragBounds.Bottom - Height : edgeY > 0 ? dragBounds.Top : dragBounds.Top + (dragBounds.Height - Height) / 2;
        Location = new Point(left, top);
    }
    protected override void OnMouseUp(MouseEventArgs e) {
        base.OnMouseUp(e);
        if (e.Button == MouseButtons.Right && !dragging) {
            ShowQuickContextMenu(PointToScreen(e.Location));
            return;
        }
        if (!pressed || e.Button != MouseButtons.Left) return;
        pressed = false; Capture = false;
        if (dragging) { if (!full) { FitScreen(); p.X = Left; p.Y = Top; Save(); } }
        else if (edgeX == 0 && edgeY == 0) {
            if (hadPanelOnDown) {
                if (panel != null && !panel.IsDisposed) panel.CloseAnimated();
            } else if ((DateTime.UtcNow - lastPanelClosed).TotalMilliseconds > 260) {
                OpenPanel();
            }
        }
    }
    protected override void OnMouseCaptureChanged(EventArgs e) { base.OnMouseCaptureChanged(e); if (!Capture) pressed = false; }

    void UpdateMenuTab() {
        bool hovering = p.Pass && !full && Visible && WindowState != FormWindowState.Minimized
            && panel == null && !closing && Bounds.Contains(Cursor.Position);
        if (!hovering) { if (menuTab != null && menuTab.Visible) menuTab.Hide(); return; }
        if (menuTab == null) menuTab = new MenuTab(delegate { menuTab.Hide(); OpenPanel(); });
        int w = (int)Math.Round(30 * WindowScale()), h = (int)Math.Round(18 * WindowScale());
        menuTab.Bounds = new Rectangle(Right - w - 2, Top + 2, w, h);
        if (!menuTab.Visible) menuTab.Show(this);
    }

    void UpdateClock() {
        UpdateMenuTab();
        bool highFreq = (mode == 0 && p.Seconds && p.Microseconds) || (watch.IsRunning && panel != null && !panel.IsDisposed);
        int wantInterval = highFreq ? 33 : 200;
        if (ticker.Interval != wantInterval) ticker.Interval = wantInterval;

        if (counting && LeftTime() <= TimeSpan.Zero) { counting = false; remaining = TimeSpan.Zero; Notify("倒计时结束", "设定的时间到了。"); }
        if (!fetching && elapsed.Elapsed >= nextSync) SyncTime();
        if (anchorUtc != DateTime.MinValue || !fetching) CheckReminders(Now);
        if (syncTitleLabel != null && !syncTitleLabel.IsDisposed) {
            syncTitleLabel.Text = syncStatus;
            syncDetailLabel.Text = source == "" ? "将在网络可用时自动完成校准" : ("时间源   " + source + "\n上次校准   " + lastSync.ToString("yyyy-MM-dd HH:mm:ss"));
            if (syncDotPanel != null) syncDotPanel.Invalidate();
        }
        string key = Digits() + MicroText() + Detail() + Now.Hour;
        if (previous != key) { previous = key; RefreshDial(); }
        if (panel != null && !panel.IsDisposed) {
            swDisplay.Text = Span(watch.Elapsed, false);
            swMicroDisplay.Text = "." + ((watch.Elapsed.Ticks % TimeSpan.TicksPerSecond) / 1000).ToString("0000", CultureInfo.InvariantCulture);
            cdDisplay.Text = Span(LeftTime(), true);
            swStateLabel.Text = watch.IsRunning ? "正在计时" : (watch.Elapsed == TimeSpan.Zero ? "准备就绪" : "已暂停");
            cdStateLabel.Text = counting ? "倒计时进行中" : (remaining == TimeSpan.Zero ? "时间已到" : (remaining == TimeSpan.FromSeconds(p.Duration) ? "设定时长就绪" : "已暂停"));
            swAction.Text = watch.IsRunning ? "暂停计时" : (watch.Elapsed == TimeSpan.Zero ? "开始计时" : "继续计时");
            swLapBtn.Enabled = watch.IsRunning || watch.Elapsed > TimeSpan.Zero;
            cdAction.Text = counting ? "暂停" : "开始倒计时";
            duration.Enabled = !counting;
        }
    }

    void CheckReminders(DateTime now) {
        bool changed = false;
        foreach (var alarm in p.Alarms) {
            if (!alarm.Enabled || alarm.Next > now) continue;
            if (alarm.Daily) { alarm.Next = now.Date + alarm.Next.TimeOfDay; if (alarm.Next <= now) alarm.Next = alarm.Next.AddDays(1); }
            else alarm.Enabled = false;
            changed = true; Notify("闹钟提醒", string.IsNullOrWhiteSpace(alarm.Message) ? "时间到了" : alarm.Message);
        }
        if (changed) { Save(); RefreshAlarms(); }
        DateTime hour = now.Date.AddHours(now.Hour);
        if (hour != lastHour) {
            var prior = lastHour; lastHour = hour;
            if (p.Hourly && prior != DateTime.MinValue && hour > prior && now.Minute == 0 && !changed && notice == null)
                Notify("整点报时", now.ToString("HH:mm"), true);
        }
    }

    void Notify(string title, string message, bool hourly = false, bool preview = false) {
        if (preview && showingPreview && notice != null) notice.Close();
        Action show = delegate {
            AtelierTheme.Apply(p.InterfaceTheme);
            int motion = hourly ? p.HourMotion : p.AlarmMotion;
            var card = new ReminderCard(title, message, motion, hourly || preview);
            notice = card; showingPreview = preview;
            var a = Visible ? Screen.FromControl(this).WorkingArea : Screen.FromPoint(Location).WorkingArea;
            card.Place(a, WindowScale());
            int effect = hourly ? p.HourScreenEffect : p.AlarmScreenEffect;
            var originCenter = Visible ? new Point(Left + Width / 2, Top + Height / 2) : new Point(a.Left + a.Width / 2, a.Top + a.Height / 2);
            var overlay = effect == 0 ? null : new ScreenEffect(effect, a, originCenter);
            if (overlay != null) { if (Visible) overlay.Show(this); else overlay.Show(); }
            card.FormClosed += delegate {
                if (overlay != null && !overlay.IsDisposed) overlay.Close();
                notice = null; showingPreview = false;
                if (!closing && !Disposing && !IsDisposed && notices.Count > 0) notices.Dequeue()();
            };
            if (Visible) card.Show(this); else card.Show();
            if (!preview && p.Sound) SystemSounds.Exclamation.Play();
        };
        if (notice == null) show(); else if (!hourly && !preview) notices.Enqueue(show);
    }

    void RefreshAlarms() {
        if (alarmCards == null || alarmCards.IsDisposed) return;
        alarmCards.Rebuild(WindowScale());
        if (alarmCountLabel != null && !alarmCountLabel.IsDisposed) {
            int active = p.Alarms.Count(a => a.Enabled);
            alarmCountLabel.Text = p.Alarms.Count == 0 ? "尚未设定闹钟" : string.Format("已启用 {0} 个 · 共 {1} 个", active, p.Alarms.Count);
        }
    }

    void EditAlarm(Form owner, int index) {
        var shell = owner as SettingsShell;
        if (shell != null) shell.SuspendAutoHide++;
        try {
            AlarmEntry old = index < 0 ? new AlarmEntry { Next = Now.AddMinutes(1), Enabled = true } : p.Alarms[index];
            using (var dlg = new EditAlarmDialog(old, index < 0, WindowScale())) {
                if (dlg.ShowDialog(owner) != DialogResult.OK) return;
                var now = Now;
                DateTime next = now.Date.AddHours(dlg.SelectedHour).AddMinutes(dlg.SelectedMinute);
                if (next <= now) next = next.AddDays(1);
                var item = new AlarmEntry { Next = next, Daily = dlg.RepeatDaily, Message = dlg.AlarmMessage, Enabled = dlg.AlarmEnabled };
                if (index < 0) p.Alarms.Add(item); else p.Alarms[index] = item;
                Save(); RefreshAlarms();
            }
        } finally {
            if (shell != null) {
                shell.SuspendAutoHide = Math.Max(0, shell.SuspendAutoHide - 1);
                if (!shell.IsDisposed && shell.Visible) shell.Activate();
            }
        }
    }

    static Label MakeLabel(Control parent, string text, int x, int y, float size, Color color, FontStyle style = FontStyle.Regular) {
        var l = new Label {
            Text = text, Location = new Point(x, y), AutoSize = true,
            ForeColor = color, BackColor = Color.Transparent,
            Font = new Font("Microsoft YaHei UI", size, style)
        };
        parent.Controls.Add(l);
        return l;
    }

    void AddColorSection(Control parent, string title, int y, bool foreground, SettingsShell shell) {
        string[] colors = foreground
            ? new[] { "#00FFAA", "#00F0FF", "#C8FF00", "#FFD400", "#FF6B2B", "#FF4D94", "#B57BFF", "#FFFFFF", "#CBD5E1", "#181B22" }
            : new[] { "#111318", "#1F2430", "#142238", "#162A26", "#2A2036", "#2E2522", "#E2E8F0", "#FFFFFF" };
        string[] names = foreground
            ? new[] { "荧光青绿", "电光青", "荧光酸橙", "荧光亮黄", "荧光橘红", "霓虹玫红", "电光紫", "纯净白", "雾银灰", "深炭黑" }
            : new[] { "深空黑", "冷石墨", "午夜蓝", "松烟青", "暗夜紫", "深胡桃", "冷雾灰", "纯净白" };

        MakeLabel(parent, title, 18, y, 8.8f, AtelierTheme.Ink);
        var customBtn = new AtelierButton {
            Variant = ButtonVariant.Secondary,
            Bounds = new Rectangle(266, y - 4, 86, 24),
            Font = new Font("Consolas", 8.2f),
            Radius = 6f
        };
        parent.Controls.Add(customBtn);

        var bar = new AtelierColorBar(colors, names, foreground ? p.Foreground : p.Background) {
            Bounds = new Rectangle(14, y + 23, 342, 30)
        };
        parent.Controls.Add(bar);

        Action syncUi = delegate {
            string v = foreground ? p.Foreground : p.Background;
            customBtn.Text = v;
            bar.CurrentColor = v;
        };
        Action<string> apply = delegate(string hex) {
            if (foreground) p.Foreground = hex; else p.Background = hex;
            ApplyStyle(); syncUi(); Save();
        };
        bar.ColorSelected += apply;
        customBtn.Click += delegate {
            if (shell != null) shell.SuspendAutoHide++;
            try {
                using (var picker = new ColorDialog { Color = Ink(foreground ? 1 : 0), FullOpen = true }) {
                    if (p.CustomColors != null && p.CustomColors.Length > 0) picker.CustomColors = p.CustomColors;
                    var dr = picker.ShowDialog(parent.FindForm());
                    if (picker.CustomColors != null && picker.CustomColors.Length > 0) {
                        p.CustomColors = (int[])picker.CustomColors.Clone();
                        Save();
                    }
                    if (dr == DialogResult.OK)
                        apply(string.Format("#{0:X2}{1:X2}{2:X2}", picker.Color.R, picker.Color.G, picker.Color.B));
                }
            } finally {
                if (shell != null) {
                    shell.SuspendAutoHide = Math.Max(0, shell.SuspendAutoHide - 1);
                    if (!shell.IsDisposed && shell.Visible) shell.Activate();
                }
            }
        };
        syncUi();
    }

    // ========================================================================
    // 设置主窗口（920 × 588 · 清冷极简高雅 · 丝滑弹出/收起 · 点击外部收起）
    // ========================================================================
    void OpenPanel() {
        if (panel != null && !panel.IsDisposed) { panel.Activate(); return; }
        AtelierTheme.Apply(p.InterfaceTheme);

        var f = new SettingsShell {
            Text = "云边小时钟设置",
            ClientSize = new Size(920, 650),
            FormBorderStyle = FormBorderStyle.None,
            StartPosition = FormStartPosition.Manual,
            Font = new Font("Microsoft YaHei UI", 9f)
        };

        // 左侧导航栏（宽 168）
        var rail = new Panel { Bounds = new Rectangle(0, 0, 168, 650), BackColor = AtelierTheme.RailBg };
        rail.Paint += delegate(object sender, PaintEventArgs e) {
            using (var pen = new Pen(AtelierTheme.CardBorder, 1f))
                e.Graphics.DrawLine(pen, rail.Width - 1, 0, rail.Width - 1, rail.Height);
            float s = Math.Max(1f, e.Graphics.DpiX / 96f);
            UiDraw.DrawIcon(e.Graphics, "clock", new RectangleF(17 * s, 25 * s, 21 * s, 21 * s), AtelierTheme.Accent, 1.7f * s);
        };
        f.Controls.Add(rail);
        MakeLabel(rail, "云边小时钟", 45, 24, 11.2f, AtelierTheme.Ink);
        MakeLabel(rail, "CLOUDEDGE", 47, 46, 6.8f, AtelierTheme.Subtle);

        // 顶部标题与右侧分段主题切换 + 关闭按钮
        var pageTitle = MakeLabel(f, "", 196, 20, 16f, AtelierTheme.Ink);
        var pageSub = MakeLabel(f, "", 198, 50, 8.5f, AtelierTheme.Muted);

        var themeSeg = new AtelierSegmented(new[] { "自动", "浅色", "深色" }, p.InterfaceTheme) {
            Bounds = new Rectangle(686, 25, 168, 30),
            Font = new Font("Microsoft YaHei UI", 8.5f)
        };
        themeSeg.SelectedIndexChanged += delegate(int idx) {
            p.InterfaceTheme = idx; Save();
            f.BeginInvoke((Action)delegate { f.CloseImmediate(); OpenPanel(); });
        };
        f.Controls.Add(themeSeg);

        var closeBtn = new AtelierButton {
            Variant = ButtonVariant.Ghost, IconKind = "close",
            Bounds = new Rectangle(868, 25, 30, 30), Radius = 8f
        };
        closeBtn.Click += delegate { f.CloseAnimated(); };
        f.CloseButton = closeBtn;
        f.Controls.Add(closeBtn);

        string[] sections = { "显示", "正计时", "倒计时", "闹钟", "提醒", "校时" };
        string[] subs = {
            "定制数字荧光色彩、日期字体字号与工艺底纹",
            "精准微秒级计时表盘与时间节点记录",
            "设定专注时段，到时轻柔唤醒",
            "管理日常与单次提醒闹钟",
            "选择玻璃质感提示卡与 28 款全屏光影",
            "自动与标准网络时间源保持精准同步"
        };
        string[] icons = { "display", "stopwatch", "timer", "alarm", "sparkle", "sync" };

        var pages = new Panel[sections.Length];
        var navs = new AtelierNavButton[sections.Length];

        Action<int> select = delegate(int index) {
            for (int i = 0; i < pages.Length; i++) {
                pages[i].Visible = i == index;
                navs[i].Selected = i == index;
            }
            pageTitle.Text = sections[index];
            pageSub.Text = subs[index];
            if (index <= 2) { mode = index; ApplyStyle(); }
        };

        for (int i = 0; i < sections.Length; i++) {
            int idx = i;
            pages[i] = new Panel { Bounds = new Rectangle(196, 84, 698, 542), Visible = false, BackColor = AtelierTheme.WindowBg };
            f.Controls.Add(pages[i]);
            navs[i] = new AtelierNavButton {
                Text = sections[i], IconKind = icons[i],
                Bounds = new Rectangle(14, 86 + i * 44, 140, 38),
                Font = new Font("Microsoft YaHei UI", 9.5f)
            };
            navs[i].Click += delegate { select(idx); };
            rail.Controls.Add(navs[i]);
        }

        // 侧栏底部快捷操作
        var hideBtn = new AtelierButton {
            Variant = ButtonVariant.Secondary, IconKind = "tray",
            Text = "驻留后台",
            Bounds = new Rectangle(14, 506, 140, 34), Radius = 8f,
            Font = new Font("Microsoft YaHei UI", 8.8f)
        };
        hideBtn.Click += delegate { HideToBackground(); };
        rail.Controls.Add(hideBtn);

        var fullBtn = new AtelierButton {
            Variant = ButtonVariant.Secondary, IconKind = "fullscreen",
            Text = full ? "退出全屏" : "全屏 F11",
            Bounds = new Rectangle(14, 548, 140, 34), Radius = 8f,
            Font = new Font("Microsoft YaHei UI", 8.8f)
        };
        fullBtn.Click += delegate { ToggleFull(); };
        rail.Controls.Add(fullBtn);

        var exitBtn = new AtelierButton {
            Variant = ButtonVariant.DangerGhost, IconKind = "power",
            Text = "退出云边小时钟",
            Bounds = new Rectangle(14, 592, 140, 34), Radius = 8f,
            Font = new Font("Microsoft YaHei UI", 8.8f)
        };
        exitBtn.Click += delegate { Close(); };
        rail.Controls.Add(exitBtn);

        // --------------------------------------------------------------------
        // 页 1：显示（双字体双字号 + 日期位置微调 + 日期加粗 + 荧光色板 + 8款底纹）
        // --------------------------------------------------------------------
        var pgDisplay = pages[0];
        var cardType = new AtelierCard { Bounds = new Rectangle(0, 0, 370, 214) };
        var cardBg = new AtelierCard { Bounds = new Rectangle(0, 226, 370, 312) };
        var cardOpts = new AtelierCard { Bounds = new Rectangle(384, 0, 314, 538) };
        pgDisplay.Controls.Add(cardType); pgDisplay.Controls.Add(cardBg); pgDisplay.Controls.Add(cardOpts);

        // 左上卡：时间数字（精选 12 款展示型字体可视化画廊）
        MakeLabel(cardType, "时间数字（点击浏览 12 款精选展示字体）", 18, 12, 9.2f, AtelierTheme.Muted);
        string[] timeFamilies = {
            "", "Bahnschrift", "Segoe UI Light", "Segoe UI",
            "Century Gothic", "Consolas", "Cascadia Mono", "Candara",
            "Georgia", "Palatino Linotype", "Franklin Gothic Medium", "Impact"
        };
        string[] timeFontNames = {
            "七段数码管", "德标 · Bahnschrift", "极细 · Segoe Light", "现代 · Segoe UI",
            "包豪斯 · Century", "等宽 · Consolas", "极客 · Cascadia", "人文 · Candara",
            "衬线 · Georgia", "罗马 · Palatino", "粗黑 · Franklin", "醒目 · Impact"
        };
        int selFont = Array.IndexOf(timeFamilies, p.Typeface);
        int initFontIdx = p.Digital ? 0 : (selFont > 0 && p.Weight == 0 ? selFont : -1);
        var fontDrop = new AtelierVisualPicker(timeFontNames, Math.Max(0, initFontIdx), 4, "精选时间数字展示字体（12 款 · 实时预览）", false,
            delegate(int idx, Graphics g, Rectangle r) {
                using (var bbr = new SolidBrush(Ink(0))) g.FillRectangle(bbr, r);
                bool useDig = idx == 0 || (idx < 0 && p.Digital);
                if (useDig) {
                    var st = g.Save();
                    float sc = Math.Min((r.Width - 6f) / 134f, (r.Height - 4f) / 46f);
                    sc = Math.Max(0.15f, sc);
                    g.TranslateTransform(r.X + (r.Width - 134f * sc) / 2f, r.Y + (r.Height - 46f * sc) / 2f);
                    g.ScaleTransform(sc, sc);
                    using (var fbr = new SolidBrush(Ink(1))) Strip(g, "12:34", fbr, null);
                    g.Restore(st);
                } else {
                    string fname = idx < 0 ? p.Typeface : timeFamilies[idx];
                    FontStyle fst = idx < 0 ? (FontStyle)(p.Weight & 3) : FontStyle.Regular;
                    float px = Math.Max(10f, r.Height * 0.56f);
                    Font sampleFont;
                    try { sampleFont = new Font(fname, px, fst, GraphicsUnit.Pixel); }
                    catch (ArgumentException) { sampleFont = new Font("Segoe UI", px, FontStyle.Regular, GraphicsUnit.Pixel); }
                    using (sampleFont)
                    using (var fbr = new SolidBrush(Ink(1)))
                    using (var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center }) {
                        g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;
                        g.DrawString("12:34", sampleFont, fbr, new RectangleF(r.X, r.Y, r.Width, r.Height), sf);
                    }
                }
            }) { Bounds = new Rectangle(18, 38, 250, 28) };
        if (initFontIdx < 0) fontDrop.SetCustomLabel("自选 · " + p.Typeface);
        timeFontPickerRef = fontDrop;
        cardType.Controls.Add(fontDrop);

        Action chooseFont = delegate {
            f.SuspendAutoHide++;
            try {
                using (var initial = DialFont())
                using (var dialog = new FontDialog { Font = initial, FontMustExist = true, AllowVectorFonts = true, AllowSimulations = false, ShowEffects = false }) {
                    if (dialog.ShowDialog(f) != DialogResult.OK) return;
                    p.Digital = false; p.Typeface = dialog.Font.Name; p.Weight = (int)dialog.Font.Style & 3;
                    fontDrop.SetCustomLabel("自选 · " + p.Typeface);
                    RefreshDial(); Save();
                }
            } finally {
                f.SuspendAutoHide = Math.Max(0, f.SuspendAutoHide - 1);
                if (!f.IsDisposed && f.Visible) f.Activate();
            }
        };
        var chooseFontBtn = new AtelierButton { Variant = ButtonVariant.Secondary, Text = "字体…", Bounds = new Rectangle(276, 38, 76, 28), Radius = 8f };
        chooseFontBtn.Click += delegate { chooseFont(); };
        cardType.Controls.Add(chooseFontBtn);

        fontDrop.SelectedIndexChanged += delegate(int index) {
            if (index < 0 || index >= timeFamilies.Length) return;
            p.Digital = index == 0;
            if (!p.Digital) { p.Typeface = timeFamilies[index]; p.Weight = 0; }
            RefreshDial(); Save();
        };

        MakeLabel(cardType, "数字字号", 18, 78, 8.8f, AtelierTheme.Ink);
        var timeSizeVal = MakeLabel(cardType, p.TimeFontScale + "%", 316, 78, 8.8f, AtelierTheme.Accent);
        var timeSlider = new AtelierSlider(65, 125, p.TimeFontScale) { Bounds = new Rectangle(88, 74, 222, 24) };
        timeSlider.ValueChanged += delegate(int v) { p.TimeFontScale = v; timeSizeVal.Text = v + "%"; RefreshDial(); Save(); };
        cardType.Controls.Add(timeSlider);

        AddColorSection(cardType, "数字颜色（悬停色点看荧光色名）", 112, true, f);

        var boldToggle = new AtelierToggle { Text = "数字加粗", Checked = p.BoldDigits, Bounds = new Rectangle(18, 180, 334, 24) };
        boldToggle.CheckedChanged += delegate(bool b) { p.BoldDigits = b; RefreshDial(); Save(); };
        cardType.Controls.Add(boldToggle);

        // 左下卡：日期样式与工艺底纹
        MakeLabel(cardBg, "日期样式与底纹背景", 18, 12, 9.2f, AtelierTheme.Muted);
        var resetPosBtn = new AtelierButton {
            Variant = ButtonVariant.Ghost, Text = "复位位置",
            Bounds = new Rectangle(286, 8, 68, 22), Font = new Font("Microsoft YaHei UI", 8f), Radius = 6f
        };
        cardBg.Controls.Add(resetPosBtn);

        string[] dateFontFamilies = {
            "Microsoft YaHei UI", "DengXian Light", "Segoe UI Light", "Bahnschrift",
            "Consolas", "Georgia", "FangSong", "KaiTi"
        };
        string[] dateFontNames = {
            "雅黑清晰 · YaHei", "纤细等线 · DengXian", "极细现代 · Segoe", "工业德标 · Bahnschrift",
            "仪盘等宽 · Consolas", "典雅衬线 · Georgia", "书卷仿宋 · 仿宋", "清雅楷体 · 楷体"
        };
        int selDateFont = Array.IndexOf(dateFontFamilies, p.DateTypeface);
        int initDateFontIdx = selDateFont >= 0 && p.DateWeight == 0 ? selDateFont : -1;
        var dateFontDrop = new AtelierVisualPicker(dateFontNames, Math.Max(0, initDateFontIdx), 4, "精选日期与星期展示字体（8 款 · 实时预览）", false,
            delegate(int idx, Graphics g, Rectangle r) {
                using (var bbr = new SolidBrush(Ink(0))) g.FillRectangle(bbr, r);
                string fname = idx < 0 ? p.DateTypeface : dateFontFamilies[idx];
                FontStyle fst = idx < 0 ? (FontStyle)(p.DateWeight & 3) : FontStyle.Regular;
                float px = Math.Max(9f, r.Height * 0.44f);
                Font sampleFont;
                try { sampleFont = new Font(fname, px, fst, GraphicsUnit.Pixel); }
                catch (ArgumentException) { sampleFont = new Font("Microsoft YaHei UI", px, FontStyle.Regular, GraphicsUnit.Pixel); }
                using (sampleFont)
                using (var fbr = new SolidBrush(Ink(1)))
                using (var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center }) {
                    g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;
                    g.DrawString("12月6日 · 周日", sampleFont, fbr, new RectangleF(r.X, r.Y, r.Width, r.Height), sf);
                }
            }) { Bounds = new Rectangle(18, 36, 250, 28) };
        if (initDateFontIdx < 0) dateFontDrop.SetCustomLabel("自选 · " + p.DateTypeface);
        dateFontPickerRef = dateFontDrop;
        cardBg.Controls.Add(dateFontDrop);

        Action chooseDateFont = delegate {
            f.SuspendAutoHide++;
            try {
                using (var initial = DateDialFont(14))
                using (var dialog = new FontDialog { Font = initial, FontMustExist = true, AllowVectorFonts = true, AllowSimulations = false, ShowEffects = false }) {
                    if (dialog.ShowDialog(f) != DialogResult.OK) return;
                    p.DateTypeface = dialog.Font.Name; p.DateWeight = (int)dialog.Font.Style & 3;
                    dateFontDrop.SetCustomLabel("自选 · " + p.DateTypeface);
                    RefreshDial(); Save();
                }
            } finally {
                f.SuspendAutoHide = Math.Max(0, f.SuspendAutoHide - 1);
                if (!f.IsDisposed && f.Visible) f.Activate();
            }
        };
        var chooseDateBtn = new AtelierButton { Variant = ButtonVariant.Secondary, Text = "字体…", Bounds = new Rectangle(276, 36, 76, 28), Radius = 8f };
        chooseDateBtn.Click += delegate { chooseDateFont(); };
        cardBg.Controls.Add(chooseDateBtn);

        dateFontDrop.SelectedIndexChanged += delegate(int index) {
            if (index < 0 || index >= dateFontFamilies.Length) return;
            p.DateTypeface = dateFontFamilies[index]; p.DateWeight = 0;
            RefreshDial(); Save();
        };

        MakeLabel(cardBg, "日期字号", 18, 74, 8.8f, AtelierTheme.Ink);
        var dateSizeVal = MakeLabel(cardBg, p.DateFontScale + "%", 316, 74, 8.8f, AtelierTheme.Accent);
        var dateSlider = new AtelierSlider(60, 160, p.DateFontScale) { Bounds = new Rectangle(88, 70, 222, 24) };
        dateSlider.ValueChanged += delegate(int v) { p.DateFontScale = v; dateSizeVal.Text = v + "%"; RefreshDial(); Save(); };
        cardBg.Controls.Add(dateSlider);

        MakeLabel(cardBg, "左右微调", 18, 106, 8.8f, AtelierTheme.Ink);
        var offXVal = MakeLabel(cardBg, (p.DateOffsetX > 0 ? "+" : "") + p.DateOffsetX, 316, 106, 8.8f, AtelierTheme.Accent);
        var offXSlider = new AtelierSlider(-60, 60, p.DateOffsetX) { Bounds = new Rectangle(88, 102, 222, 24) };
        offXSlider.ValueChanged += delegate(int v) { p.DateOffsetX = v; offXVal.Text = (v > 0 ? "+" : "") + v; RefreshDial(); Save(); };
        cardBg.Controls.Add(offXSlider);

        MakeLabel(cardBg, "上下微调", 18, 138, 8.8f, AtelierTheme.Ink);
        var offYVal = MakeLabel(cardBg, (p.DateOffsetY > 0 ? "+" : "") + p.DateOffsetY, 316, 138, 8.8f, AtelierTheme.Accent);
        var offYSlider = new AtelierSlider(-20, 40, p.DateOffsetY) { Bounds = new Rectangle(88, 134, 222, 24) };
        offYSlider.ValueChanged += delegate(int v) { p.DateOffsetY = v; offYVal.Text = (v > 0 ? "+" : "") + v; RefreshDial(); Save(); };
        cardBg.Controls.Add(offYSlider);

        resetPosBtn.Click += delegate {
            offXSlider.Value = 0; offYSlider.Value = 0;
            p.DateOffsetX = 0; p.DateOffsetY = 0;
            offXVal.Text = "0"; offYVal.Text = "0";
            RefreshDial(); Save();
        };

        MakeLabel(cardBg, "底纹质感", 18, 174, 8.8f, AtelierTheme.Ink);
        string[] patternNames = {
            "纯色", "丝缎光泽", "波点阵列", "精工网格", "碳纤斜纹", "拉丝金属", "日内瓦波纹", "径向光晕",
            "巴黎钉纹", "太阳放射纹", "蜂巢晶格", "磨砂微粒", "鱼鳞珍珠纹", "几何人字纹", "极光玻璃渐变", "黑胶同心纹"
        };
        var patDrop = new AtelierVisualPicker(patternNames, p.Pattern, 4, "选择表盘底纹质感（16 款 · 实时预览）", false,
            delegate(int idx, Graphics g, Rectangle r) {
                DrawPatternSample(g, r, idx, Ink(0), Ink(1), 255, Math.Max(0.65f, WindowScale() * 0.72f), false);
            }) {
            Bounds = new Rectangle(102, 168, 250, 28)
        };
        patDrop.SelectedIndexChanged += delegate(int v) { p.Pattern = v; RefreshDial(); Save(); };
        patPickerRef = patDrop;
        cardBg.Controls.Add(patDrop);

        MakeLabel(cardBg, "背景透明", 18, 210, 8.8f, AtelierTheme.Ink);
        var opValLabel = MakeLabel(cardBg, p.BackgroundPercent + "%", 316, 210, 8.8f, AtelierTheme.Accent);
        var opSlider = new AtelierSlider(0, 100, p.BackgroundPercent) { Bounds = new Rectangle(88, 206, 222, 24) };
        opSlider.ValueChanged += delegate(int v) { p.BackgroundPercent = v; opValLabel.Text = v + "%"; ApplyStyle(); Save(); };
        cardBg.Controls.Add(opSlider);

        AddColorSection(cardBg, "背景颜色", 240, false, f);

        // 右栏：行为与细节
        MakeLabel(cardOpts, "显示细节与交互", 18, 12, 9.2f, AtelierTheme.Muted);
        MakeLabel(cardOpts, "日期与星期", 18, 42, 9f, AtelierTheme.Ink);
        AtelierToggle minimalTog = null;
        var wkSeg = new AtelierSegmented(new[] { "隐藏", "中文", "英文" }, p.Weekday) { Bounds = new Rectangle(106, 37, 190, 28), Font = new Font("Microsoft YaHei UI", 8.5f) };
        wkSeg.SelectedIndexChanged += delegate(int i) { p.Weekday = i; if (i != 0 && minimalTog != null) minimalTog.Checked = false; ApplyStyle(); Save(); };
        cardOpts.Controls.Add(wkSeg);

        int ty = 74, tStep = 31;
        minimalTog = new AtelierToggle { Text = "仅显示时间", Checked = p.Minimal, Bounds = new Rectangle(18, ty, 278, 27) };
        minimalTog.CheckedChanged += delegate(bool b) { p.Minimal = b; ApplyStyle(); if (!full) FitScreen(); Save(); };
        cardOpts.Controls.Add(minimalTog);

        Action<string, bool, Action<bool>> addOpt = delegate(string label, bool val, Action<bool> cb) {
            ty += tStep;
            var t = new AtelierToggle { Text = label, Checked = val, Bounds = new Rectangle(18, ty, 278, 27) };
            t.CheckedChanged += cb;
            cardOpts.Controls.Add(t);
        };
        addOpt("显示秒数", p.Seconds, delegate(bool b) { p.Seconds = b; ApplyStyle(); Save(); });
        addOpt("显示微秒跳动", p.Microseconds, delegate(bool b) { p.Microseconds = b; UpdateClock(); Save(); });
        addOpt("显示日期", p.Date, delegate(bool b) { p.Date = b; if (b) minimalTog.Checked = false; ApplyStyle(); Save(); });
        addOpt("日期加粗", p.BoldDate, delegate(bool b) { p.BoldDate = b; RefreshDial(); Save(); });
        addOpt("12 小时制", p.TwelveHour, delegate(bool b) { p.TwelveHour = b; RefreshDial(); Save(); });
        addOpt("窗口置顶", p.Pin, delegate(bool b) { p.Pin = b; bool wantTop = full || b; if (TopMost != wantTop) TopMost = wantTop; Save(); });
        addOpt("提醒音效", p.Sound, delegate(bool b) { p.Sound = b; Save(); });
        addOpt("锁定位置与大小", p.Locked, delegate(bool b) { p.Locked = b; Save(); });
        addOpt("鼠标穿透模式", p.Pass, delegate(bool b) { p.Pass = b; ApplyStyle(); Save(); });
        AtelierToggle startupTog = null;
        bool revertingStartup = false;
        ty += tStep;
        startupTog = new AtelierToggle { Text = "开机自动启动", Checked = StartupHelper.IsEnabled(), Bounds = new Rectangle(18, ty, 278, 27) };
        startupTog.CheckedChanged += delegate(bool b) {
            if (revertingStartup) return;
            if (!StartupHelper.SetEnabled(b)) {
                revertingStartup = true;
                startupTog.Checked = !b;
                revertingStartup = false;
            }
        };
        cardOpts.Controls.Add(startupTog);
        addOpt("启动时驻留后台", p.StartInBackground, delegate(bool b) { p.StartInBackground = b; Save(); });

        MakeLabel(cardOpts, "右键钟面呼出控制中心 · 托盘图标可隐藏/显示", 18, 492, 8f, AtelierTheme.Subtle);
        MakeLabel(cardOpts, "穿透时悬停钟面右上角 ··· 呼出 · 拖动边缘缩放", 18, 511, 8f, AtelierTheme.Subtle);

        // --------------------------------------------------------------------
        // 页 2：正计时（微秒实时表盘 + 时间节点记次列表）
        // --------------------------------------------------------------------
        var pgSw = pages[1];
        var swCard = new AtelierCard { Bounds = new Rectangle(0, 0, 698, 232) };
        var lapCard = new AtelierCard { Bounds = new Rectangle(0, 246, 698, 292) };
        pgSw.Controls.Add(swCard); pgSw.Controls.Add(lapCard);

        swStateLabel = new Label {
            Bounds = new Rectangle(0, 18, 698, 22), TextAlign = ContentAlignment.MiddleCenter,
            ForeColor = AtelierTheme.Accent, BackColor = Color.Transparent, Font = new Font("Microsoft YaHei UI", 9.5f)
        };
        swCard.Controls.Add(swStateLabel);

        swDisplay = new Label {
            Bounds = new Rectangle(110, 48, 390, 92), TextAlign = ContentAlignment.MiddleRight,
            ForeColor = AtelierTheme.Ink, BackColor = Color.Transparent, Font = new Font("Segoe UI Light", 48f)
        };
        swCard.Controls.Add(swDisplay);

        swMicroDisplay = new Label {
            Bounds = new Rectangle(496, 86, 120, 46), TextAlign = ContentAlignment.BottomLeft,
            ForeColor = AtelierTheme.Muted, BackColor = Color.Transparent, Font = new Font("Consolas", 18f)
        };
        swCard.Controls.Add(swMicroDisplay);

        swAction = new AtelierButton {
            Variant = ButtonVariant.Primary, Pill = true, Text = "开始计时",
            Bounds = new Rectangle(146, 162, 134, 40), Font = new Font("Microsoft YaHei UI", 9.5f)
        };
        swAction.Click += delegate { mode = 1; if (watch.IsRunning) watch.Stop(); else watch.Start(); UpdateClock(); };
        swCard.Controls.Add(swAction);

        swLapBtn = new AtelierButton {
            Variant = ButtonVariant.Secondary, Pill = true, IconKind = "flag", Text = "记节点",
            Bounds = new Rectangle(294, 162, 124, 40), Font = new Font("Microsoft YaHei UI", 9.5f)
        };
        swLapBtn.Click += delegate { RecordLap(); };
        swCard.Controls.Add(swLapBtn);

        var swReset = new AtelierButton {
            Variant = ButtonVariant.Secondary, Pill = true, Text = "归零",
            Bounds = new Rectangle(432, 162, 114, 40), Font = new Font("Microsoft YaHei UI", 9.5f)
        };
        swReset.Click += delegate { mode = 1; ResetStopwatch(); };
        swCard.Controls.Add(swReset);

        MakeLabel(lapCard, "时间节点", 20, 14, 9.5f, AtelierTheme.Muted);
        var clearLapsBtn = new AtelierButton {
            Variant = ButtonVariant.Ghost, Text = "清空节点",
            Bounds = new Rectangle(602, 10, 78, 26), Font = new Font("Microsoft YaHei UI", 8.5f)
        };
        clearLapsBtn.Click += delegate { laps.Clear(); if (lapPanel != null) lapPanel.RefreshLaps(); };
        lapCard.Controls.Add(clearLapsBtn);

        lapPanel = new LapListPanel(laps) { Bounds = new Rectangle(16, 44, 666, 236) };
        lapCard.Controls.Add(lapPanel);

        // --------------------------------------------------------------------
        // 页 3：倒计时（含默认倒计时时长设置）
        // --------------------------------------------------------------------
        var pgCd = pages[2];
        var cdCard = new AtelierCard { Bounds = new Rectangle(68, 12, 562, 496) };
        pgCd.Controls.Add(cdCard);

        cdStateLabel = new Label {
            Bounds = new Rectangle(0, 24, 562, 22), TextAlign = ContentAlignment.MiddleCenter,
            ForeColor = AtelierTheme.Accent, BackColor = Color.Transparent, Font = new Font("Microsoft YaHei UI", 9f)
        };
        cdCard.Controls.Add(cdStateLabel);

        cdDisplay = new Label {
            Bounds = new Rectangle(0, 50, 562, 86), TextAlign = ContentAlignment.MiddleCenter,
            ForeColor = AtelierTheme.Ink, BackColor = Color.Transparent, Font = new Font("Segoe UI Light", 44f)
        };
        cdCard.Controls.Add(cdDisplay);

        duration = new DurationStepper(DateTime.Today.AddSeconds(p.Duration)) { Location = new Point(123, 152) };
        duration.ValueChanged += delegate {
            if (duration.Value.TimeOfDay == TimeSpan.Zero) { duration.Value = duration.Value.Date.AddSeconds(1); return; }
            p.Duration = (int)duration.Value.TimeOfDay.TotalSeconds;
            remaining = TimeSpan.FromSeconds(p.Duration);
            Save(); UpdateClock();
        };
        cdCard.Controls.Add(duration);

        int[] presets = { 5, 15, 25, 60 };
        for (int i = 0; i < presets.Length; i++) {
            int mins = presets[i];
            var qb = new AtelierButton {
                Variant = ButtonVariant.Secondary, Pill = true, Text = mins + " 分钟",
                Bounds = new Rectangle(123 + i * 81, 260, 72, 30), Font = new Font("Microsoft YaHei UI", 8.5f)
            };
            qb.Click += delegate { if (!counting) duration.Value = DateTime.Today.AddMinutes(mins); };
            cdCard.Controls.Add(qb);
        }

        var defLabel = MakeLabel(cdCard, "右键默认倒计时   " + FormatDurationBadge(p.DefaultDuration), 123, 318, 9f, AtelierTheme.Muted);
        var setDefBtn = new AtelierButton {
            Variant = ButtonVariant.Secondary, Pill = true, Text = "设为默认",
            Bounds = new Rectangle(345, 313, 94, 28), Font = new Font("Microsoft YaHei UI", 8.5f)
        };
        setDefBtn.Click += delegate {
            p.DefaultDuration = p.Duration;
            Save();
            defLabel.Text = "右键默认倒计时   " + FormatDurationBadge(p.DefaultDuration);
            setDefBtn.Text = "已设为默认 ✓";
            var rt = new System.Windows.Forms.Timer { Interval = 1400 };
            rt.Tick += delegate {
                rt.Stop(); rt.Dispose();
                if (!setDefBtn.IsDisposed) setDefBtn.Text = "设为默认";
            };
            rt.Start();
        };
        cdCard.Controls.Add(setDefBtn);

        cdAction = new AtelierButton {
            Variant = ButtonVariant.Primary, Pill = true, Text = "开始倒计时",
            Bounds = new Rectangle(154, 382, 134, 42), Font = new Font("Microsoft YaHei UI", 9.5f)
        };
        cdAction.Click += delegate {
            mode = 2;
            if (counting) { remaining = LeftTime(); if (remaining < TimeSpan.Zero) remaining = TimeSpan.Zero; counting = false; }
            else { if (remaining <= TimeSpan.Zero) remaining = TimeSpan.FromSeconds(p.Duration); deadline = elapsed.Elapsed + remaining; counting = true; }
            UpdateClock();
        };
        cdCard.Controls.Add(cdAction);

        var cdReset = new AtelierButton {
            Variant = ButtonVariant.Secondary, Pill = true, Text = "重置",
            Bounds = new Rectangle(304, 382, 104, 42), Font = new Font("Microsoft YaHei UI", 9.5f)
        };
        cdReset.Click += delegate { mode = 2; counting = false; remaining = TimeSpan.FromSeconds(p.Duration); UpdateClock(); };
        cdCard.Controls.Add(cdReset);

        // --------------------------------------------------------------------
        // 页 4：闹钟
        // --------------------------------------------------------------------
        var pgAlarm = pages[3];
        alarmCountLabel = MakeLabel(pgAlarm, "", 2, 10, 9.5f, AtelierTheme.Muted);

        var addAlarmBtn = new AtelierButton {
            Variant = ButtonVariant.Primary, IconKind = "plus", Text = "添加闹钟", Pill = true,
            Bounds = new Rectangle(574, 2, 124, 34), Font = new Font("Microsoft YaHei UI", 9f)
        };
        addAlarmBtn.Click += delegate { EditAlarm(f, -1); };
        pgAlarm.Controls.Add(addAlarmBtn);

        alarmCards = new AlarmCardList(p.Alarms,
            delegate(int idx, bool enabled) {
                if (idx >= 0 && idx < p.Alarms.Count) {
                    p.Alarms[idx].Enabled = enabled;
                    if (enabled) {
                        var now = Now;
                        var next = now.Date + p.Alarms[idx].Next.TimeOfDay;
                        if (next <= now) next = next.AddDays(1);
                        p.Alarms[idx].Next = next;
                    }
                    Save();
                    if (alarmCountLabel != null) {
                        int active = p.Alarms.Count(a => a.Enabled);
                        alarmCountLabel.Text = string.Format("已启用 {0} 个 · 共 {1} 个", active, p.Alarms.Count);
                    }
                }
            },
            delegate(int idx) { EditAlarm(f, idx); },
            delegate(int idx) {
                if (idx >= 0 && idx < p.Alarms.Count) { p.Alarms.RemoveAt(idx); Save(); RefreshAlarms(); }
            }) {
            Bounds = new Rectangle(0, 50, 698, 468)
        };
        pgAlarm.Controls.Add(alarmCards);

        // --------------------------------------------------------------------
        // 页 5：提醒（6 款玻璃提示卡 + 18 款全屏光影）
        // --------------------------------------------------------------------
        var pgAnim = pages[4];
        for (int i = 0; i < 2; i++) {
            bool hourly = i == 0;
            var card = new AtelierCard { Bounds = new Rectangle(i * 356, 8, 342, 344) };
            pgAnim.Controls.Add(card);

            MakeLabel(card, hourly ? "整点报时" : "闹钟与倒计时", 22, 22, 11.5f, AtelierTheme.Ink);
            MakeLabel(card, hourly ? "每逢整点以轻盈全屏光影柔和报时" : "闹钟响起或倒计时归零时触发", 22, 48, 8.2f, AtelierTheme.Subtle);

            if (hourly) {
                var hrTog = new AtelierToggle { Text = "开启整点报时", Checked = p.Hourly, Bounds = new Rectangle(22, 84, 298, 28) };
                hrTog.CheckedChanged += delegate(bool b) { p.Hourly = b; Save(); };
                card.Controls.Add(hrTog);
            }

            int baseY = 128;
            MakeLabel(card, "提示卡动效", 22, baseY, 8.8f, AtelierTheme.Muted);
            var motDrop = new AtelierDropdown(motions, hourly ? p.HourMotion : p.AlarmMotion) { Bounds = new Rectangle(22, baseY + 24, 298, 32) };
            motDrop.SelectedIndexChanged += delegate(int v) { if (hourly) p.HourMotion = v; else p.AlarmMotion = v; Save(); };
            card.Controls.Add(motDrop);

            MakeLabel(card, "全屏光影特效（点开可视化画廊）", 22, baseY + 74, 8.8f, AtelierTheme.Muted);
            var effDrop = new AtelierVisualPicker(screenEffects, hourly ? p.HourScreenEffect : p.AlarmScreenEffect, 5,
                (hourly ? "整点报时" : "闹钟与倒计时") + " · 全屏光影画廊（28 款）", true,
                delegate(int idx, Graphics g, Rectangle r) {
                    var thumb = ScreenEffect.GetThumbnail(idx, r.Width, r.Height);
                    g.DrawImage(thumb, r);
                }) { Bounds = new Rectangle(22, baseY + 98, 298, 34) };
            effDrop.SelectedIndexChanged += delegate(int v) { if (hourly) p.HourScreenEffect = v; else p.AlarmScreenEffect = v; Save(); };
            effDrop.PreviewRequested += delegate {
                Notify(hourly ? "整点报时" : "闹钟提醒", hourly ? Now.ToString("HH:00") : "此刻宜稍作歇息", hourly, true);
            };
            card.Controls.Add(effDrop);

            var prevBtn = new AtelierButton {
                Variant = ButtonVariant.Primary, IconKind = "play", Text = "预览光影效果", Pill = true,
                Bounds = new Rectangle(22, 284, 152, 36), Font = new Font("Microsoft YaHei UI", 9f)
            };
            prevBtn.Click += delegate {
                Notify(hourly ? "整点报时" : "闹钟提醒", hourly ? Now.ToString("HH:00") : "此刻宜稍作歇息", hourly, true);
            };
            card.Controls.Add(prevBtn);
        }
        MakeLabel(pgAnim, "点击上方选框即可打开可视化网格画廊浏览全部 28 款光影缩略图，选中即刻实时预览（鼠标完全穿透）。", 4, 376, 8.5f, AtelierTheme.Subtle);

        // --------------------------------------------------------------------
        // 页 6：校时
        // --------------------------------------------------------------------
        var pgSync = pages[5];
        var syncCard = new AtelierCard { Bounds = new Rectangle(0, 8, 698, 236) };
        pgSync.Controls.Add(syncCard);

        syncDotPanel = new Panel { Bounds = new Rectangle(26, 33, 14, 14), BackColor = AtelierTheme.CardBg };
        syncDotPanel.Paint += delegate(object s, PaintEventArgs e) {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            Color c = fetching ? AtelierTheme.Accent : (source != "" ? AtelierTheme.Success : AtelierTheme.Subtle);
            using (var halo = new SolidBrush(Color.FromArgb(60, c))) e.Graphics.FillEllipse(halo, 0, 0, 13, 13);
            using (var dot = new SolidBrush(c)) e.Graphics.FillEllipse(dot, 3, 3, 7, 7);
        };
        syncCard.Controls.Add(syncDotPanel);

        syncTitleLabel = MakeLabel(syncCard, syncStatus, 48, 28, 12f, AtelierTheme.Ink);
        syncDetailLabel = new Label {
            Bounds = new Rectangle(48, 66, 600, 56),
            ForeColor = AtelierTheme.Muted, BackColor = Color.Transparent,
            Font = new Font("Microsoft YaHei UI", 9f)
        };
        syncCard.Controls.Add(syncDetailLabel);

        var syncNowBtn = new AtelierButton {
            Variant = ButtonVariant.Primary, IconKind = "sync", Text = "立即校时", Pill = true,
            Bounds = new Rectangle(48, 148, 132, 38), Font = new Font("Microsoft YaHei UI", 9f)
        };
        syncNowBtn.Click += delegate { SyncTime(); };
        syncCard.Controls.Add(syncNowBtn);

        MakeLabel(pgSync, "启动时自动连接 NTP 标准时间源校准，此后每 30 分钟后台静默校时一次。", 4, 264, 8.5f, AtelierTheme.Subtle);

        select(mode);
        f.KeyPreview = true;
        f.KeyDown += delegate(object o, KeyEventArgs k) {
            if (k.KeyCode == Keys.F11 || (full && k.KeyCode == Keys.Escape)) { k.Handled = true; ToggleFull(); }
            else if (k.KeyCode == Keys.Escape) { k.Handled = true; f.CloseAnimated(); }
        };

        ScaleDialog(f);
        var area = Visible ? Screen.FromControl(this).WorkingArea : Screen.FromPoint(Location).WorkingArea;
        Rectangle anchor = Visible ? Bounds : new Rectangle(area.Right - f.Width - 28, area.Top + 28, 1, 1);
        Point finalPos = PanelPosition(anchor, f.Size, area, Math.Max(10, (int)(12 * WindowScale())));
        f.FormClosed += delegate {
            lastPanelClosed = DateTime.UtcNow;
            panel = null; patPickerRef = null; timeFontPickerRef = null; dateFontPickerRef = null; alarmCards = null; lapPanel = null;
            syncTitleLabel = null; syncDetailLabel = null; syncDotPanel = null;
        };
        panel = f;
        RefreshAlarms();
        UpdateClock();
        f.ShowAnimated(Visible ? (IWin32Window)this : null, finalPos);
    }

    internal static Point PanelPosition(Rectangle clock, Size panel, Rectangle area, int gap) {
        int x = clock.Left, y = clock.Bottom + gap;
        if (area.Bottom - y < panel.Height) {
            if (clock.Top - area.Top >= panel.Height + gap) y = clock.Top - panel.Height - gap;
            else if (area.Right - clock.Right >= panel.Width + gap) { x = clock.Right + gap; y = clock.Top; }
            else if (clock.Left - area.Left >= panel.Width + gap) { x = clock.Left - panel.Width - gap; y = clock.Top; }
            else y = clock.Top + clock.Height / 2 < area.Top + area.Height / 2 ? clock.Bottom + gap : clock.Top - panel.Height - gap;
        }
        return new Point(Math.Max(area.Left, Math.Min(x, area.Right - panel.Width)), Math.Max(area.Top, Math.Min(y, area.Bottom - panel.Height)));
    }
    void ScaleDialog(Form f) {
        f.AutoScaleMode = AutoScaleMode.None;
        float scale = WindowScale();
        if (Math.Abs(scale - 1f) > 0.01f) f.Scale(new SizeF(scale, scale));
    }

    [STAThread]
    public static void Main() {
        try { SetProcessDpiAwarenessContext(new IntPtr(-4)); } catch (EntryPointNotFoundException) { SetProcessDPIAware(); }
        bool first;
        using (var mutex = new Mutex(true, "Local\\PocketDesktopClock_26", out first)) {
            if (!first && !SwitchFromPrevious(mutex)) return;
            Application.EnableVisualStyles(); Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new DeskClock());
        }
    }

    static bool SwitchFromPrevious(Mutex mutex) {
        string folder = Path.GetDirectoryName(Application.ExecutablePath);
        string previous9 = Path.GetFullPath(Path.Combine(folder, "..", "第9版-纯白界面与背景配色", "桌面小时钟.exe"));
        string previous8 = Path.GetFullPath(Path.Combine(folder, "..", "第8版-随钟设置与多彩动效", "桌面小时钟.exe"));
        foreach (var proc in Process.GetProcessesByName(Path.GetFileNameWithoutExtension(Application.ExecutablePath))) using (proc) {
            try {
                if (proc.Id == Process.GetCurrentProcess().Id || proc.MainWindowTitle != "桌面小时钟") continue;
                string running = proc.MainModule.FileName;
                bool isOld = string.Equals(running, previous9, StringComparison.OrdinalIgnoreCase)
                    || string.Equals(running, previous8, StringComparison.OrdinalIgnoreCase);
                if (!isOld) continue;
                if (MessageBox.Show("现在切换到最新版云边小时钟吗？原有闹钟与外观设置将自动保留。", "云边小时钟", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return false;
                if (proc.CloseMainWindow() && proc.WaitForExit(5000)) {
                    try { if (mutex.WaitOne(1500)) return true; } catch (AbandonedMutexException) { return true; }
                }
                break;
            } catch (InvalidOperationException) { } catch (System.ComponentModel.Win32Exception) { }
        }
        MessageBox.Show("云边小时钟已在运行。点击任务栏通知区域里的时钟图标即可打开设置。", "云边小时钟");
        return false;
    }
}

// ============================================================================
// 7. 鼠标穿透时的右上角极简浮标
// ============================================================================
sealed class MenuTab : Form {
    protected override bool ShowWithoutActivation { get { return true; } }
    protected override CreateParams CreateParams { get { var cp = base.CreateParams; cp.ExStyle |= 0x08000080; return cp; } }
    public MenuTab(Action open) {
        Text = AccessibleName = "时钟设置"; AccessibleRole = AccessibleRole.PushButton;
        FormBorderStyle = FormBorderStyle.None; StartPosition = FormStartPosition.Manual; ShowInTaskbar = false;
        BackColor = Color.FromArgb(23, 26, 33); DoubleBuffered = true; Cursor = Cursors.Hand;
        MouseClick += delegate(object sender, MouseEventArgs e) { if (e.Button == MouseButtons.Left || e.Button == MouseButtons.Right) open(); };
    }
    protected override void OnHandleCreated(EventArgs e) {
        base.OnHandleCreated(e);
        DwmHelper.TryStyleWindow(Handle, false, Color.FromArgb(50, 56, 70));
    }
    protected override void OnPaint(PaintEventArgs e) {
        base.OnPaint(e); var g = e.Graphics; g.SmoothingMode = SmoothingMode.AntiAlias;
        float d = Height * .18f;
        using (var br = new SolidBrush(Color.FromArgb(130, 185, 255)))
            for (int i = -1; i <= 1; i++) g.FillEllipse(br, Width * .5f + i * d * 2.1f - d / 2, Height * .5f - d / 2, d, d);
    }
}

// ============================================================================
// 8. 设置外壳（丝滑高帧率弹出/收起动画 + 点击外部自动收起）与闹钟编辑弹窗
// ============================================================================
sealed class SettingsShell : Form {
    internal Control CloseButton;
    public int SuspendAutoHide;
    bool dwmRounded, closingAnim, closingImmediate, everActivated;
    DateTime shownAt = DateTime.MinValue;
    System.Windows.Forms.Timer animTimer;

    public SettingsShell() {
        BackColor = AtelierTheme.WindowBg;
        ForeColor = AtelierTheme.Ink;
        DoubleBuffered = true;
        MaximizeBox = false;
        ShowInTaskbar = false;
        Icon = DeskClock.CreateAppIcon();
    }

    public void ShowAnimated(IWin32Window owner, Point finalPos) {
        float scale = Math.Max(1f, DeviceDpi / 96f);
        int offset = (int)Math.Round(14 * scale);
        Location = new Point(finalPos.X, finalPos.Y + offset);
        Opacity = 0;
        shownAt = DateTime.UtcNow;
        Show(owner);
        Activate();
        RunSlideFade(true, finalPos.Y + offset, finalPos.Y, 200, null);
    }

    public void CloseAnimated() {
        if (IsDisposed || closingAnim || closingImmediate) return;
        closingAnim = true;
        int startY = Top;
        float scale = Math.Max(1f, DeviceDpi / 96f);
        int endY = startY + (int)Math.Round(10 * scale);
        RunSlideFade(false, startY, endY, 150, delegate { CloseImmediate(); });
    }

    public void CloseImmediate() {
        closingImmediate = true;
        if (animTimer != null) { animTimer.Stop(); animTimer.Dispose(); animTimer = null; }
        if (!IsDisposed) Close();
    }

    void RunSlideFade(bool entering, int startY, int endY, int durationMs, Action done) {
        if (animTimer != null) { animTimer.Stop(); animTimer.Dispose(); animTimer = null; }
        var sw = Stopwatch.StartNew();
        animTimer = new System.Windows.Forms.Timer { Interval = 8 };
        animTimer.Tick += delegate {
            if (IsDisposed) { animTimer.Stop(); animTimer.Dispose(); animTimer = null; return; }
            double p = Math.Min(1.0, sw.Elapsed.TotalMilliseconds / durationMs);
            double ease = entering ? (1.0 - Math.Pow(1.0 - p, 4.0)) : Math.Pow(p, 2.6);
            Opacity = entering ? ease : (1.0 - ease);
            Top = startY + (int)Math.Round((endY - startY) * ease);
            if (p >= 1.0) {
                animTimer.Stop();
                animTimer.Dispose();
                animTimer = null;
                if (done != null) done();
            }
        };
        animTimer.Start();
    }

    [DllImport("user32.dll")] static extern IntPtr GetForegroundWindow();
    [DllImport("user32.dll")] static extern uint GetWindowThreadProcessId(IntPtr hwnd, out uint pid);

    internal bool ShouldAutoClose() {
        if (IsDisposed || !Visible || closingAnim || closingImmediate || SuspendAutoHide > 0) return false;
        if (!everActivated || (DateTime.UtcNow - shownAt).TotalMilliseconds < 250) return false;
        IntPtr fg = GetForegroundWindow();
        if (fg == Handle) return false;
        uint curPid = (uint)Process.GetCurrentProcess().Id;
        uint fgPid = 0;
        if (fg != IntPtr.Zero) GetWindowThreadProcessId(fg, out fgPid);

        if (Bounds.Contains(Cursor.Position)) {
            return fg != IntPtr.Zero && fgPid != curPid;
        }
        if (fg == IntPtr.Zero || fgPid != curPid) return true;
        return ActiveForm != this;
    }

    protected override void OnActivated(EventArgs e) {
        base.OnActivated(e);
        everActivated = true;
    }

    protected override void OnDeactivate(EventArgs e) {
        base.OnDeactivate(e);
        if (closingImmediate || closingAnim || SuspendAutoHide > 0) return;
        var check = new System.Windows.Forms.Timer { Interval = 45 };
        check.Tick += delegate {
            check.Stop();
            check.Dispose();
            if (ShouldAutoClose()) CloseAnimated();
        };
        check.Start();
    }

    protected override void OnFormClosed(FormClosedEventArgs e) {
        if (animTimer != null) { animTimer.Stop(); animTimer.Dispose(); animTimer = null; }
        base.OnFormClosed(e);
    }

    protected override void OnHandleCreated(EventArgs e) {
        base.OnHandleCreated(e);
        dwmRounded = DwmHelper.TryStyleWindow(Handle, AtelierTheme.IsLight, AtelierTheme.CardBorder);
    }
    protected override void OnPaint(PaintEventArgs e) {
        base.OnPaint(e);
        if (!dwmRounded) {
            using (var pen = new Pen(AtelierTheme.CardBorder, 1f))
                e.Graphics.DrawRectangle(pen, 0, 0, Width - 1, Height - 1);
        }
    }
    protected override void WndProc(ref Message message) {
        if (message.Msg == 0x00A3) return;
        base.WndProc(ref message);
        if (message.Msg == 0x84 && message.Result == (IntPtr)1) {
            var pt = PointToClient(Cursor.Position);
            if (pt.Y < 76 * Math.Max(1f, DeviceDpi / 96f) && (CloseButton == null || !CloseButton.Bounds.Contains(pt)))
                message.Result = (IntPtr)2;
        }
    }
}

sealed class EditAlarmDialog : Form {
    readonly AtelierNumericCard hourCard, minCard;
    readonly AtelierTextBox msgBox;
    readonly AtelierToggle repeatTog, enableTog;

    public int SelectedHour { get { return hourCard.Value; } }
    public int SelectedMinute { get { return minCard.Value; } }
    public string AlarmMessage { get { return msgBox.Text; } }
    public bool RepeatDaily { get { return repeatTog.Checked; } }
    public bool AlarmEnabled { get { return enableTog.Checked; } }

    public EditAlarmDialog(AlarmEntry initial, bool isNew, float scale) {
        Text = isNew ? "添加闹钟" : "编辑闹钟";
        FormBorderStyle = FormBorderStyle.None;
        StartPosition = FormStartPosition.CenterParent;
        ClientSize = new Size(376, 344);
        BackColor = AtelierTheme.WindowBg;
        ForeColor = AtelierTheme.Ink;
        Font = new Font("Microsoft YaHei UI", 9f);
        DoubleBuffered = true;
        MaximizeBox = false;
        ShowInTaskbar = false;
        Icon = DeskClock.CreateAppIcon();

        var title = new Label {
            Text = Text, Location = new Point(24, 20), AutoSize = true,
            Font = new Font("Microsoft YaHei UI", 13f), ForeColor = AtelierTheme.Ink, BackColor = Color.Transparent
        };
        Controls.Add(title);

        var closeBtn = new AtelierButton { Variant = ButtonVariant.Ghost, IconKind = "close", Bounds = new Rectangle(328, 18, 28, 28), Radius = 7f };
        closeBtn.Click += delegate { DialogResult = DialogResult.Cancel; Close(); };
        Controls.Add(closeBtn);

        hourCard = new AtelierNumericCard("时", 0, 23, initial.Next.Hour) { Bounds = new Rectangle(74, 66, 98, 86) };
        minCard = new AtelierNumericCard("分", 0, 59, initial.Next.Minute) { Bounds = new Rectangle(204, 66, 98, 86) };
        Controls.Add(hourCard); Controls.Add(minCard);

        var colon = new Label {
            Text = ":", Bounds = new Rectangle(172, 74, 32, 56), TextAlign = ContentAlignment.MiddleCenter,
            Font = new Font("Segoe UI Light", 26f), ForeColor = AtelierTheme.Accent, BackColor = Color.Transparent
        };
        Controls.Add(colon);

        var msgLabel = new Label {
            Text = "提醒文字", Location = new Point(26, 170), AutoSize = true,
            Font = new Font("Microsoft YaHei UI", 8.8f), ForeColor = AtelierTheme.Muted, BackColor = Color.Transparent
        };
        Controls.Add(msgLabel);

        msgBox = new AtelierTextBox { Bounds = new Rectangle(24, 194, 328, 34), Text = initial.Message, MaxLength = 80, Font = new Font("Microsoft YaHei UI", 9.5f) };
        Controls.Add(msgBox);

        repeatTog = new AtelierToggle { Text = "每天重复", Checked = initial.Daily, Bounds = new Rectangle(24, 244, 152, 28) };
        enableTog = new AtelierToggle { Text = "启用闹钟", Checked = initial.Enabled, Bounds = new Rectangle(200, 244, 152, 28) };
        Controls.Add(repeatTog); Controls.Add(enableTog);

        var cancelBtn = new AtelierButton { Variant = ButtonVariant.Secondary, Pill = true, Text = "取消", Bounds = new Rectangle(144, 288, 96, 36) };
        cancelBtn.Click += delegate { DialogResult = DialogResult.Cancel; Close(); };
        Controls.Add(cancelBtn);

        var saveBtn = new AtelierButton { Variant = ButtonVariant.Primary, Pill = true, Text = "保存闹钟", Bounds = new Rectangle(250, 288, 102, 36) };
        saveBtn.Click += delegate { DialogResult = DialogResult.OK; Close(); };
        Controls.Add(saveBtn);

        KeyPreview = true;
        KeyDown += delegate(object o, KeyEventArgs k) {
            if (k.KeyCode == Keys.Escape) { DialogResult = DialogResult.Cancel; Close(); }
            else if (k.KeyCode == Keys.Enter) { DialogResult = DialogResult.OK; Close(); }
        };

        AutoScaleMode = AutoScaleMode.None;
        if (Math.Abs(scale - 1f) > 0.01f) Scale(new SizeF(scale, scale));
    }

    protected override void OnHandleCreated(EventArgs e) {
        base.OnHandleCreated(e);
        DwmHelper.TryStyleWindow(Handle, AtelierTheme.IsLight, AtelierTheme.CardBorder);
    }
    protected override void WndProc(ref Message m) {
        if (m.Msg == 0x00A3) return;
        base.WndProc(ref m);
        if (m.Msg == 0x84 && m.Result == (IntPtr)1 && PointToClient(Cursor.Position).Y < 56 * Math.Max(1f, DeviceDpi / 96f))
            m.Result = (IntPtr)2;
    }
}

// ============================================================================
// 9. 高帧率玻璃质感提示卡（清冷冰川蓝 / 深海蓝配色）
// ============================================================================
sealed class ReminderCard : Form {
    readonly string heading, message;
    readonly int motion;
    readonly bool brief;
    readonly Stopwatch life = new Stopwatch();
    readonly System.Windows.Forms.Timer anim = new System.Windows.Forms.Timer { Interval = 16 };
    Point target;
    Bitmap canvas;
    float dpiScale = 1f;

    protected override bool ShowWithoutActivation { get { return true; } }
    protected override CreateParams CreateParams {
        get { var cp = base.CreateParams; cp.ExStyle |= 0x08080080; return cp; }
    }

    public ReminderCard(string title, string text, int effect, bool transient) {
        Text = heading = title; message = text; motion = effect; brief = transient;
        FormBorderStyle = FormBorderStyle.None;
        ShowInTaskbar = false; TopMost = true; Cursor = Cursors.Hand;
        AccessibleName = title + " " + text;
        anim.Tick += delegate { RenderFrame(); };
        Shown += delegate { life.Start(); RenderFrame(); if (!IsDisposed) anim.Start(); };
        FormClosed += delegate { anim.Stop(); anim.Dispose(); if (canvas != null) canvas.Dispose(); };
        MouseClick += delegate { Close(); };
    }

    public void Place(Rectangle area, float dpi) {
        dpiScale = Math.Max(1f, dpi);
        int w = (int)Math.Round(384 * dpiScale);
        int h = (int)Math.Round(152 * dpiScale);
        ClientSize = new Size(w, h);
        target = new Point(area.Right - w - (int)(12 * dpiScale), area.Bottom - h - (int)(12 * dpiScale));
        StartPosition = FormStartPosition.Manual;
        Location = target;
        canvas = new Bitmap(w, h, PixelFormat.Format32bppPArgb);
    }

    void RenderFrame() {
        if (canvas == null || IsDisposed) return;
        double t = life.Elapsed.TotalSeconds;
        double dur = 5.2;
        if (brief && t >= dur) { Close(); return; }

        double enter = Math.Min(1.0, t / 0.45);
        double easeOut = 1.0 - Math.Pow(1.0 - enter, 3.0);
        double exit = brief && t > dur - 0.50 ? Math.Max(0.0, (dur - t) / 0.50) : 1.0;
        float alpha = (float)(easeOut * exit);

        int yOff = (int)Math.Round((1.0 - easeOut) * 16.0 * dpiScale);
        var pos = new Point(target.X, target.Y + yOff);
        if (Location != pos) Location = pos;

        using (var g = Graphics.FromImage(canvas)) {
            g.Clear(Color.Transparent);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;
            g.ScaleTransform(dpiScale, dpiScale);

            var cardRect = new RectangleF(16f, 12f, 352f, 120f);
            float rad = 16f;

            for (int i = 5; i >= 1; i--) {
                var sr = new RectangleF(cardRect.X - i * 1.4f, cardRect.Y + i * 1.8f, cardRect.Width + i * 2.8f, cardRect.Height + i * 2.2f);
                int sa = (int)((AtelierTheme.IsLight ? 14 : 26) * alpha * (6 - i) / 5f);
                using (var sb = new SolidBrush(Color.FromArgb(sa, 0, 0, 0)))
                    UiDraw.FillRoundRect(g, sb, sr, rad + i);
            }

            Color baseBg = AtelierTheme.IsLight ? Color.FromArgb((int)(246 * alpha), 250, 251, 253) : Color.FromArgb((int)(242 * alpha), 20, 23, 30);
            Color accent = AtelierTheme.Accent;
            Color ink = Color.FromArgb((int)(255 * alpha), AtelierTheme.Ink);
            Color muted = Color.FromArgb((int)(210 * alpha), AtelierTheme.Muted);
            Color accentA = Color.FromArgb((int)(255 * alpha), accent);

            using (var bg = new SolidBrush(baseBg))
                UiDraw.FillRoundRect(g, bg, cardRect, rad);

            using (var clipPath = UiDraw.RoundedRect(cardRect, rad))
            using (var topHighlight = new LinearGradientBrush(new PointF(cardRect.Left, cardRect.Top), new PointF(cardRect.Left, cardRect.Top + 42f),
                Color.FromArgb((int)((AtelierTheme.IsLight ? 120 : 22) * alpha), Color.White), Color.Transparent)) {
                g.SetClip(clipPath);
                g.FillRectangle(topHighlight, cardRect.Left, cardRect.Top, cardRect.Width, 42f);

                if (motion == 1) {
                    float sweep = (float)((t * 0.55) % 1.4) - 0.2f;
                    float sx = cardRect.Left + sweep * cardRect.Width;
                    var pts = new PointF[] {
                        new PointF(sx - 28f, cardRect.Top), new PointF(sx + 28f, cardRect.Top),
                        new PointF(sx - 12f, cardRect.Bottom), new PointF(sx - 68f, cardRect.Bottom)
                    };
                    using (var sh = new LinearGradientBrush(new PointF(sx - 60f, cardRect.Top), new PointF(sx + 24f, cardRect.Top),
                        Color.Transparent, Color.FromArgb((int)(42 * alpha), accent))) {
                        sh.SetBlendTriangularShape(0.5f);
                        g.FillPolygon(sh, pts);
                    }
                }

                if (motion == 2) {
                    float pulse = 0.55f + 0.45f * (float)Math.Sin(t * 2.6);
                    using (var glow = new LinearGradientBrush(new PointF(cardRect.Left, cardRect.Top), new PointF(cardRect.Left + 76f, cardRect.Top),
                        Color.FromArgb((int)(52 * pulse * alpha), accent), Color.Transparent))
                        g.FillRectangle(glow, cardRect.Left, cardRect.Top, 76f, cardRect.Height);
                    using (var bar = new SolidBrush(Color.FromArgb((int)((160 + 95 * pulse) * alpha), accent)))
                        UiDraw.FillRoundRect(g, bar, new RectangleF(cardRect.Left + 6f, cardRect.Top + 20f, 3f, cardRect.Height - 40f), 1.5f);
                }

                if (brief) {
                    float remainRatio = (float)Math.Max(0.0, 1.0 - t / dur);
                    using (var pbr = new SolidBrush(Color.FromArgb((int)(165 * alpha), accent)))
                        g.FillRectangle(pbr, cardRect.Left, cardRect.Bottom - 2.2f, cardRect.Width * remainRatio, 2.2f);
                }
                g.ResetClip();
            }

            using (var border = new Pen(Color.FromArgb((int)(195 * alpha), AtelierTheme.AccentSoftBorder), 1f))
                UiDraw.DrawRoundRect(g, border, cardRect, rad);

            var state = g.Save();
            g.TranslateTransform(cardRect.Right - 36f, cardRect.Top + 38f);
            float ft = (float)t;
            if (motion == 3) {
                g.RotateTransform(ft * 62f);
                using (var p1 = new Pen(accentA, 1.5f) { StartCap = LineCap.Round, EndCap = LineCap.Round })
                using (var p2 = new Pen(Color.FromArgb((int)(110 * alpha), accent), 1.1f)) {
                    g.DrawEllipse(p2, -14f, -14f, 28f, 28f);
                    g.DrawArc(p1, -14f, -14f, 28f, 28f, 0, 130);
                    g.DrawArc(p1, -9f, -9f, 18f, 18f, 180, 110);
                }
                using (var dot = new SolidBrush(accentA)) g.FillEllipse(dot, 11.5f, -2.5f, 5f, 5f);
            } else if (motion == 4) {
                for (int i = 0; i < 3; i++) {
                    float ph = (ft * 0.55f + i / 3f) % 1f;
                    float r = 4f + 15f * ph;
                    int ra = (int)(190 * (1f - ph) * alpha);
                    using (var ring = new Pen(Color.FromArgb(ra, accent), 1.3f)) g.DrawEllipse(ring, -r, -r, r * 2f, r * 2f);
                }
                using (var core = new SolidBrush(accentA)) g.FillEllipse(core, -2.5f, -2.5f, 5f, 5f);
            } else if (motion == 5) {
                using (var p1 = new Pen(accentA, 2.2f) { StartCap = LineCap.Round, EndCap = LineCap.Round }) {
                    for (int i = -2; i <= 2; i++) {
                        float h = 3.5f + 9f * (0.5f + 0.5f * (float)Math.Sin(ft * 4.2 + i * 0.9));
                        g.DrawLine(p1, i * 5.2f, -h, i * 5.2f, h);
                    }
                }
            } else {
                UiDraw.DrawIcon(g, "clock", new RectangleF(-12f, -12f, 24f, 24f), accentA, 1.5f);
            }
            g.Restore(state);

            using (var headFont = new Font("Microsoft YaHei UI", 12f, GraphicsUnit.Pixel))
            using (var msgFont = new Font("Microsoft YaHei UI", 18.5f, GraphicsUnit.Pixel))
            using (var hintFont = new Font("Microsoft YaHei UI", 11.5f, GraphicsUnit.Pixel))
            using (var hb = new SolidBrush(accentA))
            using (var mb = new SolidBrush(ink))
            using (var sb = new SolidBrush(muted))
            using (var fmt = new StringFormat { Trimming = StringTrimming.EllipsisCharacter }) {
                g.DrawString(heading, headFont, hb, cardRect.Left + 22f, cardRect.Top + 18f);
                g.DrawString(message, msgFont, mb, new RectangleF(cardRect.Left + 21f, cardRect.Top + 44f, 276f, 44f), fmt);
                g.DrawString(brief ? "轻触关闭 · 稍后自动收起" : "轻触收起提醒", hintFont, sb, cardRect.Left + 22f, cardRect.Bottom - 26f);
            }
        }
        DeskClock.PresentLayer(this, canvas);
    }
}

// ============================================================================
// 10. 28 款高雅清冷全屏光影系统（明晰可辨 · 克制不刺眼 · 鼠标穿透 · 带画廊缩略图缓存）
// ============================================================================
sealed class ScreenEffect : Form {
    readonly int effect;
    readonly Stopwatch time = Stopwatch.StartNew();
    readonly System.Windows.Forms.Timer frames = new System.Windows.Forms.Timer { Interval = 20 };
    readonly Random rnd = new Random();
    readonly Rectangle workArea;
    readonly Point clockOrigin;
    Bitmap frame;

    readonly List<TrailNode> cursorTrail = new List<TrailNode>();
    readonly List<Spark> sparks = new List<Spark>();
    Point lastMouse = new Point(int.MinValue, 0);
    int launched;

    sealed class TrailNode { public PointF Pos; public float Born; }
    sealed class Spark { public PointF Origin, Vel; public float Born, Life, Size; public Color Color; }

    static readonly Color IceBlue = Color.FromArgb(104, 192, 255);
    static readonly Color SoftMint = Color.FromArgb(88, 224, 192);
    static readonly Color SoftLilac = Color.FromArgb(176, 154, 246);
    static readonly Color WarmSilver = Color.FromArgb(244, 247, 255);
    static readonly Color WarmGold = Color.FromArgb(242, 208, 128);
    static readonly Color SakuraPale = Color.FromArgb(244, 168, 200);
    static readonly Color[] Spectrum = { IceBlue, SoftMint, WarmGold, SoftLilac, SakuraPale };
    static readonly Dictionary<string, Bitmap> thumbCache = new Dictionary<string, Bitmap>();

    static int A(float value) { return Math.Max(0, Math.Min(255, (int)value)); }

    internal static Bitmap GetThumbnail(int kind, int w, int h) {
        w = Math.Max(24, w); h = Math.Max(16, h);
        string key = kind + ":" + w + "x" + h;
        Bitmap cached;
        if (thumbCache.TryGetValue(key, out cached)) return cached;

        var bmp = new Bitmap(w, h, PixelFormat.Format32bppPArgb);
        using (var g = Graphics.FromImage(bmp)) {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;
            using (var bg = new LinearGradientBrush(new PointF(0, 0), new PointF(w, h), Color.FromArgb(20, 24, 34), Color.FromArgb(14, 17, 24)))
                g.FillRectangle(bg, 0, 0, w, h);

            if (kind <= 0) {
                float r = Math.Min(w, h) * 0.24f;
                float cx = w / 2f, cy = h / 2f;
                using (var pen = new Pen(Color.FromArgb(130, 148, 163, 184), 1.6f) { StartCap = LineCap.Round, EndCap = LineCap.Round }) {
                    g.DrawEllipse(pen, cx - r, cy - r, r * 2f, r * 2f);
                    float d = r * 0.68f;
                    g.DrawLine(pen, cx - d, cy - d, cx + d, cy + d);
                }
            } else {
                int rw = Math.Max(340, w * 3), rh = Math.Max(210, h * 3);
                using (var se = new ScreenEffect(kind, new Rectangle(0, 0, rw, rh), new Point(rw / 2, rh / 2))) {
                    se.RenderForTest(1.65f);
                    g.DrawImage(se.frame, 0, 0, w, h);
                }
            }
        }
        thumbCache[key] = bmp;
        return bmp;
    }

    protected override bool ShowWithoutActivation { get { return true; } }
    protected override void OnPaintBackground(PaintEventArgs e) { }
    protected override void OnPaint(PaintEventArgs e) { }
    protected override CreateParams CreateParams {
        get { var cp = base.CreateParams; cp.ExStyle |= 0x080800A0; return cp; }
    }

    public ScreenEffect(int kind, Rectangle area, Point originScreen) {
        effect = kind; workArea = area; clockOrigin = originScreen;
        Text = "桌面提醒光影";
        FormBorderStyle = FormBorderStyle.None;
        StartPosition = FormStartPosition.Manual;
        ShowInTaskbar = false; TopMost = true;
        Bounds = area;
        frame = new Bitmap(Math.Max(1, Width), Math.Max(1, Height), PixelFormat.Format32bppPArgb);
        frames.Tick += delegate { DrawFrame(); };
        Shown += delegate { time.Restart(); DrawFrame(); if (!IsDisposed) frames.Start(); };
    }

    protected override void Dispose(bool disposing) {
        if (disposing) { frames.Stop(); frames.Dispose(); if (frame != null) { frame.Dispose(); frame = null; } }
        base.Dispose(disposing);
    }

    static float SmoothEnvelope(float t, float duration) {
        float enter = Math.Min(1f, t / 0.42f);
        float exit = Math.Min(1f, Math.Max(0f, (duration - t) / 0.90f));
        return (float)(Math.Sin(enter * Math.PI * 0.5) * Math.Sin(exit * Math.PI * 0.5));
    }

    internal void RenderForTest(float t) {
        float env = SmoothEnvelope(t, 5.6f);
        if (effect == 8) {
            cursorTrail.Clear(); sparks.Clear();
            for (int i = 0; i < 14; i++) {
                float u = i / 13f;
                cursorTrail.Add(new TrailNode { Pos = new PointF(Left + Width * (0.22f + 0.56f * u), Top + Height * (0.55f - 0.16f * (float)Math.Sin(u * Math.PI * 1.4))), Born = t - 0.45f + u * 0.45f });
            }
            for (int i = 0; i < 16; i++) {
                double ang = i * 2.1;
                sparks.Add(new Spark { Origin = new PointF(Left + Width * (0.3f + (i % 5) * 0.1f), Top + Height * 0.48f), Vel = new PointF((float)Math.Cos(ang) * 28f, (float)Math.Sin(ang) * 28f), Born = t - 0.25f, Life = 0.85f, Size = 3f, Color = Spectrum[i % Spectrum.Length] });
            }
        }
        if (effect == 9) {
            launched = 0; sparks.Clear();
            float cur = 0.12f;
            while (cur <= t) { UpdateFireworks(cur); cur += 0.28f; }
        }
        using (var g = Graphics.FromImage(frame)) {
            g.Clear(Color.Transparent);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            RenderEffect(g, t, env);
        }
    }

    void RenderEffect(Graphics g, float t, float env) {
        switch (effect) {
            case 1: DrawAmbientEdgeGlow(g, t, env); break;
            case 2: DrawZenRipple(g, t, env); break;
            case 3: DrawNordicAurora(g, t, env); break;
            case 4: DrawMeteorShower(g, t, env); break;
            case 5: DrawSilkPetals(g, t, env); break;
            case 6: DrawBokehFireflies(g, t, env); break;
            case 7: DrawLunarHalo(g, t, env); break;
            case 8: DrawCursorLight(g, t, env); break;
            case 9: DrawFireworks(g, t, env); break;
            case 10: DrawNeonRibbons(g, t, env); break;
            case 11: DrawInkWash(g, t, env); break;
            case 12: DrawSnowfall(g, t, env); break;
            case 13: DrawNebulaPulse(g, t, env); break;
            case 14: DrawDandelion(g, t, env); break;
            case 15: DrawFloatingBubbles(g, t, env); break;
            case 16: DrawPrismBeams(g, t, env); break;
            case 17: DrawMatrixRain(g, t, env); break;
            case 18: DrawButterflies(g, t, env); break;
            case 19: DrawPerimeterPulse(g, t, env); break;
            case 20: DrawChampagneFoil(g, t, env); break;
            case 21: DrawHorizonPulse(g, t, env); break;
            case 22: DrawPendulumSweep(g, t, env); break;
            case 23: DrawCornerBloom(g, t, env); break;
            case 24: DrawPianoBars(g, t, env); break;
            case 25: DrawSunlitMotes(g, t, env); break;
            case 26: DrawAstrolabeRings(g, t, env); break;
            case 27: DrawDawnCurtain(g, t, env); break;
            case 28: DrawStarlightDrift(g, t, env); break;
        }
    }

    void DrawFrame() {
        float t = (float)time.Elapsed.TotalSeconds;
        const float duration = 5.6f;
        if (t >= duration) { Close(); return; }
        float env = SmoothEnvelope(t, duration);

        if (effect == 8) UpdateCursorTrail(t);
        if (effect == 9) UpdateFireworks(t);

        using (var g = Graphics.FromImage(frame)) {
            g.Clear(Color.Transparent);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            RenderEffect(g, t, env);
        }
        DeskClock.PresentLayer(this, frame);
    }

    // 1. 流光边框（克制高级的四边冰蓝流光呼吸带）
    void DrawAmbientEdgeGlow(Graphics g, float t, float env) {
        float band = Math.Max(18f, Math.Min(Width, Height) * 0.095f);
        float breathe = 0.74f + 0.26f * (float)Math.Sin(t * 2.8);
        float a = env * breathe;
        Color c1 = UiDraw.Blend(IceBlue, SoftMint, 0.5f + 0.5f * (float)Math.Sin(t * 1.4));
        Color c2 = UiDraw.Blend(SoftLilac, IceBlue, 0.5f + 0.5f * (float)Math.Cos(t * 1.2));
        int ea = A(155 * a);
        if (ea <= 1) return;
        using (var top = new LinearGradientBrush(new PointF(0, 0), new PointF(0, band), Color.FromArgb(ea, c1), Color.Transparent)) g.FillRectangle(top, 0, 0, Width, band);
        using (var bot = new LinearGradientBrush(new PointF(0, Height), new PointF(0, Height - band), Color.FromArgb(ea, c2), Color.Transparent)) g.FillRectangle(bot, 0, Height - band, Width, band);
        using (var lft = new LinearGradientBrush(new PointF(0, 0), new PointF(band, 0), Color.FromArgb(ea, c2), Color.Transparent)) g.FillRectangle(lft, 0, 0, band, Height);
        using (var rgt = new LinearGradientBrush(new PointF(Width, 0), new PointF(Width - band, 0), Color.FromArgb(ea, c1), Color.Transparent)) g.FillRectangle(rgt, Width - band, 0, band, Height);
        using (var lineBrush = new LinearGradientBrush(new PointF(0, 0), new PointF(Width, Height), Color.FromArgb(A(215 * a), c1), Color.FromArgb(A(215 * a), c2)))
        using (var pen = new Pen(lineBrush, 2.6f)) g.DrawRectangle(pen, 1.5f, 1.5f, Math.Max(1f, Width - 3f), Math.Max(1f, Height - 3f));
    }

    // 2. 静谧涟漪（清晰清透的多层水波）
    void DrawZenRipple(Graphics g, float t, float env) {
        float ox = Math.Max(40, Math.Min(Width - 40, clockOrigin.X - Left));
        float oy = Math.Max(40, Math.Min(Height - 40, clockOrigin.Y - Top));
        float maxR = (float)Math.Sqrt(Width * Width + Height * Height) * 0.92f;
        for (int i = 0; i < 5; i++) {
            if (t < i * 0.52f) continue;
            float local = (t - i * 0.52f) % 3.1f;
            float p = Math.Min(1f, local / 3.1f);
            float ease = 1f - (float)Math.Pow(1f - p, 2.3);
            float r = 24f + maxR * ease;
            int a = A(200 * (1f - p * 0.85f) * env);
            if (a <= 2) continue;
            Color c = Spectrum[i % Spectrum.Length];
            using (var halo = new Pen(Color.FromArgb(A(a * 0.30f), c), 14f * (1f - p * 0.4f))) g.DrawEllipse(halo, ox - r, oy - r, r * 2f, r * 2f);
            using (var fine = new Pen(Color.FromArgb(a, c), 2.1f)) g.DrawEllipse(fine, ox - r, oy - r, r * 2f, r * 2f);
        }
    }

    // 3. 北欧极光幕（清透极光垂幕 + 微星闪烁）
    void DrawNordicAurora(Graphics g, float t, float env) {
        for (int s = 0; s < 38; s++) {
            float sx = (float)((s * 0.61803398875) % 1.0) * Width;
            float sy = (float)((s * 0.38196601125) % 0.68) * Height;
            int sa = A(185 * env * (0.35f + 0.65f * (0.5f + 0.5f * (float)Math.Sin(t * 2.6 + s))));
            using (var br = new SolidBrush(Color.FromArgb(sa, WarmSilver))) g.FillEllipse(br, sx, sy, 2.4f, 2.4f);
        }
        Color[] cols = { IceBlue, SoftMint, SoftLilac };
        int steps = 32;
        float veilH = Height * 0.52f;
        for (int b = 0; b < 3; b++) {
            float dx = (float)Width / steps;
            for (int i = 0; i < steps; i++) {
                float u = (i + 0.5f) / steps;
                float wave = (float)(Math.Sin(u * 6.2 + t * 1.1 + b * 1.4) * 0.14 + Math.Cos(u * 11.0 - t * 0.7 + b) * 0.06);
                float colH = veilH * (0.55f + 0.45f * (float)Math.Sin(u * Math.PI)) * (1f + wave);
                float edgeSoft = (float)Math.Sin(u * Math.PI);
                int alpha = A(105 * env * edgeSoft * (0.75f + 0.25f * (float)Math.Sin(t * 1.6 + u * 5 + b)));
                if (alpha <= 2) continue;
                var strip = new RectangleF(i * dx - dx * 0.35f, 0, dx * 1.7f, Math.Max(10f, colH));
                using (var br = new LinearGradientBrush(new PointF(0, 0), new PointF(0, strip.Height), Color.FromArgb(alpha, cols[b]), Color.Transparent))
                    g.FillRectangle(br, strip);
            }
        }
    }

    // 4. 鎏金流星（纤细优雅的天际流星）
    void DrawMeteorShower(Graphics g, float t, float env) {
        for (int i = 0; i < 18; i++) {
            float delay = (i * 0.25f) % 2.4f;
            if (t < delay) continue;
            float local = (t - delay) % 1.65f;
            float p = local / 1.65f;
            float fade = (float)Math.Sin(p * Math.PI) * env;
            int alpha = A(225 * fade);
            if (alpha <= 2) continue;

            float sx = Width * (0.14f + ((i * 0.6180339f) % 0.94f));
            float sy = Height * (((i * 0.381966f) % 0.64f) - 0.08f);
            float dist = Math.Min(Width, Height) * (0.50f + (i % 3) * 0.18f);
            float x = sx - dist * p * 1.18f;
            float y = sy + dist * p * 0.58f;
            float tailLen = 120f + (i % 4) * 35f;
            var head = new PointF(x, y);
            var tail = new PointF(x + tailLen * 1.18f, y - tailLen * 0.58f);

            Color c = i % 3 == 0 ? IceBlue : (i % 3 == 1 ? WarmGold : WarmSilver);
            using (var gb = new LinearGradientBrush(tail, head, Color.Transparent, Color.FromArgb(alpha, c)))
            using (var pen = new Pen(gb, 2.4f) { EndCap = LineCap.Round }) g.DrawLine(pen, tail, head);

            float flare = 8f * fade;
            using (var sp = new Pen(Color.FromArgb(alpha, Color.White), 1.3f)) {
                g.DrawLine(sp, x - flare, y, x + flare, y);
                g.DrawLine(sp, x, y - flare, x, y + flare);
            }
            using (var halo = new SolidBrush(Color.FromArgb(A(alpha * 0.35f), c))) g.FillEllipse(halo, x - 6f, y - 6f, 12f, 12f);
        }
    }

    // 5. 微风花瓣（柔雅 3D 翻滚花瓣）
    void DrawSilkPetals(Graphics g, float t, float env) {
        for (int i = 0; i < 44; i++) {
            float u = (float)((i * 0.61803398875) % 1.0);
            float v = (float)((i * 0.38196601125) % 1.0);
            float depth = 0.62f + (i % 3) * 0.35f;
            float y = ((v + t * 0.13f * depth) % 1.15f - 0.08f) * Height;
            float x = (u * 1.15f - 0.08f) * Width + (float)Math.Sin(t * (1.0 + v) + i * 1.7) * 52f * depth + t * 22f * depth;
            float rot = (float)(i * 47.0 + t * (36.0 + (i % 5) * 10.0));
            float tilt = 0.44f + 0.56f * Math.Abs((float)Math.Cos(t * 1.8 + i));
            int alpha = A(215 * env);
            if (alpha <= 2) continue;

            var st = g.Save();
            g.TranslateTransform(x, y);
            g.RotateTransform(rot);
            g.ScaleTransform(depth, depth * tilt);
            using (var path = new GraphicsPath()) {
                path.AddBezier(0, -9, 8, -7, 9, 4, 0, 10);
                path.AddBezier(0, 10, -9, 4, -8, -7, 0, -9);
                using (var br = new LinearGradientBrush(new PointF(0, -9), new PointF(0, 10),
                    Color.FromArgb(alpha, Color.FromArgb(255, 236, 244)),
                    Color.FromArgb(alpha, SakuraPale)))
                    g.FillPath(br, path);
            }
            g.Restore(st);
        }
    }

    // 6. 散景萤火（清透柔光焦外光斑）
    void DrawBokehFireflies(Graphics g, float t, float env) {
        for (int i = 0; i < 40; i++) {
            float u = (float)((i * 0.61803398875) % 1.0);
            float v = (float)((i * 0.38196601125) % 1.0);
            float x = u * Width + (float)Math.Sin(t * 0.9 + i * 2.1) * 36f;
            float y = ((1.05f - (v + t * (0.055f + (i % 4) * 0.015f)) % 1.1f)) * Height;
            float r = 9f + (i % 5) * 5.5f;
            float twinkle = 0.40f + 0.60f * (0.5f + 0.5f * (float)Math.Sin(t * 2.4 + i * 1.9));
            int alpha = A(155 * env * twinkle);
            if (alpha <= 2) continue;
            Color c = Spectrum[i % Spectrum.Length];
            using (var path = new GraphicsPath()) {
                path.AddEllipse(x - r, y - r, r * 2f, r * 2f);
                using (var pgb = new PathGradientBrush(path) {
                    CenterColor = Color.FromArgb(alpha, c),
                    SurroundColors = new[] { Color.FromArgb(0, c) }
                }) g.FillEllipse(pgb, x - r, y - r, r * 2f, r * 2f);
            }
            using (var rim = new Pen(Color.FromArgb(A(alpha * 0.45f), c), 1.1f))
                g.DrawEllipse(rim, x - r * 0.72f, y - r * 0.72f, r * 1.44f, r * 1.44f);
        }
    }

    // 7. 天体月晕（天文细线星轨与温柔月晕）
    void DrawLunarHalo(Graphics g, float t, float env) {
        for (int i = 0; i < 48; i++) {
            float sx = (float)((i * 0.61803398875) % 1.0) * Width;
            float sy = (float)((i * 0.38196601125) % 1.0) * Height;
            int sa = A(175 * env * (0.3f + 0.7f * (0.5f + 0.5f * (float)Math.Sin(t * 2.2 + i * 1.3))));
            using (var br = new SolidBrush(Color.FromArgb(sa, IceBlue))) g.FillEllipse(br, sx, sy, 2.4f, 2.4f);
        }
        float cx = Width / 2f, cy = Height * 0.40f;
        float baseR = Math.Min(Width, Height) * 0.21f;
        float r = baseR * (1f + 0.04f * (float)Math.Sin(t * 1.8));
        float glowR = r * 1.95f;
        using (var path = new GraphicsPath()) {
            path.AddEllipse(cx - glowR, cy - glowR, glowR * 2f, glowR * 2f);
            using (var pgb = new PathGradientBrush(path) {
                CenterColor = Color.FromArgb(A(92 * env), IceBlue),
                SurroundColors = new[] { Color.FromArgb(0, IceBlue) }
            }) g.FillEllipse(pgb, cx - glowR, cy - glowR, glowR * 2f, glowR * 2f);
        }
        using (var p1 = new Pen(Color.FromArgb(A(215 * env), WarmSilver), 1.8f))
        using (var p2 = new Pen(Color.FromArgb(A(130 * env), IceBlue), 1.3f)) {
            g.DrawEllipse(p2, cx - r * 1.24f, cy - r * 1.24f, r * 2.48f, r * 2.48f);
            g.DrawArc(p1, cx - r, cy - r, r * 2f, r * 2f, t * 32f, 225f);
            g.DrawArc(p2, cx - r * 0.72f, cy - r * 0.72f, r * 1.44f, r * 1.44f, -t * 48f, 160f);
        }
        double ang = (t * 32.0) * Math.PI / 180.0;
        float px = cx + (float)Math.Cos(ang) * r, py = cy + (float)Math.Sin(ang) * r;
        using (var sb = new SolidBrush(Color.FromArgb(A(240 * env), Color.White))) g.FillEllipse(sb, px - 3.6f, py - 3.6f, 7.2f, 7.2f);
    }

    // 8. 光尘随行
    void UpdateCursorTrail(float t) {
        var cur = Cursor.Position;
        if (workArea.Contains(cur)) {
            cursorTrail.Add(new TrailNode { Pos = cur, Born = t });
            if (cur != lastMouse) {
                for (int i = 0; i < 4; i++) {
                    double a = rnd.NextDouble() * Math.PI * 2;
                    float spd = 20f + (float)rnd.NextDouble() * 38f;
                    sparks.Add(new Spark {
                        Origin = cur, Vel = new PointF((float)Math.Cos(a) * spd, (float)Math.Sin(a) * spd - 8f),
                        Born = t, Life = 0.75f + (float)rnd.NextDouble() * 0.5f, Size = 2.0f + (float)rnd.NextDouble() * 2.5f,
                        Color = Spectrum[rnd.Next(Spectrum.Length)]
                    });
                }
                lastMouse = cur;
            }
        }
        cursorTrail.RemoveAll(n => t - n.Born > 0.55f);
        sparks.RemoveAll(d => t - d.Born >= d.Life);
    }

    void DrawCursorLight(Graphics g, float t, float env) {
        if (cursorTrail.Count >= 2) {
            for (int i = 1; i < cursorTrail.Count; i++) {
                float age = (t - cursorTrail[i].Born) / 0.55f;
                float fade = Math.Max(0f, 1f - age) * env;
                int a = A(210 * fade);
                if (a <= 2) continue;
                var p0 = new PointF(cursorTrail[i - 1].Pos.X - Left, cursorTrail[i - 1].Pos.Y - Top);
                var p1 = new PointF(cursorTrail[i].Pos.X - Left, cursorTrail[i].Pos.Y - Top);
                using (var pen = new Pen(Color.FromArgb(a, IceBlue), 3.0f * fade) { StartCap = LineCap.Round, EndCap = LineCap.Round })
                    g.DrawLine(pen, p0, p1);
            }
        }
        foreach (var d in sparks) {
            float age = t - d.Born;
            float fade = (1f - age / d.Life) * env;
            int a = A(225 * fade);
            if (a <= 2) continue;
            float x = d.Origin.X + d.Vel.X * age - Left;
            float y = d.Origin.Y + d.Vel.Y * age - Top;
            float sz = d.Size * (0.6f + 0.5f * fade);
            using (var halo = new SolidBrush(Color.FromArgb(A(a * 0.28f), d.Color))) g.FillEllipse(halo, x - sz * 2f, y - sz * 2f, sz * 4f, sz * 4f);
            using (var core = new SolidBrush(Color.FromArgb(a, d.Color))) g.FillEllipse(core, x - sz / 2f, y - sz / 2f, sz, sz);
        }
    }

    // 9. 盛典烟花（典雅金银星尘烟花）
    void UpdateFireworks(float t) {
        if (launched < 7 && t >= 0.08f + launched * 0.55f) {
            float[] fx = { 0.22f, 0.76f, 0.48f, 0.34f, 0.65f, 0.16f, 0.84f };
            float[] fy = { 0.32f, 0.26f, 0.42f, 0.54f, 0.48f, 0.46f, 0.38f };
            var center = new PointF(fx[launched] * Width, fy[launched] * Height);
            Color c1 = Spectrum[launched % Spectrum.Length];
            float spd = Math.Min(Width, Height) * 0.30f;
            for (int i = 0; i < 60; i++) {
                double ang = (i + rnd.NextDouble() * 0.7) * Math.PI * 2 / 60;
                float r = spd * (0.45f + 0.55f * (float)rnd.NextDouble());
                sparks.Add(new Spark {
                    Origin = center, Vel = new PointF((float)Math.Cos(ang) * r, (float)Math.Sin(ang) * r),
                    Born = t, Life = 1.05f + (float)rnd.NextDouble() * 0.65f, Size = 2.0f + (float)rnd.NextDouble() * 2.0f, Color = c1
                });
            }
            for (int i = 0; i < 24; i++) {
                double ang = i * Math.PI * 2 / 24;
                float r = spd * 0.48f;
                sparks.Add(new Spark {
                    Origin = center, Vel = new PointF((float)Math.Cos(ang) * r, (float)Math.Sin(ang) * r),
                    Born = t, Life = 0.88f, Size = 1.7f, Color = Color.White
                });
            }
            launched++;
        }
        sparks.RemoveAll(s => t - s.Born >= s.Life);
    }

    void DrawFireworks(Graphics g, float t, float env) {
        foreach (var sp in sparks) {
            float age = t - sp.Born;
            float fade = (1f - age / sp.Life) * env;
            float drift = 1.25f * (1f - (float)Math.Exp(-age * 1.4));
            float x = sp.Origin.X + sp.Vel.X * drift;
            float y = sp.Origin.Y + sp.Vel.Y * drift + 28f * age * age;
            int a = A(235 * fade);
            if (a <= 2) continue;
            float sz = sp.Size * (0.65f + 0.5f * fade);
            var tail = new PointF(x - sp.Vel.X * 0.085f, y - sp.Vel.Y * 0.085f - 1.5f);
            if (Math.Abs(tail.X - x) + Math.Abs(tail.Y - y) > 1f) {
                using (var gb = new LinearGradientBrush(tail, new PointF(x, y), Color.Transparent, Color.FromArgb(A(a * 0.78f), sp.Color)))
                using (var pen = new Pen(gb, sz * 0.8f) { EndCap = LineCap.Round }) g.DrawLine(pen, tail, new PointF(x, y));
            }
            using (var halo = new SolidBrush(Color.FromArgb(A(a * 0.25f), sp.Color))) g.FillEllipse(halo, x - sz * 2f, y - sz * 2f, sz * 4f, sz * 4f);
            using (var dot = new SolidBrush(Color.FromArgb(a, sp.Color))) g.FillEllipse(dot, x - sz / 2f, y - sz / 2f, sz, sz);
        }
    }

    // 10. 霓虹丝带（3 条曼妙流体丝绸光带）
    void DrawNeonRibbons(Graphics g, float t, float env) {
        Color[] cols = { IceBlue, SoftMint, SoftLilac };
        var pts = new PointF[28];
        for (int r = 0; r < 3; r++) {
            for (int i = 0; i < pts.Length; i++) {
                float u = i / (float)(pts.Length - 1);
                float y = Height * (0.28f + r * 0.21f + 0.14f * (float)Math.Sin(u * 5.2 - t * (1.8 + r * 0.35) + r * 1.5));
                pts[i] = new PointF(u * Width, y);
            }
            using (var glow = new Pen(Color.FromArgb(A(64 * env), cols[r]), 16f)) g.DrawCurve(glow, pts);
            using (var core = new Pen(Color.FromArgb(A(205 * env), cols[r]), 2.6f)) g.DrawCurve(core, pts);
        }
    }

    // 11. 水墨晕染（东方青靛淡彩晕染）
    void DrawInkWash(Graphics g, float t, float env) {
        float[] px = { 0.22f, 0.74f, 0.45f, 0.82f, 0.32f };
        float[] py = { 0.32f, 0.28f, 0.62f, 0.70f, 0.76f };
        for (int i = 0; i < 5; i++) {
            float local = t - i * 0.40f;
            if (local <= 0f) continue;
            float p = Math.Min(1f, local / 3.0f);
            float ease = 1f - (float)Math.Pow(1f - p, 2.2);
            float r = Math.Min(Width, Height) * (0.15f + 0.23f * ease);
            int a = A(128 * (1f - p * 0.58f) * env);
            if (a <= 2) continue;
            Color c = i % 2 == 0 ? Color.FromArgb(116, 166, 224) : Color.FromArgb(148, 178, 212);
            float cx = px[i] * Width, cy = py[i] * Height;
            using (var path = new GraphicsPath()) {
                path.AddEllipse(cx - r, cy - r, r * 2f, r * 2f);
                using (var pgb = new PathGradientBrush(path) {
                    CenterColor = Color.FromArgb(A(a * 0.55f), c),
                    SurroundColors = new[] { Color.FromArgb(0, c) }
                }) g.FillEllipse(pgb, cx - r, cy - r, r * 2f, r * 2f);
            }
            using (var ring = new Pen(Color.FromArgb(a, c), 1.8f)) g.DrawEllipse(ring, cx - r * 0.86f, cy - r * 0.86f, r * 1.72f, r * 1.72f);
        }
    }

    // 12. 初雪纷飞（高洁精致六角雪花晶体）
    void DrawSnowfall(Graphics g, float t, float env) {
        for (int i = 0; i < 54; i++) {
            float u = (float)((i * 0.61803398875) % 1.0);
            float v = (float)((i * 0.38196601125) % 1.0);
            float depth = 0.65f + (i % 3) * 0.38f;
            float x = u * Width + (float)Math.Sin(t * 0.9 + i * 1.5) * 34f * depth;
            float y = ((v + t * 0.10f * depth) % 1.1f - 0.05f) * Height;
            int alpha = A(205 * env);
            if (i % 3 != 0) {
                float r = 2.8f * depth;
                using (var br = new SolidBrush(Color.FromArgb(alpha, WarmSilver))) g.FillEllipse(br, x - r, y - r, r * 2f, r * 2f);
            } else {
                var st = g.Save();
                g.TranslateTransform(x, y);
                g.RotateTransform(t * 28f + i * 30f);
                float arm = 8.8f * depth;
                using (var pen = new Pen(Color.FromArgb(alpha, WarmSilver), 1.5f) { StartCap = LineCap.Round, EndCap = LineCap.Round }) {
                    for (int k = 0; k < 3; k++) {
                        double ang = k * Math.PI / 3.0;
                        float dx = (float)Math.Cos(ang) * arm, dy = (float)Math.Sin(ang) * arm;
                        g.DrawLine(pen, -dx, -dy, dx, dy);
                    }
                }
                g.Restore(st);
            }
        }
    }

    // 13. 星云脉冲（柔和旋臂星云）
    void DrawNebulaPulse(Graphics g, float t, float env) {
        float cx = Width / 2f, cy = Height / 2f;
        float maxR = Math.Min(Width, Height) * 0.48f;
        for (int i = 0; i < 120; i++) {
            float frac = (float)i / 120f;
            double ang = frac * Math.PI * 6.0 + t * 0.72 + (i % 3) * (Math.PI * 2.0 / 3.0);
            float r = (float)Math.Sqrt(frac) * maxR * (0.88f + 0.12f * (float)Math.Sin(t * 2.0 - frac * 4.0));
            float x = cx + (float)Math.Cos(ang) * r * 1.35f;
            float y = cy + (float)Math.Sin(ang) * r * 0.74f;
            Color c = Spectrum[i % Spectrum.Length];
            int a = A(195 * (1f - frac * 0.42f) * env);
            float sz = 2.2f + (1f - frac) * 3.0f;
            using (var br = new SolidBrush(Color.FromArgb(a, c))) g.FillEllipse(br, x - sz / 2f, y - sz / 2f, sz, sz);
        }
    }

    // 14. 蒲公英絮（暖银金晖蒲公英轻飞）
    void DrawDandelion(Graphics g, float t, float env) {
        for (int i = 0; i < 28; i++) {
            float u = (float)((i * 0.61803398875) % 1.0);
            float v = (float)((i * 0.38196601125) % 1.0);
            float x = ((u + t * (0.10f + (i % 3) * 0.03f)) % 1.15f - 0.08f) * Width;
            float y = (v * 0.9f + 0.05f) * Height + (float)Math.Sin(t * 1.4 + i * 2.0) * 40f;
            int a = A(210 * env);
            var st = g.Save();
            g.TranslateTransform(x, y);
            g.RotateTransform((float)(Math.Sin(t * 1.2 + i) * 22.0) + 18f);
            g.ScaleTransform(1.2f, 1.2f);
            using (var stem = new Pen(Color.FromArgb(a, WarmGold), 1.3f))
            using (var fluff = new Pen(Color.FromArgb(a, WarmSilver), 1.1f)) {
                g.DrawLine(stem, 0, 0, 0, 14f);
                for (int k = -3; k <= 3; k++) g.DrawLine(fluff, 0, 0, k * 2.5f, -8f + Math.Abs(k) * 0.8f);
            }
            g.Restore(st);
        }
    }

    // 15. 浮光气泡（清透虹彩玻璃泡泡）
    void DrawFloatingBubbles(Graphics g, float t, float env) {
        for (int i = 0; i < 28; i++) {
            float u = (float)((i * 0.61803398875) % 1.0);
            float v = (float)((i * 0.38196601125) % 1.0);
            float r = 12f + (i % 5) * 7f;
            float x = u * Width + (float)Math.Sin(t * 1.2 + i * 1.8) * 28f;
            float y = (1.08f - ((v + t * (0.09f + (i % 4) * 0.025f)) % 1.16f)) * Height;
            Color c = Spectrum[i % Spectrum.Length];
            int a = A(185 * env);
            using (var fill = new SolidBrush(Color.FromArgb(A(a * 0.16f), c))) g.FillEllipse(fill, x - r, y - r, r * 2f, r * 2f);
            using (var rim = new Pen(Color.FromArgb(a, c), 1.5f)) g.DrawEllipse(rim, x - r, y - r, r * 2f, r * 2f);
            using (var gl = new Pen(Color.FromArgb(A(a * 0.9f), Color.White), 1.6f) { StartCap = LineCap.Round, EndCap = LineCap.Round })
                g.DrawArc(gl, x - r * 0.68f, y - r * 0.68f, r * 1.36f, r * 1.36f, 200f, 65f);
        }
    }

    // 16. 棱镜光束（高级光学色散薄纱光柱）
    void DrawPrismBeams(Graphics g, float t, float env) {
        for (int i = 0; i < 5; i++) {
            float sway = (float)Math.Sin(t * 1.0 + i * 0.9) * Width * 0.07f;
            float x1 = Width * (0.14f + i * 0.16f) + sway;
            float w = Width * 0.11f;
            var poly = new PointF[] {
                new PointF(x1 - w * 0.3f, 0), new PointF(x1 + w * 0.3f, 0),
                new PointF(x1 + Width * 0.25f + w, Height), new PointF(x1 + Width * 0.25f - w, Height)
            };
            Color c = Spectrum[i % Spectrum.Length];
            int a = A(78 * env * (0.72f + 0.28f * (float)Math.Sin(t * 1.7 + i)));
            using (var br = new LinearGradientBrush(new PointF(0, 0), new PointF(0, Math.Max(10f, Height)), Color.FromArgb(a, c), Color.Transparent))
                g.FillPolygon(br, poly);
        }
    }

    // 17. 矩阵星雨（纤细克制的冷蓝银色光丝）
    void DrawMatrixRain(Graphics g, float t, float env) {
        int cols = 30;
        float step = (float)Width / cols;
        for (int i = 0; i < cols; i++) {
            float v = (float)((i * 0.38196601125) % 1.0);
            float spd = 0.26f + (i % 4) * 0.09f;
            float y = ((v + t * spd) % 1.25f - 0.1f) * Height;
            float x = (i + 0.5f) * step;
            float len = 80f + (i % 5) * 32f;
            Color c = i % 3 == 0 ? SoftMint : IceBlue;
            int a = A(200 * env);
            using (var gb = new LinearGradientBrush(new PointF(x, y - len), new PointF(x, y), Color.Transparent, Color.FromArgb(a, c)))
            using (var pen = new Pen(gb, 1.9f)) g.DrawLine(pen, x, y - len, x, y);
            using (var dot = new SolidBrush(Color.FromArgb(a, Color.White))) g.FillEllipse(dot, x - 2f, y - 2f, 4f, 4f);
        }
    }

    // 18. 蝶影翩跹（柔光蝴蝶轻盈起舞）
    void DrawButterflies(Graphics g, float t, float env) {
        for (int i = 0; i < 12; i++) {
            float u = (float)((i * 0.61803398875) % 1.0);
            float v = (float)((i * 0.38196601125) % 1.0);
            float p = (t * 0.20f + u) % 1.18f - 0.09f;
            float x = (i % 2 == 0 ? p : 1f - p) * Width;
            float y = (0.16f + v * 0.68f) * Height + (float)Math.Sin(t * 2.2 + i * 1.9) * 50f;
            float flap = 0.32f + 0.68f * Math.Abs((float)Math.Sin(t * 7.8 + i * 1.4));
            Color c = Spectrum[i % Spectrum.Length];
            int a = A(215 * env);

            var st = g.Save();
            g.TranslateTransform(x, y);
            g.RotateTransform((i % 2 == 0 ? 20f : -20f) + (float)Math.Cos(t * 2.2 + i) * 14f);
            g.ScaleTransform(flap * 1.15f, 1.15f);
            using (var br = new SolidBrush(Color.FromArgb(a, c)))
            using (var rim = new Pen(Color.FromArgb(a, Color.White), 1.1f)) {
                g.FillEllipse(br, -14f, -10f, 13f, 11f);
                g.FillEllipse(br, 1f, -10f, 13f, 11f);
                g.FillEllipse(br, -10f, 0f, 9f, 9f);
                g.FillEllipse(br, 1f, 0f, 9f, 9f);
                g.DrawEllipse(rim, -14f, -10f, 13f, 11f);
                g.DrawEllipse(rim, 1f, -10f, 13f, 11f);
            }
            g.Restore(st);
        }
    }

    // 19. 环屏呼吸光（四边双层冰蓝/香槟银内扩呼吸框）
    void DrawPerimeterPulse(Graphics g, float t, float env) {
        float breathe = 0.72f + 0.28f * (float)Math.Sin(t * 2.8);
        for (int i = 0; i < 3; i++) {
            float inset = 8f + i * 14f * (0.88f + 0.24f * (float)Math.Sin(t * 2.8 - i * 0.7));
            int a = A((225 - i * 52) * breathe * env);
            if (a <= 2 || Width - inset * 2f <= 4f || Height - inset * 2f <= 4f) continue;
            Color c = i == 0 ? WarmSilver : (i == 1 ? IceBlue : SoftMint);
            using (var pen = new Pen(Color.FromArgb(a, c), i == 0 ? 2.4f : 4.5f))
                g.DrawRectangle(pen, inset, inset, Width - inset * 2f, Height - inset * 2f);
        }
    }

    // 20. 落金纸屑（香槟金/冷银/冰蓝金属微光箔片轻舞飘落）
    void DrawChampagneFoil(Graphics g, float t, float env) {
        Color[] cols = { WarmGold, WarmSilver, IceBlue, SakuraPale };
        for (int i = 0; i < 56; i++) {
            float u = (float)((i * 0.61803398875) % 1.0);
            float v = (float)((i * 0.38196601125) % 1.0);
            float spd = 0.14f + (i % 4) * 0.035f;
            float y = ((v + t * spd) % 1.15f - 0.08f) * Height;
            float x = u * Width + (float)Math.Sin(t * 1.9 + i * 1.6) * 44f;
            float spin = (float)(t * (85.0 + (i % 4) * 28.0) + i * 41.0);
            float shimmer = 0.40f + 0.60f * Math.Abs((float)Math.Cos(t * 3.1 + i));
            int a = A(220 * shimmer * env);
            if (a <= 2) continue;

            var st = g.Save();
            g.TranslateTransform(x, y);
            g.RotateTransform(spin);
            g.ScaleTransform(1f, 0.55f + 0.45f * shimmer);
            using (var br = new SolidBrush(Color.FromArgb(a, cols[i % cols.Length]))) {
                if (i % 3 == 0) g.FillEllipse(br, -3.5f, -3.5f, 7f, 7f);
                else g.FillRectangle(br, -6f, -2.2f, 12f, 4.4f);
            }
            g.Restore(st);
        }
    }

    // 21. 光脉律动（上下边沿极简正弦光脉平滑流淌）
    void DrawHorizonPulse(Graphics g, float t, float env) {
        int ptsCount = 84;
        float[] baseYs = { Height * 0.11f, Height * 0.89f };
        Color[] cols = { IceBlue, WarmGold };
        for (int ch = 0; ch < 2; ch++) {
            var pts = new PointF[ptsCount];
            float headU = (t * 0.38f + ch * 0.5f) % 1f;
            for (int i = 0; i < ptsCount; i++) {
                float u = i / (float)(ptsCount - 1);
                float d = Math.Min(Math.Abs(u - headU), 1f - Math.Abs(u - headU));
                float wave = (float)Math.Exp(-d * d * 240.0) * (float)Math.Sin((u - headU) * 42.0) * 34f;
                pts[i] = new PointF(u * Width, baseYs[ch] + (ch == 0 ? wave : -wave));
            }
            using (var glow = new Pen(Color.FromArgb(A(68 * env), cols[ch]), 10f)) g.DrawCurve(glow, pts);
            using (var core = new Pen(Color.FromArgb(A(210 * env), cols[ch]), 2.2f)) g.DrawCurve(core, pts);
            float hx = headU * Width, hy = baseYs[ch];
            using (var halo = new SolidBrush(Color.FromArgb(A(110 * env), cols[ch]))) g.FillEllipse(halo, hx - 9f, hy - 9f, 18f, 18f);
            using (var dot = new SolidBrush(Color.FromArgb(A(240 * env), Color.White))) g.FillEllipse(dot, hx - 3.5f, hy - 3.5f, 7f, 7f);
        }
    }

    // 22. 钟摆光影（制表摆轮微光弧优雅摇曳）
    void DrawPendulumSweep(Graphics g, float t, float env) {
        float pivotX = Width / 2f, pivotY = -Height * 0.15f;
        float armLen = Height * 0.92f;
        double swing = Math.Sin(t * 2.1) * 0.44;
        float bobX = pivotX + (float)Math.Sin(swing) * armLen;
        float bobY = pivotY + (float)Math.Cos(swing) * armLen;
        using (var arcPen = new Pen(Color.FromArgb(A(85 * env), IceBlue), 2f))
            g.DrawArc(arcPen, pivotX - armLen, pivotY - armLen, armLen * 2f, armLen * 2f, 64f, 52f);
        using (var armPen = new Pen(Color.FromArgb(A(135 * env), WarmSilver), 1.8f))
            g.DrawLine(armPen, pivotX, Math.Max(0, pivotY), bobX, bobY);
        for (int trail = 1; trail <= 5; trail++) {
            double sw = Math.Sin((t - trail * 0.045) * 2.1) * 0.44;
            float tx = pivotX + (float)Math.Sin(sw) * armLen;
            float ty = pivotY + (float)Math.Cos(sw) * armLen;
            int ta = A((110 - trail * 18) * env);
            using (var br = new SolidBrush(Color.FromArgb(ta, IceBlue))) g.FillEllipse(br, tx - 14f, ty - 14f, 28f, 28f);
        }
        using (var halo = new SolidBrush(Color.FromArgb(A(125 * env), IceBlue))) g.FillEllipse(halo, bobX - 24f, bobY - 24f, 48f, 48f);
        using (var core = new SolidBrush(Color.FromArgb(A(245 * env), WarmSilver))) g.FillEllipse(core, bobX - 10f, bobY - 10f, 20f, 20f);
    }

    // 23. 四角流辉（建筑感折角细线呼吸高光）
    void DrawCornerBloom(Graphics g, float t, float env) {
        float pulse = 0.60f + 0.40f * (float)Math.Sin(t * 2.6);
        float len = Math.Min(Width, Height) * 0.16f;
        float pad = 18f;
        Color c = UiDraw.Blend(IceBlue, WarmGold, 0.5f + 0.5f * (float)Math.Sin(t * 1.4));
        int ga = A(85 * pulse * env);
        int la = A(225 * pulse * env);
        var corners = new PointF[][] {
            new[] { new PointF(pad, pad + len), new PointF(pad, pad), new PointF(pad + len, pad) },
            new[] { new PointF(Width - pad - len, pad), new PointF(Width - pad, pad), new PointF(Width - pad, pad + len) },
            new[] { new PointF(Width - pad, Height - pad - len), new PointF(Width - pad, Height - pad), new PointF(Width - pad - len, Height - pad) },
            new[] { new PointF(pad + len, Height - pad), new PointF(pad, Height - pad), new PointF(pad, Height - pad - len) }
        };
        using (var aura = new Pen(Color.FromArgb(ga, c), 10f) { StartCap = LineCap.Round, EndCap = LineCap.Round, LineJoin = LineJoin.Round })
        using (var line = new Pen(Color.FromArgb(la, WarmSilver), 2.4f) { StartCap = LineCap.Round, EndCap = LineCap.Round, LineJoin = LineJoin.Round }) {
            for (int k = 0; k < 4; k++) {
                g.DrawLines(aura, corners[k]);
                g.DrawLines(line, corners[k]);
            }
        }
    }

    // 24. 琴键微光（32 根清透半透明玻璃琴键沿底边优雅起伏）
    void DrawPianoBars(Graphics g, float t, float env) {
        int bars = 32;
        float slotW = (float)Width / bars;
        float barW = Math.Max(4f, slotW * 0.54f);
        for (int i = 0; i < bars; i++) {
            float wave = 0.35f + 0.65f * (0.5f + 0.5f * (float)Math.Sin(t * 3.0 - i * 0.42));
            float h = Math.Max(16f, Height * (0.06f + 0.15f * wave));
            float x = i * slotW + (slotW - barW) / 2f;
            Color c = i % 2 == 0 ? IceBlue : SoftMint;
            int a = A(155 * env);
            using (var gb = new LinearGradientBrush(new PointF(x, Height), new PointF(x, Height - h), Color.FromArgb(a, c), Color.Transparent))
                g.FillRectangle(gb, x, Height - h, barW, h);
            using (var top = new SolidBrush(Color.FromArgb(A(215 * env), WarmSilver)))
                g.FillRectangle(top, x, Height - h, barW, 2.5f);
        }
    }

    // 25. 暖阳浮尘（淡雅香槟薄雾 + 缓慢升腾金色微光微尘）
    void DrawSunlitMotes(Graphics g, float t, float env) {
        float hBand = Math.Max(20f, Height * 0.22f);
        using (var mist = new LinearGradientBrush(new PointF(0, Height), new PointF(0, Height - hBand), Color.FromArgb(A(92 * env), WarmGold), Color.Transparent))
            g.FillRectangle(mist, 0, Height - hBand, Width, hBand);
        for (int i = 0; i < 55; i++) {
            float u = (float)((i * 0.61803398875) % 1.0);
            float v = (float)((i * 0.38196601125) % 1.0);
            float progress = (v + t * (0.10f + (i % 4) * 0.03f)) % 1.15f;
            float y = (1.06f - progress) * Height;
            float x = u * Width + (float)Math.Sin(t * 1.4 + i * 1.9) * 38f;
            float sz = 2.6f + (i % 4) * 1.3f;
            int a = A(215 * Math.Max(0f, 1f - progress * 0.65f) * env);
            if (a <= 2) continue;
            using (var halo = new SolidBrush(Color.FromArgb(A(a * 0.35f), WarmGold))) g.FillEllipse(halo, x - sz * 1.8f, y - sz * 1.8f, sz * 3.6f, sz * 3.6f);
            using (var core = new SolidBrush(Color.FromArgb(a, WarmSilver))) g.FillEllipse(core, x - sz * 0.45f, y - sz * 0.45f, sz * 0.9f, sz * 0.9f);
        }
    }

    // 26. 几何光轮（精工星盘同心圆环 + 12 刻度光点）
    void DrawAstrolabeRings(Graphics g, float t, float env) {
        float cx = Width / 2f, cy = Height / 2f;
        float maxR = Math.Min(Width, Height) * 0.34f;
        var st = g.Save();
        g.TranslateTransform(cx, cy);
        for (int ring = 0; ring < 3; ring++) {
            float r = maxR * (0.55f + ring * 0.22f);
            int a = A((190 - ring * 30) * env);
            Color c = ring == 1 ? WarmGold : IceBlue;
            g.RotateTransform((ring % 2 == 0 ? 1 : -1) * t * 24f);
            using (var pen = new Pen(Color.FromArgb(a, c), 1.6f)) {
                g.DrawArc(pen, -r, -r, r * 2f, r * 2f, 15f, 150f);
                g.DrawArc(pen, -r, -r, r * 2f, r * 2f, 195f, 150f);
            }
        }
        g.RotateTransform(t * 16f);
        using (var tickPen = new Pen(Color.FromArgb(A(165 * env), WarmSilver), 1.5f)) {
            for (int k = 0; k < 12; k++) {
                double ang = k * Math.PI / 6.0;
                g.DrawLine(tickPen, (float)Math.Cos(ang) * maxR * 0.92f, (float)Math.Sin(ang) * maxR * 0.92f,
                    (float)Math.Cos(ang) * maxR * 1.02f, (float)Math.Sin(ang) * maxR * 1.02f);
            }
        }
        g.Restore(st);
    }

    // 27. 晨光掠影（清透冰蓝与香槟晨光斜幕掠过全屏）
    void DrawDawnCurtain(Graphics g, float t, float env) {
        float diag = Width + Height;
        float pos = ((t * 0.36f) % 1.35f - 0.18f) * diag;
        float bandW = Math.Min(Width, Height) * 0.38f;
        Color[] cols = { IceBlue, WarmSilver, WarmGold };
        for (int i = 0; i < cols.Length; i++) {
            float shift = pos + (i - 1f) * (bandW * 0.28f);
            int a = A(82 * env);
            if (a <= 2) continue;
            using (var pen = new Pen(Color.FromArgb(a, cols[i]), bandW * 0.34f))
                g.DrawLine(pen, shift - Height * 0.35f, 0, shift + Height * 0.35f, Height);
        }
        for (int s = 0; s < 18; s++) {
            float sx = (float)((s * 0.61803398875) % 1.0) * Width;
            float sy = (float)((s * 0.38196601125) % 1.0) * Height;
            float pulse = 0.45f + 0.55f * (float)Math.Sin(t * 4.2 + s * 1.7);
            float sz = 5f + pulse * 6f;
            int sa = A(195 * pulse * env);
            using (var pen = new Pen(Color.FromArgb(sa, WarmSilver), 1.5f)) {
                g.DrawLine(pen, sx - sz, sy, sx + sz, sy);
                g.DrawLine(pen, sx, sy - sz, sx, sy + sz);
            }
        }
    }

    // 28. 星芒聚散（纤细冷银与暖金星光线自中心优雅舒展）
    void DrawStarlightDrift(Graphics g, float t, float env) {
        float cx = Width / 2f, cy = Height / 2f;
        float maxDist = (float)Math.Sqrt(cx * cx + cy * cy) + 20f;
        for (int i = 0; i < 75; i++) {
            double ang = (i * 2.399963229728653) + Math.Sin(i) * 0.18;
            float phase = ((t * (0.48f + (i % 4) * 0.10f) + (i * 0.173f)) % 1.0f);
            float rHead = 28f + phase * phase * maxDist;
            float len = 18f + phase * 110f;
            float rTail = Math.Max(14f, rHead - len);
            var p0 = new PointF(cx + (float)Math.Cos(ang) * rTail, cy + (float)Math.Sin(ang) * rTail);
            var p1 = new PointF(cx + (float)Math.Cos(ang) * rHead, cy + (float)Math.Sin(ang) * rHead);
            int a = A(195 * Math.Min(1f, phase * 2.0f) * (1f - phase * 0.35f) * env);
            if (a <= 2 || Math.Abs(p1.X - p0.X) + Math.Abs(p1.Y - p0.Y) < 1f) continue;
            Color c = i % 3 == 0 ? WarmGold : (i % 2 == 0 ? WarmSilver : IceBlue);
            using (var gb = new LinearGradientBrush(p0, p1, Color.Transparent, Color.FromArgb(a, c)))
            using (var pen = new Pen(gb, 1.3f + phase * 1.4f) { EndCap = LineCap.Round })
                g.DrawLine(pen, p0, p1);
        }
    }
}
