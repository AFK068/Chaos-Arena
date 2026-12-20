using System.Linq;
using ChaosArena.Shared;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

public sealed class InventoryTests
{
    [Test]
    public void SixthItemRequiresAValidSlotAndKeepsTheOtherFourInOrder()
    {
        var inventory = new ItemInventory();
        var items = LootPool.Shared.Items;
        Assert.That(ItemInventory.Capacity, Is.EqualTo(5));
        foreach (var item in items)
            Assert.That(item.GetComponents<IEquipmentEffect>(), Has.Length.EqualTo(1), item.name);

        foreach (var item in items.Take(5)) Assert.That(inventory.Add(item), Is.True);
        Assert.That(inventory.Full, Is.True);
        Assert.That(inventory.Add(items[5]), Is.False);
        Assert.That(inventory.Add(items[5], 5), Is.False);
        Assert.That(inventory.Add(items[1], 0), Is.False);
        Assert.That(inventory.Items, Is.EqualTo(items.Take(5)));
        Assert.That(inventory.Add(items[5], 2), Is.True);
        Assert.That(inventory.Items, Is.EqualTo(new[] { items[0], items[1], items[5], items[3], items[4] }));
        Assert.That(inventory.Add(items[2], 2), Is.True);
        Assert.That(inventory.Items, Is.EqualTo(items.Take(5)));
        inventory.Clear();
        Assert.That(inventory.Items, Is.Empty);
    }

    [Test]
    public void ShopExtrasAndProjectilesNeverConsumeSlots()
    {
        var inventory = new ItemInventory();
        foreach (var extra in LootPool.Shared.ShopExtras) Assert.That(inventory.Add(extra), Is.False);
        var shot = AssetDatabase.LoadAssetAtPath<ProjectileDefinition>("Assets/_Game/Data/Projectiles/Fire.asset");
        inventory.RememberPurchase(shot);
        Assert.That(inventory.Contains(shot), Is.True);
        Assert.That(inventory.Items, Is.Empty);
        inventory.Clear();
        Assert.That(inventory.Contains(shot), Is.False);
    }

    [Test]
    public void DroppingOneHealthLimitKeepsTheOtherAndNeverGivesFreeHealing()
    {
        var actor = new GameObject();
        try
        {
            var health = actor.AddComponent<PlayerHealth>();
            int original = health.MaxHealth;
            health.ApplyMaxHealthCap(4);
            health.ApplyMaxHealthCap(4);
            health.RemoveMaxHealthCap(4);
            Assert.That(health.MaxHealth, Is.EqualTo(4));
            int before = health.CurrentHealth;
            health.RemoveMaxHealthCap(4);
            Assert.That(health.MaxHealth, Is.EqualTo(original));
            Assert.That(health.CurrentHealth, Is.EqualTo(before));
        }
        finally { Object.DestroyImmediate(actor); }
    }

    [Test]
    public void SkinIncludesBothFightersAndAllSlotStates()
    {
        var skin = Resources.Load<InventorySkin>("InventorySkin");
        Assert.That(skin, Is.Not.Null);
        Assert.That(skin.body.atlasTexture, Is.Not.Null);
        foreach (var sprite in new[] { skin.frame, skin.slot, skin.empty, skin.gold, skin.teal,
                     skin.hero, skin.gladiator, skin.bag, skin.close, skin.hover, skin.next, skin.inset, skin.arrow, skin.key, skin.coin })
            Assert.That(sprite, Is.Not.Null);
    }

    [Test]
    public void InventorySupportsAllItemsAndLanguages()
    {
        var font = Resources.Load<InventorySkin>("InventorySkin").body;
        foreach (var item in LootPool.Shared.Items)
        {
            var key = item.GetComponent<ProximityLabel>().ContentKey;
            Assert.That(LocalizationCatalog.HasKey(key), Is.True, item.name);
        }
        foreach (var key in LocalizationCatalog.Keys.Where(k => k.StartsWith("inventory.") ||
                     k.StartsWith("boss.move.") || k.StartsWith("content.item.") || k.StartsWith("content.projectile.")))
        foreach (var language in new[] { "ru", "en", "tr" })
        {
            var value = LocalizationCatalog.Get(key, language);
            Assert.That(value, Is.Not.Empty);
            foreach (var ch in value.Split("\n\n")[^1].Distinct().Where(c => !char.IsWhiteSpace(c)))
                Assert.That(font.HasCharacter(ch), Is.True, $"{key} / {language} / {ch}");
        }
    }

    [Test]
    public void PreviewUsesGladiatorGearWithoutApplyingItToThePrefab()
    {
        var run = new GameObject().AddComponent<GameManager>();
        try
        {
            var boss = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/_Game/Prefabs/Rooms/Room_Boss.prefab").GetComponent<Room>();
            var before = FighterInventory.Gladiator(run, boss);
            var items = LootPool.Shared.Items;
            run.GladiatorInventory.Add(items.Single(i => i.GetComponent<VoodooPickup>()));
            run.GladiatorInventory.Add(items.Single(i => i.GetComponent<QuickHandsPickup>()));
            run.GladiatorInventory.Add(items.Single(i => i.GetComponent<ScrollPickup>()));
            run.PlayerInventory.Add(items.Single(i => i.GetComponent<GlassesPickup>()));
            var after = FighterInventory.Gladiator(run, boss);
            Assert.That(after.Health, Is.EqualTo(4));
            Assert.That(after.Damage, Is.EqualTo(before.Damage * 2));
            Assert.That(after.Volley, Is.EqualTo(3));
            Assert.That(after.Rate, Is.EqualTo(before.Rate * 1.1f / 2f).Within(0.001f));
            Assert.That(after.Entries.Count, Is.EqualTo(4));
            Assert.That(after.Entries.All(entry => entry.Icon != null && !string.IsNullOrEmpty(entry.Description)));
            Assert.That(boss.GladiatorPrefab.GetComponent<PlayerHealth>().MaxHealth, Is.EqualTo(before.MaxHealth));
        }
        finally { Object.DestroyImmediate(run.gameObject); }
    }
}
