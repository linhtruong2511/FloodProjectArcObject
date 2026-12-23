"""Kiểm tra mọi use case / use case con / chức năng NT-RQ trong SRS đều có form phủ (covers).

Chạy: python tools/uigen/check_coverage.py   (mã thoát 1 nếu còn thiếu)
"""
import sys
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parent))
sys.stdout.reconfigure(encoding="utf-8")
import srs  # noqa: E402


def load_specs():
    import importlib
    import pkgutil
    import forms
    specs = []
    for m in pkgutil.iter_modules(forms.__path__):
        mod = importlib.import_module(f"forms.{m.name}")
        specs.extend(getattr(mod, "SPECS", []))
    return specs


def covered(specs):
    cov = set()
    for s in specs:
        cov.update(s.covers)
    return cov


def check(specs=None):
    specs = load_specs() if specs is None else specs
    units, functions, _, _ = srs.expected()
    cov = covered(specs)
    # UC đơn vị: UC05.2 cũng được tính phủ nếu form khai "UC05" (cả UC) – không cho phép: yêu cầu khai chi tiết.
    miss_units = sorted(u for u in units if u not in cov)
    miss_funcs = sorted(f for f in functions if f not in cov)
    unknown = sorted(c for c in cov if c not in units and c not in functions)
    return units, functions, miss_units, miss_funcs, unknown


def main():
    units, functions, miss_units, miss_funcs, unknown = check()
    print(f"SRS: {len(units)} đơn vị use case, {len(functions)} chức năng NT/RQ")
    if miss_units:
        print(f"THIẾU {len(miss_units)} use case: {', '.join(miss_units)}")
    if miss_funcs:
        print(f"THIẾU {len(miss_funcs)} chức năng: {', '.join(miss_funcs)}")
    if unknown:
        print(f"covers không có trong SRS: {', '.join(unknown)}")
    if miss_units or miss_funcs or unknown:
        return 1
    print("OK: phủ đủ toàn bộ use case và chức năng.")
    return 0


if __name__ == "__main__":
    sys.exit(main())
