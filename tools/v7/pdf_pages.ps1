# Vẽ các trang PDF ra PNG bằng Windows.Data.Pdf (có sẵn trong Windows 10/11), để xem bố cục. Không cần cài thêm gì.
#   powershell -NoProfile -File pdf_pages.ps1 -Pdf x.pdf -From 90 -To 95 -OutDir dir [-Width 900]
param([string]$Pdf, [int]$From, [int]$To, [string]$OutDir, [int]$Width = 900)
$ErrorActionPreference = "Stop"
Add-Type -AssemblyName System.Runtime.WindowsRuntime
$null = [Windows.Storage.StorageFile, Windows.Storage, ContentType = WindowsRuntime]
$null = [Windows.Data.Pdf.PdfDocument, Windows.Data.Pdf, ContentType = WindowsRuntime]
$null = [Windows.Data.Pdf.PdfPageRenderOptions, Windows.Data.Pdf, ContentType = WindowsRuntime]
$null = [Windows.Storage.Streams.InMemoryRandomAccessStream, Windows.Storage.Streams, ContentType = WindowsRuntime]
$asTaskG = [System.WindowsRuntimeSystemExtensions].GetMethods() | Where-Object { $_.Name -eq 'AsTask' -and $_.IsGenericMethod -and $_.GetParameters().Count -eq 1 -and $_.GetParameters()[0].ParameterType.Name -eq 'IAsyncOperation`1' } | Select-Object -First 1
$asTaskA = [System.WindowsRuntimeSystemExtensions].GetMethods() | Where-Object { $_.Name -eq 'AsTask' -and -not $_.IsGenericMethod -and $_.GetParameters().Count -eq 1 -and $_.GetParameters()[0].ParameterType.Name -eq 'IAsyncAction' } | Select-Object -First 1
function Await($op, $type) { $t = $asTaskG.MakeGenericMethod($type).Invoke($null, @($op)); [void]$t.Wait(-1); $t.Result }
function AwaitA($op) { $t = $asTaskA.Invoke($null, @($op)); [void]$t.Wait(-1) }
New-Item -ItemType Directory -Force $OutDir | Out-Null
$file = Await ([Windows.Storage.StorageFile]::GetFileFromPathAsync($Pdf)) ([Windows.Storage.StorageFile])
$doc = Await ([Windows.Data.Pdf.PdfDocument]::LoadFromFileAsync($file)) ([Windows.Data.Pdf.PdfDocument])
Write-Host ("Số trang PDF: " + $doc.PageCount)
for ($i = $From; $i -le [Math]::Min($To, $doc.PageCount); $i++) {
    $page = $doc.GetPage($i - 1)
    $opt = New-Object Windows.Data.Pdf.PdfPageRenderOptions
    $opt.DestinationWidth = $Width
    $ms = New-Object Windows.Storage.Streams.InMemoryRandomAccessStream
    AwaitA ($page.RenderToStreamAsync($ms, $opt))
    $ms.Seek(0)
    $bytes = New-Object byte[] ([int]$ms.Size)
    $reader = New-Object Windows.Storage.Streams.DataReader($ms)
    [void](Await ($reader.LoadAsync([uint32]$ms.Size)) ([uint32]))
    $reader.ReadBytes($bytes)
    [IO.File]::WriteAllBytes((Join-Path $OutDir ("p{0:D3}.png" -f $i)), $bytes)
    $page.Dispose()
}
