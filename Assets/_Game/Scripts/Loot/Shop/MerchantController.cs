using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(SpriteSheetAnimator))]
public sealed class MerchantController : MonoBehaviour
{
    [Header("Main Item Pool (overrides config)")]
    [SerializeField] private List<GameObject> mainItemPool = new();

    [Header("Additional Item Pool (overrides config)")]
    [SerializeField] private List<GameObject> additionalItemPool = new();

    [Header("Shop")]
    [SerializeField] private GameObject coinPrefab;
    [SerializeField] private int coinsPerPurchase = 5;
    [SerializeField] private float columnSpacing = 2.0f;
    [SerializeField] private Vector2 gridOffset = new Vector2(0f, -1.5f);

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
    private Transform _player;
    private SpriteSheetAnimator _animation;
    private Rigidbody2D _rb;
    private bool _facingRight = true;
    private bool _isDead;
    private readonly List<GameObject> _spawnedItems = new();
    private Room _room;

    private void Start()
    {
        _origin = transform.position;
        _player = FloorManager.Player;
        _animation = GetComponent<SpriteSheetAnimator>();
        _rb = GetComponent<Rigidbody2D>();
        SpawnItems();
        StartCoroutine(WanderRoutine());

        _room = GetComponentInParent<Room>();
        if (_room != null) _room.OnLeft += HandleRoomLeft;
    }

    private void OnDestroy()
    {
        if (_room != null) _room.OnLeft -= HandleRoomLeft;
    }

    private void HandleRoomLeft()
    {
        if (_isDead) return;
        _isDead = true;
        StopAllCoroutines();
        StopMoving();

        foreach (var item in _spawnedItems)
            if (item != null) Destroy(item);
        _spawnedItems.Clear();

        StartCoroutine(SpawnSkeletonRoutine());
    }

    private IEnumerator SpawnSkeletonRoutine()
    {
        yield return new WaitForSeconds(skeletonSpawnDelay);

        if (skeletonPrefab != null)
            Instantiate(skeletonPrefab, transform.position, Quaternion.identity, FloorManager.RuntimeRoot);

        Destroy(gameObject);
    }

    private void SpawnItems()
    {
        int expensivePrice = Random.Range(25, 51);
        int cheapPrice = Random.Range(25, 51);
        int additionalPrice = Random.Range(10, 16);

        var available = LootPool.Shared.Available(mainItemPool);
        Shuffle(available);

        var spawnList = new List<(Object item, int price)>(3);
        if (available.Count > 0) spawnList.Add((available[0], expensivePrice));
        if (available.Count > 1) spawnList.Add((available[1], cheapPrice));

        // Дополнительный предмет — случайный из пула
        var additionalPrefab = PickAdditional();
        if (additionalPrefab != null) spawnList.Add((additionalPrefab, additionalPrice));

        // Размещение в ряд по центру
        int count = spawnList.Count;
        float totalWidth = (count - 1) * columnSpacing;
        for (int i = 0; i < count; i++)
        {
            var (item, price) = spawnList[i];
            var worldPos = transform.position + new Vector3(
                -totalWidth / 2f + i * columnSpacing + gridOffset.x,
                gridOffset.y,
                0f);

            var go = LootPool.Shared.Spawn(item, worldPos);
            _spawnedItems.Add(go);
            SetupShopItem(go, price, item);

            var tag = go.AddComponent<ShopPriceTag>();
            tag.Init(price);
        }
    }

    private GameObject PickAdditional()
    {
        IReadOnlyList<GameObject> pool = additionalItemPool.Count > 0
            ? additionalItemPool
            : LootPool.Shared.ShopExtras;
        if (pool == null || pool.Count == 0) return null;
        return pool[Random.Range(0, pool.Count)];
    }

    private void SetupShopItem(GameObject go, int price, Object item)
    {
        if (go.TryGetComponent<PickupAttract>(out var attract)) Destroy(attract);

        void Purchased()
        {
            GameManager.Instance?.PlayerInventory.Add(item);
            _spawnedItems.Remove(go);
            if (price > 0 && coinPrefab != null)
                StartCoroutine(ShowPayment(go.transform.position));
        }

        if (go.TryGetComponent<ProjectilePickup>(out var projectile))
        {
            projectile.SetPrice(price);
            projectile.OnPurchased += Purchased;
            return;
        }

        if (!go.TryGetComponent<InteractablePickup>(out var pickup))
            pickup = go.AddComponent<InteractablePickup>();
        pickup.SetPrice(price);
        pickup.OnPurchased += Purchased;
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

    private static void Shuffle<T>(List<T> list)
    {
        for (int i = list.Count - 1; i > 0; i--)
        {
            int j = Random.Range(0, i + 1);
            (list[i], list[j]) = (list[j], list[i]);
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

            var target = _origin + (Vector3)(Random.insideUnitCircle * wanderRadius);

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
        _player != null && Vector2.Distance(transform.position, _player.position) < stopPlayerRadius;
}
