using System;
using ESRI.ArcGIS;
using ESRI.ArcGIS.esriSystem;

namespace FloodProject
{
    /// <summary>
    /// NT-01: khởi tạo giấy phép ArcGIS + Spatial Analyst khi chạy, giải phóng khi đóng.
    /// Cần có để các Ax control (Map, TOC, PageLayout) nạp được.
    /// </summary>
    public static class LicenseInitializer
    {
        private static AoInitialize _init;
        private static bool _checkedOutSpatialAnalystByUs;

        /// <summary>True nếu giấy phép Spatial Analyst đã được cấp thành công khi khởi động.</summary>
        public static bool SpatialAnalystCheckedOut { get; private set; }

        public static bool TryInit(out string error)
        {
            error = null;
            try
            {
                if (!RuntimeManager.Bind(ProductCode.EngineOrDesktop))
                {
                    error = "Không tìm thấy ArcGIS Engine/Desktop 10.x trên máy này.";
                    return false;
                }
                _init = new AoInitialize();
                esriLicenseProductCode[] products =
                {
                    esriLicenseProductCode.esriLicenseProductCodeEngineGeoDB,
                    esriLicenseProductCode.esriLicenseProductCodeAdvanced,
                    esriLicenseProductCode.esriLicenseProductCodeStandard,
                    esriLicenseProductCode.esriLicenseProductCodeBasic,
                    esriLicenseProductCode.esriLicenseProductCodeEngine,
                };
                bool ok = false;
                foreach (var p in products)
                {
                    if (_init.IsProductCodeAvailable(p) == esriLicenseStatus.esriLicenseAvailable &&
                        _init.Initialize(p) == esriLicenseStatus.esriLicenseCheckedOut)
                    {
                        ok = true;
                        break;
                    }
                }
                if (!ok)
                {
                    error = "Không có giấy phép ArcGIS khả dụng (Engine/Basic/Standard/Advanced).";
                    return false;
                }
                // Spatial Analyst: kiểm tra cả trạng thái IsExtensionCheckedOut (một số máy/bản quyền
                // trả về NotInitialized từ CheckOutExtension dù extension đã ở trạng thái kích hoạt).
                SpatialAnalystCheckedOut = false;
                _checkedOutSpatialAnalystByUs = false;
                if (_init.IsExtensionCheckedOut(esriLicenseExtensionCode.esriLicenseExtensionCodeSpatialAnalyst))
                {
                    SpatialAnalystCheckedOut = true;
                }
                else if (_init.IsExtensionCodeAvailable(_init.InitializedProduct(), esriLicenseExtensionCode.esriLicenseExtensionCodeSpatialAnalyst)
                    == esriLicenseStatus.esriLicenseAvailable)
                {
                    esriLicenseStatus extStatus = _init.CheckOutExtension(esriLicenseExtensionCode.esriLicenseExtensionCodeSpatialAnalyst);
                    _checkedOutSpatialAnalystByUs = extStatus == esriLicenseStatus.esriLicenseCheckedOut;
                    SpatialAnalystCheckedOut =
                        _checkedOutSpatialAnalystByUs ||
                        _init.IsExtensionCheckedOut(esriLicenseExtensionCode.esriLicenseExtensionCodeSpatialAnalyst);
                }
                return true;
            }
            catch (Exception ex)
            {
                error = "Không khởi tạo được giấy phép ArcGIS: " + ex.Message;
                return false;
            }
        }

        public static void Shutdown()
        {
            if (_init == null) return;
            try
            {
                if (_checkedOutSpatialAnalystByUs)
                {
                    _init.CheckInExtension(esriLicenseExtensionCode.esriLicenseExtensionCodeSpatialAnalyst);
                    _checkedOutSpatialAnalystByUs = false;
                }
                SpatialAnalystCheckedOut = false;
                _init.Shutdown();
            }
            catch
            {
                // bỏ qua lỗi khi thoát
            }
            _init = null;
        }
    }
}
