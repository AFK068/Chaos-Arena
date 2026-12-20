using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

public sealed class EndlessRunTests
{
    private Random.State _random;

    [SetUp]
    public void SaveRandom() => _random = Random.state;

    [TearDown]
    public void RestoreRandom() => Random.state = _random;

    private static GameObject Item<T>() where T : Component =>
        LootPool.Shared.Items.Single(x => x.GetComponent<T>() != null);

    [Test]
    public void EachNewGladiatorStartsFreshWithAtMostFiveUniqueItems()
    {
        var rival = new GladiatorLoadout();
        foreach (int floor in new[] { 1, 2, 3, 4, 5, 6, 7, 100, 1 })
        {
            rival.Roll(floor, LootPool.Shared.Items);
            Assert.That(rival.Items.Count, Is.EqualTo(Mathf.Min(5, floor - 1)));
            Assert.That(rival.Items, Is.Unique);
            rival.Add(LootPool.Shared.Items.First(x => !rival.Contains(x)));
            Assert.That(rival.Items.Count, Is.EqualTo(Mathf.Min(5, floor)));
        }
    }

    [Test]
    public void AFullGladiatorMustAcceptEvenAWeakerChestReward()
    {
        var rival = new GladiatorLoadout();
        rival.Add(Item<ArmorAmuletPickup>());
        rival.Add(Item<SwiftLegsPickup>());
        rival.Add(Item<VoodooPickup>());
        rival.Add(Item<GlassesPickup>());
        rival.Add(Item<QuickHandsPickup>());
        Assert.That(rival.WeakestWhenFull(), Is.EqualTo(Item<SwiftLegsPickup>()));
        rival.Add(Item<ArmorAmuletPickup>());
        Assert.That(rival.Items.Count, Is.EqualTo(5));
        rival.Add(Item<LeechFangPickup>());
        Assert.That(rival.Contains(Item<SwiftLegsPickup>()), Is.False);
        Assert.That(rival.WeakestWhenFull(), Is.EqualTo(Item<LeechFangPickup>()));
        Assert.That(rival.Items.Count, Is.EqualTo(5));
    }

    [Test]
    public void EqualScoresReplaceTheOldestItemFirst()
    {
        var rival = new GladiatorLoadout();
        var first = Item<QuickHandsPickup>();
        var second = Item<ScrollPickup>();
        rival.Add(Item<ArmorAmuletPickup>());
        rival.Add(first);
        rival.Add(second);
        rival.Add(Item<GlassesPickup>());
        rival.Add(Item<VoodooPickup>());
        Assert.That(ItemRating.Score(first, rival.Items), Is.EqualTo(ItemRating.Score(second, rival.Items)));
        Assert.That(rival.WeakestWhenFull(), Is.EqualTo(first));
        rival.Add(Item<DeathMaskPickup>());
        Assert.That(rival.WeakestWhenFull(), Is.EqualTo(second));
    }

    [Test]
    public void RatingsCoverEveryItemAndRecognizeSharedHealthLimits()
    {
        var gear = new[] { Item<VoodooPickup>() };
        foreach (var item in LootPool.Shared.Items)
            Assert.That(ItemRating.Score(item, gear), Is.InRange(1, 10), item.name);
        var vein = Item<HollowVeinPickup>();
        int alone = ItemRating.Score(vein, System.Array.Empty<GameObject>());
        Assert.That(ItemRating.Score(vein, gear), Is.GreaterThan(alone));
        Assert.That(ItemRating.Score(vein.GetComponent<ProximityLabel>().ContentKey, gear, gear[0]), Is.EqualTo(alone));
    }

    [Test]
    public void ChestAcceptsTwoPointsButChecksBothWaysToSplitThePair()
    {
        // Only one fighter has Voodoo, so Hollow Vein scores 3 for one and 7 for the other.
        AssertChestPair(Item<GlassesPickup>(), Item<ArmorAmuletPickup>(),
            Item<LeechFangPickup>(), Item<HollowVeinPickup>());
    }

    [Test]
    public void ChestUsesTheClosestPairAcrossAllRemainingItems()
    {
        // With scores 1, 5 and 10 the smallest gap is 4, even if 10 rolls first.
        AssertChestPair(Item<LeechFangPickup>(), Item<SwiftLegsPickup>(), Item<ArmorAmuletPickup>());
    }

