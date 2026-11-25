// ReSharper disable ClassNeverInstantiated.Global

namespace HostApi.Internal;

using Cmd;
using Docker;
using DotNet;
using Git;

internal record HostComponents(
    // Settings
    IDockerSettings DockerSettings,
    IDotNetSettings DotNetSettings,
    IGitSettings GitSettings,
    // Command line context to register paths resolver
    IPathResolverContext PathResolverContext,
    // Command line context to resolver a path
    IVirtualContext VirtualContext);