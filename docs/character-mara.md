# Mara Vale — how she looks, and how to get her into the room

**Written:** 2026-11-27
**Status:** decisions open, placeholder in the scene
**What is already fixed by the story:** she is a human mentor who recruits the player, teaches at the bench, and is — unknown
to the player — the antagonist. She presents as helpful for the whole of Chapter 1, so nothing about her appearance may give that
away.

## Decided, 2026-11-27

> Taller than the player and slim. Brown hair put up in a messy bun. Thick black-framed glasses. Jeans and a white t-shirt
> tucked in, a longer black button-up sweater worn open and unbuttoned, black knee-high boots with buckles and straps.
> **Elegant, but tough.**

That is the brief. It is a mix of **A (the colleague)**, **C (the visitor)** and **D (the one who stayed)**: the jeans and boots
come from someone who works, the open sweater from someone who never quite gets dirty, and the bun and glasses from someone
who has been doing this a long time. The height difference matters — she looks slightly down at the player, which the prose should
start using.

## Why the look is a design decision, not a shopping decision

The player spends seven lessons with her standing two metres away. Her silhouette is the thing they will remember, so the
choices below are story choices, and the model is bought or made *after* they are made — not the other way round.

## The sheet

Fill this in and the model has a brief. Short answers are fine; "no opinion" is a valid answer and I will pick.

| | Question | Why it matters |
|---|---|---|
| 1 | **Age range** | Not stated; the design reads as an adult who built this place years ago — thirties or forties fit the brief |
| 1b | **Decided 2026-11-27** | Taller than the player and slim. Brown hair, messy bun, heavy black-framed glasses. Jeans, white t-shirt tucked in, long black open sweater, black knee-high boots with buckles and straps. **Elegant, but tough** |
| 2 | **Build and height** — slight, solid, tall? | She stands beside the bench for hours; the silhouette is what reads at 2 m |
| 3 | **Clothing** — work clothes, a coat, something smarter? | Work clothes say "I do this"; a coat says "I ran this" |
| 4 | **Role signifiers** — lanyard, tool belt, tablet, gloves, none? | One is a character; three is a costume |
| 5 | **Palette** — colour of her clothing | The room is blue-grey and dark; she should be the one warm or light thing in it |
| 6 | **Hair and face** — anything you have in mind? | Recognisability |
| 7 | **Posture** — stands still, leans on the bench, arms folded? | She is the calm one in a wrecked room |
| 8 | **Anything she must never look like** | Worth saying out loud: e.g. not military, not a technician stereotype |

## Four directions to choose between

Each of these is a different *reading* of her, not a different outfit. Pick one, or mix two, and the sheet answers itself.

### A. The colleague

| | |
|---|---|
| Silhouette | Ordinary. Jeans, boots, a shirt with the sleeves pushed up |
| Palette | Warm — rust, ochre, faded red. The only warm thing in a cold room |
| Posture | Leans on the bench, hands busy with a part |
| Says about her | *I work here too.* The most disarming, and the most useful for the reveal: the player has to like her |
| Where | Mixamo's modern/casual characters; Asset Store has workwear packs |
| Risk | Reads as a technician rather than the person who built the place |

### B. The site lead

| | |
|---|---|
| Silhouette | Squared. Work trousers, a jacket or vest, gloves at the belt, boots |
| Palette | Hi-vis accent on a dark base, worn rather than clean |
| Posture | Stands back, arms folded, watching the player work |
| Says about her | *This is mine and you are the apprentice.* Right for Chapter 1's hierarchy |
| Where | Hardest to find free; Asset Store, or build from a casual character plus a vest |
| Risk | Tips towards "boss", and hi-vis is a strong colour to live with for seven lessons |

### C. The visitor

| | |
|---|---|
| Silhouette | Clean lines: long coat, no tools, nothing dusty |
| Palette | Off-white or deep green against the room's blue-grey |
| Posture | Still. Doesn't touch anything |
| Says about her | *I am not here to do the work.* Subtly above it, which is honest about who she is |
| Where | Asset Store and character creators do this well; Mixamo less so |
| Risk | A person who never gets dirty in a wrecked room is a clue, and clues should be earned |

### D. The one who stayed

| | |
|---|---|
| Silhouette | Practical, a bit worn: layered clothes, sleeves down, a jacket that has seen years |
| Palette | Desaturated warm grey with one dull accent |
| Posture | Close to the bench, slightly stooped, tired |
| Says about her | *I have been here since it happened.* Matches the room's story |
| Where | Asset Store survivors/explorers sets; or a casual character re-coloured |
| Risk | Can read as a survivor rather than someone with a plan |

**My recommendation:** **A**, with one element of **B** — a lanyard or a tool at her belt — because the reveal needs the player to have trusted her, and "competent colleague" earns trust faster than
"site manager" or "mysterious visitor".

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

## The free realistic route, honestly

Three requirements — free, realistic, and *her* outfit. No free tool does all three, and the thing that breaks is never the
body: it is the clothes, the bun and the glasses.

### Recommended pipeline: MakeHuman → Mixamo → Unity

| Step | Tool | Cost | What it gives |
|---|---|---|---|
| 1. Body | **MakeHuman** (free, open source) | £0 | A realistic human with sliders for height, build, age and face. Export FBX in a T-pose. Its shipped assets are CC0, and the character you make is yours |
| 2. Rig and idle | **Mixamo** (free, Adobe account) | £0 | Upload the FBX, let its auto-rigger make the skeleton, and download a standing idle. Mixamo's terms allow use in projects; you may not redistribute the characters as assets |
| 3. Import | Unity, URP | £0 | The seven steps below: Humanoid rig, URP materials, 1.78 m, at her spot |

**What it will not give you:** her jeans-and-open-sweater outfit, the messy bun and the thick frames. MakeHuman's clothing library
is dated and mostly generic; hair is its weakest area. Those three details are modelling or buying.

### The other free options, and what each really costs

| Route | Free? | Realistic? | Verdict |
|---|---|---|---|
| **Ready Player Me** (photo to avatar) | Yes | Stylised, not photoreal | Fastest to a recognisable person; clothing is casual-only and the style is deliberately game-y |
| **VRoid Studio** | Yes | Anime | Wrong style for this game, and no realistic option |
| **Blender + free base meshes, sculpted by you** | Yes | As realistic as your skill | The honest answer, and weeks of learning |
| **Daz Studio** | The software is free | Very | **Not free for games.** The figures and clothing need an interactive licence to ship in a game — read before you invest a weekend |
| **AI 3D generators** (Meshy, Rodin and similar) | Free tiers | Convincing in a still | Topology and rigging are not game-ready; expect to rebuild the mesh |
| **Unity Asset Store / bought characters** | No, usually $20–60 | Often very | The cheapest *reliable* path once you value your time at anything |
| **A modeller, one character** | No | Yes | £50–150 on the usual freelance sites, with the brief above as the spec |

### What I would do in your position

1. **MakeHuman now**, to get a realistic body at 1.78 m in the room, wearing approximations of her clothes. It is free, it takes an
evening, and it teaches you what a character pipeline actually involves.
2. **Keep the primitives version in the blockout** as the fallback, so the room is never blocked on art.
3. **Buy or commission the outfit, hair and glasses later**, when the game is worth it — or model them in Blender over time, starting
with the sweater, because it is the largest shape and the one that reads.

The order matters: body first, clothes second, face last. A realistic face on a badly dressed body still reads as a placeholder.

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
