# Xuất docx -> PDF bằng Word COM (chỉ để kiểm tra bố cục). Dùng bản sao, mở chỉ đọc, không đóng instance Word của người dùng.
param([string]$Docx, [string]$Pdf)
$ErrorActionPreference = "Stop"
$word = New-Object -ComObject Word.Application
$mine = $word.Documents.Count -eq 0      # nếu đã có tài liệu mở thì đây là instance của người dùng -> không đổi Visible/DisplayAlerts, không Quit
if ($mine) { $word.Visible = $false; $word.DisplayAlerts = 0 }
try {
    $d = $word.Documents.Open($Docx, $false, $true)    # ConfirmConversions=false, ReadOnly=true
    $d.Repaginate()
    Write-Host ("Trang: " + $d.ComputeStatistics(2))
    $d.ExportAsFixedFormat($Pdf, 17)                    # wdExportFormatPDF
    $d.Close($false)
} finally {
    if ($mine) { $word.Quit() }
}
