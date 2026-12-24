using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Forms;
using System.Xml;
using ESRI.ArcGIS.Carto;
using ESRI.ArcGIS.Geodatabase;
using FloodProject.Utils;

namespace FloodProject.Services
{
    /// <summary>Định dạng tệp xuất bảng dữ liệu (UC07).</summary>
    public enum TableExportFormat
    {
        CsvUtf8 = 0,
        ExcelXlsx = 1
    }

    /// <summary>Loại nguồn dữ liệu đầu vào khi xuất bảng.</summary>
    public enum TableExportSourceKind
    {
        FeatureLayer,
        QueryResult,
        DataGridView,
        DataTable
    }

    /// <summary>Mô tả một cột khi xuất ra CSV / Excel.</summary>
    public sealed class TableExportColumn
    {
        public string Name { get; set; }
        public string HeaderText { get; set; }
        public bool IsNumeric { get; set; }
        public bool IsDate { get; set; }
        public bool IsOid { get; set; }
        public int FieldIndex { get; set; } = -1;
    }

    /// <summary>Nguồn dữ liệu có thể xuất ra CSV (UTF-8) hoặc Excel (.xlsx).</summary>
    public sealed class TableExportSource
    {
        public TableExportSourceKind Kind { get; private set; }
        public string Title { get; private set; }
        public string DefaultBaseFileName { get; private set; }
        public string SheetName { get; private set; }
        public int TotalCount { get; private set; }
        public int SelectedCount { get; private set; }
        public bool DefaultSelectedOnly { get; private set; }
        public bool CanExportSelected { get; private set; }
        public string AllScopeLabel { get; private set; }
        public string SelectedScopeLabel { get; private set; }

        public IFeatureLayer FeatureLayer { get; private set; }
        public List<int> ResultOids { get; private set; }
        public DataGridView Grid { get; private set; }
        public DataTable Table { get; private set; }

        private static readonly CultureInfo ViCulture = CultureInfo.GetCultureInfo("vi-VN");

        public static TableExportSource FromFeatureLayer(IFeatureLayer layer, bool defaultSelectedOnly = false)
        {
            string layerName = AttributeTableService.IsValidLayer(layer)
                ? TocLayerService.GetLayerDisplayName(layer)
                : "DuLieu";

            int totalCount = 0;
            int selectedCount = 0;
            if (AttributeTableService.IsValidLayer(layer))
            {
                try { totalCount = layer.FeatureClass.FeatureCount(null); } catch { totalCount = 0; }
                selectedCount = AttributeTableService.GetSelectedCount(layer);
            }

            bool canSelected = selectedCount > 0;
            return new TableExportSource
            {
                Kind = TableExportSourceKind.FeatureLayer,
                FeatureLayer = layer,
                Title = "Bảng thuộc tính – " + layerName,
                DefaultBaseFileName = TableExportService.SanitizeFileName(layerName, "BangThuocTinh"),
                SheetName = TableExportService.SanitizeSheetName(layerName, "DuLieu"),
                TotalCount = totalCount,
                SelectedCount = selectedCount,
                CanExportSelected = canSelected,
                DefaultSelectedOnly = defaultSelectedOnly && canSelected,
                AllScopeLabel = string.Format(ViCulture, "Toàn bộ ({0:N0} bản ghi)", totalCount),
                SelectedScopeLabel = string.Format(ViCulture, "Bản ghi đang chọn ({0:N0})", selectedCount)
            };
        }

        public static TableExportSource FromQueryResult(
            IFeatureLayer layer,
            IList<int> resultOids,
            string description = null)
        {
            string layerName = AttributeTableService.IsValidLayer(layer)
                ? TocLayerService.GetLayerDisplayName(layer)
                : "KetQuaTruyVan";

            var oidCopy = resultOids != null ? new List<int>(resultOids) : new List<int>();
            string baseName = TableExportService.SanitizeFileName("KetQua_" + layerName, "KetQuaTruyVan");
            string title = string.IsNullOrWhiteSpace(description)
                ? "Kết quả truy vấn – " + layerName
                : "Kết quả truy vấn – " + layerName + " (" + description + ")";

            return new TableExportSource
            {
                Kind = TableExportSourceKind.QueryResult,
                FeatureLayer = layer,
                ResultOids = oidCopy,
                Title = title,
                DefaultBaseFileName = baseName,
                SheetName = TableExportService.SanitizeSheetName("KetQua_" + layerName, "KetQua"),
                TotalCount = oidCopy.Count,
                SelectedCount = oidCopy.Count,
                CanExportSelected = false,
                DefaultSelectedOnly = false,
                AllScopeLabel = string.Format(ViCulture, "Toàn bộ kết quả truy vấn ({0:N0} bản ghi)", oidCopy.Count),
                SelectedScopeLabel = "Bản ghi đang chọn (0)"
            };
        }

        public static TableExportSource FromDataGridView(
            DataGridView grid,
            string defaultBaseFileName,
            string sheetName = "DuLieu",
            string title = null,
            bool defaultSelectedOnly = false)
        {
            int totalRows = 0;
            int selectedRows = 0;
            if (grid != null)
            {
                foreach (DataGridViewRow row in grid.Rows)
                {
                    if (row.IsNewRow) continue;
                    totalRows++;
                    if (row.Selected) selectedRows++;
                }
            }

            bool canSelected = selectedRows > 0 && selectedRows < totalRows;
            return new TableExportSource
            {
                Kind = TableExportSourceKind.DataGridView,
                Grid = grid,
                Title = string.IsNullOrWhiteSpace(title) ? defaultBaseFileName : title,
                DefaultBaseFileName = TableExportService.SanitizeFileName(defaultBaseFileName, "BangDuLieu"),
                SheetName = TableExportService.SanitizeSheetName(sheetName, "DuLieu"),
                TotalCount = totalRows,
                SelectedCount = selectedRows,
                CanExportSelected = canSelected,
                DefaultSelectedOnly = defaultSelectedOnly && canSelected,
                AllScopeLabel = string.Format(ViCulture, "Toàn bộ ({0:N0} dòng)", totalRows),
                SelectedScopeLabel = string.Format(ViCulture, "Dòng đang chọn ({0:N0})", selectedRows)
            };
        }

