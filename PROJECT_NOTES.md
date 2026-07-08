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
│   │           │   └── UIManager.cs
│   │           └── Scenes/GolfScene.unity
```

---

## Unity 项目配置

- **Unity**: 6.5 (6000.5.2f1)，URP，Apple Silicon Mac
- **Input System**: Active Input Handling → Both

---

## 游戏机制

### 三阶段击球（空格键依次锁定）

```
Idle → Direction → Arc → Power → Flying → Done
```

| 阶段 | 空格效果 | 箭头表现 |
|------|---------|---------|
| Direction | 锁定水平方向角 | 黄色，水平旋转 |
| Arc | 锁定击球弧度（0=平射，1=高弧） | 绿色，仰角摆动 |
| Power | 锁定击球力度 | 绿色，长度随力度增长 |

### EEG 接口
```csharp
GameManager.Instance.TriggerLock(); // 脑电波峰值时调用，替代空格键
```

---

## 场景对象

| 对象 | 关键设置 |
|------|---------|
| Plane | 材质 GrassMat（绿色） |
| Ball | Rigidbody: Drag=1.5, AngularDrag=2；材质 BallMat（白色） |
| Hole | CapsuleCollider IsTrigger=true，Tag="Hole"；材质 HoleMat（黑色） |
| GameManager | 挂 GameManager + UIManager |
| DirectionArrow | 挂 LineRenderer（材质 Sprites-Default）+ DirectionArrow |
| Canvas | UIBuilder 自动生成，Screen Space Overlay |

---

## 脚本说明

### GameManager.cs
- `Phase`：Idle / Direction / Arc / Power / Flying / Done
- `NextHole()`：holeNumber++，重置球和分数
- `TriggerLock()`：EEG 接口

### BallController.cs
- `Launch(angleYDeg, power, arc, maxForce)` — arc 控制 Y 分量 Lerp(0.05, 0.65)
- 停止检测速度阈值 stopThreshold = 0.08

### DirectionArrow.cs
- Direction：黄色，水平，固定长度
- Arc：绿色，仰角随 ArcValue 实时摆动
- Power：绿色，仰角锁定，长度随 PowerValue 增长

### UIManager.cs
- 所有字段 null-safe，无 UI 时回退 Debug.Log
- `btnNextHole.onClick` 在 Start() 绑定 → `GameManager.NextHole()`

### UIBuilder.cs（Editor）
- **Tools → ⛳ Build Golf UI**：删旧 Canvas 重建，自动绑定所有字段
- 弧度条：竖向，右侧；力度条：横向，底部

---

## 待办

- [ ] 球飞出边界（Out of Bounds）处理
- [ ] 击球 / 进洞音效
- [ ] 多个球洞
- [ ] 弹道预测虚线
- [ ] EEG 适配层

---

## 开发日志

### Session 1
- 2D HTML5 版本完成（4 种主题）
- 三阶段锁定：方向 → 力度 → 准确度

### Session 2
- Unity 3D 基础框架搭建
- 修复 Input System 冲突、UIManager null 引用

### Session 3
- 球减速修复（Drag/AngularDrag）
- Canvas UI 完成：HUD / 提示 / 力度条 / 弧度条（竖向）/ 结算面板
- 第三阶段改为弧度（击球仰角），顺序：Direction → Arc → Power
- 箭头可视化：Arc 仰角摆动，Power 长度变化
- 场景材质、Next Hole 按钮、LineRenderer 材质修复
