// ReSharper disable ClassNeverInstantiated.Global

namespace HostApi.Internal;

using Cmd;
using Docker;
using DotNet;
using Gh;
using Git;
using Jdk;
using Unity;

internal record HostComponents(
    // Settings
    IDockerSettings DockerSettings,
    IDotNetSettings DotNetSettings,
    IGhSettings GhSettings,
    IGitSettings GitSettings,
    IJdkSettings JdkSettings,
    IUnitySettings UnitySettings,
    // Command line context to register paths resolver
    IPathResolverContext PathResolverContext,
    // Command line context to resolver a path
    IVirtualContext VirtualContext);