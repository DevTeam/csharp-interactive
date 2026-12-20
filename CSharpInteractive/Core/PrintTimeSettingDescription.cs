// ReSharper disable ClassNeverInstantiated.Global

namespace CSharpInteractive.Core;

[ExcludeFromCodeCoverage]
internal class PrintTimeSettingDescription : ISettingDescription
{
    public bool IsVisible => true;

    public Type SettingType => typeof(PrintTime);

    public string Key => "time";

    public string Description => "Show the time of every submission";
}
