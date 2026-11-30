namespace HostApi.Internal.Node;

internal interface INodeSettings
{
    string NodeExecutablePath { get; }

    string NpmExecutablePath { get; }
}