        public static TableExportSource FromDataTable(
            DataTable table,
            string defaultBaseFileName,
            string sheetName = "DuLieu",
            string title = null)
        {
            int totalRows = table != null ? table.Rows.Count : 0;
            return new TableExportSource
            {
                Kind = TableExportSourceKind.DataTable,
                Table = table,
                Title = string.IsNullOrWhiteSpace(title) ? defaultBaseFileName : title,
                DefaultBaseFileName = TableExportService.SanitizeFileName(defaultBaseFileName, "BangDuLieu"),
                SheetName = TableExportService.SanitizeSheetName(sheetName, "DuLieu"),
                TotalCount = totalRows,
                SelectedCount = 0,
                CanExportSelected = false,
                DefaultSelectedOnly = false,
                AllScopeLabel = string.Format(ViCulture, "Toàn bộ ({0:N0} dòng)", totalRows),
                SelectedScopeLabel = "Dòng đang chọn (0)"
            };
        }
    }

    /// <summary>Kết quả thực hiện xuất tệp CSV / Excel.</summary>
    public sealed class TableExportResult
    {
        public bool Success { get; set; }
        public string OutputPath { get; set; }
        public TableExportFormat Format { get; set; }
        public int RowCount { get; set; }
        public int ColumnCount { get; set; }
        public TimeSpan Elapsed { get; set; }
        public string ErrorMessage { get; set; }
    }

    /// <summary>
    /// Dịch vụ xuất bảng dữ liệu (thuộc tính lớp vector, kết quả truy vấn, thống kê, bảng xếp hạng phương án…)
    /// ra tệp CSV (mã hóa UTF-8 có BOM để Excel hiển thị đúng tiếng Việt) hoặc Excel (.xlsx OpenXML thuần,
    /// không phụ thuộc thư viện bên ngoài) (UC07).
    /// </summary>
    public static class TableExportService
    {
        private const int QueryChunkSize = 1000;
        private const double MinColumnWidth = 8.0;
        private const double MaxColumnWidth = 55.0;
        private const int ExcelMaxRowsPerSheet = 1048576; // gồm 1 dòng tiêu đề -> tối đa 1.048.575 dòng dữ liệu

        private static readonly char[] InvalidSheetChars = { '\\', '/', '?', '*', '[', ']', ':' };
        private static readonly DateTime ExcelMinDate = new DateTime(1900, 1, 1);

        public static string GetExtension(TableExportFormat format)
        {
            return format == TableExportFormat.CsvUtf8 ? ".csv" : ".xlsx";
        }

        public static string GetFileDialogFilter(TableExportFormat format)
        {
            if (format == TableExportFormat.CsvUtf8)
            {
                return "Tệp CSV UTF-8 (*.csv)|*.csv|Tất cả tệp (*.*)|*.*";
            }
            return "Tệp Excel (*.xlsx)|*.xlsx|Tất cả tệp (*.*)|*.*";
        }

        public static string EnsureExtension(string path, TableExportFormat format)
        {
            if (string.IsNullOrWhiteSpace(path)) return string.Empty;
            string ext = GetExtension(format);
            string trimmed = path.Trim();
            string currentExt = Path.GetExtension(trimmed);

            if (string.Equals(currentExt, ext, StringComparison.OrdinalIgnoreCase))
            {
                return trimmed;
            }

            if (string.Equals(currentExt, ".csv", StringComparison.OrdinalIgnoreCase)
                || string.Equals(currentExt, ".xlsx", StringComparison.OrdinalIgnoreCase)
                || string.Equals(currentExt, ".xls", StringComparison.OrdinalIgnoreCase))
            {
                return Path.ChangeExtension(trimmed, ext);
            }

            return trimmed + ext;
        }

        public static string SanitizeFileName(string rawName, string fallback = "Export")
        {
            if (string.IsNullOrWhiteSpace(rawName)) return fallback;

            char[] invalid = Path.GetInvalidFileNameChars();
            var sb = new StringBuilder(rawName.Length);
            foreach (char ch in rawName.Trim())
            {
                if (Array.IndexOf(invalid, ch) >= 0)
                {
                    sb.Append('_');
                }
                else
                {
                    sb.Append(ch);
                }
            }

            string cleaned = sb.ToString().Trim(' ', '.');
            return cleaned.Length > 0 ? cleaned : fallback;
        }

        public static string SanitizeSheetName(string rawName, string fallback = "DuLieu")
        {
            if (string.IsNullOrWhiteSpace(rawName)) return fallback;

            var sb = new StringBuilder(rawName.Length);
            foreach (char ch in rawName.Trim())
            {
                sb.Append(Array.IndexOf(InvalidSheetChars, ch) >= 0 ? '_' : ch);
            }

            string cleaned = sb.ToString().Trim(' ', '\'');
            if (cleaned.Length == 0) cleaned = fallback;
            if (cleaned.Length > 31) cleaned = cleaned.Substring(0, 31).TrimEnd();
            return cleaned.Length > 0 ? cleaned : fallback;
        }

