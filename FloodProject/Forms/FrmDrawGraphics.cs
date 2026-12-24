using System;
using System.Drawing;
using System.Windows.Forms;
using FloodProject.Services;
using FloodProject.Utils;

namespace FloodProject.Forms
{
    /// <summary>
    /// Cửa sổ vẽ đồ họa đánh dấu tạm thời trên bản đồ (UC08 / NT-21).
    /// </summary>
    public partial class FrmDrawGraphics : Form
    {
        private DrawGraphicsService _service;
        private bool _syncingList;

        public FrmDrawGraphics()
        {
            InitializeComponent();
            InitializeUi();
        }

        public FrmDrawGraphics(DrawGraphicsService service)
        {
            InitializeComponent();
            _service = service;
            InitializeUi();
        }

        private void InitializeUi()
        {
            // Xóa dữ liệu mẫu có sẵn trong Designer.
            this.lstGraphics.Items.Clear();

            if (_service != null)
            {
                this.btnColor.BackColor = _service.DrawColor;
                this.numWidth.Value = (decimal)Math.Max(1.0, Math.Min(20.0, _service.LineWidth));
                SetShapeRadio(_service.ShapeKind);

                _service.GraphicsChanged += Service_GraphicsChanged;
                _service.GraphicAdded += Service_GraphicAdded;
                ReloadGraphicList();
            }

            this.rdoPoint.CheckedChanged += ShapeRadio_CheckedChanged;
            this.rdoLine.CheckedChanged += ShapeRadio_CheckedChanged;
            this.rdoPolygon.CheckedChanged += ShapeRadio_CheckedChanged;
            this.rdoRect.CheckedChanged += ShapeRadio_CheckedChanged;
            this.rdoCircle.CheckedChanged += ShapeRadio_CheckedChanged;

            this.btnColor.Click += BtnColor_Click;
            this.numWidth.ValueChanged += NumWidth_ValueChanged;
            this.lstGraphics.SelectedIndexChanged += LstGraphics_SelectedIndexChanged;
            this.lstGraphics.DoubleClick += LstGraphics_DoubleClick;
            this.btnDeleteSelected.Click += BtnDeleteSelected_Click;
            this.btnClearAll.Click += BtnClearAll_Click;
            this.btnClose.Click += (s, e) => this.Close();
            this.FormClosed += FrmDrawGraphics_FormClosed;

            UpdateButtonStates();
        }

        private void SetShapeRadio(GraphicShapeKind kind)
        {
            switch (kind)
            {
                case GraphicShapeKind.Point:
                    this.rdoPoint.Checked = true;
                    break;
                case GraphicShapeKind.Line:
                    this.rdoLine.Checked = true;
                    break;
                case GraphicShapeKind.Rectangle:
                    this.rdoRect.Checked = true;
                    break;
                case GraphicShapeKind.Circle:
                    this.rdoCircle.Checked = true;
                    break;
                default:
                    this.rdoPolygon.Checked = true;
                    break;
            }
        }

        private GraphicShapeKind GetSelectedShapeKind()
        {
            if (this.rdoPoint.Checked) return GraphicShapeKind.Point;
            if (this.rdoLine.Checked) return GraphicShapeKind.Line;
            if (this.rdoRect.Checked) return GraphicShapeKind.Rectangle;
            if (this.rdoCircle.Checked) return GraphicShapeKind.Circle;
            return GraphicShapeKind.Polygon;
        }

        private void ShapeRadio_CheckedChanged(object sender, EventArgs e)
        {
            var radio = sender as RadioButton;
            if (radio == null || !radio.Checked || _service == null) return;
            _service.ShapeKind = GetSelectedShapeKind();
        }

        private void BtnColor_Click(object sender, EventArgs e)
        {
            using (var dlg = new ColorDialog())
            {
                dlg.AllowFullOpen = true;
                dlg.FullOpen = true;
                dlg.Color = this.btnColor.BackColor;
                if (dlg.ShowDialog(this) == DialogResult.OK)
                {
                    this.btnColor.BackColor = dlg.Color;
                    if (_service != null)
                    {
                        _service.DrawColor = dlg.Color;
                    }
                }
            }
        }

        private void NumWidth_ValueChanged(object sender, EventArgs e)
        {
            if (_service != null)
            {
                _service.LineWidth = (double)this.numWidth.Value;
            }
        }

        private void Service_GraphicAdded(object sender, GraphicEntry entry)
        {
            if (this.IsDisposed) return;
            ReloadGraphicList(selectEntry: entry);
        }

        private void Service_GraphicsChanged(object sender, EventArgs e)
        {
            if (this.IsDisposed) return;
            ReloadGraphicList();
        }

        private void ReloadGraphicList(GraphicEntry selectEntry = null)
        {
            if (_service == null || _syncingList) return;

            _syncingList = true;
            this.lstGraphics.BeginUpdate();
            try
            {
                object previous = selectEntry ?? this.lstGraphics.SelectedItem;
                this.lstGraphics.Items.Clear();

                for (int i = 0; i < _service.Entries.Count; i++)
                {
                    this.lstGraphics.Items.Add(_service.Entries[i]);
                }

                if (previous != null)
                {
                    int idx = this.lstGraphics.Items.IndexOf(previous);
                    if (idx >= 0)
                    {
                        this.lstGraphics.SelectedIndex = idx;
                    }
                }
            }
            finally
            {
                this.lstGraphics.EndUpdate();
                _syncingList = false;
                UpdateButtonStates();
            }
        }

        private void LstGraphics_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateButtonStates();
            if (_syncingList || _service == null) return;

            var entry = this.lstGraphics.SelectedItem as GraphicEntry;
            if (entry != null)
            {
                _service.FlashEntry(entry);
            }
        }

        private void LstGraphics_DoubleClick(object sender, EventArgs e)
        {
            if (_service == null) return;
            var entry = this.lstGraphics.SelectedItem as GraphicEntry;
            if (entry != null)
            {
                _service.ZoomToEntry(entry);
            }
        }

        private void BtnDeleteSelected_Click(object sender, EventArgs e)
        {
            if (_service == null) return;
            var entry = this.lstGraphics.SelectedItem as GraphicEntry;
            if (entry == null) return;

            _service.DeleteEntry(entry);
        }

        private void BtnClearAll_Click(object sender, EventArgs e)
        {
            if (_service == null || _service.Entries.Count == 0) return;

            DialogResult answer = MessageHelper.Ask(
                this,
                "Bạn có chắc muốn xóa tất cả đồ họa đánh dấu tạm thời trên bản đồ không?",
                "Xóa tất cả đồ họa",
                MessageBoxButtons.YesNo);
            if (answer == DialogResult.Yes)
            {
                _service.ClearAll();
            }
        }

        private void UpdateButtonStates()
        {
            bool hasItems = this.lstGraphics.Items.Count > 0;
            bool hasSelection = this.lstGraphics.SelectedItem != null;
            this.btnDeleteSelected.Enabled = hasSelection;
            this.btnClearAll.Enabled = hasItems;
        }

        private void FrmDrawGraphics_FormClosed(object sender, FormClosedEventArgs e)
        {
            if (_service != null)
            {
                _service.GraphicsChanged -= Service_GraphicsChanged;
                _service.GraphicAdded -= Service_GraphicAdded;
            }
        }
    }
}
