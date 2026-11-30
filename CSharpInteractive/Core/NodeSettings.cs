// ReSharper disable ClassNeverInstantiated.Global

namespace CSharpInteractive.Core;

using HostApi.Internal.Node;

internal class NodeSettings(INodeEnvironment nodeEnvironment) : INodeSettings
{
    public string NodeExecutablePath => nodeEnvironment.NodePath;

    public string NpmExecutablePath => nodeEnvironment.NpmPath;
}
