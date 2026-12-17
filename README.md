# QuizApplication — Functional F# Quiz Engine

A desktop **Quiz Application** written in **F# on .NET 10** that applies **Functional Programming** principles—separating immutable domain models and pure grading logic from the Windows Forms UI—backed by automated **xUnit** tests.

---

## Key Highlights

- **Pure Functional Core:** Question modeling (`Question.fs`) and answer evaluation (`QuizLogic.fs`) are implemented as pure, side-effect-free F# functions.
- **Flexible Question Types:** Supports both Multiple-Choice Questions (MCQ) and Written Questions (case-insensitive matching, whitespace trimming, and multiple accepted alternative answers).
- **Automated Unit Testing:** Dedicated `QuizApplication.Tests` project using **xUnit** covering validation edge cases and score calculation.
- **Themed Desktop UI:** Multi-screen Windows Forms UI (`StartForm`, `LoadingForm`, `MainForm`, `ResultForm`) with custom theming and audio playback.

---

## Getting Started

```bash
git clone https://github.com/janaalkot/QuizApplication.git
cd QuizApplication

# Run xUnit tests
dotnet test

# Run the desktop application (Windows)
dotnet run --project QuizApplication/QuizApplication.fsproj
```
