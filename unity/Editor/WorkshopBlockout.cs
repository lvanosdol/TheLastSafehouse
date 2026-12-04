// Builds the Workshop as a blockout: a room at real size, a bench, a case, a
// monitor and a placeholder for Mara, all placed from the dimensions in
// docs/art-pass.md.
//
// Why a menu item rather than hand-placing thirty primitives: the numbers are
// the design, and typing them once in code means they can be checked, argued
// with and rebuilt. Scale is the thing that makes a room read as a room, so it
// is the one thing that should not depend on dragging things carefully.
//
// Editor-only. It creates geometry; it does not delete anything already in the
// scene, so the Floor, Bench, Player and trigger you already have are left
// alone.

using UnityEngine;
using UnityEditor;

namespace Safehouse.Workshop.EditorTools
{
    public static class WorkshopBlockout
    {
        private const string RootName = "Workshop (blockout)";

        // A surface is a colour plus the two numbers that decide what it looks like:
        // metallic and smoothness. Named so the tables in docs/art-pass.md and the
        // build stay the same list.
        private struct Surface
        {
            public readonly Color Colour;
            public readonly float Metallic;
            public readonly float Smoothness;
            public readonly bool Specular;
            public readonly float Emission;

            public Surface(Color colour, float metallic, float smoothness, bool specular = true, float emission = 0f)
            {
                Colour = colour;
                Metallic = metallic;
                Smoothness = smoothness;
                Specular = specular;
                Emission = emission;
            }
        }

        // Concrete: no sheen at all. Smoothness near zero and the specular
        // highlight switched off, or a bright fill light turns the floor to plastic.
        private static readonly Surface Floor = new Surface(Hex("262a30"), 0f, 0.02f, false);
        private static readonly Surface Wall = new Surface(Hex("1a1f26"), 0f, 0.04f, false);
        private static readonly Surface Ceiling = new Surface(Hex("151a20"), 0f, 0.02f, false);
        private static readonly Surface Bench = new Surface(Hex("464d55"), 0.65f, 0.32f);
        private static readonly Surface Case = new Surface(Hex("171b20"), 0.35f, 0.42f);
        private static readonly Surface CasePanel = new Surface(Hex("0d1a2b"), 0.2f, 0.62f);
        private static readonly Surface Screen = new Surface(Hex("0b1524"), 0.1f, 0.55f);
        private static readonly Surface Metal = new Surface(Hex("4a5158"), 0.8f, 0.3f);
        private static readonly Surface Mara = new Surface(Hex("7f8fa6"), 0f, 0.12f);
        private static readonly Surface Rubble = new Surface(Hex("3b3a37"), 0f, 0.05f, false);
        private static readonly Surface Patch = new Surface(Hex("2e333a"), 0f, 0.05f, false);
        private static readonly Surface Tarp = new Surface(Hex("3d4a5a"), 0f, 0.08f, false);
        private static readonly Surface Cable = new Surface(Hex("6b7076"), 0.6f, 0.35f);
        private static readonly Surface Junction = new Surface(Hex("4a4f55"), 0.4f, 0.3f);
        private static readonly Surface FreshPlaster = new Surface(Hex("5a626b"), 0f, 0.04f, false);
        private static readonly Surface Seam = new Surface(Hex("1d2126"), 0f, 0.03f, false);
        private static readonly Surface LampShade = new Surface(Hex("53585e"), 0.7f, 0.4f);
        private static readonly Surface Bulb = new Surface(Hex("fff0cc"), 0f, 0.2f, false, 1f);
        private static readonly Surface Skin = new Surface(Hex("c8a58a"), 0f, 0.3f);
        private static readonly Surface Hair = new Surface(Hex("4a3325"), 0f, 0.25f);
        private static readonly Surface Glasses = new Surface(Hex("14161a"), 0.3f, 0.6f);
        private static readonly Surface Shirt = new Surface(Hex("e8e6e1"), 0f, 0.1f, false);
        private static readonly Surface Denim = new Surface(Hex("3b4a5c"), 0f, 0.12f, false);
        private static readonly Surface Wool = new Surface(Hex("15171a"), 0f, 0.08f, false);
        private static readonly Surface Boot = new Surface(Hex("101214"), 0.1f, 0.45f);

