using System.Runtime.InteropServices;

namespace FloodProject.Utils
{
    /// <summary>
    /// Các tiện ích nhỏ dùng chung khi làm việc với đối tượng COM của ArcObjects và số thực bản đồ.
    /// </summary>
    public static class ArcComHelper
    {
        public static bool IsFinite(double value)
        {
            return !double.IsNaN(value) && !double.IsInfinity(value);
        }

        public static void ReleaseComObject(object comObj)
        {
            if (comObj != null && Marshal.IsComObject(comObj))
            {
                try
                {
                    Marshal.ReleaseComObject(comObj);
                }
                catch
                {
                    // bỏ qua lỗi giải phóng COM
                }
            }
        }
    }
}
