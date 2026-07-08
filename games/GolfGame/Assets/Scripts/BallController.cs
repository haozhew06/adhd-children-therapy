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

    /// <summary>击球：angleYDeg = XZ平面方向角，power = 0~1，maxForce = 最大力</summary>
    public void Launch(float angleYDeg, float power, float maxForce)
    {
        float rad = angleYDeg * Mathf.Deg2Rad;

        // 水平方向 + 少量向上弧度
        Vector3 dir = new Vector3(Mathf.Cos(rad), 0.25f, Mathf.Sin(rad)).normalized;

        rb.linearVelocity        = Vector3.zero;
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