        public static bool Export(
            TableExportSource source,
            TableExportFormat format,
            string outputPath,
            bool selectedOnly,
            out TableExportResult result)
        {
            var sw = Stopwatch.StartNew();
            result = new TableExportResult
            {
                OutputPath = outputPath,
                Format = format,
                Success = false
            };

            if (source == null)
            {
                result.ErrorMessage = "Không có nguồn dữ liệu để xuất.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(outputPath))
            {
                result.ErrorMessage = "Vui lòng chọn đường dẫn tệp đích.";
                return false;
            }

            string finalPath = EnsureExtension(outputPath, format);
            result.OutputPath = finalPath;

            // Viết vào tệp tạm cùng thư mục rồi thay thế tệp đích khi thành công để tránh tệp dở dang.
            string tempPath = finalPath + ".tmp." + Guid.NewGuid().ToString("N");
            try
            {
                string dir = Path.GetDirectoryName(finalPath);
                if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
                {
                    Directory.CreateDirectory(dir);
                }

                // Kiểm tra quyền ghi / khóa tệp sớm mà không làm mất nội dung tệp cũ nếu xuất thất bại.
                if (File.Exists(finalPath))
                {
                    using (var lockCheck = new FileStream(finalPath, FileMode.Open, FileAccess.Write, FileShare.None))
                    {
                        // Tệp tồn tại, có quyền ghi và không bị ứng dụng khác khóa.
                    }
                }
                else
                {
                    using (var permCheck = new FileStream(tempPath, FileMode.CreateNew, FileAccess.Write, FileShare.None))
                    {
                        // Thư mục đích cho phép tạo tệp.
                    }
                    TryDeleteFile(tempPath);
                }
            }
            catch (IOException ex)
            {
                TryDeleteFile(tempPath);
                result.ErrorMessage = "Không thể ghi tệp đích (có thể tệp đang được mở bởi Excel hoặc ứng dụng khác).\nChi tiết: " + ex.Message;
                return false;
            }
            catch (UnauthorizedAccessException ex)
            {
                TryDeleteFile(tempPath);
                result.ErrorMessage = "Không có quyền ghi vào thư mục đích.\nChi tiết: " + ex.Message;
                return false;
            }
            catch (Exception ex)
            {
                TryDeleteFile(tempPath);
                result.ErrorMessage = "Đường dẫn tệp đích không hợp lệ.\nChi tiết: " + ex.Message;
                return false;
            }

            try
            {
                List<TableExportColumn> columns;
                string errorMessage;
                if (!TryBuildColumns(source, out columns, out errorMessage))
                {
                    result.ErrorMessage = errorMessage;
                    TryDeleteFile(tempPath);
                    return false;
                }

                if (columns.Count == 0)
                {
                    result.ErrorMessage = "Bảng dữ liệu không có cột nào để xuất.";
                    TryDeleteFile(tempPath);
                    return false;
                }

                int rowCount;
                if (format == TableExportFormat.CsvUtf8)
                {
                    rowCount = WriteCsv(source, columns, selectedOnly, tempPath, out errorMessage);
                }
                else
                {
                    rowCount = WriteXlsx(source, columns, selectedOnly, tempPath, out errorMessage);
                }

                if (errorMessage != null)
                {
                    result.ErrorMessage = errorMessage;
                    TryDeleteFile(tempPath);
                    return false;
                }

                if (File.Exists(finalPath))
                {
                    File.Delete(finalPath);
                }
                File.Move(tempPath, finalPath);

                sw.Stop();
                result.Success = true;
                result.RowCount = rowCount;
                result.ColumnCount = columns.Count;
                result.Elapsed = sw.Elapsed;
                return true;
            }
            catch (IOException ex)
            {
                TryDeleteFile(tempPath);
                result.ErrorMessage = "Lỗi ghi tệp xuất (có thể hết dung lượng ổ đĩa hoặc tệp đang mở).\nChi tiết: " + ex.Message;
                return false;
            }
            catch (Exception ex)
            {
                TryDeleteFile(tempPath);
                result.ErrorMessage = "Xuất bảng thất bại.\nChi tiết: " + ex.Message;
                return false;
            }
        }

        private static bool TryBuildColumns(
            TableExportSource source,
            out List<TableExportColumn> columns,
            out string errorMessage)
        {
            columns = new List<TableExportColumn>();
            errorMessage = null;

            switch (source.Kind)
            {
                case TableExportSourceKind.FeatureLayer:
                case TableExportSourceKind.QueryResult:
                    if (!AttributeTableService.IsValidLayer(source.FeatureLayer))
                    {
                        errorMessage = AttributeTableService.InvalidLayerError;
                        return false;
                    }

                    AttributeTableMetadata meta;
                    if (!AttributeTableService.TryGetMetadata(source.FeatureLayer, out meta, out errorMessage))
                    {
                        return false;
                    }

                    foreach (AttributeFieldInfo f in meta.Fields)
                    {
                        columns.Add(new TableExportColumn
                        {
                            Name = f.Name,
                            HeaderText = f.Name,
                            IsNumeric = f.IsNumeric || f.IsOid,
                            IsDate = f.FieldType == esriFieldType.esriFieldTypeDate,
                            IsOid = f.IsOid,
                            FieldIndex = f.Index
                        });
                    }
                    return true;

                case TableExportSourceKind.DataGridView:
                    if (source.Grid == null)
                    {
                        errorMessage = "Không tìm thấy lưới dữ liệu để xuất.";
                        return false;
                    }

                    var visibleCols = source.Grid.Columns
                        .Cast<DataGridViewColumn>()
                        .Where(c => c.Visible)
                        .OrderBy(c => c.DisplayIndex)
                        .ToList();

                    foreach (DataGridViewColumn col in visibleCols)
                    {
                        Type vt = col.ValueType;
                        columns.Add(new TableExportColumn
                        {
                            Name = col.Name,
                            HeaderText = string.IsNullOrWhiteSpace(col.HeaderText) ? col.Name : col.HeaderText,
                            IsNumeric = IsNumericType(vt),
                            IsDate = vt == typeof(DateTime),
                            FieldIndex = col.Index
                        });
                    }
                    return true;

                case TableExportSourceKind.DataTable:
                    if (source.Table == null)
                    {
                        errorMessage = "Không tìm thấy bảng dữ liệu để xuất.";
                        return false;
                    }

                    for (int i = 0; i < source.Table.Columns.Count; i++)
                    {
                        DataColumn col = source.Table.Columns[i];
                        columns.Add(new TableExportColumn
                        {
                            Name = col.ColumnName,
                            HeaderText = string.IsNullOrWhiteSpace(col.Caption) ? col.ColumnName : col.Caption,
                            IsNumeric = IsNumericType(col.DataType),
                            IsDate = col.DataType == typeof(DateTime),
                            FieldIndex = i
                        });
                    }
                    return true;

                default:
                    errorMessage = "Loại nguồn dữ liệu chưa được hỗ trợ.";
                    return false;
            }
        }

        private static int WriteCsv(
            TableExportSource source,
            List<TableExportColumn> columns,
            bool selectedOnly,
            string tempPath,
            out string errorMessage)
        {
            errorMessage = null;
            int rowCount = 0;
            var line = new StringBuilder(512);

            // UTF-8 có BOM để Microsoft Excel trên Windows tự nhận đúng bảng mã tiếng Việt.
            using (var writer = new StreamWriter(tempPath, false, new UTF8Encoding(true), 65536))
            {
                // Dòng tiêu đề
                for (int i = 0; i < columns.Count; i++)
                {
                    if (i > 0) line.Append(',');
                    AppendCsvEscaped(line, columns[i].HeaderText);
                }
                writer.WriteLine(line.ToString());

                bool ok = EnumerateRows(
                    source,
                    columns,
                    selectedOnly,
                    rowValues =>
                    {
                        line.Clear();
                        for (int i = 0; i < columns.Count; i++)
                        {
                            if (i > 0) line.Append(',');
                            AppendCsvEscaped(line, FormatCsvCell(rowValues[i]));
                        }
                        writer.WriteLine(line.ToString());
                        rowCount++;
                        return true;
                    },
                    out errorMessage);

                if (!ok && errorMessage == null)
                {
                    errorMessage = "Không thể đọc dữ liệu để ghi CSV.";
                }
            }

            return rowCount;
        }

        private static int WriteXlsx(
            TableExportSource source,
            List<TableExportColumn> columns,
            bool selectedOnly,
            string tempPath,
            out string errorMessage)
        {
            errorMessage = null;
            int rowCount = 0;
            int colCount = columns.Count;

            // Ước lượng độ rộng cột dựa trên dữ liệu thực tế để ghi thẻ <cols> trước <sheetData> (đúng thứ tự OpenXML).
            var colMaxLens = new int[colCount];
            for (int c = 0; c < colCount; c++)
            {
                colMaxLens[c] = Math.Max(4, (columns[c].HeaderText ?? string.Empty).Length + 2);
            }

            string sheetDataTempPath = tempPath + ".sheetdata";
            try
            {
                var xmlSettings = new XmlWriterSettings
                {
                    Encoding = new UTF8Encoding(false),
                    Indent = false,
                    OmitXmlDeclaration = true,
                    CheckCharacters = false
                };

                bool truncatedForExcelLimit = false;
                using (var dataFs = new FileStream(sheetDataTempPath, FileMode.Create, FileAccess.Write, FileShare.None, 65536))
                using (var xw = XmlWriter.Create(dataFs, xmlSettings))
                {
                    xw.WriteStartElement("sheetData");

                    // Dòng tiêu đề (row 1, style s="1")
                    xw.WriteStartElement("row");
                    xw.WriteAttributeString("r", "1");
                    for (int c = 0; c < colCount; c++)
                    {
                        WriteInlineStringCell(xw, GetColumnLetter(c) + "1", columns[c].HeaderText ?? string.Empty, styleIndex: 1);
                    }
                    xw.WriteEndElement();

                    bool ok = EnumerateRows(
                        source,
                        columns,
                        selectedOnly,
                        rowValues =>
                        {
                            if (rowCount + 1 >= ExcelMaxRowsPerSheet)
                            {
                                truncatedForExcelLimit = true;
                                return false;
                            }

                            rowCount++;
                            int excelRow = rowCount + 1;
                            string rowStr = excelRow.ToString(CultureInfo.InvariantCulture);

                            xw.WriteStartElement("row");
                            xw.WriteAttributeString("r", rowStr);

                            for (int c = 0; c < colCount; c++)
                            {
                                object val = rowValues[c];
                                if (val == null || val == DBNull.Value) continue;

                                string cellRef = GetColumnLetter(c) + rowStr;
                                int displayLen = WriteTypedCell(xw, cellRef, val, columns[c]);
                                if (displayLen > colMaxLens[c])
                                {
                                    colMaxLens[c] = Math.Min(displayLen, 60);
                                }
                            }

                            xw.WriteEndElement();
                            return true;
                        },
                        out errorMessage);

                    xw.WriteEndElement(); // </sheetData>
                    xw.Flush();

                    if (!ok && !truncatedForExcelLimit && errorMessage == null)
                    {
                        errorMessage = "Không thể đọc dữ liệu để ghi Excel.";
                    }
                }

                if (errorMessage != null)
                {
                    return rowCount;
                }

                // Đóng gói OpenXML (.xlsx)
                string sheetName = SanitizeSheetName(source.SheetName, "DuLieu");
                string lastColLetter = GetColumnLetter(colCount - 1);
                string autoFilterRef = "A1:" + lastColLetter + (rowCount + 1).ToString(CultureInfo.InvariantCulture);

                using (var zipFs = new FileStream(tempPath, FileMode.Create, FileAccess.Write, FileShare.None, 65536))
                using (var archive = new ZipArchive(zipFs, ZipArchiveMode.Create, leaveOpen: false))
                {
                    WriteZipTextEntry(archive, "[Content_Types].xml", BuildContentTypesXml());
                    WriteZipTextEntry(archive, "_rels/.rels", BuildRootRelsXml());
                    WriteZipTextEntry(archive, "xl/workbook.xml", BuildWorkbookXml(sheetName));
                    WriteZipTextEntry(archive, "xl/_rels/workbook.xml.rels", BuildWorkbookRelsXml());
                    WriteZipTextEntry(archive, "xl/styles.xml", BuildStylesXml());

                    ZipArchiveEntry sheetEntry = archive.CreateEntry("xl/worksheets/sheet1.xml", CompressionLevel.Optimal);
                    using (Stream entryStream = sheetEntry.Open())
                    using (var sw = new StreamWriter(entryStream, new UTF8Encoding(false), 65536))
                    {
                        sw.Write("<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?>");
                        sw.Write("<worksheet xmlns=\"http://schemas.openxmlformats.org/spreadsheetml/2006/main\">");

                        // Cố định dòng tiêu đề
                        sw.Write("<sheetViews><sheetView workbookViewId=\"0\"><pane ySplit=\"1\" topLeftCell=\"A2\" activePane=\"bottomLeft\" state=\"frozen\"/></sheetView></sheetViews>");

                        // Độ rộng cột tự động
                        sw.Write("<cols>");
                        for (int c = 0; c < colCount; c++)
                        {
                            double width = Math.Max(MinColumnWidth, Math.Min(MaxColumnWidth, colMaxLens[c] * 1.15 + 2.0));
                            int oneBased = c + 1;
                            sw.Write(string.Format(
                                CultureInfo.InvariantCulture,
                                "<col min=\"{0}\" max=\"{0}\" width=\"{1:0.##}\" customWidth=\"1\"/>",
                                oneBased,
                                width));
                        }
                        sw.Write("</cols>");
                        sw.Flush();

                        // Ghép trực tiếp phần <sheetData>...</sheetData> từ tệp tạm
                        using (var dataRead = new FileStream(sheetDataTempPath, FileMode.Open, FileAccess.Read, FileShare.Read, 65536))
                        {
                            dataRead.CopyTo(entryStream);
                        }

                        // Tự động bật bộ lọc ở dòng tiêu đề
                        sw.Write("<autoFilter ref=\"" + autoFilterRef + "\"/>");
                        sw.Write("<pageMargins left=\"0.5\" right=\"0.5\" top=\"0.75\" bottom=\"0.75\" header=\"0.3\" footer=\"0.3\"/>");
                        sw.Write("</worksheet>");
                        sw.Flush();
                    }
                }
            }
            finally
            {
                TryDeleteFile(sheetDataTempPath);
            }

            return rowCount;
        }

        private static bool EnumerateRows(
            TableExportSource source,
            List<TableExportColumn> columns,
            bool selectedOnly,
            Func<object[], bool> onRow,
            out string errorMessage)
        {
            errorMessage = null;
            switch (source.Kind)
            {
                case TableExportSourceKind.FeatureLayer:
                    return EnumerateFeatureLayerRows(source.FeatureLayer, columns, selectedOnly, onRow, out errorMessage);

                case TableExportSourceKind.QueryResult:
                    return EnumerateOidListRows(source.FeatureLayer, source.ResultOids, columns, onRow, out errorMessage);

                case TableExportSourceKind.DataGridView:
                    return EnumerateDataGridViewRows(source.Grid, columns, selectedOnly, onRow);

                case TableExportSourceKind.DataTable:
                    return EnumerateDataTableRows(source.Table, columns, onRow);

                default:
                    errorMessage = "Loại nguồn dữ liệu không được hỗ trợ.";
                    return false;
            }
        }

        private static bool EnumerateFeatureLayerRows(
            IFeatureLayer layer,
            List<TableExportColumn> columns,
            bool selectedOnly,
            Func<object[], bool> onRow,
            out string errorMessage)
        {
            errorMessage = null;
            if (!AttributeTableService.IsValidLayer(layer))
            {
                errorMessage = AttributeTableService.InvalidLayerError;
                return false;
            }

            if (selectedOnly)
            {
                List<int> selectedOids = AttributeTableService.GetSelectedOids(layer);
                if (selectedOids.Count == 0)
                {
                    return true;
                }
                return EnumerateOidListRows(layer, selectedOids, columns, onRow, out errorMessage);
            }

            IFeatureClass fc = layer.FeatureClass;
            IQueryFilter filter = null;
            IFeatureCursor cursor = null;

            try
            {
                filter = new QueryFilterClass();
                filter.SubFields = BuildSubFields(columns);

                // Tôn trọng DefinitionExpression nếu lớp đang có bộ lọc hiển thị.
                if (layer is IFeatureLayerDefinition def && !string.IsNullOrWhiteSpace(def.DefinitionExpression))
                {
                    filter.WhereClause = def.DefinitionExpression;
                }

                cursor = fc.Search(filter, true);
                var rowBuffer = new object[columns.Count];

                IFeature feature;
                while ((feature = cursor.NextFeature()) != null)
                {
                    FillRowFromFeature(feature, columns, rowBuffer);
                    if (!onRow(rowBuffer))
                    {
                        break;
                    }
                }

                return true;
            }
            catch (COMException ex)
            {
                errorMessage = "Không thể đọc dữ liệu thuộc tính của lớp.\nChi tiết: " + ex.Message;
                return false;
            }
            catch (Exception ex)
            {
                errorMessage = "Không thể đọc dữ liệu thuộc tính của lớp.\nChi tiết: " + ex.Message;
                return false;
            }
            finally
            {
                ArcComHelper.ReleaseComObject(cursor);
                ArcComHelper.ReleaseComObject(filter);
            }
        }

        private static bool EnumerateOidListRows(
            IFeatureLayer layer,
            IList<int> oids,
            List<TableExportColumn> columns,
            Func<object[], bool> onRow,
            out string errorMessage)
        {
            errorMessage = null;
            if (!AttributeTableService.IsValidLayer(layer))
            {
                errorMessage = AttributeTableService.InvalidLayerError;
                return false;
            }

            if (oids == null || oids.Count == 0)
            {
                return true;
            }

            IFeatureClass fc = layer.FeatureClass;
            string oidField = fc.HasOID ? fc.OIDFieldName : null;
            var rowBuffer = new object[columns.Count];

            for (int start = 0; start < oids.Count; start += QueryChunkSize)
            {
                int take = Math.Min(QueryChunkSize, oids.Count - start);
                var chunk = new int[take];
                for (int i = 0; i < take; i++)
                {
                    chunk[i] = oids[start + i];
                }

                var rowsByOid = new Dictionary<int, object[]>(take);
                IFeatureCursor cursor = null;
                IQueryFilter fallbackFilter = null;

                try
                {
                    try
                    {
                        cursor = fc.GetFeatures(chunk, true);
                        ReadCursorIntoMap(cursor, columns, rowsByOid);
                    }
                    catch
                    {
                        ArcComHelper.ReleaseComObject(cursor);
                        cursor = null;

                        if (string.IsNullOrEmpty(oidField))
                        {
                            throw;
                        }

                        fallbackFilter = new QueryFilterClass
                        {
                            SubFields = BuildSubFields(columns),
                            WhereClause = QueryService.FormatFieldIdentifier(layer, oidField)
                                + " IN ("
                                + string.Join(",", chunk)
                                + ")"
                        };
                        cursor = fc.Search(fallbackFilter, true);
                        ReadCursorIntoMap(cursor, columns, rowsByOid);
                    }
                }
                catch (COMException ex)
                {
                    errorMessage = "Không thể đọc các bản ghi được chọn.\nChi tiết: " + ex.Message;
                    return false;
                }
                catch (Exception ex)
                {
                    errorMessage = "Không thể đọc các bản ghi được chọn.\nChi tiết: " + ex.Message;
                    return false;
                }
                finally
                {
                    ArcComHelper.ReleaseComObject(cursor);
                    ArcComHelper.ReleaseComObject(fallbackFilter);
                }

                // Ghi theo đúng thứ tự OID đầu vào
                for (int i = 0; i < take; i++)
                {
                    object[] vals;
                    if (!rowsByOid.TryGetValue(chunk[i], out vals)) continue;

                    Array.Copy(vals, rowBuffer, columns.Count);
                    if (!onRow(rowBuffer))
                    {
                        return true;
                    }
                }
            }

            return true;
        }

        private static bool EnumerateDataGridViewRows(
            DataGridView grid,
            List<TableExportColumn> columns,
            bool selectedOnly,
            Func<object[], bool> onRow)
        {
            var rowBuffer = new object[columns.Count];
            foreach (DataGridViewRow row in grid.Rows)
            {
                if (row.IsNewRow) continue;
                if (selectedOnly && !row.Selected) continue;

                for (int c = 0; c < columns.Count; c++)
                {
                    int colIdx = columns[c].FieldIndex;
                    DataGridViewCell cell = row.Cells[colIdx];
                    object raw = cell.Value;

                    // Với ô combobox / text đã định dạng, ưu tiên Value gốc nếu là số/ngày; ngược lại dùng chuỗi.
                    if (raw == null || raw == DBNull.Value)
                    {
                        rowBuffer[c] = null;
                    }
                    else
                    {
                        rowBuffer[c] = raw;
                    }
                }

                if (!onRow(rowBuffer))
                {
                    break;
                }
            }
            return true;
        }

        private static bool EnumerateDataTableRows(
            DataTable table,
            List<TableExportColumn> columns,
            Func<object[], bool> onRow)
        {
            var rowBuffer = new object[columns.Count];
            foreach (DataRow row in table.Rows)
            {
                for (int c = 0; c < columns.Count; c++)
                {
                    object raw = row[columns[c].FieldIndex];
                    rowBuffer[c] = raw == DBNull.Value ? null : raw;
                }

                if (!onRow(rowBuffer))
                {
                    break;
                }
            }
            return true;
        }

        private static void ReadCursorIntoMap(
            IFeatureCursor cursor,
            List<TableExportColumn> columns,
            Dictionary<int, object[]> rowsByOid)
        {
            if (cursor == null) return;

            int colCount = columns.Count;
            IFeature feature;
            while ((feature = cursor.NextFeature()) != null)
            {
                var values = new object[colCount];
                FillRowFromFeature(feature, columns, values);
                rowsByOid[feature.OID] = values;
            }
        }

        private static void FillRowFromFeature(IFeature feature, List<TableExportColumn> columns, object[] target)
        {
            for (int i = 0; i < columns.Count; i++)
            {
                TableExportColumn col = columns[i];
                if (col.IsOid)
                {
                    target[i] = feature.OID;
                    continue;
                }

                try
                {
                    object raw = feature.get_Value(col.FieldIndex);
                    target[i] = raw == DBNull.Value ? null : raw;
                }
                catch
                {
                    target[i] = null;
                }
            }
        }

        private static string BuildSubFields(List<TableExportColumn> columns)
        {
            if (columns == null || columns.Count == 0) return "*";
            return string.Join(",", columns.Select(c => c.Name));
        }

        public static string FormatCsvCell(object value)
        {
            if (value == null || value == DBNull.Value) return string.Empty;

            if (value is DateTime dt)
            {
                return dt.TimeOfDay == TimeSpan.Zero
                    ? dt.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture)
                    : dt.ToString("dd/MM/yyyy HH:mm:ss", CultureInfo.InvariantCulture);
            }

            if (value is bool b)
            {
                return b ? "TRUE" : "FALSE";
            }

            if (value is double d)
            {
                return ArcComHelper.IsFinite(d) ? d.ToString("R", CultureInfo.InvariantCulture) : string.Empty;
            }

            if (value is float f)
            {
                return !float.IsNaN(f) && !float.IsInfinity(f) ? f.ToString("R", CultureInfo.InvariantCulture) : string.Empty;
            }

            if (value is decimal m)
            {
                return m.ToString(CultureInfo.InvariantCulture);
            }

            if (value is IFormattable fmt && IsNumericType(value.GetType()))
            {
                return fmt.ToString(null, CultureInfo.InvariantCulture);
            }

            return Convert.ToString(value, CultureInfo.CurrentCulture) ?? string.Empty;
        }

