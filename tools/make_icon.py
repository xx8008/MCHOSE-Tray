"""Generates the application icon (assets/app.ico and assets/app.png):
a glowing neon mouse with wireless signal arcs. Requires Pillow.
Usage: python tools/make_icon.py
"""
from pathlib import Path
from PIL import Image, ImageDraw, ImageFilter

SS = 4                      # supersampling factor
BASE = 256
OUT = Path(__file__).resolve().parent.parent / "assets" / "app.ico"

CYAN = (0, 245, 212, 255)
BLUE = (59, 130, 246, 255)
VIOLET = (139, 92, 246, 255)
MAGENTA = (236, 72, 153, 255)


def add_glow(base: Image.Image, draw_fn, blur_radius: float, alpha_scale: float = 1.0) -> None:
    """Renders neon strokes onto a separate layer, blurs it, and composites it onto base."""
    layer = Image.new("RGBA", base.size, (0, 0, 0, 0))
    draw_fn(ImageDraw.Draw(layer))
    glow = layer.filter(ImageFilter.GaussianBlur(radius=blur_radius))
    if alpha_scale < 1.0:
        r, g, b, a = glow.split()
        a = a.point(lambda p: int(p * alpha_scale))
        glow = Image.merge("RGBA", (r, g, b, a))
    base.alpha_composite(glow)
    base.alpha_composite(layer)


def draw(size: int) -> Image.Image:
    s = size * SS
    img = Image.new("RGBA", (s, s), (0, 0, 0, 0))
    d = ImageDraw.Draw(img)

    # Dark obsidian rounded-square tile with subtle inner border.
    radius = s * 0.22
    d.rounded_rectangle((0, 0, s - 1, s - 1), radius=radius, fill=(10, 14, 24, 255))
    border_w = max(SS, round(s * 0.018))
    d.rounded_rectangle((border_w, border_w, s - 1 - border_w, s - 1 - border_w),
                        radius=radius - border_w, outline=(36, 52, 84, 255), width=border_w)

    # Subtle ambient radial glow behind the mouse.
    ambient = Image.new("RGBA", (s, s), (0, 0, 0, 0))
    ad = ImageDraw.Draw(ambient)
    ad.ellipse((s * 0.14, s * 0.18, s * 0.72, s * 0.86), fill=(0, 245, 212, 42))
    ad.ellipse((s * 0.44, s * 0.10, s * 0.90, s * 0.56), fill=(139, 92, 246, 48))
    ambient = ambient.filter(ImageFilter.GaussianBlur(radius=s * 0.12))
    img.alpha_composite(ambient)

    # Mouse geometry (shifted slightly left/down to leave room for top-right signal arcs).
    mw = s * 0.38
    mh = s * 0.60
    mx0 = s * 0.20
    my0 = s * 0.26
    mx1 = mx0 + mw
    my1 = my0 + mh
    m_rad = mw * 0.48
    stroke = max(SS * 1.2, round(s * 0.038))
    cx = (mx0 + mx1) / 2

    # Dark mouse body fill so it stands out cleanly against the ambient glow.
    d.rounded_rectangle((mx0, my0, mx1, my1), radius=m_rad, fill=(14, 20, 34, 245))

    def draw_mouse_neon(gd: ImageDraw.ImageDraw) -> None:
        # Neon cyan mouse outline.
        gd.rounded_rectangle((mx0, my0, mx1, my1), radius=m_rad, outline=CYAN, width=round(stroke))

        # Button divider line (top to scroll wheel + subtle horizontal split).
        split_y = my0 + mh * 0.36
        gd.line((cx, my0 + stroke * 0.6, cx, split_y), fill=BLUE, width=max(SS, round(stroke * 0.65)))
        gd.line((mx0 + stroke * 0.8, split_y, mx1 - stroke * 0.8, split_y),
                fill=(59, 130, 246, 170), width=max(SS, round(stroke * 0.45)))

        # Glowing scroll wheel pill.
        ww = stroke * 1.15
        wh = mh * 0.17
        wy0 = my0 + mh * 0.12
        gd.rounded_rectangle((cx - ww, wy0, cx + ww, wy0 + wh), radius=ww, fill=CYAN)

        # Bottom neon accent arc (violet/magenta RGB strip).
        pad = stroke * 1.6
        gd.arc((mx0 + pad, my1 - mw * 0.72, mx1 - pad, my1 - pad * 0.6),
               start=22, end=158, fill=MAGENTA, width=max(SS, round(stroke * 0.75)))

    add_glow(img, draw_mouse_neon, blur_radius=max(2.0, s * 0.032), alpha_scale=0.85)

    # Wireless signal arcs radiating from top-right of the mouse.
    origin_x = mx1 - mw * 0.14
    origin_y = my0 + mh * 0.12
    arc_w = max(SS, round(stroke * 0.85))

    def draw_signal(gd: ImageDraw.ImageDraw) -> None:
        radii_colors = [
            (s * 0.11, CYAN),
            (s * 0.20, VIOLET),
            (s * 0.29, MAGENTA),
        ]
        for r, col in radii_colors:
            gd.arc((origin_x - r, origin_y - r, origin_x + r, origin_y + r),
                   start=-78, end=-8, fill=col, width=arc_w)

    add_glow(img, draw_signal, blur_radius=max(2.0, s * 0.030), alpha_scale=0.90)

    return img.resize((size, size), Image.LANCZOS)


def main() -> None:
    OUT.parent.mkdir(parents=True, exist_ok=True)
    sizes = [16, 20, 24, 32, 40, 48, 64, 128, 256]
    big = draw(BASE)
    big.save(OUT, sizes=[(n, n) for n in sizes],
             append_images=[draw(n) for n in sizes if n != BASE])
    big.save(OUT.with_suffix(".png"))
    print(f"written {OUT}")


if __name__ == "__main__":
    main()
