using System.Collections;
using ChaosArena.Shared;
using UnityEngine;

public sealed class BossDuel : MonoBehaviour
{
    public RoomData Rewards { get; private set; }
    public bool Choosing { get; private set; }

    private Gladiator _gladiator;
    private DuelFighter _hero, _rival;
    private DuelHud _hud;

    public void OfferRewards(Room room)
    {
        Rewards = room.Node.data;
        _gladiator = room.Ally;
        foreach (var hazard in FloorManager.RuntimeRoot.GetComponentsInChildren<HazardZone>())
            hazard.enabled = false;
        var move = FloorManager.Instance.Checkpoint.duelMove;
        if (string.IsNullOrEmpty(move))
        {
            StartCoroutine(SpawnChest());
            return;
        }
        Choosing = true;
        if (move == Rewards.leftMove.key) Choose(Rewards.leftMove, Rewards.rightMove);
        else Choose(Rewards.rightMove, Rewards.leftMove);
    }

    private IEnumerator SpawnChest()
    {
        Vector3 center = transform.position;
        yield return new WaitForSeconds(SpawnEffect.Play(center, 2f));
        var floor = FloorManager.Instance;
        var chest = Instantiate(floor.BossChestPrefab, center, Quaternion.identity, FloorManager.RuntimeRoot);
        chest.GetComponent<BossChest>().Duel = this;
        Choosing = true;
        if (floor.Checkpoint.medalsRevealed)
        {
            chest.GetComponent<BossChest>().Reveal();
            Destroy(chest);
        }
    }

    public void Choose(BossMove heroMove, BossMove rivalMove)
    {
        if (!Choosing) return;
        Choosing = false;
        var floor = FloorManager.Instance;
        floor.Checkpoint.duelMove = heroMove.key;
        floor.SaveCheckpoint();
        PickupNotificationUI.Hide();
        _hero = FloorManager.Player.gameObject.AddComponent<DuelFighter>();
        _rival = _gladiator.gameObject.AddComponent<DuelFighter>();
        _hero.Prepare(_rival, heroMove, transform.position + Vector3.left * 4f);
        _rival.Prepare(_hero, rivalMove, transform.position + Vector3.right * 4f);
        _hero.Health.OnPlayerDied += Lose;
        _rival.Health.OnPlayerDied += Win;
        if (_hero.TryGetComponent<MobileControlsController>(out var touch)) touch.BindDuel(_hero);
        _hud = new GameObject("DuelHud").AddComponent<DuelHud>();
        _hud.Bind(_hero, _rival);
        StartCoroutine(Countdown());
    }

    private IEnumerator Countdown()
    {
        for (int i = 3; i > 0; i--)
        {
            _hud.Announce(i.ToString());
            AudioManager.Instance?.PlaySfx(SfxCue.UiClick);
            yield return new WaitForSeconds(0.75f);
        }
        AudioManager.Instance?.PlaySfx(SfxCue.Gong);
        _hud.Announce(LocalizationService.GetText("duel.start"));
        _hero.Begin();
        _rival.Begin();
        _gladiator.Duel(_rival);
        yield return new WaitForSeconds(0.6f);
        _hud.Announce("");
    }

    private void Win() => Finish(DuelResult.Victory);
    private void Lose() => Finish(DuelResult.Defeat);

    private void Finish(DuelResult result)
    {
        if (!_hero.Fighting) return;
        StopAllCoroutines();
        _hero.Health.OnPlayerDied -= Lose;
        _rival.Health.OnPlayerDied -= Win;
        var run = GameManager.Instance.CurrentRun;
        run.Result = result;
        _hero.Stop();
        _rival.Stop();
        _gladiator.StandDown();
        if (result == DuelResult.Victory)
        {
            var save = FloorManager.Instance.Checkpoint;
            save.victory = true;
            save.elapsed = run.Duration;
            save.Write();
            _gladiator.Leave();
            _hud.Announce(LocalizationService.GetText("duel.victory"));
        }
        else
        {
            run.StopTimer();
            _hud.gameObject.SetActive(false);
        }
        StartCoroutine(ShowResult(result));
    }

    private IEnumerator ShowResult(DuelResult result)
    {
        yield return new WaitForSeconds(1.2f);
        if (result == DuelResult.Defeat)
        {
            GameManager.Instance.GoToGameOver();
            yield break;
        }

        Destroy(_hud.gameObject);
        _hero.ReturnToRun();
        var floor = FloorManager.Instance;
        floor.RequestSave();
        yield return new WaitForSeconds(SpawnEffect.Play(transform.position, 2f));
        Instantiate(floor.PortalPrefab, transform.position, Quaternion.identity, FloorManager.RuntimeRoot);
        PickupNotificationUI.Show(() => LocalizationService.FormatText("duel.portal", floor.CurrentFloor + 1));
    }
}
