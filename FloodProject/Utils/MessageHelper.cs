using System.Windows.Forms;

namespace FloodProject.Utils
{
    /// <summary>
    /// Các hộp thoại thông báo / xác nhận chuẩn dùng chung cho toàn ứng dụng.
    /// </summary>
    public static class MessageHelper
    {
        public static void Info(IWin32Window owner, string text, string caption = "Thông báo")
        {
            MessageBox.Show(owner, text, caption, MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        public static void Warn(IWin32Window owner, string text, string caption = "Cảnh báo")
        {
            MessageBox.Show(owner, text, caption, MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        public static void Error(IWin32Window owner, string text, string caption = "Lỗi")
        {
            MessageBox.Show(owner, text, caption, MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        public static DialogResult Ask(
            IWin32Window owner,
            string text,
            string caption = "Xác nhận",
            MessageBoxButtons buttons = MessageBoxButtons.YesNoCancel)
        {
            return MessageBox.Show(owner, text, caption, buttons, MessageBoxIcon.Question);
        }
    }
}
