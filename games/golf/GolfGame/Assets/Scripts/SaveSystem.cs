using UnityEngine;
using System.IO;

/// <summary>
/// 全局存档单例（DontDestroyOnLoad）
/// 用法：SaveSystem.Instance.AddCoins(10);
///       SaveSystem.Instance.CollectAnimal("deer_001");
/// </summary>
public class SaveSystem : MonoBehaviour
{
    public static SaveSystem Instance { get; private set; }

    public PlayerData Data { get; private set; }

    private string SavePath => Path.Combine(Application.persistentDataPath, "playerdata.json");

    // ── 生命周期 ─────────────────────────────────────────────────

    void Awake()
    {
        if (Instance != null) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);
        Load();
    }

    // ── 积分 ─────────────────────────────────────────────────────

    public void AddCoins(int amount)
    {
        Data.coins += amount;
        Save();
        Debug.Log($"[SaveSystem] +{amount} coins → total {Data.coins}");
    }

    // ── 动物收服 ─────────────────────────────────────────────────

    /// <summary>收服动物。返回 true=首次收服，false=已有</summary>
    public bool CollectAnimal(string animalId)
    {
        if (Data.collectedAnimals.Contains(animalId)) return false;
        Data.collectedAnimals.Add(animalId);
        Save();
        Debug.Log($"[SaveSystem] Animal collected: {animalId}  total={Data.collectedAnimals.Count}");
        return true;
    }

    public bool IsCollected(string animalId) => Data.collectedAnimals.Contains(animalId);

    // ── 解锁系统 ─────────────────────────────────────────────────

    /// <summary>花积分解锁物品。返回 true=成功，false=已有或积分不足</summary>
    public bool UnlockItem(string itemId, int cost)
    {
        if (Data.unlockedItems.Contains(itemId)) return false;
        if (Data.coins < cost)
        {
            Debug.Log($"[SaveSystem] Not enough coins for {itemId} (need {cost}, have {Data.coins})");
            return false;
        }
        Data.coins -= cost;
        Data.unlockedItems.Add(itemId);
        Save();
        Debug.Log($"[SaveSystem] Unlocked: {itemId}  coins left={Data.coins}");
        return true;
    }

    public bool IsUnlocked(string itemId) => Data.unlockedItems.Contains(itemId);

    // ── 洞数统计 ─────────────────────────────────────────────────

    public void RecordHoleComplete()
    {
        Data.totalHolesCompleted++;
        Save();
    }

    // ── 存读档 ───────────────────────────────────────────────────

    public void Save()
    {
        string json = JsonUtility.ToJson(Data, prettyPrint: true);
        File.WriteAllText(SavePath, json);
    }

    public void Load()
    {
        if (File.Exists(SavePath))
        {
            string json = File.ReadAllText(SavePath);
            Data = JsonUtility.FromJson<PlayerData>(json);
            Debug.Log($"[SaveSystem] Loaded  coins={Data.coins}  animals={Data.collectedAnimals.Count}");
        }
        else
        {
            Data = new PlayerData();
            Debug.Log("[SaveSystem] New game started.");
        }
    }

    /// <summary>调试用：清空存档</summary>
    public void DeleteSave()
    {
        Data = new PlayerData();
        if (File.Exists(SavePath)) File.Delete(SavePath);
        Debug.Log("[SaveSystem] Save deleted.");
    }
}
