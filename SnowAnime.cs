using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SnowAnime
{
    internal static class Native
    {
        [DllImport("user32.dll")] internal static extern bool SetProcessDPIAware();
        [DllImport("user32.dll")] internal static extern IntPtr GetDC(IntPtr hWnd);
        [DllImport("user32.dll")] internal static extern int ReleaseDC(IntPtr hWnd, IntPtr hDC);
        [DllImport("gdi32.dll")] internal static extern IntPtr CreateCompatibleDC(IntPtr hdc);
        [DllImport("gdi32.dll")] internal static extern bool DeleteDC(IntPtr hdc);
        [DllImport("gdi32.dll")] internal static extern IntPtr SelectObject(IntPtr hdc, IntPtr obj);
        [DllImport("gdi32.dll")] internal static extern bool DeleteObject(IntPtr obj);
        [DllImport("user32.dll")] internal static extern bool UpdateLayeredWindow(IntPtr hwnd, IntPtr hdcDst,
            ref POINT pptDst, ref SIZE psize, IntPtr hdcSrc, ref POINT pptSrc, int crKey, ref BLENDFUNCTION pblend, int dwFlags);
        [DllImport("gdi32.dll")] internal static extern IntPtr CreateDIBSection(IntPtr hdc, ref BITMAPINFO pbmi,
            uint iUsage, out IntPtr ppvBits, IntPtr hSection, uint dwOffset);
        [DllImport("user32.dll")] internal static extern bool RegisterHotKey(IntPtr hWnd, int id, int fsModifiers, int vk);
        [DllImport("user32.dll")] internal static extern bool UnregisterHotKey(IntPtr hWnd, int id);
        [DllImport("kernel32.dll", EntryPoint = "RtlMoveMemory")]
        internal static extern void CopyMemory(IntPtr dest, IntPtr src, UIntPtr length);
        [DllImport("kernel32.dll", EntryPoint = "RtlZeroMemory")]
        internal static extern void ZeroMemory(IntPtr dest, UIntPtr length);

        internal delegate bool EnumWindowsProc(IntPtr hWnd, IntPtr lParam);
        [DllImport("user32.dll")] internal static extern bool EnumWindows(EnumWindowsProc cb, IntPtr lParam);
        [DllImport("user32.dll")] internal static extern bool IsWindowVisible(IntPtr hWnd);
        [DllImport("user32.dll")] internal static extern bool IsIconic(IntPtr hWnd);
        [DllImport("user32.dll")] internal static extern int GetWindowLong(IntPtr hWnd, int nIndex);
        [DllImport("user32.dll")] internal static extern bool GetWindowRect(IntPtr hWnd, out RECT r);
        [DllImport("user32.dll")] internal static extern uint GetWindowThreadProcessId(IntPtr hWnd, out uint pid);
        [DllImport("dwmapi.dll")] internal static extern int DwmGetWindowAttribute(IntPtr hwnd, int attr, out RECT val, int size);
        [DllImport("dwmapi.dll")] internal static extern int DwmGetWindowAttribute(IntPtr hwnd, int attr, out int val, int size);
        [DllImport("user32.dll", CharSet = CharSet.Unicode)] internal static extern IntPtr FindWindow(string cls, string name);
        [DllImport("user32.dll", CharSet = CharSet.Unicode)] internal static extern int GetWindowText(IntPtr hWnd, StringBuilder text, int count);

        internal delegate IntPtr LowLevelMouseProc(int nCode, IntPtr wParam, IntPtr lParam);
        [DllImport("user32.dll", SetLastError = true)]
        internal static extern IntPtr SetWindowsHookEx(int idHook, LowLevelMouseProc lpfn, IntPtr hMod, uint dwThreadId);
        [DllImport("user32.dll")] internal static extern bool UnhookWindowsHookEx(IntPtr hhk);
        [DllImport("user32.dll")] internal static extern IntPtr CallNextHookEx(IntPtr hhk, int nCode, IntPtr wParam, IntPtr lParam);
        [DllImport("kernel32.dll", CharSet = CharSet.Unicode)] internal static extern IntPtr GetModuleHandle(string lpModuleName);
        [DllImport("user32.dll")] internal static extern IntPtr LoadCursor(IntPtr hInstance, int lpCursorName);
        [DllImport("user32.dll")] internal static extern IntPtr SetCursor(IntPtr hCursor);
        [DllImport("user32.dll")] internal static extern void keybd_event(byte bVk, byte bScan, uint dwFlags, UIntPtr dwExtraInfo);
    }

    [StructLayout(LayoutKind.Sequential)]
    internal struct MSLLHOOKSTRUCT
    {
        public POINT pt;
        public uint mouseData;
        public uint flags;
        public uint time;
        public IntPtr dwExtraInfo;
    }

    [StructLayout(LayoutKind.Sequential)]
    internal struct POINT { public int X; public int Y; public POINT(int x, int y) { X = x; Y = y; } }

    [StructLayout(LayoutKind.Sequential)]
    internal struct SIZE { public int CX; public int CY; public SIZE(int cx, int cy) { CX = cx; CY = cy; } }

    [StructLayout(LayoutKind.Sequential)]
    internal struct RECT { public int Left, Top, Right, Bottom; }

    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    internal struct BLENDFUNCTION
    {
        public byte BlendOp;
        public byte BlendFlags;
        public byte SourceConstantAlpha;
        public byte AlphaFormat;
    }

    [StructLayout(LayoutKind.Sequential)]
    internal struct BITMAPINFOHEADER
    {
        public int biSize;
        public int biWidth;
        public int biHeight;
        public short biPlanes;
        public short biBitCount;
        public int biCompression;
        public int biSizeImage;
        public int biXPelsPerMeter;
        public int biYPelsPerMeter;
        public int biClrUsed;
        public int biClrImportant;
    }

    [StructLayout(LayoutKind.Sequential)]
    internal struct BITMAPINFO
    {
        public BITMAPINFOHEADER bmiHeader;
        public uint bmiColors0;
    }

    internal sealed class Options
    {
        public float Density = 1.0f;
        public bool Petals = false;
        public bool Sparkles = true;
        public int Fps = 60;
        public bool ClickThrough = true;
        public bool Paused = false;
        public bool Tray = true;
        public bool Stats = false;
        public bool Caps = true;
        public bool Tractor = true;
        public bool Garland = true;
        public int GarlandMode = 0;
        public float GarlandSpeed = 1f;
        public float GarlandBrightness = 1f;
        public int GarlandWhere = 0;
        public float GarlandSize = 1f;
        public float GarlandSpan = 52f;
        public int GarlandAnim = 0;
        public float DriftMax = 8.5f;
        public float DriftGrow = 2f;
        public int TractorCount = 1;
        public bool Interactive = true;
        public bool SelfTest = false;
        public bool MouseDiag = false;
        public bool Demo = true;
        public bool OpenSettings = false;
        public bool OpenColor = false;
        public bool OpenApps = false;
        public bool OpenGarlandWindow = false;
        public bool OpenMusic = false;
        public bool OpenYandex = false;
        public bool OpenMini = false;
        public bool ForceParty = false;
        public bool ForceCountdown = false;
        public bool Unplug = false;

        public string TestPath;
        public float TestSeconds = 9f;
        public int TestWidth = 1600;
        public int TestHeight = 900;
        public string TestBackdrop = null;

        public static Options Parse(string[] args)
        {
            var o = new Options();
            for (int i = 0; i < args.Length; i++)
            {
                string a = args[i].ToLowerInvariant();
                string v = i + 1 < args.Length ? args[i + 1] : null;
                switch (a)
                {
                    case "--density": o.Density = F(v, 1f); i++; break;
                    case "--petals": o.Petals = B(v, true); i++; break;
                    case "--sparkles": o.Sparkles = B(v, true); i++; break;
                    case "--fps": o.Fps = (int)F(v, 60f); i++; break;
                    case "--click-through": o.ClickThrough = B(v, true); i++; break;
                    case "--tray": o.Tray = B(v, true); i++; break;
                    case "--caps": o.Caps = B(v, true); i++; break;
                    case "--tractor": o.Tractor = B(v, true); i++; break;
                    case "--garland": o.Garland = B(v, true); i++; break;
                    case "--garland-mode": o.GarlandMode = (int)F(v, 0f); i++; break;
                    case "--garland-speed": o.GarlandSpeed = F(v, 1f); i++; break;
                    case "--garland-bright": o.GarlandBrightness = F(v, 1f); i++; break;
                    case "--garland-where": o.GarlandWhere = (int)F(v, 0f); i++; break;
                    case "--garland-size": o.GarlandSize = F(v, 1f); i++; break;
                    case "--garland-span": o.GarlandSpan = F(v, 52f); i++; break;
                    case "--garland-anim": o.GarlandAnim = (int)F(v, 0f); i++; break;
                    case "--drift": o.DriftMax = F(v, 8.5f); i++; break;
                    case "--grow": o.DriftGrow = F(v, 2f); i++; break;
                    case "--tractors": o.TractorCount = (int)F(v, 1f); i++; break;
                    case "--interactive": o.Interactive = B(v, true); i++; break;
                    case "--selftest": o.SelfTest = true; i++; break;
                    case "--mousediag": o.MouseDiag = true; i++; break;
                    case "--demo": o.Demo = B(v, true); i++; break;
                    case "--settings": o.OpenSettings = true; break;
                    case "--color": o.OpenColor = true; break;
                    case "--apps": o.OpenApps = true; break;
                    case "--garland-window": o.OpenGarlandWindow = true; break;
                    case "--music": o.OpenMusic = true; break;
                    case "--yandex": o.OpenYandex = true; break;
                    case "--mini": o.OpenMini = true; break;
                    case "--xmas": o.ForceParty = true; break;
                    case "--countdown": o.ForceCountdown = true; break;
                    case "--unplug": o.Unplug = true; break;
                    case "--stats": o.Stats = true; if (v != null && !v.StartsWith("--")) i++; break;
                    case "--test": o.TestPath = v; i++; break;
                    case "--test-seconds": o.TestSeconds = F(v, 9f); i++; break;
                    case "--test-size":
                        {
                            string s = v ?? "1600x900";
                            string[] p = s.ToLowerInvariant().Split('x');
                            if (p.Length == 2)
                            {
                                o.TestWidth = (int)Math.Max(320, F(p[0], 1600f));
                                o.TestHeight = (int)Math.Max(200, F(p[1], 900f));
                            }
                            i++;
                            break;
                        }
                    case "--test-backdrop": o.TestBackdrop = v; i++; break;
                }
            }
            o.Density = Math.Max(0.05f, Math.Min(6f, o.Density));
            o.Fps = Math.Max(10, Math.Min(144, o.Fps));
            return o;
        }

        private static float F(string s, float d)
        {
            float r;
            if (s != null && float.TryParse(s.Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture, out r)) return r;
            return d;
        }

        private static bool B(string s, bool d)
        {
            if (s == null) return d;
            s = s.ToLowerInvariant();
            if (s == "1" || s == "on" || s == "true" || s == "yes" || s == "да") return true;
            if (s == "0" || s == "off" || s == "false" || s == "no" || s == "нет") return false;
            return d;
        }
    }

    internal enum Kind { Flake = 0, FarBokeh = 1, Petal = 2, Sparkle = 3, NearBokeh = 4, Crystal = 5 }

    internal sealed class SpriteData
    {
        public int Size;
        public float BaseRadius;
        public int[] Px;
    }

    internal static class Sprites
    {
        public static SpriteData FromBitmap(Bitmap bmp)
        {
            int s = bmp.Width;
            var data = new SpriteData();
            data.Size = s;
            data.BaseRadius = s / 2f;
            data.Px = new int[s * s];

            BitmapData bd = bmp.LockBits(new Rectangle(0, 0, s, s), ImageLockMode.ReadOnly, PixelFormat.Format32bppPArgb);
            try
            {
                for (int y = 0; y < s; y++)
                {
                    Marshal.Copy((IntPtr)((long)bd.Scan0 + (long)y * bd.Stride), data.Px, y * s, s);
                }
            }
            finally
            {
                bmp.UnlockBits(bd);
            }
            return data;
        }

        public static void Prep(Graphics g)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;
            g.CompositingMode = CompositingMode.SourceOver;
            g.CompositingQuality = CompositingQuality.HighQuality;
        }
    }

    internal sealed class Particle
    {
        public Kind Kind;
        public int Band;
        public float X, Y, VX, VY;
        public float R;
        public float Alpha;
        public float SwayAmp, SwayFreq, Phase;
        public float Rot, RotSpd;
        public float PulseFreq, PulsePhase;
        public SpriteData Sprite;
    }

    // Быстрый композитор: пишем пиксели прямо в буфер кадра.
    internal unsafe sealed class Canvas
    {
        public readonly int Width, Height, Stride;
        public readonly byte* Base;

        public Canvas(byte* basePtr, int w, int h, int stride)
        {
            Base = basePtr; Width = w; Height = h; Stride = stride;
        }

        public void Clear()
        {
            Native.ZeroMemory((IntPtr)Base, (UIntPtr)(ulong)((long)Stride * Height));
        }

        public void ClearRect(int x, int y, int w, int h)
        {
            if (x < 0) { w += x; x = 0; }
            if (y < 0) { h += y; y = 0; }
            if (x + w > Width) w = Width - x;
            if (y + h > Height) h = Height - y;
            if (w <= 0 || h <= 0) return;
            for (int row = y; row < y + h; row++)
                Native.ZeroMemory((IntPtr)(Base + (long)row * Stride + (long)x * 4), (UIntPtr)(ulong)(w * 4));
        }

        public void AddPixel(int x, int y, int r, int g, int b, int a)
        {
            if (x < 0 || y < 0 || x >= Width || y >= Height) return;
            if (a <= 0) return;
            if (a > 255) a = 255;
            int* dp = (int*)(Base + (long)y * Stride + (long)x * 4);
            int d = *dp;
            int bb = (d & 0xFF) + (b * a) / 255;
            int gg = ((d >> 8) & 0xFF) + (g * a) / 255;
            int rr = ((d >> 16) & 0xFF) + (r * a) / 255;
            int aa = ((d >> 24) & 0xFF) + a;
            if (bb > 255) bb = 255;
            if (gg > 255) gg = 255;
            if (rr > 255) rr = 255;
            if (aa > 255) aa = 255;
            *dp = bb | (gg << 8) | (rr << 16) | (aa << 24);
        }

        public void Blit(int[] px, int srcW, int srcH, int left, int top, float alpha)
        {
            if (px == null || alpha <= 0f) return;
            int ia = (int)(alpha * 255f);
            if (ia > 255) ia = 255;
            if (ia <= 0) return;
            int xs = Math.Max(0, -left), ys = Math.Max(0, -top);
            int xe = Math.Min(srcW, Width - left), ye = Math.Min(srcH, Height - top);
            fixed (int* sp = px)
            {
                for (int y = ys; y < ye; y++)
                {
                    int* srow = sp + y * srcW;
                    for (int x = xs; x < xe; x++)
                    {
                        int c = srow[x];
                        int a = (c >> 24) & 0xFF;
                        if (a == 0) continue;
                        a = a * ia / 255;
                        BlendPixel(left + x, top + y, (c >> 16) & 0xFF, (c >> 8) & 0xFF, c & 0xFF, a);
                    }
                }
            }
        }

        public void BlendPixel(int x, int y, int r, int g, int b, int a)
        {
            if (x < 0 || y < 0 || x >= Width || y >= Height) return;
            if (a <= 0) return;
            if (a > 255) a = 255;
            int inva = 255 - a;
            int sr = (r * a) / 255, sg = (g * a) / 255, sb = (b * a) / 255;
            int* dp = (int*)(Base + (long)y * Stride + (long)x * 4);
            int d = *dp;
            int bb = sb + (((d & 0xFF) * inva) >> 8);
            int gb = sg + ((((d >> 8) & 0xFF) * inva) >> 8);
            int rb = sr + ((((d >> 16) & 0xFF) * inva) >> 8);
            int ab = a + ((((d >> 24) & 0xFF) * inva) >> 8);
            if (bb > 255) bb = 255;
            if (gb > 255) gb = 255;
            if (rb > 255) rb = 255;
            if (ab > 255) ab = 255;
            *dp = bb | (gb << 8) | (rb << 16) | (ab << 24);
        }

        public void DrawSprite(SpriteData sp, float cx, float cy, float radius, float cos, float sin, bool rotate)
        {
            DrawSpriteScaled(sp, cx, cy, radius, radius, cos, sin, rotate);
        }

        public void DrawSpriteScaled(SpriteData sp, float cx, float cy, float rx, float ry, float cos, float sin, bool rotate)        {
            if (rx < 0.45f || ry < 0.45f) return;

            int x0 = (int)Math.Floor(cx - rx);
            int x1 = (int)Math.Ceiling(cx + rx);
            int y0 = (int)Math.Floor(cy - ry);
            int y1 = (int)Math.Ceiling(cy + ry);
            if (x1 < 0 || y1 < 0 || x0 >= Width || y0 >= Height) return;
            if (x0 < 0) x0 = 0;
            if (y0 < 0) y0 = 0;
            if (x1 > Width) x1 = Width;
            if (y1 > Height) y1 = Height;

            float invX = sp.BaseRadius / rx;
            float invY = sp.BaseRadius / ry;
            float half = sp.BaseRadius;
            int sm1 = sp.Size - 1;
            int* px = null;
            fixed (int* pinned = sp.Px) px = pinned;

            for (int y = y0; y < y1; y++)
            {
                byte* row = Base + (long)y * Stride;
                float dy = (y + 0.5f - cy);
                for (int x = x0; x < x1; x++)
                {
                    float dx = (x + 0.5f - cx);
                    float lx, ly;
                    if (rotate)
                    {
                        lx = dx * cos + dy * sin;
                        ly = -dx * sin + dy * cos;
                    }
                    else
                    {
                        lx = dx;
                        ly = dy;
                    }

                    int iu = (int)(lx * invX + half + 0.5f);
                    int iv = (int)(ly * invY + half + 0.5f);
                    if (iu < 0 || iv < 0 || iu > sm1 || iv > sm1) continue;

                    int src = px[iv * sp.Size + iu];
                    int sa = (src >> 24) & 0xFF;
                    if (sa == 0) continue;

                    int inva = 255 - sa;
                    int* dp = (int*)(row + (long)x * 4);
                    int d = *dp;

                    int b = (src & 0xFF) + (((d & 0xFF) * inva) >> 8);
                    int g = ((src >> 8) & 0xFF) + ((((d >> 8) & 0xFF) * inva) >> 8);
                    int r = ((src >> 16) & 0xFF) + ((((d >> 16) & 0xFF) * inva) >> 8);
                    int a = sa + ((((d >> 24) & 0xFF) * inva) >> 8);

                    if (b > 255) b = 255;
                    if (g > 255) g = 255;
                    if (r > 255) r = 255;
                    if (a > 255) a = 255;

                    *dp = b | (g << 8) | (r << 16) | (a << 24);
                }
            }
        }

        private void RidgeColumn(int x, float baseY, float h, bool down)
        {
            if (h <= 0.2f) return;
            float crest = down ? baseY + h : baseY - h;
            int yStart, yEnd;
            if (down)
            {
                yStart = (int)Math.Floor(baseY);
                yEnd = (int)Math.Floor(crest);
            }
            else
            {
                yStart = (int)Math.Floor(crest);
                yEnd = (int)Math.Floor(baseY) - 1;
            }
            if (yEnd >= Height) yEnd = Height - 1;
            if (yStart < 0) yStart = 0;
            if (yEnd < yStart) return;

            for (int y = yStart; y <= yEnd; y++)
            {
                float cov = 1f;
                if (down)
                {
                    if (y == yEnd) cov = crest - yEnd;
                }
                else
                {
                    if (y == yStart) cov = 1f - (crest - yStart);
                }
                if (cov <= 0.03f) continue;

                float u = down ? (crest - y) / h : (y - crest) / h;
                if (u < 0f) u = 0f;
                if (u > 1f) u = 1f;

                int a = (int)((236f - 92f * u * u) * cov);
                if (a <= 0) continue;
                if (u < 0.14f) BlendPixel(x, y, 226, 240, 255, a);
                else if (u > 0.78f) BlendPixel(x, y, 222, 234, 252, a);
                else BlendPixel(x, y, 252, 253, 255, a);
            }
        }

        // Сугроб с постоянной толщиной. down=false — растёт вверх, down=true — вниз.
        public void DrawRidge(float x0, float x1, float baseY, float thickness, float phase, int seed, bool down)
        {
            if (thickness < 0.35f) return;
            int ix0 = (int)Math.Floor(x0);
            int ix1 = (int)Math.Ceiling(x1);
            if (ix0 < 0) ix0 = 0;
            if (ix1 > Width) ix1 = Width;
            if (ix1 - ix0 < 2) return;
            float span = x1 - x0;
            if (span < 2f) return;
            float sf = seed * 0.7f;

            for (int x = ix0; x < ix1; x++)
            {
                float t = (x + 0.5f - x0) / span;
                float edge = (float)Math.Min(1.0, Math.Min(t, 1f - t) / 0.07);
                if (edge <= 0f) continue;
                edge = edge * edge * (3f - 2f * edge);
                float wob = 0.66f + 0.20f * (float)Math.Sin(x * 0.031f + phase + sf)
                                   + 0.12f * (float)Math.Sin(x * 0.0113f + phase * 1.7f + sf * 0.5f);
                RidgeColumn(x, baseY, thickness * edge * wob, down);
            }
        }

        // Сугроб с профилем по колонкам. baseX0/baseX1 — границы полосы для схода к краям.
        public void DrawRidgeProfile(float x0, float x1, float baseX0, float baseX1, float baseY, float[] col, float phase, int seed, bool down)
        {
            int ix0 = (int)Math.Floor(x0);
            int ix1 = (int)Math.Ceiling(x1);
            if (ix0 < 0) ix0 = 0;
            if (ix1 > Width) ix1 = Width;
            if (ix1 <= ix0) return;
            float span = baseX1 - baseX0;
            if (span < 4f) return;
            float sf = seed * 0.7f;

            for (int x = ix0; x < ix1; x++)
            {
                float t = (x + 0.5f - baseX0) / span;
                float edge = (float)Math.Min(1.0, Math.Min(t, 1f - t) / 0.055);
                if (edge <= 0f) continue;
                edge = edge * edge * (3f - 2f * edge);

                float h = col[x] * edge;
                if (h <= 0.3f) continue;
                float wob = 0.74f + 0.18f * (float)Math.Sin(x * 0.028f + phase + sf)
                                   + 0.10f * (float)Math.Sin(x * 0.0097f + phase * 1.9f);
                RidgeColumn(x, baseY, h * wob, down);
            }
        }

        public void Blit(SpriteData sp, int x, int y)
        {
            int s = sp.Size;
            int* px = null;
            fixed (int* pinned = sp.Px) px = pinned;
            int x0 = x < 0 ? 0 : x;
            int y0 = y < 0 ? 0 : y;
            int x1 = x + s; if (x1 > Width) x1 = Width;
            int y1 = y + s; if (y1 > Height) y1 = Height;
            for (int row = y0; row < y1; row++)
            {
                byte* drow = Base + (long)row * Stride;
                int srow = row - y;
                for (int col = x0; col < x1; col++)
                {
                    int src = px[srow * s + (col - x)];
                    int sa = (src >> 24) & 0xFF;
                    if (sa == 0) continue;
                    int inva = 255 - sa;
                    int* dp = (int*)(drow + (long)col * 4);
                    int d = *dp;
                    int b = (src & 0xFF) + (((d & 0xFF) * inva) >> 8);
                    int g = ((src >> 8) & 0xFF) + ((((d >> 8) & 0xFF) * inva) >> 8);
                    int r = ((src >> 16) & 0xFF) + ((((d >> 16) & 0xFF) * inva) >> 8);
                    int a = sa + ((((d >> 24) & 0xFF) * inva) >> 8);
                    if (b > 255) b = 255;
                    if (g > 255) g = 255;
                    if (r > 255) r = 255;
                    if (a > 255) a = 255;
                    *dp = b | (g << 8) | (r << 16) | (a << 24);
                }
            }
        }

        public void FillRect(float x, float y, float w, float h, Color color)
        {
            int x0 = (int)Math.Floor(x), x1 = (int)Math.Ceiling(x + w);
            int y0 = (int)Math.Floor(y), y1 = (int)Math.Ceiling(y + h);
            for (int yy = y0; yy < y1; yy++)
                for (int xx = x0; xx < x1; xx++)
                    BlendPixel(xx, yy, color.R, color.G, color.B, color.A);
        }

        public void StrokeLine(float x0, float y0, float x1, float y1, Color color)
        {
            int steps = (int)Math.Max(Math.Abs(x1 - x0), Math.Abs(y1 - y0)) + 1;
            for (int i = 0; i <= steps; i++)
            {
                float t = (float)i / steps;
                BlendPixel((int)Math.Round(x0 + (x1 - x0) * t), (int)Math.Round(y0 + (y1 - y0) * t),
                    color.R, color.G, color.B, color.A);
            }
        }
    }

    internal sealed class SpriteCache
    {
        private readonly Dictionary<string, SpriteData> _map = new Dictionary<string, SpriteData>();

        public SpriteData Get(Kind kind, int size, int alphaPct)
        {
            if (size < 6) size = 6;
            if (size > 160) size = 160;
            if (alphaPct < 3) alphaPct = 3;
            if (alphaPct > 100) alphaPct = 100;

            string key = ((int)kind).ToString() + "|" + size.ToString() + "|" + alphaPct.ToString();
            SpriteData data;
            if (_map.TryGetValue(key, out data)) return data;

            float a = alphaPct / 100f;
            Bitmap bmp;
            switch (kind)
            {
                case Kind.Flake: bmp = MakeFlake(size, a); break;
                case Kind.Crystal: bmp = MakeCrystal(size, a); break;
                case Kind.Petal: bmp = MakePetal(size, a); break;
                case Kind.Sparkle: bmp = MakeSparkle(size, a); break;
                default: bmp = MakeBokeh(size, a, kind == Kind.NearBokeh); break;
            }

            data = Sprites.FromBitmap(bmp);
            bmp.Dispose();
            _map[key] = data;
            return data;
        }

        private static Bitmap New(int s)
        {
            return new Bitmap(s, s, PixelFormat.Format32bppPArgb);
        }

        private static Bitmap MakeFlake(int size, float alpha)
        {
            var bmp = New(size);
            using (var g = Graphics.FromImage(bmp))
            {
                Sprites.Prep(g);
                g.Clear(Color.Transparent);
                float c = size / 2f;
                var tint = Color.FromArgb(255, 243, 249, 255);

                using (var gp = new GraphicsPath())
                {
                    gp.AddEllipse(0.5f, 0.5f, size - 1f, size - 1f);
                    using (var pgb = new PathGradientBrush(gp))
                    {
                        pgb.CenterPoint = new PointF(c, c);
                        pgb.CenterColor = Color.FromArgb((int)(120 * alpha), tint);
                        pgb.SurroundColors = new[] { Color.FromArgb(0, tint) };
                        pgb.FocusScales = new PointF(0.05f, 0.05f);
                        g.FillPath(pgb, gp);
                    }
                }

                using (var gp = new GraphicsPath())
                {
                    float rs = size * 0.62f;
                    gp.AddEllipse(c - rs / 2f, c - rs / 2f, rs, rs);
                    using (var pgb = new PathGradientBrush(gp))
                    {
                        pgb.CenterPoint = new PointF(c, c);
                        pgb.CenterColor = Color.FromArgb((int)(252 * alpha), 255, 255, 255);
                        pgb.SurroundColors = new[] { Color.FromArgb(0, 255, 255, 255) };
                        pgb.FocusScales = new PointF(0.30f, 0.30f);
                        g.FillPath(pgb, gp);
                    }
                }

                using (var core = new SolidBrush(Color.FromArgb((int)(180 * alpha), 255, 255, 255)))
                {
                    float cr = Math.Max(0.5f, size * 0.11f);
                    g.FillEllipse(core, c - cr, c - cr, cr * 2f, cr * 2f);
                }
            }
            return bmp;
        }

        private static Bitmap MakeBokeh(int size, float alpha, bool verySoft)
        {
            var bmp = New(size);
            using (var g = Graphics.FromImage(bmp))
            {
                Sprites.Prep(g);
                g.Clear(Color.Transparent);
                float c = size / 2f;
                Color tint = verySoft ? Color.FromArgb(255, 236, 244, 255) : Color.FromArgb(255, 231, 241, 255);

                using (var gp = new GraphicsPath())
                {
                    gp.AddEllipse(0.5f, 0.5f, size - 1f, size - 1f);
                    using (var pgb = new PathGradientBrush(gp))
                    {
                        pgb.CenterPoint = new PointF(c, c);
                        pgb.CenterColor = Color.FromArgb((int)(Math.Min(255f, 255f * alpha * (verySoft ? 0.62f : 0.55f))), tint);
                        pgb.SurroundColors = new[] { Color.FromArgb(0, tint) };
                        pgb.FocusScales = new PointF(0.0f, 0.0f);
                        g.FillPath(pgb, gp);
                    }
                }

                using (var gp = new GraphicsPath())
                {
                    float rs = size * (verySoft ? 0.55f : 0.62f);
                    gp.AddEllipse(c - rs / 2f, c - rs / 2f, rs, rs);
                    using (var pgb = new PathGradientBrush(gp))
                    {
                        pgb.CenterPoint = new PointF(c, c);
                        pgb.CenterColor = Color.FromArgb((int)(Math.Min(255f, 255f * alpha)), tint);
                        pgb.SurroundColors = new[] { Color.FromArgb(0, tint) };
                        pgb.FocusScales = new PointF(0.34f, 0.34f);
                        g.FillPath(pgb, gp);
                    }
                }

                if (!verySoft)
                {
                    using (var ring = new Pen(Color.FromArgb((int)(24 * Math.Min(255f, 255f * alpha) / 255f), tint), 1f))
                    {
                        float rr = c * 0.80f;
                        g.DrawEllipse(ring, c - rr, c - rr, rr * 2f, rr * 2f);
                    }
                }
            }
            return bmp;
        }

        private static Bitmap MakePetal(int size, float alpha)
        {
            var bmp = New(size);
            using (var g = Graphics.FromImage(bmp))
            {
                Sprites.Prep(g);
                g.Clear(Color.Transparent);
                float c = size / 2f;
                var tint = Color.FromArgb(255, 255, 234, 242);
                using (var gp = new GraphicsPath())
                {
                    gp.AddEllipse(c - size * 0.29f, c - size * 0.42f, size * 0.58f, size * 0.84f);
                    using (var pgb = new PathGradientBrush(gp))
                    {
                        pgb.CenterPoint = new PointF(c, c - size * 0.06f);
                        pgb.CenterColor = Color.FromArgb((int)(240 * alpha), tint);
                        pgb.SurroundColors = new[] { Color.FromArgb(0, tint) };
                        pgb.FocusScales = new PointF(0.30f, 0.46f);
                        g.FillPath(pgb, gp);
                    }
                }
            }
            return bmp;
        }

        private static Bitmap MakeSparkle(int size, float alpha)
        {
            var bmp = New(size);
            using (var g = Graphics.FromImage(bmp))
            {
                Sprites.Prep(g);
                g.Clear(Color.Transparent);
                float c = size / 2f;
                float L = size / 2f - 1f;

                using (var gp = new GraphicsPath())
                {
                    gp.AddEllipse(c - L * 0.62f, c - L * 0.62f, L * 1.24f, L * 1.24f);
                    using (var pgb = new PathGradientBrush(gp))
                    {
                        pgb.CenterColor = Color.FromArgb((int)(170 * alpha), 255, 255, 255);
                        pgb.SurroundColors = new[] { Color.FromArgb(0, 255, 255, 255) };
                        g.FillPath(pgb, gp);
                    }
                }

                float inner = L * 0.14f;
                PointF[] pts = new PointF[8];
                pts[0] = new PointF(c + L, c);
                pts[1] = new PointF(c + inner, c + inner);
                pts[2] = new PointF(c, c + L);
                pts[3] = new PointF(c - inner, c + inner);
                pts[4] = new PointF(c - L, c);
                pts[5] = new PointF(c - inner, c - inner);
                pts[6] = new PointF(c, c - L);
                pts[7] = new PointF(c + inner, c - inner);

                using (var sp = new GraphicsPath())
                using (var br = new SolidBrush(Color.FromArgb((int)(230 * alpha), 255, 255, 255)))
                {
                    sp.AddPolygon(pts);
                    g.FillPath(br, sp);
                }

                using (var core = new SolidBrush(Color.FromArgb((int)(255 * alpha), 255, 255, 255)))
                {
                    float cr = Math.Max(0.7f, size * 0.055f);
                    g.FillEllipse(core, c - cr, c - cr, cr * 2f, cr * 2f);
                }
            }
            return bmp;
        }

        // Снежинка-кристалл: шесть лучей с веточками и мягкое свечение.
        private static Bitmap MakeCrystal(int size, float alpha)
        {
            var bmp = New(size);
            using (var g = Graphics.FromImage(bmp))
            {
                Sprites.Prep(g);
                g.Clear(Color.Transparent);
                float c = size / 2f;
                float R = size * 0.45f;

                using (var gp = new GraphicsPath())
                {
                    gp.AddEllipse(c - R, c - R, R * 2f, R * 2f);
                    using (var pgb = new PathGradientBrush(gp))
                    {
                        pgb.CenterColor = Color.FromArgb((int)(58 * alpha), 255, 255, 255);
                        pgb.SurroundColors = new[] { Color.FromArgb(0, 255, 255, 255) };
                        pgb.FocusScales = new PointF(0.08f, 0.08f);
                        g.FillPath(pgb, gp);
                    }
                }

                float w = Math.Max(1f, size * 0.055f);
                using (var pen = new Pen(Color.FromArgb((int)(232 * alpha), 255, 255, 255), w))
                {
                    pen.StartCap = LineCap.Round;
                    pen.EndCap = LineCap.Round;
                    for (int i = 0; i < 6; i++)
                    {
                        double a = i * Math.PI / 3.0;
                        float ca = (float)Math.Cos(a), sa = (float)Math.Sin(a);
                        g.DrawLine(pen, c, c, c + ca * R * 0.94f, c + sa * R * 0.94f);

                        if (size >= 10)
                        {
                            float branch = R * 0.22f;
                            for (int k = 1; k <= 2; k++)
                            {
                                float t = 0.42f + 0.24f * k;
                                float bx = c + ca * R * 0.94f * t;
                                float by = c + sa * R * 0.94f * t;
                                for (int s = -1; s <= 1; s += 2)
                                {
                                    double ab = a + s * 0.85;
                                    g.DrawLine(pen, bx, by,
                                        bx + (float)Math.Cos(ab) * branch,
                                        by + (float)Math.Sin(ab) * branch);
                                }
                            }
                        }
                    }
                }

                using (var br = new SolidBrush(Color.FromArgb((int)(245 * alpha), 255, 255, 255)))
                {
                    float cr = Math.Max(0.6f, size * 0.05f);
                    g.FillEllipse(br, c - cr, c - cr, cr * 2f, cr * 2f);
                }
            }
            return bmp;
        }
    }

    internal sealed class SnowRenderer
    {
        private readonly int _w, _h;
        private readonly Options _opt;
        private readonly Random _rnd = new Random(20261204);
        private readonly List<Particle> _parts = new List<Particle>();
        private readonly SpriteCache _cache = new SpriteCache();
        private float _time;

        public float Wind { get; private set; }
        public SpriteCache Cache { get { return _cache; } }

        public float FallSpeed = 1f;
        public int Quality = 1;
        private float _densityScale = 1f;
        private bool _sparklesOn = true;

        public void SetQuality(int q)
        {
            Quality = q < 0 ? 0 : (q > 2 ? 2 : q);
            _densityScale = Quality == 0 ? 0.55f : (Quality == 2 ? 1.75f : 1f);
            _sparklesOn = Quality != 0;
            Rebuild();
        }

        public void Rebuild()
        {
            _parts.Clear();
            Build();
        }

        public SnowRenderer(int w, int h, Options opt)
        {
            _w = w;
            _h = h;
            _opt = opt;
            Build();
        }

        private float Rnd(float a, float b) { return a + (float)_rnd.NextDouble() * (b - a); }

        private void Build()
        {
            double area = (double)_w * _h;
            float d = _opt.Density * _densityScale;
            int baseCount = (int)Math.Max(80, Math.Min(6000, area / 2400.0 * d));

            int far = (int)(baseCount * 0.52);
            int mid = (int)(baseCount * 0.36);
            int near = (int)(baseCount * 0.12);
            int petals = _opt.Petals ? (int)(baseCount * 0.04) : 0;
            int dust = (_opt.Sparkles && _sparklesOn) ? (int)(baseCount * 0.03) : 0;

            for (int i = 0; i < far; i++) Add(Kind.Flake, 0);
            for (int i = 0; i < mid; i++) Add(Kind.Flake, 1);
            for (int i = 0; i < near; i++) Add(Kind.Crystal, 2);
            for (int i = 0; i < petals; i++) Add(Kind.Petal, 2);
            for (int i = 0; i < dust; i++) Add(Kind.Sparkle, 0);

            SortByDepth();
        }

        private void SortByDepth()
        {
            var order = new Dictionary<Kind, int>();
            order[Kind.FarBokeh] = 0;
            order[Kind.Flake] = 1;
            order[Kind.Petal] = 2;
            order[Kind.Crystal] = 3;
            order[Kind.NearBokeh] = 4;
            order[Kind.Sparkle] = 5;
            _parts.Sort(delegate(Particle a, Particle b) { return order[a.Kind].CompareTo(order[b.Kind]); });
        }

        private void Add(Kind k, int band)
        {
            var p = new Particle();
            p.Kind = k;
            p.Band = band;
            Respawn(p, true);
            _parts.Add(p);
        }

        private static int AlphaBucket(float a)
        {
            int pct = (int)Math.Round(a * 20f) * 5;
            if (pct < 5) pct = 5;
            if (pct > 100) pct = 100;
            return pct;
        }

        private void Respawn(Particle p, bool anywhere)
        {
            float m = 60f;
            p.X = Rnd(-m, _w + m);
            p.Y = anywhere ? Rnd(-_h * 0.15f, _h + m) : Rnd(-_h * 0.25f, -20f);
            p.Phase = Rnd(0f, (float)(Math.PI * 2));
            p.SwayFreq = Rnd(0.08f, 0.30f);
            p.PulseFreq = Rnd(0.5f, 2.1f);
            p.PulsePhase = Rnd(0f, (float)(Math.PI * 2));
            p.Rot = Rnd(0f, (float)(Math.PI * 2));

            float bake;
            switch (p.Kind)
            {
                case Kind.Flake:
                    if (p.Band == 0)
                    {
                        p.R = 0.8f + 1.7f * (float)Math.Pow(_rnd.NextDouble(), 1.6);
                        p.Alpha = Rnd(0.32f, 0.75f);
                        p.VY = Rnd(12f, 38f);
                        p.VX = Rnd(-4f, 4f);
                        p.SwayAmp = Rnd(1f, 5f);
                        p.SwayFreq = Rnd(0.05f, 0.18f);
                    }
                    else
                    {
                        p.R = 1.8f + 2.6f * (float)Math.Pow(_rnd.NextDouble(), 1.5);
                        p.Alpha = Rnd(0.42f, 0.86f);
                        p.VY = Rnd(38f, 84f);
                        p.VX = Rnd(-7f, 7f);
                        p.SwayAmp = Rnd(2f, 8f);
                    }
                    p.RotSpd = 0f;
                    bake = p.R;
                    break;
                case Kind.Crystal:
                    p.R = Rnd(3.2f, 6.4f);
                    p.Alpha = Rnd(0.55f, 0.95f);
                    p.VY = Rnd(70f, 130f);
                    p.VX = Rnd(-9f, 9f);
                    p.SwayAmp = Rnd(3f, 9f);
                    p.RotSpd = Rnd(-1.9f, 1.9f);
                    bake = p.R * 1.05f;
                    break;
                case Kind.Petal:
                    p.R = Rnd(4.2f, 9.0f);
                    p.Alpha = Rnd(0.55f, 0.95f);
                    p.VY = Rnd(30f, 62f);
                    p.VX = Rnd(-10f, 10f);
                    p.SwayAmp = Rnd(10f, 30f);
                    p.RotSpd = Rnd(-2.6f, 2.6f);
                    bake = p.R * 1.15f;
                    break;
                case Kind.Sparkle:
                    p.R = Rnd(1.6f, 3.0f);
                    p.Alpha = Rnd(0.35f, 0.8f);
                    p.VY = Rnd(14f, 46f);
                    p.VX = Rnd(-4f, 4f);
                    p.SwayAmp = Rnd(1f, 4f);
                    p.RotSpd = 0f;
                    bake = p.R * 1.16f;
                    break;
                default:
                    p.R = Rnd(3f, 8f);
                    p.Alpha = Rnd(0.10f, 0.30f);
                    p.VY = Rnd(10f, 40f);
                    p.VX = Rnd(-4f, 4f);
                    p.SwayAmp = Rnd(2f, 8f);
                    p.RotSpd = 0f;
                    bake = p.R;
                    break;
            }

            int size = (int)Math.Round(bake * 2f);
            if ((size & 1) != 0) size++;
            p.Sprite = _cache.Get(p.Kind, size, AlphaBucket(p.Alpha));
        }

        public void Update(float dt)
        {
            _time += dt;
            float gust = (float)(Math.Sin(_time * 0.31) * 0.75 + Math.Sin(_time * 0.87 + 1.9) * 0.42 + Math.Sin(_time * 0.17 + 0.6) * 0.5);
            Wind = 13f + 15f * gust;

            for (int i = 0; i < _parts.Count; i++)
            {
                Particle p = _parts[i];
                float windFactor;
                switch (p.Kind)
                {
                    case Kind.FarBokeh: windFactor = 0.35f; break;
                    case Kind.NearBokeh: windFactor = 1.35f; break;
                    case Kind.Petal: windFactor = 1.55f; break;
                    case Kind.Sparkle: windFactor = 0.7f; break;
                    default: windFactor = 1f; break;
                }

                float sway = (float)Math.Sin(_time * p.SwayFreq * 6.28318f + p.Phase) * p.SwayAmp;
                p.X += (p.VX + Wind * windFactor + sway) * dt;
                p.Y += p.VY * FallSpeed * dt;
                if (p.RotSpd != 0f) p.Rot += p.RotSpd * dt;

                float pad = p.R * 2f + 40f;
                if (p.Y - p.R > _h + 6f) { Respawn(p, false); continue; }
                if (p.X < -pad) p.X = _w + pad - 1f;
                else if (p.X > _w + pad) p.X = -pad + 1f;
            }
        }

        public void Draw(Canvas canvas)
        {
            for (int i = 0; i < _parts.Count; i++)
            {
                Particle p = _parts[i];
                float r = p.R;
                bool rotate = false;
                float cos = 1f, sin = 0f;

                if (p.Kind == Kind.Sparkle)
                {
                    float pulse = 0.72f + 0.38f * (float)Math.Sin(_time * p.PulseFreq * 2.2f + p.PulsePhase);
                    r = p.R * pulse;
                    if (r < 0.9f) continue;
                }
                else if (p.Kind == Kind.Petal)
                {
                    r = p.R * (0.86f + 0.18f * (float)Math.Sin(_time * p.PulseFreq + p.PulsePhase));
                    if (p.RotSpd != 0f)
                    {
                        rotate = true;
                        cos = (float)Math.Cos(p.Rot);
                        sin = (float)Math.Sin(p.Rot);
                    }
                }

                float stretch = 1f;
                if (p.Kind == Kind.Flake)
                    stretch = 1f + Math.Min(2.4f, p.VY * FallSpeed * 0.016f);

                canvas.DrawSpriteScaled(p.Sprite, p.X, p.Y, r, r * stretch, cos, sin, rotate);
            }
        }
    }

    internal sealed class WinRect
    {
        public IntPtr Hwnd;
        public Rectangle Bounds;
        public string Proc;
        public bool Minimized;
    }

    internal static class WindowTracker
    {
        private static readonly Dictionary<uint, string> _names = new Dictionary<uint, string>();

        private static string ProcName(uint pid)
        {
            lock (_names)
            {
                string n;
                if (_names.TryGetValue(pid, out n)) return n;
                try { n = Process.GetProcessById((int)pid).ProcessName.ToLowerInvariant(); }
                catch { n = ""; }
                if (_names.Count > 512) _names.Clear();
                _names[pid] = n;
                return n;
            }
        }

        public static List<WinRect> Snapshot(int excludePid, IntPtr excludeHwnd)
        {
            return Snap(excludePid, excludeHwnd, false);
        }

        public static List<WinRect> SnapshotApps(int excludePid, IntPtr excludeHwnd)
        {
            return Snap(excludePid, excludeHwnd, true);
        }

        private static List<WinRect> Snap(int excludePid, IntPtr excludeHwnd, bool broad)
        {
            var list = new List<WinRect>();

            Native.EnumWindows(delegate(IntPtr h, IntPtr l)
            {
                if (h == excludeHwnd) return true;
                if (!Native.IsWindowVisible(h)) return true;
                bool iconic = Native.IsIconic(h);
                if (!broad && iconic) return true;

                long style = Native.GetWindowLong(h, -16);
                if (!broad && (style & 0x00C00000) == 0) return true;   // WS_CAPTION
                int ex = Native.GetWindowLong(h, -20);
                if ((ex & 0x00000080) != 0) return true;                // WS_EX_TOOLWINDOW
                if (!broad && (ex & 0x00080000) != 0) return true;      // WS_EX_LAYERED

                uint pid;
                Native.GetWindowThreadProcessId(h, out pid);
                if ((int)pid == excludePid) return true;

                if (broad)
                {
                    var title = new StringBuilder(256);
                    Native.GetWindowText(h, title, 256);
                    if (title.Length == 0) return true;
                }

                int cloaked;
                if (Native.DwmGetWindowAttribute(h, 14, out cloaked, 4) == 0 && cloaked != 0) return true;

                RECT r;
                if (Native.DwmGetWindowAttribute(h, 9, out r, Marshal.SizeOf(typeof(RECT))) != 0)
                {
                    if (!Native.GetWindowRect(h, out r)) return true;
                }

                int w = r.Right - r.Left;
                int hgt = r.Bottom - r.Top;
                if (w < (broad ? 200 : 140) || hgt < (broad ? 120 : 70)) return true;
                if (w > 6000) return true;

                var item = new WinRect();
                item.Hwnd = h;
                item.Bounds = Rectangle.FromLTRB(r.Left, r.Top, r.Right, r.Bottom);
                item.Proc = ProcName(pid);
                item.Minimized = iconic;
                list.Add(item);
                return true;
            }, IntPtr.Zero);

            return list;
        }
    }

    internal sealed class Shelf
    {
        public IntPtr Hwnd;
        public float X0, X1, Y;
        public float MaxThickness, Phase;
        public int Z;
        public bool IsTaskbar;
        public float[] Col;
        public bool Plugged = true;
        public float PlugDX, PlugDY;
        public float SocketX, SocketY;
        public float Swing, SwingVel;
        public bool Screen;
        public float DriftK = 1f;
        public bool NoDrift;
    }

    internal sealed class Tractor
    {
        private const int SpriteSize = 128;
        private const float Center = 64f;
        private const float GroundOffset = 12f;    // земля спрайта на y=76 при центре 64
        private const float RearOffsetX = -28f;
        private const float FrontOffsetX = 34f;
        private const float RearR = 18f;
        private const float FrontR = 10f;

        private readonly SpriteData _bodyR, _bodyL, _wheelBig, _wheelSmall, _glow;

        public float Scale;
        public float X;
        public int Dir = 1;
        public float Speed = 130f;
        public float WheelAngle;
        public float Pile;
        public float BaseY;
        public float MinX = -100000f;
        public float MaxX = 100000f;
        public Shelf Track;
        private float _time;

        public Tractor(float scale)
        {
            Scale = scale;
            _bodyR = BakeBody(false);
            _bodyL = BakeBody(true);
            _wheelBig = BakeWheel((int)RearR, 16);
            _wheelSmall = BakeWheel((int)FrontR, 10);
            _glow = BakeGlow();
        }

        public void Update(float dt)
        {
            _time += dt;
            X += Dir * Speed * dt;
            WheelAngle += Dir * Speed * dt / (RearR * Scale);

            float pad = 62f * Scale;
            float min = MinX, max = MaxX;
            if (max - min < pad * 2f)
            {
                float mid = (min + max) * 0.5f;
                min = mid - pad;
                max = mid + pad;
            }
            if (X > max) { X = max; Dir = -1; Pile = 0f; }
            if (X < min) { X = min; Dir = 1; Pile = 0f; }

            if (Pile < 16f) Pile += dt * 4.2f;
        }

        public float BladeX { get { return X + Dir * 58f * Scale; } }

        // Точка выхлопной трубы в координатах экрана.
        public void ExhaustPoint(out float x, out float y)
        {
            float k = Scale;
            float cy = BaseY - GroundOffset * k + (float)Math.Sin(_time * 7.5f) * 0.8f * k;
            x = X + Dir * (66f - Center) * k;
            y = cy + (8f - Center) * k;
        }

        public void Draw(Canvas c)
        {
            float k = Scale;
            float bob = (float)Math.Sin(_time * 7.5f) * 0.8f * k;
            float cy = BaseY - GroundOffset * k + bob;
            float cos = (float)Math.Cos(WheelAngle);
            float sin = (float)Math.Sin(WheelAngle);

            float rb = RearR * k, rf = FrontR * k;
            float bx = X + (Dir > 0 ? RearOffsetX : -RearOffsetX) * k;
            float fx = X + (Dir > 0 ? FrontOffsetX : -FrontOffsetX) * k;

            c.DrawSprite(_wheelBig, bx, cy - 6f * k, rb, cos, sin, true);
            c.DrawSprite(_wheelSmall, fx, cy + 2f * k, rf, cos, sin, true);
            c.DrawSprite(Dir > 0 ? _bodyR : _bodyL, X, cy, Center * k, 1f, 0f, false);

            // проблесковый маячок на крыше
            float pulse = 0.5f + 0.5f * (float)Math.Sin(_time * 5.2);
            float gx = X + Dir * (62f - Center) * k;
            float gy = cy + (5f - Center) * k;
            c.DrawSprite(_glow, gx, gy, (6f + 4f * pulse) * k, 1f, 0f, false);

            if (Pile > 0.6f)
            {
                float px = BladeX;
                c.DrawRidge(px - 16f * k, px + 20f * k, BaseY, Pile, 1.7f, 3, false);
            }
        }

        private static SpriteData BakeBody(bool left)
        {
            var bmp = new Bitmap(SpriteSize, SpriteSize, PixelFormat.Format32bppPArgb);
            using (var g = Graphics.FromImage(bmp))
            {
                Sprites.Prep(g);
                g.Clear(Color.Transparent);
                if (left)
                {
                    g.TranslateTransform(SpriteSize, 0);
                    g.ScaleTransform(-1, 1);
                }
                var orange = Color.FromArgb(255, 196, 30, 38);
                var orangeLight = Color.FromArgb(255, 234, 76, 78);
                var orangeMid = Color.FromArgb(255, 208, 38, 44);
                var orangeDark = Color.FromArgb(255, 118, 14, 20);
                var bladeOrange = Color.FromArgb(255, 226, 112, 34);
                var bladeOrangeDark = Color.FromArgb(255, 176, 72, 16);
                var cabDark = Color.FromArgb(255, 44, 46, 52);
                var glass = Color.FromArgb(255, 36, 50, 70);
                var glassLight = Color.FromArgb(255, 120, 160, 194);
                var steel = Color.FromArgb(255, 156, 166, 178);
                var steelDark = Color.FromArgb(255, 90, 100, 114);
                var snowCol = Color.FromArgb(255, 246, 251, 255);

                // тень на земле
                using (var sh = new SolidBrush(Color.FromArgb(72, 0, 0, 0)))
                    g.FillEllipse(sh, 10, 68, 116, 14);

                // задняя навеска
                using (var br = new SolidBrush(Color.FromArgb(255, 54, 58, 66))) g.FillRectangle(br, 16, 55, 14, 10);
                using (var br = new SolidBrush(Color.FromArgb(255, 40, 44, 50))) g.FillRectangle(br, 14, 60, 8, 6);

                // рама
                using (var br = new SolidBrush(Color.FromArgb(255, 44, 48, 54))) g.FillRectangle(br, 24, 53, 78, 8);

                // крыло над задним колесом
                using (var gp = new GraphicsPath())
                {
                    gp.AddArc(14, 36, 44, 44, 200, 140);
                    gp.AddArc(20, 42, 32, 32, 340, -140);
                    gp.CloseFigure();
                    using (var lg = new LinearGradientBrush(new Rectangle(14, 36, 44, 44), orangeMid, orangeDark, 90f))
                        g.FillPath(lg, gp);
                }

                // кабина
                PointF[] cab = { new PointF(26, 57), new PointF(65, 57), new PointF(67, 23), new PointF(28, 23) };
                using (var lg = new LinearGradientBrush(new Rectangle(24, 19, 44, 38), orangeLight, orangeDark, 90f))
                    g.FillPolygon(lg, cab);
                using (var br = new SolidBrush(Color.FromArgb(70, 84, 26, 14)))
                    g.FillRectangle(br, 26, 23, 5, 34);

                // чёрные стойки кабины
                using (var br = new SolidBrush(cabDark))
                {
                    g.FillRectangle(br, 29, 23, 4, 34);
                    g.FillRectangle(br, 61, 23, 4, 34);
                }

                // стекло двери
                PointF[] glassPts = { new PointF(33, 28), new PointF(61, 28), new PointF(58, 50), new PointF(33, 50) };
                using (var lg = new LinearGradientBrush(new Rectangle(32, 27, 30, 24), glassLight, glass, 100f))
                    g.FillPolygon(lg, glassPts);
                using (var pen = new Pen(Color.FromArgb(255, 74, 84, 100), 2f))
                    g.DrawPolygon(pen, glassPts);
                using (var br = new SolidBrush(Color.FromArgb(95, 226, 242, 255)))
                    g.FillPolygon(br, new PointF[] { new PointF(36, 30), new PointF(44, 30), new PointF(36, 48), new PointF(36, 38) });

                // водитель
                using (var br = new SolidBrush(Color.FromArgb(220, 20, 24, 32)))
                {
                    g.FillEllipse(br, 45, 29, 9, 9);
                    g.FillRectangle(br, 40, 38, 17, 10);
                }

                // ручка двери
                using (var br = new SolidBrush(Color.FromArgb(255, 246, 226, 190))) g.FillRectangle(br, 35, 45, 7, 2);

                // крыша с козырьком
                using (var br = new SolidBrush(cabDark)) g.FillRectangle(br, 19, 14, 54, 2);
                using (var br = new SolidBrush(orangeMid)) g.FillRectangle(br, 20, 16, 52, 8);
                using (var br = new SolidBrush(orangeDark)) g.FillRectangle(br, 20, 23, 52, 2);
                using (var br = new SolidBrush(Color.FromArgb(130, 255, 190, 188))) g.FillRectangle(br, 22, 17, 48, 2);

                // проблесковый маячок
                using (var br = new SolidBrush(Color.FromArgb(255, 60, 64, 72))) g.FillRectangle(br, 56, 12, 12, 3);
                using (var br = new SolidBrush(Color.FromArgb(255, 236, 132, 32))) g.FillEllipse(br, 58, 5, 8, 9);
                using (var br = new SolidBrush(Color.FromArgb(180, 255, 214, 150))) g.FillEllipse(br, 60, 7, 4, 4);

                // капот
                PointF[] hood = { new PointF(65, 34), new PointF(102, 40), new PointF(106, 46), new PointF(106, 58), new PointF(65, 58) };
                using (var lg = new LinearGradientBrush(new Rectangle(65, 34, 41, 24), orangeLight, orangeMid, 90f))
                    g.FillPolygon(lg, hood);
                using (var br = new SolidBrush(orangeDark))
                    g.FillRectangle(br, 65, 56, 41, 3);
                using (var pen = new Pen(Color.FromArgb(110, 120, 40, 24), 1f))
                {
                    g.DrawLine(pen, 74, 44, 98, 49);
                    g.DrawLine(pen, 74, 49, 98, 54);
                }

                // решётка
                using (var br = new SolidBrush(Color.FromArgb(255, 48, 54, 62))) g.FillRectangle(br, 102, 43, 5, 15);
                using (var pen = new Pen(Color.FromArgb(255, 96, 104, 116), 1f))
                {
                    for (int i = 0; i < 4; i++) g.DrawLine(pen, 103, 45 + i * 3, 106, 45 + i * 3);
                }

                // фара
                using (var br = new SolidBrush(Color.FromArgb(90, 255, 236, 180))) g.FillEllipse(br, 93, 42, 9, 9);
                using (var br = new SolidBrush(Color.FromArgb(255, 255, 238, 176))) g.FillEllipse(br, 95, 44, 5, 5);

                // выхлопная труба
                using (var br = new SolidBrush(Color.FromArgb(255, 62, 68, 78))) g.FillRectangle(br, 64, 8, 5, 26);
                using (var br = new SolidBrush(Color.FromArgb(255, 104, 112, 124))) g.FillRectangle(br, 62, 5, 9, 4);
                using (var br = new SolidBrush(Color.FromArgb(255, 80, 86, 96))) g.FillRectangle(br, 63, 20, 7, 2);

                // подножка
                using (var br = new SolidBrush(Color.FromArgb(255, 48, 54, 62))) g.FillRectangle(br, 56, 54, 13, 7);
                using (var br = new SolidBrush(Color.FromArgb(255, 40, 44, 52))) g.FillRectangle(br, 57, 61, 11, 3);

                // передний мост
                using (var br = new SolidBrush(Color.FromArgb(255, 52, 56, 64))) g.FillRectangle(br, 86, 58, 22, 5);

                // отвал
                PointF[] blade =
                {
                    new PointF(104, 36), new PointF(118, 46), new PointF(124, 60),
                    new PointF(118, 76), new PointF(110, 76), new PointF(114, 60), new PointF(106, 48)
                };
                using (var lg = new LinearGradientBrush(new Rectangle(104, 36, 20, 40), bladeOrange, bladeOrangeDark, 30f))
                    g.FillPolygon(lg, blade);
                using (var pen = new Pen(Color.FromArgb(255, 246, 250, 255), 2f))
                    g.DrawLine(pen, 118, 75, 124, 60);
                using (var br = new SolidBrush(snowCol))
                    g.FillPolygon(br, new PointF[]
                    {
                        new PointF(104, 36), new PointF(118, 46), new PointF(121, 51),
                        new PointF(110, 40), new PointF(105, 37)
                    });

                // белая пластина на отвале
                using (var br = new SolidBrush(Color.FromArgb(255, 244, 246, 250))) g.FillRectangle(br, 110, 56, 11, 7);
                using (var br = new SolidBrush(Color.FromArgb(255, 214, 66, 40))) g.FillRectangle(br, 111, 58, 3, 3);
                using (var br = new SolidBrush(Color.FromArgb(255, 150, 156, 168))) g.FillRectangle(br, 115, 57, 5, 2);

                // флажок на правом краю отвала
                using (var br = new SolidBrush(Color.FromArgb(255, 38, 40, 46))) g.FillRectangle(br, 121, 14, 2, 22);
                using (var br = new SolidBrush(Color.FromArgb(255, 232, 96, 42)))
                    g.FillPolygon(br, new PointF[] { new PointF(123, 14), new PointF(127, 18), new PointF(123, 23) });
                using (var br = new SolidBrush(Color.FromArgb(255, 60, 66, 74)))
                {
                    g.FillRectangle(br, 92, 52, 18, 3);
                    g.FillRectangle(br, 90, 58, 20, 3);
                }
                using (var br = new SolidBrush(Color.FromArgb(255, 150, 158, 170))) g.FillRectangle(br, 92, 46, 12, 4);
                using (var br = new SolidBrush(Color.FromArgb(255, 200, 206, 216))) g.FillRectangle(br, 102, 47, 8, 2);

                // грязь
                using (var br = new SolidBrush(Color.FromArgb(50, 70, 46, 24)))
                {
                    g.FillEllipse(br, 72, 50, 8, 4);
                    g.FillEllipse(br, 34, 48, 6, 3);
                    g.FillEllipse(br, 90, 54, 7, 3);
                }
            }
            SpriteData data = Sprites.FromBitmap(bmp);
            bmp.Dispose();
            return data;
        }

        private static SpriteData BakeGlow()
        {
            int s = 64;
            var bmp = new Bitmap(s, s, PixelFormat.Format32bppPArgb);
            using (var g = Graphics.FromImage(bmp))
            {
                Sprites.Prep(g);
                g.Clear(Color.Transparent);
                using (var gp = new GraphicsPath())
                {
                    gp.AddEllipse(1, 1, s - 2, s - 2);
                    using (var pgb = new PathGradientBrush(gp))
                    {
                        pgb.CenterColor = Color.FromArgb(200, 255, 172, 64);
                        pgb.SurroundColors = new[] { Color.FromArgb(0, 255, 120, 40) };
                        pgb.FocusScales = new PointF(0.05f, 0.05f);
                        g.FillPath(pgb, gp);
                    }
                }
            }
            SpriteData d = Sprites.FromBitmap(bmp);
            bmp.Dispose();
            return d;
        }

        private static SpriteData BakeWheel(int r, int lugs)
        {
            int s = r * 2 + 4;
            var bmp = new Bitmap(s, s, PixelFormat.Format32bppPArgb);
            using (var g = Graphics.FromImage(bmp))
            {
                Sprites.Prep(g);
                g.Clear(Color.Transparent);
                float c = s / 2f;

                using (var br = new SolidBrush(Color.FromArgb(255, 34, 37, 42)))
                    g.FillEllipse(br, c - r, c - r, r * 2f, r * 2f);

                using (var pen = new Pen(Color.FromArgb(255, 20, 22, 26), Math.Max(1.4f, r * 0.17f)))
                {
                    for (int i = 0; i < lugs; i++)
                    {
                        double a = i * Math.PI * 2 / lugs;
                        float ca = (float)Math.Cos(a), sa = (float)Math.Sin(a);
                        g.DrawLine(pen, c + ca * r * 0.80f, c + sa * r * 0.80f, c + ca * r, c + sa * r);
                    }
                }

                using (var br = new SolidBrush(Color.FromArgb(255, 232, 236, 242)))
                    g.FillEllipse(br, c - r * 0.60f, c - r * 0.60f, r * 1.20f, r * 1.20f);
                using (var br = new SolidBrush(Color.FromArgb(255, 250, 252, 255)))
                    g.FillEllipse(br, c - r * 0.46f, c - r * 0.46f, r * 0.92f, r * 0.92f);

                using (var pen = new Pen(Color.FromArgb(255, 118, 126, 138), Math.Max(1.2f, r * 0.13f)))
                {
                    for (int i = 0; i < 5; i++)
                    {
                        double a = i * Math.PI * 2 / 5 + 0.35;
                        g.DrawLine(pen, c, c, c + (float)Math.Cos(a) * r * 0.44f, c + (float)Math.Sin(a) * r * 0.44f);
                    }
                }
                using (var br = new SolidBrush(Color.FromArgb(255, 92, 100, 112)))
                    g.FillEllipse(br, c - r * 0.16f, c - r * 0.16f, r * 0.32f, r * 0.32f);
            }
            SpriteData d = Sprites.FromBitmap(bmp);
            bmp.Dispose();
            return d;
        }
    }

    internal struct Spray
    {
        public float X, Y, VX, VY, Life, Max, Size;
    }

    internal sealed class SnowField
    {
        private readonly int _w, _h, _ox, _oy, _pid;
        private readonly IntPtr _self;
        private readonly Options _opt;
        private readonly Random _rnd = new Random(777);
        private readonly List<Shelf> _shelves = new List<Shelf>();
        private readonly List<RectangleF> _zRects = new List<RectangleF>();
        private readonly List<Spray> _spray = new List<Spray>();
        private readonly List<Spray> _smoke = new List<Spray>();
        private readonly SpriteData _spraySprite;
        private readonly SpriteData _smokeSprite;
        private SpriteData _socketSprite;
        private SpriteData _plugSprite;
        private float _smokeTimer;
        private float _refreshIn = 0.2f;
        private readonly List<Tractor> _tractors = new List<Tractor>();
        private Tractor _dragTractorObj;
        private float _tractorSpeed = 130f;
        private int _tractorCount = 1;
        private float _driftMax = 8.5f;
        private float _driftGrow = 2f;
        private bool _demo;
        private float _time;

        private bool _dragTractor;
        private Shelf _dragShelf;
        private float _grabDX, _grabDY;
        private float _mouseX = -10000f, _mouseY = -10000f;
        private readonly SpriteData[] _classic;
        private readonly SpriteData[] _hue = new SpriteData[36];
        private int _garlandMode;
        private float _garlandSpeed = 1f;
        private float _garlandBrightness = 1f;
        private int _garlandWhere;
        private float _garlandSize = 1f;
        private float _garlandSpan = 52f;
        private int _garlandAnim;
        private readonly Shelf _screenShelf = new Shelf();
        private float _garlandHue = 0.55f;
        private float _garlandSat = 0.85f;
        private float _garlandVal = 1f;
        private SpriteData _customBulb;

        private readonly HashSet<string> _hiddenApps = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        private readonly HashSet<string> _noDriftApps = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        private readonly List<Rectangle> _hideRects = new List<Rectangle>();

        public HashSet<string> HiddenApps { get { return _hiddenApps; } }
        private IntPtr _mouseHook;
        private Native.LowLevelMouseProc _hookProc;
        private int _diagCount;
        private int _lastPosSec;
        private bool _hover;

        public SnowField(int w, int h, int ox, int oy, Options opt, SpriteCache cache, IntPtr self, int pid)
        {
            _w = w; _h = h; _ox = ox; _oy = oy;
            _opt = opt;
            _self = self;
            _pid = pid;
            _spraySprite = cache.Get(Kind.Flake, 12, 92);
            _smokeSprite = cache.Get(Kind.NearBokeh, 28, 20);
            _classic = new SpriteData[]
            {
                BakeBulb(Color.FromArgb(255, 255, 206, 118)),
                BakeBulb(Color.FromArgb(255, 255, 86, 84)),
                BakeBulb(Color.FromArgb(255, 112, 236, 138)),
                BakeBulb(Color.FromArgb(255, 104, 170, 255)),
                BakeBulb(Color.FromArgb(255, 246, 140, 224))
            };
            _driftMax = opt.DriftMax;
            _driftGrow = opt.DriftGrow;
            _tractorCount = opt.TractorCount < 1 ? 1 : (opt.TractorCount > 6 ? 6 : opt.TractorCount);
            if (opt.Tractor) RebuildTractors();
            _garlandMode = opt.GarlandMode < 0 ? 0 : (opt.GarlandMode > 2 ? 2 : opt.GarlandMode);
            _garlandSpeed = opt.GarlandSpeed;
            _garlandBrightness = opt.GarlandBrightness;
            _garlandWhere = opt.GarlandWhere;
            _garlandSize = opt.GarlandSize;
            _garlandSpan = opt.GarlandSpan;
            _garlandAnim = opt.GarlandAnim;
            _screenShelf.Screen = true;
            _screenShelf.Phase = 0.9f;
            _screenShelf.Col = null;
            _screenShelf.X0 = 0;
            _screenShelf.X1 = w;
            _screenShelf.Y = 2f;
            _screenShelf.SocketX = 14f;
            _screenShelf.SocketY = 4f;
            Refresh();
            InstallHook();
        }

        private static SpriteData BakeBulb(Color color)
        {
            int s = 64;
            var bmp = new Bitmap(s, s, PixelFormat.Format32bppPArgb);
            using (var g = Graphics.FromImage(bmp))
            {
                Sprites.Prep(g);
                g.Clear(Color.Transparent);
                float c = s / 2f;

                using (var gp = new GraphicsPath())
                {
                    gp.AddEllipse(1, 1, s - 2, s - 2);
                    using (var pgb = new PathGradientBrush(gp))
                    {
                        pgb.CenterColor = Color.FromArgb(62, color);
                        pgb.SurroundColors = new[] { Color.FromArgb(0, color) };
                        pgb.FocusScales = new PointF(0.02f, 0.02f);
                        g.FillPath(pgb, gp);
                    }
                }

                using (var gp = new GraphicsPath())
                {
                    gp.AddEllipse(c - s * 0.30f, c - s * 0.30f, s * 0.60f, s * 0.60f);
                    using (var pgb = new PathGradientBrush(gp))
                    {
                        pgb.CenterColor = Color.FromArgb(150, color);
                        pgb.SurroundColors = new[] { Color.FromArgb(0, color) };
                        pgb.FocusScales = new PointF(0.04f, 0.04f);
                        g.FillPath(pgb, gp);
                    }
                }

                using (var br = new SolidBrush(Color.FromArgb(238, color)))
                    g.FillEllipse(br, c - 6f, c - 6f, 12f, 12f);
                using (var br = new SolidBrush(Color.FromArgb(250, Mix(color, Color.White, 0.55f))))
                    g.FillEllipse(br, c - 3.4f, c - 3.4f, 6.8f, 6.8f);
                using (var br = new SolidBrush(Color.FromArgb(255, 255, 255, 255)))
                    g.FillEllipse(br, c - 1.7f, c - 1.7f, 3.4f, 3.4f);
            }
            SpriteData d = Sprites.FromBitmap(bmp);
            bmp.Dispose();
            return d;
        }

        private static Color Mix(Color a, Color b, float t)
        {
            return Color.FromArgb(255,
                (int)Math.Round(a.R + (b.R - a.R) * t),
                (int)Math.Round(a.G + (b.G - a.G) * t),
                (int)Math.Round(a.B + (b.B - a.B) * t));
        }

        internal static Color Hsv(float h, float s, float v)
        {
            h = h - (float)Math.Floor(h);
            float hh = h * 6f;
            int i = (int)Math.Floor(hh);
            float f = hh - i;
            float p = v * (1f - s);
            float q = v * (1f - s * f);
            float t = v * (1f - s * (1f - f));
            float r, g, b;
            switch (i % 6)
            {
                case 0: r = v; g = t; b = p; break;
                case 1: r = q; g = v; b = p; break;
                case 2: r = p; g = v; b = t; break;
                case 3: r = p; g = q; b = v; break;
                case 4: r = t; g = p; b = v; break;
                default: r = v; g = p; b = q; break;
            }
            return Color.FromArgb(255, (int)(r * 255f), (int)(g * 255f), (int)(b * 255f));
        }

        private SpriteData HueBulb(float hue)
        {
            hue = hue - (float)Math.Floor(hue);
            int idx = (int)(hue * 36f);
            if (idx < 0) idx = 0;
            if (idx > 35) idx = 35;
            SpriteData sp = _hue[idx];
            if (sp == null)
            {
                sp = BakeBulb(Hsv(idx / 36f, 0.82f, 1f));
                _hue[idx] = sp;
            }
            return sp;
        }

        private static float Bez(float a, float b, float c, float t)
        {
            float u = 1f - t;
            return u * u * a + 2f * u * t * b + t * t * c;
        }

        private static GraphicsPath RoundRect(RectangleF r, float rad)
        {
            var gp = new GraphicsPath();
            float d = rad * 2f;
            gp.AddArc(r.X, r.Y, d, d, 180f, 90f);
            gp.AddArc(r.Right - d, r.Y, d, d, 270f, 90f);
            gp.AddArc(r.Right - d, r.Bottom - d, d, d, 0f, 90f);
            gp.AddArc(r.X, r.Bottom - d, d, d, 90f, 90f);
            gp.CloseFigure();
            return gp;
        }

        private static SpriteData Downscale(Bitmap src, int size)
        {
            var bmp = new Bitmap(size, size, PixelFormat.Format32bppPArgb);
            using (var g = Graphics.FromImage(bmp))
            {
                g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                g.PixelOffsetMode = PixelOffsetMode.HighQuality;
                g.CompositingMode = CompositingMode.SourceCopy;
                g.DrawImage(src, new Rectangle(0, 0, size, size));
            }
            SpriteData d = Sprites.FromBitmap(bmp);
            bmp.Dispose();
            return d;
        }

        private static void DrawScrew(Graphics g, float cx, float cy)
        {
            using (var gp = new GraphicsPath())
            {
                gp.AddEllipse(cx - 1.8f, cy - 1.8f, 3.6f, 3.6f);
                using (var pgb = new PathGradientBrush(gp))
                {
                    pgb.CenterColor = Color.FromArgb(255, 238, 242, 247);
                    pgb.SurroundColors = new[] { Color.FromArgb(255, 126, 132, 142) };
                    pgb.FocusScales = new PointF(0.2f, 0.2f);
                    g.FillPath(pgb, gp);
                }
            }
            using (var pen = new Pen(Color.FromArgb(210, 74, 79, 88), 0.55f))
                g.DrawLine(pen, cx - 1.1f, cy, cx + 1.1f, cy);
        }

        private static SpriteData BakeSocketSprite()
        {
            const int S = 48, K = 4;
            using (var big = new Bitmap(S * K, S * K, PixelFormat.Format32bppPArgb))
            {
                using (var g = Graphics.FromImage(big))
                {
                    Sprites.Prep(g);
                    g.Clear(Color.Transparent);
                    g.ScaleTransform(K, K);

                    using (var br = new SolidBrush(Color.FromArgb(52, 18, 24, 34)))
                    using (var gp = RoundRect(new RectangleF(7.6f, 12.4f, 35f, 27f), 4.6f))
                        g.FillPath(br, gp);

                    using (var gp = RoundRect(new RectangleF(6f, 10f, 36f, 28f), 4f))
                    {
                        using (var lg = new LinearGradientBrush(new RectangleF(6f, 10f, 36f, 28f),
                            Color.FromArgb(255, 248, 249, 251), Color.FromArgb(255, 208, 212, 218), 90f))
                            g.FillPath(lg, gp);
                        using (var pen = new Pen(Color.FromArgb(255, 166, 172, 182), 0.8f))
                            g.DrawPath(pen, gp);
                    }

                    using (var gp = RoundRect(new RectangleF(7.3f, 11.3f, 33.4f, 25.4f), 3.3f))
                    using (var pen = new Pen(Color.FromArgb(150, 255, 255, 255), 0.7f))
                        g.DrawPath(pen, gp);

                    using (var gp = RoundRect(new RectangleF(11f, 15f, 26f, 18f), 2.4f))
                    {
                        using (var br = new SolidBrush(Color.FromArgb(255, 78, 82, 90)))
                            g.FillPath(br, gp);
                        using (var pen = new Pen(Color.FromArgb(255, 50, 53, 60), 0.8f))
                            g.DrawPath(pen, gp);
                    }

                    using (var br = new SolidBrush(Color.FromArgb(255, 16, 17, 20)))
                    {
                        g.FillEllipse(br, 15.6f, 21.2f, 6.8f, 6.8f);
                        g.FillEllipse(br, 25.6f, 21.2f, 6.8f, 6.8f);
                    }
                    using (var pen = new Pen(Color.FromArgb(140, 128, 134, 146), 0.6f))
                    {
                        g.DrawArc(pen, 15.6f, 21.2f, 6.8f, 6.8f, 15f, 150f);
                        g.DrawArc(pen, 25.6f, 21.2f, 6.8f, 6.8f, 15f, 150f);
                    }

                    using (var lg = new LinearGradientBrush(new RectangleF(9.8f, 19.4f, 2.4f, 9.2f),
                        Color.FromArgb(255, 214, 220, 228), Color.FromArgb(255, 128, 134, 146), 0f))
                    {
                        g.FillRectangle(lg, 9.8f, 19.4f, 2.4f, 9.2f);
                        g.FillRectangle(lg, 35.8f, 19.4f, 2.4f, 9.2f);
                    }

                    DrawScrew(g, 24f, 12.4f);
                    DrawScrew(g, 24f, 35.6f);

                    using (var br = new SolidBrush(Color.FromArgb(215, 250, 253, 255)))
                    {
                        g.FillEllipse(br, 6.6f, 8.6f, 8.4f, 3.2f);
                        g.FillEllipse(br, 15.2f, 8.1f, 11.4f, 3.5f);
                        g.FillEllipse(br, 27.2f, 8.8f, 7.6f, 2.9f);
                        g.FillEllipse(br, 34.6f, 9.6f, 6.2f, 2.4f);
                    }
                }
                return Downscale(big, S);
            }
        }

        private static SpriteData BakePlugSprite()
        {
            const int S = 36, K = 4;
            using (var big = new Bitmap(S * K, S * K, PixelFormat.Format32bppPArgb))
            {
                using (var g = Graphics.FromImage(big))
                {
                    Sprites.Prep(g);
                    g.Clear(Color.Transparent);
                    g.TranslateTransform(S * K, 0);
                    g.ScaleTransform(-1, 1);
                    g.ScaleTransform(K, K);

                    using (var br = new SolidBrush(Color.FromArgb(58, 18, 24, 34)))
                    using (var gp = RoundRect(new RectangleF(9.4f, 13.2f, 20f, 15f), 3.4f))
                        g.FillPath(br, gp);

                    using (var gp = RoundRect(new RectangleF(4.8f, 14.2f, 7f, 7.6f), 2.2f))
                    using (var br = new SolidBrush(Color.FromArgb(255, 88, 93, 102)))
                        g.FillPath(br, gp);
                    using (var pen = new Pen(Color.FromArgb(120, 40, 43, 50), 0.5f))
                    {
                        g.DrawLine(pen, 6.2f, 14.8f, 6.2f, 21.2f);
                        g.DrawLine(pen, 7.6f, 14.8f, 7.6f, 21.2f);
                    }

                    using (var gp = RoundRect(new RectangleF(8f, 10f, 20f, 16f), 3.4f))
                    {
                        using (var lg = new LinearGradientBrush(new RectangleF(8f, 10f, 20f, 16f),
                            Color.FromArgb(255, 247, 246, 242), Color.FromArgb(255, 189, 190, 194), 90f))
                            g.FillPath(lg, gp);
                        using (var pen = new Pen(Color.FromArgb(255, 138, 141, 148), 0.9f))
                            g.DrawPath(pen, gp);
                    }

                    using (var gp = RoundRect(new RectangleF(9.2f, 11.2f, 17.6f, 13.4f), 2.8f))
                    using (var pen = new Pen(Color.FromArgb(160, 255, 255, 255), 0.7f))
                        g.DrawPath(pen, gp);

                    using (var pen = new Pen(Color.FromArgb(110, 104, 108, 118), 0.7f))
                        g.DrawLine(pen, 17.2f, 11.2f, 17.2f, 24.8f);
                }
                return Downscale(big, S);
            }
        }

        public string SelfTest()
        {
            var sb = new StringBuilder();
            sb.AppendLine("shelves=" + _shelves.Count);

            Shelf fs = null;
            for (int i = 0; i < _shelves.Count; i++)
            {
                Shelf sh = _shelves[i];
                if (!sh.IsTaskbar && sh.X1 - sh.X0 >= 240f) { fs = sh; break; }
            }
            if (fs != null)
            {
                bool before = fs.Plugged;
                float gx = fs.SocketX + 40f, gy = fs.SocketY + 12f;
                HandleMouse(0x201, gx, gy);
                HandleMouse(0x200, fs.SocketX + 110f, gy);
                HandleMouse(0x202, fs.SocketX + 110f, gy);
                sb.AppendLine("plug pull: before=" + before + " after=" + fs.Plugged);

                float hx, hy;
                HangingCenter(fs, out hx, out hy);
                HandleMouse(0x201, hx, hy);
                HandleMouse(0x200, fs.SocketX + 40f, fs.SocketY + 12f);
                HandleMouse(0x202, fs.SocketX + 40f, fs.SocketY + 12f);
                sb.AppendLine("plug back: " + fs.Plugged);
            }

            Shelf win = null;
            for (int i = 0; i < _shelves.Count; i++) if (!_shelves[i].IsTaskbar) { win = _shelves[i]; break; }
            if (_tractors.Count > 0 && win != null)
            {
                Tractor t = _tractors[0];
                float tx = (win.X0 + win.X1) * 0.5f;
                HandleMouse(0x201, t.X, t.BaseY - 20f);
                HandleMouse(0x200, tx, win.Y - 20f);
                HandleMouse(0x202, tx, win.Y - 20f);
                sb.AppendLine("track=" + (t.Track == null ? "taskbar" : "window")
                    + " baseY=" + t.BaseY.ToString("0") + " winY=" + win.Y.ToString("0"));
            }
            return sb.ToString();
        }

        public void Dispose()
        {
            if (_mouseHook != IntPtr.Zero)
            {
                Native.UnhookWindowsHookEx(_mouseHook);
                _mouseHook = IntPtr.Zero;
            }
        }

        public void SetTractor(bool on)
        {
            _opt.Tractor = on;
            RebuildTractors();
        }

        private void RebuildTractors()
        {
            _tractors.Clear();
            _dragTractorObj = null;
            _dragTractor = false;
            if (!_opt.Tractor) return;
            float k = Math.Max(1.0f, Math.Min(1.6f, _h / 850f));
            for (int i = 0; i < _tractorCount; i++)
            {
                var t = new Tractor(k) { Speed = _tractorSpeed * (0.85f + 0.11f * i) };
                t.X = _w * 0.18f + i * 160f;
                t.Dir = (i % 2 == 0) ? 1 : -1;
                _tractors.Add(t);
            }
        }

        public float TractorSpeed
        {
            get { return _tractorSpeed; }
            set
            {
                _tractorSpeed = Math.Max(20f, Math.Min(400f, value));
                for (int i = 0; i < _tractors.Count; i++) _tractors[i].Speed = _tractorSpeed;
            }
        }

        public int TractorCount
        {
            get { return _tractorCount; }
            set
            {
                int v = Math.Max(1, Math.Min(6, value));
                if (v == _tractorCount) return;
                _tractorCount = v;
                RebuildTractors();
            }
        }

        public float DriftMax
        {
            get { return _driftMax; }
            set
            {
                _driftMax = Math.Max(2f, Math.Min(40f, value));
                ApplyDriftLimits();
            }
        }

        public float DriftGrow
        {
            get { return _driftGrow; }
            set { _driftGrow = Math.Max(0.2f, Math.Min(8f, value)); }
        }

        private void ApplyDriftLimits()
        {
            for (int i = 0; i < _shelves.Count; i++)
            {
                Shelf s = _shelves[i];
                if (s.Col == null) continue;
                s.MaxThickness = s.NoDrift ? 0f : (s.IsTaskbar ? _driftMax * 2.1f : Math.Max(3f, _driftMax * s.DriftK));
                for (int x = 0; x < s.Col.Length; x++)
                    if (s.Col[x] > s.MaxThickness) s.Col[x] = s.MaxThickness;
            }
        }

        public int GarlandMode
        {
            get { return _garlandMode; }
            set { _garlandMode = value < 0 ? 0 : (value > 3 ? 3 : value); }
        }

        public float GarlandHue
        {
            get { return _garlandHue; }
            set { _garlandHue = value - (float)Math.Floor(value); _customBulb = null; }
        }

        public float GarlandSat
        {
            get { return _garlandSat; }
            set { _garlandSat = Math.Max(0f, Math.Min(1f, value)); _customBulb = null; }
        }

        public float GarlandVal
        {
            get { return _garlandVal; }
            set { _garlandVal = Math.Max(0.2f, Math.Min(1f, value)); _customBulb = null; }
        }

        public void ApplyHiddenApps(IEnumerable<string> names)
        {
            _hiddenApps.Clear();
            if (names != null)
                foreach (string n in names)
                    if (!string.IsNullOrEmpty(n)) _hiddenApps.Add(n);
            Refresh();
        }

        public void ApplyNoDriftApps(IEnumerable<string> names)
        {
            _noDriftApps.Clear();
            if (names != null)
                foreach (string n in names)
                    if (!string.IsNullOrEmpty(n)) _noDriftApps.Add(n);
            Refresh();
        }

        public void ClearHidden(Canvas c)
        {
            for (int i = 0; i < _hideRects.Count; i++)
            {
                Rectangle r = _hideRects[i];
                c.ClearRect(r.X, r.Y, r.Width, r.Height);
            }
        }

        public float GarlandSpeed
        {
            get { return _garlandSpeed; }
            set { _garlandSpeed = Math.Max(0f, Math.Min(3f, value)); }
        }

        public float GarlandBrightness
        {
            get { return _garlandBrightness; }
            set { _garlandBrightness = Math.Max(0.4f, Math.Min(1.6f, value)); }
        }

        public int GarlandWhere
        {
            get { return _garlandWhere; }
            set { _garlandWhere = value < 0 ? 0 : (value > 2 ? 2 : value); }
        }

        public float GarlandSize
        {
            get { return _garlandSize; }
            set { _garlandSize = Math.Max(0.6f, Math.Min(1.6f, value)); }
        }

        public float GarlandSpan
        {
            get { return _garlandSpan; }
            set { _garlandSpan = Math.Max(36f, Math.Min(90f, value)); }
        }

        public int GarlandAnim
        {
            get { return _garlandAnim; }
            set { _garlandAnim = value < 0 ? 0 : (value > 4 ? 4 : value); }
        }

        public void DemoInit()
        {
            _demo = true;
            _shelves.Clear();
            _zRects.Clear();
            _shelves.Add(MakeDemoShelf(150, 92, 900, 7.5f));
            _shelves.Add(MakeDemoShelf(620, 318, 1450, 5.5f));
            if (_opt.Unplug)
            {
                _shelves[0].Plugged = false;
                _shelves[0].Swing = 0.55f;
            }
            if (_garlandWhere != 0) _shelves.Add(_screenShelf);

            var ts = new Shelf();
            ts.IsTaskbar = true;
            ts.Phase = 1.1f;
            ts.MaxThickness = 18f;
            ts.Col = new float[_w];
            ts.X0 = 0; ts.X1 = _w; ts.Y = _h - 42f; ts.Z = 9;
            _shelves.Add(ts);

            if (_opt.Tractor && _tractors.Count > 0) _tractors[0].X = _w * 0.34f;

            for (int i = 0; i < 60 * 14; i++) Step(1f / 60f);
        }

        private Shelf MakeDemoShelf(float x0, float y, float x1, float max)
        {
            var s = new Shelf();
            s.X0 = x0; s.X1 = x1; s.Y = y;
            s.MaxThickness = max;
            s.Phase = (float)(_rnd.NextDouble() * 6.28);
            s.Z = _shelves.Count + 1; s.Col = new float[_w];
            s.SocketX = x0 + 14f;
            s.SocketY = y + 4f;
            return s;
        }

        private void Step(float dt)
        {
            _time += dt;
            UpdateSwings(dt);
            if (_opt.MouseDiag && _tractors.Count > 0)
            {
                int slot = (int)(_time * 10f);
                if (slot != _lastPosSec)
                {
                    _lastPosSec = slot;
                    Tractor t0 = _tractors[0];
                    Program.Log("pos2: x=" + ((int)t0.X) + " y=" + ((int)t0.BaseY) + " n=" + _tractors.Count);
                }
            }
            Grow(dt);
            for (int i = 0; i < _tractors.Count; i++)
            {
                Tractor t = _tractors[i];
                if (t == _dragTractorObj) continue;
                Shelf track = TractorShelf(t);
                if (track != null)
                {
                    t.Track = track.IsTaskbar ? null : track;
                    float k = t.Scale;
                    t.BaseY = track.Y;
                    t.MinX = track.X0 + 62f * k;
                    t.MaxX = track.X1 - 62f * k;
                }
                t.Update(dt);
                ClearByTractor(t);
                EmitSpray(t, dt);
            }
            EmitSmoke(dt);
            UpdateSpray(dt);
            UpdateSmoke(dt);
        }

        private Shelf TaskbarShelf()
        {
            for (int i = 0; i < _shelves.Count; i++) if (_shelves[i].IsTaskbar) return _shelves[i];
            return null;
        }

        private Shelf TractorShelf(Tractor t)
        {
            if (t.Track != null && _shelves.Contains(t.Track)) return t.Track;
            return TaskbarShelf();
        }

        public void Update(float dt)
        {
            Step(dt);
            if (!_demo)
            {
                _refreshIn -= dt;
                if (_refreshIn <= 0f) { _refreshIn = 0.5f; Refresh(); }
            }
        }

        private void Grow(float dt)
        {
            if (!_opt.Caps) return;
            for (int i = 0; i < _shelves.Count; i++)
            {
                Shelf s = _shelves[i];
                if (s.Col == null) continue;
                if (s.NoDrift) continue;
                float max = s.MaxThickness;
                int x0 = (int)Math.Max(0, s.X0);
                int x1 = (int)Math.Min(_w - 1, s.X1);
                for (int x = x0; x <= x1; x++)
                {
                    if (s.Col[x] >= max) continue;
                    s.Col[x] += dt * _driftGrow * (1f - s.Col[x] / max);
                    if (s.Col[x] > max) s.Col[x] = max;
                }
            }
        }

        private void ClearByTractor(Tractor t)
        {
            Shelf track = TractorShelf(t);
            if (track == null || track.Col == null) return;

            float k = t.Scale;
            float front = t.BladeX;
            float back = t.X - 30f * k;
            float x0 = Math.Min(back, front) - 4f;
            float x1 = Math.Max(back, front) + 4f;

            int i0 = (int)Math.Max(Math.Max(0f, track.X0), x0);
            int i1 = (int)Math.Min(Math.Min(_w - 1f, track.X1), x1);
            for (int i = i0; i <= i1; i++) track.Col[i] = 0f;

            // следы протектора
            float rcx = t.X + (t.Dir > 0 ? -28f : 28f) * k;
            float fcx = t.X + (t.Dir > 0 ? 36f : -36f) * k;
            int tw = Math.Max(1, (int)(2.2f * k));
            MarkTrack(track, (int)rcx, tw);
            MarkTrack(track, (int)fcx, tw);

            int ahead = (int)(front + t.Dir * 9f);
            for (int i = ahead - 7; i <= ahead + 7; i++)
            {
                if (i < 0 || i >= _w) continue;
                if (i < track.X0 || i > track.X1) continue;
                track.Col[i] = Math.Min(track.MaxThickness, track.Col[i] + 0.45f);
            }
        }

        private void MarkTrack(Shelf ts, int cx, int half)
        {
            for (int i = cx - half; i <= cx + half; i++)
            {
                if (i < 0 || i >= _w) continue;
                if (ts.Col[i] < 1.6f) ts.Col[i] = 1.6f;
            }
        }

        private void EmitSpray(Tractor t, float dt)
        {
            if (_spray.Count > 70) return;
            if (_rnd.NextDouble() > dt * 16.0) return;
            float k = t.Scale;
            var p = new Spray();
            p.X = t.BladeX + (float)(_rnd.NextDouble() - 0.5) * 12f * k;
            p.Y = t.BaseY - (2f + (float)_rnd.NextDouble() * 10f) * k;
            p.VX = t.Dir * (20f + (float)_rnd.NextDouble() * 80f);
            p.VY = -(30f + (float)_rnd.NextDouble() * 80f);
            p.Max = 0.45f + (float)_rnd.NextDouble() * 0.55f;
            p.Life = p.Max;
            p.Size = 1.1f + (float)_rnd.NextDouble() * 1.9f;
            _spray.Add(p);
        }

        private void UpdateSpray(float dt)
        {
            for (int i = _spray.Count - 1; i >= 0; i--)
            {
                Spray p = _spray[i];
                p.Life -= dt;
                if (p.Life <= 0f) { _spray.RemoveAt(i); continue; }
                p.VY += 420f * dt;
                p.X += p.VX * dt;
                p.Y += p.VY * dt;
                _spray[i] = p;
            }
        }

        private void EmitSmoke(float dt)
        {
            _smokeTimer -= dt;
            if (_smokeTimer > 0f) return;
            _smokeTimer = 0.22f;
            if (_smoke.Count > 26) return;
            if (_tractors.Count == 0) return;
            Tractor t = _tractors[_rnd.Next(_tractors.Count)];

            float px, py;
            t.ExhaustPoint(out px, out py);
            var s = new Spray();
            s.X = px;
            s.Y = py;
            s.VX = t.Dir * 5f + (float)(_rnd.NextDouble() - 0.5) * 9f;
            s.VY = -16f - (float)_rnd.NextDouble() * 12f;
            s.Max = 1.1f + (float)_rnd.NextDouble() * 0.7f;
            s.Life = s.Max;
            s.Size = 2.4f + (float)_rnd.NextDouble() * 2.0f;
            _smoke.Add(s);
        }

        private void UpdateSmoke(float dt)
        {
            for (int i = _smoke.Count - 1; i >= 0; i--)
            {
                Spray p = _smoke[i];
                p.Life -= dt;
                if (p.Life <= 0f) { _smoke.RemoveAt(i); continue; }
                p.X += p.VX * dt;
                p.Y += p.VY * dt;
                p.VY += 5f * dt;
                _smoke[i] = p;
            }
        }

        public void Refresh()
        {
            if (_demo) return;

            List<WinRect> wins = WindowTracker.Snapshot(_pid, _self);
            List<WinRect> apps = WindowTracker.SnapshotApps(_pid, _self);

            _hideRects.Clear();
            for (int i = 0; i < apps.Count; i++)
            {
                WinRect wr = apps[i];
                if (!string.IsNullOrEmpty(wr.Proc) && !wr.Minimized && _hiddenApps.Contains(wr.Proc))
                    _hideRects.Add(new Rectangle(wr.Bounds.Left - _ox, wr.Bounds.Top - _oy, wr.Bounds.Width, wr.Bounds.Height));
            }

            var old = new Dictionary<IntPtr, Shelf>();
            for (int i = 0; i < _shelves.Count; i++)
            {
                Shelf s = _shelves[i];
                if (s.Hwnd != IntPtr.Zero && !s.IsTaskbar) old[s.Hwnd] = s;
            }

            var list = new List<Shelf>();
            _zRects.Clear();

            for (int i = 0; i < wins.Count; i++)
            {
                WinRect wr = wins[i];
                Shelf s;
                if (!old.TryGetValue(wr.Hwnd, out s))
                {
                    s = new Shelf();
                    s.Hwnd = wr.Hwnd;
                    s.Phase = (float)(_rnd.NextDouble() * 6.28);
                    s.DriftK = 0.75f + 0.5f * (float)_rnd.NextDouble();
                    s.Col = new float[_w];
                }

                bool noDrift = !string.IsNullOrEmpty(wr.Proc) && _noDriftApps.Contains(wr.Proc);
                s.NoDrift = noDrift;
                s.MaxThickness = noDrift ? 0f : _driftMax * s.DriftK;
                if (noDrift && s.Col != null) Array.Clear(s.Col, 0, s.Col.Length);
                s.X0 = wr.Bounds.Left - _ox;
                s.X1 = wr.Bounds.Right - _ox;
                s.Y = wr.Bounds.Top - _oy;
                s.Z = i;
                if (s.X1 > _w + 60f) s.X1 = _w + 60f;
                if (s.X0 < -60f) s.X0 = -60f;
                s.SocketX = s.X0 + 14f;
                s.SocketY = s.Y + 4f;                list.Add(s);
                _zRects.Add(new RectangleF(s.X0, s.Y - 6f, s.X1 - s.X0, s.MaxThickness + 12f));
            }

            if (_garlandWhere != 0)
            {
                _screenShelf.X0 = 0;
                _screenShelf.X1 = _w;
                _screenShelf.Y = 2f;
                _screenShelf.Z = 0;
                _screenShelf.SocketX = 14f;
                _screenShelf.SocketY = 4f;
                list.Add(_screenShelf);
            }

            Shelf ts = null;
            for (int i = 0; i < _shelves.Count; i++) if (_shelves[i].IsTaskbar) ts = _shelves[i];
            if (ts == null)
            {
                ts = new Shelf();
                ts.IsTaskbar = true;
                ts.Phase = 1.1f;
                ts.MaxThickness = _driftMax * 2.1f;
                ts.Col = new float[_w];
            }

            float baseY = _h - 46f;
            bool tbShown = false;
            IntPtr tb = Native.FindWindow("Shell_TrayWnd", null);
            if (tb != IntPtr.Zero)
            {
                RECT r;
                if (Native.GetWindowRect(tb, out r))
                {
                    int bw = r.Right - r.Left;
                    int bh = r.Bottom - r.Top;
                    int top = r.Top - _oy;
                    if (bw >= bh && top >= 0 && top <= _h - 8)
                    {
                        baseY = top;
                        tbShown = true;
                    }
                }
            }
            if (!tbShown) baseY = _h - 3f;
            ts.MaxThickness = _driftMax * 2.1f;
            ts.X0 = 0; ts.X1 = _w; ts.Y = baseY; ts.Z = list.Count;
            list.Add(ts);

            _shelves.Clear();
            _shelves.AddRange(list);
        }

        private static List<float[]> Subtract(List<float[]> spans, float a, float b)
        {
            var res = new List<float[]>();
            for (int i = 0; i < spans.Count; i++)
            {
                float[] s = spans[i];
                if (b <= s[0] || a >= s[1]) { res.Add(s); continue; }
                if (a > s[0]) res.Add(new float[] { s[0], a });
                if (b < s[1]) res.Add(new float[] { b, s[1] });
            }
            return res;
        }

        private void InstallHook()
        {
            if (!_opt.Interactive) return;
            _hookProc = MouseProc;
            _mouseHook = Native.SetWindowsHookEx(14, _hookProc, Native.GetModuleHandle(null), 0);
            if (_mouseHook == IntPtr.Zero)
            {
                int err = Marshal.GetLastWin32Error();
                Program.Log("mouse hook failed: " + err);
            }
            else
            {
                Program.Log("mouse hook ok hwnd=" + _mouseHook.ToInt64());
            }
        }

        private IntPtr MouseProc(int nCode, IntPtr wParam, IntPtr lParam)
        {
            if (nCode >= 0)
            {
                int msg = wParam.ToInt32();
                if (msg == 0x200 || msg == 0x201 || msg == 0x202)
                {
                    MSLLHOOKSTRUCT data = (MSLLHOOKSTRUCT)Marshal.PtrToStructure(lParam, typeof(MSLLHOOKSTRUCT));
                    float x = data.pt.X - _ox;
                    float y = data.pt.Y - _oy;
                    _mouseX = x;
                    _mouseY = y;

                    if (msg == 0x200 && !_dragTractor && _dragShelf == null)
                    {
                        bool over = TractorHit(x, y) || (_opt.Garland && PlugHitShelf(x, y) != null);
                        if (over != _hover)
                        {
                            _hover = over;
                            Native.SetCursor(Native.LoadCursor(IntPtr.Zero, over ? 32649 : 32512));
                        }
                    }

                    if (_opt.MouseDiag && _diagCount < 300)
                    {
                        _diagCount++;
                        Program.Log("mouse msg=" + msg + " x=" + (int)x + " y=" + (int)y
                            + " tr=" + TractorHit(x, y) + " pl=" + (PlugHitShelf(x, y) != null));
                    }
                    try
                    {
                        if (HandleMouse(msg, x, y)) return (IntPtr)1;
                    }
                    catch (Exception ex) { Program.Log("hook: " + ex.Message); }
                }
            }
            return Native.CallNextHookEx(_mouseHook, nCode, wParam, lParam);
        }

        private bool HandleMouse(int msg, float x, float y)
        {
            if (msg == 0x201)
            {
                if (_opt.Garland)
                {
                    Shelf ps = PlugHitShelf(x, y);
                    if (ps != null)
                    {
                        if (!ps.Plugged && ps != _dragShelf)
                        {
                            float hx, hy;
                            HangingCenter(ps, out hx, out hy);
                            ps.PlugDX = hx - (ps.SocketX + 30f);
                            ps.PlugDY = hy - (ps.SocketY + 6f);
                        }
                        _dragShelf = ps;
                        _grabDX = x - (ps.SocketX + 30f + ps.PlugDX);
                        _grabDY = y - (ps.SocketY + 6f + ps.PlugDY);
                        return true;
                    }
                }
                Tractor hit = TractorAt(x, y);
                if (hit != null)
                {
                    _dragTractor = true;
                    _dragTractorObj = hit;
                    _grabDX = x - hit.X;
                    _grabDY = y - hit.BaseY;
                    return true;
                }
            }
            else if (msg == 0x200)
            {
                if (_dragShelf != null)
                {
                    Shelf ps = _dragShelf;
                    ps.PlugDX = x - _grabDX - (ps.SocketX + 30f);
                    ps.PlugDY = y - _grabDY - (ps.SocketY + 6f);
                    ps.PlugDX = Math.Max(-140f, Math.Min(140f, ps.PlugDX));
                    ps.PlugDY = Math.Max(-100f, Math.Min(100f, ps.PlugDY));
                    return false;
                }
                if (_dragTractor && _dragTractorObj != null)
                {
                    _dragTractorObj.X = x - _grabDX;
                    _dragTractorObj.BaseY = y - _grabDY;
                    return false;
                }
            }
            else if (msg == 0x202)
            {
                if (_dragShelf != null) { Shelf ps = _dragShelf; _dragShelf = null; FinishPlug(ps); return true; }
                if (_dragTractor)
                {
                    _dragTractor = false;
                    Tractor t = _dragTractorObj;
                    _dragTractorObj = null;
                    if (t != null)
                    {
                        AttachTractor(t, t.X, t.BaseY + 10f);
                        if (_opt.MouseDiag)
                            Program.Log("drop tractor x=" + (int)t.X + " baseY=" + (int)t.BaseY
                                + " track=" + (t.Track == null ? "taskbar" : "window"));
                    }
                    return true;
                }
            }
            return false;
        }

        private Tractor TractorAt(float x, float y)
        {
            for (int i = 0; i < _tractors.Count; i++)
            {
                Tractor t = _tractors[i];
                float k = t.Scale;
                if (x > t.X - 78f * k && x < t.X + 78f * k
                    && y > t.BaseY - 112f * k && y < t.BaseY + 12f * k) return t;
            }
            return null;
        }

        private bool TractorHit(float x, float y)
        {
            return TractorAt(x, y) != null;
        }

        private static void HangingCenter(Shelf s, out float x, out float y)
        {
            x = s.SocketX + 18f + (float)Math.Sin(s.Swing) * 20f;
            y = s.SocketY + 30f + (float)Math.Cos(s.Swing) * 20f;
        }

        private void UpdateSwings(float dt)
        {
            for (int i = 0; i < _shelves.Count; i++)
            {
                Shelf s = _shelves[i];
                if (s.IsTaskbar) continue;
                if (s.Plugged || s == _dragShelf)
                {
                    s.Swing *= 0.9f;
                    s.SwingVel *= 0.9f;
                    continue;
                }

                float hx, hy;
                HangingCenter(s, out hx, out hy);

                float drive = 0.55f * (float)Math.Sin(_time * 1.7f + s.Phase * 4f);
                if (Math.Abs(_mouseX - hx) < 38f && Math.Abs(_mouseY - hy) < 38f)
                    drive += (_mouseX - hx) * 1.15f;

                float acc = -30f * (float)Math.Sin(s.Swing) - 1.9f * s.SwingVel + drive;
                s.SwingVel += acc * dt;
                s.Swing += s.SwingVel * dt;
                if (s.Swing > 1.15f) { s.Swing = 1.15f; s.SwingVel *= -0.35f; }
                else if (s.Swing < -1.15f) { s.Swing = -1.15f; s.SwingVel *= -0.35f; }
            }
        }

        private Shelf PlugHitShelf(float x, float y)
        {
            if (!_opt.Garland) return null;
            for (int i = 0; i < _shelves.Count; i++)
            {
                Shelf s = _shelves[i];
                if (s.IsTaskbar) continue;
                if (s.Screen && _garlandWhere == 0) continue;
                if (!s.Screen && _garlandWhere == 1) continue;
                if (s.X1 - s.X0 < 240f) continue;

                if (s.Plugged || s == _dragShelf)
                {
                    float px = s.SocketX + 30f + s.PlugDX;
                    float py = s.SocketY + 6f + s.PlugDY;
                    if (x > px - 10f && x < px + 28f && y > py - 10f && y < py + 18f) return s;
                }
                else
                {
                    float hx, hy;
                    HangingCenter(s, out hx, out hy);
                    if (Math.Abs(x - hx) < 16f && Math.Abs(y - hy) < 16f) return s;
                }
            }
            return null;
        }

        private void FinishPlug(Shelf s)
        {
            float d = (float)Math.Sqrt(s.PlugDX * s.PlugDX + s.PlugDY * s.PlugDY);
            if (d > 24f)
            {
                s.Plugged = false;
                float ang = (float)Math.Atan2(s.PlugDX, Math.Abs(s.PlugDY) + 26f);
                if (ang > 1.1f) ang = 1.1f;
                if (ang < -1.1f) ang = -1.1f;
                s.Swing = ang;
                s.SwingVel = 0f;
            }
            else
            {
                s.Plugged = true;
            }
            s.PlugDX = 0f;
            s.PlugDY = 0f;
            if (_opt.MouseDiag)
                Program.Log("plug=" + s.Plugged + " d=" + (int)d);
        }

        private void AttachTractor(Tractor t, float x, float y)
        {
            Shelf best = null;
            float bestDy = 50f;
            for (int i = 0; i < _shelves.Count; i++)
            {
                Shelf s = _shelves[i];
                if (x < s.X0 || x > s.X1) continue;
                float dy = Math.Abs(s.Y - y);
                if (dy < bestDy) { bestDy = dy; best = s; }
            }
            if (best == null) return;
            t.Track = best.IsTaskbar ? null : best;
            t.BaseY = best.Y;
        }

        private static bool VisibleAt(List<float[]> spans, float x)
        {
            for (int i = 0; i < spans.Count; i++)
                if (x >= spans[i][0] && x <= spans[i][1]) return true;
            return false;
        }

        private void DrawGarland(Canvas c)
        {
            int mode = _garlandMode;
            float speed = _garlandSpeed;
            float brightK = 0.62f + 0.42f * _garlandBrightness;

            for (int i = 0; i < _shelves.Count; i++)
            {
                Shelf s = _shelves[i];
                if (s.IsTaskbar) continue;
                if (s.Screen && _garlandWhere == 0) continue;
                if (!s.Screen && _garlandWhere == 1) continue;
                float w = s.X1 - s.X0;
                if (w < 240f) continue;
                float gx0 = s.X0 + 60f;
                float gx1 = s.X1 - 12f;
                float gw = gx1 - gx0;
                if (gw < 120f) continue;

                var vis = new List<float[]>();
                vis.Add(new float[] { s.X0, s.X1 });
                float top = s.Y;
                float bottom = s.Y + 30f;
                for (int j = 0; j < s.Z && j < _zRects.Count; j++)
                {
                    RectangleF r = _zRects[j];
                    if (r.Bottom < top || r.Top > bottom) continue;
                    vis = Subtract(vis, r.Left, r.Right);
                    if (vis.Count == 0) break;
                }
                if (vis.Count == 0) continue;

                int n = Math.Max(3, (int)(gw / _garlandSpan));
                float span = gw / (n - 1);
                Color wire = s.Plugged ? Color.FromArgb(190, 54, 58, 70) : Color.FromArgb(150, 34, 36, 44);
                Color wireHi = s.Plugged ? Color.FromArgb(70, 150, 162, 186) : Color.FromArgb(40, 96, 102, 116);

                float fx = s.SocketX + 34f, fy = s.SocketY + 9f;
                float tx = gx0, ty = s.Y + 12f + 5f * (float)Math.Sin(s.Phase * 3.0);
                int cs = (int)Math.Max(3f, Math.Abs(tx - fx));
                for (int q = 1; q <= cs; q++)
                {
                    float t = q / (float)cs;
                    float cx2 = fx + (tx - fx) * t;
                    float cy2 = fy + (ty - fy) * t + 2.5f * (float)Math.Sin(Math.PI * t);
                    c.BlendPixel((int)cx2, (int)cy2 + 1, 18, 20, 26, 55);
                    c.BlendPixel((int)cx2, (int)cy2, wire.R, wire.G, wire.B, wire.A);
                    if (s.Plugged) c.BlendPixel((int)cx2, (int)cy2 - 1, wireHi.R, wireHi.G, wireHi.B, wireHi.A);
                }

                float prevX = 0f, prevY = 0f;
                for (int k = 0; k < n; k++)
                {
                    float bx = gx0 + k * span;
                    float sag = 12f + 5f * (float)Math.Sin(k * 1.55f + s.Phase * 3.0);
                    float by = s.Y + sag;

                    if (k > 0)
                    {
                        int steps = Math.Max(2, (int)Math.Round(Math.Abs(bx - prevX)));
                        for (int q = 1; q <= steps; q++)
                        {
                            float t = (float)q / steps;
                            float lx = prevX + (bx - prevX) * t;
                            float ly = prevY + (by - prevY) * t + 4.2f * (float)Math.Sin(Math.PI * t);

                            c.BlendPixel((int)lx, (int)ly + 1, 18, 20, 26, 55);
                            c.BlendPixel((int)lx, (int)ly, wire.R, wire.G, wire.B, wire.A);
                            if (s.Plugged) c.BlendPixel((int)lx, (int)ly - 1, wireHi.R, wireHi.G, wireHi.B, wireHi.A);

                            if ((mode == 2 || mode == 3) && s.Plugged)
                            {
                                Color gc = mode == 2
                                    ? Hsv(((lx - s.X0) / w) * 0.92f + _time * 0.09f * speed, 0.75f, 1f)
                                    : Hsv(_garlandHue, _garlandSat, _garlandVal);
                                float tw = 0.5f + 0.5f * (float)Math.Sin(_time * 3.1f + k * 0.7f);
                                c.BlendPixel((int)lx, (int)ly, gc.R, gc.G, gc.B, (int)(24 + 32 * tw));
                            }
                        }
                    }

                    if (s.Plugged && VisibleAt(vis, bx))
                    {
                        float tw;
                        switch (_garlandAnim)
                        {
                            case 1:
                                tw = 0.55f + 0.45f * (float)Math.Sin(_time * 1.15f - k * 0.22f);
                                break;
                            case 2:
                                tw = (float)Math.Sin(_time * 3.6f + k * 1.9f) > 0f ? 1f : 0.12f;
                                break;
                            case 3:
                                {
                                    float ph = _time * 0.75f - k * 0.14f;
                                    ph = ph - (float)Math.Floor(ph);
                                    tw = 0.35f + 0.75f * (ph < 0.14f ? 1f : 0f);
                                    break;
                                }
                            case 4:
                                {
                                    float hh = (float)Math.Sin(k * 12.9898f + (float)Math.Floor(_time * 2.5f) * 78.233f) * 43758.5453f;
                                    hh = hh - (float)Math.Floor(hh);
                                    tw = 0.45f + 0.8f * (hh > 0.8f ? 1f : 0f);
                                    break;
                                }
                            default:
                                tw = 0.55f + 0.45f * (float)Math.Sin(_time * 2.1f + k * 0.85f + s.Phase * 5f);
                                break;
                        }
                        float sparkle = 0.5f + 0.5f * (float)Math.Sin(_time * 5.3f + k * 2.1f + s.Phase * 3f);
                        float rad = (16f * tw + 1.1f * sparkle) * brightK * _garlandSize;

                        SpriteData bulb;
                        if (mode == 0)
                            bulb = _classic[(k + (int)(s.Phase * 10f)) % _classic.Length];
                        else if (mode == 1)
                            bulb = HueBulb(k * 0.13f + _time * 0.06f * speed);
                        else if (mode == 2)
                            bulb = HueBulb((k / (float)(n - 1)) * 0.92f + _time * 0.09f * speed);
                        else
                        {
                            if (_customBulb == null) _customBulb = BakeBulb(Hsv(_garlandHue, _garlandSat, _garlandVal));
                            bulb = _customBulb;
                        }

                        c.FillRect(bx - 1.5f, by - 0.6f, 3f, 4.4f, Color.FromArgb(240, 46, 49, 58));
                        c.FillRect(bx - 1.1f, by + 3.6f, 2.2f, 2.2f, Color.FromArgb(225, 26, 28, 34));

                        c.DrawSprite(bulb, bx, by + 5.6f, rad, 1f, 0f, false);
                    }
                    else if (!s.Plugged)
                    {
                        c.FillRect(bx - 1.3f, by - 0.4f, 2.6f, 4.6f, Color.FromArgb(240, 52, 55, 64));
                        c.FillRect(bx - 1f, by + 4f, 2f, 2f, Color.FromArgb(220, 30, 32, 38));
                    }

                    prevX = bx; prevY = by;
                }
            }
        }

        private void DrawPlug(Canvas c)
        {
            if (!_opt.Garland) return;
            if (_socketSprite == null) _socketSprite = BakeSocketSprite();
            if (_plugSprite == null) _plugSprite = BakePlugSprite();

            for (int i = 0; i < _shelves.Count; i++)
            {
                Shelf s = _shelves[i];
                if (s.IsTaskbar) continue;
                if (s.Screen && _garlandWhere == 0) continue;
                if (!s.Screen && _garlandWhere == 1) continue;
                if (s.X1 - s.X0 < 240f) continue;
                DrawOnePlug(c, s);
            }
        }

        private void DrawOnePlug(Canvas c, Shelf s)
        {
            float sx = s.SocketX, sy = s.SocketY;
            bool dragging = _dragShelf == s;
            bool hanging = !s.Plugged && !dragging;

            if (hanging)
            {
                float hx, hy;
                HangingCenter(s, out hx, out hy);

                float pvx = sx + 18f, pvy = sy + 30f;
                float ex = hx - (float)Math.Sin(s.Swing) * 10f;
                float ey = hy - (float)Math.Cos(s.Swing) * 10f;
                float mx = (pvx + ex) * 0.5f + 4f * (float)Math.Sin(s.Swing);
                float my = (pvy + ey) * 0.5f + 6f;

                float lx = pvx, ly = pvy;
                int segs = 12;
                for (int i = 1; i <= segs; i++)
                {
                    float t = i / (float)segs;
                    float ax = Bez(pvx, mx, ex, t);
                    float ay = Bez(pvy, my, ey, t);
                    c.StrokeLine(lx, ly - 1f, ax, ay - 1f, Color.FromArgb(120, 14, 16, 20));
                    c.StrokeLine(lx, ly, ax, ay, Color.FromArgb(240, 32, 35, 42));
                    c.StrokeLine(lx, ly + 1f, ax, ay + 1f, Color.FromArgb(190, 18, 20, 26));
                    lx = ax; ly = ay;
                }

                c.Blit(_socketSprite, (int)Math.Round(sx - 6f), (int)Math.Round(sy - 10f));

                float a = (float)(-Math.PI / 2 - s.Swing);
                c.DrawSprite(_plugSprite, hx, hy, 18f, (float)Math.Cos(a), (float)Math.Sin(a), true);
                return;
            }

            float px = sx + 30f + s.PlugDX;
            float py = sy + 6f + s.PlugDY;

            float x0 = px + 19f, y0 = py + 8f;
            float x1 = px + 46f, y1 = py + 17f;
            float cxp = (x0 + x1) * 0.5f;
            float cyp = Math.Max(y0, y1) + 7f;
            int steps = (int)Math.Max(10f, Math.Abs(x1 - x0));
            for (int i = 0; i < steps; i++)
            {
                float t0 = i / (float)steps, t1 = (i + 1) / (float)steps;
                float ax = Bez(x0, cxp, x1, t0), ay = Bez(y0, cyp, y1, t0);
                float bx2 = Bez(x0, cxp, x1, t1), by2 = Bez(y0, cyp, y1, t1);
                c.StrokeLine(ax, ay - 1f, bx2, by2 - 1f, Color.FromArgb(130, 14, 16, 20));
                c.StrokeLine(ax, ay, bx2, by2, Color.FromArgb(240, 32, 35, 42));
                c.StrokeLine(ax, ay + 1f, bx2, by2 + 1f, Color.FromArgb(190, 18, 20, 26));
            }

            c.Blit(_socketSprite, (int)Math.Round(sx - 6f), (int)Math.Round(sy - 10f));

            if (!s.Plugged)
            {
                float ex = px - 9f;
                for (int i = 0; i < 2; i++)
                {
                    float ey = py + 4f + i * 6f;
                    c.FillRect(ex, ey, 9f, 2.2f, Color.FromArgb(255, 212, 218, 226));
                    c.FillRect(ex, ey + 2.2f, 9f, 0.8f, Color.FromArgb(255, 142, 148, 158));
                }
            }

            c.Blit(_plugSprite, (int)Math.Round(px - 8f), (int)Math.Round(py - 10f));
        }

        public void Draw(Canvas canvas)
        {
            if (_opt.Caps)
            {
                for (int i = 0; i < _shelves.Count; i++)
                {
                    Shelf s = _shelves[i];
                    if (s.Col == null) continue;
                    if (s.NoDrift) continue;
                    bool down = !s.IsTaskbar;
                    float top = down ? s.Y : s.Y - s.MaxThickness - 1f;
                    float bottom = down ? s.Y + s.MaxThickness + 2f : s.Y + 2f;

                    var vis = new List<float[]>();
                    vis.Add(new float[] { s.X0, s.X1 });
                    for (int j = 0; j < s.Z && j < _zRects.Count; j++)
                    {
                        RectangleF r = _zRects[j];
                        if (r.Bottom < top || r.Top > bottom) continue;
                        vis = Subtract(vis, r.Left, r.Right);
                        if (vis.Count == 0) break;
                    }
                    for (int k = 0; k < vis.Count; k++)
                        canvas.DrawRidgeProfile(vis[k][0], vis[k][1], s.X0, s.X1, s.Y, s.Col, s.Phase, (int)(s.Phase * 10f), down);
                }
            }

            if (_opt.Garland) DrawGarland(canvas);
            DrawPlug(canvas);

            for (int i = 0; i < _tractors.Count; i++) _tractors[i].Draw(canvas);

            for (int i = 0; i < _spray.Count; i++)
            {
                Spray p = _spray[i];
                float t = p.Life / p.Max;
                canvas.DrawSprite(_spraySprite, p.X, p.Y, p.Size * (0.55f + 0.6f * t), 1f, 0f, false);
            }

            for (int i = 0; i < _smoke.Count; i++)
            {
                Spray p = _smoke[i];
                float t = 1f - p.Life / p.Max;
                canvas.DrawSprite(_smokeSprite, p.X, p.Y, p.Size * (1f + t * 1.6f), 1f, 0f, false);
            }
        }
    }

    internal sealed class NewYear
    {
        private enum Mode { Off, Countdown, Party }

        private sealed class Spark
        {
            public float X, Y, VX, VY, Age, Life, Size;
            public int R, G, B;
        }

        private sealed class Flash
        {
            public float X, Y, Age, Life;
        }

        private sealed class Rocket
        {
            public float X, Y, VY, TargetY;
            public int R, G, B;
        }

        private readonly int _w, _h;
        private readonly Options _opt;
        private readonly Random _rnd = new Random();
        private readonly List<Spark> _sparks = new List<Spark>();
        private readonly List<Rocket> _rockets = new List<Rocket>();
        private readonly List<Flash> _flashes = new List<Flash>();

        private static readonly Color[] Palette =
        {
            Color.FromArgb(255, 255, 196, 32),
            Color.FromArgb(255, 255, 48, 48),
            Color.FromArgb(255, 70, 255, 110),
            Color.FromArgb(255, 70, 140, 255),
            Color.FromArgb(255, 214, 90, 255),
            Color.FromArgb(255, 80, 240, 255),
            Color.FromArgb(255, 255, 120, 40),
            Color.FromArgb(255, 255, 255, 255)
        };

        private Mode _mode = Mode.Off;
        private double _partyT;
        private double _forceT;
        private double _spawnAcc;
        private int _countSec = -1;
        private int[] _countPx;
        private int _countW, _countH, _countY;

        private int[] _treePx;
        private int _treeW, _treeH, _treeX, _treeY;
        private int[] _textPx;
        private int _textW, _textH, _textX, _textY;
        private int[] _creditPx;
        private int _creditW, _creditH, _creditX, _creditY;

        public NewYear(int w, int h, Options opt)
        {
            _w = w;
            _h = h;
            _opt = opt;
        }

        public void Update(float dt)
        {
            DateTime now = DateTime.Now;
            Mode m;
            double sec = 0.0;

            if (_opt.ForceParty)
            {
                _forceT += dt;
                sec = _forceT;
                m = _forceT < 180.0 ? Mode.Party : Mode.Off;
            }
            else if (_opt.ForceCountdown)
            {
                m = Mode.Countdown;
            }
            else if (now.Month == 12 && now.Day == 31)
            {
                m = Mode.Countdown;
            }
            else if (now.Month == 1 && now.Day == 1 && now.TimeOfDay.TotalSeconds < 180.0)
            {
                sec = now.TimeOfDay.TotalSeconds;
                m = Mode.Party;
            }
            else
            {
                m = Mode.Off;
            }

            if (m != _mode)
            {
                _mode = m;
                _sparks.Clear();
                _rockets.Clear();
                _spawnAcc = 0.0;
                if (m == Mode.Party)
                {
                    EnsurePartyArt();
                    for (int i = 0; i < 3; i++)
                    {
                        Explode(80f + (float)_rnd.NextDouble() * (_w - 160),
                                90f + (float)_rnd.NextDouble() * (_h * 0.40f),
                                190 + _rnd.Next(66), 190 + _rnd.Next(66), 190 + _rnd.Next(66));
                    }
                    _spawnAcc = 0.7;
                }
            }

            if (m == Mode.Party)
            {
                _partyT = sec;
                if (sec < 110.0)
                {
                    _spawnAcc += dt;
                    while (_spawnAcc > 0.55)
                    {
                        _spawnAcc -= 0.55;
                        LaunchRocket();
                        LaunchRocket();
                    }
                }
                UpdateFireworks(dt);
            }

            if (m == Mode.Countdown)
                UpdateCountdown(now);
        }

        public void Draw(Canvas c)
        {
            if (_mode == Mode.Countdown) DrawCountdown(c);
            else if (_mode == Mode.Party) DrawParty(c);
        }

        private void LaunchRocket()
        {
            float x = 60f + (float)_rnd.NextDouble() * Math.Max(1, _w - 120);
            float target = _h * (0.12f + 0.40f * (float)_rnd.NextDouble());
            Color col = Palette[_rnd.Next(Palette.Length)];
            _rockets.Add(new Rocket
            {
                X = x,
                Y = _h + 10f,
                VY = -(430f + 190f * (float)_rnd.NextDouble()),
                TargetY = target,
                R = col.R,
                G = col.G,
                B = col.B
            });
        }

        private void Explode(float x, float y, int r, int g, int b)
        {
            _flashes.Add(new Flash { X = x, Y = y, Age = 0f, Life = 0.38f });
            int n = 150 + _rnd.Next(80);
            for (int i = 0; i < n; i++)
            {
                double ang = _rnd.NextDouble() * Math.PI * 2.0;
                float sp = 100f + 260f * (float)_rnd.NextDouble();
                int jr = Math.Max(0, Math.Min(255, r + _rnd.Next(41) - 20));
                int jg = Math.Max(0, Math.Min(255, g + _rnd.Next(41) - 20));
                int jb = Math.Max(0, Math.Min(255, b + _rnd.Next(41) - 20));
                _sparks.Add(new Spark
                {
                    X = x,
                    Y = y,
                    VX = (float)Math.Cos(ang) * sp,
                    VY = (float)Math.Sin(ang) * sp,
                    Age = 0f,
                    Life = 1.2f + 1.0f * (float)_rnd.NextDouble(),
                    Size = 1f,
                    R = jr,
                    G = jg,
                    B = jb
                });
            }
        }

        private void UpdateFireworks(float dt)
        {
            for (int i = _flashes.Count - 1; i >= 0; i--)
            {
                Flash f = _flashes[i];
                f.Age += dt;
                if (f.Age >= f.Life) _flashes.RemoveAt(i);
            }

            for (int i = _rockets.Count - 1; i >= 0; i--)
            {
                Rocket r = _rockets[i];
                r.Y += r.VY * dt;
                if (r.Y <= r.TargetY)
                {
                    Explode(r.X, r.Y, r.R, r.G, r.B);
                    _rockets.RemoveAt(i);
                }
            }

            for (int i = _sparks.Count - 1; i >= 0; i--)
            {
                Spark s = _sparks[i];
                s.Age += dt;
                if (s.Age >= s.Life)
                {
                    _sparks.RemoveAt(i);
                    continue;
                }
                s.VY += 185f * dt;
                float damp = 1f - 0.9f * dt;
                if (damp < 0f) damp = 0f;
                s.VX *= damp;
                s.VY *= damp;
                s.X += s.VX * dt;
                s.Y += s.VY * dt;
            }
        }

        private void DrawFireworks(Canvas c)
        {
            for (int i = 0; i < _flashes.Count; i++)
            {
                Flash f = _flashes[i];
                float k = 1f - f.Age / f.Life;
                if (k <= 0f) continue;
                int rr = (int)(12f + 40f * (1f - k));
                int cx = (int)f.X, cy = (int)f.Y;
                for (int dy = -rr; dy <= rr; dy++)
                {
                    for (int dx = -rr; dx <= rr; dx++)
                    {
                        float d = (float)Math.Sqrt(dx * dx + dy * dy);
                        if (d > rr) continue;
                        int a = (int)(240f * k * (1f - d / rr));
                        if (a <= 0) continue;
                        c.AddPixel(cx + dx, cy + dy, 255, 250, 225, a);
                    }
                }
            }

            for (int i = 0; i < _sparks.Count; i++)
            {
                Spark s = _sparks[i];
                float k = 1f - s.Age / s.Life;
                int a = (int)(255f * k);
                if (a <= 6) continue;
                int x = (int)s.X, y = (int)s.Y;
                for (int dx = -1; dx <= 1; dx++)
                {
                    for (int dy = -1; dy <= 1; dy++)
                    {
                        int pa = (dx == 0 && dy == 0) ? a : a * 2 / 3;
                        c.AddPixel(x + dx, y + dy, s.R, s.G, s.B, pa);
                    }
                }
                for (int t = 1; t <= 5; t++)
                {
                    int ta = (int)(a * (0.62f - t * 0.10f));
                    if (ta <= 0) continue;
                    c.AddPixel((int)(s.X - s.VX * 0.013f * t), (int)(s.Y - s.VY * 0.013f * t),
                        s.R, s.G, s.B, ta);
                }
            }

            for (int i = 0; i < _rockets.Count; i++)
            {
                Rocket r = _rockets[i];
                c.AddPixel((int)r.X, (int)r.Y, 255, 246, 220, 255);
                c.AddPixel((int)r.X + 1, (int)r.Y, r.R / 2 + 128, r.G / 2 + 128, r.B / 2 + 128, 140);
                c.AddPixel((int)r.X - 1, (int)r.Y, r.R / 2 + 128, r.G / 2 + 128, r.B / 2 + 128, 140);
                for (int t = 1; t <= 7; t++)
                    c.AddPixel((int)r.X, (int)r.Y + t * 2, 255, 190, 110, 120 - t * 12);
            }
        }

        private void DrawParty(Canvas c)
        {
            EnsurePartyArt();
            double t = _partyT;
            float fade = 1f;
            if (t < 1.2) fade = (float)(t / 1.2);
            if (t > 150.0) fade = (float)Math.Max(0.0, 1.0 - (t - 150.0) / 20.0);
            if (fade <= 0f) return;

            DrawFireworks(c);


            if (_treePx != null)
                c.Blit(_treePx, _treeW, _treeH, _treeX, _treeY, fade);

            if (_textPx != null)
            {
                float pulse = 0.90f + 0.10f * (float)Math.Sin(t * 2.6);
                c.Blit(_textPx, _textW, _textH, _textX, _textY, fade * pulse);
            }

            if (_creditPx != null)
                c.Blit(_creditPx, _creditW, _creditH, _creditX, _creditY, fade * 0.95f);
        }

        private void UpdateCountdown(DateTime now)
        {
            TimeSpan rem;
            if (_opt.ForceCountdown)
            {
                rem = TimeSpan.FromSeconds(12345);
            }
            else
            {
                DateTime ny = new DateTime(now.Year + 1, 1, 1);
                rem = ny - now;
                if (rem.TotalSeconds < 0) rem = TimeSpan.Zero;
            }

            int sec = (int)Math.Floor(rem.TotalSeconds);
            if (sec == _countSec && _countPx != null) return;
            _countSec = sec;
            BuildCountdown(rem);
        }

        private void DrawCountdown(Canvas c)
        {
            if (_countPx == null) return;
            c.Blit(_countPx, _countW, _countH, (_w - _countW) / 2, _countY, 0.97f);
        }

        private void BuildCountdown(TimeSpan rem)
        {
            string clock;
            if (rem.TotalHours >= 1.0)
                clock = string.Format(CultureInfo.InvariantCulture, "{0:00}:{1:00}:{2:00}",
                    (int)rem.TotalHours, rem.Minutes, rem.Seconds);
            else
                clock = string.Format(CultureInfo.InvariantCulture, "{0:00}:{1:00}", rem.Minutes, rem.Seconds);

            string text = "До Нового года  " + clock;
            float size = Math.Max(20f, _w / 42f);

            using (var font = new Font("Segoe UI", size, FontStyle.Bold, GraphicsUnit.Pixel))
            {
                float tw, th;
                using (var probe = new Bitmap(1, 1))
                using (var pg = Graphics.FromImage(probe))
                {
                    SizeF sz = pg.MeasureString(text, font);
                    tw = sz.Width;
                    th = sz.Height;
                }

                int padX = (int)(size * 0.60f);
                int padY = (int)(size * 0.32f);
                int bw = (int)Math.Ceiling(tw) + padX * 2;
                int bh = (int)Math.Ceiling(th) + padY * 2;

                using (var bmp = new Bitmap(bw, bh, PixelFormat.Format32bppArgb))
                using (var g = Graphics.FromImage(bmp))
                {
                    g.SmoothingMode = SmoothingMode.AntiAlias;
                    using (GraphicsPath path = RoundRect(new RectangleF(1f, 1f, bw - 2f, bh - 2f), size * 0.45f))
                    {
                        using (var br = new SolidBrush(Color.FromArgb(165, 8, 12, 22)))
                            g.FillPath(br, path);
                        using (var pen = new Pen(Color.FromArgb(120, 255, 214, 120), 1.5f))
                            g.DrawPath(pen, path);
                    }
                    using (var br = new SolidBrush(Color.FromArgb(255, 255, 236, 180)))
                        g.DrawString(text, font, br, new PointF(padX, padY));

                    _countPx = ToPixels(bmp);
                }

                _countW = bw;
                _countH = bh;
                _countY = (int)(_h * 0.025f);
            }
        }

        private void EnsurePartyArt()
        {
            if (_treePx == null) BuildTree();
            if (_textPx == null) BuildText();
            if (_creditPx == null) BuildCredit();
        }

        private void BuildCredit()
        {
            const string text = "создал Стрельцов Дмитрий Романович";
            float size = Math.Max(14f, _h * 0.020f);
            using (var font = new Font("Segoe UI", size, FontStyle.Regular, GraphicsUnit.Pixel))
            {
                float tw, th;
                using (var probe = new Bitmap(1, 1))
                using (var pg = Graphics.FromImage(probe))
                {
                    SizeF sz = pg.MeasureString(text, font);
                    tw = sz.Width;
                    th = sz.Height;
                }

                int pad = (int)(size * 0.55f);
                int bw = (int)Math.Ceiling(tw) + pad * 2;
                int bh = (int)Math.Ceiling(th) + pad;

                using (var bmp = new Bitmap(bw, bh, PixelFormat.Format32bppArgb))
                using (var g = Graphics.FromImage(bmp))
                {
                    g.SmoothingMode = SmoothingMode.AntiAlias;
                    g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;
                    using (var br = new SolidBrush(Color.FromArgb(90, 0, 0, 0)))
                        g.DrawString(text, font, br, new PointF(pad + 1f, pad * 0.5f + 1f));
                    using (var br = new SolidBrush(Color.FromArgb(235, 240, 245, 255)))
                        g.DrawString(text, font, br, new PointF(pad, pad * 0.5f));

                    _creditPx = ToPixels(bmp);
                }

                _creditW = bw;
                _creditH = bh;
                _creditX = _w - bw - 24;
                if (_creditX < 8) _creditX = 8;
                _creditY = _h - bh - 64;
            }
        }

        private void BuildTree()
        {
            Bitmap photo = null;
            try
            {
                string dir = Path.GetDirectoryName(Application.ExecutablePath) ?? "";
                string jpg = Path.Combine(dir, "tree.jpg");
                string png = Path.Combine(dir, "tree.png");
                if (File.Exists(jpg)) photo = new Bitmap(jpg);
                else if (File.Exists(png)) photo = new Bitmap(png);
            }
            catch { photo = null; }

            if (photo != null)
            {
                try
                {
                    BuildTreePhoto(photo);
                    return;
                }
                catch { }
                finally { photo.Dispose(); }
            }

            BuildTreeVector();
        }

        private void BuildTreePhoto(Bitmap src)
        {
            int targetH = (int)(_h * 0.68f);
            int tw = (int)Math.Round(src.Width * (float)targetH / src.Height);
            if (tw < 40) tw = 40;

            using (var keyed = new Bitmap(src.Width, src.Height, PixelFormat.Format32bppArgb))
            {
                using (var gk = Graphics.FromImage(keyed))
                    gk.DrawImage(src, 0, 0, src.Width, src.Height);
                KeyWhite(keyed);

                using (var scaled = new Bitmap(tw, targetH, PixelFormat.Format32bppArgb))
                {
                    using (var g = Graphics.FromImage(scaled))
                    {
                        g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                        g.PixelOffsetMode = PixelOffsetMode.HighQuality;
                        g.DrawImage(keyed, new Rectangle(0, 0, tw, targetH));
                        DecorateTree(g, scaled, tw, targetH);
                    }
                    _treePx = ToPixels(scaled);
                }
            }

            _treeW = tw;
            _treeH = targetH;
            _treeX = (_w - tw) / 2;
            _treeY = _h - targetH - 8;
        }

        private static void KeyWhite(Bitmap bmp)
        {
            int w = bmp.Width, h = bmp.Height;
            BitmapData data = bmp.LockBits(new Rectangle(0, 0, w, h), ImageLockMode.ReadWrite, PixelFormat.Format32bppArgb);
            try
            {
                int[] px = new int[w * h];
                Marshal.Copy(data.Scan0, px, 0, px.Length);
                for (int i = 0; i < px.Length; i++)
                {
                    int c = px[i];
                    int b = c & 0xFF, g = (c >> 8) & 0xFF, r = (c >> 16) & 0xFF;
                    int lum = (r + g + b) / 3;
                    int a;
                    if (lum >= 246) a = 0;
                    else if (lum <= 214) a = 255;
                    else a = (246 - lum) * 255 / 32;
                    px[i] = (a << 24) | (r << 16) | (g << 8) | b;
                }
                Marshal.Copy(px, 0, data.Scan0, px.Length);
            }
            finally { bmp.UnlockBits(data); }
        }

        private void DecorateTree(Graphics g, Bitmap bmp, int tw, int th)
        {
            Color[] balls =
            {
                Color.FromArgb(255, 220, 40, 40),
                Color.FromArgb(255, 240, 190, 40),
                Color.FromArgb(255, 60, 120, 240),
                Color.FromArgb(255, 60, 190, 90),
                Color.FromArgb(255, 230, 70, 200),
                Color.FromArgb(255, 250, 140, 40),
                Color.FromArgb(255, 120, 220, 255)
            };

            int placed = 0, tries = 0;
            while (placed < 70 && tries < 6000)
            {
                tries++;
                int x = 6 + _rnd.Next(Math.Max(1, tw - 12));
                int y = (int)(th * 0.08f) + _rnd.Next(Math.Max(1, (int)(th * 0.82f)));
                if (x < 0 || y < 0 || x >= tw || y >= th) continue;
                Color c = bmp.GetPixel(x, y);
                if (c.A < 170) continue;
                int lum = (c.R + c.G + c.B) / 3;
                if (lum > 205) continue;
                float rad = th * (0.011f + 0.010f * (float)_rnd.NextDouble());
                Color ball = balls[_rnd.Next(balls.Length)];
                DrawBauble(g, x, y, rad, ball);
                placed++;
            }
        }

        private static void DrawBauble(Graphics g, float x, float y, float r, Color c)
        {
            RectangleF rect = new RectangleF(x - r, y - r, r * 2f, r * 2f);
            Color light = Color.FromArgb(255, Math.Min(255, c.R + 60), Math.Min(255, c.G + 60), Math.Min(255, c.B + 60));
            Color dark = Color.FromArgb(255, c.R / 2, c.G / 2, c.B / 2);
            using (var br = new LinearGradientBrush(rect, light, dark, 90f))
                g.FillEllipse(br, rect);
            using (var pen = new Pen(Color.FromArgb(170, 40, 26, 16), Math.Max(1f, r * 0.20f)))
                g.DrawEllipse(pen, rect);
            using (var br = new SolidBrush(Color.FromArgb(225, 255, 255, 255)))
                g.FillEllipse(br, x - r * 0.48f, y - r * 0.56f, r * 0.52f, r * 0.40f);
            using (var br = new SolidBrush(Color.FromArgb(235, 214, 170, 70)))
                g.FillRectangle(br, x - r * 0.18f, y - r * 1.20f, r * 0.36f, r * 0.28f);
        }

        private void BuildTreeVector()
        {
            int th = (int)(_h * 0.62f);
            int tw = (int)(th * 0.70f);
            if (tw > _w * 0.55f)
            {
                tw = (int)(_w * 0.55f);
                th = (int)(tw / 0.70f);
            }
            if (th < 60) th = 60;
            if (tw < 40) tw = 40;

            using (var bmp = new Bitmap(tw, th, PixelFormat.Format32bppArgb))
            using (var g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                float cx = tw / 2f;
                float bottom = th - 4f;
                float trunkH = th * 0.10f;
                float trunkW = Math.Max(6f, tw * 0.09f);

                using (var br = new SolidBrush(Color.FromArgb(150, 74, 44)))
                    g.FillRectangle(br, cx - trunkW / 2f, bottom - trunkH, trunkW, trunkH);

                float topY = th * 0.07f;
                float treeBottom = bottom - trunkH;
                int layers = 3;
                float span = (treeBottom - topY) / layers;

                for (int i = 0; i < layers; i++)
                {
                    float apex = topY + i * span * 0.70f;
                    float baseY = i == layers - 1 ? treeBottom : topY + (i + 1) * span;
                    float half = tw * 0.46f * (1f - i * 0.23f);
                    PointF[] pts = new PointF[]
                    {
                        new PointF(cx, apex),
                        new PointF(cx - half, baseY),
                        new PointF(cx + half, baseY)
                    };
                    using (var br = new SolidBrush(Color.FromArgb(255, 16, 92 + i * 10, 44)))
                        g.FillPolygon(br, pts);
                    using (var pen = new Pen(Color.FromArgb(150, 235, 248, 255), Math.Max(2f, tw * 0.008f)))
                    {
                        g.DrawLine(pen, cx, apex, cx - half * 0.90f, baseY - 2f);
                        g.DrawLine(pen, cx, apex, cx + half * 0.90f, baseY - 2f);
                    }
                }

                DrawStar(g, cx, topY - th * 0.01f, Math.Max(8f, th * 0.045f));

                for (int i = 0; i < 48; i++)
                {
                    float y = topY + th * 0.13f + (float)_rnd.NextDouble() * (treeBottom - topY - th * 0.15f);
                    float k = (y - topY) / Math.Max(1f, treeBottom - topY);
                    float half = tw * 0.46f * (1f - k * 0.45f) * 0.85f;
                    if (half < 5f) half = 5f;
                    float x = cx + ((float)_rnd.NextDouble() * 2f - 1f) * half;
                    int cr = 130 + _rnd.Next(125), cg = 130 + _rnd.Next(125), cb = 130 + _rnd.Next(125);
                    float rad = Math.Max(2f, th * (0.006f + (float)_rnd.NextDouble() * 0.006f));
                    using (var br = new SolidBrush(Color.FromArgb(235, cr, cg, cb)))
                        g.FillEllipse(br, x - rad, y - rad, rad * 2f, rad * 2f);
                }

                _treePx = ToPixels(bmp);
            }

            _treeW = tw;
            _treeH = th;
            _treeX = (_w - tw) / 2;
            _treeY = _h - th - 18;
        }

        private void BuildText()
        {
            const string l1 = "С НОВЫМ ГОДОМ";
            const string l2 = "БРАТЬЯ";
            float s1 = FitSize(l1, _w * 0.94f);
            float s2 = FitSize(l2, _w * 0.50f);

            using (var f1 = new Font("Arial Black", s1, FontStyle.Bold, GraphicsUnit.Pixel))
            using (var f2 = new Font("Arial Black", s2, FontStyle.Bold, GraphicsUnit.Pixel))
            {
                var p1 = new GraphicsPath();
                var p2 = new GraphicsPath();
                StringFormat sf = StringFormat.GenericTypographic;
                p1.AddString(l1, f1.FontFamily, (int)f1.Style, s1, PointF.Empty, sf);
                p2.AddString(l2, f2.FontFamily, (int)f2.Style, s2, PointF.Empty, sf);

                RectangleF b1 = p1.GetBounds();
                RectangleF b2 = p2.GetBounds();
                float gap = s1 * 0.08f;
                float totalH = b1.Height + gap + b2.Height;
                int pad = (int)(s1 * 0.20f);
                int bw = (int)Math.Ceiling(Math.Max(b1.Width, b2.Width)) + pad * 2;
                int bh = (int)Math.Ceiling(totalH) + pad * 2;

                using (var bmp = new Bitmap(bw, bh, PixelFormat.Format32bppArgb))
                using (var g = Graphics.FromImage(bmp))
                {
                    g.SmoothingMode = SmoothingMode.AntiAlias;
                    g.ResetTransform();
                    g.TranslateTransform((bw - b1.Width) / 2f - b1.X, pad - b1.Y);
                    GlowText(g, p1, b1, s1);

                    g.ResetTransform();
                    g.TranslateTransform((bw - b2.Width) / 2f - b2.X, pad + b1.Height + gap - b2.Y);
                    GlowText(g, p2, b2, s2);

                    _textPx = ToPixels(bmp);
                }

                _textW = bw;
                _textH = bh;
                _textX = (_w - bw) / 2;
                _textY = (int)(_h * 0.035f);

                p1.Dispose();
                p2.Dispose();
            }
        }

        private static void GlowText(Graphics g, GraphicsPath path, RectangleF bounds, float size)
        {
            for (int i = 4; i >= 1; i--)
            {
                using (var pen = new Pen(Color.FromArgb(14, 255, 190, 70), Math.Max(1f, size * 0.05f * i)))
                    g.DrawPath(pen, path);
            }

            using (var br = new LinearGradientBrush(
                new RectangleF(bounds.X, bounds.Y, Math.Max(1f, bounds.Width), Math.Max(1f, bounds.Height)),
                Color.FromArgb(255, 255, 246, 190), Color.FromArgb(255, 255, 96, 40), 90f))
                g.FillPath(br, path);

            using (var pen = new Pen(Color.FromArgb(200, 110, 20, 8), Math.Max(1f, size * 0.018f)))
                g.DrawPath(pen, path);
        }

        private float FitSize(string text, float targetW)
        {
            using (var probe = new Bitmap(1, 1))
            using (var g = Graphics.FromImage(probe))
            using (var f = new Font("Arial Black", 100f, FontStyle.Bold, GraphicsUnit.Pixel))
            {
                float w = g.MeasureString(text, f).Width;
                if (w < 1f) return 40f;
                float s = 100f * targetW / w;
                if (s < 24f) s = 24f;
                if (s > 420f) s = 420f;
                return s;
            }
        }

        private static void DrawStar(Graphics g, float cx, float cy, float r)
        {
            PointF[] pts = new PointF[10];
            for (int i = 0; i < 10; i++)
            {
                double ang = -Math.PI / 2.0 + i * Math.PI / 5.0;
                float rr = (i % 2 == 0) ? r : r * 0.42f;
                pts[i] = new PointF(cx + (float)Math.Cos(ang) * rr, cy + (float)Math.Sin(ang) * rr);
            }
            using (var br = new SolidBrush(Color.FromArgb(255, 255, 214, 84)))
                g.FillPolygon(br, pts);
            using (var pen = new Pen(Color.FromArgb(200, 255, 250, 210), Math.Max(1f, r * 0.12f)))
                g.DrawPolygon(pen, pts);
        }

        private static GraphicsPath RoundRect(RectangleF r, float rad)
        {
            var p = new GraphicsPath();
            float d = rad * 2f;
            if (d > r.Width) d = r.Width;
            if (d > r.Height) d = r.Height;
            p.AddArc(r.X, r.Y, d, d, 180f, 90f);
            p.AddArc(r.Right - d, r.Y, d, d, 270f, 90f);
            p.AddArc(r.Right - d, r.Bottom - d, d, d, 0f, 90f);
            p.AddArc(r.X, r.Bottom - d, d, d, 90f, 90f);
            p.CloseFigure();
            return p;
        }

        private static int[] ToPixels(Bitmap bmp)
        {
            int w = bmp.Width, h = bmp.Height;
            BitmapData data = bmp.LockBits(new Rectangle(0, 0, w, h), ImageLockMode.ReadOnly, PixelFormat.Format32bppArgb);
            int[] px = new int[w * h];
            try
            {
                Marshal.Copy(data.Scan0, px, 0, px.Length);
            }
            finally
            {
                bmp.UnlockBits(data);
            }
            return px;
        }
    }

    internal sealed class OverlayForm : Form
    {
        private const int WS_EX_LAYERED = 0x00080000;
        private const int WS_EX_TRANSPARENT = 0x00000020;
        private const int WS_EX_TOOLWINDOW = 0x00000080;
        private const int WS_EX_NOACTIVATE = 0x08000000;
        private const int ULW_ALPHA = 0x00000002;
        private const int WM_HOTKEY = 0x0312;

        private readonly Options _opt;
        private readonly SnowRenderer _renderer;
        private readonly NewYear _newYear;
        private readonly Timer _timer;
        private readonly Stopwatch _sw = new Stopwatch();
        private readonly float _fps;
        private readonly bool _stats;
        private double _lastMs;
        private double _acc; private int _frames;
        private double _tUpdate, _tDraw, _tPush; private int _statFrames;

        private int _w, _h;
        private int _originX, _originY;
        private IntPtr _dib, _dibDc, _oldDib;
        private IntPtr _bits;
        private IntPtr _screenDc;
        private Canvas _canvas;
        private SnowField _field;
        private bool _ready;
        private NotifyIcon _tray;
        private SettingsForm _settings;
        private ColorForm _colorForm;
        private AppFilterForm _appsForm;
        private GarlandForm _garlandForm;
        private MusicForm _musicForm;
        private bool _paused;

        public OverlayForm(Options opt)
        {
            _opt = opt;
            _fps = opt.Fps;
            _paused = opt.Paused;
            _stats = opt.Stats;

            Rectangle vs = SystemInformation.VirtualScreen;
            _originX = vs.Left;
            _originY = vs.Top;
            _w = vs.Width;
            _h = vs.Height;

            FormBorderStyle = FormBorderStyle.None;
            StartPosition = FormStartPosition.Manual;
            Bounds = new Rectangle(vs.Left, vs.Top, vs.Width, vs.Height);
            TopMost = true;
            ShowInTaskbar = false;
            BackColor = Color.Black;
            Text = "SnowAnime";

            _renderer = new SnowRenderer(_w, _h, opt);
            _newYear = new NewYear(_w, _h, opt);
            _timer = new Timer();
            _timer.Interval = Math.Max(1, (int)Math.Round(1000.0 / _fps));
            _timer.Tick += OnTick;
        }

        protected override bool ShowWithoutActivation { get { return true; } }

        protected override CreateParams CreateParams
        {
            get
            {
                CreateParams cp = base.CreateParams;
                cp.ExStyle |= WS_EX_LAYERED | WS_EX_TOOLWINDOW | WS_EX_NOACTIVATE;
                if (_opt == null || _opt.ClickThrough) cp.ExStyle |= WS_EX_TRANSPARENT;
                return cp;
            }
        }

        protected override void OnPaintBackground(PaintEventArgs e) { }
        protected override void OnPaint(PaintEventArgs e) { }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            Native.RegisterHotKey(Handle, 1, 0x0002 | 0x0001, 0x51); // Ctrl+Alt+Q — выход
            Native.RegisterHotKey(Handle, 2, 0x0002 | 0x0001, 0x50); // Ctrl+Alt+P — пауза
            Native.RegisterHotKey(Handle, 3, 0x0002 | 0x0001, 0x4F); // Ctrl+Alt+O — настройки
        }

        protected override void OnHandleDestroyed(EventArgs e)
        {
            Native.UnregisterHotKey(Handle, 1);
            Native.UnregisterHotKey(Handle, 2);
            Native.UnregisterHotKey(Handle, 3);
            base.OnHandleDestroyed(e);
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            CreateDib();
            _field = new SnowField(_w, _h, _originX, _originY, _opt, _renderer.Cache, Handle,
                Process.GetCurrentProcess().Id);
            _sw.Start();
            _lastMs = _sw.Elapsed.TotalMilliseconds;
            _ready = true;
            RenderOnce(0.016f);
            _timer.Start();
            if (_opt.Tray) SetupTray();

            SnowSettings.Load();
            _renderer.SetQuality(SnowSettings.Quality);
            _renderer.FallSpeed = SnowSettings.SnowSpeed;
            if (_field != null)
            {
                _field.TractorSpeed = SnowSettings.TractorSpeed;
                _field.GarlandMode = SnowSettings.GarlandMode;
                _field.GarlandSpeed = SnowSettings.GarlandSpeed;
                _field.GarlandBrightness = SnowSettings.GarlandBrightness;
                _field.GarlandHue = SnowSettings.GarlandHue;
                _field.GarlandSat = SnowSettings.GarlandSat;
                _field.GarlandVal = SnowSettings.GarlandVal;
                _field.GarlandWhere = SnowSettings.GarlandWhere;
                _field.GarlandSize = SnowSettings.GarlandSize;
                _field.GarlandSpan = SnowSettings.GarlandSpan;
                _field.GarlandAnim = SnowSettings.GarlandAnim;
                _field.DriftMax = SnowSettings.DriftMax;
                _field.DriftGrow = SnowSettings.DriftGrow;
                _field.TractorCount = SnowSettings.TractorCount;
                _field.ApplyHiddenApps(SnowSettings.HiddenApps);
                _field.ApplyNoDriftApps(SnowSettings.NoDriftApps);
            }

            MusicPlayer.Tracks.Clear();
            MusicPlayer.Tracks.AddRange(SnowSettings.Tracks);
            MusicPlayer.Volume = SnowSettings.MusicVolume;
            MusicPlayer.Init();
            MiniPlayer.OpenMusic = delegate { OpenMusicWindow(true); };
            if (_opt.OpenSettings) BeginInvoke(new Action(OpenSettings));
            if (_opt.OpenColor) BeginInvoke(new Action(OpenColorWindow));
            if (_opt.OpenApps) BeginInvoke(new Action(OpenAppsWindow));
            if (_opt.OpenGarlandWindow) BeginInvoke(new Action(OpenGarlandWindow));
            if (_opt.OpenMusic) BeginInvoke(new Action(OpenMusicWindow));
            if (_opt.OpenYandex) BeginInvoke(new Action(delegate { OpenMusicWindow(true); }));
            if (_opt.OpenMini) BeginInvoke(new Action(MiniPlayer.ShowMini));
        }

        private unsafe void CreateDib()
        {
            _screenDc = Native.GetDC(IntPtr.Zero);
            _dibDc = Native.CreateCompatibleDC(_screenDc);

            var bi = new BITMAPINFO();
            bi.bmiHeader.biSize = Marshal.SizeOf(typeof(BITMAPINFOHEADER));
            bi.bmiHeader.biWidth = _w;
            bi.bmiHeader.biHeight = -_h;
            bi.bmiHeader.biPlanes = 1;
            bi.bmiHeader.biBitCount = 32;
            bi.bmiHeader.biCompression = 0;
            bi.bmiHeader.biSizeImage = _w * _h * 4;

            _dib = Native.CreateDIBSection(_dibDc, ref bi, 0, out _bits, IntPtr.Zero, 0);
            _oldDib = Native.SelectObject(_dibDc, _dib);
            _canvas = new Canvas((byte*)_bits, _w, _h, _w * 4);
        }

        private void SetupTray()
        {
            _tray = new NotifyIcon();
            _tray.Icon = MakeIcon();
            _tray.Text = "SnowAnime — снег на рабочем столе";
            var menu = new ContextMenu();
            menu.MenuItems.Add(new MenuItem("Настройки…  (Ctrl+Alt+O)", delegate { OpenSettings(); }));
            menu.MenuItems.Add(new MenuItem("Цвет гирлянды…", delegate { OpenColorWindow(); }));
            menu.MenuItems.Add(new MenuItem("Гирлянда: размер и режим…", delegate { OpenGarlandWindow(); }));
            menu.MenuItems.Add(new MenuItem("Где не показывать снег…", delegate { OpenAppsWindow(); }));
            menu.MenuItems.Add(new MenuItem("Музыка…", delegate { OpenMusicWindow(); }));
            menu.MenuItems.Add(new MenuItem("Мини-плеер", delegate { MiniPlayer.Toggle(); }));
            menu.MenuItems.Add(new MenuItem("Пауза / продолжить  (Ctrl+Alt+P)", delegate { TogglePause(); }));
            menu.MenuItems.Add(new MenuItem("Трактор  вкл / выкл", delegate { ToggleTractor(); }));
            menu.MenuItems.Add(new MenuItem("Выход  (Ctrl+Alt+Q)", delegate { Close(); }));
            _tray.ContextMenu = menu;
            _tray.Visible = true;
        }

        private void ToggleTractor()
        {
            _opt.Tractor = !_opt.Tractor;
            if (_field != null) _field.SetTractor(_opt.Tractor);
        }

        private void OpenSettings()
        {
            if (_settings != null && !_settings.IsDisposed)
            {
                _settings.Activate();
                return;
            }
            _settings = new SettingsForm(_renderer, _field);
            _settings.Show();
        }

        private void OpenColorWindow()
        {
            if (_field == null) return;
            if (_colorForm != null && !_colorForm.IsDisposed)
            {
                _colorForm.Activate();
                return;
            }
            _colorForm = new ColorForm(_field);
            _colorForm.Show();
        }

        private void OpenAppsWindow()
        {
            if (_field == null) return;
            if (_appsForm != null && !_appsForm.IsDisposed)
            {
                _appsForm.Activate();
                return;
            }
            _appsForm = new AppFilterForm(_field);
            _appsForm.Show();
        }

        private void OpenGarlandWindow()
        {
            if (_field == null) return;
            if (_garlandForm != null && !_garlandForm.IsDisposed)
            {
                _garlandForm.Activate();
                return;
            }
            _garlandForm = new GarlandForm(_field);
            _garlandForm.Show();
        }

        private void OpenMusicWindow()
        {
            OpenMusicWindow(false);
        }

        private void OpenMusicWindow(bool yandex)
        {
            if (_musicForm != null && !_musicForm.IsDisposed)
            {
                if (!_musicForm.Visible) _musicForm.Show();
                if (_musicForm.WindowState == FormWindowState.Minimized)
                    _musicForm.WindowState = FormWindowState.Normal;
                _musicForm.Activate();
                if (yandex) _musicForm.OpenYandex();
                return;
            }
            _musicForm = new MusicForm();
            _musicForm.Show();
            if (yandex) _musicForm.OpenYandex();
        }

        private static Icon MakeIcon()
        {
            using (var bmp = new Bitmap(32, 32, PixelFormat.Format32bppArgb))
            {
                using (var g = Graphics.FromImage(bmp))
                {
                    g.SmoothingMode = SmoothingMode.AntiAlias;
                    g.Clear(Color.Transparent);
                    using (var pen = new Pen(Color.FromArgb(255, 200, 228, 255), 2.2f))
                    {
                        for (int i = 0; i < 3; i++)
                        {
                            double ang = i * Math.PI / 3.0;
                            float dx = (float)Math.Cos(ang) * 12f;
                            float dy = (float)Math.Sin(ang) * 12f;
                            g.DrawLine(pen, 16 - dx, 16 - dy, 16 + dx, 16 + dy);
                        }
                    }
                }
                return Icon.FromHandle(bmp.GetHicon());
            }
        }

        private void TogglePause()
        {
            _paused = !_paused;
            if (_paused) _timer.Stop();
            else { _lastMs = _sw.Elapsed.TotalMilliseconds; _timer.Start(); }
        }

        protected override void WndProc(ref Message m)
        {
            if (m.Msg == WM_HOTKEY)
            {
                int id = m.WParam.ToInt32();
                if (id == 1) { Close(); return; }
                if (id == 2) { TogglePause(); return; }
                if (id == 3) { OpenSettings(); return; }
            }
            base.WndProc(ref m);
        }

        private void OnTick(object sender, EventArgs e)
        {
            double now = _sw.Elapsed.TotalMilliseconds;
            double dtMs = now - _lastMs;
            _lastMs = now;
            if (dtMs <= 0) return;
            if (dtMs > 120) dtMs = 120;
            RenderOnce((float)(dtMs / 1000.0));
        }

        private void RenderOnce(float dt)
        {
            if (!_ready || _canvas == null) return;

            long t0 = _stats ? Stopwatch.GetTimestamp() : 0;
            _renderer.Update(dt);
            if (_field != null) _field.Update(dt);
            _newYear.Update(dt);
            long t1 = _stats ? Stopwatch.GetTimestamp() : 0;

            _canvas.Clear();
            if (_field != null) _field.Draw(_canvas);
            _renderer.Draw(_canvas);
            if (_field != null) _field.ClearHidden(_canvas);
            _newYear.Draw(_canvas);
            long t2 = _stats ? Stopwatch.GetTimestamp() : 0;

            PushLayered();
            long t3 = _stats ? Stopwatch.GetTimestamp() : 0;

            if (_stats)
            {
                double f = 1000.0 / Stopwatch.Frequency;
                _tUpdate += (t1 - t0) * f;
                _tDraw += (t2 - t1) * f;
                _tPush += (t3 - t2) * f;
                _statFrames++;
                if (_statFrames >= 60)
                {
                    Program.Log(string.Format(CultureInfo.InvariantCulture,
                        "avg ms/frame over {0}: update={1:0.00} draw={2:0.00} ulw={3:0.00} total={4:0.00}",
                        _statFrames, _tUpdate / _statFrames, _tDraw / _statFrames,
                        _tPush / _statFrames, (_tUpdate + _tDraw + _tPush) / _statFrames));
                    _tUpdate = _tDraw = _tPush = 0;
                    _statFrames = 0;
                }
            }
        }

        private void PushLayered()
        {
            var dst = new POINT(_originX, _originY);
            var src = new POINT(0, 0);
            var size = new SIZE(_w, _h);
            var blend = new BLENDFUNCTION();
            blend.BlendOp = 0;
            blend.BlendFlags = 0;
            blend.SourceConstantAlpha = 255;
            blend.AlphaFormat = 1;

            Native.UpdateLayeredWindow(Handle, _screenDc, ref dst, ref size, _dibDc, ref src, 0, ref blend, ULW_ALPHA);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                if (_timer != null) { _timer.Stop(); _timer.Dispose(); }
                if (_settings != null && !_settings.IsDisposed) { _settings.Dispose(); _settings = null; }
                if (_colorForm != null && !_colorForm.IsDisposed) { _colorForm.Dispose(); _colorForm = null; }
                if (_appsForm != null && !_appsForm.IsDisposed) { _appsForm.Dispose(); _appsForm = null; }
                if (_garlandForm != null && !_garlandForm.IsDisposed) { _garlandForm.Dispose(); _garlandForm = null; }
                if (_musicForm != null && !_musicForm.IsDisposed) { _musicForm.Dispose(); _musicForm = null; }
                SnowMusic.Close();
                if (_tray != null) { _tray.Visible = false; _tray.Dispose(); }
                if (_field != null) { _field.Dispose(); _field = null; }
                if (_dibDc != IntPtr.Zero && _oldDib != IntPtr.Zero) Native.SelectObject(_dibDc, _oldDib);
                if (_dib != IntPtr.Zero) Native.DeleteObject(_dib);
                if (_dibDc != IntPtr.Zero) Native.DeleteDC(_dibDc);
                if (_screenDc != IntPtr.Zero) Native.ReleaseDC(IntPtr.Zero, _screenDc);
                _dib = _dibDc = _screenDc = _bits = IntPtr.Zero;
            }
            base.Dispose(disposing);
        }
    }

    internal static class Program
    {
        [STAThread]
        private static int Main(string[] args)
        {
            Native.SetProcessDPIAware();
            try
            {
                System.Net.ServicePointManager.SecurityProtocol |=
                    (System.Net.SecurityProtocolType)768 | (System.Net.SecurityProtocolType)3072;
            }
            catch { }

            Options opt;
            try { opt = Options.Parse(args); }
            catch (Exception ex) { Log("parse error: " + ex); return 2; }

            if (opt.SelfTest)
            {
                try
                {
                    opt.Interactive = false;
                    var cache = new SpriteCache();
                    var field = new SnowField(1600, 900, 0, 0, opt, cache, IntPtr.Zero, -1);
                    field.DemoInit();
                    string res = field.SelfTest().Replace(Environment.NewLine, " | ");
                    field.Dispose();
                    Log("selftest: " + res);
                    return 0;
                }
                catch (Exception ex)
                {
                    Log("selftest error: " + ex);
                    return 4;
                }
            }

            if (!string.IsNullOrEmpty(opt.TestPath))
            {
                try { TestRender.Render(opt); return 0; }
                catch (Exception ex) { Log("test error: " + ex); return 3; }
            }

            try
            {
                Application.EnableVisualStyles();
                Application.SetCompatibleTextRenderingDefault(false);
                using (var f = new OverlayForm(opt))
                {
                    Application.Run(f);
                }
                return 0;
            }
            catch (Exception ex)
            {
                Log("runtime error: " + ex);
                MessageBox.Show("Ошибка SnowAnime:\n" + ex.Message, "SnowAnime", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return 1;
            }
        }

        internal static void Log(string s)
        {
            try
            {
                string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "snowanime.log");
                File.AppendAllText(path, DateTime.Now.ToString("s") + "  " + s + Environment.NewLine, Encoding.UTF8);
            }
            catch { }
        }
    }

    internal static class SnowSettings
    {
        public static int Quality = 1;
        public static float SnowSpeed = 1f;
        public static float TractorSpeed = 130f;
        public static int GarlandMode = 0;
        public static float GarlandSpeed = 1f;
        public static float GarlandBrightness = 1f;
        public static float GarlandHue = 0.55f;
        public static float GarlandSat = 0.85f;
        public static float GarlandVal = 1f;
        public static readonly HashSet<string> HiddenApps = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        public static readonly HashSet<string> NoDriftApps = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        public static int GarlandWhere = 0;
        public static float GarlandSize = 1f;
        public static float GarlandSpan = 52f;
        public static int GarlandAnim = 0;
        public static float DriftMax = 8.5f;
        public static float DriftGrow = 2f;
        public static int TractorCount = 1;
        public static readonly List<string> Tracks = new List<string>();
        public static int MusicVolume = 70;

        private static string FilePath()
        {
            try
            {
                string dir = Path.GetDirectoryName(Application.ExecutablePath);
                if (string.IsNullOrEmpty(dir)) return null;
                return Path.Combine(dir, "settings.ini");
            }
            catch { return null; }
        }

        public static void Load()
        {
            string p = FilePath();
            if (p == null || !File.Exists(p)) return;
            try
            {
                foreach (string line in File.ReadAllLines(p))
                {
                    int eq = line.IndexOf('=');
                    if (eq <= 0) continue;
                    string k = line.Substring(0, eq).Trim().ToLowerInvariant();
                    string v = line.Substring(eq + 1).Trim();

                    if (k == "hide")
                    {
                        HiddenApps.Clear();
                        foreach (string part in v.Split(','))
                        {
                            string t = part.Trim().ToLowerInvariant();
                            if (t.Length > 0) HiddenApps.Add(t);
                        }
                        continue;
                    }

                    if (k == "nodrift")
                    {
                        NoDriftApps.Clear();
                        foreach (string part in v.Split(','))
                        {
                            string t = part.Trim().ToLowerInvariant();
                            if (t.Length > 0) NoDriftApps.Add(t);
                        }
                        continue;
                    }

                    if (k == "tracks")
                    {
                        Tracks.Clear();
                        foreach (string part in v.Split('|'))
                        {
                            string t = part.Trim();
                            if (t.Length > 0) Tracks.Add(t);
                        }
                        continue;
                    }

                    if (k == "color")
                    {
                        string[] parts = v.Split(',');
                        float hh, ss, vv;
                        if (parts.Length == 3
                            && float.TryParse(parts[0], NumberStyles.Float, CultureInfo.InvariantCulture, out hh)
                            && float.TryParse(parts[1], NumberStyles.Float, CultureInfo.InvariantCulture, out ss)
                            && float.TryParse(parts[2], NumberStyles.Float, CultureInfo.InvariantCulture, out vv))
                        {
                            GarlandHue = hh - (float)Math.Floor(hh);
                            GarlandSat = Math.Max(0f, Math.Min(1f, ss));
                            GarlandVal = Math.Max(0.2f, Math.Min(1f, vv));
                        }
                        continue;
                    }

                    float f;
                    if (!float.TryParse(v, NumberStyles.Float, CultureInfo.InvariantCulture, out f)) continue;
                    if (k == "quality") Quality = Math.Max(0, Math.Min(2, (int)Math.Round(f)));
                    else if (k == "snow") SnowSpeed = Math.Max(0.4f, Math.Min(2.5f, f));
                    else if (k == "tractor") TractorSpeed = Math.Max(40f, Math.Min(300f, f));
                    else if (k == "garland") GarlandMode = Math.Max(0, Math.Min(3, (int)Math.Round(f)));
                    else if (k == "gradient") GarlandSpeed = Math.Max(0f, Math.Min(3f, f));
                    else if (k == "glow") GarlandBrightness = Math.Max(0.4f, Math.Min(1.6f, f));
                    else if (k == "where") GarlandWhere = Math.Max(0, Math.Min(2, (int)Math.Round(f)));
                    else if (k == "size") GarlandSize = Math.Max(0.6f, Math.Min(1.6f, f));
                    else if (k == "span") GarlandSpan = Math.Max(36f, Math.Min(90f, f));
                    else if (k == "anim") GarlandAnim = Math.Max(0, Math.Min(4, (int)Math.Round(f)));
                    else if (k == "drift") DriftMax = Math.Max(2f, Math.Min(40f, f));
                    else if (k == "grow") DriftGrow = Math.Max(0.2f, Math.Min(8f, f));
                    else if (k == "tractors") TractorCount = Math.Max(1, Math.Min(6, (int)Math.Round(f)));
                    else if (k == "musicvol") MusicVolume = Math.Max(0, Math.Min(100, (int)Math.Round(f)));
                }
            }
            catch { }
        }

        public static void Save()
        {
            string p = FilePath();
            if (p == null) return;
            try
            {
                var hidden = new List<string>(HiddenApps);
                hidden.Sort(StringComparer.OrdinalIgnoreCase);
                var noDrift = new List<string>(NoDriftApps);
                noDrift.Sort(StringComparer.OrdinalIgnoreCase);
                File.WriteAllText(p,
                    "quality=" + Quality.ToString(CultureInfo.InvariantCulture) + "\r\n" +
                    "snow=" + SnowSpeed.ToString("0.00", CultureInfo.InvariantCulture) + "\r\n" +
                    "tractor=" + TractorSpeed.ToString("0", CultureInfo.InvariantCulture) + "\r\n" +
                    "garland=" + GarlandMode.ToString(CultureInfo.InvariantCulture) + "\r\n" +
                    "gradient=" + GarlandSpeed.ToString("0.00", CultureInfo.InvariantCulture) + "\r\n" +
                    "glow=" + GarlandBrightness.ToString("0.00", CultureInfo.InvariantCulture) + "\r\n" +
                    "color=" + GarlandHue.ToString("0.000", CultureInfo.InvariantCulture) + "," +
                    GarlandSat.ToString("0.000", CultureInfo.InvariantCulture) + "," +
                    GarlandVal.ToString("0.000", CultureInfo.InvariantCulture) + "\r\n" +
                    "hide=" + string.Join(",", hidden.ToArray()) + "\r\n" +
                    "nodrift=" + string.Join(",", noDrift.ToArray()) + "\r\n" +
                    "where=" + GarlandWhere.ToString(CultureInfo.InvariantCulture) + "\r\n" +
                    "size=" + GarlandSize.ToString("0.00", CultureInfo.InvariantCulture) + "\r\n" +
                    "span=" + GarlandSpan.ToString("0", CultureInfo.InvariantCulture) + "\r\n" +
                    "anim=" + GarlandAnim.ToString(CultureInfo.InvariantCulture) + "\r\n" +
                    "drift=" + DriftMax.ToString("0.0", CultureInfo.InvariantCulture) + "\r\n" +
                    "grow=" + DriftGrow.ToString("0.00", CultureInfo.InvariantCulture) + "\r\n" +
                    "tractors=" + TractorCount.ToString(CultureInfo.InvariantCulture) + "\r\n" +
                    "musicvol=" + MusicVolume.ToString(CultureInfo.InvariantCulture) + "\r\n" +
                    "tracks=" + string.Join("|", Tracks.ToArray()) + "\r\n",
                    new UTF8Encoding(false));
            }
            catch { }
        }
    }

    internal sealed class SettingsForm : Form
    {
        protected override void OnPaintBackground(PaintEventArgs e)
        {
            if (BackgroundImage != null) e.Graphics.DrawImageUnscaled(BackgroundImage, 0, 0);
            else e.Graphics.Clear(BackColor);
        }

        private readonly SnowRenderer _renderer;        private readonly SnowField _field;
        private readonly GlassPicker _quality;
        private readonly GlassSlider _snowSpeed;
        private readonly GlassSlider _tractorSpeed;
        private readonly Label _snowValue;
        private readonly Label _tractorValue;
        private readonly GlassPicker _garlandMode;
        private readonly GlassSlider _gradSpeed;
        private readonly GlassSlider _glow;
        private readonly Label _gradValue;
        private readonly Label _glowValue;
        private readonly GlassSlider _drift;
        private readonly GlassSlider _grow;
        private readonly GlassSlider _tractorCount;
        private readonly Label _driftValue;
        private readonly Label _growValue;
        private readonly Label _tractorCountValue;
        private bool _loading = true;

        public SettingsForm(SnowRenderer renderer, SnowField field)
        {
            _renderer = renderer;
            _field = field;

            Text = "SnowAnime — настройки";
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            MinimizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;
            TopMost = true;
            ClientSize = new Size(348, 726);
            BackgroundImage = Skin.MakePanel(348, 726);
            BackgroundImageLayout = ImageLayout.None;
            BackColor = Color.FromArgb(24, 28, 38);
            ForeColor = Color.FromArgb(230, 238, 248);
            Font = new Font("Segoe UI", 9f);

            var title = new GlassLabel();
            title.Text = "Настройки снега";
            title.BackColor = Color.Transparent;
            title.Font = new Font("Segoe UI", 12f, FontStyle.Bold);
            title.ForeColor = Color.FromArgb(246, 250, 255);
            title.SetBounds(16, 12, 300, 26);
            Controls.Add(title);

            Controls.Add(MkLabel("Графика", 16, 46));

            _quality = new GlassPicker();
            _quality.DropDownStyle = ComboBoxStyle.DropDownList;
            _quality.Items.AddRange(new object[] { "Низкая", "Средняя", "Высокая" });
            _quality.SetBounds(16, 66, 312, 24);
            _quality.SelectedIndexChanged += delegate { if (!_loading) ApplyQuality(); };
            Controls.Add(_quality);

            Controls.Add(MkLabel("Скорость падения снега", 16, 104));
            _snowValue = MkLabel("100 %", 236, 104);
            _snowValue.TextAlign = ContentAlignment.TopRight;
            _snowValue.SetBounds(236, 104, 92, 18);
            Controls.Add(_snowValue);

            _snowSpeed = new GlassSlider();
            _snowSpeed.Minimum = 40;
            _snowSpeed.Maximum = 250;
            _snowSpeed.TickStyle = TickStyle.None;
            _snowSpeed.SetBounds(12, 124, 320, 34);
            _snowSpeed.ValueChanged += delegate { if (!_loading) ApplySnow(); };
            Controls.Add(_snowSpeed);

            Controls.Add(MkLabel("Скорость трактора", 16, 170));
            _tractorValue = MkLabel("130 px/s", 236, 170);
            _tractorValue.TextAlign = ContentAlignment.TopRight;
            _tractorValue.SetBounds(226, 170, 102, 18);
            Controls.Add(_tractorValue);

            _tractorSpeed = new GlassSlider();
            _tractorSpeed.Minimum = 40;
            _tractorSpeed.Maximum = 300;
            _tractorSpeed.TickStyle = TickStyle.None;
            _tractorSpeed.SetBounds(12, 190, 320, 34);
            _tractorSpeed.ValueChanged += delegate { if (!_loading) ApplyTractor(); };
            Controls.Add(_tractorSpeed);

            Controls.Add(MkLabel("Гирлянда", 16, 236));

            _garlandMode = new GlassPicker();
            _garlandMode.DropDownStyle = ComboBoxStyle.DropDownList;
            _garlandMode.Items.AddRange(new object[] { "Классика", "RGB", "Мега-градиент", "Свой цвет" });
            _garlandMode.SetBounds(16, 256, 226, 24);
            _garlandMode.SelectedIndexChanged += delegate { if (!_loading) ApplyGarlandMode(); };
            Controls.Add(_garlandMode);

            var colorBtn = new GlassButton();
            colorBtn.Text = "Цвет…";
            colorBtn.SetBounds(248, 256, 80, 24);
            colorBtn.Click += delegate { OpenColorWindow(); };
            Controls.Add(colorBtn);

            Controls.Add(MkLabel("Скорость градиента", 16, 302));
            _gradValue = MkLabel("100 %", 236, 302);
            _gradValue.TextAlign = ContentAlignment.TopRight;
            _gradValue.SetBounds(236, 302, 92, 18);
            Controls.Add(_gradValue);

            _gradSpeed = new GlassSlider();
            _gradSpeed.Minimum = 0;
            _gradSpeed.Maximum = 250;
            _gradSpeed.TickStyle = TickStyle.None;
            _gradSpeed.SetBounds(12, 322, 320, 34);
            _gradSpeed.ValueChanged += delegate { if (!_loading) ApplyGradient(); };
            Controls.Add(_gradSpeed);

            Controls.Add(MkLabel("Яркость гирлянды", 16, 368));
            _glowValue = MkLabel("100 %", 236, 368);
            _glowValue.TextAlign = ContentAlignment.TopRight;
            _glowValue.SetBounds(236, 368, 92, 18);
            Controls.Add(_glowValue);

            _glow = new GlassSlider();
            _glow.Minimum = 40;
            _glow.Maximum = 160;
            _glow.TickStyle = TickStyle.None;
            _glow.SetBounds(12, 388, 320, 34);
            _glow.ValueChanged += delegate { if (!_loading) ApplyGlow(); };
            Controls.Add(_glow);

            Controls.Add(MkLabel("Толщина сугробов", 16, 434));
            _driftValue = MkLabel("8.5 px", 236, 434);
            _driftValue.TextAlign = ContentAlignment.TopRight;
            _driftValue.SetBounds(236, 434, 92, 18);
            Controls.Add(_driftValue);

            _drift = new GlassSlider();
            _drift.Minimum = 2;
            _drift.Maximum = 40;
            _drift.TickStyle = TickStyle.None;
            _drift.SetBounds(12, 454, 320, 34);
            _drift.ValueChanged += delegate { if (!_loading) ApplyDrift(); };
            Controls.Add(_drift);

            Controls.Add(MkLabel("Скорость роста сугробов", 16, 500));
            _growValue = MkLabel("200 %", 236, 500);
            _growValue.TextAlign = ContentAlignment.TopRight;
            _growValue.SetBounds(236, 500, 92, 18);
            Controls.Add(_growValue);

            _grow = new GlassSlider();
            _grow.Minimum = 20;
            _grow.Maximum = 600;
            _grow.TickStyle = TickStyle.None;
            _grow.SetBounds(12, 520, 320, 34);
            _grow.ValueChanged += delegate { if (!_loading) ApplyGrow(); };
            Controls.Add(_grow);

            Controls.Add(MkLabel("Количество тракторов", 16, 566));
            _tractorCountValue = MkLabel("1", 236, 566);
            _tractorCountValue.TextAlign = ContentAlignment.TopRight;
            _tractorCountValue.SetBounds(236, 566, 92, 18);
            Controls.Add(_tractorCountValue);

            _tractorCount = new GlassSlider();
            _tractorCount.Minimum = 1;
            _tractorCount.Maximum = 6;
            _tractorCount.TickStyle = TickStyle.None;
            _tractorCount.SetBounds(12, 586, 320, 34);
            _tractorCount.ValueChanged += delegate { if (!_loading) ApplyTractorCount(); };
            Controls.Add(_tractorCount);

            var ok = new GlassButton();
            ok.Text = "Готово";
            ok.SetBounds(228, 644, 108, 30);
            ok.Click += delegate { Close(); };
            Controls.Add(ok);

            var appsBtn = new GlassButton();
            appsBtn.Text = "Приложения…";
            appsBtn.SetBounds(16, 644, 100, 30);
            appsBtn.Click += delegate { OpenAppsWindow(); };
            Controls.Add(appsBtn);

            var garlandBtn = new GlassButton();
            garlandBtn.Text = "Гирлянда…";
            garlandBtn.SetBounds(120, 644, 100, 30);
            garlandBtn.Click += delegate { OpenGarlandWindow(); };
            Controls.Add(garlandBtn);

            var aboutBtn = new GlassButton();
            aboutBtn.Text = "Об авторе…";
            aboutBtn.SetBounds(16, 680, 150, 30);
            aboutBtn.Click += delegate { OpenAboutWindow(); };
            Controls.Add(aboutBtn);

            var version = new GlassLabel();
            version.Text = "SnowAnime 3.02";
            version.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
            version.ForeColor = Color.FromArgb(205, 222, 238, 250);
            version.TextAlign = ContentAlignment.MiddleRight;
            version.SetBounds(228, 686, 108, 20);
            Controls.Add(version);

            _quality.SelectedIndex = SnowSettings.Quality;
            _snowSpeed.Value = Clamp((int)Math.Round(SnowSettings.SnowSpeed * 100f), _snowSpeed.Minimum, _snowSpeed.Maximum);
            _tractorSpeed.Value = Clamp((int)Math.Round(SnowSettings.TractorSpeed), _tractorSpeed.Minimum, _tractorSpeed.Maximum);
            _garlandMode.SelectedIndex = SnowSettings.GarlandMode;
            _gradSpeed.Value = Clamp((int)Math.Round(SnowSettings.GarlandSpeed * 100f), _gradSpeed.Minimum, _gradSpeed.Maximum);
            _glow.Value = Clamp((int)Math.Round(SnowSettings.GarlandBrightness * 100f), _glow.Minimum, _glow.Maximum);
            _drift.Value = Clamp((int)Math.Round(SnowSettings.DriftMax), _drift.Minimum, _drift.Maximum);
            _grow.Value = Clamp((int)Math.Round(SnowSettings.DriftGrow * 100f), _grow.Minimum, _grow.Maximum);
            _tractorCount.Value = Clamp(SnowSettings.TractorCount, _tractorCount.Minimum, _tractorCount.Maximum);
            UpdateLabels();
            _loading = false;
        }

        private static Label MkLabel(string text, int x, int y)
        {
            var l = new GlassLabel();
            l.Text = text;
            l.AutoSize = false;
            l.BackColor = Color.Transparent;
            l.SetBounds(x, y, 210, 18);
            return l;
        }

        private static int Clamp(int v, int lo, int hi)
        {
            return v < lo ? lo : (v > hi ? hi : v);
        }

        private void UpdateLabels()
        {
            _snowValue.Text = _snowSpeed.Value + " %";
            _tractorValue.Text = _tractorSpeed.Value + " px/s";
            _gradValue.Text = _gradSpeed.Value + " %";
            _glowValue.Text = _glow.Value + " %";
            _driftValue.Text = _drift.Value + " px";
            _growValue.Text = _grow.Value + " %";
            _tractorCountValue.Text = _tractorCount.Value.ToString();
        }

        private void ApplyQuality()
        {
            int q = _quality.SelectedIndex < 0 ? 1 : _quality.SelectedIndex;
            _renderer.SetQuality(q);
            SnowSettings.Quality = q;
            SnowSettings.Save();
        }

        private void ApplySnow()
        {
            float k = _snowSpeed.Value / 100f;
            _renderer.FallSpeed = k;
            SnowSettings.SnowSpeed = k;
            UpdateLabels();
            SnowSettings.Save();
        }

        private void ApplyTractor()
        {
            float v = _tractorSpeed.Value;
            if (_field != null) _field.TractorSpeed = v;
            SnowSettings.TractorSpeed = v;
            UpdateLabels();
            SnowSettings.Save();
        }

        private void ApplyGarlandMode()
        {
            int m = _garlandMode.SelectedIndex < 0 ? 0 : _garlandMode.SelectedIndex;
            if (_field != null) _field.GarlandMode = m;
            SnowSettings.GarlandMode = m;
            SnowSettings.Save();
        }

        private void ApplyGradient()
        {
            float v = _gradSpeed.Value / 100f;
            if (_field != null) _field.GarlandSpeed = v;
            SnowSettings.GarlandSpeed = v;
            UpdateLabels();
            SnowSettings.Save();
        }

        private void ApplyGlow()
        {
            float v = _glow.Value / 100f;
            if (_field != null) _field.GarlandBrightness = v;
            SnowSettings.GarlandBrightness = v;
            UpdateLabels();
            SnowSettings.Save();
        }

        private void ApplyDrift()
        {
            float v = _drift.Value;
            if (_field != null) _field.DriftMax = v;
            SnowSettings.DriftMax = v;
            UpdateLabels();
            SnowSettings.Save();
        }

        private void ApplyGrow()
        {
            float v = _grow.Value / 100f;
            if (_field != null) _field.DriftGrow = v;
            SnowSettings.DriftGrow = v;
            UpdateLabels();
            SnowSettings.Save();
        }

        private void ApplyTractorCount()
        {
            int v = _tractorCount.Value;
            if (_field != null) _field.TractorCount = v;
            SnowSettings.TractorCount = v;
            UpdateLabels();
            SnowSettings.Save();
        }

        private void OpenColorWindow()
        {
            if (_field == null) return;
            using (var f = new ColorForm(_field))
                f.ShowDialog(this);
            _loading = true;
            _garlandMode.SelectedIndex = Math.Max(0, Math.Min(3, _field.GarlandMode));
            _loading = false;
        }

        private void OpenAppsWindow()
        {
            if (_field == null) return;
            using (var f = new AppFilterForm(_field))
                f.ShowDialog(this);
        }

        private void OpenGarlandWindow()
        {
            if (_field == null) return;
            using (var f = new GarlandForm(_field))
                f.ShowDialog(this);
            _loading = true;
            _garlandMode.SelectedIndex = Math.Max(0, Math.Min(3, _field.GarlandMode));
            _loading = false;
        }

        private void OpenAboutWindow()
        {
            using (var f = new AboutForm())
                f.ShowDialog(this);
        }
    }

    internal sealed class AboutForm : Form
    {
        protected override void OnPaintBackground(PaintEventArgs e)
        {
            if (BackgroundImage != null) e.Graphics.DrawImageUnscaled(BackgroundImage, 0, 0);
            else e.Graphics.Clear(BackColor);
        }

        public AboutForm()
        {
            Text = "SnowAnime 3.02 — об авторе";
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            StartPosition = FormStartPosition.CenterParent;
            TopMost = true;
            ClientSize = new Size(540, 620);
            BackgroundImage = Skin.MakePanel(540, 620);
            BackgroundImageLayout = ImageLayout.None;
            BackColor = Color.FromArgb(24, 28, 38);
            ForeColor = Color.FromArgb(230, 238, 248);
            Font = new Font("Segoe UI", 9.5f);

            var title = new GlassLabel();
            title.Text = "Об авторе";
            title.Font = new Font("Segoe UI", 15f, FontStyle.Bold);
            title.ForeColor = Color.FromArgb(246, 250, 255);
            title.SetBounds(20, 14, 480, 30);
            Controls.Add(title);

            var name = new GlassLabel();
            name.Text = "Стрельцов Дмитрий Романович";
            name.Font = new Font("Segoe UI", 13f, FontStyle.Bold);
            name.SetBounds(20, 52, 500, 26);
            Controls.Add(name);

            var role = new GlassLabel();
            role.Text = "писатель на стихи.ру · автор приложения SnowAnime 3.02";
            role.Font = new Font("Segoe UI", 10f);
            role.ForeColor = Color.FromArgb(215, 228, 245);
            role.SetBounds(20, 82, 500, 20);
            Controls.Add(role);

            var link = new GlassButton();
            link.Text = "https://stihi.ru/avtor/dazai";
            link.SetBounds(20, 108, 300, 30);
            link.Click += delegate
            {
                try { Process.Start("https://stihi.ru/avtor/dazai"); }
                catch { }
            };
            Controls.Add(link);

            var bio = new GlassLabel();
            bio.Text = "Всем здравствуйте, кто зашёл сюда, я Стрельцов Дмитрий Романович.\r\n" +
                       "Родился я в маленьком городе Калач. Дата рождения: 18.04.2011.\r\n" +
                       "Номинант конкурса «Георгиевская лента 2025-2030».\r\n\r\n" +
                       "«Я считаю себя обычным человеком,\r\n" +
                       "который просто хочет жить»\r\n" +
                       "— Стрельцов Д.Р.";
            bio.SetBounds(20, 152, 500, 150);
            Controls.Add(bio);

            var note = new GlassLabel();
            note.Font = new Font("Segoe UI", 9.5f, FontStyle.Italic);
            note.ForeColor = Color.FromArgb(222, 234, 247);
            note.Text = "Это приложение я делал сначала просто для визуала снега — красивый снег\r\n" +
                        "на рабочем столе. Сугробы, трактор, гирлянда, музыка, салют и\r\n" +
                        "остальное появились позже, по ходу идей.";
            note.SetBounds(20, 316, 500, 90);
            Controls.Add(note);

            var close = new GlassButton();
            close.Text = "Закрыть";
            close.SetBounds(400, 566, 120, 30);
            close.Click += delegate { Close(); };
            Controls.Add(close);
        }
    }

    internal sealed class ColorForm : Form
    {
        protected override void OnPaintBackground(PaintEventArgs e)
        {
            if (BackgroundImage != null) e.Graphics.DrawImageUnscaled(BackgroundImage, 0, 0);
            else e.Graphics.Clear(BackColor);
        }

        private const int SvW = 336, SvH = 150, HueW = 336, HueH = 22;

        private readonly SnowField _field;
        private readonly PictureBox _svBox;
        private readonly PictureBox _hueBox;
        private readonly Panel _preview;
        private readonly Label _hex;
        private Bitmap _svBmp;
        private readonly Bitmap _hueBmp;
        private float _h, _s, _v;
        private readonly float _h0, _s0, _v0;
        private readonly int _mode0;
        private bool _restored;

        private static readonly Color[] Presets =
        {
            Color.FromArgb(255, 255, 60, 48), Color.FromArgb(255, 255, 140, 40), Color.FromArgb(255, 255, 224, 64),
            Color.FromArgb(255, 86, 230, 110), Color.FromArgb(255, 80, 220, 230), Color.FromArgb(255, 70, 140, 255),
            Color.FromArgb(255, 170, 96, 255), Color.FromArgb(255, 255, 110, 200), Color.FromArgb(255, 255, 255, 255)
        };

        public ColorForm(SnowField field)
        {
            _field = field;
            _h = _h0 = field.GarlandHue;
            _s = _s0 = field.GarlandSat;
            _v = _v0 = field.GarlandVal;
            _mode0 = field.GarlandMode;

            Text = "SnowAnime — цвет гирлянды";
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;
            TopMost = true;
            ClientSize = new Size(376, 396);
            BackgroundImage = Skin.MakePanel(376, 396);
            BackgroundImageLayout = ImageLayout.None;
            BackColor = Color.FromArgb(24, 28, 38);
            ForeColor = Color.FromArgb(230, 238, 248);
            Font = new Font("Segoe UI", 9f);

            var l1 = new GlassLabel();
            l1.Text = "Оттенок";
            l1.BackColor = Color.Transparent;
            l1.SetBounds(20, 10, 200, 18);
            Controls.Add(l1);

            _hueBox = new PictureBox();
            _hueBox.SetBounds(20, 30, HueW, HueH);
            _hueBmp = BuildHue();
            _hueBox.Paint += delegate(object o, PaintEventArgs e) { e.Graphics.DrawImageUnscaled(_hueBmp, 0, 0); };
            _hueBox.MouseDown += delegate(object o, MouseEventArgs e) { if (e.Button == MouseButtons.Left) { _hueBox.Capture = true; PickHue(e.X); } };
            _hueBox.MouseMove += delegate(object o, MouseEventArgs e) { if (_hueBox.Capture) PickHue(e.X); };
            _hueBox.MouseUp += delegate { _hueBox.Capture = false; };
            Controls.Add(_hueBox);

            _svBox = new PictureBox();
            _svBox.SetBounds(20, 58, SvW, SvH);
            _svBox.Paint += SvPaint;
            _svBox.MouseDown += delegate(object o, MouseEventArgs e) { if (e.Button == MouseButtons.Left) { _svBox.Capture = true; PickSv(e.X, e.Y); } };
            _svBox.MouseMove += delegate(object o, MouseEventArgs e) { if (_svBox.Capture) PickSv(e.X, e.Y); };
            _svBox.MouseUp += delegate { _svBox.Capture = false; };
            Controls.Add(_svBox);

            var l2 = new GlassLabel();
            l2.Text = "Цвет";
            l2.BackColor = Color.Transparent;
            l2.SetBounds(20, 216, 60, 18);
            Controls.Add(l2);

            _hex = new GlassLabel();
            _hex.BackColor = Color.Transparent;
            _hex.SetBounds(84, 216, 220, 18);
            Controls.Add(_hex);

            for (int i = 0; i < Presets.Length; i++)
            {
                var btn = new Button();
                btn.BackColor = Presets[i];
                btn.FlatStyle = FlatStyle.Flat;
                btn.FlatAppearance.BorderColor = Color.FromArgb(90, 96, 110);
                btn.SetBounds(20 + i * 37, 240, 30, 26);
                Color pc = Presets[i];
                btn.Click += delegate
                {
                    float ph, ps, pv;
                    RgbToHsv(pc, out ph, out ps, out pv);
                    _h = ph; _s = ps; _v = pv;
                    BuildSv();
                    Apply();
                };
                Controls.Add(btn);
            }

            _preview = new Panel();
            _preview.SetBounds(20, 278, SvW, 54);
            _preview.Paint += PreviewPaint;
            Controls.Add(_preview);

            var cancel = new GlassButton();
            cancel.Text = "Отмена";
            cancel.SetBounds(146, 348, 100, 30);
            cancel.Click += delegate { DialogResult = DialogResult.Cancel; Close(); };
            Controls.Add(cancel);

            var ok = new GlassButton();
            ok.Text = "Готово";
            ok.SetBounds(256, 348, 100, 30);
            ok.Click += delegate { _restored = true; DialogResult = DialogResult.OK; Close(); };
            Controls.Add(ok);

            BuildSv();
            UpdateHex();
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (DialogResult != DialogResult.OK) Restore();
            base.OnFormClosing(e);
        }

        private void Restore()
        {
            if (_restored) return;
            _restored = true;
            _field.GarlandMode = _mode0;
            _field.GarlandHue = _h0;
            _field.GarlandSat = _s0;
            _field.GarlandVal = _v0;
            SnowSettings.GarlandMode = _mode0;
            SnowSettings.GarlandHue = _h0;
            SnowSettings.GarlandSat = _s0;
            SnowSettings.GarlandVal = _v0;
            SnowSettings.Save();
        }

        private static void RgbToHsv(Color c, out float h, out float s, out float v)
        {
            float r = c.R / 255f, g = c.G / 255f, b = c.B / 255f;
            float max = Math.Max(r, Math.Max(g, b));
            float min = Math.Min(r, Math.Min(g, b));
            v = max;
            float d = max - min;
            s = max <= 0f ? 0f : d / max;
            if (d <= 0f) { h = 0f; return; }
            if (max == r) h = ((g - b) / d) % 6f;
            else if (max == g) h = (b - r) / d + 2f;
            else h = (r - g) / d + 4f;
            h /= 6f;
            if (h < 0f) h += 1f;
        }

        private static int Argb(Color c)
        {
            return unchecked((int)(0xFF000000u | ((uint)c.R << 16) | ((uint)c.G << 8) | c.B));
        }

        private static Bitmap BuildHue()
        {
            var bmp = new Bitmap(HueW, HueH, PixelFormat.Format32bppArgb);
            var px = new int[HueW * HueH];
            for (int x = 0; x < HueW; x++)
            {
                int argb = Argb(SnowField.Hsv(x / (float)(HueW - 1), 1f, 1f));
                for (int y = 0; y < HueH; y++) px[y * HueW + x] = argb;
            }
            BitmapData bd = bmp.LockBits(new Rectangle(0, 0, HueW, HueH), ImageLockMode.WriteOnly, PixelFormat.Format32bppArgb);
            try { Marshal.Copy(px, 0, bd.Scan0, px.Length); }
            finally { bmp.UnlockBits(bd); }
            return bmp;
        }

        private void BuildSv()
        {
            if (_svBmp == null) _svBmp = new Bitmap(SvW, SvH, PixelFormat.Format32bppArgb);
            var px = new int[SvW * SvH];
            for (int y = 0; y < SvH; y++)
            {
                float v = 1f - y / (float)(SvH - 1);
                int row = y * SvW;
                for (int x = 0; x < SvW; x++)
                    px[row + x] = Argb(SnowField.Hsv(_h, x / (float)(SvW - 1), v));
            }
            BitmapData bd = _svBmp.LockBits(new Rectangle(0, 0, SvW, SvH), ImageLockMode.WriteOnly, PixelFormat.Format32bppArgb);
            try { Marshal.Copy(px, 0, bd.Scan0, px.Length); }
            finally { _svBmp.UnlockBits(bd); }
            _svBox.Invalidate();
        }

        private void PickHue(int x)
        {
            _h = Math.Max(0f, Math.Min(1f, x / (float)(HueW - 1)));
            BuildSv();
            Apply();
        }

        private void PickSv(int x, int y)
        {
            _s = Math.Max(0f, Math.Min(1f, x / (float)(SvW - 1)));
            _v = 1f - Math.Max(0f, Math.Min(1f, y / (float)(SvH - 1)));
            Apply();
            _svBox.Invalidate();
        }

        private void Apply()
        {
            _field.GarlandMode = 3;
            _field.GarlandHue = _h;
            _field.GarlandSat = _s;
            _field.GarlandVal = _v;
            SnowSettings.GarlandMode = 3;
            SnowSettings.GarlandHue = _h;
            SnowSettings.GarlandSat = _s;
            SnowSettings.GarlandVal = _v;
            SnowSettings.Save();
            UpdateHex();
            _preview.Invalidate();
        }

        private void UpdateHex()
        {
            Color c = SnowField.Hsv(_h, _s, _v);
            _hex.Text = string.Format("#{0:X2}{1:X2}{2:X2}", c.R, c.G, c.B) +
                        "   RGB(" + c.R + ", " + c.G + ", " + c.B + ")";
        }

        private void SvPaint(object sender, PaintEventArgs e)
        {
            if (_svBmp != null) e.Graphics.DrawImageUnscaled(_svBmp, 0, 0);
            float cx = _s * (SvW - 1);
            float cy = (1f - _v) * (SvH - 1);
            using (var pen = new Pen(Color.FromArgb(180, 0, 0, 0), 3f))
                e.Graphics.DrawEllipse(pen, cx - 6f, cy - 6f, 12f, 12f);
            using (var pen = new Pen(Color.White, 1.6f))
                e.Graphics.DrawEllipse(pen, cx - 6f, cy - 6f, 12f, 12f);
        }

        private void PreviewPaint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.Clear(Color.FromArgb(20, 24, 32));
            Color c = SnowField.Hsv(_h, _s, _v);
            int w = _preview.Width;
            for (int i = 0; i < 5; i++)
            {
                float cx = 34f + i * (w - 68f) / 4f;
                float cy = _preview.Height / 2f;
                using (var gp = new GraphicsPath())
                {
                    gp.AddEllipse(cx - 24f, cy - 24f, 48f, 48f);
                    using (var pgb = new PathGradientBrush(gp))
                    {
                        pgb.CenterColor = Color.FromArgb(80, c);
                        pgb.SurroundColors = new[] { Color.FromArgb(0, c) };
                        pgb.FocusScales = new PointF(0.04f, 0.04f);
                        g.FillPath(pgb, gp);
                    }
                }
                using (var br = new SolidBrush(c)) g.FillEllipse(br, cx - 5.5f, cy - 5.5f, 11f, 11f);
                using (var br = new SolidBrush(Color.White)) g.FillEllipse(br, cx - 1.7f, cy - 1.7f, 3.4f, 3.4f);
            }
        }
    }

    internal sealed class GlassAppList : Control
    {
        public sealed class Row
        {
            public string Proc;
            public string Title;
            public bool Checked = true;
        }

        private readonly List<Row> _rows = new List<Row>();
        private int _offset;
        private const int RowH = 26;

        public event EventHandler Changed;

        public GlassAppList()
        {
            SetStyle(ControlStyles.SupportsTransparentBackColor | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint, true);
            BackColor = Color.Transparent;
            ForeColor = Color.FromArgb(238, 244, 254);
            Font = new Font("Segoe UI", 9f);
            Cursor = Cursors.Hand;
        }

        public List<Row> Rows { get { return _rows; } }

        public void SetRows(List<Row> rows)
        {
            _rows.Clear();
            _rows.AddRange(rows);
            _offset = 0;
            Invalidate();
        }

        private int VisibleCount { get { return Math.Max(1, Height / RowH); } }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            int n = VisibleCount;
            for (int i = 0; i < n; i++)
            {
                int idx = _offset + i;
                if (idx >= _rows.Count) break;
                Row row = _rows[idx];
                int y = i * RowH;

                var box = new Rectangle(8, y + 5, 16, 16);
                using (var pen = new Pen(Color.FromArgb(200, 235, 242, 252), 1.3f))
                    g.DrawRectangle(pen, box);
                if (row.Checked)
                {
                    using (var pen = new Pen(Color.FromArgb(245, 120, 205, 255), 2.2f))
                        g.DrawLines(pen, new[]
                        {
                            new PointF(box.Left + 4f, box.Top + 8.5f),
                            new PointF(box.Left + 7f, box.Top + 11.5f),
                            new PointF(box.Left + 12.5f, box.Top + 4f)
                        });
                }

                string text = row.Proc + "  —  " + row.Title;
                var rect = new Rectangle(32, y, Width - 40, RowH);
                TextFormatFlags f = TextFormatFlags.NoPadding | TextFormatFlags.VerticalCenter |
                                    TextFormatFlags.EndEllipsis | TextFormatFlags.SingleLine;
                TextRenderer.DrawText(g, text, Font, new Rectangle(rect.X + 1, rect.Y + 1, rect.Width, rect.Height),
                    Color.FromArgb(210, 0, 0, 0), f);
                TextRenderer.DrawText(g, text, Font, rect,
                    row.Checked ? ForeColor : Color.FromArgb(165, 200, 208, 222), f);
            }
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            int idx = _offset + e.Y / RowH;
            if (idx < 0 || idx >= _rows.Count) return;
            _rows[idx].Checked = !_rows[idx].Checked;
            Invalidate();
            if (Changed != null) Changed(this, EventArgs.Empty);
        }

        protected override void OnMouseWheel(MouseEventArgs e)
        {
            base.OnMouseWheel(e);
            int max = Math.Max(0, _rows.Count - VisibleCount);
            _offset = e.Delta > 0 ? Math.Max(0, _offset - 1) : Math.Min(max, _offset + 1);
            Invalidate();
        }
    }

    internal sealed class AppFilterForm : Form
    {
        protected override void OnPaintBackground(PaintEventArgs e)
        {
            if (BackgroundImage != null) e.Graphics.DrawImageUnscaled(BackgroundImage, 0, 0);
            else e.Graphics.Clear(BackColor);
        }

        private sealed class Row
        {
            public string Proc;
            public string Title;
            public override string ToString() { return Proc + "  —  " + Title; }
        }

        private readonly SnowField _field;
        private readonly GlassAppList _list;
        private readonly GlassAppList _driftList;

        public AppFilterForm(SnowField field)
        {
            _field = field;

            Text = "SnowAnime — снег и сугробы на окнах";
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;
            TopMost = true;
            ClientSize = new Size(470, 660);
            BackgroundImage = Skin.MakePanel(470, 660);
            BackgroundImageLayout = ImageLayout.None;
            BackColor = Color.FromArgb(24, 28, 38);
            ForeColor = Color.FromArgb(230, 238, 248);
            Font = new Font("Segoe UI", 9f);

            var hint = new GlassLabel();
            hint.Text = "Снимите галочку — снег не будет рисоваться поверх окон этого приложения.";
            hint.BackColor = Color.Transparent;
            hint.SetBounds(14, 12, 442, 34);
            Controls.Add(hint);

            _list = new GlassAppList();
            _list.SetBounds(14, 50, 442, 250);
            _list.Changed += delegate { Apply(); };
            Controls.Add(_list);

            var driftHint = new GlassLabel();
            driftHint.Text = "Сугробы: снимите галочку — сугроб на окне этого приложения не наметается, а снег продолжит идти.";
            driftHint.BackColor = Color.Transparent;
            driftHint.SetBounds(14, 306, 442, 44);
            Controls.Add(driftHint);

            _driftList = new GlassAppList();
            _driftList.SetBounds(14, 354, 442, 240);
            _driftList.Changed += delegate { Apply(); };
            Controls.Add(_driftList);

            var refresh = new GlassButton();
            refresh.Text = "Обновить список";
            refresh.SetBounds(14, 606, 150, 30);
            refresh.Click += delegate { Reload(); };
            Controls.Add(refresh);

            var ok = new GlassButton();
            ok.Text = "Готово";
            ok.SetBounds(366, 606, 90, 30);
            ok.Click += delegate { Close(); };
            Controls.Add(ok);

            Reload();
        }

        private static string TitleOf(IntPtr h)
        {
            var sb = new StringBuilder(256);
            Native.GetWindowText(h, sb, 256);
            string t = sb.ToString();
            if (t.Length > 44) t = t.Substring(0, 44) + "…";
            return t;
        }

        private void Reload()
        {
            var rows = new List<GlassAppList.Row>();
            var driftRows = new List<GlassAppList.Row>();
            List<WinRect> wins = WindowTracker.SnapshotApps(Process.GetCurrentProcess().Id, IntPtr.Zero);
            var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            for (int i = 0; i < wins.Count; i++)
            {
                WinRect w = wins[i];
                if (string.IsNullOrEmpty(w.Proc)) continue;
                if (!seen.Add(w.Proc)) continue;
                string title = TitleOf(w.Hwnd) + (w.Minimized ? "  (свёрнуто)" : "");

                var row = new GlassAppList.Row();
                row.Proc = w.Proc;
                row.Title = title;
                row.Checked = !_field.HiddenApps.Contains(w.Proc);
                rows.Add(row);

                var drow = new GlassAppList.Row();
                drow.Proc = w.Proc;
                drow.Title = title;
                drow.Checked = !SnowSettings.NoDriftApps.Contains(w.Proc);
                driftRows.Add(drow);
            }
            foreach (string proc in _field.HiddenApps)
            {
                if (seen.Contains(proc)) continue;
                var row = new GlassAppList.Row();
                row.Proc = proc;
                row.Title = "не запущено";
                row.Checked = false;
                rows.Add(row);
            }
            foreach (string proc in SnowSettings.NoDriftApps)
            {
                if (seen.Contains(proc)) continue;
                var row = new GlassAppList.Row();
                row.Proc = proc;
                row.Title = "не запущено";
                row.Checked = false;
                driftRows.Add(row);
            }
            _list.SetRows(rows);
            _driftList.SetRows(driftRows);
        }

        private void Apply()
        {
            SnowSettings.HiddenApps.Clear();
            for (int i = 0; i < _list.Rows.Count; i++)
            {
                GlassAppList.Row row = _list.Rows[i];
                if (!row.Checked) SnowSettings.HiddenApps.Add(row.Proc);
            }
            SnowSettings.NoDriftApps.Clear();
            for (int i = 0; i < _driftList.Rows.Count; i++)
            {
                GlassAppList.Row row = _driftList.Rows[i];
                if (!row.Checked) SnowSettings.NoDriftApps.Add(row.Proc);
            }
            SnowSettings.Save();
            _field.ApplyHiddenApps(SnowSettings.HiddenApps);
            _field.ApplyNoDriftApps(SnowSettings.NoDriftApps);
        }
    }

    internal static class Skin
    {
        private static Bitmap _bg;
        private static bool _tried;

        public static Bitmap Bg
        {
            get
            {
                if (!_tried)
                {
                    _tried = true;
                    try
                    {
                        string dir = Path.GetDirectoryName(Application.ExecutablePath);
                        string p = Path.Combine(dir ?? "", "background.jpg");
                        if (File.Exists(p))
                        {
                            using (var src = new Bitmap(p))
                                _bg = new Bitmap(src);
                        }
                    }
                    catch { _bg = null; }
                }
                return _bg;
            }
        }

        public static void Paint(Control c, Graphics g)
        {
            g.Clear(Color.FromArgb(24, 28, 38));
            Bitmap b = Bg;
            if (b == null) return;

            int w = Math.Max(1, c.Width);
            int h = Math.Max(1, c.Height);
            float s = Math.Max(w / (float)b.Width, h / (float)b.Height);
            float dw = b.Width * s;
            float dh = b.Height * s;
            float dx = (w - dw) * 0.5f;
            float dy = (h - dh) * 0.5f;

            g.InterpolationMode = InterpolationMode.HighQualityBicubic;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;
            g.DrawImage(b, dx, dy, dw, dh);
            using (var br = new SolidBrush(Color.FromArgb(130, 8, 10, 16)))
                g.FillRectangle(br, 0, 0, w, h);
        }

        public static Bitmap MakePanel(int w, int h)
        {
            var bmp = new Bitmap(Math.Max(1, w), Math.Max(1, h), PixelFormat.Format32bppPArgb);
            using (var g = Graphics.FromImage(bmp))
            {
                g.Clear(Color.FromArgb(24, 28, 38));
                Bitmap b = Bg;
                if (b != null)
                {
                    float s = Math.Max(w / (float)b.Width, h / (float)b.Height);
                    float dw = b.Width * s;
                    float dh = b.Height * s;
                    g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                    g.PixelOffsetMode = PixelOffsetMode.HighQuality;
                    g.DrawImage(b, (w - dw) * 0.5f, (h - dh) * 0.5f, dw, dh);
                }
                using (var br = new SolidBrush(Color.FromArgb(168, 8, 10, 16)))
                    g.FillRectangle(br, 0, 0, w, h);
            }
            return bmp;
        }
    }

    internal sealed class GlassLabel : Label
    {
        public GlassLabel()
        {
            BackColor = Color.Transparent;
            SetStyle(ControlStyles.SupportsTransparentBackColor | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer, true);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            TextFormatFlags flags = TextFormatFlags.NoPadding;
            if (TextAlign == ContentAlignment.TopRight || TextAlign == ContentAlignment.MiddleRight ||
                TextAlign == ContentAlignment.BottomRight)
                flags |= TextFormatFlags.Right;

            var rect = new Rectangle(1, 1, Width, Height);
            TextRenderer.DrawText(e.Graphics, Text, Font, rect, Color.FromArgb(210, 0, 0, 0), flags);
            rect.Offset(-1, -1);
            TextRenderer.DrawText(e.Graphics, Text, Font, rect, ForeColor, flags);
        }
    }

    internal sealed class GlassItems
    {
        private readonly List<string> _list = new List<string>();
        public int Count { get { return _list.Count; } }
        public string this[int i] { get { return _list[i]; } }
        public void Add(string s) { _list.Add(s); }
        public void AddRange(object[] items)
        {
            for (int i = 0; i < items.Length; i++) _list.Add(items[i] == null ? "" : items[i].ToString());
        }
    }

    internal sealed class GlassPicker : Control
    {
        public readonly GlassItems Items = new GlassItems();
        public ComboBoxStyle DropDownStyle { get; set; }
        private int _index = -1;

        public event EventHandler SelectedIndexChanged;

        public GlassPicker()
        {
            SetStyle(ControlStyles.SupportsTransparentBackColor | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint, true);
            BackColor = Color.Transparent;
            ForeColor = Color.FromArgb(238, 244, 254);
            Font = new Font("Segoe UI", 9f);
            Cursor = Cursors.Hand;
        }

        public int SelectedIndex
        {
            get { return _index; }
            set
            {
                int v = value;
                if (v >= Items.Count) v = Items.Count - 1;
                if (v < -1) v = -1;
                if (v == _index) return;
                _index = v;
                Invalidate();
                if (SelectedIndexChanged != null) SelectedIndexChanged(this, EventArgs.Empty);
            }
        }

        public string SelectedText { get { return _index >= 0 && _index < Items.Count ? Items[_index] : ""; } }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            using (var br = new SolidBrush(ForeColor))
                g.DrawString(SelectedText, Font, br, 2f, (Height - Font.Height) / 2f);
            float x = Width - 16f;
            float y = Height / 2f - 2.5f;
            using (var br = new SolidBrush(Color.FromArgb(220, 235, 242, 252)))
                g.FillPolygon(br, new[] { new PointF(x, y), new PointF(x + 9f, y), new PointF(x + 4.5f, y + 5.5f) });
            using (var pen = new Pen(Color.FromArgb(95, 220, 232, 248), 1f))
                g.DrawLine(pen, 0, Height - 1, Width - 1, Height - 1);
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            var menu = new ContextMenu();
            for (int i = 0; i < Items.Count; i++)
            {
                int idx = i;
                var mi = new MenuItem(Items[i]);
                mi.Click += delegate { SelectedIndex = idx; };
                menu.MenuItems.Add(mi);
            }
            menu.Show(this, new Point(0, Height));
        }
    }

    internal sealed class GlassSlider : Control
    {
        public int Minimum = 0;
        public int Maximum = 100;
        public TickStyle TickStyle { get; set; }
        private int _value = 50;

        public event EventHandler ValueChanged;

        public GlassSlider()
        {
            SetStyle(ControlStyles.SupportsTransparentBackColor | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint, true);
            BackColor = Color.Transparent;
            Cursor = Cursors.Hand;
        }

        public int Value
        {
            get { return _value; }
            set
            {
                int v = value;
                if (v < Minimum) v = Minimum;
                if (v > Maximum) v = Maximum;
                if (v == _value) return;
                _value = v;
                Invalidate();
                if (ValueChanged != null) ValueChanged(this, EventArgs.Empty);
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            int y = Height / 2;
            float t = (Value - Minimum) / (float)Math.Max(1, Maximum - Minimum);
            float x = 8f + (Width - 16f) * t;

            using (var pen = new Pen(Color.FromArgb(120, 0, 0, 0), 4f))
                g.DrawLine(pen, 8f, y + 1f, Width - 8f, y + 1f);
            using (var pen = new Pen(Color.FromArgb(150, 235, 242, 252), 2f))
                g.DrawLine(pen, 8f, y, Width - 8f, y);
            using (var pen = new Pen(Color.FromArgb(235, 130, 200, 255), 3f))
                g.DrawLine(pen, 8f, y, x, y);

            g.FillEllipse(Brushes.White, x - 6f, y - 6f, 12f, 12f);
            using (var pen = new Pen(Color.FromArgb(220, 90, 150, 255), 1.5f))
                g.DrawEllipse(pen, x - 6f, y - 6f, 12f, 12f);
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            if (e.Button != MouseButtons.Left) return;
            Capture = true;
            SetFromX(e.X);
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            if (Capture) SetFromX(e.X);
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            base.OnMouseUp(e);
            Capture = false;
        }

        private void SetFromX(int x)
        {
            float t = (x - 8f) / Math.Max(1f, Width - 16f);
            Value = (int)Math.Round(Minimum + t * (Maximum - Minimum));
        }
    }

    internal sealed class GlassButton : Control
    {
        private bool _over;

        public GlassButton()
        {
            SetStyle(ControlStyles.SupportsTransparentBackColor | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint |
                     ControlStyles.StandardClick, true);
            BackColor = Color.Transparent;
            ForeColor = Color.FromArgb(242, 247, 255);
            Font = new Font("Segoe UI", 9f);
            Cursor = Cursors.Hand;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            var rect = new RectangleF(0.5f, 0.5f, Width - 2f, Height - 2f);
            using (var br = new SolidBrush(Color.FromArgb(_over ? 70 : 26, 8, 12, 20)))
                g.FillRectangle(br, rect);
            using (var pen = new Pen(Color.FromArgb(_over ? 230 : 150, 235, 242, 252), 1f))
                g.DrawRectangle(pen, rect.X, rect.Y, rect.Width, rect.Height);
            using (var sf = new StringFormat())
            {
                sf.Alignment = StringAlignment.Center;
                sf.LineAlignment = StringAlignment.Center;
                using (var br = new SolidBrush(ForeColor))
                    g.DrawString(Text, Font, br, new RectangleF(0, 0, Width, Height), sf);
            }
        }

        protected override void OnMouseEnter(EventArgs e) { _over = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { _over = false; Invalidate(); base.OnMouseLeave(e); }
    }

    internal sealed class GarlandForm : Form
    {
        protected override void OnPaintBackground(PaintEventArgs e)
        {
            if (BackgroundImage != null) e.Graphics.DrawImageUnscaled(BackgroundImage, 0, 0);
            else e.Graphics.Clear(BackColor);
        }

        private static readonly Color[] Classic =
        {
            Color.FromArgb(255, 255, 206, 118), Color.FromArgb(255, 255, 86, 84),
            Color.FromArgb(255, 112, 236, 138), Color.FromArgb(255, 104, 170, 255),
            Color.FromArgb(255, 246, 140, 224)
        };

        private readonly SnowField _field;
        private readonly GlassPicker _where;
        private readonly GlassPicker _anim;
        private readonly GlassPicker _mode;
        private readonly GlassSlider _size;
        private readonly GlassSlider _span;
        private readonly GlassSlider _glow;
        private readonly GlassSlider _speed;
        private readonly Label _sizeVal;
        private readonly Label _spanVal;
        private readonly Label _glowVal;
        private readonly Label _speedVal;
        private readonly Panel _preview;
        private readonly Timer _timer;
        private bool _loading = true;

        public GarlandForm(SnowField field)
        {
            _field = field;

            Text = "SnowAnime — гирлянда";
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;
            TopMost = true;
            ClientSize = new Size(376, 562);
            BackgroundImage = Skin.MakePanel(376, 562);
            BackgroundImageLayout = ImageLayout.None;
            BackColor = Color.FromArgb(24, 28, 38);
            ForeColor = Color.FromArgb(230, 238, 248);
            Font = new Font("Segoe UI", 9f);

            var title = new GlassLabel();
            title.Text = "Гирлянда";
            title.BackColor = Color.Transparent;
            title.Font = new Font("Segoe UI", 12f, FontStyle.Bold);
            title.SetBounds(16, 10, 300, 26);
            Controls.Add(title);

            Controls.Add(MkLabel("Где гирлянда", 16, 44));
            _where = new GlassPicker();
            _where.DropDownStyle = ComboBoxStyle.DropDownList;
            _where.Items.AddRange(new object[] { "На окнах", "Сверху экрана", "Везде" });
            _where.SetBounds(16, 62, 316, 24);
            _where.SelectedIndexChanged += delegate { if (!_loading) ApplyWhere(); };
            Controls.Add(_where);

            Controls.Add(MkLabel("Режим анимации", 16, 98));
            _anim = new GlassPicker();
            _anim.DropDownStyle = ComboBoxStyle.DropDownList;
            _anim.Items.AddRange(new object[] { "Плавное мерцание", "Дыхание", "Моргание", "Бегущие огни", "Вспышки" });
            _anim.SetBounds(16, 116, 316, 24);
            _anim.SelectedIndexChanged += delegate { if (!_loading) ApplyAnim(); };
            Controls.Add(_anim);

            Controls.Add(MkLabel("Цвет", 16, 152));
            _mode = new GlassPicker();
            _mode.DropDownStyle = ComboBoxStyle.DropDownList;
            _mode.Items.AddRange(new object[] { "Классика", "RGB", "Мега-градиент", "Свой цвет" });
            _mode.SetBounds(16, 170, 226, 24);
            _mode.SelectedIndexChanged += delegate { if (!_loading) ApplyMode(); };
            Controls.Add(_mode);

            var colorBtn = new GlassButton();
            colorBtn.Text = "Цвет…";
            colorBtn.SetBounds(250, 170, 82, 24);
            colorBtn.Click += delegate { using (var f = new ColorForm(_field)) f.ShowDialog(this); _mode.SelectedIndex = Math.Max(0, Math.Min(3, _field.GarlandMode)); };
            Controls.Add(colorBtn);

            Controls.Add(MkLabel("Размер", 16, 204));
            _sizeVal = MkLabel("100 %", 268, 204);
            _sizeVal.SetBounds(268, 204, 64, 18);
            _sizeVal.TextAlign = ContentAlignment.TopRight;
            Controls.Add(_sizeVal);
            _size = new GlassSlider();
            _size.Minimum = 60;
            _size.Maximum = 160;
            _size.TickStyle = TickStyle.None;
            _size.SetBounds(12, 224, 340, 34);
            _size.ValueChanged += delegate { if (!_loading) ApplySize(); };
            Controls.Add(_size);

            Controls.Add(MkLabel("Шаг лампочек", 16, 266));
            _spanVal = MkLabel("52 px", 268, 266);
            _spanVal.SetBounds(268, 266, 64, 18);
            _spanVal.TextAlign = ContentAlignment.TopRight;
            Controls.Add(_spanVal);
            _span = new GlassSlider();
            _span.Minimum = 36;
            _span.Maximum = 90;
            _span.TickStyle = TickStyle.None;
            _span.SetBounds(12, 286, 340, 34);
            _span.ValueChanged += delegate { if (!_loading) ApplySpan(); };
            Controls.Add(_span);

            Controls.Add(MkLabel("Яркость", 16, 328));
            _glowVal = MkLabel("100 %", 268, 328);
            _glowVal.SetBounds(268, 328, 64, 18);
            _glowVal.TextAlign = ContentAlignment.TopRight;
            Controls.Add(_glowVal);
            _glow = new GlassSlider();
            _glow.Minimum = 40;
            _glow.Maximum = 160;
            _glow.TickStyle = TickStyle.None;
            _glow.SetBounds(12, 348, 340, 34);
            _glow.ValueChanged += delegate { if (!_loading) ApplyGlow(); };
            Controls.Add(_glow);

            Controls.Add(MkLabel("Скорость", 16, 390));
            _speedVal = MkLabel("100 %", 268, 390);
            _speedVal.SetBounds(268, 390, 64, 18);
            _speedVal.TextAlign = ContentAlignment.TopRight;
            Controls.Add(_speedVal);
            _speed = new GlassSlider();
            _speed.Minimum = 0;
            _speed.Maximum = 250;
            _speed.TickStyle = TickStyle.None;
            _speed.SetBounds(12, 410, 340, 34);
            _speed.ValueChanged += delegate { if (!_loading) ApplySpeed(); };
            Controls.Add(_speed);

            _preview = new Panel();
            _preview.SetBounds(16, 452, 344, 56);
            _preview.Paint += PreviewPaint;
            Controls.Add(_preview);

            var ok = new GlassButton();
            ok.Text = "Готово";
            ok.SetBounds(246, 520, 110, 30);
            ok.Click += delegate { Close(); };
            Controls.Add(ok);

            _timer = new Timer();
            _timer.Interval = 40;
            _timer.Tick += delegate { _preview.Invalidate(); };
            _timer.Start();

            _where.SelectedIndex = SnowSettings.GarlandWhere;
            _anim.SelectedIndex = SnowSettings.GarlandAnim;
            _mode.SelectedIndex = Math.Max(0, Math.Min(3, field.GarlandMode));
            _size.Value = Clampi((int)Math.Round(field.GarlandSize * 100f), _size.Minimum, _size.Maximum);
            _span.Value = Clampi((int)Math.Round(field.GarlandSpan), _span.Minimum, _span.Maximum);
            _glow.Value = Clampi((int)Math.Round(field.GarlandBrightness * 100f), _glow.Minimum, _glow.Maximum);
            _speed.Value = Clampi((int)Math.Round(field.GarlandSpeed * 100f), _speed.Minimum, _speed.Maximum);
            UpdateLabels();
            _loading = false;
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            _timer.Stop();
            _timer.Dispose();
            base.OnFormClosed(e);
        }

        private static int Clampi(int v, int lo, int hi)
        {
            return v < lo ? lo : (v > hi ? hi : v);
        }

        private static Label MkLabel(string text, int x, int y)
        {
            var l = new GlassLabel();
            l.Text = text;
            l.AutoSize = false;
            l.BackColor = Color.Transparent;
            l.SetBounds(x, y, 220, 18);
            return l;
        }

        private void UpdateLabels()
        {
            _sizeVal.Text = _size.Value + " %";
            _spanVal.Text = _span.Value + " px";
            _glowVal.Text = _glow.Value + " %";
            _speedVal.Text = _speed.Value + " %";
        }

        private void ApplyWhere()
        {
            int v = Math.Max(0, _where.SelectedIndex);
            _field.GarlandWhere = v;
            SnowSettings.GarlandWhere = v;
            SnowSettings.Save();
        }

        private void ApplyAnim()
        {
            int v = Math.Max(0, _anim.SelectedIndex);
            _field.GarlandAnim = v;
            SnowSettings.GarlandAnim = v;
            SnowSettings.Save();
        }

        private void ApplyMode()
        {
            int v = Math.Max(0, _mode.SelectedIndex);
            _field.GarlandMode = v;
            SnowSettings.GarlandMode = v;
            SnowSettings.Save();
        }

        private void ApplySize()
        {
            float v = _size.Value / 100f;
            _field.GarlandSize = v;
            SnowSettings.GarlandSize = v;
            UpdateLabels();
            SnowSettings.Save();
        }

        private void ApplySpan()
        {
            float v = _span.Value;
            _field.GarlandSpan = v;
            SnowSettings.GarlandSpan = v;
            UpdateLabels();
            SnowSettings.Save();
        }

        private void ApplyGlow()
        {
            float v = _glow.Value / 100f;
            _field.GarlandBrightness = v;
            SnowSettings.GarlandBrightness = v;
            UpdateLabels();
            SnowSettings.Save();
        }

        private void ApplySpeed()
        {
            float v = _speed.Value / 100f;
            _field.GarlandSpeed = v;
            SnowSettings.GarlandSpeed = v;
            UpdateLabels();
            SnowSettings.Save();
        }

        private void PreviewPaint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            int w = _preview.Width, h = _preview.Height;
            using (var br = new SolidBrush(Color.FromArgb(20, 24, 32))) g.FillRectangle(br, 0, 0, w, h);

            int n = Math.Max(4, (int)((w - 24f) / 30f));
            float step = (w - 24f) / (n - 1);
            var xs = new float[n];
            var ys = new float[n];
            for (int i = 0; i < n; i++)
            {
                xs[i] = 12f + i * step;
                ys[i] = 14f + 7f * (float)Math.Sin(Math.PI * i / (n - 1));
            }
            using (var pen = new Pen(Color.FromArgb(150, 122, 130, 144), 1.2f))
                for (int i = 1; i < n; i++) g.DrawLine(pen, xs[i - 1], ys[i - 1], xs[i], ys[i]);

            float t = (Environment.TickCount % 100000) / 1000f;
            for (int k = 0; k < n; k++)
            {
                float tw;
                switch (_anim.SelectedIndex)
                {
                    case 1: tw = 0.55f + 0.45f * (float)Math.Sin(t * 1.15f - k * 0.22f); break;
                    case 2: tw = (float)Math.Sin(t * 3.6f + k * 1.9f) > 0f ? 1f : 0.12f; break;
                    case 3:
                        {
                            float ph = t * 0.75f - k * 0.14f;
                            ph = ph - (float)Math.Floor(ph);
                            tw = 0.35f + 0.75f * (ph < 0.14f ? 1f : 0f);
                            break;
                        }
                    case 4:
                        {
                            float hh = (float)Math.Sin(k * 12.9898f + (float)Math.Floor(t * 2.5f) * 78.233f) * 43758.5453f;
                            hh = hh - (float)Math.Floor(hh);
                            tw = 0.45f + 0.8f * (hh > 0.8f ? 1f : 0f);
                            break;
                        }
                    default: tw = 0.55f + 0.45f * (float)Math.Sin(t * 2.1f + k * 0.85f); break;
                }

                Color col;
                switch (_mode.SelectedIndex)
                {
                    case 1: col = SnowField.Hsv((k * 0.13f + t * 0.08f) % 1f, 0.82f, 1f); break;
                    case 2: col = SnowField.Hsv((k / (float)(n - 1)) * 0.92f + t * 0.09f, 0.82f, 1f); break;
                    case 3: col = SnowField.Hsv(_field.GarlandHue, _field.GarlandSat, _field.GarlandVal); break;
                    default: col = Classic[k % Classic.Length]; break;
                }

                float rad = (16f * tw + 1.2f) * (0.62f + 0.42f * (_glow.Value / 100f)) * (_size.Value / 100f);
                if (rad < 1.5f) rad = 1.5f;
                DrawBulb(g, xs[k], ys[k] + 5f, rad, col);
            }
        }

        private static void DrawBulb(Graphics g, float cx, float cy, float r, Color c)
        {
            using (var gp = new GraphicsPath())
            {
                gp.AddEllipse(cx - r, cy - r, r * 2f, r * 2f);
                using (var pgb = new PathGradientBrush(gp))
                {
                    pgb.CenterColor = Color.FromArgb(70, c);
                    pgb.SurroundColors = new[] { Color.FromArgb(0, c) };
                    pgb.FocusScales = new PointF(0.04f, 0.04f);
                    g.FillPath(pgb, gp);
                }
            }
            float core = Math.Max(1.4f, r * 0.22f);
            using (var br = new SolidBrush(c)) g.FillEllipse(br, cx - core, cy - core, core * 2f, core * 2f);
            using (var br = new SolidBrush(Color.White))
                g.FillEllipse(br, cx - core * 0.32f, cy - core * 0.32f, core * 0.64f, core * 0.64f);
        }
    }

    internal static class SnowMusic
    {
        [DllImport("winmm.dll", CharSet = CharSet.Unicode)]
        private static extern int mciSendString(string cmd, StringBuilder ret, int len, IntPtr hwnd);

        private const string Alias = "snowmusic";
        private static bool _open;

        public static bool Ready { get { return _open; } }
        public static string LastError = "";

        private static int Cmd(string cmd, StringBuilder ret)
        {
            return mciSendString(cmd, ret, ret == null ? 0 : ret.Capacity, IntPtr.Zero);
        }

        public static bool Open(string path)
        {
            Close();
            int r = Cmd("open \"" + path + "\" type mpegvideo alias " + Alias, null);
            if (r != 0) r = Cmd("open \"" + path + "\" alias " + Alias, null);
            _open = r == 0;
            if (!_open) LastError = "open=" + r;
            return _open;
        }

        public static void Close()
        {
            if (_open) { Cmd("close " + Alias, null); _open = false; }
        }

        public static void Play() { if (_open) Cmd("play " + Alias, null); }
        public static void Pause() { if (_open) Cmd("pause " + Alias, null); }
        public static void Resume() { if (_open) Cmd("resume " + Alias, null); }
        public static void Stop() { if (_open) Cmd("stop " + Alias, null); }
        public static void Seek(int ms) { if (_open) Cmd("seek " + Alias + " to " + Math.Max(0, ms), null); }

        public static void Volume(int pct)
        {
            if (!_open) return;
            int v = Math.Max(0, Math.Min(100, pct)) * 10;
            Cmd("setaudio " + Alias + " volume to " + v, null);
        }

        private static int Query(string what)
        {
            if (!_open) return 0;
            var sb = new StringBuilder(64);
            if (Cmd("status " + Alias + " " + what, sb) != 0) return 0;
            int v;
            return int.TryParse(sb.ToString(), NumberStyles.Integer, CultureInfo.InvariantCulture, out v) ? v : 0;
        }

        public static int Length() { return Query("length"); }
        public static int Position() { return Query("position"); }
        public static bool Playing() { return _open && IsPlaying(); }

        private static bool IsPlaying()
        {
            var sb = new StringBuilder(64);
            if (Cmd("status " + Alias + " mode", sb) != 0) return false;
            return sb.ToString() == "playing";
        }
    }

    internal static class MusicPlayer
    {
        public static readonly List<string> Tracks = new List<string>();
        public static int Volume = 70;
        public static int Current = -1;
        public static bool Paused = true;
        public static string LastError = "";

        private static Timer _timer;
        private static readonly object _sync = new object();

        public static event EventHandler Changed;

        public static void Init()
        {
            lock (_sync)
            {
                if (_timer != null) return;
                _timer = new Timer();
                _timer.Interval = 250;
                _timer.Tick += delegate { Tick(); };
                _timer.Start();
            }
        }

        private static void Tick()
        {
            if (Current < 0) return;
            int len = SnowMusic.Length();
            if (len > 0 && !Paused && SnowMusic.Position() >= len - 350)
            {
                if (Current + 1 < Tracks.Count) Play(Current + 1);
                else { SnowMusic.Stop(); Paused = true; }
            }
            if (Changed != null) Changed(null, EventArgs.Empty);
        }

        public static void Play(int index)
        {
            if (index < 0 || index >= Tracks.Count) return;
            Current = index;
            LastError = "";
            if (SnowMusic.Open(Tracks[index]))
            {
                SnowMusic.Volume(Volume);
                SnowMusic.Play();
                Paused = false;
            }
            else
            {
                LastError = SnowMusic.LastError;
                Paused = true;
            }
            if (Changed != null) Changed(null, EventArgs.Empty);
        }

        public static void Toggle()
        {
            if (Current < 0)
            {
                if (Tracks.Count > 0) Play(0);
                return;
            }
            if (Paused)
            {
                SnowMusic.Resume();
                Paused = false;
            }
            else
            {
                SnowMusic.Pause();
                Paused = true;
            }
            if (Changed != null) Changed(null, EventArgs.Empty);
        }

        public static void Stop()
        {
            SnowMusic.Stop();
            Paused = true;
            if (Changed != null) Changed(null, EventArgs.Empty);
        }

        public static void Next()
        {
            if (Tracks.Count == 0) return;
            Play(Current + 1 < Tracks.Count ? Current + 1 : 0);
        }

        public static void Prev()
        {
            if (Tracks.Count == 0) return;
            Play(Current > 0 ? Current - 1 : Tracks.Count - 1);
        }

        public static void SetVolume(int v)
        {
            Volume = Math.Max(0, Math.Min(100, v));
            SnowMusic.Volume(Volume);
            SnowSettings.MusicVolume = Volume;
            SnowSettings.Save();
        }

        public static void SaveTracks()
        {
            SnowSettings.Tracks.Clear();
            SnowSettings.Tracks.AddRange(Tracks);
            SnowSettings.Save();
        }
    }

    internal sealed class GlassProgress : Control
    {
        public int Maximum = 1;
        public Color Accent = Color.FromArgb(235, 130, 200, 255);
        private int _value;

        public event EventHandler Seek;

        public GlassProgress()
        {
            SetStyle(ControlStyles.SupportsTransparentBackColor | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint, true);
            BackColor = Color.Transparent;
            Height = 18;
            Cursor = Cursors.Hand;
        }

        public int Value
        {
            get { return _value; }
            set
            {
                int v = Math.Max(0, Math.Min(Maximum, value));
                if (v == _value) return;
                _value = v;
                Invalidate();
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            int y = Height / 2;
            float t = Maximum <= 0 ? 0f : _value / (float)Maximum;
            float x = 6f + (Width - 12f) * t;
            using (var pen = new Pen(Color.FromArgb(120, 0, 0, 0), 4f))
                g.DrawLine(pen, 6f, y + 1f, Width - 6f, y + 1f);
            using (var pen = new Pen(Color.FromArgb(150, 235, 242, 252), 2f))
                g.DrawLine(pen, 6f, y, Width - 6f, y);
            using (var pen = new Pen(Color.FromArgb(235, Accent), 3f))
                g.DrawLine(pen, 6f, y, x, y);
            using (var br = new SolidBrush(Accent))
                g.FillEllipse(br, x - 5f, y - 5f, 10f, 10f);
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            float t = Math.Max(0f, Math.Min(1f, (e.X - 6f) / Math.Max(1f, Width - 12f)));
            _value = (int)Math.Round(t * Maximum);
            Invalidate();
            if (Seek != null) Seek(this, EventArgs.Empty);
        }
    }

    internal sealed class GlassTrackList : Control
    {
        public readonly List<string> Items = new List<string>();
        private int _sel = -1;
        private int _offset;
        private const int RowH = 24;

        public event EventHandler SelectedChanged;

        public GlassTrackList()
        {
            SetStyle(ControlStyles.SupportsTransparentBackColor | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint, true);
            BackColor = Color.Transparent;
            ForeColor = Color.FromArgb(238, 244, 254);
            Font = new Font("Segoe UI", 9f);
            Cursor = Cursors.Hand;
        }

        public int SelectedIndex
        {
            get { return _sel; }
            set
            {
                int v = value;
                if (v >= Items.Count) v = Items.Count - 1;
                if (v < -1) v = -1;
                if (v == _sel) return;
                _sel = v;
                EnsureVisible();
                Invalidate();
                if (SelectedChanged != null) SelectedChanged(this, EventArgs.Empty);
            }
        }

        public void SetItems(List<string> items)
        {
            Items.Clear();
            Items.AddRange(items);
            if (_sel >= Items.Count) _sel = -1;
            _offset = 0;
            Invalidate();
        }

        private int VisibleCount { get { return Math.Max(1, Height / RowH); } }

        private void EnsureVisible()
        {
            if (_sel < 0) return;
            if (_sel < _offset) _offset = _sel;
            int max = Math.Max(0, Items.Count - VisibleCount);
            if (_sel >= _offset + VisibleCount) _offset = Math.Min(max, _sel - VisibleCount + 1);
            if (_offset > max) _offset = max;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            int n = VisibleCount;
            for (int i = 0; i < n; i++)
            {
                int idx = _offset + i;
                if (idx >= Items.Count) break;
                int y = i * RowH;
                if (idx == _sel)
                {
                    using (var br = new SolidBrush(Color.FromArgb(70, 120, 200, 255)))
                        g.FillRectangle(br, 2, y + 1, Width - 4, RowH - 2);
                    using (var pen = new Pen(Color.FromArgb(200, 150, 215, 255), 1f))
                        g.DrawRectangle(pen, 2, y + 1, Width - 5, RowH - 3);
                }
                string name = Path.GetFileName(Items[idx]);
                var rect = new Rectangle(8, y, Width - 16, RowH);
                TextFormatFlags f = TextFormatFlags.NoPadding | TextFormatFlags.VerticalCenter |
                                    TextFormatFlags.EndEllipsis | TextFormatFlags.SingleLine;
                TextRenderer.DrawText(g, name, Font, new Rectangle(rect.X + 1, rect.Y + 1, rect.Width, rect.Height),
                    Color.FromArgb(210, 0, 0, 0), f);
                TextRenderer.DrawText(g, name, Font, rect, ForeColor, f);
            }
            if (Items.Count == 0)
            {
                var r = new Rectangle(8, 0, Width - 16, Height);
                TextRenderer.DrawText(g, "Плейлист пуст — нажмите «Добавить»", Font,
                    new Rectangle(r.X + 1, r.Y + 1, r.Width, r.Height), Color.FromArgb(200, 0, 0, 0),
                    TextFormatFlags.NoPadding | TextFormatFlags.VerticalCenter | TextFormatFlags.HorizontalCenter);
                TextRenderer.DrawText(g, "Плейлист пуст — нажмите «Добавить»", Font, r,
                    Color.FromArgb(210, 225, 232, 244),
                    TextFormatFlags.NoPadding | TextFormatFlags.VerticalCenter | TextFormatFlags.HorizontalCenter);
            }
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            int idx = _offset + e.Y / RowH;
            if (idx < 0 || idx >= Items.Count) return;
            SelectedIndex = idx;
        }

        protected override void OnMouseWheel(MouseEventArgs e)
        {
            base.OnMouseWheel(e);
            int max = Math.Max(0, Items.Count - VisibleCount);
            _offset = e.Delta > 0 ? Math.Max(0, _offset - 1) : Math.Min(max, _offset + 1);
            Invalidate();
        }
    }

    internal sealed class YandexForm : Form
    {
        private readonly Microsoft.Web.WebView2.WinForms.WebView2 _wv;
        private bool _started;

        public YandexForm()
        {
            Text = "SnowAnime — Яндекс Музыка";
            ClientSize = new Size(1000, 720);
            StartPosition = FormStartPosition.CenterScreen;
            TopMost = true;
            BackColor = Color.FromArgb(24, 28, 38);

            _wv = new Microsoft.Web.WebView2.WinForms.WebView2();
            _wv.Dock = DockStyle.Fill;
            Controls.Add(_wv);
            Load += delegate { InitWeb(); };
        }

        private async void InitWeb()
        {
            if (_started) return;
            _started = true;
            try
            {
                string dir = Path.Combine(Path.GetDirectoryName(Application.ExecutablePath) ?? "", "webview2-data");
                var env = await Microsoft.Web.WebView2.Core.CoreWebView2Environment.CreateAsync(null, dir, null);
                await _wv.EnsureCoreWebView2Async(env);
                _wv.CoreWebView2.Navigate("https://music.yandex.ru/home");
            }
            catch (Exception ex)
            {
                Program.Log("webview2: " + ex.Message);
                MessageBox.Show(this,
                    "Не удалось открыть встроенный плеер:\n" + ex.Message + "\n\nОткрою Яндекс Музыку в браузере.",
                    "SnowAnime");
                try { Process.Start("https://music.yandex.ru/home"); }
                catch { }
                Close();
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing && _wv != null) _wv.Dispose();
            base.Dispose(disposing);
        }
    }

    internal sealed class MusicForm : Form
    {
        protected override void OnPaintBackground(PaintEventArgs e)
        {
            if (BackgroundImage != null) e.Graphics.DrawImageUnscaled(BackgroundImage, 0, 0);
            else e.Graphics.Clear(BackColor);
        }

        private readonly GlassTrackList _list;
        private readonly GlassProgress _prog;
        private readonly GlassLabel _time;
        private readonly GlassLabel _now;
        private readonly GlassSlider _vol;
        private readonly GlassButton _playBtn;
        private readonly GlassLabel _status;
        private readonly GlassLabel _hint;
        private readonly GlassButton _tabLocal;
        private readonly GlassButton _tabYandex;
        private readonly List<Control> _local = new List<Control>();
        private Microsoft.Web.WebView2.WinForms.WebView2 _wv;
        private bool _webTried;
        private bool _loading = true;

        public MusicForm()
        {
            Text = "SnowAnime — музыка";
            FormBorderStyle = FormBorderStyle.Sizable;
            MaximizeBox = true;
            MinimizeBox = true;
            ShowInTaskbar = true;
            StartPosition = FormStartPosition.CenterScreen;
            TopMost = true;
            ClientSize = new Size(1000, 720);
            MinimumSize = new Size(760, 560);
            BackgroundImage = Skin.MakePanel(1000, 720);
            BackgroundImageLayout = ImageLayout.None;
            BackColor = Color.FromArgb(24, 28, 38);
            ForeColor = Color.FromArgb(232, 240, 250);
            Font = new Font("Segoe UI", 9f);

            var title = new GlassLabel();
            title.Text = "Музыка";
            title.Font = new Font("Segoe UI", 12f, FontStyle.Bold);
            title.SetBounds(16, 10, 160, 26);
            Controls.Add(title);

            _tabLocal = new GlassButton();
            _tabLocal.Text = "Мои файлы";
            _tabLocal.SetBounds(216, 8, 126, 28);
            _tabLocal.Click += delegate { SetMode(false); };
            Controls.Add(_tabLocal);

            _tabYandex = new GlassButton();
            _tabYandex.Text = "Яндекс Музыка";
            _tabYandex.SetBounds(348, 8, 146, 28);
            _tabYandex.Click += delegate { SetMode(true); };
            Controls.Add(_tabYandex);

            var miniBtn = new GlassButton();
            miniBtn.Text = "Мини-плеер";
            miniBtn.SetBounds(504, 8, 120, 28);
            miniBtn.Click += delegate { MiniPlayer.ShowMini(); };
            Controls.Add(miniBtn);

            var trayBtn = new GlassButton();
            trayBtn.Text = "В трей";
            trayBtn.SetBounds(632, 8, 96, 28);
            trayBtn.Click += delegate { Hide(); };
            Controls.Add(trayBtn);

            _list = new GlassTrackList();
            AddLocal(_list, 16, 52, 600, 470);
            _list.SelectedChanged += delegate { if (!_loading) PlaySelected(); };

            _now = MkLabel("", 632, 52, 352);
            AddLocal(_now, 632, 52, 352, 18);

            _prog = new GlassProgress();
            AddLocal(_prog, 632, 74, 352, 18);
            _prog.Seek += delegate
            {
                if (MusicPlayer.Current >= 0) SnowMusic.Seek(_prog.Value);
            };

            _time = MkLabel("0:00 / 0:00", 632, 96, 150);
            AddLocal(_time, 632, 96, 150, 18);

            _status = MkLabel("", 800, 96, 184);
            _status.TextAlign = ContentAlignment.TopRight;
            AddLocal(_status, 800, 96, 184, 18);

            var addBtn = new GlassButton();
            addBtn.Text = "Добавить";
            addBtn.Click += delegate { AddFiles(); };
            AddLocal(addBtn, 632, 130, 120, 30);

            var delBtn = new GlassButton();
            delBtn.Text = "Убрать";
            delBtn.Click += delegate { RemoveSelected(); };
            AddLocal(delBtn, 758, 130, 110, 30);

            var prevBtn = new GlassButton();
            prevBtn.Text = "◀◀";
            prevBtn.Click += delegate { MusicPlayer.Prev(); };
            AddLocal(prevBtn, 632, 168, 64, 30);

            _playBtn = new GlassButton();
            _playBtn.Text = "▶";
            _playBtn.Click += delegate { MusicPlayer.Toggle(); };
            AddLocal(_playBtn, 700, 168, 64, 30);

            var nextBtn = new GlassButton();
            nextBtn.Text = "▶▶";
            nextBtn.Click += delegate { MusicPlayer.Next(); };
            AddLocal(nextBtn, 768, 168, 64, 30);

            var stopBtn = new GlassButton();
            stopBtn.Text = "■";
            stopBtn.Click += delegate { MusicPlayer.Stop(); };
            AddLocal(stopBtn, 836, 168, 40, 30);

            var volLabel = MkLabel("Громкость", 632, 212, 352);
            AddLocal(volLabel, 632, 212, 352, 18);

            _vol = new GlassSlider();
            _vol.Minimum = 0;
            _vol.Maximum = 100;
            _vol.ValueChanged += delegate
            {
                if (_loading) return;
                MusicPlayer.SetVolume(_vol.Value);
            };
            AddLocal(_vol, 628, 232, 356, 26);

            _hint = MkLabel("Добавьте свои mp3, wav, wma или m4a — плейлист сохранится.", 16, 530, 600);
            AddLocal(_hint, 16, 530, 600, 34);

            var ok = new GlassButton();
            ok.Text = "Готово";
            ok.SetBounds(884, 676, 104, 30);
            ok.Click += delegate { Close(); };
            Controls.Add(ok);

            _vol.Value = Math.Max(0, Math.Min(100, MusicPlayer.Volume));
            _list.SetItems(MusicPlayer.Tracks);
            _list.SelectedIndex = MusicPlayer.Current;
            _loading = false;

            MusicPlayer.Changed += OnPlayerChanged;
            OnPlayerChanged(null, EventArgs.Empty);
        }

        private void AddLocal(Control c, int x, int y, int w, int h)
        {
            c.SetBounds(x, y, w, h);
            Controls.Add(c);
            _local.Add(c);
        }

        private static GlassLabel MkLabel(string text, int x, int y, int w)
        {
            var l = new GlassLabel();
            l.Text = text;
            l.AutoSize = false;
            l.SetBounds(x, y, w, 18);
            return l;
        }

        private void EnsureWeb()
        {
            if (_wv != null) return;
            try
            {
                _wv = new Microsoft.Web.WebView2.WinForms.WebView2();
                _wv.SetBounds(12, 48, ClientSize.Width - 24, ClientSize.Height - 60);
                _wv.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
                _wv.Visible = false;
                Controls.Add(_wv);
                InitWeb();
            }
            catch (Exception ex)
            {
                Program.Log("webview2: " + ex.Message);
                _wv = null;
                MessageBox.Show(this, "Не удалось создать встроенный браузер:\n" + ex.Message, "SnowAnime");
            }
        }

        private async void InitWeb()
        {
            if (_wv == null || _webTried) return;
            _webTried = true;
            try
            {
                string dir = Path.Combine(Path.GetDirectoryName(Application.ExecutablePath) ?? "", "webview2-data");
                var envOpts = new Microsoft.Web.WebView2.Core.CoreWebView2EnvironmentOptions(
                    "--autoplay-policy=no-user-gesture-required");
                var env = await Microsoft.Web.WebView2.Core.CoreWebView2Environment.CreateAsync(null, dir, envOpts);
                await _wv.EnsureCoreWebView2Async(env);
                _wv.CoreWebView2.Navigate("https://music.yandex.ru/home");
                YandexBridge.Active = true;
                YandexBridge.Notify();
                StartYandexPolling();
            }
            catch (Exception ex)
            {
                Program.Log("webview2: " + ex.Message);
                MessageBox.Show(this, "Не удалось открыть встроенный плеер:\n" + ex.Message, "SnowAnime");
            }
        }

        private void SetMode(bool yandex)
        {
            if (yandex) EnsureWeb();
            for (int i = 0; i < _local.Count; i++) _local[i].Visible = !yandex;
            if (_wv != null)
            {
                _wv.Visible = yandex;
                if (yandex) _wv.BringToFront();
            }
        }

        public void OpenYandex()
        {
            EnsureWeb();
            SetMode(true);
        }

        private Timer _yaTimer;
        private bool _yaLogged;
        private bool _yaErrLogged;
        private int _lastPos = -1;
        private DateTime _lastChange = DateTime.MinValue;

        private void StartYandexPolling()
        {
            if (_yaTimer != null) return;
            YandexBridge.Exec = delegate(string js)
            {
                if (_wv == null || _wv.CoreWebView2 == null) return Task.FromResult("");
                return _wv.CoreWebView2.ExecuteScriptAsync(js);
            };
            YandexBridge.Cdp = delegate(string method, string prm)
            {
                if (_wv == null || _wv.CoreWebView2 == null) return Task.FromResult("");
                return _wv.CoreWebView2.CallDevToolsProtocolMethodAsync(method, prm);
            };
            _yaTimer = new Timer();
            _yaTimer.Interval = 1500;
            _yaTimer.Tick += async delegate { await PollYandex(); };
            _yaTimer.Start();
            var first = PollYandex();
        }

        private async Task PollYandex()
        {
            if (_wv == null || _wv.CoreWebView2 == null) return;
            try
            {
                string r = await _wv.CoreWebView2.ExecuteScriptAsync(
                    "(function(){var e=document.querySelector('[class*=\"PlayerBar\"]');" +
                    "var im=e?e.querySelector('img'):null;" +
                    "var u=im?(im.currentSrc||im.getAttribute('src')||''):'';" +
                    "var l=(e?e.querySelector('[aria-label=\"Убрать из любимых\"]'):null)||" +
                    "document.querySelector('[aria-label=\"Убрать из любимых\"]');" +
                    "if(!l)l=document.querySelector('[aria-label=\"Нравится\"][aria-pressed=\"true\"]');" +
                    "return {txt:e?(e.innerText||'').substring(0,300):'', n:e?1:0, img:u, lk:l?1:0};})()");
                string txt = JsonStr(r, "txt");
                YandexBridge.Title = ParseYandexTitle(txt);
                YandexBridge.Cover = JsonStr(r, "img");
                YandexBridge.Liked = JsonInt(r, "lk") > 0;
                int pos, len;
                ParseYandexTimes(txt, out pos, out len);
                YandexBridge.Pos = pos;
                YandexBridge.Len = len;
                if (pos != _lastPos)
                {
                    _lastPos = pos;
                    _lastChange = DateTime.Now;
                }
                bool pl = (DateTime.Now - _lastChange).TotalSeconds < 4;
                YandexBridge.Playing = pl;
                if (!_yaLogged) { _yaLogged = true; Program.Log("ya: " + r); }
                YandexBridge.Notify();
            }
            catch (Exception ex)
            {
                if (!_yaErrLogged) { _yaErrLogged = true; Program.Log("ya poll: " + ex.Message); }
            }
        }

        private static string ParseYandexTitle(string txt)
        {
            if (string.IsNullOrEmpty(txt)) return "";
            var lines = txt.Replace("\r", "").Split('\n');
            var uniq = new List<string>();
            for (int i = 0; i < lines.Length; i++)
            {
                string s = lines[i].Trim();
                if (s.Length == 0) continue;
                if (Regex.IsMatch(s, "^\\d+:\\d+")) continue;
                if (!uniq.Contains(s)) uniq.Add(s);
            }
            if (uniq.Count >= 2) return uniq[0] + " " + uniq[1];
            if (uniq.Count == 1) return uniq[0];
            return "";
        }

        private static void ParseYandexTimes(string txt, out int pos, out int len)
        {
            pos = 0;
            len = 0;
            var m = Regex.Match(txt ?? "", "(\\d+):(\\d+)\\s*/\\s*(\\d+):(\\d+)");
            if (!m.Success) return;
            int p1, p2, l1, l2;
            if (!int.TryParse(m.Groups[1].Value, out p1)) return;
            if (!int.TryParse(m.Groups[2].Value, out p2)) return;
            if (!int.TryParse(m.Groups[3].Value, out l1)) return;
            if (!int.TryParse(m.Groups[4].Value, out l2)) return;
            pos = p1 * 60 + p2;
            len = l1 * 60 + l2;
        }

        private static int JsonInt(string json, string key)
        {
            var m = Regex.Match(json ?? "", "\"" + key + "\"\\s*:\\s*(-?\\d+)");
            int v;
            if (!m.Success || !int.TryParse(m.Groups[1].Value, out v)) return 0;
            return v;
        }

        private static string JsonStr(string json, string key)
        {
            var m = Regex.Match(json ?? "", "\"" + key + "\"\\s*:\\s*\"((?:\\\\.|[^\"\\\\])*)\"");
            if (!m.Success) return "";
            try { return Regex.Unescape(m.Groups[1].Value).Replace("\\/", "/"); }
            catch { return m.Groups[1].Value.Replace("\\/", "/"); }
        }

        private static string CleanYandexTitle(string t)
        {
            if (string.IsNullOrEmpty(t)) return "";
            int i = t.IndexOf(" — Яндекс", StringComparison.Ordinal);
            if (i > 0) t = t.Substring(0, i);
            i = t.IndexOf(" - Яндекс", StringComparison.Ordinal);
            if (i > 0) t = t.Substring(0, i);
            return t.Trim();
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            MusicPlayer.Changed -= OnPlayerChanged;
            if (_yaTimer != null) { _yaTimer.Stop(); _yaTimer.Dispose(); _yaTimer = null; }
            YandexBridge.Active = false;
            YandexBridge.Exec = null;
            YandexBridge.Cdp = null;
            YandexBridge.Title = "";
            YandexBridge.Cover = "";
            YandexBridge.Playing = false;
            YandexBridge.Notify();
            if (_wv != null) { _wv.Dispose(); _wv = null; }
            base.OnFormClosed(e);
        }

        private void OnPlayerChanged(object sender, EventArgs e)
        {
            if (IsDisposed) return;
            _list.SelectedIndex = MusicPlayer.Current;
            _playBtn.Text = MusicPlayer.Paused ? "▶" : "❚❚";
            _now.Text = MusicPlayer.Current >= 0 && MusicPlayer.Current < MusicPlayer.Tracks.Count
                ? Path.GetFileName(MusicPlayer.Tracks[MusicPlayer.Current])
                : "";
            int len = SnowMusic.Length();
            _prog.Maximum = Math.Max(1, len);
            _prog.Value = SnowMusic.Position();
            _time.Text = Fmt(_prog.Value) + " / " + Fmt(len);
            _status.Text = MusicPlayer.LastError.Length > 0 ? MusicPlayer.LastError : "";
            _vol.Value = Math.Max(0, Math.Min(100, MusicPlayer.Volume));
        }

        private static string Fmt(int ms)
        {
            int s = ms / 1000;
            return (s / 60) + ":" + (s % 60).ToString("00");
        }

        private void PlaySelected()
        {
            int i = _list.SelectedIndex;
            if (i < 0) return;
            MusicPlayer.Play(i);
        }

        private void AddFiles()
        {
            using (var dlg = new OpenFileDialog())
            {
                dlg.Title = "Добавить музыку";
                dlg.Filter = "Аудио (*.mp3;*.wav;*.wma;*.m4a)|*.mp3;*.wav;*.wma;*.m4a|Все файлы (*.*)|*.*";
                dlg.Multiselect = true;
                if (dlg.ShowDialog(this) != DialogResult.OK) return;
                for (int i = 0; i < dlg.FileNames.Length; i++)
                {
                    string f = dlg.FileNames[i];
                    if (!MusicPlayer.Tracks.Contains(f)) MusicPlayer.Tracks.Add(f);
                }
                _list.SetItems(MusicPlayer.Tracks);
                MusicPlayer.SaveTracks();
                if (MusicPlayer.Current < 0 && MusicPlayer.Tracks.Count > 0) MusicPlayer.Play(0);
            }
        }

        private void RemoveSelected()
        {
            int i = _list.SelectedIndex;
            if (i < 0 || i >= MusicPlayer.Tracks.Count) return;
            bool wasCurrent = i == MusicPlayer.Current;
            MusicPlayer.Tracks.RemoveAt(i);
            if (wasCurrent)
            {
                SnowMusic.Close();
                MusicPlayer.Current = -1;
                MusicPlayer.Paused = true;
            }
            else if (MusicPlayer.Current > i) MusicPlayer.Current--;
            _list.SetItems(MusicPlayer.Tracks);
            _list.SelectedIndex = MusicPlayer.Current;
            MusicPlayer.SaveTracks();
            OnPlayerChanged(null, EventArgs.Empty);
        }
    }

    internal static class YandexBridge
    {
        public static bool Active;
        public static string Title = "";
        public static string Cover = "";
        public static bool Playing;
        public static bool Liked;
        public static int Pos;
        public static int Len;
        public static Func<string, Task<string>> Exec;
        public static Func<string, string, Task<string>> Cdp;

        public static event EventHandler Changed;

        public static void Notify()
        {
            if (Changed != null) Changed(null, EventArgs.Empty);
        }

        public static void Next()
        {
            Tap(new string[] { "Следующая песня" });
        }

        public static void Prev()
        {
            Tap(new string[] { "Предыдущая песня" });
        }

        public static void Toggle()
        {
            Tap(new string[] { "Пауза", "Воспроизведение" });
        }

        public static void Like()
        {
            Tap(new string[] { "Убрать из любимых", "Нравится" });
        }

        public static void Seek(double pct)
        {
            if (pct < 0.0) pct = 0.0;
            if (pct > 1.0) pct = 1.0;
            string js = "(function(){var bar=document.querySelector('[class*=\"PlayerBar\"]');if(!bar)return '';" +
                        "var el=bar.querySelector('[aria-label=\"Управление таймкодом\"]');if(!el)return '';" +
                        "var r=el.getBoundingClientRect();if(r.width<10)return '';" +
                        "var x=Math.round(r.left+r.width*" + pct.ToString("0.###", CultureInfo.InvariantCulture) + ");" +
                        "var y=Math.round(r.top+r.height/2);return x+','+y;})()";
            ClickAtJs(js);
        }

        private static void Tap(string[] labels)
        {
            if (Exec == null) return;
            var sb = new StringBuilder("[");
            for (int i = 0; i < labels.Length; i++)
            {
                if (i > 0) sb.Append(',');
                sb.Append('"').Append(labels[i]).Append('"');
            }
            sb.Append(']');

            string js = "(function(labels){var bar=document.querySelector('[class*=\"PlayerBar\"]');" +
                        "var roots=[bar,document];" +
                        "for(var r=0;r<roots.length;r++){var root=roots[r];if(!root)continue;" +
                        "for(var i=0;i<labels.length;i++){" +
                        "var els=root.querySelectorAll('[aria-label=\"'+labels[i]+'\"]');" +
                        "for(var j=0;j<els.length;j++){var e=els[j];var b=e;" +
                        "if(e.tagName!=='BUTTON'&&e.getAttribute('role')!=='button')" +
                        "{var q=e.querySelector('button,[role=\"button\"]');if(q)b=q;}" +
                        "var rc=b.getBoundingClientRect();" +
                        "if(rc.width>0&&rc.height>0&&rc.bottom>0&&rc.right>0&&" +
                        "rc.top<innerHeight&&rc.left<innerWidth){" +
                        "return Math.round(rc.left+rc.width/2)+','+Math.round(rc.top+rc.height/2);}}}}" +
                        "return '';})(" + sb + ")";
            ClickAtJs(js);
        }

        private static async void ClickAtJs(string js)
        {
            if (Exec == null || Cdp == null) return;
            try
            {
                string rr = await Exec(js);
                string s = (rr ?? "").Trim().Trim('"');
                if (s.Length == 0) return;
                int comma = s.IndexOf(',');
                if (comma <= 0) return;
                int x, y;
                if (!int.TryParse(s.Substring(0, comma), out x)) return;
                if (!int.TryParse(s.Substring(comma + 1), out y)) return;
                if (x < 0 || y < 0) return;

                string press = "{\"type\":\"mousePressed\",\"x\":" + x + ",\"y\":" + y +
                               ",\"button\":\"left\",\"clickCount\":1}";
                string release = "{\"type\":\"mouseReleased\",\"x\":" + x + ",\"y\":" + y +
                                 ",\"button\":\"left\",\"clickCount\":1}";
                await Cdp("Input.dispatchMouseEvent", press);
                await Cdp("Input.dispatchMouseEvent", release);
            }
            catch { }
        }
    }
    internal sealed class MiniButton : Control
    {
        public enum Kind { Play, Pause, Prev, Next, Heart, Close, Source }

        private Kind _style = Kind.Play;
        private bool _active;
        private Color _accent = Color.FromArgb(120, 190, 255);
        private bool _over;

        public Kind Style
        {
            get { return _style; }
            set { if (_style != value) { _style = value; Invalidate(); } }
        }

        public bool Active
        {
            get { return _active; }
            set { if (_active != value) { _active = value; Invalidate(); } }
        }

        public Color Accent
        {
            get { return _accent; }
            set { _accent = value; Invalidate(); }
        }

        public MiniButton()
        {
            SetStyle(ControlStyles.SupportsTransparentBackColor | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint |
                     ControlStyles.StandardClick, true);
            BackColor = Color.Transparent;
            Cursor = Cursors.Hand;
            Font = new Font("Segoe UI", 9f, FontStyle.Bold);
        }

        protected override void OnMouseEnter(EventArgs e) { _over = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { _over = false; Invalidate(); base.OnMouseLeave(e); }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            float cx = Width / 2f, cy = Height / 2f;
            float rad = Math.Min(Width, Height) / 2f - 1.5f;
            bool primary = Style == Kind.Play || Style == Kind.Pause;

            if (Style == Kind.Source)
            {
                Color fill = Active ? Color.FromArgb(245, 232, 140, 36) : Color.FromArgb(230, 108, 116, 130);
                using (var br = new SolidBrush(fill))
                    g.FillEllipse(br, cx - rad, cy - rad, rad * 2f, rad * 2f);
                using (var pen = new Pen(Color.FromArgb(150, 255, 255, 255), 1f))
                    g.DrawEllipse(pen, cx - rad + 0.5f, cy - rad + 0.5f, rad * 2f - 1f, rad * 2f - 1f);
                TextRenderer.DrawText(g, Active ? "Я" : "С", Font, ClientRectangle,
                    Color.FromArgb(255, 255, 255, 255),
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
                return;
            }

            if (primary)
            {
                RectangleF r = new RectangleF(cx - rad, cy - rad, rad * 2f, rad * 2f);
                using (var br = new LinearGradientBrush(r, Color.FromArgb(245, Accent),
                    Color.FromArgb(205, Accent.R / 2, Accent.G / 2, Accent.B / 2), 90f))
                    g.FillEllipse(br, r);
                if (_over)
                    using (var pen = new Pen(Color.FromArgb(160, 255, 255, 255), 1.2f))
                        g.DrawEllipse(pen, r);
            }
            else
            {
                using (var br = new SolidBrush(Color.FromArgb(_over ? 80 : 38, 255, 255, 255)))
                    g.FillEllipse(br, cx - rad, cy - rad, rad * 2f, rad * 2f);
            }

            Color icon = primary ? Color.FromArgb(255, 16, 20, 28) : Color.FromArgb(240, 242, 248, 255);

            switch (Style)
            {
                case Kind.Play:
                    using (var br = new SolidBrush(icon))
                    {
                        PointF[] pts =
                        {
                            new PointF(cx - rad * 0.28f, cy - rad * 0.50f),
                            new PointF(cx - rad * 0.28f, cy + rad * 0.50f),
                            new PointF(cx + rad * 0.52f, cy)
                        };
                        g.FillPolygon(br, pts);
                    }
                    break;

                case Kind.Pause:
                    using (var br = new SolidBrush(icon))
                    {
                        float w = rad * 0.24f, h = rad * 0.94f;
                        g.FillRectangle(br, cx - rad * 0.38f - w / 2f, cy - h / 2f, w, h);
                        g.FillRectangle(br, cx + rad * 0.38f - w / 2f, cy - h / 2f, w, h);
                    }
                    break;

                case Kind.Prev:
                case Kind.Next:
                    {
                        float sign = Style == Kind.Prev ? -1f : 1f;
                        using (var br = new SolidBrush(icon))
                        {
                            PointF[] pts =
                            {
                                new PointF(cx + sign * rad * 0.34f, cy - rad * 0.52f),
                                new PointF(cx + sign * rad * 0.34f, cy + rad * 0.52f),
                                new PointF(cx - sign * rad * 0.40f, cy)
                            };
                            g.FillPolygon(br, pts);
                            float bw = rad * 0.20f;
                            g.FillRectangle(br, cx + sign * rad * 0.58f - bw / 2f, cy - rad * 0.52f, bw, rad * 1.04f);
                        }
                        break;
                    }

                case Kind.Heart:
                    {
                        using (var path = new GraphicsPath())
                        {
                            float s = rad * 0.95f;
                            path.AddBezier(cx, cy + s * 0.52f, cx - s * 1.05f, cy - s * 0.10f,
                                cx - s * 0.55f, cy - s * 0.62f, cx, cy - s * 0.18f);
                            path.AddBezier(cx, cy - s * 0.18f, cx + s * 0.55f, cy - s * 0.62f,
                                cx + s * 1.05f, cy - s * 0.10f, cx, cy + s * 0.52f);
                            path.CloseFigure();
                            if (Active)
                            {
                                using (var br = new SolidBrush(Color.FromArgb(255, 236, 44, 68)))
                                    g.FillPath(br, path);
                                using (var pen = new Pen(Color.FromArgb(190, 255, 120, 130), 1.2f))
                                    g.DrawPath(pen, path);
                            }
                            else
                            {
                                using (var pen = new Pen(Color.FromArgb(225, 220, 228, 240), 1.8f))
                                {
                                    pen.LineJoin = LineJoin.Round;
                                    g.DrawPath(pen, path);
                                }
                            }
                        }
                        break;
                    }

                case Kind.Close:
                    using (var pen = new Pen(icon, 2f))
                    {
                        pen.StartCap = LineCap.Round;
                        pen.EndCap = LineCap.Round;
                        g.DrawLine(pen, cx - rad * 0.40f, cy - rad * 0.40f, cx + rad * 0.40f, cy + rad * 0.40f);
                        g.DrawLine(pen, cx + rad * 0.40f, cy - rad * 0.40f, cx - rad * 0.40f, cy + rad * 0.40f);
                    }
                    break;
            }

            if (_over && !primary)
                using (var pen = new Pen(Color.FromArgb(110, Accent), 1f))
                    g.DrawEllipse(pen, cx - rad, cy - rad, rad * 2f, rad * 2f);
        }
    }

    internal sealed class MiniPlayerForm : Form
    {
        private readonly MiniButton _playBtn;
        private readonly MiniButton _like;
        private readonly MiniButton _srcBtn;
        private readonly GlassProgress _prog;
        private readonly Timer _tick;
        private bool _drag;
        private Point _dragPt;
        private bool _srcYandex = true;
        private bool _manual;
        private bool _yaWasActive;
        private Image _cover;
        private string _coverUrl = "";
        private readonly Dictionary<string, Image> _covers = new Dictionary<string, Image>();

        private static readonly Color DefTheme = Color.FromArgb(36, 46, 64);
        private static readonly Color DefAccent = Color.FromArgb(130, 190, 255);
        private Color _theme = DefTheme;
        private Color _accent = DefAccent;

        private static readonly Font NoteFont = new Font("Segoe UI", 16f);

        private bool YaOn { get { return _srcYandex && YandexBridge.Active; } }

        public MiniPlayerForm()
        {
            FormBorderStyle = FormBorderStyle.None;
            StartPosition = FormStartPosition.Manual;
            TopMost = true;
            ShowInTaskbar = false;
            ClientSize = new Size(440, 72);
            BackColor = Color.FromArgb(16, 18, 26);
            Opacity = 0.96;
            DoubleBuffered = true;
            Font = new Font("Segoe UI", 9f);

            _srcBtn = new MiniButton();
            _srcBtn.Style = MiniButton.Kind.Source;
            _srcBtn.SetBounds(216, 23, 26, 26);
            _srcBtn.Click += delegate
            {
                _srcYandex = !_srcYandex;
                _manual = true;
                if (_srcYandex && !YandexBridge.Active && MiniPlayer.OpenMusic != null)
                    MiniPlayer.OpenMusic();
                OnPlayerChanged(null, EventArgs.Empty);
            };
            Controls.Add(_srcBtn);

            var prev = new MiniButton();
            prev.Style = MiniButton.Kind.Prev;
            prev.SetBounds(248, 22, 28, 28);
            prev.Click += delegate
            {
                if (YaOn) YandexBridge.Prev();
                else if (!_srcYandex) MusicPlayer.Prev();
            };
            Controls.Add(prev);

            _playBtn = new MiniButton();
            _playBtn.Style = MiniButton.Kind.Play;
            _playBtn.SetBounds(280, 19, 34, 34);
            _playBtn.Click += delegate
            {
                if (YaOn) YandexBridge.Toggle();
                else if (!_srcYandex) MusicPlayer.Toggle();
            };
            Controls.Add(_playBtn);

            var next = new MiniButton();
            next.Style = MiniButton.Kind.Next;
            next.SetBounds(318, 22, 28, 28);
            next.Click += delegate
            {
                if (YaOn) YandexBridge.Next();
                else if (!_srcYandex) MusicPlayer.Next();
            };
            Controls.Add(next);

            _like = new MiniButton();
            _like.Style = MiniButton.Kind.Heart;
            _like.SetBounds(350, 22, 28, 28);
            _like.Visible = false;
            _like.Click += delegate
            {
                _like.Active = !_like.Active;
                YandexBridge.Like();
            };
            Controls.Add(_like);

            var close = new MiniButton();
            close.Style = MiniButton.Kind.Close;
            close.SetBounds(408, 8, 22, 22);
            close.Click += delegate { Hide(); };
            Controls.Add(close);

            _prog = new GlassProgress();
            _prog.SetBounds(64, 54, 350, 18);
            _prog.Seek += delegate
            {
                if (YaOn)
                    YandexBridge.Seek(_prog.Maximum <= 0 ? 0.0 : _prog.Value / (double)_prog.Maximum);
                else if (MusicPlayer.Current >= 0)
                    SnowMusic.Seek(_prog.Value);
            };
            Controls.Add(_prog);

            _tick = new Timer();
            _tick.Interval = 1000;
            _tick.Tick += delegate
            {
                if (YaOn && YandexBridge.Playing && _prog.Value < _prog.Maximum)
                    _prog.Value = Math.Min(_prog.Maximum, _prog.Value + 1);
            };
            _tick.Start();

            Rectangle vs = Screen.PrimaryScreen.WorkingArea;
            Left = vs.Right - Width - 24;
            Top = vs.Bottom - Height - 24;

            MusicPlayer.Changed += OnPlayerChanged;
            YandexBridge.Changed += OnPlayerChanged;
            OnPlayerChanged(null, EventArgs.Empty);
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            MusicPlayer.Changed -= OnPlayerChanged;
            YandexBridge.Changed -= OnPlayerChanged;
            if (_tick != null) { _tick.Stop(); _tick.Dispose(); }
            foreach (var kv in _covers) kv.Value.Dispose();
            _covers.Clear();
            _cover = null;
            base.OnFormClosed(e);
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            using (var gp = RoundRect(new Rectangle(0, 0, Width, Height), 12f))
                Region = new Region(gp);
        }

        private static GraphicsPath RoundRect(Rectangle r, float rad)
        {
            var gp = new GraphicsPath();
            float d = rad * 2f;
            gp.AddArc(r.X, r.Y, d, d, 180f, 90f);
            gp.AddArc(r.Right - d, r.Y, d, d, 270f, 90f);
            gp.AddArc(r.Right - d, r.Bottom - d, d, d, 0f, 90f);
            gp.AddArc(r.X, r.Bottom - d, d, d, 90f, 90f);
            gp.CloseFigure();
            return gp;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            using (var br = new LinearGradientBrush(new Rectangle(0, 0, Width, Height),
                _theme, Color.FromArgb(12, 14, 20), 25f))
                g.FillRectangle(br, 0, 0, Width, Height);

            using (var glow = new GraphicsPath())
            {
                glow.AddEllipse(0f, 4f, 82f, 66f);
                using (var pg = new PathGradientBrush(glow))
                {
                    pg.CenterColor = Color.FromArgb(95, _accent);
                    pg.SurroundColors = new Color[] { Color.FromArgb(0, _accent) };
                    g.FillPath(pg, glow);
                }
            }

            using (var pen = new Pen(Color.FromArgb(120, _accent), 1f))
                g.DrawRectangle(pen, 0.5f, 0.5f, Width - 1.5f, Height - 1.5f);

            string text;
            if (YaOn)
            {
                text = string.IsNullOrEmpty(YandexBridge.Title) ? "Яндекс Музыка" : YandexBridge.Title;
            }
            else if (_srcYandex)
            {
                text = "Яндекс закрыт";
            }
            else
            {
                text = MusicPlayer.Current >= 0 && MusicPlayer.Current < MusicPlayer.Tracks.Count
                    ? Path.GetFileNameWithoutExtension(MusicPlayer.Tracks[MusicPlayer.Current])
                    : "Нет трека";
            }

            var cr = new Rectangle(10, 13, 46, 46);
            using (var path = RoundRect(cr, 10f))
            {
                if (_cover != null)
                {
                    GraphicsState st = g.Save();
                    g.SetClip(path);
                    g.DrawImage(_cover, cr);
                    g.Restore(st);
                }
                else
                {
                    using (var br2 = new SolidBrush(Color.FromArgb(70, 88, 118)))
                        g.FillPath(br2, path);
                    TextRenderer.DrawText(g, "♪", NoteFont, cr, Color.FromArgb(225, 236, 250),
                        TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
                }
            }

            var rect = new Rectangle(64, 8, 146, 26);
            TextFormatFlags f = TextFormatFlags.NoPadding | TextFormatFlags.VerticalCenter |
                                TextFormatFlags.EndEllipsis | TextFormatFlags.SingleLine;
            TextRenderer.DrawText(g, text, Font, new Rectangle(rect.X + 1, rect.Y + 1, rect.Width, rect.Height),
                Color.FromArgb(190, 0, 0, 0), f);
            TextRenderer.DrawText(g, text, Font, rect, Color.FromArgb(240, 246, 255), f);
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            if (e.Button != MouseButtons.Left) return;
            _drag = true;
            _dragPt = e.Location;
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            if (!_drag) return;
            Left += e.X - _dragPt.X;
            Top += e.Y - _dragPt.Y;
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            base.OnMouseUp(e);
            _drag = false;
        }

        private void LoadCover(string url)
        {
            if (url == null) url = "";
            if (url.StartsWith("//")) url = "https:" + url;
            if (url == _coverUrl) return;
            _coverUrl = url;
            if (url.Length == 0)
            {
                _cover = null;
                _theme = DefTheme;
                _accent = DefAccent;
                ApplyAccent();
                return;
            }
            Image cached;
            if (_covers.TryGetValue(url, out cached))
            {
                _cover = cached;
                ThemeFrom(cached);
                return;
            }
            _cover = null;
            try
            {
                var wc = new System.Net.WebClient();
                wc.Headers["User-Agent"] = "Mozilla/5.0 (Windows NT 10.0; Win64; x64)";
                wc.DownloadDataCompleted += delegate(object s, System.Net.DownloadDataCompletedEventArgs ev)
                {
                    if (ev.Cancelled || ev.Error != null || ev.Result == null) return;
                    try
                    {
                        using (var ms = new MemoryStream(ev.Result))
                        using (var img = Image.FromStream(ms))
                        {
                            Image thumb = MakeThumb(img, 46);
                            BeginInvoke(new Action(delegate
                            {
                                if (IsDisposed || !IsHandleCreated) { thumb.Dispose(); return; }
                                _covers[url] = thumb;
                                if (url == _coverUrl)
                                {
                                    _cover = thumb;
                                    ThemeFrom(thumb);
                                    Invalidate();
                                }
                            }));
                        }
                    }
                    catch { }
                };
                wc.DownloadDataAsync(new Uri(url));
            }
            catch { }
        }

        private void ThemeFrom(Image img)
        {
            Color theme, accent;
            Analyze(img, out theme, out accent);
            _theme = theme;
            _accent = accent;
            ApplyAccent();
        }

        private void ApplyAccent()
        {
            _prog.Accent = _accent;
            _playBtn.Accent = _accent;
        }

        private static void Analyze(Image img, out Color theme, out Color accent)
        {
            theme = DefTheme;
            accent = DefAccent;
            try
            {
                using (var bmp = new Bitmap(img, 24, 24))
                {
                    long sr = 0, sg = 0, sb = 0;
                    int n = 0;
                    for (int y = 0; y < 24; y++)
                    {
                        for (int x = 0; x < 24; x++)
                        {
                            Color c = bmp.GetPixel(x, y);
                            if (c.A < 200) continue;
                            int mx = Math.Max(c.R, Math.Max(c.G, c.B));
                            if (mx < 40) continue;
                            sr += c.R; sg += c.G; sb += c.B; n++;
                        }
                    }
                    if (n == 0) return;
                    int ar = (int)(sr / n), ag = (int)(sg / n), ab = (int)(sb / n);
                    theme = Color.FromArgb(240,
                        Math.Min(255, (int)(ar * 0.38f) + 12),
                        Math.Min(255, (int)(ag * 0.38f) + 12),
                        Math.Min(255, (int)(ab * 0.38f) + 18));
                    int mx2 = Math.Max(ar, Math.Max(ag, ab));
                    if (mx2 < 1) mx2 = 1;
                    int rr = Math.Min(255, ar * 255 / mx2);
                    int gg = Math.Min(255, ag * 255 / mx2);
                    int bb = Math.Min(255, ab * 255 / mx2);
                    if (rr + gg + bb < 240)
                    {
                        rr += 50; gg += 50; bb += 50;
                        if (rr > 255) rr = 255;
                        if (gg > 255) gg = 255;
                        if (bb > 255) bb = 255;
                    }
                    accent = Color.FromArgb(255, rr, gg, bb);
                }
            }
            catch { }
        }

        private static Image MakeThumb(Image src, int size)
        {
            var bmp = new Bitmap(size, size);
            using (var g = Graphics.FromImage(bmp))
            {
                g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                g.PixelOffsetMode = PixelOffsetMode.HighQuality;
                float k = Math.Max((float)size / src.Width, (float)size / src.Height);
                int w = (int)Math.Ceiling(src.Width * k);
                int h = (int)Math.Ceiling(src.Height * k);
                g.DrawImage(src, new Rectangle((size - w) / 2, (size - h) / 2, w, h));
            }
            return bmp;
        }

        private void OnPlayerChanged(object sender, EventArgs e)
        {
            if (IsDisposed) return;
            bool act = YandexBridge.Active;
            if (!_manual)
                _srcYandex = act;
            else if (_srcYandex && _yaWasActive && !act)
                _srcYandex = false;
            _yaWasActive = act;

            _srcBtn.Active = _srcYandex;
            bool ya = YaOn;
            LoadCover(ya ? YandexBridge.Cover : null);
            _like.Visible = ya;
            _like.Active = ya && YandexBridge.Liked;
            _prog.Visible = true;

            if (ya)
            {
                _playBtn.Style = YandexBridge.Playing ? MiniButton.Kind.Pause : MiniButton.Kind.Play;
                _prog.Maximum = Math.Max(1, YandexBridge.Len);
                _prog.Value = Math.Min(_prog.Maximum, Math.Max(0, YandexBridge.Pos));
            }
            else
            {
                _playBtn.Style = MusicPlayer.Paused ? MiniButton.Kind.Play : MiniButton.Kind.Pause;
                int len = SnowMusic.Length();
                _prog.Maximum = Math.Max(1, len);
                _prog.Value = SnowMusic.Position();
            }

            Invalidate();
        }
    }

    internal static class MiniPlayer
    {
        private static MiniPlayerForm _form;
        public static Action OpenMusic;

        public static void ShowMini()
        {
            if (_form == null || _form.IsDisposed)
            {
                _form = new MiniPlayerForm();
                _form.Show();
            }
            else
            {
                _form.Show();
                _form.Activate();
            }
        }

        public static void Toggle()
        {
            if (_form != null && !_form.IsDisposed && _form.Visible) _form.Hide();
            else ShowMini();
        }
    }

    internal static class TestRender
    {
        public static unsafe void Render(Options opt)
        {
            int w = opt.TestWidth, h = opt.TestHeight;
            var sb = new StringBuilder();
            var sw = Stopwatch.StartNew();

            var r = new SnowRenderer(w, h, opt);
            float dt = 1f / 60f;
            int steps = (int)Math.Round(opt.TestSeconds * 60f);
            for (int i = 0; i < steps; i++) r.Update(dt);

            SnowField field = null;
            if (opt.Demo)
            {
                field = new SnowField(w, h, 0, 0, opt, r.Cache, IntPtr.Zero, -1);
                field.DemoInit();
            }

            using (var bmp = new Bitmap(w, h, PixelFormat.Format32bppPArgb))
            {
                using (var g = Graphics.FromImage(bmp))
                {
                    g.SmoothingMode = SmoothingMode.AntiAlias;
                    Backdrop(g, w, h, opt);
                    g.Flush();
                }

                BitmapData bd = bmp.LockBits(new Rectangle(0, 0, w, h), ImageLockMode.ReadWrite, PixelFormat.Format32bppPArgb);
                try
                {
                    var canvas = new Canvas((byte*)bd.Scan0, w, h, bd.Stride);
                    if (field != null) field.Draw(canvas);
                    r.Draw(canvas);
                }
                finally
                {
                    bmp.UnlockBits(bd);
                }

                string dir = Path.GetDirectoryName(Path.GetFullPath(opt.TestPath));
                if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir)) Directory.CreateDirectory(dir);
                bmp.Save(opt.TestPath, ImageFormat.Png);
            }

            sb.AppendLine("size=" + w + "x" + h);
            sb.AppendLine("seconds=" + opt.TestSeconds.ToString(CultureInfo.InvariantCulture));
            sb.AppendLine("density=" + opt.Density.ToString(CultureInfo.InvariantCulture));
            sb.AppendLine("elapsed_ms=" + sw.Elapsed.TotalMilliseconds.ToString("0", CultureInfo.InvariantCulture));
            sb.AppendLine("saved=" + Path.GetFullPath(opt.TestPath));

            try { File.WriteAllText(opt.TestPath + ".log", sb.ToString(), Encoding.UTF8); } catch { }
        }

        private static void Backdrop(Graphics g, int w, int h, Options opt)
        {
            string custom = opt.TestBackdrop;
            if (!string.IsNullOrEmpty(custom))
            {
                try
                {
                    using (var img = Image.FromFile(custom))
                    {
                        g.DrawImage(img, 0, 0, w, h);
                        return;
                    }
                }
                catch { }
            }

            using (var lg = new LinearGradientBrush(new Rectangle(0, 0, w, h),
                Color.FromArgb(255, 18, 28, 46), Color.FromArgb(255, 44, 58, 88), 90f))
            {
                g.FillRectangle(lg, 0, 0, w, h);
            }

            using (var gp = new GraphicsPath())
            {
                float cx = w * 0.72f, cy = h * 0.28f, rad = Math.Min(w, h) * 0.55f;
                gp.AddEllipse(cx - rad, cy - rad, rad * 2f, rad * 2f);
                using (var pgb = new PathGradientBrush(gp))
                {
                    pgb.CenterColor = Color.FromArgb(70, 150, 190, 255);
                    pgb.SurroundColors = new[] { Color.FromArgb(0, 20, 30, 50) };
                    g.FillPath(pgb, gp);
                }
            }

            if (opt.Demo) DemoDesktop(g, w, h);

            using (var gp = new GraphicsPath())
            {
                gp.AddRectangle(new Rectangle(0, 0, w, h));
                using (var pgb = new PathGradientBrush(gp))
                {
                    pgb.CenterColor = Color.FromArgb(0, 0, 0, 0);
                    pgb.SurroundColors = new[] { Color.FromArgb(110, 0, 0, 0) };
                    pgb.SetSigmaBellShape(0.55f);
                    g.FillPath(pgb, gp);
                }
            }
        }

        private static void DemoDesktop(Graphics g, int w, int h)
        {
            DrawFakeWindow(g, 150, 92, 750, 430, "Проводник");
            DrawFakeWindow(g, 620, 318, 830, 440, "Браузер");

            int tbH = 42, tbY = h - tbH;
            using (var br = new SolidBrush(Color.FromArgb(255, 20, 24, 32)))
                g.FillRectangle(br, 0, tbY, w, tbH);
            using (var pen = new Pen(Color.FromArgb(70, 255, 255, 255), 1f))
                g.DrawLine(pen, 0, tbY, w, tbY);
            for (int i = 0; i < 9; i++)
            {
                int x = 16 + i * 44;
                using (var br = new SolidBrush(Color.FromArgb(255, 44, 52, 68)))
                    g.FillRectangle(br, x, tbY + 9, 26, 24);
            }
        }

        private static void DrawFakeWindow(Graphics g, int x, int y, int w, int h, string title)
        {
            using (var sh = new SolidBrush(Color.FromArgb(70, 0, 0, 0)))
                g.FillRectangle(sh, x + 5, y + 7, w, h);
            using (var br = new SolidBrush(Color.FromArgb(255, 24, 30, 42)))
                g.FillRectangle(br, x, y, w, h);
            using (var br = new SolidBrush(Color.FromArgb(255, 40, 48, 64)))
                g.FillRectangle(br, x, y, w, 32);
            using (var br = new SolidBrush(Color.FromArgb(255, 232, 92, 84)))
                g.FillEllipse(br, x + 12, y + 11, 10, 10);
            using (var br = new SolidBrush(Color.FromArgb(255, 236, 186, 84)))
                g.FillEllipse(br, x + 28, y + 11, 10, 10);
            using (var br = new SolidBrush(Color.FromArgb(255, 108, 198, 120)))
                g.FillEllipse(br, x + 44, y + 11, 10, 10);
            using (var br = new SolidBrush(Color.FromArgb(255, 206, 216, 232)))
            using (var f = new Font("Segoe UI", 9f))
                g.DrawString(title, f, br, x + 66, y + 8);

            for (int i = 0; i < 7; i++)
            {
                int ly = y + 52 + i * 26;
                if (ly > y + h - 16) break;
                using (var br = new SolidBrush(Color.FromArgb(255, 36, 44, 60)))
                    g.FillRectangle(br, x + 18, ly, (int)(w * (0.35f + 0.05f * (i % 5))), 11);
            }
        }
    }
}