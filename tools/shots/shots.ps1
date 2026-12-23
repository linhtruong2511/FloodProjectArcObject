# Mở từng form của FloodProject.exe để (a) kiểm thử khói: không ném exception, (b) chụp ảnh màn hình.
#   powershell -NoProfile -STA -File tools\shots\shots.ps1 -SmokeOnly
#   powershell -NoProfile -STA -File tools\shots\shots.ps1 -Only FrmThu,FrmMain
param(
    [switch]$SmokeOnly,
    [string[]]$Only = @(),
    [string]$Config = "Debug",
    [int]$Settle = 350,
    [string]$OutDir = ""     # mặc định docs\screenshots; có thể chỉ sang thư mục khác để không ghi đè ảnh cũ
)
$ErrorActionPreference = "Stop"
$Only = @($Only | ForEach-Object { $_ -split "," } | Where-Object { $_ })   # -File không tách mảng bằng dấu phẩy
Add-Type -AssemblyName System.Windows.Forms, System.Drawing
[Console]::OutputEncoding = [System.Text.Encoding]::UTF8
# ArcGIS Desktop 10.8 là 32-bit: chạy lại script trong PowerShell 32-bit nếu cần.
if ([Environment]::Is64BitProcess) {
    $ps32 = Join-Path $env:WINDIR "SysWOW64\WindowsPowerShell\v1.0\powershell.exe"
    $relay = @("-Config", $Config, "-Settle", "$Settle")
    if ($OutDir) { $relay += @("-OutDir", $OutDir) }
    if ($SmokeOnly) { $relay += "-SmokeOnly" }
    if ($Only.Count -gt 0) { $relay += @("-Only", ($Only -join ",")) }
    & $ps32 -NoProfile -STA -ExecutionPolicy Bypass -File $PSCommandPath @relay
    exit $LASTEXITCODE
}

$root = (Resolve-Path (Join-Path $PSScriptRoot "..\..")).Path
$exe = Join-Path $root "FloodProject\bin\$Config\FloodProject.exe"
$outDir = if ($OutDir) { $OutDir } else { Join-Path $root "docs\screenshots" }
New-Item -ItemType Directory -Force $outDir | Out-Null

[System.Windows.Forms.Application]::EnableVisualStyles()
[System.Windows.Forms.Application]::SetCompatibleTextRenderingDefault($false)
$asm = [Reflection.Assembly]::LoadFrom($exe)

$json = & python (Join-Path $root "tools\uigen\build.py") --list
$forms = $json | ConvertFrom-Json
if ($Only.Count -gt 0) { $forms = $forms | Where-Object { $Only -contains $_.name } }

$err = $null
$licensed = [FloodProject.LicenseInitializer]::TryInit([ref]$err)
if (-not $licensed) { Write-Host "CẢNH BÁO giấy phép: $err (form dùng Ax control sẽ bị bỏ qua)" -ForegroundColor Yellow }

function New-FormInstance($asm, $type, $expr) {
    if ([string]::IsNullOrEmpty($expr)) { return $asm.CreateInstance($type) }
    if ($expr -notmatch '^(\w+)\.(\w+)\((.*)\)$') { throw "Biểu thức không hỗ trợ: $expr" }
    $method = $Matches[2]; $argText = $Matches[3]
    $t = $asm.GetType($type)
    $args = @()
    if ($argText.Trim() -ne "") {
        foreach ($a in $argText.Split(",")) {
            $a = $a.Trim()
            if ($a -eq "true") { $args += $true } elseif ($a -eq "false") { $args += $false }
            elseif ($a -match '^\d+$') { $args += [int]$a } else { $args += $a.Trim('"') }
        }
    }
    return $t.GetMethod($method).Invoke($null, $args)
}

function Pump($ms) {
    $sw = [Diagnostics.Stopwatch]::StartNew()
    while ($sw.ElapsedMilliseconds -lt $ms) { [System.Windows.Forms.Application]::DoEvents(); Start-Sleep -Milliseconds 20 }
}

