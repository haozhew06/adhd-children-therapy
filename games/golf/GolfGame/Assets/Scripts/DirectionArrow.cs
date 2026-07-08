using UnityEngine;

/// <summary>
/// 方向指示箭头（LineRenderer）
/// - Direction 阶段：水平旋转，固定长度，黄色
/// - Power 阶段：长度随 PowerValue 0→1 变化，绿色
/// - Arc 阶段：仰角随 ArcValue 0→1 摆动（模拟真实弹道），绿色
/// </summary>
[RequireComponent(typeof(LineRenderer))]
public class DirectionArrow : MonoBehaviour
{
    [Header("引用")]
    public Transform ball;

    [Header("样式")]
    public float arrowMaxLength = 4f;     // 最大箭头长度（满力度时）
    public float arrowMinLength = 0.5f;   // 最小箭头长度（零力度时）
    public Color colorRotating  = Color.yellow;
    public Color colorLocked    = Color.green;

    private LineRenderer lr;

    void Awake()
    {
        lr = GetComponent<LineRenderer>();
        lr.positionCount = 2;
        lr.startWidth    = 0.12f;
        lr.endWidth      = 0.04f;
        lr.useWorldSpace = true;
    }

    void Update()
    {
        if (ball == null || GameManager.Instance == null) return;

        var gm    = GameManager.Instance;
        var phase = gm.Phase;

        bool show = phase == GamePhase.Direction ||
                    phase == GamePhase.Power     ||
                    phase == GamePhase.Arc;
        lr.enabled = show;
        if (!show) return;

        float rad = gm.DirectionAngle * Mathf.Deg2Rad;

        // ── 箭头长度 ────────────────────────────────────────────
        // Direction / Arc 阶段：固定最大长度（弧度不影响距离）
        // Power 阶段：长度随 PowerValue 0→1 增长
        float length = (phase == GamePhase.Power)
            ? Mathf.Lerp(arrowMinLength, arrowMaxLength, gm.PowerValue)
            : arrowMaxLength;

        // ── 箭头方向 ────────────────────────────────────────────
        // Direction 阶段：水平
        // Arc 阶段：仰角随 ArcValue 实时摆动
        // Power 阶段：仰角锁定为已选的 ArcValue
        Vector3 dir;
        if (phase == GamePhase.Direction)
        {
            dir = new Vector3(Mathf.Cos(rad), 0f, Mathf.Sin(rad)).normalized;
        }
        else
        {
            float yComp = Mathf.Lerp(0.05f, 0.65f, gm.ArcValue);
            dir = new Vector3(Mathf.Cos(rad), yComp, Mathf.Sin(rad)).normalized;
        }

        Vector3 origin = ball.position + Vector3.up * 0.15f;
        Vector3 tip    = origin + dir * length;

        lr.SetPosition(0, origin);
        lr.SetPosition(1, tip);

        // ── 颜色 ────────────────────────────────────────────────
        Color c = (phase == GamePhase.Direction) ? colorRotating : colorLocked;
        lr.startColor = c;
        lr.endColor   = c;
    }
}
