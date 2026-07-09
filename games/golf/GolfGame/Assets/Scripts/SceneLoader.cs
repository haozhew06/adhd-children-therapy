using UnityEngine.SceneManagement;

/// <summary>
/// 场景切换静态工具类
/// Build Settings 里场景名称需与此对应：
///   HouseScene / ForestScene / GolfScene
/// </summary>
public static class SceneLoader
{
    public const string HOUSE  = "HouseScene";
    public const string FOREST = "ForestScene";
    public const string GOLF   = "GolfScene";

    public static void LoadHouse()  => SceneManager.LoadScene(HOUSE);
    public static void LoadForest() => SceneManager.LoadScene(FOREST);
    public static void LoadGolf()   => SceneManager.LoadScene(GOLF);

    public static void Reload() =>
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
}
