using System.Collections;
using UnityEngine;

/// <summary>
/// 森林场景动物生成器
/// 每隔一段时间在玩家周围随机位置生成动物，超出范围自动销毁
/// </summary>
public class AnimalSpawner : MonoBehaviour
{
    [Header("动物预制体（拖入多种）")]
    public GameObject[] animalPrefabs;

    [Header("生成参数")]
    public int   maxAtOnce       = 3;     // 同时存在最多几只
    public float spawnInterval   = 8f;    // 几秒检查一次
    public float spawnRadiusMin  = 8f;    // 距玩家最近距离
    public float spawnRadiusMax  = 18f;   // 距玩家最远距离
    public float despawnDistance = 35f;   // 超过此距离自动消失

    [Header("引用")]
    public Transform playerTransform;     // 玩家 Transform（可留空，运行时自动找）

    private int activeCount = 0;
    private int idCounter   = 0;

    // ── 生命周期 ─────────────────────────────────────────────────

    void Start()
    {
        if (playerTransform == null)
        {
            var pc = FindAnyObjectByType<ForestPlayerController>();
            if (pc) playerTransform = pc.transform;
        }
        StartCoroutine(SpawnLoop());
    }

    IEnumerator SpawnLoop()
    {
        yield return new WaitForSeconds(2f);   // 进场缓冲
        while (true)
        {
            if (activeCount < maxAtOnce && animalPrefabs is { Length: > 0 })
                TrySpawn();
            yield return new WaitForSeconds(spawnInterval);
        }
    }

    // ── 生成 ─────────────────────────────────────────────────────

    void TrySpawn()
    {
        if (playerTransform == null) return;

        // 随机找一个可落地的点
        for (int attempt = 0; attempt < 12; attempt++)
        {
            Vector2 rnd  = Random.insideUnitCircle.normalized
                         * Random.Range(spawnRadiusMin, spawnRadiusMax);
            Vector3 pos  = playerTransform.position + new Vector3(rnd.x, 10f, rnd.y);

            if (Physics.Raycast(pos, Vector3.down, out RaycastHit hit, 20f,
                                LayerMask.GetMask("Default", "Ground")))
            {
                SpawnAt(hit.point);
                return;
            }
        }
    }

    void SpawnAt(Vector3 pos)
    {
        var prefab = animalPrefabs[Random.Range(0, animalPrefabs.Length)];
        var go     = Instantiate(prefab, pos, Quaternion.Euler(0f, Random.Range(0f, 360f), 0f));

        // 设置唯一 ID
        if (go.TryGetComponent<AnimalController>(out var ac))
            ac.animalId = $"animal_{idCounter++:D3}";

        activeCount++;

        // 注册自动消失
        var despawner          = go.AddComponent<AnimalDespawner>();
        despawner.maxDistance  = despawnDistance;
        despawner.player       = playerTransform;
        despawner.OnDespawn    = () => activeCount--;
    }
}

// ────────────────────────────────────────────────────────────────────────────
/// <summary>动物超出范围时自动销毁（自动挂载，无需手动添加）</summary>
public class AnimalDespawner : MonoBehaviour
{
    public Transform      player;
    public float          maxDistance = 35f;
    public System.Action  OnDespawn;

    private float checkTimer = 0f;

    void Update()
    {
        checkTimer -= Time.deltaTime;
        if (checkTimer > 0f) return;
        checkTimer = 3f;  // 每3秒检查一次

        if (player != null && Vector3.Distance(transform.position, player.position) > maxDistance)
        {
            OnDespawn?.Invoke();
            Destroy(gameObject);
        }
    }
}
