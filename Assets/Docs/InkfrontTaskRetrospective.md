# Inkfront 任务完成总结与复盘

更新时间：2026-05-26

## 目标背景

本轮工作的目标是把当前卡牌战争肉鸽原型，从“单脚本动态生成 UI + 简陋作战场景”的状态，推进到更适合继续制作的结构：

- UI 改为场景中可编辑的静态组件，后续可以直接替换上传的 UI 图片。
- 首页独立成新场景，并提供按钮跳转。
- 战斗 HUD 使用 Kenney UI 资产搭建面板，保留作战卡牌与扑克牌强化系统。
- 主游戏场景加入 Kenney 3D 素材，形成更有空间感的指挥室/战术桌场景。
- 修复因摄像机、场景高度、UI 布局导致的显示问题。

## 已完成内容

### 0. 2026-05-26 设计方案同步与战斗反馈更新

已根据新版《墨纹指令》设计，把原型从早期六张英文作战牌方向，调整为当前五类作战牌、五张扑克牌手牌、牌型连击和轨迹通感的框架。

相关文件：

- `Assets/Scripts/InkfrontPrototype.cs`
- `Assets/Scripts/InkfrontBattleHud.cs`
- `Assets/Docs/InkfrontDesign.md`

完成情况：

- 作战牌调整为五类：
  - Troop Deployment：部队部署，绘制行军路线。
  - Orbital Strike：轨道打击，绘制弹道路径。
  - Fortification：防御工事，绘制墙体/区域并减速敌人。
  - Field Device：战场设施，绘制路径或闭合区域，持续造成伤害。
  - Tactical Directive：战术指令，必须绘制闭合区域，内部后续指令获得 2 倍效果。
- 扑克牌系统调整为 52 张标准牌和 5 张手牌。
- 扑克牌面资源改为使用：
  - `Assets/2D/kenney_playing-cards-pack/PNG/Cards (medium)`
- 新增牌堆按钮：
  - 图标使用 `card_back.png`。
  - 旁边显示当前抽牌堆剩余数量。
  - 点击后展开完整 52 张牌浏览面板。
  - 面板按四行花色排列，每行 13 张牌。
  - 已进入弃牌堆的牌会变暗。
- 新增五张扑克牌同时触发的可视反馈：
  - 显示当前牌型名称。
  - 显示效果倒计时和进度条。
  - 显示触发本次牌型的五张牌。
  - 五张牌有轻微浮动、缩放和发光脉冲动画。
  - 触发按钮在效果持续期间也有轻微脉冲。
- 新增轨迹通感：
  - 闭环映射 Diamonds。
  - 锯齿映射 Clubs。
  - 长直线映射 Spades。
  - 弧线映射 Hearts。
  - 未附加扑克牌时，识别到的花色会给手牌中对应花色充能。
- 修复 Field Device 黄色持续伤害导致敌人模型逐渐变大的问题：
  - 受伤反馈从累计放大模型改为轻微旋转抖动。
- 调整黄色和紫色闭合区域表现：
  - 不再生成球体/实体模型。
  - 改为根据玩家绘制的闭合路径生成半透明颜色填充区域。
  - 黄色为半透明战场设施区域。
  - 紫色为半透明战术指令区域。
  - 内部判定改为点在多边形内，而不是小半径球形范围。
- 修复绿色、黄色、紫色持续效果结束后不消失的问题：
  - `TimedEffect` 同时记录主体对象和绘制线条。
  - 效果倒计时结束时同时销毁区域/模型和对应轨迹线。

### 1. 静态 UI 工作流

已将战斗 HUD 从运行时脚本动态生成，调整为场景中静态存在的 UI 组件。

相关文件：

- `Assets/Scripts/InkfrontBattleHud.cs`
- `Assets/Scripts/Editor/InkfrontSceneBuilder.cs`
- `Assets/Docs/StaticUiWorkflow.md`

完成情况：

- 新增 `InkfrontBattleHud`，专门负责刷新文本、滑条、卡牌图标、扑克牌信息和选中状态。
- `InkfrontPrototype` 不再承担完整 UI 生成职责，只查找并绑定场景中的 HUD。
- 新增编辑器菜单 `Inkfront/Create Battle HUD Skeleton In Current Scene`。
- 新增编辑器菜单 `Inkfront/Fix Battle HUD Layout In Current Scene`，用于修复早期 UI 全部挤在中心的问题。
- 新增编辑器菜单 `Inkfront/Create Fantasy Battle HUD In Current Scene`，使用 `kenney_fantasy-ui-borders` 作为九宫格面板。

### 2. 首页场景

已为游戏增加独立主页场景生成工具。

相关文件：

- `Assets/Scripts/MainMenuController.cs`
- `Assets/Scripts/Editor/InkfrontSceneBuilder.cs`
- `Assets/Docs/StaticUiWorkflow.md`

完成情况：

