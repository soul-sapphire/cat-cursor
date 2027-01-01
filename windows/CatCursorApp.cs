using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Net;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Windows.Forms;
using Microsoft.Win32;

namespace CatCursorWin
{
    public enum PointerMode
    {
        SubtleDot = 0,
        Hidden = 1,
        KeepArrow = 2
    }

    internal static class NativeMethods
    {
        public const int WH_MOUSE_LL = 14;
        public const int WM_MOUSEMOVE = 0x0200;
        public const int WM_LBUTTONDOWN = 0x0201;
        public const int WM_LBUTTONUP = 0x0202;
        public const int WM_RBUTTONDOWN = 0x0204;
        public const int WM_RBUTTONUP = 0x0205;
        public const int WM_MBUTTONDOWN = 0x0207;
        public const int WM_MBUTTONUP = 0x0208;
        public const int WM_MOUSEWHEEL = 0x020A;
        public const int WM_XBUTTONDOWN = 0x020B;
        public const int WM_MOUSEHWHEEL = 0x020E;

        public const int WM_HOTKEY = 0x0312;
        public const int WM_QUERYENDSESSION = 0x0011;
        public const int WM_ENDSESSION = 0x0016;

        public const int WS_EX_LAYERED = 0x00080000;
        public const int WS_EX_TRANSPARENT = 0x00000020;
        public const int WS_EX_TOPMOST = 0x00000008;
        public const int WS_EX_TOOLWINDOW = 0x00000080;
        public const int WS_EX_NOACTIVATE = 0x08000000;

        public const int ULW_ALPHA = 0x02;
        public const byte AC_SRC_OVER = 0x00;
        public const byte AC_SRC_ALPHA = 0x01;

        public const uint SPI_SETCURSORS = 0x0057;
        public const uint SPIF_SENDCHANGE = 0x02;

        public const uint OCR_NORMAL = 32512;
        public const uint OCR_IBEAM = 32513;
        public const uint OCR_WAIT = 32514;
        public const uint OCR_CROSS = 32515;
        public const uint OCR_UP = 32516;
        public const uint OCR_NO = 32648;
        public const uint OCR_HAND = 32649;
        public const uint OCR_APPSTARTING = 32650;

        public const uint MOD_ALT = 0x0001;
        public const uint MOD_CONTROL = 0x0002;
        public const uint MOD_NOREPEAT = 0x4000;

        public static readonly IntPtr HWND_TOPMOST = new IntPtr(-1);
        public const uint SWP_NOSIZE = 0x0001;
        public const uint SWP_NOMOVE = 0x0002;
        public const uint SWP_NOACTIVATE = 0x0010;

        public delegate IntPtr LowLevelMouseProc(int nCode, IntPtr wParam, IntPtr lParam);

        [StructLayout(LayoutKind.Sequential)]
        public struct POINT
        {
            public int X;
            public int Y;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct SIZE
        {
            public int cx;
            public int cy;
        }

        [StructLayout(LayoutKind.Sequential, Pack = 1)]
        public struct BLENDFUNCTION
        {
            public byte BlendOp;
            public byte BlendFlags;
            public byte SourceConstantAlpha;
            public byte AlphaFormat;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct MSLLHOOKSTRUCT
        {
            public POINT pt;
            public uint mouseData;
            public uint flags;
            public uint time;
            public IntPtr dwExtraInfo;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct CURSORINFO
        {
            public int cbSize;
            public int flags;
            public IntPtr hCursor;
            public POINT ptScreenPos;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct ICONINFO
        {
            public bool fIcon;
            public int xHotspot;
            public int yHotspot;
            public IntPtr hbmMask;
            public IntPtr hbmColor;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct BITMAPINFOHEADER
        {
            public uint biSize;
            public int biWidth;
            public int biHeight;
            public ushort biPlanes;
            public ushort biBitCount;
            public uint biCompression;
            public uint biSizeImage;
            public int biXPelsPerMeter;
            public int biYPelsPerMeter;
            public uint biClrUsed;
            public uint biClrImportant;
        }

        [DllImport("user32.dll", SetLastError = true)]
        public static extern IntPtr SetWindowsHookEx(int idHook, LowLevelMouseProc lpfn, IntPtr hMod, uint dwThreadId);

        [DllImport("user32.dll", SetLastError = true)]
        public static extern bool UnhookWindowsHookEx(IntPtr hhk);

        [DllImport("user32.dll")]
        public static extern IntPtr CallNextHookEx(IntPtr hhk, int nCode, IntPtr wParam, IntPtr lParam);

        [DllImport("kernel32.dll", CharSet = CharSet.Auto)]
        public static extern IntPtr GetModuleHandle(string lpModuleName);

        [DllImport("user32.dll")]
        public static extern bool GetCursorPos(out POINT lpPoint);

        [DllImport("user32.dll")]
        public static extern bool GetCursorInfo(ref CURSORINFO pci);

        [DllImport("user32.dll")]
        public static extern IntPtr LoadCursor(IntPtr hInstance, int lpCursorName);

        [DllImport("user32.dll", SetLastError = true)]
        public static extern bool SetSystemCursor(IntPtr hcur, uint id);

        [DllImport("user32.dll", SetLastError = true)]
        public static extern IntPtr CopyIcon(IntPtr hIcon);

        [DllImport("user32.dll", SetLastError = true)]
        public static extern bool DestroyIcon(IntPtr hIcon);

        [DllImport("user32.dll", SetLastError = true)]
        public static extern IntPtr CreateCursor(IntPtr hInst, int xHotSpot, int yHotSpot, int nWidth, int nHeight, byte[] pvANDPlane, byte[] pvXORPlane);

        [DllImport("user32.dll", SetLastError = true)]
        public static extern IntPtr CreateIconIndirect(ref ICONINFO piconinfo);

        [DllImport("user32.dll", SetLastError = true)]
        public static extern bool SystemParametersInfo(uint uiAction, uint uiParam, IntPtr pvParam, uint fWinIni);

        [DllImport("user32.dll", ExactSpelling = true, SetLastError = true)]
        public static extern bool UpdateLayeredWindow(IntPtr hwnd, IntPtr hdcDst, ref POINT pptDst, ref SIZE psize, IntPtr hdcSrc, ref POINT pprSrc, int crKey, ref BLENDFUNCTION pblend, int dwFlags);

        [DllImport("user32.dll", ExactSpelling = true, SetLastError = true)]
        public static extern IntPtr GetDC(IntPtr hWnd);

        [DllImport("user32.dll", ExactSpelling = true)]
        public static extern int ReleaseDC(IntPtr hWnd, IntPtr hDC);

        [DllImport("gdi32.dll", ExactSpelling = true, SetLastError = true)]
        public static extern IntPtr CreateCompatibleDC(IntPtr hDC);

        [DllImport("gdi32.dll", ExactSpelling = true, SetLastError = true)]
        public static extern bool DeleteDC(IntPtr hdc);

        [DllImport("gdi32.dll", ExactSpelling = true)]
        public static extern IntPtr SelectObject(IntPtr hDC, IntPtr hObject);

        [DllImport("gdi32.dll", ExactSpelling = true, SetLastError = true)]
        public static extern bool DeleteObject(IntPtr hObject);

        [DllImport("gdi32.dll", SetLastError = true)]
        public static extern IntPtr CreateBitmap(int nWidth, int nHeight, uint cPlanes, uint cBitsPerPel, IntPtr lpvBits);

        [DllImport("gdi32.dll", SetLastError = true)]
        public static extern IntPtr CreateDIBSection(IntPtr hdc, ref BITMAPINFOHEADER pbmi, uint usage, out IntPtr ppvBits, IntPtr hSection, uint offset);

        [DllImport("user32.dll", SetLastError = true)]
        public static extern bool SetWindowPos(IntPtr hWnd, IntPtr hWndInsertAfter, int X, int Y, int cx, int cy, uint uFlags);

        [DllImport("user32.dll", SetLastError = true)]
        public static extern bool RegisterHotKey(IntPtr hWnd, int id, uint fsModifiers, uint vk);

        [DllImport("user32.dll", SetLastError = true)]
        public static extern bool UnregisterHotKey(IntPtr hWnd, int id);

        [DllImport("user32.dll")]
        public static extern bool SetProcessDPIAware();

        [DllImport("user32.dll")]
        public static extern bool SetProcessDpiAwarenessContext(IntPtr dpiContext);

        [DllImport("user32.dll")]
        public static extern uint GetDpiForWindow(IntPtr hwnd);

        [DllImport("winmm.dll")]
        public static extern uint timeBeginPeriod(uint uPeriod);

        [DllImport("winmm.dll")]
        public static extern uint timeEndPeriod(uint uPeriod);

        [StructLayout(LayoutKind.Sequential)]
        public struct RECT
        {
            public int Left, Top, Right, Bottom;
        }

        [DllImport("user32.dll")]
        public static extern IntPtr GetForegroundWindow();

        [DllImport("user32.dll")]
        public static extern uint GetWindowThreadProcessId(IntPtr hWnd, out uint lpdwProcessId);

        [DllImport("user32.dll")]
        public static extern bool GetWindowRect(IntPtr hWnd, out RECT lpRect);

        [DllImport("user32.dll", CharSet = CharSet.Auto)]
        public static extern int GetClassName(IntPtr hWnd, StringBuilder lpClassName, int nMaxCount);

        [DllImport("user32.dll")]
        public static extern int GetWindowLong(IntPtr hWnd, int nIndex);

        [DllImport("user32.dll")]
        public static extern short GetAsyncKeyState(int vKey);

        [DllImport("user32.dll")]
        public static extern int GetSystemMetrics(int nIndex);
    }

    internal static class Win32CursorManager
    {
        private static readonly uint[] ReplacedCursorIds = new[]
        {
            NativeMethods.OCR_NORMAL,
            NativeMethods.OCR_IBEAM,
            NativeMethods.OCR_WAIT,
            NativeMethods.OCR_CROSS,
            NativeMethods.OCR_UP,
            NativeMethods.OCR_NO,
            NativeMethods.OCR_HAND,
            NativeMethods.OCR_APPSTARTING
        };

        private static bool _cursorsReplaced;

        private static IntPtr CreateSubtleDotCursor()
        {
            const int size = 16;
            IntPtr screenDc = NativeMethods.GetDC(IntPtr.Zero);
            IntPtr hbmColor = IntPtr.Zero;
            IntPtr hbmMask = IntPtr.Zero;
            try
            {
                var bmi = new NativeMethods.BITMAPINFOHEADER
                {
                    biSize = (uint)Marshal.SizeOf(typeof(NativeMethods.BITMAPINFOHEADER)),
                    biWidth = size,
                    biHeight = -size,
                    biPlanes = 1,
                    biBitCount = 32,
                    biCompression = 0
                };
                IntPtr bits;
                hbmColor = NativeMethods.CreateDIBSection(screenDc, ref bmi, 0, out bits, IntPtr.Zero, 0);
                if (hbmColor == IntPtr.Zero) return IntPtr.Zero;

                byte[] px = new byte[size * size * 4];
                float c = (size - 1) * 0.5f;
                for (int y = 0; y < size; y++)
                {
                    for (int x = 0; x < size; x++)
                    {
                        float d = (float)Math.Sqrt((x - c) * (x - c) + (y - c) * (y - c));
                        byte r = 0, g = 0, b = 0, a = 0;
                        if (d <= 2.9f)
                        {
                            // Subtle dark center
                            float cov = d <= 2.2f ? 1f : (2.9f - d) / 0.7f;
                            a = (byte)(175 * cov);
                            r = 38; g = 38; b = 42;
                        }
                        else if (d <= 4.3f)
                        {
                            // Crisp soft white rim so dot is readable over both dark and light backgrounds
                            float cov = d <= 3.7f ? 1f : (4.3f - d) / 0.6f;
                            a = (byte)(220 * cov);
                            r = 250; g = 250; b = 250;
                        }
                        int idx = (y * size + x) * 4;
                        px[idx + 0] = (byte)(b * a / 255);
                        px[idx + 1] = (byte)(g * a / 255);
                        px[idx + 2] = (byte)(r * a / 255);
                        px[idx + 3] = a;
                    }
                }
                Marshal.Copy(px, 0, bits, px.Length);

                IntPtr zeroPtr = Marshal.AllocHGlobal(size * 4);
                try
                {
                    Marshal.Copy(new byte[size * 4], 0, zeroPtr, size * 4);
                    hbmMask = NativeMethods.CreateBitmap(size, size, 1, 1, zeroPtr);
                }
                finally
                {
                    Marshal.FreeHGlobal(zeroPtr);
                }
                var ii = new NativeMethods.ICONINFO
                {
                    fIcon = false,
                    xHotspot = 7,
                    yHotspot = 7,
                    hbmMask = hbmMask,
                    hbmColor = hbmColor
                };
                return NativeMethods.CreateIconIndirect(ref ii);
            }
            finally
            {
                if (hbmColor != IntPtr.Zero) NativeMethods.DeleteObject(hbmColor);
                if (hbmMask != IntPtr.Zero) NativeMethods.DeleteObject(hbmMask);
                if (screenDc != IntPtr.Zero) NativeMethods.ReleaseDC(IntPtr.Zero, screenDc);
            }
        }

        private static IntPtr CreateInvisibleCursor()
        {
            byte[] andMask = new byte[128];
            byte[] xorMask = new byte[128];
            for (int i = 0; i < 128; i++) andMask[i] = 0xFF;
            return NativeMethods.CreateCursor(IntPtr.Zero, 0, 0, 32, 32, andMask, xorMask);
        }

        public static void ApplyMode(bool active, PointerMode mode)
        {
            if (!active || mode == PointerMode.KeepArrow)
            {
                RestoreSystemCursors();
                return;
            }

            IntPtr baseCur = mode == PointerMode.Hidden ? CreateInvisibleCursor() : CreateSubtleDotCursor();
            if (baseCur == IntPtr.Zero) return;

            try
            {
                for (int i = 0; i < ReplacedCursorIds.Length; i++)
                {
                    IntPtr copy = NativeMethods.CopyIcon(baseCur);
                    if (copy != IntPtr.Zero)
                    {
                        if (!NativeMethods.SetSystemCursor(copy, ReplacedCursorIds[i]))
                            NativeMethods.DestroyIcon(copy);
                    }
                }
                _cursorsReplaced = true;
            }
            finally
            {
                NativeMethods.DestroyIcon(baseCur);
            }
        }

        public static void RestoreSystemCursors()
        {
            if (!_cursorsReplaced)
            {
                NativeMethods.SystemParametersInfo(NativeMethods.SPI_SETCURSORS, 0, IntPtr.Zero, NativeMethods.SPIF_SENDCHANGE);
                return;
            }
            NativeMethods.SystemParametersInfo(NativeMethods.SPI_SETCURSORS, 0, IntPtr.Zero, NativeMethods.SPIF_SENDCHANGE);
            _cursorsReplaced = false;
        }
    }

    public enum YarnPlayPhase
    {
        None = 0,
        Dragging = 1,
        Chasing = 2,
        Playing = 3
    }

    internal sealed class CatEngineController
    {
        public event Action StateChanged;
        public event Action ClickWakeup;
        public event Action<float, float> YarnNudged;

        public CatSkin Skin { get; private set; }
        public CatAppearance Appearance { get; private set; }
        public float SizeMultiplier { get; private set; }
        public PointerMode PointerMode { get; private set; }
        public float Volume { get; private set; }
        public bool Muted { get; private set; }
        public float EffectiveVolume { get { return Muted ? 0f : Volume; } }
        public TrailStyle TrailStyle { get; private set; }
        public VoicePack VoicePack { get; private set; }
        public int Mood { get; private set; }
        public bool SeasonalAutoDress { get; private set; }
        public bool PurrAsmr { get; private set; }
        public bool PartyMode { get; private set; }
        public int PomodoroMinutes { get; private set; }
        public DateTime PomodoroNextUtc { get; private set; }
        public string BreakBannerText { get; private set; }
        public double BreakBannerUntilSec { get; private set; }
        public CatAppearance EffectiveAppearance { get { return CatAppearance.ResolveEffective(Appearance, SeasonalAutoDress); } }
        public event Action<string> PomodoroBreakTriggered;
        public bool RespectTimeOfDay { get; private set; }
        public bool AutoPauseFullscreen { get; private set; }
        public string ExcludedProcesses { get; private set; }
        public bool ShowBuddy { get; private set; }
        public ToyMode ActiveToy { get; private set; }
        public bool UserPaused { get; private set; }
        public bool AutoPaused { get; private set; }
        public string AutoPausedReason { get; private set; }
        public bool CursorActive { get { return !UserPaused && !AutoPaused; } }
        public bool IsResting { get; private set; }
        public AnimationId ActiveAnim { get; private set; }
        public List<SavedCatProfile> SavedProfiles { get; private set; }

        public bool DesktopTreatActive { get; private set; }
        public float DesktopTreatX { get; private set; }
        public float DesktopTreatY { get; private set; }
        private double _treatSpawnSec;
        private bool _treatEating;
        private double _treatEndSec;

        public bool DesktopToyActive { get; private set; }
        public ToyMode DesktopToyKind { get; private set; }
        public float DesktopToyX { get; private set; }
        public float DesktopToyY { get; private set; }
        public float DesktopToyAngle { get; private set; }
        private double _nextFeatherLeapSec;
        private double _catnipEndSec;

        public float CatX { get; private set; }
        public float CatY { get; private set; }
        public float AngleRad { get; private set; }
        public float PointerX { get; private set; }
        public float PointerY { get; private set; }

        private readonly List<CatRenderer.TrailParticle> _trails = new List<CatRenderer.TrailParticle>();
        private float _lastTrailX;
        private float _lastTrailY;
        private int _trailSeed;

        private readonly Stopwatch _clock = Stopwatch.StartNew();
        private double _lastTickSec;
        private double _animStartSec;
        private double _oneShotEndSec;
        private double _lastMoveSec;
        private float _prevPtrX;
        private float _prevPtrY;
        private float _targetAngleRad;
        private float _dirAccX;
        private float _dirAccY;
        private double _lastDirSampleSec;
        private bool _leftButtonDown;
        private float _dragStartX;
        private float _dragStartY;
        private bool _isDragging;
        private bool _pollPrimed;
        private bool _pollLeftDown;
        private bool _wasPollLeftDown;
        private bool _pollRightDown;
        private bool _pollMidDown;
        private bool _pollX1Down;
        private bool _pollX2Down;
        private float _pollDragStartX;
        private float _pollDragStartY;
        private double _lastHookLeftSec = -10.0;
        private double _lastHookRightSec = -10.0;
        private double _lastHookMidSec = -10.0;
        private double _lastHookSideSec = -10.0;

        // Yarn autonomous chase & 6-style play state
        private YarnPlayPhase _yarnPhase = YarnPlayPhase.None;
        private float _yarnTargetX;
        private float _yarnTargetY;
        private float _yarnReleaseMouseX;
        private float _yarnReleaseMouseY;
        private int _yarnPlayStyle;
        private double _yarnPlayEndSec;
        private double _nextYarnNudgeSec;

        // Stroke-based shake detector (works at any polling rate & gentle/slow vs fast shakes + petting)
        private struct TurnEvent
        {
            public double Time;
            public float Dist;
            public float Speed;
        }

        private readonly List<TurnEvent> _turnEvents = new List<TurnEvent>();
        private float _accDx;
        private float _accDy;
        private float _prevStrokeDx;
        private float _prevStrokeDy;
        private float _prevStrokeLen;
        private bool _hasPrevStroke;
        private double _lastStrokeTime;
        private double _lastShakeFireSec;
        private float _lastHookX;
        private float _lastHookY;
        private bool _hasLastHook;
        private readonly object _inputLock = new object();

        private bool _pendingLeftClick;
        private bool _pendingRightClick;
        private bool _pendingMiddleClick;
        private bool _pendingSideClick;
        public sealed class PartyCompanionState
        {
            public float X;
            public float Y;
            public float AngleRad;
            public AnimationId Anim;
            public double AnimStartSec;
            public float Prog;
            public CatAppearance Appearance;
        }
        private float _desktopToyVx, _desktopToyVy;
        private double _nextScratchSoundSec;
        private double _nextBowlSoundSec;
        private double _lastMoodDecaySec;
        private readonly PartyCompanionState[] _partyCats = new PartyCompanionState[2];
        private bool _pendingScroll;

        private double _lastSleepPurrSec;

        private static string ConfigFilePath
        {
            get
            {
                string dir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "CatCursor");
                return Path.Combine(dir, "config.txt");
            }
        }

        public CatEngineController()
        {
            Appearance = CatAppearance.FromBreed(CatBreed.BombayBlack);
            Skin = CatSkin.Black;
            SizeMultiplier = 1.0f;
            PointerMode = PointerMode.SubtleDot;
            Volume = 0.70f;
            Muted = false;
            TrailStyle = TrailStyle.None;
            VoicePack = VoicePack.Classic;
            Mood = 88;
            SeasonalAutoDress = false;
            PurrAsmr = false;
            PartyMode = false;
            PomodoroMinutes = 0;
            PomodoroNextUtc = DateTime.MinValue;
            _lastMoodDecaySec = 0;
            for (int pi = 0; pi < _partyCats.Length; pi++)
                _partyCats[pi] = new PartyCompanionState { Anim = AnimationId.Sit, AngleRad = AngleRad };
            RespectTimeOfDay = true;
            AutoPauseFullscreen = true;
            ExcludedProcesses = "photoshop,illustrator,figma,blender,afterfx";
            ShowBuddy = false;
            ActiveToy = ToyMode.Yarn;
            SavedProfiles = CatAppearance.CreateStarterProfiles();
            UserPaused = false;
            AutoPaused = false;
            AutoPausedReason = "";
            ActiveAnim = AnimationId.Idle;
            AngleRad = (float)(Math.PI * 0.76);
            _targetAngleRad = AngleRad;

            LoadConfig();
            CatSounds.CurrentVoicePack = VoicePack;

            NativeMethods.POINT pt;
            if (NativeMethods.GetCursorPos(out pt))
            {
                PointerX = pt.X;
                PointerY = pt.Y;
                _prevPtrX = pt.X;
                _prevPtrY = pt.Y;
                CatX = pt.X + 16f;
                CatY = pt.Y - 8f;
                _lastTrailX = CatX;
                _lastTrailY = CatY;
            }
            _lastTickSec = _clock.Elapsed.TotalSeconds;
            _animStartSec = _lastTickSec;
            _lastMoveSec = _lastTickSec;
            _lastStrokeTime = _lastTickSec;
            _lastSleepPurrSec = _lastTickSec;
        }

        private void LoadConfig()
        {
            try
            {
                string p = ConfigFilePath;
                if (!File.Exists(p)) return;
                var loadedProfiles = new List<SavedCatProfile>();
                string[] lines = File.ReadAllLines(p);
                for (int i = 0; i < lines.Length; i++)
                {
                    int eq = lines[i].IndexOf('=');
                    if (eq <= 0) continue;
                    string k = lines[i].Substring(0, eq).Trim();
                    string v = lines[i].Substring(eq + 1).Trim();
                    float fv;
                    int iv;
                    if (k == "size" && float.TryParse(v, System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out fv))
                        SizeMultiplier = Math.Max(0.45f, Math.Min(2.20f, fv));
                    else if (k == "ptr" && int.TryParse(v, out iv) && Enum.IsDefined(typeof(PointerMode), iv))
                        PointerMode = (PointerMode)iv;
                    else if (k == "vol" && float.TryParse(v, System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out fv))
                        Volume = Math.Max(0f, Math.Min(1f, fv));
                    else if (k == "muted")
                        Muted = (v == "1");
                    else if (k == "trail" && int.TryParse(v, out iv) && Enum.IsDefined(typeof(TrailStyle), iv))
                        TrailStyle = (TrailStyle)iv;
                    else if (k == "voice" && int.TryParse(v, out iv) && Enum.IsDefined(typeof(VoicePack), iv))
                        VoicePack = (VoicePack)iv;
                    else if (k == "mood" && int.TryParse(v, out iv))
                        Mood = Math.Max(0, Math.Min(100, iv));
                    else if (k == "seasonal")
                        SeasonalAutoDress = (v == "1" || v == "true");
                    else if (k == "purrasmr")
                        PurrAsmr = (v == "1" || v == "true");
                    else if (k == "partymode")
                        PartyMode = (v == "1" || v == "true");
                    else if (k == "pomodoro" && int.TryParse(v, out iv) && (iv == 0 || iv == 25 || iv == 50))
                        PomodoroMinutes = iv;
                    else if (k == "tod")
                        RespectTimeOfDay = (v == "1");
                    else if (k == "pausefs")
                        AutoPauseFullscreen = (v == "1");
                    else if (k == "excl")
                        ExcludedProcesses = v;
                    else if (k == "buddy")
                        ShowBuddy = (v == "1");
                    else if (k == "appearance")
                        Appearance = CatAppearance.Deserialize(v);
                    else if (k == "profile")
                    {
                        int bar = v.IndexOf('|');
                        if (bar > 0) loadedProfiles.Add(new SavedCatProfile(v.Substring(0, bar), v.Substring(bar + 1)));
                    }
                }
                if (loadedProfiles.Count > 0) SavedProfiles = loadedProfiles;
                Skin = Appearance.Breed == CatBreed.OrangeTabby ? CatSkin.Orange : CatSkin.Black;
            }
            catch { }
        }

        public void SaveConfig()
        {
            try
            {
                string p = ConfigFilePath;
                string dir = Path.GetDirectoryName(p);
                if (!Directory.Exists(dir)) Directory.CreateDirectory(dir);
                var sb = new StringBuilder();
                sb.AppendLine("size=" + SizeMultiplier.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture));
                sb.AppendLine("ptr=" + ((int)PointerMode));
                sb.AppendLine("vol=" + Volume.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture));
                sb.AppendLine("muted=" + (Muted ? "1" : "0"));
                sb.AppendLine("trail=" + ((int)TrailStyle));
                sb.AppendLine("voice=" + ((int)VoicePack));
                sb.AppendLine("mood=" + Mood);
                sb.AppendLine("seasonal=" + (SeasonalAutoDress ? "1" : "0"));
                sb.AppendLine("purrasmr=" + (PurrAsmr ? "1" : "0"));
                sb.AppendLine("partymode=" + (PartyMode ? "1" : "0"));
                sb.AppendLine("pomodoro=" + PomodoroMinutes);
                sb.AppendLine("tod=" + (RespectTimeOfDay ? "1" : "0"));
                sb.AppendLine("pausefs=" + (AutoPauseFullscreen ? "1" : "0"));
                sb.AppendLine("excl=" + (ExcludedProcesses ?? ""));
                sb.AppendLine("buddy=" + (ShowBuddy ? "1" : "0"));
                sb.AppendLine("appearance=" + Appearance.Serialize());
                for (int i = 0; i < SavedProfiles.Count; i++)
                    sb.AppendLine("profile=" + SavedProfiles[i].Name.Replace("|", "").Replace("\r", "").Replace("\n", "") + "|" + SavedProfiles[i].ShareCode);
                File.WriteAllText(p, sb.ToString());
            }
            catch { }
        }

        public void SetSkin(CatSkin skin)
        {
            SetBreed(skin == CatSkin.Black ? CatBreed.BombayBlack : CatBreed.OrangeTabby);
        }

        public void SetBreed(CatBreed breed)
        {
            Appearance = CatAppearance.FromBreed(breed);
            Skin = breed == CatBreed.OrangeTabby ? CatSkin.Orange : CatSkin.Black;
            SaveConfig();
            RaiseChanged();
        }

        public void CycleBreed()
        {
            int next = (((int)Appearance.Breed) + 1) % 12;
            SetBreed((CatBreed)next);
        }

        public void UpdateAppearance(Action<CatAppearance> mutator)
        {
            if (mutator == null) return;
            mutator(Appearance);
            Skin = Appearance.Breed == CatBreed.OrangeTabby ? CatSkin.Orange : CatSkin.Black;
            SaveConfig();
            RaiseChanged();
        }

        public void SetSizeMultiplier(float mul)
        {
            SizeMultiplier = Math.Max(0.45f, Math.Min(2.20f, mul));
            SaveConfig();
            RaiseChanged();
        }

        public void SetPointerMode(PointerMode mode)
        {
            PointerMode = mode;
            Win32CursorManager.ApplyMode(CursorActive, PointerMode);
            SaveConfig();
            RaiseChanged();
        }

        public void SetVolume(float vol)
        {
            Volume = Math.Max(0f, Math.Min(1f, vol));
            if (Volume <= 0.01f) Muted = true;
            else Muted = false;
            SaveConfig();
            RaiseChanged();
        }

        public void SetMuted(bool muted)
        {
            Muted = muted;
            if (!muted && Volume <= 0.05f) Volume = 0.70f;
            SaveConfig();
            RaiseChanged();
        }

        public void ToggleMuted()
        {
            SetMuted(!Muted);
        }

        public void SetTrailStyle(TrailStyle trail)
        {
            TrailStyle = trail;
            lock (_inputLock) { _trails.Clear(); }
            SaveConfig();
            RaiseChanged();
        }

        public void SetVoicePack(VoicePack pack)
        {
            VoicePack = pack;
            CatSounds.CurrentVoicePack = pack;
            if (pack == VoicePack.Silent) Muted = true;
            else if (Muted) { Muted = false; if (Volume <= 0.05f) Volume = 0.70f; }
            SaveConfig();
            RaiseChanged();
        }

        public void SetRespectTimeOfDay(bool on)
        {
            RespectTimeOfDay = on;
            SaveConfig();
            RaiseChanged();
        }

        public void SetAutoPauseFullscreen(bool on)
        {
            AutoPauseFullscreen = on;
            SaveConfig();
            RaiseChanged();
        }

        public void SetExcludedProcesses(string list)
        {
            ExcludedProcesses = (list ?? "").Trim();
            SaveConfig();
            RaiseChanged();
        }

        public void SetShowBuddy(bool show)
        {
            ShowBuddy = show;
            SaveConfig();
            RaiseChanged();
        }

        public void SetActiveToy(ToyMode toy)
        {
            ActiveToy = toy;
            RaiseChanged();
        }

        public void SetSeasonalAutoDress(bool on)
        {
            SeasonalAutoDress = on;
            SaveConfig();
            RaiseChanged();
        }

        public void SetPurrAsmr(bool on)
        {
            PurrAsmr = on;
            SaveConfig();
            RaiseChanged();
        }

        public void SetPartyMode(bool on)
        {
            PartyMode = on;
            if (on) RefreshPartyCompanions(true);
            SaveConfig();
            RaiseChanged();
        }

        public void SetPomodoroMinutes(int minutes)
        {
            PomodoroMinutes = (minutes == 25 || minutes == 50) ? minutes : 0;
            PomodoroNextUtc = PomodoroMinutes > 0 ? DateTime.UtcNow.AddMinutes(PomodoroMinutes) : DateTime.MinValue;
            SaveConfig();
            RaiseChanged();
        }

        public void AdjustMood(int delta)
        {
            Mood = Math.Max(0, Math.Min(100, Mood + delta));
        }

        public bool IsBreakBannerActive
        {
            get { return _clock.Elapsed.TotalSeconds < BreakBannerUntilSec && !string.IsNullOrEmpty(BreakBannerText); }
        }

