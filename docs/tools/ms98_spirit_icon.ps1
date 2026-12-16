# MS98 national-spirit icon generator (red C4ISR style, 66x66 PNG).
# Windows PowerShell 5.1 + System.Drawing, no other dependencies. Keep this file ASCII-only.
#
# Usage:
#   powershell -ExecutionPolicy Bypass -File docs\tools\ms98_spirit_icon.ps1 -Jobs jobs.json [-Preview preview.png]
#
# jobs.json (UTF-8) is an array of:
#   { "out":   "gfx/interface/ideas/ms98/ms98_war_support_scale_dm.png",   # relative to mod root, or absolute
#     "photo": "C:/path/to/source_photo.jpg",                              # jpg/png/bmp (NOT webp)
#     "crop":  [1850, 0, 1700, 1700],                                      # x, y, w, h in source pixels, square
#     "pol":   "pos",                                                      # pos | neg | neu
#     "code":  "WAR-SUP" }                                                 # A-Z 0-9 - / space, max 7 chars
param(
  [Parameter(Mandatory = $true)][string]$Jobs,
  [string]$Preview = "",
  [int]$Size = 66
)
$ErrorActionPreference = "Stop"
Add-Type -AssemblyName System.Drawing
$ModRoot = (Resolve-Path (Join-Path $PSScriptRoot "..\..")).Path

Add-Type -ReferencedAssemblies System.Drawing -TypeDefinition @"
using System; using System.Drawing; using System.Drawing.Imaging; using System.Runtime.InteropServices;
public static class Ms98SpiritPx {
  // photo grade: desat 15%, contrast, highlight knee + warm, shadows to deep red, vignette, scanlines, grain
  public static void Grade(Bitmap b, int x0, int y0, int w, int h) {
    var bd = b.LockBits(new Rectangle(0,0,b.Width,b.Height), ImageLockMode.ReadWrite, PixelFormat.Format32bppArgb);
    int n = bd.Stride*b.Height; byte[] p = new byte[n]; Marshal.Copy(bd.Scan0, p, 0, n);
    var rnd = new Random(7);
    for (int y=y0; y<y0+h; y++) for (int x=x0; x<x0+w; x++) {
      int i = y*bd.Stride + x*4; if (p[i+3]==0) continue;
      double B=p[i]/255.0, G=p[i+1]/255.0, R=p[i+2]/255.0;
      double L = 0.3*R+0.59*G+0.11*B;
      R = L+(R-L)*0.85; G = L+(G-L)*0.85; B = L+(B-L)*0.85;
      R = (R-0.5)*1.12+0.5; G = (G-0.5)*1.12+0.5; B = (B-0.5)*1.12+0.5;
      R = K(R); G = K(G)*0.97; B = K(B)*0.92;
      double sh = Math.Max(0, 1 - L*2.2);
      R = R*(1-sh*0.35) + 0.20*sh*0.35; G = G*(1-sh*0.35) + 0.03*sh*0.35; B = B*(1-sh*0.35) + 0.03*sh*0.35;
      double dx = (x-(x0+w/2.0))/(w/2.0), dy = (y-(y0+h/2.0))/(h/2.0);
      double v = 1 - 0.38*Math.Pow(Math.Min(1, Math.Sqrt(dx*dx+dy*dy)/1.25), 2.2);
      double s = ((y-y0)%2==1) ? 0.84 : 1.0;
      double g = (rnd.NextDouble()-0.5)*0.05;
      p[i+2]=C((R*v+g)*s); p[i+1]=C((G*v+g)*s); p[i]=C((B*v+g)*s);
    }
    Marshal.Copy(p, 0, bd.Scan0, n); b.UnlockBits(bd);
  }
  static double K(double v){ return v>0.72 ? 0.72+(v-0.72)*0.45 : v; }
  static byte C(double v){ return (byte)Math.Max(0, Math.Min(255, Math.Round(v*255))); }
}
"@

# NOTE: never name a helper "R" (alias of Invoke-History) and remember PowerShell
# variable names are case-insensitive ($pol and $POL are the same variable).
function Rc($x, $y, $w, $h) { New-Object System.Drawing.Rectangle $x, $y, $w, $h }
function Col($a, $r, $g, $b) { [System.Drawing.Color]::FromArgb($a, $r, $g, $b) }
function Pt($x, $y) { New-Object System.Drawing.PointF $x, $y }
function Brush($c) { New-Object System.Drawing.SolidBrush $c }
$BRASS = Col 255 196 150 80; $BRASS_HI = Col 255 240 200 120; $PLATE = Col 255 22 7 6
$POLARITY_COLOURS = @{ pos = (Col 255 96 214 140); neg = (Col 255 255 64 48); neu = (Col 255 236 176 64) }

