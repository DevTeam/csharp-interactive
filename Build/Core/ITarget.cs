namespace Build.Core;

internal interface ITarget<T>
{
    Task<T> RunAsync(CancellationToken cancellationToken);
}
