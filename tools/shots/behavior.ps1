# Kiểm thử hành vi (Review Focus 3-5): vai trò hai chiều, tool window chỉ một bản, kích thước form.
$ErrorActionPreference = "Stop"
Add-Type -AssemblyName System.Windows.Forms, System.Drawing
[Console]::OutputEncoding = [System.Text.Encoding]::UTF8
if ([Environment]::Is64BitProcess) {
    $ps32 = Join-Path $env:WINDIR "SysWOW64\WindowsPowerShell\v1.0\powershell.exe"
    & $ps32 -NoProfile -STA -ExecutionPolicy Bypass -File $PSCommandPath
    exit $LASTEXITCODE
}
$root = (Resolve-Path (Join-Path $PSScriptRoot "..\..")).Path
[System.Windows.Forms.Application]::EnableVisualStyles()
$asm = [Reflection.Assembly]::LoadFrom((Join-Path $root "FloodProject\bin\Debug\FloodProject.exe"))
$err = $null
if (-not [FloodProject.LicenseInitializer]::TryInit([ref]$err)) { Write-Host "Không có giấy phép: $err"; exit 2 }
$fail = 0
function Check($name, $cond) { if ($cond) { Write-Host "PASS  $name" } else { Write-Host "FAIL  $name" -ForegroundColor Red; $script:fail++ } }
$bf = [Reflection.BindingFlags]"NonPublic,Public,Instance"

# --- Vai trò hai chiều
$main = $asm.CreateInstance("FloodProject.FrmMain")
$main.Show(); [System.Windows.Forms.Application]::DoEvents()
$roleType = $asm.GetType("FloodProject.Role")
function MenuVisible($f, $n) { $f.GetType().GetField($n, $bf).GetValue($f).Visible }
$names = "mnuBaiToan", "mnuPhanTich", "mnuBaoCao"
$main.SetRole([Enum]::Parse($roleType, "ChuyenVienGIS"))
Check "ACT-01 ẩn 3 menu ACT-02" ((($names | Where-Object { MenuVisible $main $_ }).Count) -eq 0)
Check "ACT-01 vẫn thấy menu Tệp/Truy vấn/Biên tập" ((MenuVisible $main "mnuTep") -and (MenuVisible $main "mnuTruyVan") -and (MenuVisible $main "mnuBienTap"))
$main.SetRole([Enum]::Parse($roleType, "CanBoQuanLy"))
Check "ACT-02 hiện lại đủ 3 menu" ((($names | Where-Object { MenuVisible $main $_ }).Count) -eq 3)
$main.SetRole([Enum]::Parse($roleType, "ChuyenVienGIS"))
Check "Chuyển lại ACT-01 ẩn lần nữa" ((($names | Where-Object { MenuVisible $main $_ }).Count) -eq 0)

# --- Tool window chỉ một bản
$hub = $asm.GetType("FloodProject.Forms.FormHub")
$tools = "FrmIdentify", "FrmVeDoHoa", "FrmDoDac", "FrmBanDoTongQuan", "FrmThongKe", "FrmTruyVanThuocTinh", "FrmLuaChonPhuongAn"
foreach ($t in $tools) {
    $type = $asm.GetType("FloodProject.Forms.$t")
    $m = $hub.GetMethod("ShowTool").MakeGenericMethod($type)
    $before = [int]$hub.GetProperty("OpenToolCount").GetValue($null)
    $m.Invoke($null, @($main)); [System.Windows.Forms.Application]::DoEvents()
    $m.Invoke($null, @($main)); [System.Windows.Forms.Application]::DoEvents()
    $after = [int]$hub.GetProperty("OpenToolCount").GetValue($null)
    Check "Mở $t hai lần chỉ thêm 1 cửa sổ" (($after - $before) -eq 1)
}
foreach ($f in @($main.OwnedForms)) { $f.Close() }
$main.Close()

# --- Kích thước form vừa màn 1366x768 (khả dụng ~ 1366x728; trừ tiêu đề/viền ~ 47 px)
$json = & python (Join-Path $root "tools\uigen\build.py") --list | ConvertFrom-Json
foreach ($f in $json) {
    if ($f.name -in @("FrmMain", "FrmBanDoTongQuan")) { }
    $form = $asm.CreateInstance($f.type)
    if ($form -eq $null) { continue }
    $ok = ($form.Width -le 1366) -and ($form.Height -le 740)
    if (-not $ok) { Write-Host ("FAIL  Kích thước {0}: {1}x{2}" -f $f.name, $form.Width, $form.Height) -ForegroundColor Red; $fail++ }
    $form.Dispose()
}
Check "Mọi form ≤ 1366×740 (cả viền)" ($fail -eq 0)
[FloodProject.LicenseInitializer]::Shutdown()
Write-Host "Kết quả: $fail lỗi"
if ($fail -gt 0) { exit 1 }