        [MenuItem("Safehouse/Build the Workshop blockout")]
        public static void Build()
        {
            if (GameObject.Find(RootName) != null)
            {
                Debug.LogWarning("[WorkshopBlockout] A blockout already exists. Delete it first if you want a fresh one.");
                return;
            }

            var root = new GameObject(RootName);

            BuildRoom(root.transform);
            BuildBench(root.transform);
            BuildCase(root.transform);
            BuildMonitor(root.transform);
            BuildPeripherals(root.transform);
            BuildMara(root.transform);
            BuildDamage(root.transform);
            BuildProps(root.transform);
            BuildLights(root.transform);

            // Low flat ambient, so the corners are dark without being black.
            RenderSettings.ambientLight = Hex("2b3240");

            Debug.Log("[WorkshopBlockout] Built the Workshop at real scale. The bench top sits at y = 1.0, " +
                      "the player's eye at 1.6, and the case is a 45 cm mid-tower.");
        }

        private static void BuildRoom(Transform root)
        {
            // 8 x 8, walls 3 high, one gap for a doorway on the -X wall.
            // The north wall is in four pieces around a hole at x 1.0..2.2, y 0.8..2.2,
            // so the rubble on the floor has somewhere to have come from.
            Box(root, "Wall North Left", new Vector3(-1.5f, 1.5f, 4f), new Vector3(5f, 3f, 0.1f), Wall);
            Box(root, "Wall North Right", new Vector3(3.1f, 1.5f, 4f), new Vector3(1.8f, 3f, 0.1f), Wall);
            Box(root, "Wall North Below Hole", new Vector3(1.6f, 0.4f, 4f), new Vector3(1.2f, 0.8f, 0.1f), Wall);
            Box(root, "Wall North Above Hole", new Vector3(1.6f, 2.6f, 4f), new Vector3(1.2f, 0.8f, 0.1f), Wall);

            // Behind the gap: darkness, so it reads as a hole rather than a panel.
            Box(root, "Hole Recess", new Vector3(1.6f, 1.5f, 4.35f), new Vector3(1.2f, 1.4f, 0.6f), Seam);

            // Broken edges: a few chunks still clinging to the opening.
            Box(root, "Hole Edge A", new Vector3(1.0f, 1.9f, 3.94f), new Vector3(0.16f, 0.5f, 0.05f), Wall, new Vector3(0f, 0f, 12f));
            Box(root, "Hole Edge B", new Vector3(2.2f, 1.1f, 3.94f), new Vector3(0.18f, 0.42f, 0.05f), Wall, new Vector3(0f, 0f, -9f));
            Box(root, "Wall South", new Vector3(0f, 1.5f, -4f), new Vector3(8f, 3f, 0.1f), Wall);
            Box(root, "Wall East", new Vector3(4f, 1.5f, 0f), new Vector3(0.1f, 3f, 8f), Wall);

            // Two pieces on the west, leaving a 1.1 m doorway at z = 1.5. The gap has
            // a wall 60 cm behind it, so it reads as a way out without letting the
            // player walk off the edge of the floor.
            Box(root, "Wall West A", new Vector3(-4f, 1.5f, -1.95f), new Vector3(0.1f, 3f, 4.1f), Wall);
            Box(root, "Wall West B", new Vector3(-4f, 1.5f, 3.15f), new Vector3(0.1f, 3f, 1.7f), Wall);
            Box(root, "Wall Behind Doorway", new Vector3(-4.6f, 1.5f, 1.5f), new Vector3(0.1f, 3f, 1.5f), Wall);
            Box(root, "Doorway Return", new Vector3(-4.3f, 1.5f, 1.5f), new Vector3(0.6f, 3f, 0.1f), Wall);

            Box(root, "Ceiling", new Vector3(0f, 3f, 0f), new Vector3(8f, 0.1f, 8f), Ceiling);

            // The floor plane already in the scene stays; this is only a skirt for
            // the blockout if someone builds it in an empty scene.
            if (GameObject.Find("Floor") == null)
                Box(root, "Floor", new Vector3(0f, -0.05f, 0f), new Vector3(8f, 0.1f, 8f), Floor);
        }

