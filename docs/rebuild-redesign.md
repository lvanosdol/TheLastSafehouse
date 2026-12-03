# Rebuild redesign — a machine you put parts into

**Written:** 2026-11-27
**Status:** plan, agreed with the owner, not built
**Replaces:** the two-column board in `prototype/assembly.html` (task 7), which the playtest judged to be the matching task again with longer words
**Evidence:** the tester's verdict in `docs/playtests/2026-11-27-lesson-1.md` — *"felt exactly like a quiz… pretty much the same as the first task"*, and the request that follows it: *"pick up actual components and put them into the actual computer … the spots in the computer where the components go could highlight"*

## What changes and what does not

The board becomes a **case with places in it**. Parts lie on the bench; you pick one up; the places that will take it light up; you put it in.

What stays, because it already works and was verified: the twelve parts, the thirteen places and their physical dependencies, the four real diagnostics, Mara's explanations, the POST block and the story beat, the keyboard-with-a-mouse-path rule, and the single-file page.

## The three regions

The page shows the machine as three areas, top to bottom:

```text
┌──────────────── inside the case ─────────────────┐
│  CPU socket        Memory slots                  │
│  Top of processor  CPU fan header                │
│  Standoffs         M.2 slot                      │
│  PCIe slot         24-pin board power            │
│  CPU power socket  Power supply bay              │
└──────────────────────────────────────────────────┘
┌──────────────── rear of the case ────────────────┐
│  Graphics card port       Motherboard video port │
│  Mains, keyboard, mouse                          │
└──────────────────────────────────────────────────┘
┌──────────────── on the bench ────────────────────┐
│  [processor] [memory] [cooler] [fan cable] …     │
└──────────────────────────────────────────────────┘
```

Drawn with CSS borders and labels, not an image and not a canvas. Every place is a **button with a visible name**, so the machine is usable with the screen reader, at 124% text size, and with no colour vision. A picture with hotspots would be unusable for all three, which is the mistake this design exists to avoid.

## The thirteen places

| Place | Takes | Will not take it until |
|---|---|---|
| CPU socket | Processor | — |
| Memory slots | Memory | the board is still on the bench |
| Top of the processor | Cooler | the processor is fitted |
| CPU fan header | Fan cable | the cooler is fitted |
| Standoffs in the case | Motherboard | processor, memory, cooler and fan cable are fitted |
| M.2 slot | SSD | the board is in the case |
| Power supply bay | Power supply | — |
| 24-pin board power | 24-pin cable | the board and the power supply are fitted |
| CPU power socket | CPU power cable | the board and the power supply are fitted |
| PCIe slot | Graphics card | the board is in the case |
| Graphics card port (rear) | Monitor cable | the card is fitted |
| Motherboard video port (rear) | Monitor cable | the board is in the case — **accepted, and it is the trap** |
| Case rear: mains, keyboard, mouse | Peripherals | the power supply is fitted |

Two kinds of refusal, and they are different sentences:

- **"That does not fit there."** — wrong place. No hint at the right one.
- **"It cannot go there yet: there is nothing under it."** — right place, not possible yet, and it says so plainly.

## Pictures of the parts

The owner asked for each part to be pictured, "so they are familiar with what each part looks like when they get to the
rebuild". There is no art pipeline and photographs would mean licensed assets, so the pictures are **schematic drawings
written as inline SVG** in the page:

| Part | The drawing |
|---|---|
| Processor | A square with a contact grid and one corner marked |
| Memory | A long stick with its off-centre notch |
| Cooler | A circle with fan blades over a square base |
| Fan cable | A two-wire lead with a small header plug |
| Motherboard | A board outline with socket, slots and a 24-pin edge |
| SSD | A short M.2 stick with its notch and screw hole |
| Power supply | A box with a fan grille and a rocker switch |
| 24-pin cable | A wide two-row plug |
| CPU power cable | A smaller four-plus-four plug |
| Graphics card | A long card with a bracket and a fan |
| Monitor cable | A plug with a D-shaped shell |
| Peripherals | A keyboard and mouse silhouette |

The same drawings appear in the **lesson's parts guide**, so the player meets each part's picture while learning its purpose
and then recognises it on the bench. That is the whole point of adding them, and it means the lesson page changes too.

For a screen reader the drawings are decorative — `aria-hidden` — because the part's name is already the button's text. Nobody
has to interpret a picture to use the page.

## Picking up: nothing is revealed

**Revised 2026-11-27 at the owner's instruction.** The first plan had the places light up and say "fits". That is the
answer handed over before the player has thought about it, and it turns the rebuild into the matching task with pictures.

