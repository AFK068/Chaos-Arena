using System.Collections;
using UnityEngine;

public static class DuelMoves
{
    private static DuelFx _fx;
    private static DuelFx Fx => _fx != null ? _fx : _fx = Resources.Load<DuelFx>("DuelFx");
    private static readonly Color Fire = new(1f, 0.42f, 0.09f);
    private static readonly Color Light = new(1f, 0.87f, 0.44f);

    public static float Recharge(string key) => key switch
    {
        "boss.move.HealingSeal" => 9f,
        "boss.move.SummonImp" => 8f,
        "boss.move.Rift" or "boss.move.TwinSlash" => 4f,
        _ => 5.5f
    };

    public static IEnumerator Cast(DuelFighter caster)
    {
        var target = caster.Rival;
        Vector2 start = caster.Position;
        Vector2 point = target.Position;
        Vector2 aim = (point - start).normalized;
        if (aim == Vector2.zero) aim = Vector2.right;
        caster.Movement.SetFacingDirection(aim);

        return caster.Move.key switch
        {
            "boss.move.SunPillar" => Strike(target, point, false),
            "boss.move.Tentacle" => Strike(target, point, true),
            "boss.move.Snare" => Snare(target, point),
            "boss.move.SummonImp" => Summon(target, start),
            "boss.move.FireRing" => FireRing(target, start),
            "boss.move.LightDash" => FireTrail(caster, aim),
            "boss.move.HealingSeal" => Heal(caster, start),
            "boss.move.TwinSlash" => Slash(caster, aim),
            "boss.move.Lunge" => Rush(caster, aim, false),
            "boss.move.Charge" => Rush(caster, aim, true),
            "boss.move.Fault" => Wave(target, start, aim),
            "boss.move.Rift" => Rift(caster, point, aim),
            _ => throw new System.ArgumentException(caster.Move.key)
        };
    }

    private static IEnumerator Strike(DuelFighter target, Vector2 point, bool tentacle)
    {
        float delay = tentacle ? 0.4f : 0.62f;
        float radius = tentacle ? 1.3f : 1.85f;
        Fx.Ring(point, radius, tentacle ? Color.red : Light, delay);
        yield return new WaitForSeconds(delay);
        Fx.Play(tentacle ? Fx.tentacle : Fx.pillar, point + Vector2.up * 0.9f, 3.8f, 0.52f);
        if (Vector2.Distance(target.Position, point) <= radius) target.Hit(2);
    }

    private static IEnumerator Snare(DuelFighter target, Vector2 point)
    {
        var trap = Fx.Ring(point, 1.45f, Color.cyan, 3.6f);
        yield return new WaitForSeconds(0.28f);
        while (trap != null)
        {
            if (Vector2.Distance(point, target.Position) < 1.45f)
            {
                Object.Destroy(trap.gameObject);
                Fx.Play(Fx.impact, point, 2.5f, 0.35f);
                if (target.Hit(1)) target.Movement.Slow(0.32f, 2.25f);
                yield break;
            }
            yield return null;
        }
    }

    private static IEnumerator Summon(DuelFighter target, Vector2 point)
    {
        var imp = Fx.Play(Fx.imp, point, 0.84f, 5f, true);
        var sprite = imp.GetComponent<SpriteRenderer>();
        float next = 0f;
        int attacks = 0;
        while (imp != null)
        {
            sprite.flipX = target.Position.x < imp.position.x;
            imp.position = Vector2.MoveTowards(imp.position, target.Position, 5.8f * Time.deltaTime);
            if (Time.time >= next && Vector2.Distance(imp.position, target.Position) < 0.8f)
            {
                next = Time.time + 0.9f;
                Fx.Play(Fx.impact, imp.position, 1.2f, 0.25f);
                target.Hit(1);
                if (++attacks == 2) Object.Destroy(imp.gameObject);
            }
            yield return null;
        }
    }

    private static IEnumerator FireRing(DuelFighter target, Vector2 point)
    {
        var ring = Fx.Ring(point, 0.3f, Fire, 0.7f);
        ring.startWidth = ring.endWidth = 0.2f;
        float start = Time.time;
        bool hit = false;
        while (ring != null)
        {
            float radius = 0.3f + (Time.time - start) * 7.5f;
            DuelFx.Arc(ring, point, radius, 0f, 360f);
            if (!hit && Mathf.Abs(Vector2.Distance(point, target.Position) - radius) < 0.8f)
            {
                target.ApplyHit(new HitData(1, DebuffType.Burn, 1f, 1f, 0.5f));
                Fx.Play(Fx.flame, target.Position, 1.45f, 0.55f);
                hit = true;
            }
            yield return null;
        }
    }

