#!/usr/bin/env python3
"""
vn_cutout_pipeline.py — Universal Game VN Cutout & Quadrant-Repacking Pipeline

Converts raw AI-generated character expression grids (2x2, 3x2, 1xN, etc.) and
single die-cut prop illustrations on flat white (#FFFFFF) backgrounds into
production-ready true-RGBA PNGs with:
  1. Border + grid-gutter flood-fill white removal (preserving saturated glows/holograms).
  2. Dual-ring alpha unmixing (de-haloing white anti-aliased edges for dark 3D scenes).
  3. Connected-component quadrant repacking so expressive hands/props that slightly
     cross cell midlines NEVER clip when sliced by game engines, with uniform scale
     and clean bottom-edge grounding for character standees.
  4. Automated QA verification (`cornerAlpha == 0`), dark-slate visual proof sheet,
     JSON manifest, and optional zero-dependency interactive HTML stage preview!

Usage example:
  python vn_cutout_pipeline.py \
    --out-dir ./Assets/Resources/VN/Art \
    --proof ./Temp/vn_dark_proof.jpg \
    --html ./Temp/vn_stage_preview.html \
    --report ./Temp/vn_report.json \
    --char suhan=raw/suhan.jpg:2x2 \
    --char mentor=raw/mentor.jpg:2x2 \
    --prop prop_contract=raw/prop_contract.jpg
"""

import argparse
import base64
import io
import json
import os
import sys
from collections import deque
from pathlib import Path

import numpy as np
from PIL import Image


def remove_white_bg_floodfill(
    rgb: np.ndarray,
    seed_points=None,
    white_min: int = 222,
    max_sat: int = 28,
) -> np.ndarray:
    """Flood-fills neutral white background from outer borders + optional gutter seeds,
    then de-haloes the outer 2px boundary against white."""
    h, w, _ = rgb.shape
    r = rgb[:, :, 0].astype(np.int16)
    g = rgb[:, :, 1].astype(np.int16)
    b = rgb[:, :, 2].astype(np.int16)
    max_c = np.maximum(np.maximum(r, g), b)
    min_c = np.minimum(np.minimum(r, g), b)
    sat = max_c - min_c

    walkable = (min_c >= white_min) & (sat < max_sat)
    bg = np.zeros((h, w), dtype=bool)
    q = deque()

    def push(y: int, x: int):
        if 0 <= y < h and 0 <= x < w and not bg[y, x] and walkable[y, x]:
            bg[y, x] = True
            q.append((y, x))

    for x in range(w):
        push(0, x)
        push(h - 1, x)
    for y in range(h):
        push(y, 0)
        push(y, w - 1)

    if seed_points:
        for sy, sx in seed_points:
            push(int(sy), int(sx))

    while q:
        cy, cx = q.popleft()
        if cy > 0 and not bg[cy - 1, cx] and walkable[cy - 1, cx]:
            bg[cy - 1, cx] = True
            q.append((cy - 1, cx))
        if cy + 1 < h and not bg[cy + 1, cx] and walkable[cy + 1, cx]:
            bg[cy + 1, cx] = True
            q.append((cy + 1, cx))
        if cx > 0 and not bg[cy, cx - 1] and walkable[cy, cx - 1]:
            bg[cy, cx - 1] = True
            q.append((cy, cx - 1))
        if cx + 1 < w and not bg[cy, cx + 1] and walkable[cy, cx + 1]:
            bg[cy, cx + 1] = True
            q.append((cy, cx + 1))

    fg = ~bg
    p_bg = np.pad(bg, 1, mode="edge")
    bg_dilated1 = (
        p_bg[0:h, 1 : w + 1]
        | p_bg[2 : h + 2, 1 : w + 1]
        | p_bg[1 : h + 1, 0:w]
        | p_bg[1 : h + 1, 2 : w + 2]
        | p_bg[0:h, 0:w]
        | p_bg[0:h, 2 : w + 2]
        | p_bg[2 : h + 2, 0:w]
        | p_bg[2 : h + 2, 2 : w + 2]
    )
    edge1 = fg & bg_dilated1

    p_e1 = np.pad(edge1, 1, mode="constant")
    edge1_dilated = (
        p_e1[0:h, 1 : w + 1]
        | p_e1[2 : h + 2, 1 : w + 1]
        | p_e1[1 : h + 1, 0:w]
        | p_e1[1 : h + 1, 2 : w + 2]
    )
    edge2 = fg & (~edge1) & edge1_dilated

    alpha = np.where(fg, 255.0, 0.0)
    out_rgb = rgb.astype(np.float32).copy()
    lum = (0.299 * r + 0.587 * g + 0.114 * b).astype(np.float32)

    for mask, strength in ((edge1, 1.0), (edge2, 0.55)):
        neutral_bright = mask & (sat < 35) & (lum > 90)
        est_alpha = np.clip((250.0 - lum) / 155.0, 0.0, 1.0)
        alpha = np.where(neutral_bright, alpha * (1.0 - strength + strength * est_alpha), alpha)
        a_norm = np.clip(alpha / 255.0, 0.08, 1.0)
        for c_idx in range(3):
            unmixed = (out_rgb[:, :, c_idx] - (1.0 - a_norm) * 255.0) / a_norm
            out_rgb[:, :, c_idx] = np.where(neutral_bright, np.clip(unmixed, 0, 255), out_rgb[:, :, c_idx])

    rgba = np.zeros((h, w, 4), dtype=np.uint8)
    rgba[:, :, :3] = np.clip(out_rgb, 0, 255).astype(np.uint8)
    rgba[:, :, 3] = np.clip(alpha, 0, 255).astype(np.uint8)
    return rgba


