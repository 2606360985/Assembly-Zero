---
name: game-vn-studio
description: >-
  Designs, generates art for, and implements dynamic in-world Visual Novel (VN) story modules for games (Unity, Godot, Web/React, Phaser, Unreal). Produces true-alpha 2.5D cutout character standees with graphic offset silhouettes, die-cut hollow prop illustrations, dual-mode seamless stages (live zoomed game camera + non-blocking side-comms banter), high-conflict scripts, and tactile prop micro-games. Activate whenever the user asks to add, overhaul, polish, or generate art/UI for game VN dialogue, story cut-ins, character portraits (立绘/抠图), narrative overlays, or complains that existing game dialogue feels flat, disconnected, or like a PowerPoint slide.
---

# Game VN Studio — Dynamic In-World Visual Novel Art & Stage System

A game's VN layer must feel **alive inside the game world**, never bolted on like a static corporate slideshow. Characters are **true-alpha cutouts standing stereoscopically over the live game viewport**, paired with **angled die-cut hollow props**, **kinetic spring motion**, **real dramatic friction**, and **tactile micro-interactions** wired into authoritative game state.

Paths below (`scripts/...`, `references/...`) are relative to this skill's directory. Never ship VN art or UI you have not visually inspected over a dark background and in-context over the game view.

---

## 0. First Principles: Kill the "PowerPoint Disconnect"

Before writing prompts or UI code, enforce these five non-negotiable laws:

1. **Zero Opaque Fullscreen Wallpapers:** Never cover a live 3D/2D game world with a 100% opaque static 16:9 CG image during in-game narrative. Keep `>= 65%` of the viewport transparent to the real game scene: pan/zoom the game camera onto the relevant object/station, boost bokeh Depth-of-Field + edge vignette, fade competing HUD panels (`CanvasGroup.alpha = 0`), and ground character waists with a soft bottom-only vertical gradient (`y: 0..0.36`).
2. **2.5D Stereoscopic Standees, Not Flat Stickers:** Render every character cutout as a **3-layer stack**:
   - **Back:** Vibrant solid-color graphic silhouette offset `14–16 px` outward & tilted `~2°` (*Persona 5* / *Zenless Zone Zero* style).
   - **Mid:** Dark drop-shadow silhouette (`rgba(4, 10, 18, 0.80)`) offset `8–12 px` down-inward for crisp separation against bright floors.
   - **Front:** Crisp RGBA character cutout with bottom-center pivot `(0.5, 0)` for spring hops, idle breathing, and active/listener hierarchy.
3. **Die-Cut Hollow Props Over Info Boxes:** Replace static text walls and rectangular item icons with **tilted, transparent-alpha die-cut prop illustrations** popping into center stage (`x: 0.30..0.70`), leaving left/right character faces 100% unobstructed.
4. **Dual-Mode Seamless Pacing:**
   - **Tier 1 — Main Stage Cut-in (Blocking):** Pauses simulation timers/deadlines while keeping rendering, camera drift, particles, and shaders live; used for chapter turning points and interactive decisions.
   - **Tier 2 — Live Side-Comms Banter (Non-Blocking):** Slides a compact cutout bust + angled speech card into a safe screen corner (`5–6 s`) while gameplay continues at full speed; triggered by live milestones, bottlenecks, crits, defects, or market/world events.
5. **Story With Teeth & Tactile Agency:** Ban polite, conflict-free "enterprise report" dialogue and passive "Click Next -> Close" loops. Every scene needs interpersonal friction, distinct voice contrast, and—at key climaxes—a **5-second die-cut prop micro-game** (stamp a risky contract, hit a sweet-spot slider, slice a target, probe a flaw) with real systemic stakes.

---

## 1. Workflow & Producer Alignment Protocol

```text
1. Audit Game ──▶ 2. Align 4 Choices with User ──▶ 3. Generate & Cut Out Art ──▶ 4. Build Stage & Micro-Games ──▶ 5. Visual & Scale QA
```

