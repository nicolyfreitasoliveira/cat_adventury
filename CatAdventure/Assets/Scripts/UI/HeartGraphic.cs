using UnityEngine;
using UnityEngine.UI;

namespace CatAdventure.UI
{
    // Code-native placeholder, independent of fonts and external art.
    [RequireComponent(typeof(CanvasRenderer))]
    public sealed class HeartGraphic : MaskableGraphic
    {
        public HeartGraphic() { useLegacyMeshGeneration = false; }

        protected override void OnPopulateMesh(VertexHelper mesh)
        {
            mesh.Clear();
            Rect area = rectTransform.rect;
            mesh.AddVert(area.center, color, Vector2.zero);
            const int segments = 40;
            for (int i = 0; i < segments; i++)
            {
                float t = i * Mathf.PI * 2f / segments;
                float x = 16f * Mathf.Pow(Mathf.Sin(t), 3f) / 34f;
                float y = (13f * Mathf.Cos(t) - 5f * Mathf.Cos(2f * t) - 2f * Mathf.Cos(3f * t) - Mathf.Cos(4f * t) + 2f) / 34f;
                mesh.AddVert(area.center + new Vector2(x * area.width, y * area.height), color, Vector2.zero);
            }
            for (int i = 0; i < segments; i++) mesh.AddTriangle(0, 1 + i, 1 + (i + 1) % segments);
        }
    }
}
