using UnityEngine;
using TMPro;

public class CoinDisplay : MonoBehaviour
{
    [SerializeField] private PlayerWallet wallet;
    [SerializeField] private TMP_Text coinText;

    private void OnEnable()
    {
        wallet.Changed += ShowCoins;
        ShowCoins(wallet.Coins);
    }

    private void OnDisable()
    {
        if (wallet != null) wallet.Changed -= ShowCoins;
    }

    private void ShowCoins(int coins) => coinText.text = coins.ToString();
}