### Step 1: Audit the Existing Game First (Silent Recon)
Before proposing anything, inspect:
- **Visual Baseline:** Capture or read 1–2 real gameplay screenshots. Note the game's palette (primary accent, warning color, dark panel shade), camera projection (orthographic isometric, 3D perspective, 2D pixel/HD), and UI framework (e.g., Unity uGUI vs UI Toolkit, Godot Control, React/Canvas).
- **Systemic Hooks:** Identify real game variables VN choices can read and drive (currency, reputation, deadlines, item quality/buffs, faction standing, crisis events).
- **Existing VN Flaws (if overhauling):** Diagnose exact layout collisions, art-style clashes, opaque backdrops, or zero-stakes choices.

### Step 2: Align with the User Before Mass Production
**Always communicate key creative choices with the user before generating the full asset set or rewriting architecture.** Present a brief diagnosis + **3 to 4 structured choices** (with a clear `(Recommended)` default matched to the game):

1. **Art Style Direction:** Recommend the best-fit style from [references/prompt-recipes.md](./references/prompt-recipes.md) (e.g., *Urban Cyber-Manga* for tech/sci-fi/modern sims, *Gritty Ink Comic* for action/roguelikes, *Painterly Cel Fantasy* for RPG/strategy, *Hi-Bit Pixel Cutout* for retro games) harmonized with the game's exact accent palette.
2. **Protagonist Framing & Cast Chemistry:**
   - *First-Person Unseen Boss/Commander* (no player portrait; 100% visual spotlight on expressive partner & guest standees + punchy first-person command callouts),
   - *Fixed High-Contrast Banter Duo* (skip bland gender/avatar forms; jump straight into high-energy chemistry), or
   - *Selectable Protagonist*.
3. **Dramatic Engine & Cultural Hooks:** Core conflict tone (e.g., scrappy underdog vs industry giant, absurd black-comedy survival, high-stakes mystery) + any beloved genre/industry memes or rival archetypes to weave in.
4. **Climax Micro-Interactions:** Pick 2–3 tactile prop interactions from [references/story-and-interactions.md](./references/story-and-interactions.md) to embed directly into key story beats.

---

## 2. Zero-Defect Cutout Art Pipeline

### Never Ask an Image Model for "Transparent Background" Naive Output
Asking image generators directly for "transparent background" frequently bakes grey-and-white checkerboards into RGB pixels or leaves bright white fringes around hair. Instead, enforce the **Closed Dark Contour + Pure White Flood-Fill Protocol**:

1. **Prompt Rules (Full templates in [references/prompt-recipes.md](./references/prompt-recipes.md)):**
   - Generate character sheets as **`2x2` (preferred, 4 distinct full-acting poses at high resolution)** or **`3x2` (6 poses)** grids on a **100% flat, shadowless, pure `#FFFFFF` white background**.
   - Require a **bold, continuous dark outer ink contour (`#0D1117`) completely enclosing every silhouette**—especially around white lab coats, silver hair, paper props, or bright highlights—so exterior flood-fill stops dead at the contour and never eats interior whites.
   - Require **distinct full-torso/hand acting per cell** (pointing props, grabbing head in panic, crossing arms, celebrating)—never subtle mouth-only swaps.
   - Require **generous empty `#FFFFFF` margins** around outer borders and between cells; **zero grid lines, zero frames, zero text/speech bubbles, zero ground shadows**.
   - Generate **Die-Cut Hollow Props** (`prop_*.png`) as single centered objects in dynamic tilted 3/4 perspective with the same continuous dark outer contour on pure `#FFFFFF` white and **zero readable text** (graphic bars/icons only; render real numbers dynamically in UI).