        private static void AppendCsvEscaped(StringBuilder sb, string text)
        {
            if (string.IsNullOrEmpty(text)) return;

            bool needsQuotes = text.IndexOfAny(new[] { ',', '"', '\r', '\n' }) >= 0;
            if (!needsQuotes)
            {
                sb.Append(text);
                return;
            }

            sb.Append('"');
            sb.Append(text.Replace("\"", "\"\""));
            sb.Append('"');
        }

        private static int WriteTypedCell(XmlWriter xw, string cellRef, object val, TableExportColumn col)
        {
            if (val is DateTime dt)
            {
                if (dt >= ExcelMinDate)
                {
                    double oa = dt.ToOADate();
                    bool hasTime = dt.TimeOfDay != TimeSpan.Zero;
                    xw.WriteStartElement("c");
                    xw.WriteAttributeString("r", cellRef);
                    xw.WriteAttributeString("s", hasTime ? "4" : "3");
                    xw.WriteElementString("v", oa.ToString("R", CultureInfo.InvariantCulture));
                    xw.WriteEndElement();
                    return hasTime ? 19 : 11;
                }

                string textDate = dt.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);
                WriteInlineStringCell(xw, cellRef, textDate, styleIndex: 0);
                return textDate.Length;
            }

            if (val is bool b)
            {
                xw.WriteStartElement("c");
                xw.WriteAttributeString("r", cellRef);
                xw.WriteAttributeString("t", "b");
                xw.WriteElementString("v", b ? "1" : "0");
                xw.WriteEndElement();
                return 5;
            }

