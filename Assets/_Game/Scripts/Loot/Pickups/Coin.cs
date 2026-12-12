using System.Collections;
using UnityEngine;

[RequireComponent(typeof(PickupAttract))]
public sealed class Coin : MonoBehaviour, IPickupEffect
{
    [SerializeField] private int value = 1;

    public void OnPickup(GameObject player)
    {
        player.GetComponent<PlayerWallet>().AddCoins(value);
        AudioManager.Instance?.PlaySfx(SfxCue.Coin);
    }

    public void AnimatePayment(Transform merchant)
    {
        GetComponent<PickupAttract>().enabled = false;
        foreach (var collider in GetComponentsInChildren<Collider2D>()) collider.enabled = false;
        StartCoroutine(FlyToMerchant(merchant));
    }

    private IEnumerator FlyToMerchant(Transform merchant)
    {
        yield return new WaitForSeconds(Random.Range(0f, 0.15f));
        yield return PickupMotion.Fly(gameObject, merchant, 5f, 0.2f, 1f);
        Destroy(gameObject);
    }
}