- 新增 `Inkfront/Create Main Menu Scene`。
- 主页包含 Canvas、开始按钮、退出按钮和 `MainMenuController`。
- 开始按钮跳转到 `InkfrontPrototype` 场景。
- 后续用户上传 UI 图片后，只需要替换场景里的 Image Sprite，不需要重写脚本。

### 3. Kenney UI 资产使用

已根据资产用途初步接入以下 UI 资产：

- `kenney_fantasy-ui-borders`：用于战斗 HUD 面板、作战卡牌槽、扑克牌区域。
- `kenney_board-game-icons`：用于作战卡牌图标。
- `kenney_playing-cards-pack`：用于扑克牌强化卡。
- `kenney_emotes-pack`：用于作战单位情绪和状态反馈。
- `kenney_cursor-pack`：用于画线时的鼠标指针。

同时保留了用户提出的三张核心作战卡牌：

- 突击小队：手绘路线，生成小队沿轨迹行进。
- 轨道主炮：绘制弹道，对沿线范围内敌人造成伤害。
- 折叠壁垒：画线构筑临时防御墙体。

并加入了新的作战卡牌方向：

- Morale Rally：沿线治疗并加速友军。
- Jammer Decoy：沿线干扰敌人，减速并改变目标。
- Overdrive：沿线强化友军，并对敌人造成冲击。

扑克牌强化目前按花色和点数影响作战效果：

- Hearts：续航/治疗方向。
- Diamonds：返还资源方向。
- Clubs：防御/构筑强化方向。
- Spades：穿透/伤害方向。
- Joker：通配强化。

### 4. 3D 场景布置

已新增编辑器工具，使用 Kenney 3D 素材搭建指挥室式战斗场景。

相关文件：

- `Assets/Scripts/Editor/Inkfront3DSceneDressing.cs`
- `Assets/Docs/SceneDressingPlan.md`

完成情况：

- 新增 `Inkfront/Apply 3D Command Room Dressing`。
- 新增 `Inkfront/Clear 3D Command Room Dressing`。
- 新增 `Inkfront/Frame 3D Command Room Camera`。
- 场景根节点为 `Kenney Asset Dressing`。
- 中央区域保持为可读作战区，不放置阻挡玩法的装饰。
- 使用空间站、模块化太空、工厂、原型套件等 3D 素材搭建：
  - 地板与中心战术台。
  - 后墙、侧墙、敌方门、友方入口。
  - 指挥台、显示器、椅子、电脑。
  - 管线、机械臂、诊断屏。
  - 前景货箱和台阶增强纵深。
- 自动关闭 `InkfrontPrototype` 的 fallback 几何体，避免旧的简陋方块场景和 Kenney 场景重叠。

### 5. 摄像机与画面修复

已修复 3D 场景视角不明显、摄像机与场景不对齐的问题。

问题原因：

- 3D 场景工具设置过摄像机，但 `InkfrontPrototype.Awake()` 中的 `EnsureRuntimeScene()` 会在 Play 时再次把主摄像机强制改为正交俯视。
- 结果是 3D 场景被压成平面效果，无法展示模型厚度和前后层次。

修复方式：

- 如果场景中存在 `Kenney Asset Dressing`，运行时不再覆盖摄像机位置、旋转和投影模式。
- 只有没有 3D 场景布置时，才使用备用的正交俯视摄像机。
- `Frame 3D Command Room Camera` 使用透视镜头，并通过 `LookAt` 对准作战区中心。

相关文件：

- `Assets/Scripts/InkfrontPrototype.cs`
- `Assets/Scripts/Editor/Inkfront3DSceneDressing.cs`

### 6. 绘画线条被遮挡修复

已修复透视 3D 场景下，绘画线条不显示或被地板遮挡的问题。

问题原因：

- 改成 3D 透视视角后，原来的 LineRenderer 视觉线条贴得太低。
- 3D 地板、中心面板或模型上表面会遮住线条。
- 逻辑路径和视觉路径使用同一个高度，导致不能单独优化显示。

修复方式：

- 新增 `GameplayPlaneY`，让逻辑路径保持在单位作战平面。
- 新增 `InkLineVisualYOffset`，只把视觉线条抬高到台面上方。
- `LineRenderer` 加粗，并增加圆角端点。
- 设置更高的渲染队列和 sortingOrder，减少被场景表面遮挡的情况。

相关文件：

- `Assets/Scripts/InkfrontPrototype.cs`

## 第一次没做好的复盘

### 1. UI 全部挤在中心

第一次生成 HUD 时，很多 UI 组件集中在屏幕中心。

根本原因：

- 创建 UI 对象时没有完整设置父级 RectTransform 的全屏拉伸。
- 子节点 anchor、pivot、anchoredPosition、sizeDelta 没有形成稳定布局。
- 只关注“创建了哪些组件”，没有先验证 Canvas 根节点和子节点坐标系统。

修复经验：

- UI 自动生成工具必须先保证根节点是全屏 Stretch。
- 每个主要面板应使用明确的锚点，例如左上、右上、底部中心、右下。
- 布局工具应提供修复菜单，便于在已有场景上重新摆放，而不是每次删除重建。