            if (IsNumericValue(val, out double numericValue, out bool isInteger))
            {
                if (!ArcComHelper.IsFinite(numericValue))
                {
                    return 0;
                }

                xw.WriteStartElement("c");
                xw.WriteAttributeString("r", cellRef);
                if (isInteger)
                {
                    xw.WriteAttributeString("s", col.IsOid ? "0" : "2");
                }
                xw.WriteElementString("v", numericValue.ToString("R", CultureInfo.InvariantCulture));
                xw.WriteEndElement();

                string display = isInteger
                    ? ((long)Math.Round(numericValue)).ToString("N0", CultureInfo.InvariantCulture)
                    : numericValue.ToString("G", CultureInfo.InvariantCulture);
                return display.Length;
            }

            string str = Convert.ToString(val, CultureInfo.CurrentCulture) ?? string.Empty;
            if (str.Length == 0) return 0;

            WriteInlineStringCell(xw, cellRef, str, styleIndex: 0);
            return str.Length;
        }

        private static void WriteInlineStringCell(XmlWriter xw, string cellRef, string text, int styleIndex)
        {
            string safe = StripInvalidXmlChars(text);

            xw.WriteStartElement("c");
            xw.WriteAttributeString("r", cellRef);
            xw.WriteAttributeString("t", "inlineStr");
            if (styleIndex > 0)
            {
                xw.WriteAttributeString("s", styleIndex.ToString(CultureInfo.InvariantCulture));
            }

            xw.WriteStartElement("is");
            xw.WriteStartElement("t");
            if (safe.Length > 0 && (char.IsWhiteSpace(safe[0]) || char.IsWhiteSpace(safe[safe.Length - 1])))
            {
                xw.WriteAttributeString("xml", "space", null, "preserve");
            }
            xw.WriteString(safe);
            xw.WriteEndElement();
            xw.WriteEndElement();
            xw.WriteEndElement();
        }

