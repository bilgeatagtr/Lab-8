## LAB 8 PROCEDURES

Use this checklist to complete the Array Library lab. The updated assignment focuses on extracting your array algorithms into a reusable static class and demonstrating them in `Program.cs`.

### Prerequisites
- Install the .NET 8 SDK.
- Have Git ready if you plan to use the Git workflow.
- Open the repository in a code editor (VS Code recommended).

## Workflows

### Option A: Clone with Git and work locally
1. Clone your repository and open it:
```bash
git clone <your-repo-url>
cd <your-repo-folder>
```
2. Read **every section** of `Lab_Instructions.md`. Note the required methods, testing scenarios, and reflection questions.
3. Implement the lab inside `Lab8-Tasks`:
   - Build each method in `ArrayLib.cs` exactly as described.
   - Use helper methods and avoid copy/pasting the same logic.
   - Update `Program.cs` so it calls and prints results from your `ArrayLib` methods.
4. Run your code from the lab root to test:
```bash
dotnet run --project Lab8-Tasks
```
5. Once everything works, commit and push:
```bash
git add Lab8-Tasks/ArrayLib.cs Lab8-Tasks/Program.cs
git commit -m "Complete Lab 8"
git push origin main
```

### Option B: Download ZIP, work locally, then paste into GitHub
1. Download the repository ZIP from GitHub and extract it.
2. Open the folder in your editor and read `Lab_Instructions.md`.
3. Edit and test locally:
```bash
cd Lab8-Tasks
dotnet run
# Implement ArrayLib methods, test scenarios, and verify outputs
```
4. Upload your changes through GitHub’s web editor:
   - Edit `Lab8-Tasks/ArrayLib.cs` and `Lab8-Tasks/Program.cs`.
   - Paste in your verified code and commit the updates.

## Running and building
- From `Lab8-Tasks`: `dotnet run`
- From the lab root: `dotnet run --project Lab8-Tasks`
- Optional check: `dotnet build`

## What to edit
- `Lab8-Tasks/ArrayLib.cs`
- `Lab8-Tasks/Program.cs`
- No new projects or folders are needed.

## What to submit
- Confirm `Lab8-Tasks/ArrayLib.cs` and `Lab8-Tasks/Program.cs` are pushed to your repository.
- Keep your written reflection answers for class review.

## Important Reminders
- Follow the method signatures and behaviors exactly as documented in `Lab_Instructions.md`.
- Reuse the helper methods you create—avoid duplicate logic.
- Test each method as you go; expand `Program.cs` with the grade statistics and library catalog scenarios.
- Answer the reflection questions at the end of the instructions after coding.

