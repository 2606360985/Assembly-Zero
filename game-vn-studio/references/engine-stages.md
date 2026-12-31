# Game VN Studio — Cross-Engine 2.5D Stage & Motion Reference

Implementation patterns for mounting 2.5D cutout standees, solid graphic silhouettes, live camera Depth-of-Field framing, and non-blocking side-comms inside **Unity (uGUI / UI Toolkit)**, **Godot 4**, and **Web (Canvas / React / Phaser)**.

---

## 1. Solid Graphic Silhouettes (`WhiteAlpha` Law)

A signature *Persona 5* / *Zenless Zone Zero* standee needs a **flat, vibrant solid-color offset silhouette** behind the character. Standard UI tinting (`Image.color` in Unity, `modulate` in Godot) multiplies `tex.rgb * tint.rgb`, which turns dark clothing/hair near-black instead of bright cyan or gold.

### Unity (C# Runtime `WhiteAlpha` Texture — Zero Custom Shader Needed)
Works identically in Built-in, URP, and HDRP on both `UI.Image` and `UIElements.Image`, with an automatic `RenderTexture` fallback if a texture was imported with `isReadable = false`:

```csharp
private readonly Dictionary<string, Texture2D> silhouettes = new();

private Texture2D GetWhiteAlphaSilhouette(string id, Texture2D src)
{
    if (src == null) return null;
    if (silhouettes.TryGetValue(id, out var cached)) return cached;

    Color32[] pixels;
    int w = src.width, h = src.height;
    if (src.isReadable)
    {
        pixels = src.GetPixels32();
    }
    else
    {
        w = Mathf.Min(512, src.width);
        h = Mathf.Min(512, src.height);
        var rt = RenderTexture.GetTemporary(w, h, 0, RenderTextureFormat.ARGB32);
        Graphics.Blit(src, rt);
        var prev = RenderTexture.active;
        RenderTexture.active = rt;
        var temp = new Texture2D(w, h, TextureFormat.RGBA32, false);
        temp.ReadPixels(new Rect(0, 0, w, h), 0, 0);
        temp.Apply();
        RenderTexture.active = prev;
        RenderTexture.ReleaseTemporary(rt);
        pixels = temp.GetPixels32();
        UnityEngine.Object.Destroy(temp);
    }

    for (int i = 0; i < pixels.Length; i++)
        pixels[i] = new Color32(255, 255, 255, pixels[i].a);

    var sil = new Texture2D(w, h, TextureFormat.RGBA32, false)
    {
        name = id + "_WhiteAlpha",
        filterMode = FilterMode.Bilinear,
        wrapMode = TextureWrapMode.Clamp
    };
    sil.SetPixels32(pixels);
    sil.Apply();
    silhouettes[id] = sil;
    return sil;
}
```

**Unity AssetPostprocessor Checklist:**
- `alphaSource = TextureImporterAlphaSource.FromInput`
- `alphaIsTransparency = true`
- `isReadable = true`
- `mipmapEnabled = false` (prevents blurry mipmap bleeding on UI cutouts)
- `wrapMode = TextureWrapMode.Clamp` (prevents bottom-edge pixels wrapping to the top of the head!)
- **Player Build Safety:** Keep **one `MonoBehaviour` per `.cs` file** named identically to its class; put `StandeeSlot` data structs as plain private C# classes, never secondary `MonoBehaviour`s in the same file.

### Godot 4 (`CanvasItem` Silhouette Shader)
Attach to the two backing `TextureRect` nodes (`NeonSilhouette` and `DropShadow`) sharing the same `AtlasTexture` region as the main portrait:

```glsl
shader_type canvas_item;
uniform vec4 silhouette_color : source_color = vec4(0.086, 0.722, 0.820, 0.85);

void fragment() {
    float a = texture(TEXTURE, UV).a;
    COLOR = vec4(silhouette_color.rgb, a * silhouette_color.a);
}
```

