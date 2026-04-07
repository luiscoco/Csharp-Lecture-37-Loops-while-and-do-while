# Lecture 37 Practice Prompts: Loops (`while` and `do-while`)

This workspace is organized into one folder per prompt.

- `Prompt01` to `Prompt15` and `Prompt18` are runnable `.NET 10` console apps.
- `Prompt16` to `Prompt17` and `Prompt19` to `Prompt21` are markdown-based teaching and practice resources.
- Every prompt folder includes a `README.md` that explains the folder content.
- Runnable projects also include code snippets with short explanations of the main loop logic.

## Folder Guide

- `Prompt01-BasicWhileLoop` to `Prompt04-InputValidationLoop`: core `while` loop practice
- `Prompt05-FirstDoWhileExample` to `Prompt06-WhileVsDoWhileComparison`: `do-while` basics and comparison
- `Prompt07-MenuSystemWithDoWhile` to `Prompt08-InfiniteLoopWithBreak`: console interaction and loop control
- `Prompt09-GuessTheNumber` to `Prompt11-MultiplicationTable`: repetition with logic
- `Prompt12-ExplainLoopsInComments` to `Prompt15-ConvertWhileToDoWhile`: deeper understanding and conversions
- `Prompt16-TeachMeLoops` to `Prompt17-LoopFlowExplanation`: guided explanations
- `Prompt18-RecapProject`: combined recap application
- `Prompt19-InteractiveCoachMode` to `Prompt21-CodeReviewMode`: reusable prompts for practice with Codex

## Run a Project

Use PowerShell from the workspace root:

```powershell
$env:DOTNET_CLI_HOME = (Get-Location).Path
$env:NUGET_PACKAGES = Join-Path (Get-Location).Path '.nuget\packages'
dotnet run --project .\Prompt01-BasicWhileLoop\
```
