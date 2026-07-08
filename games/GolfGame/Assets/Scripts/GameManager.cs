using UnityEngine;

public enum GamePhase { Idle, Direction, Power, Accuracy, Flying, Done }

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("球洞设置")]
    public Transform holeTransform;
    public int par = 3;
    public int holeNumber = 1;

    [Header("难度设置")]
    public float directionSpeed = 120f;   // 方向箭头旋转速度（度/秒）
    public float powerSpeed    = 0.8f;   // 力度条摆动速度
    public float accuracySpeed = 0.7f;   // 准确度条速度
    [Range(0.05f, 0.5f)]
    public float accuracyWindow = 0.2f;  // 绿色目标区域大小
    public float maxShotForce  = 18f;    // 最大击球力度

    // ── 对外只读属性 ──────────────────────────────────────────────
    public GamePhase Phase         { get; private set; } = GamePhase.Idle;
    public float     DirectionAngle{ get; private set; } = 0f;
    public float     PowerValue    { get; private set; } = 0f;
    public float     AccuracyValue { get; private set; } = 0f;
    public int       Strokes       { get; private set; } = 0;

    private float powerDir    = 1f;
    private float accuracyDir = 1f;

    void Awake() => Instance = this;

    void Update()
    {
        switch (Phase)
        {
            case GamePhase.Direction:
                DirectionAngle = (DirectionAngle + directionSpeed * Time.deltaTime) % 360f;
                break;

            case GamePhase.Power:
                PowerValue += powerSpeed * powerDir * Time.deltaTime;
                if (PowerValue >= 1f) { PowerValue = 1f; powerDir = -1f; }
                if (PowerValue <= 0f) { PowerValue = 0f; powerDir  =  1f; }
                break;

            case GamePhase.Accuracy:
                AccuracyValue += accuracySpeed * accuracyDir * Time.deltaTime;
                if (AccuracyValue >= 1f) { AccuracyValue = 1f; accuracyDir = -1f; }
                if (AccuracyValue <= 0f) { AccuracyValue = 0f; accuracyDir  =  1f; }
                break;
        }

        if (Input.GetKeyDown(KeyCode.Space) && Phase != GamePhase.Flying && Phase != GamePhase.Done)
            AdvancePhase();
    }

    void AdvancePhase()
    {
        switch (Phase)
        {
            case GamePhase.Idle:
                Phase = GamePhase.Direction;
                // 初始朝向球洞方向
                if (holeTransform != null && BallController.Instance != null)
                {
                    Vector3 toHole = holeTransform.position - BallController.Instance.transform.position;
                    DirectionAngle = Mathf.Atan2(toHole.z, toHole.x) * Mathf.Rad2Deg;
                }
                Strokes++;
                break;

            case GamePhase.Direction:
                Phase = GamePhase.Power;
                PowerValue = 0f; powerDir = 1f;
                break;

            case GamePhase.Power:
                Phase = GamePhase.Accuracy;
                AccuracyValue = 0f; accuracyDir = 1f;
                break;

            case GamePhase.Accuracy:
                Shoot();
                return; // Shoot() 内部已设置 Phase
        }

        UIManager.Instance?.OnPhaseChanged();
    }

    void Shoot()
    {
        // 计算准确度得分（0~1）
        float halfWin    = accuracyWindow / 2f;
        float dist       = Mathf.Abs(AccuracyValue - 0.5f);
        float accScore   = dist <= halfWin ? 1f - dist / halfWin : 0f;

        // 误差角度
        float deviation  = Random.Range(-1f, 1f) * (1f - accScore) * 35f;
        float finalAngle = DirectionAngle + deviation;

        Phase = GamePhase.Flying;
        BallController.Instance.Launch(finalAngle, PowerValue, maxShotForce);
        UIManager.Instance?.OnPhaseChanged();
    }

    // ── 回调（由 BallController 调用）────────────────────────────
    public void OnBallStopped()
    {
        Phase = GamePhase.Idle;
        UIManager.Instance?.OnPhaseChanged();
        UIManager.Instance?.ShowMessage("按空格键继续击球");
    }

    public void OnBallInHole()
    {
        Phase = GamePhase.Done;
        UIManager.Instance?.ShowHoleResult(Strokes, par);
    }

    // EEG 接口：将来脑电波信号调用此方法替代空格键
    public void TriggerLock() => AdvancePhase();
}
