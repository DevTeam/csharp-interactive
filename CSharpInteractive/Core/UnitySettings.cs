// ReSharper disable ClassNeverInstantiated.Global

namespace CSharpInteractive.Core;

using HostApi.Internal.Unity;

internal class UnitySettings(IUnityEnvironment unityEnvironment) : IUnitySettings
{
    public string UnityExecutablePath => unityEnvironment.Path;
}
