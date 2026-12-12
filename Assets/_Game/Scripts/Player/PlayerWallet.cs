using UnityEngine;

public sealed class PlayerWallet : MonoBehaviour
{
    public int Coins { get; private set; }
    public event System.Action<int> Changed;

    public void AddCoins(int amount)
    {
        if (amount <= 0) return;
        Coins += amount;
        Changed?.Invoke(Coins);
    }

    public bool TrySpend(int amount)
    {
        if (amount < 0 || Coins < amount) return false;
        Coins -= amount;
        Changed?.Invoke(Coins);
        return true;
    }
}