2. **Run the Automated Cutout & Quadrant-Repacking Script:**
   Raw AI grids often have a dramatic hand or prop extending slightly past `x = 50%`, which clips if sliced naively by equal rectangles. Always run [scripts/vn_cutout_pipeline.py](./scripts/vn_cutout_pipeline.py) (requires Python 3 + `Pillow` + `numpy`):

   ```bash
   # Process character 2x2 sheets (auto flood-fill, white-unmix de-halo, connected-component per-cell repacking) + props + dark proof + interactive HTML preview:
   python "<SKILL_DIR>/scripts/vn_cutout_pipeline.py" \
     --out-dir "./Assets/Resources/VN/Art" \
     --proof "./Temp/vn_dark_proof.jpg" \
     --html "./Temp/vn_stage_preview.html" \
     --report "./Temp/vn_cutout_report.json" \
     --char suhan=raw/suhan.jpg:2x2 \
     --char mentor=raw/mentor.jpg:2x2 \
     --prop prop_contract=raw/prop_contract.jpg \
     --prop prop_device=raw/prop_device.jpg
   ```

   What the script guarantees:
   - Flood-fills neutral white from outer borders + grid gutters while **preserving saturated cyan/gold/neon glows** (`saturation >= 28` untouched).
   - **De-haloes** 2px anti-aliased boundary pixels via alpha unmixing (`C = (C_obs - (1 - a) * 255) / a`), eliminating white halos over dark 3D scenes.
   - Isolates **connected components** per quadrant, merges nearby comic sparks/holo bits (`>= 40 px`), scales uniformly with safe padding, and **bottom-aligns** every character pose inside exact `cell_size × cell_size` cells—**zero cross-cell clipping**.
   - Asserts `cornerAlpha == 0` on every output PNG and writes a dark-slate proof sheet (`vn_dark_proof.jpg`) + standalone browser stage preview (`vn_stage_preview.html`).

3. **Gate — Inspect `vn_dark_proof.jpg` Before Engine Wiring:**
   Open `vn_dark_proof.jpg` (and optionally `vn_stage_preview.html`). Verify:
   - Zero white halo or jagged fringe against dark `#121C26` slate.
   - Zero interior holes eaten inside white clothing, silver hair, or bright eyes (if eaten, the outer contour had a gap—close or lower `--white-min` / raise `--max-sat`).
   - All 4 (or 6) poses are distinct, unclipped, and grounded cleanly along their cell bottoms.

---

## 3. 2.5D Stage Layout, Silhouette Math & Motion Spec

Read [references/engine-stages.md](./references/engine-stages.md) for engine-specific implementations (Unity uGUI/UITK, Godot 4, Web/React). Keep these universal spatial and rendering numbers exact:

### Safe Viewport Composition (1920×1080 Reference, Match 0.5)
| Layer / Zone | Normalized Anchors `(x0, y0) -> (x1, y1)` | Rule |
|---|---|---|
| **Top Chapter Strip** | `(0.00, 0.92) -> (1.00, 1.00)` | Translucent dark bar + 3px accent rule + History / Settings / Archive buttons |
| **Compact Objective Pill** | `(0.02, 0.83) -> (0.52, 0.90)` | 1–2 line mission context; **never** drop below `y = 0.82` where it would cover character faces |
| **Left Standee Rig** | `(0.01, 0.20) -> (0.33, 0.88)` | Partner / protagonist side; pivot `(0.5, 0.0)` |
| **Center Hollow-Prop & Mini-Game Stage** | `(0.30, 0.27) -> (0.70, 0.87)` | Upper half (`0.38..0.96`) floats hollow prop / live 3D item preview; lower half (`0.00..0.44`) hosts choices & micro-game controls |
| **Right Standee Rig** | `(0.67, 0.20) -> (0.99, 0.88)` | Guest / rival / client side; faces off across the live center viewport |
| **Bottom Angled Dialogue Deck** | `(0.045, 0.02) -> (0.955, 0.25)` | `-0.35°` subtle tilt, pop-out speaker badge (`y: 0.82..1.15`), body text `<= 3` lines |
| **Live Side-Comms Card (Non-Blocking)** | `(0.62, 0.68) -> (0.99, 0.91)` | `raycastTarget = false` (except `×` button); gameplay continues underneath |

### Critical Rendering Rule: The `WhiteAlpha` Solid Silhouette Trick
In Unity (`UI.Image`), Godot (`TextureRect.modulate`), and standard GPU sprite shaders, vertex color **multiplies** RGB (`tex.rgb * color.rgb`). Tinting a dark-clothed sprite with neon cyan produces near-black, **not** a bright *Persona 5* / *ZZZ* graphic silhouette.
- **Fix:** Generate a cached **`WhiteAlpha` silhouette texture** `(255, 255, 255, originalAlpha)` (or a `rgb = tint.rgb, a = tex.a * tint.a` shader/Canvas `source-in` pass). Use that silhouette sprite for **both** the vibrant offset neon backing (`(-sideSign * 15px, +11px)`, `-sideSign * 2.1°` tilt) and the dark 3D drop shadow (`(+sideSign * 8px, -12px)`, `1.02x` scale).