# 3x5 pixel font, rows top->bottom, "1" = lit
$FONT = @{ "0" = "111101101101111"; "1" = "010110010010111"; "2" = "110001010100111"; "3" = "110001010001110"; "4" = "101101111001001"; "5" = "111100110001110"; "6" = "011100111101111"; "7" = "111001010010010"; "8" = "111101111101111"; "9" = "111101111001110"; "A" = "010101111101101"; "B" = "110101110101110"; "C" = "011100100100011"; "D" = "110101101101110"; "E" = "111100110100111"; "F" = "111100110100100"; "G" = "011100101101011"; "H" = "101101111101101"; "I" = "111010010010111"; "J" = "001001001101010"; "K" = "101101110101101"; "L" = "100100100100111"; "M" = "101111111101101"; "N" = "110101101101101"; "O" = "010101101101010"; "P" = "110101110100100"; "Q" = "010101101110011"; "R" = "110101110101101"; "S" = "011100010001110"; "T" = "111010010010010"; "U" = "101101101101111"; "V" = "101101101101010"; "W" = "101101111111101"; "X" = "101101010101101"; "Y" = "101101010010010"; "Z" = "111001010100111"; "-" = "000000111000000"; "/" = "001001010100100"; " " = "000000000000000" }
function PixText($b, $txt, $x, $y, $c) {
  foreach ($ch in $txt.ToUpper().ToCharArray()) {
    $gl = $FONT[[string]$ch]
    if ($gl) { for ($q = 0; $q -lt 15; $q++) { if ($gl[$q] -eq [char]"1") { $b.SetPixel($x + ($q % 3), $y + [math]::Floor($q / 3), $c) } } }
    $x += 4
  }
}

# chamfered tile: top-right cut $c1, bottom-left cut $c2
function TilePath($o, $s, $c1, $c2) {
  $gp = New-Object System.Drawing.Drawing2D.GraphicsPath
  $gp.AddPolygon([System.Drawing.PointF[]]@((Pt $o $o), (Pt ($s - $c1) $o), (Pt $s ($o + $c1)), (Pt $s $s), (Pt ($o + $c2) $s), (Pt $o ($s - $c2))))
  return $gp
}