        public void TriggerPomodoroBreak(string message = null)
        {
            BreakBannerText = string.IsNullOrEmpty(message) ? "Stretch & sip water! Time for a quick break." : message;
            BreakBannerUntilSec = _clock.Elapsed.TotalSeconds + 9.0;
            if (PomodoroMinutes > 0)
                PomodoroNextUtc = DateTime.UtcNow.AddMinutes(PomodoroMinutes);
            CatSounds.PlayTrill(EffectiveVolume);
            CatSounds.PlayMeow(EffectiveVolume, 1.06f);
            TriggerOneShot(AnimationId.BreakWave, 3.2);
            var ev = PomodoroBreakTriggered;
            if (ev != null) ev(BreakBannerText);
            RaiseChanged();
        }

        private CatAppearance ResolveCompanionAppearance(int idx)
        {
            int found = 0;
            for (int i = 0; i < SavedProfiles.Count; i++)
            {
                CatAppearance app;
                TrailStyle tr;
                VoicePack vp;
                if (CatAppearance.TryDecodeShareCode(SavedProfiles[i].ShareCode, out app, out tr, out vp))
                {
                    if (found == idx) return CatAppearance.ResolveEffective(app, SeasonalAutoDress);
                    found++;
                }
            }
            CatBreed fb = (idx == 0) ? CatBreed.Calico : CatBreed.Siamese;
            if (fb == Appearance.Breed) fb = (idx == 0) ? CatBreed.OrangeTabby : CatBreed.RussianBlue;
            return CatAppearance.ResolveEffective(CatAppearance.FromBreed(fb), SeasonalAutoDress);
        }

        private void RefreshPartyCompanions(bool resetPositions)
        {
            double now = _clock.Elapsed.TotalSeconds;
            for (int i = 0; i < _partyCats.Length; i++)
            {
                if (_partyCats[i] == null) _partyCats[i] = new PartyCompanionState();
                _partyCats[i].Appearance = ResolveCompanionAppearance(i);
                if (resetPositions)
                {
                    _partyCats[i].X = CatX + (i == 0 ? -56f : 56f);
                    _partyCats[i].Y = CatY + 28f;
                    _partyCats[i].AngleRad = AngleRad;
                    _partyCats[i].Anim = AnimationId.Sit;
                    _partyCats[i].AnimStartSec = now;
                }
            }
        }

        public PartyCompanionState[] SnapshotPartyCompanions()
        {
            if (!PartyMode) return new PartyCompanionState[0];
            lock (_inputLock)
            {
                RefreshPartyCompanions(false);
                var list = new PartyCompanionState[_partyCats.Length];
                for (int i = 0; i < _partyCats.Length; i++)
                {
                    PartyCompanionState src = _partyCats[i];
                    list[i] = new PartyCompanionState
                    {
                        X = src.X,
                        Y = src.Y,
                        AngleRad = src.AngleRad,
                        Anim = src.Anim,
                        AnimStartSec = src.AnimStartSec,
                        Appearance = src.Appearance ?? ResolveCompanionAppearance(i)
                    };
                }
                return list;
            }
        }

        public void UpdateToyChaseTarget(float screenX, float screenY)
        {
            lock (_inputLock)
            {
                if (_yarnPhase == YarnPlayPhase.Chasing || _yarnPhase == YarnPlayPhase.Dragging)
                {
                    _yarnTargetX = screenX;
                    _yarnTargetY = screenY;
                }
                else if (DesktopToyActive)
                {
                    DesktopToyX = screenX;
                    DesktopToyY = screenY;
                }
            }
        }

        public void SetDesktopToyVelocity(float vx, float vy)
        {
            lock (_inputLock)
            {
                _desktopToyVx = vx;
                _desktopToyVy = vy;
            }
        }

        public bool ApplyShareCode(string code)
        {
            CatAppearance app;
            TrailStyle tr;
            VoicePack vp;
            if (!CatAppearance.TryDecodeShareCode(code, out app, out tr, out vp)) return false;
            Appearance = app;
            TrailStyle = tr;
            VoicePack = vp;
            CatSounds.CurrentVoicePack = vp;
            Skin = Appearance.Breed == CatBreed.OrangeTabby ? CatSkin.Orange : CatSkin.Black;
            SaveConfig();
            RaiseChanged();
            return true;
        }

        public void SaveProfile(string name)
        {
            string clean = string.IsNullOrEmpty(name) ? ("Custom " + (SavedProfiles.Count + 1)) : name.Trim();
            string code = Appearance.EncodeShareCode(TrailStyle, VoicePack);
            for (int i = 0; i < SavedProfiles.Count; i++)
            {
                if (SavedProfiles[i].Name.Equals(clean, StringComparison.OrdinalIgnoreCase))
                {
                    SavedProfiles[i].ShareCode = code;
                    SaveConfig();
                    RaiseChanged();
                    return;
                }
            }
            SavedProfiles.Add(new SavedCatProfile(clean, code));
            SaveConfig();
            RaiseChanged();
        }

        public void LoadProfile(int idx)
        {
            if (idx < 0 || idx >= SavedProfiles.Count) return;
            ApplyShareCode(SavedProfiles[idx].ShareCode);
            CatSounds.PlayTrill(EffectiveVolume);
        }

        public void DeleteProfile(int idx)
        {
            if (idx < 0 || idx >= SavedProfiles.Count) return;
            SavedProfiles.RemoveAt(idx);
            SaveConfig();
            RaiseChanged();
        }

        public void SetCursorActive(bool active)
        {
            UserPaused = !active;
            Win32CursorManager.ApplyMode(CursorActive, PointerMode);
            RaiseChanged();
        }

        public void CheckForegroundPause()
        {
            bool nextAuto = false;
            string nextReason = "";
            try
            {
                IntPtr fg = NativeMethods.GetForegroundWindow();
                if (fg != IntPtr.Zero)
                {
                    var cls = new StringBuilder(128);
                    NativeMethods.GetClassName(fg, cls, cls.Capacity);
                    string clsName = cls.ToString();
                    bool isShellDesktop = clsName == "Shell_TrayWnd" || clsName == "Progman" || clsName == "WorkerW" || clsName == "NotifyIconOverflowWindow" || clsName == "Windows.UI.Core.CoreWindow";

                    uint pid;
                    NativeMethods.GetWindowThreadProcessId(fg, out pid);
                    int selfPid = Process.GetCurrentProcess().Id;

                    if (pid != 0 && (int)pid != selfPid && !isShellDesktop)
                    {
                        string procName = "";
                        try { procName = Process.GetProcessById((int)pid).ProcessName.ToLowerInvariant(); } catch { }

                        if (!string.IsNullOrEmpty(procName) && !string.IsNullOrEmpty(ExcludedProcesses))
                        {
                            string[] tokens = ExcludedProcesses.Split(new[] { ',', ';', ' ' }, StringSplitOptions.RemoveEmptyEntries);
                            for (int i = 0; i < tokens.Length; i++)
                            {
                                string tok = tokens[i].Trim().ToLowerInvariant().Replace(".exe", "");
                                if (tok.Length >= 2 && procName.Contains(tok))
                                {
                                    nextAuto = true;
                                    nextReason = procName;
                                    break;
                                }
                            }
                        }

                        if (!nextAuto && AutoPauseFullscreen && procName != "explorer")
                        {
                            NativeMethods.RECT r;
                            if (NativeMethods.GetWindowRect(fg, out r))
                            {
                                int rw = r.Right - r.Left;
                                int rh = r.Bottom - r.Top;
                                var scr = Screen.FromHandle(fg);
                                int style = NativeMethods.GetWindowLong(fg, -16);
                                bool hasCaption = (style & 0x00C00000) != 0;
                                if (!hasCaption && rw >= scr.Bounds.Width - 2 && rh >= scr.Bounds.Height - 2 && r.Left <= scr.Bounds.Left + 2 && r.Top <= scr.Bounds.Top + 2)
                                {
                                    nextAuto = true;
                                    nextReason = string.IsNullOrEmpty(procName) ? "Fullscreen" : (procName + " (fullscreen)");
                                }
                            }
                        }
                    }
                }
            }
            catch { }

            if (nextAuto != AutoPaused || (nextAuto && nextReason != AutoPausedReason))
            {
                AutoPaused = nextAuto;
                AutoPausedReason = nextReason;
                Win32CursorManager.ApplyMode(CursorActive, PointerMode);
                RaiseChanged();
            }
        }

        public void DropDesktopTreat(float? screenX = null, float? screenY = null)
        {
            double now = _clock.Elapsed.TotalSeconds;
            lock (_inputLock)
            {
                DesktopToyActive = false;
                _yarnPhase = YarnPlayPhase.None;
                DesktopTreatX = screenX.HasValue ? screenX.Value : (PointerX + (float)Math.Cos(AngleRad) * 90f);
                DesktopTreatY = screenY.HasValue ? screenY.Value : (PointerY + 25f);
                DesktopTreatActive = true;
                _treatEating = false;
                _treatSpawnSec = now;
                IsResting = false;
                _oneShotEndSec = 0;
            }
            CatSounds.PlayTrill(EffectiveVolume);
            RaiseChanged();
        }

        public void TriggerCatnip()
        {
            double now = _clock.Elapsed.TotalSeconds;
            _catnipEndSec = now + 4.2;
            AdjustMood(12);
            CatSounds.PlayTrill(EffectiveVolume);
            TriggerOneShot(AnimationId.Zoomies, 4.2);
        }

        public void ActivateDesktopToy(ToyMode toy, float? screenX = null, float? screenY = null)
        {
            double now = _clock.Elapsed.TotalSeconds;
            lock (_inputLock)
            {
                DesktopTreatActive = false;
                _yarnPhase = YarnPlayPhase.None;
                DesktopToyKind = toy;
                ActiveToy = toy;
                bool sideProp = (toy == ToyMode.ScratchPost || toy == ToyMode.FoodBowl);
                bool airProp = (toy == ToyMode.Butterfly || toy == ToyMode.PaperPlane);
                DesktopToyX = screenX.HasValue ? screenX.Value : (sideProp ? PointerX + (float)Math.Cos(AngleRad) * 96f : (airProp ? PointerX + 115f : PointerX));
                DesktopToyY = screenY.HasValue ? screenY.Value : (sideProp ? PointerY + 14f : (airProp ? PointerY - 46f : PointerY));
                _desktopToyVx = (toy == ToyMode.PaperPlane) ? -145f : (toy == ToyMode.Butterfly ? 64f : 0f);
                _desktopToyVy = (toy == ToyMode.PaperPlane) ? 42f : (toy == ToyMode.Butterfly ? -32f : 0f);
                DesktopToyActive = (toy != ToyMode.Yarn);
                _nextFeatherLeapSec = now + 0.4;
                IsResting = false;
                _oneShotEndSec = 0;
            }
            CatSounds.PlayPop(EffectiveVolume);
            RaiseChanged();
        }

        public void ClearDesktopToy()
        {
            lock (_inputLock)
            {
                DesktopToyActive = false;
                DesktopTreatActive = false;
                if (_yarnPhase != YarnPlayPhase.None) _yarnPhase = YarnPlayPhase.None;
            }
            RaiseChanged();
        }

        public List<CatRenderer.TrailParticle> SnapshotTrails()
        {
            lock (_inputLock)
            {
                return new List<CatRenderer.TrailParticle>(_trails);
            }
        }

        public void SetYarnDragging(bool dragging, float screenX, float screenY)
        {
            lock (_inputLock)
            {
                _yarnTargetX = screenX;
                _yarnTargetY = screenY;
                _pendingLeftClick = false;
                if (dragging)
                {
                    _yarnPhase = YarnPlayPhase.Dragging;
                    _oneShotEndSec = 0;
                    IsResting = false;
                    ActiveAnim = AnimationId.Sit;
                    _animStartSec = _clock.Elapsed.TotalSeconds;
                }
                else if (_yarnPhase == YarnPlayPhase.Dragging)
                {
                    _yarnPhase = YarnPlayPhase.None;
                }
            }
        }

        public void ReleaseYarnAt(float screenX, float screenY)
        {
            double now = _clock.Elapsed.TotalSeconds;
            lock (_inputLock)
            {
                _yarnTargetX = screenX;
                _yarnTargetY = screenY;
                _yarnReleaseMouseX = PointerX;
                _yarnReleaseMouseY = PointerY;
                _yarnPhase = YarnPlayPhase.Chasing;
                _pendingLeftClick = false;
                _oneShotEndSec = 0;
                IsResting = false;
                ActiveAnim = AnimationId.Run;
                _animStartSec = now;
            }
        }

        public void TriggerMeow()
        {
            CatSounds.PlayMeow(EffectiveVolume, 1.0f);
            TriggerOneShot(AnimationId.Meow, 1.45);
        }

        public void TriggerOneShot(AnimationId id, double? durationSec = null)
        {
            double now = _clock.Elapsed.TotalSeconds;
            double dur = durationSec.HasValue ? durationSec.Value : CatRig.GetDurationSeconds(id);
            lock (_inputLock)
            {
                _pendingLeftClick = false;
                _pendingRightClick = false;
                _pendingMiddleClick = false;
            }
            ActiveAnim = id;
            _animStartSec = now;
            _oneShotEndSec = now + dur;
            IsResting = false;
            RaiseChanged();
        }

        public void TriggerRest()
        {
            double now = _clock.Elapsed.TotalSeconds;
            lock (_inputLock)
            {
                _yarnPhase = YarnPlayPhase.None;
                _pendingLeftClick = false;
            }
            IsResting = true;
            ActiveAnim = AnimationId.Sleep;
            _animStartSec = now;
            _oneShotEndSec = double.MaxValue;
            RaiseChanged();
        }

        public void TriggerMoveReset()
        {
            lock (_inputLock)
            {
                _yarnPhase = YarnPlayPhase.None;
                _pendingLeftClick = false;
            }
            IsResting = false;
            _oneShotEndSec = 0;
            ActiveAnim = AnimationId.Walk;
            RaiseChanged();
        }

        public void OnHookMouseEvent(int msg, int x, int y)
        {
            double now = _clock.Elapsed.TotalSeconds;
            bool wakeNow = false;
            lock (_inputLock)
            {
                PointerX = x;
                PointerY = y;

                if (msg == NativeMethods.WM_MOUSEMOVE)
                {
                    if (_leftButtonDown && !_isDragging)
                    {
                        float distFromDown = (float)Math.Sqrt((x - _dragStartX) * (x - _dragStartX) + (y - _dragStartY) * (y - _dragStartY));
                        if (distFromDown > 14f) _isDragging = true;
                    }
                    if (_hasLastHook)
                    {
                        float dx = x - _lastHookX;
                        float dy = y - _lastHookY;
                        if (Math.Abs(dx) > 0.25f || Math.Abs(dy) > 0.25f)
                        {
                            _lastMoveSec = now;

                            if (_yarnPhase == YarnPlayPhase.None)
                            {
                                if (now - _lastStrokeTime > 0.45 && Math.Sqrt(_accDx * _accDx + _accDy * _accDy) < 10f)
                                {
                                    _accDx = 0f;
                                    _accDy = 0f;
                                    _hasPrevStroke = false;
                                }

                                _accDx += dx;
                                _accDy += dy;
                                float accLen = (float)Math.Sqrt(_accDx * _accDx + _accDy * _accDy);
                                if (accLen >= 16f)
                                {
                                    double dtStroke = Math.Max(0.014, now - _lastStrokeTime);
                                    float strokeSpeed = accLen / (float)dtStroke;
                                    if (_hasPrevStroke)
                                    {
                                        float dot = (_accDx * _prevStrokeDx + _accDy * _prevStrokeDy) / (accLen * _prevStrokeLen);
                                        if (dot < -0.30f)
                                        {
                                            _turnEvents.Add(new TurnEvent { Time = now, Dist = accLen, Speed = strokeSpeed });
                                        }
                                    }
                                    _prevStrokeDx = _accDx;
                                    _prevStrokeDy = _accDy;
                                    _prevStrokeLen = accLen;
                                    _hasPrevStroke = true;
                                    _lastStrokeTime = now;
                                    _accDx = 0f;
                                    _accDy = 0f;
                                }
                            }
                        }
                    }
                    _lastHookX = x;
                    _lastHookY = y;
                    _hasLastHook = true;
                }
                else if (msg == NativeMethods.WM_LBUTTONDOWN)
                {
                    _leftButtonDown = true;
                    _isDragging = false;
                    _dragStartX = x;
                    _dragStartY = y;
                    _lastMoveSec = now;
                    _lastHookLeftSec = now;
                    _pendingLeftClick = true;
                    wakeNow = true;
                }
                else if (msg == NativeMethods.WM_LBUTTONUP)
                {
                    _leftButtonDown = false;
                    _isDragging = false;
                }
                else if (msg == NativeMethods.WM_RBUTTONDOWN)
                {
                    _lastMoveSec = now;
                    _lastHookRightSec = now;
                    _pendingRightClick = true;
                    wakeNow = true;
                }
                else if (msg == NativeMethods.WM_MBUTTONDOWN)
                {
                    _lastMoveSec = now;
                    _lastHookMidSec = now;
                    _pendingMiddleClick = true;
                    wakeNow = true;
                }
                else if (msg == NativeMethods.WM_XBUTTONDOWN)
                {
                    _lastMoveSec = now;
                    _lastHookSideSec = now;
                    _pendingSideClick = true;
                    wakeNow = true;
                }
                else if (msg == NativeMethods.WM_MOUSEWHEEL || msg == NativeMethods.WM_MOUSEHWHEEL)
                {
                    _lastMoveSec = now;
                    _pendingScroll = true;
                }
            }
            if (wakeNow)
            {
                var cw = ClickWakeup;
                if (cw != null) cw();
            }
        }

        private bool IsSystemCursorBusy()
        {
            try
            {
                var ci = new NativeMethods.CURSORINFO { cbSize = Marshal.SizeOf(typeof(NativeMethods.CURSORINFO)) };
                if (!NativeMethods.GetCursorInfo(ref ci)) return false;
                IntPtr waitH = NativeMethods.LoadCursor(IntPtr.Zero, (int)NativeMethods.OCR_WAIT);
                IntPtr appStartH = NativeMethods.LoadCursor(IntPtr.Zero, (int)NativeMethods.OCR_APPSTARTING);
                return ci.hCursor == waitH || ci.hCursor == appStartH;
            }
            catch { return false; }
        }

        private bool PollButtonEdge(int vk, ref bool wasDown, double now, double lastHookSec, bool skipIfHookRecent)
        {
            short raw = NativeMethods.GetAsyncKeyState(vk);
            bool isDown = (raw & 0x8000) != 0;
            bool latchPressed = (raw & 0x0001) != 0;
            bool fired = false;
            if (_pollPrimed)
            {
                bool hookRecent = skipIfHookRecent && (now - lastHookSec) < 0.16;
                if (isDown && !wasDown)
                {
                    if (!hookRecent) fired = true;
                }
                else if (!isDown && latchPressed && !wasDown && !hookRecent)
                {
                    fired = true;
                }
            }
            wasDown = isDown;
            return fired;
        }

