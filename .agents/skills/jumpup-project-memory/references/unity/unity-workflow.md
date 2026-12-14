# Unity 工作流

## CLI/Pipeline 操作入口

- **结论**　通过 Unity CLI/Pipeline 与编辑器交互。修改场景、Prefab 和其他 Unity 序列化资产时，按项目规范使用 Pipeline。执行前阅读仓库内的 `unity-pipeline` Skill，按当前实例的 `unity command` 列表选择操作。
- **适用范围**　Unity 编辑器操作、序列化资源修改和对应验证。有多个实例时明确指定目标。
- **证据**　[Unity 操作规范](../../../../../UNITY-GUIDE.md) · [unity-pipeline Skill](../../../../../.claude/skills/unity-pipeline/SKILL.md)

## 定位正在运行的编辑器

- **结论**　若本机 CLI 提示 `unity pipeline list` 为未知命令，使用 `unity pipeline editors` 列举实例，再用 `unity command --project-path <项目路径> --result-only editor_status` 核对目标与服务状态。
- **适用范围**　在 JumpUp 使用 Unity CLI 1.0.0-beta.17 查询已打开的编辑器。编辑器处于 Edit Mode 时也能响应。
- **证据**　用 `unity --version` 和 `unity pipeline --help` 核对客户端版本与命令。服务端状态入口见 [EditorStatusCommand.cs](../../../../../Packages/com.unity.pipeline/Editor/Commands/EditorStatusCommand.cs) 的 `editor_status` 命令。
