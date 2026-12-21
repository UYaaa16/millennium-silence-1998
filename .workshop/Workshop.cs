using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Drawing.Text;
using System.IO;

// Steam Workshop description images (1200 px wide) built only from real photos:
// red duotone, scanlines, film grain, torn-signal glitch, HUD brackets / timestamps (Y2K C4ISR look).
public static class WS
{
    const string SERIF_B = "Noto Serif SC Black";
    const string SERIF = "Noto Serif SC";
    const string SANS = "Microsoft YaHei";
    const string MONO = "Bahnschrift";

    static readonly Color Ink = Color.FromArgb(9, 6, 7);
    static readonly Color Paper = Color.FromArgb(246, 236, 226);
    static readonly Color Red = Color.FromArgb(214, 38, 34);
    static readonly Color RedHot = Color.FromArgb(255, 72, 56);
    static readonly Color RedDim = Color.FromArgb(120, 20, 20);
    static readonly Color Gold = Color.FromArgb(232, 184, 110);

    public static string Ph, Ph2, Out;
    // English plates for the English Workshop page: same art, English copy, saved as *_en.jpg
    public static bool En;
    static string L(string zh, string en) { return En ? en : zh; }

    static string P(string name)
    {
        string a = Path.Combine(Ph, name); if (File.Exists(a)) return a;
        return Path.Combine(Ph2, name);
    }

    // ---------- photo processing ----------
    static void Cover(Graphics g, Image img, RectangleF dst, float fx, float fy, float zoom)
    {
        float s = Math.Max(dst.Width / img.Width, dst.Height / img.Height) * zoom;
        float sw = dst.Width / s, sh = dst.Height / s;
        float sx = Math.Max(0, Math.Min(img.Width - sw, fx * img.Width - sw / 2));
        float sy = Math.Max(0, Math.Min(img.Height - sh, fy * img.Height - sh / 2));
        g.DrawImage(img, dst, new RectangleF(sx, sy, sw, sh), GraphicsUnit.Pixel);
    }

    // tone: 0 red, 1 blue (old-UI tile)
    static Bitmap Duo(string file, int w, int h, float fx, float fy, float zoom, float keep, float con, float bri, int tone, int seed, bool torn)
    {
        var b = new Bitmap(w, h, PixelFormat.Format32bppArgb);
        using (var g = Graphics.FromImage(b))
        using (var img = Image.FromFile(P(file)))
        {
            g.InterpolationMode = InterpolationMode.HighQualityBicubic; g.PixelOffsetMode = PixelOffsetMode.HighQuality;
            Cover(g, img, new RectangleF(0, 0, w, h), fx, fy, zoom);
        }
        float[][] stops = tone == 0
            ? new[] { new[] { 0f, 8, 4, 6 }, new[] { 0.38f, 92, 12, 16 }, new[] { 0.66f, 206, 44, 36 }, new[] { 0.86f, 248, 150, 110 }, new[] { 1f, 255, 238, 222 } }
            : new[] { new[] { 0f, 4, 8, 16 }, new[] { 0.38f, 14, 42, 96 }, new[] { 0.66f, 44, 120, 210 }, new[] { 0.86f, 150, 200, 246 }, new[] { 1f, 232, 244, 255 } };
        var rect = new Rectangle(0, 0, w, h);
        var d = b.LockBits(rect, ImageLockMode.ReadWrite, PixelFormat.Format32bppArgb);
        int st = d.Stride, n = st * h; var px = new byte[n];
        System.Runtime.InteropServices.Marshal.Copy(d.Scan0, px, 0, n);
        var rnd = new Random(seed);
        for (int i = 0; i < n; i += 4)
        {
            float B = px[i], G = px[i + 1], R = px[i + 2];
            float l = (0.299f * R + 0.587f * G + 0.114f * B) / 255f;
            l = (l - 0.5f) * con + 0.5f + bri; l = Math.Max(0, Math.Min(1, l));
            float r = 0, gg = 0, bb = 0;
            for (int k = 1; k < stops.Length; k++)
                if (l <= stops[k][0]) { float t = (l - stops[k - 1][0]) / (stops[k][0] - stops[k - 1][0]); r = stops[k - 1][1] + (stops[k][1] - stops[k - 1][1]) * t; gg = stops[k - 1][2] + (stops[k][2] - stops[k - 1][2]) * t; bb = stops[k - 1][3] + (stops[k][3] - stops[k - 1][3]) * t; break; }
            // keep a little of the real photo colour so subjects stay readable
            float lr = (R - 128) * con + 128 + bri * 255, lg = (G - 128) * con + 128 + bri * 255, lb = (B - 128) * con + 128 + bri * 255;
            r = r + (lr - r) * keep; gg = gg + (lg - gg) * keep; bb = bb + (lb - bb) * keep;
            int v = rnd.Next(-14, 15);
            px[i + 2] = Cl(r + v); px[i + 1] = Cl(gg + v); px[i] = Cl(bb + v);
        }
        if (torn)
        {
            var src = (byte[])px.Clone(); int y = 0;
            while (y < h)
            {
                int bh = rnd.Next(3, 16); bool t = rnd.NextDouble() < 0.13;
                int sh = t ? rnd.Next(-22, 23) : 0, rs = t ? sh + rnd.Next(5, 11) : 3;
                for (int yy = y; yy < Math.Min(h, y + bh); yy++)
                    for (int x = 0; x < w; x++)
                    {
                        int sx = Math.Max(0, Math.Min(w - 1, x - sh)), rx = Math.Max(0, Math.Min(w - 1, x - rs)), o = yy * st + x * 4;
                        px[o] = src[yy * st + sx * 4]; px[o + 1] = src[yy * st + sx * 4 + 1]; px[o + 2] = src[yy * st + rx * 4 + 2];
                    }
                y += bh;
            }
        }
        System.Runtime.InteropServices.Marshal.Copy(px, 0, d.Scan0, n);
        b.UnlockBits(d);
        return b;
    }
    static byte Cl(float v) { return (byte)(v < 0 ? 0 : v > 255 ? 255 : v); }

