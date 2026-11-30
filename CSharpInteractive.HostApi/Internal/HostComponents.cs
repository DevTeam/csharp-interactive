// ReSharper disable ClassNeverInstantiated.Global

namespace HostApi.Internal;

using Cmd;
using Cake;
using Cmake;
using Docker;
using DotNet;
using Gh;
using Git;
using GitLab;
using Go;
using Jenkins;
using Jdk;
using Mvn;
using Node;
using Paket;
using Pwsh;
using Py;
using Rust;
using Unity;

internal record HostComponents(
    // Settings
    IDockerSettings DockerSettings,
    IDotNetSettings DotNetSettings,
    IGhSettings GhSettings,
    IGitSettings GitSettings,
    IGitLabSettings GitLabSettings,
    IGoSettings GoSettings,
    IJenkinsSettings JenkinsSettings,
    IJdkSettings JdkSettings,
    IMavenSettings MavenSettings,
    INodeSettings NodeSettings,
    IPythonSettings PythonSettings,
    IRustSettings RustSettings,
    IUnitySettings UnitySettings,
    ICmakeSettings CmakeSettings,
    ICakeSettings CakeSettings,
    IPowerShellSettings PowerShellSettings,
    IPaketSettings PaketSettings,
    // Command line context to register paths resolver
    IPathResolverContext PathResolverContext,
    // Command line context to resolver a path
    IVirtualContext VirtualContext);