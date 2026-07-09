# 多动症儿童治愈小游戏 - 项目笔记

> 每次对话开始时 Claude 读取此文件了解项目状态，结束时更新。

**GitHub**: https://github.com/haozhew06/adhd-children-therapy.git

---

## 目录结构

```
多动症儿童治愈小游戏/
├── PROJECT_NOTES.md
├── games/
│   ├── golf/
│   │   ├── index.html            ← 2D HTML5 版本（完成）
│   │   └── GolfGame/             ← Unity 3D 版本（主要开发中）
│   │       └── Assets/
│   │           ├── Editor/
│   │           │   └── UIBuilder.cs
│   │           ├── Scripts/
│   │           │   ├── GameManager.cs
│   │           │   ├── BallController.cs
│   │           │   ├── CameraController.cs
│   │           │   ├── DirectionArrow.cs
│   │           │   ├── UIManager.cs
│   │           │   ├── SaveSystem.cs         ← 全局存档单例
│   │           │   ├── PlayerData.cs         ← 存档数据结构
│   │           │   ├── SceneLoader.cs        ← 场景切换工具
│   │           │   ├── HouseManager.cs       ← 小屋场景管理
│   │           │   ├── ForestUIManager.cs    ← 森林场景UI
│   │           │   ├── ForestPlayerController.cs ← 森林玩家移动
│   │           │   ├── AnimalController.cs   ← 动物AI+收服
│   │           │   └── AnimalSpawner.cs      ← 随机生成动物
│   │           └── Scenes/
│   │               ├── GolfScene.unity       ← 高尔夫（完成）
│   │               ├── HouseScene.unity      ← 小屋枢纽（完成）
│   │               └── ForestScene.unity     ← 森林收服（完成）
```

---

## Unity 项目配置

- **Unity**: 6.5 (6000.5.2f1)，URP，Apple Silicon Mac
- **Input System**: Active Input Handling → Both
- **美术风格**: Low Poly（已导入 Low-Poly Simple Nature Pack）

---

## 平台架构

```
ForestScene ←→ HouseScene ←→ GolfScene
                   ↕
              SaveSystem（DontDestroyOnLoad）
```

### 存档系统（SaveSystem.cs）
- 存储路径：Application.persistentDataPath/playerdata.json
- 内容：coins（积分）、collectedAnimals（动物列表）、unlockedItems（解锁装饰）
- 每个场景都有 SaveSystem GameObject（Awake 自动去重）

---

## 高尔夫游戏机制

### 三阶段击球（空格键依次锁定）

```
Idle → Direction → Arc → Power → Flying → Done
```

| 阶段 | 空格效果 | 箭头表现 |
|------|---------|---------|
| Direction | 锁定水平方向角 | 黄色，水平旋转 |
| Arc | 锁定击球弧度（0=平射，1=高弧） | 绿色，仰角摆动 |
| Power | 锁定击球力度 | 绿色，长度随力度增长 |

### 积分奖励
| 成绩 | 积分 |
|------|------|
| Hole in One | 50 |
| Eagle | 40 |
| Birdie | 30 |
| Par | 20 |
| Bogey+ | 10 |

### EEG 接口
```csharp
GameManager.Instance.TriggerLock();     // 高尔夫：替代空格键
animalController.TriggerFocus(true);    // 森林：替代凝视
```

---

## 森林场景机制

- 玩家用 WASD 移动，鼠标左右转视角
- 动物出现在玩家周围，按住 Space 凝视 N 秒后收服
- 收服后存入 SaveSystem，跨场景持久化
- AnimalSpawner 每 8 秒检查，最多同时 3 只动物

---

## 小屋场景

- 显示当前积分（Coins）和收服动物数（Animals）
- Go to Forest 按钮 → ForestScene
- Play Golf 按钮 → GolfScene
- 商店系统（HouseManager.ShopItem[]）：花积分解锁装饰

---

## 待办

- [ ] Low Poly 动物素材（替换临时 Capsule）
- [ ] AnimalSpawner 接入真实动物 Prefab
- [ ] 小屋装修商店 UI 完善
- [ ] 高尔夫 Out of Bounds 检测
- [ ] 击球 / 进洞音效
- [ ] 多个球洞场景
- [ ] EEG 适配层实现

---

## 开发日志

### Session 1
- 2D HTML5 版本完成（4 种主题）
- 三阶段锁定：方向 → 力度 → 准确度

### Session 2
- Unity 3D 基础框架搭建
- 修复 Input System 冲突、UIManager null 引用

### Session 3
- 球减速修复（Linear Damping/Angular Damping）
- Canvas UI 完成：HUD / 提示 / 力度条 / 弧度条（竖向）/ 结算面板
- 第三阶段改为弧度（仰角），顺序：Direction → Arc → Power
- 箭头可视化、Next Hole 按钮、LineRenderer 材质修复
- 成功推送 GitHub

### Session 4
- 平台整体架构设计（Low Poly 风格）
- 实现 SaveSystem + PlayerData（跨场景存档）
- 实现 SceneLoader、ForestPlayerController
- 实现 AnimalController（凝视收服）、AnimalSpawner
- 实现 HouseManager、ForestUIManager
- 搭建 HouseScene（小屋枢纽）、ForestScene（Low Poly 森林）
- 导入 Low-Poly Simple Nature Pack
- **完整平台循环跑通**：高尔夫赚积分 → 小屋显示 → 森林收服动物 → 跨场景存档
