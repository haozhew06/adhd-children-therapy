using UnityEngine;

/// <summary>
/// 森林场景玩家控制器
/// WASD/方向键移动，鼠标左右转动视角
/// 挂在玩家 GameObject 上，子节点挂 Main Camera
/// </summary>
[RequireComponent(typeof(CharacterController))]
public class ForestPlayerController : MonoBehaviour
{
    [Header("移动")]
    public float moveSpeed   = 4f;
    public float rotateSpeed = 90f;   // 左右转（度/秒）

    [Header("摄像机俯仰（可选）")]
    public Transform cameraArm;       // 拖入摄像机所在的子节点
    public float pitchSpeed = 60f;
    public float minPitch   = -20f;
    public float maxPitch   =  40f;

    private CharacterController cc;
    private float pitch = 10f;

    void Awake() => cc = GetComponent<CharacterController>();

    void Update()
    {
        // 左右旋转（身体）
        float h = Input.GetAxis("Horizontal");
        transform.Rotate(0f, h * rotateSpeed * Time.deltaTime, 0f);

        // 前后移动
        float v = Input.GetAxis("Vertical");
        Vector3 move = transform.forward * (v * moveSpeed);
        move.y -= 9.8f;   // 简单重力
        cc.Move(move * Time.deltaTime);

        // 摄像机俯仰
        if (cameraArm != null)
        {
            float mouseY = -Input.GetAxis("Mouse Y");
            pitch = Mathf.Clamp(pitch + mouseY * pitchSpeed * Time.deltaTime, minPitch, maxPitch);
            cameraArm.localEulerAngles = new Vector3(pitch, 0f, 0f);
        }
    }
}
