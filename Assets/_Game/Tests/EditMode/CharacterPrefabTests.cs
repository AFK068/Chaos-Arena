using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

public sealed class CharacterPrefabTests
{
    private const string Root = "Assets/_Game/Prefabs/";

    [TestCase("Characters/Bosses", true)]
    [TestCase("Characters/Enemies", false)]
    public void EnemyPrefabsHaveOneHitReceiverAndOneMovementController(string folder, bool boss)
    {
        var ids = AssetDatabase.FindAssets("t:Prefab", new[] { Root + folder });
        Assert.That(ids, Is.Not.Empty);
        foreach (var id in ids)
            CheckEnemy(AssetDatabase.LoadAssetAtPath<GameObject>(AssetDatabase.GUIDToAssetPath(id)), boss);
    }

    [Test]
    public void MerchantSkeletonUsesTheSameEnemyComponents() =>
        CheckEnemy(AssetDatabase.LoadAssetAtPath<GameObject>(Root + "Characters/Skeleton.prefab"), false);

    private static void CheckEnemy(GameObject prefab, bool boss)
    {
        var components = prefab.GetComponents<MonoBehaviour>();
        Assert.That(components, Has.None.Null, prefab.name);
        var receivers = components.Where(c => c.GetType().GetInterface("IDamageable") != null).ToArray();
        Assert.That(receivers.Length, Is.EqualTo(1), prefab.name);
        Assert.That(receivers[0], Is.SameAs(prefab.GetComponent("EnemyHealth")), prefab.name);

        using var health = new SerializedObject(receivers[0]);
        Assert.That(health.FindProperty("isBoss").boolValue, Is.EqualTo(boss), prefab.name);
        Assert.That(health.FindProperty("maxHealth").intValue, Is.Positive, prefab.name);
        Assert.That(prefab.GetComponent("EnemyStatusEffects"), Is.Not.Null, prefab.name);
        Assert.That(prefab.GetComponent("ContactDamage"), Is.Not.Null, prefab.name);
        Assert.That(prefab.GetComponent("EnemyDeathEffect"), Is.Not.Null, prefab.name);

        bool customMovement = prefab.GetComponent("BossMotor") != null;
        Assert.That(prefab.GetComponent("EnemyAI") != null, Is.Not.EqualTo(customMovement), prefab.name);
        if (customMovement)
            Assert.That(prefab.GetComponent("SpriteSheetAnimator"), Is.Not.Null, prefab.name);

        if (!boss) return;
        using var death = new SerializedObject(prefab.GetComponent("EnemyDeathEffect"));
        var frames = death.FindProperty("deathFrames");
        Assert.That(death.FindProperty("fps").floatValue, Is.Positive, prefab.name);
        Assert.That(frames.arraySize, Is.Positive, prefab.name);
        for (int i = 0; i < frames.arraySize; i++)
            Assert.That(frames.GetArrayElementAtIndex(i).objectReferenceValue, Is.InstanceOf<Sprite>(), prefab.name);
    }

    [TestCase("Pickups/Currency", "PickupAttract")]
    [TestCase("Characters/Traders", "SpriteSheetAnimator")]
    public void SharedComponentsArePresentOnThePrefab(string folder, string component)
    {
        var ids = AssetDatabase.FindAssets("t:Prefab", new[] { Root + folder });
        Assert.That(ids, Is.Not.Empty);
        foreach (var id in ids)
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(AssetDatabase.GUIDToAssetPath(id));
            Assert.That(prefab.GetComponent(component), Is.Not.Null, prefab.name);
        }
    }

    [TestCase("Buffs/PickupRage", "RagePickup", 8f)]
    [TestCase("Items/DeathMask", "DeathMaskPickup", 3f)]
    public void RageSourcesKeepTheirSettings(string path, string component, float duration)
    {
        var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(Root + "Pickups/" + path + ".prefab");
        using var data = new SerializedObject(prefab.GetComponent(component));
        var settings = data.FindProperty("rage");
        Assert.That(settings.FindPropertyRelative("duration").floatValue, Is.EqualTo(duration));
        Assert.That(settings.FindPropertyRelative("effectPrefab").objectReferenceValue, Is.InstanceOf<GameObject>());
    }
}