        public CatPose StepFrame(float dpiScale, out float outCatX, out float outCatY, out float outAngle)
        {
            double now = _clock.Elapsed.TotalSeconds;
            float dt = (float)Math.Max(0.001, Math.Min(0.05, now - _lastTickSec));
            _lastTickSec = now;

            bool swapped = NativeMethods.GetSystemMetrics(23) != 0;
            int primaryVk = swapped ? 0x02 : 0x01;
            int secondaryVk = swapped ? 0x01 : 0x02;
            NativeMethods.POINT sysPt;
            if (NativeMethods.GetCursorPos(out sysPt))
            {
                lock (_inputLock)
                {
                    if (Math.Abs(sysPt.X - PointerX) > 2 || Math.Abs(sysPt.Y - PointerY) > 2)
                    {
                        PointerX = sysPt.X;
                        PointerY = sysPt.Y;
                        _lastMoveSec = now;
                    }

                    bool leftEdge = PollButtonEdge(primaryVk, ref _pollLeftDown, now, _lastHookLeftSec, true);
                    if (_pollLeftDown)
                    {
                        if (leftEdge)
                        {
                            _pollDragStartX = sysPt.X;
                            _pollDragStartY = sysPt.Y;
                            if (!_leftButtonDown)
                            {
                                _leftButtonDown = true;
                                _dragStartX = sysPt.X;
                                _dragStartY = sysPt.Y;
                                _isDragging = false;
                                _pendingLeftClick = true;
                                _lastMoveSec = now;
                            }
                        }
                        if (!_isDragging)
                        {
                            float pDx = sysPt.X - _pollDragStartX;
                            float pDy = sysPt.Y - _pollDragStartY;
                            float hDx = sysPt.X - _dragStartX;
                            float hDy = sysPt.Y - _dragStartY;
                            if ((pDx * pDx + pDy * pDy) > 196f || (hDx * hDx + hDy * hDy) > 196f)
                            {
                                _isDragging = true;
                                _lastMoveSec = now;
                            }
                        }
                    }
                    else
                    {
                        if (leftEdge && !_leftButtonDown)
                        {
                            _pendingLeftClick = true;
                            _lastMoveSec = now;
                        }
                        if (_wasPollLeftDown)
                        {
                            _leftButtonDown = false;
                            _isDragging = false;
                        }
                    }
                    _wasPollLeftDown = _pollLeftDown;

                    if (PollButtonEdge(secondaryVk, ref _pollRightDown, now, _lastHookRightSec, true))
                    {
                        _pendingRightClick = true;
                        _lastMoveSec = now;
                    }
                    if (PollButtonEdge(0x04, ref _pollMidDown, now, _lastHookMidSec, true))
                    {
                        _pendingMiddleClick = true;
                        _lastMoveSec = now;
                    }
                    bool x1Edge = PollButtonEdge(0x05, ref _pollX1Down, now, _lastHookSideSec, true);
                    bool x2Edge = PollButtonEdge(0x06, ref _pollX2Down, now, _lastHookSideSec, true);
                    if (x1Edge || x2Edge)
                    {
                        _pendingSideClick = true;
                        _lastMoveSec = now;
                    }
                    _pollPrimed = true;
                }
            }

            bool doLeft, doRight, doMiddle, doSide, doScroll, dragging;
            bool doGentle = false, doHard = false;
            float px, py;
            double lastMove;
            YarnPlayPhase yPhase;
            float yTx, yTy, yRelX, yRelY;

            lock (_inputLock)
            {
                px = PointerX;
                py = PointerY;
                lastMove = _lastMoveSec;
                dragging = _isDragging;
                doLeft = _pendingLeftClick; _pendingLeftClick = false;
                doRight = _pendingRightClick; _pendingRightClick = false;
                doMiddle = _pendingMiddleClick; _pendingMiddleClick = false;
                doSide = _pendingSideClick; _pendingSideClick = false;
                doScroll = _pendingScroll; _pendingScroll = false;

                // Evaluate stroke-based shake tiers & gentle back-and-forth petting
                while (_turnEvents.Count > 0 && now - _turnEvents[0].Time > 1.35)
                    _turnEvents.RemoveAt(0);

                if (_yarnPhase == YarnPlayPhase.None && !dragging && !IsResting && now > _oneShotEndSec + 0.15 && now > _lastShakeFireSec + 0.55)
                {
                    int fastTurns = 0;
                    float fastDist = 0f;
                    float fastSpeedSum = 0f;
                    float allDist = 0f;
                    for (int i = 0; i < _turnEvents.Count; i++)
                    {
                        allDist += _turnEvents[i].Dist;
                        if (now - _turnEvents[i].Time <= 0.72)
                        {
                            fastTurns++;
                            fastDist += _turnEvents[i].Dist;
                            fastSpeedSum += _turnEvents[i].Speed;
                        }
                    }
                    float avgFastSpd = fastTurns > 0 ? fastSpeedSum / fastTurns : 0f;
                    if (fastTurns >= 4 && (avgFastSpd >= 900f || fastDist >= 560f))
                    {
                        doHard = true;
                        _turnEvents.Clear();
                        _lastShakeFireSec = now;
                    }
                    else if (_turnEvents.Count >= 3 && allDist >= 36f)
                    {
                        TurnEvent lastT = _turnEvents[_turnEvents.Count - 1];
                        bool mightBecomeHard = lastT.Speed > 950f && (now - lastT.Time) < 0.22;
                        if (!mightBecomeHard)
                        {
                            doGentle = true;
                            _turnEvents.Clear();
                            _lastShakeFireSec = now;
                        }
                    }
                }

                yPhase = _yarnPhase;
                yTx = _yarnTargetX;
                yTy = _yarnTargetY;
                yRelX = _yarnReleaseMouseX;
                yRelY = _yarnReleaseMouseY;
            }

            // Age existing cursor trails
            lock (_inputLock)
            {
                for (int i = _trails.Count - 1; i >= 0; i--)
                {
                    var tp = _trails[i];
                    tp.Age += dt;
                    if (tp.Age >= tp.Life) _trails.RemoveAt(i);
                    else _trails[i] = tp;
                }
            }

            // Cancel autonomous yarn play if user clicks, drags, or moves mouse noticeably away after release
            if (yPhase == YarnPlayPhase.Chasing || yPhase == YarnPlayPhase.Playing)
            {
                float moveAway = (float)Math.Sqrt((px - yRelX) * (px - yRelX) + (py - yRelY) * (py - yRelY));
                if (dragging || doLeft || doRight || doMiddle || moveAway > 125f * dpiScale)
                {
                    lock (_inputLock) { _yarnPhase = YarnPlayPhase.None; yPhase = YarnPlayPhase.None; }
                }
            }

            if (IsResting && (now - lastMove < 0.08 || doLeft || doRight || doMiddle || doSide || doScroll))
            {
                IsResting = false;
                bool morningWake = RespectTimeOfDay && DateTime.Now.Hour >= 6 && DateTime.Now.Hour < 11;
                if (morningWake) CatSounds.PlayTrill(EffectiveVolume);
                TriggerOneShot(morningWake ? AnimationId.Stretch : AnimationId.WakeUp, 1.0);
            }

            if (DesktopTreatActive && (doRight || doMiddle))
            {
                DesktopTreatActive = false;
            }

            if (DesktopTreatActive)
            {
                float toTx = DesktopTreatX - CatX;
                float toTy = DesktopTreatY - CatY;
                float tDist = (float)Math.Sqrt(toTx * toTx + toTy * toTy);
                if (tDist > 6f)
                {
                    float tAng = (float)Math.Atan2(toTy, toTx);
                    float diff = tAng - AngleRad;
                    while (diff > Math.PI) diff -= (float)(Math.PI * 2.0);
                    while (diff < -Math.PI) diff += (float)(Math.PI * 2.0);
                    AngleRad += diff * Math.Min(1f, dt * 16f);
                }
                _targetAngleRad = AngleRad;
                float goalX = DesktopTreatX - (float)Math.Cos(AngleRad) * 20f * SizeMultiplier * dpiScale;
                float goalY = DesktopTreatY - (float)Math.Sin(AngleRad) * 12f * SizeMultiplier * dpiScale;
                float gx = goalX - CatX, gy = goalY - CatY;
                float gd = (float)Math.Sqrt(gx * gx + gy * gy);
                if (!_treatEating)
                {
                    if (gd > 10f && now - _treatSpawnSec < 3.5)
                    {
                        CatX += gx * Math.Min(1f, dt * 9f);
                        CatY += gy * Math.Min(1f, dt * 9f);
                        if (ActiveAnim != AnimationId.Run) { ActiveAnim = AnimationId.Run; _animStartSec = now; }
                    }
                    else
                    {
                        _treatEating = true;
                        _treatEndSec = now + 1.9;
                        ActiveAnim = AnimationId.TreatNibble;
                        _animStartSec = now;
                        _oneShotEndSec = _treatEndSec;
                        CatSounds.PlayNibble(EffectiveVolume);
                    }
                }
                else if (now >= _treatEndSec)
                {
                    DesktopTreatActive = false;
                    AdjustMood(8);
                    CatSounds.PlayPurr(EffectiveVolume * 0.8f);
                }
            }
            else if (doHard)
            {
                CatSounds.PlayMeow(EffectiveVolume, 1.18f);
                TriggerOneShot(AnimationId.SpinFall, CatRig.GetDurationSeconds(AnimationId.SpinFall));
            }
            else if (doGentle)
            {
                CatSounds.PlayPurr(EffectiveVolume);
                TriggerOneShot(AnimationId.PurrTurn, CatRig.GetDurationSeconds(AnimationId.PurrTurn));
            }
            else if (yPhase == YarnPlayPhase.Dragging)
            {
                // Stay still while user drags yarn across the app, watching the yarn eagerly
                ActiveAnim = AnimationId.Sit;
                float toYx = yTx - CatX;
                float toYy = yTy - CatY;
                if (toYx * toYx + toYy * toYy > 16f)
                {
                    float targetAng = (float)Math.Atan2(toYy, toYx);
                    float diff = targetAng - AngleRad;
                    while (diff > Math.PI) diff -= (float)(Math.PI * 2.0);
                    while (diff < -Math.PI) diff += (float)(Math.PI * 2.0);
                    AngleRad += diff * Math.Min(1f, dt * 12f);
                }
                _targetAngleRad = AngleRad;
                _dirAccX = 0f;
                _dirAccY = 0f;
            }
            else if (yPhase == YarnPlayPhase.Chasing)
            {
                float toYx = yTx - CatX;
                float toYy = yTy - CatY;
                float yDist = (float)Math.Sqrt(toYx * toYx + toYy * toYy);
                if (yDist > 4f)
                {
                    float targetAng = (float)Math.Atan2(toYy, toYx);
                    float diff = targetAng - AngleRad;
                    while (diff > Math.PI) diff -= (float)(Math.PI * 2.0);
                    while (diff < -Math.PI) diff += (float)(Math.PI * 2.0);
                    AngleRad += diff * Math.Min(1f, dt * 16f);
                }
                _targetAngleRad = AngleRad;
                _dirAccX = 0f;
                _dirAccY = 0f;

                float stopDist = 20f * SizeMultiplier * dpiScale;
                float targetX = yTx - (float)Math.Cos(AngleRad) * stopDist;
                float targetY = yTy - (float)Math.Sin(AngleRad) * (stopDist * 0.62f);
                float cdx = targetX - CatX;
                float cdy = targetY - CatY;
                float cDist = (float)Math.Sqrt(cdx * cdx + cdy * cdy);
                if (cDist > 10f)
                {
                    float step = Math.Min(1f, dt * 8.5f);
                    CatX += cdx * step;
                    CatY += cdy * step;
                    ActiveAnim = AnimationId.Run;
                }
                else
                {
                    // Reached yarn -> cycle through all 6 expressive play animations!
                    AnimationId playAnim;
                    int stylePicked;
                    lock (_inputLock)
                    {
                        _yarnPhase = YarnPlayPhase.Playing;
                        _yarnPlayStyle = (_yarnPlayStyle + 1) % 6;
                        stylePicked = _yarnPlayStyle;
                        AnimationId[] allPlay = new[]
                        {
                            AnimationId.YarnPounce, AnimationId.YarnBat, AnimationId.Roll,
                            AnimationId.BunnyKick, AnimationId.Zoomies, AnimationId.BiscuitKnead
                        };
                        double[] durs = new[] { 2.2, 1.85, 1.75, 2.0, 2.0, 2.3 };
                        playAnim = allPlay[stylePicked];
                        double dur = durs[stylePicked];
                        ActiveAnim = playAnim;
                        _animStartSec = now;
                        _yarnPlayEndSec = now + dur;
                        _nextYarnNudgeSec = now + 0.35;
                        _oneShotEndSec = _yarnPlayEndSec;
                    }
                    if (stylePicked == 0 || stylePicked == 4) CatSounds.PlayTrill(EffectiveVolume);
                    else if (stylePicked == 1) CatSounds.PlayPop(EffectiveVolume);
                    else CatSounds.PlayPurr(EffectiveVolume);
                    AdjustMood(6);
                }
            }
            else if (yPhase == YarnPlayPhase.Playing)
            {
                if (now >= _yarnPlayEndSec)
                {
                    lock (_inputLock) { _yarnPhase = YarnPlayPhase.None; }
                }
                else if (now >= _nextYarnNudgeSec)
                {
                    _nextYarnNudgeSec = now + 0.36;
                    float nudgeX = (float)Math.Cos(AngleRad) * (4f + (_yarnPlayStyle == 2 || _yarnPlayStyle == 4 ? 3.5f : 1.5f));
                    float nudgeY = (float)Math.Sin(AngleRad) * 3f;
                    var yn = YarnNudged;
                    if (yn != null) yn(nudgeX, nudgeY);
                    if (_yarnPlayStyle == 1 || _yarnPlayStyle == 3) CatSounds.PlayPop(EffectiveVolume * 0.75f);
                }
            }
            else
            {
                // Normal mouse cursor tracking (+ desktop Laser / Feather / Box / Butterfly / Plane / Post / Bowl): pointer stays IN FRONT of the cat
                if (doMiddle)
                {
                    CatSounds.PlayTrill(EffectiveVolume);
                    TriggerOneShot(AnimationId.BothPaws, CatRig.GetDurationSeconds(AnimationId.BothPaws));
                }
                else if (doSide)
                {
                    CatSounds.PlayTrill(EffectiveVolume);
                    TriggerOneShot(AnimationId.EarTwitch, CatRig.GetDurationSeconds(AnimationId.EarTwitch));
                }
                else if (doRight)
                {
                    CatSounds.PlayPop(EffectiveVolume);
                    TriggerOneShot(AnimationId.RightPaw, CatRig.GetDurationSeconds(AnimationId.RightPaw));
                }
                else if (doLeft && !dragging)
                {
                    CatSounds.PlayPop(EffectiveVolume);
                    TriggerOneShot(AnimationId.LeftPaw, CatRig.GetDurationSeconds(AnimationId.LeftPaw));
                }
                else if (doScroll)
                {
                    if (ActiveAnim != AnimationId.EarTwitch && ActiveAnim != AnimationId.Roll)
                    {
                        _animStartSec = now;
                        CatSounds.PlayPop(EffectiveVolume * 0.7f);
                    }
                    ActiveAnim = AnimationId.EarTwitch;
                    _oneShotEndSec = now + 0.55;
                }

                float trackX = px;
                float trackY = py;
                bool nearStationaryToy = false;
                AnimationId stationaryToyAnim = AnimationId.Idle;
                if (!dragging && DesktopToyActive)
                {
                    if (DesktopToyKind == ToyMode.Laser)
                    {
                        DesktopToyX = px + (float)Math.Cos(now * 4.2) * 38f * dpiScale;
                        DesktopToyY = py + (float)Math.Sin(now * 3.1) * 28f * dpiScale;
                        trackX = DesktopToyX;
                        trackY = DesktopToyY;
                    }
                    else if (DesktopToyKind == ToyMode.Feather)
                    {
                        DesktopToyX = px;
                        DesktopToyY = py - 24f * dpiScale;
                        DesktopToyAngle = (float)(now * 5.0);
                        trackX = px;
                        trackY = py;
                        if (now >= _nextFeatherLeapSec && now > _oneShotEndSec)
                        {
                            _nextFeatherLeapSec = now + 1.55;
                            CatSounds.PlayTrill(EffectiveVolume);
                            TriggerOneShot(AnimationId.FeatherLeap, CatRig.GetDurationSeconds(AnimationId.FeatherLeap));
                        }
                    }
                    else if (DesktopToyKind == ToyMode.CardboardBox)
                    {
                        float dBox = (float)Math.Sqrt((px - DesktopToyX) * (px - DesktopToyX) + (py - DesktopToyY) * (py - DesktopToyY));
                        if (dBox < 65f * dpiScale)
                        {
                            trackX = DesktopToyX;
                            trackY = DesktopToyY;
                        }
                    }
                    else if (DesktopToyKind == ToyMode.Butterfly)
                    {
                        var wa = Screen.FromPoint(new Point((int)DesktopToyX, (int)DesktopToyY)).WorkingArea;
                        DesktopToyX += (_desktopToyVx + (float)Math.Cos(now * 3.4) * 48f) * dt;
                        DesktopToyY += (_desktopToyVy + (float)Math.Sin(now * 5.2) * 36f) * dt;
                        if (DesktopToyX < wa.Left + 48) { DesktopToyX = wa.Left + 48; _desktopToyVx = Math.Abs(_desktopToyVx); }
                        else if (DesktopToyX > wa.Right - 48) { DesktopToyX = wa.Right - 48; _desktopToyVx = -Math.Abs(_desktopToyVx); }
                        if (DesktopToyY < wa.Top + 48) { DesktopToyY = wa.Top + 48; _desktopToyVy = Math.Abs(_desktopToyVy); }
                        else if (DesktopToyY > wa.Bottom - 64) { DesktopToyY = wa.Bottom - 64; _desktopToyVy = -Math.Abs(_desktopToyVy); }
                        DesktopToyAngle = (float)(now * 9.5);
                        trackX = DesktopToyX;
                        trackY = DesktopToyY;
                        float dB = (float)Math.Sqrt((CatX - DesktopToyX) * (CatX - DesktopToyX) + (CatY - DesktopToyY) * (CatY - DesktopToyY));
                        if (dB < 34f * dpiScale && now > _oneShotEndSec)
                        {
                            _desktopToyVx = -_desktopToyVx;
                            _desktopToyVy = (float)(Math.Sin(now * 7.0) * 85.0);
                            AdjustMood(3);
                            CatSounds.PlayTrill(EffectiveVolume);
                            TriggerOneShot(AnimationId.BothPaws, 0.55);
                        }
                    }
                    else if (DesktopToyKind == ToyMode.PaperPlane)
                    {
                        var wa = Screen.FromPoint(new Point((int)DesktopToyX, (int)DesktopToyY)).WorkingArea;
                        DesktopToyX += _desktopToyVx * dt;
                        DesktopToyY += (_desktopToyVy + (float)Math.Sin(now * 4.2) * 30f) * dt;
                        if (DesktopToyX < wa.Left + 48) { DesktopToyX = wa.Left + 48; _desktopToyVx = Math.Abs(_desktopToyVx); }
                        else if (DesktopToyX > wa.Right - 48) { DesktopToyX = wa.Right - 48; _desktopToyVx = -Math.Abs(_desktopToyVx); }
                        if (DesktopToyY < wa.Top + 48) { DesktopToyY = wa.Top + 48; _desktopToyVy = Math.Abs(_desktopToyVy); }
                        else if (DesktopToyY > wa.Bottom - 64) { DesktopToyY = wa.Bottom - 64; _desktopToyVy = -Math.Abs(_desktopToyVy); }
                        DesktopToyAngle = (float)Math.Atan2(_desktopToyVy, _desktopToyVx);
                        trackX = DesktopToyX;
                        trackY = DesktopToyY;
                        float dP = (float)Math.Sqrt((CatX - DesktopToyX) * (CatX - DesktopToyX) + (CatY - DesktopToyY) * (CatY - DesktopToyY));
                        if (dP < 36f * dpiScale && now > _oneShotEndSec)
                        {
                            _desktopToyVx = -_desktopToyVx * 0.96f;
                            _desktopToyVy = (CatY < wa.Top + wa.Height * 0.5f) ? 62f : -62f;
                            AdjustMood(3);
                            CatSounds.PlayPop(EffectiveVolume);
                            TriggerOneShot(AnimationId.BothPaws, 0.5);
                        }
                    }
                    else if (DesktopToyKind == ToyMode.ScratchPost || DesktopToyKind == ToyMode.FoodBowl)
                    {
                        float dProp = (float)Math.Sqrt((px - DesktopToyX) * (px - DesktopToyX) + (py - DesktopToyY) * (py - DesktopToyY));
                        if (dProp < 120f * dpiScale || (now - lastMove) > 0.75)
                        {
                            trackX = DesktopToyX;
                            trackY = DesktopToyY;
                            float dCatProp = (float)Math.Sqrt((CatX - DesktopToyX) * (CatX - DesktopToyX) + (CatY - DesktopToyY) * (CatY - DesktopToyY));
                            if (dCatProp < 44f * dpiScale)
                            {
                                nearStationaryToy = true;
                                stationaryToyAnim = (DesktopToyKind == ToyMode.ScratchPost) ? AnimationId.ScratchPost : AnimationId.TreatNibble;
                                if (DesktopToyKind == ToyMode.ScratchPost && now > _nextScratchSoundSec)
                                {
                                    _nextScratchSoundSec = now + 0.95;
                                    AdjustMood(2);
                                    CatSounds.PlayPop(EffectiveVolume * 0.55f);
                                }
                                else if (DesktopToyKind == ToyMode.FoodBowl && now > _nextBowlSoundSec)
                                {
                                    _nextBowlSoundSec = now + 1.45;
                                    AdjustMood(4);
                                    CatSounds.PlayPurr(EffectiveVolume * 0.48f);
                                }
                            }
                        }
                    }
                }

                float moveDx = trackX - _prevPtrX;
                float moveDy = trackY - _prevPtrY;
                float ptrMoveDist = (float)Math.Sqrt(moveDx * moveDx + moveDy * moveDy);
                _prevPtrX = trackX;
                _prevPtrY = trackY;

                float toPtrX = trackX - CatX;
                float toPtrY = trackY - CatY;
                float toPtrDist = (float)Math.Sqrt(toPtrX * toPtrX + toPtrY * toPtrY);

                // Track the user's true last mouse movement vector (supports up/down without sideways drift)
                if (now - _lastDirSampleSec > 0.18)
                {
                    _dirAccX = 0f;
                    _dirAccY = 0f;
                }

                if (ptrMoveDist > 0.5f)
                {
                    _lastDirSampleSec = now;
                    float curLen = (float)Math.Sqrt(_dirAccX * _dirAccX + _dirAccY * _dirAccY);
                    if (curLen > 0.5f && (_dirAccX * moveDx + _dirAccY * moveDy) < 0f)
                    {
                        _dirAccX *= 0.25f;
                        _dirAccY *= 0.25f;
                    }
                    _dirAccX = _dirAccX * 0.72f + moveDx;
                    _dirAccY = _dirAccY * 0.72f + moveDy;
                    float accLen = (float)Math.Sqrt(_dirAccX * _dirAccX + _dirAccY * _dirAccY);
                    if (accLen >= 3.5f * dpiScale)
                    {
                        _targetAngleRad = (float)Math.Atan2(_dirAccY, _dirAccX);
                    }
                }
                else if (toPtrDist > 90f * dpiScale)
                {
                    _targetAngleRad = (float)Math.Atan2(toPtrY, toPtrX);
                }

                float angDiff = _targetAngleRad - AngleRad;
                while (angDiff > Math.PI) angDiff -= (float)(Math.PI * 2.0);
                while (angDiff < -Math.PI) angDiff += (float)(Math.PI * 2.0);
                if (Math.Abs(angDiff) > 0.002f)
                    AngleRad += angDiff * Math.Min(1f, dt * 16f);
                else
                    AngleRad = _targetAngleRad;

                bool insideBox = !dragging && DesktopToyActive && DesktopToyKind == ToyMode.CardboardBox &&
                    Math.Abs(CatX - DesktopToyX) < 38f * dpiScale && Math.Abs(CatY - DesktopToyY) < 34f * dpiScale;
                float baseLead = (!dragging && DesktopToyActive && DesktopToyKind == ToyMode.CardboardBox &&
                    Math.Sqrt((px - DesktopToyX) * (px - DesktopToyX) + (py - DesktopToyY) * (py - DesktopToyY)) < 65f * dpiScale)
                    ? 0f
                    : (dragging
                        ? 22f * SizeMultiplier * dpiScale
                        : (PointerMode == PointerMode.Hidden ? 13f : 19f) * SizeMultiplier * dpiScale);
                float targetX = trackX - (float)Math.Cos(AngleRad) * baseLead;
                float targetY = trackY - (float)Math.Sin(AngleRad) * (baseLead * 0.62f);

                float dx = targetX - CatX;
                float dy = targetY - CatY;
                float dist = (float)Math.Sqrt(dx * dx + dy * dy);

                if (dist > 650f)
                {
                    CatX = targetX;
                    CatY = targetY;
                    dist = 0f;
                }
                else
                {
                    float followRate = dragging ? 22f : (dist > 90f ? 15f : 19f);
                    float step = Math.Min(1f, dt * followRate);
                    CatX += dx * step;
                    CatY += dy * step;
                }

                if (dragging)
                {
                    if (ActiveAnim != AnimationId.Stretch) _animStartSec = now;
                    ActiveAnim = AnimationId.Stretch;
                    _oneShotEndSec = now + 0.12;
                }
                else if (now < _catnipEndSec)
                {
                    if (ActiveAnim != AnimationId.Zoomies) _animStartSec = now;
                    ActiveAnim = AnimationId.Zoomies;
                }
                else if (!IsResting && now > _oneShotEndSec)
                {
                    double idleSec = now - lastMove;
                    int hr = DateTime.Now.Hour;
                    bool isNight = RespectTimeOfDay && (hr >= 20 || hr < 6);
                    double sleepThreshold = isNight ? 4.8 : 8.0;
                    double lieThreshold = isNight ? 3.8 : 6.8;
                    AnimationId nextAnim = ActiveAnim;

                    if (insideBox)
                        nextAnim = AnimationId.BoxPeek;
                    else if (nearStationaryToy)
                        nextAnim = stationaryToyAnim;
                    else if (dist > 52f * SizeMultiplier * dpiScale)
                        nextAnim = AnimationId.Run;
                    else if (dist > 4.2f)
                        nextAnim = AnimationId.Walk;
                    else if (IsSystemCursorBusy())
                        nextAnim = AnimationId.Loading;
                    else if (idleSec > sleepThreshold)
                        nextAnim = AnimationId.Sleep;
                    else if (idleSec > lieThreshold)
                        nextAnim = AnimationId.LieDown;
                    else if (idleSec > 2.2)
                        nextAnim = AnimationId.Sit;
                    else
                        nextAnim = AnimationId.Idle;

                    if (nextAnim != ActiveAnim)
                    {
                        ActiveAnim = nextAnim;
                        _animStartSec = now;
                        if (nextAnim == AnimationId.Sleep)
                        {
                            _lastSleepPurrSec = now;
                            if (PurrAsmr) CatSounds.PlayAsmrPurr(EffectiveVolume);
                            else CatSounds.PlayPurr(EffectiveVolume * (isNight ? 0.50f : 0.65f));
                        }
                    }
                    else if (ActiveAnim == AnimationId.Sleep && now - _lastSleepPurrSec > (PurrAsmr ? 2.3 : 11.5))
                    {
                        _lastSleepPurrSec = now;
                        if (PurrAsmr) CatSounds.PlayAsmrPurr(EffectiveVolume);
                        else CatSounds.PlayPurr(EffectiveVolume * 0.55f);
                    }
                }
            }

            if (doGentle) AdjustMood(6);
            if (_lastMoodDecaySec <= 0) _lastMoodDecaySec = now;
            if (now - _lastMoodDecaySec > 45.0)
            {
                _lastMoodDecaySec = now;
                if (Mood > 60) Mood--;
            }

            if (PomodoroMinutes > 0)
            {
                if (PomodoroNextUtc == DateTime.MinValue)
                    PomodoroNextUtc = DateTime.UtcNow.AddMinutes(PomodoroMinutes);
                else if (DateTime.UtcNow >= PomodoroNextUtc)
                    TriggerPomodoroBreak();
            }

            if (PartyMode)
            {
                RefreshPartyCompanions(false);
                float formationDist = 48f * SizeMultiplier * dpiScale;
                for (int pi = 0; pi < _partyCats.Length; pi++)
                {
                    PartyCompanionState pc = _partyCats[pi];
                    float slotAng = AngleRad + (pi == 0 ? 2.45f : -2.45f);
                    float goalX = CatX + (float)Math.Cos(slotAng) * formationDist * (pi == 0 ? 1f : 1.18f);
                    float goalY = CatY + (float)Math.Sin(slotAng) * formationDist * 0.68f + (pi == 0 ? 10f : 14f);
                    float pdx = goalX - pc.X;
                    float pdy = goalY - pc.Y;
                    float pdist = (float)Math.Sqrt(pdx * pdx + pdy * pdy);
                    if (pdist > 540f)
                    {
                        pc.X = goalX;
                        pc.Y = goalY;
                        pdist = 0f;
                    }
                    else
                    {
                        float rate = (pi == 0 ? 10.5f : 8.2f);
                        float pstep = Math.Min(1f, dt * rate);
                        pc.X += pdx * pstep;
                        pc.Y += pdy * pstep;
                    }
                    float wantAng = (pdist > 14f) ? (float)Math.Atan2(pdy, pdx) : AngleRad;
                    float pad = wantAng - pc.AngleRad;
                    while (pad > Math.PI) pad -= (float)(Math.PI * 2.0);
                    while (pad < -Math.PI) pad += (float)(Math.PI * 2.0);
                    pc.AngleRad += pad * Math.Min(1f, dt * 11f);

                    AnimationId pAnim;
                    if (IsBreakBannerActive) pAnim = AnimationId.BreakWave;
                    else if (now < _catnipEndSec) pAnim = AnimationId.Zoomies;
                    else if (ActiveAnim == AnimationId.Sleep) pAnim = AnimationId.Sleep;
                    else if (pdist > 44f * SizeMultiplier * dpiScale) pAnim = AnimationId.Run;
                    else if (pdist > 6f) pAnim = AnimationId.Walk;
                    else pAnim = ((pi == 1 && ActiveAnim == AnimationId.Sit) ? AnimationId.EarTwitch : AnimationId.Sit);
                    if (pAnim != pc.Anim)
                    {
                        pc.Anim = pAnim;
                        pc.AnimStartSec = now;
                    }
                    var pMeta = CatRig.GetMeta(pc.Anim);
                    double pEl = now - pc.AnimStartSec;
                    pc.Prog = pMeta.Loop
                        ? (float)((pEl / pMeta.DurationSeconds) % 1.0)
                        : (float)Math.Min(0.999, pEl / pMeta.DurationSeconds);
                }
            }

            // Spawn cursor trails behind moving cat (or Sparkles during Catnip!)
            TrailStyle emitTrail = now < _catnipEndSec && TrailStyle == TrailStyle.None ? TrailStyle.Sparkles : TrailStyle;
            if (emitTrail != TrailStyle.None)
            {
                float tdx = CatX - _lastTrailX, tdy = CatY - _lastTrailY;
                float tdist = (float)Math.Sqrt(tdx * tdx + tdy * tdy);
                float spacing = (emitTrail == TrailStyle.PawPrints ? 26f : 18f) * dpiScale;
                if (tdist >= spacing || (now < _catnipEndSec && _trails.Count < 16))
                {
                    _lastTrailX = CatX;
                    _lastTrailY = CatY;
                    lock (_inputLock)
                    {
                        if (_trails.Count >= 40) _trails.RemoveAt(0);
                        _trails.Add(new CatRenderer.TrailParticle
                        {
                            X = CatX - (float)Math.Cos(AngleRad) * 14f * SizeMultiplier * dpiScale,
                            Y = CatY + 4f * dpiScale,
                            Age = 0f,
                            Life = emitTrail == TrailStyle.PawPrints ? 1.15f : 0.78f,
                            Scale = 7.5f * SizeMultiplier * dpiScale,
                            Angle = AngleRad * (float)(180.0 / Math.PI) + 90f,
                            Seed = _trailSeed++
                        });
                    }
                }
            }

            var meta = CatRig.GetMeta(ActiveAnim);
            double elapsed = now - _animStartSec;
            float prog = meta.Loop
                ? (float)((elapsed / meta.DurationSeconds) % 1.0)
                : (float)Math.Min(0.999, elapsed / meta.DurationSeconds);

            outCatX = CatX;
            outCatY = CatY;
            outAngle = AngleRad;
            return CatRig.Evaluate(ActiveAnim, prog);
        }

        private void RaiseChanged()
        {
            var h = StateChanged;
            if (h != null) h();
        }
    }

    internal sealed class CatOverlayForm : Form
    {
        private readonly CatEngineController _ctrl;
        private readonly System.Windows.Forms.Timer _timer;
        private Bitmap _canvasBmp;
        private int _canvasW;
        private int _canvasH;
        private int _topmostTick;

        public CatOverlayForm(CatEngineController ctrl)
        {
            _ctrl = ctrl;
            FormBorderStyle = FormBorderStyle.None;
            ShowInTaskbar = false;
            TopMost = true;
            StartPosition = FormStartPosition.Manual;
            Size = new Size(240, 240);
            Location = new Point(-2000, -2000);

            _timer = new System.Windows.Forms.Timer { Interval = 14 };
            _timer.Tick += OnTick;
            _timer.Start();
            _ctrl.ClickWakeup += OnClickWakeup;
        }

        private void OnClickWakeup()
        {
            if (!IsHandleCreated || IsDisposed) return;
            try { BeginInvoke((Action)RenderFrame); } catch { }
        }

        protected override bool ShowWithoutActivation
        {
            get { return true; }
        }

        protected override CreateParams CreateParams
        {
            get
            {
                CreateParams cp = base.CreateParams;
                cp.ExStyle |= NativeMethods.WS_EX_LAYERED
                            | NativeMethods.WS_EX_TRANSPARENT
                            | NativeMethods.WS_EX_TOPMOST
                            | NativeMethods.WS_EX_TOOLWINDOW
                            | NativeMethods.WS_EX_NOACTIVATE;
                return cp;
            }
        }

        private float GetDpiScale()
        {
            try
            {
                if (IsHandleCreated)
                {
                    uint dpi = NativeMethods.GetDpiForWindow(Handle);
                    if (dpi >= 96) return dpi / 96f;
                }
            }
            catch { }
            return 1f;
        }

        private void EnsureCanvas(int w, int h)
        {
            if (_canvasBmp != null && _canvasW == w && _canvasH == h) return;
            if (_canvasBmp != null) _canvasBmp.Dispose();
            _canvasW = w;
            _canvasH = h;
            _canvasBmp = new Bitmap(w, h, PixelFormat.Format32bppPArgb);
        }

        private void OnTick(object sender, EventArgs e)
        {
            RenderFrame();
        }

