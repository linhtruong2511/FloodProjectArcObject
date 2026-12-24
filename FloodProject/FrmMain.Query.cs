using System;
using System.Collections.Generic;
using System.Windows.Forms;
using ESRI.ArcGIS.Carto;
using FloodProject.Forms;
using FloodProject.Services;
using FloodProject.Utils;

namespace FloodProject
{
    /// <summary>
    /// Quản lý các cửa sổ truy vấn thuộc tính (UC06.1 / NT-17), truy vấn không gian &amp; kết hợp
    /// (UC06.2 / NT-27, NT-28), bảng kết quả truy vấn và thống kê trường số (UC06.3 / NT-18).
    /// </summary>
    public partial class FrmMain
    {
        private FrmAttributeQuery _attributeQueryForm;
        private FrmSpatialQuery _spatialQueryForm;
        private FrmSpatialQuery _combinedQueryForm;
        private FrmStatistics _statisticsForm;
        private FrmQueryResult _queryResultForm;

        private void InitializeQuery()
        {
            this.mnuQueryAttr.Click += (s, e) => OpenAttributeQueryForm();
            this.mnuQuerySpatial.Click += (s, e) => OpenSpatialQueryForm(isCombined: false);
            this.mnuQueryCombined.Click += (s, e) => OpenSpatialQueryForm(isCombined: true);
            this.mnuStatistics.Click += (s, e) => OpenStatisticsForm();
        }

        private void DisposeQuery()
        {
            CloseAllQueryResults();
            CloseFormSafe(ref _attributeQueryForm);
            CloseFormSafe(ref _spatialQueryForm);
            CloseFormSafe(ref _combinedQueryForm);
            CloseFormSafe(ref _statisticsForm);
        }

        private IFeatureLayer GetPreferredQueryLayer()
        {
            ILayer selected = TocLayerService.GetSelectedLayer(this.axTOCControl1);
            var featureLayer = selected as IFeatureLayer;
            return AttributeTableService.IsValidLayer(featureLayer) ? featureLayer : null;
        }

        private bool EnsureHasQueryableLayer(string caption)
        {
            List<QueryLayerOption> layers = QueryService.GetQueryableLayers(this.axMapControl1.Map);
            if (layers.Count > 0) return true;

            MessageHelper.Info(this, QueryService.NoQueryableLayerMessage, caption);
            return false;
        }

        private void OpenAttributeQueryForm()
        {
            if (_attributeQueryForm != null && !_attributeQueryForm.IsDisposed)
            {
                _attributeQueryForm.RefreshLayerList(GetPreferredQueryLayer());
                BringWindowToFront(_attributeQueryForm);
                return;
            }

            if (!EnsureHasQueryableLayer("Truy vấn theo thuộc tính")) return;

            _attributeQueryForm = new FrmAttributeQuery(
                this.axMapControl1,
                GetPreferredQueryLayer(),
                OnQuerySelectionUpdated,
                ShowQueryResultWindow);
            _attributeQueryForm.FormClosed += (s, e) => _attributeQueryForm = null;
            _attributeQueryForm.Show(this);
        }

        private void OpenSpatialQueryForm(bool isCombined)
        {
            FrmSpatialQuery existing = isCombined ? _combinedQueryForm : _spatialQueryForm;
            if (existing != null && !existing.IsDisposed)
            {
                existing.RefreshLayerList(GetPreferredQueryLayer());
                BringWindowToFront(existing);
                return;
            }

            string caption = isCombined
                ? "Truy vấn kết hợp (thuộc tính + vị trí)"
                : "Truy vấn theo vị trí";
            if (!EnsureHasQueryableLayer(caption)) return;

            var form = FrmSpatialQuery.Create(
                isCombined,
                this.axMapControl1,
                GetPreferredQueryLayer(),
                OnQuerySelectionUpdated,
                ShowQueryResultWindow);

            if (isCombined)
            {
                form.FormClosed += (s, e) => _combinedQueryForm = null;
                _combinedQueryForm = form;
            }
            else
            {
                form.FormClosed += (s, e) => _spatialQueryForm = null;
                _spatialQueryForm = form;
            }

            form.Show(this);
        }