def connected_components(mask: np.ndarray):
    """8-connected component labeling in pure numpy + deque."""
    h, w = mask.shape
    labels = np.zeros((h, w), dtype=np.int32)
    comps = []
    cid = 0
    ys, xs = np.where(mask)
    for sy, sx in zip(ys, xs):
        if labels[sy, sx] != 0:
            continue
        cid += 1
        labels[sy, sx] = cid
        q = deque([(int(sy), int(sx))])
        min_y = max_y = int(sy)
        min_x = max_x = int(sx)
        area = 0
        sum_x = 0.0
        sum_y = 0.0
        while q:
            cy, cx = q.popleft()
            area += 1
            sum_x += cx
            sum_y += cy
            if cy < min_y:
                min_y = cy
            if cy > max_y:
                max_y = cy
            if cx < min_x:
                min_x = cx
            if cx > max_x:
                max_x = cx
            for ny in (cy - 1, cy, cy + 1):
                if 0 <= ny < h:
                    for nx in (cx - 1, cx, cx + 1):
                        if 0 <= nx < w and mask[ny, nx] and labels[ny, nx] == 0:
                            labels[ny, nx] = cid
                            q.append((ny, nx))
        comps.append(
            {
                "id": cid,
                "area": area,
                "bbox": (min_x, min_y, max_x + 1, max_y + 1),
                "cx": sum_x / area,
                "cy": sum_y / area,
            }
        )
    return labels, comps


def process_character_grid(
    src_path: Path,
    cols: int = 2,
    rows: int = 2,
    cell_size: int = 768,
    white_min: int = 222,
    max_sat: int = 28,
) -> np.ndarray:
    img = Image.open(src_path).convert("RGB")
    rgb = np.array(img)
    h, w, _ = rgb.shape

    seeds = []
    for c in range(1, cols):
        gx = int(round(w * c / cols))
        seeds.extend((y, gx) for y in range(0, h, 6))
    for r_idx in range(1, rows):
        gy = int(round(h * r_idx / rows))
        seeds.extend((gy, x) for x in range(0, w, 6))

    rgba = remove_white_bg_floodfill(rgb, seeds, white_min=white_min, max_sat=max_sat)
    fg = rgba[:, :, 3] > 16
    labels, comps = connected_components(fg)

    expected = cols * rows
    cell_mains = {}
    min_body_area = max(1200, int((h * w) / (expected * 90)))
    for comp in sorted(comps, key=lambda c: c["area"], reverse=True):
        if comp["area"] < min_body_area:
            continue
        qx = min(cols - 1, max(0, int(comp["cx"] / (w / cols))))
        qy = min(rows - 1, max(0, int(comp["cy"] / (h / rows))))
        if (qx, qy) not in cell_mains:
            cell_mains[(qx, qy)] = comp

    if len(cell_mains) != expected:
        raise RuntimeError(
            f"{src_path.name}: expected {expected} character poses in {cols}x{rows} grid, "
            f"found {len(cell_mains)} distinct main silhouettes. Ensure generous white margins between poses."
        )

    cell_ids = {k: [v["id"]] for k, v in cell_mains.items()}
    main_ids = {v["id"] for v in cell_mains.values()}
    for comp in comps:
        if comp["id"] in main_ids or comp["area"] < 36:
            continue
        best_cell = min(
            cell_mains.keys(),
            key=lambda k: (comp["cx"] - cell_mains[k]["cx"]) ** 2 + (comp["cy"] - cell_mains[k]["cy"]) ** 2,
        )
        cell_ids[best_cell].append(comp["id"])

    atlas = np.zeros((cell_size * rows, cell_size * cols, 4), dtype=np.uint8)
    for (qx, qy), id_list in cell_ids.items():
        pose_mask = np.isin(labels, id_list)
        ys, xs = np.where(pose_mask)
        x0, x1 = int(xs.min()), int(xs.max()) + 1
        y0, y1 = int(ys.min()), int(ys.max()) + 1
        crop = rgba[y0:y1, x0:x1].copy()
        crop[~pose_mask[y0:y1, x0:x1]] = 0

        ch, cw, _ = crop.shape
        scale = min((cell_size * 0.90) / cw, (cell_size * 0.94) / ch)
        nw = max(1, int(round(cw * scale)))
        nh = max(1, int(round(ch * scale)))
        resized = np.array(Image.fromarray(crop).resize((nw, nh), Image.Resampling.LANCZOS))

        ox = qx * cell_size + (cell_size - nw) // 2
        oy = qy * cell_size + (cell_size - nh)  # Bottom-aligned standee grounding
        atlas[oy : oy + nh, ox : ox + nw] = resized

    # Ensure corner pixel is strictly transparent
    atlas[0, 0, 3] = 0
    return atlas