        private void RenderFrame()
        {
            if (!IsHandleCreated || IsDisposed) return;

            if (!_ctrl.CursorActive)
            {
                if (Visible) Hide();
                return;
            }
            if (!Visible)
            {
                Show();
                NativeMethods.SetWindowPos(Handle, NativeMethods.HWND_TOPMOST, 0, 0, 0, 0,
                    NativeMethods.SWP_NOMOVE | NativeMethods.SWP_NOSIZE | NativeMethods.SWP_NOACTIVATE);
            }

            float dpi = GetDpiScale();
            float catX, catY, angle;
            CatPose pose = _ctrl.StepFrame(dpi, out catX, out catY, out angle);

            float scale = 23f * _ctrl.SizeMultiplier * dpi;
            var trails = _ctrl.SnapshotTrails();
            var party = _ctrl.SnapshotPartyCompanions();
            bool showBanner = _ctrl.IsBreakBannerActive;
            bool hasExtras = trails.Count > 0 || _ctrl.DesktopTreatActive || _ctrl.DesktopToyActive || party.Length > 0 || showBanner;
            int w, h, screenLeft, screenTop;
            if (!hasExtras)
            {
                w = Math.Max(200, (int)Math.Ceiling(scale * 9.2f));
                h = Math.Max(200, (int)Math.Ceiling(scale * 9.2f));
                screenLeft = (int)Math.Round(catX - w * 0.5f);
                screenTop = (int)Math.Round(catY - h * 0.62f);
            }
            else
            {
                float pad = scale * 4.8f;
                float minX = catX - pad, maxX = catX + pad;
                float minY = catY - pad, maxY = catY + pad;
                for (int i = 0; i < trails.Count; i++)
                {
                    float trPad = 28f * dpi;
                    minX = Math.Min(minX, trails[i].X - trPad);
                    maxX = Math.Max(maxX, trails[i].X + trPad);
                    minY = Math.Min(minY, trails[i].Y - trPad);
                    maxY = Math.Max(maxY, trails[i].Y + trPad);
                }
                for (int i = 0; i < party.Length; i++)
                {
                    float pPad = scale * 4.2f;
                    minX = Math.Min(minX, party[i].X - pPad);
                    maxX = Math.Max(maxX, party[i].X + pPad);
                    minY = Math.Min(minY, party[i].Y - pPad);
                    maxY = Math.Max(maxY, party[i].Y + pPad);
                }
                if (_ctrl.DesktopTreatActive)
                {
                    minX = Math.Min(minX, _ctrl.DesktopTreatX - 48f * dpi);
                    maxX = Math.Max(maxX, _ctrl.DesktopTreatX + 48f * dpi);
                    minY = Math.Min(minY, _ctrl.DesktopTreatY - 48f * dpi);
                    maxY = Math.Max(maxY, _ctrl.DesktopTreatY + 48f * dpi);
                }
                if (_ctrl.DesktopToyActive)
                {
                    minX = Math.Min(minX, _ctrl.DesktopToyX - 75f * dpi);
                    maxX = Math.Max(maxX, _ctrl.DesktopToyX + 75f * dpi);
                    minY = Math.Min(minY, _ctrl.DesktopToyY - 75f * dpi);
                    maxY = Math.Max(maxY, _ctrl.DesktopToyY + 75f * dpi);
                }
                if (showBanner)
                {
                    minX = Math.Min(minX, catX - 140f * dpi);
                    maxX = Math.Max(maxX, catX + 140f * dpi);
                    minY = Math.Min(minY, catY - scale * 5.6f);
                }
                minX = Math.Max(catX - 580f, minX);
                maxX = Math.Min(catX + 580f, maxX);
                minY = Math.Max(catY - 580f, minY);
                maxY = Math.Min(catY + 580f, maxY);
                screenLeft = (int)Math.Floor(minX);
                screenTop = (int)Math.Floor(minY);
                w = Math.Max(200, (int)Math.Ceiling(maxX - minX));
                h = Math.Max(200, (int)Math.Ceiling(maxY - minY));
            }
            EnsureCanvas(w, h);

            CatAppearance effApp = _ctrl.EffectiveAppearance;
            using (Graphics g = Graphics.FromImage(_canvasBmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.Clear(Color.Transparent);

                if (trails.Count > 0)
                {
                    var localTrails = new List<CatRenderer.TrailParticle>(trails.Count);
                    for (int i = 0; i < trails.Count; i++)
                    {
                        var tp = trails[i];
                        tp.X -= screenLeft;
                        tp.Y -= screenTop;
                        localTrails.Add(tp);
                    }
                    TrailStyle drawStyle = _ctrl.TrailStyle == TrailStyle.None ? TrailStyle.Sparkles : _ctrl.TrailStyle;
                    CatRenderer.DrawTrailParticles(g, drawStyle, localTrails, effApp.PatchColor);
                }

                if (_ctrl.DesktopToyActive && _ctrl.DesktopToyKind == ToyMode.CardboardBox)
                    CatRenderer.DrawCardboardBox(g, _ctrl.DesktopToyX - screenLeft, _ctrl.DesktopToyY - screenTop, dpi, true);

                // Depth-sort main cat + optional Multi-Cat Party companions by Y
                int totalCats = 1 + party.Length;
                int[] order = new int[totalCats];
                float[] ys = new float[totalCats];
                order[0] = -1;
                ys[0] = catY;
                for (int i = 0; i < party.Length; i++)
                {
                    order[i + 1] = i;
                    ys[i + 1] = party[i].Y;
                }
                for (int a = 0; a < totalCats; a++)
                {
                    for (int b = a + 1; b < totalCats; b++)
                    {
                        if (ys[b] < ys[a])
                        {
                            float tySort = ys[a]; ys[a] = ys[b]; ys[b] = tySort;
                            int tiSort = order[a]; order[a] = order[b]; order[b] = tiSort;
                        }
                    }
                }
                for (int k = 0; k < totalCats; k++)
                {
                    int idx = order[k];
                    if (idx < 0)
                    {
                        CatRenderer.Render(g, effApp, pose, angle, catX - screenLeft, catY - screenTop, scale, true, false);
                    }
                    else
                    {
                        var pc = party[idx];
                        var pPose = CatRig.Evaluate(pc.Anim, pc.Prog);
                        CatRenderer.Render(g, pc.Appearance, pPose, pc.AngleRad, pc.X - screenLeft, pc.Y - screenTop, scale * 0.86f, true, false);
                    }
                }

                if (_ctrl.DesktopToyActive)
                {
                    float tx = _ctrl.DesktopToyX - screenLeft;
                    float ty = _ctrl.DesktopToyY - screenTop;
                    if (_ctrl.DesktopToyKind == ToyMode.CardboardBox)
                        CatRenderer.DrawCardboardBox(g, tx, ty, dpi, false);
                    else
                        CatRenderer.DrawToyProp(g, _ctrl.DesktopToyKind, tx, ty, dpi, _ctrl.DesktopToyAngle, false);
                }

                if (_ctrl.DesktopTreatActive)
                    CatRenderer.DrawToyProp(g, ToyMode.Yarn, _ctrl.DesktopTreatX - screenLeft, _ctrl.DesktopTreatY - screenTop, dpi, 0f, true);

                if (showBanner)
                {
                    float bx = catX - screenLeft;
                    float by = Math.Max(14f * dpi, catY - screenTop - scale * 3.9f);
                    string bText = "Stretch & sip water!";
                    using (var bf = new Font("Segoe UI", 8.2f * dpi, FontStyle.Bold))
                    {
                        SizeF bs = g.MeasureString(bText, bf);
                        var br = new Rectangle((int)(bx - bs.Width * 0.5f - 10f * dpi), (int)(by - bs.Height * 0.5f - 5f * dpi), (int)(bs.Width + 20f * dpi), (int)(bs.Height + 10f * dpi));
                        using (var bg = new SolidBrush(Color.FromArgb(245, 255, 244, 192)))
                        using (var pen = new Pen(Color.FromArgb(224, 168, 28), 1.4f))
                        using (var bp = new GraphicsPath())
                        using (var tb = new SolidBrush(Color.FromArgb(44, 30, 6)))
                        using (var sfB = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
                        {
                            int d = Math.Max(8, (int)(12 * dpi));
                            bp.AddArc(br.X, br.Y, d, d, 180, 90);
                            bp.AddArc(br.Right - d, br.Y, d, d, 270, 90);
                            bp.AddArc(br.Right - d, br.Bottom - d, d, d, 0, 90);
                            bp.AddArc(br.X, br.Bottom - d, d, d, 90, 90);
                            bp.CloseFigure();
                            g.FillPath(bg, bp);
                            g.DrawPath(pen, bp);
                            g.DrawString(bText, bf, tb, br, sfB);
                        }
                    }
                }
            }

            PushLayeredBitmap(screenLeft, screenTop);

            _topmostTick++;
            if (_topmostTick >= 80)
            {
                _topmostTick = 0;
                NativeMethods.SetWindowPos(Handle, NativeMethods.HWND_TOPMOST, 0, 0, 0, 0,
                    NativeMethods.SWP_NOMOVE | NativeMethods.SWP_NOSIZE | NativeMethods.SWP_NOACTIVATE);
            }
        }

        private void PushLayeredBitmap(int left, int top)
        {
            IntPtr screenDc = NativeMethods.GetDC(IntPtr.Zero);
            IntPtr memDc = NativeMethods.CreateCompatibleDC(screenDc);
            IntPtr hBitmap = IntPtr.Zero;
            IntPtr oldBitmap = IntPtr.Zero;
            try
            {
                hBitmap = _canvasBmp.GetHbitmap(Color.FromArgb(0));
                oldBitmap = NativeMethods.SelectObject(memDc, hBitmap);

                var size = new NativeMethods.SIZE { cx = _canvasW, cy = _canvasH };
                var srcPt = new NativeMethods.POINT { X = 0, Y = 0 };
                var dstPt = new NativeMethods.POINT { X = left, Y = top };
                var blend = new NativeMethods.BLENDFUNCTION
                {
                    BlendOp = NativeMethods.AC_SRC_OVER,
                    BlendFlags = 0,
                    SourceConstantAlpha = 255,
                    AlphaFormat = NativeMethods.AC_SRC_ALPHA
                };

                NativeMethods.UpdateLayeredWindow(Handle, screenDc, ref dstPt, ref size, memDc, ref srcPt, 0, ref blend, NativeMethods.ULW_ALPHA);
            }
            finally
            {
                if (oldBitmap != IntPtr.Zero) NativeMethods.SelectObject(memDc, oldBitmap);
                if (hBitmap != IntPtr.Zero) NativeMethods.DeleteObject(hBitmap);
                if (memDc != IntPtr.Zero) NativeMethods.DeleteDC(memDc);
                if (screenDc != IntPtr.Zero) NativeMethods.ReleaseDC(IntPtr.Zero, screenDc);
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                if (_timer != null) { _timer.Stop(); _timer.Dispose(); }
                if (_canvasBmp != null) { _canvasBmp.Dispose(); _canvasBmp = null; }
            }
            base.Dispose(disposing);
        }
    }

    internal sealed class TaskbarBuddyForm : Form
    {
        private readonly CatEngineController _ctrl;
        private readonly System.Windows.Forms.Timer _timer;
        private readonly Stopwatch _clock = Stopwatch.StartNew();
        private Bitmap _bmp;
        private bool _dragging;
        private Point _dragStart;
        private double _petUntil;
        private AnimationId _buddyAnim = AnimationId.Sit;
        private double _animStart;
        private int _posX = -1, _posY = -1;

        public TaskbarBuddyForm(CatEngineController ctrl)
        {
            _ctrl = ctrl;
            FormBorderStyle = FormBorderStyle.None;
            ShowInTaskbar = false;
            TopMost = true;
            StartPosition = FormStartPosition.Manual;
            Size = new Size(150, 130);

            _timer = new System.Windows.Forms.Timer { Interval = 33 };
            _timer.Tick += (s, e) => RenderBuddy();
            _timer.Start();

            MouseDown += (s, e) =>
            {
                if (e.Button == MouseButtons.Left)
                {
                    _dragging = true;
                    _dragStart = e.Location;
                }
                else if (e.Button == MouseButtons.Right)
                {
                    var cm = new ContextMenuStrip();
                    cm.Items.Add("Pet Buddy", null, (ss, ee) => PetBuddy());
                    cm.Items.Add("Meow!", null, (ss, ee) => { CatSounds.PlayMeow(_ctrl.EffectiveVolume); _buddyAnim = AnimationId.Meow; _animStart = _clock.Elapsed.TotalSeconds; _petUntil = _animStart + 1.4; });
                    cm.Items.Add("Hide Taskbar Buddy", null, (ss, ee) => _ctrl.SetShowBuddy(false));
                    cm.Show(this, e.Location);
                }
            };
            MouseMove += (s, e) =>
            {
                if (_dragging)
                {
                    _posX = Left + (e.X - _dragStart.X);
                    _posY = Top + (e.Y - _dragStart.Y);
                    RenderBuddy();
                }
            };
            MouseUp += (s, e) =>
            {
                if (_dragging && Math.Abs(e.X - _dragStart.X) < 5 && Math.Abs(e.Y - _dragStart.Y) < 5)
                    PetBuddy();
                _dragging = false;
            };
            DoubleClick += (s, e) => { CatSounds.PlayMeow(_ctrl.EffectiveVolume); _buddyAnim = AnimationId.Meow; _animStart = _clock.Elapsed.TotalSeconds; _petUntil = _animStart + 1.4; };
        }

        private void PetBuddy()
        {
            CatSounds.PlayPurr(_ctrl.EffectiveVolume);
            _buddyAnim = AnimationId.PurrTurn;
            _animStart = _clock.Elapsed.TotalSeconds;
            _petUntil = _animStart + 1.9;
        }

        protected override bool ShowWithoutActivation { get { return true; } }

        protected override CreateParams CreateParams
        {
            get
            {
                CreateParams cp = base.CreateParams;
                cp.ExStyle |= NativeMethods.WS_EX_LAYERED | NativeMethods.WS_EX_TOPMOST | NativeMethods.WS_EX_TOOLWINDOW | NativeMethods.WS_EX_NOACTIVATE;
                return cp;
            }
        }

        private void RenderBuddy()
        {
            if (!IsHandleCreated || IsDisposed) return;
            if (!_ctrl.ShowBuddy) { if (Visible) Hide(); return; }
            if (!Visible)
            {
                Show();
                NativeMethods.SetWindowPos(Handle, NativeMethods.HWND_TOPMOST, 0, 0, 0, 0, NativeMethods.SWP_NOMOVE | NativeMethods.SWP_NOSIZE | NativeMethods.SWP_NOACTIVATE);
            }

            float dpi = 1f;
            try { uint d = NativeMethods.GetDpiForWindow(Handle); if (d >= 96) dpi = d / 96f; } catch { }
            int w = (int)Math.Round(150 * dpi);
            int h = (int)Math.Round(130 * dpi);
            if (_bmp == null || _bmp.Width != w || _bmp.Height != h)
            {
                if (_bmp != null) _bmp.Dispose();
                _bmp = new Bitmap(w, h, PixelFormat.Format32bppPArgb);
            }

            if (_posX < 0 || _posY < 0)
            {
                Rectangle wa = Screen.PrimaryScreen.WorkingArea;
                _posX = wa.Right - w - (int)(18 * dpi);
                _posY = wa.Bottom - h + (int)(12 * dpi);
            }

            double now = _clock.Elapsed.TotalSeconds;
            if (now >= _petUntil)
            {
                AnimationId target = (_ctrl.ActiveAnim == AnimationId.Sleep || (_ctrl.RespectTimeOfDay && (DateTime.Now.Hour >= 22 || DateTime.Now.Hour < 6)))
                    ? AnimationId.Sleep
                    : (_ctrl.ActiveAnim == AnimationId.Idle ? AnimationId.Sit : AnimationId.Idle);
                if (target != _buddyAnim) { _buddyAnim = target; _animStart = now; }
            }

            var meta = CatRig.GetMeta(_buddyAnim);
            float t = meta.Loop ? (float)(((now - _animStart) / meta.DurationSeconds) % 1.0) : (float)Math.Min(0.999, (now - _animStart) / meta.DurationSeconds);
            var pose = CatRig.Evaluate(_buddyAnim, t);

            using (Graphics g = Graphics.FromImage(_bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.Clear(Color.Transparent);
                CatRenderer.Render(g, _ctrl.EffectiveAppearance, pose, (float)(Math.PI * 0.72), w * 0.5f, h * 0.72f, 22f * dpi, true, false);
            }

            IntPtr screenDc = NativeMethods.GetDC(IntPtr.Zero);
            IntPtr memDc = NativeMethods.CreateCompatibleDC(screenDc);
            IntPtr hBitmap = IntPtr.Zero, oldBitmap = IntPtr.Zero;
            try
            {
                hBitmap = _bmp.GetHbitmap(Color.FromArgb(0));
                oldBitmap = NativeMethods.SelectObject(memDc, hBitmap);
                var size = new NativeMethods.SIZE { cx = w, cy = h };
                var srcPt = new NativeMethods.POINT { X = 0, Y = 0 };
                var dstPt = new NativeMethods.POINT { X = _posX, Y = _posY };
                var blend = new NativeMethods.BLENDFUNCTION { BlendOp = NativeMethods.AC_SRC_OVER, BlendFlags = 0, SourceConstantAlpha = 255, AlphaFormat = NativeMethods.AC_SRC_ALPHA };
                NativeMethods.UpdateLayeredWindow(Handle, screenDc, ref dstPt, ref size, memDc, ref srcPt, 0, ref blend, NativeMethods.ULW_ALPHA);
            }
            finally
            {
                if (oldBitmap != IntPtr.Zero) NativeMethods.SelectObject(memDc, oldBitmap);
                if (hBitmap != IntPtr.Zero) NativeMethods.DeleteObject(hBitmap);
                if (memDc != IntPtr.Zero) NativeMethods.DeleteDC(memDc);
                if (screenDc != IntPtr.Zero) NativeMethods.ReleaseDC(IntPtr.Zero, screenDc);
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                if (_timer != null) { _timer.Stop(); _timer.Dispose(); }
                if (_bmp != null) { _bmp.Dispose(); _bmp = null; }
            }
            base.Dispose(disposing);
        }
    }

    internal sealed class CatStudioForm : Form
    {
        private readonly CatEngineController _ctrl;
        private readonly Action _exitAction;
        private readonly NotifyIcon _trayIcon;
        private bool _forceClosing;
        private float _dpiScale = 1f;

        private string _activeTab = "playground";
        private Button _tabPlaygroundBtn, _tabCustomBtn, _tabMechBtn;
        private Panel _bodyHost;

        // Top Windows status bar controls
        private Action _checkUpdatesAction;
        private Button _btnToggleActive, _btnBreed, _btnSound, _btnBuddy, _btnUpdate;
        private SizeSliderControl _sizeSlider;
        private Label _lblSizeVal;
        private Button _btnPtrDot, _btnPtrHidden, _btnPtrArrow;
        private UpdateInfo _availableUpdate;
        private string _updateStateText;
        private readonly List<Button> _toyBtns = new List<Button>();
        private Point _boxPlaygroundPos = new Point(380, 220);
        private bool _draggingBox;
        private Point _boxDragOffset;

        // Playground state
        private Panel _playgroundPanel;
        private Point _yarnPos = new Point(560, 220);
        private float _yarnAngle;
        private float _yarnVelX, _yarnVelY;
        private bool _draggingYarn;
        private Point _yarnDragOffset;
        private Point _toyPlaygroundPos = new Point(490, 210);
        private float _toyVelX, _toyVelY;
        private bool _draggingToyProp;
        private Point _toyDragOffset;
        private double _lastDragSampleSec;
        private Point _meowFilePos = new Point(660, 24);
        private Point? _copyFilePos;
        private bool _draggingFile;
        private Point _fileDragOffset;
        private bool _volumeOpen;
        private bool _draggingVol;
        private Rectangle _volTrackRect = new Rectangle(24, 90, 32, 200);
        private Point? _textWinPos;
        private Point? _infoWinPos;
        private int _dockHighlight = 0; // index into DockItems
        private int _dockPlayPreviewIdx = 0;
        private readonly System.Windows.Forms.Timer _studioTimer;
        private readonly Stopwatch _studioClock = Stopwatch.StartNew();

        // Customize Studio state
        private Panel _customPanel;
        private Panel _customRightScroll;
        private PictureBox _customStage;
        private float _customPreviewAngle = (float)(Math.PI * 0.72);
        private AnimationId _customPreviewAnim = AnimationId.Sit;
        private bool _draggingPreview;
        private int _dragPreviewLastX;
        private Label _customSummaryLbl;
        private Action _refreshCustomControls;
        private static readonly Color[] CuratedSwatches = new[]
        {
            Color.FromArgb(18, 18, 22), Color.FromArgb(248, 246, 244), Color.FromArgb(234, 140, 56),
            Color.FromArgb(244, 224, 190), Color.FromArgb(132, 88, 56), Color.FromArgb(98, 114, 136),
            Color.FromArgb(234, 178, 162), Color.FromArgb(244, 128, 166), Color.FromArgb(172, 136, 232),
            Color.FromArgb(88, 196, 172), Color.FromArgb(72, 152, 244), Color.FromArgb(242, 196, 54)
        };

        private sealed class SizeSliderControl : Panel
        {
            private float _val = 1.0f;
            private bool _dragging;
            public event Action<float> ValueChanged;
            public float MinVal = 0.45f;
            public float MaxVal = 2.20f;

            public float Value
            {
                get { return _val; }
                set
                {
                    float cl = Math.Max(MinVal, Math.Min(MaxVal, value));
                    if (Math.Abs(cl - _val) > 0.001f)
                    {
                        _val = cl;
                        Invalidate();
                    }
                }
            }

            public SizeSliderControl(float dpiScale)
            {
                DoubleBuffered = true;
                Size = new Size((int)(134 * dpiScale), (int)(26 * dpiScale));
                Margin = new Padding(2, 1, 2, 1);
                Cursor = Cursors.Hand;
                BackColor = Color.FromArgb(231, 231, 229);
            }

            private void UpdateFromX(int x)
            {
                int pad = Math.Max(8, Height / 2 - 2);
                float usable = Math.Max(10f, Width - pad * 2f);
                float ratio = Math.Max(0f, Math.Min(1f, (x - pad) / usable));
                _val = MinVal + ratio * (MaxVal - MinVal);
                Invalidate();
                var h = ValueChanged;
                if (h != null) h(_val);
            }

            protected override void OnMouseDown(MouseEventArgs e)
            {
                base.OnMouseDown(e);
                if (e.Button == MouseButtons.Left)
                {
                    _dragging = true;
                    Capture = true;
                    UpdateFromX(e.X);
                }
            }

            protected override void OnMouseMove(MouseEventArgs e)
            {
                base.OnMouseMove(e);
                if (_dragging) UpdateFromX(e.X);
            }

            protected override void OnMouseUp(MouseEventArgs e)
            {
                base.OnMouseUp(e);
                if (_dragging) { _dragging = false; Capture = false; }
            }

            protected override void OnPaint(PaintEventArgs e)
            {
                Graphics g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                int pad = Math.Max(8, Height / 2 - 2);
                float trackH = Math.Max(6f, Height * 0.28f);
                float ty = (Height - trackH) * 0.5f;
                float usable = Math.Max(10f, Width - pad * 2f);
                float ratio = (_val - MinVal) / (MaxVal - MinVal);
                float knobX = pad + ratio * usable;

                using (var bg = new SolidBrush(Color.FromArgb(204, 204, 202)))
                using (var tr = RoundedRect(new Rectangle((int)(pad - 3), (int)ty, (int)(usable + 6), (int)trackH), (int)(trackH * 0.5f)))
                    g.FillPath(bg, tr);

                int fillW = Math.Max((int)trackH, (int)(knobX - pad + 4));
                using (var fg = new SolidBrush(Color.FromArgb(236, 192, 52)))
                using (var fl = RoundedRect(new Rectangle((int)(pad - 3), (int)ty, fillW, (int)trackH), (int)(trackH * 0.5f)))
                    g.FillPath(fg, fl);

                float kr = Math.Max(6.5f, Height * 0.30f);
                using (var rim = new SolidBrush(Color.White))
                using (var dot = new SolidBrush(Color.FromArgb(30, 30, 32)))
                {
                    g.FillEllipse(rim, knobX - kr - 1.5f, Height * 0.5f - kr - 1.5f, (kr + 1.5f) * 2f, (kr + 1.5f) * 2f);
                    g.FillEllipse(dot, knobX - kr, Height * 0.5f - kr, kr * 2f, kr * 2f);
                }
            }
        }

        // Mechanism state
        private Panel _mechPanel;
        private AnimationId _mechAnim = AnimationId.Walk;
        private float _mechAngle = (float)(Math.PI * 0.75);
        private int _mechFrame;
        private bool _mechPlaying = true;
        private float _mechSpeed = 1f;
        private bool _mechShowBones;
        private double _mechFrameFloat;
        private Label _mechFrameLabel;
        private TrackBar _mechScrubber;
        private Button _mechPlayBtn, _mechBonesBtn;
        private readonly List<Button> _mechAnimBtns = new List<Button>();
        private readonly List<Button> _mechDirBtns = new List<Button>();
        private readonly List<Button> _mechSpeedBtns = new List<Button>();
        private PictureBox _mechStage;

        private struct DockDef
        {
            public string Label;
            public AnimationId Anim;
            public float Angle;
            public float? Progress;
            public DockDef(string label, AnimationId anim, float angle, float? prog)
            {
                Label = label; Anim = anim; Angle = angle; Progress = prog;
            }
        }

        private static readonly DockDef[] DockItems = new[]
        {
            new DockDef("Move", AnimationId.Walk, (float)(Math.PI * 0.78), null),
            new DockDef("Left click", AnimationId.LeftPaw, (float)(Math.PI * 0.72), 0.45f),
            new DockDef("Right click", AnimationId.RightPaw, (float)(Math.PI * 0.72), 0.45f),
            new DockDef("Middle click", AnimationId.BothPaws, (float)(Math.PI * 0.52), 0.42f),
            new DockDef("Drag yarn", AnimationId.Stretch, (float)(Math.PI * 0.75), 0.52f),
            new DockDef("Load", AnimationId.Loading, (float)(Math.PI * 0.55), null),
            new DockDef("Scroll", AnimationId.Roll, (float)(Math.PI * 0.75), 0.06f),
            new DockDef("Volume", AnimationId.Meow, (float)(Math.PI * 0.68), 0.45f),
            new DockDef("Shake gently", AnimationId.PurrTurn, (float)(Math.PI * 0.55), 0.16f),
            new DockDef("Shake hard", AnimationId.SpinFall, (float)(Math.PI * 0.80), 0.50f),
            new DockDef("Rest", AnimationId.Sleep, (float)(Math.PI * 0.68), null),
            new DockDef("Orange cat", AnimationId.Sit, (float)(Math.PI * 0.68), 0.12f)
        };

        private static readonly float[] CompassAngles = new[]
        {
            (float)(-3.0 * Math.PI / 4.0), (float)(-Math.PI / 2.0), (float)(-Math.PI / 4.0),
            (float)Math.PI, 0f, 0f,
            (float)(3.0 * Math.PI / 4.0), (float)(Math.PI / 2.0), (float)(Math.PI / 4.0)
        };
        private static readonly string[] CompassSymbols = new[] { "↖", "↑", "↗", "←", "•", "→", "↙", "↓", "↘" };

        public CatStudioForm(CatEngineController ctrl, NotifyIcon trayIcon, Action exitAction, Action checkUpdatesAction)
        {
            _ctrl = ctrl;
            _trayIcon = trayIcon;
            _exitAction = exitAction;
            _checkUpdatesAction = checkUpdatesAction;

            Text = "Cat cursor";
            BackColor = Color.FromArgb(239, 239, 239);
            Font = new Font("Segoe UI", 9.5f);
            using (var g = CreateGraphics()) _dpiScale = Math.Max(1f, g.DpiX / 96f);
            Rectangle work = Screen.PrimaryScreen.WorkingArea;
            int targetW = Math.Min((int)(1020 * _dpiScale), work.Width - 40);
            int targetH = Math.Min((int)(680 * _dpiScale), work.Height - 36);
            Size = new Size(targetW, targetH);
            MinimumSize = new Size(Math.Min((int)(780 * _dpiScale), work.Width - 40), Math.Min((int)(560 * _dpiScale), work.Height - 36));
            StartPosition = FormStartPosition.Manual;
            Location = new Point(work.X + Math.Max(0, (work.Width - Width) / 2), work.Y + Math.Max(0, (work.Height - Height) / 2));

            using (var logoBmp = CatRenderer.CreateCatLogoBitmap(64))
                Icon = Icon.FromHandle(logoBmp.GetHicon());

            BuildChrome();
            BuildPlaygroundTab();
            BuildCustomizeTab();
            BuildMechanismTab();
            SwitchTab("playground");
            RefreshControlBar();

            _ctrl.StateChanged += () =>
            {
                if (IsDisposed || !IsHandleCreated) return;
                try
                {
                    BeginInvoke((Action)(() =>
                    {
                        if (IsDisposed) return;
                        RefreshControlBar();
                        if (_refreshCustomControls != null && _customPanel != null && _customPanel.Visible)
                            _refreshCustomControls();
                    }));
                }
                catch { }
            };
            _ctrl.YarnNudged += (nx, ny) =>
            {
                if (IsDisposed || !IsHandleCreated || _playgroundPanel == null) return;
                try
                {
                    BeginInvoke((Action)(() =>
                    {
                        int px = Math.Max(30, Math.Min(_playgroundPanel.ClientSize.Width - 30, _yarnPos.X + (int)Math.Round(nx)));
                        int py = Math.Max(30, Math.Min(_playgroundPanel.ClientSize.Height - 190, _yarnPos.Y + (int)Math.Round(ny)));
                        _yarnPos = new Point(px, py);
                        _yarnAngle += (nx >= 0 ? 0.35f : -0.35f);
                        _playgroundPanel.Invalidate();
                    }));
                }
                catch { }
            };

            _studioTimer = new System.Windows.Forms.Timer { Interval = 33 };
            _studioTimer.Tick += OnStudioTick;
            _studioTimer.Start();
        }

        private void BuildChrome()
        {
            var header = new Panel { Dock = DockStyle.Top, Height = (int)(54 * _dpiScale), BackColor = Color.FromArgb(239, 239, 239) };
            var logoBox = new PictureBox { Size = new Size((int)(32 * _dpiScale), (int)(32 * _dpiScale)), Location = new Point((int)(20 * _dpiScale), (int)(11 * _dpiScale)), SizeMode = PictureBoxSizeMode.Zoom, Cursor = Cursors.Hand };
            logoBox.Image = CatRenderer.CreateCatLogoBitmap(64);
            logoBox.Click += (s, e) => _ctrl.TriggerMeow();

            var titleLbl = new Label { Text = "Cat cursor", Font = new Font("Segoe UI", 13f, FontStyle.Bold), ForeColor = Color.FromArgb(23, 23, 23), AutoSize = true, Location = new Point((int)(58 * _dpiScale), (int)(13 * _dpiScale)), Cursor = Cursors.Hand };
            titleLbl.Click += (s, e) => _ctrl.TriggerMeow();

            var authorLbl = new Label
            {
                Text = "by " + CatVersion.AuthorDisplay,
                Font = new Font("Segoe UI", 8.5f),
                ForeColor = Color.FromArgb(105, 105, 108),
                AutoSize = true,
                Location = new Point((int)(164 * _dpiScale), (int)(18 * _dpiScale))
            };

            int tabW = (int)(102 * _dpiScale);
            int tabH = (int)(28 * _dpiScale);
            var tabPill = new Panel { Size = new Size(tabW * 3 + (int)(8 * _dpiScale), tabH + (int)(8 * _dpiScale)), BackColor = Color.FromArgb(224, 224, 222) };
            _tabPlaygroundBtn = MakeTabButton("Playground", (int)(4 * _dpiScale), tabW, tabH, () => SwitchTab("playground"));
            _tabCustomBtn = MakeTabButton("Customize", (int)(4 * _dpiScale) + tabW, tabW, tabH, () => SwitchTab("customize"));
            _tabMechBtn = MakeTabButton("Mechanism", (int)(4 * _dpiScale) + tabW * 2, tabW, tabH, () => SwitchTab("mechanism"));
            tabPill.Controls.AddRange(new Control[] { _tabPlaygroundBtn, _tabCustomBtn, _tabMechBtn });

            header.Controls.AddRange(new Control[] { logoBox, titleLbl, authorLbl, tabPill });
            header.Resize += (s, e) =>
            {
                authorLbl.Location = new Point(titleLbl.Right + (int)(8 * _dpiScale), (int)(18 * _dpiScale));
                int tabX = Math.Max((int)(220 * _dpiScale), header.ClientSize.Width - tabPill.Width - (int)(20 * _dpiScale));
                tabPill.Location = new Point(tabX, (int)(9 * _dpiScale));
                authorLbl.Visible = (authorLbl.Left + authorLbl.Width + (int)(12 * _dpiScale) <= tabX);
            };

            // Windows Cursor Controls Bar
            var bar = new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                BackColor = Color.FromArgb(231, 231, 229),
                Padding = new Padding(16, 6, 16, 6),
                WrapContents = true
            };

            _btnToggleActive = MakeSmallBtn("Cursor: Active", () => _ctrl.SetCursorActive(_ctrl.UserPaused));
            _btnBreed = MakeSmallBtn("Breed: Black Bombay", () => SwitchTab("customize"));
            _btnSound = MakeSmallBtn("Sound: On", () => _ctrl.ToggleMuted());
            _btnBuddy = MakeSmallBtn("Buddy: Off", () => _ctrl.SetShowBuddy(!_ctrl.ShowBuddy));
            _lblSizeVal = new Label { Text = "Size: 1.00x", AutoSize = true, ForeColor = Color.FromArgb(40, 40, 42), Font = new Font("Segoe UI", 8.3f, FontStyle.Bold), Margin = new Padding(8, 6, 2, 0), Cursor = Cursors.Hand };
            _lblSizeVal.Click += (s, e) => _ctrl.SetSizeMultiplier(1.0f);
            _sizeSlider = new SizeSliderControl(_dpiScale);
            _sizeSlider.Value = _ctrl.SizeMultiplier;
            _sizeSlider.ValueChanged += v => _ctrl.SetSizeMultiplier(v);

            _btnPtrDot = MakeSmallBtn("Dot", () => _ctrl.SetPointerMode(PointerMode.SubtleDot));
            _btnPtrHidden = MakeSmallBtn("Hidden", () => _ctrl.SetPointerMode(PointerMode.Hidden));
            _btnPtrArrow = MakeSmallBtn("Arrow", () => _ctrl.SetPointerMode(PointerMode.KeepArrow));

            var btnMinimizeTray = MakeSmallBtn("Run in Tray", () => HideToTray());
            _btnUpdate = MakeSmallBtn("Check Updates (v" + CatVersion.Current + ")", () => { if (_checkUpdatesAction != null) _checkUpdatesAction(); });
            var btnExit = MakeSmallBtn("Exit & Restore Cursor", () => _exitAction());
            btnExit.BackColor = Color.FromArgb(250, 225, 225);
            btnExit.ForeColor = Color.FromArgb(145, 24, 24);

            bar.Controls.Add(_btnToggleActive);
            bar.Controls.Add(_lblSizeVal);
            bar.Controls.Add(_sizeSlider);
            bar.Controls.Add(MakeBarSep("Pointer:"));
            bar.Controls.Add(_btnPtrDot);
            bar.Controls.Add(_btnPtrHidden);
            bar.Controls.Add(_btnPtrArrow);
            bar.Controls.Add(_btnBreed);
            bar.Controls.Add(_btnSound);
            bar.Controls.Add(_btnBuddy);
            bar.Controls.Add(_btnUpdate);
            bar.Controls.Add(btnMinimizeTray);
            bar.Controls.Add(btnExit);

            _bodyHost = new Panel { Dock = DockStyle.Fill, BackColor = Color.FromArgb(239, 239, 239) };

            Controls.Add(_bodyHost);
            Controls.Add(bar);
            Controls.Add(header);
        }

        private Label MakeBarSep(string text)
        {
            return new Label { Text = text, AutoSize = true, ForeColor = Color.FromArgb(90, 90, 90), Font = new Font("Segoe UI", 8.5f), Margin = new Padding(8, 6, 2, 0) };
        }

        private Button MakeTabButton(string text, int x, int w, int h, Action onClick)
        {
            var b = new Button
            {
                Text = text,
                Location = new Point(x, (int)(4 * _dpiScale)),
                Size = new Size(w, h),
                FlatStyle = FlatStyle.Flat,
                UseMnemonic = false,
                Font = new Font("Segoe UI", 9f, FontStyle.Bold),
                BackColor = Color.Transparent,
                Cursor = Cursors.Hand
            };
            b.FlatAppearance.BorderSize = 0;
            b.Click += (s, e) => onClick();
            return b;
        }

        private Button MakeSmallBtn(string text, Action onClick)
        {
            var b = new Button
            {
                Text = text,
                AutoSize = true,
                MinimumSize = new Size((int)(28 * _dpiScale), (int)(25 * _dpiScale)),
                Padding = new Padding((int)(5 * _dpiScale), 1, (int)(5 * _dpiScale), 1),
                FlatStyle = FlatStyle.Flat,
                UseMnemonic = false,
                BackColor = Color.FromArgb(248, 248, 248),
                ForeColor = Color.FromArgb(23, 23, 23),
                Font = new Font("Segoe UI", 8.25f, FontStyle.Bold),
                Margin = new Padding(2, 1, 2, 1),
                Cursor = Cursors.Hand
            };
            b.FlatAppearance.BorderSize = 0;
            b.Click += (s, e) => onClick();
            return b;
        }

        private void RefreshControlBar()
        {
            Color gold = Color.FromArgb(236, 192, 52);
            Color idle = Color.FromArgb(248, 248, 248);

            if (_ctrl.UserPaused)
            {
                _btnToggleActive.Text = "Cursor: Paused";
                _btnToggleActive.BackColor = Color.FromArgb(218, 218, 216);
            }
            else if (_ctrl.AutoPaused)
            {
                _btnToggleActive.Text = "Auto-Paused (" + (_ctrl.AutoPausedReason ?? "App") + ")";
                _btnToggleActive.BackColor = Color.FromArgb(252, 224, 178);
            }
            else
            {
                _btnToggleActive.Text = "Cursor: Active";
                _btnToggleActive.BackColor = gold;
            }
            _btnBreed.Text = "Cat: " + CatAppearance.GetBreedName(_ctrl.Appearance.Breed);
            _btnBreed.BackColor = _ctrl.Appearance.Breed == CatBreed.BombayBlack ? idle : Color.FromArgb(250, 228, 185);
            _btnSound.Text = _ctrl.Muted ? "Sound: Off" : ("Vol " + Math.Round(_ctrl.Volume * 100) + "%");
            _btnSound.BackColor = _ctrl.Muted ? Color.FromArgb(218, 218, 216) : gold;
            if (_btnBuddy != null)
            {
                _btnBuddy.Text = _ctrl.ShowBuddy ? "Buddy: On" : "Buddy: Off";
                _btnBuddy.BackColor = _ctrl.ShowBuddy ? gold : idle;
            }
            _lblSizeVal.Text = "Size: " + _ctrl.SizeMultiplier.ToString("0.00") + "x";
            _sizeSlider.Value = _ctrl.SizeMultiplier;
            foreach (var tb in _toyBtns)
                tb.BackColor = (tb.Tag is ToyMode && (ToyMode)tb.Tag == _ctrl.ActiveToy) ? gold : idle;
            if (_btnUpdate != null)
            {
                if (!string.IsNullOrEmpty(_updateStateText))
                {
                    _btnUpdate.Text = _updateStateText;
                    _btnUpdate.BackColor = Color.FromArgb(250, 232, 165);
                    _btnUpdate.ForeColor = Color.FromArgb(60, 42, 8);
                    _btnUpdate.Enabled = false;
                }
                else if (_availableUpdate != null)
                {
                    _btnUpdate.Text = "Download Update v" + _availableUpdate.Version + "!";
                    _btnUpdate.BackColor = Color.FromArgb(196, 242, 200);
                    _btnUpdate.ForeColor = Color.FromArgb(20, 92, 32);
                    _btnUpdate.Enabled = true;
                }
                else
                {
                    _btnUpdate.Text = "Check Updates (v" + CatVersion.Current + ")";
                    _btnUpdate.BackColor = idle;
                    _btnUpdate.ForeColor = Color.FromArgb(23, 23, 23);
                    _btnUpdate.Enabled = true;
                }
            }

            _btnPtrDot.BackColor = _ctrl.PointerMode == PointerMode.SubtleDot ? gold : idle;
            _btnPtrHidden.BackColor = _ctrl.PointerMode == PointerMode.Hidden ? gold : idle;
            _btnPtrArrow.BackColor = _ctrl.PointerMode == PointerMode.KeepArrow ? gold : idle;

            if (_playgroundPanel != null) _playgroundPanel.Invalidate();
            if (_customStage != null) _customStage.Invalidate();
            if (_mechStage != null) _mechStage.Invalidate();
        }

        private void SwitchTab(string tab)
        {
            _activeTab = tab;
            _tabPlaygroundBtn.BackColor = tab == "playground" ? Color.White : Color.Transparent;
            _tabCustomBtn.BackColor = tab == "customize" ? Color.White : Color.Transparent;
            _tabMechBtn.BackColor = tab == "mechanism" ? Color.White : Color.Transparent;

            _playgroundPanel.Visible = tab == "playground";
            _customPanel.Visible = tab == "customize";
            _mechPanel.Visible = tab == "mechanism";
            if (tab == "customize" && _refreshCustomControls != null) _refreshCustomControls();
        }

        // ---------------- PLAYGROUND TAB ----------------
        private void BuildPlaygroundTab()
        {
            _playgroundPanel = new Panel { Dock = DockStyle.Fill, BackColor = Color.FromArgb(239, 239, 239) };
            typeof(Panel).InvokeMember("DoubleBuffered", System.Reflection.BindingFlags.SetProperty | System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic, null, _playgroundPanel, new object[] { true });

            var toyStrip = new FlowLayoutPanel
            {
                Location = new Point((int)(16 * _dpiScale), (int)(44 * _dpiScale)),
                AutoSize = true,
                MaximumSize = new Size((int)(620 * _dpiScale), 0),
                BackColor = Color.FromArgb(245, 245, 244),
                Padding = new Padding(4),
                WrapContents = true
            };
            ToyMode[] modes = { ToyMode.Yarn, ToyMode.Laser, ToyMode.Feather, ToyMode.CardboardBox, ToyMode.Butterfly, ToyMode.PaperPlane, ToyMode.ScratchPost, ToyMode.FoodBowl };
            string[] mLabels = { "Yarn", "Laser", "Feather", "Box", "Butterfly", "Paper Plane", "Scratch Post", "Food Bowl" };
            for (int i = 0; i < modes.Length; i++)
            {
                ToyMode tm = modes[i];
                var tb = MakeStylePill(mLabels[i], () =>
                {
                    if (tm == ToyMode.Yarn)
                        _ctrl.ActivateDesktopToy(ToyMode.Yarn);
                    else if (tm == ToyMode.CardboardBox)
                    {
                        Point scr = _playgroundPanel.PointToScreen(_boxPlaygroundPos);
                        _ctrl.ActivateDesktopToy(ToyMode.CardboardBox, scr.X, scr.Y);
                    }
                    else if (tm == ToyMode.Butterfly || tm == ToyMode.PaperPlane || tm == ToyMode.ScratchPost || tm == ToyMode.FoodBowl)
                    {
                        Point scr = _playgroundPanel.PointToScreen(_toyPlaygroundPos);
                        _ctrl.ActivateDesktopToy(tm, scr.X, scr.Y);
                    }
                    else
                        _ctrl.ActivateDesktopToy(tm);
                    RefreshControlBar();
                    _playgroundPanel.Invalidate();
                });
                tb.Tag = tm;
                _toyBtns.Add(tb);
                toyStrip.Controls.Add(tb);
            }
            toyStrip.Controls.Add(MakeStylePill("Drop Treat", () =>
            {
                int tx = Math.Max(80, Math.Min(_playgroundPanel.ClientSize.Width - 80, _yarnPos.X - 90));
                int ty = Math.Max(80, Math.Min(_playgroundPanel.ClientSize.Height - 210, _yarnPos.Y + 20));
                Point scr = _playgroundPanel.PointToScreen(new Point(tx, ty));
                _ctrl.DropDesktopTreat(scr.X, scr.Y);
            }));
            toyStrip.Controls.Add(MakeStylePill("Catnip!", () => _ctrl.TriggerCatnip()));
            toyStrip.Controls.Add(MakeStylePill("Break Now", () => _ctrl.TriggerPomodoroBreak()));
            _playgroundPanel.Controls.Add(toyStrip);

            bool initLayout = false;
            _playgroundPanel.Resize += (s, e) =>
            {
                if (!initLayout && _playgroundPanel.ClientSize.Width > 200)
                {
                    initLayout = true;
                    _yarnPos = new Point((int)(_playgroundPanel.ClientSize.Width * 0.68), (int)(_playgroundPanel.ClientSize.Height * 0.44));
                    _boxPlaygroundPos = new Point((int)(_playgroundPanel.ClientSize.Width * 0.42), (int)(_playgroundPanel.ClientSize.Height * 0.48));
                    _toyPlaygroundPos = new Point((int)(_playgroundPanel.ClientSize.Width * 0.50), (int)(_playgroundPanel.ClientSize.Height * 0.45));
                    _meowFilePos = new Point(Math.Max(120, _playgroundPanel.ClientSize.Width - 108), 24);
                }
                _playgroundPanel.Invalidate();
            };

            _playgroundPanel.Paint += PaintPlayground;
            _playgroundPanel.MouseDown += OnPlaygroundMouseDown;
            _playgroundPanel.MouseMove += OnPlaygroundMouseMove;
            _playgroundPanel.MouseUp += OnPlaygroundMouseUp;
            _playgroundPanel.MouseDoubleClick += OnPlaygroundDoubleClick;
            _bodyHost.Controls.Add(_playgroundPanel);
        }

        private Rectangle GetDockItemRect(int idx, int totalW, int totalH)
        {
            int col = idx % 6;
            int row = idx / 6;
            int padX = (int)(40 * _dpiScale);
            int cellW = Math.Max((int)(84 * _dpiScale), (totalW - padX * 2) / 6);
            int rowH = (int)(78 * _dpiScale);
            int startY = totalH - (int)(164 * _dpiScale);
            return new Rectangle(padX + col * cellW, startY + row * rowH, cellW, (int)(74 * _dpiScale));
        }

        private void PaintPlayground(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            int w = _playgroundPanel.ClientSize.Width;
            int h = _playgroundPanel.ClientSize.Height;

            // Volume slider on left
            if (_volumeOpen)
            {
                _volTrackRect = new Rectangle(24, Math.Max(70, (h - 210) / 2 - 40), 34, 210);
                using (var bg = new SolidBrush(Color.White))
                using (var path = RoundedRect(_volTrackRect, 17))
                    g.FillPath(bg, path);
                int fillH = Math.Max(26, (int)(_volTrackRect.Height * _ctrl.Volume));
                var fillRect = new Rectangle(_volTrackRect.X + 3, _volTrackRect.Bottom - fillH + 3, _volTrackRect.Width - 6, fillH - 6);
                using (var fg = new SolidBrush(Color.FromArgb(236, 192, 52)))
                using (var path = RoundedRect(fillRect, 14))
                    g.FillPath(fg, path);
                using (var fnt = new Font("Segoe UI", 8.5f, FontStyle.Bold))
                using (var br = new SolidBrush(Color.FromArgb(23, 23, 23)))
                    g.DrawString(Math.Round(_ctrl.Volume * 100) + "%", fnt, br, _volTrackRect.X + 2, _volTrackRect.Bottom + 4);
            }

            // meow.txt icon + optional copy
            DrawDesktopFile(g, _meowFilePos, "meow.txt");
            if (_copyFilePos.HasValue) DrawDesktopFile(g, _copyFilePos.Value, "meow copy.txt");

            // Optional open TextEdit / Info mini windows
            if (_textWinPos.HasValue) DrawMiniWindow(g, _textWinPos.Value, "meow.txt", "meow\nmeow meow\nmeow meow meow\n\nTo do\n1. Nap\n2. Catch the yarn\n3. Nap again");
            if (_infoWinPos.HasValue) DrawMiniWindow(g, _infoWinPos.Value, "meow.txt Info", "Kind: Plain Text Document\nSize: 74 bytes (4 KB on disk)\nWhere: Desktop\nTags: None");

            // Golden yarn ball, Cardboard Box, or v2.0 interactive toy prop in Playground (defer to desktop overlay when synced live)
            if (_ctrl.ActiveToy == ToyMode.CardboardBox && !_ctrl.DesktopToyActive)
            {
                CatRenderer.DrawCardboardBox(g, _boxPlaygroundPos.X, _boxPlaygroundPos.Y, _dpiScale, true);
                CatRenderer.DrawCardboardBox(g, _boxPlaygroundPos.X, _boxPlaygroundPos.Y, _dpiScale, false);
            }
            if ((_ctrl.ActiveToy == ToyMode.Butterfly || _ctrl.ActiveToy == ToyMode.PaperPlane ||
                 _ctrl.ActiveToy == ToyMode.ScratchPost || _ctrl.ActiveToy == ToyMode.FoodBowl) &&
                (!_ctrl.DesktopToyActive || _ctrl.DesktopToyKind != _ctrl.ActiveToy))
            {
                float propAng = _ctrl.ActiveToy == ToyMode.PaperPlane
                    ? (float)Math.Atan2(_toyVelY, Math.Abs(_toyVelX) > 4f ? _toyVelX : -120f)
                    : (float)(_studioClock.Elapsed.TotalSeconds * 5.2);
                CatRenderer.DrawToyProp(g, _ctrl.ActiveToy, _toyPlaygroundPos.X, _toyPlaygroundPos.Y, _dpiScale, propAng, false);
            }
            if (_ctrl.ActiveToy == ToyMode.Yarn)
            {
                int yx = _yarnPos.X, yy = _yarnPos.Y;
                using (var shadow = new SolidBrush(Color.FromArgb(26, 0, 0, 0)))
                    g.FillEllipse(shadow, yx - 16, yy + 10, 34, 12);
                using (var tailPen = new Pen(Color.FromArgb(228, 174, 42), 2.2f) { StartCap = LineCap.Round, EndCap = LineCap.Round })
                    g.DrawBezier(tailPen, yx + 4, yy + 14, yx + 12, yy + 22, yx + 18, yy + 16, yx + 24, yy + 23);
                var yState = g.Save();
                g.TranslateTransform(yx, yy);
                g.RotateTransform(_yarnAngle * (float)(180.0 / Math.PI));
                using (var yarnBr = new SolidBrush(Color.FromArgb(234, 180, 44)))
                using (var yarnBorder = new Pen(Color.White, 3f))
                {
                    g.DrawEllipse(yarnBorder, -17, -17, 34, 34);
                    g.FillEllipse(yarnBr, -17, -17, 34, 34);
                }
                using (var strandPen = new Pen(Color.FromArgb(190, 134, 18), 1.4f))
                {
                    g.DrawArc(strandPen, -14, -10, 28, 20, 20, 140);
                    g.DrawArc(strandPen, -12, -14, 24, 26, 120, 140);
                    g.DrawArc(strandPen, -14, -6, 26, 18, 210, 130);
                }
                g.Restore(yState);
            }

            // Compact Mood & Status badge (top-left of Playground)
            string moodWord = _ctrl.Mood >= 85 ? "Ecstatic" : (_ctrl.Mood >= 60 ? "Playful" : "Sleepy");
            string statusTxt = "Mood " + _ctrl.Mood + "% (" + moodWord + ")";
            if (_ctrl.PartyMode) statusTxt += "  •  Party x3";
            if (_ctrl.PomodoroMinutes > 0 && _ctrl.PomodoroNextUtc != DateTime.MinValue)
            {
                int remMin = Math.Max(0, (int)Math.Ceiling((_ctrl.PomodoroNextUtc - DateTime.UtcNow).TotalMinutes));
                statusTxt += "  •  Break in " + remMin + "m";
            }
            using (var mf = new Font("Segoe UI", 8.2f, FontStyle.Bold))
            {
                SizeF szM = g.MeasureString(statusTxt, mf);
                var pillR = new Rectangle(16, 12, (int)Math.Ceiling(szM.Width) + 22, (int)Math.Ceiling(szM.Height) + 10);
                using (var bg = new SolidBrush(Color.FromArgb(245, 255, 255, 255)))
                using (var pen = new Pen(Color.FromArgb(215, 215, 213), 1f))
                using (var rp = RoundedRect(pillR, 12))
                using (var br = new SolidBrush(Color.FromArgb(38, 38, 42)))
                using (var sfM = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
                {
                    g.FillPath(bg, rp);
                    g.DrawPath(pen, rp);
                    g.DrawString(statusTxt, mf, br, pillR, sfM);
                }
            }

            if (_ctrl.IsBreakBannerActive)
            {
                string bTxt = "Break Time! " + _ctrl.BreakBannerText;
                using (var bf = new Font("Segoe UI", 8.6f, FontStyle.Bold))
                {
                    SizeF bs = g.MeasureString(bTxt, bf);
                    int bw = Math.Min(w - 40, (int)Math.Ceiling(bs.Width) + 28);
                    var brRect = new Rectangle((w - bw) / 2, 12, bw, (int)Math.Ceiling(bs.Height) + 12);
                    using (var bBg = new SolidBrush(Color.FromArgb(254, 240, 178)))
                    using (var bPen = new Pen(Color.FromArgb(224, 170, 32), 1.4f))
                    using (var bp = RoundedRect(brRect, 14))
                    using (var bTxtBr = new SolidBrush(Color.FromArgb(52, 36, 8)))
                    using (var sfBr = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
                    {
                        g.FillPath(bBg, bp);
                        g.DrawPath(bPen, bp);
                        g.DrawString(bTxt, bf, bTxtBr, brRect, sfBr);
                    }
                }
            }

            // Bottom 12-action Interactive Dock
            double sec = _studioClock.Elapsed.TotalSeconds;
            for (int i = 0; i < DockItems.Length; i++)
            {
                DockDef item = DockItems[i];
                Rectangle r = GetDockItemRect(i, w, h);
                float cx = r.X + r.Width * 0.5f;
                float cy = r.Y + 41f * _dpiScale;

                if (i == _dockHighlight)
                {
                    using (var padBr = new SolidBrush(Color.FromArgb(236, 192, 52)))
                        g.FillEllipse(padBr, cx - 23 * _dpiScale, cy - 8 * _dpiScale, 46 * _dpiScale, 15 * _dpiScale);
                }

                CatBreed nextBreed = (CatBreed)((((int)_ctrl.Appearance.Breed) + 1) % 12);
                CatAppearance itemApp = (i == 11) ? CatAppearance.FromBreed(nextBreed) : _ctrl.Appearance;
                string label = (i == 11) ? CatAppearance.GetBreedName(nextBreed) : item.Label;

                var meta = CatRig.GetMeta(item.Anim);
                float t = item.Progress.HasValue ? item.Progress.Value : (float)((sec / meta.DurationSeconds) % 1.0);
                var pose = CatRig.Evaluate(item.Anim, t);
                CatRenderer.Render(g, itemApp, pose, item.Angle, cx, cy, 14.5f * _dpiScale, i != _dockHighlight, false);

                if (i == 7)
                {
                    int bw = (int)(34 * _dpiScale), bh = (int)(14 * _dpiScale);
                    int bx = (int)(cx + 12 * _dpiScale), by = r.Y + (int)(2 * _dpiScale);
                    using (var bBr = new SolidBrush(Color.White))
                    using (var bPen = new Pen(Color.FromArgb(23, 23, 23), 1.3f))
                    using (var bPath = RoundedRect(new Rectangle(bx, by, bw, bh), (int)(7 * _dpiScale)))
                    using (var bFnt = new Font("Segoe UI", 6.2f, FontStyle.Bold))
                    using (var tBr = new SolidBrush(Color.FromArgb(23, 23, 23)))
                    using (var sfB = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
                    {
                        g.FillPath(bBr, bPath);
                        g.DrawPath(bPen, bPath);
                        g.DrawString("NEW!", bFnt, tBr, bx + bw * 0.5f, by + bh * 0.5f, sfB);
                    }
                }

                using (var lblFnt = new Font("Segoe UI", 8.2f, i == _dockHighlight ? FontStyle.Bold : FontStyle.Regular))
                using (var lblBr = new SolidBrush(Color.FromArgb(i == _dockHighlight ? 23 : 80, i == _dockHighlight ? 23 : 80, i == _dockHighlight ? 23 : 80)))
                using (var sf = new StringFormat { Alignment = StringAlignment.Center })
                    g.DrawString(label, lblFnt, lblBr, cx, r.Bottom - 18 * _dpiScale, sf);
            }
        }

        private void DrawDesktopFile(Graphics g, Point pt, string name)
        {
            var doc = new Rectangle(pt.X, pt.Y, 42, 52);
            using (var br = new SolidBrush(Color.FromArgb(250, 250, 250)))
            using (var pen = new Pen(Color.FromArgb(205, 205, 205), 1.2f))
            using (var p = RoundedRect(doc, 5))
            {
                g.FillPath(br, p);
                g.DrawPath(pen, p);
            }
            using (var lp = new Pen(Color.FromArgb(210, 210, 210), 1.5f))
            {
                g.DrawLine(lp, pt.X + 8, pt.Y + 14, pt.X + 34, pt.Y + 14);
                g.DrawLine(lp, pt.X + 8, pt.Y + 21, pt.X + 34, pt.Y + 21);
                g.DrawLine(lp, pt.X + 8, pt.Y + 28, pt.X + 26, pt.Y + 28);
            }
            using (var f = new Font("Segoe UI", 7.5f, FontStyle.Bold))
            using (var b = new SolidBrush(Color.FromArgb(140, 140, 140)))
                g.DrawString("TXT", f, b, pt.X + 11, pt.Y + 35);
            using (var f2 = new Font("Segoe UI", 8.5f))
            using (var b2 = new SolidBrush(Color.FromArgb(36, 36, 36)))
            using (var sf = new StringFormat { Alignment = StringAlignment.Center })
                g.DrawString(name, f2, b2, pt.X + 21, pt.Y + 56, sf);
        }

        private void DrawMiniWindow(Graphics g, Point pt, string title, string body)
        {
            float s = _dpiScale;
            int winW = (int)Math.Round(270 * s);
            int titleH = (int)Math.Round(28 * s);
            int padX = (int)Math.Round(16 * s);
            int topPad = (int)Math.Round(10 * s);
            int botPad = (int)Math.Round(16 * s);

            using (var bf = new Font("Segoe UI", 8.8f))
            {
                SizeF measured = g.MeasureString(body, bf, winW - padX * 2);
                int textH = (int)Math.Ceiling(measured.Height);
                int winH = Math.Max((int)Math.Round(160 * s), titleH + topPad + textH + botPad);
                var win = new Rectangle(pt.X, pt.Y, winW, winH);
                int radius = (int)Math.Round(10 * s);

                using (var sh = new SolidBrush(Color.FromArgb(24, 0, 0, 0)))
                using (var sp = RoundedRect(new Rectangle(win.X + 2, win.Y + 6, win.Width, win.Height), radius))
                    g.FillPath(sh, sp);
                using (var bg = new SolidBrush(Color.White))
                using (var pen = new Pen(Color.FromArgb(210, 210, 210), 1f))
                using (var p = RoundedRect(win, radius))
                {
                    g.FillPath(bg, p);
                    g.DrawPath(pen, p);
                }
                using (var tb = new SolidBrush(Color.FromArgb(244, 244, 244)))
                    g.FillRectangle(tb, win.X + 1, win.Y + 1, win.Width - 2, titleH);
                Color[] dots = { Color.FromArgb(255, 95, 86), Color.FromArgb(255, 189, 46), Color.FromArgb(39, 201, 63) };
                int dotSz = (int)Math.Round(10 * s);
                int dotGap = (int)Math.Round(16 * s);
                int dotY = win.Y + (titleH - dotSz) / 2;
                for (int i = 0; i < 3; i++)
                    using (var db = new SolidBrush(dots[i]))
                        g.FillEllipse(db, win.X + (int)Math.Round(12 * s) + i * dotGap, dotY, dotSz, dotSz);
                using (var tf = new Font("Segoe UI", 8.5f, FontStyle.Bold))
                using (var tbr = new SolidBrush(Color.FromArgb(40, 40, 40)))
                using (var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
                    g.DrawString(title, tf, tbr, new RectangleF(win.X, win.Y + 1, win.Width, titleH), sf);
                using (var bbr = new SolidBrush(Color.FromArgb(50, 50, 50)))
                    g.DrawString(body, bf, bbr, new RectangleF(win.X + padX, win.Y + titleH + topPad, win.Width - padX * 2, textH + 4));
            }
        }

        private void OnPlaygroundMouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left && e.Button != MouseButtons.Right) return;

            if (e.Button == MouseButtons.Left && _volumeOpen && _volTrackRect.Contains(e.Location))
            {
                _draggingVol = true;
                float ratio = 1f - Math.Max(0f, Math.Min(1f, (float)(e.Y - _volTrackRect.Y) / _volTrackRect.Height));
                _ctrl.SetVolume(ratio);
                _ctrl.TriggerMeow();
                _playgroundPanel.Invalidate();
                return;
            }

            int closeHit = (int)Math.Round(24 * _dpiScale);
            if (e.Button == MouseButtons.Left && _textWinPos.HasValue && new Rectangle(_textWinPos.Value.X + (int)(6 * _dpiScale), _textWinPos.Value.Y + (int)(4 * _dpiScale), closeHit, closeHit).Contains(e.Location))
            {
                _textWinPos = null; _playgroundPanel.Invalidate(); return;
            }
            if (e.Button == MouseButtons.Left && _infoWinPos.HasValue && new Rectangle(_infoWinPos.Value.X + (int)(6 * _dpiScale), _infoWinPos.Value.Y + (int)(4 * _dpiScale), closeHit, closeHit).Contains(e.Location))
            {
                _infoWinPos = null; _playgroundPanel.Invalidate(); return;
            }

            if (e.Button == MouseButtons.Left && _ctrl.ActiveToy == ToyMode.CardboardBox && Math.Abs(e.X - _boxPlaygroundPos.X) <= 36 && Math.Abs(e.Y - _boxPlaygroundPos.Y) <= 26)
            {
                _draggingBox = true;
                _boxDragOffset = new Point(e.X - _boxPlaygroundPos.X, e.Y - _boxPlaygroundPos.Y);
                return;
            }

            if (e.Button == MouseButtons.Left &&
                (_ctrl.ActiveToy == ToyMode.Butterfly || _ctrl.ActiveToy == ToyMode.PaperPlane ||
                 _ctrl.ActiveToy == ToyMode.ScratchPost || _ctrl.ActiveToy == ToyMode.FoodBowl) &&
                Math.Sqrt((e.X - _toyPlaygroundPos.X) * (e.X - _toyPlaygroundPos.X) + (e.Y - _toyPlaygroundPos.Y) * (e.Y - _toyPlaygroundPos.Y)) <= 38)
            {
                _draggingToyProp = true;
                _toyVelX = 0f;
                _toyVelY = 0f;
                _lastDragSampleSec = _studioClock.Elapsed.TotalSeconds;
                _toyDragOffset = new Point(e.X - _toyPlaygroundPos.X, e.Y - _toyPlaygroundPos.Y);
                if (_ctrl.ActiveToy == ToyMode.ScratchPost)
                {
                    CatSounds.PlayPop(_ctrl.EffectiveVolume);
                    _ctrl.AdjustMood(5);
                    _ctrl.TriggerOneShot(AnimationId.ScratchPost, 2.5);
                }
                else if (_ctrl.ActiveToy == ToyMode.FoodBowl)
                {
                    CatSounds.PlayPurr(_ctrl.EffectiveVolume);
                    _ctrl.AdjustMood(10);
                    _ctrl.TriggerOneShot(AnimationId.TreatNibble, 2.0);
                }
                return;
            }

            if (e.Button == MouseButtons.Left && _ctrl.ActiveToy == ToyMode.Yarn && Math.Sqrt((e.X - _yarnPos.X) * (e.X - _yarnPos.X) + (e.Y - _yarnPos.Y) * (e.Y - _yarnPos.Y)) <= 24)
            {
                _draggingYarn = true;
                _yarnVelX = 0f;
                _yarnVelY = 0f;
                _lastDragSampleSec = _studioClock.Elapsed.TotalSeconds;
                _yarnDragOffset = new Point(e.X - _yarnPos.X, e.Y - _yarnPos.Y);
                _dockHighlight = 4;
                Point scr = _playgroundPanel.PointToScreen(_yarnPos);
                _ctrl.SetYarnDragging(true, scr.X, scr.Y);
                return;
            }

            var fileRect = new Rectangle(_meowFilePos.X - 6, _meowFilePos.Y - 4, 56, 76);
            if (fileRect.Contains(e.Location))
            {
                if (e.Button == MouseButtons.Right)
                {
                    var menu = new ContextMenuStrip();
                    menu.Items.Add("Open", null, (s, ev) => { _textWinPos = new Point(90, 80); _playgroundPanel.Invalidate(); });
                    menu.Items.Add("Get Info", null, (s, ev) => { _infoWinPos = new Point(220, 110); _playgroundPanel.Invalidate(); });
                    menu.Items.Add("Duplicate", null, (s, ev) => { _copyFilePos = new Point(Math.Max(20, _meowFilePos.X - 110), _meowFilePos.Y + 26); _playgroundPanel.Invalidate(); });
                    menu.Show(_playgroundPanel, e.Location);
                    return;
                }
                _draggingFile = true;
                _fileDragOffset = new Point(e.X - _meowFilePos.X, e.Y - _meowFilePos.Y);
                return;
            }

            if (e.Button != MouseButtons.Left) return;

            int w = _playgroundPanel.ClientSize.Width, h = _playgroundPanel.ClientSize.Height;
            for (int i = 0; i < DockItems.Length; i++)
            {
                if (GetDockItemRect(i, w, h).Contains(e.Location))
                {
                    _dockHighlight = i;
                    switch (i)
                    {
                        case 0: _ctrl.TriggerMoveReset(); break;
                        case 1: CatSounds.PlayPop(_ctrl.EffectiveVolume); _ctrl.TriggerOneShot(AnimationId.LeftPaw); break;
                        case 2: CatSounds.PlayPop(_ctrl.EffectiveVolume); _ctrl.TriggerOneShot(AnimationId.RightPaw); break;
                        case 3: CatSounds.PlayTrill(_ctrl.EffectiveVolume); _ctrl.TriggerOneShot(AnimationId.BothPaws); break;
                        case 4:
                        {
                            var pm = CatRig.PlayAnimations[_dockPlayPreviewIdx % CatRig.PlayAnimations.Length];
                            _dockPlayPreviewIdx = (_dockPlayPreviewIdx + 1) % CatRig.PlayAnimations.Length;
                            if (pm.Id == AnimationId.BiscuitKnead || pm.Id == AnimationId.BunnyKick || pm.Id == AnimationId.Roll)
                                CatSounds.PlayPurr(_ctrl.EffectiveVolume);
                            else
                                CatSounds.PlayTrill(_ctrl.EffectiveVolume);
                            _ctrl.TriggerOneShot(pm.Id, Math.Max(1.8, pm.DurationSeconds));
                            break;
                        }
                        case 5: _ctrl.TriggerOneShot(AnimationId.Loading, 2.4); break;
                        case 6: CatSounds.PlayPurr(_ctrl.EffectiveVolume * 0.7f); _ctrl.TriggerOneShot(AnimationId.Roll, 1.1); break;
                        case 7: _volumeOpen = !_volumeOpen; _ctrl.TriggerMeow(); break;
                        case 8: CatSounds.PlayPurr(_ctrl.EffectiveVolume); _ctrl.TriggerOneShot(AnimationId.PurrTurn); break;
                        case 9: CatSounds.PlayMeow(_ctrl.EffectiveVolume, 1.18f); _ctrl.TriggerOneShot(AnimationId.SpinFall); break;
                        case 10: CatSounds.PlayPurr(_ctrl.EffectiveVolume * 0.7f); _ctrl.TriggerRest(); break;
                        case 11: _ctrl.CycleBreed(); CatSounds.PlayTrill(_ctrl.EffectiveVolume); break;
                    }
                    _playgroundPanel.Invalidate();
                    return;
                }
            }
        }

        private void OnPlaygroundMouseMove(object sender, MouseEventArgs e)
        {
            if (_draggingVol)
            {
                float ratio = 1f - Math.Max(0f, Math.Min(1f, (float)(e.Y - _volTrackRect.Y) / _volTrackRect.Height));
                _ctrl.SetVolume(ratio);
                _playgroundPanel.Invalidate();
            }
            if (_draggingBox)
            {
                int nx = Math.Max(40, Math.Min(_playgroundPanel.ClientSize.Width - 40, e.X - _boxDragOffset.X));
                int ny = Math.Max(50, Math.Min(_playgroundPanel.ClientSize.Height - 190, e.Y - _boxDragOffset.Y));
                _boxPlaygroundPos = new Point(nx, ny);
                Point scr = _playgroundPanel.PointToScreen(_boxPlaygroundPos);
                _ctrl.ActivateDesktopToy(ToyMode.CardboardBox, scr.X, scr.Y);
                _playgroundPanel.Invalidate();
            }
            if (_draggingToyProp)
            {
                int nx = Math.Max(34, Math.Min(_playgroundPanel.ClientSize.Width - 34, e.X - _toyDragOffset.X));
                int ny = Math.Max(36, Math.Min(_playgroundPanel.ClientSize.Height - 190, e.Y - _toyDragOffset.Y));
                double nowT = _studioClock.Elapsed.TotalSeconds;
                float dtSample = (float)Math.Max(0.012, nowT - _lastDragSampleSec);
                float svx = Math.Max(-1100f, Math.Min(1100f, (nx - _toyPlaygroundPos.X) / dtSample));
                float svy = Math.Max(-1100f, Math.Min(1100f, (ny - _toyPlaygroundPos.Y) / dtSample));
                _toyVelX = _toyVelX * 0.45f + svx * 0.55f;
                _toyVelY = _toyVelY * 0.45f + svy * 0.55f;
                _lastDragSampleSec = nowT;
                _toyPlaygroundPos = new Point(nx, ny);
                if (_ctrl.DesktopToyActive && _ctrl.DesktopToyKind == _ctrl.ActiveToy)
                {
                    Point scr = _playgroundPanel.PointToScreen(_toyPlaygroundPos);
                    _ctrl.UpdateToyChaseTarget(scr.X, scr.Y);
                }
                _playgroundPanel.Invalidate();
            }
            if (_draggingYarn)
            {
                int nx = Math.Max(30, Math.Min(_playgroundPanel.ClientSize.Width - 30, e.X - _yarnDragOffset.X));
                int ny = Math.Max(30, Math.Min(_playgroundPanel.ClientSize.Height - 190, e.Y - _yarnDragOffset.Y));
                double nowT = _studioClock.Elapsed.TotalSeconds;
                float dtSample = (float)Math.Max(0.012, nowT - _lastDragSampleSec);
                float svx = Math.Max(-1100f, Math.Min(1100f, (nx - _yarnPos.X) / dtSample));
                float svy = Math.Max(-1100f, Math.Min(1100f, (ny - _yarnPos.Y) / dtSample));
                _yarnVelX = _yarnVelX * 0.45f + svx * 0.55f;
                _yarnVelY = _yarnVelY * 0.45f + svy * 0.55f;
                _lastDragSampleSec = nowT;
                _yarnAngle += (nx - _yarnPos.X) * 0.06f;
                _yarnPos = new Point(nx, ny);
                Point scr = _playgroundPanel.PointToScreen(_yarnPos);
                _ctrl.SetYarnDragging(true, scr.X, scr.Y);
                _playgroundPanel.Invalidate();
            }
            if (_draggingFile)
            {
                int nx = Math.Max(16, Math.Min(_playgroundPanel.ClientSize.Width - 68, e.X - _fileDragOffset.X));
                int ny = Math.Max(12, Math.Min(_playgroundPanel.ClientSize.Height - 210, e.Y - _fileDragOffset.Y));
                _meowFilePos = new Point(nx, ny);
                _playgroundPanel.Invalidate();
            }
        }

        private void OnPlaygroundMouseUp(object sender, MouseEventArgs e)
        {
            if (_draggingBox)
            {
                _draggingBox = false;
                Point scr = _playgroundPanel.PointToScreen(_boxPlaygroundPos);
                _ctrl.ActivateDesktopToy(ToyMode.CardboardBox, scr.X, scr.Y);
            }
            if (_draggingToyProp)
            {
                _draggingToyProp = false;
                if (_ctrl.ActiveToy == ToyMode.PaperPlane && Math.Sqrt(_toyVelX * _toyVelX + _toyVelY * _toyVelY) < 40f)
                {
                    _toyVelX = -220f;
                    _toyVelY = -65f;
                }
                if (_ctrl.DesktopToyActive && _ctrl.DesktopToyKind == _ctrl.ActiveToy)
                    _ctrl.SetDesktopToyVelocity(_toyVelX, _toyVelY);
            }
            if (_draggingYarn)
            {
                _draggingYarn = false;
                Point scr = _playgroundPanel.PointToScreen(_yarnPos);
                _ctrl.ReleaseYarnAt(scr.X, scr.Y);
            }
            _draggingFile = false;
            _draggingVol = false;
        }

        private void OnPlaygroundDoubleClick(object sender, MouseEventArgs e)
        {
            if (new Rectangle(_meowFilePos.X - 6, _meowFilePos.Y - 4, 56, 76).Contains(e.Location))
            {
                _textWinPos = new Point(90, 80);
                _playgroundPanel.Invalidate();
            }
        }

        // ---------------- CUSTOMIZE STUDIO TAB ----------------
        private Button MakeStylePill(string label, Action onClick)
        {
            var b = MakeSmallBtn(label, onClick);
            b.Font = new Font("Segoe UI", 8.2f, FontStyle.Bold);
            b.Padding = new Padding((int)(7 * _dpiScale), (int)(3 * _dpiScale), (int)(7 * _dpiScale), (int)(3 * _dpiScale));
            b.Margin = new Padding((int)(2 * _dpiScale));
            return b;
        }

        private Panel MakeColorRow(string label, Func<Color> getter, Action<Color> setter, List<Action> refreshers)
        {
            var row = new FlowLayoutPanel
            {
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                WrapContents = true,
                Margin = new Padding(0, 2, 0, 4),
                BackColor = Color.Transparent
            };
            var lbl = new Label
            {
                Text = label,
                UseMnemonic = false,
                Width = (int)(112 * _dpiScale),
                Height = (int)(24 * _dpiScale),
                TextAlign = ContentAlignment.MiddleLeft,
                Font = new Font("Segoe UI", 8.4f, FontStyle.Bold),
                ForeColor = Color.FromArgb(48, 48, 52),
                Margin = new Padding(0, 2, 4, 2)
            };
            row.Controls.Add(lbl);

            var swatchButtons = new List<Panel>();
            for (int i = 0; i < CuratedSwatches.Length; i++)
            {
                Color swCol = CuratedSwatches[i];
                var sw = new Panel
                {
                    Size = new Size((int)(20 * _dpiScale), (int)(20 * _dpiScale)),
                    Margin = new Padding(2, 3, 2, 3),
                    BackColor = swCol,
                    Cursor = Cursors.Hand,
                    Tag = swCol
                };
                sw.Paint += (s, ev) =>
                {
                    Color cur = getter();
                    bool sel = cur.R == swCol.R && cur.G == swCol.G && cur.B == swCol.B;
                    if (sel)
                    {
                        using (var p = new Pen(Color.FromArgb(20, 20, 24), 2.2f))
                            ev.Graphics.DrawRectangle(p, 1, 1, sw.Width - 3, sw.Height - 3);
                    }
                    else
                    {
                        using (var p = new Pen(Color.FromArgb(180, 180, 180), 1f))
                            ev.Graphics.DrawRectangle(p, 0, 0, sw.Width - 1, sw.Height - 1);
                    }
                };
                sw.Click += (s, e) =>
                {
                    _ctrl.UpdateAppearance(_ => setter(swCol));
                    if (_refreshCustomControls != null) _refreshCustomControls();
                };
                swatchButtons.Add(sw);
                row.Controls.Add(sw);
            }

            var pickBtn = MakeStylePill("Custom...", () =>
            {
                using (var dlg = new ColorDialog { Color = getter(), FullOpen = true, AnyColor = true })
                {
                    if (dlg.ShowDialog(this) == DialogResult.OK)
                    {
                        Color picked = dlg.Color;
                        _ctrl.UpdateAppearance(_ => setter(picked));
                        if (_refreshCustomControls != null) _refreshCustomControls();
                    }
                }
            });
            pickBtn.Margin = new Padding(6, 1, 0, 1);
            row.Controls.Add(pickBtn);

            refreshers.Add(() =>
            {
                pickBtn.BackColor = Color.FromArgb(248, 248, 248);
                foreach (var sb in swatchButtons) sb.Invalidate();
            });
            return row;
        }

        private Panel MakeEnumRow<T>(string label, T[] values, string[] names, Func<T> getter, Action<T> setter, List<Action> refreshers)
        {
            var row = new FlowLayoutPanel
            {
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                WrapContents = true,
                Margin = new Padding(0, 2, 0, 4),
                BackColor = Color.Transparent
            };
            var lbl = new Label
            {
                Text = label,
                UseMnemonic = false,
                Width = (int)(112 * _dpiScale),
                Height = (int)(26 * _dpiScale),
                TextAlign = ContentAlignment.MiddleLeft,
                Font = new Font("Segoe UI", 8.4f, FontStyle.Bold),
                ForeColor = Color.FromArgb(48, 48, 52),
                Margin = new Padding(0, 2, 4, 2)
            };
            row.Controls.Add(lbl);

            var btns = new List<Button>();
            for (int i = 0; i < values.Length; i++)
            {
                T val = values[i];
                var b = MakeStylePill(names[i], () =>
                {
                    _ctrl.UpdateAppearance(_ => setter(val));
                    if (_refreshCustomControls != null) _refreshCustomControls();
                });
                b.Tag = val;
                btns.Add(b);
                row.Controls.Add(b);
            }
            refreshers.Add(() =>
            {
                T cur = getter();
                Color gold = Color.FromArgb(236, 192, 52);
                Color idle = Color.FromArgb(248, 248, 248);
                foreach (var b in btns)
                    b.BackColor = EqualityComparer<T>.Default.Equals((T)b.Tag, cur) ? gold : idle;
            });
            return row;
        }

        private Label MakeSectionHeader(string text)
        {
            return new Label
            {
                Text = text,
                UseMnemonic = false,
                AutoSize = true,
                Font = new Font("Segoe UI", 10f, FontStyle.Bold),
                ForeColor = Color.FromArgb(24, 24, 26),
                Margin = new Padding(0, 10, 0, 4)
            };
        }

        private void BuildCustomizeTab()
        {
            _customPanel = new Panel { Dock = DockStyle.Fill, BackColor = Color.FromArgb(239, 239, 239), Padding = new Padding((int)(16 * _dpiScale), (int)(10 * _dpiScale), (int)(16 * _dpiScale), (int)(12 * _dpiScale)) };

            // Left Preview Column
            var leftCol = new Panel { Dock = DockStyle.Left, Width = (int)(310 * _dpiScale), BackColor = Color.White, Padding = new Padding((int)(12 * _dpiScale)) };
            _customStage = new PictureBox { Dock = DockStyle.Top, Height = (int)(265 * _dpiScale), BackColor = Color.FromArgb(245, 245, 243), Cursor = Cursors.SizeWE };
            _customStage.MouseDown += (s, e) => { if (e.Button == MouseButtons.Left) { _draggingPreview = true; _dragPreviewLastX = e.X; } };
            _customStage.MouseMove += (s, e) =>
            {
                if (_draggingPreview)
                {
                    _customPreviewAngle += (e.X - _dragPreviewLastX) * 0.022f;
                    _dragPreviewLastX = e.X;
                    _customStage.Invalidate();
                }
            };
            _customStage.MouseUp += (s, e) => { _draggingPreview = false; };
            _customStage.DoubleClick += (s, e) => { _ctrl.TriggerMeow(); };
            _customStage.Paint += (s, ev) =>
            {
                Graphics g = ev.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                float cx = _customStage.Width * 0.5f;
                float cy = _customStage.Height * 0.72f;
                float sc = Math.Min(68f * _dpiScale, _customStage.Width * 0.22f);
                using (var disc = new SolidBrush(Color.FromArgb(228, 228, 224)))
                    g.FillEllipse(disc, cx - sc * 1.85f, cy - sc * 0.42f, sc * 3.7f, sc * 1.05f);
                var meta = CatRig.GetMeta(_customPreviewAnim);
                float t = (float)((_studioClock.Elapsed.TotalSeconds / meta.DurationSeconds) % 1.0);
                var pose = CatRig.Evaluate(_customPreviewAnim, t);
                CatRenderer.Render(g, _ctrl.EffectiveAppearance, pose, _customPreviewAngle, cx, cy, sc, true, false);
                using (var hf = new Font("Segoe UI", 8f))
                using (var hb = new SolidBrush(Color.FromArgb(125, 125, 128)))
                using (var sf = new StringFormat { Alignment = StringAlignment.Center })
                    g.DrawString("Drag left/right to rotate 360° • Double-click to meow", hf, hb, cx, _customStage.Height - 18 * _dpiScale, sf);
            };

            _customSummaryLbl = new Label { Dock = DockStyle.Top, Height = (int)(32 * _dpiScale), TextAlign = ContentAlignment.MiddleCenter, Font = new Font("Segoe UI", 9.5f, FontStyle.Bold), ForeColor = Color.FromArgb(24, 24, 26) };

            var previewActs = new FlowLayoutPanel { Dock = DockStyle.Top, AutoSize = true, WrapContents = true, Padding = new Padding(0, 4, 0, 6) };
            AnimationId[] qAnims = { AnimationId.Sit, AnimationId.Walk, AnimationId.Run, AnimationId.Stretch, AnimationId.BothPaws, AnimationId.PurrTurn, AnimationId.YarnPounce, AnimationId.BunnyKick, AnimationId.BiscuitKnead, AnimationId.Zoomies, AnimationId.ScratchPost, AnimationId.BreakWave };
            string[] qNames = { "Sit", "Walk", "Run", "Drag Stretch", "Jump", "Purr", "Pounce", "Bunny Kick", "Biscuits", "Zoomies", "Scratch Post", "Break Wave" };
            var refreshers = new List<Action>();
            var actBtns = new List<Button>();
            for (int i = 0; i < qAnims.Length; i++)
            {
                AnimationId qa = qAnims[i];
                var ab = MakeStylePill(qNames[i], () =>
                {
                    _customPreviewAnim = qa;
                    if (qa == AnimationId.PurrTurn || qa == AnimationId.BiscuitKnead || qa == AnimationId.BunnyKick) CatSounds.PlayPurr(_ctrl.EffectiveVolume);
                    else if (qa == AnimationId.BothPaws || qa == AnimationId.YarnPounce || qa == AnimationId.Zoomies) CatSounds.PlayTrill(_ctrl.EffectiveVolume);
                    if (_refreshCustomControls != null) _refreshCustomControls();
                });
                ab.Tag = qa;
                actBtns.Add(ab);
                previewActs.Controls.Add(ab);
            }
            refreshers.Add(() =>
            {
                Color gold = Color.FromArgb(236, 192, 52);
                Color idle = Color.FromArgb(245, 245, 243);
                foreach (var ab in actBtns) ab.BackColor = ((AnimationId)ab.Tag == _customPreviewAnim) ? gold : idle;
                _customSummaryLbl.Text = CatAppearance.GetBreedName(_ctrl.Appearance.Breed);
            });

            var utilityRow = new FlowLayoutPanel { Dock = DockStyle.Top, AutoSize = true, Padding = new Padding(0, 4, 0, 0) };
            var btnRand = MakeStylePill("Randomize Style", () =>
            {
                var rng = new Random();
                var b = (CatBreed)rng.Next(12);
                var next = CatAppearance.FromBreed(b);
                next.EyeColor = CuratedSwatches[rng.Next(CuratedSwatches.Length)];
                next.SockStyle = (SockStyle)rng.Next(5);
                next.SockColor = CuratedSwatches[rng.Next(CuratedSwatches.Length)];
                next.DressStyle = (DressStyle)rng.Next(6);
                next.DressColor = CuratedSwatches[rng.Next(CuratedSwatches.Length)];
                next.DressTrimColor = Color.White;
                next.CollarStyle = (CollarStyle)rng.Next(5);
                next.CollarColor = CuratedSwatches[rng.Next(CuratedSwatches.Length)];
                next.BellStyle = (BellStyle)rng.Next(4);
                next.HatStyle = (HatStyle)rng.Next(6);
                next.HatColor = CuratedSwatches[rng.Next(CuratedSwatches.Length)];
                _ctrl.UpdateAppearance(a =>
                {
                    a.Breed = next.Breed; a.Pattern = next.Pattern; a.EarStyle = next.EarStyle;
                    a.PrimaryColor = next.PrimaryColor; a.SecondaryColor = next.SecondaryColor; a.PatchColor = next.PatchColor;
                    a.EyeColor = next.EyeColor; a.UseEyeRim = next.UseEyeRim; a.EyeRimColor = next.EyeRimColor; a.NoseColor = next.NoseColor;
                    a.SockStyle = next.SockStyle; a.SockColor = next.SockColor;
                    a.DressStyle = next.DressStyle; a.DressColor = next.DressColor; a.DressTrimColor = next.DressTrimColor;
                    a.CollarStyle = next.CollarStyle; a.CollarColor = next.CollarColor;
                    a.BellStyle = next.BellStyle; a.BellColor = next.BellColor;
                    a.HatStyle = next.HatStyle; a.HatColor = next.HatColor;
                });
                CatSounds.PlayTrill(_ctrl.EffectiveVolume);
                if (_refreshCustomControls != null) _refreshCustomControls();
            });
            var btnReset = MakeStylePill("Reset Breed", () =>
            {
                _ctrl.SetBreed(_ctrl.Appearance.Breed);
                if (_refreshCustomControls != null) _refreshCustomControls();
            });
            utilityRow.Controls.AddRange(new Control[] { btnRand, btnReset });

            leftCol.Controls.Add(utilityRow);
            leftCol.Controls.Add(previewActs);
            leftCol.Controls.Add(_customSummaryLbl);
            leftCol.Controls.Add(_customStage);

            // Right Scrollable Customization Controls
            _customRightScroll = new Panel { Dock = DockStyle.Fill, AutoScroll = true, BackColor = Color.FromArgb(239, 239, 239), Padding = new Padding((int)(16 * _dpiScale), 0, (int)(10 * _dpiScale), (int)(16 * _dpiScale)) };
            var stack = new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink
            };

            stack.Controls.Add(MakeSectionHeader("0. Saved Wardrobe & Share Code (CAT1)"));
            var profileWrap = new FlowLayoutPanel { AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink, WrapContents = true, Margin = new Padding(0, 0, 0, 4) };
            Action rebuildProfiles = null;
            rebuildProfiles = () =>
            {
                profileWrap.Controls.Clear();
                for (int i = 0; i < _ctrl.SavedProfiles.Count; i++)
                {
                    int idx = i;
                    var prof = _ctrl.SavedProfiles[idx];
                    var pb = MakeStylePill(prof.Name, () =>
                    {
                        _ctrl.LoadProfile(idx);
                        if (_refreshCustomControls != null) _refreshCustomControls();
                    });
                    pb.BackColor = Color.White;
                    profileWrap.Controls.Add(pb);

                    var delBtn = MakeStylePill("×", () =>
                    {
                        _ctrl.DeleteProfile(idx);
                        rebuildProfiles();
                    });
                    delBtn.BackColor = Color.FromArgb(245, 224, 224);
                    delBtn.ForeColor = Color.FromArgb(145, 30, 30);
                    delBtn.Margin = new Padding(0, 2, 6, 2);
                    profileWrap.Controls.Add(delBtn);
                }
                var saveBtn = MakeStylePill("+ Save Current", () =>
                {
                    string name = PromptDialog("Save Cat Wardrobe", "Enter a name for this preset:", CatAppearance.GetBreedName(_ctrl.Appearance.Breed));
                    if (!string.IsNullOrEmpty(name))
                    {
                        _ctrl.SaveProfile(name);
                        rebuildProfiles();
                    }
                });
                saveBtn.BackColor = Color.FromArgb(236, 192, 52);
                profileWrap.Controls.Add(saveBtn);

                var copyBtn = MakeStylePill("Copy Share Code", () =>
                {
                    try { Clipboard.SetText(_ctrl.Appearance.EncodeShareCode(_ctrl.TrailStyle, _ctrl.VoicePack)); } catch { }
                    MessageBox.Show(this, "Copied CAT1 share code to clipboard! Paste it in the Web Studio or share with friends.", "Cat Cursor", MessageBoxButtons.OK, MessageBoxIcon.Information);
                });
                profileWrap.Controls.Add(copyBtn);

                var importBtn = MakeStylePill("Import Code", () =>
                {
                    string code = PromptDialog("Import Cat Share Code", "Paste a CAT1:... code below:", "");
                    if (!string.IsNullOrEmpty(code))
                    {
                        if (_ctrl.ApplyShareCode(code))
                        {
                            if (_refreshCustomControls != null) _refreshCustomControls();
                            CatSounds.PlayTrill(_ctrl.EffectiveVolume);
                        }
                        else
                        {
                            MessageBox.Show(this, "Invalid CAT1 share code.", "Cat Cursor", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                    }
                });
                profileWrap.Controls.Add(importBtn);
            };
            rebuildProfiles();
            stack.Controls.Add(profileWrap);

            stack.Controls.Add(MakeSectionHeader("1. Choose Famous Breed (12)"));
            var breedFlow = new FlowLayoutPanel { AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink, WrapContents = true, MaximumSize = new Size((int)(620 * _dpiScale), 0), Margin = new Padding(0, 0, 0, 6) };
            var breedBtns = new List<Button>();
            for (int i = 0; i < 12; i++)
            {
                CatBreed br = (CatBreed)i;
                var preset = CatAppearance.FromBreed(br);
                var bb = MakeStylePill("  " + CatAppearance.GetBreedName(br), () =>
                {
                    _ctrl.SetBreed(br);
                    CatSounds.PlayMeow(_ctrl.EffectiveVolume, 1.05f);
                    if (_refreshCustomControls != null) _refreshCustomControls();
                });
                bb.Width = (int)(142 * _dpiScale);
                bb.Height = (int)(32 * _dpiScale);
                bb.TextAlign = ContentAlignment.MiddleLeft;
                bb.Padding = new Padding((int)(24 * _dpiScale), 2, 4, 2);
                bb.Tag = br;
                bb.Paint += (s, ev) =>
                {
                    ev.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                    int ds = (int)(13 * _dpiScale);
                    int dy = (bb.Height - ds) / 2;
                    using (var swB = new SolidBrush(preset.PrimaryColor))
                    using (var swP = new Pen(Color.FromArgb(140, 140, 140), 1f))
                    {
                        ev.Graphics.FillEllipse(swB, (int)(7 * _dpiScale), dy, ds, ds);
                        ev.Graphics.DrawEllipse(swP, (int)(7 * _dpiScale), dy, ds, ds);
                    }
                };
                breedBtns.Add(bb);
                breedFlow.Controls.Add(bb);
            }
            refreshers.Add(() =>
            {
                Color gold = Color.FromArgb(236, 192, 52);
                Color idle = Color.White;
                foreach (var bb in breedBtns) bb.BackColor = ((CatBreed)bb.Tag == _ctrl.Appearance.Breed) ? gold : idle;
            });
            stack.Controls.Add(breedFlow);

            stack.Controls.Add(MakeSectionHeader("2. Fur, Skin & Eyes"));
            stack.Controls.Add(MakeEnumRow("Coat Pattern",
                new[] { CoatPattern.Solid, CoatPattern.Tabby, CoatPattern.Tuxedo, CoatPattern.SiamesePoint, CoatPattern.Calico, CoatPattern.BengalSpots, CoatPattern.SphynxSkin, CoatPattern.CowSpots, CoatPattern.Tortoiseshell, CoatPattern.Rosettes },
                new[] { "Solid", "Tabby", "Tuxedo", "Points", "Calico", "Bengal", "Sphynx", "Cow Spots", "Tortoiseshell", "Rosettes" },
                () => _ctrl.Appearance.Pattern, v => _ctrl.Appearance.Pattern = v, refreshers));
            stack.Controls.Add(MakeEnumRow("Ear Shape",
                new[] { EarStyle.Classic, EarStyle.Folded, EarStyle.Tufted, EarStyle.LargeFlared },
                new[] { "Classic", "Folded", "Tufted", "Large" },
                () => _ctrl.Appearance.EarStyle, v => _ctrl.Appearance.EarStyle = v, refreshers));
            stack.Controls.Add(MakeColorRow("Fur / Skin", () => _ctrl.Appearance.PrimaryColor, c => _ctrl.Appearance.PrimaryColor = c, refreshers));
            stack.Controls.Add(MakeColorRow("Markings", () => _ctrl.Appearance.SecondaryColor, c => _ctrl.Appearance.SecondaryColor = c, refreshers));
            stack.Controls.Add(MakeColorRow("Belly / Accent", () => _ctrl.Appearance.PatchColor, c => _ctrl.Appearance.PatchColor = c, refreshers));
            stack.Controls.Add(MakeColorRow("Eye Color", () => _ctrl.Appearance.EyeColor, c => _ctrl.Appearance.EyeColor = c, refreshers));
            stack.Controls.Add(MakeEnumRow("Eye Ring",
                new[] { false, true },
                new[] { "Classic Iris", "Outer White Rim" },
                () => _ctrl.Appearance.UseEyeRim, v => _ctrl.Appearance.UseEyeRim = v, refreshers));
            stack.Controls.Add(MakeColorRow("Nose / Inner Ear", () => _ctrl.Appearance.NoseColor, c => _ctrl.Appearance.NoseColor = c, refreshers));
            stack.Controls.Add(MakeEnumRow("Ear & Tail Tips",
                new[] { false, true },
                new[] { "Match Coat", "Custom Tip Colors" },
                () => _ctrl.Appearance.UseTipColors, v => _ctrl.Appearance.UseTipColors = v, refreshers));
            stack.Controls.Add(MakeColorRow("Ear Tip Color", () => _ctrl.Appearance.EarTipColor, c => _ctrl.Appearance.EarTipColor = c, refreshers));
            stack.Controls.Add(MakeColorRow("Tail Tip Color", () => _ctrl.Appearance.TailTipColor, c => _ctrl.Appearance.TailTipColor = c, refreshers));

            stack.Controls.Add(MakeSectionHeader("3. Feet Socks & Cute Outfits"));
            stack.Controls.Add(MakeEnumRow("Feet Socks",
                new[] { SockStyle.None, SockStyle.FrontPaws, SockStyle.BackPaws, SockStyle.AllFour, SockStyle.StripedKnee },
                new[] { "None", "Front", "Back", "All 4 Paws", "Striped High" },
                () => _ctrl.Appearance.SockStyle, v => _ctrl.Appearance.SockStyle = v, refreshers));
            stack.Controls.Add(MakeColorRow("Sock Color", () => _ctrl.Appearance.SockColor, c => _ctrl.Appearance.SockColor = c, refreshers));

            stack.Controls.Add(MakeEnumRow("Cute Outfit",
                new[]
                {
                    DressStyle.None, DressStyle.MaidDress, DressStyle.CozySweater, DressStyle.PrincessTutu,
                    DressStyle.SailorSuit, DressStyle.WizardCape, DressStyle.AngelWings, DressStyle.MiniBackpack,
                    DressStyle.CozyHoodie, DressStyle.Overalls, DressStyle.PumpkinSuit
                },
                new[]
                {
                    "None", "Maid Dress", "Sweater", "Princess Tutu", "Sailor", "Wizard Cape",
                    "Angel Wings", "Backpack", "Hoodie", "Overalls", "Pumpkin"
                },
                () => _ctrl.Appearance.DressStyle, v => _ctrl.Appearance.DressStyle = v, refreshers));
            stack.Controls.Add(MakeColorRow("Dress Color", () => _ctrl.Appearance.DressColor, c => _ctrl.Appearance.DressColor = c, refreshers));
            stack.Controls.Add(MakeColorRow("Dress Trim", () => _ctrl.Appearance.DressTrimColor, c => _ctrl.Appearance.DressTrimColor = c, refreshers));

            stack.Controls.Add(MakeSectionHeader("4. Collars, Bells & Head Accessories"));
            stack.Controls.Add(MakeEnumRow("Collar",
                new[] { CollarStyle.None, CollarStyle.Classic, CollarStyle.Studded, CollarStyle.RibbonBow, CollarStyle.CozyScarf, CollarStyle.FlowerLei, CollarStyle.Necktie, CollarStyle.PearlNecklace },
                new[] { "None", "Classic", "Studded", "Bowtie", "Scarf", "Flower Lei", "Necktie", "Pearls" },
                () => _ctrl.Appearance.CollarStyle, v => _ctrl.Appearance.CollarStyle = v, refreshers));
            stack.Controls.Add(MakeColorRow("Collar Color", () => _ctrl.Appearance.CollarColor, c => _ctrl.Appearance.CollarColor = c, refreshers));

            stack.Controls.Add(MakeEnumRow("Bell / Charm",
                new[] { BellStyle.None, BellStyle.GoldBell, BellStyle.HeartTag, BellStyle.StarCharm, BellStyle.SushiCharm, BellStyle.FishTag, BellStyle.CloverTag },
                new[] { "None", "Jingle Bell", "Heart Tag", "Star Charm", "Sushi", "Fish Tag", "Clover" },
                () => _ctrl.Appearance.BellStyle, v => _ctrl.Appearance.BellStyle = v, refreshers));
            stack.Controls.Add(MakeColorRow("Bell Color", () => _ctrl.Appearance.BellColor, c => _ctrl.Appearance.BellColor = c, refreshers));

            stack.Controls.Add(MakeEnumRow("Head Extra",
                new[]
                {
                    HatStyle.None, HatStyle.HeadBow, HatStyle.TinyCrown, HatStyle.Beret, HatStyle.FlowerClip, HatStyle.RoundGlasses,
                    HatStyle.WitchHat, HatStyle.Halo, HatStyle.Headphones, HatStyle.Monocle, HatStyle.SantaHat, HatStyle.PumpkinHat, HatStyle.StrawHat, HatStyle.BunnyEars
                },
                new[]
                {
                    "None", "Bow", "Crown", "Beret", "Flower", "Glasses",
                    "Witch Hat", "Halo", "Headphones", "Monocle", "Santa Hat", "Pumpkin", "Straw Hat", "Bunny Ears"
                },
                () => _ctrl.Appearance.HatStyle, v => _ctrl.Appearance.HatStyle = v, refreshers));
            stack.Controls.Add(MakeEnumRow("Mood Aura",
                new[] { AuraStyle.None, AuraStyle.SparkleStars, AuraStyle.SleepyMoon, AuraStyle.RainCloud, AuraStyle.LoveHearts, AuraStyle.AutumnLeaves },
                new[] { "None", "Sparkle Stars", "Sleepy Moon", "Rain Cloud", "Love Hearts", "Autumn Leaves" },
                () => _ctrl.Appearance.AuraStyle, v => _ctrl.Appearance.AuraStyle = v, refreshers));
            stack.Controls.Add(MakeColorRow("Accessory Color", () => _ctrl.Appearance.HatColor, c => _ctrl.Appearance.HatColor = c, refreshers));

            stack.Controls.Add(MakeSectionHeader("5. Trails, Voice & Desktop Behavior"));
            var trailRow = new FlowLayoutPanel { AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink, WrapContents = true, Margin = new Padding(0, 2, 0, 4) };
            trailRow.Controls.Add(new Label { Text = "Cursor Trail", UseMnemonic = false, Width = (int)(112 * _dpiScale), Height = (int)(26 * _dpiScale), TextAlign = ContentAlignment.MiddleLeft, Font = new Font("Segoe UI", 8.4f, FontStyle.Bold), ForeColor = Color.FromArgb(48, 48, 52) });
            var trailBtns = new List<Button>();
            TrailStyle[] tVals = { TrailStyle.None, TrailStyle.PawPrints, TrailStyle.Sparkles, TrailStyle.Hearts, TrailStyle.Blossoms };
            string[] tNames = { "None", "Paw Prints", "Sparkles", "Hearts", "Blossoms" };
            for (int i = 0; i < tVals.Length; i++)
            {
                TrailStyle tv = tVals[i];
                var tb = MakeStylePill(tNames[i], () => { _ctrl.SetTrailStyle(tv); if (_refreshCustomControls != null) _refreshCustomControls(); });
                tb.Tag = tv;
                trailBtns.Add(tb);
                trailRow.Controls.Add(tb);
            }
            refreshers.Add(() =>
            {
                Color gold = Color.FromArgb(236, 192, 52), idle = Color.FromArgb(248, 248, 248);
                foreach (var tb in trailBtns) tb.BackColor = ((TrailStyle)tb.Tag == _ctrl.TrailStyle) ? gold : idle;
            });
            stack.Controls.Add(trailRow);

            var voiceRow = new FlowLayoutPanel { AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink, WrapContents = true, Margin = new Padding(0, 2, 0, 4) };
            voiceRow.Controls.Add(new Label { Text = "Cat Voice", UseMnemonic = false, Width = (int)(112 * _dpiScale), Height = (int)(26 * _dpiScale), TextAlign = ContentAlignment.MiddleLeft, Font = new Font("Segoe UI", 8.4f, FontStyle.Bold), ForeColor = Color.FromArgb(48, 48, 52) });
            var voiceBtns = new List<Button>();
            VoicePack[] vVals = { VoicePack.Classic, VoicePack.Kitten, VoicePack.Chonky, VoicePack.TrillOnly, VoicePack.Silent };
            string[] vNames = { "Classic", "Kitten", "Chonky Purr", "Trill Only", "Silent" };
            for (int i = 0; i < vVals.Length; i++)
            {
                VoicePack vp = vVals[i];
                var vb = MakeStylePill(vNames[i], () => { _ctrl.SetVoicePack(vp); CatSounds.PlayMeow(_ctrl.EffectiveVolume); if (_refreshCustomControls != null) _refreshCustomControls(); });
                vb.Tag = vp;
                voiceBtns.Add(vb);
                voiceRow.Controls.Add(vb);
            }
            var volLbl = new Label { Text = "Volume:", AutoSize = true, Font = new Font("Segoe UI", 8.3f, FontStyle.Bold), Margin = new Padding(10, 6, 2, 0) };
            var volSlider = new SizeSliderControl(_dpiScale) { MinVal = 0f, MaxVal = 1f, Value = _ctrl.Volume };
            volSlider.ValueChanged += v => { _ctrl.SetVolume(v); if (_refreshCustomControls != null) _refreshCustomControls(); };
            voiceRow.Controls.Add(volLbl);
            voiceRow.Controls.Add(volSlider);
            refreshers.Add(() =>
            {
                Color gold = Color.FromArgb(236, 192, 52), idle = Color.FromArgb(248, 248, 248);
                foreach (var vb in voiceBtns) vb.BackColor = ((VoicePack)vb.Tag == _ctrl.VoicePack) ? gold : idle;
                volSlider.Value = _ctrl.Muted ? 0f : _ctrl.Volume;
            });
            stack.Controls.Add(voiceRow);

            var behavRow = new FlowLayoutPanel { AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink, WrapContents = true, Margin = new Padding(0, 4, 0, 4) };
            var btnTod = MakeStylePill("Time-of-Day Mood: On", () => { _ctrl.SetRespectTimeOfDay(!_ctrl.RespectTimeOfDay); if (_refreshCustomControls != null) _refreshCustomControls(); });
            var btnBuddy2 = MakeStylePill("Taskbar Buddy: Off", () => { _ctrl.SetShowBuddy(!_ctrl.ShowBuddy); if (_refreshCustomControls != null) _refreshCustomControls(); });
            var btnFs = MakeStylePill("Pause Fullscreen: On", () => { _ctrl.SetAutoPauseFullscreen(!_ctrl.AutoPauseFullscreen); if (_refreshCustomControls != null) _refreshCustomControls(); });
            var btnSeason = MakeStylePill("Seasonal Auto-Dress: Off", () => { _ctrl.SetSeasonalAutoDress(!_ctrl.SeasonalAutoDress); if (_refreshCustomControls != null) _refreshCustomControls(); });
            var btnAsmr = MakeStylePill("Purr ASMR Loop: Off", () => { _ctrl.SetPurrAsmr(!_ctrl.PurrAsmr); if (_refreshCustomControls != null) _refreshCustomControls(); });
            var btnParty = MakeStylePill("Party Mode (3 Cats): Off", () => { _ctrl.SetPartyMode(!_ctrl.PartyMode); if (_refreshCustomControls != null) _refreshCustomControls(); });
            var btnPomoOff = MakeStylePill("Break: Off", () => { _ctrl.SetPomodoroMinutes(0); if (_refreshCustomControls != null) _refreshCustomControls(); });
            var btnPomo25 = MakeStylePill("25m", () => { _ctrl.SetPomodoroMinutes(25); if (_refreshCustomControls != null) _refreshCustomControls(); });
            var btnPomo50 = MakeStylePill("50m", () => { _ctrl.SetPomodoroMinutes(50); if (_refreshCustomControls != null) _refreshCustomControls(); });
            var btnBreakNow = MakeStylePill("Break Now", () => { _ctrl.TriggerPomodoroBreak(); });
            behavRow.Controls.AddRange(new Control[] { btnTod, btnBuddy2, btnFs, btnSeason, btnAsmr, btnParty, btnPomoOff, btnPomo25, btnPomo50, btnBreakNow });
            refreshers.Add(() =>
            {
                Color gold = Color.FromArgb(236, 192, 52), idle = Color.FromArgb(248, 248, 248);
                btnTod.Text = _ctrl.RespectTimeOfDay ? "Time-of-Day Mood: On" : "Time-of-Day Mood: Off";
                btnTod.BackColor = _ctrl.RespectTimeOfDay ? gold : idle;
                btnBuddy2.Text = _ctrl.ShowBuddy ? "Taskbar Buddy: On" : "Taskbar Buddy: Off";
                btnBuddy2.BackColor = _ctrl.ShowBuddy ? gold : idle;
                btnFs.Text = _ctrl.AutoPauseFullscreen ? "Pause Fullscreen: On" : "Pause Fullscreen: Off";
                btnFs.BackColor = _ctrl.AutoPauseFullscreen ? gold : idle;
                btnSeason.Text = _ctrl.SeasonalAutoDress ? "Seasonal Auto-Dress: On" : "Seasonal Auto-Dress: Off";
                btnSeason.BackColor = _ctrl.SeasonalAutoDress ? gold : idle;
                btnAsmr.Text = _ctrl.PurrAsmr ? "Purr ASMR Loop: On" : "Purr ASMR Loop: Off";
                btnAsmr.BackColor = _ctrl.PurrAsmr ? gold : idle;
                btnParty.Text = _ctrl.PartyMode ? "Party Mode (3 Cats): On" : "Party Mode (3 Cats): Off";
                btnParty.BackColor = _ctrl.PartyMode ? gold : idle;
                btnPomoOff.BackColor = _ctrl.PomodoroMinutes == 0 ? gold : idle;
                btnPomo25.BackColor = _ctrl.PomodoroMinutes == 25 ? gold : idle;
                btnPomo50.BackColor = _ctrl.PomodoroMinutes == 50 ? gold : idle;
                btnBreakNow.BackColor = Color.FromArgb(250, 232, 165);
            });
            stack.Controls.Add(behavRow);

            var exclRow = new FlowLayoutPanel { AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink, WrapContents = true, Margin = new Padding(0, 2, 0, 6) };
            exclRow.Controls.Add(new Label { Text = "Excluded Apps (.exe)", UseMnemonic = false, Width = (int)(120 * _dpiScale), Height = (int)(26 * _dpiScale), TextAlign = ContentAlignment.MiddleLeft, Font = new Font("Segoe UI", 8.2f, FontStyle.Bold), ForeColor = Color.FromArgb(48, 48, 52) });
            var txtExcl = new TextBox { Width = (int)(260 * _dpiScale), Font = new Font("Segoe UI", 8.5f), Text = _ctrl.ExcludedProcesses };
            var btnSaveExcl = MakeStylePill("Save Exclusions", () =>
            {
                _ctrl.SetExcludedProcesses(txtExcl.Text);
                MessageBox.Show(this, "Updated excluded apps list. Cat Cursor will auto-pause when those windows are focused.", "Cat Cursor", MessageBoxButtons.OK, MessageBoxIcon.Information);
            });
            exclRow.Controls.Add(txtExcl);
            exclRow.Controls.Add(btnSaveExcl);
            stack.Controls.Add(exclRow);

            _refreshCustomControls = () =>
            {
                for (int i = 0; i < refreshers.Count; i++) refreshers[i]();
                if (_customStage != null) _customStage.Invalidate();
            };

            _customRightScroll.Controls.Add(stack);
            _customPanel.Resize += (s, e) =>
            {
                int avail = Math.Max((int)(340 * _dpiScale), _customRightScroll.ClientSize.Width - (int)(36 * _dpiScale));
                breedFlow.MaximumSize = new Size(avail, 0);
                profileWrap.MaximumSize = new Size(avail, 0);
                foreach (Control c in stack.Controls)
                {
                    if (c is FlowLayoutPanel && c != breedFlow && c != profileWrap) ((FlowLayoutPanel)c).MaximumSize = new Size(avail, 0);
                }
            };
            _customPanel.Controls.Add(_customRightScroll);
            _customPanel.Controls.Add(leftCol);
            _bodyHost.Controls.Add(_customPanel);
            _refreshCustomControls();
        }

        // ---------------- MECHANISM TAB ----------------
        private void BuildMechanismTab()
        {
            _mechPanel = new Panel { Dock = DockStyle.Fill, BackColor = Color.FromArgb(239, 239, 239), Padding = new Padding(20, 8, 20, 16) };

            _mechStage = new PictureBox { Size = new Size((int)(420 * _dpiScale), (int)(210 * _dpiScale)), Location = new Point(190, 4), BackColor = Color.FromArgb(239, 239, 239) };
            _mechStage.Paint += PaintMechStage;
            _mechPanel.Controls.Add(_mechStage);

            var pills = new FlowLayoutPanel { Location = new Point(55, 220), AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink, WrapContents = true, MaximumSize = new Size((int)(840 * _dpiScale), 0) };
            var allAnims = new List<AnimationMeta>();
            allAnims.AddRange(CatRig.Animations);
            allAnims.AddRange(CatRig.PlayAnimations);
            for (int i = 0; i < allAnims.Count; i++)
            {
                var meta = allAnims[i];
                if (i >= CatRig.Animations.Length && meta.Id == AnimationId.Roll) continue;
                var b = MakeSmallBtn(meta.Label, () =>
                {
                    _mechAnim = meta.Id;
                    _mechFrame = 0;
                    _mechFrameFloat = 0;
                    RefreshMechButtons();
                });
                b.Font = new Font("Segoe UI", 8.2f, FontStyle.Bold);
                b.Padding = new Padding((int)(8 * _dpiScale), (int)(3 * _dpiScale), (int)(8 * _dpiScale), (int)(3 * _dpiScale));
                b.Margin = new Padding((int)(3 * _dpiScale));
                b.Tag = meta.Id;
                _mechAnimBtns.Add(b);
                pills.Controls.Add(b);
            }
            _mechPanel.Controls.Add(pills);

            // 8-dir compass
            int cell = (int)(36 * _dpiScale);
            int btnSz = (int)(32 * _dpiScale);
            var compass = new Panel { Location = new Point(75, 360), Size = new Size(cell * 3, cell * 3) };
            for (int i = 0; i < 9; i++)
            {
                int cx = (i % 3) * cell;
                int cy = (i / 3) * cell;
                if (i == 4)
                {
                    var dot = new Label { Text = "•", Location = new Point(cx, cy), Size = new Size(btnSz, btnSz), TextAlign = ContentAlignment.MiddleCenter, ForeColor = Color.Gray };
                    compass.Controls.Add(dot);
                    continue;
                }
                float ang = CompassAngles[i];
                var db = new Button
                {
                    Text = CompassSymbols[i],
                    Location = new Point(cx, cy),
                    Size = new Size(btnSz, btnSz),
                    FlatStyle = FlatStyle.Flat,
                    UseMnemonic = false,
                    Font = new Font("Segoe UI", 10f, FontStyle.Bold),
                    Tag = ang,
                    Cursor = Cursors.Hand
                };
                db.FlatAppearance.BorderSize = 0;
                db.Click += (s, e) => { _mechAngle = ang; RefreshMechButtons(); };
                _mechDirBtns.Add(db);
                compass.Controls.Add(db);
            }
            _mechPanel.Controls.Add(compass);

            // Center playback controls
            var playbackPanel = new Panel { Size = new Size((int)(320 * _dpiScale), (int)(116 * _dpiScale)), Location = new Point(250, 360) };
            var prevBtn = MakeSmallBtn("<", () => { _mechPlaying = false; var m = CatRig.GetMeta(_mechAnim); _mechFrame = (_mechFrame - 1 + m.FrameCount) % m.FrameCount; RefreshMechButtons(); });
            prevBtn.Location = new Point((int)(35 * _dpiScale), (int)(4 * _dpiScale));
            _mechPlayBtn = MakeSmallBtn("||", () => { _mechPlaying = !_mechPlaying; RefreshMechButtons(); });
            _mechPlayBtn.Location = new Point((int)(75 * _dpiScale), (int)(4 * _dpiScale));
            var nextBtn = MakeSmallBtn(">", () => { _mechPlaying = false; var m = CatRig.GetMeta(_mechAnim); _mechFrame = (_mechFrame + 1) % m.FrameCount; RefreshMechButtons(); });
            nextBtn.Location = new Point((int)(115 * _dpiScale), (int)(4 * _dpiScale));
            _mechFrameLabel = new Label { Text = "Frame 1 of 16", Location = new Point((int)(160 * _dpiScale), (int)(8 * _dpiScale)), AutoSize = true, Font = new Font("Segoe UI", 9f, FontStyle.Bold) };

            _mechScrubber = new TrackBar { Location = new Point((int)(20 * _dpiScale), (int)(38 * _dpiScale)), Size = new Size((int)(270 * _dpiScale), (int)(30 * _dpiScale)), Minimum = 0, Maximum = 15, TickStyle = TickStyle.None };
            _mechScrubber.Scroll += (s, e) => { _mechPlaying = false; _mechFrame = _mechScrubber.Value; _mechFrameFloat = _mechFrame; RefreshMechButtons(); };

            float[] spds = { 0.25f, 0.5f, 1f };
            for (int i = 0; i < spds.Length; i++)
            {
                float sp = spds[i];
                var sb = MakeSmallBtn(sp + "x", () => { _mechSpeed = sp; RefreshMechButtons(); });
                sb.Location = new Point((int)((66 + i * 62) * _dpiScale), (int)(78 * _dpiScale));
                sb.Tag = sp;
                _mechSpeedBtns.Add(sb);
                playbackPanel.Controls.Add(sb);
            }
            playbackPanel.Controls.AddRange(new Control[] { prevBtn, _mechPlayBtn, nextBtn, _mechFrameLabel, _mechScrubber });

            _mechBonesBtn = MakeSmallBtn("Show bones", () => { _mechShowBones = !_mechShowBones; RefreshMechButtons(); });
            _mechBonesBtn.Location = new Point(620, 400);
            _mechBonesBtn.Padding = new Padding((int)(12 * _dpiScale), (int)(6 * _dpiScale), (int)(12 * _dpiScale), (int)(6 * _dpiScale));

            _mechPanel.Controls.AddRange(new Control[] { playbackPanel, _mechBonesBtn });
            _mechPanel.Resize += (s, e) =>
            {
                int mw = _mechPanel.ClientSize.Width;
                int mh = _mechPanel.ClientSize.Height;
                int stageH = Math.Max((int)(150 * _dpiScale), mh - (int)(272 * _dpiScale));
                _mechStage.Size = new Size(Math.Min((int)(460 * _dpiScale), mw - 40), stageH);
                _mechStage.Location = new Point((mw - _mechStage.Width) / 2, 4);
                int pillsW = Math.Min((int)(840 * _dpiScale), mw - (int)(32 * _dpiScale));
                pills.MaximumSize = new Size(pillsW, 0);
                pills.Location = new Point((mw - Math.Min(pillsW, pills.Width)) / 2, stageH + 6);
                int botY = Math.Max(stageH + pills.Height + (int)(14 * _dpiScale), mh - (int)(124 * _dpiScale));
                int totalBotW = Math.Min((int)(700 * _dpiScale), mw - (int)(40 * _dpiScale));
                int leftEdge = (mw - totalBotW) / 2;
                compass.Location = new Point(leftEdge, botY);
                playbackPanel.Location = new Point(leftEdge + (totalBotW - playbackPanel.Width) / 2, botY);
                _mechBonesBtn.Location = new Point(leftEdge + totalBotW - _mechBonesBtn.Width, botY + (int)(36 * _dpiScale));
            };
            _bodyHost.Controls.Add(_mechPanel);
            RefreshMechButtons();
        }

        private void RefreshMechButtons()
        {
            Color gold = Color.FromArgb(236, 192, 52);
            Color idle = Color.FromArgb(248, 248, 248);
            var meta = CatRig.GetMeta(_mechAnim);

            foreach (var b in _mechAnimBtns)
                b.BackColor = ((AnimationId)b.Tag == _mechAnim) ? gold : idle;
            foreach (var b in _mechDirBtns)
                b.BackColor = Math.Abs((float)b.Tag - _mechAngle) < 0.05f ? gold : idle;
            foreach (var b in _mechSpeedBtns)
                b.BackColor = Math.Abs((float)b.Tag - _mechSpeed) < 0.01f ? gold : idle;

            _mechBonesBtn.BackColor = _mechShowBones ? gold : idle;
            _mechPlayBtn.Text = _mechPlaying ? "||" : ">";
            _mechScrubber.Maximum = Math.Max(1, meta.FrameCount - 1);
            _mechScrubber.Value = Math.Min(_mechScrubber.Maximum, _mechFrame);
            _mechFrameLabel.Text = "Frame " + (_mechFrame + 1) + " of " + meta.FrameCount;
            _mechStage.Invalidate();
        }

        private void PaintMechStage(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            float cx = _mechStage.Width * 0.5f;
            float cy = _mechStage.Height * 0.78f;
            float catSc = Math.Min(72f * _dpiScale, _mechStage.Height * 0.30f);
            float discRx = catSc * 2.0f;
            float discRy = catSc * 0.62f;

            using (var disc = new SolidBrush(Color.FromArgb(228, 228, 226)))
                g.FillEllipse(disc, cx - discRx, cy - discRy * 0.9f, discRx * 2f, discRy * 2f);

            for (int i = 0; i < CompassAngles.Length; i++)
            {
                if (i == 4) continue;
                float ang = CompassAngles[i];
                bool cur = Math.Abs(ang - _mechAngle) < 0.05f;
                float dx = cx + (float)Math.Cos(ang) * discRx * 0.84f;
                float dy = cy + discRy * 0.08f + (float)Math.Sin(ang) * discRy * 0.78f;
                float dr = (cur ? 4.5f : 3.2f) * _dpiScale;
                using (var db = new SolidBrush(cur ? Color.FromArgb(234, 179, 8) : Color.FromArgb(207, 207, 207)))
                    g.FillEllipse(db, dx - dr, dy - dr, dr * 2f, dr * 2f);
            }

            var meta = CatRig.GetMeta(_mechAnim);
            var pose = CatRig.Evaluate(_mechAnim, (float)_mechFrame / meta.FrameCount);
            CatRenderer.Render(g, _ctrl.EffectiveAppearance, pose, _mechAngle, cx, cy, catSc, true, _mechShowBones);
        }

        private void OnStudioTick(object sender, EventArgs e)
        {
            if (!Visible) return;
            if (_activeTab == "playground")
            {
                int pw = Math.Max(120, _playgroundPanel.ClientSize.Width);
                int ph = Math.Max(260, _playgroundPanel.ClientSize.Height);
                if (_ctrl.ActiveToy == ToyMode.Yarn && !_draggingYarn && (Math.Abs(_yarnVelX) > 4f || Math.Abs(_yarnVelY) > 4f))
                {
                    float nx = _yarnPos.X + _yarnVelX * 0.033f;
                    float ny = _yarnPos.Y + _yarnVelY * 0.033f;
                    if (nx < 30f) { nx = 30f; _yarnVelX = Math.Abs(_yarnVelX) * 0.78f; }
                    else if (nx > pw - 30f) { nx = pw - 30f; _yarnVelX = -Math.Abs(_yarnVelX) * 0.78f; }
                    if (ny < 30f) { ny = 30f; _yarnVelY = Math.Abs(_yarnVelY) * 0.78f; }
                    else if (ny > ph - 190f) { ny = ph - 190f; _yarnVelY = -Math.Abs(_yarnVelY) * 0.78f; }
                    _yarnVelX *= 0.93f;
                    _yarnVelY *= 0.93f;
                    _yarnAngle += _yarnVelX * 0.002f;
                    _yarnPos = new Point((int)Math.Round(nx), (int)Math.Round(ny));
                    Point scr = _playgroundPanel.PointToScreen(_yarnPos);
                    _ctrl.UpdateToyChaseTarget(scr.X, scr.Y);
                }
                else if (!_draggingToyProp && _ctrl.DesktopToyActive &&
                         (_ctrl.DesktopToyKind == ToyMode.Butterfly || _ctrl.DesktopToyKind == ToyMode.PaperPlane ||
                          _ctrl.DesktopToyKind == ToyMode.ScratchPost || _ctrl.DesktopToyKind == ToyMode.FoodBowl))
                {
                    Point cli = _playgroundPanel.PointToClient(new Point((int)Math.Round(_ctrl.DesktopToyX), (int)Math.Round(_ctrl.DesktopToyY)));
                    _toyPlaygroundPos = new Point(
                        Math.Max(34, Math.Min(pw - 34, cli.X)),
                        Math.Max(36, Math.Min(ph - 190, cli.Y)));
                }
                else if (_ctrl.ActiveToy == ToyMode.PaperPlane && !_draggingToyProp && (Math.Abs(_toyVelX) > 4f || Math.Abs(_toyVelY) > 4f))
                {
                    float nx = _toyPlaygroundPos.X + _toyVelX * 0.033f;
                    float ny = _toyPlaygroundPos.Y + _toyVelY * 0.033f + (float)Math.Sin(_studioClock.Elapsed.TotalSeconds * 4.5) * 0.7f;
                    if (nx < 34f) { nx = 34f; _toyVelX = Math.Abs(_toyVelX) * 0.76f; }
                    else if (nx > pw - 34f) { nx = pw - 34f; _toyVelX = -Math.Abs(_toyVelX) * 0.76f; }
                    if (ny < 36f) { ny = 36f; _toyVelY = Math.Abs(_toyVelY) * 0.76f; }
                    else if (ny > ph - 190f) { ny = ph - 190f; _toyVelY = -Math.Abs(_toyVelY) * 0.76f; }
                    _toyVelX *= 0.955f;
                    _toyVelY *= 0.955f;
                    _toyPlaygroundPos = new Point((int)Math.Round(nx), (int)Math.Round(ny));
                }
                else if (_ctrl.ActiveToy == ToyMode.Butterfly && !_draggingToyProp)
                {
                    double t = _studioClock.Elapsed.TotalSeconds;
                    int fx = Math.Max(48, Math.Min(pw - 48, pw / 2 + (int)(Math.Sin(t * 1.45) * 145.0)));
                    int fy = Math.Max(52, Math.Min(ph - 210, (ph - 190) / 2 + (int)(Math.Sin(t * 2.9) * 58.0)));
                    _toyPlaygroundPos = new Point(fx, fy);
                }
                _playgroundPanel.Invalidate();
            }
            else if (_activeTab == "customize")
            {
                if (_customStage != null) _customStage.Invalidate();
            }
            else if (_activeTab == "mechanism" && _mechPlaying)
            {
                var meta = CatRig.GetMeta(_mechAnim);
                _mechFrameFloat = (_mechFrameFloat + 0.033 * meta.Fps * _mechSpeed) % meta.FrameCount;
                int nf = (int)Math.Floor(_mechFrameFloat);
                if (nf != _mechFrame)
                {
                    _mechFrame = nf;
                    _mechScrubber.Value = Math.Min(_mechScrubber.Maximum, _mechFrame);
                    _mechFrameLabel.Text = "Frame " + (_mechFrame + 1) + " of " + meta.FrameCount;
                    _mechStage.Invalidate();
                }
            }
        }

        private static GraphicsPath RoundedRect(Rectangle r, int radius)
        {
            var path = new GraphicsPath();
            int d = radius * 2;
            path.AddArc(r.X, r.Y, d, d, 180, 90);
            path.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            path.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }

        public void OpenCustomizeTab()
        {
            SwitchTab("customize");
        }

        public void SetAvailableUpdate(UpdateInfo info)
        {
            _availableUpdate = info;
            if (!IsDisposed && IsHandleCreated) RefreshControlBar();
        }

        public void SetUpdateStatus(string status)
        {
            _updateStateText = status;
            if (!IsDisposed && IsHandleCreated) RefreshControlBar();
        }

        private void HideToTray()
        {
            Hide();
            _trayIcon.ShowBalloonTip(2200, "Cat Cursor", "Cat Cursor is running in the background. Click the tray icon to open settings or restore your default cursor.", ToolTipIcon.Info);
        }

        private string PromptDialog(string title, string prompt, string defaultVal)
        {
            using (var dlg = new Form { Text = title, FormBorderStyle = FormBorderStyle.FixedDialog, StartPosition = FormStartPosition.CenterParent, MinimizeBox = false, MaximizeBox = false, ClientSize = new Size((int)(380 * _dpiScale), (int)(126 * _dpiScale)), BackColor = Color.FromArgb(244, 244, 242) })
            {
                var lbl = new Label { Text = prompt, AutoSize = true, Location = new Point(14, 12), Font = new Font("Segoe UI", 9f, FontStyle.Bold) };
                var tb = new TextBox { Text = defaultVal ?? "", Location = new Point(14, 38), Width = dlg.ClientSize.Width - 28, Font = new Font("Segoe UI", 9.5f) };
                var ok = new Button { Text = "OK", DialogResult = DialogResult.OK, Location = new Point(dlg.ClientSize.Width - 170, 76), Size = new Size(74, 28) };
                var cancel = new Button { Text = "Cancel", DialogResult = DialogResult.Cancel, Location = new Point(dlg.ClientSize.Width - 88, 76), Size = new Size(74, 28) };
                dlg.Controls.AddRange(new Control[] { lbl, tb, ok, cancel });
                dlg.AcceptButton = ok;
                dlg.CancelButton = cancel;
                return dlg.ShowDialog(this) == DialogResult.OK ? tb.Text.Trim() : null;
            }
        }

        public void ForceClose()
        {
            _forceClosing = true;
            Close();
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (!_forceClosing && e.CloseReason == CloseReason.UserClosing)
            {
                e.Cancel = true;
                HideToTray();
                return;
            }
            base.OnFormClosing(e);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing && _studioTimer != null) { _studioTimer.Stop(); _studioTimer.Dispose(); }
            base.Dispose(disposing);
        }
    }

    internal sealed class UpdateInfo
    {
        public string Version;
        public string Sha256;
        public string DownloadUrl;
        public string Notes;
    }

    internal static class CatUpdater
    {
        private const string VersionJsonUrl = "https://raw.githubusercontent.com/soul-sapphire/cat-cursor/main/version.json";
        private const string ReleasesApiUrl = "https://api.github.com/repos/soul-sapphire/cat-cursor/releases/latest";

        public static void CleanupOldExecutable()
        {
            try
            {
                string oldPath = Application.ExecutablePath + ".old";
                if (!File.Exists(oldPath)) return;
                for (int i = 0; i < 12; i++)
                {
                    try { File.Delete(oldPath); return; }
                    catch { Thread.Sleep(150); }
                }
            }
            catch { }
        }

        private static string FetchString(string url)
        {
            ServicePointManager.SecurityProtocol = (SecurityProtocolType)3072;
            var req = (HttpWebRequest)WebRequest.Create(url);
            req.Method = "GET";
            req.Timeout = 7000;
            req.ReadWriteTimeout = 7000;
            req.UserAgent = "CatCursor-Updater/" + CatVersion.Current;
            req.CachePolicy = new System.Net.Cache.RequestCachePolicy(System.Net.Cache.RequestCacheLevel.NoCacheNoStore);
            using (var resp = (HttpWebResponse)req.GetResponse())
            using (var sr = new StreamReader(resp.GetResponseStream(), Encoding.UTF8))
                return sr.ReadToEnd();
        }

        private static string ExtractJsonString(string json, string key)
        {
            var m = Regex.Match(json, "\"" + Regex.Escape(key) + "\"\\s*:\\s*\"([^\"]*)\"", RegexOptions.IgnoreCase);
            return m.Success ? m.Groups[1].Value.Trim() : "";
        }

        private static bool IsNewerVersion(string remoteStr, string localStr)
        {
            Version rVer, lVer;
            if (!Version.TryParse(NormalizeVer(remoteStr), out rVer)) return false;
            if (!Version.TryParse(NormalizeVer(localStr), out lVer)) return false;
            return rVer > lVer;
        }

        private static string NormalizeVer(string s)
        {
            if (string.IsNullOrEmpty(s)) return "0.0.0";
            s = s.Trim();
            if (s.StartsWith("v", StringComparison.OrdinalIgnoreCase)) s = s.Substring(1);
            int dash = s.IndexOf('-');
            if (dash > 0) s = s.Substring(0, dash);
            return s;
        }

        public static UpdateInfo CheckSync(out string error)
        {
            error = null;
            try
            {
                string json = FetchString(VersionJsonUrl + "?t=" + DateTime.UtcNow.Ticks);
                string ver = ExtractJsonString(json, "version");
                string url = ExtractJsonString(json, "downloadUrl");
                string sha = ExtractJsonString(json, "sha256");
                string notes = ExtractJsonString(json, "notes");
                if (!string.IsNullOrEmpty(ver) && !string.IsNullOrEmpty(url))
                {
                    if (IsNewerVersion(ver, CatVersion.Current))
                        return new UpdateInfo { Version = NormalizeVer(ver), DownloadUrl = url, Sha256 = sha, Notes = notes };
                    return null;
                }
            }
            catch (Exception ex)
            {
                error = ex.Message;
            }

            try
            {
                string relJson = FetchString(ReleasesApiUrl);
                string tag = ExtractJsonString(relJson, "tag_name");
                var exeMatch = Regex.Match(relJson, "\"browser_download_url\"\\s*:\\s*\"([^\"]*CatCursor\\.exe)\"", RegexOptions.IgnoreCase);
                if (!string.IsNullOrEmpty(tag) && exeMatch.Success)
                {
                    error = null;
                    if (IsNewerVersion(tag, CatVersion.Current))
                        return new UpdateInfo { Version = NormalizeVer(tag), DownloadUrl = exeMatch.Groups[1].Value, Sha256 = "", Notes = "" };
                    return null;
                }
            }
            catch (Exception ex2)
            {
                if (string.IsNullOrEmpty(error)) error = ex2.Message;
            }
            return null;
        }

        public static bool DownloadAndStage(UpdateInfo info, out string stagedPath, out string error)
        {
            stagedPath = null;
            error = null;
            try
            {
                ServicePointManager.SecurityProtocol = (SecurityProtocolType)3072;
                string dir = Path.GetDirectoryName(Application.ExecutablePath);
                stagedPath = Path.Combine(dir, "CatCursor.exe.new");
                if (File.Exists(stagedPath)) File.Delete(stagedPath);

                string dlUrl = info.DownloadUrl + (info.DownloadUrl.Contains("?") ? "&" : "?") + "t=" + DateTime.UtcNow.Ticks;
                var req = (HttpWebRequest)WebRequest.Create(dlUrl);
                req.Method = "GET";
                req.Timeout = 20000;
                req.ReadWriteTimeout = 20000;
                req.UserAgent = "CatCursor-Updater/" + CatVersion.Current;

                using (var resp = (HttpWebResponse)req.GetResponse())
                using (var stream = resp.GetResponseStream())
                using (var fs = new FileStream(stagedPath, FileMode.Create, FileAccess.Write))
                {
                    byte[] buf = new byte[16384];
                    int read;
                    while ((read = stream.Read(buf, 0, buf.Length)) > 0)
                        fs.Write(buf, 0, read);
                }

                var fi = new FileInfo(stagedPath);
                if (fi.Length < 32768)
                {
                    error = "Downloaded update file is unexpectedly small.";
                    try { File.Delete(stagedPath); } catch { }
                    return false;
                }

                byte[] header = new byte[2];
                using (var fs = new FileStream(stagedPath, FileMode.Open, FileAccess.Read))
                    fs.Read(header, 0, 2);
                if (header[0] != (byte)'M' || header[1] != (byte)'Z')
                {
                    error = "Downloaded file is not a valid Windows executable.";
                    try { File.Delete(stagedPath); } catch { }
                    return false;
                }

                if (!string.IsNullOrEmpty(info.Sha256))
                {
                    using (var sha = SHA256.Create())
                    using (var fs = new FileStream(stagedPath, FileMode.Open, FileAccess.Read))
                    {
                        byte[] hash = sha.ComputeHash(fs);
                        var sb = new StringBuilder(hash.Length * 2);
                        for (int i = 0; i < hash.Length; i++) sb.Append(hash[i].ToString("x2"));
                        if (!string.Equals(sb.ToString(), info.Sha256.Trim(), StringComparison.OrdinalIgnoreCase))
                        {
                            error = "Update integrity check (SHA-256) failed.";
                            try { File.Delete(stagedPath); } catch { }
                            return false;
                        }
                    }
                }
                return true;
            }
            catch (Exception ex)
            {
                error = ex.Message;
                try { if (stagedPath != null && File.Exists(stagedPath)) File.Delete(stagedPath); } catch { }
                return false;
            }
        }
    }

    internal sealed class CatAppContext : ApplicationContext
    {
        private readonly CatEngineController _ctrl;
        private readonly CatOverlayForm _overlay;
        private readonly TaskbarBuddyForm _buddyForm;
        private readonly System.Windows.Forms.Timer _fgTimer;
        private readonly NotifyIcon _trayIcon;
        private readonly HotkeyWindow _hotkeyWindow;
        private readonly bool _startedMinimized;
        private CatStudioForm _studioForm;
        private IntPtr _mouseHook = IntPtr.Zero;
        private NativeMethods.LowLevelMouseProc _hookDelegate;
        private UpdateInfo _pendingUpdate;
        private bool _updatingNow;
        private ToolStripMenuItem _updateMenuItem;

        private const int HOTKEY_TOGGLE = 1;
        private const int HOTKEY_RESTORE_EXIT = 2;
        private const int HOTKEY_MEOW = 3;

        private sealed class HotkeyWindow : NativeWindow, IDisposable
        {
            private readonly Action<int> _onHotkey;
            private readonly Action _onSessionEnd;

            public HotkeyWindow(Action<int> onHotkey, Action onSessionEnd)
            {
                _onHotkey = onHotkey;
                _onSessionEnd = onSessionEnd;
                CreateHandle(new CreateParams());
            }

            protected override void WndProc(ref Message m)
            {
                if (m.Msg == NativeMethods.WM_HOTKEY)
                {
                    _onHotkey(m.WParam.ToInt32());
                }
                else if (m.Msg == NativeMethods.WM_QUERYENDSESSION || m.Msg == NativeMethods.WM_ENDSESSION)
                {
                    _onSessionEnd();
                }
                base.WndProc(ref m);
            }

            public void Dispose()
            {
                DestroyHandle();
            }
        }

        public CatAppContext(bool startMinimized)
        {
            _startedMinimized = startMinimized;
            _ctrl = new CatEngineController();

            _trayIcon = new NotifyIcon { Visible = true, Text = "Cat Cursor (Active)" };
            using (var bmp = CatRenderer.CreateCatLogoBitmap(32))
                _trayIcon.Icon = Icon.FromHandle(bmp.GetHicon());
            _trayIcon.ContextMenuStrip = BuildTrayMenu();
            _trayIcon.DoubleClick += (s, e) => ShowStudio();
            _ctrl.PomodoroBreakTriggered += msg =>
            {
                try
                {
                    if (_trayIcon != null && _trayIcon.Visible)
                        _trayIcon.ShowBalloonTip(4500, "Cat Cursor Break Time!", msg, ToolTipIcon.Info);
                }
                catch { }
            };

            _hotkeyWindow = new HotkeyWindow(OnHotkey, Cleanup);
            NativeMethods.RegisterHotKey(_hotkeyWindow.Handle, HOTKEY_TOGGLE, NativeMethods.MOD_CONTROL | NativeMethods.MOD_ALT | NativeMethods.MOD_NOREPEAT, (uint)Keys.C);
            NativeMethods.RegisterHotKey(_hotkeyWindow.Handle, HOTKEY_RESTORE_EXIT, NativeMethods.MOD_CONTROL | NativeMethods.MOD_ALT | NativeMethods.MOD_NOREPEAT, (uint)Keys.R);
            NativeMethods.RegisterHotKey(_hotkeyWindow.Handle, HOTKEY_MEOW, NativeMethods.MOD_CONTROL | NativeMethods.MOD_ALT | NativeMethods.MOD_NOREPEAT, (uint)Keys.M);

            Win32CursorManager.ApplyMode(_ctrl.CursorActive, _ctrl.PointerMode);

            _overlay = new CatOverlayForm(_ctrl);
            _overlay.Show();
            _buddyForm = new TaskbarBuddyForm(_ctrl);
            if (_ctrl.ShowBuddy) _buddyForm.Show();

            _fgTimer = new System.Windows.Forms.Timer { Interval = 350 };
            _fgTimer.Tick += (s, e) => _ctrl.CheckForegroundPause();
            _fgTimer.Start();

            Application.ApplicationExit += (s, e) => Cleanup();
            AppDomain.CurrentDomain.ProcessExit += (s, e) => Cleanup();
            SystemEvents.SessionEnding += (s, e) => Cleanup();

            if (!startMinimized)
            {
                ShowStudio();
            }

            // Install WH_MOUSE_LL once the Application.Run message loop is actively pumping
            var hookTimer = new System.Windows.Forms.Timer { Interval = 60 };
            hookTimer.Tick += (s, e) =>
            {
                hookTimer.Stop();
                hookTimer.Dispose();
                InstallMouseHook();
            };
            hookTimer.Start();

            // Silent background check for newer versions on GitHub (3.5s after startup)
            var startupCheck = new System.Windows.Forms.Timer { Interval = 3500 };
            startupCheck.Tick += (s, e) =>
            {
                startupCheck.Stop();
                startupCheck.Dispose();
                BeginUpdateCheck(false);
            };
            startupCheck.Start();
        }

        private void InstallMouseHook()
        {
            if (_mouseHook != IntPtr.Zero) return;
            _hookDelegate = HookCallback;
            using (var curProcess = Process.GetCurrentProcess())
            using (var curModule = curProcess.MainModule)
            {
                IntPtr hMod = NativeMethods.GetModuleHandle(curModule != null ? curModule.ModuleName : null);
                _mouseHook = NativeMethods.SetWindowsHookEx(NativeMethods.WH_MOUSE_LL, _hookDelegate, hMod, 0);
                if (_mouseHook == IntPtr.Zero)
                    _mouseHook = NativeMethods.SetWindowsHookEx(NativeMethods.WH_MOUSE_LL, _hookDelegate, NativeMethods.GetModuleHandle(null), 0);
            }
        }

        private IntPtr HookCallback(int nCode, IntPtr wParam, IntPtr lParam)
        {
            if (nCode >= 0)
            {
                try
                {
                    int msg = wParam.ToInt32();
                    var data = (NativeMethods.MSLLHOOKSTRUCT)Marshal.PtrToStructure(lParam, typeof(NativeMethods.MSLLHOOKSTRUCT));
                    _ctrl.OnHookMouseEvent(msg, data.pt.X, data.pt.Y);
                }
                catch { }
            }
            return NativeMethods.CallNextHookEx(_mouseHook, nCode, wParam, lParam);
        }

        private ContextMenuStrip BuildTrayMenu()
        {
            var menu = new ContextMenuStrip();
            var openItem = new ToolStripMenuItem("Open Cat Cursor Studio", null, (s, e) => ShowStudio());
            openItem.Font = new Font(menu.Font, FontStyle.Bold);
            menu.Items.Add(openItem);
            menu.Items.Add("Meow! (Ctrl+Alt+M)", null, (s, e) => _ctrl.TriggerMeow());
            menu.Items.Add(new ToolStripSeparator());

            var toggleItem = new ToolStripMenuItem("Pause Cat Cursor (Ctrl+Alt+C)");
            toggleItem.Click += (s, e) => _ctrl.SetCursorActive(_ctrl.UserPaused);
            menu.Items.Add(toggleItem);

            var profilesMenu = new ToolStripMenuItem("Saved Wardrobe Profiles");
            menu.Items.Add(profilesMenu);

            var toysMenu = new ToolStripMenuItem("Desktop Toys & Treats");
            toysMenu.DropDownItems.Add("Drop Fish Treat", null, (s, e) => _ctrl.DropDesktopTreat());
            toysMenu.DropDownItems.Add("Fluttering Butterfly", null, (s, e) => _ctrl.ActivateDesktopToy(ToyMode.Butterfly));
            toysMenu.DropDownItems.Add("Paper Plane Chaser", null, (s, e) => _ctrl.ActivateDesktopToy(ToyMode.PaperPlane));
            toysMenu.DropDownItems.Add("Scratching Post", null, (s, e) => _ctrl.ActivateDesktopToy(ToyMode.ScratchPost));
            toysMenu.DropDownItems.Add("Food & Water Bowl", null, (s, e) => _ctrl.ActivateDesktopToy(ToyMode.FoodBowl));
            toysMenu.DropDownItems.Add("Catnip Burst!", null, (s, e) => _ctrl.TriggerCatnip());
            toysMenu.DropDownItems.Add(new ToolStripSeparator());
            toysMenu.DropDownItems.Add("Laser Pointer Chase", null, (s, e) => _ctrl.ActivateDesktopToy(ToyMode.Laser));
            toysMenu.DropDownItems.Add("Feather Wand", null, (s, e) => _ctrl.ActivateDesktopToy(ToyMode.Feather));
            toysMenu.DropDownItems.Add("Cardboard Box", null, (s, e) => _ctrl.ActivateDesktopToy(ToyMode.CardboardBox));
            toysMenu.DropDownItems.Add(new ToolStripSeparator());
            toysMenu.DropDownItems.Add("Clear Desktop Toy", null, (s, e) => _ctrl.ClearDesktopToy());
            menu.Items.Add(toysMenu);

            var breedMenu = new ToolStripMenuItem("Cat Breed");
            var breedMenuItems = new List<ToolStripMenuItem>();
            for (int i = 0; i < 12; i++)
            {
                CatBreed br = (CatBreed)i;
                var bi = new ToolStripMenuItem(CatAppearance.GetBreedName(br), null, (s, e) => _ctrl.SetBreed(br));
                bi.Tag = br;
                breedMenuItems.Add(bi);
                breedMenu.DropDownItems.Add(bi);
            }
            menu.Items.Add(breedMenu);
            menu.Items.Add("Customize Appearance & Outfits...", null, (s, e) =>
            {
                ShowStudio();
                if (_studioForm != null && !_studioForm.IsDisposed) _studioForm.OpenCustomizeTab();
            });

            var trailMenu = new ToolStripMenuItem("Cursor Trail");
            TrailStyle[] trVals = { TrailStyle.None, TrailStyle.PawPrints, TrailStyle.Sparkles, TrailStyle.Hearts, TrailStyle.Blossoms };
            string[] trNames = { "None", "Paw Prints", "Sparkles", "Hearts", "Blossoms" };
            var trailItems = new List<ToolStripMenuItem>();
            for (int i = 0; i < trVals.Length; i++)
            {
                TrailStyle ts = trVals[i];
                var ti = new ToolStripMenuItem(trNames[i], null, (s, e) => _ctrl.SetTrailStyle(ts));
                ti.Tag = ts;
                trailItems.Add(ti);
                trailMenu.DropDownItems.Add(ti);
            }
            menu.Items.Add(trailMenu);

            var voiceMenu = new ToolStripMenuItem("Cat Voice");
            VoicePack[] vpVals = { VoicePack.Classic, VoicePack.Kitten, VoicePack.Chonky, VoicePack.TrillOnly, VoicePack.Silent };
            string[] vpNames = { "Classic", "Kitten", "Chonky Purr", "Trill Only", "Silent" };
            var voiceItems = new List<ToolStripMenuItem>();
            for (int i = 0; i < vpVals.Length; i++)
            {
                VoicePack vp = vpVals[i];
                var vi = new ToolStripMenuItem(vpNames[i], null, (s, e) => { _ctrl.SetVoicePack(vp); CatSounds.PlayMeow(_ctrl.EffectiveVolume); });
                vi.Tag = vp;
                voiceItems.Add(vi);
                voiceMenu.DropDownItems.Add(vi);
            }
            menu.Items.Add(voiceMenu);

            var sizeMenu = new ToolStripMenuItem("Cursor Size (or drag slider in Studio)");
            float[] sizePresets = new[] { 0.50f, 0.75f, 1.00f, 1.25f, 1.50f, 1.75f, 2.00f };
            for (int i = 0; i < sizePresets.Length; i++)
            {
                float sp = sizePresets[i];
                sizeMenu.DropDownItems.Add(sp.ToString("0.00") + "x", null, (s, e) => _ctrl.SetSizeMultiplier(sp));
            }
            menu.Items.Add(sizeMenu);

            var ptrMenu = new ToolStripMenuItem("Pointer Hotspot");
            ptrMenu.DropDownItems.Add("Subtle Dot (Recommended)", null, (s, e) => _ctrl.SetPointerMode(PointerMode.SubtleDot));
            ptrMenu.DropDownItems.Add("Hidden (Cat Only)", null, (s, e) => _ctrl.SetPointerMode(PointerMode.Hidden));
            ptrMenu.DropDownItems.Add("Keep System Arrow", null, (s, e) => _ctrl.SetPointerMode(PointerMode.KeepArrow));
            menu.Items.Add(ptrMenu);

            var muteItem = new ToolStripMenuItem("Mute Cat Sound");
            muteItem.Click += (s, e) => _ctrl.ToggleMuted();
            menu.Items.Add(muteItem);

            var volMenu = new ToolStripMenuItem("Sound Volume");
            volMenu.DropDownItems.Add("100%", null, (s, e) => _ctrl.SetVolume(1.0f));
            volMenu.DropDownItems.Add("70% (Default)", null, (s, e) => _ctrl.SetVolume(0.70f));
            volMenu.DropDownItems.Add("35%", null, (s, e) => _ctrl.SetVolume(0.35f));
            volMenu.DropDownItems.Add("Mute", null, (s, e) => _ctrl.SetMuted(true));
            menu.Items.Add(volMenu);

            var buddyItem = new ToolStripMenuItem("Taskbar Corner Buddy");
            buddyItem.Click += (s, e) => _ctrl.SetShowBuddy(!_ctrl.ShowBuddy);
            menu.Items.Add(buddyItem);

            var autoPauseItem = new ToolStripMenuItem("Auto-Pause in Fullscreen / Excluded Apps");
            autoPauseItem.Click += (s, e) => _ctrl.SetAutoPauseFullscreen(!_ctrl.AutoPauseFullscreen);
            menu.Items.Add(autoPauseItem);

            var asmrItem = new ToolStripMenuItem("Purr ASMR While Sleeping");
            asmrItem.Click += (s, e) => _ctrl.SetPurrAsmr(!_ctrl.PurrAsmr);
            menu.Items.Add(asmrItem);

            var seasonItem = new ToolStripMenuItem("Seasonal Auto-Dress");
            seasonItem.Click += (s, e) => _ctrl.SetSeasonalAutoDress(!_ctrl.SeasonalAutoDress);
            menu.Items.Add(seasonItem);

            var partyItem = new ToolStripMenuItem("Multi-Cat Party Mode (3 Cats)");
            partyItem.Click += (s, e) => _ctrl.SetPartyMode(!_ctrl.PartyMode);
            menu.Items.Add(partyItem);

            var pomoMenu = new ToolStripMenuItem("Pomodoro Stretch & Water Break");
            var pomoOff = new ToolStripMenuItem("Off", null, (s, e) => _ctrl.SetPomodoroMinutes(0));
            var pomo25 = new ToolStripMenuItem("Every 25 minutes", null, (s, e) => _ctrl.SetPomodoroMinutes(25));
            var pomo50 = new ToolStripMenuItem("Every 50 minutes", null, (s, e) => _ctrl.SetPomodoroMinutes(50));
            var pomoNow = new ToolStripMenuItem("Trigger Break Wave Now", null, (s, e) => _ctrl.TriggerPomodoroBreak());
            pomoMenu.DropDownItems.AddRange(new ToolStripItem[] { pomoOff, pomo25, pomo50, new ToolStripSeparator(), pomoNow });
            menu.Items.Add(pomoMenu);

            var auraMenu = new ToolStripMenuItem("Mood Aura & Weather");
            var auraItems = new List<ToolStripMenuItem>();
            AuraStyle[] auVals = { AuraStyle.None, AuraStyle.SparkleStars, AuraStyle.SleepyMoon, AuraStyle.RainCloud, AuraStyle.LoveHearts, AuraStyle.AutumnLeaves };
            string[] auNames = { "None", "Sparkle Stars", "Sleepy Moon", "Rain Cloud", "Love Hearts", "Autumn Leaves" };
            for (int i = 0; i < auVals.Length; i++)
            {
                AuraStyle au = auVals[i];
                var ai = new ToolStripMenuItem(auNames[i], null, (s, e) => _ctrl.UpdateAppearance(a => a.AuraStyle = au));
                ai.Tag = au;
                auraItems.Add(ai);
                auraMenu.DropDownItems.Add(ai);
            }
            menu.Items.Add(auraMenu);

            var startupItem = new ToolStripMenuItem("Start with Windows");
            startupItem.Click += (s, e) => ToggleStartup();
            menu.Items.Add(startupItem);

            _updateMenuItem = new ToolStripMenuItem("Check for Updates (v" + CatVersion.Current + ")");
            _updateMenuItem.Click += (s, e) => BeginUpdateCheck(true);
            menu.Items.Add(_updateMenuItem);

            menu.Opening += (s, e) =>
            {
                toggleItem.Text = _ctrl.UserPaused ? "Resume Cat Cursor (Ctrl+Alt+C)" : "Pause Cat Cursor (Ctrl+Alt+C)";
                profilesMenu.DropDownItems.Clear();
                for (int i = 0; i < _ctrl.SavedProfiles.Count; i++)
                {
                    int idx = i;
                    profilesMenu.DropDownItems.Add(_ctrl.SavedProfiles[idx].Name, null, (ss, ee) => _ctrl.LoadProfile(idx));
                }
                foreach (var bi in breedMenuItems)
                    bi.Checked = ((CatBreed)bi.Tag == _ctrl.Appearance.Breed);
                foreach (var ti in trailItems)
                    ti.Checked = ((TrailStyle)ti.Tag == _ctrl.TrailStyle);
                foreach (var vi in voiceItems)
                    vi.Checked = ((VoicePack)vi.Tag == _ctrl.VoicePack);
                foreach (var ai in auraItems)
                    ai.Checked = ((AuraStyle)ai.Tag == _ctrl.Appearance.AuraStyle);
                muteItem.Checked = _ctrl.Muted;
                buddyItem.Checked = _ctrl.ShowBuddy;
                autoPauseItem.Checked = _ctrl.AutoPauseFullscreen;
                asmrItem.Checked = _ctrl.PurrAsmr;
                seasonItem.Checked = _ctrl.SeasonalAutoDress;
                partyItem.Checked = _ctrl.PartyMode;
                pomoOff.Checked = (_ctrl.PomodoroMinutes == 0);
                pomo25.Checked = (_ctrl.PomodoroMinutes == 25);
                pomo50.Checked = (_ctrl.PomodoroMinutes == 50);
                startupItem.Checked = IsStartupEnabled();
                _updateMenuItem.Text = _pendingUpdate != null
                    ? ("Install Update v" + _pendingUpdate.Version + "...")
                    : ("Check for Updates (v" + CatVersion.Current + ")");
                _trayIcon.Text = _ctrl.CursorActive ? "Cat Cursor (Active)" : (_ctrl.AutoPaused ? "Cat Cursor (Auto-Paused)" : "Cat Cursor (Paused)");
            };

            menu.Items.Add(new ToolStripSeparator());
            menu.Items.Add("Exit & Restore Cursor (Ctrl+Alt+R)", null, (s, e) => ExitApp());
            return menu;
        }

        private static bool IsStartupEnabled()
        {
            try
            {
                using (var key = Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Run", false))
                    return key != null && key.GetValue("CatCursor") != null;
            }
            catch { return false; }
        }

        private static void ToggleStartup()
        {
            try
            {
                using (var key = Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Run", true))
                {
                    if (key == null) return;
                    if (key.GetValue("CatCursor") != null)
                        key.DeleteValue("CatCursor", false);
                    else
                        key.SetValue("CatCursor", "\"" + Application.ExecutablePath + "\" --tray");
                }
            }
            catch { }
        }

        private void ShowStudio()
        {
            if (_studioForm == null || _studioForm.IsDisposed)
                _studioForm = new CatStudioForm(_ctrl, _trayIcon, ExitApp, () => BeginUpdateCheck(true));
            if (_pendingUpdate != null) _studioForm.SetAvailableUpdate(_pendingUpdate);
            if (!_studioForm.Visible) _studioForm.Show();
            if (_studioForm.WindowState == FormWindowState.Minimized) _studioForm.WindowState = FormWindowState.Normal;
            _studioForm.Activate();
        }

        private void BeginUpdateCheck(bool userInitiated)
        {
            if (_updatingNow) return;
            if (userInitiated && _pendingUpdate != null)
            {
                DownloadAndInstallUpdate(_pendingUpdate, true);
                return;
            }
            if (userInitiated && _studioForm != null && !_studioForm.IsDisposed)
                _studioForm.SetUpdateStatus("Checking...");

            ThreadPool.QueueUserWorkItem(_ =>
            {
                string err;
                UpdateInfo info = CatUpdater.CheckSync(out err);
                try
                {
                    _overlay.BeginInvoke((Action)(() =>
                    {
                        if (_studioForm != null && !_studioForm.IsDisposed)
                            _studioForm.SetUpdateStatus(null);
                        if (info != null)
                        {
                            _pendingUpdate = info;
                            if (_studioForm != null && !_studioForm.IsDisposed) _studioForm.SetAvailableUpdate(info);
                            _trayIcon.ShowBalloonTip(3500, "Cat Cursor Update Available",
                                "Version v" + info.Version + " is available!", ToolTipIcon.Info);
                            if (userInitiated)
                                DownloadAndInstallUpdate(info, true);
                            else
                                PromptAndInstallUpdate(info);
                        }
                        else if (userInitiated)
                        {
                            if (!string.IsNullOrEmpty(err))
                            {
                                MessageBox.Show("Could not check for updates right now.\n\nDetails: " + err +
                                    "\n\nMake sure you are connected to the internet and the GitHub repository is public.",
                                    "Cat Cursor Updater", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            }
                            else
                            {
                                MessageBox.Show("You are already running the latest version (v" + CatVersion.Current + ").",
                                    "Cat Cursor Updater", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            }
                        }
                    }));
                }
                catch { }
            });
        }

        private void PromptAndInstallUpdate(UpdateInfo info)
        {
            if (_updatingNow) return;
            string noteLine = string.IsNullOrEmpty(info.Notes) ? "" : ("\n\nWhat's new:\n" + info.Notes);
            var res = MessageBox.Show(
                "A new version of Cat Cursor (v" + info.Version + ") is available!\nCurrent version: v" + CatVersion.Current +
                noteLine + "\n\nDownload and restart Cat Cursor now?",
                "Cat Cursor Update", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (res != DialogResult.Yes) return;
            DownloadAndInstallUpdate(info, false);
        }

        private void DownloadAndInstallUpdate(UpdateInfo info, bool askBeforeRestart)
        {
            if (_updatingNow) return;
            _updatingNow = true;
            if (_studioForm != null && !_studioForm.IsDisposed)
                _studioForm.SetUpdateStatus("Downloading v" + info.Version + "...");

            ThreadPool.QueueUserWorkItem(_ =>
            {
                string staged, err;
                if (!CatUpdater.DownloadAndStage(info, out staged, out err))
                {
                    _updatingNow = false;
                    try
                    {
                        _overlay.BeginInvoke((Action)(() =>
                        {
                            if (_studioForm != null && !_studioForm.IsDisposed)
                                _studioForm.SetUpdateStatus(null);
                            MessageBox.Show("Update download failed:\n" + err, "Cat Cursor Updater", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }));
                    }
                    catch { }
                    return;
                }

                try
                {
                    _overlay.BeginInvoke((Action)(() =>
                    {
                        if (_studioForm != null && !_studioForm.IsDisposed)
                            _studioForm.SetUpdateStatus(null);
                        if (askBeforeRestart)
                        {
                            string noteLine = string.IsNullOrEmpty(info.Notes) ? "" : ("\n\nWhat's new:\n" + info.Notes);
                            var res = MessageBox.Show(
                                "Cat Cursor v" + info.Version + " has finished downloading!" + noteLine +
                                "\n\nRestart Cat Cursor now to apply the update?",
                                "Update Downloaded", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
                            if (res != DialogResult.Yes)
                            {
                                _updatingNow = false;
                                return;
                            }
                        }
                        SwapAndRestart(staged);
                    }));
                }
                catch { _updatingNow = false; }
            });
        }

        private void SwapAndRestart(string stagedPath)
        {
            try
            {
                string exePath = Application.ExecutablePath;
                string oldPath = exePath + ".old";
                bool wasTrayOnly = (_studioForm == null || !_studioForm.Visible);

                Cleanup();
                if (_studioForm != null && !_studioForm.IsDisposed) _studioForm.ForceClose();
                Program.ReleaseSingleInstanceMutex();

                if (File.Exists(oldPath)) File.Delete(oldPath);
                File.Move(exePath, oldPath);
                File.Move(stagedPath, exePath);

                string args = wasTrayOnly ? "--tray --wait-restart" : "--wait-restart";
                Process.Start(exePath, args);
                ExitThread();
            }
            catch (Exception ex)
            {
                _updatingNow = false;
                MessageBox.Show("Could not replace executable (try moving CatCursor.exe to a writable folder like Desktop):\n" + ex.Message,
                    "Cat Cursor Updater", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void OnHotkey(int id)
        {
            if (id == HOTKEY_TOGGLE)
                _ctrl.SetCursorActive(_ctrl.UserPaused);
            else if (id == HOTKEY_MEOW)
                _ctrl.TriggerMeow();
            else if (id == HOTKEY_RESTORE_EXIT)
                ExitApp();
        }

        private void ExitApp()
        {
            Cleanup();
            if (_studioForm != null && !_studioForm.IsDisposed) _studioForm.ForceClose();
            ExitThread();
        }

        private bool _cleanedUp;
        public void Cleanup()
        {
            if (_cleanedUp) return;
            _cleanedUp = true;
            try { Win32CursorManager.RestoreSystemCursors(); } catch { }
            try
            {
                if (_mouseHook != IntPtr.Zero)
                {
                    NativeMethods.UnhookWindowsHookEx(_mouseHook);
                    _mouseHook = IntPtr.Zero;
                }
            }
            catch { }
            try
            {
                if (_hotkeyWindow != null)
                {
                    NativeMethods.UnregisterHotKey(_hotkeyWindow.Handle, HOTKEY_TOGGLE);
                    NativeMethods.UnregisterHotKey(_hotkeyWindow.Handle, HOTKEY_RESTORE_EXIT);
                    NativeMethods.UnregisterHotKey(_hotkeyWindow.Handle, HOTKEY_MEOW);
                    _hotkeyWindow.Dispose();
                }
            }
            catch { }
            try { if (_trayIcon != null) _trayIcon.Visible = false; } catch { }
            try { if (_fgTimer != null) { _fgTimer.Stop(); _fgTimer.Dispose(); } } catch { }
            try { if (_buddyForm != null && !_buddyForm.IsDisposed) _buddyForm.Dispose(); } catch { }
            try { if (_overlay != null && !_overlay.IsDisposed) _overlay.Dispose(); } catch { }
        }
    }

    internal static class Program
    {
        private static Mutex _singleInstanceMutex;

        public static void ReleaseSingleInstanceMutex()
        {
            try
            {
                if (_singleInstanceMutex != null)
                {
                    try { _singleInstanceMutex.ReleaseMutex(); } catch { }
                    _singleInstanceMutex.Close();
                    _singleInstanceMutex = null;
                }
            }
            catch { }
        }

        private static void EnableDpiAwareness()
        {
            try
            {
                if (!NativeMethods.SetProcessDpiAwarenessContext(new IntPtr(-4)))
                    NativeMethods.SetProcessDPIAware();
            }
            catch
            {
                try { NativeMethods.SetProcessDPIAware(); } catch { }
            }
        }

        [STAThread]
        public static void Main(string[] args)
        {
            bool restoreOnly = false;
            bool startMinimized = false;
            bool waitRestart = false;
            if (args != null)
            {
                for (int i = 0; i < args.Length; i++)
                {
                    string a = (args[i] ?? "").ToLowerInvariant();
                    if (a == "--restore" || a == "-restore" || a == "/restore") restoreOnly = true;
                    if (a == "--tray" || a == "--minimized" || a == "-minimized") startMinimized = true;
                    if (a == "--wait-restart") waitRestart = true;
                }
            }

            if (restoreOnly)
            {
                Win32CursorManager.RestoreSystemCursors();
                return;
            }

            CatUpdater.CleanupOldExecutable();
            EnableDpiAwareness();
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            bool createdNew = false;
            int attempts = waitRestart ? 35 : 1;
            for (int i = 0; i < attempts; i++)
            {
                _singleInstanceMutex = new Mutex(true, "CatCursorWin_SingleInstance", out createdNew);
                if (createdNew) break;
                _singleInstanceMutex.Close();
                _singleInstanceMutex = null;
                if (i + 1 < attempts) Thread.Sleep(150);
            }

            if (!createdNew)
            {
                MessageBox.Show("Cat Cursor is already running!\n\nLook for the black cat icon in your Windows System Tray, or press Ctrl+Alt+R to restore your default cursor and exit.",
                    "Cat Cursor", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            CatAppContext ctx = null;
            try { NativeMethods.timeBeginPeriod(1); } catch { }
            try
            {
                ctx = new CatAppContext(startMinimized);
                Application.Run(ctx);
            }
            finally
            {
                if (ctx != null) ctx.Cleanup();
                Win32CursorManager.RestoreSystemCursors();
                ReleaseSingleInstanceMutex();
                try { NativeMethods.timeEndPeriod(1); } catch { }
            }
        }
    }
}
