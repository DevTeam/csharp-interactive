// ReSharper disable ClassNeverInstantiated.Global

namespace CSharpInteractive.Core;

using HostApi.Internal.Jdk;

internal class JdkSettings(IJdkEnvironment jdkEnvironment) : IJdkSettings
{
    public string JavaExecutablePath => jdkEnvironment.JavaPath;

    public string JavacExecutablePath => jdkEnvironment.JavacPath;

    public string JarExecutablePath => jdkEnvironment.JarPath;

    public string JavadocExecutablePath => jdkEnvironment.JavadocPath;

    public string JshellExecutablePath => jdkEnvironment.JshellPath;
}