    // ---------- overlays ----------
    static Bitmap Canvas(int w, int h, out Graphics g)
    {
        var bmp = new Bitmap(w, h, PixelFormat.Format32bppArgb);
        g = Graphics.FromImage(bmp);
        g.SmoothingMode = SmoothingMode.AntiAlias; g.InterpolationMode = InterpolationMode.HighQualityBicubic;
        g.PixelOffsetMode = PixelOffsetMode.HighQuality; g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;
        g.Clear(Ink);
        return bmp;
    }
    static void VGrad(Graphics g, RectangleF r, Color a, Color b) { using (var br = new LinearGradientBrush(new PointF(0, r.Top - 1), new PointF(0, r.Bottom + 1), a, b)) g.FillRectangle(br, r); }
    static void HGrad(Graphics g, RectangleF r, Color a, Color b) { using (var br = new LinearGradientBrush(new PointF(r.Left - 1, 0), new PointF(r.Right + 1, 0), a, b)) g.FillRectangle(br, r); }
    static void Scan(Graphics g, RectangleF r, int alpha) { using (var p = new Pen(Color.FromArgb(alpha, 0, 0, 0), 1)) for (float y = r.Top; y < r.Bottom; y += 3) g.DrawLine(p, r.Left, y, r.Right, y); }
    static void Vignette(Graphics g, RectangleF r, int alpha)
    {
        using (var gp = new GraphicsPath())
        {
            gp.AddEllipse(r.X - r.Width * 0.25f, r.Y - r.Height * 0.4f, r.Width * 1.5f, r.Height * 1.8f);
            using (var pb = new PathGradientBrush(gp)) { pb.CenterColor = Color.FromArgb(0, 0, 0, 0); pb.SurroundColors = new[] { Color.FromArgb(alpha, 0, 0, 0) }; pb.FocusScales = new PointF(0.55f, 0.45f); g.FillRectangle(pb, r); }
        }
    }
    static void Grid(Graphics g, RectangleF r, float step, int alpha)
    {
        using (var p = new Pen(Color.FromArgb(alpha, 255, 90, 70), 1))
        {
            for (float x = r.Left; x < r.Right; x += step) g.DrawLine(p, x, r.Top, x, r.Bottom);
            for (float y = r.Top; y < r.Bottom; y += step) g.DrawLine(p, r.Left, y, r.Right, y);
        }
    }
    static void GlitchBars(Graphics g, RectangleF r, int seed, int count)
    {
        var rnd = new Random(seed);
        Color[] cols = { Color.FromArgb(170, 240, 46, 40), Color.FromArgb(120, 70, 210, 240), Color.FromArgb(130, 250, 238, 228) };
        for (int i = 0; i < count; i++)
            using (var b = new SolidBrush(cols[rnd.Next(cols.Length)]))
                g.FillRectangle(b, r.X + rnd.Next(0, (int)r.Width - 60), r.Y + rnd.Next(0, (int)r.Height), rnd.Next(30, 200), rnd.Next(2, 6));
    }
    static void Brackets(Graphics g, RectangleF r, float len, Color c, float w)
    {
        using (var p = new Pen(c, w))
        {
            g.DrawLines(p, new[] { new PointF(r.X, r.Y + len), new PointF(r.X, r.Y), new PointF(r.X + len, r.Y) });
            g.DrawLines(p, new[] { new PointF(r.Right - len, r.Y), new PointF(r.Right, r.Y), new PointF(r.Right, r.Y + len) });
            g.DrawLines(p, new[] { new PointF(r.X, r.Bottom - len), new PointF(r.X, r.Bottom), new PointF(r.X + len, r.Bottom) });
            g.DrawLines(p, new[] { new PointF(r.Right - len, r.Bottom), new PointF(r.Right, r.Bottom), new PointF(r.Right, r.Bottom - len) });
        }
    }
    static void Rec(Graphics g, float x, float y, string label)
    {
        using (var b = new SolidBrush(RedHot)) g.FillEllipse(b, x, y + 3, 11, 11);
        T(g, label, MONO, FontStyle.Bold, 15, 2, x + 18, y, Color.FromArgb(235, Paper), false);
    }