        private static string StripInvalidXmlChars(string text)
        {
            if (string.IsNullOrEmpty(text)) return string.Empty;

            StringBuilder sb = null;
            for (int i = 0; i < text.Length; i++)
            {
                char ch = text[i];
                bool valid = ch == 0x9 || ch == 0xA || ch == 0xD
                    || (ch >= 0x20 && ch <= 0xD7FF)
                    || (ch >= 0xE000 && ch <= 0xFFFD);

                if (!valid)
                {
                    if (sb == null)
                    {
                        sb = new StringBuilder(text.Length);
                        sb.Append(text, 0, i);
                    }
                    continue;
                }

                if (sb != null)
                {
                    sb.Append(ch);
                }
            }

            return sb != null ? sb.ToString() : text;
        }

        private static bool IsNumericValue(object value, out double numericValue, out bool isInteger)
        {
            numericValue = 0;
            isInteger = false;

            if (value == null) return false;

            if (value is byte b) { numericValue = b; isInteger = true; return true; }
            if (value is sbyte sb) { numericValue = sb; isInteger = true; return true; }
            if (value is short s) { numericValue = s; isInteger = true; return true; }
            if (value is ushort us) { numericValue = us; isInteger = true; return true; }
            if (value is int i) { numericValue = i; isInteger = true; return true; }
            if (value is uint ui) { numericValue = ui; isInteger = true; return true; }
            if (value is long l) { numericValue = l; isInteger = true; return true; }
            if (value is ulong ul) { numericValue = ul; isInteger = true; return true; }
            if (value is float f) { numericValue = f; return true; }
            if (value is double d) { numericValue = d; return true; }
            if (value is decimal m) { numericValue = (double)m; return true; }

            return false;
        }

