# Chapter 1 art pass — the Workshop, the case, and Mara

**Written:** 2026-11-27
**Status:** plan and blockout, not final art
**Answers:** what has to be built, at what size, in what order, and what can wait

## The one rule

**Scale first, decoration second.** A room at the right size reads as a room even when everything in it is a grey box; a beautifully textured room at the wrong size never does. So the first pass is a blockout with real dimensions, and nothing gets
modelled until those dimensions stop changing.

## What the player must be able to believe

1. The bench is at hip height and the case on it is the size of a real computer.
2. There is a room around the player: floor, walls, a ceiling height that does not feel like a lift.
3. Something in the room is a computer: a case with a side panel, a monitor, a keyboard.
4. Mara is present enough that the room is not empty while she talks.

## The story the room has to tell

Safehouse 7 was wrecked by the Echo years before the player arrives. This is not a tidy workshop: it is a damaged room
that someone has been slowly making usable again. **Both halves have to be visible** — the wreckage and the repair — because
the story is that the player is helping put something back together.

What that means concretely:

| Sign of damage | Sign of repair |
|---|---|
| Rubble in the corners, none of it swept up | A bench built from scrap, squared and wiped down |
| A patched wall where something came through | The patch is a different colour and newer than the plaster around it |
| Exposed conduit and cable runs | Clipped back into place along the wall, roughly |
| A fallen shelf leaning where it landed | A replacement shelf, level, with two parts boxes on it |
| Dust on every flat surface | A cleared rectangle on the bench where work actually happens |
| A tarp over something too big to move | The tarp is tied, not thrown |
| A work lamp on a cable, not a fitted light | It is positioned where the bench is |

**What this is not:** post-apocalyptic set dressing. No blood, no broken glass underfoot, no flickering horror lighting. The
tone is *aftermath being tidied*, not danger — the player has to feel safe enough to spend seven lessons in this room.

**And the practical rule stands:** a damaged room is still a room you walk through. Every piece of debris sits outside the
path from the doorway to the bench, because a prop that blocks the approach breaks the slice.

## Dimensions

Every number is metres, and the bench is deliberately the one already in the scene — moving it moves the trigger volume, the prompt, and the player's start.

| Object | Size | Position | Notes |
|---|---|---|---|
| Room floor | 8 × 8 | `(0, 0, 0)` | The existing `Floor` plane stays |
| Walls | 8 m wide, 3 m high, 0.1 thick | around the floor | Four walls, one with a doorway gap |
| Ceiling | 8 × 8 | `y = 3` | Optional; helps light behave |
| Bench top | 1.8 × 0.1 × 0.8 | `(0, 0.95, 2)` | Close to the current `(0, 1, 2)`; the 5 cm change is invisible and keeps the top at 1.0 |
| Bench legs | 0.06 × 0.9 × 0.06 | four | Under the corners |
| Case | 0.45 h × 0.20 w × 0.45 d | `(0, 1.23, 2)` | Mid-tower, standing on the bench, side panel facing the player |
| Monitor | 0.55 × 0.33 panel | `(0, 1.35, 2.55)` | On a 0.12 stand, tilted slightly |
| Keyboard | 0.44 × 0.02 × 0.14 | `(0, 1.01, 1.55)` | Front edge of the bench |
| Mouse | 0.06 × 0.03 × 0.10 | `(0.3, 1.01, 1.55)` | |
| Mara | **1.78 tall** (taller than the 1.6 m player eye), 0.34 wide | `(-1.7, 0, 1.3)` | Facing the bench, left of the player. The first attempt was 0.9 wide and stood in the view like a pill; humans are narrow |

Player eye height stays **1.6 m**. If that number changes, everything reads wrong: the bench becomes a table or a wall.

## Surfaces

No textures yet, and none are needed for this stage: URP Lit's **metallic** and **smoothness** do most of the work, and they
are numbers rather than assets. The builder sets all of these, so the table and the build cannot drift apart.

| Surface | Colour | Metallic | Smoothness | Reads as |
|---|---|---|---|---|
| Floor | `#262a30` | 0.00 | 0.02, **specular off** | worn concrete, no sheen at all |
| Walls | `#1a1f26` | 0.00 | 0.04, specular off | painted plaster, flat |
| Ceiling | `#151a20` | 0.00 | 0.02, specular off | darker than the walls, so the room has a top |
| Bench top and apron | `#464d55` | 0.65 | 0.32 | brushed steel |
| Legs, brackets, plugs | `#4a5158` | 0.80 | 0.30 | bare metal |
| Case shell | `#171b20` | 0.35 | 0.42 | black anodised |
| Case side panel | `#0d1a2b` | 0.20 | 0.62 | tinted glass; matches the desktop's background |
| Monitor panel | `#0b1524` | 0.10 | 0.55 | a dark screen, switched off |
| Mara (placeholder) | `#7f8fa6` | 0.00 | 0.12 | cloth, deliberately quiet |
| Ambient light | `#2b3240` | — | — | dark corners, not black ones |
| Rubble | `#3b3a37` | 0.00 | 0.05, specular off | broken plaster and stone, dirty |
| Wall patch | `#2e333a` | 0.00 | 0.05, specular off | newer plaster, a shade lighter than the wall |
| Exposed conduit | `#5a4a3c` | 0.55 | 0.35 | rusted metal |
| Tarp | `#3d4a5a` | 0.00 | 0.08, specular off | heavy cloth, dull |