Add-Type -Namespace Native -Name Gdi -MemberDefinition @'
[System.Runtime.InteropServices.DllImport("user32.dll")] public static extern System.IntPtr GetDC(System.IntPtr h);
[System.Runtime.InteropServices.DllImport("user32.dll")] public static extern int ReleaseDC(System.IntPtr h, System.IntPtr dc);
[System.Runtime.InteropServices.DllImport("gdi32.dll")] public static extern int GetDeviceCaps(System.IntPtr dc, int i);
'@
# Cửa sổ Win10/11 có viền vô hình ~8 px quanh khung nhìn thấy nên không thể cắt theo form.Bounds.
# Chụp bằng PrintWindow (chỉ lấy nội dung của đúng cửa sổ đó, không phụ thuộc cửa sổ khác đè lên hay màn hình đang hiển thị gì),
# rồi cắt theo DWMWA_EXTENDED_FRAME_BOUNDS (khung nhìn thấy) để ảnh sát mép; tắt góc bo tròn để ảnh vuông vức.
Add-Type -Namespace Native -Name Win -MemberDefinition @'
[System.Runtime.InteropServices.StructLayout(System.Runtime.InteropServices.LayoutKind.Sequential)]
public struct RECT { public int Left, Top, Right, Bottom; }
[System.Runtime.InteropServices.DllImport("user32.dll")] public static extern bool PrintWindow(System.IntPtr hwnd, System.IntPtr hdc, uint flags);
[System.Runtime.InteropServices.DllImport("user32.dll")] public static extern bool GetWindowRect(System.IntPtr hwnd, out RECT rc);
[System.Runtime.InteropServices.DllImport("dwmapi.dll")] public static extern int DwmGetWindowAttribute(System.IntPtr hwnd, int attr, out RECT rc, int size);
[System.Runtime.InteropServices.DllImport("dwmapi.dll")] public static extern int DwmSetWindowAttribute(System.IntPtr hwnd, int attr, ref int val, int size);
'@

# Chụp toàn bộ cửa sổ (kể cả viền vô hình) -> Bitmap; trả kèm RECT của cửa sổ.
function Grab-Window($hwnd) {
    $wr = New-Object Native.Win+RECT
    [void][Native.Win]::GetWindowRect($hwnd, [ref]$wr)
    $w = $wr.Right - $wr.Left; $h = $wr.Bottom - $wr.Top
    $bmp = New-Object System.Drawing.Bitmap($w, $h, [System.Drawing.Imaging.PixelFormat]::Format32bppArgb)
    $g = [System.Drawing.Graphics]::FromImage($bmp)
    $hdc = $g.GetHdc()
    $okp = [Native.Win]::PrintWindow($hwnd, $hdc, 2)   # PW_RENDERFULLCONTENT
    $g.ReleaseHdc($hdc); $g.Dispose()
    if (-not $okp) { throw "PrintWindow thất bại" }
    return @{ Bmp = $bmp; Rect = $wr }
}

# Ảnh một form: khung nhìn thấy của form + các popup (menu xổ xuống / menu chuột phải) ghép đúng vị trí.
function Shot-Form($form, $popups) {
    $fr = New-Object Native.Win+RECT
    $hr = [Native.Win]::DwmGetWindowAttribute($form.Handle, 9, [ref]$fr, [System.Runtime.InteropServices.Marshal]::SizeOf($fr))   # DWMWA_EXTENDED_FRAME_BOUNDS
    if ($hr -ne 0) { throw ("DwmGetWindowAttribute lỗi 0x{0:X}" -f $hr) }
    $gw = Grab-Window $form.Handle
    $fw = $fr.Right - $fr.Left; $fh = $fr.Bottom - $fr.Top
    $out = New-Object System.Drawing.Bitmap($fw, $fh, [System.Drawing.Imaging.PixelFormat]::Format32bppArgb)
    $g = [System.Drawing.Graphics]::FromImage($out)
    $g.DrawImage($gw.Bmp, (New-Object System.Drawing.Rectangle(0, 0, $fw, $fh)),
        (New-Object System.Drawing.Rectangle(($fr.Left - $gw.Rect.Left), ($fr.Top - $gw.Rect.Top), $fw, $fh)), [System.Drawing.GraphicsUnit]::Pixel)
    $gw.Bmp.Dispose()
    foreach ($pp in @($popups)) {
        if ($null -eq $pp -or -not $pp.Visible) { continue }
        $gp = Grab-Window $pp.Handle
        $g.DrawImage($gp.Bmp, ($gp.Rect.Left - $fr.Left), ($gp.Rect.Top - $fr.Top))
        $gp.Bmp.Dispose()
    }
    $g.Dispose()
    return $out
}

# Biến thể bổ sung (ngoài danh sách của build.py): cửa sổ chính với một menu xổ xuống, mục lệnh đang được chọn.
#   Dùng cho ảnh luồng kịch bản ở mục 3.3 của SRS: "Bài toán → Quản lý tiêu chí", "Phân tích → …".
$bf = [Reflection.BindingFlags]"NonPublic,Public,Instance"
$extras = @(
    @{ label = "FrmMain_Menu_Tep";      menu = "mnuTep";      item = "mnuMo" },
    @{ label = "FrmMain_Menu_DuLieu";   menu = "mnuDuLieu";   item = "mnuThemVector" },
    @{ label = "FrmMain_Menu_BaiToan";  menu = "mnuBaiToan";  item = "mnuQuanLyTieuChi" },
    @{ label = "FrmMain_Menu_PhanTich_ThichNghi"; menu = "mnuPhanTich"; item = "mnuThichNghi" },
    @{ label = "FrmMain_Menu_PhanTich_LuaChon";   menu = "mnuPhanTich"; item = "mnuLuaChonPA" },
    @{ label = "FrmMain_Menu_PhanTich_SoSanh";    menu = "mnuPhanTich"; item = "mnuSoSanhKB" },
    @{ label = "FrmMain_Menu_BaoCao";   menu = "mnuBaoCao";   item = "mnuXuatBaoCao" }
)
$dc = [Native.Gdi]::GetDC([IntPtr]::Zero)
$scale = [Native.Gdi]::GetDeviceCaps($dc, 118) / [double][Native.Gdi]::GetDeviceCaps($dc, 8)   # DESKTOPHORZRES / HORZRES
[void][Native.Gdi]::ReleaseDC([IntPtr]::Zero, $dc)
Write-Host ("Hệ số DPI: {0:N2}" -f $scale)