    // ---------- text ----------
    static GraphicsPath TextPath(Graphics g, string s, string fam, FontStyle st, float px, float tracking, float x, float y, StringAlignment al)
    {
        var gp = new GraphicsPath(FillMode.Winding); // Winding: overlapping CJK stroke contours must not cancel into holes
        using (var ff = new FontFamily(fam))
        using (var f = new Font(ff, px, st, GraphicsUnit.Pixel))
        {
            var fmt = StringFormat.GenericTypographic; float cx = 0;
            var parts = new List<KeyValuePair<float, string>>();
            foreach (char c in s)
            {
                string cs = c.ToString(); parts.Add(new KeyValuePair<float, string>(cx, cs));
                float w = c == ' ' ? px * 0.32f : g.MeasureString(cs, f, PointF.Empty, fmt).Width; cx += w + tracking;
            }
            cx -= tracking;
            float ox = al == StringAlignment.Center ? x - cx / 2 : al == StringAlignment.Far ? x - cx : x;
            foreach (var kv in parts) gp.AddString(kv.Value, ff, (int)st, px, new PointF(ox + kv.Key, y), fmt);
        }
        return gp;
    }
    static RectangleF T(Graphics g, string s, string fam, FontStyle st, float px, float tr, float x, float y, Color c, bool shadow = true, StringAlignment al = StringAlignment.Near)
    {
        using (var gp = TextPath(g, s, fam, st, px, tr, x, y, al))
        {
            if (shadow) using (var m = new Matrix()) using (var sp = (GraphicsPath)gp.Clone()) { m.Translate(0, Math.Max(2, px / 20)); sp.Transform(m); using (var b = new SolidBrush(Color.FromArgb(190, 0, 0, 0))) g.FillPath(b, sp); }
            using (var b = new SolidBrush(c)) g.FillPath(b, gp);
            return gp.GetBounds();
        }
    }
    static RectangleF GlitchTitle(Graphics g, string s, float px, float tr, float x, float y, StringAlignment al = StringAlignment.Near, int cuts = 0)
    {
        using (var gp = TextPath(g, s, SERIF_B, FontStyle.Regular, px, tr, x, y, al))
        {
            var bb = gp.GetBounds();
            Action<float, float, Color> fill = (dx, dy, c) => { using (var m = new Matrix()) using (var p2 = (GraphicsPath)gp.Clone()) { m.Translate(dx, dy); p2.Transform(m); using (var b = new SolidBrush(c)) g.FillPath(b, p2); } };
            fill(0, px / 16, Color.FromArgb(200, 0, 0, 0));
            fill(-px / 30, 0, Color.FromArgb(150, 50, 210, 240));
            fill(px / 30, 0, Color.FromArgb(190, 240, 40, 36));
            using (var br = new LinearGradientBrush(new PointF(0, bb.Top), new PointF(0, bb.Bottom), Color.FromArgb(255, 255, 250, 244), Color.FromArgb(255, 246, 206, 190))) g.FillPath(br, gp);
            // horizontal slice cuts through the title (signal tearing)
            var rnd = new Random(s.Length * 31 + (int)px);
            for (int i = 0; i < cuts; i++)
            {
                float yy = bb.Top + bb.Height * (0.3f + 0.45f * (float)rnd.NextDouble()), hh = 2;
                using (var b = new SolidBrush(Color.FromArgb(150, Ink))) g.FillRectangle(b, bb.Left - 4, yy, bb.Width + 8, hh);
            }
            return bb;
        }
    }
    static void Para(Graphics g, string s, float px, float x, float y, float w, Color c)
    {
        using (var f = new Font(SANS, px, FontStyle.Regular, GraphicsUnit.Pixel))
        using (var b = new SolidBrush(c)) g.DrawString(s, f, b, new RectangleF(x, y, w, 400));
    }
    static void Chip(Graphics g, string s, float x, float y, bool hot)
    {
        using (var f = new Font(SANS, 17, FontStyle.Bold, GraphicsUnit.Pixel))
        {
            var sz = g.MeasureString(s, f); var r = new RectangleF(x, y, sz.Width + 22, 32);
            using (var b = new SolidBrush(hot ? Color.FromArgb(230, Red) : Color.FromArgb(170, 20, 8, 10))) g.FillRectangle(b, r);
            using (var p = new Pen(Color.FromArgb(200, RedHot), 1)) g.DrawRectangle(p, r.X, r.Y, r.Width, r.Height);
            using (var b = new SolidBrush(Paper)) g.DrawString(s, f, b, x + 11, y + 5);
        }
    }
    static float ChipW(Graphics g, string s) { using (var f = new Font(SANS, 17, FontStyle.Bold, GraphicsUnit.Pixel)) return g.MeasureString(s, f).Width + 22; }

    // top/bottom HUD hairlines on every plate
    static void Frame(Graphics g, int w, int h, string left, string right)
    {
        using (var p = new Pen(Color.FromArgb(150, RedHot), 1)) { g.DrawRectangle(p, 10, 10, w - 21, h - 21); }
        Brackets(g, new RectangleF(10, 10, w - 21, h - 21), 22, Color.FromArgb(255, RedHot), 3);
        if (left != null) T(g, left, MONO, FontStyle.Bold, 13, 2, 26, h - 32, Color.FromArgb(200, Paper), false);
        if (right != null) T(g, right, MONO, FontStyle.Bold, 13, 2, w - 26, h - 32, Color.FromArgb(200, Paper), false, StringAlignment.Far);
    }
    static void Spectrum(Graphics g, RectangleF r, int seed)
    {
        var rnd = new Random(seed); int bars = (int)(r.Width / 7);
        for (int i = 0; i < bars; i++)
        {
            float hv = (float)Math.Pow(rnd.NextDouble(), 2.2) * r.Height;
            // a jammed band: every bar in the middle third pinned to full noise
            if (i > bars * 0.42 && i < bars * 0.62) hv = r.Height * (0.75f + 0.25f * (float)rnd.NextDouble());
            using (var b = new SolidBrush(Color.FromArgb(i > bars * 0.42 && i < bars * 0.62 ? 230 : 150, i > bars * 0.42 && i < bars * 0.62 ? RedHot : Red)))
                g.FillRectangle(b, r.X + i * 7, r.Bottom - hv, 4, hv);
        }
        using (var p = new Pen(Color.FromArgb(160, Paper), 1)) g.DrawLine(p, r.X, r.Bottom + 2, r.Right, r.Bottom + 2);
    }

    static void Save(Bitmap bmp, string name, long q = 88)
    {
        var enc = Array.Find(ImageCodecInfo.GetImageEncoders(), e => e.MimeType == "image/jpeg");
        var ep = new EncoderParameters(1); ep.Param[0] = new EncoderParameter(System.Drawing.Imaging.Encoder.Quality, q);
        bmp.Save(Path.Combine(Out, En ? name.Replace(".jpg", "_en.jpg") : name), enc, ep);
    }

