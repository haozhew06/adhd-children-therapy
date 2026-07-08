using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance { get; private set; }

    [Header("HUD")]
    public TMP_Text textHole;
    public TMP_Text textStrokes;
    public TMP_Text textPar;
    public TMP_Text textScore;
    public TMP_Text textMessage;

    [Header("阶段指示器面板")]
    public GameObject phasePanel;
    public TMP_Text   textPhaseLabel;   // "① 方向 / ② 力度 / ③ 准确度"

    [Header("力度条")]
    public Slider     sliderPower;
    public GameObject powerPanel;

    [Header("准确度条")]
    public Slider     sliderAccuracy;
    public RectTransform accuracyWindow; // 绿色目标区域
    public GameObject accuracyPanel;

    [Header("得分结算面板")]
    public GameObject resultPanel;
    public TMP_Text   textResultTitle;
    public TMP_Text   textResultDetail;
    public Button     btnNextHole;

    private int totalScore = 0;

    void Awake() => Instance = this;

    void Start()
    {
        resultPanel?.SetActive(false);
        UpdateHUD();
        OnPhaseChanged();
    }

    void Update()
    {
        var gm = GameManager.Instance;
        if (gm == null) return;

        // 实时更新力度条
        if (sliderPower != null)
            sliderPower.value = gm.PowerValue;

        // 实时更新准确度条
        if (sliderAccuracy != null)
            sliderAccuracy.value = gm.AccuracyValue;

        // 准确度窗口宽度（根据难度设置）
        if (accuracyWindow != null)
        {
            float parentW = ((RectTransform)accuracyWindow.parent).rect.width;
            accuracyWindow.sizeDelta = new Vector2(parentW * gm.accuracyWindow, accuracyWindow.sizeDelta.y);
            // 居中
            accuracyWindow.anchoredPosition = new Vector2(0, accuracyWindow.anchoredPosition.y);
        }
    }

    public void UpdateHUD()
    {
        var gm = GameManager.Instance;
        if (gm == null) return;

        if (textHole)    textHole.text    = gm.holeNumber.ToString();
        if (textStrokes) textStrokes.text = gm.Strokes.ToString();
        if (textPar)     textPar.text     = gm.par.ToString();

        int rel = gm.Strokes - gm.par;
        if (textScore)
            textScore.text = gm.Strokes == 0 ? "E" : (rel > 0 ? "+" + rel : rel.ToString());
    }

    public void OnPhaseChanged()
    {
        var gm = GameManager.Instance;
        UpdateHUD();

        // 显示/隐藏各面板
        bool showPower    = gm.Phase == GamePhase.Power    || gm.Phase == GamePhase.Accuracy;
        bool showAccuracy = gm.Phase == GamePhase.Accuracy;

        powerPanel?.SetActive(showPower);
        accuracyPanel?.SetActive(showAccuracy);

        switch (gm.Phase)
        {
            case GamePhase.Idle:
                ShowMessage("按空格键开始瞄准");
                if (textPhaseLabel) textPhaseLabel.text = "";
                break;
            case GamePhase.Direction:
                ShowMessage("① 方向：空格锁定角度");
                if (textPhaseLabel) textPhaseLabel.text = "① 方向";
                break;
            case GamePhase.Power:
                ShowMessage("② 力度：在合适位置按空格");
                if (textPhaseLabel) textPhaseLabel.text = "② 力度";
                break;
            case GamePhase.Accuracy:
                ShowMessage("③ 准确度：在绿色区域内按空格！");
                if (textPhaseLabel) textPhaseLabel.text = "③ 准确度";
                break;
            case GamePhase.Flying:
                ShowMessage("⛳ 球飞出去了！");
                if (textPhaseLabel) textPhaseLabel.text = "";
                break;
        }
    }

    public void ShowMessage(string msg)
    {
        if (textMessage) textMessage.text = msg;
    }

    public void ShowHoleResult(int strokes, int par)
    {
        int diff = strokes - par;
        totalScore += diff;

        string title;
        if      (strokes == 1) title = "🏆 一杆进洞！";
        else if (diff == -2)   title = "🦅 老鹰！";
        else if (diff == -1)   title = "🐦 小鸟！";
        else if (diff ==  0)   title = "✅ 平标准杆";
        else if (diff ==  1)   title = "😅 超出一杆";
        else                   title = "💪 继续加油！";

        string detail = $"{strokes} 杆  （标准杆 {par}）";

        if (textResultTitle)  textResultTitle.text  = title;
        if (textResultDetail) textResultDetail.text = detail;

        resultPanel?.SetActive(true);
    }
}
