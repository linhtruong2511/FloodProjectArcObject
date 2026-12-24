using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using ESRI.ArcGIS.Carto;
using FloodProject.Services;
using FloodProject.Utils;

namespace FloodProject.Forms
{
    public partial class FrmStartEditing : Form
    {
        private readonly List<EditWorkspaceOption> _workspaces;
        private bool _populatingLayers;

        public FrmStartEditing()
        {
            InitializeComponent();
            _workspaces = new List<EditWorkspaceOption>();
            InitializeBehavior();
        }

        public FrmStartEditing(List<EditWorkspaceOption> workspaces)
        {
            InitializeComponent();
            _workspaces = workspaces ?? new List<EditWorkspaceOption>();
            InitializeBehavior();
        }

        public EditWorkspaceOption SelectedWorkspace { get; private set; }
        public List<IFeatureLayer> SelectedLayers { get; private set; } = new List<IFeatureLayer>();

        private void InitializeBehavior()
        {
            this.cboWorkspace.Items.Clear();
            this.lvLayers.Items.Clear();

            this.cboWorkspace.SelectedIndexChanged += (s, e) => PopulateLayersForSelectedWorkspace();
            this.lvLayers.ItemCheck += LvLayers_ItemCheck;
            this.FormClosing += FrmStartEditing_FormClosing;

            foreach (EditWorkspaceOption ws in _workspaces)
            {
                this.cboWorkspace.Items.Add(ws);
            }

            if (this.cboWorkspace.Items.Count > 0)
            {
                this.cboWorkspace.SelectedIndex = 0;
            }
            else
            {
                this.btnOk.Enabled = false;
            }
        }

        private void PopulateLayersForSelectedWorkspace()
        {
            _populatingLayers = true;
            try
            {
                this.lvLayers.Items.Clear();
                var ws = this.cboWorkspace.SelectedItem as EditWorkspaceOption;
                if (ws == null)
                {
                    this.btnOk.Enabled = false;
                    return;
                }

                bool hasAnyEditable = false;
                foreach (EditableLayerCandidate candidate in ws.Layers)
                {
                    var item = new ListViewItem(new[]
                    {
                        candidate.DisplayName,
                        candidate.GeometryTypeLabel,
                        candidate.StatusText
                    })
                    {
                        Tag = candidate,
                        Checked = candidate.CanEdit && candidate.IsCheckedDefault
                    };

                    if (!candidate.CanEdit)
                    {
                        item.ForeColor = Color.Gray;
                    }
                    else
                    {
                        hasAnyEditable = true;
                    }

                    this.lvLayers.Items.Add(item);
                }

                this.btnOk.Enabled = hasAnyEditable;
            }
            finally
            {
                _populatingLayers = false;
            }
        }

        private void LvLayers_ItemCheck(object sender, ItemCheckEventArgs e)
        {
            if (_populatingLayers) return;

            var item = this.lvLayers.Items[e.Index];
            var candidate = item.Tag as EditableLayerCandidate;
            if (candidate == null || !candidate.CanEdit)
            {
                e.NewValue = CheckState.Unchecked;
            }
        }

        private void FrmStartEditing_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (this.DialogResult != DialogResult.OK) return;

            var ws = this.cboWorkspace.SelectedItem as EditWorkspaceOption;
            if (ws == null)
            {
                MessageHelper.Warn(this, "Vui lòng chọn Workspace hợp lệ.", "Bắt đầu biên tập");
                e.Cancel = true;
                return;
            }

            var checkedLayers = new List<IFeatureLayer>();
            foreach (ListViewItem item in this.lvLayers.Items)
            {
                if (!item.Checked) continue;
                var candidate = item.Tag as EditableLayerCandidate;
                if (candidate != null && candidate.CanEdit && candidate.Layer != null)
                {
                    checkedLayers.Add(candidate.Layer);
                }
            }

            if (checkedLayers.Count == 0)
            {
                MessageHelper.Warn(this, "Vui lòng chọn ít nhất một lớp có thể ghi để bắt đầu biên tập.", "Bắt đầu biên tập");
                e.Cancel = true;
                return;
            }

            SelectedWorkspace = ws;
            SelectedLayers = checkedLayers;
        }
    }
}