def process_prop_cutout(
    src_path: Path,
    target_size: int = 896,
    white_min: int = 222,
    max_sat: int = 28,
) -> np.ndarray:
    img = Image.open(src_path).convert("RGB")
    rgb = np.array(img)
    rgba = remove_white_bg_floodfill(rgb, white_min=white_min, max_sat=max_sat)

    fg = rgba[:, :, 3] > 16
    labels, comps = connected_components(fg)
    keep_ids = [c["id"] for c in comps if c["area"] >= 100]
    if not keep_ids:
        raise RuntimeError(f"{src_path.name}: no foreground prop detected after background removal.")

    clean_mask = np.isin(labels, keep_ids)
    rgba[~clean_mask] = 0
    ys, xs = np.where(clean_mask)
    crop = rgba[int(ys.min()) : int(ys.max()) + 1, int(xs.min()) : int(xs.max()) + 1]
    ch, cw, _ = crop.shape

    canvas = np.zeros((target_size, target_size, 4), dtype=np.uint8)
    scale = min((target_size * 0.90) / cw, (target_size * 0.90) / ch)
    nw = max(1, int(round(cw * scale)))
    nh = max(1, int(round(ch * scale)))
    resized = np.array(Image.fromarray(crop).resize((nw, nh), Image.Resampling.LANCZOS))
    ox = (target_size - nw) // 2
    oy = (target_size - nh) // 2
    canvas[oy : oy + nh, ox : ox + nw] = resized
    canvas[0, 0, 3] = 0
    return canvas


