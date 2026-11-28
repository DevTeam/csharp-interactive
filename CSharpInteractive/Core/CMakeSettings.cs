// ReSharper disable ClassNeverInstantiated.Global

namespace CSharpInteractive.Core;

using HostApi.Internal.Cmake;

internal class CMakeSettings(ICMakeEnvironment cMakeEnvironment) : ICmakeSettings
{
    public string CMakeExecutablePath => cMakeEnvironment.CMakePath;

    public string CTestExecutablePath => cMakeEnvironment.CTestPath;

    public string CPackExecutablePath => cMakeEnvironment.CPackPath;
}
