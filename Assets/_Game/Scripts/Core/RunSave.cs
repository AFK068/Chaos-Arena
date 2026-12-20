using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

[Serializable]
public sealed class RunSave
{
    private const string Key = "run.checkpoint.v1";
    public int floor, seed, room;
    public Vector2 position;
    public int[] cleared;
    public string[] bosses;
    public int kills, coins, collected, health, maxHealth, stacks;
    public float elapsed;
    public string[] hero, gladiator, purchases;
    public string projectile;
    public bool chestOpened, medalsRevealed, victory;
    public bool shopReady, shopClosed, shopRefreshed, skeletonDefeated;
    public string[] choice = Array.Empty<string>();
    public string duelMove;
    public List<Drop> drops = new();
    public List<Offer> stock = new();

    [Serializable]
    public struct Drop
    {
        public string id;
        public Vector2 position;
    }

    [Serializable]
    public struct Offer
    {
        public string id;
        public Vector2 position;
        public int price;
        public bool extra;
    }

    public void CapturePlayer(GameManager game, GameObject player)
    {
        var life = player.GetComponent<PlayerHealth>();
        var wallet = player.GetComponent<PlayerWallet>();
        health = life.CurrentHealth;
        maxHealth = life.BaseMaxHealth;
        stacks = player.TryGetComponent<ShardOfRageBuff>(out var shard) ? shard.Stacks : 0;
        coins = wallet.Coins;
        collected = wallet.Collected;
        projectile = player.GetComponent<PlayerProjectileLoadout>().Current.name;
        hero = game.PlayerInventory.Items.Select(x => x.name).ToArray();
        gladiator = game.GladiatorInventory.Items.Select(x => x.name).ToArray();
        purchases = LootPool.Shared.Projectiles.Where(game.PlayerInventory.Contains).Select(x => x.name).ToArray();
        kills = game.CurrentRun.Kills;
        elapsed = game.CurrentRun.Duration;
    }

    public void RestorePlayer(GameManager game, GameObject player)
    {
        var pool = LootPool.Shared;
        foreach (string id in hero)
        {
            var item = (GameObject)pool.Find(id);
            if (game.PlayerInventory.Add(item)) item.GetComponent<IEquipmentEffect>().OnPickup(player);
        }
        foreach (string id in gladiator) game.GladiatorInventory.Add((GameObject)pool.Find(id));
        foreach (string id in purchases) game.PlayerInventory.RememberPurchase((ProjectileDefinition)pool.Find(id));
        player.GetComponent<PlayerProjectileLoadout>().Restore((ProjectileDefinition)pool.Find(projectile));
        player.GetComponent<PlayerWallet>().Restore(coins, collected);
        player.GetComponent<PlayerHealth>().RestoreRun(maxHealth, health);
        if (player.TryGetComponent<ShardOfRageBuff>(out var shard)) shard.Restore(stacks);
    }

    public static RunSave Read() => Decode(PlayerPrefs.GetString(Key));

    public static RunSave Decode(string json)
    {
        if (string.IsNullOrWhiteSpace(json)) return null;
        RunSave save;
        try { save = JsonUtility.FromJson<RunSave>(json); }
        catch (ArgumentException) { return null; }
        return save != null && save.IsValid() ? save : null;
    }

    private bool IsValid()
    {
        var pool = LootPool.Shared;
        bool Equipment(string[] ids) => ids is { Length: <= ItemInventory.Capacity } &&
            ids.Distinct().Count() == ids.Length && ids.All(id =>
                pool.Find(id) is GameObject item && item.TryGetComponent<IEquipmentEffect>(out _));
        return floor > 0 && room >= 0 && cleared != null && cleared.All(id => id >= 0) &&
            bosses is { Length: > 0 } && bosses.All(id => !string.IsNullOrEmpty(id)) &&
            bosses.Distinct().Count() == bosses.Length &&
            float.IsFinite(elapsed) && elapsed >= 0 && float.IsFinite(position.x) && float.IsFinite(position.y) &&
            health > 0 && health <= maxHealth && kills >= 0 && coins >= 0 && collected >= coins &&
            Equipment(hero) && Equipment(gladiator) && Equipment(choice) &&
            (choice.Length == 0 || chestOpened && choice.Length == 2) &&
            pool.Find(projectile) is ProjectileDefinition && purchases != null &&
            purchases.All(id => pool.Find(id) is ProjectileDefinition) &&
            drops != null && drops.All(x => pool.Find(x.id) != null) &&
            stock != null && stock.All(x => x.price > 0 && pool.Find(x.id) != null);
    }

    public void Write()
    {
        PlayerPrefs.SetString(Key, JsonUtility.ToJson(this));
        PlayerPrefs.Save();
    }

    public static void Clear()
    {
        PlayerPrefs.DeleteKey(Key);
        PlayerPrefs.Save();
    }
}
