# C# 与 xLua 启动

- **结论**　Unity 在 `BeforeSceneLoad` 调用 `LuaMain.CreateRuntimeHost`。沿 `LuaMain.Awake` 跟踪到 `LuaManager.Init`，后者创建 xLua 的 `LuaEnv`、注册模块加载器并加载 `bootstrap.Bootstrap`。排查启动时也检查 `LuaMain.Start` 的模块调用。
- **适用范围**　C# 到 Lua 的启动、模块解析和初始化问题。
- **证据**　[LuaMain.cs](../../../../../Assets/Scripts/LuaMain.cs) · [LuaManager.cs](../../../../../Assets/Scripts/Managers/LuaManager.cs) · [Bootstrap.lua](../../../../../Assets/Lua/bootstrap/Bootstrap.lua)
