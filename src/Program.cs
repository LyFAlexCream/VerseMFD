using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Net.Http;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Drawing.Imaging;
using QRCoder;

namespace VerseMfdBridge
{
    // ------------------------------------------------------------------ 主题 / 绘制工具
    // 主题色板：DARK（默认）/ LIGHT 浅色；Th.Apply(dark) 整体切换，控件读取时实时生效
    static class Th
    {
        public static Color Hex(string h) => ColorTranslator.FromHtml(h);
        public static Color A(Color c, int a) => Color.FromArgb(a, c);
        public static bool IsDark = true;

        public static Color Bg0, Bg1, Card, CardBorder, Inset, Input, InputBorder, InputBorderHover,
            Accent, Accent2, AccentDeep, Text, Dim, Faint, Green, Amber, Red,
            GhostBg, GhostHoverBg, GhostDownBg, GhostBorder, GhostBorderHover, GhostEyeBg,
            GhostText, GhostTextHover, GhostIcon, GhostIconHover,
            Primary1, Primary2, PrimaryHover1, PrimaryHover2, PrimaryDown1, PrimaryDown2, PrimaryOff1, PrimaryOff2,
            CheckBorderHover, CheckLabelHover,
            PopupBg, PopupListBg, PopupSelBg, PopupBorder,
            DialogBg, DialogBorder, ProgressTrack,
            LogBg, LogText,
            TitleBtnHover, RowHover, SettingsBg, SettingsBorder, SegBg, SegSelBg, SwitchOff;

        static Th() { Apply(true); }

        public static void Apply(bool dark)
        {
            IsDark = dark;
            if (dark)
            {
                Bg0 = Hex("#0A1220"); Bg1 = Hex("#0E192B"); Card = Hex("#101C30"); CardBorder = Hex("#1F3050");
                Inset = Hex("#0B1526"); Input = Hex("#0C1628"); InputBorder = Hex("#243A59"); InputBorderHover = Hex("#33507A");
                Accent = Hex("#38BDF8"); Accent2 = Hex("#0EA5E9"); AccentDeep = Hex("#0369A1");
                Text = Hex("#E8F2FF"); Dim = Hex("#8FA3BA"); Faint = Hex("#5E7288");
                Green = Hex("#34D399"); Amber = Hex("#FBBF24"); Red = Hex("#F87171");
                GhostBg = Hex("#13223A"); GhostHoverBg = Hex("#182B48"); GhostDownBg = Hex("#1B2E4D");
                GhostBorder = Hex("#24406A"); GhostBorderHover = Hex("#3E72AE"); GhostEyeBg = Hex("#123A56");
                GhostText = Hex("#C7D8EC"); GhostTextHover = Text; GhostIcon = Hex("#9FB8D4"); GhostIconHover = Text;
                Primary1 = Hex("#3FC3FA"); Primary2 = Hex("#0EA5E9");
                PrimaryHover1 = Hex("#66D4FF"); PrimaryHover2 = Hex("#22A7EE");
                PrimaryDown1 = Hex("#0EA5E9"); PrimaryDown2 = Hex("#0279B8");
                PrimaryOff1 = Hex("#27405C"); PrimaryOff2 = Hex("#20354D");
                CheckBorderHover = Hex("#3A5A86"); CheckLabelHover = Hex("#C9D9EC");
                PopupBg = Hex("#16253C"); PopupListBg = Hex("#0F1C30"); PopupSelBg = Hex("#1D3A5E"); PopupBorder = Hex("#2B4A76");
                DialogBg = Hex("#101C30"); DialogBorder = Hex("#2B4A76"); ProgressTrack = Hex("#16294A");
                LogBg = Hex("#0D182A"); LogText = Hex("#9FB6CF");
                TitleBtnHover = Hex("#1D3050"); RowHover = Hex("#15263F");
                SettingsBg = Hex("#0F1C30"); SettingsBorder = Hex("#2B4A76");
                SegBg = Hex("#0B1627"); SegSelBg = Hex("#1B3656"); SwitchOff = Hex("#243A59");
            }
            else
            {
                Bg0 = Hex("#F7FAFD"); Bg1 = Hex("#E4EDF6"); Card = Hex("#FFFFFF"); CardBorder = Hex("#D5E2EE");
                Inset = Hex("#F1F6FB"); Input = Hex("#F5F9FD"); InputBorder = Hex("#C7D9E9"); InputBorderHover = Hex("#8FBDDF");
                Accent = Hex("#0284C7"); Accent2 = Hex("#0EA5E9"); AccentDeep = Hex("#0369A1");
                Text = Hex("#0F172A"); Dim = Hex("#52647A"); Faint = Hex("#7E93A8");
                Green = Hex("#0E9F6E"); Amber = Hex("#B45309"); Red = Hex("#DC2626");
                GhostBg = Hex("#FFFFFF"); GhostHoverBg = Hex("#F0F7FD"); GhostDownBg = Hex("#E1EEFA");
                GhostBorder = Hex("#C9DCEC"); GhostBorderHover = Hex("#7FC3EA"); GhostEyeBg = Hex("#DCF1FE");
                GhostText = Hex("#1E3A55"); GhostTextHover = Text; GhostIcon = Hex("#47688A"); GhostIconHover = Text;
                Primary1 = Hex("#35B5F5"); Primary2 = Hex("#0284C7");
                PrimaryHover1 = Hex("#25A8F0"); PrimaryHover2 = Hex("#0369A1");
                PrimaryDown1 = Hex("#0284C7"); PrimaryDown2 = Hex("#075985");
                PrimaryOff1 = Hex("#C6D8E8"); PrimaryOff2 = Hex("#B4C9DC");
                CheckBorderHover = Hex("#7FB0D6"); CheckLabelHover = Hex("#1E3A55");
                PopupBg = Hex("#FFFFFF"); PopupListBg = Hex("#FFFFFF"); PopupSelBg = Hex("#E2F2FD"); PopupBorder = Hex("#C7D9E9");
                DialogBg = Hex("#FFFFFF"); DialogBorder = Hex("#B9D0E4"); ProgressTrack = Hex("#E3EEF8");
                LogBg = Hex("#F4F9FD"); LogText = Hex("#33475C");
                TitleBtnHover = Hex("#E3EEF9"); RowHover = Hex("#EFF7FD");
                SettingsBg = Hex("#FFFFFF"); SettingsBorder = Hex("#C7D9E9");
                SegBg = Hex("#F1F6FB"); SegSelBg = Hex("#D8ECFB"); SwitchOff = Hex("#C7D9E9");
            }
        }
    }

    static class Fnt
    {
        const string Ui = "Microsoft YaHei UI";
        static readonly Dictionary<string, Font> Cache = new Dictionary<string, Font>();
        public static Font Get(float px, bool bold = false, bool mono = false)
        {
            string fam = mono ? "Consolas" : Ui;
            FontStyle st = bold ? FontStyle.Bold : FontStyle.Regular;
            string key = fam + "|" + px + "|" + st;
            if (!Cache.TryGetValue(key, out Font f))
            {
                f = new Font(fam, px, st, GraphicsUnit.Pixel);
                Cache[key] = f;
            }
            return f;
        }
        public static Font Native(float px) => new Font(Ui, px, FontStyle.Regular, GraphicsUnit.Pixel);
    }

    static class Draw
    {
        public static GraphicsPath RR(float x, float y, float w, float h, float r)
        {
            var p = new GraphicsPath();
            float d = Math.Min(r * 2, Math.Min(w, h));
            p.AddArc(x, y, d, d, 180, 90);
            p.AddArc(x + w - d, y, d, d, 270, 90);
            p.AddArc(x + w - d, y + h - d, d, d, 0, 90);
            p.AddArc(x, y + h - d, d, d, 90, 90);
            p.CloseFigure();
            return p;
        }
    }

    static class Qr
    {
        public static Bitmap Make(string text, int maxPx)
        {
            var gen = new QRCodeGenerator();
            var data = gen.CreateQrCode(text, QRCodeGenerator.ECCLevel.M);
            using (var probe = new QRCode(data).GetGraphic(1))
            {
                int ppm = Math.Max(1, maxPx / Math.Max(1, probe.Width));
                return new QRCode(data).GetGraphic(ppm);
            }
        }
    }

    // ------------------------------------------------------------------ 内嵌桥接引擎（首次运行解压到 LocalAppData）
    static class Engine
    {
        public static readonly string Root = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "VerseMFD", "BridgeEngine");
        public static string NodeExe => Path.Combine(Root, "runtime", "node.exe");
        public static string BridgeDir => Path.Combine(Root, "bridge");
        public static string IndexJs => Path.Combine(BridgeDir, "index.js");
        static string StampPath => Path.Combine(Root, "engine.stamp");

        static string StampValue
        {
            get
            {
                var a = typeof(Engine).Assembly;
                return (a.GetName().Version?.ToString() ?? "1.0") + "|" + a.ManifestModule.ModuleVersionId;
            }
        }

        public static bool Ready
        {
            get
            {
                try { return File.Exists(StampPath) && File.ReadAllText(StampPath) == StampValue && File.Exists(NodeExe) && File.Exists(IndexJs); }
                catch { return false; }
            }
        }

