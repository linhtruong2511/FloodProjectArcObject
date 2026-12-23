using System;
using System.Globalization;
using System.Runtime.InteropServices;
using ESRI.ArcGIS.Carto;
using ESRI.ArcGIS.Controls;
using ESRI.ArcGIS.esriSystem;
using ESRI.ArcGIS.Geometry;
using FloodProject.Utils;

namespace FloodProject.Services
{
    /// <summary>Kết quả đặt tỷ lệ bản đồ (UC02.2 / NT-04).</summary>
    public sealed class MapScaleResult
    {
        public bool Success { get; set; }
        public bool IsWarning { get; set; }
        public bool FocusScaleInput { get; set; }
        public double AppliedScale { get; set; }
        public string Message { get; set; }

        public static MapScaleResult Ok(double appliedScale, string message)
        {
            return new MapScaleResult
            {
                Success = true,
                AppliedScale = appliedScale,
                Message = message
            };
        }

        public static MapScaleResult Fail(string message, bool isWarning = false, bool focusScaleInput = false)
        {
            return new MapScaleResult
            {
                Success = false,
                IsWarning = isWarning,
                FocusScaleInput = focusScaleInput,
                Message = message
            };
        }
    }

    /// <summary>
    /// Tiện ích hiển thị tọa độ, đơn vị bản đồ và đặt tỷ lệ bản đồ 1:n trên AxMapControl (UC02.2 / NT-04).
    /// </summary>
    public static class MapStatusService
    {
        public const string EmptyCoordsText = "X: —   Y: —";

        public static string FormatCoordinates(double mapX, double mapY, esriUnits units)
        {
            if (!ArcComHelper.IsFinite(mapX) || !ArcComHelper.IsFinite(mapY))
            {
                return EmptyCoordsText;
            }

            string format = units == esriUnits.esriDecimalDegrees ? "F6" : "F2";
            return string.Format(
                CultureInfo.InvariantCulture,
                "X: {0}   Y: {1}",
                mapX.ToString(format, CultureInfo.InvariantCulture),
                mapY.ToString(format, CultureInfo.InvariantCulture));
        }

        public static string GetUnitDisplayName(esriUnits units)
        {
            switch (units)
            {
                case esriUnits.esriMeters:
                    return "Mét";
                case esriUnits.esriKilometers:
                    return "Km";
                case esriUnits.esriCentimeters:
                    return "Cm";
                case esriUnits.esriMillimeters:
                    return "Mm";
                case esriUnits.esriDecimeters:
                    return "Dm";
                case esriUnits.esriDecimalDegrees:
                    return "Độ";
                case esriUnits.esriFeet:
                    return "Feet";
                case esriUnits.esriYards:
                    return "Yard";
                case esriUnits.esriMiles:
                    return "Dặm";
                case esriUnits.esriInches:
                    return "Inch";
                case esriUnits.esriNauticalMiles:
                    return "Hải lý";
                case esriUnits.esriPoints:
                    return "Điểm";
                default:
                    return "Chưa rõ";
            }
        }

        public static string FormatUnitLabel(esriUnits units)
        {
            return "Đơn vị: " + GetUnitDisplayName(units);
        }

        public static bool TryParsePositiveScale(string rawText, out int scale)
        {
            scale = 0;
            if (string.IsNullOrWhiteSpace(rawText)) return false;

            string trimmed = rawText.Trim();
            if (!int.TryParse(trimmed, NumberStyles.None, CultureInfo.InvariantCulture, out scale))
            {
                return false;
            }

            return scale > 0;
        }

        public static string FormatScale(double scale)
        {
            double rounded = Math.Round(scale, MidpointRounding.AwayFromZero);
            if (rounded < 1) rounded = 1;
            return rounded.ToString("0", CultureInfo.InvariantCulture);
        }

        public static bool IsValidScale(double scale)
        {
            return ArcComHelper.IsFinite(scale) && scale > 0;
        }