        private void OpenStatisticsForm()
        {
            if (_statisticsForm != null && !_statisticsForm.IsDisposed)
            {
                _statisticsForm.RefreshLayerList(GetPreferredQueryLayer());
                BringWindowToFront(_statisticsForm);
                return;
            }

            if (!EnsureHasQueryableLayer("Thống kê thuộc tính")) return;

            _statisticsForm = new FrmStatistics(this.axMapControl1, GetPreferredQueryLayer());
            _statisticsForm.FormClosed += (s, e) => _statisticsForm = null;
            _statisticsForm.Show(this);
        }

        private void ShowQueryResultWindow(IFeatureLayer layer, List<int> oids, string description)
        {
            if (_queryResultForm != null && !_queryResultForm.IsDisposed)
            {
                _queryResultForm.LoadResults(layer, oids, description);
                BringWindowToFront(_queryResultForm);
                return;
            }

            _queryResultForm = new FrmQueryResult(layer, this.axMapControl1, oids, description);
            _queryResultForm.FormClosed += (s, e) => _queryResultForm = null;
            _queryResultForm.Show(this);
        }

        private void OnQuerySelectionUpdated(QueryExecutionResult result)
        {
            if (result != null && !string.IsNullOrEmpty(result.SummaryText))
            {
                this.slMessage.Text = result.LayerName + " – " + result.SummaryText;
            }

            NotifyAttributeTablesSelectionChanged();
            NotifyQueryFormsSelectionChanged();
        }

        private void RefreshQueryFormsLayerList()
        {
            if (_attributeQueryForm != null && !_attributeQueryForm.IsDisposed)
            {
                _attributeQueryForm.RefreshLayerList();
            }
            if (_spatialQueryForm != null && !_spatialQueryForm.IsDisposed)
            {
                _spatialQueryForm.RefreshLayerList();
            }
            if (_combinedQueryForm != null && !_combinedQueryForm.IsDisposed)
            {
                _combinedQueryForm.RefreshLayerList();
            }
            if (_statisticsForm != null && !_statisticsForm.IsDisposed)
            {
                _statisticsForm.RefreshLayerList();
            }
        }

        private void NotifyQueryFormsSelectionChanged()
        {
            if (_attributeQueryForm != null && !_attributeQueryForm.IsDisposed)
            {
                _attributeQueryForm.NotifySelectionChanged();
            }
            if (_spatialQueryForm != null && !_spatialQueryForm.IsDisposed)
            {
                _spatialQueryForm.NotifySelectionChanged();
            }
            if (_combinedQueryForm != null && !_combinedQueryForm.IsDisposed)
            {
                _combinedQueryForm.NotifySelectionChanged();
            }
            if (_statisticsForm != null && !_statisticsForm.IsDisposed)
            {
                _statisticsForm.NotifySelectionChanged();
            }
        }

        private void CloseQueryResultsForLayer(ILayer layer)
        {
            if (_queryResultForm != null && !_queryResultForm.IsDisposed &&
                ReferenceEquals(_queryResultForm.FeatureLayer, layer))
            {
                CloseFormSafe(ref _queryResultForm);
            }
        }

        private void CloseAllQueryResults()
        {
            CloseFormSafe(ref _queryResultForm);
        }

        private static void BringWindowToFront(Form form)
        {
            if (form == null || form.IsDisposed) return;
            if (form.WindowState == FormWindowState.Minimized)
            {
                form.WindowState = FormWindowState.Normal;
            }
            form.BringToFront();
            form.Activate();
        }

        private static void CloseFormSafe<T>(ref T form) where T : Form
        {
            T current = form;
            form = null;
            if (current != null && !current.IsDisposed)
            {
                current.Close();
            }
        }
    }
}
