// ReSharper disable UnusedMember.Local
// ReSharper disable PartialTypeWithSinglePart

namespace CSharpInteractive.Tests.Integration.Core;

using JetBrains.TeamCity.ServiceMessages.Read;
using Pure.DI;

internal partial class TestComposition
{
    private static void Setup() =>
        DI.Setup(nameof(TestComposition))
            .Root<IFileSystem>("FileSystem", null, RootKinds.Static)
            .Root<IServiceMessageParser>("ServiceMessageParser", null, RootKinds.Static)
            .Bind<IFileSystem>().To<FileSystem>()
            .Bind<IServiceMessageParser>().To<ServiceMessageParser>();
}