So:

- picking a part up marks **nothing** and says nothing about where it goes;
- a place never says what it takes, and never says whether the held part fits;
- trying a place is how you find out. A wrong place says only **"That does not fit there."** — it does not name the
  right one, because that would be doing the thinking;
- a place that is right but not ready says so **explicitly**, so it is never confused with the wrong place:
  "It cannot go there yet: there is nothing under it." The owner asked for that wording after trying it — "does not
  fit" and "cannot go there yet" are different messages, and the player needs to know which one they hit

The machine still refuses what is physically impossible, and it still never punishes an attempt.

## Help, only when asked

- **Pressing the power button** is how a build is tested. If it will not start, Mara explains the fault in the machine's own
  words — fans that start and stop, a memory detection error, no signal — which is the lesson.
- **"Ask Mara for a hint"** is there for a player who is stuck. It names what has not gone in yet ("the processor is still
  on the bench") and never where it goes. It can be pressed as often as wanted, and costing nothing is the point.

## Mouse and keyboard, same state

| | Mouse | Keyboard |
|---|---|---|
| Pick up | Drag a part from the bench | Enter on a part on the bench |
| Find a place | Drag the part over the places and try one | Focus moves to the first place; Tab walks them, all silent about whether they fit |
| Put in | Drop on a place | Enter on the place |
| Put back | Drop anywhere on the bench | Escape, or Enter on the held part again |

After a part goes in, focus moves to the next part on the bench, so a build is Enter, Enter, Enter — the same rhythm the matching task now has, and for the same reason.

## The four faults, unchanged

They still come from the state, not from the order, and they still read like the machine:

| Condition | What it says |
|---|---|
| Mains not connected | Nothing happens. No fans, no lights. |
| Power supply switch off | Nothing happens. No fans, no lights. |
| No 24-pin cable | No response at all. |
| No CPU power cable | The fans start for a second, then stop. No POST, no display. |
| Clips open | POST beeps: memory detection error. |
| No cooler | POST starts, then the machine shuts itself down within seconds. |
| No SSD | POST: COMPLETE / STORAGE: NOT DETECTED / No boot device found. |
| Monitor in the board port | POST: COMPLETE / MONITOR: NO SIGNAL |

Mara explains **every** occurrence, not only the first of each kind — the owner's call. A player who hits the same refusal
twice is telling you the first explanation did not land, so repeating it is the useful behaviour.

"Close the memory clips" / "Switch the power supply on" / "Press the power button" stay as they are, and **pressing the
power button is the only way to check a build**. There is no "check my answers" here: the lesson is to read the machine,
not to ask it.

## Accessibility requirements, as acceptance criteria

1. Every part and every place is a real button with a name that states its state, and every part carries a schematic drawing
   that the reader ignores and the eye recognises.
2. Nothing depends on colour, drag, or a pointer.
3. Picking up, placing, refusing and returning are each announced once. No place ever reveals what it takes.
4. Focus always lands somewhere sensible: first fitting place on pick-up, next part after placing.
5. A refusal names the part and the reason, and costs nothing.
6. Works at 950 px wide and at 124% text with no overflow or clipping.
7. Reduced motion removes every transition; high contrast keeps every border visible.
8. `npm test` covers all of the above; the NVDA steps are added to the playtest script.

## Test plan

The existing 31 build checks are rewritten rather than extended, because the interaction changes shape. New coverage:

- the three regions and all thirteen places exist as named buttons;
- picking up marks exactly the places that fit, and only those;
- the keyboard path: pick up, first fitting place focused, Enter places, focus moves on;
- Escape returns a held part;
- drag and drop still places a part;
- both refusal sentences, for their own conditions;
- all four faults, the missing-part messages, the POST block, the story beat;
- no overflow at 950 px and 124%.

## Migration

- `prototype/assembly.html` is replaced in place; the page keeps its name, so the host, the links and `sync-prototype.sh` are untouched.
- `prototype/lesson-1.html` gains the same drawings beside each part in its guide, so the pictures are learned before
  they are needed. New stamp: `lesson page v7`.
- The data model stays: parts, places, dependencies, diagnostics. Only the rendering and the interaction change.
- The version stamp goes to `build page v7`.
- When it lands, the playtest script's build steps are rewritten for the new interaction, and one run confirms them.

## Not in this redesign

- Art beyond the part drawings. The case is CSS and labels; no models, no photographs, no image files — the drawings are
  inline SVG so the page stays one file.
- Sound.
- Any change to the lesson page, the matching task, or the bench interaction in Unity.
