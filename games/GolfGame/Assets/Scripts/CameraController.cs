using UnityEngine;

public class CameraController : MonoBehaviour
{
    [Header("跟随目标")]
    public Transform ball;

    [Header("偏移量（相对于球）")]
    public Vector3 idleOffset    = new Vector3(0f, 6f, -9f);   // 待机/瞄准视角
    public Vector3 flyingOffset  = new Vector3(0f, 4f, -6f);   // 飞行时更近

    [Header("跟随速度")]
    public float positionSpeed   = 5f;
    public float rotationSpeed   = 4f;

    void LateUpdate()
    {
        if (ball == null) return;

        // 根据当前阶段选偏移
        bool flying = GameManager.Instance != null &&
                      GameManager.Instance.Phase == GamePhase.Flying;
        Vector3 offset = flying ? flyingOffset : idleOffset;

        // 目标位置
        Vector3 targetPos = ball.position + offset;

        // 平滑移动
        transform.position = Vector3.Lerp(transform.position, targetPos,
                                          positionSpeed * Time.deltaTime);

        // 始终看向球
        Vector3 lookDir = ball.position - transform.position;
        if (lookDir != Vector3.zero)
        {
            Quaternion targetRot = Quaternion.LookRotation(lookDir);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRot,
                                                  rotationSpeed * Time.deltaTime);
        }
    }
}
