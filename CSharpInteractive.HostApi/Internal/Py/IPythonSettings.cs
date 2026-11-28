namespace HostApi.Internal.Py;

internal interface IPythonSettings
{
    string PythonExecutablePath { get; }

    string PipExecutablePath { get; }
}
