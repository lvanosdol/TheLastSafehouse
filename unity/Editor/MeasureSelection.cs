// Prints the real height of whatever is selected: everything with a renderer
// underneath it, measured in world metres, plus where its feet and top sit.
//
// Why this exists: judging an imported character by eye in the Scene view is a
// guess, and the file, the import scale factor and the object's scale all
// multiply together. A number in the Console ends the argument.
//
// The Player capsule is 1.8 m and the bench top is at 1.05 m, so those two make
// a reference for anything else in the room.

using UnityEngine;
using UnityEditor;

namespace Safehouse.Workshop.EditorTools
{
    public static class MeasureSelection
    {
        [MenuItem("Safehouse/Measure the selected object")]
        public static void Measure()
        {
            var selected = Selection.activeTransform;
            if (selected == null)
            {
                Debug.LogWarning("[Measure] Select something in the Hierarchy first.");
                return;
            }

            var renderers = selected.GetComponentsInChildren<Renderer>();
            if (renderers.Length == 0)
            {
                Debug.LogWarning($"[Measure] Nothing under '{selected.name}' has a renderer to measure.");
                return;
            }

            // One line per renderer first: when a model measures 20 m deep, the
            // culprit is one child mesh sitting somewhere it should not be, and
            // its name is worth more than the total.
            foreach (var renderer in renderers)
            {
                var own = renderer.bounds;
                Debug.Log(
                    $"[Measure]   {renderer.name}: {own.size.x:0.00} x {own.size.y:0.00} x {own.size.z:0.00} m, " +
                    $"y from {own.min.y:0.00} to {own.max.y:0.00}");
            }

            var bounds = renderers[0].bounds;
            for (var i = 1; i < renderers.Length; i += 1)
                bounds.Encapsulate(renderers[i].bounds);

            Debug.Log(
                $"[Measure] {selected.name}: {bounds.size.x:0.00} wide, {bounds.size.y:0.00} tall, " +
                $"{bounds.size.z:0.00} deep. Feet at y = {bounds.min.y:0.00}, top at y = {bounds.max.y:0.00}.");
        }
    }
}
