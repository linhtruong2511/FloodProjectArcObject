"""Tính AHP thật (power iteration) để số liệu mẫu của FrmTrongSoAHP nhất quán với ma trận."""
RI = [0, 0, 0.58, 0.90, 1.12, 1.24, 1.32, 1.41, 1.45, 1.49]
SCALE = ["1/9", "1/8", "1/7", "1/6", "1/5", "1/4", "1/3", "1/2", "1", "2", "3", "4", "5", "6", "7", "8", "9"]


def val(s):
    if "/" in s:
        a, b = s.split("/")
        return float(a) / float(b)
    return float(s)


def full_matrix(upper):
    n = len(upper)
    m = [[1.0] * n for _ in range(n)]
    for i in range(n):
        for j in range(i + 1, n):
            m[i][j] = val(upper[i][j])
            m[j][i] = 1.0 / m[i][j]
    return m


def ahp(upper):
    m = full_matrix(upper)
    n = len(m)
    w = [1.0 / n] * n
    for _ in range(500):
        v = [sum(m[i][j] * w[j] for j in range(n)) for i in range(n)]
        s = sum(v)
        w = [x / s for x in v]
    aw = [sum(m[i][j] * w[j] for j in range(n)) for i in range(n)]
    lam = sum(aw[i] / w[i] for i in range(n)) / n
    ci = (lam - n) / (n - 1)
    cr = ci / RI[n - 1]
    # cặp mâu thuẫn nhất: lệch lớn nhất giữa aij và wi/wj
    worst, wp = 0.0, (0, 1)
    for i in range(n):
        for j in range(i + 1, n):
            r = m[i][j] / (w[i] / w[j])
            d = max(r, 1.0 / r)
            if d > worst:
                worst, wp = d, (i, j)
    return dict(w=w, lam=lam, ci=ci, ri=RI[n - 1], cr=cr, pair=wp, dev=worst)


def vn(x, d=3):
    return f"{x:.{d}f}".replace(".", ",")