    // ---------- plates ----------
    public static void Hero()
    {
        int w = 1200, h = 620; Graphics g; var bmp = Canvas(w, h, out g);
        using (var ph = Duo("tiananmen_dusk.jpg", w, h, 0.58f, 0.46f, 1.0f, 0.22f, 1.18f, -0.02f, 0, 7, false)) g.DrawImage(ph, 0, 0);
        HGrad(g, new RectangleF(0, 0, 760, h), Color.FromArgb(235, 6, 3, 4), Color.FromArgb(0, 6, 3, 4));
        VGrad(g, new RectangleF(0, h - 200, w, 200), Color.FromArgb(0, 0, 0, 0), Color.FromArgb(200, 0, 0, 0));
        Vignette(g, new RectangleF(0, 0, w, h), 150);
        Grid(g, new RectangleF(760, 60, 420, 420), 42, 22);
        Scan(g, new RectangleF(0, 0, w, h), 46);
        GlitchBars(g, new RectangleF(640, 80, 540, 420), 11, 9);

        T(g, L("MILLENNIUM SILENCE 1998  //  HOI4 MODERN SCENARIO", "HEARTS OF IRON IV  //  MODERN SCENARIO MOD"), MONO, FontStyle.Bold, 17, 3, 62, 70, Color.FromArgb(255, RedHot));
        if (En)
        {
            var tb = GlitchTitle(g, "MILLENNIUM SILENCE", 62, 1, 54, 124);
            T(g, "1998", MONO, FontStyle.Bold, 56, 4, tb.Right + 24, tb.Bottom - 54, Color.FromArgb(255, RedHot));
            T(g, "FULL-SPECTRUM JAMMING", SERIF, FontStyle.Bold, 40, 3, 60, 270, Paper);
            T(g, "千禧静默  ·  全频带阻塞干扰", SERIF, FontStyle.Bold, 21, 6, 62, 340, Color.FromArgb(220, Gold));
        }
        else
        {
            var tb = GlitchTitle(g, "千禧静默", 136, 10, 54, 100);
            T(g, "1998", MONO, FontStyle.Bold, 64, 4, tb.Right + 22, tb.Bottom - 70, Color.FromArgb(255, RedHot));
            T(g, "全频带阻塞干扰", SERIF, FontStyle.Bold, 48, 10, 60, 290, Paper);
            T(g, "FULL-SPECTRUM JAMMING", MONO, FontStyle.Bold, 20, 8, 62, 356, Color.FromArgb(220, Gold));
        }
        using (var b = new SolidBrush(RedHot)) g.FillRectangle(b, 62, 396, 70, 4);
        using (var b = new SolidBrush(Color.FromArgb(110, RedHot))) g.FillRectangle(b, 140, 397, 420, 2);
        Para(g, L("改编自刘慈欣小说《全频带阻塞干扰》\n1998 年 1 月 1 日开局 · 2001 年第一次大战爆发\n主线剧情至 2018 年收束 · 科技树延伸至 2020 年",
            "Based on Liu Cixin's novella \"Full-Spectrum Jamming\"\nStarts 1 January 1998 · the first great war breaks out in 2001\nStoryline runs to 2018 · tech tree reaches 2020"), 21, 60, 412, 640, Color.FromArgb(235, Paper));
        string[] chips = En ? new[] { "Three-act story", "1:1 China", "Modern forces", "State machine", "Great powers" } : new[] { "三幕主线", "1:1 中国", "现代三军", "国家机器", "列强棋局" };
        float cx = 62; for (int i = 0; i < chips.Length; i++) { Chip(g, chips[i], cx, 522, i == 0); cx += ChipW(g, chips[i]) + 10; }

        using (var b = new SolidBrush(Color.FromArgb(185, 8, 4, 6))) g.FillRectangle(b, w - 246, 26, 226, 78);
        Rec(g, w - 230, 34, "REC  CAM-01");
        T(g, "1998-01-01  00:00:00", MONO, FontStyle.Bold, 15, 2, w - 34, 60, Color.FromArgb(220, Paper), false, StringAlignment.Far);
        T(g, "N39°54'  E116°23'", MONO, FontStyle.Bold, 13, 2, w - 34, 82, Color.FromArgb(170, Paper), false, StringAlignment.Far);
        Spectrum(g, new RectangleF(w - 380, h - 120, 340, 60), 5);
        var jb = T(g, "JAMMED", MONO, FontStyle.Bold, 13, 2, w - 40, h - 52, Color.FromArgb(230, RedHot), false, StringAlignment.Far);
        for (int i = 0; i < 5; i++)
            using (var b = new SolidBrush(i < 3 ? RedHot : Color.FromArgb(80, Paper))) g.FillRectangle(b, jb.Left - 16 - (5 - i) * 11, jb.Top, 7, jb.Height);
        T(g, "SIGNAL", MONO, FontStyle.Bold, 13, 2, jb.Left - 16 - 5 * 11 - 12, h - 52, Color.FromArgb(230, RedHot), false, StringAlignment.Far);
        Frame(g, w, h, "STEAM WORKSHOP 3847746721", null);
        Save(bmp, "ms98_ws_hero.jpg"); g.Dispose(); bmp.Dispose();
    }

    public static void Section(int idx, string zh, string en, string enTitle, string photo, float fx, float fy, float zoom)
    {
        int w = 1200, h = 128; Graphics g; var bmp = Canvas(w, h, out g);
        using (var ph = Duo(photo, 760, h, fx, fy, zoom, 0.12f, 1.25f, -0.06f, 0, idx, true)) g.DrawImage(ph, w - 760, 0);
        HGrad(g, new RectangleF(w - 760, 0, 380, h), Color.FromArgb(255, Ink), Color.FromArgb(0, Ink));
        Scan(g, new RectangleF(0, 0, w, h), 50);
        Grid(g, new RectangleF(0, 0, 440, h), 16, 14);
        using (var b = new SolidBrush(Red)) g.FillRectangle(b, 0, 0, 12, h);
        using (var b = new SolidBrush(Color.FromArgb(90, Red))) g.FillRectangle(b, 16, 0, 4, h);
        T(g, idx.ToString("00"), MONO, FontStyle.Bold, 76, 2, 40, 18, RedHot);
        using (var p = new Pen(Color.FromArgb(200, RedHot), 2)) g.DrawLine(p, 148, 26, 148, h - 26);
        if (En)
        {
            T(g, enTitle, SERIF_B, FontStyle.Regular, 44, 2, 170, 22, Paper);
            T(g, zh + "  //  MILLENNIUM SILENCE 1998", SANS, FontStyle.Bold, 15, 4, 173, 86, Color.FromArgb(230, Gold), false);
        }
        else
        {
            T(g, zh, SERIF_B, FontStyle.Regular, 46, 6, 170, 20, Paper);
            T(g, en, MONO, FontStyle.Bold, 15, 5, 173, 86, Color.FromArgb(230, Gold), false);
        }
        // tick ruler along the bottom
        using (var p = new Pen(Color.FromArgb(150, RedHot), 1))
        {
            g.DrawLine(p, 160, h - 12, w - 30, h - 12);
            for (int x = 160; x < w - 30; x += 20) g.DrawLine(p, x, h - 12, x, h - (x % 100 == 0 ? 20 : 16));
        }
        using (var b = new SolidBrush(Color.FromArgb(200, 8, 4, 6))) g.FillRectangle(b, w - 130, 10, 112, 48);
        T(g, "SEC " + idx.ToString("00") + " / 05", MONO, FontStyle.Bold, 13, 3, w - 30, 18, Color.FromArgb(210, Paper), false, StringAlignment.Far);
        using (var b = new SolidBrush(RedHot)) for (int i = 0; i < 3; i++) g.FillRectangle(b, w - 30 - 64 + i * 14, 40, 8, 8);
        Save(bmp, "ms98_ws_sec" + idx.ToString("00") + ".jpg"); g.Dispose(); bmp.Dispose();
    }

