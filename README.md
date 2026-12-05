It is simply a code editor for the bat programming language



-With hints-documentation
-Commentary
-Opening-creating a bat file
-Saving the code
-Search by code
-Tweaking the code editor background

WER 2023

## Build and run

Use the .NET 10 SDK from the repository root.

```sh
dotnet build BatIDE.sln
dotnet run --project BatIDE/BatIDE.csproj
```

Select a file in the editor's project list before using **Save** or **Test**.
**Test** opens the saved `.bat` file on Windows.
