# Game VN Studio — Dramatic Conflict & Die-Cut Micro-Game Playbook

A visually gorgeous VN still fails if characters sound like polite corporate handbooks or if the player only clicks "Next" ten times and returns to the game unchanged. Use these narrative and interactive patterns to fuse story and gameplay.

---

## 1. Anti-PPT Dramatic Writing Rules

1. **Open In Media Res With Friction (Line 1 Rule):**
   - *Bad (Corporate PPT):* "The workshop is rented and the first batch of materials has arrived. Let us prepare quality inspection."
   - *Good (Immediate Stakes):* "Boss! The landlord just killed half our breaker box, we're down to ¥3,000, and a sleep-deprived game director is outside banging on the shutter with a smoking PC!"
2. **Sharp Archetype Contrast:**
   Pair every scene across contrasting energies:
   - *Visionary Gambler (Player / Boss)* vs *Sharp-Tongued Pragmatist Partner* (keeps feet on the ground, roasts bad ideas, celebrates wins).
   - *Eccentric Legend / Rival Mentor* (drops iconic catchphrases, tests your mettle with seemingly absurd props, returns in full boss attire for chapter finals).
   - *High-Maintenance Clients / Factions* (deadline-crazed creators, flashy clout-chasing streamers, obsessive scientists—each demanding a different gameplay metric).
3. **First-Person Unseen Boss Option:**
   When the player chooses a first-person behind-the-scenes role, **do not draw a generic player avatar**. Keep 100% of stage space for the partner and guest standees reacting dynamically, and flash a stylized **`[ ⚡ BOSS DIRECTIVE ]`** badge on the angled dialogue deck when the player speaks.
4. **Strict Brevity Ceiling:**
   - Keep every dialogue beat to **1–2 punchy sentences** (`<= 65` Chinese/Japanese characters or `<= 120` English characters).
   - Hard cap: **`<= 3` wrapped lines** at `130%` UI scale. Split long explanations or move numbers into the compact top Objective Pill.

---

## 2. Four Reusable Die-Cut Prop Micro-Game Blueprints

Embed a **5-second tactile interaction** directly inside the center stage (`x: 0.30..0.70`) at chapter climaxes. Always display the matching **die-cut hollow prop** (`prop_*.png`) in the upper half (`y: 0.44..0.96`) and the interactive controls in the lower half (`y: 0.00..0.44`).

### Blueprint 1: High-Stakes Contract / Decree Stamp (`ContractStamp`)
- **Visuals:** Floating tilted `prop_contract` clipboard + circular red/gold seal overlay (`scale: 2.1 -> 1.0` `OutBack` slam + screen shake + percussive stamp SFX).
- **Gameplay Choice Before Stamping:**
  - *Clause A (Safe Standard):* Standard requirements, zero upfront risk.
  - *Clause B (Wager / Rush Clause):* Stricter real gameplay condition (e.g., 2× inspection stations, tighter timer, zero-defect streak) in exchange for **immediate upfront cash deposit + bonus reputation**.

### Blueprint 2: Sweet-Spot Overdrive Slider + Non-Punitive Blowout Gag (`OverdriveSlider`)
- **Visuals:** Floating `prop_oc_rig` / engine / cauldron / weapon core + color-zoned horizontal slider (`0..100%`).
- **Three Zones:**
  - `0%–45%` (*Safe Zone*): Passes cleanly with modest `+1` reputation.
  - `45%–68%` (*Green Sweet Spot*): Triggers hype celebration, superchat/bounty cash bonus + high reputation!
  - `68%–100%` (*Red Blowout Zone*): **Never soft-lock or permanently punish curiosity!** Trigger a hilarious smoke/blue-screen/spark gag (`shake` FX + partner switches to `panic` pose + guest switches to `shock` pose + witty recovery line), snap the slider back near the sweet-spot border, and let the player lock it in!

### Blueprint 3: Oscillating Precision Slice / Caliper (`PrecisionSlice`)
- **Visuals:** Floating `prop_wafer_die` / blueprint / gemstone / culinary cut + glowing scan line sweeping smoothly across the prop (`pos01 = 0.5 + 0.44 * sin(t * 3.4)`), turning gold when passing through the `[0.36..0.64]` target band.
- **Gameplay Payoff:** Clicking **Slice / Calibrate** freezes the beam, scores accuracy (`45..99`), switches the mentor/judge standee to their `thumbsup` pose, and permanently buffs the crafted item/SKU's stats or market value!

### Blueprint 4: Fault Probe / Spot Inspection (`DefectProbe`)
- **Visuals:** Floating hollow PCB / artifact / mechanism cutout with 2–3 subtle pulsing spark markers at normalized prop coordinates.
- **Gameplay Payoff:** Clicking each fault marker zaps/repairs it with a satisfying pop + floating check badge, unlocking immediate production or preventing a batch penalty.

---

## 3. Authoritative State & Replay Guardrails

1. **Authoritative Mutation Only:** UI scripts must never add currency or spawn items directly on UI fields; call deterministic domain methods (e.g., `world.ApplyStampBonus(mode)`) that log transactions and preserve economy conservation invariants.
2. **Claim-Once Idempotency:** Guard every narrative reward behind a serialized boolean (`StampBonusClaimed`, `OverclockBonusClaimed`, `SliceBonusClaimed`) so saving/reloading or re-entering a scene never double-pays.
3. **Strict Read-Only Archive Replay:** Include a Chapter Archive so players can replay unlocked scenes anytime, but pass `asReplay = true` so replays replace climax mutations with a clean `End Replay` button and mutate **zero** campaign state.
4. **Scriptable Test Hooks:** Expose clean public methods on the VN controller (`Play(id, asReplay)`, `SkipDialogue()`, `Sign(mode)`, `CommitOverclock(val)`, `SliceLaser(normalizedPos)`, `TriggerBanter(banter)`) so automated PlayMode/integration tests can verify every branch in milliseconds.