        public static void Ensure(Action<int> progress)
        {
            if (Ready) { progress?.Invoke(100); return; }
            try { if (Directory.Exists(Root)) Directory.Delete(Root, true); } catch { }
            Directory.CreateDirectory(Root);
            using (var res = typeof(Engine).Assembly.GetManifestResourceStream("payload.zip")
                              ?? throw new InvalidOperationException("payload.zip 资源缺失"))
            using (var ms = new MemoryStream())
            {
                res.CopyTo(ms);
                ms.Position = 0;
                using (var zip = new ZipArchive(ms, ZipArchiveMode.Read))
                {
                    long total = Math.Max(1L, zip.Entries.Sum(e => e.Length));
                    long done = 0;
                    int last = -1;
                    string rootFull = Path.GetFullPath(Root);
                    foreach (var e in zip.Entries)
                    {
                        string name = e.FullName.Replace('\\', '/');
                        if (name.EndsWith("/")) continue;
                        string dest = Path.GetFullPath(Path.Combine(Root, name.Replace('/', Path.DirectorySeparatorChar)));
                        if (!dest.StartsWith(rootFull, StringComparison.OrdinalIgnoreCase)) continue;
                        Directory.CreateDirectory(Path.GetDirectoryName(dest));
                        using (var es = e.Open())
                        using (var fs = File.Create(dest))
                        {
                            var buf = new byte[131072];
                            int n;
                            while ((n = es.Read(buf, 0, buf.Length)) > 0)
                            {
                                fs.Write(buf, 0, n);
                                done += n;
                                int p = (int)(done * 100 / total);
                                if (p != last) { last = p; progress?.Invoke(p); }
                            }
                        }
                    }
                }
            }
            File.WriteAllText(StampPath, StampValue);
            progress?.Invoke(100);
        }
    }

    // ------------------------------------------------------------------ 自定义控件
    class InputBox : Control
    {
        readonly TextBox tb = new TextBox();
        readonly float k;
        readonly string ph;
        readonly MainForm owner;
        bool hover;

        public InputBox(MainForm owner, float k, string placeholder, bool password = false)
        {
            this.owner = owner; this.k = k; this.ph = placeholder;
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);
            BackColor = Th.Card;
            tb.BorderStyle = BorderStyle.None;
            tb.BackColor = Th.Input;
            tb.ForeColor = Th.Text;
            tb.Font = Fnt.Native(15f * k);
            if (!string.IsNullOrEmpty(placeholder)) tb.PlaceholderText = placeholder;
            if (password) tb.UseSystemPasswordChar = true;
            tb.GotFocus += (s, e) => Invalidate();
            tb.LostFocus += (s, e) => Invalidate();
            tb.TextChanged += (s, e) => Invalidate();
            tb.KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter && owner != null) { e.SuppressKeyPress = true; owner.StartFlow(); } };
            Controls.Add(tb);
        }

        public TextBox Inner => tb;
        public string Value { get => tb.Text.Trim(); set { tb.Text = value ?? ""; } }
        public void SetPassword(bool on) { tb.UseSystemPasswordChar = on; Invalidate(); }
        public void RefreshTheme() { BackColor = Th.Card; tb.BackColor = Th.Input; tb.ForeColor = Th.Text; Invalidate(); }

        protected override void OnResize(EventArgs e) { base.OnResize(e); LayoutInner(); }
        void LayoutInner()
        {
            int pad = (int)(14 * k);
            tb.Width = Math.Max(10, Width - pad * 2);
            tb.Left = pad;
            tb.Top = Math.Max(0, (Height - tb.Height) / 2);
        }
        protected override void OnMouseEnter(EventArgs e) { hover = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { hover = false; Invalidate(); base.OnMouseLeave(e); }
        protected override void OnMouseDown(MouseEventArgs e) { tb.Focus(); base.OnMouseDown(e); }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            float lw = Width / k, lh = Height / k;
            g.ScaleTransform(k, k);
            using (var path = Draw.RR(0.8f, 0.8f, lw - 1.6f, lh - 1.6f, 9f))
            {
                using (var bg = new SolidBrush(Th.Input)) g.FillPath(bg, path);
                Color bc = tb.Focused ? Th.Accent : (hover ? Th.InputBorderHover : Th.InputBorder);
                using (var pen = new Pen(bc, tb.Focused ? 1.5f : 1.15f)) g.DrawPath(pen, path);
            }
        }
    }

    class Btn : Control
    {
        public enum K { Primary, Ghost }
        public K Kind;
        public string Glyph = "";     // "", "refresh", "eye"
        public bool Active = false;   // eye visible state
        readonly float k;
        readonly MainForm owner;
        bool hover, down;

        public Btn(MainForm owner, float k, string text, K kind)
        {
            this.owner = owner; this.k = k; Kind = kind; Text = text;
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);
            BackColor = Th.Card;
            Cursor = Cursors.Hand;
        }

        protected override void OnMouseEnter(EventArgs e) { hover = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { hover = false; down = false; Invalidate(); base.OnMouseLeave(e); }
        public void RefreshTheme() { BackColor = Th.Card; Invalidate(); }
        protected override void OnMouseDown(MouseEventArgs e) { if (e.Button == MouseButtons.Left) { down = true; Invalidate(); } base.OnMouseDown(e); }
        protected override void OnMouseUp(MouseEventArgs e) { down = false; Invalidate(); base.OnMouseUp(e); }
        protected override void OnEnabledChanged(EventArgs e) { Invalidate(); base.OnEnabledChanged(e); }

        protected override void OnPaint(PaintEventArgs e)
        {
            try { PaintBtn(e); } catch (Exception ex) { MainForm.DbgLog("btn:" + Text, ex); }
        }
        void PaintBtn(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;
            float lw = Width / k, lh = Height / k;
            g.ScaleTransform(k, k);
            bool en = Enabled;

            if (Kind == K.Primary)
            {
                Color c1 = Th.Primary1, c2 = Th.Primary2;
                if (down) { c1 = Th.PrimaryDown1; c2 = Th.PrimaryDown2; }
                else if (hover) { c1 = Th.PrimaryHover1; c2 = Th.PrimaryHover2; }
                if (!en) { c1 = Th.PrimaryOff1; c2 = Th.PrimaryOff2; }
                using (var p = Draw.RR(0, 0, lw, lh, 11f))
                using (var br = new LinearGradientBrush(new PointF(0, 0), new PointF(0, lh), c1, c2)) g.FillPath(br, p);
                using (var pen = new Pen(Th.A(Color.White, 40), 1f))
                    g.DrawLine(pen, 12f, 1.2f, lw - 12f, 1.2f);
                if (Text.Length > 0)
                {
                    var f = Fnt.Get(15.2f, true);
                    using (var br = new SolidBrush(en ? Color.White : Th.Dim))
                    using (var sf = new StringFormat(StringFormat.GenericTypographic))
                    {
                        var sz = g.MeasureString(Text, f, 9999, sf);
                        g.DrawString(Text, f, br, (lw - sz.Width) / 2f, (lh - sz.Height * 0.92f) / 2f, sf);
                    }
                }
                return;
            }

            // Ghost / Icon
            using (var p = Draw.RR(0.8f, 0.8f, lw - 1.6f, lh - 1.6f, 9f))
            {
                Color bg = down ? Th.GhostDownBg : (hover ? Th.GhostHoverBg : Th.GhostBg);
                if (Glyph == "eye" && Active) bg = Th.GhostEyeBg;
                using (var br = new SolidBrush(bg)) g.FillPath(br, p);
                Color bc = (Glyph == "eye" && Active) || hover ? Th.GhostBorderHover : Th.GhostBorder;
                using (var pen = new Pen(bc, 1.15f)) g.DrawPath(pen, p);
            }
            if (Text.Length > 0)
            {
                var f = Fnt.Get(13.2f);
                using (var br = new SolidBrush(en ? (hover ? Th.GhostTextHover : Th.GhostText) : Th.Dim))
                using (var sf = new StringFormat(StringFormat.GenericTypographic))
                {
                    var sz = g.MeasureString(Text, f, 9999, sf);
                    g.DrawString(Text, f, br, (lw - sz.Width) / 2f, (lh - sz.Height * 0.92f) / 2f, sf);
                }
                return;
            }
            Color gc = hover ? Th.GhostIconHover : Th.GhostIcon;
            float cx = lw / 2f, cy = lh / 2f;
            using (var pen = new Pen(gc, 1.8f) { StartCap = LineCap.Round, EndCap = LineCap.Round })
            {
                if (Glyph == "refresh")
                {
                    g.DrawArc(pen, cx - 7f, cy - 7f, 14f, 14f, -70f, 300f);
                    using (var br = new SolidBrush(gc))
                    {
                        var pts = new[] { new PointF(cx + 7.6f, cy - 8.6f), new PointF(cx + 11.6f, cy - 5.0f), new PointF(cx + 6.4f, cy - 3.6f) };
                        g.FillPolygon(br, pts);
                    }
                }
                else if (Glyph == "eye")
                {
                    using (var lens = new GraphicsPath())
                    {
                        lens.AddBezier(cx - 9f, cy, cx - 4.5f, cy - 6.5f, cx + 4.5f, cy - 6.5f, cx + 9f, cy);
                        lens.AddBezier(cx + 9f, cy, cx + 4.5f, cy + 6.5f, cx - 4.5f, cy + 6.5f, cx - 9f, cy);
                        g.DrawPath(pen, lens);
                    }
                    using (var br = new SolidBrush(gc)) g.FillEllipse(br, cx - 2.6f, cy - 2.6f, 5.2f, 5.2f);
                    if (!Active) g.DrawLine(pen, cx - 8f, cy + 8f, cx + 8f, cy - 8f);
                }
            }
        }
    }

    class CheckCtl : Control
    {
        public bool Checked = false;
        readonly float k;
        readonly string label;
        bool hover;
        public CheckCtl(float k, string label)
        {
            this.k = k; this.label = label;
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint, true);
            BackColor = Th.Card;
            Cursor = Cursors.Hand;
        }
        protected override void OnMouseEnter(EventArgs e) { hover = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { hover = false; Invalidate(); base.OnMouseLeave(e); }
        protected override void OnClick(EventArgs e) { Checked = !Checked; Invalidate(); base.OnClick(e); }
        public void RefreshTheme() { BackColor = Th.Card; Invalidate(); }
        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;
            float lw = Width / k, lh = Height / k;
            g.ScaleTransform(k, k);
            using (var p = Draw.RR(0.8f, (lh - 18f) / 2f, 17.4f, 17.4f, 5f))
            {
                using (var br = new SolidBrush(Checked ? Th.Accent2 : Th.Input)) g.FillPath(br, p);
                using (var pen = new Pen(Checked ? Th.Accent : (hover ? Th.CheckBorderHover : Th.InputBorder), 1.3f)) g.DrawPath(pen, p);
            }
            if (Checked)
            {
                using (var pen = new Pen(Color.White, 2.1f) { StartCap = LineCap.Round, EndCap = LineCap.Round, LineJoin = LineJoin.Round })
                {
                    float cy = lh / 2f;
                    g.DrawLines(pen, new[] { new PointF(4.6f, cy), new PointF(8.2f, cy + 3.6f), new PointF(14.2f, cy - 4.2f) });
                }
            }
            using (var br = new SolidBrush(hover ? Th.CheckLabelHover : Th.Dim))
                g.DrawString(label, Fnt.Get(12.6f), br, 26f, (lh - 20f) / 2f, StringFormat.GenericTypographic);
        }
    }

    class SelectBox : Control
    {
        readonly float k;
        public readonly List<string> Items = new List<string>();
        public int SelectedIndex = -1;
        public event EventHandler Changed;
        bool hover;
        Form popup;

        public SelectBox(float k)
        {
            this.k = k;
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);
            BackColor = Th.Card;
            Cursor = Cursors.Hand;
        }
        public string Selected => SelectedIndex >= 0 && SelectedIndex < Items.Count ? Items[SelectedIndex] : "";

        public void SetItems(List<string> items, int sel)
        {
            Items.Clear(); Items.AddRange(items);
            SelectedIndex = (sel >= 0 && sel < Items.Count) ? sel : (Items.Count > 0 ? 0 : -1);
            Invalidate();
        }

        protected override void OnMouseEnter(EventArgs e) { hover = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { hover = false; Invalidate(); base.OnMouseLeave(e); }
        protected override void OnMouseDown(MouseEventArgs e) { OpenPopup(); base.OnMouseDown(e); }

        void ClosePopup()
        {
            try { popup?.Close(); } catch { }
            popup = null;
        }
        protected override void OnHandleDestroyed(EventArgs e) { ClosePopup(); base.OnHandleDestroyed(e); }
        public void RefreshTheme() { ClosePopup(); BackColor = Th.Card; Invalidate(); }

        void OpenPopup()
        {
            if (Items.Count == 0) return;
            ClosePopup();
            int ih = (int)(32 * k);
            var f = new Form
            {
                FormBorderStyle = FormBorderStyle.None,
                ShowInTaskbar = false,
                StartPosition = FormStartPosition.Manual,
                BackColor = Th.PopupBg,
                Width = Width,
                Height = Items.Count * ih + (int)(10 * k)
            };
            f.Location = PointToScreen(new Point(0, Height + (int)(3 * k)));
            var lb = new ListBox
            {
                BorderStyle = BorderStyle.None,
                BackColor = Th.PopupListBg,
                ForeColor = Th.Text,
                DrawMode = DrawMode.OwnerDrawFixed,
                ItemHeight = ih,
                Font = Fnt.Native(14.2f * k),
                Left = (int)(1 * k),
                Top = (int)(4 * k),
                Width = Width - (int)(2 * k),
                Height = f.Height - (int)(8 * k),
                IntegralHeight = false
            };
            foreach (var it in Items) lb.Items.Add(it);
            if (SelectedIndex >= 0 && SelectedIndex < lb.Items.Count) lb.SelectedIndex = SelectedIndex;
            lb.DrawItem += (s, e) =>
            {
                bool sel = (e.State & DrawItemState.Selected) == DrawItemState.Selected;
                Color bg = sel ? Th.PopupSelBg : Th.PopupListBg;
                using (var br = new SolidBrush(bg)) e.Graphics.FillRectangle(br, e.Bounds);
                if (sel)
                    using (var br = new SolidBrush(Th.Accent2)) e.Graphics.FillRectangle(br, e.Bounds.X, e.Bounds.Y, (int)(3 * k), e.Bounds.Height);
                using (var br = new SolidBrush(Th.Text))
                    e.Graphics.DrawString(lb.Items[e.Index].ToString(), e.Font, br, e.Bounds.X + (int)(10 * k), e.Bounds.Y + (int)(6 * k));
            };
            lb.Click += (s, e) =>
            {
                if (lb.SelectedIndex >= 0)
                {
                    int old = SelectedIndex;
                    SelectedIndex = lb.SelectedIndex;
                    ClosePopup();
                    Invalidate();
                    if (old != SelectedIndex) Changed?.Invoke(this, EventArgs.Empty);
                }
            };
            f.Deactivate += (s, e) => ClosePopup();
            f.Controls.Add(lb);
            popup = f;
            f.Show(this);
            f.Activate();
            lb.Focus();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            try { PaintSel(e); } catch (Exception ex) { MainForm.DbgLog("select", ex); }
        }
        void PaintSel(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;
            float lw = Width / k, lh = Height / k;
            g.ScaleTransform(k, k);
            using (var path = Draw.RR(0.8f, 0.8f, lw - 1.6f, lh - 1.6f, 9f))
            {
                using (var bg = new SolidBrush(Th.Input)) g.FillPath(bg, path);
                using (var pen = new Pen(hover ? Th.InputBorderHover : Th.InputBorder, 1.15f)) g.DrawPath(pen, path);
            }
            string txt = Selected;
            var f = Fnt.Get(14.5f);
            using (var br = new SolidBrush(txt.Length > 0 ? Th.Text : Th.Faint))
            using (var sf = new StringFormat(StringFormat.GenericTypographic) { Trimming = StringTrimming.EllipsisCharacter, FormatFlags = StringFormatFlags.NoWrap })
            {
                var sz = g.MeasureString(txt.Length > 0 ? txt : "选择网卡", f, 9999, StringFormat.GenericTypographic);
                g.DrawString(txt.Length > 0 ? txt : "选择网卡", f, br, new RectangleF(13f, (lh - sz.Height) / 2f - 1f, lw - 44f, sz.Height + 4f), sf);
            }
            using (var pen = new Pen(hover ? Th.Accent : Th.Dim, 1.9f) { StartCap = LineCap.Round, EndCap = LineCap.Round, LineJoin = LineJoin.Round })
            {
                float cx = lw - 20f, cy = lh / 2f - 1.5f;
                g.DrawLines(pen, new[] { new PointF(cx - 5f, cy - 2.5f), new PointF(cx, cy + 2.8f), new PointF(cx + 5f, cy - 2.5f) });
            }
        }
    }

    // ------------------------------------------------------------------ 首次部署进度浮层
    class ExtractForm : Form
    {
        readonly float k;
        int pct;
        public ExtractForm(Form owner, float k)
        {
            this.k = k;
            FormBorderStyle = FormBorderStyle.None;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.Manual;
            ClientSize = new Size((int)(480 * k), (int)(152 * k));
            BackColor = Th.DialogBg;
            DoubleBuffered = true;
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint, true);
            Location = new Point(owner.Left + (owner.Width - Width) / 2, owner.Top + (owner.Height - Height) / 2);
        }
        public void SetP(int p) { pct = p; Invalidate(); Update(); }
        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;
            g.ScaleTransform(k, k);
            using (var p = Draw.RR(0.5f, 0.5f, 479f, 151f, 16f))
            {
                using (var br = new SolidBrush(Th.DialogBg)) g.FillPath(br, p);
                using (var pen = new Pen(Th.DialogBorder, 1.3f)) g.DrawPath(pen, p);
            }
            using (var br = new SolidBrush(Th.Text))
                g.DrawString("首次启动 · 正在部署桥接引擎", Fnt.Get(16.5f, true), br, 28f, 24f, StringFormat.GenericTypographic);
            using (var br = new SolidBrush(Th.Dim))
                g.DrawString("解压 Node 运行时与桥接组件（仅首次执行，之后秒开）", Fnt.Get(12f), br, 28f, 54f, StringFormat.GenericTypographic);
            using (var p = Draw.RR(28f, 96f, 424f, 10f, 5f))
            using (var br = new SolidBrush(Th.ProgressTrack)) g.FillPath(br, p);
            float w = Math.Max(0.5f, 424f * pct / 100f);
            if (pct > 0)
                using (var p = Draw.RR(28f, 96f, w, 10f, 5f))
                using (var br = new SolidBrush(Th.Accent)) g.FillPath(br, p);
            using (var br = new SolidBrush(Th.Accent))
                g.DrawString(pct + "%", Fnt.Get(13.5f, true), br, 452f - 52f, 66f, StringFormat.GenericTypographic);
        }
    }

    // ------------------------------------------------------------------ 主窗口
    class MainForm : Form
    {
        const float LW = 1120f, LH = 730f;
        readonly float k;

        SelectBox ipBox;
        InputBox portBox, passBox, tokenBox;
        Btn eyeBtn, refreshBtn, startBtn, stopBtn, fwBtn;
        CheckCtl remember;
        TextBox logBox;

        // ---- 主题 / 外观设置 / 托盘
        NotifyIcon tray;
        ContextMenuStrip trayMenu;
        bool shotMode, reallyExit, trayTipShown;
        string themeMode = "auto";          // auto | light | dark
        bool themeIsLight, themeResolved;
        int themePollTick;
        bool showExit = false;              // 右上角退出按钮：默认隐藏
        bool closeToTray = true;            // 点 × 默认隐藏到托盘（最小化）
        bool minToTray = false;             // 点 — 默认最小化到任务栏
        bool settingsOpen;
        string hoverTitle = "", hoverAct = "";

        readonly List<string> rawIps = new List<string>();
        string pendingIp = null;
        Bitmap qrBmp;
        Image titleIcon, titleIconDark;
        string qrHost = "", qrPortText = "";
        int qrPassLen;

        Process bridge;
        int portCur = 8765;
        bool running, statusReady, gameConnected, hasPass, polling;
        int clients;
        bool logClearHover;
        readonly HttpClient http = new HttpClient { Timeout = TimeSpan.FromMilliseconds(1000) };
        System.Windows.Forms.Timer pollTimer;

        [DllImport("user32.dll")] static extern bool ReleaseCapture();
        [DllImport("user32.dll")] static extern IntPtr SendMessage(IntPtr h, int msg, int w, int l);

        static string IniFile => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "VerseMFD", "bridge-gui.ini");

        public MainForm()
        {
            Text = "VerseMFD Bridge";
            try { Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath); } catch { }
            var h = Handle; // 确保句柄以读取 DPI
            k = DeviceDpi / 96f;
            FormBorderStyle = FormBorderStyle.None;
            StartPosition = FormStartPosition.CenterScreen;
            AutoScaleMode = AutoScaleMode.None;
            ClientSize = new Size(R(LW), R(LH));
            BackColor = Th.Bg0;
            DoubleBuffered = true;
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);
            titleIcon = LoadResIcon("titlebar_icon.png");           // 浅色主题：透明底 深蓝+天蓝徽章
            titleIconDark = LoadResIcon("titlebar_icon_dark.png");  // 深色主题：透明底 提亮徽章
            if (titleIconDark == null) titleIconDark = titleIcon;
            using (var path = Draw.RR(0, 0, R(LW), R(LH), R(16))) Region = new Region(path);

            ipBox = new SelectBox(k);
            portBox = new InputBox(this, k, "8765");
            passBox = new InputBox(this, k, "星港遥测口令", true);
            tokenBox = new InputBox(this, k, "可选：App 端校验 Token，留空表示不校验");
            refreshBtn = new Btn(this, k, "", Btn.K.Ghost) { Glyph = "refresh" };
            eyeBtn = new Btn(this, k, "", Btn.K.Ghost) { Glyph = "eye" };
            startBtn = new Btn(this, k, "生成二维码 · 启动桥接", Btn.K.Primary);
            stopBtn = new Btn(this, k, "停止桥接", Btn.K.Ghost) { Enabled = false };
            fwBtn = new Btn(this, k, "防火墙放行 8765（管理员）", Btn.K.Ghost);
            remember = new CheckCtl(k, "记住 IP 和口令（保存到 %APPDATA%\\VerseMFD）");
            logBox = new TextBox
            {
                Multiline = true, ReadOnly = true, BorderStyle = BorderStyle.None, WordWrap = true,
                BackColor = Th.LogBg, ForeColor = Th.LogText,
                Font = new Font("Consolas", 12.5f * k, FontStyle.Regular, GraphicsUnit.Pixel),
                ScrollBars = ScrollBars.None
            };

            Controls.AddRange(new Control[] { ipBox, refreshBtn, portBox, passBox, eyeBtn, tokenBox, remember, startBtn, stopBtn, fwBtn, logBox });

            Place(ipBox, 48, 158, 444, 38);
            Place(refreshBtn, 500, 158, 36, 38);
            Place(portBox, 48, 232, 126, 38);
            Place(passBox, 192, 232, 268, 38);
            Place(eyeBtn, 468, 232, 40, 38);
            Place(tokenBox, 48, 304, 488, 38);
            Place(remember, 48, 352, 420, 24);
            Place(startBtn, 48, 392, 488, 46);
            Place(stopBtn, 48, 448, 234, 40);
            Place(fwBtn, 302, 448, 234, 40);
            Place(logBox, 42, 556, 1036, 94);

            startBtn.Click += (s, e) => StartFlow();
            stopBtn.Click += (s, e) => StopBridge();
            fwBtn.Click += (s, e) => Firewall();
            refreshBtn.Click += (s, e) => { RefreshIPs(true); AddLog("已刷新本机 IP 列表"); };
            eyeBtn.Click += (s, e) =>
            {
                bool makeVisible = passBox.Inner.UseSystemPasswordChar;
                passBox.SetPassword(!makeVisible);
                eyeBtn.Active = makeVisible;
                eyeBtn.Invalidate();
            };

            pollTimer = new System.Windows.Forms.Timer { Interval = 1000 };
            pollTimer.Tick += OnPollTick;
            pollTimer.Start();

            InitTray();

            Load += (s, e) =>
            {
                portBox.Value = "8765";
                LoadIni();
                ResolveTheme(true);
                RefreshIPs(false);
                AddLog("就绪。选择电脑 IP、填写遥测口令，点击「生成二维码 · 启动桥接」");
                AddLog("外观默认跟随系统浅色 / 深色 · 右上角设置可改主题、退出按钮显示与最小化行为");
            };
        }

        static Image LoadResIcon(string name)
        {
            try
            {
                using (var s = Assembly.GetExecutingAssembly().GetManifestResourceStream(name))
                using (var ms = new MemoryStream())
                {
                    if (s == null) return null;
                    s.CopyTo(ms); ms.Position = 0;
                    using (var tmp = Image.FromStream(ms)) return new Bitmap(tmp);
                }
            }
            catch { return null; }
        }

        int R(float v) => (int)Math.Round(v * k);
        void Place(Control c, float x, float y, float w, float h) { c.Bounds = new Rectangle(R(x), R(y), R(w), R(h)); }

        // ------------------------------ 文本/绘图辅助
        void T(Graphics g, string s, float x, float y, float px, bool bold, Color c, bool mono = false)
        {
            using (var br = new SolidBrush(c))
            using (var sf = new StringFormat(StringFormat.GenericTypographic))
                g.DrawString(s, Fnt.Get(px, bold, mono), br, x, y, sf);
        }
        void TR(Graphics g, string s, float rx, float y, float px, bool bold, Color c)
        {
            var f = Fnt.Get(px, bold);
            using (var br = new SolidBrush(c))
            using (var sf = new StringFormat(StringFormat.GenericTypographic))
            {
                float w = g.MeasureString(s, f, 9999, sf).Width;
                g.DrawString(s, f, br, rx - w, y, sf);
            }
        }
        void TC(Graphics g, string s, float cx, float y, float px, bool bold, Color c)
        {
            var f = Fnt.Get(px, bold);
            using (var br = new SolidBrush(c))
            using (var sf = new StringFormat(StringFormat.GenericTypographic))
            {
                float w = g.MeasureString(s, f, 9999, sf).Width;
                g.DrawString(s, f, br, cx - w / 2f, y, sf);
            }
        }
        void Card(Graphics g, float x, float y, float w, float h)
        {
            using (var p = Draw.RR(x, y, w, h, 16f))
            {
                using (var br = new SolidBrush(Th.Card)) g.FillPath(br, p);
                using (var pen = new Pen(Th.CardBorder, 1.1f)) g.DrawPath(pen, p);
            }
        }

        // ------------------------------ 主绘制
        public static void DbgLog(string tag, Exception ex)
        {
            try { File.AppendAllText(Path.Combine(Path.GetTempPath(), "vmfd-paint-err.txt"), "[" + tag + "] " + ex + "\r\n"); } catch { }
        }
        protected override void OnPaint(PaintEventArgs e)
        {
            try { PaintAll(e); } catch (Exception ex) { DbgLog("form", ex); }
        }
        void PaintAll(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;
            g.ScaleTransform(k, k);

            // 背景 + 柔光
            using (var br = new LinearGradientBrush(new RectangleF(0, 0, LW, LH), Th.Bg0, Th.Bg1, 90f))
                g.FillRectangle(br, 0, 0, LW, LH);
            using (var gp = new GraphicsPath())
            {
                gp.AddEllipse(40f, -120f, 520f, 300f);
                using (var pb = new PathGradientBrush(gp))
                {
                    pb.CenterColor = Th.A(Th.Accent, Th.IsDark ? 16 : 24);
                    pb.SurroundColors = new[] { Th.A(Th.Accent, 0) };
                    g.FillPath(pb, gp);
                }
            }
            using (var pen = new Pen(Th.A(Th.CardBorder, 170), 1f)) g.DrawLine(pen, 0, 72.5f, LW, 72.5f);

            // 标题栏
            // 标题栏徽章：深色=透明底提亮版 / 浅色=透明底原色版，等比放进 44px 盒居中
            Image ti = themeIsLight ? titleIcon : titleIconDark;
            if (ti != null)
            {
                float box = 44f, bw = box, bh = box / ((float)ti.Width / ti.Height);
                if (bh > box) { bh = box; bw = box * ((float)ti.Width / ti.Height); }
                g.DrawImage(ti, new RectangleF(24f + (box - bw) / 2f, 14f + (box - bh) / 2f, bw, bh));
            }
            T(g, "VerseMFD Bridge", 80f, 12f, 21.5f, true, Th.Text);
            T(g, "Star Citizen Telemetry  →  WebSocket   ·   VerseMFD 平板 HUD 桥接", 80.5f, 42f, 12.2f, false, Th.Dim);
            string[] tbIds; RectangleF[] tbRects;
            TitleBtnLayout(out tbIds, out tbRects);
            for (int i = 0; i < tbIds.Length; i++) DrawTitleBtn(g, tbIds[i], tbRects[i], hoverTitle == tbIds[i]);

            // 卡片
            Card(g, 24, 84, 536, 424);
            Card(g, 580, 84, 516, 424);
            Card(g, 24, 528, 1072, 136);

            // ---------- 左：连接设置
            T(g, "连接设置", 48f, 100f, 17f, true, Th.Text);
            TR(g, "① IP   ② 口令   ③ 生成二维码", 536f, 106f, 11.5f, false, Th.Faint);
            T(g, "电脑 IP · 局域网网卡", 48f, 136f, 12.2f, false, Th.Dim);
            T(g, "端口", 48f, 210f, 12.2f, false, Th.Dim);
            T(g, "游戏遥测口令", 192f, 210f, 12.2f, false, Th.Dim);
            T(g, "Token · 可选（App 端校验，留空不校验）", 48f, 284f, 12.2f, false, Th.Dim);

            // ---------- 右：配对二维码
            T(g, "配对二维码", 604f, 100f, 17f, true, Th.Text);
            TR(g, "扫码自动填入 IP · 端口 · 口令", 1072f, 106f, 11.5f, false, Th.Faint);
            using (var p = Draw.RR(604f, 140f, 252f, 252f, 16f))
            using (var br = new SolidBrush(Color.White)) g.FillPath(br, p);
            if (qrBmp != null)
            {
                float qw = qrBmp.Width, qh = qrBmp.Height;
                using (var ia = new System.Drawing.Imaging.ImageAttributes())
                {
                    ia.SetWrapMode(WrapMode.TileFlipXY);
                    g.DrawImage(qrBmp, new Rectangle((int)Math.Round(604f + (252f - qw) / 2f), (int)Math.Round(140f + (252f - qh) / 2f), (int)qw, (int)qh),
                        0, 0, qrBmp.Width, qrBmp.Height, GraphicsUnit.Pixel, ia);
                }
                TC(g, "平板 App → 连接设置 → 扫码连接", 730f, 410f, 12.2f, false, Th.Dim);
                TC(g, qrHost + " : " + qrPortText + (qrPassLen > 0 ? "  ·  口令已写入" : "  ·  口令未填"), 730f, 432f, 11f, false, Th.Faint);
            }
            else
            {
                using (var pen = new Pen(Th.A(Th.Dim, 140), 1.5f) { DashStyle = DashStyle.Dash })
                using (var p = Draw.RR(622f, 158f, 216f, 216f, 12f)) g.DrawPath(pen, p);
                TC(g, "生成二维码后在此显示", 730f, 246f, 14f, true, Th.Dim);
                TC(g, "① 选择 IP   ② 填写口令   ③ 点左侧按钮", 730f, 272f, 11.5f, false, Th.Faint);
            }

            // 右侧状态列
            float ix = 884f;
            string runTxt; Color runCol;
            if (running && statusReady) { runTxt = "运行中 · 端口 " + portCur; runCol = Th.Green; }
            else if (running) { runTxt = "启动中…"; runCol = Th.Amber; }
            else { runTxt = "已停止"; runCol = Th.Faint; }
            string gmTxt; Color gmCol;
            if (!running) { gmTxt = "—"; gmCol = Th.Faint; }
            else if (gameConnected) { gmTxt = "已连接"; gmCol = Th.Green; }
            else if (!hasPass) { gmTxt = "等待 App 填入口令"; gmCol = Th.Amber; }
            else { gmTxt = "等待游戏遥测…"; gmCol = Th.Amber; }
            string clTxt = running ? (clients + " 台已连接") : "—";
            Color clCol = running ? (clients > 0 ? Th.Green : Th.Dim) : Th.Faint;
            StatRow(g, ix, 136f, "桥接服务", runTxt, runCol);
            StatRow(g, ix, 198f, "游戏遥测", gmTxt, gmCol);
            StatRow(g, ix, 260f, "手机客户端", clTxt, clCol);
            using (var pen = new Pen(Th.CardBorder, 1f)) g.DrawLine(pen, ix, 326f, ix + 188f, 326f);
            string ip = CurIp();
            T(g, "本机地址", ix, 336f, 11.8f, false, Th.Faint);
            T(g, ip.Length > 0 ? "ws://" + ip + ":" + (running ? portCur : PortOr(8765)) : "—", ix, 354f, 12.5f, true, Th.Accent, true);
            T(g, "配对内容", ix, 386f, 11.8f, false, Th.Faint);
            T(g, qrHost.Length > 0 ? qrHost + ":" + qrPortText + " · v1" : "生成二维码后写入", ix, 404f, 11.5f, false, Th.Dim);

            // ---------- 日志卡
            T(g, "运行日志", 44f, 536f, 11.8f, true, Th.Faint);
            TR(g, "清空", 1054f, 536f, 11.5f, false, logClearHover ? Th.Accent : Th.Faint);

            // ---------- 页脚
            TC(g, "游戏内：Options → Comms, FOIP, VR & Head Tracking → Game Telemetry = Yes · Game Telemetry Actions = Yes", 560f, 680f, 11.5f, false, Th.Faint);
            TR(g, "v1.1 · single-file", 1096f, 680f, 10.8f, false, Th.Faint);

            if (settingsOpen) DrawSettings(g);
        }

        void StatRow(Graphics g, float x, float y, string lab, string val, Color vc)
        {
            T(g, lab, x, y, 11.8f, false, Th.Faint);
            using (var br = new SolidBrush(vc)) g.FillEllipse(br, x + 1f, y + 25.5f, 8f, 8f);
            T(g, val, x + 16f, y + 18f, 15.2f, true, vc == Th.Faint ? Th.Dim : vc);
        }

        // ------------------------------ 标题栏右上角按钮（× 可隐藏；⚙ 设置；— 最小化）
        void TitleBtnLayout(out string[] ids, out RectangleF[] rects)
        {
            var l = new List<string>(3); var r = new List<RectangleF>(3);
            float right = LW - 26f, sz = 38f, gap = 6f, y = 16f;
            if (showExit) { right -= sz; l.Add("close"); r.Add(new RectangleF(right, y, sz, sz)); right -= gap; }
            right -= sz; l.Add("min"); r.Add(new RectangleF(right, y, sz, sz)); right -= gap;
            right -= sz; l.Add("gear"); r.Add(new RectangleF(right, y, sz, sz));
            ids = l.ToArray(); rects = r.ToArray();
        }

        void DrawTitleBtn(Graphics g, string id, RectangleF r, bool hov)
        {
            bool gearOpen = id == "gear" && settingsOpen;
            if (hov || gearOpen)
            {
                using (var p = Draw.RR(r.X, r.Y, r.Width, r.Height, 10f))
                {
                    Color bg = id == "close" ? Th.Red : (gearOpen && !hov ? Th.A(Th.Accent, Th.IsDark ? 90 : 54) : Th.TitleBtnHover);
                    using (var br = new SolidBrush(bg)) g.FillPath(br, p);
                    if (gearOpen) using (var pen = new Pen(Th.A(Th.Accent, 190), 1.2f)) g.DrawPath(pen, p);
                }
            }
            Color c = hov ? (id == "close" ? Color.White : (Th.IsDark ? Color.White : Th.Accent)) : (gearOpen ? Th.Accent : Th.Dim);
            float cx = r.X + r.Width / 2f, cy = r.Y + r.Height / 2f;
            using (var pen = new Pen(c, 1.7f) { StartCap = LineCap.Round, EndCap = LineCap.Round })
            using (var dot = new SolidBrush(c))
            {
                if (id == "close")
                {
                    g.DrawLine(pen, cx - 5.5f, cy - 5.5f, cx + 5.5f, cy + 5.5f);
                    g.DrawLine(pen, cx + 5.5f, cy - 5.5f, cx - 5.5f, cy + 5.5f);
                }
                else if (id == "min") g.DrawLine(pen, cx - 6f, cy, cx + 6f, cy);
                else
                {
                    // 设置图标：三条滑杆
                    float[] kx = { -3.2f, 3.2f, -0.6f };
                    for (int i = 0; i < 3; i++)
                    {
                        float yy = cy - 7f + i * 7f;
                        g.DrawLine(pen, cx - 7.5f, yy, cx + 7.5f, yy);
                        g.FillEllipse(dot, cx + kx[i] - 2.7f, yy - 2.7f, 5.4f, 5.4f);
                    }
                }
            }
        }

        // ------------------------------ 主题（跟随系统 / 浅色 / 深色）
        static bool SystemLightTheme()
        {
            try
            {
                using (var kk = Microsoft.Win32.Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Themes\Personalize"))
                {
                    object v = kk?.GetValue("AppsUseLightTheme");
                    if (v is int i) return i != 0;
                }
            }
            catch { }
            return false;
        }

        void ResolveTheme(bool force = false)
        {
            bool light = themeMode == "light" || (themeMode == "auto" && SystemLightTheme());
            if (!force && themeResolved && light == themeIsLight) return;
            themeResolved = true; themeIsLight = light;
            ApplyTheme();
        }

        void ApplyTheme()
        {
            Th.Apply(!themeIsLight);
            BackColor = Th.Bg0;
            if (ipBox != null) { ipBox.RefreshTheme(); portBox.RefreshTheme(); passBox.RefreshTheme(); tokenBox.RefreshTheme(); }
            if (eyeBtn != null) { eyeBtn.RefreshTheme(); refreshBtn.RefreshTheme(); startBtn.RefreshTheme(); stopBtn.RefreshTheme(); fwBtn.RefreshTheme(); remember.RefreshTheme(); }
            if (logBox != null && !logBox.IsDisposed) { logBox.BackColor = Th.LogBg; logBox.ForeColor = Th.LogText; }
            if (trayMenu != null) { trayMenu.BackColor = Th.SettingsBg; trayMenu.ForeColor = Th.Text; }
            Invalidate(true);
        }

        public void SetThemeMode(string m)
        {
            if (m != "auto" && m != "light" && m != "dark") return;
            themeMode = m;
            ResolveTheme(true);
            SaveIni();
        }

        protected override void WndProc(ref Message m)
        {
            base.WndProc(ref m);
            if (m.Msg == 0x001A)   // WM_SETTINGCHANGE：系统切换浅色/深色时实时跟随
            {
                string area = null;
                try { area = m.LParam != IntPtr.Zero ? Marshal.PtrToStringUni(m.LParam) : null; } catch { }
                if (themeMode == "auto" && (string.IsNullOrEmpty(area) || area == "ImmersiveColorSet")) ResolveTheme();
            }
        }

        // ------------------------------ 托盘图标 / 隐藏最小化 / 退出
        void InitTray()
        {
            if (tray != null) return;
            trayMenu = new ContextMenuStrip { BackColor = Th.SettingsBg, ForeColor = Th.Text, Renderer = new TrayMenuRenderer(), ShowImageMargin = false };
            trayMenu.Items.Add("显示主界面", null, (s, e) => RestoreFromTray());
            trayMenu.Items.Add(new ToolStripSeparator());
            trayMenu.Items.Add("退出程序", null, (s, e) => ExitApp());
            tray = new NotifyIcon { Text = "VerseMFD Bridge", ContextMenuStrip = trayMenu, Visible = !shotMode };
            try { tray.Icon = Icon; } catch { }
            if (tray.Icon == null) tray.Icon = SystemIcons.Application;
            tray.DoubleClick += (s, e) => RestoreFromTray();
        }

        void HideToTray()
        {
            if (shotMode) return;
            settingsOpen = false; hoverTitle = ""; hoverAct = "";
            Hide();
            if (!trayTipShown && tray != null)
            {
                trayTipShown = true;
                try { tray.ShowBalloonTip(2500, "VerseMFD Bridge", "窗口已隐藏，桥接仍在后台运行。双击托盘图标恢复窗口，右键可退出程序。", ToolTipIcon.Info); } catch { }
            }
        }

        void RestoreFromTray()
        {
            Show();
            if (WindowState == FormWindowState.Minimized) WindowState = FormWindowState.Normal;
            Activate();
            BringToFront();
            Invalidate();
        }

        void ExitApp()
        {
            reallyExit = true;
            settingsOpen = false;
            Close();
        }

        // ------------------------------ 设置弹层（主题 / 退出按钮 / 最小化行为）
        class SetLayout
        {
            public RectangleF Panel, SegTheme, RowExit, SwExit, SegClose, SegMin, BtnQuit, BtnDone;
            public RectangleF ThemeItem(int i) => new RectangleF(SegTheme.X + SegTheme.Width / 3f * i + 2, SegTheme.Y + 2, SegTheme.Width / 3f - 4, SegTheme.Height - 4);
        }

        const float SetW = 344f, SetH = 454f;
        SetLayout SettingsLayout()
        {
            float px = LW - 26f - SetW, py = 60f;
            var L = new SetLayout { Panel = new RectangleF(px, py, SetW, SetH) };
            L.SegTheme = new RectangleF(px + 24, py + 76, SetW - 48, 38);
            L.RowExit = new RectangleF(px + 16, py + 178, SetW - 32, 34);
            L.SwExit = new RectangleF(px + SetW - 24 - 48, py + 182, 48, 26);
            L.SegClose = new RectangleF(px + 24, py + 264, SetW - 48, 36);
            L.SegMin = new RectangleF(px + 24, py + 332, SetW - 48, 36);
            L.BtnQuit = new RectangleF(px + 24, py + 398, 112, 38);
            L.BtnDone = new RectangleF(px + SetW - 24 - 88, py + 398, 88, 38);
            return L;
        }

        string SettingsAct(float x, float y)
        {
            var L = SettingsLayout();
            if (!L.Panel.Contains(x, y)) return "close";
            for (int i = 0; i < 3; i++) if (L.ThemeItem(i).Contains(x, y)) return "th:" + i;
            if (L.RowExit.Contains(x, y) || L.SwExit.Contains(x, y)) return "sw:exit";
            if (L.SegClose.Contains(x, y)) return "cl:" + Math.Min(1, (int)((x - L.SegClose.X) / (L.SegClose.Width / 2f)));
            if (L.SegMin.Contains(x, y)) return "mn:" + Math.Min(1, (int)((x - L.SegMin.X) / (L.SegMin.Width / 2f)));
            if (L.BtnQuit.Contains(x, y)) return "quit";
            if (L.BtnDone.Contains(x, y)) return "done";
            return "";
        }

        void SettingsClick(string act)
        {
            if (string.IsNullOrEmpty(act)) return;
            if (act == "close" || act == "done") { settingsOpen = false; hoverAct = ""; Invalidate(); return; }
            if (act.StartsWith("th:"))
            {
                int idx = 0;
                int.TryParse(act.Substring(3), out idx);
                SetThemeMode(idx == 1 ? "light" : (idx == 2 ? "dark" : "auto"));
            }
            else if (act == "sw:exit") { showExit = !showExit; SaveIni(); Invalidate(); }
            else if (act.StartsWith("cl:")) { closeToTray = act.EndsWith("0"); SaveIni(); Invalidate(); }
            else if (act.StartsWith("mn:")) { minToTray = act.EndsWith("1"); SaveIni(); Invalidate(); }
            else if (act == "quit") ExitApp();
        }

        void Divider(Graphics g, float x, float y, float w)
        {
            using (var pen = new Pen(Th.CardBorder, 1f)) g.DrawLine(pen, x, y, x + w, y);
        }

        void DrawSettings(Graphics g)
        {
            var L = SettingsLayout();
            float px = L.Panel.X, py = L.Panel.Y;
            // 柔和投影
            for (int i = 3; i >= 1; i--)
            {
                using (var sp = Draw.RR(px - i * 2, py - i + 4, SetW + i * 4, SetH + i * 2 + 2, 16f + i * 2))
                using (var sb = new SolidBrush(Th.A(Color.Black, Th.IsDark ? 24 : 14))) g.FillPath(sb, sp);
            }
            using (var p = Draw.RR(px, py, SetW, SetH, 16f))
            {
                using (var br = new SolidBrush(Th.SettingsBg)) g.FillPath(br, p);
                using (var pen = new Pen(Th.SettingsBorder, 1.2f)) g.DrawPath(pen, p);
            }
            T(g, "设置", px + 24, py + 16, 17f, true, Th.Text);
            TR(g, "更改自动保存", px + SetW - 24, py + 21, 11.2f, false, Th.Faint);

            // 外观主题
            T(g, "外观主题", px + 24, py + 56, 12.2f, false, Th.Dim);
            Seg(g, L.SegTheme, new[] { "跟随系统", "浅色", "深色" }, themeMode == "light" ? 1 : (themeMode == "dark" ? 2 : 0), new[] { "th:0", "th:1", "th:2" });
            string sysNow = SystemLightTheme() ? "浅色" : "深色";
            T(g, themeMode == "auto" ? ("当前系统为" + sysNow + "，外观实时跟随") : ("已固定为" + (themeMode == "light" ? "浅色" : "深色") + "，不跟随系统"), px + 24, py + 122, 11.2f, false, Th.Faint);
            Divider(g, px + 24, py + 148, SetW - 48);

            // 右上角按钮：显示退出按钮开关
            T(g, "右上角按钮", px + 24, py + 160, 12.2f, false, Th.Dim);
            if (hoverAct == "sw:exit")
                using (var p = Draw.RR(L.RowExit.X, L.RowExit.Y, L.RowExit.Width, L.RowExit.Height, 9f))
                using (var br = new SolidBrush(Th.RowHover)) g.FillPath(br, p);
            T(g, "显示退出按钮 ×", L.RowExit.X + 8, py + 187, 13.4f, true, Th.Text);
            DrawSwitch(g, L.SwExit, showExit, hoverAct == "sw:exit");
            T(g, "默认隐藏；隐藏后可从托盘图标右键「退出程序」", px + 24, py + 218, 11.2f, false, Th.Faint);

            // 点 × 行为
            T(g, "点 × 退出时", px + 24, py + 246, 12.2f, false, Th.Dim);
            Seg(g, L.SegClose, new[] { "隐藏到托盘", "直接退出" }, closeToTray ? 0 : 1, new[] { "cl:0", "cl:1" });
            // 点 — 行为
            T(g, "点 — 最小化时", px + 24, py + 314, 12.2f, false, Th.Dim);
            Seg(g, L.SegMin, new[] { "最小化到任务栏", "隐藏到托盘" }, minToTray ? 1 : 0, new[] { "mn:0", "mn:1" });
            Divider(g, px + 24, py + 384, SetW - 48);

            // 底部按钮
            LabelBtn(g, L.BtnQuit, "退出程序", hoverAct == "quit");
            PrimaryMini(g, L.BtnDone, "完成", hoverAct == "done");
        }

        void Seg(Graphics g, RectangleF r, string[] labels, int sel, string[] acts)
        {
            using (var p = Draw.RR(r.X, r.Y, r.Width, r.Height, 10f))
            using (var bg = new SolidBrush(Th.SegBg)) g.FillPath(bg, p);
            int n = labels.Length;
            for (int i = 0; i < n; i++)
            {
                var ir = new RectangleF(r.X + r.Width / n * i + 2, r.Y + 2, r.Width / n - 4, r.Height - 4);
                bool on = i == sel, hov = hoverAct == acts[i];
                if (on)
                {
                    using (var p = Draw.RR(ir.X, ir.Y, ir.Width, ir.Height, 8f))
                    {
                        using (var bg = new SolidBrush(Th.SegSelBg)) g.FillPath(bg, p);
                        using (var pen = new Pen(Th.A(Th.Accent, 180), 1.2f)) g.DrawPath(pen, p);
                    }
                }
                else if (hov)
                {
                    using (var p = Draw.RR(ir.X, ir.Y, ir.Width, ir.Height, 8f))
                    using (var bg = new SolidBrush(Th.RowHover)) g.FillPath(bg, p);
                }
                TC(g, labels[i], ir.X + ir.Width / 2f, ir.Y + (ir.Height - 15f) / 2f, 12.2f, on, on ? Th.Accent : (hov ? Th.Text : Th.Dim));
            }
        }

        void DrawSwitch(Graphics g, RectangleF r, bool on, bool hov)
        {
            using (var p = Draw.RR(r.X, r.Y, r.Width, r.Height, r.Height / 2f))
            {
                using (var bg = new SolidBrush(on ? Th.Accent2 : Th.SwitchOff)) g.FillPath(bg, p);
                if (hov) using (var pen = new Pen(Th.A(Th.Accent, 170), 1.3f)) g.DrawPath(pen, p);
            }
            float kr = r.Height - 6f;
            float kx = on ? r.Right - 3f - kr : r.X + 3f;
            using (var kb = new SolidBrush(Color.White)) g.FillEllipse(kb, kx, r.Y + 3f, kr, kr);
        }

        void LabelBtn(Graphics g, RectangleF r, string text, bool hov)
        {
            using (var p = Draw.RR(r.X, r.Y, r.Width, r.Height, 10f))
            {
                Color bg = hov ? Th.A(Th.Red, Th.IsDark ? 70 : 28) : Th.GhostBg;
                using (var br = new SolidBrush(bg)) g.FillPath(br, p);
                using (var pen = new Pen(Th.A(Th.Red, hov ? 230 : 150), 1.15f)) g.DrawPath(pen, p);
            }
            TC(g, text, r.X + r.Width / 2f, r.Y + (r.Height - 17f) / 2f, 13.2f, true, Th.Red);
        }

        void PrimaryMini(Graphics g, RectangleF r, string text, bool hov)
        {
            using (var p = Draw.RR(r.X, r.Y, r.Width, r.Height, 10f))
            using (var br = new LinearGradientBrush(new PointF(0, r.Y), new PointF(0, r.Y + r.Height), hov ? Th.PrimaryHover1 : Th.Primary1, hov ? Th.PrimaryHover2 : Th.Primary2))
                g.FillPath(br, p);
            TC(g, text, r.X + r.Width / 2f, r.Y + (r.Height - 17f) / 2f, 13.2f, true, Color.White);
        }

        // ------------------------------ 鼠标 / 标题栏拖动
        bool InLogClear(float lx, float ly) => lx >= 1028f && lx <= 1062f && ly >= 528f && ly <= 556f;

        protected override void OnMouseMove(MouseEventArgs e)
        {
            float lx = e.X / k, ly = e.Y / k;
            string ht = "";
            string[] ids; RectangleF[] rects;
            TitleBtnLayout(out ids, out rects);
            for (int i = 0; i < ids.Length; i++) if (rects[i].Contains(lx, ly)) { ht = ids[i]; break; }
            string ha = settingsOpen ? SettingsAct(lx, ly) : "";
            bool lc = !settingsOpen && InLogClear(lx, ly);
            bool interactive = ht.Length > 0 || lc || (ha.Length > 0 && ha != "close");
            Cursor = interactive ? Cursors.Hand : Cursors.Default;
            if (ht != hoverTitle || ha != hoverAct || lc != logClearHover)
            {
                hoverTitle = ht; hoverAct = ha; logClearHover = lc;
                Invalidate();
            }
            base.OnMouseMove(e);
        }
        protected override void OnMouseLeave(EventArgs e)
        {
            if (hoverTitle.Length > 0 || hoverAct.Length > 0 || logClearHover) { hoverTitle = ""; hoverAct = ""; logClearHover = false; Invalidate(); }
            base.OnMouseLeave(e);
        }
        protected override void OnMouseDown(MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                float lx = e.X / k, ly = e.Y / k;
                if (settingsOpen)
                {
                    SettingsClick(SettingsAct(lx, ly));
                    return;
                }
                string[] ids; RectangleF[] rects;
                TitleBtnLayout(out ids, out rects);
                for (int i = 0; i < ids.Length; i++)
                {
                    if (!rects[i].Contains(lx, ly)) continue;
                    if (ids[i] == "close")
                    {
                        if (closeToTray) HideToTray(); else ExitApp();
                    }
                    else if (ids[i] == "min")
                    {
                        if (minToTray) HideToTray(); else WindowState = FormWindowState.Minimized;
                    }
                    else if (ids[i] == "gear")
                    {
                        settingsOpen = !settingsOpen;
                        hoverAct = settingsOpen ? SettingsAct(lx, ly) : "";
                        Invalidate();
                    }
                    return;
                }
                if (InLogClear(lx, ly)) { logBox.Clear(); return; }
                if (ly < 72f) { ReleaseCapture(); SendMessage(Handle, 0xA1, 2, 0); return; }
            }
            base.OnMouseDown(e);
        }

        // ------------------------------ INI / IP
        void LoadIni()
        {
            try
            {
                if (!File.Exists(IniFile)) return;
                var kv = new Dictionary<string, string>();
                foreach (var raw in File.ReadAllLines(IniFile))
                {
                    string s = raw.Trim('\uFEFF', ' ', '\t', '\r');
                    int i = s.IndexOf('=');
                    if (i > 0) kv[s.Substring(0, i).Trim().ToLowerInvariant()] = s.Substring(i + 1).Trim();
                }
                if (kv.TryGetValue("theme", out string thm)) { thm = thm.ToLowerInvariant(); if (thm == "auto" || thm == "light" || thm == "dark") themeMode = thm; }
                if (kv.TryGetValue("showexit", out string shx) && shx == "1") showExit = true;
                if (kv.TryGetValue("closetray", out string clt) && clt == "0") closeToTray = false;
                if (kv.TryGetValue("mintray", out string mnt) && mnt == "1") minToTray = true;
                if (kv.TryGetValue("port", out string port) && port.Length > 0) portBox.Value = port;
                if (kv.TryGetValue("token", out string tk)) tokenBox.Value = tk;
                if (kv.TryGetValue("remember", out string rm) && rm == "1")
                {
                    remember.Checked = true;
                    if (kv.TryGetValue("pass", out string pb) && pb.Length > 0)
                    {
                        try { passBox.Value = Encoding.UTF8.GetString(Convert.FromBase64String(pb)); } catch { }
                    }
                    if (kv.TryGetValue("ip", out string ip)) pendingIp = ip;
                }
            }
            catch { }
        }

        void SaveIni()
        {
            if (shotMode) return;
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(IniFile));
                var sb = new StringBuilder();
                // 界面设置（始终保存，独立于"记住口令"）
                sb.AppendLine("theme=" + themeMode);
                sb.AppendLine("showexit=" + (showExit ? "1" : "0"));
                sb.AppendLine("closetray=" + (closeToTray ? "1" : "0"));
                sb.AppendLine("mintray=" + (minToTray ? "1" : "0"));
                if (remember.Checked)
                {
                    sb.AppendLine("ip=" + (CurIp() ?? ""));
                    sb.AppendLine("port=" + PortOr(8765));
                    sb.AppendLine("pass=" + Convert.ToBase64String(Encoding.UTF8.GetBytes(passBox.Value)));
                    sb.AppendLine("token=" + tokenBox.Value);
                    sb.AppendLine("remember=1");
                }
                else sb.AppendLine("remember=0");
                File.WriteAllText(IniFile, sb.ToString(), new UTF8Encoding(true));
            }
            catch { }
        }

        int PortOr(int def) => int.TryParse(portBox != null ? portBox.Value : "", out int p) && p >= 1 && p <= 65535 ? p : def;

        void RefreshIPs(bool keepCurrent)
        {
            string cur = keepCurrent ? CurIp() : pendingIp;
            var labels = new List<string>();
            rawIps.Clear();
            try
            {
                foreach (var ni in NetworkInterface.GetAllNetworkInterfaces())
                {
                    if (ni.OperationalStatus != OperationalStatus.Up) continue;
                    if (ni.NetworkInterfaceType == NetworkInterfaceType.Loopback) continue;
                    foreach (var ua in ni.GetIPProperties().UnicastAddresses)
                    {
                        if (ua.Address.AddressFamily != AddressFamily.InterNetwork) continue;
                        string ip = ua.Address.ToString();
                        if (ip.StartsWith("169.254.")) continue;
                        rawIps.Add(ip);
                        string nm = ni.Name ?? "";
                        if (nm.Length > 16) nm = nm.Substring(0, 16) + "…";
                        labels.Add(ip + "   ·   " + nm);
                    }
                }
            }
            catch { }
            if (labels.Count == 0)
            {
                rawIps.Add("127.0.0.1");
                labels.Add("127.0.0.1   ·   本机（无局域网网卡）");
            }
            int sel = 0;
            if (!string.IsNullOrEmpty(cur))
            {
                int idx = rawIps.IndexOf(cur);
                if (idx >= 0) sel = idx;
            }
            ipBox.SetItems(labels, sel);
            pendingIp = null;
        }

        string CurIp()
        {
            int i = ipBox != null ? ipBox.SelectedIndex : -1;
            return (i >= 0 && i < rawIps.Count) ? rawIps[i] : "";
        }

        // ------------------------------ 桥接进程
        public void StartFlow()
        {
            if (string.IsNullOrEmpty(CurIp())) { AddLog("没有可用的局域网 IP，请检查网卡连接"); return; }
            if (!int.TryParse(portBox.Value, out int port) || port < 1 || port > 65535)
            {
                AddLog("端口无效：请输入 1–65535 之间的数字");
                portBox.Inner.Focus();
                return;
            }
            SaveIni();
            StopBridge(true);
            if (!Engine.Ready)
            {
                using (var ov = new ExtractForm(this, k))
                {
                    ov.Show(this);
                    Application.DoEvents();
                    Engine.Ensure(p => { ov.SetP(p); Application.DoEvents(); });
                    ov.Close();
                }
            }
            Launch(CurIp(), port, passBox.Value, tokenBox.Value);
        }

        void Launch(string ip, int port, string pass, string token)
        {
            try
            {
                var psi = new ProcessStartInfo
                {
                    FileName = Engine.NodeExe,
                    WorkingDirectory = Engine.BridgeDir,
                    UseShellExecute = false,
                    CreateNoWindow = true,
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                    StandardOutputEncoding = Encoding.UTF8,
                    StandardErrorEncoding = Encoding.UTF8
                };
                psi.ArgumentList.Add(Engine.IndexJs);
                psi.ArgumentList.Add("--port"); psi.ArgumentList.Add(port.ToString());
                if (pass.Length > 0) { psi.ArgumentList.Add("--passphrase"); psi.ArgumentList.Add(pass); }
                if (token.Length > 0) { psi.ArgumentList.Add("--token"); psi.ArgumentList.Add(token); }

                Process p = new Process { StartInfo = psi, EnableRaisingEvents = true };
                p.OutputDataReceived += (s, e) => { if (e.Data != null) PostLog(e.Data); };
                p.ErrorDataReceived += (s, e) => { if (e.Data != null) PostLog(e.Data); };
                p.Exited += (s, e) =>
                {
                    try
                    {
                        BeginInvoke((Action)(() =>
                        {
                            if (bridge == p)
                            {
                                bridge = null; running = false; statusReady = false; gameConnected = false; clients = 0;
                                AddLog("桥接进程已退出");
                                UpdateUi();
                            }
                        }));
                    }
                    catch { }
                };
                p.Start();
                p.BeginOutputReadLine();
                p.BeginErrorReadLine();

                bridge = p; running = true; statusReady = false; gameConnected = false; hasPass = pass.Length > 0; clients = 0; portCur = port;
                if (qrBmp != null) { qrBmp.Dispose(); qrBmp = null; }
                qrBmp = Qr.Make(Payload(ip, port, token, pass), 232);
                qrHost = ip; qrPortText = port.ToString(); qrPassLen = pass.Length;

                AddLog("桥接已启动 · 端口 " + port + " · 已生成配对二维码（" + ip + "）");
                if (pass.Length == 0) AddLog("提示：未填写口令，将由平板 App 连接后填写");
                UpdateUi();
            }
            catch (Exception ex)
            {
                AddLog("启动失败：" + ex.Message);
            }
        }

        void StopBridge(bool silent = false)
        {
            Process p = bridge;
            bridge = null;
            if (p != null)
            {
                try { if (!p.HasExited) p.Kill(true); } catch { }
                try { p.WaitForExit(800); } catch { }
            }
            if (running)
            {
                running = false; statusReady = false; gameConnected = false; clients = 0;
                if (!silent) AddLog("桥接已停止");
                UpdateUi();
            }
        }

        void UpdateUi()
        {
            stopBtn.Enabled = running;
            stopBtn.Invalidate();
            Invalidate();
        }

        async void OnPollTick(object s, EventArgs e)
        {
            if (themeMode == "auto" && !shotMode && ++themePollTick >= 2) { themePollTick = 0; ResolveTheme(); }   // 兜底：轮询系统主题
            if (!running || bridge == null || polling) return;
            polling = true;
            try
            {
                string body = await http.GetStringAsync("http://127.0.0.1:" + portCur + "/status");
                if (running)
                {
                    bool gc = Regex.IsMatch(body, "\"gameConnected\"\\s*:\\s*true");
                    bool hp = Regex.IsMatch(body, "\"hasPassphrase\"\\s*:\\s*true");
                    int cl = 0;
                    var m = Regex.Match(body, "\"clients\"\\s*:\\s*(\\d+)");
                    if (m.Success) int.TryParse(m.Groups[1].Value, out cl);
                    if (!statusReady || gc != gameConnected || hp != hasPass || cl != clients)
                    {
                        statusReady = true; gameConnected = gc; hasPass = hp; clients = cl;
                        Invalidate();
                    }
                }
            }
            catch { }
            polling = false;
        }

        void PostLog(string line)
        {
            try { BeginInvoke((Action)(() => AddLog(line))); } catch { }
        }

        void AddLog(string line)
        {
            if (logBox == null || logBox.IsDisposed) return;
            if (logBox.TextLength > 14000) logBox.Clear();
            logBox.AppendText(DateTime.Now.ToString("HH:mm:ss") + "  " + line + "\r\n");
            logBox.SelectionStart = logBox.TextLength;
            logBox.ScrollToCaret();
        }

        void Firewall()
        {
            try
            {
                var psi = new ProcessStartInfo("cmd.exe",
                    "/c netsh advfirewall firewall delete rule name=\"VerseMFD Bridge 8765\" >nul 2>&1 & netsh advfirewall firewall add rule name=\"VerseMFD Bridge 8765\" dir=in action=allow protocol=TCP localport=8765 profile=any")
                { Verb = "runas", WindowStyle = ProcessWindowStyle.Hidden, UseShellExecute = true };
                Process p = Process.Start(psi);
                AddLog("已请求管理员权限放行 TCP 8765 …");
                Task.Run(async () =>
                {
                    try
                    {
                        await p.WaitForExitAsync();
                        int code = p.ExitCode;
                        BeginInvoke((Action)(() => AddLog(code == 0 ? "防火墙规则已添加：TCP 8765 已放行" : "防火墙规则添加未完成（退出码 " + code + "）")));
                    }
                    catch { }
                });
            }
            catch (Exception ex) { AddLog("需要管理员权限：" + ex.Message); }
        }

        public void ShotShutdown() { StopBridge(true); }

        // 离屏截图模式初始化（不写 INI、不显示托盘；theme=null 不改主题）
        public void ShotInit(bool openSettings, string theme)
        {
            shotMode = true;
            if (tray != null) tray.Visible = false;
            if (theme != null) themeMode = theme;
            ResolveTheme(true);
            settingsOpen = openSettings;
            Invalidate(true);
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (!shotMode && !reallyExit && closeToTray && e.CloseReason == CloseReason.UserClosing)
            {
                // 默认：退出按钮只是隐藏到托盘（最小化），桥接继续运行
                e.Cancel = true;
                HideToTray();
                return;
            }
            try { SaveIni(); } catch { }
            StopBridge(true);
            try { if (tray != null) { tray.Visible = false; tray.Dispose(); tray = null; } } catch { }
            base.OnFormClosing(e);
        }

        // json 转义 + 配对载荷（与 bridge/index.js pairingPayload 结构一致）
        public static string Js(string s)
        {
            var sb = new StringBuilder();
            if (s == null) return "";
            foreach (char ch in s)
            {
                switch (ch)
                {
                    case '\\': sb.Append("\\\\"); break;
                    case '"': sb.Append("\\\""); break;
                    case '\n': sb.Append("\\n"); break;
                    case '\r': sb.Append("\\r"); break;
                    case '\t': sb.Append("\\t"); break;
                    default:
                        if (ch < 32) sb.Append("\\u" + ((int)ch).ToString("x4"));
                        else sb.Append(ch);
                        break;
                }
            }
            return sb.ToString();
        }
        public static string Payload(string host, int port, string token, string pass)
            => "{\"v\":1,\"host\":\"" + Js(host) + "\",\"port\":" + port + ",\"token\":\"" + Js(token) + "\",\"pass\":\"" + Js(pass) + "\"}";
    }

    // ------------------------------------------------------------------ 托盘右键菜单（跟随主题）
    class TrayMenuRenderer : ToolStripProfessionalRenderer
    {
        public TrayMenuRenderer() { RoundedEdges = false; }
        protected override void OnRenderToolStripBackground(ToolStripRenderEventArgs e)
        {
            using (var br = new SolidBrush(Th.SettingsBg)) e.Graphics.FillRectangle(br, e.AffectedBounds);
        }
        protected override void OnRenderToolStripBorder(ToolStripRenderEventArgs e)
        {
            using (var pen = new Pen(Th.SettingsBorder)) e.Graphics.DrawRectangle(pen, 0, 0, e.ToolStrip.Width - 1, e.ToolStrip.Height - 1);
        }
        protected override void OnRenderMenuItemBackground(ToolStripItemRenderEventArgs e)
        {
            if (!e.Item.Selected) return;
            using (var br = new SolidBrush(Th.RowHover)) e.Graphics.FillRectangle(br, new Rectangle(2, 0, e.Item.Width - 4, e.Item.Height));
        }
        protected override void OnRenderItemText(ToolStripItemTextRenderEventArgs e)
        {
            e.TextColor = Th.Text;
            base.OnRenderItemText(e);
        }
        protected override void OnRenderSeparator(ToolStripSeparatorRenderEventArgs e)
        {
            using (var pen = new Pen(Th.CardBorder)) e.Graphics.DrawLine(pen, 8, e.Item.Height / 2, e.Item.Width - 8, e.Item.Height / 2);
        }
    }

    // ------------------------------------------------------------------ 自检模式（--selftest <报告文件>）
    static class SelfTest
    {
        public static async Task Run(string outFile)
        {
            var sb = new StringBuilder();
            try
            {
                var sw = Stopwatch.StartNew();
                bool had = Engine.Ready;
                Engine.Ensure(null);
                sb.AppendLine("extract=" + (had ? "cached" : "fresh") + " " + sw.ElapsedMilliseconds + "ms ready=" + Engine.Ready
                              + " node=" + File.Exists(Engine.NodeExe) + " index=" + File.Exists(Engine.IndexJs)
                              + " root=" + Engine.Root);

                using (var qr = Qr.Make(MainForm.Payload("192.168.1.10", 8765, "", "test-pass"), 232))
                    sb.AppendLine("qr=" + qr.Width + "x" + qr.Height);

                var psi = new ProcessStartInfo
                {
                    FileName = Engine.NodeExe, WorkingDirectory = Engine.BridgeDir,
                    UseShellExecute = false, CreateNoWindow = true,
                    RedirectStandardOutput = true, RedirectStandardError = true,
                    StandardOutputEncoding = Encoding.UTF8, StandardErrorEncoding = Encoding.UTF8
                };
                psi.ArgumentList.Add(Engine.IndexJs);
                psi.ArgumentList.Add("--port"); psi.ArgumentList.Add("18765");
                psi.ArgumentList.Add("--passphrase"); psi.ArgumentList.Add("selftest-pass");
                var p = new Process { StartInfo = psi };
                var so = new StringBuilder(); var se = new StringBuilder();
                p.OutputDataReceived += (s, e) => { if (e.Data != null) lock (so) so.AppendLine(e.Data); };
                p.ErrorDataReceived += (s, e) => { if (e.Data != null) lock (se) se.AppendLine(e.Data); };
                p.Start();
                p.BeginOutputReadLine();
                p.BeginErrorReadLine();
                string status = null, pair = null;
                using (var http = new HttpClient { Timeout = TimeSpan.FromMilliseconds(1200) })
                {
                    for (int i = 0; i < 40 && !p.HasExited; i++)
                    {
                        await Task.Delay(400);
                        try
                        {
                            status = await http.GetStringAsync("http://127.0.0.1:18765/status");
                            pair = await http.GetStringAsync("http://127.0.0.1:18765/pair.json");
                            break;
                        }
                        catch { }
                    }
                }
                sb.AppendLine("status=" + (status ?? "(timeout)"));
                sb.AppendLine("pair=" + (pair ?? "(timeout)"));
                try { p.Kill(true); } catch { }
                try { File.Delete(Path.Combine(Engine.BridgeDir, "bridge-config.json")); } catch { }
                string o = so.ToString().Trim().Replace("\r", "").Replace("\n", " | ");
                if (o.Length > 700) o = o.Substring(0, 700) + "…";
                string er = se.ToString().Trim().Replace("\r", "").Replace("\n", " | ");
                sb.AppendLine("stdout=" + o);
                sb.AppendLine("stderr=" + er);
            }
            catch (Exception ex) { sb.AppendLine("EX " + ex); }
            File.WriteAllText(outFile, sb.ToString(), new UTF8Encoding(false));
        }
    }

    // ------------------------------------------------------------------ 入口
    static class Program
    {
        [STAThread]
        static void Main(string[] args)
        {
            if (args.Length >= 2 && args[0] == "--selftest")
            {
                SelfTest.Run(args[1]).GetAwaiter().GetResult();
                return;
            }
            if (args.Length >= 2 && args[0] == "--shot")
            {
                ApplicationConfiguration.Initialize();
                bool run = Array.IndexOf(args, "--run") >= 0;
                bool setOpen = Array.IndexOf(args, "--settings") >= 0;
                string th = null;
                for (int i = 0; i < args.Length; i++)
                {
                    if (args[i] == "--light") th = "light";
                    else if (args[i] == "--dark") th = "dark";
                    else if (args[i] == "--theme" && i + 1 < args.Length) th = args[i + 1];
                }
                var f = new MainForm();
                f.ShotInit(false, th);
                f.Show();
                Application.DoEvents();
                f.ShotInit(setOpen, th);
                Application.DoEvents();
                if (run)
                {
                    f.StartFlow();
                    var sw = Stopwatch.StartNew();
                    while (sw.ElapsedMilliseconds < 5000) { Application.DoEvents(); Thread.Sleep(20); }
                }
                else { for (int i = 0; i < 24; i++) { Application.DoEvents(); Thread.Sleep(15); } }
                using (var bmp = new Bitmap(f.Width, f.Height))
                {
                    f.DrawToBitmap(bmp, new Rectangle(0, 0, f.Width, f.Height));
                    bmp.Save(args[1], ImageFormat.Png);
                }
                f.ShotShutdown();
                f.Close();
                return;
            }
            ApplicationConfiguration.Initialize();
            Application.Run(new MainForm());
        }
    }
}
