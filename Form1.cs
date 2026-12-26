using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AIMBOT_PANEL_DLL
{
    public partial class Form1 : Form
    {
        // ============================================================
        //  AOB PATTERNS
        // ============================================================
        private const string SNIPER_SCOPE_SCAN =
            "3C CD CC CC 3D 06 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 80 3F";
        private const string SNIPER_SCOPE_REPLACE =
            "3C CD CC CC 3D 06 00 00 00 00 00 80 3E 00 00 00 00 00 00 00 00 00 00 00 00 00 00 80 3F";

        private const string WALL_HACK_SCAN =
            "81 3F AE 47 81 3F EF FF 7F 3F AE";
        private const string WALL_HACK_REPLACE =
            "81 BF AE 47 81 3F EF FF 7F 3F AE";

        private const string FAST_SNIPER_SWITCH_SCAN =
            "00 00 00 3F 00 00 80 3E 00 00 00 00 04 00 00 00 00 00 80 3F 00 00 20 41 00 00 34 42 01";
        private const string FAST_SNIPER_SWITCH_REPLACE =
            "00 00 00 3B 00 00 80 3A 00 00 00 00 04 00 00 00 00 00 80 3F 00 00 20 41 00 00 34 42 01";

        private const string SNIPER_AIM_SCAN =
            "A1 00 00 00 00 00 00 00 04 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 01 00 00 00 01 00 00 00 00 00 80 3F 00 00 00 00 00 00 80 3F";
        private const string SNIPER_AIM_REPLACE =
            "A1 00 00 00 00 00 00 00 04 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 01 00 00 00 00 00 00 00 00 00 80 3F 00 00 00 00 00 00 80 3F";

        private const string AIMBOT_NORMAL_V1_SCAN =
            "FF FF FF FF ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? FF FF FF FF ?? ?? ?? ?? 00 00 00 00 ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? 00 00 00 ?? ?? ?? ?? ?? 00 00 ?? ?? ?? 00 ?? ?? ?? ?? ?? ?? ?? ?? A5 43";

        private const string VSK94_SCAN =
            "FF FF FF FF 00 00 00 00 ?? ?? ?? ?? C6 7D 00 00 A4 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 08 00 00 00 01 00 00 00 29 5C 8F 3F 01 00 00 00 00 00 00 00 29 5C 8F 3F 00 00 00 00 29 ?? ?? ?? ?? ?? ?? ?? 00 00 ?? ?? ?? ?? ?? ?? ?? 00 00 00 00 ?? 5C 43 00 00 0C 42 00 00 84 42 7F 00 00 00 00 00 00 00 00 00 00 3F 00 00 80 3E 00 00 00 00 04 00 00 00 00 00 80 3F 00 00 20 41 00 00 34 42 01 00 00 00 01 00 00 00 00 00 00 00 00 00 00 00 00 00 80 3F 71 3D 8A 3F 00 00 80 3F 00 00 80 3F 00 00 00 00 EC 51 78 3F 1F 85 6B 3F 00 00 80 3F";
        private const string VSK94_REPLACE =
            "FF FF FF FF 00 00 00 00 ?? ?? ?? ?? C6 7D 00 00 A4 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 08 00 00 00 01 00 00 00 29 5C 8F 3F 01 00 00 00 00 00 00 00 29 5C 8F 3F 00 00 00 00 29 ?? ?? ?? ?? ?? ?? ?? 00 00 ?? ?? ?? ?? ?? ?? ?? 00 00 00 00 ?? 5C 43 00 00 0C 42 00 00 84 42 7F 00 00 00 00 00 00 00 00 00 00 3F 00 00 80 3E 00 00 00 00 04 00 00 00 00 00 80 3F 00 00 20 41 00 00 34 42 01 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 80 3F 71 3D 8A 3F 00 00 80 3F 00 00 80 3F 00 00 00 00 EC 51 78 3F 1F 85 6B 3F 00 00 80 3F";

        private const string GUEST_RESET_SCAN =
            "10 40 2D E9 D0 40 9F E5 04 40 8F E0 00 00 D4 E5 00 00 50 E3 04 00 00 1A C0 00 9F E5 00 00 9F E7 F1";
        private const string GUEST_RESET_REPLACE =
            "01 00 A0 E3 1E FF 2F E1";

        private const string FAST_LANDING_SCAN =
            "00 00 00 00 00 00 80 3F 00 00 00 00 00 00 00 00 00 00 80 BF 00 00 00 00 00 00 80 BF 00 00 00 00 00 00 00 00 00 00 80 3F 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 80 3F 00 00 00 00 00 00 00 00 00 00 80 BF 00 00 80 7F 00 00 80 7F 00 00 80 7F 00 00 80 FF";
        private const string FAST_LANDING_REPLACE =
            "00 00 00 00 00 00 FF 41";

        private const int AIM_READ = 0xBC;
        private const int AIM_WRITE = 0xB8;

        private static readonly string[] EMU_NAMES =
        {
            "HD-Player", "MSI-Player", "BlueStacks", "Bluestacks", "BlueStacksApp",
            "MEmu", "MEmuConsole", "MEmuHeadless", "Nox", "NoxPlayer", "NoxVMHandle",
            "LdPlayer", "dnplayer", "Ld9BoxHeadless", "LdVBoxHeadless",
            "Gameloop", "Smartgaga", "SmartGaga"
        };

        // ============================================================
        //  WIN32
        // ============================================================
        private const uint BridgeMagic = 0x4C4E5855u;
        private const uint BridgeVersion = 56u;
        private const ulong BridgeSecret = 0x4C594E585F4F4235UL;
        private const string BridgeNamePrefix = @"Local\VENOMHEX_56_";

        private const uint PageReadWrite = 0x04;
        private const uint FileMapAllAccess = 0xF001F;
        private const uint MemCommit = 0x1000;
        private const uint MemReserve = 0x2000;
        private const uint MemRelease = 0x8000;
        private const uint ProcessCreateThread = 0x0002;
        private const uint ProcessVmOperation = 0x0008;
        private const uint ProcessVmRead = 0x0010;
        private const uint ProcessVmWrite = 0x0020;
        private const uint ProcessQueryInformation = 0x0400;
        private const uint WaitObject0 = 0x00000000;

        private const uint WDA_NONE = 0x00000000;
        private const uint WDA_MONITOR = 0x00000001;
        private const uint WDA_EXCLUDEFROMCAPTURE = 0x00000011;

        [DllImport("kernel32.dll", SetLastError = true, CharSet = CharSet.Unicode)]
        private static extern IntPtr CreateFileMappingW(IntPtr hFile, IntPtr lpFileMappingAttributes,
            uint flProtect, uint dwMaximumSizeHigh, uint dwMaximumSizeLow, string lpName);

        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern IntPtr MapViewOfFile(IntPtr hFileMappingObject, uint dwDesiredAccess,
            uint dwFileOffsetHigh, uint dwFileOffsetLow, UIntPtr dwNumberOfBytesToMap);

        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern bool UnmapViewOfFile(IntPtr lpBaseAddress);

        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern bool CloseHandle(IntPtr hObject);

        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern IntPtr OpenProcess(uint dwDesiredAccess, bool bInheritHandle, int dwProcessId);

        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern bool IsWow64Process(IntPtr hProcess, out bool wow64Process);

        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern IntPtr VirtualAllocEx(IntPtr hProcess, IntPtr lpAddress, UIntPtr dwSize,
            uint flAllocationType, uint flProtect);

        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern bool VirtualFreeEx(IntPtr hProcess, IntPtr lpAddress, UIntPtr dwSize, uint dwFreeType);

        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern bool WriteProcessMemory(IntPtr hProcess, IntPtr lpBaseAddress, byte[] lpBuffer,
            UIntPtr nSize, out UIntPtr lpNumberOfBytesWritten);

        [DllImport("kernel32.dll", SetLastError = true, CharSet = CharSet.Ansi)]
        private static extern IntPtr GetProcAddress(IntPtr hModule, string lpProcName);

        [DllImport("kernel32.dll", SetLastError = true, CharSet = CharSet.Unicode)]
        private static extern IntPtr GetModuleHandleW(string lpModuleName);

        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern IntPtr CreateRemoteThread(IntPtr hProcess, IntPtr lpThreadAttributes,
            UIntPtr dwStackSize, IntPtr lpStartAddress, IntPtr lpParameter, uint dwCreationFlags, out uint lpThreadId);

        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern uint WaitForSingleObject(IntPtr hHandle, uint dwMilliseconds);

        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern bool GetExitCodeThread(IntPtr hThread, out UIntPtr lpExitCode);

        [DllImport("user32.dll")]
        private static extern short GetAsyncKeyState(int vKey);

        [DllImport("user32.dll", SetLastError = true)]
        private static extern bool SetWindowDisplayAffinity(IntPtr hWnd, uint dwAffinity);

        [DllImport("winmm.dll", SetLastError = true)]
        private static extern bool PlaySound(byte[] pszSound, IntPtr hmod, uint fdwSound);

        private const uint SND_ASYNC = 0x0001;
        private const uint SND_NODEFAULT = 0x0002;
        private const uint SND_MEMORY = 0x0004;

        // ============================================================
        //  STATE / CONSTANTS
        // ============================================================
        private const string AimDllRelativePath = "OB56 AIMBOT DLL.dll";
        private static readonly string AimDllFileName = Path.GetFileName(AimDllRelativePath);

        private const string ChamsResourceName = "pushpagg.pushpa.dll";
        private const string ChamsTempDllName = "pushpa.dll";

        private readonly RDXMemory _mem = new RDXMemory();
        private readonly object _memLock = new object();
        private DateTime _lastAttachTry = DateTime.MinValue;
        private DateTime _lastReapply = DateTime.MinValue;

        private string _statusText = "Ready.";
        private bool _statusError = false;

        private bool _aimbotInjected = false;
        private bool _aimbotOn = false;
        private bool _aimbotBusy = false;

        private bool _chamsInjected = false;
        private bool _chamsOn = false;
        private bool _chamsBusy = false;

        // View: 0 = Home tiles, 1 = Aimbot submenu, 2 = Chams submenu, 3 = Sniper submenu, 4 = Settings
        private int _view = 0;

        // Settings
        private bool _soundEnabled = true;
        private bool _captureHide = true;
        private int _particleStyle = 2;   // 0 DOTS, 1 LINES, 2 WAVES, 3 ORBS
        private int _particleSizeIdx = 1; // 0 SMALL, 1 MEDIUM, 2 LARGE
        private int _cursorStyle = 2;     // 0 OFF, 1 GLOW, 2 RING, 3 COMET

        // Hotkeys
        private int _aimHotkeyVk = 0x77;      // F8
        private string _aimHotkeyName = "F8";
        private int _hideHotkeyVk = 0x78;     // F9
        private string _hideHotkeyName = "F9";
        private int _capturing = 0;
        private bool _aimKeyWasDown = false;
        private bool _hideKeyWasDown = false;

        // Sounds
        private byte[] _wavOn;
        private byte[] _wavOff;

        // Animation
        private readonly System.Windows.Forms.Timer _animTimer = new System.Windows.Forms.Timer();
        private readonly Stopwatch _clock = Stopwatch.StartNew();
        private double _lastTime = 0;
        private double _time = 0;

        private readonly Random _rng = new Random();
        private readonly List<BackgroundParticle> _bgParticles = new List<BackgroundParticle>();
        private readonly List<CursorSpark> _cursorSparks = new List<CursorSpark>();

        private PointF _mousePos = new PointF(-1000, -1000);
        private PointF _smoothMouse = new PointF(-1000, -1000);
        private bool _mouseInside = false;

        private float _aimToggleAnim = 0f;
        private float _chamsToggleAnim = 0f;

        private bool _dragging = false;
        private Point _dragOffset;

        // Layout
        private RectangleF _rectClose;
        private RectangleF _rectMin;
        private RectangleF _rectNavBar;
        private RectangleF _rectHomeTab;
        private RectangleF _rectSettingsTab;
        private RectangleF _rectStatus;
        private RectangleF _rectBack;

        private RectangleF _tileAimbot;
        private RectangleF _tileChams;
        private RectangleF _tileSniper;

        private RectangleF _rectAimbotDllCard;
        private RectangleF _rectChamsDllCard;

        private RectangleF _sniperListRect;
        private float _sniperScroll = 0f;
        private float _maxSniperScroll = 0f;

        private RectangleF _settingsRect;
        private float _settingsScroll = 0f;
        private float _maxSettingsScroll = 0f;

        // Feature classes
        enum FeatureType { OffsetCopy, Replace }

        class Feature
        {
            public string Title = "";
            public string ScanPattern = "";
            public string ReplacePattern = "";
            public FeatureType Type;
            public int ReadOffset;
            public int WriteOffset;

            public byte[] ReplaceBytes;
            public bool[] ReplaceMask;
            public int ReplaceLen;

            public volatile bool Active;
            public volatile bool Busy;
            public volatile bool NeedsRescan;
            public string StatusText = "OFF";

            public float ToggleAnim;
            public RectangleF Rect;

            public List<long> Addresses = new List<long>();
            public Dictionary<long, byte[]> OriginalBytes = new Dictionary<long, byte[]>();
            public DateTime LastReplaceTick = DateTime.MinValue;
        }

        private readonly List<Feature> _aimbotFeatures = new List<Feature>();
        private readonly List<Feature> _sniperFeatures = new List<Feature>();

        // Settings entries
        enum SettingKind
        {
            Header, AimHotkey, HideHotkey, Sound, CaptureHide,
            ParticleStyle, ParticleSize, CursorStyle
        }

        class SettingEntry
        {
            public SettingKind Kind;
            public string Label = "";
            public RectangleF Rect;
        }

        private readonly List<SettingEntry> _settingsEntries = new List<SettingEntry>();

        // Palette
        private static readonly Color ColBg = Color.FromArgb(14, 15, 22);
        private static readonly Color ColText = Color.FromArgb(245, 246, 252);
        private static readonly Color ColMuted = Color.FromArgb(150, 154, 172);
        private static readonly Color ColAccent = Color.FromArgb(255, 72, 52);
        private static readonly Color ColChams = Color.FromArgb(165, 110, 255);
        private static readonly Color ColWarn = Color.FromArgb(255, 190, 80);
        private static readonly Color ColDanger = Color.FromArgb(255, 100, 95);

        private class BackgroundParticle
        {
            public float X, Y, Vx, Vy, Size, Alpha, Phase, Speed;
        }

        private class CursorSpark
        {
            public float X, Y, Vx, Vy, Life, MaxLife, Size;
        }

        // Fonts
        private Font _fontTitle;
        private Font _fontModule;
        private Font _fontSub;
        private Font _fontSetting;
        private Font _fontChip;
        private Font _fontNav;
        private Font _fontStatus;
        private Font _fontHeaderSmall;

        // ============================================================
        //  CONSTRUCTOR
        // ============================================================
        public Form1()
        {
            InitializeComponent();
            InitFeatures();
            BuildSettingsEntries();
            SetupForm();
            BuildSounds();
            InitBackgroundParticles();
            StartAnimation();
        }

        private void InitializeComponent()
        {
            Text = "RDX AIMBOT";
            ClientSize = new Size(420, 344);
            StartPosition = FormStartPosition.CenterScreen;
            AutoScaleMode = AutoScaleMode.None;
        }

        private void SetupForm()
        {
            FormBorderStyle = FormBorderStyle.None;
            BackColor = ColBg;
            DoubleBuffered = true;
            KeyPreview = true;
            ShowInTaskbar = false;

            SetStyle(ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.UserPaint |
                     ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.ResizeRedraw, true);

            _fontTitle = new Font("Segoe UI", 19f, FontStyle.Bold);
            _fontModule = new Font("Segoe UI", 10.2f, FontStyle.Bold);
            _fontSub = new Font("Segoe UI", 7.2f, FontStyle.Regular);
            _fontSetting = new Font("Segoe UI", 8f, FontStyle.Regular);
            _fontChip = new Font("Segoe UI", 7.2f, FontStyle.Bold);
            _fontNav = new Font("Segoe UI", 8.2f, FontStyle.Bold);
            _fontStatus = new Font("Segoe UI", 8f, FontStyle.Regular);
            _fontHeaderSmall = new Font("Segoe UI", 7.3f, FontStyle.Bold);

            UpdateLayoutRects();
            UpdateRoundedRegion();

            MouseMove += OnFormMouseMove;
            MouseDown += OnFormMouseDown;
            MouseUp += OnFormMouseUp;
            MouseWheel += OnFormMouseWheel;
            MouseEnter += (s, e) => { _mouseInside = true; };
            MouseLeave += (s, e) =>
            {
                _mouseInside = false;
                _smoothMouse = new PointF(-1000, -1000);
            };
            Resize += (s, e) =>
            {
                UpdateLayoutRects();
                UpdateRoundedRegion();
            };
            Shown += (s, e) => ApplyCaptureHide();

            SetStatus("Ready.");
        }

        protected override CreateParams CreateParams
        {
            get
            {
                CreateParams cp = base.CreateParams;
                cp.ExStyle |= 0x00000080;
                return cp;
            }
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            ApplyCaptureHide();
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            _animTimer.Stop();
            try { RestoreAllFeatures(); } catch { }
            try { _mem.Dispose(); } catch { }
            try { SetWindowDisplayAffinity(Handle, WDA_NONE); } catch { }

            DisposeFont(_fontTitle);
            DisposeFont(_fontModule);
            DisposeFont(_fontSub);
            DisposeFont(_fontSetting);
            DisposeFont(_fontChip);
            DisposeFont(_fontNav);
            DisposeFont(_fontStatus);
            DisposeFont(_fontHeaderSmall);

            base.OnFormClosed(e);
        }

        private static void DisposeFont(Font f)
        {
            try { if (f != null) f.Dispose(); } catch { }
        }

        // ============================================================
        //  SOUND
        // ============================================================
        private void BuildSounds()
        {
            _wavOn = CreatePipWav(new[] { (880.0, 45.0), (1320.0, 65.0) }, 0.35);
            _wavOff = CreatePipWav(new[] { (660.0, 50.0), (440.0, 70.0) }, 0.35);
        }

        private static byte[] CreatePipWav((double freq, double ms)[] segments, double volume)
        {
            const int sampleRate = 22050;
            var pcm = new List<short>();

            foreach (var seg in segments)
            {
                int samples = (int)(sampleRate * (seg.ms / 1000.0));
                for (int i = 0; i < samples; i++)
                {
                    double t = i / (double)sampleRate;
                    double env = Math.Sin(Math.PI * i / samples);
                    double s = Math.Sin(2 * Math.PI * seg.freq * t) * 0.75 +
                               Math.Sin(2 * Math.PI * seg.freq * 2.0 * t) * 0.25;
                    pcm.Add((short)(s * env * volume * short.MaxValue));
                }
                for (int g = 0; g < 80; g++) pcm.Add(0);
            }

            using (var ms = new MemoryStream())
            using (var bw = new BinaryWriter(ms))
            {
                int dataSize = pcm.Count * 2;
                bw.Write(Encoding.ASCII.GetBytes("RIFF"));
                bw.Write(36 + dataSize);
                bw.Write(Encoding.ASCII.GetBytes("WAVE"));
                bw.Write(Encoding.ASCII.GetBytes("fmt "));
                bw.Write(16);
                bw.Write((short)1);
                bw.Write((short)1);
                bw.Write(sampleRate);
                bw.Write(sampleRate * 2);
                bw.Write((short)2);
                bw.Write((short)16);
                bw.Write(Encoding.ASCII.GetBytes("data"));
                bw.Write(dataSize);
                foreach (short s in pcm) bw.Write(s);
                return ms.ToArray();
            }
        }

        private void PlayPip(bool on)
        {
            if (!_soundEnabled) return;
            try
            {
                byte[] wav = on ? _wavOn : _wavOff;
                if (wav != null)
                    PlaySound(wav, IntPtr.Zero, SND_MEMORY | SND_ASYNC | SND_NODEFAULT);
            }
            catch { }
        }

        // ============================================================
        //  STATUS
        // ============================================================
        private void SetStatus(string message, bool error = false)
        {
            if (IsDisposed) return;
            if (InvokeRequired)
            {
                try { BeginInvoke(new Action<string, bool>(ApplyStatus), message, error); }
                catch (InvalidOperationException) { }
            }
            else ApplyStatus(message, error);
        }

        private void ApplyStatus(string message, bool error)
        {
            if (IsDisposed) return;
            _statusText = message ?? "";
            _statusError = error;
            Invalidate();
        }

        private void Post(Action action)
        {
            if (IsDisposed || !IsHandleCreated) return;
            try { BeginInvoke(action); } catch { }
        }

        // ============================================================
        //  LAYOUT
        // ============================================================
        private void UpdateLayoutRects()
        {
            int w = ClientSize.Width;
            int h = ClientSize.Height;
            if (w <= 0 || h <= 0) return;

            _rectClose = new RectangleF(w - 36, 14, 22, 22);
            _rectMin = new RectangleF(w - 64, 14, 22, 22);

            float navY = h - 10 - 34;
            _rectNavBar = new RectangleF(12, navY, w - 24, 34);
            float tabW = (_rectNavBar.Width - 8f) / 2f;
            _rectHomeTab = new RectangleF(_rectNavBar.X + 4, navY + 4, tabW, 26);
            _rectSettingsTab = new RectangleF(_rectNavBar.X + 4 + tabW, navY + 4, tabW, 26);

            _rectStatus = new RectangleF(16, navY - 22, w - 32, 16);
            _rectBack = new RectangleF(14, 56, 26, 22);

            float contentTop = 64f;
            float contentBottom = navY - 26f;
            float contentHeight = Math.Max(10f, contentBottom - contentTop);

            // Home tiles (3 in a row)
            float gap = 10f;
            float tileW = (w - 32f - gap * 2f) / 3f;
            float tileH = 104f;
            float ty = contentTop + Math.Max(0f, (contentHeight - tileH) / 2f);

            _tileAimbot = new RectangleF(16, ty, tileW, tileH);
            _tileChams = new RectangleF(16 + tileW + gap, ty, tileW, tileH);
            _tileSniper = new RectangleF(16 + (tileW + gap) * 2f, ty, tileW, tileH);

            // Submenu cards
            float subTop = 86f;
            _rectAimbotDllCard = new RectangleF(16, subTop, w - 32, 58f);
            _rectChamsDllCard = new RectangleF(16, subTop, w - 32, 58f);

            if (_aimbotFeatures.Count > 0)
                _aimbotFeatures[0].Rect = new RectangleF(16, subTop + 68f, w - 32, 46f);

            _sniperListRect = new RectangleF(16, 84f, w - 32, Math.Max(20f, contentBottom - 84f));

            _settingsRect = new RectangleF(16, contentTop, w - 32, contentHeight);
            LayoutSettingsEntries();
            LayoutSniperEntries();
        }

        private void LayoutSniperEntries()
        {
            if (_sniperFeatures.Count == 0) return;

            float gap = 6f;
            float rowH = 42f;
            float total = _sniperFeatures.Count * (rowH + gap) - gap;
            _maxSniperScroll = Math.Max(0f, total - _sniperListRect.Height);
            if (_sniperScroll > _maxSniperScroll) _sniperScroll = _maxSniperScroll;
            if (_sniperScroll < 0f) _sniperScroll = 0f;

            float y = _sniperListRect.Y - _sniperScroll;
            for (int i = 0; i < _sniperFeatures.Count; i++)
            {
                _sniperFeatures[i].Rect = new RectangleF(_sniperListRect.X, y, _sniperListRect.Width, rowH);
                y += rowH + gap;
            }
        }

        private void LayoutSettingsEntries()
        {
            if (_settingsEntries.Count == 0) return;

            float total = 0f;
            for (int i = 0; i < _settingsEntries.Count; i++)
            {
                SettingEntry e = _settingsEntries[i];
                float h = e.Kind == SettingKind.Header ? 20f : 27f;
                total += h + (e.Kind == SettingKind.Header ? 2f : 4f);
            }

            _maxSettingsScroll = Math.Max(0f, total - _settingsRect.Height);
            if (_settingsScroll > _maxSettingsScroll) _settingsScroll = _maxSettingsScroll;
            if (_settingsScroll < 0f) _settingsScroll = 0f;

            float y = 0f;
            for (int i = 0; i < _settingsEntries.Count; i++)
            {
                SettingEntry e = _settingsEntries[i];
                float h = e.Kind == SettingKind.Header ? 20f : 27f;
                e.Rect = new RectangleF(_settingsRect.X, _settingsRect.Y + y - _settingsScroll,
                    _settingsRect.Width, h);
                y += h + (e.Kind == SettingKind.Header ? 2f : 4f);
            }
        }

        private void UpdateRoundedRegion()
        {
            if (ClientSize.Width <= 0 || ClientSize.Height <= 0) return;
            using (var path = RoundRectPath(new RectangleF(0, 0, ClientSize.Width, ClientSize.Height), 18f))
            {
                Region old = Region;
                Region = new Region(path);
                if (old != null) old.Dispose();
            }
        }

        private void ApplyCaptureHide()
        {
            try
            {
                if (Handle == IntPtr.Zero) return;
                if (_captureHide)
                {
                    if (!SetWindowDisplayAffinity(Handle, WDA_EXCLUDEFROMCAPTURE))
                        SetWindowDisplayAffinity(Handle, WDA_MONITOR);
                }
                else SetWindowDisplayAffinity(Handle, WDA_NONE);
            }
            catch { }
        }

        // ============================================================
        //  FEATURES
        // ============================================================
        private void InitFeatures()
        {
            _aimbotFeatures.Clear();
            _sniperFeatures.Clear();

            _aimbotFeatures.Add(CreateFeature("Aimbot Normal V1", AIMBOT_NORMAL_V1_SCAN, null,
                FeatureType.OffsetCopy, AIM_READ, AIM_WRITE));

            _sniperFeatures.Add(CreateFeature("Sniper Scope", SNIPER_SCOPE_SCAN, SNIPER_SCOPE_REPLACE,
                FeatureType.Replace, 0, 0));
            _sniperFeatures.Add(CreateFeature("Sniper Aim", SNIPER_AIM_SCAN, SNIPER_AIM_REPLACE,
                FeatureType.Replace, 0, 0));
            _sniperFeatures.Add(CreateFeature("Fast Sniper Switch", FAST_SNIPER_SWITCH_SCAN, FAST_SNIPER_SWITCH_REPLACE,
                FeatureType.Replace, 0, 0));
            _sniperFeatures.Add(CreateFeature("Fast Landing", FAST_LANDING_SCAN, FAST_LANDING_REPLACE,
                FeatureType.Replace, 0, 0));
            _sniperFeatures.Add(CreateFeature("Wall Hack", WALL_HACK_SCAN, WALL_HACK_REPLACE,
                FeatureType.Replace, 0, 0));
            _sniperFeatures.Add(CreateFeature("VSK94 Unlimited Ammo", VSK94_SCAN, VSK94_REPLACE,
                FeatureType.Replace, 0, 0));
            _sniperFeatures.Add(CreateFeature("Guest Reset", GUEST_RESET_SCAN, GUEST_RESET_REPLACE,
                FeatureType.Replace, 0, 0));
        }

        private Feature CreateFeature(string title, string scan, string replace,
            FeatureType type, int readOff, int writeOff)
        {
            var f = new Feature
            {
                Title = title,
                ScanPattern = scan,
                ReplacePattern = replace ?? "",
                Type = type,
                ReadOffset = readOff,
                WriteOffset = writeOff,
                StatusText = "OFF"
            };

            if (!string.IsNullOrEmpty(replace))
            {
                byte[] rb;
                bool[] rm;
                RDXMemory.ParsePattern(replace, out rb, out rm);
                f.ReplaceBytes = rb;
                f.ReplaceMask = rm;
                f.ReplaceLen = rb.Length;
            }
            return f;
        }

        private void BuildSettingsEntries()
        {
            _settingsEntries.Clear();

            _settingsEntries.Add(new SettingEntry { Kind = SettingKind.Header, Label = "GENERAL" });
            _settingsEntries.Add(new SettingEntry { Kind = SettingKind.AimHotkey, Label = "Aimbot hotkey" });
            _settingsEntries.Add(new SettingEntry { Kind = SettingKind.HideHotkey, Label = "Panel hide key" });
            _settingsEntries.Add(new SettingEntry { Kind = SettingKind.Sound, Label = "Sound" });
            _settingsEntries.Add(new SettingEntry { Kind = SettingKind.CaptureHide, Label = "Capture hide" });

            _settingsEntries.Add(new SettingEntry { Kind = SettingKind.Header, Label = "PARTICLES" });
            _settingsEntries.Add(new SettingEntry { Kind = SettingKind.ParticleStyle, Label = "Particle style" });
            _settingsEntries.Add(new SettingEntry { Kind = SettingKind.ParticleSize, Label = "Particle size" });

            _settingsEntries.Add(new SettingEntry { Kind = SettingKind.Header, Label = "CURSOR" });
            _settingsEntries.Add(new SettingEntry { Kind = SettingKind.CursorStyle, Label = "Cursor animation" });
        }

        // ============================================================
        //  MEMORY / FEATURES APPLY
        // ============================================================
        private bool EnsureAttached()
        {
            if (_mem.IsAttached && _mem.IsAlive) return true;

            _mem.CloseProcess();
            string attached;
            return _mem.Attach(EMU_NAMES, out attached);
        }

        private static bool BytesEqual(byte[] a, byte[] b)
        {
            if (a == null || b == null || a.Length != b.Length) return false;
            for (int i = 0; i < a.Length; i++)
                if (a[i] != b[i]) return false;
            return true;
        }

        private bool ApplyFeatureCore(Feature f)
        {
            if (!EnsureAttached()) return false;

            List<long> addrs = _mem.FindPattern(f.ScanPattern, 8);
            if (addrs == null || addrs.Count == 0) return false;

            if (f.Type == FeatureType.OffsetCopy)
            {
                bool valid = false;
                for (int i = 0; i < addrs.Count; i++)
                {
                    byte[] test = _mem.ReadBytesAt(addrs[i] + f.ReadOffset, 4);
                    if (test != null) { valid = true; break; }
                }
                if (!valid) return false;

                f.Addresses = addrs;
                return true;
            }

            f.OriginalBytes.Clear();
            for (int i = 0; i < addrs.Count; i++)
            {
                long a = addrs[i];
                byte[] orig = _mem.ReadBytesAt(a, f.ReplaceLen);
                if (orig == null) continue;

                f.OriginalBytes[a] = orig;

                byte[] merged = new byte[f.ReplaceLen];
                for (int j = 0; j < f.ReplaceLen; j++)
                    merged[j] = f.ReplaceMask[j] ? f.ReplaceBytes[j] : orig[j];

                _mem.WriteBytesAt(a, merged);
            }

            if (f.OriginalBytes.Count == 0) return false;

            f.Addresses = addrs;
            return true;
        }

        private void RestoreFeature(Feature f)
        {
            lock (_memLock)
            {
                try
                {
                    if (f.Type == FeatureType.Replace && _mem.IsAttached)
                    {
                        foreach (var kv in f.OriginalBytes)
                        {
                            try { _mem.WriteBytesAt(kv.Key, kv.Value); } catch { }
                        }
                    }
                }
                catch { }

                f.OriginalBytes.Clear();
                f.Addresses.Clear();
            }
        }

        private void RestoreAllFeatures()
        {
            lock (_memLock)
            {
                try
                {
                    if (_mem.IsAttached)
                    {
                        RestoreList(_aimbotFeatures);
                        RestoreList(_sniperFeatures);
                    }
                }
                catch { }
            }
        }

        private void RestoreList(List<Feature> list)
        {
            for (int i = 0; i < list.Count; i++)
            {
                Feature f = list[i];
                if (f.Type == FeatureType.Replace && f.OriginalBytes.Count > 0)
                {
                    foreach (var kv in f.OriginalBytes)
                    {
                        try { _mem.WriteBytesAt(kv.Key, kv.Value); } catch { }
                    }
                }
            }
        }

        private async Task ToggleFeatureAsync(Feature f, bool turnOn)
        {
            if (f == null || f.Busy) return;

            if (!turnOn)
            {
                f.Active = false;
                f.StatusText = "OFF";
                RestoreFeature(f);
                PlayPip(false);
                Invalidate();
                return;
            }

            f.Busy = true;
            f.StatusText = "SCANNING...";
            Invalidate();

            bool ok = await Task.Run(() =>
            {
                lock (_memLock)
                {
                    try { return ApplyFeatureCore(f); } catch { return false; }
                }
            });

            f.Busy = false;

            if (ok)
            {
                f.Active = true;
                f.NeedsRescan = false;
                f.StatusText = "ACTIVE";
                SetStatus(f.Title + ": ACTIVE");
                PlayPip(true);
            }
            else
            {
                f.Active = false;
                f.StatusText = _mem.IsAttached ? "NOT FOUND" : "NOT ATTACHED";
                SetStatus(f.Title + ": " + f.StatusText, true);
                PlayPip(false);
            }

            Invalidate();
        }

        private void RequestRescan(Feature f)
        {
            if (f == null || f.Busy || !f.Active) return;

            f.Busy = true;
            f.StatusText = "SCANNING...";

            Task.Run(() =>
            {
                bool ok;
                lock (_memLock)
                {
                    ok = false;
                    try { ok = ApplyFeatureCore(f); } catch { ok = false; }
                }

                Post(() =>
                {
                    f.Busy = false;
                    if (!f.Active) { Invalidate(); return; }

                    if (ok)
                    {
                        f.NeedsRescan = false;
                        f.StatusText = "ACTIVE";
                    }
                    else
                    {
                        f.NeedsRescan = true;
                        f.StatusText = "WAITING...";
                    }
                    Invalidate();
                });
            });
        }

        private void TickReapply()
        {
            if ((DateTime.UtcNow - _lastReapply).TotalMilliseconds < 25) return;

            if (!_mem.IsAttached)
            {
                if (AnyFeatureActive() && (DateTime.UtcNow - _lastAttachTry).TotalMilliseconds > 1200)
                {
                    _lastAttachTry = DateTime.UtcNow;
                    if (MonitorTryEnter(_memLock))
                    {
                        try
                        {
                            if (EnsureAttached())
                                SetStatus("Attached: " + _mem.TargetName + " (pid " + _mem.TargetPid + ")");
                        }
                        catch { }
                        finally { MonitorExit(_memLock); }
                    }
                }
                return;
            }

            if (!_mem.IsAlive)
            {
                if (MonitorTryEnter(_memLock))
                {
                    try
                    {
                        _mem.CloseProcess();
                        ResetFeatureList(_aimbotFeatures);
                        ResetFeatureList(_sniperFeatures);
                        SetStatus("Emulator closed. Waiting...", false);
                    }
                    catch { }
                    finally { MonitorExit(_memLock); }
                }
                return;
            }

            _lastReapply = DateTime.UtcNow;

            if (!MonitorTryEnter(_memLock)) return;

            try
            {
                bool anyRescanNeeded = false;
                if (ProcessFeatureList(_aimbotFeatures, ref anyRescanNeeded)) { }
                if (ProcessFeatureList(_sniperFeatures, ref anyRescanNeeded)) { }

                if (anyRescanNeeded)
                {
                    for (int i = 0; i < _aimbotFeatures.Count; i++)
                    {
                        Feature f = _aimbotFeatures[i];
                        if (f.Active && !f.Busy && (f.NeedsRescan || f.Addresses.Count == 0))
                            RequestRescan(f);
                    }
                    for (int i = 0; i < _sniperFeatures.Count; i++)
                    {
                        Feature f = _sniperFeatures[i];
                        if (f.Active && !f.Busy && (f.NeedsRescan || f.Addresses.Count == 0))
                            RequestRescan(f);
                    }
                }
            }
            catch { }
            finally { MonitorExit(_memLock); }
        }

        private void ResetFeatureList(List<Feature> list)
        {
            for (int i = 0; i < list.Count; i++)
            {
                Feature f = list[i];
                if (f.Active)
                {
                    f.Addresses.Clear();
                    f.OriginalBytes.Clear();
                    f.NeedsRescan = true;
                    f.StatusText = "WAITING...";
                }
            }
        }

        private bool ProcessFeatureList(List<Feature> list, ref bool anyRescanNeeded)
        {
            for (int i = 0; i < list.Count; i++)
            {
                Feature f = list[i];
                if (!f.Active || f.Busy) continue;

                if (f.NeedsRescan || f.Addresses.Count == 0)
                {
                    anyRescanNeeded = true;
                    continue;
                }

                if (f.Type == FeatureType.OffsetCopy)
                {
                    for (int j = 0; j < f.Addresses.Count; j++)
                    {
                        long a = f.Addresses[j];
                        byte[] rb = _mem.ReadBytesAt(a + f.ReadOffset, 4);
                        if (rb == null) continue;

                        byte[] cw = _mem.ReadBytesAt(a + f.WriteOffset, 4);
                        if (cw != null && BytesEqual(rb, cw)) continue;

                        _mem.WriteBytesAt(a + f.WriteOffset, rb);
                    }
                }
                else
                {
                    if ((DateTime.UtcNow - f.LastReplaceTick).TotalMilliseconds < 250) continue;
                    f.LastReplaceTick = DateTime.UtcNow;

                    for (int j = 0; j < f.Addresses.Count; j++)
                    {
                        long a = f.Addresses[j];
                        byte[] cur = _mem.ReadBytesAt(a, f.ReplaceLen);
                        if (cur == null) continue;

                        byte[] merged = new byte[f.ReplaceLen];
                        for (int k = 0; k < f.ReplaceLen; k++)
                            merged[k] = f.ReplaceMask[k] ? f.ReplaceBytes[k] : cur[k];

                        _mem.WriteBytesAt(a, merged);
                    }
                }
            }
            return false;
        }

        private bool AnyFeatureActive()
        {
            for (int i = 0; i < _aimbotFeatures.Count; i++)
                if (_aimbotFeatures[i].Active) return true;
            for (int i = 0; i < _sniperFeatures.Count; i++)
                if (_sniperFeatures[i].Active) return true;
            return false;
        }

        private static bool MonitorTryEnter(object obj)
        {
            return System.Threading.Monitor.TryEnter(obj);
        }

        private static void MonitorExit(object obj)
        {
            try { System.Threading.Monitor.Exit(obj); } catch { }
        }

        // ============================================================
        //  INJECTORS
        // ============================================================
        private static string FindDefaultAimDll()
        {
            try
            {
                string baseDir = AppDomain.CurrentDomain.BaseDirectory;
                string found = SearchDllIn(baseDir);
                if (found != null) return found;

                DirectoryInfo dir = new DirectoryInfo(baseDir);
                for (int level = 0; level < 8 && dir != null; level++, dir = dir.Parent)
                {
                    found = SearchDllIn(dir.FullName);
                    if (found != null) return found;

                    string p = Path.Combine(dir.FullName, AimDllRelativePath);
                    if (File.Exists(p)) return p;
                }
            }
            catch { }
            return "";
        }

        private static string SearchDllIn(string folder)
        {
            string direct = Path.Combine(folder, AimDllFileName);
            if (File.Exists(direct)) return direct;

            try
            {
                foreach (string sub in Directory.GetDirectories(folder))
                {
                    string p = Path.Combine(sub, AimDllFileName);
                    if (File.Exists(p)) return p;
                    try
                    {
                        foreach (string sub2 in Directory.GetDirectories(sub))
                        {
                            string q = Path.Combine(sub2, AimDllFileName);
                            if (File.Exists(q)) return q;
                        }
                    }
                    catch { }
                }
            }
            catch { }
            return null;
        }

        private static ulong BridgeToken(uint pid)
        {
            unchecked
            {
                ulong x = BridgeSecret ^ ((ulong)pid * 0x9E3779B97F4A7C15UL);
                x ^= x >> 33;
                x *= 0xFF51AFD7ED558CCDUL;
                x ^= x >> 33;
                return x;
            }
        }

        private static Process FindTargetProcess()
        {
            for (int n = 0; n < EMU_NAMES.Length; n++)
            {
                string name = EMU_NAMES[n];
                if (string.IsNullOrWhiteSpace(name)) continue;

                Process[] procs;
                try { procs = Process.GetProcessesByName(name); }
                catch { continue; }

                if (procs == null || procs.Length == 0) continue;

                for (int i = 0; i < procs.Length; i++)
                {
                    try
                    {
                        if (procs[i].MainWindowHandle != IntPtr.Zero) return procs[i];
                    }
                    catch { }
                }
                return procs[0];
            }
            return null;
        }

        private bool InjectAimbotDll()
        {
            string dllPath = FindDefaultAimDll();
            if (dllPath.Length == 0)
            {
                SetStatus("Aimbot DLL not found: " + AimDllRelativePath, true);
                return false;
            }
            dllPath = Path.GetFullPath(dllPath);

            Process target = FindTargetProcess();
            if (target == null)
            {
                SetStatus("HD-Player.exe is not running.", true);
                return false;
            }

            int pid = target.Id;
            SetStatus("Injecting AIMBOT DLL (pid " + pid + ")...");

            // If 32-bit caller and 64-bit target, use WOW64->64 injection
            if (IntPtr.Size == 4 && !IsProcessWow64(target))
            {
                bool wowOk;
                string wowErr;
                RDXMemory temp = new RDXMemory();
                string attached;
                if (!temp.Attach(new[] { target.ProcessName }, out attached))
                {
                    SetStatus("Aimbot DLL: OpenProcess failed (run as admin).", true);
                    return false;
                }
                try
                {
                    wowOk = temp.InjectDllWow64To64(dllPath, out wowErr);
                }
                finally { temp.Dispose(); }

                if (wowOk)
                {
                    SetStatus("AIMBOT DLL: INJECTED OK (64-bit bridge).");
                    return true;
                }
                else
                {
                    SetStatus("Aimbot DLL 64-bit bridge failed: " + wowErr, true);
                    return false;
                }
            }

            return InjectDllStandard(pid, dllPath, true, true, "AIMBOT DLL");
        }

        private static bool IsProcessWow64(Process p)
        {
            try
            {
                bool wow64;
                return IsWow64Process(p.Handle, out wow64) && wow64;
            }
            catch { return true; }
        }

        private bool InjectDllStandard(int pid, string dllPath, bool wideChar, bool useBridge, string tag)
        {
            IntPtr hMap = IntPtr.Zero;
            IntPtr view = IntPtr.Zero;
            IntPtr hProc = IntPtr.Zero;
            IntPtr remotePath = IntPtr.Zero;
            IntPtr hThread = IntPtr.Zero;

            try
            {
                if (useBridge)
                {
                    string mapName = BridgeNamePrefix + pid.ToString("X");
                    hMap = CreateFileMappingW(new IntPtr(-1), IntPtr.Zero, PageReadWrite, 0, 64, mapName);
                    if (hMap != IntPtr.Zero)
                    {
                        view = MapViewOfFile(hMap, FileMapAllAccess, 0, 0, (UIntPtr)64);
                        if (view != IntPtr.Zero)
                        {
                            Marshal.WriteInt32(view, 0, unchecked((int)BridgeMagic));
                            Marshal.WriteInt32(view, 4, unchecked((int)BridgeVersion));
                            Marshal.WriteInt32(view, 8, pid);
                            Marshal.WriteInt32(view, 12, 0);
                            Marshal.WriteInt64(view, 16, unchecked((long)BridgeToken((uint)pid)));
                        }
                    }
                }

                hProc = OpenProcess(
                    ProcessCreateThread | ProcessVmOperation | ProcessVmWrite |
                    ProcessVmRead | ProcessQueryInformation, false, pid);

                if (hProc == IntPtr.Zero)
                    throw new Win32Exception(Marshal.GetLastWin32Error(), "OpenProcess failed (run as administrator?)");

                string procName = wideChar ? "LoadLibraryW" : "LoadLibraryA";
                IntPtr loadLib = GetProcAddress(GetModuleHandleW("kernel32.dll"), procName);
                if (loadLib == IntPtr.Zero)
                    throw new Win32Exception(Marshal.GetLastWin32Error(), "GetProcAddress failed");

                byte[] pathBytes = wideChar
                    ? Encoding.Unicode.GetBytes(dllPath + "\0")
                    : Encoding.ASCII.GetBytes(dllPath + "\0");

                remotePath = VirtualAllocEx(hProc, IntPtr.Zero, (UIntPtr)pathBytes.Length,
                    MemCommit | MemReserve, PageReadWrite);
                if (remotePath == IntPtr.Zero)
                    throw new Win32Exception(Marshal.GetLastWin32Error(), "VirtualAllocEx failed");

                UIntPtr written;
                if (!WriteProcessMemory(hProc, remotePath, pathBytes, (UIntPtr)pathBytes.Length, out written) ||
                    written.ToUInt64() != (ulong)pathBytes.Length)
                    throw new Win32Exception(Marshal.GetLastWin32Error(), "WriteProcessMemory failed");

                uint threadId;
                hThread = CreateRemoteThread(hProc, IntPtr.Zero, UIntPtr.Zero, loadLib, remotePath, 0, out threadId);
                if (hThread == IntPtr.Zero)
                    throw new Win32Exception(Marshal.GetLastWin32Error(), "CreateRemoteThread failed");

                uint wait = WaitForSingleObject(hThread, 10000);
                if (wait != WaitObject0) throw new Exception("LoadLibrary timed out.");

                UIntPtr exitCode;
                if (!GetExitCodeThread(hThread, out exitCode))
                    throw new Win32Exception(Marshal.GetLastWin32Error(), "GetExitCodeThread failed");

                if (exitCode == UIntPtr.Zero)
                {
                    SetStatus(tag + ": injection refused (LoadLibrary returned 0).", true);
                    return false;
                }

                SetStatus(tag + ": INJECTED OK (0x" + exitCode.ToUInt64().ToString("X") + ").");
                return true;
            }
            catch (Exception ex)
            {
                SetStatus(tag + " inject error: " + ex.Message, true);
                return false;
            }
            finally
            {
                if (hThread != IntPtr.Zero) CloseHandle(hThread);
                if (hProc != IntPtr.Zero && remotePath != IntPtr.Zero)
                    VirtualFreeEx(hProc, remotePath, UIntPtr.Zero, MemRelease);
                if (hProc != IntPtr.Zero) CloseHandle(hProc);
                if (view != IntPtr.Zero) UnmapViewOfFile(view);
                if (hMap != IntPtr.Zero) CloseHandle(hMap);
            }
        }

        private static bool ExtractEmbeddedResource(string resourceName, string outputPath)
        {
            try
            {
                Assembly asm = Assembly.GetExecutingAssembly();
                using (Stream resourceStream = asm.GetManifestResourceStream(resourceName))
                {
                    if (resourceStream == null) return false;

                    string dir = Path.GetDirectoryName(outputPath);
                    if (!string.IsNullOrEmpty(dir)) Directory.CreateDirectory(dir);

                    using (FileStream fs = new FileStream(outputPath, FileMode.Create, FileAccess.Write, FileShare.Read))
                    {
                        byte[] buffer = new byte[8192];
                        int read;
                        while ((read = resourceStream.Read(buffer, 0, buffer.Length)) > 0)
                            fs.Write(buffer, 0, read);
                    }
                }
                return true;
            }
            catch { return false; }
        }

        private static string FindChamsResourceName()
        {
            try
            {
                foreach (string n in Assembly.GetExecutingAssembly().GetManifestResourceNames())
                {
                    if (n.EndsWith("pushpa.dll", StringComparison.OrdinalIgnoreCase))
                        return n;
                }
            }
            catch { }
            return null;
        }

        private static string FindFileNearExe(string fileName)
        {
            try
            {
                string baseDir = AppDomain.CurrentDomain.BaseDirectory;
                string direct = Path.Combine(baseDir, fileName);
                if (File.Exists(direct)) return direct;

                DirectoryInfo dir = new DirectoryInfo(baseDir);
                for (int level = 0; level < 8 && dir != null; level++, dir = dir.Parent)
                {
                    string p = Path.Combine(dir.FullName, fileName);
                    if (File.Exists(p)) return p;

                    try
                    {
                        foreach (string sub in Directory.GetDirectories(dir.FullName))
                        {
                            string q = Path.Combine(sub, fileName);
                            if (File.Exists(q)) return q;
                        }
                    }
                    catch { }
                }
            }
            catch { }
            return null;
        }

        private static string FindFallbackChamsDll()
        {
            string[] names = { "pushpa.dll", "pushpagg.pushpa.dll", "opengl32.dll", "rdx.dll" };
            for (int i = 0; i < names.Length; i++)
            {
                string p = FindFileNearExe(names[i]);
                if (!string.IsNullOrEmpty(p)) return p;
            }
            return null;
        }

        private bool InjectChamsDll()
        {
            Process target = FindTargetProcess();
            if (target == null)
            {
                SetStatus("HD-Player.exe is not running.", true);
                return false;
            }

            int pid = target.Id;
            SetStatus("Injecting CHAMS (pid " + pid + ")...");

            string tempDllPath = Path.Combine(Path.GetTempPath(), ChamsTempDllName);

            bool extracted = ExtractEmbeddedResource(ChamsResourceName, tempDllPath);
            if (!extracted)
            {
                string alt = FindChamsResourceName();
                if (!string.IsNullOrEmpty(alt))
                    extracted = ExtractEmbeddedResource(alt, tempDllPath);
            }

            if (!extracted)
            {
                string fallback = FindFallbackChamsDll();
                if (!string.IsNullOrEmpty(fallback)) tempDllPath = fallback;
                else
                {
                    SetStatus("Chams DLL not found (resource " + ChamsResourceName + ").", true);
                    return false;
                }
            }

            if (IntPtr.Size == 4 && !IsProcessWow64(target))
            {
                RDXMemory temp = new RDXMemory();
                string attached;
                if (!temp.Attach(new[] { target.ProcessName }, out attached))
                {
                    SetStatus("Chams: OpenProcess failed (run as admin).", true);
                    return false;
                }
                bool wowOk;
                string wowErr;
                try
                {
                    wowOk = temp.InjectDllWow64To64(tempDllPath, out wowErr);
                }
                finally { temp.Dispose(); }

                if (wowOk)
                {
                    SetStatus("CHAMS: INJECTED OK (64-bit bridge).");
                    return true;
                }
                else
                {
                    SetStatus("Chams 64-bit bridge failed: " + wowErr, true);
                    return false;
                }
            }

            return InjectDllStandard(pid, tempDllPath, false, false, "CHAMS");
        }

        // ============================================================
        //  MODULE TOGGLES
        // ============================================================
        private async Task ToggleAimbotModuleAsync(bool turnOn)
        {
            if (_aimbotBusy) return;

            if (!turnOn)
            {
                _aimbotOn = false;
                SetStatus("AIMBOT DLL: STANDBY");
                PlayPip(false);
                Invalidate();
                return;
            }

            if (_aimbotInjected)
            {
                _aimbotOn = true;
                SetStatus("AIMBOT DLL: ACTIVE");
                PlayPip(true);
                Invalidate();
                return;
            }

            _aimbotBusy = true;
            SetStatus("Injecting AIMBOT DLL...");
            Invalidate();

            bool ok = await Task.Run(() => InjectAimbotDll());
            _aimbotBusy = false;

            if (ok)
            {
                _aimbotInjected = true;
                _aimbotOn = true;
                PlayPip(true);
            }
            else
            {
                _aimbotOn = false;
                PlayPip(false);
            }
            Invalidate();
        }

        private async Task ToggleChamsModuleAsync(bool turnOn)
        {
            if (_chamsBusy) return;

            if (!turnOn)
            {
                _chamsOn = false;
                SetStatus("CHAMS MENU: STANDBY");
                PlayPip(false);
                Invalidate();
                return;
            }

            if (_chamsInjected)
            {
                _chamsOn = true;
                SetStatus("CHAMS MENU: ACTIVE");
                PlayPip(true);
                Invalidate();
                return;
            }

            _chamsBusy = true;
            SetStatus("Injecting CHAMS...");
            Invalidate();

            bool ok = await Task.Run(() => InjectChamsDll());
            _chamsBusy = false;

            if (ok)
            {
                _chamsInjected = true;
                _chamsOn = true;
                PlayPip(true);
            }
            else
            {
                _chamsOn = false;
                PlayPip(false);
            }
            Invalidate();
        }

        // ============================================================
        //  HOTKEYS
        // ============================================================
        private void PollHotkeys()
        {
            if (_capturing != 0) return;

            bool hideDown = (GetAsyncKeyState(_hideHotkeyVk) & 0x8000) != 0;
            if (hideDown && !_hideKeyWasDown) TogglePanelVisibility();
            _hideKeyWasDown = hideDown;

            bool aimDown = (GetAsyncKeyState(_aimHotkeyVk) & 0x8000) != 0;
            if (aimDown && !_aimKeyWasDown) OnAimHotkeyPressed();
            _aimKeyWasDown = aimDown;
        }

        private void TogglePanelVisibility()
        {
            if (Visible)
            {
                _dragging = false;
                _mouseInside = false;
                _smoothMouse = new PointF(-1000, -1000);
                Hide();
            }
            else
            {
                Show();
                WindowState = FormWindowState.Normal;
                BringToFront();
                Activate();
                ApplyCaptureHide();
                Invalidate();
            }
        }

        private void OnAimHotkeyPressed()
        {
            if (_aimbotBusy) return;

            if (!_aimbotInjected)
            {
                _ = ToggleAimbotModuleAsync(true);
                return;
            }

            _aimbotOn = !_aimbotOn;
            SetStatus(_aimbotOn ? "AIMBOT DLL: ACTIVE" : "AIMBOT DLL: STANDBY");
            PlayPip(_aimbotOn);
            Invalidate();
        }

        private string VkToName(int vk)
        {
            switch (vk)
            {
                case 0x01: return "LMB";
                case 0x02: return "RMB";
                case 0x04: return "MMB";
                case 0x05: return "X1";
                case 0x06: return "X2";
                case 0x08: return "BACK";
                case 0x09: return "TAB";
                case 0x0D: return "ENTER";
                case 0x10: return "SHIFT";
                case 0x11: return "CTRL";
                case 0x12: return "ALT";
                case 0x1B: return "ESC";
                case 0x20: return "SPACE";
                case 0x25: return "LEFT";
                case 0x26: return "UP";
                case 0x27: return "RIGHT";
                case 0x28: return "DOWN";
            }
            if (vk >= 0x70 && vk <= 0x87) return "F" + (vk - 0x6F);
            if (vk >= 0x30 && vk <= 0x39) return ((char)vk).ToString();
            if (vk >= 0x41 && vk <= 0x5A) return ((char)vk).ToString();
            return "VK_" + vk.ToString("X2");
        }

        private void AssignHotkey(int vk)
        {
            if (_capturing == 1)
            {
                if (vk == _hideHotkeyVk)
                {
                    _capturing = 0;
                    SetStatus("That key is already the panel hide key.", true);
                    PlayPip(false);
                    Invalidate();
                    return;
                }
                _aimHotkeyVk = vk;
                _aimHotkeyName = VkToName(vk);
                _aimKeyWasDown = (GetAsyncKeyState(vk) & 0x8000) != 0;
                _capturing = 0;
                SetStatus("AIMBOT hotkey set to " + _aimHotkeyName + ".");
                PlayPip(true);
            }
            else if (_capturing == 2)
            {
                if (vk == _aimHotkeyVk)
                {
                    _capturing = 0;
                    SetStatus("That key is already the AIMBOT hotkey.", true);
                    PlayPip(false);
                    Invalidate();
                    return;
                }
                _hideHotkeyVk = vk;
                _hideHotkeyName = VkToName(vk);
                _hideKeyWasDown = (GetAsyncKeyState(vk) & 0x8000) != 0;
                _capturing = 0;
                SetStatus("Panel hide key set to " + _hideHotkeyName + ".");
                PlayPip(true);
            }
            Invalidate();
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (_capturing != 0)
            {
                int vk = (int)(keyData & Keys.KeyCode);
                if (vk == 0x1B)
                {
                    _capturing = 0;
                    SetStatus("Hotkey capture cancelled.");
                    Invalidate();
                    return true;
                }
                AssignHotkey(vk);
                return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        private void CaptureMouseHotkey(MouseButtons button)
        {
            int vk;
            switch (button)
            {
                case MouseButtons.Left: vk = 0x01; break;
                case MouseButtons.Right: vk = 0x02; break;
                case MouseButtons.Middle: vk = 0x04; break;
                case MouseButtons.XButton1: vk = 0x05; break;
                case MouseButtons.XButton2: vk = 0x06; break;
                default: return;
            }
            AssignHotkey(vk);
        }

        // ============================================================
        //  MOUSE
        // ============================================================
        private void OnFormMouseMove(object sender, MouseEventArgs e)
        {
            _mousePos = new PointF(e.X, e.Y);
            _mouseInside = true;
            if (_smoothMouse.X < -500) _smoothMouse = _mousePos;

            if (_dragging)
            {
                Point cur = System.Windows.Forms.Cursor.Position;
                Location = new Point(cur.X - _dragOffset.X, cur.Y - _dragOffset.Y);
                return;
            }

            if (_cursorStyle > 0 && _cursorSparks.Count < 28 && _rng.NextDouble() < 0.6)
            {
                _cursorSparks.Add(new CursorSpark
                {
                    X = e.X + (float)(_rng.NextDouble() - 0.5) * 6,
                    Y = e.Y + (float)(_rng.NextDouble() - 0.5) * 6,
                    Vx = (float)(_rng.NextDouble() - 0.5) * 26f,
                    Vy = (float)(_rng.NextDouble() - 0.5) * 26f - 9f,
                    Life = 0.45f + (float)_rng.NextDouble() * 0.35f,
                    MaxLife = 0.8f,
                    Size = 1.6f + (float)_rng.NextDouble() * 2.4f
                });
            }
        }

        private void OnFormMouseDown(object sender, MouseEventArgs e)
        {
            if (_capturing != 0)
            {
                CaptureMouseHotkey(e.Button);
                return;
            }

            if (_rectClose.Contains(e.X, e.Y))
            {
                Close();
                return;
            }

            if (_rectMin.Contains(e.X, e.Y))
            {
                WindowState = FormWindowState.Minimized;
                return;
            }

            if (_rectHomeTab.Contains(e.X, e.Y))
            {
                _view = 0;
                Invalidate();
                return;
            }

            if (_rectSettingsTab.Contains(e.X, e.Y))
            {
                _view = 4;
                LayoutSettingsEntries();
                Invalidate();
                return;
            }

            if (_view > 0 && _view <= 3 && _rectBack.Contains(e.X, e.Y))
            {
                _view = 0;
                Invalidate();
                return;
            }

            if (_view == 0)
            {
                if (_tileAimbot.Contains(e.X, e.Y)) { _view = 1; Invalidate(); return; }
                if (_tileChams.Contains(e.X, e.Y)) { _view = 2; Invalidate(); return; }
                if (_tileSniper.Contains(e.X, e.Y)) { _view = 3; LayoutSniperEntries(); Invalidate(); return; }
            }
            else if (_view == 1)
            {
                if (_rectAimbotDllCard.Contains(e.X, e.Y))
                {
                    if (!_aimbotBusy) _ = ToggleAimbotModuleAsync(!_aimbotOn);
                    return;
                }
                if (_aimbotFeatures.Count > 0 && _aimbotFeatures[0].Rect.Contains(e.X, e.Y))
                {
                    Feature f = _aimbotFeatures[0];
                    if (!f.Busy) _ = ToggleFeatureAsync(f, !f.Active);
                    return;
                }
            }
            else if (_view == 2)
            {
                if (_rectChamsDllCard.Contains(e.X, e.Y))
                {
                    if (!_chamsBusy) _ = ToggleChamsModuleAsync(!_chamsOn);
                    return;
                }
            }
            else if (_view == 3)
            {
                if (_sniperListRect.Contains(e.X, e.Y))
                {
                    for (int i = 0; i < _sniperFeatures.Count; i++)
                    {
                        Feature f = _sniperFeatures[i];
                        if (f.Rect.Contains(e.X, e.Y))
                        {
                            if (!f.Busy) _ = ToggleFeatureAsync(f, !f.Active);
                            return;
                        }
                    }
                }
            }
            else if (_view == 4)
            {
                if (_settingsRect.Contains(e.X, e.Y))
                {
                    for (int i = 0; i < _settingsEntries.Count; i++)
                    {
                        SettingEntry entry = _settingsEntries[i];
                        if (entry.Kind != SettingKind.Header && entry.Rect.Contains(e.X, e.Y))
                        {
                            HandleSettingClick(entry);
                            return;
                        }
                    }
                }
            }

            if (e.Button == MouseButtons.Left && e.Y < 58)
            {
                _dragging = true;
                Point cur = System.Windows.Forms.Cursor.Position;
                _dragOffset = new Point(cur.X - Left, cur.Y - Top);
            }
        }

        private void OnFormMouseUp(object sender, MouseEventArgs e)
        {
            _dragging = false;
        }

        private void OnFormMouseWheel(object sender, MouseEventArgs e)
        {
            if (_view == 4 && _maxSettingsScroll > 0f)
            {
                _settingsScroll -= e.Delta * 0.25f;
                if (_settingsScroll < 0f) _settingsScroll = 0f;
                if (_settingsScroll > _maxSettingsScroll) _settingsScroll = _maxSettingsScroll;
                LayoutSettingsEntries();
                Invalidate();
            }
            else if (_view == 3 && _maxSniperScroll > 0f)
            {
                _sniperScroll -= e.Delta * 0.25f;
                if (_sniperScroll < 0f) _sniperScroll = 0f;
                if (_sniperScroll > _maxSniperScroll) _sniperScroll = _maxSniperScroll;
                LayoutSniperEntries();
                Invalidate();
            }
        }

        private void HandleSettingClick(SettingEntry entry)
        {
            switch (entry.Kind)
            {
                case SettingKind.AimHotkey:
                    _capturing = 1;
                    SetStatus("Press any key or mouse button for AIMBOT hotkey...");
                    break;

                case SettingKind.HideHotkey:
                    _capturing = 2;
                    SetStatus("Press any key or mouse button for panel hide key...");
                    break;

                case SettingKind.Sound:
                    if (!_soundEnabled) { _soundEnabled = true; PlayPip(true); }
                    else { PlayPip(false); _soundEnabled = false; }
                    SetStatus("Sound: " + (_soundEnabled ? "ON" : "OFF") + ".");
                    break;

                case SettingKind.CaptureHide:
                    _captureHide = !_captureHide;
                    ApplyCaptureHide();
                    SetStatus("Capture hide: " + (_captureHide ? "ON" : "OFF") + ".");
                    PlayPip(_captureHide);
                    break;

                case SettingKind.ParticleStyle:
                    _particleStyle = (_particleStyle + 1) % 4;
                    SetStatus("Particle style: " + ParticleStyleName(_particleStyle) + ".");
                    PlayPip(true);
                    break;

                case SettingKind.ParticleSize:
                    _particleSizeIdx = (_particleSizeIdx + 1) % 3;
                    SetStatus("Particle size: " + ParticleSizeName(_particleSizeIdx) + ".");
                    PlayPip(true);
                    break;

                case SettingKind.CursorStyle:
                    _cursorStyle = (_cursorStyle + 1) % 4;
                    SetStatus("Cursor animation: " + CursorStyleName(_cursorStyle) + ".");
                    PlayPip(_cursorStyle > 0);
                    break;
            }
            Invalidate();
        }

        private static string ParticleStyleName(int s)
        {
            switch (s)
            {
                case 0: return "DOTS";
                case 1: return "LINES";
                case 2: return "WAVES";
                default: return "ORBS";
            }
        }

        private static string ParticleSizeName(int s)
        {
            switch (s)
            {
                case 0: return "SMALL";
                case 1: return "MEDIUM";
                default: return "LARGE";
            }
        }

        private static string CursorStyleName(int s)
        {
            switch (s)
            {
                case 1: return "GLOW";
                case 2: return "RING";
                case 3: return "COMET";
                default: return "OFF";
            }
        }

        // ============================================================
        //  ANIMATION
        // ============================================================
        private void InitBackgroundParticles()
        {
            _bgParticles.Clear();
            for (int i = 0; i < 46; i++)
            {
                _bgParticles.Add(new BackgroundParticle
                {
                    X = (float)_rng.NextDouble() * Width,
                    Y = (float)_rng.NextDouble() * Height,
                    Vx = (float)(_rng.NextDouble() - 0.5) * 18f,
                    Vy = (float)(_rng.NextDouble() - 0.5) * 14f,
                    Size = 1.4f + (float)_rng.NextDouble() * 2.2f,
                    Alpha = 0.25f + (float)_rng.NextDouble() * 0.55f,
                    Phase = (float)(_rng.NextDouble() * Math.PI * 2),
                    Speed = 0.7f + (float)_rng.NextDouble() * 1.5f
                });
            }
        }

        private void StartAnimation()
        {
            _animTimer.Interval = 16;
            _animTimer.Tick += OnAnimTick;
            _animTimer.Start();
        }

        private void OnAnimTick(object sender, EventArgs e)
        {
            double now = _clock.Elapsed.TotalSeconds;
            double dt = Math.Min(0.05, now - _lastTime);
            _lastTime = now;
            _time += dt;

            PollHotkeys();

            if (!Visible) return;

            if (_mouseInside)
            {
                _smoothMouse.X += (_mousePos.X - _smoothMouse.X) * 0.28f;
                _smoothMouse.Y += (_mousePos.Y - _smoothMouse.Y) * 0.28f;
            }

            float step = (float)(dt * 11.0);
            _aimToggleAnim = Approach(_aimToggleAnim, _aimbotOn ? 1f : 0f, step);
            _chamsToggleAnim = Approach(_chamsToggleAnim, _chamsOn ? 1f : 0f, step);

            UpdateFeatureAnim(_aimbotFeatures, step);
            UpdateFeatureAnim(_sniperFeatures, step);

            float pdt = (float)dt;
            for (int i = 0; i < _bgParticles.Count; i++)
            {
                BackgroundParticle p = _bgParticles[i];
                p.X += p.Vx * pdt;
                p.Y += p.Vy * pdt;
                p.Phase += p.Speed * pdt;

                if (_particleStyle == 2)
                    p.Y += (float)Math.Sin(p.Phase * 1.6 + p.X * 0.03f) * 12f * pdt;

                if (p.X < -10) p.X = Width + 10;
                if (p.X > Width + 10) p.X = -10;
                if (p.Y < -10) p.Y = Height + 10;
                if (p.Y > Height + 10) p.Y = -10;
            }

            for (int i = _cursorSparks.Count - 1; i >= 0; i--)
            {
                CursorSpark s = _cursorSparks[i];
                s.X += s.Vx * pdt;
                s.Y += s.Vy * pdt;
                s.Life -= pdt;
                if (s.Life <= 0) _cursorSparks.RemoveAt(i);
            }

            try { TickReapply(); } catch { }

            Invalidate();
        }

        private void UpdateFeatureAnim(List<Feature> list, float step)
        {
            for (int i = 0; i < list.Count; i++)
                list[i].ToggleAnim = Approach(list[i].ToggleAnim, list[i].Active ? 1f : 0f, step);
        }

        private static float Approach(float current, float target, float step)
        {
            if (current < target) return Math.Min(target, current + step);
            if (current > target) return Math.Max(target, current - step);
            return target;
        }

        // ============================================================
        //  PAINTING
        // ============================================================
        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;

            int w = Width;
            int h = Height;

            using (var bg = new LinearGradientBrush(
                new Rectangle(0, 0, w, h),
                Color.FromArgb(18, 19, 29),
                Color.FromArgb(8, 9, 14),
                135f))
            {
                g.FillRectangle(bg, 0, 0, w, h);
            }

            DrawAmbientGlow(g, w * 0.15f, h * 0.12f, w * 0.55f, Color.FromArgb(54, 255, 65, 45));
            DrawAmbientGlow(g, w * 0.88f, h * 0.84f, w * 0.52f, Color.FromArgb(44, 255, 145, 55));

            DrawDotMatrix(g, new RectangleF(0, 0, w, h));
            DrawBackgroundParticles(g, new RectangleF(0, 0, w, h));

            // 3D bevel form border
            Draw3DFormFrame(g, new RectangleF(0, 0, w, h));

            DrawHeader(g);
            DrawWindowButtons(g);

            if (_view == 0) DrawHomeTiles(g);
            else if (_view == 1) DrawAimbotMenu(g);
            else if (_view == 2) DrawChamsMenu(g);
            else if (_view == 3) DrawSniperMenu(g);
            else DrawSettings(g);

            DrawStatus(g);
            DrawBottomNav(g);

            if (_mouseInside) DrawCursorEffect(g);
        }

        private void Draw3DFormFrame(Graphics g, RectangleF r)
        {
            // Outer dark rim
            using (var p = RoundRectPath(new RectangleF(0.5f, 0.5f, r.Width - 1f, r.Height - 1f), 17.5f))
            using (var pen = new Pen(Color.FromArgb(140, 60, 64, 82), 1.5f))
                g.DrawPath(pen, p);

            // Top-left inner highlight (3D bevel)
            using (var p = RoundRectPath(new RectangleF(2.5f, 2.5f, r.Width - 5f, r.Height - 5f), 16f))
            using (var pen = new Pen(Color.FromArgb(34, 255, 255, 255), 1f))
                g.DrawPath(pen, p);

            // Bottom-right inner shadow
            using (var p = RoundRectPath(new RectangleF(3.5f, 3.5f, r.Width - 7f, r.Height - 7f), 15f))
            using (var pen = new Pen(Color.FromArgb(45, 0, 0, 0), 1.2f))
                g.DrawPath(pen, p);
        }

        private static void DrawAmbientGlow(Graphics g, float cx, float cy, float radius, Color color)
        {
            const int layers = 6;
            for (int i = layers; i >= 1; i--)
            {
                float r = radius * i / layers;
                float strength = (layers - i + 1) / (float)layers;
                int alpha = (int)(color.A * strength * 0.55f);
                if (alpha <= 1) continue;
                using (var b = new SolidBrush(Color.FromArgb(alpha, color.R, color.G, color.B)))
                    g.FillEllipse(b, cx - r, cy - r, r * 2f, r * 2f);
            }
        }

        private void DrawDotMatrix(Graphics g, RectangleF bounds)
        {
            using (var clip = RoundRectPath(bounds, 18f))
            {
                GraphicsState st = g.Save();
                g.SetClip(clip, CombineMode.Intersect);

                int spacing = 16;
                int offset = 8;

                using (var dotBrush = new SolidBrush(Color.White))
                {
                    for (int y = offset; y < bounds.Height - 4; y += spacing)
                    {
                        float yFactor = 0.40f + 0.55f * (y / bounds.Height);
                        for (int x = offset; x < bounds.Width - 4; x += spacing)
                        {
                            float wave = (float)Math.Sin((x * 0.055f + y * 0.085f) - _time * 2.1f);
                            float v = 0.5f + 0.5f * wave;
                            float vv = v * v;
                            int alpha = (int)((6 + 36 * vv) * yFactor);
                            if (alpha <= 3) continue;

                            dotBrush.Color = (_aimbotOn || _chamsOn)
                                ? Color.FromArgb(alpha, 255, 145, 100)
                                : Color.FromArgb(alpha, 150, 160, 210);

                            g.FillRectangle(dotBrush, x, y, 2, 2);
                        }
                    }
                }
                g.Restore(st);
            }
        }

        private void DrawBackgroundParticles(Graphics g, RectangleF bounds)
        {
            float sizeScale = _particleSizeIdx == 0 ? 0.85f : (_particleSizeIdx == 1 ? 1.35f : 1.9f);

            GraphicsState st = g.Save();
            using (var clip = RoundRectPath(bounds, 18f))
                g.SetClip(clip, CombineMode.Intersect);

            // Constellation lines between nearby particles
            if (_particleStyle == 1 || _particleStyle == 2)
            {
                using (var linePen = new Pen(Color.FromArgb(26, 255, 140, 95), 1f))
                {
                    for (int i = 0; i < _bgParticles.Count; i++)
                    {
                        for (int j = i + 1; j < _bgParticles.Count; j++)
                        {
                            float dx = _bgParticles[i].X - _bgParticles[j].X;
                            float dy = _bgParticles[i].Y - _bgParticles[j].Y;
                            float dist2 = dx * dx + dy * dy;
                            if (dist2 < 82f * 82f)
                            {
                                float strength = 1f - (float)Math.Sqrt(dist2) / 82f;
                                int a = (int)(strength * 34);
                                if (a > 2)
                                {
                                    linePen.Color = Color.FromArgb(a, 255, 150, 105);
                                    g.DrawLine(linePen, _bgParticles[i].X, _bgParticles[i].Y,
                                        _bgParticles[j].X, _bgParticles[j].Y);
                                }
                            }
                        }
                    }
                }
            }

            using (var b = new SolidBrush(Color.White))
            {
                for (int i = 0; i < _bgParticles.Count; i++)
                {
                    BackgroundParticle p = _bgParticles[i];
                    float pulse = 0.6f + 0.4f * (float)Math.Sin(p.Phase * 2f);
                    int alpha = (int)(p.Alpha * pulse * 185);
                    if (alpha < 10) continue;

                    float sz = p.Size * sizeScale;
                    if (_particleStyle == 3) sz *= 1.45f;

                    Color c = (_aimbotOn || _chamsOn)
                        ? Color.FromArgb(alpha, 255, 125, 75)
                        : Color.FromArgb(alpha, 155, 175, 245);

                    if (_particleStyle == 3)
                    {
                        using (var glow = new SolidBrush(Color.FromArgb(alpha / 4, c)))
                            g.FillEllipse(glow, p.X - sz * 2f, p.Y - sz * 2f, sz * 4f, sz * 4f);
                    }

                    b.Color = c;
                    g.FillEllipse(b, p.X - sz / 2f, p.Y - sz / 2f, sz, sz);
                }
            }

            g.Restore(st);
        }

        private void DrawHeader(Graphics g)
        {
            string p1 = "RDX ";
            string p2 = "AIMBOT";
            SizeF s1 = g.MeasureString(p1, _fontTitle);
            SizeF s2 = g.MeasureString(p2, _fontTitle);

            float total = s1.Width + s2.Width - 4f;
            float x = (Width - total) / 2f;
            float y = 14f;
            float x2 = x + s1.Width - 4f;

            // 3D shadow/extrusion for RDX
            using (var sh = new SolidBrush(Color.FromArgb(120, 0, 0, 0)))
            {
                g.DrawString(p1, _fontTitle, sh, x + 2f, y + 2f);
                g.DrawString(p1, _fontTitle, sh, x + 1f, y + 1f);
            }
            using (var white = new SolidBrush(Color.FromArgb(248, 250, 255)))
                g.DrawString(p1, _fontTitle, white, x, y);

            // 3D shadow/extrusion for AIMBOT
            RectangleF r2 = new RectangleF(x2, y, s2.Width + 4f, s2.Height + 2f);
            using (var shRed = new SolidBrush(Color.FromArgb(135, 90, 10, 10)))
            {
                g.DrawString(p2, _fontTitle, shRed, x2 + 2f, y + 2f);
                g.DrawString(p2, _fontTitle, shRed, x2 + 1f, y + 1f);
            }

            float pulse = 0.5f + 0.5f * (float)Math.Sin(_time * 3.2);
            using (var glow = new SolidBrush(Color.FromArgb((int)(34 + 30 * pulse), 255, 60, 45)))
            {
                g.DrawString(p2, _fontTitle, glow, x2 - 1.2f, y);
                g.DrawString(p2, _fontTitle, glow, x2 + 1.2f, y);
            }

            using (var grad = new LinearGradientBrush(r2,
                Color.FromArgb(255, 104, 66),
                Color.FromArgb(225, 24, 20),
                90f))
            {
                g.DrawString(p2, _fontTitle, grad, x2, y);
            }

            // Shine sweep
            float sweepW = 58f;
            float sweepX = x - sweepW + (float)((_time * 110.0) % (total + sweepW * 2f));
            RectangleF band = new RectangleF(sweepX, y - 2f, sweepW, s2.Height + 4f);

            GraphicsState st = g.Save();
            g.SetClip(band, CombineMode.Intersect);
            using (var shine = new SolidBrush(Color.FromArgb(110, 255, 255, 255)))
            {
                g.DrawString(p1, _fontTitle, shine, x, y);
                g.DrawString(p2, _fontTitle, shine, x2, y);
            }
            g.Restore(st);

            // 3D underline
            float uw = 72f;
            float ux = (Width - uw) / 2f;
            float uy = y + s2.Height + 3f;

            using (var glow = new SolidBrush(Color.FromArgb((int)(22 + 14 * pulse), 255, 80, 50)))
                g.FillRectangle(glow, ux - 18f, uy - 2f, uw + 36f, 6f);

            using (var shLine = new SolidBrush(Color.FromArgb(120, 0, 0, 0)))
                g.FillRectangle(shLine, ux, uy + 1.5f, uw, 2.2f);

            using (var line = new LinearGradientBrush(new RectangleF(ux, uy, uw, 2.2f),
                Color.FromArgb(255, 100, 62),
                Color.FromArgb(225, 24, 20),
                0f))
            {
                g.FillRectangle(line, ux, uy, uw, 2.2f);
            }
        }

        private void DrawWindowButtons(Graphics g)
        {
            // Minimize button
            bool hoverMin = _rectMin.Contains(_mousePos);
            if (hoverMin)
            {
                using (var p = RoundRectPath(_rectMin, 10f))
                using (var b = new SolidBrush(Color.FromArgb(28, 255, 255, 255)))
                    g.FillPath(b, p);
            }
            float minCx = _rectMin.X + _rectMin.Width / 2f;
            float minCy = _rectMin.Y + _rectMin.Height / 2f;
            using (var pen = new Pen(Color.FromArgb(hoverMin ? 240 : 160, 200, 205, 225), 1.7f))
                g.DrawLine(pen, minCx - 5f, minCy, minCx + 5f, minCy);

            // Close button
            bool hoverClose = _rectClose.Contains(_mousePos);
            if (hoverClose)
            {
                using (var p = RoundRectPath(_rectClose, 10f))
                using (var b = new SolidBrush(Color.FromArgb(28, 255, 255, 255)))
                    g.FillPath(b, p);
            }
            float cx = _rectClose.X + _rectClose.Width / 2f;
            float cy = _rectClose.Y + _rectClose.Height / 2f;
            float d = 5f;
            using (var pen = new Pen(Color.FromArgb(hoverClose ? 240 : 155, 255, 95, 85), 1.7f))
            {
                g.DrawLine(pen, cx - d, cy - d, cx + d, cy + d);
                g.DrawLine(pen, cx + d, cy - d, cx - d, cy + d);
            }
        }

        private void DrawBackButton(Graphics g)
        {
            bool hover = _rectBack.Contains(_mousePos);
            if (hover)
            {
                using (var p = RoundRectPath(_rectBack, 8f))
                using (var b = new SolidBrush(Color.FromArgb(28, 255, 255, 255)))
                    g.FillPath(b, p);
            }
            float cx = _rectBack.X + _rectBack.Width / 2f;
            float cy = _rectBack.Y + _rectBack.Height / 2f;
            using (var pen = new Pen(Color.FromArgb(hover ? 240 : 165, ColText), 1.6f))
            {
                g.DrawLines(pen, new[]
                {
                    new PointF(cx + 3f, cy - 4.5f),
                    new PointF(cx - 3f, cy),
                    new PointF(cx + 3f, cy + 4.5f)
                });
            }
        }

        // ============================================================
        //  HOME TILES (3D ICONS ONLY, CLEAN)
        // ============================================================
        private void DrawHomeTiles(Graphics g)
        {
            float aimAnim = _aimToggleAnim;
            float chamsAnim = _chamsToggleAnim;
            float sniperAnim = 0f;
            for (int i = 0; i < _sniperFeatures.Count; i++)
                if (_sniperFeatures[i].Active) { sniperAnim = 1f; break; }

            DrawIconTile(g, _tileAimbot, 0, aimAnim, ColAccent, _tileAimbot.Contains(_mousePos), _aimbotBusy);
            DrawIconTile(g, _tileChams, 1, chamsAnim, ColChams, _tileChams.Contains(_mousePos), _chamsBusy);
            DrawIconTile(g, _tileSniper, 2, sniperAnim, Color.FromArgb(255, 150, 60), _tileSniper.Contains(_mousePos), false);
        }

        private void DrawIconTile(Graphics g, RectangleF rect, int icon, float activeAnim,
            Color accent, bool hover, bool busy)
        {
            float scale = hover ? 1.02f : 1f;
            RectangleF r = rect;
            if (hover)
            {
                float dw = rect.Width * 0.02f;
                float dh = rect.Height * 0.02f;
                r = new RectangleF(rect.X - dw, rect.Y - dh, rect.Width + dw * 2, rect.Height + dh * 2);
            }

            // Drop shadow for 3D
            using (var sp = RoundRectPath(new RectangleF(r.X + 2f, r.Y + 3f, r.Width, r.Height), 14f))
            using (var sb = new SolidBrush(Color.FromArgb(70, 0, 0, 0)))
                g.FillPath(sb, sp);

            using (var path = RoundRectPath(r, 14f))
            using (var fill = new LinearGradientBrush(r,
                Color.FromArgb(195, 27, 29, 42),
                Color.FromArgb(195, 12, 13, 21),
                90f))
            {
                g.FillPath(fill, path);
            }

            // 3D bevel highlight top
            using (var hp = RoundRectPath(new RectangleF(r.X + 1f, r.Y + 1f, r.Width - 2f, r.Height * 0.45f), 12f))
            using (var hb = new LinearGradientBrush(
                new RectangleF(r.X + 1f, r.Y + 1f, r.Width - 2f, r.Height * 0.45f),
                Color.FromArgb(34, 255, 255, 255),
                Color.FromArgb(0, 255, 255, 255), 90f))
            {
                g.FillPath(hb, hp);
            }

            // Wave inside tile when active
            if (activeAnim > 0.01f)
            {
                DrawCardWaves(g, r, activeAnim, accent, icon * 1.4f);
                float pulse = 0.5f + 0.5f * (float)Math.Sin(_time * 4f);
                using (var bp = RoundRectPath(r, 14f))
                using (var pen = new Pen(Color.FromArgb((int)(80 + 90 * pulse), accent), 1.4f))
                    g.DrawPath(pen, bp);
            }
            else
            {
                using (var bp = RoundRectPath(r, 14f))
                using (var pen = new Pen(Color.FromArgb(hover ? 75 : 32, accent), 1f))
                    g.DrawPath(pen, bp);
            }

            // Draw 3D icon
            float cx = r.X + r.Width / 2f;
            float cy = r.Y + r.Height / 2f;
            if (busy)
            {
                float pulse = 0.5f + 0.5f * (float)Math.Sin(_time * 6f);
                using (var pb = new SolidBrush(Color.FromArgb((int)(150 + 80 * pulse), accent)))
                    g.DrawString("...", _fontModule, pb, cx - 10f, cy - 10f);
            }
            else
            {
                Draw3DIcon(g, icon, cx, cy, activeAnim > 0.4f || hover ? accent : Color.FromArgb(165, 175, 198), activeAnim);
            }
        }

        private void Draw3DIcon(Graphics g, int icon, float cx, float cy, Color color, float active)
        {
            // Icon drop shadow
            using (var shadow = new SolidBrush(Color.FromArgb(95, 0, 0, 0)))
            {
                DrawIconShape(g, icon, cx + 2f, cy + 2.5f, shadow);
            }

            // Glow behind icon
            if (active > 0.2f)
            {
                using (var glow = new SolidBrush(Color.FromArgb((int)(45 * active), color)))
                    g.FillEllipse(glow, cx - 24f, cy - 24f, 48f, 48f);
            }

            using (var b = new SolidBrush(color))
            {
                DrawIconShape(g, icon, cx, cy, b);
            }

            // Highlight core
            using (var hi = new SolidBrush(Color.FromArgb(100, 255, 255, 255)))
            {
                DrawIconHighlight(g, icon, cx - 1f, cy - 1f);
            }
        }

        private void DrawIconShape(Graphics g, int icon, float cx, float cy, Brush b)
        {
            if (icon == 0)
            {
                // Aimbot crosshair + 3D diamond
                using (var pen = new Pen(b, 2.2f))
                {
                    g.DrawEllipse(pen, cx - 13f, cy - 13f, 26f, 26f);
                    g.DrawLine(pen, cx - 19f, cy, cx - 7f, cy);
                    g.DrawLine(pen, cx + 7f, cy, cx + 19f, cy);
                    g.DrawLine(pen, cx, cy - 19f, cx, cy - 7f);
                    g.DrawLine(pen, cx, cy + 7f, cx, cy + 19f);
                }
                g.FillEllipse(b, cx - 3.5f, cy - 3.5f, 7f, 7f);
            }
            else if (icon == 1)
            {
                // Chams 3D cube/hex
                PointF[] hex =
                {
                    new PointF(cx, cy - 15f),
                    new PointF(cx + 13f, cy - 7.5f),
                    new PointF(cx + 13f, cy + 7.5f),
                    new PointF(cx, cy + 15f),
                    new PointF(cx - 13f, cy + 7.5f),
                    new PointF(cx - 13f, cy - 7.5f)
                };
                using (var pen = new Pen(b, 2.2f))
                    g.DrawPolygon(pen, hex);
                using (var pen = new Pen(b, 1.6f))
                {
                    g.DrawLine(pen, cx, cy - 15f, cx, cy);
                    g.DrawLine(pen, cx, cy, cx + 13f, cy + 7.5f);
                    g.DrawLine(pen, cx, cy, cx - 13f, cy + 7.5f);
                }
            }
            else
            {
                // Sniper scope / target
                using (var pen = new Pen(b, 2.2f))
                {
                    g.DrawEllipse(pen, cx - 14f, cy - 14f, 28f, 28f);
                    g.DrawEllipse(pen, cx - 6f, cy - 6f, 12f, 12f);
                    g.DrawLine(pen, cx - 20f, cy, cx - 10f, cy);
                    g.DrawLine(pen, cx + 10f, cy, cx + 20f, cy);
                    g.DrawLine(pen, cx, cy - 20f, cx, cy - 10f);
                    g.DrawLine(pen, cx, cy + 10f, cx, cy + 20f);
                }
            }
        }

        private void DrawIconHighlight(Graphics g, int icon, float cx, float cy)
        {
            if (icon == 0)
                g.FillEllipse(Brushes.White, cx - 1.5f, cy - 1.5f, 3f, 3f);
            else if (icon == 1)
                g.FillEllipse(Brushes.White, cx - 8f, cy - 10f, 2.5f, 2.5f);
            else
                g.FillEllipse(Brushes.White, cx - 2f, cy - 10f, 2.5f, 2.5f);
        }

        // ============================================================
        //  SUBMENU: AIMBOT
        // ============================================================
        private void DrawAimbotMenu(Graphics g)
        {
            DrawBackButton(g);
            DrawSubmenuTitle(g, "AIMBOT");

            DrawModuleRow(g, _rectAimbotDllCard, "AIMBOT DLL",
                _aimbotBusy ? "INJECTING..." : (_aimbotInjected ? (_aimbotOn ? "ACTIVE" : "STANDBY") : ""),
                _aimToggleAnim, _aimbotBusy, ColAccent, _rectAimbotDllCard.Contains(_mousePos), 0f);

            if (_aimbotFeatures.Count > 0)
                DrawFeatureRow(g, _aimbotFeatures[0], ColAccent, 0.7f);
        }

        // ============================================================
        //  SUBMENU: CHAMS
        // ============================================================
        private void DrawChamsMenu(Graphics g)
        {
            DrawBackButton(g);
            DrawSubmenuTitle(g, "CHAMS MENU");

            DrawModuleRow(g, _rectChamsDllCard, "CHAMS MENU",
                _chamsBusy ? "INJECTING..." : (_chamsInjected ? (_chamsOn ? "ACTIVE" : "STANDBY") : ""),
                _chamsToggleAnim, _chamsBusy, ColChams, _rectChamsDllCard.Contains(_mousePos), 2.2f);
        }

        // ============================================================
        //  SUBMENU: SNIPER
        // ============================================================
        private void DrawSniperMenu(Graphics g)
        {
            DrawBackButton(g);
            DrawSubmenuTitle(g, "SNIPER");

            GraphicsState st = g.Save();
            g.SetClip(_sniperListRect, CombineMode.Intersect);

            for (int i = 0; i < _sniperFeatures.Count; i++)
                DrawFeatureRow(g, _sniperFeatures[i], Color.FromArgb(255, 150, 60), i * 0.6f);

            g.Restore(st);

            if (_maxSniperScroll > 0f)
                DrawScrollbar(g, _sniperListRect, _sniperScroll, _maxSniperScroll);
        }

        private void DrawSubmenuTitle(Graphics g, string title)
        {
            SizeF sz = g.MeasureString(title, _fontModule);
            float x = (Width - sz.Width) / 2f;
            float y = 57f;
            using (var sh = new SolidBrush(Color.FromArgb(110, 0, 0, 0)))
                g.DrawString(title, _fontModule, sh, x + 1.5f, y + 1.5f);
            using (var b = new SolidBrush(ColText))
                g.DrawString(title, _fontModule, b, x, y);
        }

        // ============================================================
        //  ROW WIDGETS
        // ============================================================
        private void DrawModuleRow(Graphics g, RectangleF rect, string title, string subtitle,
            float anim, bool busy, Color accent, bool hover, float seed)
        {
            using (var path = RoundRectPath(rect, 13f))
            using (var fill = new LinearGradientBrush(rect,
                Color.FromArgb(190, 24, 26, 38),
                Color.FromArgb(190, 12, 13, 20), 90f))
                g.FillPath(fill, path);

            DrawCardWaves(g, rect, anim, accent, seed);

            float barStrength = Math.Max(anim, hover ? 0.45f : 0f);
            if (barStrength > 0.02f)
            {
                RectangleF bar = new RectangleF(rect.X + 9f, rect.Y + 9f, 3f, rect.Height - 18f);
                using (var bp = RoundRectPath(bar, 1.5f))
                using (var bb = new SolidBrush(Color.FromArgb((int)(45 + 170 * barStrength), accent)))
                    g.FillPath(bb, bp);
            }

            int borderAlpha = (int)(26 + 80 * anim + (hover ? 30 : 0));
            if (borderAlpha > 220) borderAlpha = 220;
            using (var bp = RoundRectPath(rect, 13f))
            using (var pen = new Pen(Color.FromArgb(borderAlpha, accent), 1f))
                g.DrawPath(pen, bp);

            using (var tb = new SolidBrush(ColText))
                g.DrawString(title, _fontModule, tb, rect.X + 20f, rect.Y + 11f);

            if (!string.IsNullOrEmpty(subtitle))
            {
                Color subCol;
                if (busy)
                {
                    float pulse = 0.5f + 0.5f * (float)Math.Sin(_time * 6.0);
                    subCol = Color.FromArgb((int)(150 + 80 * pulse), accent);
                }
                else if (anim > 0.5f) subCol = Color.FromArgb(225, accent);
                else subCol = Color.FromArgb(195, ColMuted);

                using (var sb = new SolidBrush(subCol))
                    g.DrawString(subtitle, _fontSub, sb, rect.X + 20f, rect.Y + 30f);
            }

            RectangleF sw = new RectangleF(rect.Right - 56f, rect.Y + (rect.Height - 20f) / 2f, 42f, 20f);
            DrawToggleSwitch(g, sw, anim, accent, hover);
        }

        private void DrawFeatureRow(Graphics g, Feature f, Color accent, float seed)
        {
            RectangleF rect = f.Rect;
            bool hover = rect.Contains(_mousePos);
            float anim = f.ToggleAnim;

            using (var path = RoundRectPath(rect, 10f))
            using (var fill = new SolidBrush(Color.FromArgb(hover ? 155 : 130, 18, 20, 30)))
                g.FillPath(fill, path);

            if (anim > 0.01f)
            {
                DrawCardWaves(g, rect, anim * 0.75f, accent, seed);
            }

            int borderAlpha = (int)(24 + 65 * anim + (hover ? 35 : 0));
            if (borderAlpha > 200) borderAlpha = 200;
            using (var path = RoundRectPath(rect, 10f))
            using (var pen = new Pen(Color.FromArgb(borderAlpha, accent), 1f))
                g.DrawPath(pen, path);

            using (var lb = new SolidBrush(Color.FromArgb(235, ColText)))
            {
                SizeF ls = g.MeasureString(f.Title, _fontSetting);
                g.DrawString(f.Title, _fontSetting, lb,
                    rect.X + 12f, rect.Y + (rect.Height - ls.Height) / 2f + 0.5f);
            }

            bool busy = (f.StatusText == "SCANNING...");
            bool err = (f.StatusText == "NOT FOUND" || f.StatusText == "NOT ATTACHED");
            bool wait = (f.StatusText == "WAITING...");

            RectangleF sw = new RectangleF(rect.Right - 48f, rect.Y + (rect.Height - 18f) / 2f, 38f, 18f);
            DrawToggleSwitch(g, sw, anim, err ? ColDanger : (wait || busy ? ColWarn : accent), hover);

            if (busy || wait || err)
            {
                float pulse = 0.5f + 0.5f * (float)Math.Sin(_time * 5f);
                Color sc = err ? Color.FromArgb(200, ColDanger)
                    : Color.FromArgb((int)(150 + 80 * pulse), ColWarn);
                using (var sb = new SolidBrush(sc))
                {
                    string txt = err ? "!" : "...";
                    g.DrawString(txt, _fontChip, sb, sw.X - 16f, rect.Y + rect.Height / 2f - 7f);
                }
            }
        }

        private void DrawCardWaves(Graphics g, RectangleF rect, float anim, Color accent, float seed)
        {
            if (anim <= 0.01f) return;

            GraphicsState st = g.Save();
            using (var clip = RoundRectPath(rect, 12f))
            {
                g.SetClip(clip, CombineMode.Intersect);

                float baseY = rect.Y + rect.Height * 0.68f;
                float amp = rect.Height * 0.20f;
                int points = 48;
                PointF[][] waves = new PointF[3][];

                for (int w = 0; w < 3; w++)
                {
                    waves[w] = new PointF[points];
                    for (int i = 0; i < points; i++)
                    {
                        float t = i / (float)(points - 1);
                        float px = rect.X + t * rect.Width;
                        double ph = _time * (1.7 + w * 0.5) + w * 1.9 + seed;

                        float y = baseY
                            + (float)Math.Sin(t * Math.PI * 2.6 + ph) * amp * (w == 0 ? 1f : 0.8f)
                            + (float)Math.Cos(t * Math.PI * 4.0 - ph * 0.7) * amp * 0.25f;

                        y = Math.Max(rect.Y + rect.Height * 0.40f, Math.Min(rect.Bottom - 3f, y));
                        waves[w][i] = new PointF(px, y);
                    }
                }

                int a = (int)(anim * 255f);
                DrawGlowPolyline(g, waves[2], Color.FromArgb((int)(a * 0.55f), 105, 110, 135), 8f, 3f);
                DrawGlowPolyline(g, waves[1], Color.FromArgb((int)(a * 0.85f), 255, 70, 65), 9f, 3.6f);
                DrawGlowPolyline(g, waves[0], Color.FromArgb(a, 255, 140, 45), 10f, 4f);

                using (var corePen = new Pen(Color.FromArgb((int)(a * 0.9f), 255, 240, 190), 1.6f))
                {
                    corePen.LineJoin = LineJoin.Round;
                    g.DrawLines(corePen, waves[0]);
                }
            }
            g.Restore(st);
        }

        private void DrawGlowPolyline(Graphics g, PointF[] pts, Color color, float glowWidth, float coreWidth)
        {
            if (pts == null || pts.Length < 2) return;

            for (int pass = 0; pass < 3; pass++)
            {
                int alpha = pass == 0 ? 26 : (pass == 1 ? 52 : 88);
                float width = glowWidth + (2 - pass) * 5f;
                using (var pen = new Pen(Color.FromArgb(alpha, color), width))
                {
                    pen.LineJoin = LineJoin.Round;
                    pen.StartCap = LineCap.Round;
                    pen.EndCap = LineCap.Round;
                    g.DrawLines(pen, pts);
                }
            }

            using (var pen = new Pen(color, coreWidth))
            {
                pen.LineJoin = LineJoin.Round;
                pen.StartCap = LineCap.Round;
                pen.EndCap = LineCap.Round;
                g.DrawLines(pen, pts);
            }
        }

        private void DrawToggleSwitch(Graphics g, RectangleF rect, float anim, Color accent, bool hover)
        {
            using (var path = RoundRectPath(rect, rect.Height / 2f))
            {
                using (var bg = new LinearGradientBrush(rect,
                    Color.FromArgb(54, 58, 76),
                    Color.FromArgb(26, 28, 40), 90f))
                    g.FillPath(bg, path);

                if (anim > 0.01f)
                {
                    Color c1 = Color.FromArgb((int)(235 * anim), accent.R, accent.G, accent.B);
                    Color c2 = Color.FromArgb((int)(165 * anim), accent.R, accent.G, accent.B);
                    using (var onBrush = new LinearGradientBrush(rect, c1, c2, 0f))
                        g.FillPath(onBrush, path);
                }

                int borderAlpha = (int)(40 + 100 * anim + (hover ? 28 : 0));
                if (borderAlpha > 220) borderAlpha = 220;
                using (var pen = new Pen(Color.FromArgb(borderAlpha, accent), 1f))
                    g.DrawPath(pen, path);
            }

            float knobSize = rect.Height - 6f;
            float kx = rect.X + 3f + anim * (rect.Width - knobSize - 6f);
            float ky = rect.Y + 3f;

            using (var shadow = new SolidBrush(Color.FromArgb(65, 0, 0, 0)))
                g.FillEllipse(shadow, kx, ky + 1f, knobSize, knobSize);

            using (var knob = new SolidBrush(Color.FromArgb(250, 250, 252)))
                g.FillEllipse(knob, kx, ky, knobSize, knobSize);

            if (anim > 0.05f)
            {
                using (var dot = new SolidBrush(Color.FromArgb((int)(110 * anim), accent)))
                {
                    g.FillEllipse(dot,
                        kx + knobSize * 0.32f,
                        ky + knobSize * 0.32f,
                        knobSize * 0.36f,
                        knobSize * 0.36f);
                }
            }
        }

        // ============================================================
        //  SETTINGS VIEW
        // ============================================================
        private void DrawSettings(Graphics g)
        {
            GraphicsState st = g.Save();
            g.SetClip(_settingsRect, CombineMode.Intersect);

            for (int i = 0; i < _settingsEntries.Count; i++)
            {
                SettingEntry e = _settingsEntries[i];

                if (e.Kind == SettingKind.Header)
                {
                    using (var hb = new SolidBrush(Color.FromArgb(180, ColMuted)))
                        g.DrawString(e.Label, _fontHeaderSmall, hb, e.Rect.X + 4f, e.Rect.Y + 2f);

                    using (var linePen = new Pen(Color.FromArgb(28, 255, 255, 255), 1f))
                        g.DrawLine(linePen, e.Rect.X + 4f, e.Rect.Bottom - 2f,
                            e.Rect.Right - 4f, e.Rect.Bottom - 2f);
                    continue;
                }

                bool hover = e.Rect.Contains(_mousePos);
                string label = e.Label;
                string value = "";
                bool active = false;
                bool capturing = false;
                Color accent = ColAccent;

                switch (e.Kind)
                {
                    case SettingKind.AimHotkey:
                        value = _aimHotkeyName;
                        capturing = _capturing == 1;
                        active = true;
                        break;
                    case SettingKind.HideHotkey:
                        value = _hideHotkeyName;
                        capturing = _capturing == 2;
                        active = true;
                        break;
                    case SettingKind.Sound:
                        value = _soundEnabled ? "ON" : "OFF";
                        active = _soundEnabled;
                        accent = Color.FromArgb(120, 220, 170);
                        break;
                    case SettingKind.CaptureHide:
                        value = _captureHide ? "ON" : "OFF";
                        active = _captureHide;
                        break;
                    case SettingKind.ParticleStyle:
                        value = ParticleStyleName(_particleStyle);
                        active = true;
                        accent = Color.FromArgb(255, 145, 70);
                        break;
                    case SettingKind.ParticleSize:
                        value = ParticleSizeName(_particleSizeIdx);
                        active = true;
                        accent = Color.FromArgb(255, 145, 70);
                        break;
                    case SettingKind.CursorStyle:
                        value = CursorStyleName(_cursorStyle);
                        active = _cursorStyle > 0;
                        accent = Color.FromArgb(120, 190, 255);
                        break;
                }

                DrawSettingRow(g, e.Rect, label, value, active, hover, capturing, accent);
            }

            g.Restore(st);

            if (_maxSettingsScroll > 0f)
                DrawScrollbar(g, _settingsRect, _settingsScroll, _maxSettingsScroll);
        }

        private void DrawScrollbar(Graphics g, RectangleF rect, float scroll, float maxScroll)
        {
            if (maxScroll <= 0f) return;
            float trackH = rect.Height - 6f;
            float thumbH = Math.Max(24f, trackH * (rect.Height / (rect.Height + maxScroll)));
            float thumbY = rect.Y + 3f + (trackH - thumbH) * (scroll / maxScroll);

            using (var track = new SolidBrush(Color.FromArgb(20, 255, 255, 255)))
                g.FillRectangle(track, rect.Right - 4f, rect.Y + 3f, 3f, trackH);

            using (var thumb = new SolidBrush(Color.FromArgb(95, 255, 255, 255)))
            using (var tp = RoundRectPath(new RectangleF(rect.Right - 4f, thumbY, 3f, thumbH), 1.5f))
                g.FillPath(thumb, tp);
        }

        private void DrawSettingRow(Graphics g, RectangleF rect, string label, string value,
            bool active, bool hover, bool capturing, Color accent)
        {
            using (var path = RoundRectPath(rect, 8f))
            {
                using (var fill = new SolidBrush(Color.FromArgb(hover ? 155 : 125, 18, 20, 29)))
                    g.FillPath(fill, path);

                using (var pen = new Pen(Color.FromArgb(hover ? 55 : 25, 255, 255, 255), 1f))
                    g.DrawPath(pen, path);
            }

            using (var labelBrush = new SolidBrush(Color.FromArgb(220, ColText)))
            {
                SizeF ls = g.MeasureString(label, _fontSetting);
                g.DrawString(label, _fontSetting, labelBrush,
                    rect.X + 12f, rect.Y + (rect.Height - ls.Height) / 2f + 0.5f);
            }

            string val = capturing ? "PRESS..." : value;
            SizeF vs = g.MeasureString(val, _fontChip);
            float chipW = Math.Max(48f, vs.Width + 16f);
            RectangleF chip = new RectangleF(rect.Right - chipW - 6f, rect.Y + 4f, chipW, rect.Height - 8f);

            Color baseAccent = (active || capturing) ? accent : ColMuted;
            int chipFillAlpha = capturing
                ? (int)(35 + 25 * (0.5 + 0.5 * Math.Sin(_time * 7.0)))
                : (active ? 42 : 22);
            int chipBorderAlpha = capturing ? 180 : (active ? 120 : 40);

            using (var path = RoundRectPath(chip, 7f))
            using (var fill = new SolidBrush(Color.FromArgb(chipFillAlpha, baseAccent)))
                g.FillPath(fill, path);

            using (var path = RoundRectPath(chip, 7f))
            using (var pen = new Pen(Color.FromArgb(chipBorderAlpha, baseAccent), 1f))
                g.DrawPath(pen, path);

            using (var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
            using (var tb = new SolidBrush(capturing ? Color.FromArgb(255, 255, 235, 220) : (active ? ColText : ColMuted)))
                g.DrawString(val, _fontChip, tb, chip, sf);
        }

        // ============================================================
        //  STATUS & NAV
        // ============================================================
        private void DrawStatus(Graphics g)
        {
            string prefix = "Status :  ";
            SizeF pSize = g.MeasureString(prefix, _fontChip);

            using (var pb = new SolidBrush(Color.FromArgb(185, ColMuted)))
            {
                g.DrawString(prefix, _fontChip, pb,
                    _rectStatus.X, _rectStatus.Y + (_rectStatus.Height - pSize.Height) / 2f + 0.5f);
            }

            RectangleF valRect = new RectangleF(
                _rectStatus.X + pSize.Width,
                _rectStatus.Y,
                Math.Max(10f, _rectStatus.Width - pSize.Width),
                _rectStatus.Height);

            Color valColor;
            if (_statusError) valColor = ColDanger;
            else if (_aimbotOn || _chamsOn || AnyFeatureActive()) valColor = Color.FromArgb(140, 235, 180);
            else valColor = Color.FromArgb(225, 228, 238);

            using (var b = new SolidBrush(valColor))
            using (var sf = new StringFormat
            {
                Trimming = StringTrimming.EllipsisCharacter,
                FormatFlags = StringFormatFlags.NoWrap,
                LineAlignment = StringAlignment.Center
            })
            {
                g.DrawString(_statusText, _fontStatus, b, valRect, sf);
            }
        }

        private void DrawBottomNav(Graphics g)
        {
            using (var path = RoundRectPath(_rectNavBar, 10f))
            using (var fill = new SolidBrush(Color.FromArgb(195, 9, 10, 15)))
            using (var pen = new Pen(Color.FromArgb(40, 255, 255, 255), 1f))
            {
                g.FillPath(fill, path);
                g.DrawPath(pen, path);
            }

            bool homeActive = _view != 4;
            bool setActive = _view == 4;

            DrawNavTab(g, _rectHomeTab, "HOME", 0, homeActive, _rectHomeTab.Contains(_mousePos));
            DrawNavTab(g, _rectSettingsTab, "SETTINGS", 1, setActive, _rectSettingsTab.Contains(_mousePos));
        }

        private void DrawNavTab(Graphics g, RectangleF rect, string text, int icon, bool active, bool hover)
        {
            if (active)
            {
                using (var sp = RoundRectPath(new RectangleF(rect.X, rect.Y + 2f, rect.Width, rect.Height), 8f))
                using (var sb = new SolidBrush(Color.FromArgb(60, 0, 0, 0)))
                    g.FillPath(sb, sp);

                using (var path = RoundRectPath(rect, 8f))
                using (var fill = new SolidBrush(Color.FromArgb(70, ColAccent)))
                    g.FillPath(fill, path);

                using (var path = RoundRectPath(rect, 8f))
                using (var pen = new Pen(Color.FromArgb(135, ColAccent), 1f))
                    g.DrawPath(pen, path);
            }
            else if (hover)
            {
                using (var path = RoundRectPath(rect, 8f))
                using (var fill = new SolidBrush(Color.FromArgb(26, 255, 255, 255)))
                    g.FillPath(fill, path);
            }

            Color fg = active ? ColText : ColMuted;

            // Small vector icon
            float ix = rect.X + 18f;
            float iy = rect.Y + rect.Height / 2f;
            using (var pen = new Pen(fg, 1.5f))
            {
                if (icon == 0)
                {
                    g.DrawLines(pen, new[]
                    {
                        new PointF(ix - 5f, iy + 1f),
                        new PointF(ix, iy - 5f),
                        new PointF(ix + 5f, iy + 1f)
                    });
                    g.DrawRectangle(pen, ix - 4f, iy + 1f, 8f, 5f);
                }
                else
                {
                    g.DrawEllipse(pen, ix - 4.5f, iy - 4.5f, 9f, 9f);
                    g.FillEllipse(new SolidBrush(fg), ix - 1.5f, iy - 1.5f, 3f, 3f);
                }
            }

            using (var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
            using (var b = new SolidBrush(fg))
            {
                g.DrawString(text, _fontNav, b,
                    new RectangleF(rect.X + 16f, rect.Y, rect.Width - 16f, rect.Height), sf);
            }
        }

        // ============================================================
        //  CURSOR (4 MODES)
        // ============================================================
        private void DrawCursorEffect(Graphics g)
        {
            if (_cursorStyle == 0 || _smoothMouse.X < -500) return;

            float cx = _smoothMouse.X;
            float cy = _smoothMouse.Y;
            float pulse = 0.5f + 0.5f * (float)Math.Sin(_time * 5.0);
            float baseR = 19f + 4f * pulse;

            for (int i = 4; i >= 1; i--)
            {
                float r = baseR * (i / 3.5f);
                int a = i == 1 ? 46 : (i == 2 ? 26 : (i == 3 ? 15 : 8));
                using (var b = new SolidBrush(Color.FromArgb(a, 255, 120, 70)))
                    g.FillEllipse(b, cx - r, cy - r, r * 2f, r * 2f);
            }

            if (_cursorStyle == 2)
            {
                float ringR = 18f + 2.5f * pulse;
                using (var pen = new Pen(Color.FromArgb(195, 255, 135, 80), 1.6f))
                    g.DrawEllipse(pen, cx - ringR, cy - ringR, ringR * 2f, ringR * 2f);

                double ang = _time * 2.8;
                float ox = cx + (float)Math.Cos(ang) * ringR;
                float oy = cy + (float)Math.Sin(ang) * ringR;
                using (var ob = new SolidBrush(Color.FromArgb(235, 255, 215, 160)))
                    g.FillEllipse(ob, ox - 2.2f, oy - 2.2f, 4.4f, 4.4f);
            }
            else if (_cursorStyle == 3)
            {
                using (var pen = new Pen(Color.FromArgb(190, 255, 140, 85), 1.5f))
                {
                    g.DrawLine(pen, cx - 13f, cy, cx - 5f, cy);
                    g.DrawLine(pen, cx + 5f, cy, cx + 13f, cy);
                    g.DrawLine(pen, cx, cy - 13f, cx, cy - 5f);
                    g.DrawLine(pen, cx, cy + 5f, cx, cy + 13f);
                }
            }

            using (var core = new SolidBrush(Color.FromArgb(200, 255, 190, 135)))
                g.FillEllipse(core, cx - 2.6f, cy - 2.6f, 5.2f, 5.2f);

            using (var sb = new SolidBrush(Color.White))
            {
                for (int i = 0; i < _cursorSparks.Count; i++)
                {
                    CursorSpark s = _cursorSparks[i];
                    float ratio = Math.Max(0f, s.Life / s.MaxLife);
                    int a = (int)(ratio * 195);
                    if (a <= 2) continue;

                    float sz = s.Size * ratio;
                    sb.Color = Color.FromArgb(a, 255, 135, 80);
                    g.FillEllipse(sb, s.X - sz / 2f, s.Y - sz / 2f, sz, sz);
                }
            }
        }

        // ============================================================
        //  GEOMETRY
        // ============================================================
        private static GraphicsPath RoundRectPath(RectangleF rect, float radius)
        {
            var path = new GraphicsPath();
            float d = radius * 2f;
            if (d > rect.Width) d = rect.Width;
            if (d > rect.Height) d = rect.Height;
            if (d <= 0) return path;

            path.AddArc(rect.X, rect.Y, d, d, 180, 90);
            path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90);
            path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90);
            path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }
    }
}