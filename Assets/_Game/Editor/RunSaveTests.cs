using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

public sealed class RunSaveTests
{
    private static RunSave Example() => new()
    {
        floor = 6, room = 3, seed = 12738, cleared = new[] { 0, 1, 3 },
        bosses = new[] { "Room_Data_Boss1", "Room_Data_Boss4" },
        position = new Vector2(22, 16), kills = 33, elapsed = 120.5f,
        health = 3, maxHealth = 8, coins = 27, collected = 64,
        hero = new[] { "QuickHands", "Voodoo" },
        gladiator = new[] { "ArmorAmulet", "SwiftLegs" },
        projectile = "Fire", purchases = new[] { "Fire" },
        chestOpened = true, choice = new[] { "ScrollOfSplitting", "Glasses" },
        shopReady = true, shopRefreshed = true,
        stock = { new RunSave.Offer { id = "Piercing", price = 37, position = Vector2.left } },
        drops = { new RunSave.Drop { id = "Default", position = Vector2.right } }
    };

    [Test]
    public void CheckpointPreservesTheFloorAndPendingChoices()
    {
        var before = Example();
        var after = RunSave.Decode(JsonUtility.ToJson(before));
        Assert.That(after, Is.Not.Null);
        Assert.That(JsonUtility.ToJson(after), Is.EqualTo(JsonUtility.ToJson(before)));
    }

    [TestCase("")]
    [TestCase("broken")]
    [TestCase("{}")]
    [TestCase("{\"floor\":4}")]
    public void InvalidCheckpointsAreNotOffered(string json) => Assert.That(RunSave.Decode(json), Is.Null);

    [Test]
    public void RejectsUnknownAndDuplicateEquipmentOrADeadHero()
    {
        var save = Example();
        save.hero[0] = "Missing";
        Assert.That(RunSave.Decode(JsonUtility.ToJson(save)), Is.Null);
        save.hero[0] = save.hero[1];
        Assert.That(RunSave.Decode(JsonUtility.ToJson(save)), Is.Null);
        save = Example();
        save.health = 0;
        Assert.That(RunSave.Decode(JsonUtility.ToJson(save)), Is.Null);
    }

    [Test]
    public void RestoreReappliesEffectsWithoutBuyingOrDroppingAnything()
    {
        var game = new GameObject().AddComponent<GameManager>();
        var player = new GameObject();
        try
        {
            var health = player.AddComponent<PlayerHealth>();
            var wallet = player.AddComponent<PlayerWallet>();
            var shoot = player.AddComponent<PlayerShoot>();
            var save = Example();
            save.RestorePlayer(game, player);
            Assert.That(health.BaseMaxHealth, Is.EqualTo(8));
            Assert.That(health.MaxHealth, Is.EqualTo(4));
            Assert.That(health.CurrentHealth, Is.EqualTo(3));
            Assert.That(shoot.DamageMultiplier, Is.EqualTo(2f));
            Assert.That(wallet.Coins, Is.EqualTo(27));
            Assert.That(wallet.Collected, Is.EqualTo(64));
            var weapon = player.GetComponent<PlayerProjectileLoadout>().Current;
            Assert.That(weapon.name, Is.EqualTo("Fire"));
            Assert.That(game.PlayerInventory.Contains(weapon), Is.True);
            Assert.That(game.PlayerInventory.Items.Select(i => i.name), Is.EqualTo(save.hero));
            Assert.That(game.GladiatorInventory.Items.Select(i => i.name), Is.EqualTo(save.gladiator));
        }
        finally
        {
            Object.DestroyImmediate(player);
            Object.DestroyImmediate(game.gameObject);
        }
    }

    [Test]
    public void RestoredRotationKeepsTheCurrentBossAndFinishesTheCycle()
    {
        var rooms = AssetDatabase.LoadAssetAtPath<RoomDataPool>("Assets/_Game/Data/Rooms/RoomDataPool1.asset").bossRooms;
        var random = Random.state;
        try
        {
            var rotation = new BossRotation();
            for (int i = 0; i < rooms.Length - 1; i++) rotation.Next(rooms);
            var history = rotation.History;
            var restored = new BossRotation();
            Assert.That(restored.Restore(rooms, history).name, Is.EqualTo(history.Last()));
            var last = restored.Next(rooms);
            Assert.That(history, Does.Not.Contain(last.name));
            Assert.That(restored.Next(rooms), Is.Not.EqualTo(last));
        }
        finally { Random.state = random; }
    }

    [Test]
    public void RunClockContinuesFromElapsedPlayTime()
    {
        var stats = new RunStats();
        stats.StopTimer();
        stats.Reset(20, 109, 123.5f);
        Assert.That(stats.Floor, Is.EqualTo(20));
        Assert.That(stats.Kills, Is.EqualTo(109));
        Assert.That(stats.Duration, Is.EqualTo(123.5f).Within(0.01f));
    }
}