**Concrete has no sheen.** The first pass gave the floor 0.18 smoothness and the owner's verdict was that it looked shiny —
correct: a bright fill light close to a slightly glossy floor reads as plastic. It is at 0.02 with the specular highlight
switched off, and the fill light was lifted from 2.2 m to 2.6 m and dimmed, so it stops pooling on the floor.

Two of these are load-bearing for reading the room: the floor is **darker than the walls are light**, which stops it looking
like a sheet of paper, and the bench is the only metallic surface at eye level, which is why the eye finds it.

## Lighting

1. **Key**: one directional light, 45° down, slightly warm (`#fff4e0`), shadows on.
2. **Fill**: one point light over the bench at 2.6 m, cool and dim (intensity 1.1, range 5.5), so the case is readable
   from the player's side without pooling on the floor.
3. **Ambient**: a low flat ambient, not black — an unlit corner in a learning game reads as a bug.

Reduced-motion players get nothing extra: lighting does not animate.

## Post-processing, in plain terms

"Post" means after: the scene is drawn first, and then the picture of it is edited before it reaches the screen — like a
photo filter, applied to every frame rather than to one photograph. Nothing in the room changes, only the image of it.

| Effect | What it does | Verdict here |
|---|---|---|
| Tonemapping | Compresses brightness so the image looks photographed rather than computed | **Yes.** The single biggest improvement to flat lighting |
| Bloom | Bright areas glow slightly, as a lens does | **Yes, gently** — indicators and the monitor feel physical |
| Vignette | Darkens the frame's corners | **Yes, lightly** — it moves the eye to the bench |
| Colour grading | Shifts the whole palette's warmth and contrast | **Yes** — turns colours into a mood |
| Ambient occlusion | Darkens where surfaces meet | **Yes if it costs nothing** — stops boxes looking like they float |
| Anti-aliasing | Smooths jagged edges | **Yes.** Unsmoothed 90° walls are the classic unfinished look |
| Depth of field | Blurs what is out of focus | **No** — it would blur the bench the player is learning to look at |
| Motion blur | Smears movement | **No** — a vestibular trigger, and this project bans motion without an equivalent |
| Chromatic aberration, film grain | Simulated lens and film faults | **No** — less legible for no gain in the story |

**The rule that makes the choices:** post-processing may change how the room *feels*, and may not change what the player can
*read*. A vignette that hides the edge of the screen, a blur that softens a label, or motion that cannot be switched off all
fail that rule. Every effect must be removable, and the scene must stand up with the volume disabled.

It costs a Global Volume object and one profile asset, and it comes **after** lighting, because it enhances a picture rather
than fixes one.

## Mara

She is a **placeholder figure in this pass**: a body and a head, 1.7 m tall and half a metre wide, at `(-1.7, 0, 1.3)`, in a muted colour so she does not out-shout the bench. No dialogue is attached to her in the world — her lines stay in the page, which is where a screen reader can read them.

What the real Mara needs, when someone can model her: a human silhouette at 1.7 m, a head that reads as looking at the player, and no animation beyond standing and turning. A spoken-line indicator in the world is **not** needed, because her lines are already text in the page.

## Order of work

| Step | State | What it covers |
|---|---|---|
| 1. Blockout | **Done** | `unity/Editor/WorkshopBlockout.cs` builds the room, bench legs, case, monitor, peripherals and Mara at these numbers |
| 2. Materials | **Done** | Metallic and smoothness in the builder; concrete is matte with its specular highlight off |
| 3. Props | **Done, first pass** | Ceiling fixture, wall shelf with two parts boxes, a whiteboard behind the bench, a tool tray on it |
| 4. Mara | **Placeholder in place** | A body and a head at 1.7 m, half a metre wide, muted. A modelled figure replaces her when there is one |
| 5. Lighting | **First pass** | Key directional plus a calm fill at 2.6 m, low ambient. No post-processing volume yet |
| 6. Textures | **Not started** | Only if the flat surfaces still read as flat on a real monitor |

Each step so far is one menu item (**Safehouse → Build the Workshop blockout**), so the whole look comes back after
deleting `Workshop (blockout)`. That is deliberate: a look assembled by hand is a look nobody can rebuild.

## Where art comes from

| Route | Good for | Cost | Caution |
|---|---|---|---|
| Unity Asset Store | props, materials | free and paid | check the licence allows commercial use |
| Kenney, Poly Haven | props, textures, HDRIs | free, CC0 | CC0 is the safest licence to ship |
| Blender | the case, the bench, Mara | free, your time | a case is boxes; a person is not |
| Primitives + materials | the blockout, and a shippable greybox | free, now | reads as a test, not a game |

**Rule:** every asset gets its licence and source written into `docs/art-pass.md`'s asset table when it is added, before it goes in the scene. An unlicensed asset found later is a rework.

## What this pass does not do

- It does not make the room final. It makes it *correct* — and now furnished with the flat-coloured props listed above.
- It does not add a modelled Mara, textures, or a post-processing volume.
- It does not touch the pages, the lesson, or the rebuild.
- It does not add sound.