    private static void AssertChestPair(GameObject first, GameObject second, params GameObject[] others)
    {
        var run = new GameObject().AddComponent<GameManager>();
        try
        {
            var pool = LootPool.Shared;
            foreach (var item in pool.Items)
            {
                if (item == first || item == second || others.Contains(item)) continue;
                if (run.PlayerInventory.Full) run.GladiatorInventory.Add(item);
                else run.PlayerInventory.Add(item);
            }

            for (int seed = 0; seed < 100; seed++)
            {
                Random.InitState(seed);
                var drops = pool.ChestItems(run);
                Assert.That(drops.Take(2), Is.EquivalentTo(new[] { first, second }), $"Seed {seed}");
            }
        }
        finally { Object.DestroyImmediate(run.gameObject); }
    }

    [Test]
    public void FullInventoriesAlwaysLeaveTwoDistinctChestRewards()
    {
        var run = new GameObject().AddComponent<GameManager>();
        try
        {
            var pool = LootPool.Shared;
            foreach (var item in pool.Items.Take(5)) run.PlayerInventory.Add(item);
            foreach (var item in pool.Items.Skip(5).Take(5)) run.GladiatorInventory.Add(item);
            var drops = pool.ChestItems(run);
            Assert.That(drops.Count, Is.AtLeast(2));
            Assert.That(drops, Is.Unique);
            Assert.That(drops.Any(x => run.PlayerInventory.Contains(x) || run.GladiatorInventory.Contains(x)), Is.False);
        }
        finally { Object.DestroyImmediate(run.gameObject); }
    }

    [Test]
    public void BossesAreShuffledWithoutRepeatingAtTheCycleBoundary()
    {
        var rotation = new BossRotation();
        var pools = Enumerable.Range(1, 3).Select(i =>
            AssetDatabase.LoadAssetAtPath<RoomDataPool>($"Assets/_Game/Data/Rooms/RoomDataPool{i}.asset")).ToArray();
        RoomData previous = null;
        for (int cycle = 0; cycle < 10; cycle++)
        {
            var seen = new System.Collections.Generic.HashSet<RoomData>();
            for (int i = 0; i < 6; i++)
            {
                var next = rotation.Next(pools[Mathf.Min(2, cycle * 6 + i)].bossRooms);
                Assert.That(next, Is.Not.EqualTo(previous));
                Assert.That(seen.Add(next), Is.True);
                previous = next;
            }
        }
    }

    [Test]
    public void SpendingNeverReducesTheCollectedTotal()
    {
        var actor = new GameObject();
        try
        {
            var wallet = actor.AddComponent<PlayerWallet>();
            wallet.AddCoins(30);
            wallet.TrySpend(10);
            wallet.AddCoins(5);
            Assert.That(wallet.Coins, Is.EqualTo(25));
            Assert.That(wallet.Collected, Is.EqualTo(35));
        }
        finally { Object.DestroyImmediate(actor); }
    }

    [Test]
    public void HealthDoesNotMultiplyAcrossDuels()
    {
        var actor = new GameObject();
        try
        {
            var health = actor.AddComponent<PlayerHealth>();
            int original = health.MaxHealth;
            health.ApplyMaxHealthCap(4);
            for (int i = 0; i < 10; i++)
            {
                health.PrepareForDuel();
                Assert.That(health.MaxHealth, Is.EqualTo(12));
                health.GrantShield();
                health.FinishDuel();
                Assert.That(health.ShieldActive, Is.False);
                Assert.That(health.CurrentHealth, Is.EqualTo(4));
                Assert.That(health.MaxHealth, Is.EqualTo(4));
            }
            health.RemoveMaxHealthCap(4);
            Assert.That(health.MaxHealth, Is.EqualTo(original));
        }
        finally { Object.DestroyImmediate(actor); }
    }

    [TestCase(1)]
    [TestCase(2)]
    [TestCase(3)]
    public void EveryPoolSupportsTheFullArenaLoop(int index)
    {
        var pool = AssetDatabase.LoadAssetAtPath<RoomDataPool>($"Assets/_Game/Data/Rooms/RoomDataPool{index}.asset");
        var generator = JsonUtility.FromJson<FloorGenerator>("{\"targetRoomCount\":8}");
        for (int seed = 0; seed < 100; seed++)
        {
            Random.InitState(seed);
            var rooms = generator.Generate(pool, guaranteeChest: true);
            Assert.That(rooms.All(r => pool.HasContent(r.type)), Is.True);
            var boss = rooms.Single(r => r.type == RoomType.Boss);
            int entrance = boss.neighbors.Single(id => id.HasValue).Value;
            Assert.That(rooms[entrance].type, Is.EqualTo(RoomType.Chest));
        }
    }
}