        private static bool IsNumericType(Type type)
        {
            if (type == null) return false;
            Type underlying = Nullable.GetUnderlyingType(type) ?? type;
            return underlying == typeof(byte)
                || underlying == typeof(sbyte)
                || underlying == typeof(short)
                || underlying == typeof(ushort)
                || underlying == typeof(int)
                || underlying == typeof(uint)
                || underlying == typeof(long)
                || underlying == typeof(ulong)
                || underlying == typeof(float)
                || underlying == typeof(double)
                || underlying == typeof(decimal);
        }

        private static string GetColumnLetter(int zeroBasedIndex)
        {
            int index = zeroBasedIndex;
            string letters = string.Empty;
            while (index >= 0)
            {
                letters = (char)('A' + (index % 26)) + letters;
                index = (index / 26) - 1;
            }
            return letters;
        }

        private static void WriteZipTextEntry(ZipArchive archive, string entryPath, string content)
        {
            ZipArchiveEntry entry = archive.CreateEntry(entryPath, CompressionLevel.Optimal);
            using (Stream stream = entry.Open())
            using (var writer = new StreamWriter(stream, new UTF8Encoding(false)))
            {
                writer.Write(content);
            }
        }

        private static string BuildContentTypesXml()
        {
            return "<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?>"
                + "<Types xmlns=\"http://schemas.openxmlformats.org/package/2006/content-types\">"
                + "<Default Extension=\"rels\" ContentType=\"application/vnd.openxmlformats-package.relationships+xml\"/>"
                + "<Default Extension=\"xml\" ContentType=\"application/xml\"/>"
                + "<Override PartName=\"/xl/workbook.xml\" ContentType=\"application/vnd.openxmlformats-officedocument.spreadsheetml.sheet.main+xml\"/>"
                + "<Override PartName=\"/xl/worksheets/sheet1.xml\" ContentType=\"application/vnd.openxmlformats-officedocument.spreadsheetml.worksheet+xml\"/>"
                + "<Override PartName=\"/xl/styles.xml\" ContentType=\"application/vnd.openxmlformats-officedocument.spreadsheetml.styles+xml\"/>"
                + "</Types>";
        }

