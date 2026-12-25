# LibreSignal C# test contracts

This project contains only the API surface used by the translated tests. The challenge operations intentionally throw `NotImplementedException`; no challenge has been solved here.

The tests port the existing Python suites for Bank System and In-Memory Database. The repository has descriptions but no Python test files for Cloud Storage or Workers, so those have no test cases to port yet.

Run the C# test project with `dotnet test LibreSignal.CSharp.Tests/LibreSignal.CSharp.Tests.csproj` from the repository root.