using System.Collections.Generic;
using System.Drawing;
using System.Reflection;

namespace FloodProject.Forms
{
    /// <summary>
    /// Icon của thanh công cụ, nhúng trong exe (Resources\Icons\*.png, lấy từ thư mục Icons của ArcGIS Desktop).
    /// Tên tài nguyên: FloodProject.Icons.&lt;Tên&gt;.png
    /// </summary>
    public static class AppIcons
    {
        private static readonly Dictionary<string, Image> Cache = new Dictionary<string, Image>();

        public static Image Get(string name)
        {
            Image img;
            if (Cache.TryGetValue(name, out img))
            {
                return img;
            }
            using (var s = Assembly.GetExecutingAssembly().GetManifestResourceStream("FloodProject.Icons." + name + ".png"))
            {
                img = s == null ? null : Image.FromStream(s);
            }
            Cache[name] = img;
            return img;
        }
    }
}
