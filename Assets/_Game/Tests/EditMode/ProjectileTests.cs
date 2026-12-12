using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public sealed class ProjectileTests
{
    private const string Root = "Assets/_Game/";

    [TestCase("Default", 0, false)]
    [TestCase("Fire", 3, false)]
    [TestCase("Frozen", 2, false)]
    [TestCase("Piercing", 1, true)]
    [TestCase("Poisonous", 1, false)]
    public void DefinitionKeepsItsEffectsAndFrames(string name, int effect, bool piercing)
    {
        var asset = AssetDatabase.LoadAssetAtPath<ScriptableObject>(Root + "Data/Projectiles/" + name + ".asset");
        using var data = new SerializedObject(asset);
        Assert.That(data.FindProperty("debuffType").intValue, Is.EqualTo(effect));
        Assert.That(data.FindProperty("piercing").boolValue, Is.EqualTo(piercing));
        Assert.That(data.FindProperty("framesPerSecond").floatValue, Is.Positive);
        var frames = data.FindProperty("frames");
        Assert.That(frames.arraySize, Is.Positive);
        for (int index = 0; index < frames.arraySize; index++)
            Assert.That(frames.GetArrayElementAtIndex(index).objectReferenceValue, Is.InstanceOf<Sprite>());
        if (effect != 0 && !piercing)
            Assert.That(data.FindProperty("debuffEffectPrefab").objectReferenceValue, Is.InstanceOf<GameObject>());
    }

    [Test]
    public void StarterAndLootUseTheSharedTemplates()
    {
        var scene = EditorSceneManager.OpenPreviewScene(Root + "Scenes/Gameplay.unity");
        try
        {
            CheckTemplates(scene);
        }
        finally
        {
            EditorSceneManager.ClosePreviewScene(scene);
        }
    }

    private static void CheckTemplates(UnityEngine.SceneManagement.Scene scene)
    {
        var player = scene.GetRootGameObjects().SelectMany(root => root.GetComponentsInChildren<Transform>(true))
            .Single(child => child.GetComponent("PlayerShoot") != null);
        using var shooting = new SerializedObject(player.GetComponent("PlayerShoot"));
        using var loadout = new SerializedObject(player.GetComponent("PlayerProjectileLoadout"));
        var current = loadout.FindProperty("current").objectReferenceValue;
        Assert.That(current.name, Is.EqualTo("Default"));

        var shot = (Component)shooting.FindProperty("projectilePrefab").objectReferenceValue;
        Assert.That(shot.GetComponent<CircleCollider2D>().isTrigger, Is.True);
        Assert.That(shot.GetComponent<Rigidbody2D>().gravityScale, Is.Zero);
        Assert.That(shot.GetComponent("SpriteSheetAnimator"), Is.Not.Null);

        using var pool = new SerializedObject(Resources.Load<ScriptableObject>("LootPool"));
        var pickup = (Component)pool.FindProperty("projectilePickup").objectReferenceValue;
        Assert.That(pickup.GetComponent("SpriteSheetAnimator"), Is.Not.Null);
        Assert.That(pickup.GetComponent("ProximityLabel"), Is.Not.Null);
        var drops = pool.FindProperty("projectiles");
        var names = Enumerable.Range(0, drops.arraySize)
            .Select(index => drops.GetArrayElementAtIndex(index).objectReferenceValue.name).ToArray();
        Assert.That(names, Does.Contain("Fire").And.Contain("Frozen").And.Contain("Piercing").And.Contain("Poisonous"));
        Assert.That(names, Does.Not.Contain(current.name));
        Assert.That(names.Distinct().Count(), Is.EqualTo(names.Length));
    }
}
