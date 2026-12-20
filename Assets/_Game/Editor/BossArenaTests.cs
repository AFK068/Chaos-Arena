using System.Collections.Generic;
using System.Linq;
using ChaosArena.Shared;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public sealed class BossArenaTests
{
    private const string Prefab = "Assets/_Game/Prefabs/Rooms/Room_Boss.prefab";

    [Test]
    public void EachBossHasTwoDistinctLocalizedMoves()
    {
        var keys = new HashSet<string>();
        var icons = new HashSet<Sprite>();
        var ids = AssetDatabase.FindAssets("t:RoomData", new[] { "Assets/_Game/Data/Rooms/BossRooms" });
        Assert.That(ids, Has.Length.EqualTo(6));
        foreach (var id in ids)
        {
            var data = AssetDatabase.LoadAssetAtPath<RoomData>(AssetDatabase.GUIDToAssetPath(id));
            Assert.That(data.enemies.Single().prefab.GetComponent<EnemyHealth>().IsBoss, Is.True, data.name);
            foreach (var move in new[] { data.leftMove, data.rightMove })
            {
                Assert.That(move.icon, Is.Not.Null, data.name);
                Assert.That(icons.Add(move.icon), Is.True, data.name);
                Assert.That(keys.Add(move.key), Is.True, data.name);
                Assert.That(LocalizationCatalog.HasKey(move.key), Is.True, move.key);
                foreach (var language in new[] { "ru", "en", "tr" })
                    Assert.That(LocalizationCatalog.Get(move.key, language), Does.Contain("\n\n"), move.key);
            }
        }
    }

    [Test]
    public void DuelHasAnimationFramesAndSounds()
    {
        var fx = Resources.Load<DuelFx>("DuelFx");
        Assert.That(fx.stroke, Is.Not.Null);
        foreach (var frames in new[] { fx.imp, fx.pillar, fx.impact, fx.portal, fx.tentacle, fx.flame })
        {
            Assert.That(frames, Is.Not.Empty);
            Assert.That(frames.All(frame => frame != null));
        }
        var library = Resources.Load<SfxLibrary>("Audio/SfxLibrary");
        foreach (var cue in new[] { SfxCue.Gong, SfxCue.Cast })
            Assert.That(library.Find(cue).clips[0], Is.Not.Null, cue.ToString());
    }

    [Test]
    public void DuelRestoresHealthAndKeepsTheEffectOfHealthCaps()
    {
        var actor = new GameObject();
        try
        {
            var health = actor.AddComponent<PlayerHealth>();
            health.ApplyMaxHealthCap(4);
            health.PrepareForDuel();
            Assert.That(health.MaxHealth, Is.EqualTo(12));
            Assert.That(health.CurrentHealth, Is.EqualTo(health.MaxHealth));
            health.AddMaxHealth(2);
            Assert.That(health.MaxHealth, Is.EqualTo(12));
        }
        finally { Object.DestroyImmediate(actor); }
    }

    [Test]
    public void HomingRequiresRivalInRangeAndInFront()
    {
        var homing = new Homing(200f, 40f, 7f);
        Assert.That(homing.CanLock(new Vector2(6f, 1f), Vector2.right));
        Assert.That(homing.CanLock(Vector2.right * 8f, Vector2.right), Is.False);
        Assert.That(homing.CanLock(Vector2.left, Vector2.right), Is.False);
    }

    [Test]
    public void NewRunClearsDuelOutcomeAndCounters()
    {
        var stats = new RunStats { Result = DuelResult.Victory, Kills = 3, Coins = 4 };
        stats.StopTimer();
        stats.Reset();
        Assert.That(stats.Result, Is.EqualTo(DuelResult.None));
        Assert.That(stats.Kills, Is.Zero);
        Assert.That(stats.Coins, Is.Zero);
        Assert.That(stats.Floor, Is.EqualTo(1));
    }

    [Test]
    public void ArenaUsesASeparateChestFromTheOrdinaryPool()
    {
        var scene = EditorSceneManager.OpenPreviewScene("Assets/_Game/Scenes/Gameplay.unity");
        try
        {
            var floor = scene.GetRootGameObjects().SelectMany(root => root.GetComponentsInChildren<FloorManager>(true)).Single();
            var chest = floor.BossChestPrefab;
            Assert.That(chest.GetComponent<BossChest>(), Is.Not.Null);
            Assert.That(chest.GetComponent<Chest>(), Is.Not.Null);
            Assert.That(chest.GetComponent<ChestChoice>(), Is.Null);
            foreach (var ordinary in Resources.LoadAll<GameObject>("Chests"))
                Assert.That(ordinary.GetComponent<BossChest>(), Is.Null, ordinary.name);
        }
        finally { EditorSceneManager.ClosePreviewScene(scene); }
    }

    [Test]
    public void EveryBossUsesTheArenaAndEveryOtherRoomKeepsItsOwnLayout()
    {
        var arena = AssetDatabase.LoadAssetAtPath<GameObject>(Prefab);
        Assert.That(arena, Is.Not.Null);
        foreach (var id in AssetDatabase.FindAssets("t:RoomData", new[] { "Assets/_Game/Data/Rooms" }))
        {
            var data = AssetDatabase.LoadAssetAtPath<RoomData>(AssetDatabase.GUIDToAssetPath(id));
            Assert.That(data.roomPrefab == arena, Is.EqualTo(data.type == RoomType.Boss), data.name);
        }
    }

    [Test]
    public void ArenaAllyHasItsOwnWeaponAndCannotTriggerPlayerDoors()
    {
        var room = AssetDatabase.LoadAssetAtPath<GameObject>(Prefab).GetComponent<Room>();
        using var settings = new SerializedObject(room);
        var ally = (Gladiator)settings.FindProperty("gladiatorPrefab").objectReferenceValue;
        Assert.That(ally, Is.Not.Null);
        Assert.That(ally.CompareTag("Player"), Is.False);
        Assert.That(ally.GetComponent<EnemyHealth>(), Is.Null);
        Assert.That(ally.GetComponent<PlayerHealth>(), Is.Not.Null);
        Assert.That(ally.GetComponent<Rigidbody2D>().gravityScale, Is.Zero);
        Assert.That(ally.GetComponent<Collider2D>().isTrigger, Is.False);
        var shot = ally.GetComponent<PlayerProjectileLoadout>().Current;
        Assert.That(shot.CreateHit(1f).Damage, Is.Positive);
        Assert.That(shot.CreateHit(1f).DebuffType, Is.EqualTo(DebuffType.None));
    }

    [Test]
    public void PerimeterMatchesTheOvalAndLeavesAllEntriesClear()
    {
        var arena = Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>(Prefab));
        try
        {
            var room = arena.GetComponent<Room>();
            var wall = arena.GetComponentInChildren<PolygonCollider2D>();
            Physics2D.SyncTransforms();
            Assert.That(wall.CompareTag("Wall"));
            Assert.That(wall.gameObject.layer, Is.EqualTo(LayerMask.NameToLayer("Walls")));
            Assert.That(wall.isTrigger, Is.False);
            Assert.That(wall.OverlapPoint(room.Center), Is.False);
            foreach (Direction side in System.Enum.GetValues(typeof(Direction)))
            {
                var entry = room.GetEntryPosition(side);
                Assert.That(Vector2.Distance(entry, room.Center), Is.GreaterThan(3f), side.ToString());
                Assert.That(Vector2.Distance(wall.ClosestPoint(entry), entry), Is.GreaterThan(1f), side.ToString());
                var ally = room.GladiatorLanding(entry);
                Assert.That(Vector2.Distance(wall.ClosestPoint(ally), ally), Is.GreaterThan(1f), side.ToString());
                Assert.That(Vector2.Distance(ally, entry), Is.GreaterThan(1f), side.ToString());
                Assert.That(Vector2.Distance(ally + Vector2.up * 1.55f, entry), Is.GreaterThan(1f), side.ToString());
            }

            for (int i = 0; i < 72; i++)
            {
                float angle = i * 5 * Mathf.Deg2Rad;
                var edge = new Vector2(391 * Mathf.Cos(angle), 227 * Mathf.Sin(angle)) / 40;
                Assert.That(wall.OverlapPoint(edge * 0.98f), Is.False, $"Inside {i}");
                Assert.That(wall.OverlapPoint(edge * 1.02f), Is.True, $"Outside {i}");
            }
        }
        finally
        {
            Object.DestroyImmediate(arena);
        }
    }
}