    public class Pan { public string File, Tag; public float Fx, Fy, Zoom; public bool Torn; public Pan(string f, string t, float fx, float fy, float z, bool torn = false) { File = f; Tag = t; Fx = fx; Fy = fy; Zoom = z; Torn = torn; } }

    public static void Card(string name, string kicker, string title, string sub, string[] bullets, Pan[] pans, string cam, string stamp)
    {
        int w = 1200, h = 470; Graphics g; var bmp = Canvas(w, h, out g);
        var rnd = new Random(name.Length * 13);
        if (pans.Length == 1)
        {
            var p0 = pans[0];
            using (var ph = Duo(p0.File, w, h, p0.Fx, p0.Fy, p0.Zoom, 0.25f, 1.15f, -0.02f, 0, 3, p0.Torn)) g.DrawImage(ph, 0, 0);
            HGrad(g, new RectangleF(0, 0, 720, h), Color.FromArgb(240, 6, 3, 4), Color.FromArgb(0, 6, 3, 4));
            Vignette(g, new RectangleF(0, 0, w, h), 140);
            Grid(g, new RectangleF(640, 40, 520, 390), 40, 20);
            VGrad(g, new RectangleF(0, 0, 720, 130), Color.FromArgb(200, 6, 3, 4), Color.FromArgb(0, 6, 3, 4));
            GlitchBars(g, new RectangleF(720, 150, 460, 200), name.Length * 7, 6);
            if (p0.Tag != null) TagBox(g, p0.Tag, w - 40, h - 82, true);
        }
        else
        {
            using (var ph = Duo(pans[0].File, w, h, pans[0].Fx, pans[0].Fy, 1.0f, 0.0f, 1.0f, -0.25f, 0, 1, false)) g.DrawImage(ph, 0, 0);
            using (var b = new SolidBrush(Color.FromArgb(215, 6, 3, 4))) g.FillRectangle(b, 0, 0, w, h);
            Grid(g, new RectangleF(0, 0, w, h), 30, 12);
            GlitchBars(g, new RectangleF(480, 40, 700, 400), name.Length * 7, 6);
            float x0 = 556, x1 = w - 44, top = 54, bot = h - 60, gap = 16;
            float pw = (x1 - x0 - gap * (pans.Length - 1)) / pans.Length;
            for (int i = 0; i < pans.Length; i++)
            {
                var pn = pans[i]; var r = new RectangleF(x0 + i * (pw + gap), top + (i % 2 == 1 ? 18 : 0), pw, bot - top - 18);
                using (var b = new SolidBrush(Color.FromArgb(200, 0, 0, 0))) g.FillRectangle(b, r.X + 8, r.Y + 10, r.Width, r.Height);
                using (var ph = Duo(pn.File, (int)r.Width, (int)r.Height, pn.Fx, pn.Fy, pn.Zoom, 0.3f, 1.15f, -0.01f, 0, 20 + i, pn.Torn)) g.DrawImage(ph, r.X, r.Y);
                VGrad(g, new RectangleF(r.X, r.Bottom - 90, r.Width, 90), Color.FromArgb(0, 0, 0, 0), Color.FromArgb(200, 0, 0, 0));
                using (var p = new Pen(Color.FromArgb(130, 255, 220, 210), 1)) g.DrawRectangle(p, r.X, r.Y, r.Width, r.Height);
                Brackets(g, RectangleF.Inflate(r, 5, 5), 16, RedHot, 2);
                T(g, (i + 1).ToString("00"), MONO, FontStyle.Bold, 13, 2, r.X + 10, r.Y + 8, Color.FromArgb(230, Paper), false);
                TagBox(g, pn.Tag, r.X, r.Bottom - 30, false);
            }
        }
        Scan(g, new RectangleF(0, 0, w, h), 48);

        T(g, kicker, MONO, FontStyle.Bold, 16, 4, 52, 52, RedHot);
        var tb = GlitchTitle(g, title, En ? 50 : 70, En ? 2 : 6, 46, 78);
        using (var b = new SolidBrush(RedHot)) g.FillRectangle(b, 52, tb.Bottom + 16, 56, 4);
        using (var b = new SolidBrush(Color.FromArgb(110, RedHot))) g.FillRectangle(b, 114, tb.Bottom + 17, 300, 2);
        T(g, sub, SERIF, FontStyle.Bold, En ? 23 : 25, En ? 0 : 3, 52, tb.Bottom + 34, Color.FromArgb(245, Paper));
        float y = tb.Bottom + 92;
        using (var f = new Font(SANS, 19, FontStyle.Regular, GraphicsUnit.Pixel))
            foreach (var it in bullets)
            {
                using (var b = new SolidBrush(RedHot)) g.FillRectangle(b, 54, y + 9, 9, 9);
                using (var b = new SolidBrush(Color.FromArgb(200, 0, 0, 0))) g.DrawString(it, f, b, 76, y + 2);
                using (var b = new SolidBrush(Color.FromArgb(240, 236, 226, 216))) g.DrawString(it, f, b, 75, y);
                y += 36;
            }
        Rec(g, 52, 18, cam);
        T(g, stamp, MONO, FontStyle.Bold, 13, 2, w - 30, 22, Color.FromArgb(210, Paper), false, StringAlignment.Far);
        Frame(g, w, h, null, null);
        Save(bmp, "ms98_ws_" + name + ".jpg"); g.Dispose(); bmp.Dispose();
    }
    static void TagBox(Graphics g, string tag, float x, float y, bool right)
    {
        using (var f = new Font(SANS, 15, FontStyle.Bold, GraphicsUnit.Pixel))
        {
            var sz = g.MeasureString(tag, f); float bw = sz.Width + 20;
            var r = new RectangleF(right ? x - bw : x, y, bw, 30);
            using (var b = new SolidBrush(Color.FromArgb(230, 12, 6, 7))) g.FillRectangle(b, r);
            using (var b = new SolidBrush(RedHot)) g.FillRectangle(b, r.X, r.Y, 4, r.Height);
            using (var b = new SolidBrush(Paper)) g.DrawString(tag, f, b, r.X + 11, r.Y + 5);
        }
    }

