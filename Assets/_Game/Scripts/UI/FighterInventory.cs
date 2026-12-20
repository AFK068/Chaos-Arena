using System.Collections.Generic;
using ChaosArena.Shared;
using UnityEngine;

// A snapshot taken when the inventory pauses the fight.
public sealed class FighterInventory
{
    public readonly string Name;
    public readonly List<Entry> Entries = new();
    public readonly int Health, MaxHealth, Damage, Volley;
    public readonly float Rate;

    public readonly struct Entry
    {
        public readonly Sprite Icon;
        public readonly string Kind, Title, Description;

        public Entry(GameObject item, IReadOnlyList<GameObject> gear, GameObject removed = null)
            : this(item.GetComponent<SpriteRenderer>().sprite, "inventory.item", item.GetComponent<ProximityLabel>().ContentKey)
        {
            int score = ItemRating.Score(item.GetComponent<ProximityLabel>().ContentKey, gear, removed);
            Kind = LocalizationService.FormatText("inventory.power", score);
        }

        public Entry(Sprite icon, string kind, string key)
        {
            Icon = icon;
            Kind = LocalizationService.GetText(kind);
            string content = LocalizationService.GetText(key);
            var paragraphs = content.Split("\n\n");
            Title = paragraphs[0];
            var effect = paragraphs[^1];
            Description = key switch
            {
                LocalizationCatalog.ItemDeathMask => LocalizationService.GetText("inventory.rage"),
                LocalizationCatalog.ItemVoodoo => LocalizationService.GetText("inventory.voodoo"),
                LocalizationCatalog.ItemScrollOfSplitting or LocalizationCatalog.ItemShardOfRage => effect.Replace("\n", " · "),
                _ => effect.Replace("\n", " ")
            };
        }
    }

    public FighterInventory(GameManager run, GameObject actor, bool hero, bool preview = false, bool fallen = false)
    {
        var health = actor.GetComponent<PlayerHealth>();
        var gun = actor.GetComponent<PlayerShoot>();
        var shot = actor.GetComponent<PlayerProjectileLoadout>().Current;
        Name = LocalizationService.GetText(hero ? "inventory.hero" : "duel.rival");
        MaxHealth = health.MaxHealth;
        Rate = gun.ShotsPerSecond;
        Volley = gun.VolleySize;
        float multiplier = gun.DamageMultiplier;

        if (actor.TryGetComponent<DuelFighter>(out var fighter))
            Entries.Add(new Entry(fighter.Move.icon, "inventory.move", fighter.Move.key));

        var gear = hero ? run.PlayerInventory.Items : run.GladiatorInventory.Items;
        foreach (var item in gear)
        {
            Entries.Add(new Entry(item, gear));

            // Before landing, read upgrades without spawning an actor or triggering pickup effects.
            if (!preview) continue;
            if (item.TryGetComponent<VoodooPickup>(out var voodoo))
            {
                MaxHealth = Mathf.Min(MaxHealth, voodoo.MaxHealthCap);
                multiplier *= voodoo.DamageMultiplier;
            }
            if (item.TryGetComponent<HollowVeinPickup>(out _)) MaxHealth = Mathf.Min(MaxHealth, HollowVeinPickup.HealthCap);
            if (item.TryGetComponent<QuickHandsPickup>(out _)) Rate *= QuickHandsPickup.RateMultiplier;
            if (item.TryGetComponent<ScrollPickup>(out _))
            {
                Rate /= PlayerShoot.SplitInterval;
                Volley = 3;
            }
        }

        Health = fallen ? 0 : preview ? MaxHealth : health.CurrentHealth;
        Damage = shot.CreateHit(multiplier).Damage;
        Entries.Add(new Entry(shot.Icon, "inventory.shot", shot.ContentKey));
    }

    public static FighterInventory Gladiator(GameManager run, Room room)
    {
        var ally = room.Ally;
        bool waiting = ally == null || ally.GetComponent<GladiatorView>().IsLanding;
        var actor = waiting ? room.GladiatorPrefab : ally;
        return new FighterInventory(run, actor.gameObject, false, waiting, room.AllyArrived && ally == null);
    }
}
