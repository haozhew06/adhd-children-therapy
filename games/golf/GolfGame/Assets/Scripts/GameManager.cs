using UnityEngine;

public enum GamePhase { Idle, Direction, Power, Arc, Flying, Done }

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("球洞设置")]
    public Transform holeTransform;
    public int par = 3;
    public int holeNumber = 1;

    [Header("难度设置")]
    public float directionSpeed = 120f;  // 方向箭头旋转速度（度/秒）
    public float powerSpeed     = 0.8f;  // 力度条摆动速度
    public float arcSpeed       = 0.6f;  // 弧度条摆动速度（0=平射, 1=高弧）
    public float maxShotForce   = 18f;   // 最大击球力度

    // ── 对外只读属性 ──────────────────────────────────────────────
    public GamePhase Phase         { get; private set; } = GamePhase.Idle;
    public float     DirectionAngle{ get; private set; } = 0f;
    public float     PowerValue    { get; private set; } = 0f;
    public float     ArcValue      { get; private set; } = 0f;  // 0=平射 1=高弧
    public int       Strokes       { get; private set; } = 0;

    private float powerDir = 1f;
    private float arcDir   = 1f;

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
                if (PowerValue <= 0f) { PowerValue = 0f; powerDir =  1f; }
                break;

            case GamePhase.Arc:
                ArcValue += arcSpeed * arcDir * Time.deltaTime;
                if (ArcValue >= 1f) { ArcValue = 1f; arcDir = -1f; }
                if (ArcValue <= 0f) { ArcValue = 0f; arcDir =  1f; }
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
                Phase = GamePhase.Arc;
                ArcValue = 0f; arcDir = 1f;
                break;

            case GamePhase.Arc:
                Phase = GamePhase.Power;
                PowerValue = 0f; powerDir = 1f;
                break;

            case GamePhase.Power:
                Shoot();
                return;
        }

        UIManager.Instance?.OnPhaseChanged();
    }

    void Shoot()
    {
        Phase = GamePhase.Flying;
        BallController.Instance.Launch(DirectionAngle, PowerValue, ArcValue, maxShotForce);
        UIManager.Instance?.OnPhaseChanged();
    }

    // ── 回调（由 BallController 调用）────────────────────────────
    public void OnBallStopped()
    {
        Phase = GamePhase.Idle;
        UIManager.Instance?.OnPhaseChanged();
        UIManager.Instance?.ShowMessage("Press SPACE to continue");
    }

    public void OnBallInHole()
    {
        Phase = GamePhase.Done;

        // 积分奖励：Hole-in-one=50, Eagle=40, Birdie=30, Par=20, Bogey+=10
        int diff   = Strokes - par;
        int reward = Strokes == 1 ? 50 :
                     diff <= -2  ? 40 :
                     diff == -1  ? 30 :
                     diff ==  0  ? 20 : 10;
        SaveSystem.Instance?.AddCoins(reward);
        SaveSystem.Instance?.RecordHoleComplete();

        UIManager.Instance?.ShowHoleResult(Strokes, par);
    }

    // 下一洞：重置状态
    public void NextHole()
    {
        holeNumber++;
        Strokes = 0;
        Phase = GamePhase.Idle;
        BallController.Instance?.ResetBall();
        UIManager.Instance?.resultPanel?.SetActive(false);
        UIManager.Instance?.UpdateHUD();
        UIManager.Instance?.OnPhaseChanged();
    }

    // EEG 接口：将来脑电波信号调用此方法替代空格键
    public void TriggerLock() => AdvancePhase();
}
