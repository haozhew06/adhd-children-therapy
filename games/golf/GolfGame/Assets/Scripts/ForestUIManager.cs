using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 森林场景 UI 管理器
/// 在 ForestScene 的 Canvas 下设置好各字段后即可使用
/// </summary>
public class ForestUIManager : MonoBehaviour
{
    public static ForestUIManager Instance { get; private set; }

    [Header("HUD")]
    public TMP_Text txtAnimalCount;   // "Animals: 3"
    public TMP_Text txtCoins;         // "Coins: 120"

    [Header("收服提示（屏幕中央）")]
    public TMP_Text txtCollectMsg;    // 收服时短暂显示

    [Header("按钮")]
    public Button btnBackToHouse;     // 返回小屋

    void Awake() => Instance = this;

    void Start()
    {
        if (btnBackToHouse)
            btnBackToHouse.onClick.AddListener(SceneLoader.LoadHouse);

        if (txtCollectMsg)
            txtCollectMsg.gameObject.SetActive(false);

        RefreshHUD();
    }

    // ── 收服提示 ─────────────────────────────────────────────────

    public void ShowCollectMessage(string animalId)
    {
        RefreshHUD();
        if (txtCollectMsg == null) return;

        StopAllCoroutines();
        txtCollectMsg.text = "Animal collected!";
        txtCollectMsg.gameObject.SetActive(true);
        StartCoroutine(HideAfter(2f));
    }

    IEnumerator HideAfter(float seconds)
    {
        yield return new WaitForSeconds(seconds);
        if (txtCollectMsg) txtCollectMsg.gameObject.SetActive(false);
    }

    // ── HUD 刷新 ─────────────────────────────────────────────────

    public void RefreshHUD()
    {
        var data = SaveSystem.Instance?.Data;
        if (data == null) return;
        if (txtAnimalCount) txtAnimalCount.text = $"Animals: {data.collectedAnimals.Count}";
        if (txtCoins)       txtCoins.text       = $"Coins: {data.coins}";
    }
}
