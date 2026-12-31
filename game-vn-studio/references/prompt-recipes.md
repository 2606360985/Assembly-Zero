# Game VN Studio — Universal Prompt Recipes & Style Matrix

Use these battle-tested prompt skeletons whenever generating 2.5D character cutout atlases (`2x2` / `3x2`) and die-cut hollow props (`prop_*.png`). They are engineered specifically to pair with `scripts/vn_cutout_pipeline.py` for **zero checkerboard artifacts, zero white fringe, and zero clipped silhouettes**.

---

## 1. Genre-to-Art-Style Adaptation Matrix

Always inspect the target game's real gameplay screenshot first, extract its **2 primary accent hex colors** (e.g., `#16B8D1` cyan + `#F5A638` amber), and match the cutout art direction to the game's world:

| Target Game Genre / Look | Recommended VN Style Phrase (Swap into `[STYLE_BLOCK]`) | Silhouette Shadow Color Strategy |
|---|---|---|
| **Sci-Fi / Tech / Factory / Modern Sim / Action RPG** | `stylized urban cyber-manga game art (inspired by Zenless Zone Zero, Persona 5, and Hi-Fi RUSH), vibrant cel-shaded color blocks, bold expressive comic acting` | High-saturation electric cyan, caution amber, coral red, neon mint |
| **Brawler / Roguelike / Skate / Punk / Street** | `kinetic Western indie comic art (inspired by Hades and Hi-Fi RUSH), thick expressive brush-ink contours, graphic halftone shading accents, sharp angular silhouettes` | Acid yellow, hot magenta, blood orange, toxic green |
| **Fantasy RPG / Tactical Strategy / Deckbuilder** | `stylized painterly cel-illustrated fantasy character art, crisp dark ink linework with rich gouache-like warm/cool color blocks and metallic rim highlights` | Burnished gold, arcane violet, crimson banner, emerald |
| **Cozy Sim / Cafe / Farming / Narrative Indie** | `expressive warm storybook anime illustration, clean dark-espresso ink outer contour, soft cel-shaded pastel-and-warm-amber palette, lively theatrical gestures` | Warm apricot, sage green, berry rose, sky blue |
| **Dark Horror / Mystery / Cyberpunk Noir** | `high-contrast graphic-novel noir illustration (inspired by Disco Elysium and Darkest Dungeon), heavy black ink shadows, stark dramatic rim light, tense angular expressions` | Rusty crimson, cold sodium amber, sickly teal |
| **2D Pixel Art Games** | `crisp hi-bit 16-bit/32-bit pixel art character bust, clean 2px dark `#0D1117` outer pixel outline, 4-tone hue-shifted pixel clusters, zero blur or sub-pixel anti-aliasing` | 100% opaque palette-indexed accent shadow offset by integer pixels |

> **Golden Rule on Photorealism:** Even if a simulation game deals with realistic topics (hardware, aviation, finance, logistics), **avoid stiff photorealistic AI corporate headshots**—they trigger uncanny-valley "training PPT" syndrome over stylized 3D/2D viewports. Stylized graphic linework + bold silhouettes integrate 10× more naturally with game UI.

---

## 2. Master Prompt Skeleton: `2x2` Character Cutout Atlas (Preferred)

A `2x2` grid (`1:1` square or `4:3` high-res) gives each pose **2.25× more pixels** than a cramped `3x2` sheet and forces the model to draw **4 dramatically distinct full-upper-body acting poses** instead of subtle mouth swaps.

Copy and fill bracketed slots verbatim:

```text
High-resolution 2x2 character expression and pose cutout sprite sheet in [STYLE_BLOCK].

CRITICAL TECHNICAL LAYOUT RULES:
- Exact 2-column by 2-row equal grid showing 4 separate waist-up poses of the SAME character (identical face, hairstyle, outfit, and body proportions across all 4 cells).
- Generous, completely empty pure flat solid #FFFFFF white margins around the outer border and wide empty white gutters between all 4 cells so NO hair, hands, or handheld props touch image borders or cross into adjacent cells.
- Background MUST be 100% uniform, shadowless pure flat #FFFFFF white. NO checkerboard pattern, NO grid lines, NO borders, NO rectangular frames, NO text, NO labels, NO speech bubbles, NO floor shadows.
- MANDATORY SILHOUETTE CONTOUR: Every pose MUST be completely enclosed by a bold, continuous, crisp dark comic ink outer contour (#0D1117) around the entire outer silhouette—including light/silver hair, white shirts/coats, paper props, and bright highlights—so exterior white never merges with the character.
- Color harmony: Incorporate [GAME_PRIMARY_HEX] and [GAME_SECONDARY_HEX] rim highlights and costume accents to match the game's HUD.

CHARACTER DESIGN:
[CHARACTER_NAME_AND_AGE], [SILHOUETTE_HOOKS: distinct hair silhouette, signature headgear/glasses/accessory, layered jacket/costume with clear color blocks, and 1 signature handheld tool/prop].

4 DISTINCT THEATRICAL POSES (full torso, head tilt, and hand acting—never static passport poses):
- Top-Left cell (default/confident): [e.g., Energetic confident smirk, one hand on hip, pointing their signature tool forward playfully].
- Top-Right cell (shock/skepticism/twist): [e.g., Over-the-top comic panic/shock OR sharp skeptical squint, expressive hand gesture].
- Bottom-Left cell (focus/tension/authority): [e.g., Intense focused stance / commanding arms-crossed boss aura / dramatic meltdown].
- Bottom-Right cell (triumph/joy/deal): [e.g., Radiant celebratory laugh with fist-pump, thumbs-up, or holding up the prize].
```