### 2. 过早依赖运行时动态生成

初期做法偏向脚本动态生成 UI，用户后续希望上传图片并在场景中编辑时，这种方式不方便维护。

根本原因：

- 没有优先根据美术工作流设计结构。
- 忽略了 Unity 项目中“场景内可见、可拖拽、可替换 Sprite”的效率。

修复经验：

- UI 外观应该尽量场景化和 prefab 化。
- 脚本只负责数据刷新、按钮事件和状态切换。
- 编辑器工具适合做一次性搭建，不适合把最终 UI 全部藏在运行时生成逻辑里。

### 3. 3D 资源路径判断错误

第一次 3D 场景工具使用了 GLB 路径，控制台出现大量 Missing 3D asset 警告。

根本原因：

- 没有先扫描项目中实际存在的 3D 资源路径。
- 假设 Kenney 包都有 `GLB format`，但当前项目导入的是 `FBX format`。

修复经验：

- 写资源布置工具前，必须先用文件搜索确认实际目录和文件名。
- 资源路径应尽量集中成常量，方便之后批量替换。
- 控制台 Missing asset 不是小问题，它会导致工具看似运行成功，但场景实际上缺少大部分内容。

### 4. 摄像机职责冲突

3D 场景已经摆好后，Play 时仍然变回不好看的俯视角度。

根本原因：

- 场景布置工具和游戏运行脚本都在控制同一个主摄像机。
- 运行时脚本没有判断当前是否已经存在正式场景布置。

修复经验：

- 摄像机应该有明确所有权。
- 有正式场景布置时，运行时脚本不应该随意覆盖美术/关卡设置。
- fallback 逻辑只应该在缺少正式场景时启用。

### 5. 透视镜头后没有重新检查交互可读性

切换到 3D 透视后，绘画线条出现不显示或被遮挡。

根本原因：

- 原本的绘线高度只适合简陋平面场景。
- 3D 场景有模型厚度、地板高度和遮挡关系，不能继续把视觉线条贴在地面附近。

修复经验：

- 玩法逻辑坐标和视觉表现坐标要解耦。
- 画线、范围提示、选中框这类战术可读性元素，应当浮在场景表面上方。
- 改摄像机或改场景高度后，必须重新验证输入、命中、路径、遮挡。

## 当前使用方式

### 首页

在 Unity 菜单中使用：

- `Inkfront/Create Main Menu Scene`

生成后，把主页加入 Build Settings。

### 战斗 HUD

在主游戏场景中使用：

- `Inkfront/Create Fantasy Battle HUD In Current Scene`

如果只是修已有 HUD 位置：

- `Inkfront/Fix Battle HUD Layout In Current Scene`

### 3D 场景

在主游戏场景中使用：

- `Inkfront/Apply 3D Command Room Dressing`

如果只想重新摆摄像机：

- `Inkfront/Frame 3D Command Room Camera`

如果要清空 3D 布置：

- `Inkfront/Clear 3D Command Room Dressing`

### 鼠标指针

如果控制台提示 cursor texture importer 错误，使用：

- `Inkfront/Fix Cursor Texture Import Settings`

## 后续建议

### 短期

- 将当前场景 HUD 保存成 prefab，避免重复使用编辑器菜单造成手工调整丢失。
- 给 `InkfrontBattleHud` 增加缺失引用检查，在 Inspector 中更容易发现未绑定组件。
- 给画线增加发光材质或专用 shader，进一步保证在复杂 3D 场景中始终可见。
- 把作战单位从 Capsule/Cylinder 替换为 Kenney 角色或低模兵种模型。

### 中期

- 将作战卡牌和扑克牌数据 ScriptableObject 化，避免所有卡牌规则都写死在 `InkfrontPrototype.cs`。
- 拆分 `InkfrontPrototype.cs`：
  - 输入与画线系统。
  - 作战卡牌系统。
  - 扑克牌强化系统。
  - 单位与战斗系统。
  - 波次与经济系统。
- 将 3D 场景布置从编辑器脚本生成，逐步沉淀为正式 prefab 或场景层级。

### 长期

- 建立完整的美术替换流程：上传图片、导入设置、九宫格切片、场景引用、Prefab 保存。
- 给不同作战卡牌设计独立视觉反馈，例如主炮弹道、壁垒投影、小队路径箭头。
- 让扑克牌强化与作战卡牌形成更明确的组合策略，例如同花、顺子、对子触发额外效果。

## 关键原则

- UI 外观尽量场景化，脚本只更新数据。
- 编辑器工具用于搭建和修复，不要替代最终可维护的场景结构。
- 资源路径先验证，再写工具。
- 摄像机只应有一个主要控制来源。
- 玩法逻辑坐标和视觉表现坐标要分开。
- 每次改变视角、模型高度或 UI 遮挡关系，都要重新验证输入和可读性。