        private static void BuildBench(Transform root)
        {
            // The existing Bench top is kept: moving it moves the trigger, the
            // prompt and the player's start.
            var legHeight = 0.9f;
            var xs = new[] { -0.82f, 0.82f };
            var zs = new[] { 1.66f, 2.34f };

            foreach (var x in xs)
            {
                foreach (var z in zs)
                {
                    Box(root, "Bench Leg", new Vector3(x, legHeight / 2f, z),
                        new Vector3(0.06f, legHeight, 0.06f), Metal);
                }
            }

            Box(root, "Bench Apron", new Vector3(0f, 0.88f, 2f), new Vector3(1.7f, 0.06f, 0.74f), Bench);
        }

        private static void BuildCase(Transform root)
        {
            // Bottom of the case sits on the bench top, which is at 1.05 in this scene.
            var centre = new Vector3(0f, 1.28f, 2f);

            Box(root, "Case Shell", centre, new Vector3(0.2f, 0.45f, 0.45f), Case);
            Box(root, "Case Side Panel", centre + new Vector3(-0.105f, 0f, 0f),
                new Vector3(0.01f, 0.42f, 0.42f), CasePanel);

            // A power button, at the height a real one sits.
            Box(root, "Case Power Button", centre + new Vector3(0f, 0.19f, 0.2f),
                new Vector3(0.025f, 0.01f, 0.025f), Metal);
        }

        private static void BuildMonitor(Transform root)
        {
            Box(root, "Monitor Stand", new Vector3(0f, 1.04f, 2.55f), new Vector3(0.16f, 0.08f, 0.14f), Metal);
            Box(root, "Monitor Stem", new Vector3(0f, 1.16f, 2.55f), new Vector3(0.05f, 0.2f, 0.05f), Metal);
            Box(root, "Monitor", new Vector3(0f, 1.35f, 2.55f), new Vector3(0.55f, 0.33f, 0.03f), Screen);
        }

        private static void BuildPeripherals(Transform root)
        {
            Box(root, "Keyboard", new Vector3(0f, 1.01f, 1.55f), new Vector3(0.44f, 0.02f, 0.14f), Metal);
            Box(root, "Mouse", new Vector3(0.3f, 1.02f, 1.55f), new Vector3(0.06f, 0.03f, 0.1f), Metal);
        }