        public static esriUnits GetMapUnits(AxMapControl mapControl)
        {
            if (mapControl == null) return esriUnits.esriUnknownUnits;
            try
            {
                IMap map = mapControl.Map;
                return map != null ? map.MapUnits : esriUnits.esriUnknownUnits;
            }
            catch
            {
                return esriUnits.esriUnknownUnits;
            }
        }

        public static double ReadCurrentScale(AxMapControl mapControl)
        {
            if (mapControl == null) return 0;
            try
            {
                IMap map = mapControl.Map;
                if (map == null || map.LayerCount == 0) return 0;

                double scale = mapControl.MapScale;
                return IsValidScale(scale) ? scale : 0;
            }
            catch
            {
                return 0;
            }
        }

        /// <summary>Đặt lại tỷ lệ bản đồ theo 1:newScale và giữ nguyên tâm hiển thị.</summary>
        public static MapScaleResult ApplyScale(AxMapControl mapControl, int newScale, esriUnits currentUnits)
        {
            if (mapControl == null)
            {
                return MapScaleResult.Fail("Bản đồ hiện chưa sẵn sàng.");
            }

            IMap map = mapControl.Map;
            IActiveView activeView = mapControl.ActiveView;
            if (map == null || activeView == null || map.LayerCount == 0)
            {
                return MapScaleResult.Fail("Bản đồ chưa có lớp dữ liệu để đặt tỷ lệ.", isWarning: true);
            }

            try
            {
                IEnvelope previousExtent = activeView.Extent;
                if (previousExtent == null || previousExtent.IsEmpty ||
                    previousExtent.Width <= 0 || previousExtent.Height <= 0)
                {
                    return MapScaleResult.Fail("Bản đồ chưa có phạm vi hiển thị hợp lệ để đặt tỷ lệ.", isWarning: true);
                }

                double centerX = (previousExtent.XMin + previousExtent.XMax) / 2.0;
                double centerY = (previousExtent.YMin + previousExtent.YMax) / 2.0;

                mapControl.MapScale = newScale;

                // Giữ nguyên tâm hiển thị nếu ArcObjects làm lệch nhẹ sau khi đổi tỷ lệ.
                IEnvelope updatedExtent = mapControl.Extent;
                if (updatedExtent != null && !updatedExtent.IsEmpty &&
                    updatedExtent.Width > 0 && updatedExtent.Height > 0)
                {
                    double newCenterX = (updatedExtent.XMin + updatedExtent.XMax) / 2.0;
                    double newCenterY = (updatedExtent.YMin + updatedExtent.YMax) / 2.0;
                    double tolerance = Math.Max(updatedExtent.Width, updatedExtent.Height) * 1e-6;
                    if (Math.Abs(newCenterX - centerX) > tolerance || Math.Abs(newCenterY - centerY) > tolerance)
                    {
                        IPoint centerPoint = new PointClass();
                        try
                        {
                            centerPoint.PutCoords(centerX, centerY);
                            updatedExtent.CenterAt(centerPoint);
                            mapControl.Extent = updatedExtent;
                        }
                        finally
                        {
                            ArcComHelper.ReleaseComObject(centerPoint);
                        }
                    }
                }

                activeView.Refresh();

                double actualScale = ReadCurrentScale(mapControl);
                if (IsValidScale(actualScale))
                {
                    return MapScaleResult.Ok(
                        actualScale,
                        "Đã đặt tỷ lệ bản đồ 1:" + FormatScale(actualScale));
                }

                string message = currentUnits == esriUnits.esriUnknownUnits
                    ? "Bản đồ chưa xác định đơn vị / hệ tọa độ nên không thể đặt tỷ lệ."
                    : "Không thể áp dụng tỷ lệ đã nhập cho bản đồ hiện tại.";
                return MapScaleResult.Fail(message, focusScaleInput: true);
            }
            catch (COMException ex)
            {
                return MapScaleResult.Fail(
                    "Không thể đặt tỷ lệ bản đồ.\nChi tiết: " + ex.Message,
                    focusScaleInput: true);
            }
        }
    }
}
