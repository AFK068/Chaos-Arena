using System.Collections;
using System.Collections.Generic;
using ChaosArena.Shared;
using UnityEngine;

[RequireComponent(typeof(SpriteSheetAnimator), typeof(ProximityLabel))]
public sealed class MerchantController : MonoBehaviour, IInteractable
{
    private const int RefreshPrice = 10;
    private const float ItemRadius = 0.75f;

    [Header("Main Item Pool (overrides config)")]
    [SerializeField] private List<GameObject> mainItemPool = new();

    [Header("Additional Item Pool (overrides config)")]
    [SerializeField] private List<GameObject> additionalItemPool = new();

    [Header("Shop")]
    [SerializeField] private GameObject coinPrefab;
    [SerializeField] private int coinsPerPurchase = 5;
    [SerializeField] private float columnSpacing = 2.0f;
    [SerializeField] private Vector2 gridOffset = new Vector2(0f, -4f);

    [Header("Sprites")]
    [SerializeField] private Sprite[] idleFrames;
    [SerializeField] private Sprite[] walkFrames;
    [SerializeField] private Sprite[] showFrames;
    [SerializeField] private float fps = 8f;

    [Header("Death")]
    [SerializeField] private GameObject skeletonPrefab;
    [SerializeField] private float skeletonSpawnDelay = 0.5f;

    [Header("Wander")]
    [SerializeField] private float wanderRadius = 4f;
    [SerializeField] private float moveSpeed = 1.5f;
    [SerializeField] private float waitMinTime = 1f;
    [SerializeField] private float waitMaxTime = 3f;
    [SerializeField] private float stopPlayerRadius = 3f;

    private Vector3 _origin;
    private PlayerWallet _wallet;
    private SpriteSheetAnimator _animation;
    private Rigidbody2D _rb;
    private bool _facingRight = true;
    private bool _isDead;
    private bool _refreshed;
    private ProximityLabel _label;
    private Collider2D _range;
    private readonly List<(GameObject drop, Vector3 position, bool extra)> _stock = new();
    private List<Object> _upgrades;
    private List<Object> _extras;
    private Room _room;

    private void Start()
    {
        _origin = transform.position;
        _wallet = FloorManager.Player.GetComponent<PlayerWallet>();
        _wallet.Changed += OnCoinsChanged;
        _animation = GetComponent<SpriteSheetAnimator>();
        _rb = GetComponent<Rigidbody2D>();
        _label = GetComponent<ProximityLabel>();
        _range = System.Array.Find(GetComponents<Collider2D>(), c => c.isTrigger);
        _label.Hint = RefreshHint;
        SpawnItems();
        StartCoroutine(WanderRoutine());

        _room = GetComponentInParent<Room>();
        if (_room != null) _room.OnLeft += HandleRoomLeft;
    }

    private void OnDestroy()
    {
        if (_wallet != null) _wallet.Changed -= OnCoinsChanged;
        if (_room != null) _room.OnLeft -= HandleRoomLeft;
    }

    private void HandleRoomLeft()
    {
        if (_isDead) return;
        _isDead = true;
        StopAllCoroutines();
        StopMoving();

        foreach (var slot in _stock) Destroy(slot.drop);
        _stock.Clear();

        StartCoroutine(SpawnSkeletonRoutine());
    }

    private IEnumerator SpawnSkeletonRoutine()
    {
        yield return new WaitForSeconds(skeletonSpawnDelay);

        if (skeletonPrefab != null)
            Instantiate(skeletonPrefab, transform.position, Quaternion.identity, FloorManager.RuntimeRoot);

        Destroy(gameObject);
    }

    private bool CanRefresh
    {
        get
        {
            if (_isDead || _refreshed || _stock.Count == 0) return false;
            int extras = _stock.Exists(slot => slot.extra) ? 1 : 0;
            return _extras.Count >= extras && _upgrades.Count >= _stock.Count - extras;
        }
    }

    private void OnCoinsChanged(int _) => LabelUI.Instance.Refresh(_label);

    private string RefreshHint()
    {
        if (!CanRefresh) return null;
        var text = LocalizationService.FormatText(LocalizationCatalog.MerchantSwap, RefreshPrice);
        if (_wallet.Coins >= RefreshPrice) return text;
        return $"{text}\n<color=#FF7561>{LocalizationService.GetText(LocalizationCatalog.NotEnoughCoins)}</color>";
    }

    public Vector3 GetInteractionPosition() => transform.position;

    public bool CanInteract(GameObject interactor) =>
        CanRefresh && interactor == _wallet.gameObject && _wallet.Coins >= RefreshPrice &&
        _range.OverlapPoint(interactor.transform.position);

