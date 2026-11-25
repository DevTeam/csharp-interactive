namespace Build.HostApi;

internal interface ITarget
{
    Task<int> RunAsync();
}
