using System.Drawing;
using System.Windows.Forms;
using FloodProject.Services;

namespace FloodProject.Forms
{
    /// <summary>
    /// Hộp thoại hiển thị thông tin chi tiết của lớp Vector hoặc Raster và cảnh báo lệch CRS (UC03.3 / NT-12).
    /// </summary>
    public partial class FrmLayerInfo : Form
    {
        public FrmLayerInfo()
        {
            InitializeComponent();
            this.lblCrsWarning.Visible = false;
        }

        public FrmLayerInfo(LayerInfoModel info)
            : this()
        {
            if (info == null) return;

            this.grpVector.Visible = !info.IsRaster;
            this.grpRaster.Visible = info.IsRaster;
            this.Text = info.IsRaster ? "Thuộc tính lớp raster" : "Thuộc tính lớp vector";

            int hiddenHeight = info.IsRaster ? this.grpVector.Height : this.grpRaster.Height;
            this.ClientSize = new Size(this.ClientSize.Width, this.ClientSize.Height - hiddenHeight);

            this.txtName.Text = info.Name ?? string.Empty;
            this.txtSource.Text = info.Source ?? string.Empty;

            if (info.IsRaster)
            {
                this.txtRow.Text = info.RowCount ?? string.Empty;
                this.txtCol.Text = info.ColumnCount ?? string.Empty;
                this.txtCellSize.Text = info.CellSize ?? string.Empty;
                this.txtNoData.Text = info.NoDataValue ?? string.Empty;
                this.txtType.Text = info.PixelType ?? string.Empty;
                this.txtUnit.Text = info.SpatialUnit ?? string.Empty;
            }
            else
            {
                this.txtGeometry.Text = info.GeometryType ?? string.Empty;
                this.txtFeatureCount.Text = info.FeatureCount ?? string.Empty;
                this.txtXmin.Text = info.XMin ?? string.Empty;
                this.txtXmax.Text = info.XMax ?? string.Empty;
                this.txtYmin.Text = info.YMin ?? string.Empty;
                this.txtYmax.Text = info.YMax ?? string.Empty;
            }

            this.txtCRS.Text = info.LayerCrs ?? LayerDataService.UnknownCrsLabel;
            this.txtCRSBD.Text = info.MapCrs ?? LayerDataService.UnknownCrsLabel;
            this.lblCrsWarning.Visible = info.HasCrsMismatch;
            if (info.HasCrsMismatch && !string.IsNullOrEmpty(info.CrsWarningMessage))
            {
                this.lblCrsWarning.Text = info.CrsWarningMessage;
            }
        }
    }
}
