(() => {
  'use strict';

  const STORAGE_KEY = 'pocketclock_v10_prefs';
  const ICONS = {
    clock: '<svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.8" stroke-linecap="round"><circle cx="12" cy="12" r="9"/><path d="M12 7v5l3.5 2"/></svg>',
    stopwatch: '<svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.8" stroke-linecap="round"><circle cx="12" cy="13" r="8"/><path d="M9.5 2.5h5M12 2.5V5M12 13l3-3"/></svg>',
    timer: '<svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.8" stroke-linecap="round"><path d="M6 3h12M6 21h12M7.5 3l9 18M16.5 3l-9 18"/></svg>',
    alarm: '<svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.8" stroke-linecap="round"><path d="M18 8a6 6 0 10-12 0c0 6-2.5 8-2.5 8h17S18 14 18 8z"/><path d="M10 19a2 2 0 004 0"/></svg>',
    sparkle: '<svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.8" stroke-linejoin="round"><path d="M12 2l2.2 7.8L22 12l-7.8 2.2L12 22l-2.2-7.8L2 12l7.8-2.2z"/></svg>',
    info: '<svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.8" stroke-linecap="round"><circle cx="12" cy="12" r="9"/><path d="M12 11v5M12 7.5h.01"/></svg>',
    play: '<svg viewBox="0 0 24 24" fill="currentColor"><path d="M7 5l12 7-12 7z"/></svg>',
    pause: '<svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round"><path d="M8 5v14M16 5v14"/></svg>',
    flag: '<svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.8" stroke-linecap="round" stroke-linejoin="round"><path d="M5 4v17M5 4l12 4-12 4"/></svg>',
    reset: '<svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.8" stroke-linecap="round"><path d="M3 12a9 9 0 103-6.7L3 8"/><path d="M3 3v5h5"/></svg>',
    wake: '<svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.8" stroke-linecap="round"><circle cx="12" cy="12" r="4"/><path d="M12 2v2M12 20v2M4.9 4.9l1.4 1.4M17.7 17.7l1.4 1.4M2 12h2M20 12h2M4.9 19.1l1.4-1.4M17.7 6.3l1.4-1.4"/></svg>',
    eye: '<svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.8" stroke-linecap="round"><path d="M2 12s4-6 10-6 10 6 10 6-4 6-10 6-10-6-10-6z"/><circle cx="12" cy="12" r="2.8"/></svg>',
    pulse: '<svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.8" stroke-linecap="round" stroke-linejoin="round"><path d="M3 12h4l2.5-6 4 12 2.5-6H21"/></svg>',
    sound: '<svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.8" stroke-linecap="round"><path d="M11 5L6 9H2v6h4l5 4V5z"/><path d="M15.5 8.5a5 5 0 010 7"/></svg>',
    fullscreen: '<svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.8" stroke-linecap="round"><path d="M4 9V4h5M20 9V4h-5M4 15v5h5M20 15v5h-5"/></svg>',
    gear: '<svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.8" stroke-linecap="round"><circle cx="12" cy="12" r="3"/><path d="M19.4 15a1.65 1.65 0 00.33 1.82l.06.06a2 2 0 01-2.83 2.83l-.06-.06a1.65 1.65 0 00-1.82-.33 1.65 1.65 0 00-1 1.51V21a2 2 0 01-4 0v-.09A1.65 1.65 0 009 19.4a1.65 1.65 0 00-1.82.33l-.06.06a2 2 0 01-2.83-2.83l.06-.06a1.65 1.65 0 00.33-1.82 1.65 1.65 0 00-1.51-1H3a2 2 0 010-4h.09A1.65 1.65 0 004.6 9a1.65 1.65 0 00-.33-1.82l-.06-.06a2 2 0 012.83-2.83l.06.06a1.65 1.65 0 001.82.33H9a1.65 1.65 0 001-1.51V3a2 2 0 014 0v.09a1.65 1.65 0 001 1.51 1.65 1.65 0 001.82-.33l.06-.06a2 2 0 012.83 2.83l-.06.06a1.65 1.65 0 00-.33 1.82V9a1.65 1.65 0 001.51 1H21a2 2 0 010 4h-.09a1.65 1.65 0 00-1.51 1z"/></svg>',
    close: '<svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.8" stroke-linecap="round"><path d="M6 6l12 12M18 6L6 18"/></svg>',
    plus: '<svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.8" stroke-linecap="round"><path d="M12 5v14M5 12h14"/></svg>',
    edit: '<svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.8" stroke-linecap="round"><path d="M12 20h9M16.5 3.5a2.1 2.1 0 013 3L7 19l-4 1 1-4z"/></svg>',
    trash: '<svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.8" stroke-linecap="round"><path d="M3 6h18M8 6V4h8v2M6 6l1 14h10l1-14"/></svg>'
  };

  const FG_SWATCHES = [
    ['#00FFAA', '荧光青绿'], ['#00F0FF', '电光青'], ['#C8FF00', '荧光酸橙'], ['#FFD400', '荧光亮黄'], ['#FF6B2B', '荧光橘红'],
    ['#FF4D94', '霓虹玫红'], ['#B57BFF', '电光紫'], ['#FFFFFF', '纯净白'], ['#CBD5E1', '雾银灰'], ['#181B22', '深炭黑']
  ];
  const BG_SWATCHES = [
    ['#111318', '深空黑'], ['#1F2430', '冷石墨'], ['#142238', '午夜蓝'], ['#162A26', '松烟青'],
    ['#2A2036', '暗夜紫'], ['#2E2522', '深胡桃'], ['#E2E8F0', '冷雾灰'], ['#FAFBFD', '极简瓷白']
  ];
  const PATTERNS = ['纯色', '丝缎光泽', '波点阵列', '精工网格', '碳纤斜纹', '拉丝金属', '日内瓦波纹', '径向光晕'];
  const MOTIONS = ['静谧浮现', '玻璃流光', '柔光呼吸', '星轨环绕', '水波扩散', '轻盈律动'];
  const EFFECTS = [
    '关闭', '流光边框', '静谧涟漪', '北欧极光幕', '鎏金流星',
    '微风花瓣', '散景萤火', '天体月晕', '光尘随行', '盛典烟花',
    '霓虹丝带', '水墨晕染', '初雪纷飞', '星云脉冲', '蒲公英絮',
    '浮光气泡', '棱镜光束', '矩阵星雨', '蝶影翩跹'
  ];

  const DEFAULT_PREFS = {
    interfaceTheme: 2,
    digital: true,
    typeface: 'Segoe UI',
    boldDigits: false,
    timeScale: 100,
    dateScale: 100,
    boldDate: false,
    dateOffsetX: 0,
    dateOffsetY: 0,
    fg: '#E2E8F0',
    bg: '#111318',
    pattern: 1,
    bgOpacity: 100,
    weekday: 1,
    minimal: false,
    seconds: true,
    microseconds: false,
    date: true,
    twelveHour: false,
    keepAwake: true,
    sound: true,
    hourly: true,
    hourMotion: 2,
    hourEffect: 1,
    alarmMotion: 1,
    alarmEffect: 1,
    duration: 300,
    defaultDuration: 1500,
    alarms: []
  };

  let p = loadPrefs();
  let mode = 0; // 0 clock, 1 stopwatch, 2 countdown
  let swRunning = false, swStartAt = 0, swAccum = 0, laps = [];
  let cdRunning = false, cdDeadline = 0, cdRemaining = p.duration * 1000;
  let lastHourKey = '', editingAlarmIdx = -1, tempHour = 8, tempMin = 0;
  let activePage = 0, wakeLockSentinel = null, noticeTimer = null;
  let activeEffect = null, effectPointer = { x: window.innerWidth / 2, y: window.innerHeight / 2 };

  const $ = id => document.getElementById(id);
  const dialCanvas = $('dialCanvas');
  const dialCtx = dialCanvas.getContext('2d');
  const fxCanvas = $('effectCanvas');
  const fxCtx = fxCanvas.getContext('2d');

  function loadPrefs() {
    try {
      const raw = localStorage.getItem(STORAGE_KEY);
      if (!raw) return { ...DEFAULT_PREFS };
      return { ...DEFAULT_PREFS, ...JSON.parse(raw) };
    } catch { return { ...DEFAULT_PREFS }; }
  }
  function savePrefs() {
    try { localStorage.setItem(STORAGE_KEY, JSON.stringify(p)); } catch {}
  }

  function nativeBridge(action, payload) {
    try {
      if (window.PocketClockNative && typeof window.PocketClockNative[action] === 'function') {
        window.PocketClockNative[action](payload);
      }
      if (window.webkit && window.webkit.messageHandlers && window.webkit.messageHandlers.pocketClock) {
        window.webkit.messageHandlers.pocketClock.postMessage({ action, payload });
      }
    } catch {}
  }

  async function applyKeepAwake() {
    nativeBridge('setKeepScreenOn', !!p.keepAwake);
    if (!('wakeLock' in navigator)) return;
    try {
      if (p.keepAwake && !wakeLockSentinel) {
        wakeLockSentinel = await navigator.wakeLock.request('screen');
        wakeLockSentinel.addEventListener('release', () => { wakeLockSentinel = null; });
      } else if (!p.keepAwake && wakeLockSentinel) {
        await wakeLockSentinel.release();
        wakeLockSentinel = null;
      }
    } catch {}
  }

  function haptic() { nativeBridge('haptic', 'light'); }

  function applyTheme() {
    let isLight = p.interfaceTheme === 1;
    if (p.interfaceTheme === 0 && window.matchMedia) {
      isLight = window.matchMedia('(prefers-color-scheme: light)').matches;
    }
    document.body.classList.toggle('theme-light', isLight);
    document.body.classList.toggle('theme-dark', !isLight);
    const meta = document.querySelector('meta[name="theme-color"]');
    if (meta) meta.setAttribute('content', isLight ? '#f7f8fa' : '#111318');
  }

  function playChime() {
    if (!p.sound) return;
    try {
      const Ctx = window.AudioContext || window.webkitAudioContext;
      if (!Ctx) return;
      const ctx = new Ctx();
      [523.25, 659.25, 783.99, 1046.5].forEach((freq, i) => {
        const osc = ctx.createOscillator();
        const gain = ctx.createGain();
        osc.type = 'sine';
        osc.frequency.value = freq;
        const t0 = ctx.currentTime + i * 0.12;
        gain.gain.setValueAtTime(0.001, t0);
        gain.gain.exponentialRampToValueAtTime(0.14, t0 + 0.04);
        gain.gain.exponentialRampToValueAtTime(0.0001, t0 + 0.9);
        osc.connect(gain); gain.connect(ctx.destination);
        osc.start(t0); osc.stop(t0 + 0.92);
      });
    } catch {}
  }

  // 7-Segment Geometry (26x46)
  const SEG_BITS = [63, 6, 91, 79, 102, 109, 125, 7, 127, 111];
  function makeBar(x, y, dx, dy) {
    const len = Math.hypot(dx, dy), u = dx / len, v = dy / len, tip = 2.1;
    return [
      [x, y], [x + tip * (u - v), y + tip * (v + u)],
      [x + dx - tip * (u + v), y + dy + tip * (u - v)], [x + dx, y + dy],
      [x + dx - tip * (u - v), y + dy - tip * (u + v)], [x + tip * (u + v), y + tip * (v - u)]
    ];
  }
  const BARS = [
    makeBar(3, 2, 20, 0), makeBar(24, 3, 0, 19), makeBar(24, 24, 0, 19), makeBar(3, 44, 20, 0),
    makeBar(2, 24, 0, 19), makeBar(2, 3, 0, 19), makeBar(3, 23, 20, 0)
  ];
  const glyphWidth = ch => (ch === ':' ? 10 : ch === '.' ? 8 : 31);

  function drawSevenSegText(ctx, text, ink, bold, alpha) {
    ctx.save();
    ctx.globalAlpha = alpha;
    ctx.fillStyle = ink;
    ctx.strokeStyle = ink;
    ctx.lineWidth = bold ? 1.3 : 0;
    ctx.lineJoin = 'round';
    for (const ch of text) {
      if (ch === ':') {
        ctx.beginPath(); ctx.arc(5, 15, 2.2, 0, Math.PI * 2); ctx.fill();
        ctx.beginPath(); ctx.arc(5, 33, 2.2, 0, Math.PI * 2); ctx.fill();
      } else if (ch === '.') {
        ctx.beginPath(); ctx.arc(4, 41, 2.2, 0, Math.PI * 2); ctx.fill();
      } else {
        const d = ch.charCodeAt(0) - 48;
        if (d >= 0 && d <= 9) {
          const bits = SEG_BITS[d];
          for (let j = 0; j < 7; j++) {
            if (bits & (1 << j)) {
              const pts = BARS[j];
              ctx.beginPath();
              ctx.moveTo(pts[0][0], pts[0][1]);
              for (let k = 1; k < pts.length; k++) ctx.lineTo(pts[k][0], pts[k][1]);
              ctx.closePath();
              ctx.fill();
              if (bold) ctx.stroke();
            }
          }
        }
      }
      ctx.translate(glyphWidth(ch), 0);
    }
    ctx.restore();
  }

  function hexToRgba(hex, a) {
    const n = parseInt(hex.slice(1), 16);
    return `rgba(${(n >> 16) & 255},${(n >> 8) & 255},${n & 255},${a})`;
  }
  function isLightHex(hex) {
    const n = parseInt(hex.slice(1), 16);
    const r = (n >> 16) & 255, g = (n >> 8) & 255, b = n & 255;
    return (0.299 * r + 0.587 * g + 0.114 * b) > 145;
  }

  function drawSurfacePattern(ctx, w, h) {
    const alpha = p.bgOpacity / 100;
    ctx.clearRect(0, 0, w, h);
    ctx.fillStyle = hexToRgba(p.bg, alpha);
    ctx.fillRect(0, 0, w, h);
    if (alpha <= 0.01) return;

    const light = isLightHex(p.bg);
    const tint = light ? '0,0,0' : '255,255,255';
    const fgRgb = (() => {
      const n = parseInt(p.fg.slice(1), 16);
      return `${(n >> 16) & 255},${(n >> 8) & 255},${n & 255}`;
    })();

    if (p.pattern === 1) {
      const grd = ctx.createLinearGradient(0, 0, w, h);
      grd.addColorStop(0, `rgba(${fgRgb},${0.16 * alpha})`);
      grd.addColorStop(1, 'rgba(0,0,0,0)');
      ctx.fillStyle = grd;
      ctx.fillRect(0, 0, w, h);
    } else if (p.pattern === 2) {
      const s = 16;
      ctx.fillStyle = `rgba(${tint},${0.22 * alpha})`;
      for (let y = s / 2; y < h; y += s) {
        for (let x = s / 2; x < w; x += s) {
          ctx.beginPath(); ctx.arc(x, y, 1.3, 0, Math.PI * 2); ctx.fill();
        }
      }
    } else if (p.pattern === 3) {
      const s = 22;
      ctx.strokeStyle = `rgba(${tint},${0.12 * alpha})`;
      ctx.lineWidth = 1;
      ctx.beginPath();
      for (let x = 0; x < w; x += s) { ctx.moveTo(x, 0); ctx.lineTo(x, h); }
      for (let y = 0; y < h; y += s) { ctx.moveTo(0, y); ctx.lineTo(w, y); }
      ctx.stroke();
    } else if (p.pattern === 4) {
      const s = 14;
      ctx.strokeStyle = `rgba(${tint},${0.16 * alpha})`;
      ctx.lineWidth = 1.4;
      ctx.beginPath();
      for (let d = -h; d < w + h; d += s) { ctx.moveTo(d, 0); ctx.lineTo(d + h, h); }
      ctx.stroke();
    } else if (p.pattern === 5) {
      ctx.strokeStyle = `rgba(${tint},${0.08 * alpha})`;
      ctx.lineWidth = 1;
      ctx.beginPath();
      for (let y = 0; y < h; y += 5) { ctx.moveTo(0, y); ctx.lineTo(w, y); }
      ctx.stroke();
    } else if (p.pattern === 6) {
      const stripeW = 24;
      for (let x = 0; x < w; x += stripeW) {
        const grd = ctx.createLinearGradient(x, 0, x + stripeW, 0);
        grd.addColorStop(0, `rgba(${tint},0)`);
        grd.addColorStop(0.4, `rgba(${tint},${0.11 * alpha})`);
        grd.addColorStop(1, `rgba(${tint},0)`);
        ctx.fillStyle = grd;
        ctx.fillRect(x, 0, stripeW, h);
      }
    } else if (p.pattern === 7) {
      const grd = ctx.createRadialGradient(w / 2, h / 2, 10, w / 2, h / 2, Math.max(w, h) * 0.65);
      grd.addColorStop(0, `rgba(${fgRgb},${0.20 * alpha})`);
      grd.addColorStop(1, 'rgba(0,0,0,0)');
      ctx.fillStyle = grd;
      ctx.fillRect(0, 0, w, h);
    }
  }

  function formatSpan(ms, ceil) {
    const s = Math.max(0, ceil ? Math.ceil(ms / 1000) : Math.floor(ms / 1000));
    const hh = String(Math.floor(s / 3600)).padStart(2, '0');
    const mm = String(Math.floor((s % 3600) / 60)).padStart(2, '0');
    const ss = String(s % 60).padStart(2, '0');
    return `${hh}:${mm}:${ss}`;
  }
  function formatDurationBadge(sec) {
    sec = Math.max(1, Math.round(sec));
    if (sec < 3600) return `${String(Math.floor(sec / 60)).padStart(2, '0')}:${String(sec % 60).padStart(2, '0')}`;
    return formatSpan(sec * 1000, false);
  }
  function currentSwMs() { return swRunning ? swAccum + (performance.now() - swStartAt) : swAccum; }
  function currentCdMs() { return cdRunning ? Math.max(0, cdDeadline - performance.now()) : cdRemaining; }

  function renderDial() {
    const dpr = Math.min(window.devicePixelRatio || 1, 2.5);
    const w = window.innerWidth, h = window.innerHeight;
    if (dialCanvas.width !== Math.round(w * dpr) || dialCanvas.height !== Math.round(h * dpr)) {
      dialCanvas.width = Math.round(w * dpr);
      dialCanvas.height = Math.round(h * dpr);
    }
    const ctx = dialCtx;
    ctx.save();
    ctx.scale(dpr, dpr);
    drawSurfacePattern(ctx, w, h);

    const now = new Date();
    const showDetail = !p.minimal && (mode !== 0 || p.date || p.weekday !== 0);
    let mainStr = '', secStr = '', microStr = '', period = '';

    if (mode === 1) {
      mainStr = formatSpan(currentSwMs(), false);
    } else if (mode === 2) {
      mainStr = formatSpan(currentCdMs(), true);
    } else {
      let hr = now.getHours();
      if (p.twelveHour) { period = hr >= 12 ? 'PM' : 'AM'; hr = hr % 12 || 12; }
      const hhmm = `${String(hr).padStart(2, '0')}:${String(now.getMinutes()).padStart(2, '0')}`;
      if (p.seconds) {
        mainStr = hhmm;
        secStr = ':' + String(now.getSeconds()).padStart(2, '0');
        if (p.microseconds) {
          const frac = String((now.getMilliseconds() * 10 + Math.floor(performance.now() * 10) % 10) % 10000).padStart(4, '0');
          microStr = '.' + frac;
        }
      } else {
        mainStr = hhmm;
      }
    }

    const boxW = Math.min(w * 0.88, h * 1.65);
    const boxH = Math.min(h * 0.72, boxW * 0.56);
    const originX = (w - boxW) / 2;
    const originY = (h - boxH) / 2;

    if (showDetail) {
      let detailText = '';
      if (mode === 1) {
        detailText = '正计时   ' + (swRunning ? '计时中' : (swAccum > 0 ? '已暂停' : '准备就绪'));
      } else if (mode === 2) {
        detailText = '倒计时   ' + (cdRunning ? '倒计时中' : (cdRemaining <= 0 ? '时间到' : '准备就绪'));
      } else {
        const monthsEn = ['JAN', 'FEB', 'MAR', 'APR', 'MAY', 'JUN', 'JUL', 'AUG', 'SEP', 'OCT', 'NOV', 'DEC'];
        const daysEn = ['SUN', 'MON', 'TUE', 'WED', 'THU', 'FRI', 'SAT'];
        const daysZh = ['周日', '周一', '周二', '周三', '周四', '周五', '周六'];
        if (p.weekday === 2) {
          const dp = p.date ? `${monthsEn[now.getMonth()]} ${now.getDate()}` : '';
          detailText = `${dp}   ${daysEn[now.getDay()]}`.trim();
        } else {
          const dp = p.date ? `${now.getMonth() + 1}月${now.getDate()}日` : '';
          const wp = p.weekday === 1 ? daysZh[now.getDay()] : '';
          detailText = `${dp}   ${wp}`.trim();
        }
      }
      const datePx = Math.max(12, Math.min(boxH * 0.14, 24) * (p.dateScale / 100));
      ctx.font = `${p.boldDate ? '600' : '400'} ${datePx}px "${p.typeface}", "Microsoft YaHei UI", sans-serif`;
      ctx.fillStyle = hexToRgba(p.fg, 0.78);
      ctx.textAlign = 'center';
      ctx.textBaseline = 'middle';
      ctx.fillText(detailText, w / 2 + (p.dateOffsetX * boxW / 260), originY + boxH * 0.14 + (p.dateOffsetY * boxH / 160));
    }

    if (period) {
      ctx.font = `500 ${Math.max(12, boxH * 0.1)}px "Segoe UI", sans-serif`;
      ctx.fillStyle = hexToRgba(p.fg, 0.7);
      ctx.textAlign = 'right';
      ctx.fillText(period, originX + boxW - 12, originY + boxH * 0.14);
    }

    const timeTop = showDetail ? originY + boxH * 0.28 : originY + boxH * 0.14;
    const timeAvailH = (originY + boxH * 0.92) - timeTop;
    const tailScale = 0.56, microScale = 0.34;

    if (p.digital) {
      const mainUnits = [...mainStr].reduce((a, c) => a + glyphWidth(c), 0);
      const secUnits = [...secStr].reduce((a, c) => a + glyphWidth(c), 0) * tailScale;
      const microUnits = (microStr ? 2 : 0) + [...microStr].reduce((a, c) => a + glyphWidth(c), 0) * microScale;
      const units = mainUnits + secUnits + microUnits;
      const baseScale = Math.min((boxW * 0.94) / units, timeAvailH / 46);
      const scale = Math.min(baseScale * (p.timeScale / 100), (boxW * 0.96) / units, timeAvailH / 44);
      const totalW = units * scale;
      const startX = (w - totalW) / 2;
      const startY = timeTop + (timeAvailH - 46 * scale) / 2;

      ctx.save();
      ctx.translate(startX, startY);
      ctx.scale(scale, scale);
      drawSevenSegText(ctx, mainStr, p.fg, p.boldDigits, 1);
      ctx.translate(mainUnits, 0);
      if (secStr) {
        ctx.save();
        ctx.translate(0, 46 * (1 - tailScale));
        ctx.scale(tailScale, tailScale);
        drawSevenSegText(ctx, secStr, p.fg, p.boldDigits, 1);
        ctx.restore();
        ctx.translate(secUnits, 0);
      }
      if (microStr) {
        ctx.translate(2, 46 * (1 - microScale));
        ctx.scale(microScale, microScale);
        drawSevenSegText(ctx, microStr, p.fg, false, 0.72);
      }
      ctx.restore();
    } else {
      const family = p.typeface === 'Consolas' ? 'ui-monospace, Consolas, monospace'
        : (p.typeface === 'Georgia' ? 'Georgia, serif' : '-apple-system, BlinkMacSystemFont, "Segoe UI", sans-serif');
      let fontPx = Math.min(timeAvailH * 0.88, boxW * 0.27) * (p.timeScale / 100);
      const weight = p.boldDigits ? '700' : '300';
      ctx.font = `${weight} ${fontPx}px ${family}`;
      const wMain = ctx.measureText(mainStr).width;
      ctx.font = `${weight} ${fontPx * tailScale}px ${family}`;
      const wSec = secStr ? ctx.measureText(secStr).width : 0;
      ctx.font = `400 ${fontPx * microScale}px ui-monospace, Consolas, monospace`;
      const wMic = microStr ? ctx.measureText(microStr).width + 4 : 0;
      const fitRatio = Math.min(1, (boxW * 0.94) / Math.max(1, wMain + wSec + wMic));
      fontPx *= fitRatio;

      const totalW = (wMain + wSec + wMic) * fitRatio;
      const sx = (w - totalW) / 2;
      const baseY = timeTop + timeAvailH / 2 + fontPx * 0.34;
      ctx.textAlign = 'left';
      ctx.textBaseline = 'alphabetic';
      ctx.fillStyle = p.fg;
      ctx.font = `${weight} ${fontPx}px ${family}`;
      ctx.fillText(mainStr, sx, baseY);
      let cursor = sx + wMain * fitRatio;
      if (secStr) {
        ctx.font = `${weight} ${fontPx * tailScale}px ${family}`;
        ctx.fillText(secStr, cursor, baseY);
        cursor += wSec * fitRatio;
      }
      if (microStr) {
        ctx.fillStyle = hexToRgba(p.fg, 0.72);
        ctx.font = `400 ${fontPx * microScale}px ui-monospace, Consolas, monospace`;
        ctx.fillText(microStr, cursor + 4 * fitRatio, baseY);
      }
    }
    ctx.restore();

    // Update timers & alarms
    checkTimersAndAlarms(now);
    if (!$('settingsBackdrop').classList.contains('hidden')) updateLivePanels();
    requestAnimationFrame(renderDial);
  }

  function checkTimersAndAlarms(now) {
    if (cdRunning && currentCdMs() <= 0) {
      cdRunning = false; cdRemaining = 0;
      triggerNotify('倒计时结束', '设定的专注时段已完成', false);
    }
    let changed = false;
    const nowTs = now.getTime();
    for (const al of p.alarms) {
      if (!al.enabled) continue;
      if (nowTs >= al.nextTs) {
        if (al.daily) {
          const d = new Date(al.nextTs);
          while (d.getTime() <= nowTs) d.setDate(d.getDate() + 1);
          al.nextTs = d.getTime();
        } else {
          al.enabled = false;
        }
        changed = true;
        triggerNotify('闹钟提醒', al.msg || '时间到了', false);
      }
    }
    if (changed) { savePrefs(); if (activePage === 3) renderPage(); }

    const hk = `${now.getFullYear()}-${now.getMonth()}-${now.getDate()}-${now.getHours()}`;
    if (lastHourKey && lastHourKey !== hk && now.getMinutes() === 0 && p.hourly) {
      triggerNotify('整点报时', `${String(now.getHours()).padStart(2, '0')}:00`, true);
    }
    lastHourKey = hk;
  }

  // =========================================================================
  // 18 款全屏 60fps Canvas 轻量化光影特效
  // =========================================================================
  function triggerNotify(title, msg, isHourly, isPreview) {
    playChime();
    const card = $('noticeCard');
    $('noticeTitle').textContent = title;
    $('noticeMsg').textContent = msg;
    const motion = isHourly ? p.hourMotion : p.alarmMotion;
    const effect = isHourly ? p.hourEffect : p.alarmEffect;
    $('noticeMotion').innerHTML = [ICONS.clock, ICONS.sparkle, ICONS.pulse, ICONS.timer, ICONS.wake, ICONS.sound][motion] || ICONS.clock;
    card.classList.remove('hidden');

    if (noticeTimer) clearInterval(noticeTimer);
    const start = performance.now(), dur = 5200;
    $('noticeProgress').style.width = '100%';
    noticeTimer = setInterval(() => {
      const left = Math.max(0, 1 - (performance.now() - start) / dur);
      $('noticeProgress').style.width = `${left * 100}%`;
      if (left <= 0) hideNotice();
    }, 50);

    if (effect > 0) startScreenEffect(effect);
  }

  function hideNotice() {
    $('noticeCard').classList.add('hidden');
    if (noticeTimer) { clearInterval(noticeTimer); noticeTimer = null; }
  }
  $('noticeCard').addEventListener('click', hideNotice);

  function startScreenEffect(kind) {
    const dpr = Math.min(window.devicePixelRatio || 1, 2);
    const w = window.innerWidth, h = window.innerHeight;
    fxCanvas.width = Math.round(w * dpr);
    fxCanvas.height = Math.round(h * dpr);
    const palette = ['#92cefc', '#84ead0', '#babaf8', '#faccda', '#f8e2a6'];
    const sparks = [], trail = [];
    let launched = 0;
    const start = performance.now();
    const id = Symbol();
    activeEffect = id;

    function frame(now) {
      if (activeEffect !== id) return;
      const t = (now - start) / 1000;
      const dur = 5.2;
      if (t >= dur) { fxCtx.clearRect(0, 0, fxCanvas.width, fxCanvas.height); activeEffect = null; return; }
      const env = Math.sin(Math.min(1, t / 0.6) * Math.PI / 2) * Math.sin(Math.min(1, Math.max(0, (dur - t) / 0.9)) * Math.PI / 2);

      fxCtx.save();
      fxCtx.setTransform(dpr, 0, 0, dpr, 0, 0);
      fxCtx.clearRect(0, 0, w, h);

      if (kind === 1) {
        const band = Math.min(w, h) * 0.09;
        const a = env * (0.72 + 0.28 * Math.sin(t * 2.2)) * 0.55;
        const gTop = fxCtx.createLinearGradient(0, 0, 0, band);
        gTop.addColorStop(0, `rgba(146,206,252,${a})`); gTop.addColorStop(1, 'transparent');
        fxCtx.fillStyle = gTop; fxCtx.fillRect(0, 0, w, band);
        const gBot = fxCtx.createLinearGradient(0, h, 0, h - band);
        gBot.addColorStop(0, `rgba(132,234,208,${a})`); gBot.addColorStop(1, 'transparent');
        fxCtx.fillStyle = gBot; fxCtx.fillRect(0, h - band, w, band);
        fxCtx.strokeStyle = `rgba(146,206,252,${env * 0.85})`; fxCtx.lineWidth = 2.5;
        fxCtx.strokeRect(1.5, 1.5, w - 3, h - 3);
      } else if (kind === 2) {
        const maxR = Math.hypot(w, h) * 0.7;
        for (let i = 0; i < 5; i++) {
          const lt = t - i * 0.48; if (lt <= 0) continue;
          const pr = Math.min(1, lt / 3.4);
          const r = 24 + maxR * (1 - Math.pow(1 - pr, 2.5));
          fxCtx.strokeStyle = palette[i % palette.length];
          fxCtx.globalAlpha = (1 - pr) * env * 0.75;
          fxCtx.lineWidth = 2;
          fxCtx.beginPath(); fxCtx.arc(w / 2, h / 2, r, 0, Math.PI * 2); fxCtx.stroke();
        }
      } else if (kind === 3) {
        for (let b = 0; b < 3; b++) {
          const grad = fxCtx.createLinearGradient(0, 0, 0, h * 0.45);
          grad.addColorStop(0, palette[b]); grad.addColorStop(1, 'transparent');
          fxCtx.fillStyle = grad;
          fxCtx.globalAlpha = 0.24 * env;
          fxCtx.beginPath(); fxCtx.moveTo(0, 0);
          for (let x = 0; x <= w; x += w / 24) {
            const u = x / w;
            const yh = h * (0.28 + 0.12 * Math.sin(u * 6 + t + b * 1.4) + 0.05 * Math.cos(u * 11 - t * 0.6));
            fxCtx.lineTo(x, yh);
          }
          fxCtx.lineTo(w, 0); fxCtx.closePath(); fxCtx.fill();
        }
      } else if (kind === 4) {
        for (let i = 0; i < 16; i++) {
          const lt = t - ((i * 0.28) % 2.8); if (lt < 0 || lt > 1.7) continue;
          const pr = lt / 1.7, fade = Math.sin(pr * Math.PI) * env;
          const sx = w * (0.2 + ((i * 0.618) % 0.9)), sy = h * (((i * 0.382) % 0.6) - 0.05);
          const dist = Math.min(w, h) * 0.6, x = sx - dist * pr * 1.15, y = sy + dist * pr * 0.58;
          const grad = fxCtx.createLinearGradient(x + 95, y - 48, x, y);
          grad.addColorStop(0, 'transparent'); grad.addColorStop(1, palette[i % 2]);
          fxCtx.globalAlpha = fade; fxCtx.strokeStyle = grad; fxCtx.lineWidth = 2;
          fxCtx.beginPath(); fxCtx.moveTo(x + 95, y - 48); fxCtx.lineTo(x, y); fxCtx.stroke();
        }
      } else if (kind === 5 || kind === 12) {
        const isSnow = kind === 12;
        for (let i = 0; i < 42; i++) {
          const u = (i * 0.6180339) % 1, v = (i * 0.381966) % 1;
          const depth = 0.6 + (i % 3) * 0.3;
          const y = ((v + t * 0.11 * depth) % 1.12 - 0.06) * h;
          const x = u * w + Math.sin(t * 1.1 + i) * 36 * depth;
          fxCtx.globalAlpha = 0.78 * env;
          fxCtx.fillStyle = isSnow ? '#ecf0f8' : '#faccda';
          fxCtx.save(); fxCtx.translate(x, y); fxCtx.rotate(t * 1.2 + i);
          fxCtx.beginPath(); fxCtx.ellipse(0, 0, isSnow ? 3 * depth : 6 * depth, isSnow ? 3 * depth : 3.5 * depth, 0, 0, Math.PI * 2); fxCtx.fill();
          fxCtx.restore();
        }
      } else if (kind === 6 || kind === 15) {
        for (let i = 0; i < 30; i++) {
          const u = (i * 0.6180339) % 1, v = (i * 0.381966) % 1;
          const x = u * w + Math.sin(t * 0.9 + i * 2) * 30;
          const y = (1.08 - ((v + t * (0.06 + (i % 4) * 0.02)) % 1.16)) * h;
          const r = 8 + (i % 5) * 5;
          fxCtx.globalAlpha = (kind === 6 ? 0.35 + 0.45 * Math.sin(t * 2.4 + i) : 0.6) * env;
          fxCtx.strokeStyle = palette[i % palette.length];
          fxCtx.fillStyle = palette[i % palette.length];
          if (kind === 15) { fxCtx.lineWidth = 1.3; fxCtx.beginPath(); fxCtx.arc(x, y, r, 0, Math.PI * 2); fxCtx.stroke(); }
          else {
            const rg = fxCtx.createRadialGradient(x, y, 0, x, y, r);
            rg.addColorStop(0, palette[i % palette.length]); rg.addColorStop(1, 'transparent');
            fxCtx.fillStyle = rg; fxCtx.beginPath(); fxCtx.arc(x, y, r, 0, Math.PI * 2); fxCtx.fill();
          }
        }
      } else if (kind === 7) {
        const cx = w / 2, cy = h * 0.38, r = Math.min(w, h) * 0.18;
        fxCtx.globalAlpha = 0.72 * env; fxCtx.strokeStyle = '#92cefc'; fxCtx.lineWidth = 1.5;
        fxCtx.beginPath(); fxCtx.arc(cx, cy, r * 1.24, 0, Math.PI * 2); fxCtx.stroke();
        fxCtx.strokeStyle = '#ecf0f8';
        fxCtx.beginPath(); fxCtx.arc(cx, cy, r, t * 0.6, t * 0.6 + Math.PI * 1.2); fxCtx.stroke();
        fxCtx.beginPath(); fxCtx.arc(cx, cy, r * 0.72, -t * 0.9, -t * 0.9 + Math.PI * 0.9); fxCtx.stroke();
      } else if (kind === 8) {
        trail.push({ x: effectPointer.x, y: effectPointer.y, born: t });
        while (trail.length && t - trail[0].born > 0.5) trail.shift();
        for (let i = 1; i < trail.length; i++) {
          const fade = Math.max(0, 1 - (t - trail[i].born) / 0.5) * env;
          fxCtx.strokeStyle = '#92cefc'; fxCtx.globalAlpha = fade * 0.85; fxCtx.lineWidth = 3 * fade;
          fxCtx.beginPath(); fxCtx.moveTo(trail[i - 1].x, trail[i - 1].y); fxCtx.lineTo(trail[i].x, trail[i].y); fxCtx.stroke();
        }
      } else if (kind === 9) {
        if (launched < 6 && t >= 0.08 + launched * 0.58) {
          const cx = w * [0.24, 0.74, 0.5, 0.34, 0.66, 0.5][launched];
          const cy = h * [0.32, 0.28, 0.42, 0.52, 0.46, 0.3][launched];
          const col = palette[launched % palette.length];
          for (let i = 0; i < 48; i++) {
            const ang = (i / 48) * Math.PI * 2, spd = Math.min(w, h) * (0.14 + Math.random() * 0.16);
            sparks.push({ ox: cx, oy: cy, vx: Math.cos(ang) * spd, vy: Math.sin(ang) * spd, born: t, life: 1.2, col });
          }
          launched++;
        }
        for (let i = sparks.length - 1; i >= 0; i--) {
          const sp = sparks[i], age = t - sp.born;
          if (age >= sp.life) { sparks.splice(i, 1); continue; }
          const drift = 1.2 * (1 - Math.exp(-age * 1.4));
          const x = sp.ox + sp.vx * drift, y = sp.oy + sp.vy * drift + 30 * age * age;
          fxCtx.globalAlpha = (1 - age / sp.life) * env;
          fxCtx.fillStyle = sp.col;
          fxCtx.beginPath(); fxCtx.arc(x, y, 2.2, 0, Math.PI * 2); fxCtx.fill();
        }
      } else if (kind === 10 || kind === 16) {
        for (let r = 0; r < 3; r++) {
          fxCtx.strokeStyle = palette[r]; fxCtx.globalAlpha = 0.65 * env; fxCtx.lineWidth = kind === 16 ? 26 : 3;
          fxCtx.beginPath();
          for (let i = 0; i <= 28; i++) {
            const u = i / 28, x = u * w;
            const y = kind === 16 ? (u * h * 0.8 + r * 60) : (h * (0.3 + r * 0.2 + 0.12 * Math.sin(u * 5 - t * (1.8 + r * 0.3))));
            if (i === 0) fxCtx.moveTo(x, y); else fxCtx.lineTo(x, y);
          }
          fxCtx.stroke();
        }
      } else if (kind === 11) {
        for (let i = 0; i < 5; i++) {
          const lt = t - i * 0.4; if (lt <= 0) continue;
          const pr = Math.min(1, lt / 3.2), r = Math.min(w, h) * (0.12 + 0.22 * pr);
          const cx = w * [0.22, 0.74, 0.45, 0.8, 0.3][i], cy = h * [0.32, 0.28, 0.62, 0.7, 0.75][i];
          fxCtx.globalAlpha = 0.35 * (1 - pr * 0.5) * env;
          fxCtx.strokeStyle = '#6e94c8'; fxCtx.lineWidth = 2;
          fxCtx.beginPath(); fxCtx.arc(cx, cy, r, 0, Math.PI * 2); fxCtx.stroke();
        }
      } else if (kind === 13) {
        for (let i = 0; i < 95; i++) {
          const f = i / 95, ang = f * Math.PI * 6 + t * 0.7 + (i % 3) * 2.09;
          const r = Math.sqrt(f) * Math.min(w, h) * 0.46;
          fxCtx.globalAlpha = (1 - f * 0.4) * env * 0.85;
          fxCtx.fillStyle = palette[i % palette.length];
          fxCtx.beginPath(); fxCtx.arc(w / 2 + Math.cos(ang) * r * 1.3, h / 2 + Math.sin(ang) * r * 0.7, 2.2, 0, Math.PI * 2); fxCtx.fill();
        }
      } else if (kind === 14 || kind === 18) {
        for (let i = 0; i < 16; i++) {
          const u = (i * 0.6180339) % 1, v = (i * 0.381966) % 1;
          const x = ((u + t * 0.14) % 1.12 - 0.06) * w;
          const y = v * h + Math.sin(t * 2 + i) * 40;
          fxCtx.globalAlpha = 0.75 * env; fxCtx.fillStyle = palette[i % palette.length];
          fxCtx.beginPath(); fxCtx.ellipse(x, y, kind === 18 ? 7 : 3, kind === 18 ? 4 : 3, Math.sin(t * 6 + i) * 0.5, 0, Math.PI * 2); fxCtx.fill();
        }
      } else if (kind === 17) {
        const cols = 24, step = w / cols;
        for (let i = 0; i < cols; i++) {
          const v = (i * 0.381966) % 1, y = ((v + t * (0.24 + (i % 4) * 0.08)) % 1.2 - 0.1) * h;
          const x = (i + 0.5) * step;
          const grad = fxCtx.createLinearGradient(x, y - 70, x, y);
          grad.addColorStop(0, 'transparent'); grad.addColorStop(1, i % 3 === 0 ? '#84ead0' : '#92cefc');
          fxCtx.globalAlpha = 0.75 * env; fxCtx.strokeStyle = grad; fxCtx.lineWidth = 1.6;
          fxCtx.beginPath(); fxCtx.moveTo(x, y - 70); fxCtx.lineTo(x, y); fxCtx.stroke();
        }
      }
      fxCtx.restore();
      requestAnimationFrame(frame);
    }
    requestAnimationFrame(frame);
  }

  window.addEventListener('pointermove', e => { effectPointer = { x: e.clientX, y: e.clientY }; });

  // =========================================================================
  // 方块化图形控制中心
  // =========================================================================
  function openControlCenter() {
    renderControlCenter();
    $('ccBackdrop').classList.remove('hidden');
  }
  function closeControlCenter() { $('ccBackdrop').classList.add('hidden'); }

  $('ccBackdrop').addEventListener('click', e => { if (e.target === $('ccBackdrop')) closeControlCenter(); });
  $('dialCanvas').addEventListener('click', () => { haptic(); openControlCenter(); });

  function toggleCountdownFromQuick() {
    mode = 2;
    if (cdRunning) {
      cdRemaining = currentCdMs();
      cdRunning = false;
    } else {
      if (cdRemaining <= 0 || cdRemaining === p.duration * 1000) cdRemaining = p.defaultDuration * 1000;
      cdDeadline = performance.now() + cdRemaining;
      cdRunning = true;
    }
  }

  function renderControlCenter() {
    const modeRow = $('ccModeRow');
    modeRow.innerHTML = '';
    [
      { text: '时钟', sub: mode === 0 ? '当前显示' : '切换时钟', icon: 'clock', active: mode === 0, act: () => { mode = 0; } },
      { text: '正计时', sub: swRunning ? '计时中' : (swAccum > 0 ? '已暂停' : '点击开始'), icon: swRunning ? 'pause' : 'stopwatch', active: mode === 1 || swRunning, act: () => { mode = 1; toggleSw(); } },
      { text: '倒计时', sub: cdRunning ? '倒计时中' : formatDurationBadge(p.defaultDuration), icon: cdRunning ? 'pause' : 'timer', active: mode === 2 || cdRunning, act: toggleCountdownFromQuick }
    ].forEach(item => {
      const btn = document.createElement('button');
      btn.type = 'button';
      btn.className = `cc-tile mode${item.active ? ' active' : ''}`;
      btn.innerHTML = `${item.active ? '<span class="dot"></span>' : ''}${ICONS[item.icon]}<span class="t-main">${item.text}</span><span class="t-sub">${item.sub}</span>`;
      btn.addEventListener('click', () => { haptic(); item.act(); renderControlCenter(); });
      modeRow.appendChild(btn);
    });

    const actRow = $('ccActionRow');
    actRow.innerHTML = '';
    let pills = [];
    if (mode === 1 || swRunning || swAccum > 0) {
      pills = [
        { text: swRunning ? '暂停' : '继续', icon: swRunning ? 'pause' : 'play', en: true, act: toggleSw },
        { text: '记节点', icon: 'flag', en: swRunning || swAccum > 0, act: () => { laps.push(currentSwMs()); } },
        { text: '归零', icon: 'reset', en: swAccum > 0 || laps.length > 0, act: () => { swRunning = false; swAccum = 0; laps = []; } }
      ];
    } else if (mode === 2 || cdRunning) {
      pills = [
        { text: cdRunning ? '暂停倒计时' : '开始倒计时', icon: cdRunning ? 'pause' : 'play', en: true, act: toggleCountdownFromQuick },
        { text: '重置 ' + formatDurationBadge(p.defaultDuration), icon: 'reset', en: true, act: () => { mode = 2; cdRunning = false; cdRemaining = p.defaultDuration * 1000; } }
      ];
    } else {
      pills = [
        { text: '启动正计时', icon: 'play', en: true, act: () => { mode = 1; swStartAt = performance.now(); swRunning = true; } },
        { text: '倒计时 ' + formatDurationBadge(p.defaultDuration), icon: 'timer', en: true, act: toggleCountdownFromQuick }
      ];
    }
    actRow.style.gridTemplateColumns = `repeat(${pills.length}, 1fr)`;
    pills.forEach(item => {
      const btn = document.createElement('button');
      btn.type = 'button'; btn.className = 'cc-pill'; btn.disabled = !item.en;
      btn.innerHTML = `${ICONS[item.icon]}<span>${item.text}</span>`;
      btn.addEventListener('click', () => { haptic(); item.act(); renderControlCenter(); });
      actRow.appendChild(btn);
    });

    const togGrid = $('ccToggleGrid');
    togGrid.innerHTML = '';
    [
      { text: '常亮', icon: 'wake', active: p.keepAwake, act: () => { p.keepAwake = !p.keepAwake; applyKeepAwake(); savePrefs(); } },
      { text: '极简', icon: 'eye', active: p.minimal, act: () => { p.minimal = !p.minimal; savePrefs(); } },
      { text: '微秒', icon: 'pulse', active: p.microseconds, act: () => { p.microseconds = !p.microseconds; savePrefs(); } },
      { text: '音效', icon: 'sound', active: p.sound, act: () => { p.sound = !p.sound; savePrefs(); } },
      { text: '12小时', icon: 'clock', active: p.twelveHour, act: () => { p.twelveHour = !p.twelveHour; savePrefs(); } },
      { text: document.fullscreenElement ? '退全屏' : '全屏', icon: 'fullscreen', active: !!document.fullscreenElement, close: true, act: toggleFullscreen }
    ].forEach(item => {
      const btn = document.createElement('button');
      btn.type = 'button';
      btn.className = `cc-tile tog${item.active ? ' active' : ''}`;
      btn.innerHTML = `${item.active ? '<span class="dot"></span>' : ''}${ICONS[item.icon]}<span class="t-main">${item.text}</span>`;
      btn.addEventListener('click', () => { haptic(); item.act(); if (item.close) closeControlCenter(); else renderControlCenter(); });
      togGrid.appendChild(btn);
    });

    $('ccBtnSettings').innerHTML = `${ICONS.gear}<span>打开设置</span>`;
    $('ccBtnClose').innerHTML = `${ICONS.close}<span>收起</span>`;
  }

  $('ccBtnSettings').addEventListener('click', () => { closeControlCenter(); openSettings(); });
  $('ccBtnClose').addEventListener('click', closeControlCenter);

  function toggleSw() {
    if (swRunning) { swAccum += performance.now() - swStartAt; swRunning = false; }
    else { swStartAt = performance.now(); swRunning = true; }
  }
  function toggleFullscreen() {
    if (!document.fullscreenElement && document.documentElement.requestFullscreen) {
      document.documentElement.requestFullscreen().catch(() => {});
    } else if (document.fullscreenElement && document.exitFullscreen) {
      document.exitFullscreen().catch(() => {});
    }
  }

  // =========================================================================
  // 设置中心 6 大页面
  // =========================================================================
  const PAGES = [
    { name: '显示', sub: '定制数字荧光色彩、日期微调与工艺底纹', icon: 'clock' },
    { name: '正计时', sub: '精准微秒级计时表盘与时间节点记录', icon: 'stopwatch' },
    { name: '倒计时', sub: '设定专注时段与默认倒计时时长', icon: 'timer' },
    { name: '闹钟', sub: '管理日常与单次提醒闹钟', icon: 'alarm' },
    { name: '提醒', sub: '玻璃质感提示卡与 18 款全屏光影特效', icon: 'sparkle' },
    { name: '关于', sub: '全平台本地时钟与开源项目信息', icon: 'info' }
  ];

  function openSettings() {
    renderNav();
    renderThemeSeg();
    renderPage();
    $('settingsBackdrop').classList.remove('hidden');
  }
  function closeSettings() { $('settingsBackdrop').classList.add('hidden'); }
  $('settingsBackdrop').addEventListener('click', e => { if (e.target === $('settingsBackdrop')) closeSettings(); });
  $('btnCloseSettings').addEventListener('click', closeSettings);
  $('btnCloseSettings').innerHTML = ICONS.close;
  $('brandIcon').innerHTML = ICONS.clock;
  $('btnFullScreen').addEventListener('click', toggleFullscreen);

  function renderThemeSeg() {
    const seg = $('themeSeg');
    seg.innerHTML = '';
    ['自动', '浅色', '深色'].forEach((label, idx) => {
      const b = document.createElement('button');
      b.type = 'button'; b.className = `seg-btn${p.interfaceTheme === idx ? ' active' : ''}`;
      b.textContent = label;
      b.addEventListener('click', () => { p.interfaceTheme = idx; applyTheme(); savePrefs(); renderThemeSeg(); });
      seg.appendChild(b);
    });
  }

  function renderNav() {
    const nav = $('navList'), mTabs = $('mobileTabs');
    nav.innerHTML = ''; mTabs.innerHTML = '';
    PAGES.forEach((pg, idx) => {
      const btn = document.createElement('button');
      btn.type = 'button'; btn.className = `nav-item${activePage === idx ? ' active' : ''}`;
      btn.innerHTML = `${ICONS[pg.icon]}<span>${pg.name}</span>`;
      btn.addEventListener('click', () => { activePage = idx; if (idx <= 2) mode = idx; renderNav(); renderPage(); });
      nav.appendChild(btn);

      const mt = document.createElement('button');
      mt.type = 'button'; mt.className = `m-tab${activePage === idx ? ' active' : ''}`;
      mt.textContent = pg.name;
      mt.addEventListener('click', () => { activePage = idx; if (idx <= 2) mode = idx; renderNav(); renderPage(); });
      mTabs.appendChild(mt);
    });
  }

  function renderPage() {
    $('pageTitle').textContent = PAGES[activePage].name;
    $('pageSub').textContent = PAGES[activePage].sub;
    const host = $('settingsContent');
    host.innerHTML = '';

    if (activePage === 0) {
      host.innerHTML = `
        <div class="grid-2">
          <div class="stack">
            <div class="card">
              <div class="card-head"><span class="card-title">时间数字</span></div>
              <div class="row">
                <span class="row-label">数字字形</span>
                <select id="selFont" class="select-input">
                  <option value="digital">七段数码管</option>
                  <option value="Segoe UI">现代 · Sans</option>
                  <option value="Consolas">等宽 · Mono</option>
                  <option value="Georgia">衬线 · Serif</option>
                </select>
              </div>
              <div class="row">
                <span class="row-label">数字字号</span>
                <div class="slider-wrap"><input id="rngTimeScale" type="range" min="65" max="125" value="${p.timeScale}"><span id="valTimeScale" class="slider-val">${p.timeScale}%</span></div>
              </div>
              <div class="row"><span class="row-label">数字颜色（含荧光提醒色）</span></div>
              <div id="fgGrid" class="color-grid"></div>
              <label class="toggle-row"><span>数字加粗</span><input id="chkBoldDigits" type="checkbox" class="switch"></label>
            </div>
            <div class="card">
              <div class="card-head"><span class="card-title">日期样式与底纹背景</span><button id="btnResetPos" class="btn-ghost" type="button">复位位置</button></div>
              <div class="row"><span class="row-label">日期字号</span><div class="slider-wrap"><input id="rngDateScale" type="range" min="60" max="160" value="${p.dateScale}"><span id="valDateScale" class="slider-val">${p.dateScale}%</span></div></div>
              <div class="row"><span class="row-label">左右微调</span><div class="slider-wrap"><input id="rngOffX" type="range" min="-60" max="60" value="${p.dateOffsetX}"><span id="valOffX" class="slider-val">${p.dateOffsetX > 0 ? '+' : ''}${p.dateOffsetX}</span></div></div>
              <div class="row"><span class="row-label">上下微调</span><div class="slider-wrap"><input id="rngOffY" type="range" min="-20" max="40" value="${p.dateOffsetY}"><span id="valOffY" class="slider-val">${p.dateOffsetY > 0 ? '+' : ''}${p.dateOffsetY}</span></div></div>
              <div class="row"><span class="row-label">底纹质感</span><select id="selPattern" class="select-input">${PATTERNS.map((n, i) => `<option value="${i}">${n}</option>`).join('')}</select></div>
              <div class="row"><span class="row-label">背景透明</span><div class="slider-wrap"><input id="rngOpacity" type="range" min="0" max="100" value="${p.bgOpacity}"><span id="valOpacity" class="slider-val">${p.bgOpacity}%</span></div></div>
              <div class="row"><span class="row-label">背景颜色</span></div>
              <div id="bgGrid" class="color-grid"></div>
            </div>
          </div>
          <div class="card">
            <div class="card-head"><span class="card-title">显示细节与交互</span></div>
            <div class="row"><span class="row-label">日期与星期</span><div id="wkSeg" class="seg-ctrl"></div></div>
            <label class="toggle-row"><span>仅显示时间</span><input id="chkMinimal" type="checkbox" class="switch"></label>
            <label class="toggle-row"><span>显示秒数</span><input id="chkSeconds" type="checkbox" class="switch"></label>
            <label class="toggle-row"><span>显示微秒跳动</span><input id="chkMicro" type="checkbox" class="switch"></label>
            <label class="toggle-row"><span>显示日期</span><input id="chkDate" type="checkbox" class="switch"></label>
            <label class="toggle-row"><span>日期加粗</span><input id="chkBoldDate" type="checkbox" class="switch"></label>
            <label class="toggle-row"><span>12 小时制</span><input id="chk12h" type="checkbox" class="switch"></label>
            <label class="toggle-row"><span>保持屏幕常亮</span><input id="chkWake" type="checkbox" class="switch"></label>
            <label class="toggle-row"><span>提醒音效</span><input id="chkSound" type="checkbox" class="switch"></label>
          </div>
        </div>`;

      const selFont = $('selFont');
      selFont.value = p.digital ? 'digital' : p.typeface;
      selFont.addEventListener('change', () => {
        if (selFont.value === 'digital') p.digital = true;
        else { p.digital = false; p.typeface = selFont.value; }
        savePrefs();
      });

      const bindRange = (id, valId, prop, fmt, after) => {
        const el = $(id);
        el.addEventListener('input', () => {
          p[prop] = Number(el.value);
          $(valId).textContent = fmt(p[prop]);
          if (after) after();
          savePrefs();
        });
      };
      bindRange('rngTimeScale', 'valTimeScale', 'timeScale', v => v + '%');
      bindRange('rngDateScale', 'valDateScale', 'dateScale', v => v + '%');
      bindRange('rngOffX', 'valOffX', 'dateOffsetX', v => (v > 0 ? '+' : '') + v);
      bindRange('rngOffY', 'valOffY', 'dateOffsetY', v => (v > 0 ? '+' : '') + v);
      bindRange('rngOpacity', 'valOpacity', 'bgOpacity', v => v + '%');

      $('btnResetPos').addEventListener('click', () => {
        p.dateOffsetX = 0; p.dateOffsetY = 0;
        $('rngOffX').value = 0; $('rngOffY').value = 0;
        $('valOffX').textContent = '0'; $('valOffY').textContent = '0';
        savePrefs();
      });

      $('selPattern').value = String(p.pattern);
      $('selPattern').addEventListener('change', e => { p.pattern = Number(e.target.value); savePrefs(); });

      const buildSwatches = (containerId, list, prop) => {
        const box = $(containerId);
        list.forEach(([hex, name]) => {
          const b = document.createElement('button');
          b.type = 'button'; b.title = `${name} ${hex}`;
          b.className = `swatch${p[prop].toUpperCase() === hex.toUpperCase() ? ' active' : ''}`;
          b.style.background = hex;
          b.addEventListener('click', () => { p[prop] = hex; savePrefs(); renderPage(); });
          box.appendChild(b);
        });
        const customBtn = document.createElement('label');
        customBtn.className = 'color-picker-btn';
        customBtn.innerHTML = `<span>${p[prop]}</span><input type="color" value="${p[prop]}" style="position:absolute;opacity:0;width:1px;height:1px;">`;
        customBtn.querySelector('input').addEventListener('input', e => {
          p[prop] = e.target.value.toUpperCase();
          customBtn.querySelector('span').textContent = p[prop];
          savePrefs();
        });
        box.appendChild(customBtn);
      };
      buildSwatches('fgGrid', FG_SWATCHES, 'fg');
      buildSwatches('bgGrid', BG_SWATCHES, 'bg');

      const wkSeg = $('wkSeg');
      ['隐藏', '中文', '英文'].forEach((label, idx) => {
        const b = document.createElement('button');
        b.type = 'button'; b.className = `seg-btn${p.weekday === idx ? ' active' : ''}`;
        b.textContent = label;
        b.addEventListener('click', () => { p.weekday = idx; if (idx !== 0) p.minimal = false; savePrefs(); renderPage(); });
        wkSeg.appendChild(b);
      });

      const bindChk = (id, prop, after) => {
        const el = $(id); el.checked = !!p[prop];
        el.addEventListener('change', () => { p[prop] = el.checked; if (after) after(el.checked); savePrefs(); });
      };
      bindChk('chkBoldDigits', 'boldDigits');
      bindChk('chkMinimal', 'minimal');
      bindChk('chkSeconds', 'seconds');
      bindChk('chkMicro', 'microseconds');
      bindChk('chkDate', 'date', b => { if (b) { p.minimal = false; $('chkMinimal').checked = false; } });
      bindChk('chkBoldDate', 'boldDate');
      bindChk('chk12h', 'twelveHour');
      bindChk('chkWake', 'keepAwake', applyKeepAwake);
      bindChk('chkSound', 'sound');
    } else if (activePage === 1) {
      host.innerHTML = `
        <div class="stack">
          <div class="card">
            <div id="swStatusTag" class="status-tag">准备就绪</div>
            <div class="big-readout"><span id="swMainText" class="big-main">00:00:00</span><span id="swMicroText" class="big-micro">.0000</span></div>
            <div class="btn-cluster">
              <button id="btnSwAction" class="btn-primary pill" type="button">开始计时</button>
              <button id="btnSwLap" class="btn-secondary pill" type="button">${ICONS.flag} 记节点</button>
              <button id="btnSwReset" class="btn-secondary pill" type="button">归零</button>
            </div>
          </div>
          <div class="card">
            <div class="card-head"><span class="card-title">时间节点</span><button id="btnClearLaps" class="btn-ghost" type="button">清空节点</button></div>
            <div id="lapList" class="lap-list"></div>
          </div>
        </div>`;
      $('btnSwAction').addEventListener('click', () => { mode = 1; toggleSw(); updateLivePanels(); });
      $('btnSwLap').addEventListener('click', () => { laps.push(currentSwMs()); renderLaps(); });
      $('btnSwReset').addEventListener('click', () => { mode = 1; swRunning = false; swAccum = 0; laps = []; renderLaps(); updateLivePanels(); });
      $('btnClearLaps').addEventListener('click', () => { laps = []; renderLaps(); });
      renderLaps();
      updateLivePanels();
    } else if (activePage === 2) {
      const h = Math.floor(p.duration / 3600), m = Math.floor((p.duration % 3600) / 60), s = p.duration % 60;
      host.innerHTML = `
        <div class="card">
          <div id="cdStatusTag" class="status-tag">设定时长就绪</div>
          <div class="big-readout"><span id="cdMainText" class="big-main">${formatSpan(currentCdMs(), true)}</span></div>
          <div class="stepper-pair tri">
            <div class="stepper-card"><button class="step-btn" data-cd="h" data-d="1">+</button><div id="cdH" class="step-val">${String(h).padStart(2, '0')}</div><button class="step-btn" data-cd="h" data-d="-1">-</button><div class="step-cap">小时</div></div>
            <div class="stepper-card"><button class="step-btn" data-cd="m" data-d="1">+</button><div id="cdM" class="step-val">${String(m).padStart(2, '0')}</div><button class="step-btn" data-cd="m" data-d="-1">-</button><div class="step-cap">分钟</div></div>
            <div class="stepper-card"><button class="step-btn" data-cd="s" data-d="1">+</button><div id="cdS" class="step-val">${String(s).padStart(2, '0')}</div><button class="step-btn" data-cd="s" data-d="-1">-</button><div class="step-cap">秒钟</div></div>
          </div>
          <div class="btn-cluster">${[5, 15, 25, 60].map(min => `<button class="btn-secondary" data-preset="${min}" type="button">${min} 分钟</button>`).join('')}</div>
          <div class="row" style="justify-content:center;gap:14px;margin-top:16px;">
            <span id="defDurTxt" class="row-label" style="color:var(--muted)">控制中心默认倒计时 ${formatDurationBadge(p.defaultDuration)}</span>
            <button id="btnSetDefDur" class="btn-secondary" type="button">设为默认</button>
          </div>
          <div class="btn-cluster" style="margin-top:16px;">
            <button id="btnCdAction" class="btn-primary pill" type="button">开始倒计时</button>
            <button id="btnCdReset" class="btn-secondary pill" type="button">重置</button>
          </div>
        </div>`;

      host.querySelectorAll('[data-cd]').forEach(btn => {
        btn.addEventListener('click', () => {
          if (cdRunning) return;
          let hh = Math.floor(p.duration / 3600), mm = Math.floor((p.duration % 3600) / 60), ss = p.duration % 60;
          const d = Number(btn.dataset.d), k = btn.dataset.cd;
          if (k === 'h') hh = (hh + d + 24) % 24;
          if (k === 'm') mm = (mm + d + 60) % 60;
          if (k === 's') ss = (ss + d + 60) % 60;
          p.duration = Math.max(1, hh * 3600 + mm * 60 + ss);
          cdRemaining = p.duration * 1000;
          savePrefs(); renderPage();
        });
      });
      host.querySelectorAll('[data-preset]').forEach(btn => {
        btn.addEventListener('click', () => {
          if (cdRunning) return;
          p.duration = Number(btn.dataset.preset) * 60;
          cdRemaining = p.duration * 1000;
          savePrefs(); renderPage();
        });
      });
      $('btnSetDefDur').addEventListener('click', () => {
        p.defaultDuration = p.duration; savePrefs();
        $('defDurTxt').textContent = `控制中心默认倒计时 ${formatDurationBadge(p.defaultDuration)}`;
        $('btnSetDefDur').textContent = '已设为默认 ✓';
        setTimeout(() => { if ($('btnSetDefDur')) $('btnSetDefDur').textContent = '设为默认'; }, 1400);
      });
      $('btnCdAction').addEventListener('click', () => {
        mode = 2;
        if (cdRunning) { cdRemaining = currentCdMs(); cdRunning = false; }
        else { if (cdRemaining <= 0) cdRemaining = p.duration * 1000; cdDeadline = performance.now() + cdRemaining; cdRunning = true; }
        updateLivePanels();
      });
      $('btnCdReset').addEventListener('click', () => { mode = 2; cdRunning = false; cdRemaining = p.duration * 1000; updateLivePanels(); });
      updateLivePanels();
    } else if (activePage === 3) {
      host.innerHTML = `
        <div class="card-head" style="margin-bottom:14px;">
          <span class="card-title">${p.alarms.length === 0 ? '尚未设定闹钟' : `已启用 ${p.alarms.filter(a => a.enabled).length} 个 · 共 ${p.alarms.length} 个`}</span>
          <button id="btnAddAlarm" class="btn-primary pill" type="button" style="height:34px;">${ICONS.plus} 添加闹钟</button>
        </div>
        <div id="alarmListBox"></div>`;
      $('btnAddAlarm').addEventListener('click', () => openAlarmDialog(-1));
      const box = $('alarmListBox');
      if (p.alarms.length === 0) {
        box.innerHTML = '<div class="card" style="text-align:center;padding:42px 20px;color:var(--subtle);">暂无闹钟 · 点击右上角「添加闹钟」</div>';
      } else {
        p.alarms.forEach((al, idx) => {
          const row = document.createElement('div');
          row.className = 'alarm-row';
          row.innerHTML = `
            <span class="alarm-time">${String(al.hour).padStart(2, '0')}:${String(al.min).padStart(2, '0')}</span>
            <span class="alarm-tag">${al.daily ? '每天' : '一次'}</span>
            <span class="alarm-msg">${escapeHtml(al.msg || '闹钟提醒')}</span>
            <input type="checkbox" class="switch" ${al.enabled ? 'checked' : ''} />
            <button class="icon-btn" data-edit="${idx}" type="button">${ICONS.edit}</button>
            <button class="icon-btn" data-del="${idx}" type="button">${ICONS.trash}</button>`;
          row.querySelector('.switch').addEventListener('change', e => {
            al.enabled = e.target.checked;
            if (al.enabled) al.nextTs = computeNextAlarmTs(al.hour, al.min);
            savePrefs(); renderPage();
          });
          row.querySelector('[data-edit]').addEventListener('click', () => openAlarmDialog(idx));
          row.querySelector('[data-del]').addEventListener('click', () => { p.alarms.splice(idx, 1); savePrefs(); renderPage(); });
          box.appendChild(row);
        });
      }
    } else if (activePage === 4) {
      host.innerHTML = `
        <div class="grid-2">
          <div class="card">
            <div class="card-head"><span class="card-title">整点报时</span></div>
            <label class="toggle-row"><span>开启整点报时</span><input id="chkHourly" type="checkbox" class="switch"></label>
            <div class="row" style="margin-top:8px;"><span class="row-label">提示卡动效</span><select id="selHrMotion" class="select-input">${MOTIONS.map((n, i) => `<option value="${i}">${n}</option>`).join('')}</select></div>
            <div class="row"><span class="row-label">全屏光影特效</span><select id="selHrEffect" class="select-input">${EFFECTS.map((n, i) => `<option value="${i}">${n}</option>`).join('')}</select></div>
            <button id="btnPrevHr" class="btn-primary pill" type="button" style="margin-top:10px;">${ICONS.play} 预览光影效果</button>
          </div>
          <div class="card">
            <div class="card-head"><span class="card-title">闹钟与倒计时</span></div>
            <div class="row"><span class="row-label">提示卡动效</span><select id="selAlMotion" class="select-input">${MOTIONS.map((n, i) => `<option value="${i}">${n}</option>`).join('')}</select></div>
            <div class="row"><span class="row-label">全屏光影特效</span><select id="selAlEffect" class="select-input">${EFFECTS.map((n, i) => `<option value="${i}">${n}</option>`).join('')}</select></div>
            <button id="btnPrevAl" class="btn-primary pill" type="button" style="margin-top:46px;">${ICONS.play} 预览光影效果</button>
          </div>
        </div>`;
      $('chkHourly').checked = p.hourly;
      $('chkHourly').addEventListener('change', e => { p.hourly = e.target.checked; savePrefs(); });
      $('selHrMotion').value = p.hourMotion; $('selHrMotion').addEventListener('change', e => { p.hourMotion = Number(e.target.value); savePrefs(); });
      $('selHrEffect').value = p.hourEffect; $('selHrEffect').addEventListener('change', e => { p.hourEffect = Number(e.target.value); savePrefs(); });
      $('selAlMotion').value = p.alarmMotion; $('selAlMotion').addEventListener('change', e => { p.alarmMotion = Number(e.target.value); savePrefs(); });
      $('selAlEffect').value = p.alarmEffect; $('selAlEffect').addEventListener('change', e => { p.alarmEffect = Number(e.target.value); savePrefs(); });
      $('btnPrevHr').addEventListener('click', () => triggerNotify('整点报时', `${String(new Date().getHours()).padStart(2, '0')}:00`, true, true));
      $('btnPrevAl').addEventListener('click', () => triggerNotify('闹钟提醒', '此刻宜稍作歇息', false, true));
    } else if (activePage === 5) {
      host.innerHTML = `
        <div class="card">
          <div class="card-head"><span class="card-title">云边小时钟 · PocketClock V1.2</span></div>
          <p style="font-size:13.5px;line-height:1.7;color:var(--muted);margin:0 0 12px;">
            全平台开源轻量时钟与时间管理套件，覆盖 Windows 桌面端、Android 手机/平板端、iOS/iPadOS 端及免签在线 PWA。<br>
            当前端实时使用系统高精度硬件时钟（<code>performance.now()</code> + 系统时钟同步）。
          </p>
          <div class="btn-cluster" style="justify-content:flex-start;">
            <a href="https://github.com/Aurorawsj/PocketClock" target="_blank" rel="noopener" class="btn-primary pill" style="text-decoration:none;">GitHub 开源主页</a>
          </div>
        </div>`;
    }
  }

  function renderLaps() {
    const box = $('lapList');
    if (!box) return;
    if (laps.length === 0) {
      box.innerHTML = '<div style="text-align:center;padding:24px;color:var(--subtle);font-size:12.5px;">暂无时间节点 · 点击「记节点」记录此刻</div>';
      return;
    }
    box.innerHTML = '';
    for (let i = laps.length - 1; i >= 0; i--) {
      const tot = laps[i], delta = i === 0 ? tot : Math.max(0, tot - laps[i - 1]);
      const fmt = ms => `${formatSpan(ms, false)}.${String(Math.floor(ms) % 1000).padStart(3, '0')}`;
      const row = document.createElement('div');
      row.className = 'lap-row';
      row.innerHTML = `<span class="lap-badge">#${String(i + 1).padStart(2, '0')}</span><span style="color:var(--muted)">分段 +${fmt(delta)}</span><span style="font-family:ui-monospace,Consolas,monospace">${fmt(tot)}</span>`;
      box.appendChild(row);
    }
  }

  function updateLivePanels() {
    if ($('swMainText')) {
      const ms = currentSwMs();
      $('swMainText').textContent = formatSpan(ms, false);
      $('swMicroText').textContent = '.' + String(Math.floor((ms % 1000) * 10)).padStart(4, '0');
      $('swStatusTag').textContent = swRunning ? '正在计时' : (ms > 0 ? '已暂停' : '准备就绪');
      $('btnSwAction').textContent = swRunning ? '暂停计时' : (ms > 0 ? '继续计时' : '开始计时');
      $('btnSwLap').disabled = !(swRunning || ms > 0);
    }
    if ($('cdMainText')) {
      const rem = currentCdMs();
      $('cdMainText').textContent = formatSpan(rem, true);
      $('cdStatusTag').textContent = cdRunning ? '倒计时进行中' : (rem <= 0 ? '时间已到' : (rem === p.duration * 1000 ? '设定时长就绪' : '已暂停'));
      $('btnCdAction').textContent = cdRunning ? '暂停' : '开始倒计时';
    }
  }

  // 闹钟编辑弹窗
  function computeNextAlarmTs(hh, mm) {
    const d = new Date(); d.setHours(hh, mm, 0, 0);
    if (d.getTime() <= Date.now()) d.setDate(d.getDate() + 1);
    return d.getTime();
  }
  function openAlarmDialog(idx) {
    editingAlarmIdx = idx;
    const old = idx < 0 ? (() => { const d = new Date(Date.now() + 60000); return { hour: d.getHours(), min: d.getMinutes(), msg: '该休息一下了', daily: false, enabled: true }; })() : p.alarms[idx];
    tempHour = old.hour; tempMin = old.min;
    $('alarmDlgTitle').textContent = idx < 0 ? '添加闹钟' : '编辑闹钟';
    $('alarmHourVal').textContent = String(tempHour).padStart(2, '0');
    $('alarmMinVal').textContent = String(tempMin).padStart(2, '0');
    $('alarmMsgInput').value = old.msg || '';
    $('alarmDailyChk').checked = !!old.daily;
    $('alarmEnabledChk').checked = old.enabled !== false;
    $('btnCancelAlarmX').innerHTML = ICONS.close;
    $('alarmBackdrop').classList.remove('hidden');
  }
  function closeAlarmDialog() { $('alarmBackdrop').classList.add('hidden'); }
  $('btnCancelAlarm').addEventListener('click', closeAlarmDialog);
  $('btnCancelAlarmX').addEventListener('click', closeAlarmDialog);
  $('alarmBackdrop').addEventListener('click', e => { if (e.target === $('alarmBackdrop')) closeAlarmDialog(); });
  document.querySelectorAll('#alarmDialog .step-btn').forEach(btn => {
    btn.addEventListener('click', () => {
      const d = Number(btn.dataset.delta);
      if (btn.dataset.target === 'alarmHour') { tempHour = (tempHour + d + 24) % 24; $('alarmHourVal').textContent = String(tempHour).padStart(2, '0'); }
      else { tempMin = (tempMin + d + 60) % 60; $('alarmMinVal').textContent = String(tempMin).padStart(2, '0'); }
    });
  });
  $('btnSaveAlarm').addEventListener('click', () => {
    const entry = {
      hour: tempHour, min: tempMin,
      msg: $('alarmMsgInput').value.trim() || '该休息一下了',
      daily: $('alarmDailyChk').checked,
      enabled: $('alarmEnabledChk').checked,
      nextTs: computeNextAlarmTs(tempHour, tempMin)
    };
    if (editingAlarmIdx < 0) p.alarms.push(entry); else p.alarms[editingAlarmIdx] = entry;
    savePrefs(); closeAlarmDialog(); renderPage();
  });

  function escapeHtml(s) {
    return String(s).replace(/[&<>"']/g, ch => ({ '&': '&amp;', '<': '&lt;', '>': '&gt;', '"': '&quot;', "'": '&#39;' }[ch]));
  }

  // 注册 Service Worker & 初始化
  if ('serviceWorker' in navigator && location.protocol.startsWith('http')) {
    navigator.serviceWorker.register('./sw.js').catch(() => {});
  }
  applyTheme();
  applyKeepAwake();
  if (window.matchMedia) {
    window.matchMedia('(prefers-color-scheme: light)').addEventListener('change', () => { if (p.interfaceTheme === 0) applyTheme(); });
  }

  setTimeout(() => { $('stageHint').classList.add('visible'); }, 400);
  setTimeout(() => { $('stageHint').classList.remove('visible'); }, 3800);
  requestAnimationFrame(renderDial);
})();
