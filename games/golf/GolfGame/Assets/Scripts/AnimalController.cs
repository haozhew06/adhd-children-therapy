using System.Collections;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 动物行为控制器
/// - 随机游走（Roam）
/// - 玩家凝视（Space键 / EEG TriggerFocus）充满进度条后收服
/// - 已收服：变半透明，不再响应凝视
///
/// 头顶进度条：
///   在 Inspector 拖入 FocusRingPrefab（Canvas World Space，含 Image fillAmount）
///   或者不设置，仅靠 Console 日志
/// </summary>
public class AnimalController : MonoBehaviour
{
    [Header("动物配置")]
    public string animalId  = "animal_001";   // 唯一 ID
    public float focusTime  = 3f;             // 需要凝视几秒
    public float moveSpeed  = 1.2f;
    public float roamRadius = 6f;

    [Header("头顶 UI（可选）")]
    public GameObject focusRingPrefab;        // World Space Canvas，含 Image（fillAmount）

    // ── 内部状态 ─────────────────────────────────────────────────
    private float    focusProgress = 0f;
    private bool     isCollected   = false;
    private bool     isFocusing    = false;
    private Vector3  roamTarget;
    private float    roamTimer = 0f;

    private Renderer[] rends;
    private Image      ringImage;             // 进度条 Image

    // ── 生命周期 ─────────────────────────────────────────────────

    void Start()
    {
        rends = GetComponentsInChildren<Renderer>();
        roamTarget = transform.position;

        // 检查是否已收服
        if (SaveSystem.Instance != null && SaveSystem.Instance.IsCollected(animalId))
        {
            isCollected = true;
            ApplyCollectedLook();
        }

        // 生成头顶进度条
        if (focusRingPrefab != null)
        {
            var ring = Instantiate(focusRingPrefab, transform);
            ring.transform.localPosition = Vector3.up * 1.8f;
            ring.transform.localScale    = Vector3.one * 0.012f; // World Space 缩放
            ringImage = ring.GetComponentInChildren<Image>();
            if (ringImage != null) ringImage.fillAmount = 0f;
        }
    }

    void Update()
    {
        Roam();

        if (isCollected)
        {
            if (ringImage != null) ringImage.gameObject.SetActive(false);
            return;
        }

        // 让进度条始终朝向摄像机
        if (ringImage != null && Camera.main != null)
            ringImage.transform.parent.LookAt(
                ringImage.transform.parent.position + Camera.main.transform.rotation * Vector3.forward,
                Camera.main.transform.rotation * Vector3.up);

        HandleFocus();

        if (ringImage != null) ringImage.fillAmount = focusProgress / focusTime;
    }

    // ── 游走 ─────────────────────────────────────────────────────

    void Roam()
    {
        roamTimer -= Time.deltaTime;
        if (roamTimer <= 0f)
        {
            Vector2 r = Random.insideUnitCircle * roamRadius;
            roamTarget = transform.position + new Vector3(r.x, 0f, r.y);
            roamTimer  = Random.Range(2f, 5f);
        }

        Vector3 dir = roamTarget - transform.position;
        dir.y = 0f;
        if (dir.magnitude > 0.2f)
        {
            transform.position += dir.normalized * moveSpeed * Time.deltaTime;
            transform.rotation = Quaternion.Slerp(
                transform.rotation, Quaternion.LookRotation(dir), 5f * Time.deltaTime);
        }
    }

    // ── 凝视逻辑 ─────────────────────────────────────────────────

    void HandleFocus()
    {
        // 键盘触发（Space）或 EEG 信号（isFocusing 由外部设置）
        bool keyHeld = Input.GetKey(KeyCode.Space);
        bool active  = keyHeld || isFocusing;

        if (active && IsInPlayerView())
        {
            focusProgress += Time.deltaTime;
            if (focusProgress >= focusTime) Collect();
        }
        else
        {
            // 松开则缓慢退回
            focusProgress = Mathf.Max(0f, focusProgress - Time.deltaTime * 0.8f);
        }
    }

    bool IsInPlayerView()
    {
        if (Camera.main == null) return true;
        Vector3 toAnimal = (transform.position - Camera.main.transform.position).normalized;
        float dot = Vector3.Dot(Camera.main.transform.forward, toAnimal);
        return dot > 0.6f; // 约53度视锥
    }

    // ── 收服 ─────────────────────────────────────────────────────

    void Collect()
    {
        if (isCollected) return;
        isCollected = true;

        SaveSystem.Instance?.CollectAnimal(animalId);
        ForestUIManager.Instance?.ShowCollectMessage(animalId);

        StartCoroutine(CollectAnim());
    }

    IEnumerator CollectAnim()
    {
        // 弹跳缩放动画
        Vector3 ori = transform.localScale;
        float t = 0f;
        while (t < 0.6f)
        {
            t += Time.deltaTime;
            float s = 1f + Mathf.Sin(t * Mathf.PI * 6f) * 0.25f * (1f - t / 0.6f);
            transform.localScale = ori * s;
            yield return null;
        }
        transform.localScale = ori;
        ApplyCollectedLook();
    }

    void ApplyCollectedLook()
    {
        // 半透明
        foreach (var r in rends)
        {
            // URP Lit shader：切换到 Transparent 模式
            var mat = r.material;
            mat.SetFloat("_Surface", 1);                   // 0=Opaque 1=Transparent
            mat.SetFloat("_Alpha",   0.35f);
            Color c = mat.color; c.a = 0.35f; mat.color = c;
        }
    }

    // ── EEG 接口 ─────────────────────────────────────────────────

    /// <summary>脑电波专注峰值时调用（替代 Space 键）</summary>
    public void TriggerFocus(bool active) => isFocusing = active;
}
