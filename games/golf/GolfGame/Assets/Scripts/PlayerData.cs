using System;
using System.Collections.Generic;

/// <summary>
/// 玩家存档数据（JSON 序列化）
/// </summary>
[Serializable]
public class PlayerData
{
    public int coins = 0;                          // 积分（高尔夫进球赚取）
    public List<string> collectedAnimals  = new(); // 已收服动物 ID 列表
    public List<string> unlockedItems     = new(); // 已解锁房屋装饰 ID 列表
    public int totalHolesCompleted        = 0;     // 累计完成洞数
}
