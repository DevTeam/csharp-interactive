// ReSharper disable ClassNeverInstantiated.Global

namespace CSharpInteractive.Core;

using HostApi.Internal.Py;

internal class PythonSettings(IPythonEnvironment pythonEnvironment) : IPythonSettings
{
    public string PythonExecutablePath => pythonEnvironment.PythonPath;

    public string PipExecutablePath => pythonEnvironment.PipPath;
}
