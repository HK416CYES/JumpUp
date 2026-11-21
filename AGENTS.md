# JumpUp 项目指令

- 进行 Unity 开发时，先阅读并遵循 [Unity 操作规范](UNITY-GUIDE.md)。仅做只读定位时，按问题查阅相关资料。
- 任务需要 Unity 版本、编辑器工作流、xLua 启动、UI 定位、资源加载或记忆维护方面的项目知识时，从 [jumpup-project-memory](.agents/skills/jumpup-project-memory/SKILL.md) 进入，沿相关目录索引查到具体记忆条目。

- 主 Agent 自主调度。已知路径、单条明确报错和简单修改直接处理。初查有多个可信入口或需要广泛追踪跨系统绑定时派发 `code_scout`；多阶段或大量重复日志掩盖首个错误时派发 `log_analyst`。相互独立的调查并行执行。
- 每次 Git 提交前必须派发独立的 `change_reviewer`，包括纯文档、配置和记忆更新。只有主 Agent 修改项目、写回记忆、操作 Unity 和执行 Git 写操作。派发与提交时遵循[协作流程](Docs/agent-workflow.md)。
