using UnityEngine;

/// <summary>
/// 在球周围画一条方向指示线（LineRenderer）
/// 挂在一个空 GameObject 上，需要同时挂 LineRenderer 组件
/// </summary>
[RequireComponent(typeof(LineRenderer))]
public class DirectionArrow : MonoBehaviour
{
    [Header("引用")]
    public Transform ball;

    [Header("样式")]
    public float arrowLength = 3.5f;
    public Color colorRotating = Color.yellow;
    public Color colorLocked   = Color.green;

    private LineRenderer lr;

    void Awake()
    {
        lr = GetComponent<LineRenderer>();
        lr.positionCount  = 2;
        lr.startWidth     = 0.12f;
        lr.endWidth       = 0.04f;
        lr.useWorldSpace  = true;
    }

    void Update()
    {
        if (ball == null || GameManager.Instance == null) return;

        var gm      = GameManager.Instance;
        var phase   = gm.Phase;

        // 只在瞄准阶段显示
        bool show = phase == GamePhase.Direction ||
                    phase == GamePhase.Power     ||
                    phase == GamePhase.Accuracy;
        lr.enabled = show;

        if (!show) return;

        // 方向角 → 世界空间向量
        float rad = gm.DirectionAngle * Mathf.Deg2Rad;
        Vector3 dir = new Vector3(Mathf.Cos(rad), 0f, Mathf.Sin(rad));

        Vector3 origin = ball.position + Vector3.up * 0.15f;
        Vector3 tip    = origin + dir * arrowLength;

        lr.SetPosition(0, origin);
        lr.SetPosition(1, tip);

        // 颜色：旋转中=黄，锁定后=绿
        Color c = (phase == GamePhase.Direction) ? colorRotating : colorLocked;
        lr.startColor = c;
        lr.endColor   = c;
    }
}