        private static string BuildRootRelsXml()
        {
            return "<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?>"
                + "<Relationships xmlns=\"http://schemas.openxmlformats.org/package/2006/relationships\">"
                + "<Relationship Id=\"rId1\" Type=\"http://schemas.openxmlformats.org/officeDocument/2006/relationships/officeDocument\" Target=\"xl/workbook.xml\"/>"
                + "</Relationships>";
        }

        private static string BuildWorkbookXml(string sheetName)
        {
            string escapedName = System.Security.SecurityElement.Escape(sheetName) ?? "DuLieu";
            return "<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?>"
                + "<workbook xmlns=\"http://schemas.openxmlformats.org/spreadsheetml/2006/main\" xmlns:r=\"http://schemas.openxmlformats.org/officeDocument/2006/relationships\">"
                + "<sheets><sheet name=\"" + escapedName + "\" sheetId=\"1\" r:id=\"rId1\"/></sheets>"
                + "</workbook>";
        }

        private static string BuildWorkbookRelsXml()
        {
            return "<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?>"
                + "<Relationships xmlns=\"http://schemas.openxmlformats.org/package/2006/relationships\">"
                + "<Relationship Id=\"rId1\" Type=\"http://schemas.openxmlformats.org/officeDocument/2006/relationships/worksheet\" Target=\"worksheets/sheet1.xml\"/>"
                + "<Relationship Id=\"rId2\" Type=\"http://schemas.openxmlformats.org/officeDocument/2006/relationships/styles\" Target=\"styles.xml\"/>"
                + "</Relationships>";
        }

        private static string BuildStylesXml()
        {
            // Style indices:
            // 0 = mặc định
            // 1 = tiêu đề (chữ trắng đậm, nền xanh đậm #1F4E78)
            // 2 = số nguyên (#,##0)
            // 3 = ngày (dd/mm/yyyy)
            // 4 = ngày giờ (dd/mm/yyyy hh:mm:ss)
            return "<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?>"
                + "<styleSheet xmlns=\"http://schemas.openxmlformats.org/spreadsheetml/2006/main\">"
                + "<numFmts count=\"2\">"
                + "<numFmt numFmtId=\"164\" formatCode=\"dd/mm/yyyy\"/>"
                + "<numFmt numFmtId=\"165\" formatCode=\"dd/mm/yyyy hh:mm:ss\"/>"
                + "</numFmts>"
                + "<fonts count=\"2\">"
                + "<font><sz val=\"11\"/><name val=\"Segoe UI\"/><color rgb=\"FF000000\"/></font>"
                + "<font><b/><sz val=\"11\"/><name val=\"Segoe UI\"/><color rgb=\"FFFFFFFF\"/></font>"
                + "</fonts>"
                + "<fills count=\"3\">"
                + "<fill><patternFill patternType=\"none\"/></fill>"
                + "<fill><patternFill patternType=\"gray125\"/></fill>"
                + "<fill><patternFill patternType=\"solid\"><fgColor rgb=\"FF1F4E78\"/><bgColor indexed=\"64\"/></patternFill></fill>"
                + "</fills>"
                + "<borders count=\"2\">"
                + "<border><left/><right/><top/><bottom/><diagonal/></border>"
                + "<border>"
                + "<left style=\"thin\"><color rgb=\"FFD9D9D9\"/></left>"
                + "<right style=\"thin\"><color rgb=\"FFD9D9D9\"/></right>"
                + "<top style=\"thin\"><color rgb=\"FFD9D9D9\"/></top>"
                + "<bottom style=\"thin\"><color rgb=\"FFD9D9D9\"/></bottom>"
                + "<diagonal/>"
                + "</border>"
                + "</borders>"
                + "<cellStyleXfs count=\"1\"><xf numFmtId=\"0\" fontId=\"0\" fillId=\"0\" borderId=\"0\"/></cellStyleXfs>"
                + "<cellXfs count=\"5\">"
                + "<xf numFmtId=\"0\" fontId=\"0\" fillId=\"0\" borderId=\"1\" xfId=\"0\" applyBorder=\"1\"/>"
                + "<xf numFmtId=\"0\" fontId=\"1\" fillId=\"2\" borderId=\"1\" xfId=\"0\" applyFont=\"1\" applyFill=\"1\" applyBorder=\"1\" applyAlignment=\"1\"><alignment horizontal=\"left\" vertical=\"center\"/></xf>"
                + "<xf numFmtId=\"3\" fontId=\"0\" fillId=\"0\" borderId=\"1\" xfId=\"0\" applyNumberFormat=\"1\" applyBorder=\"1\"/>"
                + "<xf numFmtId=\"164\" fontId=\"0\" fillId=\"0\" borderId=\"1\" xfId=\"0\" applyNumberFormat=\"1\" applyBorder=\"1\"/>"
                + "<xf numFmtId=\"165\" fontId=\"0\" fillId=\"0\" borderId=\"1\" xfId=\"0\" applyNumberFormat=\"1\" applyBorder=\"1\"/>"
                + "</cellXfs>"
                + "</styleSheet>";
        }

        private static void TryDeleteFile(string path)
        {
            if (string.IsNullOrEmpty(path)) return;
            try
            {
                if (File.Exists(path)) File.Delete(path);
            }
            catch
            {
                // bỏ qua lỗi dọn tệp tạm
            }
        }
    }
}
