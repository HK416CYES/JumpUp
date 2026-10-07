# Runtime Diagnostics

一个不依赖业务代码、第三方包、Prefab 或场景的 Unity 运行时诊断日志框架。它只会在 Unity Editor 和 Development Build 中写文件；普通 Release Build 中，日志调用会由 `[Conditional]` 在编译期移除。

## 导出与导入

在 Unity Project 窗口选择整个 `Assets/RuntimeDiagnostics` 目录，再执行 `Assets > Export Package...`。导入目标工程后无需配置任何资源或组件。

运行时日志位于：

`Application.persistentDataPath/RuntimeDiagnostics`

编辑器菜单为：`Tools > Debug > Runtime Diagnostics`。

## 使用

```csharp
using RuntimeDiagnosticsToolkit;

RuntimeDiagnostics.Log("Train", "Carriage attached to locomotive");
RuntimeDiagnostics.LogWarning("AI", "Path has not progressed for 3 seconds");
RuntimeDiagnostics.LogException("Save", exception);

// 高频路径：同一个 key 最多每 0.5 秒写一次。
RuntimeDiagnostics.LogThrottled("AI.PathState", 0.5f, "AI", "agentCount=" + agentCount);
```

可在第一条日志之前配置：

```csharp
RuntimeDiagnostics.Configure("MyGameDiagnostics", maxRetainedFiles: 30, writeEnabled: true);
```

`Configure` 的目录名必须是 `persistentDataPath` 下的单级目录。`BeginNewSession()` 会让下一次日志写入一个新文件。每个日志文件包含本地时间、日志级别、帧号、运行时间、场景、线程号、分类和消息；来自后台线程的日志不读取 Unity 场景或时间 API，并标记为 `background`。