### Web Canvas / React / CSS
- **HTML5 `<canvas>`:** Draw the cutout frame into an offscreen buffer with `globalCompositeOperation = 'source-over'`, switch to `globalCompositeOperation = 'source-in'`, fill with `accentHex`, and blit offset by `(-sideSign * 16, -11)` with `-sideSign * 2°` rotation.
- **DOM / React (`<img>` / CSS):** For simple unrotated offsets, stack two CSS drop-shadows directly on the transparent `<img>`:
  ```css
  .vn-standee-active {
    transform-origin: 50% 100%;
    filter:
      drop-shadow(-14px -10px 0px var(--vn-accent))
      drop-shadow(8px 12px 0px rgba(4, 10, 18, 0.82));
  }
  ```

---

## 2. Live World Stage Handshake (Zero Wallpaper Disconnect)

When entering a **Tier 1 Blocking Stage Scene**:

1. **Hide Competing HUD Without Breaking References:**
   Fade the gameplay HUD via `CanvasGroup` (`alpha = 0`, `blocksRaycasts = false`, `interactable = false`) rather than `SetActive(false)` if gameplay scripts or tests query HUD child components (`CanvasScaler`, indicators).
2. **Smooth Camera Focus + Breathing Drift:**
   Target the world-space position of the relevant station/unit/NPC, offset slightly so the subject sits in the clear upper-center window (`y: 0.35..0.82`) above the dialogue deck:
   ```csharp
   var drift = new Vector3(Mathf.Sin(Time.unscaledTime * 0.55f) * 0.35f, 0f,
                           Mathf.Cos(Time.unscaledTime * 0.42f) * 0.35f);
   cameraFocus = Vector3.Lerp(cameraFocus, stageTarget + drift, 1f - Mathf.Exp(-6.5f * unscaledDt));
   orthoSize   = Mathf.Lerp(orthoSize, stageZoom, 1f - Mathf.Exp(-6.5f * unscaledDt));
   ```
3. **Depth-of-Field & Bottom Grounding:**
   - Boost URP/Post-Processing Bokeh DoF + subtle vignette while the stage is open; restore saved user settings on `Close()`.
   - Render a **bottom-only vertical gradient** (`y: 0..0.38`, alpha `pow(1 - t, 1.85) * 0.92`) behind the standees + angled `StandeePedestal` strip (`y: -0.015..0.032`) so waist-up cutouts never look floating or chopped in mid-air.
4. **Freeze Simulation Ticks, Never Frame Rendering:**
   Gate authoritative economy/combat/deadline ticks behind `!vnStage.IsBlocking`, while driving all VN tweens, typewriter reveals, camera glides, and ambient shaders from **`unscaledDeltaTime`**.

---

## 3. Non-Blocking Live Side-Comms (`Tier 2`)

Keep fast-paced or systemic games feeling alive without interrupting player controls:

- **Placement:** Top-right or upper-side safe zone, e.g. `(0.62, 0.68) -> (0.99, 0.91)`.
- **Input Pass-Through:** Set `raycastTarget = false` (`mouse_filter = IGNORE` in Godot, `pointer-events: none` in CSS) on every element of the banter card **except** the small `×` dismiss button, so clicks pass straight through to world building/movement!
- **Lifecycle:**
  - Poll authoritative milestone/crisis triggers every `0.5 s` only when `!IsBlocking` and no full-screen modal is open.
  - Record fired keys in `SeenBanter` (persisted in save data) so lines never spam repeatedly.
  - Slide in from `+460 px` with `OutBack` (`0.32 s`), hold `5.0–6.0 s` with subtle idle portrait bobbing, and auto-dismiss cleanly (or dismiss immediately if a Tier 1 Stage Scene starts).

---

## 4. Tween & Curve Reference (Zero Third-Party Plugin Needed)

```csharp
public static float OutQuad(float t) => 1f - (1f - t) * (1f - t);

public static float OutBack(float t)
{
    const float c = 1.70158f;
    return 1f + (c + 1f) * Mathf.Pow(t - 1f, 3f) + c * Mathf.Pow(t - 1f, 2f);
}

// Damped impact shake for 'slam' / 'shake' cues (duration ~0.25s):
Vector2 DampedShake(float progress01, float amplitudePx = 16f)
{
    float amp = (1f - progress01) * amplitudePx;
    return new Vector2(Mathf.Sin(progress01 * 38f) * amp,
                       Mathf.Cos(progress01 * 29f) * amp * 0.7f);
}
```
