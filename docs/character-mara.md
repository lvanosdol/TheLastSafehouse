# Mara Vale — how she looks, and how to get her into the room

**Written:** 2026-11-27
**Status:** decisions open, placeholder in the scene
**What is already fixed by the story:** she is a human mentor who recruits the player, teaches at the bench, and is — unknown
to the player — the antagonist. She presents as helpful for the whole of Chapter 1, so nothing about her appearance may give that
away.

## Why the look is a design decision, not a shopping decision

The player spends seven lessons with her standing two metres away. Her silhouette is the thing they will remember, so the
choices below are story choices, and the model is bought or made *after* they are made — not the other way round.

## The sheet

Fill this in and the model has a brief. Short answers are fine; "no opinion" is a valid answer and I will pick.

| | Question | Why it matters |
|---|---|---|
| 1 | **Age range** — thirties, forties, fifties? | She built this facility years ago, so she cannot read as a graduate |
| 2 | **Build and height** — slight, solid, tall? | She stands beside the bench for hours; the silhouette is what reads at 2 m |
| 3 | **Clothing** — work clothes, a coat, something smarter? | Work clothes say "I do this"; a coat says "I ran this" |
| 4 | **Role signifiers** — lanyard, tool belt, tablet, gloves, none? | One is a character; three is a costume |
| 5 | **Palette** — colour of her clothing | The room is blue-grey and dark; she should be the one warm or light thing in it |
| 6 | **Hair and face** — anything you have in mind? | Recognisability |
| 7 | **Posture** — stands still, leans on the bench, arms folded? | She is the calm one in a wrecked room |
| 8 | **Anything she must never look like** | Worth saying out loud: e.g. not military, not a technician stereotype |

## Where a model can come from

| Source | What you get | Licence | Effort |
|---|---|---|---|
| **Mixamo** (Adobe) | Rigged humanoid characters plus free idle/turn animations | Free, usable in games | Lowest: download FBX and an idle |
| **Kenney** | Low-poly CC0 characters and props | CC0, no conditions | Low, but the style is deliberately simple |
| **Unity Asset Store** | Hundreds of characters; quality varies wildly | Per-asset; check commercial use | Medium: pick carefully, read the licence |
| **VRoid** | Stylised anime-style avatars | Free, check the terms | Medium: style should be a deliberate choice |
| **Character Creator / Reallusion** | Photoreal-ish humans | Paid, per-seat | High: worth it only if people matter more than rooms |
| **Blender, yourself** | Exactly what you want | Yours | Highest: a believable human is the hardest thing in this project |

**Recommendation for this stage:** a **Mixamo** character with one idle animation. It is free, rigged, humanoid, has an idle that
reads as "standing and breathing", and its licence allows shipping. It is also replaceable later without touching anything else.

## Getting it into the room

1. Download the character as **FBX for Unity**, and an idle animation as FBX.
2. Drag both into `Assets/Art/Mara/`. Unity imports the model with its rig.
3. Select the model → **Rig** tab → **Animation Type: Humanoid** → **Apply**. This is what lets any humanoid animation work on it.
4. Select the animation → **Rig: Humanoid** → **Apply**, then drag it onto the character in the scene.
5. **Materials:** Mixamo ships built-in-shader materials. Select each material and change **Shader** to
   `Universal Render Pipeline/Lit`, then set the base colour. Pink materials mean this step was missed.
6. Scale her to **1.7 m**, place her at `(-1.7, 0, 1.3)` facing the bench, and add an **Animator** playing the idle.
7. Delete `Mara (placeholder)` from `Workshop (blockout)`.

## What she does not need

- **A voice, or dialogue attached to her body.** Her lines are text in the page, where a screen reader reads them.
- **Anything interactive.** Walking up to her does nothing, by design.
- **More than one animation.** Standing and breathing, for now.

## Acceptance

1. At two metres she reads as a person, not a shape.
2. She is the lightest or warmest thing in a cold room.
3. Nothing about her suggests the Chapter 1 reveal.
4. If the model is deleted, the lesson still works — nothing depends on her.
