using UnityEngine;

[RequireComponent(typeof(Chest))]
public sealed class BossChest : MonoBehaviour
{
    [SerializeField] private GameObject crown;
    [SerializeField] private SpriteRenderer medalPrefab;

    public BossDuel Duel { private get; set; }

    public void Reveal()
    {
        FloorManager.Instance.Checkpoint.medalsRevealed = true;
        FloorManager.Instance.RequestSave();
        crown.SetActive(false);
        PickupNotificationUI.Show("duel.choose");
        var left = Drop(Duel.Rewards.leftMove, -2.4f);
        var right = Drop(Duel.Rewards.rightMove, 2.4f);
        left.PairWith(right, Duel);
        right.PairWith(left, Duel);
    }

    private BossMedal Drop(BossMove move, float offset)
    {
        var medal = Instantiate(medalPrefab, transform.position, Quaternion.identity, FloorManager.RuntimeRoot);
        medal.sprite = move.icon;
        var drop = medal.gameObject.AddComponent<BossMedal>();
        drop.Move = move;
        ItemDrop.Throw(medal.gameObject, transform.position + new Vector3(offset, 0.25f));
        return drop;
    }
}
