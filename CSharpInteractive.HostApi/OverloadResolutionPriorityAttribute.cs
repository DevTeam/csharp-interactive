// ReSharper disable CheckNamespace
// ReSharper disable UnusedMember.Global

// Polyfill for the compiler-recognized attribute that is absent in netstandard2.0.
// The C# compiler detects it by its full name and uses it to rank overloads,
// so it has to live in exactly this namespace.
namespace System.Runtime.CompilerServices;

/// <summary>
/// Specifies the priority of a member in overload resolution:
/// in case of a tie the overload with the highest priority is selected.
/// </summary>
[AttributeUsage(AttributeTargets.Method | AttributeTargets.Constructor | AttributeTargets.Property, AllowMultiple = false, Inherited = false)]
internal sealed class OverloadResolutionPriorityAttribute : Attribute
{
    /// <summary>
    /// Creates an instance of the attribute.
    /// </summary>
    /// <param name="priority">The priority of the member, the higher the value, the higher the priority.</param>
    public OverloadResolutionPriorityAttribute(int priority) => Priority = priority;

    /// <summary>
    /// The priority of the member.
    /// </summary>
    public int Priority { get; }
}