function MakeIcon($photo, $src, $polarity, $code, $S) {
  $b = New-Object System.Drawing.Bitmap $S, $S
  $m = $S - 1
  $pc = $POLARITY_COLOURS[$polarity]
  if (-not $pc) { throw "pol must be pos/neg/neu, got '$polarity'" }

  # 1. plate + photo clipped to inner chamfer
  $g = [System.Drawing.Graphics]::FromImage($b)
  $g.InterpolationMode = "HighQualityBicubic"; $g.PixelOffsetMode = "HighQuality"; $g.SmoothingMode = "AntiAlias"
  $g.FillPath((Brush $PLATE), (TilePath 0 $m 11 5))
  $inner = TilePath 3 ($m - 3) 9 4
  $g.SetClip($inner); $g.DrawImage($photo, (Rc 3 3 ($S - 6) ($S - 6)), $src, "Pixel"); $g.ResetClip()
  $g.Dispose()

  # 2. grade (colour kept, red shadows, scanlines)
  [Ms98SpiritPx]::Grade($b, 3, 3, $S - 6, $S - 6)

  # 3. HUD overlays
  $g = [System.Drawing.Graphics]::FromImage($b); $g.SmoothingMode = "None"; $g.PixelOffsetMode = "None"
  $g.FillRectangle((Brush (Col 170 10 2 2)), 3, 3, $S - 16, 8)                                   # top data strip
  $g.FillRectangle((Brush (Col 90 $pc.R $pc.G $pc.B)), 4, 4, 5, 5)                               # LED glow
  $g.FillRectangle((Brush $pc), 5, 5, 3, 3)                                                      # LED
  for ($k = 0; $k -lt 4; $k++) { $hh = 2 + $k; $g.FillRectangle((Brush (Col 220 232 196 128)), ($S - 26 + $k * 2), (10 - $hh), 1, $hh) }  # signal bars
  $g.FillRectangle((Brush (Col 150 10 2 2)), 3, $S - 9, $S - 6, 6)                               # bottom strip
  $bars = @(1,0,1,1,0,1,0,0,1,1,1,0,1,0,1,1,0,1)
  for ($k = 0; $k -lt $bars.Count; $k++) { if ($bars[$k]) { $g.FillRectangle((Brush (Col 200 196 150 80)), (9 + $k), $S - 8, 1, 4) } }  # barcode

  # 4. brass frame, brackets, ticks
  $g.SmoothingMode = "AntiAlias"
  $g.DrawPath((New-Object System.Drawing.Pen $BRASS, 1), (TilePath 0 $m 11 5))
  $g.DrawPath((New-Object System.Drawing.Pen (Col 255 60 14 10), 1), (TilePath 2 ($m - 2) 10 4))
  $g.DrawPath((New-Object System.Drawing.Pen (Col 120 196 150 80), 1), $inner)
  $g.SmoothingMode = "None"
  $hp = New-Object System.Drawing.Pen $BRASS_HI, 1
  $g.DrawLine($hp, 0, 0, 7, 0); $g.DrawLine($hp, 0, 0, 0, 7)
  $g.DrawLine($hp, $m, $m, ($m - 7), $m); $g.DrawLine($hp, $m, $m, $m, ($m - 7))
  $g.DrawLine((New-Object System.Drawing.Pen $pc, 1), 14, 0, 30, 0)                               # polarity accent
  for ($k = 0; $k -lt 5; $k++) { $g.DrawLine($hp, $m, (20 + $k * 6), ($m - 2), (20 + $k * 6)) }  # right-edge ticks

  # 5. polarity badge (bottom-right)
  $g.SmoothingMode = "AntiAlias"
  $bx = $S - 17; $by = $S - 17
  $g.FillEllipse((Brush (Col 255 18 5 4)), $bx, $by, 14, 14)
  $g.DrawEllipse((New-Object System.Drawing.Pen $BRASS, 1), $bx, $by, 14, 14)
  $g.DrawEllipse((New-Object System.Drawing.Pen $pc, 1), ($bx + 2), ($by + 2), 10, 10)
  $gp = New-Object System.Drawing.Pen $pc, 2
  if ($polarity -eq "pos") { $g.DrawLines($gp, [System.Drawing.PointF[]]@((Pt ($bx + 4) ($by + 9)), (Pt ($bx + 7) ($by + 5.5)), (Pt ($bx + 10) ($by + 9)))) }
  elseif ($polarity -eq "neg") { $g.DrawLines($gp, [System.Drawing.PointF[]]@((Pt ($bx + 4) ($by + 5.5)), (Pt ($bx + 7) ($by + 9)), (Pt ($bx + 10) ($by + 5.5)))) }
  else { $g.FillPolygon((Brush $pc), [System.Drawing.PointF[]]@((Pt ($bx + 7) ($by + 4)), (Pt ($bx + 10) ($by + 7)), (Pt ($bx + 7) ($by + 10)), (Pt ($bx + 4) ($by + 7)))) }
  $g.Dispose()

  # 6. pixel-font code in the top strip
  PixText $b $code 11 5 (Col 255 236 200 130)
  return $b
}

$list = Get-Content $Jobs -Raw -Encoding UTF8 | ConvertFrom-Json
$made = @()
foreach ($j in $list) {
  if ($j.code.Length -gt 7) { throw "code too long (max 7): $($j.code)" }
  $c = $j.crop
  if ($c[2] -ne $c[3]) { Write-Warning "crop for $($j.out) is not square; the photo will be stretched" }
  $photo = [System.Drawing.Image]::FromFile((Resolve-Path $j.photo).Path)
  $icon = MakeIcon $photo (Rc $c[0] $c[1] $c[2] $c[3]) $j.pol $j.code $Size
  $photo.Dispose()
  $out = if ([System.IO.Path]::IsPathRooted($j.out)) { $j.out } else { Join-Path $ModRoot $j.out }
  New-Item -ItemType Directory -Force (Split-Path $out) | Out-Null
  $icon.Save($out, [System.Drawing.Imaging.ImageFormat]::Png)
  $made += ,@($j.out, $icon)
  Write-Output "wrote $out"
}

# optional review sheet: each icon at 1x (true in-game size) and 4x
if ($Preview) {
  $cw = $Size * 4 + 16; $ch = $Size * 5 + 24
  $sheet = New-Object System.Drawing.Bitmap ($cw * [math]::Min(4, $made.Count)), ($ch * [math]::Ceiling($made.Count / 4))
  $g = [System.Drawing.Graphics]::FromImage($sheet); $g.Clear((Col 255 26 9 8))
  $g.InterpolationMode = "NearestNeighbor"; $g.PixelOffsetMode = "Half"
  for ($i = 0; $i -lt $made.Count; $i++) {
    $x = ($i % 4) * $cw; $y = [math]::Floor($i / 4) * $ch
    $g.DrawImage($made[$i][1], (Rc ($x + 4) ($y + 4) ($Size * 4) ($Size * 4)))
    $g.DrawImage($made[$i][1], (Rc ($x + 4) ($y + $Size * 4 + 8) $Size $Size))
  }
  $g.Dispose(); $sheet.Save($Preview, [System.Drawing.Imaging.ImageFormat]::Png)
  Write-Output "preview $Preview"
}
