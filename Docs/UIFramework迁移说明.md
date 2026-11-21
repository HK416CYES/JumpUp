# UIFramework 迁移与维护

## 运行结构

唯一入口为 GameUIService，底层使用 UIFramework.UIFrame。旧 FrameWork/UI、旧场景 UIManager、BasePanel 和独立 Toast 运行组件已删除，没有兼容壳。

首次请求通过 GameResourceManager 加载 Assets/ArtRes/ui/GameUISetting.asset，合并并发初始化请求，再创建持久化 GameUIFrame 并注册六个界面。所有界面预制体默认停用；注册与 Lua 初始化完成后才显示。失败销毁不完整根节点、记录日志，下次请求可重试。

UI 根内 Canvas 与 UICamera 为兄弟节点。Canvas 使用 Screen Space Camera，Plane Distance=10，CanvasScaler 参考分辨率 1920×1080；UICamera 为正交、URP Overlay，仅渲染 UI Layer，关闭后处理和 AudioListener。主相机为 Base，剔除 UI Layer；UICamera 在 cameraStack 末尾。场景重开后重新绑定主相机，根节点、相机和 EventSystem 不重建。

## C# 与 Lua

- LuaWindowAdapter 对接 WindowController，LuaPanelControllerAdapter 对接 PanelController，共用 LuaScreenBinding。
- C# 保留序列化控件、Unity 生命周期、框架调用、动画和事件转发；Lua 控制显示决策、购买、暂停/恢复、HUD、提示计时和存档业务。
- 控件明确绑定在 Inspector，不再扫描名称或调用泛型 GetControl。按钮绑定动作 ID；监听只注册一次，转发到当前 Lua 实例。
- Lua 协议为 Awake、OnShow/OnShown、OnHide/OnHidden、ClickBtn、ExportState/BeforeReload/AfterReload/OnDestroy。Awake 不在热重载时重复执行。
- 界面 ID 集中定义在 GameUIService；Lua 别称为 GameUI，命名空间仍为 ui.panels.*。
- HUD 使用本局最高爬升高度，而非当前瞬时坐标。死亡重开清零本局高度并重新采集出生基准；历史纪录和既有 PlayerPrefs 键保持不变。

## 动画与交互配置

动画通过预制体上的两个 GameScreenAnimation 配置，统一使用非缩放时间；缩放和位移只作用于 Content。强制隐藏恢复原始姿态，过期回调不会关闭重新显示的界面。

| 界面 | 出现 | 隐藏 |
|---|---|---|
| HUD | 淡入 0.15s | 淡出 0.10s |
| Shop | 下方 60 单位移入、淡入 0.24s | 下移 40 单位、淡出 0.16s |
| Pause | 0.94→1、淡入 0.18s | 缩至 0.96、淡出 0.12s |
| Notice | 0.96→1、淡入 0.20s | 淡出 0.12s |
| Dead | 上方 24 单位移入、淡入 0.28s | 淡出 0.15s |
| Toast | 上方 16 单位移入、淡入 0.18s | 淡出 0.15s |

模态遮罩黑色 alpha=0.45，出现 0.15s、消失 0.12s。窗口切换先关后开，不恢复历史窗口。Toast 在最上层且不拦截输入，使用项目中文字体。

Esc 关闭商店或暂停窗口，关闭完成后才恢复游戏；Notice 和 Dead 不能跳过。死亡取消其他窗口请求，重新开始等待死亡窗口隐藏完成后执行一次。商店购买状态随新一局重置，F6 重载不重置。

## 构建与验证

XLua 使用 Assets/XLua/JumpUpXLuaConfig.cs，必要回调为 UnityAction。生成模板对与 XLua 类型同名的命名空间使用 global::；配置过滤编辑器可见、Windows Player 不支持的手柄音频/Input API。

AB 规则收集 UI 的 .prefab 和 .asset，Lua 不打入 AB。Windows 首次运行复制明文脚本到 persistentDataPath/Lua；已有本地覆盖不被覆盖。旧版本的本地 Lua 覆盖需要自行备份并更新为本次业务模块，不能只替换 exe 和 AB。

复验入口（通过 Unity Pipeline，显式指定本项目）：

- AgentScripts/UIValidation.cs：Assets 检查序列化资产，Snapshot 检查单一根/相机/事件系统，Run 检查暂停动画和 F6，Gameplay 检查 HUD/购买/存档/重开，EdgeCases 检查快速取消、动画反向与动态下拉列表。
- AgentScripts/UIBuild.cs：Generate 执行 XLua 生成，Bundles 打包并确认新 UI Bundle 和 manifest 存在。
- 开发版支持命令行 --ui-smoke-test：无监听端口，验证实际 AB 加载和暂停动画，临时修改唯一的本地 ToastPanel.lua 来验证覆盖与重载，在 finally 中恢复原文件后自行退出。正式发布版不包含此测试代码。

已验证：Unity 编译、六个资产与 UI Layer、暂停显隐、重复开窗、顺序替换、Toast 计时、F6 状态保持、实际 Lua 文件修改、语法错误和控制器构造错误回滚、金币/高度、商店购买与重复购买拦截、不再显示持久化、死亡重开与相机重绑。测试用存档值与 Lua 探针均已恢复。

Windows 构建输出在 Builds/UIFrameworkValidation/JumpUp.exe；最终本地冒烟日志在同目录 smoke-final.log，通过标记为 [UI_SMOKE_PASS]。最终构建 0 错误，1 条 Pipeline Runtime 未启用的提示；该服务有意保持关闭。

追加验证已通过：缺失模板和重复 ID 配置在创建根前被拒绝；过渡中销毁窗口会注销、取消动画并释放输入锁。临时截图与一次性资产迁移脚本已清理，保留复验脚本。仍需在目标设备人工检查完整分辨率/显示模式矩阵及实际鼠标点击手感，自动化调用不替代这些检查。
