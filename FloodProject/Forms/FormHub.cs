using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace FloodProject.Forms
{
    /// <summary>
    /// Điều hướng giữa các form (chỉ để xem giao diện). Tool window chỉ có một bản duy nhất.
    /// </summary>
    public static class FormHub
    {
        private static readonly Dictionary<Type, Form> Tools = new Dictionary<Type, Form>();

        /// <summary>Mở form dạng hộp thoại (modal).</summary>
        public static void ShowDialogOf<T>(IWin32Window owner) where T : Form, new()
        {
            using (var f = new T())
            {
                f.ShowDialog(owner);
            }
        }

        /// <summary>Mở form dạng hộp thoại đã được tạo sẵn (ví dụ có tham số).</summary>
        public static void ShowDialogForm(Form form, IWin32Window owner)
        {
            using (form)
            {
                form.ShowDialog(owner);
            }
        }

        /// <summary>Mở cửa sổ công cụ không modal; nếu đã mở thì đưa lên trước.</summary>
        public static void ShowTool<T>(Form owner) where T : Form, new()
        {
            Form f;
            if (!Tools.TryGetValue(typeof(T), out f) || f.IsDisposed)
            {
                f = new T();
                Tools[typeof(T)] = f;
                f.Owner = owner;
                f.Show(owner);
                return;
            }
            if (!f.Visible)
            {
                f.Show(owner);
            }
            if (f.WindowState == FormWindowState.Minimized)
            {
                f.WindowState = FormWindowState.Normal;
            }
            f.BringToFront();
            f.Activate();
        }

        /// <summary>Mở form đã tạo sẵn dạng không modal (ví dụ có tham số chế độ).</summary>
        public static void ShowForm(Form form, Form owner)
        {
            form.Owner = owner;
            form.Show(owner);
        }

        /// <summary>Mở cửa sổ không modal, mỗi lần một bản mới (ví dụ bảng thuộc tính của từng lớp).</summary>
        public static void ShowWindow<T>(Form owner) where T : Form, new()
        {
            var f = new T();
            f.Owner = owner;
            f.Show(owner);
        }

        /// <summary>Tô màu ô theo mã màu HTML (#RRGGBB) trong cột chỉ định – dùng cho bảng ký hiệu / chú giải.</summary>
        public static void PaintSwatches(DataGridView grid, int column)
        {
            foreach (DataGridViewRow row in grid.Rows)
            {
                var hex = row.Cells[column].Value as string;
                if (string.IsNullOrEmpty(hex)) continue;
                var c = System.Drawing.ColorTranslator.FromHtml(hex);
                var st = row.Cells[column].Style;
                st.BackColor = c;
                st.ForeColor = c;
                st.SelectionBackColor = c;
                st.SelectionForeColor = c;
            }
        }

        /// <summary>Số cửa sổ công cụ đang mở (dùng cho kiểm thử).</summary>
        public static int OpenToolCount
        {
            get
            {
                int n = 0;
                foreach (var f in Tools.Values)
                {
                    if (!f.IsDisposed && f.Visible) n++;
                }
                return n;
            }
        }
    }
}
