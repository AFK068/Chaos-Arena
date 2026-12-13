using ChaosArena.Shared;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(CanvasRenderer))]
public sealed class ArenaStands : MaskableGraphic
{
    [SerializeField] private Texture2D stands;
    [SerializeField] private Image backdrop;

    public override Texture mainTexture => stands;

    protected override void OnPopulateMesh(VertexHelper mesh)
    {
        mesh.Clear();
        var rect = rectTransform.rect;
        if (stands == null || rect.height <= 0f || rect.width <= 0f) return;

        float aspect = backdrop ? backdrop.sprite.rect.width / backdrop.sprite.rect.height : HudLayout.ArenaAspect;
        float height = Mathf.Min(rect.height, rect.width / aspect);
        float edge = height * aspect * 0.5f;
        float halfWidth = rect.width * 0.5f;
        float halfHeight = rect.height * 0.5f;

        // Sample the quiet corners of the same texture above and below a narrow viewport.
        if (rect.height > height)
        {
            float y = height * 0.5f;
            Strip(mesh, -halfWidth, halfWidth, y, halfHeight, 0f, 0.8f, 0.94f, 1f, color, color);
            Strip(mesh, -halfWidth, halfWidth, -halfHeight, -y, 0f, 0.8f, 0f, 0.07f, color, color);
        }

        if (halfWidth - edge < 0.5f) return;
        Side(mesh, height, edge, halfWidth, -1f);
        Side(mesh, height, edge, halfWidth, 1f);
    }

    private void Side(VertexHelper mesh, float height, float edge, float limit, float direction)
    {
        // Align the two rows with the existing stone ledges. Fade over just the outer seats.
        float y = height * 0.5f;
        float seam = edge - height * 0.004f;
        float blend = height * 0.024f;
        float width = height * 0.535f;
        float visible = Mathf.Min(limit - seam, width);
        var transparent = color;
        transparent.a = 0f;
        var shade = color * new Color(0.75f, 0.75f, 0.75f, 1f);
        Strip(mesh, direction * (seam - blend), direction * seam, -y, y,
            1f, 0.975f, -0.24f, 1.03f, transparent, color);
        Strip(mesh, direction * seam, direction * (seam + visible), -y, y,
            0.975f, 0.975f * (1f - visible / width), -0.24f, 1.03f, color, shade);
        if (seam + width < limit)
            Strip(mesh, direction * (seam + width), direction * limit, -y, y,
                0f, 0.5f, 0f, 0.07f, shade, shade * new Color(0.52f, 0.52f, 0.52f, 1f));
    }

    private static void Strip(VertexHelper mesh, float x0, float x1, float y0, float y1,
        float u0, float u1, float v0, float v1, Color32 start, Color32 end)
    {
        int i = mesh.currentVertCount;
        mesh.AddVert(new Vector3(x0, y0), start, new Vector2(u0, v0));
        mesh.AddVert(new Vector3(x0, y1), start, new Vector2(u0, v1));
        mesh.AddVert(new Vector3(x1, y1), end, new Vector2(u1, v1));
        mesh.AddVert(new Vector3(x1, y0), end, new Vector2(u1, v0));
        mesh.AddTriangle(i, i + 1, i + 2);
        mesh.AddTriangle(i, i + 2, i + 3);
    }
}