    private static IEnumerator FireTrail(DuelFighter caster, Vector2 aim)
    {
        var trail = Fx.Stroke(Fire, 0.48f, 2.5f);
        Vector2 start = caster.Position;
        trail.SetPosition(0, start);
        caster.Movement.Burst(aim, 23f, 0.24f);
        float next = 0f;
        Vector2 end = start;
        bool following = true;
        while (trail != null)
        {
            if (following)
            {
                end = caster.Position;
                following = caster.Movement.IsDashing;
            }
            trail.SetPosition(1, end);
            var delta = end - start;
            float t = Vector2.Dot(caster.Rival.Position - start, delta) / Mathf.Max(delta.sqrMagnitude, 0.01f);
            if (Time.time >= next && Vector2.Distance(caster.Rival.Position, Vector2.Lerp(start, end, t)) < 0.85f)
            {
                caster.Rival.Hit(1);
                next = Time.time + 0.9f;
            }
            yield return null;
        }
    }

    private static IEnumerator Heal(DuelFighter caster, Vector2 point)
    {
        Fx.Ring(point, 1.55f, Color.green, 1f);
        Fx.Play(Fx.pillar, point + Vector2.up * 0.65f, 2.75f, 1f);
        for (float end = Time.time + 1f; Time.time < end; )
        {
            if (Vector2.Distance(point, caster.Position) > 1.55f) yield break;
            yield return null;
        }
        caster.Health.Heal(2);
    }

    private static IEnumerator Slash(DuelFighter caster, Vector2 aim)
    {
        float angle = Mathf.Atan2(aim.y, aim.x) * Mathf.Rad2Deg;
        for (int i = 0; i < 2; i++)
        {
            var arc = Fx.Stroke(i == 0 ? Light : Fire, 0.18f, 0.18f);
            DuelFx.Arc(arc, caster.Position, 2f + i * 0.35f, angle, 150f);
            Vector2 delta = caster.Rival.Position - caster.Position;
            if (delta.magnitude <= 2.65f && Vector2.Angle(aim, delta) <= 75f)
                caster.Rival.Hit(1);
            yield return new WaitForSeconds(0.23f);
        }
    }

    private static IEnumerator Rush(DuelFighter caster, Vector2 aim, bool charge)
    {
        if (charge)
        {
            caster.Movement.SetLocked(true);
            var mark = Fx.Stroke(Fire, 0.09f, 0.32f);
            mark.SetPosition(0, caster.Position);
            mark.SetPosition(1, caster.Position + aim * 6f);
            yield return new WaitForSeconds(0.32f);
            if (caster.CanAct) caster.Movement.SetLocked(false);
        }
        if (!caster.CanAct) yield break;
        caster.Movement.Burst(aim, 24f, 0.25f);
        while (caster.Movement.IsDashing)
        {
            var rival = caster.Rival;
            if (Vector2.Distance(caster.Position, rival.Position) < 1.1f)
            {
                Fx.Play(Fx.impact, rival.Position, 1.7f, 0.3f);
                if (rival.Hit(1))
                {
                    if (charge) rival.Stun(0.75f);
                    else rival.Movement.Burst(aim, 15f, 0.2f);
                }
                yield break;
            }
            yield return null;
        }
    }

    private static IEnumerator Wave(DuelFighter target, Vector2 point, Vector2 aim)
    {
        var wave = Fx.Stroke(Light, 0.25f, 1.3f);
        float angle = Mathf.Atan2(aim.y, aim.x) * Mathf.Rad2Deg;
        for (float d = 0f; d < 14f; d += 12f * Time.deltaTime)
        {
            Vector2 hit = point + aim * d;
            DuelFx.Arc(wave, hit - aim, 1.3f, angle, 135f);
            if (Vector2.Distance(hit, target.Position) < 1.3f)
            {
                Fx.Play(Fx.impact, hit, 2f, 0.35f);
                target.Hit(2);
                break;
            }
            yield return null;
        }
        if (wave != null) Object.Destroy(wave.gameObject);
    }

    private static IEnumerator Rift(DuelFighter caster, Vector2 point, Vector2 aim)
    {
        Vector2 destination = point + aim * 1.55f;
        int walls = LayerMask.GetMask("Walls");
        if (Physics2D.Linecast(point, destination, walls) || Physics2D.OverlapCircle(destination, 0.55f, walls))
            destination = Vector2.MoveTowards(point, FloorManager.CurrentRoom.Center, 1.55f);
        Fx.Play(Fx.portal, caster.Position, 2.4f, 0.45f);
        Fx.Play(Fx.portal, destination, 2.4f, 0.45f);
        caster.Warp(destination);
        yield break;
    }
}
