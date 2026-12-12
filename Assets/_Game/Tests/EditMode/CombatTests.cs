using ChaosArena.Shared;
using NUnit.Framework;

public sealed class CombatTests
{
    [TestCase(1, false, 100, 100)]
    [TestCase(1, true, 100, 100)]
    [TestCase(3, false, 130, 120)]
    [TestCase(3, true, 116, 112)]
    public void ScalingUsesTheSameFloorForHealthAndContact(int floor, bool boss, int health, int damage)
    {
        Assert.That(DifficultyScaler.ScaleHp(100, floor, boss), Is.EqualTo(health));
        Assert.That(DifficultyScaler.ScaleDamage(100, floor, boss), Is.EqualTo(damage));
    }

    [Test]
    public void FractionalTicksAccumulateAndIncludeTheEndOfTheEffect()
    {
        var effect = new DamageOverTime();
        effect.Apply(10f, 1f, 0.5f, 0.5f);
        Assert.That(effect.Tick(10.5f), Is.Zero);
        Assert.That(effect.Tick(11f), Is.EqualTo(1));
        Assert.That(effect.Active(11f), Is.False);
        Assert.That(effect.Tick(12f), Is.Zero);
    }

    [Test]
    public void RefreshPreservesPendingTicksAndFractionalDamage()
    {
        var effect = new DamageOverTime();
        effect.Apply(0f, 1f, 0.5f, 0.5f);
        Assert.That(effect.Tick(0.5f), Is.Zero);
        effect.Apply(0.75f, 1f, 0.5f, 0.5f);
        Assert.That(effect.Tick(1f), Is.EqualTo(1));
        Assert.That(effect.Active(1.5f), Is.True);
        Assert.That(effect.Tick(1.5f), Is.Zero);
        effect.Apply(2f, 1f, 0.5f, 0.5f);
        Assert.That(effect.Tick(2.5f), Is.Zero);
    }

    [Test]
    public void LongFrameCountsOnlyTicksInsideTheDurationOnce()
    {
        var effect = new DamageOverTime();
        effect.Apply(0f, 1.1f, 2f, 0.25f);
        Assert.That(effect.Tick(3f), Is.EqualTo(8));
        Assert.That(effect.Tick(3f), Is.Zero);
    }

    [Test]
    public void EmptyAndZeroDurationEffectsAreInactive()
    {
        var effect = new DamageOverTime();
        Assert.That(effect.Tick(0f), Is.Zero);
        effect.Apply(0f, 0f, 42f, 0f);
        Assert.That(effect.Tick(1f), Is.Zero);
        Assert.That(effect.Active(1f), Is.False);
    }
}