    public void Interact(GameObject interactor)
    {
        if (!CanInteract(interactor)) return;
        _upgrades.RemoveAll(GameManager.Instance.PlayerInventory.Contains);
        if (!CanRefresh || !_wallet.TrySpend(RefreshPrice))
        {
            LabelUI.Instance.Refresh(_label);
            return;
        }

        _refreshed = true;
        for (int i = 0; i < _stock.Count; i++)
        {
            var (drop, position, extra) = _stock[i];
            drop.SetActive(false);
            Destroy(drop);
            _stock[i] = (SpawnItem(position, extra), position, extra);
        }
        AudioManager.Instance?.PlaySfx(SfxCue.Coin);
        LabelUI.Instance.Refresh(_label);
    }

    private void SpawnItems()
    {
        _upgrades = LootPool.Shared.Available(mainItemPool);
        _extras = new List<Object>(additionalItemPool.Count > 0 ? additionalItemPool : LootPool.Shared.ShopExtras);
        LootPool.Shuffle(_upgrades);
        LootPool.Shuffle(_extras);

        int upgrades = Mathf.Min(2, _upgrades.Count);
        int count = upgrades + (_extras.Count > 0 ? 1 : 0);
        for (int i = 0; i < count; i++)
        {
            float x = (i - (count - 1) * 0.5f) * columnSpacing;
            var position = _origin + (Vector3)gridOffset + Vector3.right * x;
            bool extra = i == upgrades;
            _stock.Add((SpawnItem(position, extra), position, extra));
        }
    }

    private GameObject SpawnItem(Vector3 position, bool extra)
    {
        var pool = extra ? _extras : _upgrades;
        var item = pool[0];
        pool.RemoveAt(0);
        int price = extra ? Random.Range(10, 16) : Random.Range(25, 51);
        var go = LootPool.Shared.Spawn(item, position);
        // Одинаковая зона покупки для спрайтов разного масштаба.
        go.GetComponent<CircleCollider2D>().radius = ItemRadius / go.transform.lossyScale.x;
        go.AddComponent<ShopPriceTag>().Init(price);
        if (go.TryGetComponent<PickupAttract>(out var attract)) Destroy(attract);

        void Purchased()
        {
            if (item is ProjectileDefinition shot)
                GameManager.Instance.PlayerInventory.RememberPurchase(shot);
            _stock.RemoveAll(slot => slot.drop == go);
            LabelUI.Instance.Refresh(_label);
            if (price > 0 && coinPrefab != null)
                StartCoroutine(ShowPayment(go.transform.position));
        }

        if (go.TryGetComponent<ProjectilePickup>(out var projectile))
        {
            projectile.SetPrice(price);
            projectile.OnPurchased += Purchased;
            return go;
        }

        if (!go.TryGetComponent<InteractablePickup>(out var pickup))
            pickup = go.AddComponent<InteractablePickup>();
        pickup.SetPrice(price);
        pickup.OnPurchased += Purchased;
        return go;
    }

    private IEnumerator ShowPayment(Vector3 position)
    {
        var delay = new WaitForSeconds(0.05f);
        for (int i = 0; i < coinsPerPurchase; i++)
        {
            var offset = (Vector3)Random.insideUnitCircle * 0.4f;
            var coin = Instantiate(coinPrefab, position + offset, Quaternion.identity, FloorManager.RuntimeRoot);
            coin.GetComponent<Coin>().AnimatePayment(transform);
            yield return delay;
        }
    }

    private IEnumerator WanderRoutine()
    {
        while (true)
        {
            if (PlayerNearby())
            {
                StopMoving();
                _animation.PlayLoop(showFrames, fps);
                yield return null;
                continue;
            }

            var target = _origin + Vector3.right * Random.Range(-wanderRadius, wanderRadius);

            _animation.PlayLoop(walkFrames, fps);
            float elapsed = 0f;
            while (!PlayerNearby() && Vector2.Distance(transform.position, target) > 0.1f)
            {
                elapsed += Time.deltaTime;
                if (elapsed > 2f) break;

                var dir = ((Vector2)target - (Vector2)transform.position).normalized;
                Flip(dir.x);
                if (_rb != null)
                    _rb.linearVelocity = dir * moveSpeed;
                else
                    transform.position = Vector2.MoveTowards(transform.position, target, moveSpeed * Time.deltaTime);
                yield return null;
            }

            StopMoving();
            _animation.PlayLoop(idleFrames, fps);
            yield return new WaitForSeconds(Random.Range(waitMinTime, waitMaxTime));
        }
    }

    private void StopMoving()
    {
        if (_rb != null) _rb.linearVelocity = Vector2.zero;
    }

    private void Flip(float dirX)
    {
        if (dirX > 0 && !_facingRight || dirX < 0 && _facingRight)
        {
            _facingRight = !_facingRight;
            var s = transform.localScale;
            s.x *= -1;
            transform.localScale = s;
        }
    }

    private bool PlayerNearby() =>
        _wallet != null && Vector2.Distance(transform.position, _wallet.transform.position) < stopPlayerRadius;
}