        private static void BuildMara(Transform root)
        {
            // If a real character has been imported, the stand-in is not wanted: rebuilding
            // the blockout must not put a capsule back beside her.
            if (Object.FindAnyObjectByType<SkinnedMeshRenderer>() != null)
            {
                Debug.Log("[WorkshopBlockout] A skinned character is already in the scene, so Mara's placeholder was skipped.");
                return;
            }

            // Primitive stand-in for the decided design: 1.78 m, slim, brown hair in a
            // messy bun, heavy black glasses, jeans and a white tee under a long open
            // black sweater, black knee-high boots. A silhouette to judge in the room,
            // not a finished model.
            var mara = new GameObject("Mara (placeholder)");
            mara.transform.SetParent(root, false);
            mara.transform.localPosition = new Vector3(-1.7f, 0f, 1.3f);

            // Boots to the knee, with a strap, over jeans.
            BootLeg(mara.transform, -0.09f, "Mara Boot L");
            BootLeg(mara.transform, 0.09f, "Mara Boot R");

            Cylinder(mara.transform, "Mara Leg L", new Vector3(-0.09f, 0.66f, 0f), new Vector3(0.1f, 0.24f, 0.1f), Denim);
            Cylinder(mara.transform, "Mara Leg R", new Vector3(0.09f, 0.66f, 0f), new Vector3(0.1f, 0.24f, 0.1f), Denim);

            Box(mara.transform, "Mara Hips", new Vector3(0f, 0.92f, 0f), new Vector3(0.28f, 0.16f, 0.17f), Denim);

            // White tee, tucked in, then the sweater worn open over it.
            Box(mara.transform, "Mara Tee", new Vector3(0f, 1.16f, 0f), new Vector3(0.24f, 0.44f, 0.15f), Shirt);

            Box(mara.transform, "Mara Sweater Back", new Vector3(0f, 1.14f, -0.09f), new Vector3(0.3f, 0.58f, 0.03f), Wool);
            Box(mara.transform, "Mara Sweater Side L", new Vector3(-0.155f, 1.14f, 0f), new Vector3(0.03f, 0.58f, 0.18f), Wool);
            Box(mara.transform, "Mara Sweater Side R", new Vector3(0.155f, 1.14f, 0f), new Vector3(0.03f, 0.58f, 0.18f), Wool);
            Box(mara.transform, "Mara Sweater Front L", new Vector3(-0.095f, 1.13f, 0.085f), new Vector3(0.09f, 0.56f, 0.025f), Wool);
            Box(mara.transform, "Mara Sweater Front R", new Vector3(0.095f, 1.13f, 0.085f), new Vector3(0.09f, 0.56f, 0.025f), Wool);

            // Sleeves, long and black, with pale hands.
            Cylinder(mara.transform, "Mara Arm L", new Vector3(-0.19f, 1.08f, 0f), new Vector3(0.09f, 0.26f, 0.09f), Wool);
            Cylinder(mara.transform, "Mara Arm R", new Vector3(0.19f, 1.08f, 0f), new Vector3(0.09f, 0.26f, 0.09f), Wool);
            Sphere(mara.transform, "Mara Hand L", new Vector3(-0.19f, 0.8f, 0.02f), new Vector3(0.07f, 0.09f, 0.07f), Skin);
            Sphere(mara.transform, "Mara Hand R", new Vector3(0.19f, 0.8f, 0.02f), new Vector3(0.07f, 0.09f, 0.07f), Skin);

            Cylinder(mara.transform, "Mara Neck", new Vector3(0f, 1.44f, 0f), new Vector3(0.06f, 0.05f, 0.06f), Skin);
            Sphere(mara.transform, "Mara Head", new Vector3(0f, 1.6f, 0f), new Vector3(0.19f, 0.22f, 0.19f), Skin);

            // Hair: a cap over the back of the head, and the bun.
            Sphere(mara.transform, "Mara Hair", new Vector3(0f, 1.63f, -0.03f), new Vector3(0.2f, 0.2f, 0.2f), Hair);
            Sphere(mara.transform, "Mara Bun", new Vector3(0f, 1.72f, -0.11f), new Vector3(0.11f, 0.1f, 0.11f), Hair);

            // Heavy black glasses, in front of the eyes.
            Box(mara.transform, "Mara Glasses L", new Vector3(-0.055f, 1.61f, 0.095f), new Vector3(0.06f, 0.04f, 0.015f), Glasses);
            Box(mara.transform, "Mara Glasses R", new Vector3(0.055f, 1.61f, 0.095f), new Vector3(0.06f, 0.04f, 0.015f), Glasses);
            Box(mara.transform, "Mara Glasses Bridge", new Vector3(0f, 1.61f, 0.095f), new Vector3(0.03f, 0.01f, 0.015f), Glasses);
        }

        private static void BootLeg(Transform root, float x, string name)
        {
            Cylinder(root, name, new Vector3(x, 0.24f, 0f), new Vector3(0.11f, 0.24f, 0.11f), Boot);
            Box(root, name + " Strap", new Vector3(x, 0.34f, 0.01f), new Vector3(0.115f, 0.03f, 0.115f), Junction);
        }

        private static void Cylinder(Transform parent, string name, Vector3 position, Vector3 scale, Surface surface)
        {
            Primitive(parent, name, position, scale, surface, PrimitiveType.Cylinder);
        }

        private static void Sphere(Transform parent, string name, Vector3 position, Vector3 scale, Surface surface)
        {
            Primitive(parent, name, position, scale, surface, PrimitiveType.Sphere);
        }

        private static void Primitive(Transform parent, string name, Vector3 position, Vector3 scale, Surface surface, PrimitiveType type)
        {
            var part = GameObject.CreatePrimitive(type);
            part.name = name;
            part.transform.SetParent(parent, false);
            part.transform.localPosition = position;
            part.transform.localScale = scale;
            Paint(part, surface);
        }

