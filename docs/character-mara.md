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

## Build her, step by step, in this order

Six phases. Do them in order and stop at the end of each one: every phase ends with something you can look at, and a phase that
fails is cheaper to fix before the next one starts.

**Time, honestly:** phase 1 is an evening, phase 2 is an hour, phase 3 is an hour, and phases 4–5 are the ones that never quite
finish. The primitives version stays in the room until phase 4 passes, so the game is never waiting on this.

### Phase 1 — The body (MakeHuman)

1. **Download the community bundle**, not a bare installer:
   `https://files.makehumancommunity.org/releases/makehuman-community-1.3.0-windows.zip` (about 325 MB). Free, no account.
   The bundle is the right one because **the asset repository went offline in October 2026** — the in-app asset downloader points
   at it — while the bundle carries the clothes and hair inside the zip. The project's own notice: *"the forum and the asset repo is
   likely to be down for some time … the static site with the asset packs and the github repos are still online."* GitHub releases
   are the other live source: `github.com/makehumancommunity/makehuman/releases`.
2. Unzip it anywhere outside `Program Files` (it writes its settings next to itself), and run `makehuman.exe`.
3. Open it. You get a naked human in the middle of the screen, and tabs on the left: *Modelling*, *Geometries*, *Materials*.
4. **Modelling → Main**: set **Gender** to the female end, **Age** to about 0.5, and **Muscle** low.
5. **Modelling → Measure**: set **Height** to **1.78 m**. This is the one number that has to be right; everything else is taste.
6. **Modelling → Proportions**: slim her — **Body Proportions** toward the lower end, **Weight** low.
7. **Modelling → Face**: she needs a face that reads at two metres, which is mostly the jaw and the brow. Small changes; stop before
   she looks like a different person.
8. **Geometries → Clothes / Hair**: pick the nearest approximations — trousers, a top, boots. They will not be her clothes. That is
   expected; this phase is the body.
9. **Files → Save** your character (`.mhm`) so you can come back and change one slider later.
10. **Files → Export → Mesh**: format **FBX**, and leave the scale at 1. Tick nothing else. Save as `mara_body.fbx`.

**You should see:** a file `mara_body.fbx` on disk, and in MakeHuman a 1.78 m woman standing in a T-pose. If she is not in a T-pose,
re-export from **Files → Export** rather than the quick-export button.

> **The other free route: MPFB2.** The same project ships as a **Blender** extension, actively maintained, and it is where you
> would model her sweater, boots, hair and glasses anyway. It needs Blender (free) and the assets from the static site's asset packs.
> Choose it if you would rather learn one program than two; choose the bundle above if you want a body in the room tonight.

### Phase 2 — The rig and an idle (Mixamo)

11. Sign in at `mixamo.com` with a free Adobe account.
12. Click **Upload Character**, choose `mara_body.fbx`, and wait. Mixamo looks for a skeleton; if it cannot find one it offers to
    place markers by hand — put them at wrists, elbows, knees, groin and chin.
13. It shows your character rigged. **Do not** pick one of Mixamo's animations yet: click **Find Animations**, search `idle`, and
    pick one that stands still and breathes. Nothing that walks, gestures or folds arms — she is listening, not performing.
14. Set **Format: FBX Binary**, **Skin: With Skin**, **Frames per second: 30**, **Keyframe Reduction: none**.
15. Download. You get one FBX containing the mesh, the skeleton and the animation.

**You should see:** a single `.fbx` file a few megabytes in size, and in the Mixamo preview your character standing and breathing.

### Phase 3 — Into the room (Unity)

16. In Unity, create `Assets/Art/Mara/` and drag the FBX in. Wait for the import spinner.
17. Select the model → **Inspector → Rig** tab → **Animation Type: Humanoid** → **Apply**. Without this, no humanoid animation will
    ever play on her.
18. Open the **Animation** tab on the same file. If no clip is listed, the download had no animation selected — go back to Mixamo, click the idle so it plays, and download again. If a clip is listed, note that in the Project panel it lives **inside** the model: click the arrow (▸) beside the file to see it as a child. Select the clip, tick **Loop Time**, **Apply**.
19. Select **the Mixamo file**, not the MakeHuman export — the Mixamo one carries the mesh, the skeleton and the idle in one. Drag it into the **Scene**, and delete any other Mara from the Hierarchy so there is only one. Put it at `(-1.7, 0, 1.3)`, rotation `(0, 0, 0)` so she faces
    the bench.
20. **Measure her instead of guessing.** Select her in the Hierarchy and use **Safehouse → Measure the selected object**: the Console prints her width, height and depth in metres, and where her feet sit. She should read about **1.78 tall** with feet at **0.00**. Measure the Player for a reference — that reads 1.80.
21. **Before touching the import, look at the object.** If she is huge, first check the **Scale** on the object in the Hierarchy: a manual scale is the commoner cause, and scaling the import on top of it makes her microscopic (a 1.78 m character at `0.01` is 1.78 cm). Set the object to `(1, 1, 1)` and the import to `1`, then measure.
22. Check her height against something you know: the **Player capsule is 1.8 m** and the **bench top is at 1.05 m**, so her head
    should be level with the capsule's top and the bench should reach her waist. If she is **100× too big** — the usual case, because
    Mixamo exports centimetres — set **Model → Scale Factor `0.01`** and **Apply**. Ten times too big means decimetres: `0.1`.
    Fix it here and not on the object's Scale, or the animation will slide and strain.
23. **Textures.** MakeHuman writes its textures as **separate image files beside the FBX** — skin, eyebrows, lashes, hair,
    clothes — and Unity imports only the mesh, so she arrives chalk white until they are in:
    - drag the `.png` files into `Assets/Art/Mara` (the FBX is already imported; do not drag it again);
    - select each image: **Texture Type Default**, **sRGB** ticked, and **Alpha Is Transparency** for hair, brows and lashes.
