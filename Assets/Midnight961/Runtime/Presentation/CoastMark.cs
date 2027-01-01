using UnityEngine;
using UnityEngine.UI;

namespace Midnight961.Presentation
{
    // Forward-slanted numerals drawn in canvas space so the edges stay sharp at phone resolutions.
    public sealed class CoastMark : MaskableGraphic
    {
        protected override void OnPopulateMesh(VertexHelper mesh)
        {
            mesh.Clear();
            var rect = rectTransform.rect;

            Vector2 Point(float x, float y) => new Vector2(
                rect.xMin + (x + 0.20f * (140 - y)) * rect.width / 312f,
                rect.yMax - y * rect.height / 140f);

            void Bar(float x, float y, float w, float h)
            {
                var i = mesh.currentVertCount;
                mesh.AddVert(Point(x, y), color, Vector2.zero);
                mesh.AddVert(Point(x + w, y), color, Vector2.zero);
                mesh.AddVert(Point(x + w, y + h), color, Vector2.zero);
                mesh.AddVert(Point(x, y + h), color, Vector2.zero);
                mesh.AddTriangle(i, i + 1, i + 2);
                mesh.AddTriangle(i, i + 2, i + 3);
            }

            // 9
            Bar(0, 0, 102, 27);
            Bar(0, 27, 31, 30);
            Bar(0, 57, 71, 26);
            Bar(71, 27, 31, 86);
            Bar(0, 113, 102, 27);
            // 6
            Bar(116, 0, 102, 27);
            Bar(116, 27, 31, 86);
            Bar(147, 57, 71, 26);
            Bar(187, 83, 31, 30);
            Bar(116, 113, 102, 27);
            // 1
            Bar(232, 0, 52, 27);
            Bar(251, 27, 33, 113);
        }
    }
}
