"""Thành phần dùng chung cho các spec form."""
from dsl import *

CRS_MAP = "VN-2000 / UTM 48N (EPSG:3405)"


def std_buttons(ok="Áp dụng", cancel="Đóng", ok_note="", ok_result=None, left=(), extra_right=(), cancel_note="Đóng hộp thoại, không áp dụng", ok_w=None):
    right = list(extra_right) + [Btn("btnOk", ok, note=ok_note, result=ok_result, w=ok_w or max(88, 14 + 8 * len(ok))),
                                 Btn("btnCancel", cancel, result="Cancel", note=cancel_note)]
    return Buttons("pnlBtn", right=right, left=list(left))


def lv_rows(rows, checked=True):
    return [(r, checked) for r in rows]
