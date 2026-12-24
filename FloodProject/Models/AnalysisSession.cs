using System;
using System.Collections.Generic;
using ESRI.ArcGIS.Carto;
using FloodProject.Models;

namespace FloodProject.Services
{
    /// <summary>Thông tin một lớp vector hoặc raster đang có trên bản đồ để chọn làm lớp nguồn tiêu chí.</summary>
    public sealed class MapLayerOption
    {
        public string Name { get; set; }
        public bool IsRaster { get; set; }
        public bool IsMissingFromMap { get; set; }

        public override string ToString()
        {
            if (this.IsMissingFromMap)
            {
                return this.Name + " (không có trên bản đồ)";
            }
            return this.Name;
        }
    }

    /// <summary>
    /// Singleton giữ trạng thái phiên làm việc của bài toán (kịch bản hiện hành, tham chiếu bản đồ).
    /// Mọi danh sách lớp nguồn đều lấy trực tiếp từ IMap đang mở trên bản đồ, không đọc trực tiếp từ file geodatabase.
    /// </summary>
    public sealed class AnalysisSession
    {
        private static readonly AnalysisSession _instance = new AnalysisSession();

        public static AnalysisSession Instance
        {
            get { return _instance; }
        }

        private AnalysisSession()
        {
            this.CurrentScenario = new Scenario();
        }

        public Scenario CurrentScenario { get; private set; }
        public string CurrentScenarioPath { get; set; }
        public IMap Map { get; private set; }

        public event EventHandler ScenarioChanged;

        public void AttachMap(IMap map)
        {
            this.Map = map;
        }

        public void SetScenario(Scenario scenario, string filePath = null)
        {
            this.CurrentScenario = scenario ?? new Scenario();
            this.CurrentScenarioPath = filePath;
            RaiseScenarioChanged();
        }

        public void ResetScenario()
        {
            this.CurrentScenario = new Scenario();
            this.CurrentScenarioPath = null;
            RaiseScenarioChanged();
        }

        public void NotifyScenarioModified()
        {
            RaiseScenarioChanged();
        }

        private void RaiseScenarioChanged()
        {
            EventHandler handler = this.ScenarioChanged;
            if (handler != null)
            {
                handler(this, EventArgs.Empty);
            }
        }

        /// <summary>
        /// Lấy đệ quy toàn bộ lớp vector và raster hợp lệ đang nạp trên bản đồ (bao gồm trong Group Layer).
        /// </summary>
        public static List<MapLayerOption> GetMapLayers(IMap map)
        {
            var result = new List<MapLayerOption>();
            var seenNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            if (map == null) return result;

            try
            {
                for (int i = 0; i < map.LayerCount; i++)
                {
                    CollectLayersRecursive(map.get_Layer(i), result, seenNames);
                }
            }
            catch
            {
                // giữ nguyên danh sách lớp đã đọc được
            }

            return result;
        }

        public static bool IsLayerOnMap(IMap map, string layerName)
        {
            if (map == null || string.IsNullOrWhiteSpace(layerName)) return false;

            string target = layerName.Trim();
            foreach (MapLayerOption option in GetMapLayers(map))
            {
                if (string.Equals(option.Name, target, StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }
            return false;
        }

        private static void CollectLayersRecursive(
            ILayer layer,
            List<MapLayerOption> result,
            HashSet<string> seenNames)
        {
            if (layer == null) return;

            var composite = layer as ICompositeLayer;
            if (composite != null)
            {
                try
                {
                    for (int i = 0; i < composite.Count; i++)
                    {
                        CollectLayersRecursive(composite.get_Layer(i), result, seenNames);
                    }
                }
                catch
                {
                    // bỏ qua group layer lỗi COM
                }
                return;
            }

            bool isFeature = layer is IFeatureLayer;
            bool isRaster = layer is IRasterLayer;
            if (!isFeature && !isRaster) return;

            if (!TocLayerService.IsLayerValidSafe(layer)) return;

            string name = TocLayerService.GetLayerDisplayName(layer).Trim();
            if (string.IsNullOrEmpty(name)) return;
            if (!seenNames.Add(name)) return;

            result.Add(new MapLayerOption
            {
                Name = name,
                IsRaster = isRaster
            });
        }
    }
}