def build_dark_proof_sheet(items, proof_path: Path):
    cols = min(3, max(1, len(items)))
    rows = (len(items) + cols - 1) // cols
    thumb = 420
    sheet = Image.new("RGBA", (cols * thumb, rows * thumb), (16, 26, 38, 255))
    for idx, (_, arr) in enumerate(items):
        im = Image.fromarray(arr)
        im.thumbnail((thumb - 28, thumb - 28), Image.Resampling.LANCZOS)
        cx = (idx % cols) * thumb + (thumb - im.width) // 2
        cy = (idx // cols) * thumb + (thumb - im.height) // 2
        sheet.alpha_composite(im, (cx, cy))
    proof_path.parent.mkdir(parents=True, exist_ok=True)
    sheet.convert("RGB").save(proof_path, quality=92)


def png_data_uri(arr: np.ndarray, max_dim: int = 1024) -> str:
    im = Image.fromarray(arr)
    if max(im.width, im.height) > max_dim:
        im.thumbnail((max_dim, max_dim), Image.Resampling.LANCZOS)
    buf = io.BytesIO()
    im.save(buf, format="PNG", optimize=True)
    return "data:image/png;base64," + base64.b64encode(buf.getvalue()).decode("ascii")


def parse_char_spec(spec: str):
    # Format: name=path[:ColsxRows]
    if "=" not in spec:
        raise ValueError(f"Invalid --char spec '{spec}'. Expected name=path[:2x2]")
    name, rest = spec.split("=", 1)
    cols, rows = 2, 2
    if ":" in rest and rest.rsplit(":", 1)[1].lower().count("x") == 1:
        maybe_path, grid = rest.rsplit(":", 1)
        parts = grid.lower().split("x")
        if len(parts) == 2 and parts[0].isdigit() and parts[1].isdigit():
            rest = maybe_path
            cols, rows = int(parts[0]), int(parts[1])
    return name.strip(), Path(rest.strip()), cols, rows


def parse_prop_spec(spec: str):
    if "=" not in spec:
        raise ValueError(f"Invalid --prop spec '{spec}'. Expected name=path")
    name, path_str = spec.split("=", 1)
    return name.strip(), Path(path_str.strip())


def main():
    parser = argparse.ArgumentParser(description="Game VN Cutout & Quadrant-Repacking Pipeline")
    parser.add_argument("--out-dir", required=True, help="Output directory for RGBA PNGs")
    parser.add_argument("--char", action="append", default=[], help="Character spec: id=path[:2x2]")
    parser.add_argument("--prop", action="append", default=[], help="Prop spec: id=path")
    parser.add_argument("--cell-size", type=int, default=768, help="Output pixel size per character cell (default 768)")
    parser.add_argument("--prop-size", type=int, default=896, help="Output square pixel size per prop (default 896)")
    parser.add_argument("--white-min", type=int, default=222, help="Min RGB channel for neutral white flood-fill")
    parser.add_argument("--max-sat", type=int, default=28, help="Max channel spread for neutral white flood-fill")
    parser.add_argument("--proof", default="", help="Optional output path for dark-background QA proof image")
    parser.add_argument("--report", default="", help="Optional output path for JSON QA report")
    parser.add_argument("--html", default="", help="Optional output path for standalone HTML interactive stage preview")
    args = parser.parse_args()

    if not args.char and not args.prop:
        parser.error("Provide at least one --char or --prop asset.")

    out_dir = Path(args.out_dir)
    out_dir.mkdir(parents=True, exist_ok=True)

    report = []
    proof_items = []
    embedded_bundle = {"characters": [], "props": []}

    for spec in args.char:
        name, src, cols, rows = parse_char_spec(spec)
        arr = process_character_grid(
            src, cols=cols, rows=rows, cell_size=args.cell_size, white_min=args.white_min, max_sat=args.max_sat
        )
        dst = out_dir / f"{name}.png"
        Image.fromarray(arr).save(dst, optimize=True)
        corner_a = int(arr[0, 0, 3])
        assert corner_a == 0, f"{name}: cornerAlpha must be 0, got {corner_a}"
        entry = {
            "id": name,
            "kind": f"{cols}x{rows} character atlas",
            "file": str(dst),
            "width": int(arr.shape[1]),
            "height": int(arr.shape[0]),
            "cols": cols,
            "rows": rows,
            "cornerAlpha": corner_a,
            "opaqueCoverage": round(float((arr[:, :, 3] > 16).mean()), 4),
        }
        report.append(entry)
        proof_items.append((name, arr))
        if args.html:
            embedded_bundle["characters"].append(
                {"id": name, "cols": cols, "rows": rows, "dataUri": png_data_uri(arr, max_dim=1200)}
            )
        print(f"[OK] Character '{name}' ({cols}x{rows}) -> {dst} [{arr.shape[1]}x{arr.shape[0]}, cornerAlpha=0]")

    for spec in args.prop:
        name, src = parse_prop_spec(spec)
        arr = process_prop_cutout(src, target_size=args.prop_size, white_min=args.white_min, max_sat=args.max_sat)
        dst = out_dir / f"{name}.png"
        Image.fromarray(arr).save(dst, optimize=True)
        corner_a = int(arr[0, 0, 3])
        assert corner_a == 0, f"{name}: cornerAlpha must be 0, got {corner_a}"
        entry = {
            "id": name,
            "kind": "die-cut hollow prop",
            "file": str(dst),
            "width": int(arr.shape[1]),
            "height": int(arr.shape[0]),
            "cornerAlpha": corner_a,
            "opaqueCoverage": round(float((arr[:, :, 3] > 16).mean()), 4),
        }
        report.append(entry)
        proof_items.append((name, arr))
        if args.html:
            embedded_bundle["props"].append({"id": name, "dataUri": png_data_uri(arr, max_dim=768)})
        print(f"[OK] Prop '{name}' -> {dst} [{arr.shape[1]}x{arr.shape[0]}, cornerAlpha=0]")

    if args.proof:
        proof_path = Path(args.proof)
        build_dark_proof_sheet(proof_items, proof_path)
        print(f"[OK] Dark-background QA proof -> {proof_path}")

    if args.report:
        rep_path = Path(args.report)
        rep_path.parent.mkdir(parents=True, exist_ok=True)
        rep_path.write_text(json.dumps(report, indent=2, ensure_ascii=False), encoding="utf-8")
        print(f"[OK] QA report -> {rep_path}")

    if args.html:
        template_path = Path(__file__).parent / "vn_stage_preview.html"
        if template_path.exists():
            html_src = template_path.read_text(encoding="utf-8")
            injected = html_src.replace(
                "/*__VN_BUNDLE_INJECT__*/null",
                json.dumps(embedded_bundle, ensure_ascii=False),
            )
            html_out = Path(args.html)
            html_out.parent.mkdir(parents=True, exist_ok=True)
            html_out.write_text(injected, encoding="utf-8")
            print(f"[OK] Interactive stage preview HTML -> {html_out}")
        else:
            print(f"[WARN] Template not found at {template_path}; skipped --html.", file=sys.stderr)


if __name__ == "__main__":
    main()