    public static void Schedule()
    {
        int w = 1200, h = 300; Graphics g; var bmp = Canvas(w, h, out g);
        using (var ph = Duo("internet_ops.jpg", w, h, 0.42f, 0.5f, 1.0f, 0.15f, 1.2f, -0.08f, 0, 4, false)) g.DrawImage(ph, 0, 0);
        using (var b = new SolidBrush(Color.FromArgb(150, 6, 3, 4))) g.FillRectangle(b, 0, 0, w, h);
        HGrad(g, new RectangleF(0, 0, w, h), Color.FromArgb(160, 6, 3, 4), Color.FromArgb(40, 6, 3, 4));
        Scan(g, new RectangleF(0, 0, w, h), 50);
        // two schedule blocks like a C4ISR duty roster
        Block(g, new RectangleF(44, 56, 540, 190), "MON — FRI", L("周一至周五", "Weekdays"), L("北京时间 10:00 — 11:00", "10:00 — 11:00 Beijing time (UTC+8)"), L("每天固定普更一次", "One regular update a day"), false);
        Block(g, new RectangleF(616, 56, 540, 190), "SAT — SUN", L("周六 · 周日", "Weekends"), L("时间随机", "Random time"), L("大更一至两次", "One or two big updates"), true);
        T(g, "UPDATE ROSTER  //  BEIJING TIME", MONO, FontStyle.Bold, 14, 3, 44, 22, RedHot, false);
        T(g, L("作者在线 = 正在更新 ing……", "Author online = update in progress…"), SANS, FontStyle.Bold, 15, 1, w - 44, 22, Color.FromArgb(220, Paper), false, StringAlignment.Far);
        Frame(g, w, h, null, null);
        Save(bmp, "ms98_ws_schedule.jpg"); g.Dispose(); bmp.Dispose();
    }
    static void Block(Graphics g, RectangleF r, string en, string day, string time, string what, bool hot)
    {
        using (var b = new SolidBrush(Color.FromArgb(200, 10, 4, 6))) g.FillRectangle(b, r);
        using (var p = new Pen(Color.FromArgb(160, RedHot), 1)) g.DrawRectangle(p, r.X, r.Y, r.Width, r.Height);
        Brackets(g, RectangleF.Inflate(r, 4, 4), 18, RedHot, 2);
        using (var b = new SolidBrush(hot ? Red : RedDim)) g.FillRectangle(b, r.X, r.Y, 10, r.Height);
        T(g, en, MONO, FontStyle.Bold, 16, 4, r.X + 32, r.Y + 20, Color.FromArgb(230, Gold), false);
        T(g, day, SERIF_B, FontStyle.Regular, 44, 4, r.X + 30, r.Y + 44, Paper);
        T(g, time, SANS, FontStyle.Bold, 22, 1, r.X + 32, r.Y + 112, Color.FromArgb(235, Paper));
        T(g, what, SANS, FontStyle.Bold, 28, 2, r.X + 32, r.Y + 144, hot ? RedHot : Color.FromArgb(255, 255, 140, 120));
        // little duty indicator lights
        for (int i = 0; i < 5; i++) using (var b = new SolidBrush(i < (hot ? 2 : 5) ? RedHot : Color.FromArgb(70, Paper))) g.FillRectangle(b, r.Right - 30 - (4 - i) * 16, r.Y + 22, 10, 10);
    }

    // divisions_large DDS folder of the NATO counters submod; Sub() skips its counter row when unset
    public static string CountersDir;
    static Bitmap Counter(string name)
    {
        byte[] b = File.ReadAllBytes(Path.Combine(CountersDir, "unit_" + name + "_icon.dds"));
        int h = BitConverter.ToInt32(b, 12), w = BitConverter.ToInt32(b, 16);
        var bmp = new Bitmap(w, h, PixelFormat.Format32bppArgb);
        var d = bmp.LockBits(new Rectangle(0, 0, w, h), ImageLockMode.WriteOnly, bmp.PixelFormat);
        System.Runtime.InteropServices.Marshal.Copy(b, 128, d.Scan0, w * h * 4);   // DDS BGRA == GDI+ ARGB in memory
        bmp.UnlockBits(d);
        return bmp;
    }