---

## 3. Master Prompt Skeleton: Die-Cut Hollow Prop (`prop_*.png`)

Die-cut hollow props pop into center stage (`x: 0.30..0.70`) during key story beats and interactive climax mini-games.

```text
Standalone die-cut game prop illustration in [STYLE_BLOCK].

CRITICAL TECHNICAL RULES:
- Single centered object in a dynamic tilted 3/4 comic perspective, completely surrounded by generous empty pure flat #FFFFFF white margin on all four sides (zero cropping at image edges).
- Background MUST be 100% uniform, shadowless pure flat #FFFFFF white — NO checkerboard, NO drop shadow on the white background, NO rectangular card frame, NO readable text, NO letters, NO numbers, NO watermarks (represent documents or screens using abstract graphic color bars and hazard stripes only).
- MANDATORY SILHOUETTE CONTOUR: Enclose the entire object silhouette inside a bold, continuous, crisp dark comic ink outer contour (#0D1117) so it cuts out cleanly as a floating 2.5D sticker over a dark 3D game world.
- Palette accents: Crisp cel-shaded materials accented with [GAME_PRIMARY_HEX] and [GAME_SECONDARY_HEX] rim highlights.

SUBJECT:
[PROP_DESCRIPTION — e.g., A tilted anodized-metal rush contract clipboard with abstract cyan/amber graphic bars, yellow-black hazard corner tape, and a red dashed stamp target square at the bottom-right].
```

---

## 4. Cast Pose Matrix Cheat Sheet

Design every character's 4 cells (`0: TL, 1: TR, 2: BL, 3: BR`) around **contrasting emotional poles** so scenes have instant comedic/dramatic rhythm:

| Archetype | Cell 0 (`TL`) | Cell 1 (`TR`) | Cell 2 (`BL`) | Cell 3 (`BR`) |
|---|---|---|---|---|
| **Sassy Partner / Engineer** | Cocky smirk + pointing tool | Hair-grabbing comic panic | Badass squinting inspection | Big toothy victory V-sign |
| **Legendary Mentor / Rival Boss** | Iconic entrance prop reveal | Sly glasses-push / precision gesture | Commanding arms-crossed boss glare | Hearty laugh + emphatic thumbs-up |
| **Frantic Client / Quest Giver** | Desperate contract/item thrust | Exhausted deadpan coffee slurp | Full head-clutching meltdown | Starry-eyed happy tears |
| **Flashy Merchant / Streamer** | Booming hype gesture | Lowered-shades skeptical haggle | Jaw-dropped comic shock | Fanning cash / finger-guns |
| **Cool Scientist / Strategist** | Analytical smirk + holo-slate | Obsessed wide-armed fervor | Urgent warning point | Warm salute of respect |

---

## 5. Generation QA Troubleshooting

| Symptom on `vn_dark_proof.jpg` | Cause | Immediate Fix |
|---|---|---|
| Interior of white coat / silver hair turned transparent | Gap in the outer dark ink contour allowed border flood-fill to leak inward | Lower `--white-min` slightly (e.g. `235` instead of `222`) OR close the gap / regenerate stressing `continuous unbroken #0D1117 outer ink outline around white coat/silver hair` |
| Cyan hologram or golden spark got partially eaten | Glow color was nearly pure desaturated white (`min_RGB > 222` and `sat < 28`) | Lower `--max-sat` to `18` so even pale tinted glows stay 100% opaque |
| Thin white sticker border remains around prop | Model drew a double-line sticker border enclosing a white ring | Either embrace the die-cut sticker look (looks great in comic UIs!) or prompt `single tight outer black ink contour directly on the object edge, no outer sticker offset ring` |
| Two poses merged into 3 components in `vn_cutout_pipeline.py` | Hand/cape touched across the center gutter | Regenerate stressing `wide empty #FFFFFF gutters between all 4 cells` |