24. **Materials.** Materials inside an FBX are effectively read-only, so extract them first: select the model → **Materials** tab →
    **Extract Materials…** into `Assets/Art/Mara/Materials`. Then for each material set **Shader** to
    `Universal Render Pipeline/Lit` and drag its texture onto **Base Map**.
    - **Hair, brows and lashes need Alpha Clipping ticked**, or they render as solid rectangles around her head.
    - Pink means the shader is still built-in; white means the shader is right and the base map is missing.
25. **Animation:** in the Project panel, right-click → **Create → Animation → Animator Controller**, name it `MaraIdle`. Drag the
    idle clip into it as the default state. Select the model in the Scene and drag `MaraIdle` onto it — Unity adds an **Animator**.
26. Press **Play**. She should be breathing.

**You should see:** a person, not a pink statue, standing still and breathing, at the left of the bench.

### Phase 4 — The check that decides whether she stays

27. Play, walk to the bench, and look left. Ask three things:
    - Does she read as **a person** at two metres?
    - Does she **stand on the floor**, not sunk into it or hovering?
    - Does she **face the bench**, not the wall behind her?
28. She must not block the walk from the doorway to the bench. If she does, move her X to `-2.2` rather than changing the room.
29. Press **E** at the bench. The lesson must open exactly as before — nothing about her is part of the lesson.
30. If phase 4 passes, delete `Mara (placeholder)` from `Workshop (blockout)` — the stand-in is there only until a real character is in the room, and two figures at the same spot is one too many. The builder now **skips the placeholder whenever a skinned character is already in the scene**, so rebuilding the blockout no longer puts her back. **If it fails, stop and keep the primitives**: a
    placeholder that reads correctly beats a model that does not.

### Phase 5 — Her, rather than a mannequin (later, when it is worth it)

31. **The sweater first.** It is the largest shape and the one the eye catches: a long open black layer over a white tee. Model it in
    Blender over her existing mesh, or buy a clothing asset and fit it.
32. **Then the boots**, because they change her posture and how she stands.
33. **Then hair** — a messy bun with loose strands — and the **glasses**, which are the smallest and most characterful detail and the
    one that will still read in a small window.
34. Every asset added gets its source and licence written into `docs/art-pass.md` before it goes in the scene.

### Phase 6 — Undoing any of it

35. Delete the model from the Scene, or disable it. The lesson, the trigger and the pages do not depend on her.
36. To get the primitives version back: delete `Workshop (blockout)`, then **Safehouse → Build the Workshop blockout**. She is rebuilt
    with it, at 1.78 m, to the brief.

### When it goes wrong

| What you see | What it is |
|---|---|
| She is **pink** | Materials still on a built-in shader. Phase 3, step 20 |
| She **slides without animating**, or stands in a T-pose | Rig is not **Humanoid**, or the Animator has no clip. Phase 3, steps 16 and 21 |
| She is **100× too big** | Mixamo exports centimetres; Unity reads a unit as a metre, so 178 cm arrives 178 m tall | **Model → Scale Factor `0.01`** → Apply. **10×** means decimetres: `0.1`. Already metres: `1` |
| Right size, but the **animation slides or strains** | Scale applied on the object instead of the import | Set the object's Scale to `(1,1,1)` and fix **Model → Scale Factor** |
| She is **knee-deep in the floor** | Her pivot is not at her feet. Move her up until the boots touch `y = 0` |
| She **faces the wall** | Rotation `(0, 0, 0)` faces +Z, which is the bench. Check the import's forward axis |
| The import takes forever, or Unity hangs | A very dense mesh. Re-export at a lower subdivision in MakeHuman |
| Warnings: `Mesh … has no normals. Recalculating normals.` | MakeHuman exports without normals; Unity computes them. Harmless unless the shading looks faceted | Set **Model → Normals: Calculate** and Apply, or recalculate in Blender with **Shift+N** and re-export |
| Stray **cubes or thin shapes at her joints** | MakeHuman helper geometry, never meant to be drawn | Delete those meshes under the model in the Project panel |
| **No clip under the FBX**, or a file called `Standing Idle` that will not drag | Mixamo names the download after the animation, so the model and the clip share a name. The clip is a **child** reached with the arrow (▸) beside the file. If there is no child, the download had no animation selected | Expand the arrow and drag the child into the Animator grid. If there is no child, go back to Mixamo, **click the idle so it plays**, then download with FBX Binary / With Skin / 30 fps |
| **Two Maras** in the room, one in a T-pose | Both the MakeHuman export and the Mixamo download are in the Scene. The Mixamo file carries the mesh, the skeleton and the idle; the MakeHuman one is superseded | Delete the one without an Animator **from the Hierarchy** — the file can stay in the Project folder as the backup |
| She arrives as **six or seven meshes** | Normal: body, hair, brows, lashes, eyes, clothing | Nothing to fix. The Humanoid rig is set on the model; the material fix is per material |
| The **asset downloader** inside MakeHuman does nothing | The asset repository is offline (October 2026) | Use the community bundle zip, which carries the assets |

## What she does not need

- **A voice, or dialogue attached to her body.** Her lines are text in the page, where a screen reader reads them.
- **Anything interactive.** Walking up to her does nothing, by design.
- **More than one animation.** Standing and breathing, for now.

## Acceptance

1. At two metres she reads as a person, not a shape.
2. She is the lightest or warmest thing in a cold room.
3. Nothing about her suggests the Chapter 1 reveal.
4. If the model is deleted, the lesson still works — nothing depends on her.
