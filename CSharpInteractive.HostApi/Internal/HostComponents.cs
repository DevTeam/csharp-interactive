// ReSharper disable ClassNeverInstantiated.Global

namespace HostApi.Internal;

using Cmd;
using Cmake;
using Docker;
using DotNet;
using Gh;
using Git;
using Jdk;
using Mvn;
using Py;
using Unity;

internal record HostComponents(
    // Settings
    IDockerSettings DockerSettings,
    IDotNetSettings DotNetSettings,
    IGhSettings GhSettings,
    IGitSettings GitSettings,
    IJdkSettings JdkSettings,
    IMavenSettings MavenSettings,
    IPythonSettings PythonSettings,
    IUnitySettings UnitySettings,
    ICmakeSettings CmakeSettings,
    // Command line context to register paths resolver
    IPathResolverContext PathResolverContext,
    // Command line context to resolver a path
    IVirtualContext VirtualContext);