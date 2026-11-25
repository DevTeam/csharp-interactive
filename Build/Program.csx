// https://github.com/DevTeam/csharp-interactive

// Changes a verbosity level (Quiet, Normal or Diagnostic)
// #l Diagnostic

// Adds a NuGet package and references to assemblies
// #r "nuget: MyPackage, 1.2.3"

// Adds an assembly reference
// #r "MyAssembly.dll"

// Includes code from a file in the order it should run.
// #load "MyClass.cs"

#load "Tools.cs"
#load "Core/ITarget.cs"
#load "Core/PackageLayout.cs"
#load "Core/BuildSettings.cs"
#load "Core/Targets/PackTarget.cs"
#load "Core/Targets/TestTarget.cs"
#load "Core/Targets/CompatibilityTarget.cs"
#load "Core/Targets/CheckTarget.cs"
#load "Program.cs"
