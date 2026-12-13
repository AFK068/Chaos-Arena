using ChaosArena.Shared;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

public sealed class HudLayoutTests
{
    [Test]
    public void FullAndHalfHeartsKeepTheSpriteAspect()
    {
        var heart = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/_Game/Prefabs/UI/heart.prefab");
        Assert.That(heart.GetComponent<Image>().preserveAspect, Is.True);
    }

    [Test]
    public void LobbyMeshCutsOutThePaintedRussianText()
    {
        var scene = EditorSceneManager.OpenPreviewScene("Assets/_Game/Scenes/MainMenu.unity");
        try
        {
            var canvas = System.Array.Find(scene.GetRootGameObjects(), go => go.name == "Canvas");
            var background = canvas.transform.Find("Colosseum/Entrance").GetComponent<Image>();
            Assert.That(background.useSpriteMesh, Is.True);
            Assert.That(background.sprite.vertices.Length, Is.GreaterThan(4));
        }
        finally
        {
            EditorSceneManager.ClosePreviewScene(scene);
        }
    }

    [TestCase(1920, 1080)]
    [TestCase(1024, 768)]
    [TestCase(1280, 800)]
    [TestCase(2560, 1080)]
    [TestCase(3840, 1080)]
    [TestCase(390, 844)]
    public void CameraKeepsTheEntireArenaCentered(int width, int height)
    {
        float aspect = (float)width / height;
        var viewport = HudLayout.Viewport(aspect);
        Assert.That(viewport.center, Is.EqualTo(new Vector2(0.5f, 0.5f)));
        Assert.That(viewport.width, Is.EqualTo(Mathf.Min(1f, 1.82f / aspect)).Within(0.0001f));
        Assert.That(viewport.height * HudLayout.ArenaAspect, Is.LessThanOrEqualTo(aspect + 0.0001f));
        Assert.That(Mathf.Max(viewport.width, viewport.height), Is.EqualTo(1f));
    }

    [Test]
    public void CornersStayInsideSafeArea()
    {
        var safe = new Rect(44f, 24f, 2252f, 1040f);
        var bounds = HudLayout.Bounds(2400f, 1080f, safe);
        Assert.That(bounds.xMin * 2400f, Is.EqualTo(safe.xMin).Within(0.01f));
        Assert.That(bounds.xMax * 2400f, Is.EqualTo(safe.xMax).Within(0.01f));
        Assert.That(bounds.yMin * 1080f, Is.EqualTo(safe.yMin).Within(0.01f));
        Assert.That(bounds.yMax * 1080f, Is.EqualTo(safe.yMax).Within(0.01f));
    }

    [TestCase(1920, 1080, 1920, 1080)]
    [TestCase(3840, 1080, 2520, 1080)]
    [TestCase(390, 844, 390, 390)]
    public void HudStaysNearThePlayfield(int width, int height, int hudWidth, int hudHeight)
    {
        var bounds = HudLayout.Bounds(width, height, new Rect(0f, 0f, width, height));
        Assert.That(bounds.center.x, Is.EqualTo(0.5f).Within(0.0001f));
        Assert.That(bounds.center.y, Is.EqualTo(0.5f).Within(0.0001f));
        Assert.That(bounds.width * width, Is.EqualTo(hudWidth).Within(0.01f));
        Assert.That(bounds.height * height, Is.EqualTo(hudHeight).Within(0.01f));
    }
}
