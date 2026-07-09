using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance { get; private set; }

    [Header("HUD（可选）")]
    public TMP_Text textHole;
    public TMP_Text textStrokes;
    public TMP_Text textPar;
    public TMP_Text textScore;
    public TMP_Text textMessage;

    [Header("阶段指示器（可选）")]
    public TMP_Text  textPhaseLabel;
    public GameObject powerPanel;
    public Slider     sliderPower;
    public GameObject arcPanel;
    public Slider     sliderArc;

    [Header("得分结算面板（可选）")]
    public GameObject resultPanel;
    public TMP_Text   textResultTitle;
    public TMP_Text   textResultDetail;
    public Button     btnNextHole;
    public Button     btnBackToHouse;   // 返回小屋按钮

    void Awake() => Instance = this;

    void Start()
    {
        if (resultPanel != null) resultPanel.SetActive(false);
        if (powerPanel  != null) powerPanel.SetActive(false);
        if (arcPanel    != null) arcPanel.SetActive(false);

        // 绑定按钮
        if (btnNextHole    != null)
            btnNextHole.onClick.AddListener(() => GameManager.Instance?.NextHole());
        if (btnBackToHouse != null)
            btnBackToHouse.onClick.AddListener(SceneLoader.LoadHouse);
    }

    void Update()
    {
        var gm = GameManager.Instance;
        if (gm == null) return;
        if (sliderPower != null) sliderPower.value = gm.PowerValue;
        if (sliderArc   != null) sliderArc.value   = gm.ArcValue;
    }

    public void UpdateHUD()
    {
        var gm = GameManager.Instance;
        if (gm == null) return;
        if (textHole)    textHole.text    = gm.holeNumber.ToString();
        if (textStrokes) textStrokes.text = gm.Strokes.ToString();
        if (textPar)     textPar.text     = gm.par.ToString();
        int rel = gm.Strokes - gm.par;
        if (textScore)   textScore.text   = gm.Strokes == 0 ? "E" : (rel > 0 ? "+" + rel : rel.ToString());
    }

    public void OnPhaseChanged()
    {
        var gm = GameManager.Instance;
        if (gm == null) return;
        UpdateHUD();

        bool showArc   = gm.Phase == GamePhase.Arc;
        bool showPower = gm.Phase == GamePhase.Power;
        if (arcPanel   != null) arcPanel.SetActive(showArc);
        if (powerPanel != null) powerPanel.SetActive(showPower);

        switch (gm.Phase)
        {
            case GamePhase.Idle:      ShowMessage("Press SPACE to start aiming"); break;
            case GamePhase.Direction: ShowMessage("1. Direction  -  SPACE to lock"); break;
            case GamePhase.Arc:       ShowMessage("2. Arc  -  low=roll  high=loft"); break;
            case GamePhase.Power:     ShowMessage("3. Power  -  SPACE to lock"); break;
            case GamePhase.Flying:    ShowMessage("Ball is flying!"); break;
        }

        if (textPhaseLabel != null)
            textPhaseLabel.text = gm.Phase == GamePhase.Direction ? "1. Direction" :
                                  gm.Phase == GamePhase.Arc       ? "2. Arc"       :
                                  gm.Phase == GamePhase.Power     ? "3. Power"     : "";
    }

    public void ShowMessage(string msg)
    {
        if (textMessage != null) textMessage.text = msg;
        Debug.Log("[游戏提示] " + msg);  // 无UI时在Console可见
    }

    public void ShowHoleResult(int strokes, int par)
    {
        int diff = strokes - par;
        string title = strokes == 1 ? "HOLE IN ONE!" :
                       diff == -2   ? "EAGLE!"       :
                       diff == -1   ? "BIRDIE!"      :
                       diff ==  0   ? "PAR"          :
                       diff ==  1   ? "BOGEY"        : "KEEP GOING!";

        int reward = strokes == 1 ? 50 : diff <= -2 ? 40 : diff == -1 ? 30 : diff == 0 ? 20 : 10;
        int total  = SaveSystem.Instance?.Data.coins ?? 0;
        Debug.Log($"[Hole] {title}  {strokes} strokes (par {par})  +{reward} coins");
        if (textResultTitle  != null) textResultTitle.text  = title;
        if (textResultDetail != null) textResultDetail.text =
            $"{strokes} strokes  (par {par})\n+{reward} coins  |  Total: {total}";
        if (resultPanel      != null) resultPanel.SetActive(true);
    }
}
