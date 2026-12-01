namespace CSharpInteractive.Core;

/// <summary>
/// Serializes every write to the standard streams, whatever channel produces it.
/// </summary>
/// <remarks>
/// The console output, the ANSI output and the TeamCity service messages used to take three different locks,
/// so a <c>##teamcity[...]</c> line could be split by a raw output line of a child process. All of them share
/// one gate now, and the gate is reentrant: a TeamCity writer calls back into the console to put its own line
/// on the stream while it already holds the gate.
/// </remarks>
internal interface IOutputGate
{
    /// <summary>
    /// Runs the write action while no other write can happen.
    /// </summary>
    /// <param name="write">The write action.</param>
    void Write(Action write);

    /// <summary>
    /// Runs the write function while no other write can happen.
    /// </summary>
    /// <typeparam name="T">The type of the result.</typeparam>
    /// <param name="write">The write function.</param>
    /// <returns>The result of the function.</returns>
    T Write<T>(Func<T> write);
}