    public static void Sub(int idx, string title, string id, string desc, string photo, float fx, float fy, float zoom, int tone, string[] counters = null)
    {
        int w = 1200, h = 170; Graphics g; var bmp = Canvas(w, h, out g);
        Color acc = tone == 0 ? RedHot : Color.FromArgb(80, 170, 255);
        using (var ph = Duo(photo, 560, h, fx, fy, zoom, 0.2f, 1.2f, -0.02f, tone, 40 + idx, false)) g.DrawImage(ph, w - 560, 0);
        HGrad(g, new RectangleF(w - 560, 0, 300, h), Color.FromArgb(255, Ink), Color.FromArgb(0, Ink));
        if (counters != null && CountersDir != null)
        {
            // a row of the submod's own counters (selected frame = left half of each strip), clear of the subscribe button
            var im = g.InterpolationMode; var po = g.PixelOffsetMode;
            g.InterpolationMode = InterpolationMode.NearestNeighbor; g.PixelOffsetMode = PixelOffsetMode.Half;
            int cw = 104, ch = 57, x = 594, y = 58;
            foreach (var n in counters)
            {
                using (var c = Counter(n))
                {
                    using (var s = new SolidBrush(Color.FromArgb(150, 0, 0, 0))) g.FillRectangle(s, x + 4, y + 5, cw, ch);
                    g.DrawImage(c, new Rectangle(x, y, cw, ch), 0, 0, c.Width / 2, c.Height, GraphicsUnit.Pixel);
                }
                x += cw + 14;
            }
            g.InterpolationMode = im; g.PixelOffsetMode = po;
        }
        Scan(g, new RectangleF(0, 0, w, h), 50);
        Grid(g, new RectangleF(0, 0, 700, h), 17, 12);
        using (var b = new SolidBrush(acc)) g.FillRectangle(b, 0, 0, 10, h);
        T(g, "SUBMOD " + idx.ToString("00"), MONO, FontStyle.Bold, 14, 4, 40, 26, acc, false);
        T(g, title, SERIF_B, FontStyle.Regular, En ? 34 : 40, En ? 1 : 3, 38, En ? 50 : 46, Paper);
        Para(g, desc, 18, 40, 108, 640, Color.FromArgb(225, Paper));
        // id + subscribe button
        using (var b = new SolidBrush(Color.FromArgb(210, 8, 4, 6))) g.FillRectangle(b, w - 226, 18, 202, 32);
        T(g, "ID " + id, MONO, FontStyle.Bold, 16, 3, w - 36, 26, Color.FromArgb(230, Paper), false, StringAlignment.Far);
        var br = new RectangleF(w - 226, h - 66, 190, 40);
        using (var b = new SolidBrush(Color.FromArgb(235, tone == 0 ? Red : Color.FromArgb(30, 100, 190)))) g.FillRectangle(b, br);
        using (var p = new Pen(Color.FromArgb(230, Paper), 1)) g.DrawRectangle(p, br.X, br.Y, br.Width, br.Height);
        T(g, L("点击订阅  ▶", "SUBSCRIBE  ▶"), SANS, FontStyle.Bold, 19, 2, br.X + br.Width / 2, br.Y + 8, Paper, false, StringAlignment.Center);
        using (var p = new Pen(Color.FromArgb(150, acc), 1)) g.DrawRectangle(p, 6, 6, w - 13, h - 13);
        Brackets(g, new RectangleF(6, 6, w - 13, h - 13), 16, acc, 3);
        Save(bmp, "ms98_ws_sub" + idx.ToString("00") + ".jpg"); g.Dispose(); bmp.Dispose();
    }

    public static void Community()
    {
        int w = 1200, h = 400; Graphics g; var bmp = Canvas(w, h, out g);
        using (var ph = Duo("beijing_night.jpg", w, h, 0.5f, 0.5f, 1.6f, 0.35f, 1.3f, 0.02f, 0, 9, false)) g.DrawImage(ph, 0, 0);
        HGrad(g, new RectangleF(0, 0, 820, h), Color.FromArgb(235, 6, 3, 4), Color.FromArgb(30, 6, 3, 4));
        Vignette(g, new RectangleF(0, 0, w, h), 150);
        Scan(g, new RectangleF(0, 0, w, h), 46);
        GlitchBars(g, new RectangleF(700, 110, 480, 240), 77, 7);
        T(g, L("COMMS CHANNEL OPEN  //  欢迎反馈意见与提交 BUG", "COMMS CHANNEL OPEN  //  FEEDBACK & BUG REPORTS WELCOME"), MONO, FontStyle.Bold, 16, 3, 52, 44, RedHot);
        T(g, L("官方 Q 群", "Official QQ group"), SERIF, FontStyle.Bold, 30, En ? 1 : 4, 52, 84, Paper);
        GlitchTitle(g, "1135869071", 92, 4, 46, 122, StringAlignment.Near, 0);
        using (var b = new SolidBrush(RedHot)) g.FillRectangle(b, 52, 250, 56, 4);
        T(g, L("GITHUB 开源", "Open source on GitHub"), SERIF, FontStyle.Bold, 24, En ? 1 : 3, 52, 270, Paper);
        T(g, "github.com/UYaaa16/millennium-silence-1998", MONO, FontStyle.Bold, 22, 1, 52, 306, Color.FromArgb(240, Gold));
        T(g, L("为爱发电", "A LABOUR OF LOVE"), SERIF_B, FontStyle.Regular, En ? 26 : 30, En ? 4 : 8, w - 52, h - 150, RedHot, true, StringAlignment.Far);
        T(g, L("祝各位玩的开心！", "Have fun, everyone!"), SERIF_B, FontStyle.Regular, 40, En ? 2 : 6, w - 52, h - 104, Paper, true, StringAlignment.Far);
        using (var b = new SolidBrush(Color.FromArgb(185, 8, 4, 6))) g.FillRectangle(b, w - 300, 22, 278, 58);
        Rec(g, w - 200, 30, "LIVE  CAM-05");
        T(g, "N39°54'  E116°23'  //  NIGHT", MONO, FontStyle.Bold, 13, 2, w - 40, 56, Color.FromArgb(190, Paper), false, StringAlignment.Far);
        Frame(g, w, h, null, "CC BY-NC-SA 4.0");
        Save(bmp, "ms98_ws_community.jpg"); g.Dispose(); bmp.Dispose();
    }

