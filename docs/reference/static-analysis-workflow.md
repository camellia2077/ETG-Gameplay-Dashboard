# Static Analysis Workflow

本文件是仓库级 C# 静态分析和重构辅助流程。后续 AI 在完成代码改动后，应优先参考本文件执行检查，并区分本次新增问题与仓库已有基线问题。

## 规则来源

- `.editorconfig`：代码风格和诊断严重级别。
- `Directory.Build.props`：启用 Roslyn analyzer，并引入 `Microsoft.CodeAnalysis.NetAnalyzers`。
- `tools/devtools/check_naming.py`：仓库命名规则检查。
- `tools/devtools/loc_scanner/`：代码规模扫描，只提供重构候选信号，不提供语义分析结论。

## 标准流程

### 1. 读取规则并确认范围

开始前阅读：

1. 适用范围内的 `AGENTS.md`；
2. 根目录 `.editorconfig`；
3. `docs/reference/code-index.md`；
4. 与当前功能相关的架构、运行时和测试文档。

确认本次改动范围，保留工作区中与当前任务无关的已有修改，不用静态分析结果作为扩大改动范围的理由。

### 2. 先执行只读 analyzer 检查

```powershell
dotnet format .\EtgGameplayDashboard.sln analyzers --severity info --verify-no-changes --no-restore
```

该命令不得修改源码。命令返回非零不一定表示编译失败，可能只是发现了 `info` 或更高等级的 analyzer 诊断；必须读取完整输出并记录：

- 文件路径；
- 行号和列号；
- Diagnostic ID；
- 诊断内容；
- 是否位于本次改动范围。

### 3. 需要集中查看时生成报告

```powershell
dotnet format .\EtgGameplayDashboard.sln analyzers `
  --severity info `
  --verify-no-changes `
  --no-restore `
  --report .\artifacts\analyzers
```

按代码文件拆分报告：

```powershell
python .\tools\devtools\split_analyzer_report.py `
  --report .\artifacts\analyzers\format-report.json `
  --output .\artifacts\analyzer-tasks
```

报告只用于定位任务。AI 仍需阅读代码、调用方、被调用方、测试和架构文档，不能仅凭诊断文本决定拆分、合并或重构边界。

### 4. 判断是否应该修复

按以下优先级处理：

1. 本次新增或修改代码产生的 warning/error：应修复；
2. 本次改动直接触及且容易安全修复的既有诊断：可一并修复，但保持范围明确；
3. 与本次任务无关的旧诊断：记录，不顺手扩大重构范围；
4. 仅为 suggestion 的风格建议：遵循现有代码风格和任务范围，不为降低数量机械改动。

如果诊断与 ETG、Unity、BepInEx 或兼容性代码有关，先确认现有项目用法和运行时约束，再决定是否修改，不要为了消除诊断而改变运行时行为。

### 5. 选择修复方式

自动修复前先确认工作区状态。自动修复命令如下：

```powershell
dotnet format .\EtgGameplayDashboard.sln analyzers --severity info --no-restore
```

代码风格检查和修复：

```powershell
dotnet format .\EtgGameplayDashboard.sln style --verify-no-changes --no-restore
dotnet format .\EtgGameplayDashboard.sln style --no-restore
```

空白格式检查：

```powershell
dotnet format .\EtgGameplayDashboard.sln whitespace --verify-no-changes --no-restore
```

不要对整个仓库进行无必要的格式化。自动修复后必须检查 diff，确认没有修改无关文件、生成文件、数据文件或用户配置。

### 6. 运行仓库级验证

源码改动至少执行：

```powershell
python .\tools\devtools\check_naming.py --verbose
python .\tools\build\build.py --configuration Debug
```

Core 逻辑改动还应执行：

```powershell
python .\tools\build\test.py --configuration Debug
```

运行时、UI、Harmony hook 或 ETG 集成改动，应在 Debug 构建通过后进行对应的游戏内 smoke check，并在需要时查看 BepInEx 日志。

### 7. 复查 analyzer 并汇报基线

修复后重新执行只读 analyzer 命令，并比较前后结果：

- 本次新增诊断是否消失；
- 是否引入新的诊断；
- 未处理的诊断是否都是既有基线；
- 最终构建、测试和命名检查是否通过。

最终报告应明确说明：执行了哪些命令、哪些检查通过、哪些诊断仍存在，以及哪些诊断未处理的原因。

## 重构辅助扫描

LOC Scanner 可用于发现大文件或目录密度较高的位置：

```powershell
python -m tools.devtools.loc_scanner --lang cs --over 300
python -m tools.devtools.loc_scanner --lang cs --dir-over-files
```

LOC Scanner 只报告代码规模事实。它不能证明文件职责混合，也不能单独决定拆分或合并；重构结论必须建立在代码阅读、依赖关系、测试和架构文档之上。

## 禁止事项

- 不要把 `dotnet format` 的自动修复当作代码审查的替代品。
- 不要为了清零旧 analyzer 诊断而进行无关重构。
- 不要在未确认工作区状态时覆盖或还原用户修改。
- 不要把 analyzer 报告目录、构建输出或生成版本文件误认为业务源码改动。
- 不要因静态分析建议而猜测或改变未经验证的 ETG API 行为。
