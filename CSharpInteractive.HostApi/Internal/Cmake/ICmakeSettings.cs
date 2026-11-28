namespace HostApi.Internal.Cmake;

internal interface ICmakeSettings
{
    string CMakeExecutablePath { get; }

    string CTestExecutablePath { get; }

    string CPackExecutablePath { get; }
}
