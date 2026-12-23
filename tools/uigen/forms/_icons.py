"""Gán icon (thư mục Icons của ArcGIS Desktop, bản 32 px) cho các nút trên thanh công cụ."""

ICONS = {
    # thanh điều hướng (toolNav)
    "tbMoi": "MapNew", "tbMo": "MapOpen", "tbLuu": "GenericSave",
    "tbPhongTo": "ZoomInTool", "tbThuNho": "ZoomOutTool", "tbPan": "PanTool", "tbToanCanh": "ZoomFullExtent",
    "tbPhongToiLop": "SelectionZoomToSelected", "tbQuayLai": "LayoutZoomPreviousExtent", "tbTienToi": "LayoutZoomNextExtent",
    "tbIdentify": "IdentifyTool", "tbDoDac": "MeasureTool", "tbVeDoHoa": "ElementPolygon",
    "tbChon": "SelectionSelectTool", "tbThemDL": "AddContent", "tbTongQuan": "GenericExtent",
    # thanh biên tập (toolEdit)
    "tbBatDauBT": "EditingStartEditing", "tbLuuBT": "EditingSaveEdits", "tbKetThucBT": "EditingStopEditing", "tbHuyBT": "GenericDeleteBlack",
    "tbUndo": "EditUndo", "tbRedo": "EditRedo",
    "tbTaoDiem": "EditingPointTool", "tbTaoDuong": "EditingLineTool", "tbTaoVung": "EditingPolygonTool",
    "tbChonDT": "EditingEditTool", "tbDiChuyen": "LocationMoveTo", "tbSuaDinh": "EditingEditVertices", "tbXoaDT": "GenericDeleteRed",
    "tbPhepToan": "EditingBuffer",
    # thanh trang in (toolLayout)
    "tbThietLapTrang": "PageAndPrintSetup", "tbTieuDe": "Title", "tbChuGiai": "Legend", "tbThuocTyLe": "ScaleBar",
    "tbMuiTenBac": "NorthArrow", "tbXuatBanDo": "LayerExportToFile",
    # bảng thuộc tính (toolBang)
    "tbChonTatCa": "SelectionSelectAll", "tbBoChon": "SelectionClearSelected",
    "tbThemTruong": "GenericAddGreen", "tbXoaTruong": "GenericDeleteRed", "tbTinhHinhHoc": "GenericCalculator",
    "tbSuaForm": "AttributesWindow", "tbHuy": "EditUndo", "tbXuat": "ExcelXLSFile",
    # quản lý tiêu chí (toolTieuChi)
    "tbThem": "GenericAddGreen", "tbSua": "GenericProperties", "tbXoa": "GenericDeleteRed",
    "tbMoiTruong": "GenericOptions", "tbTrongSo": "GenericCalculator", "tbMoKB": "GenericOpen", "tbLuuKB": "GenericSave",
}
# trong bảng thuộc tính, "tbPhongTo" là "Phóng tới chọn" và "tbLuu" là "Lưu thay đổi"
LOCAL = {"toolBang": {"tbPhongTo": "SelectionZoomToSelected", "tbLuu": "EditingSaveEdits"}}


def apply(tool, mode):
    """mode: 'image' (chỉ icon, có tooltip) hoặc 'both' (icon + chữ)."""
    tool.p["mode"] = mode
    local = LOCAL.get(tool.name, {})
    for it in tool.p["items"]:
        if it == "-":
            continue
        name = it.name
        if name in local or name in ICONS:
            it.p["icon"] = local.get(name, ICONS.get(name))
    return tool