### Kinetic Motion Numbers (Unscaled Time)
- **Standee Entrance:** Slide from `sideSign * 160 px` + scale `0.86 -> 1.0` over `0.30 s` with `OutBack` (`c = 1.70158`).
- **Speaker vs Listener Hierarchy:** Active speaker scales to `1.05x`, full `Color.white`, neon silhouette alpha `0.85`, `-sideSign * 1.4°` lean; non-speaking listener scales to `0.91x`, cool-dimmed `rgb(0.64, 0.72, 0.80)`, neon alpha `0.28`.
- **Typewriter & Talk Hop:** `38–45 chars/s`; while characters reveal, active speaker hops vertically `abs(sin(t * 22)) * 9 px` layered over `sin(t * 2.4) * 4.5 px` idle breathing.
- **Hollow Prop Float:** Vertical bob `sin(t * 2.3) * 7 px` + gentle tilt `sin(t * 1.4) * 2.2°` over a slowly rotating translucent ring (`raycastTarget = false`).
- **Impact Cues (`slam` / `shake`):** Damped frame shake `(1 - p) * 16 px` over `0.25 s` paired with percussive audio (`thud` / `stamp`).

---

## 4. Done Gate (Mandatory Verification Checklist)

Before finishing any VN creation or overhaul task, verify every item:

- [ ] **True Cutout Alpha:** Every character atlas and hollow prop reports `cornerAlpha == 0` and passes visual inspection on `vn_dark_proof.jpg` with zero checkerboard, zero white fringe, and zero clipped hands/props.
- [ ] **Live World Integration:** Capturing the in-engine VN stage proves the real 3D/2D game scene is visible behind the characters (with camera focus/DoF), competing HUD clutter is hidden during blocking scenes, and simulation timers freeze cleanly while rendering frames continue advancing.
- [ ] **Multi-Scale Zero Overlap:** Test at `100%`, `115%`, and `130%` UI scale (or `1280×720` / `1920×1080` / ultrawide). Assert `isTextOverflowing == false`, dialogue body `<= 3` lines, and zero overlap between dossier chips, center hollow props, and character faces.
- [ ] **Micro-Game & Replay Integrity:** Interactive prop mini-games mutate authoritative game state once (conserving currency/items) and include non-punitive recovery on failure gags; replaying completed scenes from the Archive mutates **zero** campaign state.
- [ ] **Non-Blocking Live Banter:** Triggering a `Live Side-Comms` pop-in leaves player input and simulation ticks active (`IsBlocking == false`).

---

## Lessons & Pitfalls

| Mistake | Why It Fails | Rule |
|---|---|---|
| Prompting `"transparent background"` directly | Generators draw fake grey/white checkerboards into RGB pixels | Always prompt **pure flat `#FFFFFF` white + bold continuous `#0D1117` outer contour**, then extract RGBA with `scripts/vn_cutout_pipeline.py` |
| Slicing raw AI `2x2` / `3x2` grids by naive equal `W/2, H/2` rects | Expressive hands, rolled contracts, or tools cross `50%` and clip mid-air | Repack poses by connected components per quadrant with bottom alignment (`vn_cutout_pipeline.py` does this automatically) |
| Setting `Image.color = NeonCyan` on a regular sprite for offset silhouettes | Multiplicative tinting turns dark jackets/hair black instead of neon cyan | Build a `(255, 255, 255, alpha)` `WhiteAlpha` silhouette texture or `source-in` composite |
| Placing a rectangular "Mission Info Card" at `(x: 0.04..0.35, y: 0.58..0.86)` | Covers the left character's face (`Intro` anti-pattern) | Keep objective strips above `y = 0.83` and keep center props/choices strictly inside `x: 0.30..0.70` |
| Importing cutout PNGs as unreadable compressed textures when runtime silhouette extraction runs | `Texture2D.GetPixels32()` throws in Unity if `isReadable == false` | Set `alphaIsTransparency = true` + `isReadable = true` in importer, and keep a `RenderTexture` blit fallback |
| Blocking gameplay with full modal dialogue on minor operational events | Breaks flow in factory/strategy/action games | Route minor milestones, warnings, and market shifts to non-blocking **Live Side-Comms** (`5–6 s` corner slide-in) |
