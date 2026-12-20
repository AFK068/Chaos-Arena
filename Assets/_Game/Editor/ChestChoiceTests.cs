using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

public sealed class ChestChoiceTests
{
    private Random.State _random;

    [SetUp]
    public void SaveRandom() => _random = Random.state;

    [TearDown]
    public void RestoreRandom() => Random.state = _random;

    [Test]
    public void AllChestsHoldTheOpenFrameForOneSecondBeforeDisappearing()
    {
        var prefabs = Resources.LoadAll<GameObject>("Chests");
        Assert.That(prefabs, Is.Not.Empty);
        foreach (var prefab in prefabs)
        {
            using var chest = new SerializedObject(prefab.GetComponent<Chest>());
            Assert.That(chest.FindProperty("openFrames").arraySize, Is.Positive, prefab.name);
            Assert.That(chest.FindProperty("destroyDelay").floatValue, Is.EqualTo(1f), prefab.name);
            Assert.That(chest.FindProperty("disappearFrames").arraySize, Is.Positive, prefab.name);
        }
    }

    [Test]
    public void FirstFloorChestGuardsTheOnlyEntranceToTheBoss()
    {
        var generator = JsonUtility.FromJson<FloorGenerator>("{\"targetRoomCount\":8}");
        var pool = AssetDatabase.LoadAssetAtPath<RoomDataPool>("Assets/_Game/Data/Rooms/RoomDataPool1.asset");
        for (int seed = 0; seed < 100; seed++)
        {
            Random.InitState(seed);
            var rooms = generator.Generate(pool, guaranteeChest: true);
            var chest = rooms.Single(r => r.type == RoomType.Chest);
            var boss = rooms.Single(r => r.type == RoomType.Boss);
            Assert.That(rooms[0].type, Is.EqualTo(RoomType.Start));
            Assert.That(boss.neighbors.Single(id => id.HasValue), Is.EqualTo(chest.id));
            Assert.That(chest.NeighborCount(), Is.GreaterThan(1));
        }
    }

    [Test]
    public void OnlyTheMerchantOffersARefresh()
    {
        Assert.That(typeof(IInteractable).IsAssignableFrom(typeof(ChestChoice)), Is.False);
        var ids = AssetDatabase.FindAssets("t:Prefab", new[] { "Assets/_Game/Prefabs/Characters/Traders" });
        Assert.That(ids, Is.Not.Empty);
        foreach (var id in ids)
        {
            var trader = AssetDatabase.LoadAssetAtPath<GameObject>(AssetDatabase.GUIDToAssetPath(id));
            Assert.That(trader.GetComponent<IInteractable>(), Is.TypeOf<MerchantController>(), trader.name);
            Assert.That(trader.GetComponent<ProximityLabel>(), Is.Not.Null, trader.name);
            Assert.That(trader.GetComponents<Collider2D>().Any(c => c.isTrigger), Is.True, trader.name);
        }
    }

    [Test]
    public void ChestOffersTwoDistinctUpgradesNotOwnedByEitherFighter()
    {
        var run = new GameObject().AddComponent<GameManager>();
        try
        {
            var pool = LootPool.Shared;
            var items = pool.ChestItems(run);
            run.PlayerInventory.Add(items[0]);
            run.GladiatorInventory.Add(items[1]);
            var available = pool.ChestItems(run);
            Assert.That(available, Is.EquivalentTo(items.Skip(2)));
            Assert.That(available.Take(2).Distinct().Count(), Is.EqualTo(2));
            foreach (var item in items)
            {
                Assert.That(item.GetComponent<InteractablePickup>(), Is.Not.Null, item.name);
                Assert.That(item.GetComponent<ProximityLabel>(), Is.Not.Null, item.name);
                Assert.That(item.GetComponent<IPickupEffect>(), Is.Not.Null, item.name);
                Assert.That(item.GetComponent<SpriteRenderer>().sprite, Is.Not.Null, item.name);
            }
        }
        finally { Object.DestroyImmediate(run.gameObject); }
    }
}
