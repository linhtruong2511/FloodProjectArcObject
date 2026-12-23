using System.Collections.Generic;
using System.Windows.Forms;
using FloodProject.Services;

namespace FloodProject.Forms
{
    /// <summary>
    /// Hộp thoại cảnh báo các lớp vừa thêm có hệ tọa độ khác với bản đồ hiện tại (UC03.1 luồng 3a / NT-12).
    /// </summary>
    public partial class FrmCrsWarning : Form
    {
        public bool DontRemindInSession
        {
            get { return this.chkDontRemind.Checked; }
        }

        public FrmCrsWarning()
        {
            InitializeComponent();
            AdjustColumns();
        }

        public FrmCrsWarning(IEnumerable<CrsMismatchInfo> mismatches)
            : this()
        {
            if (mismatches == null) return;

            this.lvMismatch.BeginUpdate();
            try
            {
                foreach (CrsMismatchInfo mismatch in mismatches)
                {
                    if (mismatch == null) continue;
                    this.lvMismatch.Items.Add(new ListViewItem(new[]
                    {
                        mismatch.LayerName,
                        mismatch.LayerCrs,
                        mismatch.MapCrs
                    }));
                }
            }
            finally
            {
                this.lvMismatch.EndUpdate();
            }
        }

        private void AdjustColumns()
        {
            this.lvMismatch_Layer.Width = 145;
            this.lvMismatch_LayerCrs.Width = 210;
            this.lvMismatch_MapCrs.Width = 210;
        }
    }
}
