using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class BallController : MonoBehaviour
{
    public static BallController Instance { get; private set; }

    [Header("引用")]
    public Transform holeTransform;

    [Header("物理设置")]
    public float stopThreshold  = 0.08f;  // 速度低于此值认为停止
    public float holeRadius     = 0.7f;   // 进洞判定半径

    private Rigidbody  rb;
    private bool       isFlying   = false;
    private Vector3    spawnPos;

    void Awake()
    {
        Instance = this;
        rb       = GetComponent<Rigidbody>();
        spawnPos = transform.position;
    }

    /// <summary>
    /// 击球：
    ///   angleYDeg = XZ平面方向角（度）
    ///   power     = 0~1 力度比例
    ///   arc       = 0~1 弧度（0=平射滚地, 1=高弧抛物）
    ///   maxForce  = 最大击球力
    /// </summary>
    public void Launch(float angleYDeg, float power, float arc, float maxForce)
    {
        float rad = angleYDeg * Mathf.Deg2Rad;

        // arc 0 → Y=0.05（低弹道）  arc 1 → Y=0.65（高弧）
        float yComponent = Mathf.Lerp(0.05f, 0.65f, arc);
        Vector3 dir = new Vector3(Mathf.Cos(rad), yComponent, Mathf.Sin(rad)).normalized;

        rb.linearVelocity  = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
        rb.AddForce(dir * power * maxForce, ForceMode.Impulse);

        isFlying = true;
    }

    void Update()
    {
        if (!isFlying) return;

        // 检测停止
        if (rb.linearVelocity.magnitude < stopThreshold && rb.IsSleeping() == false)
        {
            // 给一点时间确认真的停了
            if (rb.linearVelocity.magnitude < stopThreshold * 0.5f)
            {
                isFlying = false;
                rb.linearVelocity        = Vector3.zero;
                rb.angularVelocity = Vector3.zero;
                CheckHole();
            }
        }
    }

    void CheckHole()
    {
        if (holeTransform == null) return;

        float dist = Vector3.Distance(
            new Vector3(transform.position.x, 0, transform.position.z),
            new Vector3(holeTransform.position.x, 0, holeTransform.position.z));

        if (dist < holeRadius)
        {
            transform.position = holeTransform.position;
            rb.isKinematic = true;
            GameManager.Instance.OnBallInHole();
        }
        else
        {
            GameManager.Instance.OnBallStopped();
        }
    }

    // 触发器（在 Hole 对象上加 Collider trigger + 标签 "Hole"）
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Hole") && isFlying)
        {
            isFlying = false;
            rb.linearVelocity  = Vector3.zero;
            rb.isKinematic = true;
            transform.position = holeTransform.position;
            GameManager.Instance.OnBallInHole();
        }
    }

    public void ResetBall()
    {
        rb.isKinematic   = false;
        rb.linearVelocity       = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
        transform.position = spawnPos;
        isFlying = false;
    }
}