$fail = 0; $ok = 0; $skipped = 0
foreach ($f in $forms) {
    $targets = @(@{ suffix = ""; expr = "" })
    foreach ($v in $f.variants) { $targets += @{ suffix = "_" + $v.suffix; expr = $v.expr } }
    if ($f.variants.Count -gt 0) { $targets = $targets | Where-Object { $_.expr -ne "" } }
    foreach ($t in $targets) {
        $label = $f.name + $t.suffix
        try {
            $needsAx = ($f.name -in @("FrmMain", "FrmBanDoTongQuan"))
            if ($needsAx -and -not $licensed) { $skipped++; Write-Host "BỎ QUA  $label (cần giấy phép)"; continue }
            $form = New-FormInstance $asm $f.type $t.expr
            $form.StartPosition = "Manual"
            $form.Location = New-Object System.Drawing.Point(40, 30)
            $form.ShowInTaskbar = $false
            $form.TopMost = $true
            $form.Show()
            $noRound = 1   # DWMWCP_DONOTROUND
            [void][Native.Win]::DwmSetWindowAttribute($form.Handle, 33, [ref]$noRound, 4)   # DWMWA_WINDOW_CORNER_PREFERENCE
            Pump $Settle
            if (-not $SmokeOnly) {
                [System.Windows.Forms.Cursor]::Position = New-Object System.Drawing.Point(2, 2)   # tránh popup xem trước của thanh tác vụ lọt vào ảnh
                Pump 150
                $popups = @()
                if ($t.suffix -eq "_MenuTOC") { $popups = @($form.GetType().GetField("ctxToc", $bf).GetValue($form)) }
                $bmp = Shot-Form $form $popups
                $bmp.Save((Join-Path $outDir "$label.png"), [System.Drawing.Imaging.ImageFormat]::Png)
                $bmp.Dispose()
            }
            $form.Close()
            $form.Dispose()
            $ok++
            Write-Host "OK      $label ($($form.GetType().Name))"
        } catch {
            $fail++
            Write-Host "LỖI     $label : $($_.Exception.ToString())" -ForegroundColor Red
        }
    }
}

# ---- Biến thể bổ sung: cửa sổ chính (Cán bộ quản lý) với một menu xổ xuống ----
if ($licensed) {
    foreach ($x in $extras) {
        if ($Only.Count -gt 0 -and ($Only -notcontains "FrmMain") -and ($Only -notcontains $x.label)) { continue }
        $label = $x.label
        try {
            $form = $asm.GetType("FloodProject.FrmMain").GetMethod("CreateAs").Invoke($null, @($true))
            $form.StartPosition = "Manual"
            $form.Location = New-Object System.Drawing.Point(40, 30)
            $form.ShowInTaskbar = $false
            $form.TopMost = $true
            $form.Show()
            $noRound = 1
            [void][Native.Win]::DwmSetWindowAttribute($form.Handle, 33, [ref]$noRound, 4)
            Pump $Settle
            $menu = $form.GetType().GetField($x.menu, $bf).GetValue($form)
            $item = $form.GetType().GetField($x.item, $bf).GetValue($form)
            $menu.ShowDropDown()
            Pump 250
            $item.Select()
            Pump 250
            if (-not $SmokeOnly) {
                [System.Windows.Forms.Cursor]::Position = New-Object System.Drawing.Point(2, 2)
                Pump 150
                if (-not $menu.DropDown.Visible) { throw "menu $($x.menu) không còn mở (mất kích hoạt?)" }
                $bmp = Shot-Form $form @($menu.DropDown)
                $bmp.Save((Join-Path $outDir "$label.png"), [System.Drawing.Imaging.ImageFormat]::Png)
                $bmp.Dispose()
            }
            $form.Close(); $form.Dispose()
            $ok++
            Write-Host "OK      $label (FrmMain + $($x.menu))"
        } catch {
            $fail++
            Write-Host "LỖI     $label : $($_.Exception.ToString())" -ForegroundColor Red
        }
    }
}

[FloodProject.LicenseInitializer]::Shutdown()
Write-Host "Tổng: $ok OK, $fail lỗi, $skipped bỏ qua"
if ($fail -gt 0) { exit 1 }