    public static void All(string ph, string ph2, string outDir, bool en = false)
    {
        Ph = ph; Ph2 = ph2; Out = outDir; En = en; Directory.CreateDirectory(outDir);
        Hero();
        Section(1, "关于本作", "ABOUT THE PROJECT", "About the Project", "troops.jpg", 0.5f, 0.42f, 1.0f);
        Section(2, "核心特色", "CORE FEATURES", "Core Features", "ppi.jpg", 0.5f, 0.5f, 1.0f);
        Section(3, "更新日程", "UPDATE SCHEDULE", "Update Schedule", "internet_ops.jpg", 0.3f, 0.45f, 1.0f);
        Section(4, "子模组", "SUBMODS  //  OPTIONAL", "Submods", "crisis_ops2.jpg", 0.5f, 0.4f, 1.0f);
        Section(5, "社群与开源", "COMMUNITY  &  SOURCE", "Community & Source", "territories_integration.jpg", 0.5f, 0.55f, 1.0f);

        Card("story", "STORYLINE  //  1998 — 2018", L("三幕主线", "THREE ACTS"), L("从和平改革到全频带阻塞干扰", "From peaceful reform to total jamming"),
            En ? new[] { "Act I · Macau handover, '98 floods, Y2K", "Act II · Yandi station, NATO countdown", "Interwar cold war → Act III · final war" }
               : new[] { "第一幕 · 澳门回归、九八抗洪、千年虫", "第二幕 · 炎帝空间站与北约倒计时", "战间期冷战 → 第三幕 · 最终之战" },
            new[] { new Pan("macau_handover.jpg", "ACT I · 1998", 0.42f, 0.5f, 1.0f), new Pan("fsbj_crisis.jpg", "ACT II · 2001", 0.5f, 0.45f, 1.1f, true), new Pan("honorguard.jpg", "INTERWAR", 0.55f, 0.45f, 1.3f), new Pan("j20_parade.jpg", "ACT III", 0.55f, 0.5f, 1.0f) },
            "REC  CAM-02", "2001  //  FULL-SPECTRUM JAMMING");
        Card("map", "1:1 CHINA  //  1998 WORLD", L("一比一中国", "CHINA AT 1:1"), L("按真实行政区重绘的 1998 年世界", "The 1998 world, redrawn on real borders"),
            En ? new[] { "Chinese provinces redrawn on real borders and rivers", "Cities, trunk railways and supply hubs as of 1998", "Global industry, infrastructure and resources rebuilt" }
               : new[] { "按真实省界与河流重绘中国省份", "城市、铁路干线与补给枢纽按 1998 年铺设", "全球工业、基建与资源按 1998 年数据重编" },
            new[] { new Pan("korea_night.jpg", L("ISS 夜景 · 东亚", "ISS NIGHT VIEW · EAST ASIA"), 0.42f, 0.6f, 1.25f) },
            "REC  SAT-03", "N38°00'  E124°00'  //  ORBIT");
        Card("forces", "FORCES  //  TECH TO 2020", L("现代三军", "MODERN FORCES"), L("歼-7E 到歼-50 · 053H3 到 004", "J-7E to J-50 · Type 053H3 to 004"),
            En ? new[] { "Full 3D air & naval fleets vs. NATO", "Real 1998–2020 equipment tech tree", "Real sounds, voices & photo generals" }
               : new[] { "海空全系 3D 模型 · 北约方 1:1 同场对抗", "1998—2020 真实装备科技树与生产线", "真实音效、士兵语音与照片将领" },
            new[] { new Pan("j10_maks.jpg", L("AIR · 歼-10", "AIR · J-10"), 0.36f, 0.45f, 1.0f), new Pan("d1_black_shield.jpg", L("LAND · 99B", "LAND · TYPE 99B"), 0.5f, 0.5f, 1.0f), new Pan("sea_yueyang.jpg", L("SEA · 岳阳舰", "SEA · YUEYANG"), 0.42f, 0.5f, 1.25f) },
            "REC  CAM-04", "1999-10-01  10:21:15");
        Card("state", "STATE MACHINE  //  ECONOMY", L("国家机器", "STATE MACHINE"), L("GDP、财政、国债与六大治理体系", "GDP, budget, debt, six governance systems"),
            En ? new[] { "Four tax rates, three military budgets", "Six mobilisation tiers and elections", "C4ISR: Three Gorges, floods, Yandi" }
               : new[] { "四档税率、三档军费，可以发债还债", "六级动员、兵役法、治理法案与选举政府", "C4ISR 面板：三峡、抗洪、星火与炎帝" },
            new[] { new Pan("tgd.jpg", L("三峡工程", "THREE GORGES"), 0.6f, 0.4f, 1.3f), new Pan("pangang.jpg", L("三线复兴", "THIRD FRONT"), 0.5f, 0.55f, 1.2f), new Pan("yandi.jpg", L("炎帝计划", "PROJECT YANDI"), 0.5f, 0.5f, 1.3f) },
            "REC  CAM-06", "1998-11-08  09:30:00");
        Card("powers", "GREAT POWERS  //  THE BOARD", L("列强棋局", "GREAT POWERS"), L("红色俄罗斯、北约噩梦与亚洲变局", "Red Russia, NATO nightmare, Asia in flux"),
            En ? new[] { "Red Russia tree and a European front", "Nightmare NATO, a multi-party USA", "North Myanmar, Indian legions, heirs" }
               : new[] { "红色俄罗斯国策树、欧洲战线与警惕度", "北约噩梦级增援、两阶段崩溃、美国多党制", "北缅、印度兵团、外东北谈判与历史继任" },
            new[] { new Pan("rus_cw.jpg", L("红色俄罗斯", "RED RUSSIA"), 0.3f, 0.45f, 1.5f), new Pan("kosovo_crisis.jpg", L("北约 · 1999", "NATO · 1999"), 0.34f, 0.7f, 1.0f), new Pan("myanmar_ops.jpg", L("亚洲变局", "ASIA IN FLUX"), 0.45f, 0.5f, 1.2f) },
            "REC  CAM-07", "1999-03-24  20:00:00");

        Schedule();
        Sub(1, L("和谐和萌化", "Censored & Anime"), "3853414697", L("和谐与萌化子模组，订阅后与本体一同启用。", "Censored + anime-style submod; enable it alongside the main mod."), "tiananmen_dusk.jpg", 0.6f, 0.45f, 1.0f, 0);
        Sub(2, L("官方萌化 (Demo)", "Official Anime (Demo)"), "3853198842", L("官方萌化子模组试做版（Demo）。", "Demo build of the official anime-style submod."), "honorguard.jpg", 0.5f, 0.35f, 1.4f, 0);
        Sub(3, L("旧蓝色 UI", "Classic Blue UI"), "3856283375", L("喜欢旧版蓝色界面、不习惯新红色界面的玩家可以订阅。", "For players who prefer the old blue interface to the new red one."), "korea_night.jpg", 0.55f, 0.6f, 1.25f, 1);
        Sub(4, L("地块粗化", "Coarse Provinces"), "3857806859", L("觉得地块太小、操作太难的玩家可以订阅这个。", "For players who find the provinces too small and fiddly."), "era_projects.jpg", 0.5f, 0.55f, 1.0f, 0);
        Sub(5, L("现代北约兵牌", "Modern NATO Counters"), "3860136801", L("想要现代北约标准军队符号兵牌的玩家可以订阅这个。", "For players who want modern NATO-standard unit counters."), "f117_operation_allied_force.jpg", 0.5f, 0.72f, 1.5f, 0,
            new[] { "infantry", "modern_armor", "helicopter_brigade" });
        Community();
    }
}
