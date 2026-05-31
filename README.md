[![Review Assignment Due Date](https://classroom.github.com/assets/deadline-readme-button-22041afd0340ce965d47ae6ef1cefeee28c7c493a6346c4f15d667ab976d596c.svg)](https://classroom.github.com/a/YK0UXp-x)
## Lab 8: Array Library — Methods and Classes

Build a reusable array utilities library by following the detailed directions in `Lab_Instructions.md`. You will refactor past searching and sorting work into a static class, add new helper methods, and practice applying them inside `Program.cs`.

### Folder structure
```
Lab-8/
├── Lab8-Tasks/
│   ├── ArrayLib.cs
│   ├── Program.cs
│   └── Lab8-Tasks.csproj
└── Lab_Instructions.md
```

### What you will do
You must **read the instructions carefully**, then implement and test your code:

1. **Study `Lab_Instructions.md`** to understand the required methods, applications, and reflection prompts.
2. **Implement the Array Library** in `Lab8-Tasks/ArrayLib.cs`:
   - Convert earlier algorithms (min/max, search, sort, etc.) into static methods.
   - Add new utility methods such as counting occurrences, shifting, and cloning sections.
   - Keep methods focused; each one should handle a single responsibility.
3. **Refactor `Program.cs`** to call your library:
   - Follow the scenarios (grade statistics, library catalog search, and provided test blocks).
   - Use scope blocks `{}` around each scenario to isolate variables when needed.
   - Print meaningful output that demonstrates each method works.
4. **Test frequently**:
   - Run from the lab root with `dotnet run --project Lab8-Tasks`.
   - Verify every method behaves as described in the instructions.
5. **Answer the reflection questions on paper** after completing the coding tasks.
6. **You are done** when your library methods are implemented, the sample programs run correctly, and your reflections are finished.

- Do not add new projects or folders. Work inside `Lab8-Tasks`.
- Organize your methods logically and reuse helpers to avoid duplication.

## Workflows

### Option A: Clone with Git and work locally
1. Ensure the .NET 8 SDK, Git, and a code editor (VS Code recommended) are installed.
2. Clone your repository:
```bash
git clone <your-repo-url>
cd <your-repo-folder>
```
3. Open the folder in your editor.
4. Read `Lab_Instructions.md` from start to finish.
5. Edit `Lab8-Tasks/ArrayLib.cs` and `Lab8-Tasks/Program.cs` as directed.
6. Run the project from the lab root:
```bash
dotnet run --project Lab8-Tasks
```
7. Commit and push when your code passes your manual tests:
```bash
git add Lab8-Tasks/ArrayLib.cs Lab8-Tasks/Program.cs
git commit -m "Complete Lab 8"
git push origin main
```

### Option B: Download ZIP, work locally, then paste changes into GitHub
1. Download the repository ZIP from GitHub and extract it.
2. Open the folder in your editor.
3. Carefully read `Lab_Instructions.md`.
4. Work locally:
```bash
cd Lab8-Tasks
dotnet run
# Implement ArrayLib methods, test Program.cs scenarios, and verify output
```
5. When finished, upload your changes through GitHub’s web editor:
   - Navigate to `Lab8-Tasks/ArrayLib.cs` and `Lab8-Tasks/Program.cs`.
   - Click the pencil icon to edit, paste in your updates, and commit.

## Running and building
- From the task folder: `dotnet run`
- From the lab’s root: `dotnet run --project Lab8-Tasks`
- Optional: `dotnet build` to confirm everything compiles cleanly

## What to submit
- Ensure `Lab8-Tasks/ArrayLib.cs` and `Lab8-Tasks/Program.cs` are committed and pushed.
- Double-check on GitHub that your updated files are present in `Lab8-Tasks`.
- Keep your paper reflections for class discussion or submission if requested.

## Lab Overview

### Lab8-Tasks: Array Utility Library
- **Focus**: Encapsulating array algorithms inside a static class and reusing them across programs.
- **Key method groups**:
  - Foundational helpers: cloning, swapping, bounds checking
  - Searching utilities: linear search variants, binary search, min/max, index lookups
  - Sorting routines: selection sort, insertion sort, supporting helpers
  - Analytics tools: counting, averaging, finding median, collecting occurrences
- **Applications**: Grade statistics calculator and library catalog search built on top of your ArrayLib methods.
- **Reflection**: Answer the abstraction and code reuse questions at the end of `Lab_Instructions.md`.
- **Success**: Every method behaves as documented, Program.cs demonstrates their usage, and you can explain how abstraction improves maintainability.






