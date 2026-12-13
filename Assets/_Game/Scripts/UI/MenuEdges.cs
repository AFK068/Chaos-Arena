using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(CanvasRenderer))]
public sealed class MenuEdges : MaskableGraphic
{
    protected override void OnPopulateMesh(VertexHelper mesh)
    {
        mesh.Clear();
        var viewport = ((RectTransform)canvas.rootCanvas.transform).rect;
        var artwork = rectTransform.rect;
        var scale = transform.parent.localScale.x;

        if (viewport.width > artwork.width * scale + 1f)
        {
            Fade(mesh, artwork.min, new Vector2(0f, artwork.height), Vector2.right * 32f);
            Fade(mesh, artwork.max, new Vector2(0f, -artwork.height), Vector2.left * 42f);
        }
        else if (viewport.height > artwork.height * scale + 1f)
        {
            Fade(mesh, artwork.min, new Vector2(artwork.width, 0f), Vector2.up * 28f);
            Fade(mesh, artwork.max, new Vector2(-artwork.width, 0f), Vector2.down * 46f);
        }
    }

    private void Fade(VertexHelper mesh, Vector2 start, Vector2 length, Vector2 inset)
    {
        int i = mesh.currentVertCount;
        var clear = color;
        clear.a = 0f;
        mesh.AddVert(start, color, Vector2.zero);
        mesh.AddVert(start + length, color, Vector2.zero);
        mesh.AddVert(start + length + inset, clear, Vector2.zero);
        mesh.AddVert(start + inset, clear, Vector2.zero);
        mesh.AddTriangle(i, i + 1, i + 2);
        mesh.AddTriangle(i, i + 2, i + 3);
    }
}