        private static void BuildDamage(Transform root)
        {
            // Safehouse 7 was wrecked by the Echo. Everything here sits outside the
            // walk from the doorway to the bench: rubble under its own hole, not scattered
            // across the floor for no reason.

            var rubble = new[]
            {
                new Vector3(1.6f, 0.16f, 3.72f),
                new Vector3(1.28f, 0.12f, 3.6f),
                new Vector3(1.95f, 0.1f, 3.55f),
                new Vector3(1.75f, 0.07f, 3.35f),
                new Vector3(1.15f, 0.06f, 3.3f),
                new Vector3(2.1f, 0.05f, 3.15f)
            };

            var rubbleSize = new[] { 0.34f, 0.26f, 0.22f, 0.16f, 0.13f, 0.1f };
            var rubbleTurn = new[] { 18f, -32f, 44f, 12f, -55f, 27f };

            for (var i = 0; i < rubble.Length; i += 1)
            {
                var size = rubbleSize[i];
                Box(root, "Rubble", rubble[i], new Vector3(size, size * 0.65f, size * 0.9f), Rubble,
                    new Vector3(rubbleTurn[i], rubbleTurn[i] * 1.7f, 0f));
            }

            // One slab of ceiling came down with it and is lying flat on the rubble.
            Box(root, "Fallen Plaster", new Vector3(1.5f, 0.05f, 3.45f), new Vector3(0.7f, 0.04f, 0.5f), Wall,
                new Vector3(0f, 14f, 6f));

            // A patch over an older hole: raised, newer plaster, screwed at the corners.
            var patchCentre = new Vector3(-2.1f, 1.45f, 3.95f);
            Box(root, "Patch Seam", patchCentre, new Vector3(1.08f, 1.12f, 0.02f), Seam);
            Box(root, "Plaster Patch", patchCentre - new Vector3(0f, 0f, 0.012f), new Vector3(0.96f, 1f, 0.03f),
                FreshPlaster, new Vector3(0f, 0f, 2.5f));

            Box(root, "Patch Screw", patchCentre + new Vector3(-0.4f, 0.42f, -0.04f), new Vector3(0.04f, 0.04f, 0.02f), Cable);
            Box(root, "Patch Screw", patchCentre + new Vector3(0.4f, 0.42f, -0.04f), new Vector3(0.04f, 0.04f, 0.02f), Cable);
            Box(root, "Patch Screw", patchCentre + new Vector3(-0.4f, -0.42f, -0.04f), new Vector3(0.04f, 0.04f, 0.02f), Cable);
            Box(root, "Patch Screw", patchCentre + new Vector3(0.4f, -0.42f, -0.04f), new Vector3(0.04f, 0.04f, 0.02f), Cable);

            // Cable run along the east wall: grey, thin, with brackets and a junction box.
            Box(root, "Cable Run", new Vector3(3.9f, 1.5f, 0.7f), new Vector3(0.035f, 2.4f, 0.035f), Cable);
            Box(root, "Cable Bracket", new Vector3(3.88f, 2.3f, 0.7f), new Vector3(0.09f, 0.05f, 0.09f), Junction);
            Box(root, "Cable Bracket", new Vector3(3.88f, 1.2f, 0.7f), new Vector3(0.09f, 0.05f, 0.09f), Junction);
            Box(root, "Junction Box", new Vector3(3.86f, 2.62f, 0.7f), new Vector3(0.12f, 0.18f, 0.14f), Junction);

            // A shelf that came down and has never been put back.
            Box(root, "Fallen Shelf", new Vector3(-3.3f, 0.18f, 2.9f), new Vector3(0.22f, 1.2f, 0.04f), Patch,
                new Vector3(0f, 0f, 78f));

            // A tarp tied over something too big to move.
            Box(root, "Tarp", new Vector3(-2.7f, 0.45f, -2.2f), new Vector3(1.3f, 0.9f, 1f), Tarp, new Vector3(0f, 12f, 0f));
            Box(root, "Tarp Rope", new Vector3(-2.7f, 0.75f, -2.2f), new Vector3(1.34f, 0.04f, 1.04f), Junction);
        }

