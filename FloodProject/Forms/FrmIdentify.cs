using System;
using System.Windows.Forms;
using ESRI.ArcGIS.Carto;
using FloodProject.Services;

namespace FloodProject.Forms
{
    /// <summary>
    /// Cửa sổ xem thông tin đối tượng tại vị trí nhấp chuột trên bản đồ (UC08 / NT-20).
    /// </summary>
    public partial class FrmIdentify : Form
    {
        private IdentifyService _identifyService;
        private IdentifyResult _currentResult;

        public FrmIdentify()
        {
            InitializeComponent();
            InitializeUi();
        }

        public FrmIdentify(IdentifyService identifyService)
        {
            InitializeComponent();
            _identifyService = identifyService;
            InitializeUi();
        }

        public IdentifyScope SelectedScope
        {
            get
            {
                return this.cboScope.SelectedIndex == 0
                    ? IdentifyScope.SelectedLayer
                    : IdentifyScope.AllVisibleLayers;
            }
        }

        public void ShowIdentifyResult(IdentifyResult result)
        {
            ClearCurrentResult();
            _currentResult = result;

            this.tvFeatures.BeginUpdate();
            try
            {
                this.tvFeatures.Nodes.Clear();
                this.dgvAttributes.Rows.Clear();

                if (result == null)
                {
                    this.slResult.Text = "Nhấp chuột lên bản đồ để xem thông tin đối tượng";
                    return;
                }

                TreeNode firstFeatureNode = null;
                for (int i = 0; i < result.Groups.Count; i++)
                {
                    IdentifyLayerGroup group = result.Groups[i];
                    var layerNode = this.tvFeatures.Nodes.Add(
                        string.Format("{0} ({1})", group.LayerName, group.Items.Count));
                    layerNode.Tag = group.Layer;

                    for (int j = 0; j < group.Items.Count; j++)
                    {
                        IdentifyFeatureItem item = group.Items[j];
                        var itemNode = layerNode.Nodes.Add(item.DisplayLabel);
                        itemNode.Tag = item;
                        if (firstFeatureNode == null)
                        {
                            firstFeatureNode = itemNode;
                        }
                    }
                }

                this.tvFeatures.ExpandAll();
                this.slResult.Text = string.IsNullOrWhiteSpace(result.StatusMessage)
                    ? "Sẵn sàng"
                    : result.StatusMessage;

                if (firstFeatureNode != null)
                {
                    this.tvFeatures.SelectedNode = firstFeatureNode;
                    DisplayAttributes(firstFeatureNode.Tag as IdentifyFeatureItem);
                    TryFlash(firstFeatureNode.Tag as IdentifyFeatureItem);
                }
            }
            finally
            {
                this.tvFeatures.EndUpdate();
            }
        }

        public void ClearResults(string statusText = null)
        {
            ClearCurrentResult();
            this.tvFeatures.Nodes.Clear();
            this.dgvAttributes.Rows.Clear();
            this.slResult.Text = string.IsNullOrWhiteSpace(statusText)
                ? "Nhấp chuột lên bản đồ để xem thông tin đối tượng"
                : statusText;
        }

        public void NotifyLayerRemoved(ILayer layer)
        {
            if (layer == null || _currentResult == null) return;

            bool removedAny = false;
            for (int i = _currentResult.Groups.Count - 1; i >= 0; i--)
            {
                if (ReferenceEquals(_currentResult.Groups[i].Layer, layer))
                {
                    _currentResult.Groups[i].Dispose();
                    _currentResult.Groups.RemoveAt(i);
                    removedAny = true;
                }
            }

            if (removedAny)
            {
                if (_currentResult.Groups.Count == 0)
                {
                    ClearResults("Lớp đã được gỡ khỏi bản đồ.");
                }
                else
                {
                    IdentifyResult remaining = _currentResult;
                    _currentResult = null;
                    remaining.StatusMessage = remaining.TotalCount + " đối tượng còn lại";
                    ShowIdentifyResult(remaining);
                }
            }
        }

        private void InitializeUi()
        {
            this.slResult.Text = "Nhấp chuột lên bản đồ để xem thông tin đối tượng";
            this.tvFeatures.AfterSelect += TvFeatures_AfterSelect;
            this.tvFeatures.NodeMouseDoubleClick += TvFeatures_NodeMouseDoubleClick;
            this.FormClosed += FrmIdentify_FormClosed;
        }

        private void TvFeatures_AfterSelect(object sender, TreeViewEventArgs e)
        {
            var item = e.Node != null ? e.Node.Tag as IdentifyFeatureItem : null;
            DisplayAttributes(item);
            TryFlash(item);
        }

        private void TvFeatures_NodeMouseDoubleClick(object sender, TreeNodeMouseClickEventArgs e)
        {
            var item = e.Node != null ? e.Node.Tag as IdentifyFeatureItem : null;
            if (item != null && _identifyService != null && item.Geometry != null)
            {
                _identifyService.FlashGeometry(item.Geometry);
            }
        }

        private void DisplayAttributes(IdentifyFeatureItem item)
        {
            this.dgvAttributes.Rows.Clear();
            if (item == null || item.Attributes == null) return;

            for (int i = 0; i < item.Attributes.Count; i++)
            {
                IdentifyAttributeEntry entry = item.Attributes[i];
                this.dgvAttributes.Rows.Add(entry.FieldName, entry.Value);
            }
        }

        private void TryFlash(IdentifyFeatureItem item)
        {
            if (item == null || !this.chkFlash.Checked || _identifyService == null) return;
            if (item.Geometry != null && !item.Geometry.IsEmpty)
            {
                _identifyService.FlashGeometry(item.Geometry);
            }
        }

        private void ClearCurrentResult()
        {
            if (_currentResult != null)
            {
                _currentResult.Dispose();
                _currentResult = null;
            }
        }

        private void FrmIdentify_FormClosed(object sender, FormClosedEventArgs e)
        {
            ClearCurrentResult();
        }
    }
}