        private static void BuildProps(Transform root)
        {
            var shelf = new Surface(Hex("33383f"), 0.6f, 0.28f);
            var board = new Surface(Hex("e8ebf0"), 0f, 0.15f, false);
            var tray = new Surface(Hex("2b3037"), 0.5f, 0.3f);

            // A work lamp hanging on its own cable: this room is being repaired, not fitted out.
            Box(root, "Lamp Cable", new Vector3(0f, 2.78f, 1.6f), new Vector3(0.02f, 0.44f, 0.02f), Cable);
            Box(root, "Lamp Shade", new Vector3(0f, 2.52f, 1.6f), new Vector3(0.26f, 0.16f, 0.26f), LampShade);
            Box(root, "Lamp Bulb", new Vector3(0f, 2.43f, 1.6f), new Vector3(0.1f, 0.06f, 0.1f), Bulb);

            // Wall shelf on the east side, with two parts boxes on it.
            Box(root, "Shelf", new Vector3(3.86f, 1.5f, -1f), new Vector3(0.22f, 0.04f, 1.2f), shelf);
            Box(root, "Parts Box A", new Vector3(3.84f, 1.62f, -0.75f), new Vector3(0.16f, 0.2f, 0.24f), tray);
            Box(root, "Parts Box B", new Vector3(3.84f, 1.58f, -1.3f), new Vector3(0.16f, 0.12f, 0.3f), tray);

            // Whiteboard on the wall behind the bench: a workshop has one.
            Box(root, "Whiteboard", new Vector3(0f, 1.6f, 3.93f), new Vector3(1.2f, 0.8f, 0.03f), board);

            // Tool tray on the bench, left of the case, behind the keyboard.
            Box(root, "Tool Tray", new Vector3(-0.6f, 1.07f, 1.85f), new Vector3(0.3f, 0.04f, 0.2f), tray);
        }

        private static void BuildLights(Transform root)
        {
            var key = new GameObject("Key Light");
            key.transform.SetParent(root, false);
            key.transform.localPosition = new Vector3(1.5f, 2.6f, 0.5f);
            key.transform.localRotation = Quaternion.Euler(45f, -35f, 0f);

            var keyLight = key.AddComponent<Light>();
            keyLight.type = LightType.Directional;
            keyLight.intensity = 1.1f;
            keyLight.color = Hex("fff4e0");
            keyLight.shadows = LightShadows.Soft;

            var fill = new GameObject("Bench Fill Light");
            fill.transform.SetParent(root, false);
            fill.transform.localPosition = new Vector3(0f, 2.6f, 1.6f);

            var fillLight = fill.AddComponent<Light>();
            fillLight.type = LightType.Point;
            fillLight.intensity = 1.1f;
            fillLight.range = 5.5f;
            fillLight.color = Hex("cfd8e8");
        }

        private static void Box(Transform parent, string name, Vector3 position, Vector3 scale, Surface surface)
        {
            Box(parent, name, position, scale, surface, Vector3.zero);
        }

        private static void Box(Transform parent, string name, Vector3 position, Vector3 scale, Surface surface, Vector3 euler)
        {
            var box = GameObject.CreatePrimitive(PrimitiveType.Cube);
            box.name = name;
            box.transform.SetParent(parent, false);
            box.transform.localPosition = position;
            box.transform.localScale = scale;
            if (euler != Vector3.zero) box.transform.localRotation = Quaternion.Euler(euler.x, euler.y, euler.z);
            Paint(box, surface);
        }

        private static void Paint(GameObject target, Surface surface)
        {
            var renderer = target.GetComponent<Renderer>();
            if (renderer == null) return;

            var shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null) shader = Shader.Find("Standard");

            var material = new Material(shader);
            material.name = "Blockout " + target.name;

            if (material.HasProperty("_BaseColor")) material.SetColor("_BaseColor", surface.Colour);
            else material.color = surface.Colour;

            // These two are why a floor reads as concrete and a bench as steel.
            if (material.HasProperty("_Metallic")) material.SetFloat("_Metallic", surface.Metallic);
            if (material.HasProperty("_Smoothness")) material.SetFloat("_Smoothness", surface.Smoothness);
            else if (material.HasProperty("_Glossiness")) material.SetFloat("_Glossiness", surface.Smoothness);

            // URP Lit has a specular-highlight switch; concrete never has one.
            if (material.HasProperty("_SpecularHighlights")) material.SetFloat("_SpecularHighlights", surface.Specular ? 1f : 0f);

            if (surface.Emission > 0f && material.HasProperty("_EmissionColor"))
            {
                material.EnableKeyword("_EMISSION");
                material.SetColor("_EmissionColor", surface.Colour);
            }

            renderer.sharedMaterial = material;
        }

        private static Color Hex(string hex)
        {
            var value = new Color(
                System.Convert.ToInt32(hex.Substring(0, 2), 16) / 255f,
                System.Convert.ToInt32(hex.Substring(2, 2), 16) / 255f,
                System.Convert.ToInt32(hex.Substring(4, 2), 16) / 255f,
                1f);

            return value;
        }
    }
}
