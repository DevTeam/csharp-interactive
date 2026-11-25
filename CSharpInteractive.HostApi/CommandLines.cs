// ReSharper disable InconsistentNaming
namespace HostApi;

[ExcludeFromCodeCoverage]
public partial record CommandLine: ICommandLine
{
    /// <summary>
    /// Appends an argument.
    /// </summary>
    /// <param name="command">The command to which an argument will be added.</param>
    /// <param name="arg">Argument to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static CommandLine operator +(CommandLine command, string arg) => command.AddArgs(arg);
    
    /// <summary>
    /// Removes an argument by its name.
    /// </summary>
    /// <param name="command">The command to which an argument will be removed.</param>
    /// <param name="arg">Argument to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static CommandLine operator -(CommandLine command, string arg) => command.RemoveArgs(arg);

    /// <summary>
    /// Appends arguments.
    /// </summary>
    /// <param name="command">The command to which arguments will be added.</param>
    /// <param name="args">Arguments to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>    
    public static CommandLine operator +(CommandLine command, IEnumerable<string> args) => command.AddArgs(args);

    /// <summary>
    /// Removes arguments by their name.
    /// </summary>
    /// <param name="command">The command to which arguments will be removed.</param>
    /// <param name="args">Arguments to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static CommandLine operator -(CommandLine command, IEnumerable<string> args) => command.RemoveArgs(args);
    
    /// <summary>
    /// Appends an environment variable.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be added.</param>
    /// <param name="var">Environment variable to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static CommandLine operator +(CommandLine command, (string name, string value) var) => command.AddVars(var);
    
    /// <summary>
    /// Removes environment variable by its name and value.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be removed.</param>
    /// <param name="var">Environment variable to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static CommandLine operator -(CommandLine command, (string name, string value) var) => command.RemoveVars(var);
    
    /// <summary>
    /// Appends environment variables.
    /// </summary>
    /// <param name="command">The command to which environment variables will be added.</param>
    /// <param name="vars">Environment variables to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static CommandLine operator +(CommandLine command, IEnumerable<(string name, string value)> vars) => command.AddVars(vars);
    
    /// <summary>
    /// Removes environment variables by their name and value.
    /// </summary>
    /// <param name="command">The command to which environment variables will be removed.</param>
    /// <param name="vars">environment variables to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static CommandLine operator -(CommandLine command, IEnumerable<(string name, string value)> vars) => command.RemoveVars(vars);
}

[ExcludeFromCodeCoverage]
public partial record DotNetCustom: ICommandLine
{
    /// <summary>
    /// Appends an argument.
    /// </summary>
    /// <param name="command">The command to which an argument will be added.</param>
    /// <param name="arg">Argument to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetCustom operator +(DotNetCustom command, string arg) => command.AddArgs(arg);
    
    /// <summary>
    /// Removes an argument by its name.
    /// </summary>
    /// <param name="command">The command to which an argument will be removed.</param>
    /// <param name="arg">Argument to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetCustom operator -(DotNetCustom command, string arg) => command.RemoveArgs(arg);

    /// <summary>
    /// Appends arguments.
    /// </summary>
    /// <param name="command">The command to which arguments will be added.</param>
    /// <param name="args">Arguments to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>    
    public static DotNetCustom operator +(DotNetCustom command, IEnumerable<string> args) => command.AddArgs(args);

    /// <summary>
    /// Removes arguments by their name.
    /// </summary>
    /// <param name="command">The command to which arguments will be removed.</param>
    /// <param name="args">Arguments to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetCustom operator -(DotNetCustom command, IEnumerable<string> args) => command.RemoveArgs(args);
    
    /// <summary>
    /// Appends an environment variable.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be added.</param>
    /// <param name="var">Environment variable to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetCustom operator +(DotNetCustom command, (string name, string value) var) => command.AddVars(var);
    
    /// <summary>
    /// Removes environment variable by its name and value.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be removed.</param>
    /// <param name="var">Environment variable to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetCustom operator -(DotNetCustom command, (string name, string value) var) => command.RemoveVars(var);
    
    /// <summary>
    /// Appends environment variables.
    /// </summary>
    /// <param name="command">The command to which environment variables will be added.</param>
    /// <param name="vars">Environment variables to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetCustom operator +(DotNetCustom command, IEnumerable<(string name, string value)> vars) => command.AddVars(vars);
    
    /// <summary>
    /// Removes environment variables by their name and value.
    /// </summary>
    /// <param name="command">The command to which environment variables will be removed.</param>
    /// <param name="vars">environment variables to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetCustom operator -(DotNetCustom command, IEnumerable<(string name, string value)> vars) => command.RemoveVars(vars);
}

[ExcludeFromCodeCoverage]
public partial record DotNet: ICommandLine
{
    /// <summary>
    /// Appends an argument.
    /// </summary>
    /// <param name="command">The command to which an argument will be added.</param>
    /// <param name="arg">Argument to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNet operator +(DotNet command, string arg) => command.AddArgs(arg);
    
    /// <summary>
    /// Removes an argument by its name.
    /// </summary>
    /// <param name="command">The command to which an argument will be removed.</param>
    /// <param name="arg">Argument to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNet operator -(DotNet command, string arg) => command.RemoveArgs(arg);

    /// <summary>
    /// Appends arguments.
    /// </summary>
    /// <param name="command">The command to which arguments will be added.</param>
    /// <param name="args">Arguments to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>    
    public static DotNet operator +(DotNet command, IEnumerable<string> args) => command.AddArgs(args);

    /// <summary>
    /// Removes arguments by their name.
    /// </summary>
    /// <param name="command">The command to which arguments will be removed.</param>
    /// <param name="args">Arguments to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNet operator -(DotNet command, IEnumerable<string> args) => command.RemoveArgs(args);
    
    /// <summary>
    /// Appends an environment variable.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be added.</param>
    /// <param name="var">Environment variable to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNet operator +(DotNet command, (string name, string value) var) => command.AddVars(var);
    
    /// <summary>
    /// Removes environment variable by its name and value.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be removed.</param>
    /// <param name="var">Environment variable to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNet operator -(DotNet command, (string name, string value) var) => command.RemoveVars(var);
    
    /// <summary>
    /// Appends environment variables.
    /// </summary>
    /// <param name="command">The command to which environment variables will be added.</param>
    /// <param name="vars">Environment variables to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNet operator +(DotNet command, IEnumerable<(string name, string value)> vars) => command.AddVars(vars);
    
    /// <summary>
    /// Removes environment variables by their name and value.
    /// </summary>
    /// <param name="command">The command to which environment variables will be removed.</param>
    /// <param name="vars">environment variables to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNet operator -(DotNet command, IEnumerable<(string name, string value)> vars) => command.RemoveVars(vars);
}

[ExcludeFromCodeCoverage]
public partial record DotNetExec: ICommandLine
{
    /// <summary>
    /// Appends an argument.
    /// </summary>
    /// <param name="command">The command to which an argument will be added.</param>
    /// <param name="arg">Argument to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetExec operator +(DotNetExec command, string arg) => command.AddArgs(arg);
    
    /// <summary>
    /// Removes an argument by its name.
    /// </summary>
    /// <param name="command">The command to which an argument will be removed.</param>
    /// <param name="arg">Argument to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetExec operator -(DotNetExec command, string arg) => command.RemoveArgs(arg);

    /// <summary>
    /// Appends arguments.
    /// </summary>
    /// <param name="command">The command to which arguments will be added.</param>
    /// <param name="args">Arguments to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>    
    public static DotNetExec operator +(DotNetExec command, IEnumerable<string> args) => command.AddArgs(args);

    /// <summary>
    /// Removes arguments by their name.
    /// </summary>
    /// <param name="command">The command to which arguments will be removed.</param>
    /// <param name="args">Arguments to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetExec operator -(DotNetExec command, IEnumerable<string> args) => command.RemoveArgs(args);
    
    /// <summary>
    /// Appends an environment variable.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be added.</param>
    /// <param name="var">Environment variable to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetExec operator +(DotNetExec command, (string name, string value) var) => command.AddVars(var);
    
    /// <summary>
    /// Removes environment variable by its name and value.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be removed.</param>
    /// <param name="var">Environment variable to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetExec operator -(DotNetExec command, (string name, string value) var) => command.RemoveVars(var);
    
    /// <summary>
    /// Appends environment variables.
    /// </summary>
    /// <param name="command">The command to which environment variables will be added.</param>
    /// <param name="vars">Environment variables to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetExec operator +(DotNetExec command, IEnumerable<(string name, string value)> vars) => command.AddVars(vars);
    
    /// <summary>
    /// Removes environment variables by their name and value.
    /// </summary>
    /// <param name="command">The command to which environment variables will be removed.</param>
    /// <param name="vars">environment variables to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetExec operator -(DotNetExec command, IEnumerable<(string name, string value)> vars) => command.RemoveVars(vars);
}

[ExcludeFromCodeCoverage]
public partial record DotNetAddPackage: ICommandLine
{
    /// <summary>
    /// Appends an argument.
    /// </summary>
    /// <param name="command">The command to which an argument will be added.</param>
    /// <param name="arg">Argument to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetAddPackage operator +(DotNetAddPackage command, string arg) => command.AddArgs(arg);
    
    /// <summary>
    /// Removes an argument by its name.
    /// </summary>
    /// <param name="command">The command to which an argument will be removed.</param>
    /// <param name="arg">Argument to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetAddPackage operator -(DotNetAddPackage command, string arg) => command.RemoveArgs(arg);

    /// <summary>
    /// Appends arguments.
    /// </summary>
    /// <param name="command">The command to which arguments will be added.</param>
    /// <param name="args">Arguments to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>    
    public static DotNetAddPackage operator +(DotNetAddPackage command, IEnumerable<string> args) => command.AddArgs(args);

    /// <summary>
    /// Removes arguments by their name.
    /// </summary>
    /// <param name="command">The command to which arguments will be removed.</param>
    /// <param name="args">Arguments to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetAddPackage operator -(DotNetAddPackage command, IEnumerable<string> args) => command.RemoveArgs(args);
    
    /// <summary>
    /// Appends an environment variable.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be added.</param>
    /// <param name="var">Environment variable to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetAddPackage operator +(DotNetAddPackage command, (string name, string value) var) => command.AddVars(var);
    
    /// <summary>
    /// Removes environment variable by its name and value.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be removed.</param>
    /// <param name="var">Environment variable to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetAddPackage operator -(DotNetAddPackage command, (string name, string value) var) => command.RemoveVars(var);
    
    /// <summary>
    /// Appends environment variables.
    /// </summary>
    /// <param name="command">The command to which environment variables will be added.</param>
    /// <param name="vars">Environment variables to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetAddPackage operator +(DotNetAddPackage command, IEnumerable<(string name, string value)> vars) => command.AddVars(vars);
    
    /// <summary>
    /// Removes environment variables by their name and value.
    /// </summary>
    /// <param name="command">The command to which environment variables will be removed.</param>
    /// <param name="vars">environment variables to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetAddPackage operator -(DotNetAddPackage command, IEnumerable<(string name, string value)> vars) => command.RemoveVars(vars);
}

[ExcludeFromCodeCoverage]
public partial record DotNetListPackage: ICommandLine
{
    /// <summary>
    /// Appends an argument.
    /// </summary>
    /// <param name="command">The command to which an argument will be added.</param>
    /// <param name="arg">Argument to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetListPackage operator +(DotNetListPackage command, string arg) => command.AddArgs(arg);
    
    /// <summary>
    /// Removes an argument by its name.
    /// </summary>
    /// <param name="command">The command to which an argument will be removed.</param>
    /// <param name="arg">Argument to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetListPackage operator -(DotNetListPackage command, string arg) => command.RemoveArgs(arg);

    /// <summary>
    /// Appends arguments.
    /// </summary>
    /// <param name="command">The command to which arguments will be added.</param>
    /// <param name="args">Arguments to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>    
    public static DotNetListPackage operator +(DotNetListPackage command, IEnumerable<string> args) => command.AddArgs(args);

    /// <summary>
    /// Removes arguments by their name.
    /// </summary>
    /// <param name="command">The command to which arguments will be removed.</param>
    /// <param name="args">Arguments to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetListPackage operator -(DotNetListPackage command, IEnumerable<string> args) => command.RemoveArgs(args);
    
    /// <summary>
    /// Appends an environment variable.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be added.</param>
    /// <param name="var">Environment variable to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetListPackage operator +(DotNetListPackage command, (string name, string value) var) => command.AddVars(var);
    
    /// <summary>
    /// Removes environment variable by its name and value.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be removed.</param>
    /// <param name="var">Environment variable to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetListPackage operator -(DotNetListPackage command, (string name, string value) var) => command.RemoveVars(var);
    
    /// <summary>
    /// Appends environment variables.
    /// </summary>
    /// <param name="command">The command to which environment variables will be added.</param>
    /// <param name="vars">Environment variables to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetListPackage operator +(DotNetListPackage command, IEnumerable<(string name, string value)> vars) => command.AddVars(vars);
    
    /// <summary>
    /// Removes environment variables by their name and value.
    /// </summary>
    /// <param name="command">The command to which environment variables will be removed.</param>
    /// <param name="vars">environment variables to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetListPackage operator -(DotNetListPackage command, IEnumerable<(string name, string value)> vars) => command.RemoveVars(vars);
}

[ExcludeFromCodeCoverage]
public partial record DotNetRemovePackage: ICommandLine
{
    /// <summary>
    /// Appends an argument.
    /// </summary>
    /// <param name="command">The command to which an argument will be added.</param>
    /// <param name="arg">Argument to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetRemovePackage operator +(DotNetRemovePackage command, string arg) => command.AddArgs(arg);
    
    /// <summary>
    /// Removes an argument by its name.
    /// </summary>
    /// <param name="command">The command to which an argument will be removed.</param>
    /// <param name="arg">Argument to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetRemovePackage operator -(DotNetRemovePackage command, string arg) => command.RemoveArgs(arg);

    /// <summary>
    /// Appends arguments.
    /// </summary>
    /// <param name="command">The command to which arguments will be added.</param>
    /// <param name="args">Arguments to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>    
    public static DotNetRemovePackage operator +(DotNetRemovePackage command, IEnumerable<string> args) => command.AddArgs(args);

    /// <summary>
    /// Removes arguments by their name.
    /// </summary>
    /// <param name="command">The command to which arguments will be removed.</param>
    /// <param name="args">Arguments to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetRemovePackage operator -(DotNetRemovePackage command, IEnumerable<string> args) => command.RemoveArgs(args);
    
    /// <summary>
    /// Appends an environment variable.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be added.</param>
    /// <param name="var">Environment variable to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetRemovePackage operator +(DotNetRemovePackage command, (string name, string value) var) => command.AddVars(var);
    
    /// <summary>
    /// Removes environment variable by its name and value.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be removed.</param>
    /// <param name="var">Environment variable to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetRemovePackage operator -(DotNetRemovePackage command, (string name, string value) var) => command.RemoveVars(var);
    
    /// <summary>
    /// Appends environment variables.
    /// </summary>
    /// <param name="command">The command to which environment variables will be added.</param>
    /// <param name="vars">Environment variables to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetRemovePackage operator +(DotNetRemovePackage command, IEnumerable<(string name, string value)> vars) => command.AddVars(vars);
    
    /// <summary>
    /// Removes environment variables by their name and value.
    /// </summary>
    /// <param name="command">The command to which environment variables will be removed.</param>
    /// <param name="vars">environment variables to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetRemovePackage operator -(DotNetRemovePackage command, IEnumerable<(string name, string value)> vars) => command.RemoveVars(vars);
}

[ExcludeFromCodeCoverage]
public partial record DotNetAddReference: ICommandLine
{
    /// <summary>
    /// Appends an argument.
    /// </summary>
    /// <param name="command">The command to which an argument will be added.</param>
    /// <param name="arg">Argument to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetAddReference operator +(DotNetAddReference command, string arg) => command.AddArgs(arg);
    
    /// <summary>
    /// Removes an argument by its name.
    /// </summary>
    /// <param name="command">The command to which an argument will be removed.</param>
    /// <param name="arg">Argument to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetAddReference operator -(DotNetAddReference command, string arg) => command.RemoveArgs(arg);

    /// <summary>
    /// Appends arguments.
    /// </summary>
    /// <param name="command">The command to which arguments will be added.</param>
    /// <param name="args">Arguments to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>    
    public static DotNetAddReference operator +(DotNetAddReference command, IEnumerable<string> args) => command.AddArgs(args);

    /// <summary>
    /// Removes arguments by their name.
    /// </summary>
    /// <param name="command">The command to which arguments will be removed.</param>
    /// <param name="args">Arguments to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetAddReference operator -(DotNetAddReference command, IEnumerable<string> args) => command.RemoveArgs(args);
    
    /// <summary>
    /// Appends an environment variable.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be added.</param>
    /// <param name="var">Environment variable to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetAddReference operator +(DotNetAddReference command, (string name, string value) var) => command.AddVars(var);
    
    /// <summary>
    /// Removes environment variable by its name and value.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be removed.</param>
    /// <param name="var">Environment variable to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetAddReference operator -(DotNetAddReference command, (string name, string value) var) => command.RemoveVars(var);
    
    /// <summary>
    /// Appends environment variables.
    /// </summary>
    /// <param name="command">The command to which environment variables will be added.</param>
    /// <param name="vars">Environment variables to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetAddReference operator +(DotNetAddReference command, IEnumerable<(string name, string value)> vars) => command.AddVars(vars);
    
    /// <summary>
    /// Removes environment variables by their name and value.
    /// </summary>
    /// <param name="command">The command to which environment variables will be removed.</param>
    /// <param name="vars">environment variables to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetAddReference operator -(DotNetAddReference command, IEnumerable<(string name, string value)> vars) => command.RemoveVars(vars);
}

[ExcludeFromCodeCoverage]
public partial record DotNetListReference: ICommandLine
{
    /// <summary>
    /// Appends an argument.
    /// </summary>
    /// <param name="command">The command to which an argument will be added.</param>
    /// <param name="arg">Argument to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetListReference operator +(DotNetListReference command, string arg) => command.AddArgs(arg);
    
    /// <summary>
    /// Removes an argument by its name.
    /// </summary>
    /// <param name="command">The command to which an argument will be removed.</param>
    /// <param name="arg">Argument to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetListReference operator -(DotNetListReference command, string arg) => command.RemoveArgs(arg);

    /// <summary>
    /// Appends arguments.
    /// </summary>
    /// <param name="command">The command to which arguments will be added.</param>
    /// <param name="args">Arguments to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>    
    public static DotNetListReference operator +(DotNetListReference command, IEnumerable<string> args) => command.AddArgs(args);

    /// <summary>
    /// Removes arguments by their name.
    /// </summary>
    /// <param name="command">The command to which arguments will be removed.</param>
    /// <param name="args">Arguments to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetListReference operator -(DotNetListReference command, IEnumerable<string> args) => command.RemoveArgs(args);
    
    /// <summary>
    /// Appends an environment variable.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be added.</param>
    /// <param name="var">Environment variable to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetListReference operator +(DotNetListReference command, (string name, string value) var) => command.AddVars(var);
    
    /// <summary>
    /// Removes environment variable by its name and value.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be removed.</param>
    /// <param name="var">Environment variable to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetListReference operator -(DotNetListReference command, (string name, string value) var) => command.RemoveVars(var);
    
    /// <summary>
    /// Appends environment variables.
    /// </summary>
    /// <param name="command">The command to which environment variables will be added.</param>
    /// <param name="vars">Environment variables to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetListReference operator +(DotNetListReference command, IEnumerable<(string name, string value)> vars) => command.AddVars(vars);
    
    /// <summary>
    /// Removes environment variables by their name and value.
    /// </summary>
    /// <param name="command">The command to which environment variables will be removed.</param>
    /// <param name="vars">environment variables to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetListReference operator -(DotNetListReference command, IEnumerable<(string name, string value)> vars) => command.RemoveVars(vars);
}

[ExcludeFromCodeCoverage]
public partial record DotNetRemoveReference: ICommandLine
{
    /// <summary>
    /// Appends an argument.
    /// </summary>
    /// <param name="command">The command to which an argument will be added.</param>
    /// <param name="arg">Argument to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetRemoveReference operator +(DotNetRemoveReference command, string arg) => command.AddArgs(arg);
    
    /// <summary>
    /// Removes an argument by its name.
    /// </summary>
    /// <param name="command">The command to which an argument will be removed.</param>
    /// <param name="arg">Argument to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetRemoveReference operator -(DotNetRemoveReference command, string arg) => command.RemoveArgs(arg);

    /// <summary>
    /// Appends arguments.
    /// </summary>
    /// <param name="command">The command to which arguments will be added.</param>
    /// <param name="args">Arguments to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>    
    public static DotNetRemoveReference operator +(DotNetRemoveReference command, IEnumerable<string> args) => command.AddArgs(args);

    /// <summary>
    /// Removes arguments by their name.
    /// </summary>
    /// <param name="command">The command to which arguments will be removed.</param>
    /// <param name="args">Arguments to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetRemoveReference operator -(DotNetRemoveReference command, IEnumerable<string> args) => command.RemoveArgs(args);
    
    /// <summary>
    /// Appends an environment variable.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be added.</param>
    /// <param name="var">Environment variable to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetRemoveReference operator +(DotNetRemoveReference command, (string name, string value) var) => command.AddVars(var);
    
    /// <summary>
    /// Removes environment variable by its name and value.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be removed.</param>
    /// <param name="var">Environment variable to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetRemoveReference operator -(DotNetRemoveReference command, (string name, string value) var) => command.RemoveVars(var);
    
    /// <summary>
    /// Appends environment variables.
    /// </summary>
    /// <param name="command">The command to which environment variables will be added.</param>
    /// <param name="vars">Environment variables to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetRemoveReference operator +(DotNetRemoveReference command, IEnumerable<(string name, string value)> vars) => command.AddVars(vars);
    
    /// <summary>
    /// Removes environment variables by their name and value.
    /// </summary>
    /// <param name="command">The command to which environment variables will be removed.</param>
    /// <param name="vars">environment variables to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetRemoveReference operator -(DotNetRemoveReference command, IEnumerable<(string name, string value)> vars) => command.RemoveVars(vars);
}

[ExcludeFromCodeCoverage]
public partial record DotNetBuild: ICommandLine
{
    /// <summary>
    /// Appends an argument.
    /// </summary>
    /// <param name="command">The command to which an argument will be added.</param>
    /// <param name="arg">Argument to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetBuild operator +(DotNetBuild command, string arg) => command.AddArgs(arg);
    
    /// <summary>
    /// Removes an argument by its name.
    /// </summary>
    /// <param name="command">The command to which an argument will be removed.</param>
    /// <param name="arg">Argument to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetBuild operator -(DotNetBuild command, string arg) => command.RemoveArgs(arg);

    /// <summary>
    /// Appends arguments.
    /// </summary>
    /// <param name="command">The command to which arguments will be added.</param>
    /// <param name="args">Arguments to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>    
    public static DotNetBuild operator +(DotNetBuild command, IEnumerable<string> args) => command.AddArgs(args);

    /// <summary>
    /// Removes arguments by their name.
    /// </summary>
    /// <param name="command">The command to which arguments will be removed.</param>
    /// <param name="args">Arguments to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetBuild operator -(DotNetBuild command, IEnumerable<string> args) => command.RemoveArgs(args);
    
    /// <summary>
    /// Appends an environment variable.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be added.</param>
    /// <param name="var">Environment variable to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetBuild operator +(DotNetBuild command, (string name, string value) var) => command.AddVars(var);
    
    /// <summary>
    /// Removes environment variable by its name and value.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be removed.</param>
    /// <param name="var">Environment variable to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetBuild operator -(DotNetBuild command, (string name, string value) var) => command.RemoveVars(var);
    
    /// <summary>
    /// Appends environment variables.
    /// </summary>
    /// <param name="command">The command to which environment variables will be added.</param>
    /// <param name="vars">Environment variables to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetBuild operator +(DotNetBuild command, IEnumerable<(string name, string value)> vars) => command.AddVars(vars);
    
    /// <summary>
    /// Removes environment variables by their name and value.
    /// </summary>
    /// <param name="command">The command to which environment variables will be removed.</param>
    /// <param name="vars">environment variables to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetBuild operator -(DotNetBuild command, IEnumerable<(string name, string value)> vars) => command.RemoveVars(vars);
}

[ExcludeFromCodeCoverage]
public partial record DotNetBuildServerShutdown: ICommandLine
{
    /// <summary>
    /// Appends an argument.
    /// </summary>
    /// <param name="command">The command to which an argument will be added.</param>
    /// <param name="arg">Argument to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetBuildServerShutdown operator +(DotNetBuildServerShutdown command, string arg) => command.AddArgs(arg);
    
    /// <summary>
    /// Removes an argument by its name.
    /// </summary>
    /// <param name="command">The command to which an argument will be removed.</param>
    /// <param name="arg">Argument to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetBuildServerShutdown operator -(DotNetBuildServerShutdown command, string arg) => command.RemoveArgs(arg);

    /// <summary>
    /// Appends arguments.
    /// </summary>
    /// <param name="command">The command to which arguments will be added.</param>
    /// <param name="args">Arguments to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>    
    public static DotNetBuildServerShutdown operator +(DotNetBuildServerShutdown command, IEnumerable<string> args) => command.AddArgs(args);

    /// <summary>
    /// Removes arguments by their name.
    /// </summary>
    /// <param name="command">The command to which arguments will be removed.</param>
    /// <param name="args">Arguments to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetBuildServerShutdown operator -(DotNetBuildServerShutdown command, IEnumerable<string> args) => command.RemoveArgs(args);
    
    /// <summary>
    /// Appends an environment variable.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be added.</param>
    /// <param name="var">Environment variable to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetBuildServerShutdown operator +(DotNetBuildServerShutdown command, (string name, string value) var) => command.AddVars(var);
    
    /// <summary>
    /// Removes environment variable by its name and value.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be removed.</param>
    /// <param name="var">Environment variable to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetBuildServerShutdown operator -(DotNetBuildServerShutdown command, (string name, string value) var) => command.RemoveVars(var);
    
    /// <summary>
    /// Appends environment variables.
    /// </summary>
    /// <param name="command">The command to which environment variables will be added.</param>
    /// <param name="vars">Environment variables to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetBuildServerShutdown operator +(DotNetBuildServerShutdown command, IEnumerable<(string name, string value)> vars) => command.AddVars(vars);
    
    /// <summary>
    /// Removes environment variables by their name and value.
    /// </summary>
    /// <param name="command">The command to which environment variables will be removed.</param>
    /// <param name="vars">environment variables to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetBuildServerShutdown operator -(DotNetBuildServerShutdown command, IEnumerable<(string name, string value)> vars) => command.RemoveVars(vars);
}

[ExcludeFromCodeCoverage]
public partial record DotNetClean: ICommandLine
{
    /// <summary>
    /// Appends an argument.
    /// </summary>
    /// <param name="command">The command to which an argument will be added.</param>
    /// <param name="arg">Argument to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetClean operator +(DotNetClean command, string arg) => command.AddArgs(arg);
    
    /// <summary>
    /// Removes an argument by its name.
    /// </summary>
    /// <param name="command">The command to which an argument will be removed.</param>
    /// <param name="arg">Argument to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetClean operator -(DotNetClean command, string arg) => command.RemoveArgs(arg);

    /// <summary>
    /// Appends arguments.
    /// </summary>
    /// <param name="command">The command to which arguments will be added.</param>
    /// <param name="args">Arguments to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>    
    public static DotNetClean operator +(DotNetClean command, IEnumerable<string> args) => command.AddArgs(args);

    /// <summary>
    /// Removes arguments by their name.
    /// </summary>
    /// <param name="command">The command to which arguments will be removed.</param>
    /// <param name="args">Arguments to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetClean operator -(DotNetClean command, IEnumerable<string> args) => command.RemoveArgs(args);
    
    /// <summary>
    /// Appends an environment variable.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be added.</param>
    /// <param name="var">Environment variable to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetClean operator +(DotNetClean command, (string name, string value) var) => command.AddVars(var);
    
    /// <summary>
    /// Removes environment variable by its name and value.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be removed.</param>
    /// <param name="var">Environment variable to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetClean operator -(DotNetClean command, (string name, string value) var) => command.RemoveVars(var);
    
    /// <summary>
    /// Appends environment variables.
    /// </summary>
    /// <param name="command">The command to which environment variables will be added.</param>
    /// <param name="vars">Environment variables to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetClean operator +(DotNetClean command, IEnumerable<(string name, string value)> vars) => command.AddVars(vars);
    
    /// <summary>
    /// Removes environment variables by their name and value.
    /// </summary>
    /// <param name="command">The command to which environment variables will be removed.</param>
    /// <param name="vars">environment variables to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetClean operator -(DotNetClean command, IEnumerable<(string name, string value)> vars) => command.RemoveVars(vars);
}

[ExcludeFromCodeCoverage]
public partial record DotNetDevCertsHttps: ICommandLine
{
    /// <summary>
    /// Appends an argument.
    /// </summary>
    /// <param name="command">The command to which an argument will be added.</param>
    /// <param name="arg">Argument to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetDevCertsHttps operator +(DotNetDevCertsHttps command, string arg) => command.AddArgs(arg);
    
    /// <summary>
    /// Removes an argument by its name.
    /// </summary>
    /// <param name="command">The command to which an argument will be removed.</param>
    /// <param name="arg">Argument to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetDevCertsHttps operator -(DotNetDevCertsHttps command, string arg) => command.RemoveArgs(arg);

    /// <summary>
    /// Appends arguments.
    /// </summary>
    /// <param name="command">The command to which arguments will be added.</param>
    /// <param name="args">Arguments to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>    
    public static DotNetDevCertsHttps operator +(DotNetDevCertsHttps command, IEnumerable<string> args) => command.AddArgs(args);

    /// <summary>
    /// Removes arguments by their name.
    /// </summary>
    /// <param name="command">The command to which arguments will be removed.</param>
    /// <param name="args">Arguments to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetDevCertsHttps operator -(DotNetDevCertsHttps command, IEnumerable<string> args) => command.RemoveArgs(args);
    
    /// <summary>
    /// Appends an environment variable.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be added.</param>
    /// <param name="var">Environment variable to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetDevCertsHttps operator +(DotNetDevCertsHttps command, (string name, string value) var) => command.AddVars(var);
    
    /// <summary>
    /// Removes environment variable by its name and value.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be removed.</param>
    /// <param name="var">Environment variable to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetDevCertsHttps operator -(DotNetDevCertsHttps command, (string name, string value) var) => command.RemoveVars(var);
    
    /// <summary>
    /// Appends environment variables.
    /// </summary>
    /// <param name="command">The command to which environment variables will be added.</param>
    /// <param name="vars">Environment variables to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetDevCertsHttps operator +(DotNetDevCertsHttps command, IEnumerable<(string name, string value)> vars) => command.AddVars(vars);
    
    /// <summary>
    /// Removes environment variables by their name and value.
    /// </summary>
    /// <param name="command">The command to which environment variables will be removed.</param>
    /// <param name="vars">environment variables to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetDevCertsHttps operator -(DotNetDevCertsHttps command, IEnumerable<(string name, string value)> vars) => command.RemoveVars(vars);
}

[ExcludeFromCodeCoverage]
public partial record DotNetFormat: ICommandLine
{
    /// <summary>
    /// Appends an argument.
    /// </summary>
    /// <param name="command">The command to which an argument will be added.</param>
    /// <param name="arg">Argument to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetFormat operator +(DotNetFormat command, string arg) => command.AddArgs(arg);
    
    /// <summary>
    /// Removes an argument by its name.
    /// </summary>
    /// <param name="command">The command to which an argument will be removed.</param>
    /// <param name="arg">Argument to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetFormat operator -(DotNetFormat command, string arg) => command.RemoveArgs(arg);

    /// <summary>
    /// Appends arguments.
    /// </summary>
    /// <param name="command">The command to which arguments will be added.</param>
    /// <param name="args">Arguments to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>    
    public static DotNetFormat operator +(DotNetFormat command, IEnumerable<string> args) => command.AddArgs(args);

    /// <summary>
    /// Removes arguments by their name.
    /// </summary>
    /// <param name="command">The command to which arguments will be removed.</param>
    /// <param name="args">Arguments to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetFormat operator -(DotNetFormat command, IEnumerable<string> args) => command.RemoveArgs(args);
    
    /// <summary>
    /// Appends an environment variable.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be added.</param>
    /// <param name="var">Environment variable to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetFormat operator +(DotNetFormat command, (string name, string value) var) => command.AddVars(var);
    
    /// <summary>
    /// Removes environment variable by its name and value.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be removed.</param>
    /// <param name="var">Environment variable to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetFormat operator -(DotNetFormat command, (string name, string value) var) => command.RemoveVars(var);
    
    /// <summary>
    /// Appends environment variables.
    /// </summary>
    /// <param name="command">The command to which environment variables will be added.</param>
    /// <param name="vars">Environment variables to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetFormat operator +(DotNetFormat command, IEnumerable<(string name, string value)> vars) => command.AddVars(vars);
    
    /// <summary>
    /// Removes environment variables by their name and value.
    /// </summary>
    /// <param name="command">The command to which environment variables will be removed.</param>
    /// <param name="vars">environment variables to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetFormat operator -(DotNetFormat command, IEnumerable<(string name, string value)> vars) => command.RemoveVars(vars);
}

[ExcludeFromCodeCoverage]
public partial record DotNetFormatStyle: ICommandLine
{
    /// <summary>
    /// Appends an argument.
    /// </summary>
    /// <param name="command">The command to which an argument will be added.</param>
    /// <param name="arg">Argument to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetFormatStyle operator +(DotNetFormatStyle command, string arg) => command.AddArgs(arg);
    
    /// <summary>
    /// Removes an argument by its name.
    /// </summary>
    /// <param name="command">The command to which an argument will be removed.</param>
    /// <param name="arg">Argument to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetFormatStyle operator -(DotNetFormatStyle command, string arg) => command.RemoveArgs(arg);

    /// <summary>
    /// Appends arguments.
    /// </summary>
    /// <param name="command">The command to which arguments will be added.</param>
    /// <param name="args">Arguments to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>    
    public static DotNetFormatStyle operator +(DotNetFormatStyle command, IEnumerable<string> args) => command.AddArgs(args);

    /// <summary>
    /// Removes arguments by their name.
    /// </summary>
    /// <param name="command">The command to which arguments will be removed.</param>
    /// <param name="args">Arguments to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetFormatStyle operator -(DotNetFormatStyle command, IEnumerable<string> args) => command.RemoveArgs(args);
    
    /// <summary>
    /// Appends an environment variable.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be added.</param>
    /// <param name="var">Environment variable to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetFormatStyle operator +(DotNetFormatStyle command, (string name, string value) var) => command.AddVars(var);
    
    /// <summary>
    /// Removes environment variable by its name and value.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be removed.</param>
    /// <param name="var">Environment variable to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetFormatStyle operator -(DotNetFormatStyle command, (string name, string value) var) => command.RemoveVars(var);
    
    /// <summary>
    /// Appends environment variables.
    /// </summary>
    /// <param name="command">The command to which environment variables will be added.</param>
    /// <param name="vars">Environment variables to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetFormatStyle operator +(DotNetFormatStyle command, IEnumerable<(string name, string value)> vars) => command.AddVars(vars);
    
    /// <summary>
    /// Removes environment variables by their name and value.
    /// </summary>
    /// <param name="command">The command to which environment variables will be removed.</param>
    /// <param name="vars">environment variables to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetFormatStyle operator -(DotNetFormatStyle command, IEnumerable<(string name, string value)> vars) => command.RemoveVars(vars);
}

[ExcludeFromCodeCoverage]
public partial record DotNetFormatAnalyzers: ICommandLine
{
    /// <summary>
    /// Appends an argument.
    /// </summary>
    /// <param name="command">The command to which an argument will be added.</param>
    /// <param name="arg">Argument to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetFormatAnalyzers operator +(DotNetFormatAnalyzers command, string arg) => command.AddArgs(arg);
    
    /// <summary>
    /// Removes an argument by its name.
    /// </summary>
    /// <param name="command">The command to which an argument will be removed.</param>
    /// <param name="arg">Argument to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetFormatAnalyzers operator -(DotNetFormatAnalyzers command, string arg) => command.RemoveArgs(arg);

    /// <summary>
    /// Appends arguments.
    /// </summary>
    /// <param name="command">The command to which arguments will be added.</param>
    /// <param name="args">Arguments to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>    
    public static DotNetFormatAnalyzers operator +(DotNetFormatAnalyzers command, IEnumerable<string> args) => command.AddArgs(args);

    /// <summary>
    /// Removes arguments by their name.
    /// </summary>
    /// <param name="command">The command to which arguments will be removed.</param>
    /// <param name="args">Arguments to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetFormatAnalyzers operator -(DotNetFormatAnalyzers command, IEnumerable<string> args) => command.RemoveArgs(args);
    
    /// <summary>
    /// Appends an environment variable.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be added.</param>
    /// <param name="var">Environment variable to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetFormatAnalyzers operator +(DotNetFormatAnalyzers command, (string name, string value) var) => command.AddVars(var);
    
    /// <summary>
    /// Removes environment variable by its name and value.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be removed.</param>
    /// <param name="var">Environment variable to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetFormatAnalyzers operator -(DotNetFormatAnalyzers command, (string name, string value) var) => command.RemoveVars(var);
    
    /// <summary>
    /// Appends environment variables.
    /// </summary>
    /// <param name="command">The command to which environment variables will be added.</param>
    /// <param name="vars">Environment variables to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetFormatAnalyzers operator +(DotNetFormatAnalyzers command, IEnumerable<(string name, string value)> vars) => command.AddVars(vars);
    
    /// <summary>
    /// Removes environment variables by their name and value.
    /// </summary>
    /// <param name="command">The command to which environment variables will be removed.</param>
    /// <param name="vars">environment variables to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetFormatAnalyzers operator -(DotNetFormatAnalyzers command, IEnumerable<(string name, string value)> vars) => command.RemoveVars(vars);
}

[ExcludeFromCodeCoverage]
public partial record DotNetFormatWhitespace: ICommandLine
{
    /// <summary>
    /// Appends an argument.
    /// </summary>
    /// <param name="command">The command to which an argument will be added.</param>
    /// <param name="arg">Argument to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetFormatWhitespace operator +(DotNetFormatWhitespace command, string arg) => command.AddArgs(arg);
    
    /// <summary>
    /// Removes an argument by its name.
    /// </summary>
    /// <param name="command">The command to which an argument will be removed.</param>
    /// <param name="arg">Argument to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetFormatWhitespace operator -(DotNetFormatWhitespace command, string arg) => command.RemoveArgs(arg);

    /// <summary>
    /// Appends arguments.
    /// </summary>
    /// <param name="command">The command to which arguments will be added.</param>
    /// <param name="args">Arguments to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>    
    public static DotNetFormatWhitespace operator +(DotNetFormatWhitespace command, IEnumerable<string> args) => command.AddArgs(args);

    /// <summary>
    /// Removes arguments by their name.
    /// </summary>
    /// <param name="command">The command to which arguments will be removed.</param>
    /// <param name="args">Arguments to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetFormatWhitespace operator -(DotNetFormatWhitespace command, IEnumerable<string> args) => command.RemoveArgs(args);
    
    /// <summary>
    /// Appends an environment variable.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be added.</param>
    /// <param name="var">Environment variable to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetFormatWhitespace operator +(DotNetFormatWhitespace command, (string name, string value) var) => command.AddVars(var);
    
    /// <summary>
    /// Removes environment variable by its name and value.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be removed.</param>
    /// <param name="var">Environment variable to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetFormatWhitespace operator -(DotNetFormatWhitespace command, (string name, string value) var) => command.RemoveVars(var);
    
    /// <summary>
    /// Appends environment variables.
    /// </summary>
    /// <param name="command">The command to which environment variables will be added.</param>
    /// <param name="vars">Environment variables to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetFormatWhitespace operator +(DotNetFormatWhitespace command, IEnumerable<(string name, string value)> vars) => command.AddVars(vars);
    
    /// <summary>
    /// Removes environment variables by their name and value.
    /// </summary>
    /// <param name="command">The command to which environment variables will be removed.</param>
    /// <param name="vars">environment variables to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetFormatWhitespace operator -(DotNetFormatWhitespace command, IEnumerable<(string name, string value)> vars) => command.RemoveVars(vars);
}

[ExcludeFromCodeCoverage]
public partial record MSBuild: ICommandLine
{
    /// <summary>
    /// Appends an argument.
    /// </summary>
    /// <param name="command">The command to which an argument will be added.</param>
    /// <param name="arg">Argument to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static MSBuild operator +(MSBuild command, string arg) => command.AddArgs(arg);
    
    /// <summary>
    /// Removes an argument by its name.
    /// </summary>
    /// <param name="command">The command to which an argument will be removed.</param>
    /// <param name="arg">Argument to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static MSBuild operator -(MSBuild command, string arg) => command.RemoveArgs(arg);

    /// <summary>
    /// Appends arguments.
    /// </summary>
    /// <param name="command">The command to which arguments will be added.</param>
    /// <param name="args">Arguments to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>    
    public static MSBuild operator +(MSBuild command, IEnumerable<string> args) => command.AddArgs(args);

    /// <summary>
    /// Removes arguments by their name.
    /// </summary>
    /// <param name="command">The command to which arguments will be removed.</param>
    /// <param name="args">Arguments to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static MSBuild operator -(MSBuild command, IEnumerable<string> args) => command.RemoveArgs(args);
    
    /// <summary>
    /// Appends an environment variable.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be added.</param>
    /// <param name="var">Environment variable to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static MSBuild operator +(MSBuild command, (string name, string value) var) => command.AddVars(var);
    
    /// <summary>
    /// Removes environment variable by its name and value.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be removed.</param>
    /// <param name="var">Environment variable to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static MSBuild operator -(MSBuild command, (string name, string value) var) => command.RemoveVars(var);
    
    /// <summary>
    /// Appends environment variables.
    /// </summary>
    /// <param name="command">The command to which environment variables will be added.</param>
    /// <param name="vars">Environment variables to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static MSBuild operator +(MSBuild command, IEnumerable<(string name, string value)> vars) => command.AddVars(vars);
    
    /// <summary>
    /// Removes environment variables by their name and value.
    /// </summary>
    /// <param name="command">The command to which environment variables will be removed.</param>
    /// <param name="vars">environment variables to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static MSBuild operator -(MSBuild command, IEnumerable<(string name, string value)> vars) => command.RemoveVars(vars);
}

[ExcludeFromCodeCoverage]
public partial record DotNetNew: ICommandLine
{
    /// <summary>
    /// Appends an argument.
    /// </summary>
    /// <param name="command">The command to which an argument will be added.</param>
    /// <param name="arg">Argument to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetNew operator +(DotNetNew command, string arg) => command.AddArgs(arg);
    
    /// <summary>
    /// Removes an argument by its name.
    /// </summary>
    /// <param name="command">The command to which an argument will be removed.</param>
    /// <param name="arg">Argument to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetNew operator -(DotNetNew command, string arg) => command.RemoveArgs(arg);

    /// <summary>
    /// Appends arguments.
    /// </summary>
    /// <param name="command">The command to which arguments will be added.</param>
    /// <param name="args">Arguments to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>    
    public static DotNetNew operator +(DotNetNew command, IEnumerable<string> args) => command.AddArgs(args);

    /// <summary>
    /// Removes arguments by their name.
    /// </summary>
    /// <param name="command">The command to which arguments will be removed.</param>
    /// <param name="args">Arguments to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetNew operator -(DotNetNew command, IEnumerable<string> args) => command.RemoveArgs(args);
    
    /// <summary>
    /// Appends an environment variable.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be added.</param>
    /// <param name="var">Environment variable to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetNew operator +(DotNetNew command, (string name, string value) var) => command.AddVars(var);
    
    /// <summary>
    /// Removes environment variable by its name and value.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be removed.</param>
    /// <param name="var">Environment variable to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetNew operator -(DotNetNew command, (string name, string value) var) => command.RemoveVars(var);
    
    /// <summary>
    /// Appends environment variables.
    /// </summary>
    /// <param name="command">The command to which environment variables will be added.</param>
    /// <param name="vars">Environment variables to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetNew operator +(DotNetNew command, IEnumerable<(string name, string value)> vars) => command.AddVars(vars);
    
    /// <summary>
    /// Removes environment variables by their name and value.
    /// </summary>
    /// <param name="command">The command to which environment variables will be removed.</param>
    /// <param name="vars">environment variables to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetNew operator -(DotNetNew command, IEnumerable<(string name, string value)> vars) => command.RemoveVars(vars);
}

[ExcludeFromCodeCoverage]
public partial record DotNetNewList: ICommandLine
{
    /// <summary>
    /// Appends an argument.
    /// </summary>
    /// <param name="command">The command to which an argument will be added.</param>
    /// <param name="arg">Argument to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetNewList operator +(DotNetNewList command, string arg) => command.AddArgs(arg);
    
    /// <summary>
    /// Removes an argument by its name.
    /// </summary>
    /// <param name="command">The command to which an argument will be removed.</param>
    /// <param name="arg">Argument to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetNewList operator -(DotNetNewList command, string arg) => command.RemoveArgs(arg);

    /// <summary>
    /// Appends arguments.
    /// </summary>
    /// <param name="command">The command to which arguments will be added.</param>
    /// <param name="args">Arguments to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>    
    public static DotNetNewList operator +(DotNetNewList command, IEnumerable<string> args) => command.AddArgs(args);

    /// <summary>
    /// Removes arguments by their name.
    /// </summary>
    /// <param name="command">The command to which arguments will be removed.</param>
    /// <param name="args">Arguments to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetNewList operator -(DotNetNewList command, IEnumerable<string> args) => command.RemoveArgs(args);
    
    /// <summary>
    /// Appends an environment variable.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be added.</param>
    /// <param name="var">Environment variable to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetNewList operator +(DotNetNewList command, (string name, string value) var) => command.AddVars(var);
    
    /// <summary>
    /// Removes environment variable by its name and value.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be removed.</param>
    /// <param name="var">Environment variable to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetNewList operator -(DotNetNewList command, (string name, string value) var) => command.RemoveVars(var);
    
    /// <summary>
    /// Appends environment variables.
    /// </summary>
    /// <param name="command">The command to which environment variables will be added.</param>
    /// <param name="vars">Environment variables to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetNewList operator +(DotNetNewList command, IEnumerable<(string name, string value)> vars) => command.AddVars(vars);
    
    /// <summary>
    /// Removes environment variables by their name and value.
    /// </summary>
    /// <param name="command">The command to which environment variables will be removed.</param>
    /// <param name="vars">environment variables to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetNewList operator -(DotNetNewList command, IEnumerable<(string name, string value)> vars) => command.RemoveVars(vars);
}

[ExcludeFromCodeCoverage]
public partial record DotNetNewSearch: ICommandLine
{
    /// <summary>
    /// Appends an argument.
    /// </summary>
    /// <param name="command">The command to which an argument will be added.</param>
    /// <param name="arg">Argument to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetNewSearch operator +(DotNetNewSearch command, string arg) => command.AddArgs(arg);
    
    /// <summary>
    /// Removes an argument by its name.
    /// </summary>
    /// <param name="command">The command to which an argument will be removed.</param>
    /// <param name="arg">Argument to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetNewSearch operator -(DotNetNewSearch command, string arg) => command.RemoveArgs(arg);

    /// <summary>
    /// Appends arguments.
    /// </summary>
    /// <param name="command">The command to which arguments will be added.</param>
    /// <param name="args">Arguments to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>    
    public static DotNetNewSearch operator +(DotNetNewSearch command, IEnumerable<string> args) => command.AddArgs(args);

    /// <summary>
    /// Removes arguments by their name.
    /// </summary>
    /// <param name="command">The command to which arguments will be removed.</param>
    /// <param name="args">Arguments to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetNewSearch operator -(DotNetNewSearch command, IEnumerable<string> args) => command.RemoveArgs(args);
    
    /// <summary>
    /// Appends an environment variable.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be added.</param>
    /// <param name="var">Environment variable to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetNewSearch operator +(DotNetNewSearch command, (string name, string value) var) => command.AddVars(var);
    
    /// <summary>
    /// Removes environment variable by its name and value.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be removed.</param>
    /// <param name="var">Environment variable to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetNewSearch operator -(DotNetNewSearch command, (string name, string value) var) => command.RemoveVars(var);
    
    /// <summary>
    /// Appends environment variables.
    /// </summary>
    /// <param name="command">The command to which environment variables will be added.</param>
    /// <param name="vars">Environment variables to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetNewSearch operator +(DotNetNewSearch command, IEnumerable<(string name, string value)> vars) => command.AddVars(vars);
    
    /// <summary>
    /// Removes environment variables by their name and value.
    /// </summary>
    /// <param name="command">The command to which environment variables will be removed.</param>
    /// <param name="vars">environment variables to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetNewSearch operator -(DotNetNewSearch command, IEnumerable<(string name, string value)> vars) => command.RemoveVars(vars);
}

[ExcludeFromCodeCoverage]
public partial record DotNetNewDetails: ICommandLine
{
    /// <summary>
    /// Appends an argument.
    /// </summary>
    /// <param name="command">The command to which an argument will be added.</param>
    /// <param name="arg">Argument to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetNewDetails operator +(DotNetNewDetails command, string arg) => command.AddArgs(arg);
    
    /// <summary>
    /// Removes an argument by its name.
    /// </summary>
    /// <param name="command">The command to which an argument will be removed.</param>
    /// <param name="arg">Argument to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetNewDetails operator -(DotNetNewDetails command, string arg) => command.RemoveArgs(arg);

    /// <summary>
    /// Appends arguments.
    /// </summary>
    /// <param name="command">The command to which arguments will be added.</param>
    /// <param name="args">Arguments to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>    
    public static DotNetNewDetails operator +(DotNetNewDetails command, IEnumerable<string> args) => command.AddArgs(args);

    /// <summary>
    /// Removes arguments by their name.
    /// </summary>
    /// <param name="command">The command to which arguments will be removed.</param>
    /// <param name="args">Arguments to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetNewDetails operator -(DotNetNewDetails command, IEnumerable<string> args) => command.RemoveArgs(args);
    
    /// <summary>
    /// Appends an environment variable.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be added.</param>
    /// <param name="var">Environment variable to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetNewDetails operator +(DotNetNewDetails command, (string name, string value) var) => command.AddVars(var);
    
    /// <summary>
    /// Removes environment variable by its name and value.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be removed.</param>
    /// <param name="var">Environment variable to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetNewDetails operator -(DotNetNewDetails command, (string name, string value) var) => command.RemoveVars(var);
    
    /// <summary>
    /// Appends environment variables.
    /// </summary>
    /// <param name="command">The command to which environment variables will be added.</param>
    /// <param name="vars">Environment variables to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetNewDetails operator +(DotNetNewDetails command, IEnumerable<(string name, string value)> vars) => command.AddVars(vars);
    
    /// <summary>
    /// Removes environment variables by their name and value.
    /// </summary>
    /// <param name="command">The command to which environment variables will be removed.</param>
    /// <param name="vars">environment variables to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetNewDetails operator -(DotNetNewDetails command, IEnumerable<(string name, string value)> vars) => command.RemoveVars(vars);
}

[ExcludeFromCodeCoverage]
public partial record DotNetNewInstall: ICommandLine
{
    /// <summary>
    /// Appends an argument.
    /// </summary>
    /// <param name="command">The command to which an argument will be added.</param>
    /// <param name="arg">Argument to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetNewInstall operator +(DotNetNewInstall command, string arg) => command.AddArgs(arg);
    
    /// <summary>
    /// Removes an argument by its name.
    /// </summary>
    /// <param name="command">The command to which an argument will be removed.</param>
    /// <param name="arg">Argument to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetNewInstall operator -(DotNetNewInstall command, string arg) => command.RemoveArgs(arg);

    /// <summary>
    /// Appends arguments.
    /// </summary>
    /// <param name="command">The command to which arguments will be added.</param>
    /// <param name="args">Arguments to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>    
    public static DotNetNewInstall operator +(DotNetNewInstall command, IEnumerable<string> args) => command.AddArgs(args);

    /// <summary>
    /// Removes arguments by their name.
    /// </summary>
    /// <param name="command">The command to which arguments will be removed.</param>
    /// <param name="args">Arguments to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetNewInstall operator -(DotNetNewInstall command, IEnumerable<string> args) => command.RemoveArgs(args);
    
    /// <summary>
    /// Appends an environment variable.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be added.</param>
    /// <param name="var">Environment variable to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetNewInstall operator +(DotNetNewInstall command, (string name, string value) var) => command.AddVars(var);
    
    /// <summary>
    /// Removes environment variable by its name and value.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be removed.</param>
    /// <param name="var">Environment variable to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetNewInstall operator -(DotNetNewInstall command, (string name, string value) var) => command.RemoveVars(var);
    
    /// <summary>
    /// Appends environment variables.
    /// </summary>
    /// <param name="command">The command to which environment variables will be added.</param>
    /// <param name="vars">Environment variables to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetNewInstall operator +(DotNetNewInstall command, IEnumerable<(string name, string value)> vars) => command.AddVars(vars);
    
    /// <summary>
    /// Removes environment variables by their name and value.
    /// </summary>
    /// <param name="command">The command to which environment variables will be removed.</param>
    /// <param name="vars">environment variables to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetNewInstall operator -(DotNetNewInstall command, IEnumerable<(string name, string value)> vars) => command.RemoveVars(vars);
}

[ExcludeFromCodeCoverage]
public partial record DotNetNewUninstall: ICommandLine
{
    /// <summary>
    /// Appends an argument.
    /// </summary>
    /// <param name="command">The command to which an argument will be added.</param>
    /// <param name="arg">Argument to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetNewUninstall operator +(DotNetNewUninstall command, string arg) => command.AddArgs(arg);
    
    /// <summary>
    /// Removes an argument by its name.
    /// </summary>
    /// <param name="command">The command to which an argument will be removed.</param>
    /// <param name="arg">Argument to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetNewUninstall operator -(DotNetNewUninstall command, string arg) => command.RemoveArgs(arg);

    /// <summary>
    /// Appends arguments.
    /// </summary>
    /// <param name="command">The command to which arguments will be added.</param>
    /// <param name="args">Arguments to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>    
    public static DotNetNewUninstall operator +(DotNetNewUninstall command, IEnumerable<string> args) => command.AddArgs(args);

    /// <summary>
    /// Removes arguments by their name.
    /// </summary>
    /// <param name="command">The command to which arguments will be removed.</param>
    /// <param name="args">Arguments to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetNewUninstall operator -(DotNetNewUninstall command, IEnumerable<string> args) => command.RemoveArgs(args);
    
    /// <summary>
    /// Appends an environment variable.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be added.</param>
    /// <param name="var">Environment variable to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetNewUninstall operator +(DotNetNewUninstall command, (string name, string value) var) => command.AddVars(var);
    
    /// <summary>
    /// Removes environment variable by its name and value.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be removed.</param>
    /// <param name="var">Environment variable to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetNewUninstall operator -(DotNetNewUninstall command, (string name, string value) var) => command.RemoveVars(var);
    
    /// <summary>
    /// Appends environment variables.
    /// </summary>
    /// <param name="command">The command to which environment variables will be added.</param>
    /// <param name="vars">Environment variables to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetNewUninstall operator +(DotNetNewUninstall command, IEnumerable<(string name, string value)> vars) => command.AddVars(vars);
    
    /// <summary>
    /// Removes environment variables by their name and value.
    /// </summary>
    /// <param name="command">The command to which environment variables will be removed.</param>
    /// <param name="vars">environment variables to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetNewUninstall operator -(DotNetNewUninstall command, IEnumerable<(string name, string value)> vars) => command.RemoveVars(vars);
}

[ExcludeFromCodeCoverage]
public partial record DotNetNewUpdate: ICommandLine
{
    /// <summary>
    /// Appends an argument.
    /// </summary>
    /// <param name="command">The command to which an argument will be added.</param>
    /// <param name="arg">Argument to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetNewUpdate operator +(DotNetNewUpdate command, string arg) => command.AddArgs(arg);
    
    /// <summary>
    /// Removes an argument by its name.
    /// </summary>
    /// <param name="command">The command to which an argument will be removed.</param>
    /// <param name="arg">Argument to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetNewUpdate operator -(DotNetNewUpdate command, string arg) => command.RemoveArgs(arg);

    /// <summary>
    /// Appends arguments.
    /// </summary>
    /// <param name="command">The command to which arguments will be added.</param>
    /// <param name="args">Arguments to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>    
    public static DotNetNewUpdate operator +(DotNetNewUpdate command, IEnumerable<string> args) => command.AddArgs(args);

    /// <summary>
    /// Removes arguments by their name.
    /// </summary>
    /// <param name="command">The command to which arguments will be removed.</param>
    /// <param name="args">Arguments to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetNewUpdate operator -(DotNetNewUpdate command, IEnumerable<string> args) => command.RemoveArgs(args);
    
    /// <summary>
    /// Appends an environment variable.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be added.</param>
    /// <param name="var">Environment variable to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetNewUpdate operator +(DotNetNewUpdate command, (string name, string value) var) => command.AddVars(var);
    
    /// <summary>
    /// Removes environment variable by its name and value.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be removed.</param>
    /// <param name="var">Environment variable to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetNewUpdate operator -(DotNetNewUpdate command, (string name, string value) var) => command.RemoveVars(var);
    
    /// <summary>
    /// Appends environment variables.
    /// </summary>
    /// <param name="command">The command to which environment variables will be added.</param>
    /// <param name="vars">Environment variables to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetNewUpdate operator +(DotNetNewUpdate command, IEnumerable<(string name, string value)> vars) => command.AddVars(vars);
    
    /// <summary>
    /// Removes environment variables by their name and value.
    /// </summary>
    /// <param name="command">The command to which environment variables will be removed.</param>
    /// <param name="vars">environment variables to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetNewUpdate operator -(DotNetNewUpdate command, IEnumerable<(string name, string value)> vars) => command.RemoveVars(vars);
}

[ExcludeFromCodeCoverage]
public partial record DotNetNuGetDelete: ICommandLine
{
    /// <summary>
    /// Appends an argument.
    /// </summary>
    /// <param name="command">The command to which an argument will be added.</param>
    /// <param name="arg">Argument to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetNuGetDelete operator +(DotNetNuGetDelete command, string arg) => command.AddArgs(arg);
    
    /// <summary>
    /// Removes an argument by its name.
    /// </summary>
    /// <param name="command">The command to which an argument will be removed.</param>
    /// <param name="arg">Argument to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetNuGetDelete operator -(DotNetNuGetDelete command, string arg) => command.RemoveArgs(arg);

    /// <summary>
    /// Appends arguments.
    /// </summary>
    /// <param name="command">The command to which arguments will be added.</param>
    /// <param name="args">Arguments to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>    
    public static DotNetNuGetDelete operator +(DotNetNuGetDelete command, IEnumerable<string> args) => command.AddArgs(args);

    /// <summary>
    /// Removes arguments by their name.
    /// </summary>
    /// <param name="command">The command to which arguments will be removed.</param>
    /// <param name="args">Arguments to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetNuGetDelete operator -(DotNetNuGetDelete command, IEnumerable<string> args) => command.RemoveArgs(args);
    
    /// <summary>
    /// Appends an environment variable.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be added.</param>
    /// <param name="var">Environment variable to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetNuGetDelete operator +(DotNetNuGetDelete command, (string name, string value) var) => command.AddVars(var);
    
    /// <summary>
    /// Removes environment variable by its name and value.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be removed.</param>
    /// <param name="var">Environment variable to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetNuGetDelete operator -(DotNetNuGetDelete command, (string name, string value) var) => command.RemoveVars(var);
    
    /// <summary>
    /// Appends environment variables.
    /// </summary>
    /// <param name="command">The command to which environment variables will be added.</param>
    /// <param name="vars">Environment variables to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetNuGetDelete operator +(DotNetNuGetDelete command, IEnumerable<(string name, string value)> vars) => command.AddVars(vars);
    
    /// <summary>
    /// Removes environment variables by their name and value.
    /// </summary>
    /// <param name="command">The command to which environment variables will be removed.</param>
    /// <param name="vars">environment variables to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetNuGetDelete operator -(DotNetNuGetDelete command, IEnumerable<(string name, string value)> vars) => command.RemoveVars(vars);
}

[ExcludeFromCodeCoverage]
public partial record DotNetNuGetLocalsClear: ICommandLine
{
    /// <summary>
    /// Appends an argument.
    /// </summary>
    /// <param name="command">The command to which an argument will be added.</param>
    /// <param name="arg">Argument to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetNuGetLocalsClear operator +(DotNetNuGetLocalsClear command, string arg) => command.AddArgs(arg);
    
    /// <summary>
    /// Removes an argument by its name.
    /// </summary>
    /// <param name="command">The command to which an argument will be removed.</param>
    /// <param name="arg">Argument to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetNuGetLocalsClear operator -(DotNetNuGetLocalsClear command, string arg) => command.RemoveArgs(arg);

    /// <summary>
    /// Appends arguments.
    /// </summary>
    /// <param name="command">The command to which arguments will be added.</param>
    /// <param name="args">Arguments to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>    
    public static DotNetNuGetLocalsClear operator +(DotNetNuGetLocalsClear command, IEnumerable<string> args) => command.AddArgs(args);

    /// <summary>
    /// Removes arguments by their name.
    /// </summary>
    /// <param name="command">The command to which arguments will be removed.</param>
    /// <param name="args">Arguments to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetNuGetLocalsClear operator -(DotNetNuGetLocalsClear command, IEnumerable<string> args) => command.RemoveArgs(args);
    
    /// <summary>
    /// Appends an environment variable.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be added.</param>
    /// <param name="var">Environment variable to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetNuGetLocalsClear operator +(DotNetNuGetLocalsClear command, (string name, string value) var) => command.AddVars(var);
    
    /// <summary>
    /// Removes environment variable by its name and value.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be removed.</param>
    /// <param name="var">Environment variable to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetNuGetLocalsClear operator -(DotNetNuGetLocalsClear command, (string name, string value) var) => command.RemoveVars(var);
    
    /// <summary>
    /// Appends environment variables.
    /// </summary>
    /// <param name="command">The command to which environment variables will be added.</param>
    /// <param name="vars">Environment variables to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetNuGetLocalsClear operator +(DotNetNuGetLocalsClear command, IEnumerable<(string name, string value)> vars) => command.AddVars(vars);
    
    /// <summary>
    /// Removes environment variables by their name and value.
    /// </summary>
    /// <param name="command">The command to which environment variables will be removed.</param>
    /// <param name="vars">environment variables to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetNuGetLocalsClear operator -(DotNetNuGetLocalsClear command, IEnumerable<(string name, string value)> vars) => command.RemoveVars(vars);
}

[ExcludeFromCodeCoverage]
public partial record DotNetNuGetLocalsList: ICommandLine
{
    /// <summary>
    /// Appends an argument.
    /// </summary>
    /// <param name="command">The command to which an argument will be added.</param>
    /// <param name="arg">Argument to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetNuGetLocalsList operator +(DotNetNuGetLocalsList command, string arg) => command.AddArgs(arg);
    
    /// <summary>
    /// Removes an argument by its name.
    /// </summary>
    /// <param name="command">The command to which an argument will be removed.</param>
    /// <param name="arg">Argument to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetNuGetLocalsList operator -(DotNetNuGetLocalsList command, string arg) => command.RemoveArgs(arg);

    /// <summary>
    /// Appends arguments.
    /// </summary>
    /// <param name="command">The command to which arguments will be added.</param>
    /// <param name="args">Arguments to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>    
    public static DotNetNuGetLocalsList operator +(DotNetNuGetLocalsList command, IEnumerable<string> args) => command.AddArgs(args);

    /// <summary>
    /// Removes arguments by their name.
    /// </summary>
    /// <param name="command">The command to which arguments will be removed.</param>
    /// <param name="args">Arguments to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetNuGetLocalsList operator -(DotNetNuGetLocalsList command, IEnumerable<string> args) => command.RemoveArgs(args);
    
    /// <summary>
    /// Appends an environment variable.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be added.</param>
    /// <param name="var">Environment variable to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetNuGetLocalsList operator +(DotNetNuGetLocalsList command, (string name, string value) var) => command.AddVars(var);
    
    /// <summary>
    /// Removes environment variable by its name and value.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be removed.</param>
    /// <param name="var">Environment variable to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetNuGetLocalsList operator -(DotNetNuGetLocalsList command, (string name, string value) var) => command.RemoveVars(var);
    
    /// <summary>
    /// Appends environment variables.
    /// </summary>
    /// <param name="command">The command to which environment variables will be added.</param>
    /// <param name="vars">Environment variables to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetNuGetLocalsList operator +(DotNetNuGetLocalsList command, IEnumerable<(string name, string value)> vars) => command.AddVars(vars);
    
    /// <summary>
    /// Removes environment variables by their name and value.
    /// </summary>
    /// <param name="command">The command to which environment variables will be removed.</param>
    /// <param name="vars">environment variables to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetNuGetLocalsList operator -(DotNetNuGetLocalsList command, IEnumerable<(string name, string value)> vars) => command.RemoveVars(vars);
}

[ExcludeFromCodeCoverage]
public partial record DotNetNuGetPush: ICommandLine
{
    /// <summary>
    /// Appends an argument.
    /// </summary>
    /// <param name="command">The command to which an argument will be added.</param>
    /// <param name="arg">Argument to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetNuGetPush operator +(DotNetNuGetPush command, string arg) => command.AddArgs(arg);
    
    /// <summary>
    /// Removes an argument by its name.
    /// </summary>
    /// <param name="command">The command to which an argument will be removed.</param>
    /// <param name="arg">Argument to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetNuGetPush operator -(DotNetNuGetPush command, string arg) => command.RemoveArgs(arg);

    /// <summary>
    /// Appends arguments.
    /// </summary>
    /// <param name="command">The command to which arguments will be added.</param>
    /// <param name="args">Arguments to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>    
    public static DotNetNuGetPush operator +(DotNetNuGetPush command, IEnumerable<string> args) => command.AddArgs(args);

    /// <summary>
    /// Removes arguments by their name.
    /// </summary>
    /// <param name="command">The command to which arguments will be removed.</param>
    /// <param name="args">Arguments to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetNuGetPush operator -(DotNetNuGetPush command, IEnumerable<string> args) => command.RemoveArgs(args);
    
    /// <summary>
    /// Appends an environment variable.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be added.</param>
    /// <param name="var">Environment variable to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetNuGetPush operator +(DotNetNuGetPush command, (string name, string value) var) => command.AddVars(var);
    
    /// <summary>
    /// Removes environment variable by its name and value.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be removed.</param>
    /// <param name="var">Environment variable to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetNuGetPush operator -(DotNetNuGetPush command, (string name, string value) var) => command.RemoveVars(var);
    
    /// <summary>
    /// Appends environment variables.
    /// </summary>
    /// <param name="command">The command to which environment variables will be added.</param>
    /// <param name="vars">Environment variables to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetNuGetPush operator +(DotNetNuGetPush command, IEnumerable<(string name, string value)> vars) => command.AddVars(vars);
    
    /// <summary>
    /// Removes environment variables by their name and value.
    /// </summary>
    /// <param name="command">The command to which environment variables will be removed.</param>
    /// <param name="vars">environment variables to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetNuGetPush operator -(DotNetNuGetPush command, IEnumerable<(string name, string value)> vars) => command.RemoveVars(vars);
}

[ExcludeFromCodeCoverage]
public partial record DotNetNuGetAddSource: ICommandLine
{
    /// <summary>
    /// Appends an argument.
    /// </summary>
    /// <param name="command">The command to which an argument will be added.</param>
    /// <param name="arg">Argument to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetNuGetAddSource operator +(DotNetNuGetAddSource command, string arg) => command.AddArgs(arg);
    
    /// <summary>
    /// Removes an argument by its name.
    /// </summary>
    /// <param name="command">The command to which an argument will be removed.</param>
    /// <param name="arg">Argument to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetNuGetAddSource operator -(DotNetNuGetAddSource command, string arg) => command.RemoveArgs(arg);

    /// <summary>
    /// Appends arguments.
    /// </summary>
    /// <param name="command">The command to which arguments will be added.</param>
    /// <param name="args">Arguments to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>    
    public static DotNetNuGetAddSource operator +(DotNetNuGetAddSource command, IEnumerable<string> args) => command.AddArgs(args);

    /// <summary>
    /// Removes arguments by their name.
    /// </summary>
    /// <param name="command">The command to which arguments will be removed.</param>
    /// <param name="args">Arguments to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetNuGetAddSource operator -(DotNetNuGetAddSource command, IEnumerable<string> args) => command.RemoveArgs(args);
    
    /// <summary>
    /// Appends an environment variable.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be added.</param>
    /// <param name="var">Environment variable to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetNuGetAddSource operator +(DotNetNuGetAddSource command, (string name, string value) var) => command.AddVars(var);
    
    /// <summary>
    /// Removes environment variable by its name and value.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be removed.</param>
    /// <param name="var">Environment variable to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetNuGetAddSource operator -(DotNetNuGetAddSource command, (string name, string value) var) => command.RemoveVars(var);
    
    /// <summary>
    /// Appends environment variables.
    /// </summary>
    /// <param name="command">The command to which environment variables will be added.</param>
    /// <param name="vars">Environment variables to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetNuGetAddSource operator +(DotNetNuGetAddSource command, IEnumerable<(string name, string value)> vars) => command.AddVars(vars);
    
    /// <summary>
    /// Removes environment variables by their name and value.
    /// </summary>
    /// <param name="command">The command to which environment variables will be removed.</param>
    /// <param name="vars">environment variables to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetNuGetAddSource operator -(DotNetNuGetAddSource command, IEnumerable<(string name, string value)> vars) => command.RemoveVars(vars);
}

[ExcludeFromCodeCoverage]
public partial record DotNetNuGetDisableSource: ICommandLine
{
    /// <summary>
    /// Appends an argument.
    /// </summary>
    /// <param name="command">The command to which an argument will be added.</param>
    /// <param name="arg">Argument to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetNuGetDisableSource operator +(DotNetNuGetDisableSource command, string arg) => command.AddArgs(arg);
    
    /// <summary>
    /// Removes an argument by its name.
    /// </summary>
    /// <param name="command">The command to which an argument will be removed.</param>
    /// <param name="arg">Argument to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetNuGetDisableSource operator -(DotNetNuGetDisableSource command, string arg) => command.RemoveArgs(arg);

    /// <summary>
    /// Appends arguments.
    /// </summary>
    /// <param name="command">The command to which arguments will be added.</param>
    /// <param name="args">Arguments to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>    
    public static DotNetNuGetDisableSource operator +(DotNetNuGetDisableSource command, IEnumerable<string> args) => command.AddArgs(args);

    /// <summary>
    /// Removes arguments by their name.
    /// </summary>
    /// <param name="command">The command to which arguments will be removed.</param>
    /// <param name="args">Arguments to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetNuGetDisableSource operator -(DotNetNuGetDisableSource command, IEnumerable<string> args) => command.RemoveArgs(args);
    
    /// <summary>
    /// Appends an environment variable.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be added.</param>
    /// <param name="var">Environment variable to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetNuGetDisableSource operator +(DotNetNuGetDisableSource command, (string name, string value) var) => command.AddVars(var);
    
    /// <summary>
    /// Removes environment variable by its name and value.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be removed.</param>
    /// <param name="var">Environment variable to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetNuGetDisableSource operator -(DotNetNuGetDisableSource command, (string name, string value) var) => command.RemoveVars(var);
    
    /// <summary>
    /// Appends environment variables.
    /// </summary>
    /// <param name="command">The command to which environment variables will be added.</param>
    /// <param name="vars">Environment variables to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetNuGetDisableSource operator +(DotNetNuGetDisableSource command, IEnumerable<(string name, string value)> vars) => command.AddVars(vars);
    
    /// <summary>
    /// Removes environment variables by their name and value.
    /// </summary>
    /// <param name="command">The command to which environment variables will be removed.</param>
    /// <param name="vars">environment variables to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetNuGetDisableSource operator -(DotNetNuGetDisableSource command, IEnumerable<(string name, string value)> vars) => command.RemoveVars(vars);
}

[ExcludeFromCodeCoverage]
public partial record DotNetNuGetEnableSource: ICommandLine
{
    /// <summary>
    /// Appends an argument.
    /// </summary>
    /// <param name="command">The command to which an argument will be added.</param>
    /// <param name="arg">Argument to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetNuGetEnableSource operator +(DotNetNuGetEnableSource command, string arg) => command.AddArgs(arg);
    
    /// <summary>
    /// Removes an argument by its name.
    /// </summary>
    /// <param name="command">The command to which an argument will be removed.</param>
    /// <param name="arg">Argument to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetNuGetEnableSource operator -(DotNetNuGetEnableSource command, string arg) => command.RemoveArgs(arg);

    /// <summary>
    /// Appends arguments.
    /// </summary>
    /// <param name="command">The command to which arguments will be added.</param>
    /// <param name="args">Arguments to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>    
    public static DotNetNuGetEnableSource operator +(DotNetNuGetEnableSource command, IEnumerable<string> args) => command.AddArgs(args);

    /// <summary>
    /// Removes arguments by their name.
    /// </summary>
    /// <param name="command">The command to which arguments will be removed.</param>
    /// <param name="args">Arguments to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetNuGetEnableSource operator -(DotNetNuGetEnableSource command, IEnumerable<string> args) => command.RemoveArgs(args);
    
    /// <summary>
    /// Appends an environment variable.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be added.</param>
    /// <param name="var">Environment variable to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetNuGetEnableSource operator +(DotNetNuGetEnableSource command, (string name, string value) var) => command.AddVars(var);
    
    /// <summary>
    /// Removes environment variable by its name and value.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be removed.</param>
    /// <param name="var">Environment variable to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetNuGetEnableSource operator -(DotNetNuGetEnableSource command, (string name, string value) var) => command.RemoveVars(var);
    
    /// <summary>
    /// Appends environment variables.
    /// </summary>
    /// <param name="command">The command to which environment variables will be added.</param>
    /// <param name="vars">Environment variables to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetNuGetEnableSource operator +(DotNetNuGetEnableSource command, IEnumerable<(string name, string value)> vars) => command.AddVars(vars);
    
    /// <summary>
    /// Removes environment variables by their name and value.
    /// </summary>
    /// <param name="command">The command to which environment variables will be removed.</param>
    /// <param name="vars">environment variables to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetNuGetEnableSource operator -(DotNetNuGetEnableSource command, IEnumerable<(string name, string value)> vars) => command.RemoveVars(vars);
}

[ExcludeFromCodeCoverage]
public partial record DotNetNuGetListSource: ICommandLine
{
    /// <summary>
    /// Appends an argument.
    /// </summary>
    /// <param name="command">The command to which an argument will be added.</param>
    /// <param name="arg">Argument to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetNuGetListSource operator +(DotNetNuGetListSource command, string arg) => command.AddArgs(arg);
    
    /// <summary>
    /// Removes an argument by its name.
    /// </summary>
    /// <param name="command">The command to which an argument will be removed.</param>
    /// <param name="arg">Argument to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetNuGetListSource operator -(DotNetNuGetListSource command, string arg) => command.RemoveArgs(arg);

    /// <summary>
    /// Appends arguments.
    /// </summary>
    /// <param name="command">The command to which arguments will be added.</param>
    /// <param name="args">Arguments to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>    
    public static DotNetNuGetListSource operator +(DotNetNuGetListSource command, IEnumerable<string> args) => command.AddArgs(args);

    /// <summary>
    /// Removes arguments by their name.
    /// </summary>
    /// <param name="command">The command to which arguments will be removed.</param>
    /// <param name="args">Arguments to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetNuGetListSource operator -(DotNetNuGetListSource command, IEnumerable<string> args) => command.RemoveArgs(args);
    
    /// <summary>
    /// Appends an environment variable.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be added.</param>
    /// <param name="var">Environment variable to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetNuGetListSource operator +(DotNetNuGetListSource command, (string name, string value) var) => command.AddVars(var);
    
    /// <summary>
    /// Removes environment variable by its name and value.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be removed.</param>
    /// <param name="var">Environment variable to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetNuGetListSource operator -(DotNetNuGetListSource command, (string name, string value) var) => command.RemoveVars(var);
    
    /// <summary>
    /// Appends environment variables.
    /// </summary>
    /// <param name="command">The command to which environment variables will be added.</param>
    /// <param name="vars">Environment variables to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetNuGetListSource operator +(DotNetNuGetListSource command, IEnumerable<(string name, string value)> vars) => command.AddVars(vars);
    
    /// <summary>
    /// Removes environment variables by their name and value.
    /// </summary>
    /// <param name="command">The command to which environment variables will be removed.</param>
    /// <param name="vars">environment variables to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetNuGetListSource operator -(DotNetNuGetListSource command, IEnumerable<(string name, string value)> vars) => command.RemoveVars(vars);
}

[ExcludeFromCodeCoverage]
public partial record DotNetNuGetRemoveSource: ICommandLine
{
    /// <summary>
    /// Appends an argument.
    /// </summary>
    /// <param name="command">The command to which an argument will be added.</param>
    /// <param name="arg">Argument to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetNuGetRemoveSource operator +(DotNetNuGetRemoveSource command, string arg) => command.AddArgs(arg);
    
    /// <summary>
    /// Removes an argument by its name.
    /// </summary>
    /// <param name="command">The command to which an argument will be removed.</param>
    /// <param name="arg">Argument to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetNuGetRemoveSource operator -(DotNetNuGetRemoveSource command, string arg) => command.RemoveArgs(arg);

    /// <summary>
    /// Appends arguments.
    /// </summary>
    /// <param name="command">The command to which arguments will be added.</param>
    /// <param name="args">Arguments to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>    
    public static DotNetNuGetRemoveSource operator +(DotNetNuGetRemoveSource command, IEnumerable<string> args) => command.AddArgs(args);

    /// <summary>
    /// Removes arguments by their name.
    /// </summary>
    /// <param name="command">The command to which arguments will be removed.</param>
    /// <param name="args">Arguments to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetNuGetRemoveSource operator -(DotNetNuGetRemoveSource command, IEnumerable<string> args) => command.RemoveArgs(args);
    
    /// <summary>
    /// Appends an environment variable.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be added.</param>
    /// <param name="var">Environment variable to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetNuGetRemoveSource operator +(DotNetNuGetRemoveSource command, (string name, string value) var) => command.AddVars(var);
    
    /// <summary>
    /// Removes environment variable by its name and value.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be removed.</param>
    /// <param name="var">Environment variable to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetNuGetRemoveSource operator -(DotNetNuGetRemoveSource command, (string name, string value) var) => command.RemoveVars(var);
    
    /// <summary>
    /// Appends environment variables.
    /// </summary>
    /// <param name="command">The command to which environment variables will be added.</param>
    /// <param name="vars">Environment variables to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetNuGetRemoveSource operator +(DotNetNuGetRemoveSource command, IEnumerable<(string name, string value)> vars) => command.AddVars(vars);
    
    /// <summary>
    /// Removes environment variables by their name and value.
    /// </summary>
    /// <param name="command">The command to which environment variables will be removed.</param>
    /// <param name="vars">environment variables to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetNuGetRemoveSource operator -(DotNetNuGetRemoveSource command, IEnumerable<(string name, string value)> vars) => command.RemoveVars(vars);
}

[ExcludeFromCodeCoverage]
public partial record DotNetNuGetUpdateSource: ICommandLine
{
    /// <summary>
    /// Appends an argument.
    /// </summary>
    /// <param name="command">The command to which an argument will be added.</param>
    /// <param name="arg">Argument to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetNuGetUpdateSource operator +(DotNetNuGetUpdateSource command, string arg) => command.AddArgs(arg);
    
    /// <summary>
    /// Removes an argument by its name.
    /// </summary>
    /// <param name="command">The command to which an argument will be removed.</param>
    /// <param name="arg">Argument to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetNuGetUpdateSource operator -(DotNetNuGetUpdateSource command, string arg) => command.RemoveArgs(arg);

    /// <summary>
    /// Appends arguments.
    /// </summary>
    /// <param name="command">The command to which arguments will be added.</param>
    /// <param name="args">Arguments to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>    
    public static DotNetNuGetUpdateSource operator +(DotNetNuGetUpdateSource command, IEnumerable<string> args) => command.AddArgs(args);

    /// <summary>
    /// Removes arguments by their name.
    /// </summary>
    /// <param name="command">The command to which arguments will be removed.</param>
    /// <param name="args">Arguments to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetNuGetUpdateSource operator -(DotNetNuGetUpdateSource command, IEnumerable<string> args) => command.RemoveArgs(args);
    
    /// <summary>
    /// Appends an environment variable.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be added.</param>
    /// <param name="var">Environment variable to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetNuGetUpdateSource operator +(DotNetNuGetUpdateSource command, (string name, string value) var) => command.AddVars(var);
    
    /// <summary>
    /// Removes environment variable by its name and value.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be removed.</param>
    /// <param name="var">Environment variable to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetNuGetUpdateSource operator -(DotNetNuGetUpdateSource command, (string name, string value) var) => command.RemoveVars(var);
    
    /// <summary>
    /// Appends environment variables.
    /// </summary>
    /// <param name="command">The command to which environment variables will be added.</param>
    /// <param name="vars">Environment variables to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetNuGetUpdateSource operator +(DotNetNuGetUpdateSource command, IEnumerable<(string name, string value)> vars) => command.AddVars(vars);
    
    /// <summary>
    /// Removes environment variables by their name and value.
    /// </summary>
    /// <param name="command">The command to which environment variables will be removed.</param>
    /// <param name="vars">environment variables to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetNuGetUpdateSource operator -(DotNetNuGetUpdateSource command, IEnumerable<(string name, string value)> vars) => command.RemoveVars(vars);
}

[ExcludeFromCodeCoverage]
public partial record DotNetNuGetVerify: ICommandLine
{
    /// <summary>
    /// Appends an argument.
    /// </summary>
    /// <param name="command">The command to which an argument will be added.</param>
    /// <param name="arg">Argument to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetNuGetVerify operator +(DotNetNuGetVerify command, string arg) => command.AddArgs(arg);
    
    /// <summary>
    /// Removes an argument by its name.
    /// </summary>
    /// <param name="command">The command to which an argument will be removed.</param>
    /// <param name="arg">Argument to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetNuGetVerify operator -(DotNetNuGetVerify command, string arg) => command.RemoveArgs(arg);

    /// <summary>
    /// Appends arguments.
    /// </summary>
    /// <param name="command">The command to which arguments will be added.</param>
    /// <param name="args">Arguments to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>    
    public static DotNetNuGetVerify operator +(DotNetNuGetVerify command, IEnumerable<string> args) => command.AddArgs(args);

    /// <summary>
    /// Removes arguments by their name.
    /// </summary>
    /// <param name="command">The command to which arguments will be removed.</param>
    /// <param name="args">Arguments to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetNuGetVerify operator -(DotNetNuGetVerify command, IEnumerable<string> args) => command.RemoveArgs(args);
    
    /// <summary>
    /// Appends an environment variable.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be added.</param>
    /// <param name="var">Environment variable to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetNuGetVerify operator +(DotNetNuGetVerify command, (string name, string value) var) => command.AddVars(var);
    
    /// <summary>
    /// Removes environment variable by its name and value.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be removed.</param>
    /// <param name="var">Environment variable to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetNuGetVerify operator -(DotNetNuGetVerify command, (string name, string value) var) => command.RemoveVars(var);
    
    /// <summary>
    /// Appends environment variables.
    /// </summary>
    /// <param name="command">The command to which environment variables will be added.</param>
    /// <param name="vars">Environment variables to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetNuGetVerify operator +(DotNetNuGetVerify command, IEnumerable<(string name, string value)> vars) => command.AddVars(vars);
    
    /// <summary>
    /// Removes environment variables by their name and value.
    /// </summary>
    /// <param name="command">The command to which environment variables will be removed.</param>
    /// <param name="vars">environment variables to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetNuGetVerify operator -(DotNetNuGetVerify command, IEnumerable<(string name, string value)> vars) => command.RemoveVars(vars);
}

[ExcludeFromCodeCoverage]
public partial record DotNetNuGetTrustList: ICommandLine
{
    /// <summary>
    /// Appends an argument.
    /// </summary>
    /// <param name="command">The command to which an argument will be added.</param>
    /// <param name="arg">Argument to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetNuGetTrustList operator +(DotNetNuGetTrustList command, string arg) => command.AddArgs(arg);
    
    /// <summary>
    /// Removes an argument by its name.
    /// </summary>
    /// <param name="command">The command to which an argument will be removed.</param>
    /// <param name="arg">Argument to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetNuGetTrustList operator -(DotNetNuGetTrustList command, string arg) => command.RemoveArgs(arg);

    /// <summary>
    /// Appends arguments.
    /// </summary>
    /// <param name="command">The command to which arguments will be added.</param>
    /// <param name="args">Arguments to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>    
    public static DotNetNuGetTrustList operator +(DotNetNuGetTrustList command, IEnumerable<string> args) => command.AddArgs(args);

    /// <summary>
    /// Removes arguments by their name.
    /// </summary>
    /// <param name="command">The command to which arguments will be removed.</param>
    /// <param name="args">Arguments to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetNuGetTrustList operator -(DotNetNuGetTrustList command, IEnumerable<string> args) => command.RemoveArgs(args);
    
    /// <summary>
    /// Appends an environment variable.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be added.</param>
    /// <param name="var">Environment variable to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetNuGetTrustList operator +(DotNetNuGetTrustList command, (string name, string value) var) => command.AddVars(var);
    
    /// <summary>
    /// Removes environment variable by its name and value.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be removed.</param>
    /// <param name="var">Environment variable to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetNuGetTrustList operator -(DotNetNuGetTrustList command, (string name, string value) var) => command.RemoveVars(var);
    
    /// <summary>
    /// Appends environment variables.
    /// </summary>
    /// <param name="command">The command to which environment variables will be added.</param>
    /// <param name="vars">Environment variables to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetNuGetTrustList operator +(DotNetNuGetTrustList command, IEnumerable<(string name, string value)> vars) => command.AddVars(vars);
    
    /// <summary>
    /// Removes environment variables by their name and value.
    /// </summary>
    /// <param name="command">The command to which environment variables will be removed.</param>
    /// <param name="vars">environment variables to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetNuGetTrustList operator -(DotNetNuGetTrustList command, IEnumerable<(string name, string value)> vars) => command.RemoveVars(vars);
}

[ExcludeFromCodeCoverage]
public partial record DotNetNuGetTrustSync: ICommandLine
{
    /// <summary>
    /// Appends an argument.
    /// </summary>
    /// <param name="command">The command to which an argument will be added.</param>
    /// <param name="arg">Argument to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetNuGetTrustSync operator +(DotNetNuGetTrustSync command, string arg) => command.AddArgs(arg);
    
    /// <summary>
    /// Removes an argument by its name.
    /// </summary>
    /// <param name="command">The command to which an argument will be removed.</param>
    /// <param name="arg">Argument to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetNuGetTrustSync operator -(DotNetNuGetTrustSync command, string arg) => command.RemoveArgs(arg);

    /// <summary>
    /// Appends arguments.
    /// </summary>
    /// <param name="command">The command to which arguments will be added.</param>
    /// <param name="args">Arguments to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>    
    public static DotNetNuGetTrustSync operator +(DotNetNuGetTrustSync command, IEnumerable<string> args) => command.AddArgs(args);

    /// <summary>
    /// Removes arguments by their name.
    /// </summary>
    /// <param name="command">The command to which arguments will be removed.</param>
    /// <param name="args">Arguments to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetNuGetTrustSync operator -(DotNetNuGetTrustSync command, IEnumerable<string> args) => command.RemoveArgs(args);
    
    /// <summary>
    /// Appends an environment variable.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be added.</param>
    /// <param name="var">Environment variable to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetNuGetTrustSync operator +(DotNetNuGetTrustSync command, (string name, string value) var) => command.AddVars(var);
    
    /// <summary>
    /// Removes environment variable by its name and value.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be removed.</param>
    /// <param name="var">Environment variable to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetNuGetTrustSync operator -(DotNetNuGetTrustSync command, (string name, string value) var) => command.RemoveVars(var);
    
    /// <summary>
    /// Appends environment variables.
    /// </summary>
    /// <param name="command">The command to which environment variables will be added.</param>
    /// <param name="vars">Environment variables to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetNuGetTrustSync operator +(DotNetNuGetTrustSync command, IEnumerable<(string name, string value)> vars) => command.AddVars(vars);
    
    /// <summary>
    /// Removes environment variables by their name and value.
    /// </summary>
    /// <param name="command">The command to which environment variables will be removed.</param>
    /// <param name="vars">environment variables to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetNuGetTrustSync operator -(DotNetNuGetTrustSync command, IEnumerable<(string name, string value)> vars) => command.RemoveVars(vars);
}

[ExcludeFromCodeCoverage]
public partial record DotNetNuGetTrustRemove: ICommandLine
{
    /// <summary>
    /// Appends an argument.
    /// </summary>
    /// <param name="command">The command to which an argument will be added.</param>
    /// <param name="arg">Argument to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetNuGetTrustRemove operator +(DotNetNuGetTrustRemove command, string arg) => command.AddArgs(arg);
    
    /// <summary>
    /// Removes an argument by its name.
    /// </summary>
    /// <param name="command">The command to which an argument will be removed.</param>
    /// <param name="arg">Argument to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetNuGetTrustRemove operator -(DotNetNuGetTrustRemove command, string arg) => command.RemoveArgs(arg);

    /// <summary>
    /// Appends arguments.
    /// </summary>
    /// <param name="command">The command to which arguments will be added.</param>
    /// <param name="args">Arguments to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>    
    public static DotNetNuGetTrustRemove operator +(DotNetNuGetTrustRemove command, IEnumerable<string> args) => command.AddArgs(args);

    /// <summary>
    /// Removes arguments by their name.
    /// </summary>
    /// <param name="command">The command to which arguments will be removed.</param>
    /// <param name="args">Arguments to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetNuGetTrustRemove operator -(DotNetNuGetTrustRemove command, IEnumerable<string> args) => command.RemoveArgs(args);
    
    /// <summary>
    /// Appends an environment variable.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be added.</param>
    /// <param name="var">Environment variable to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetNuGetTrustRemove operator +(DotNetNuGetTrustRemove command, (string name, string value) var) => command.AddVars(var);
    
    /// <summary>
    /// Removes environment variable by its name and value.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be removed.</param>
    /// <param name="var">Environment variable to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetNuGetTrustRemove operator -(DotNetNuGetTrustRemove command, (string name, string value) var) => command.RemoveVars(var);
    
    /// <summary>
    /// Appends environment variables.
    /// </summary>
    /// <param name="command">The command to which environment variables will be added.</param>
    /// <param name="vars">Environment variables to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetNuGetTrustRemove operator +(DotNetNuGetTrustRemove command, IEnumerable<(string name, string value)> vars) => command.AddVars(vars);
    
    /// <summary>
    /// Removes environment variables by their name and value.
    /// </summary>
    /// <param name="command">The command to which environment variables will be removed.</param>
    /// <param name="vars">environment variables to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetNuGetTrustRemove operator -(DotNetNuGetTrustRemove command, IEnumerable<(string name, string value)> vars) => command.RemoveVars(vars);
}

[ExcludeFromCodeCoverage]
public partial record DotNetNuGetTrustAuthor: ICommandLine
{
    /// <summary>
    /// Appends an argument.
    /// </summary>
    /// <param name="command">The command to which an argument will be added.</param>
    /// <param name="arg">Argument to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetNuGetTrustAuthor operator +(DotNetNuGetTrustAuthor command, string arg) => command.AddArgs(arg);
    
    /// <summary>
    /// Removes an argument by its name.
    /// </summary>
    /// <param name="command">The command to which an argument will be removed.</param>
    /// <param name="arg">Argument to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetNuGetTrustAuthor operator -(DotNetNuGetTrustAuthor command, string arg) => command.RemoveArgs(arg);

    /// <summary>
    /// Appends arguments.
    /// </summary>
    /// <param name="command">The command to which arguments will be added.</param>
    /// <param name="args">Arguments to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>    
    public static DotNetNuGetTrustAuthor operator +(DotNetNuGetTrustAuthor command, IEnumerable<string> args) => command.AddArgs(args);

    /// <summary>
    /// Removes arguments by their name.
    /// </summary>
    /// <param name="command">The command to which arguments will be removed.</param>
    /// <param name="args">Arguments to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetNuGetTrustAuthor operator -(DotNetNuGetTrustAuthor command, IEnumerable<string> args) => command.RemoveArgs(args);
    
    /// <summary>
    /// Appends an environment variable.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be added.</param>
    /// <param name="var">Environment variable to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetNuGetTrustAuthor operator +(DotNetNuGetTrustAuthor command, (string name, string value) var) => command.AddVars(var);
    
    /// <summary>
    /// Removes environment variable by its name and value.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be removed.</param>
    /// <param name="var">Environment variable to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetNuGetTrustAuthor operator -(DotNetNuGetTrustAuthor command, (string name, string value) var) => command.RemoveVars(var);
    
    /// <summary>
    /// Appends environment variables.
    /// </summary>
    /// <param name="command">The command to which environment variables will be added.</param>
    /// <param name="vars">Environment variables to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetNuGetTrustAuthor operator +(DotNetNuGetTrustAuthor command, IEnumerable<(string name, string value)> vars) => command.AddVars(vars);
    
    /// <summary>
    /// Removes environment variables by their name and value.
    /// </summary>
    /// <param name="command">The command to which environment variables will be removed.</param>
    /// <param name="vars">environment variables to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetNuGetTrustAuthor operator -(DotNetNuGetTrustAuthor command, IEnumerable<(string name, string value)> vars) => command.RemoveVars(vars);
}

[ExcludeFromCodeCoverage]
public partial record DotNetNuGetTrustRepository: ICommandLine
{
    /// <summary>
    /// Appends an argument.
    /// </summary>
    /// <param name="command">The command to which an argument will be added.</param>
    /// <param name="arg">Argument to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetNuGetTrustRepository operator +(DotNetNuGetTrustRepository command, string arg) => command.AddArgs(arg);
    
    /// <summary>
    /// Removes an argument by its name.
    /// </summary>
    /// <param name="command">The command to which an argument will be removed.</param>
    /// <param name="arg">Argument to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetNuGetTrustRepository operator -(DotNetNuGetTrustRepository command, string arg) => command.RemoveArgs(arg);

    /// <summary>
    /// Appends arguments.
    /// </summary>
    /// <param name="command">The command to which arguments will be added.</param>
    /// <param name="args">Arguments to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>    
    public static DotNetNuGetTrustRepository operator +(DotNetNuGetTrustRepository command, IEnumerable<string> args) => command.AddArgs(args);

    /// <summary>
    /// Removes arguments by their name.
    /// </summary>
    /// <param name="command">The command to which arguments will be removed.</param>
    /// <param name="args">Arguments to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetNuGetTrustRepository operator -(DotNetNuGetTrustRepository command, IEnumerable<string> args) => command.RemoveArgs(args);
    
    /// <summary>
    /// Appends an environment variable.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be added.</param>
    /// <param name="var">Environment variable to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetNuGetTrustRepository operator +(DotNetNuGetTrustRepository command, (string name, string value) var) => command.AddVars(var);
    
    /// <summary>
    /// Removes environment variable by its name and value.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be removed.</param>
    /// <param name="var">Environment variable to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetNuGetTrustRepository operator -(DotNetNuGetTrustRepository command, (string name, string value) var) => command.RemoveVars(var);
    
    /// <summary>
    /// Appends environment variables.
    /// </summary>
    /// <param name="command">The command to which environment variables will be added.</param>
    /// <param name="vars">Environment variables to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetNuGetTrustRepository operator +(DotNetNuGetTrustRepository command, IEnumerable<(string name, string value)> vars) => command.AddVars(vars);
    
    /// <summary>
    /// Removes environment variables by their name and value.
    /// </summary>
    /// <param name="command">The command to which environment variables will be removed.</param>
    /// <param name="vars">environment variables to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetNuGetTrustRepository operator -(DotNetNuGetTrustRepository command, IEnumerable<(string name, string value)> vars) => command.RemoveVars(vars);
}

[ExcludeFromCodeCoverage]
public partial record DotNetNuGetTrustCertificate: ICommandLine
{
    /// <summary>
    /// Appends an argument.
    /// </summary>
    /// <param name="command">The command to which an argument will be added.</param>
    /// <param name="arg">Argument to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetNuGetTrustCertificate operator +(DotNetNuGetTrustCertificate command, string arg) => command.AddArgs(arg);
    
    /// <summary>
    /// Removes an argument by its name.
    /// </summary>
    /// <param name="command">The command to which an argument will be removed.</param>
    /// <param name="arg">Argument to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetNuGetTrustCertificate operator -(DotNetNuGetTrustCertificate command, string arg) => command.RemoveArgs(arg);

    /// <summary>
    /// Appends arguments.
    /// </summary>
    /// <param name="command">The command to which arguments will be added.</param>
    /// <param name="args">Arguments to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>    
    public static DotNetNuGetTrustCertificate operator +(DotNetNuGetTrustCertificate command, IEnumerable<string> args) => command.AddArgs(args);

    /// <summary>
    /// Removes arguments by their name.
    /// </summary>
    /// <param name="command">The command to which arguments will be removed.</param>
    /// <param name="args">Arguments to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetNuGetTrustCertificate operator -(DotNetNuGetTrustCertificate command, IEnumerable<string> args) => command.RemoveArgs(args);
    
    /// <summary>
    /// Appends an environment variable.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be added.</param>
    /// <param name="var">Environment variable to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetNuGetTrustCertificate operator +(DotNetNuGetTrustCertificate command, (string name, string value) var) => command.AddVars(var);
    
    /// <summary>
    /// Removes environment variable by its name and value.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be removed.</param>
    /// <param name="var">Environment variable to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetNuGetTrustCertificate operator -(DotNetNuGetTrustCertificate command, (string name, string value) var) => command.RemoveVars(var);
    
    /// <summary>
    /// Appends environment variables.
    /// </summary>
    /// <param name="command">The command to which environment variables will be added.</param>
    /// <param name="vars">Environment variables to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetNuGetTrustCertificate operator +(DotNetNuGetTrustCertificate command, IEnumerable<(string name, string value)> vars) => command.AddVars(vars);
    
    /// <summary>
    /// Removes environment variables by their name and value.
    /// </summary>
    /// <param name="command">The command to which environment variables will be removed.</param>
    /// <param name="vars">environment variables to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetNuGetTrustCertificate operator -(DotNetNuGetTrustCertificate command, IEnumerable<(string name, string value)> vars) => command.RemoveVars(vars);
}

[ExcludeFromCodeCoverage]
public partial record DotNetNuGetTrustSource: ICommandLine
{
    /// <summary>
    /// Appends an argument.
    /// </summary>
    /// <param name="command">The command to which an argument will be added.</param>
    /// <param name="arg">Argument to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetNuGetTrustSource operator +(DotNetNuGetTrustSource command, string arg) => command.AddArgs(arg);
    
    /// <summary>
    /// Removes an argument by its name.
    /// </summary>
    /// <param name="command">The command to which an argument will be removed.</param>
    /// <param name="arg">Argument to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetNuGetTrustSource operator -(DotNetNuGetTrustSource command, string arg) => command.RemoveArgs(arg);

    /// <summary>
    /// Appends arguments.
    /// </summary>
    /// <param name="command">The command to which arguments will be added.</param>
    /// <param name="args">Arguments to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>    
    public static DotNetNuGetTrustSource operator +(DotNetNuGetTrustSource command, IEnumerable<string> args) => command.AddArgs(args);

    /// <summary>
    /// Removes arguments by their name.
    /// </summary>
    /// <param name="command">The command to which arguments will be removed.</param>
    /// <param name="args">Arguments to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetNuGetTrustSource operator -(DotNetNuGetTrustSource command, IEnumerable<string> args) => command.RemoveArgs(args);
    
    /// <summary>
    /// Appends an environment variable.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be added.</param>
    /// <param name="var">Environment variable to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetNuGetTrustSource operator +(DotNetNuGetTrustSource command, (string name, string value) var) => command.AddVars(var);
    
    /// <summary>
    /// Removes environment variable by its name and value.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be removed.</param>
    /// <param name="var">Environment variable to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetNuGetTrustSource operator -(DotNetNuGetTrustSource command, (string name, string value) var) => command.RemoveVars(var);
    
    /// <summary>
    /// Appends environment variables.
    /// </summary>
    /// <param name="command">The command to which environment variables will be added.</param>
    /// <param name="vars">Environment variables to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetNuGetTrustSource operator +(DotNetNuGetTrustSource command, IEnumerable<(string name, string value)> vars) => command.AddVars(vars);
    
    /// <summary>
    /// Removes environment variables by their name and value.
    /// </summary>
    /// <param name="command">The command to which environment variables will be removed.</param>
    /// <param name="vars">environment variables to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetNuGetTrustSource operator -(DotNetNuGetTrustSource command, IEnumerable<(string name, string value)> vars) => command.RemoveVars(vars);
}

[ExcludeFromCodeCoverage]
public partial record DotNetNuGetSign: ICommandLine
{
    /// <summary>
    /// Appends an argument.
    /// </summary>
    /// <param name="command">The command to which an argument will be added.</param>
    /// <param name="arg">Argument to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetNuGetSign operator +(DotNetNuGetSign command, string arg) => command.AddArgs(arg);
    
    /// <summary>
    /// Removes an argument by its name.
    /// </summary>
    /// <param name="command">The command to which an argument will be removed.</param>
    /// <param name="arg">Argument to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetNuGetSign operator -(DotNetNuGetSign command, string arg) => command.RemoveArgs(arg);

    /// <summary>
    /// Appends arguments.
    /// </summary>
    /// <param name="command">The command to which arguments will be added.</param>
    /// <param name="args">Arguments to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>    
    public static DotNetNuGetSign operator +(DotNetNuGetSign command, IEnumerable<string> args) => command.AddArgs(args);

    /// <summary>
    /// Removes arguments by their name.
    /// </summary>
    /// <param name="command">The command to which arguments will be removed.</param>
    /// <param name="args">Arguments to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetNuGetSign operator -(DotNetNuGetSign command, IEnumerable<string> args) => command.RemoveArgs(args);
    
    /// <summary>
    /// Appends an environment variable.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be added.</param>
    /// <param name="var">Environment variable to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetNuGetSign operator +(DotNetNuGetSign command, (string name, string value) var) => command.AddVars(var);
    
    /// <summary>
    /// Removes environment variable by its name and value.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be removed.</param>
    /// <param name="var">Environment variable to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetNuGetSign operator -(DotNetNuGetSign command, (string name, string value) var) => command.RemoveVars(var);
    
    /// <summary>
    /// Appends environment variables.
    /// </summary>
    /// <param name="command">The command to which environment variables will be added.</param>
    /// <param name="vars">Environment variables to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetNuGetSign operator +(DotNetNuGetSign command, IEnumerable<(string name, string value)> vars) => command.AddVars(vars);
    
    /// <summary>
    /// Removes environment variables by their name and value.
    /// </summary>
    /// <param name="command">The command to which environment variables will be removed.</param>
    /// <param name="vars">environment variables to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetNuGetSign operator -(DotNetNuGetSign command, IEnumerable<(string name, string value)> vars) => command.RemoveVars(vars);
}

[ExcludeFromCodeCoverage]
public partial record DotNetNuGetWhy: ICommandLine
{
    /// <summary>
    /// Appends an argument.
    /// </summary>
    /// <param name="command">The command to which an argument will be added.</param>
    /// <param name="arg">Argument to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetNuGetWhy operator +(DotNetNuGetWhy command, string arg) => command.AddArgs(arg);
    
    /// <summary>
    /// Removes an argument by its name.
    /// </summary>
    /// <param name="command">The command to which an argument will be removed.</param>
    /// <param name="arg">Argument to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetNuGetWhy operator -(DotNetNuGetWhy command, string arg) => command.RemoveArgs(arg);

    /// <summary>
    /// Appends arguments.
    /// </summary>
    /// <param name="command">The command to which arguments will be added.</param>
    /// <param name="args">Arguments to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>    
    public static DotNetNuGetWhy operator +(DotNetNuGetWhy command, IEnumerable<string> args) => command.AddArgs(args);

    /// <summary>
    /// Removes arguments by their name.
    /// </summary>
    /// <param name="command">The command to which arguments will be removed.</param>
    /// <param name="args">Arguments to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetNuGetWhy operator -(DotNetNuGetWhy command, IEnumerable<string> args) => command.RemoveArgs(args);
    
    /// <summary>
    /// Appends an environment variable.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be added.</param>
    /// <param name="var">Environment variable to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetNuGetWhy operator +(DotNetNuGetWhy command, (string name, string value) var) => command.AddVars(var);
    
    /// <summary>
    /// Removes environment variable by its name and value.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be removed.</param>
    /// <param name="var">Environment variable to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetNuGetWhy operator -(DotNetNuGetWhy command, (string name, string value) var) => command.RemoveVars(var);
    
    /// <summary>
    /// Appends environment variables.
    /// </summary>
    /// <param name="command">The command to which environment variables will be added.</param>
    /// <param name="vars">Environment variables to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetNuGetWhy operator +(DotNetNuGetWhy command, IEnumerable<(string name, string value)> vars) => command.AddVars(vars);
    
    /// <summary>
    /// Removes environment variables by their name and value.
    /// </summary>
    /// <param name="command">The command to which environment variables will be removed.</param>
    /// <param name="vars">environment variables to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetNuGetWhy operator -(DotNetNuGetWhy command, IEnumerable<(string name, string value)> vars) => command.RemoveVars(vars);
}

[ExcludeFromCodeCoverage]
public partial record DotNetNuGetConfigGet: ICommandLine
{
    /// <summary>
    /// Appends an argument.
    /// </summary>
    /// <param name="command">The command to which an argument will be added.</param>
    /// <param name="arg">Argument to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetNuGetConfigGet operator +(DotNetNuGetConfigGet command, string arg) => command.AddArgs(arg);
    
    /// <summary>
    /// Removes an argument by its name.
    /// </summary>
    /// <param name="command">The command to which an argument will be removed.</param>
    /// <param name="arg">Argument to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetNuGetConfigGet operator -(DotNetNuGetConfigGet command, string arg) => command.RemoveArgs(arg);

    /// <summary>
    /// Appends arguments.
    /// </summary>
    /// <param name="command">The command to which arguments will be added.</param>
    /// <param name="args">Arguments to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>    
    public static DotNetNuGetConfigGet operator +(DotNetNuGetConfigGet command, IEnumerable<string> args) => command.AddArgs(args);

    /// <summary>
    /// Removes arguments by their name.
    /// </summary>
    /// <param name="command">The command to which arguments will be removed.</param>
    /// <param name="args">Arguments to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetNuGetConfigGet operator -(DotNetNuGetConfigGet command, IEnumerable<string> args) => command.RemoveArgs(args);
    
    /// <summary>
    /// Appends an environment variable.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be added.</param>
    /// <param name="var">Environment variable to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetNuGetConfigGet operator +(DotNetNuGetConfigGet command, (string name, string value) var) => command.AddVars(var);
    
    /// <summary>
    /// Removes environment variable by its name and value.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be removed.</param>
    /// <param name="var">Environment variable to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetNuGetConfigGet operator -(DotNetNuGetConfigGet command, (string name, string value) var) => command.RemoveVars(var);
    
    /// <summary>
    /// Appends environment variables.
    /// </summary>
    /// <param name="command">The command to which environment variables will be added.</param>
    /// <param name="vars">Environment variables to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetNuGetConfigGet operator +(DotNetNuGetConfigGet command, IEnumerable<(string name, string value)> vars) => command.AddVars(vars);
    
    /// <summary>
    /// Removes environment variables by their name and value.
    /// </summary>
    /// <param name="command">The command to which environment variables will be removed.</param>
    /// <param name="vars">environment variables to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetNuGetConfigGet operator -(DotNetNuGetConfigGet command, IEnumerable<(string name, string value)> vars) => command.RemoveVars(vars);
}

[ExcludeFromCodeCoverage]
public partial record DotNetNuGetConfigSet: ICommandLine
{
    /// <summary>
    /// Appends an argument.
    /// </summary>
    /// <param name="command">The command to which an argument will be added.</param>
    /// <param name="arg">Argument to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetNuGetConfigSet operator +(DotNetNuGetConfigSet command, string arg) => command.AddArgs(arg);
    
    /// <summary>
    /// Removes an argument by its name.
    /// </summary>
    /// <param name="command">The command to which an argument will be removed.</param>
    /// <param name="arg">Argument to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetNuGetConfigSet operator -(DotNetNuGetConfigSet command, string arg) => command.RemoveArgs(arg);

    /// <summary>
    /// Appends arguments.
    /// </summary>
    /// <param name="command">The command to which arguments will be added.</param>
    /// <param name="args">Arguments to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>    
    public static DotNetNuGetConfigSet operator +(DotNetNuGetConfigSet command, IEnumerable<string> args) => command.AddArgs(args);

    /// <summary>
    /// Removes arguments by their name.
    /// </summary>
    /// <param name="command">The command to which arguments will be removed.</param>
    /// <param name="args">Arguments to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetNuGetConfigSet operator -(DotNetNuGetConfigSet command, IEnumerable<string> args) => command.RemoveArgs(args);
    
    /// <summary>
    /// Appends an environment variable.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be added.</param>
    /// <param name="var">Environment variable to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetNuGetConfigSet operator +(DotNetNuGetConfigSet command, (string name, string value) var) => command.AddVars(var);
    
    /// <summary>
    /// Removes environment variable by its name and value.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be removed.</param>
    /// <param name="var">Environment variable to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetNuGetConfigSet operator -(DotNetNuGetConfigSet command, (string name, string value) var) => command.RemoveVars(var);
    
    /// <summary>
    /// Appends environment variables.
    /// </summary>
    /// <param name="command">The command to which environment variables will be added.</param>
    /// <param name="vars">Environment variables to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetNuGetConfigSet operator +(DotNetNuGetConfigSet command, IEnumerable<(string name, string value)> vars) => command.AddVars(vars);
    
    /// <summary>
    /// Removes environment variables by their name and value.
    /// </summary>
    /// <param name="command">The command to which environment variables will be removed.</param>
    /// <param name="vars">environment variables to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetNuGetConfigSet operator -(DotNetNuGetConfigSet command, IEnumerable<(string name, string value)> vars) => command.RemoveVars(vars);
}

[ExcludeFromCodeCoverage]
public partial record DotNetNuGetConfigUnset: ICommandLine
{
    /// <summary>
    /// Appends an argument.
    /// </summary>
    /// <param name="command">The command to which an argument will be added.</param>
    /// <param name="arg">Argument to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetNuGetConfigUnset operator +(DotNetNuGetConfigUnset command, string arg) => command.AddArgs(arg);
    
    /// <summary>
    /// Removes an argument by its name.
    /// </summary>
    /// <param name="command">The command to which an argument will be removed.</param>
    /// <param name="arg">Argument to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetNuGetConfigUnset operator -(DotNetNuGetConfigUnset command, string arg) => command.RemoveArgs(arg);

    /// <summary>
    /// Appends arguments.
    /// </summary>
    /// <param name="command">The command to which arguments will be added.</param>
    /// <param name="args">Arguments to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>    
    public static DotNetNuGetConfigUnset operator +(DotNetNuGetConfigUnset command, IEnumerable<string> args) => command.AddArgs(args);

    /// <summary>
    /// Removes arguments by their name.
    /// </summary>
    /// <param name="command">The command to which arguments will be removed.</param>
    /// <param name="args">Arguments to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetNuGetConfigUnset operator -(DotNetNuGetConfigUnset command, IEnumerable<string> args) => command.RemoveArgs(args);
    
    /// <summary>
    /// Appends an environment variable.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be added.</param>
    /// <param name="var">Environment variable to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetNuGetConfigUnset operator +(DotNetNuGetConfigUnset command, (string name, string value) var) => command.AddVars(var);
    
    /// <summary>
    /// Removes environment variable by its name and value.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be removed.</param>
    /// <param name="var">Environment variable to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetNuGetConfigUnset operator -(DotNetNuGetConfigUnset command, (string name, string value) var) => command.RemoveVars(var);
    
    /// <summary>
    /// Appends environment variables.
    /// </summary>
    /// <param name="command">The command to which environment variables will be added.</param>
    /// <param name="vars">Environment variables to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetNuGetConfigUnset operator +(DotNetNuGetConfigUnset command, IEnumerable<(string name, string value)> vars) => command.AddVars(vars);
    
    /// <summary>
    /// Removes environment variables by their name and value.
    /// </summary>
    /// <param name="command">The command to which environment variables will be removed.</param>
    /// <param name="vars">environment variables to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetNuGetConfigUnset operator -(DotNetNuGetConfigUnset command, IEnumerable<(string name, string value)> vars) => command.RemoveVars(vars);
}

[ExcludeFromCodeCoverage]
public partial record DotNetNuGetConfigPaths: ICommandLine
{
    /// <summary>
    /// Appends an argument.
    /// </summary>
    /// <param name="command">The command to which an argument will be added.</param>
    /// <param name="arg">Argument to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetNuGetConfigPaths operator +(DotNetNuGetConfigPaths command, string arg) => command.AddArgs(arg);
    
    /// <summary>
    /// Removes an argument by its name.
    /// </summary>
    /// <param name="command">The command to which an argument will be removed.</param>
    /// <param name="arg">Argument to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetNuGetConfigPaths operator -(DotNetNuGetConfigPaths command, string arg) => command.RemoveArgs(arg);

    /// <summary>
    /// Appends arguments.
    /// </summary>
    /// <param name="command">The command to which arguments will be added.</param>
    /// <param name="args">Arguments to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>    
    public static DotNetNuGetConfigPaths operator +(DotNetNuGetConfigPaths command, IEnumerable<string> args) => command.AddArgs(args);

    /// <summary>
    /// Removes arguments by their name.
    /// </summary>
    /// <param name="command">The command to which arguments will be removed.</param>
    /// <param name="args">Arguments to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetNuGetConfigPaths operator -(DotNetNuGetConfigPaths command, IEnumerable<string> args) => command.RemoveArgs(args);
    
    /// <summary>
    /// Appends an environment variable.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be added.</param>
    /// <param name="var">Environment variable to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetNuGetConfigPaths operator +(DotNetNuGetConfigPaths command, (string name, string value) var) => command.AddVars(var);
    
    /// <summary>
    /// Removes environment variable by its name and value.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be removed.</param>
    /// <param name="var">Environment variable to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetNuGetConfigPaths operator -(DotNetNuGetConfigPaths command, (string name, string value) var) => command.RemoveVars(var);
    
    /// <summary>
    /// Appends environment variables.
    /// </summary>
    /// <param name="command">The command to which environment variables will be added.</param>
    /// <param name="vars">Environment variables to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetNuGetConfigPaths operator +(DotNetNuGetConfigPaths command, IEnumerable<(string name, string value)> vars) => command.AddVars(vars);
    
    /// <summary>
    /// Removes environment variables by their name and value.
    /// </summary>
    /// <param name="command">The command to which environment variables will be removed.</param>
    /// <param name="vars">environment variables to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetNuGetConfigPaths operator -(DotNetNuGetConfigPaths command, IEnumerable<(string name, string value)> vars) => command.RemoveVars(vars);
}

[ExcludeFromCodeCoverage]
public partial record DotNetPackageSearch: ICommandLine
{
    /// <summary>
    /// Appends an argument.
    /// </summary>
    /// <param name="command">The command to which an argument will be added.</param>
    /// <param name="arg">Argument to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetPackageSearch operator +(DotNetPackageSearch command, string arg) => command.AddArgs(arg);
    
    /// <summary>
    /// Removes an argument by its name.
    /// </summary>
    /// <param name="command">The command to which an argument will be removed.</param>
    /// <param name="arg">Argument to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetPackageSearch operator -(DotNetPackageSearch command, string arg) => command.RemoveArgs(arg);

    /// <summary>
    /// Appends arguments.
    /// </summary>
    /// <param name="command">The command to which arguments will be added.</param>
    /// <param name="args">Arguments to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>    
    public static DotNetPackageSearch operator +(DotNetPackageSearch command, IEnumerable<string> args) => command.AddArgs(args);

    /// <summary>
    /// Removes arguments by their name.
    /// </summary>
    /// <param name="command">The command to which arguments will be removed.</param>
    /// <param name="args">Arguments to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetPackageSearch operator -(DotNetPackageSearch command, IEnumerable<string> args) => command.RemoveArgs(args);
    
    /// <summary>
    /// Appends an environment variable.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be added.</param>
    /// <param name="var">Environment variable to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetPackageSearch operator +(DotNetPackageSearch command, (string name, string value) var) => command.AddVars(var);
    
    /// <summary>
    /// Removes environment variable by its name and value.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be removed.</param>
    /// <param name="var">Environment variable to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetPackageSearch operator -(DotNetPackageSearch command, (string name, string value) var) => command.RemoveVars(var);
    
    /// <summary>
    /// Appends environment variables.
    /// </summary>
    /// <param name="command">The command to which environment variables will be added.</param>
    /// <param name="vars">Environment variables to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetPackageSearch operator +(DotNetPackageSearch command, IEnumerable<(string name, string value)> vars) => command.AddVars(vars);
    
    /// <summary>
    /// Removes environment variables by their name and value.
    /// </summary>
    /// <param name="command">The command to which environment variables will be removed.</param>
    /// <param name="vars">environment variables to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetPackageSearch operator -(DotNetPackageSearch command, IEnumerable<(string name, string value)> vars) => command.RemoveVars(vars);
}

[ExcludeFromCodeCoverage]
public partial record DotNetPack: ICommandLine
{
    /// <summary>
    /// Appends an argument.
    /// </summary>
    /// <param name="command">The command to which an argument will be added.</param>
    /// <param name="arg">Argument to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetPack operator +(DotNetPack command, string arg) => command.AddArgs(arg);
    
    /// <summary>
    /// Removes an argument by its name.
    /// </summary>
    /// <param name="command">The command to which an argument will be removed.</param>
    /// <param name="arg">Argument to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetPack operator -(DotNetPack command, string arg) => command.RemoveArgs(arg);

    /// <summary>
    /// Appends arguments.
    /// </summary>
    /// <param name="command">The command to which arguments will be added.</param>
    /// <param name="args">Arguments to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>    
    public static DotNetPack operator +(DotNetPack command, IEnumerable<string> args) => command.AddArgs(args);

    /// <summary>
    /// Removes arguments by their name.
    /// </summary>
    /// <param name="command">The command to which arguments will be removed.</param>
    /// <param name="args">Arguments to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetPack operator -(DotNetPack command, IEnumerable<string> args) => command.RemoveArgs(args);
    
    /// <summary>
    /// Appends an environment variable.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be added.</param>
    /// <param name="var">Environment variable to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetPack operator +(DotNetPack command, (string name, string value) var) => command.AddVars(var);
    
    /// <summary>
    /// Removes environment variable by its name and value.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be removed.</param>
    /// <param name="var">Environment variable to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetPack operator -(DotNetPack command, (string name, string value) var) => command.RemoveVars(var);
    
    /// <summary>
    /// Appends environment variables.
    /// </summary>
    /// <param name="command">The command to which environment variables will be added.</param>
    /// <param name="vars">Environment variables to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetPack operator +(DotNetPack command, IEnumerable<(string name, string value)> vars) => command.AddVars(vars);
    
    /// <summary>
    /// Removes environment variables by their name and value.
    /// </summary>
    /// <param name="command">The command to which environment variables will be removed.</param>
    /// <param name="vars">environment variables to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetPack operator -(DotNetPack command, IEnumerable<(string name, string value)> vars) => command.RemoveVars(vars);
}

[ExcludeFromCodeCoverage]
public partial record DotNetPublish: ICommandLine
{
    /// <summary>
    /// Appends an argument.
    /// </summary>
    /// <param name="command">The command to which an argument will be added.</param>
    /// <param name="arg">Argument to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetPublish operator +(DotNetPublish command, string arg) => command.AddArgs(arg);
    
    /// <summary>
    /// Removes an argument by its name.
    /// </summary>
    /// <param name="command">The command to which an argument will be removed.</param>
    /// <param name="arg">Argument to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetPublish operator -(DotNetPublish command, string arg) => command.RemoveArgs(arg);

    /// <summary>
    /// Appends arguments.
    /// </summary>
    /// <param name="command">The command to which arguments will be added.</param>
    /// <param name="args">Arguments to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>    
    public static DotNetPublish operator +(DotNetPublish command, IEnumerable<string> args) => command.AddArgs(args);

    /// <summary>
    /// Removes arguments by their name.
    /// </summary>
    /// <param name="command">The command to which arguments will be removed.</param>
    /// <param name="args">Arguments to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetPublish operator -(DotNetPublish command, IEnumerable<string> args) => command.RemoveArgs(args);
    
    /// <summary>
    /// Appends an environment variable.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be added.</param>
    /// <param name="var">Environment variable to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetPublish operator +(DotNetPublish command, (string name, string value) var) => command.AddVars(var);
    
    /// <summary>
    /// Removes environment variable by its name and value.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be removed.</param>
    /// <param name="var">Environment variable to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetPublish operator -(DotNetPublish command, (string name, string value) var) => command.RemoveVars(var);
    
    /// <summary>
    /// Appends environment variables.
    /// </summary>
    /// <param name="command">The command to which environment variables will be added.</param>
    /// <param name="vars">Environment variables to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetPublish operator +(DotNetPublish command, IEnumerable<(string name, string value)> vars) => command.AddVars(vars);
    
    /// <summary>
    /// Removes environment variables by their name and value.
    /// </summary>
    /// <param name="command">The command to which environment variables will be removed.</param>
    /// <param name="vars">environment variables to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetPublish operator -(DotNetPublish command, IEnumerable<(string name, string value)> vars) => command.RemoveVars(vars);
}

[ExcludeFromCodeCoverage]
public partial record DotNetRestore: ICommandLine
{
    /// <summary>
    /// Appends an argument.
    /// </summary>
    /// <param name="command">The command to which an argument will be added.</param>
    /// <param name="arg">Argument to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetRestore operator +(DotNetRestore command, string arg) => command.AddArgs(arg);
    
    /// <summary>
    /// Removes an argument by its name.
    /// </summary>
    /// <param name="command">The command to which an argument will be removed.</param>
    /// <param name="arg">Argument to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetRestore operator -(DotNetRestore command, string arg) => command.RemoveArgs(arg);

    /// <summary>
    /// Appends arguments.
    /// </summary>
    /// <param name="command">The command to which arguments will be added.</param>
    /// <param name="args">Arguments to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>    
    public static DotNetRestore operator +(DotNetRestore command, IEnumerable<string> args) => command.AddArgs(args);

    /// <summary>
    /// Removes arguments by their name.
    /// </summary>
    /// <param name="command">The command to which arguments will be removed.</param>
    /// <param name="args">Arguments to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetRestore operator -(DotNetRestore command, IEnumerable<string> args) => command.RemoveArgs(args);
    
    /// <summary>
    /// Appends an environment variable.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be added.</param>
    /// <param name="var">Environment variable to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetRestore operator +(DotNetRestore command, (string name, string value) var) => command.AddVars(var);
    
    /// <summary>
    /// Removes environment variable by its name and value.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be removed.</param>
    /// <param name="var">Environment variable to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetRestore operator -(DotNetRestore command, (string name, string value) var) => command.RemoveVars(var);
    
    /// <summary>
    /// Appends environment variables.
    /// </summary>
    /// <param name="command">The command to which environment variables will be added.</param>
    /// <param name="vars">Environment variables to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetRestore operator +(DotNetRestore command, IEnumerable<(string name, string value)> vars) => command.AddVars(vars);
    
    /// <summary>
    /// Removes environment variables by their name and value.
    /// </summary>
    /// <param name="command">The command to which environment variables will be removed.</param>
    /// <param name="vars">environment variables to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetRestore operator -(DotNetRestore command, IEnumerable<(string name, string value)> vars) => command.RemoveVars(vars);
}

[ExcludeFromCodeCoverage]
public partial record DotNetRun: ICommandLine
{
    /// <summary>
    /// Appends an argument.
    /// </summary>
    /// <param name="command">The command to which an argument will be added.</param>
    /// <param name="arg">Argument to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetRun operator +(DotNetRun command, string arg) => command.AddArgs(arg);
    
    /// <summary>
    /// Removes an argument by its name.
    /// </summary>
    /// <param name="command">The command to which an argument will be removed.</param>
    /// <param name="arg">Argument to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetRun operator -(DotNetRun command, string arg) => command.RemoveArgs(arg);

    /// <summary>
    /// Appends arguments.
    /// </summary>
    /// <param name="command">The command to which arguments will be added.</param>
    /// <param name="args">Arguments to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>    
    public static DotNetRun operator +(DotNetRun command, IEnumerable<string> args) => command.AddArgs(args);

    /// <summary>
    /// Removes arguments by their name.
    /// </summary>
    /// <param name="command">The command to which arguments will be removed.</param>
    /// <param name="args">Arguments to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetRun operator -(DotNetRun command, IEnumerable<string> args) => command.RemoveArgs(args);
    
    /// <summary>
    /// Appends an environment variable.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be added.</param>
    /// <param name="var">Environment variable to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetRun operator +(DotNetRun command, (string name, string value) var) => command.AddVars(var);
    
    /// <summary>
    /// Removes environment variable by its name and value.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be removed.</param>
    /// <param name="var">Environment variable to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetRun operator -(DotNetRun command, (string name, string value) var) => command.RemoveVars(var);
    
    /// <summary>
    /// Appends environment variables.
    /// </summary>
    /// <param name="command">The command to which environment variables will be added.</param>
    /// <param name="vars">Environment variables to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetRun operator +(DotNetRun command, IEnumerable<(string name, string value)> vars) => command.AddVars(vars);
    
    /// <summary>
    /// Removes environment variables by their name and value.
    /// </summary>
    /// <param name="command">The command to which environment variables will be removed.</param>
    /// <param name="vars">environment variables to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetRun operator -(DotNetRun command, IEnumerable<(string name, string value)> vars) => command.RemoveVars(vars);
}

[ExcludeFromCodeCoverage]
public partial record DotNetSdkCheck: ICommandLine
{
    /// <summary>
    /// Appends an argument.
    /// </summary>
    /// <param name="command">The command to which an argument will be added.</param>
    /// <param name="arg">Argument to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetSdkCheck operator +(DotNetSdkCheck command, string arg) => command.AddArgs(arg);
    
    /// <summary>
    /// Removes an argument by its name.
    /// </summary>
    /// <param name="command">The command to which an argument will be removed.</param>
    /// <param name="arg">Argument to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetSdkCheck operator -(DotNetSdkCheck command, string arg) => command.RemoveArgs(arg);

    /// <summary>
    /// Appends arguments.
    /// </summary>
    /// <param name="command">The command to which arguments will be added.</param>
    /// <param name="args">Arguments to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>    
    public static DotNetSdkCheck operator +(DotNetSdkCheck command, IEnumerable<string> args) => command.AddArgs(args);

    /// <summary>
    /// Removes arguments by their name.
    /// </summary>
    /// <param name="command">The command to which arguments will be removed.</param>
    /// <param name="args">Arguments to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetSdkCheck operator -(DotNetSdkCheck command, IEnumerable<string> args) => command.RemoveArgs(args);
    
    /// <summary>
    /// Appends an environment variable.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be added.</param>
    /// <param name="var">Environment variable to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetSdkCheck operator +(DotNetSdkCheck command, (string name, string value) var) => command.AddVars(var);
    
    /// <summary>
    /// Removes environment variable by its name and value.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be removed.</param>
    /// <param name="var">Environment variable to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetSdkCheck operator -(DotNetSdkCheck command, (string name, string value) var) => command.RemoveVars(var);
    
    /// <summary>
    /// Appends environment variables.
    /// </summary>
    /// <param name="command">The command to which environment variables will be added.</param>
    /// <param name="vars">Environment variables to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetSdkCheck operator +(DotNetSdkCheck command, IEnumerable<(string name, string value)> vars) => command.AddVars(vars);
    
    /// <summary>
    /// Removes environment variables by their name and value.
    /// </summary>
    /// <param name="command">The command to which environment variables will be removed.</param>
    /// <param name="vars">environment variables to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetSdkCheck operator -(DotNetSdkCheck command, IEnumerable<(string name, string value)> vars) => command.RemoveVars(vars);
}

[ExcludeFromCodeCoverage]
public partial record DotNetSlnList: ICommandLine
{
    /// <summary>
    /// Appends an argument.
    /// </summary>
    /// <param name="command">The command to which an argument will be added.</param>
    /// <param name="arg">Argument to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetSlnList operator +(DotNetSlnList command, string arg) => command.AddArgs(arg);
    
    /// <summary>
    /// Removes an argument by its name.
    /// </summary>
    /// <param name="command">The command to which an argument will be removed.</param>
    /// <param name="arg">Argument to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetSlnList operator -(DotNetSlnList command, string arg) => command.RemoveArgs(arg);

    /// <summary>
    /// Appends arguments.
    /// </summary>
    /// <param name="command">The command to which arguments will be added.</param>
    /// <param name="args">Arguments to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>    
    public static DotNetSlnList operator +(DotNetSlnList command, IEnumerable<string> args) => command.AddArgs(args);

    /// <summary>
    /// Removes arguments by their name.
    /// </summary>
    /// <param name="command">The command to which arguments will be removed.</param>
    /// <param name="args">Arguments to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetSlnList operator -(DotNetSlnList command, IEnumerable<string> args) => command.RemoveArgs(args);
    
    /// <summary>
    /// Appends an environment variable.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be added.</param>
    /// <param name="var">Environment variable to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetSlnList operator +(DotNetSlnList command, (string name, string value) var) => command.AddVars(var);
    
    /// <summary>
    /// Removes environment variable by its name and value.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be removed.</param>
    /// <param name="var">Environment variable to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetSlnList operator -(DotNetSlnList command, (string name, string value) var) => command.RemoveVars(var);
    
    /// <summary>
    /// Appends environment variables.
    /// </summary>
    /// <param name="command">The command to which environment variables will be added.</param>
    /// <param name="vars">Environment variables to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetSlnList operator +(DotNetSlnList command, IEnumerable<(string name, string value)> vars) => command.AddVars(vars);
    
    /// <summary>
    /// Removes environment variables by their name and value.
    /// </summary>
    /// <param name="command">The command to which environment variables will be removed.</param>
    /// <param name="vars">environment variables to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetSlnList operator -(DotNetSlnList command, IEnumerable<(string name, string value)> vars) => command.RemoveVars(vars);
}

[ExcludeFromCodeCoverage]
public partial record DotNetSlnAdd: ICommandLine
{
    /// <summary>
    /// Appends an argument.
    /// </summary>
    /// <param name="command">The command to which an argument will be added.</param>
    /// <param name="arg">Argument to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetSlnAdd operator +(DotNetSlnAdd command, string arg) => command.AddArgs(arg);
    
    /// <summary>
    /// Removes an argument by its name.
    /// </summary>
    /// <param name="command">The command to which an argument will be removed.</param>
    /// <param name="arg">Argument to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetSlnAdd operator -(DotNetSlnAdd command, string arg) => command.RemoveArgs(arg);

    /// <summary>
    /// Appends arguments.
    /// </summary>
    /// <param name="command">The command to which arguments will be added.</param>
    /// <param name="args">Arguments to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>    
    public static DotNetSlnAdd operator +(DotNetSlnAdd command, IEnumerable<string> args) => command.AddArgs(args);

    /// <summary>
    /// Removes arguments by their name.
    /// </summary>
    /// <param name="command">The command to which arguments will be removed.</param>
    /// <param name="args">Arguments to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetSlnAdd operator -(DotNetSlnAdd command, IEnumerable<string> args) => command.RemoveArgs(args);
    
    /// <summary>
    /// Appends an environment variable.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be added.</param>
    /// <param name="var">Environment variable to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetSlnAdd operator +(DotNetSlnAdd command, (string name, string value) var) => command.AddVars(var);
    
    /// <summary>
    /// Removes environment variable by its name and value.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be removed.</param>
    /// <param name="var">Environment variable to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetSlnAdd operator -(DotNetSlnAdd command, (string name, string value) var) => command.RemoveVars(var);
    
    /// <summary>
    /// Appends environment variables.
    /// </summary>
    /// <param name="command">The command to which environment variables will be added.</param>
    /// <param name="vars">Environment variables to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetSlnAdd operator +(DotNetSlnAdd command, IEnumerable<(string name, string value)> vars) => command.AddVars(vars);
    
    /// <summary>
    /// Removes environment variables by their name and value.
    /// </summary>
    /// <param name="command">The command to which environment variables will be removed.</param>
    /// <param name="vars">environment variables to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetSlnAdd operator -(DotNetSlnAdd command, IEnumerable<(string name, string value)> vars) => command.RemoveVars(vars);
}

[ExcludeFromCodeCoverage]
public partial record DotNetSlnRemove: ICommandLine
{
    /// <summary>
    /// Appends an argument.
    /// </summary>
    /// <param name="command">The command to which an argument will be added.</param>
    /// <param name="arg">Argument to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetSlnRemove operator +(DotNetSlnRemove command, string arg) => command.AddArgs(arg);
    
    /// <summary>
    /// Removes an argument by its name.
    /// </summary>
    /// <param name="command">The command to which an argument will be removed.</param>
    /// <param name="arg">Argument to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetSlnRemove operator -(DotNetSlnRemove command, string arg) => command.RemoveArgs(arg);

    /// <summary>
    /// Appends arguments.
    /// </summary>
    /// <param name="command">The command to which arguments will be added.</param>
    /// <param name="args">Arguments to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>    
    public static DotNetSlnRemove operator +(DotNetSlnRemove command, IEnumerable<string> args) => command.AddArgs(args);

    /// <summary>
    /// Removes arguments by their name.
    /// </summary>
    /// <param name="command">The command to which arguments will be removed.</param>
    /// <param name="args">Arguments to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetSlnRemove operator -(DotNetSlnRemove command, IEnumerable<string> args) => command.RemoveArgs(args);
    
    /// <summary>
    /// Appends an environment variable.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be added.</param>
    /// <param name="var">Environment variable to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetSlnRemove operator +(DotNetSlnRemove command, (string name, string value) var) => command.AddVars(var);
    
    /// <summary>
    /// Removes environment variable by its name and value.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be removed.</param>
    /// <param name="var">Environment variable to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetSlnRemove operator -(DotNetSlnRemove command, (string name, string value) var) => command.RemoveVars(var);
    
    /// <summary>
    /// Appends environment variables.
    /// </summary>
    /// <param name="command">The command to which environment variables will be added.</param>
    /// <param name="vars">Environment variables to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetSlnRemove operator +(DotNetSlnRemove command, IEnumerable<(string name, string value)> vars) => command.AddVars(vars);
    
    /// <summary>
    /// Removes environment variables by their name and value.
    /// </summary>
    /// <param name="command">The command to which environment variables will be removed.</param>
    /// <param name="vars">environment variables to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetSlnRemove operator -(DotNetSlnRemove command, IEnumerable<(string name, string value)> vars) => command.RemoveVars(vars);
}

[ExcludeFromCodeCoverage]
public partial record DotNetSlnMigrate: ICommandLine
{
    /// <summary>
    /// Appends an argument.
    /// </summary>
    /// <param name="command">The command to which an argument will be added.</param>
    /// <param name="arg">Argument to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetSlnMigrate operator +(DotNetSlnMigrate command, string arg) => command.AddArgs(arg);
    
    /// <summary>
    /// Removes an argument by its name.
    /// </summary>
    /// <param name="command">The command to which an argument will be removed.</param>
    /// <param name="arg">Argument to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetSlnMigrate operator -(DotNetSlnMigrate command, string arg) => command.RemoveArgs(arg);

    /// <summary>
    /// Appends arguments.
    /// </summary>
    /// <param name="command">The command to which arguments will be added.</param>
    /// <param name="args">Arguments to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>    
    public static DotNetSlnMigrate operator +(DotNetSlnMigrate command, IEnumerable<string> args) => command.AddArgs(args);

    /// <summary>
    /// Removes arguments by their name.
    /// </summary>
    /// <param name="command">The command to which arguments will be removed.</param>
    /// <param name="args">Arguments to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetSlnMigrate operator -(DotNetSlnMigrate command, IEnumerable<string> args) => command.RemoveArgs(args);
    
    /// <summary>
    /// Appends an environment variable.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be added.</param>
    /// <param name="var">Environment variable to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetSlnMigrate operator +(DotNetSlnMigrate command, (string name, string value) var) => command.AddVars(var);
    
    /// <summary>
    /// Removes environment variable by its name and value.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be removed.</param>
    /// <param name="var">Environment variable to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetSlnMigrate operator -(DotNetSlnMigrate command, (string name, string value) var) => command.RemoveVars(var);
    
    /// <summary>
    /// Appends environment variables.
    /// </summary>
    /// <param name="command">The command to which environment variables will be added.</param>
    /// <param name="vars">Environment variables to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetSlnMigrate operator +(DotNetSlnMigrate command, IEnumerable<(string name, string value)> vars) => command.AddVars(vars);
    
    /// <summary>
    /// Removes environment variables by their name and value.
    /// </summary>
    /// <param name="command">The command to which environment variables will be removed.</param>
    /// <param name="vars">environment variables to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetSlnMigrate operator -(DotNetSlnMigrate command, IEnumerable<(string name, string value)> vars) => command.RemoveVars(vars);
}

[ExcludeFromCodeCoverage]
public partial record DotNetStore: ICommandLine
{
    /// <summary>
    /// Appends an argument.
    /// </summary>
    /// <param name="command">The command to which an argument will be added.</param>
    /// <param name="arg">Argument to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetStore operator +(DotNetStore command, string arg) => command.AddArgs(arg);
    
    /// <summary>
    /// Removes an argument by its name.
    /// </summary>
    /// <param name="command">The command to which an argument will be removed.</param>
    /// <param name="arg">Argument to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetStore operator -(DotNetStore command, string arg) => command.RemoveArgs(arg);

    /// <summary>
    /// Appends arguments.
    /// </summary>
    /// <param name="command">The command to which arguments will be added.</param>
    /// <param name="args">Arguments to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>    
    public static DotNetStore operator +(DotNetStore command, IEnumerable<string> args) => command.AddArgs(args);

    /// <summary>
    /// Removes arguments by their name.
    /// </summary>
    /// <param name="command">The command to which arguments will be removed.</param>
    /// <param name="args">Arguments to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetStore operator -(DotNetStore command, IEnumerable<string> args) => command.RemoveArgs(args);
    
    /// <summary>
    /// Appends an environment variable.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be added.</param>
    /// <param name="var">Environment variable to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetStore operator +(DotNetStore command, (string name, string value) var) => command.AddVars(var);
    
    /// <summary>
    /// Removes environment variable by its name and value.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be removed.</param>
    /// <param name="var">Environment variable to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetStore operator -(DotNetStore command, (string name, string value) var) => command.RemoveVars(var);
    
    /// <summary>
    /// Appends environment variables.
    /// </summary>
    /// <param name="command">The command to which environment variables will be added.</param>
    /// <param name="vars">Environment variables to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetStore operator +(DotNetStore command, IEnumerable<(string name, string value)> vars) => command.AddVars(vars);
    
    /// <summary>
    /// Removes environment variables by their name and value.
    /// </summary>
    /// <param name="command">The command to which environment variables will be removed.</param>
    /// <param name="vars">environment variables to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetStore operator -(DotNetStore command, IEnumerable<(string name, string value)> vars) => command.RemoveVars(vars);
}

[ExcludeFromCodeCoverage]
public partial record DotNetTest: ICommandLine
{
    /// <summary>
    /// Appends an argument.
    /// </summary>
    /// <param name="command">The command to which an argument will be added.</param>
    /// <param name="arg">Argument to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetTest operator +(DotNetTest command, string arg) => command.AddArgs(arg);
    
    /// <summary>
    /// Removes an argument by its name.
    /// </summary>
    /// <param name="command">The command to which an argument will be removed.</param>
    /// <param name="arg">Argument to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetTest operator -(DotNetTest command, string arg) => command.RemoveArgs(arg);

    /// <summary>
    /// Appends arguments.
    /// </summary>
    /// <param name="command">The command to which arguments will be added.</param>
    /// <param name="args">Arguments to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>    
    public static DotNetTest operator +(DotNetTest command, IEnumerable<string> args) => command.AddArgs(args);

    /// <summary>
    /// Removes arguments by their name.
    /// </summary>
    /// <param name="command">The command to which arguments will be removed.</param>
    /// <param name="args">Arguments to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetTest operator -(DotNetTest command, IEnumerable<string> args) => command.RemoveArgs(args);
    
    /// <summary>
    /// Appends an environment variable.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be added.</param>
    /// <param name="var">Environment variable to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetTest operator +(DotNetTest command, (string name, string value) var) => command.AddVars(var);
    
    /// <summary>
    /// Removes environment variable by its name and value.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be removed.</param>
    /// <param name="var">Environment variable to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetTest operator -(DotNetTest command, (string name, string value) var) => command.RemoveVars(var);
    
    /// <summary>
    /// Appends environment variables.
    /// </summary>
    /// <param name="command">The command to which environment variables will be added.</param>
    /// <param name="vars">Environment variables to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetTest operator +(DotNetTest command, IEnumerable<(string name, string value)> vars) => command.AddVars(vars);
    
    /// <summary>
    /// Removes environment variables by their name and value.
    /// </summary>
    /// <param name="command">The command to which environment variables will be removed.</param>
    /// <param name="vars">environment variables to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetTest operator -(DotNetTest command, IEnumerable<(string name, string value)> vars) => command.RemoveVars(vars);
}

[ExcludeFromCodeCoverage]
public partial record DotNetToolInstall: ICommandLine
{
    /// <summary>
    /// Appends an argument.
    /// </summary>
    /// <param name="command">The command to which an argument will be added.</param>
    /// <param name="arg">Argument to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetToolInstall operator +(DotNetToolInstall command, string arg) => command.AddArgs(arg);
    
    /// <summary>
    /// Removes an argument by its name.
    /// </summary>
    /// <param name="command">The command to which an argument will be removed.</param>
    /// <param name="arg">Argument to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetToolInstall operator -(DotNetToolInstall command, string arg) => command.RemoveArgs(arg);

    /// <summary>
    /// Appends arguments.
    /// </summary>
    /// <param name="command">The command to which arguments will be added.</param>
    /// <param name="args">Arguments to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>    
    public static DotNetToolInstall operator +(DotNetToolInstall command, IEnumerable<string> args) => command.AddArgs(args);

    /// <summary>
    /// Removes arguments by their name.
    /// </summary>
    /// <param name="command">The command to which arguments will be removed.</param>
    /// <param name="args">Arguments to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetToolInstall operator -(DotNetToolInstall command, IEnumerable<string> args) => command.RemoveArgs(args);
    
    /// <summary>
    /// Appends an environment variable.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be added.</param>
    /// <param name="var">Environment variable to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetToolInstall operator +(DotNetToolInstall command, (string name, string value) var) => command.AddVars(var);
    
    /// <summary>
    /// Removes environment variable by its name and value.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be removed.</param>
    /// <param name="var">Environment variable to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetToolInstall operator -(DotNetToolInstall command, (string name, string value) var) => command.RemoveVars(var);
    
    /// <summary>
    /// Appends environment variables.
    /// </summary>
    /// <param name="command">The command to which environment variables will be added.</param>
    /// <param name="vars">Environment variables to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetToolInstall operator +(DotNetToolInstall command, IEnumerable<(string name, string value)> vars) => command.AddVars(vars);
    
    /// <summary>
    /// Removes environment variables by their name and value.
    /// </summary>
    /// <param name="command">The command to which environment variables will be removed.</param>
    /// <param name="vars">environment variables to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetToolInstall operator -(DotNetToolInstall command, IEnumerable<(string name, string value)> vars) => command.RemoveVars(vars);
}

[ExcludeFromCodeCoverage]
public partial record DotNetToolList: ICommandLine
{
    /// <summary>
    /// Appends an argument.
    /// </summary>
    /// <param name="command">The command to which an argument will be added.</param>
    /// <param name="arg">Argument to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetToolList operator +(DotNetToolList command, string arg) => command.AddArgs(arg);
    
    /// <summary>
    /// Removes an argument by its name.
    /// </summary>
    /// <param name="command">The command to which an argument will be removed.</param>
    /// <param name="arg">Argument to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetToolList operator -(DotNetToolList command, string arg) => command.RemoveArgs(arg);

    /// <summary>
    /// Appends arguments.
    /// </summary>
    /// <param name="command">The command to which arguments will be added.</param>
    /// <param name="args">Arguments to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>    
    public static DotNetToolList operator +(DotNetToolList command, IEnumerable<string> args) => command.AddArgs(args);

    /// <summary>
    /// Removes arguments by their name.
    /// </summary>
    /// <param name="command">The command to which arguments will be removed.</param>
    /// <param name="args">Arguments to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetToolList operator -(DotNetToolList command, IEnumerable<string> args) => command.RemoveArgs(args);
    
    /// <summary>
    /// Appends an environment variable.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be added.</param>
    /// <param name="var">Environment variable to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetToolList operator +(DotNetToolList command, (string name, string value) var) => command.AddVars(var);
    
    /// <summary>
    /// Removes environment variable by its name and value.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be removed.</param>
    /// <param name="var">Environment variable to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetToolList operator -(DotNetToolList command, (string name, string value) var) => command.RemoveVars(var);
    
    /// <summary>
    /// Appends environment variables.
    /// </summary>
    /// <param name="command">The command to which environment variables will be added.</param>
    /// <param name="vars">Environment variables to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetToolList operator +(DotNetToolList command, IEnumerable<(string name, string value)> vars) => command.AddVars(vars);
    
    /// <summary>
    /// Removes environment variables by their name and value.
    /// </summary>
    /// <param name="command">The command to which environment variables will be removed.</param>
    /// <param name="vars">environment variables to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetToolList operator -(DotNetToolList command, IEnumerable<(string name, string value)> vars) => command.RemoveVars(vars);
}

[ExcludeFromCodeCoverage]
public partial record DotNetToolRestore: ICommandLine
{
    /// <summary>
    /// Appends an argument.
    /// </summary>
    /// <param name="command">The command to which an argument will be added.</param>
    /// <param name="arg">Argument to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetToolRestore operator +(DotNetToolRestore command, string arg) => command.AddArgs(arg);
    
    /// <summary>
    /// Removes an argument by its name.
    /// </summary>
    /// <param name="command">The command to which an argument will be removed.</param>
    /// <param name="arg">Argument to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetToolRestore operator -(DotNetToolRestore command, string arg) => command.RemoveArgs(arg);

    /// <summary>
    /// Appends arguments.
    /// </summary>
    /// <param name="command">The command to which arguments will be added.</param>
    /// <param name="args">Arguments to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>    
    public static DotNetToolRestore operator +(DotNetToolRestore command, IEnumerable<string> args) => command.AddArgs(args);

    /// <summary>
    /// Removes arguments by their name.
    /// </summary>
    /// <param name="command">The command to which arguments will be removed.</param>
    /// <param name="args">Arguments to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetToolRestore operator -(DotNetToolRestore command, IEnumerable<string> args) => command.RemoveArgs(args);
    
    /// <summary>
    /// Appends an environment variable.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be added.</param>
    /// <param name="var">Environment variable to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetToolRestore operator +(DotNetToolRestore command, (string name, string value) var) => command.AddVars(var);
    
    /// <summary>
    /// Removes environment variable by its name and value.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be removed.</param>
    /// <param name="var">Environment variable to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetToolRestore operator -(DotNetToolRestore command, (string name, string value) var) => command.RemoveVars(var);
    
    /// <summary>
    /// Appends environment variables.
    /// </summary>
    /// <param name="command">The command to which environment variables will be added.</param>
    /// <param name="vars">Environment variables to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetToolRestore operator +(DotNetToolRestore command, IEnumerable<(string name, string value)> vars) => command.AddVars(vars);
    
    /// <summary>
    /// Removes environment variables by their name and value.
    /// </summary>
    /// <param name="command">The command to which environment variables will be removed.</param>
    /// <param name="vars">environment variables to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetToolRestore operator -(DotNetToolRestore command, IEnumerable<(string name, string value)> vars) => command.RemoveVars(vars);
}

[ExcludeFromCodeCoverage]
public partial record DotNetToolRun: ICommandLine
{
    /// <summary>
    /// Appends an argument.
    /// </summary>
    /// <param name="command">The command to which an argument will be added.</param>
    /// <param name="arg">Argument to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetToolRun operator +(DotNetToolRun command, string arg) => command.AddArgs(arg);
    
    /// <summary>
    /// Removes an argument by its name.
    /// </summary>
    /// <param name="command">The command to which an argument will be removed.</param>
    /// <param name="arg">Argument to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetToolRun operator -(DotNetToolRun command, string arg) => command.RemoveArgs(arg);

    /// <summary>
    /// Appends arguments.
    /// </summary>
    /// <param name="command">The command to which arguments will be added.</param>
    /// <param name="args">Arguments to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>    
    public static DotNetToolRun operator +(DotNetToolRun command, IEnumerable<string> args) => command.AddArgs(args);

    /// <summary>
    /// Removes arguments by their name.
    /// </summary>
    /// <param name="command">The command to which arguments will be removed.</param>
    /// <param name="args">Arguments to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetToolRun operator -(DotNetToolRun command, IEnumerable<string> args) => command.RemoveArgs(args);
    
    /// <summary>
    /// Appends an environment variable.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be added.</param>
    /// <param name="var">Environment variable to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetToolRun operator +(DotNetToolRun command, (string name, string value) var) => command.AddVars(var);
    
    /// <summary>
    /// Removes environment variable by its name and value.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be removed.</param>
    /// <param name="var">Environment variable to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetToolRun operator -(DotNetToolRun command, (string name, string value) var) => command.RemoveVars(var);
    
    /// <summary>
    /// Appends environment variables.
    /// </summary>
    /// <param name="command">The command to which environment variables will be added.</param>
    /// <param name="vars">Environment variables to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetToolRun operator +(DotNetToolRun command, IEnumerable<(string name, string value)> vars) => command.AddVars(vars);
    
    /// <summary>
    /// Removes environment variables by their name and value.
    /// </summary>
    /// <param name="command">The command to which environment variables will be removed.</param>
    /// <param name="vars">environment variables to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetToolRun operator -(DotNetToolRun command, IEnumerable<(string name, string value)> vars) => command.RemoveVars(vars);
}

[ExcludeFromCodeCoverage]
public partial record DotNetToolSearch: ICommandLine
{
    /// <summary>
    /// Appends an argument.
    /// </summary>
    /// <param name="command">The command to which an argument will be added.</param>
    /// <param name="arg">Argument to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetToolSearch operator +(DotNetToolSearch command, string arg) => command.AddArgs(arg);
    
    /// <summary>
    /// Removes an argument by its name.
    /// </summary>
    /// <param name="command">The command to which an argument will be removed.</param>
    /// <param name="arg">Argument to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetToolSearch operator -(DotNetToolSearch command, string arg) => command.RemoveArgs(arg);

    /// <summary>
    /// Appends arguments.
    /// </summary>
    /// <param name="command">The command to which arguments will be added.</param>
    /// <param name="args">Arguments to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>    
    public static DotNetToolSearch operator +(DotNetToolSearch command, IEnumerable<string> args) => command.AddArgs(args);

    /// <summary>
    /// Removes arguments by their name.
    /// </summary>
    /// <param name="command">The command to which arguments will be removed.</param>
    /// <param name="args">Arguments to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetToolSearch operator -(DotNetToolSearch command, IEnumerable<string> args) => command.RemoveArgs(args);
    
    /// <summary>
    /// Appends an environment variable.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be added.</param>
    /// <param name="var">Environment variable to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetToolSearch operator +(DotNetToolSearch command, (string name, string value) var) => command.AddVars(var);
    
    /// <summary>
    /// Removes environment variable by its name and value.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be removed.</param>
    /// <param name="var">Environment variable to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetToolSearch operator -(DotNetToolSearch command, (string name, string value) var) => command.RemoveVars(var);
    
    /// <summary>
    /// Appends environment variables.
    /// </summary>
    /// <param name="command">The command to which environment variables will be added.</param>
    /// <param name="vars">Environment variables to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetToolSearch operator +(DotNetToolSearch command, IEnumerable<(string name, string value)> vars) => command.AddVars(vars);
    
    /// <summary>
    /// Removes environment variables by their name and value.
    /// </summary>
    /// <param name="command">The command to which environment variables will be removed.</param>
    /// <param name="vars">environment variables to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetToolSearch operator -(DotNetToolSearch command, IEnumerable<(string name, string value)> vars) => command.RemoveVars(vars);
}

[ExcludeFromCodeCoverage]
public partial record DotNetToolUninstall: ICommandLine
{
    /// <summary>
    /// Appends an argument.
    /// </summary>
    /// <param name="command">The command to which an argument will be added.</param>
    /// <param name="arg">Argument to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetToolUninstall operator +(DotNetToolUninstall command, string arg) => command.AddArgs(arg);
    
    /// <summary>
    /// Removes an argument by its name.
    /// </summary>
    /// <param name="command">The command to which an argument will be removed.</param>
    /// <param name="arg">Argument to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetToolUninstall operator -(DotNetToolUninstall command, string arg) => command.RemoveArgs(arg);

    /// <summary>
    /// Appends arguments.
    /// </summary>
    /// <param name="command">The command to which arguments will be added.</param>
    /// <param name="args">Arguments to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>    
    public static DotNetToolUninstall operator +(DotNetToolUninstall command, IEnumerable<string> args) => command.AddArgs(args);

    /// <summary>
    /// Removes arguments by their name.
    /// </summary>
    /// <param name="command">The command to which arguments will be removed.</param>
    /// <param name="args">Arguments to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetToolUninstall operator -(DotNetToolUninstall command, IEnumerable<string> args) => command.RemoveArgs(args);
    
    /// <summary>
    /// Appends an environment variable.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be added.</param>
    /// <param name="var">Environment variable to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetToolUninstall operator +(DotNetToolUninstall command, (string name, string value) var) => command.AddVars(var);
    
    /// <summary>
    /// Removes environment variable by its name and value.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be removed.</param>
    /// <param name="var">Environment variable to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetToolUninstall operator -(DotNetToolUninstall command, (string name, string value) var) => command.RemoveVars(var);
    
    /// <summary>
    /// Appends environment variables.
    /// </summary>
    /// <param name="command">The command to which environment variables will be added.</param>
    /// <param name="vars">Environment variables to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetToolUninstall operator +(DotNetToolUninstall command, IEnumerable<(string name, string value)> vars) => command.AddVars(vars);
    
    /// <summary>
    /// Removes environment variables by their name and value.
    /// </summary>
    /// <param name="command">The command to which environment variables will be removed.</param>
    /// <param name="vars">environment variables to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetToolUninstall operator -(DotNetToolUninstall command, IEnumerable<(string name, string value)> vars) => command.RemoveVars(vars);
}

[ExcludeFromCodeCoverage]
public partial record DotNetToolUpdate: ICommandLine
{
    /// <summary>
    /// Appends an argument.
    /// </summary>
    /// <param name="command">The command to which an argument will be added.</param>
    /// <param name="arg">Argument to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetToolUpdate operator +(DotNetToolUpdate command, string arg) => command.AddArgs(arg);
    
    /// <summary>
    /// Removes an argument by its name.
    /// </summary>
    /// <param name="command">The command to which an argument will be removed.</param>
    /// <param name="arg">Argument to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetToolUpdate operator -(DotNetToolUpdate command, string arg) => command.RemoveArgs(arg);

    /// <summary>
    /// Appends arguments.
    /// </summary>
    /// <param name="command">The command to which arguments will be added.</param>
    /// <param name="args">Arguments to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>    
    public static DotNetToolUpdate operator +(DotNetToolUpdate command, IEnumerable<string> args) => command.AddArgs(args);

    /// <summary>
    /// Removes arguments by their name.
    /// </summary>
    /// <param name="command">The command to which arguments will be removed.</param>
    /// <param name="args">Arguments to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetToolUpdate operator -(DotNetToolUpdate command, IEnumerable<string> args) => command.RemoveArgs(args);
    
    /// <summary>
    /// Appends an environment variable.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be added.</param>
    /// <param name="var">Environment variable to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetToolUpdate operator +(DotNetToolUpdate command, (string name, string value) var) => command.AddVars(var);
    
    /// <summary>
    /// Removes environment variable by its name and value.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be removed.</param>
    /// <param name="var">Environment variable to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetToolUpdate operator -(DotNetToolUpdate command, (string name, string value) var) => command.RemoveVars(var);
    
    /// <summary>
    /// Appends environment variables.
    /// </summary>
    /// <param name="command">The command to which environment variables will be added.</param>
    /// <param name="vars">Environment variables to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetToolUpdate operator +(DotNetToolUpdate command, IEnumerable<(string name, string value)> vars) => command.AddVars(vars);
    
    /// <summary>
    /// Removes environment variables by their name and value.
    /// </summary>
    /// <param name="command">The command to which environment variables will be removed.</param>
    /// <param name="vars">environment variables to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetToolUpdate operator -(DotNetToolUpdate command, IEnumerable<(string name, string value)> vars) => command.RemoveVars(vars);
}

[ExcludeFromCodeCoverage]
public partial record VSTest: ICommandLine
{
    /// <summary>
    /// Appends an argument.
    /// </summary>
    /// <param name="command">The command to which an argument will be added.</param>
    /// <param name="arg">Argument to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static VSTest operator +(VSTest command, string arg) => command.AddArgs(arg);
    
    /// <summary>
    /// Removes an argument by its name.
    /// </summary>
    /// <param name="command">The command to which an argument will be removed.</param>
    /// <param name="arg">Argument to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static VSTest operator -(VSTest command, string arg) => command.RemoveArgs(arg);

    /// <summary>
    /// Appends arguments.
    /// </summary>
    /// <param name="command">The command to which arguments will be added.</param>
    /// <param name="args">Arguments to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>    
    public static VSTest operator +(VSTest command, IEnumerable<string> args) => command.AddArgs(args);

    /// <summary>
    /// Removes arguments by their name.
    /// </summary>
    /// <param name="command">The command to which arguments will be removed.</param>
    /// <param name="args">Arguments to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static VSTest operator -(VSTest command, IEnumerable<string> args) => command.RemoveArgs(args);
    
    /// <summary>
    /// Appends an environment variable.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be added.</param>
    /// <param name="var">Environment variable to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static VSTest operator +(VSTest command, (string name, string value) var) => command.AddVars(var);
    
    /// <summary>
    /// Removes environment variable by its name and value.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be removed.</param>
    /// <param name="var">Environment variable to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static VSTest operator -(VSTest command, (string name, string value) var) => command.RemoveVars(var);
    
    /// <summary>
    /// Appends environment variables.
    /// </summary>
    /// <param name="command">The command to which environment variables will be added.</param>
    /// <param name="vars">Environment variables to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static VSTest operator +(VSTest command, IEnumerable<(string name, string value)> vars) => command.AddVars(vars);
    
    /// <summary>
    /// Removes environment variables by their name and value.
    /// </summary>
    /// <param name="command">The command to which environment variables will be removed.</param>
    /// <param name="vars">environment variables to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static VSTest operator -(VSTest command, IEnumerable<(string name, string value)> vars) => command.RemoveVars(vars);
}

[ExcludeFromCodeCoverage]
public partial record DotNetWorkload: ICommandLine
{
    /// <summary>
    /// Appends an argument.
    /// </summary>
    /// <param name="command">The command to which an argument will be added.</param>
    /// <param name="arg">Argument to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetWorkload operator +(DotNetWorkload command, string arg) => command.AddArgs(arg);
    
    /// <summary>
    /// Removes an argument by its name.
    /// </summary>
    /// <param name="command">The command to which an argument will be removed.</param>
    /// <param name="arg">Argument to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetWorkload operator -(DotNetWorkload command, string arg) => command.RemoveArgs(arg);

    /// <summary>
    /// Appends arguments.
    /// </summary>
    /// <param name="command">The command to which arguments will be added.</param>
    /// <param name="args">Arguments to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>    
    public static DotNetWorkload operator +(DotNetWorkload command, IEnumerable<string> args) => command.AddArgs(args);

    /// <summary>
    /// Removes arguments by their name.
    /// </summary>
    /// <param name="command">The command to which arguments will be removed.</param>
    /// <param name="args">Arguments to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetWorkload operator -(DotNetWorkload command, IEnumerable<string> args) => command.RemoveArgs(args);
    
    /// <summary>
    /// Appends an environment variable.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be added.</param>
    /// <param name="var">Environment variable to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetWorkload operator +(DotNetWorkload command, (string name, string value) var) => command.AddVars(var);
    
    /// <summary>
    /// Removes environment variable by its name and value.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be removed.</param>
    /// <param name="var">Environment variable to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetWorkload operator -(DotNetWorkload command, (string name, string value) var) => command.RemoveVars(var);
    
    /// <summary>
    /// Appends environment variables.
    /// </summary>
    /// <param name="command">The command to which environment variables will be added.</param>
    /// <param name="vars">Environment variables to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetWorkload operator +(DotNetWorkload command, IEnumerable<(string name, string value)> vars) => command.AddVars(vars);
    
    /// <summary>
    /// Removes environment variables by their name and value.
    /// </summary>
    /// <param name="command">The command to which environment variables will be removed.</param>
    /// <param name="vars">environment variables to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetWorkload operator -(DotNetWorkload command, IEnumerable<(string name, string value)> vars) => command.RemoveVars(vars);
}

[ExcludeFromCodeCoverage]
public partial record DotNetWorkloadConfig: ICommandLine
{
    /// <summary>
    /// Appends an argument.
    /// </summary>
    /// <param name="command">The command to which an argument will be added.</param>
    /// <param name="arg">Argument to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetWorkloadConfig operator +(DotNetWorkloadConfig command, string arg) => command.AddArgs(arg);
    
    /// <summary>
    /// Removes an argument by its name.
    /// </summary>
    /// <param name="command">The command to which an argument will be removed.</param>
    /// <param name="arg">Argument to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetWorkloadConfig operator -(DotNetWorkloadConfig command, string arg) => command.RemoveArgs(arg);

    /// <summary>
    /// Appends arguments.
    /// </summary>
    /// <param name="command">The command to which arguments will be added.</param>
    /// <param name="args">Arguments to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>    
    public static DotNetWorkloadConfig operator +(DotNetWorkloadConfig command, IEnumerable<string> args) => command.AddArgs(args);

    /// <summary>
    /// Removes arguments by their name.
    /// </summary>
    /// <param name="command">The command to which arguments will be removed.</param>
    /// <param name="args">Arguments to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetWorkloadConfig operator -(DotNetWorkloadConfig command, IEnumerable<string> args) => command.RemoveArgs(args);
    
    /// <summary>
    /// Appends an environment variable.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be added.</param>
    /// <param name="var">Environment variable to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetWorkloadConfig operator +(DotNetWorkloadConfig command, (string name, string value) var) => command.AddVars(var);
    
    /// <summary>
    /// Removes environment variable by its name and value.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be removed.</param>
    /// <param name="var">Environment variable to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetWorkloadConfig operator -(DotNetWorkloadConfig command, (string name, string value) var) => command.RemoveVars(var);
    
    /// <summary>
    /// Appends environment variables.
    /// </summary>
    /// <param name="command">The command to which environment variables will be added.</param>
    /// <param name="vars">Environment variables to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetWorkloadConfig operator +(DotNetWorkloadConfig command, IEnumerable<(string name, string value)> vars) => command.AddVars(vars);
    
    /// <summary>
    /// Removes environment variables by their name and value.
    /// </summary>
    /// <param name="command">The command to which environment variables will be removed.</param>
    /// <param name="vars">environment variables to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetWorkloadConfig operator -(DotNetWorkloadConfig command, IEnumerable<(string name, string value)> vars) => command.RemoveVars(vars);
}

[ExcludeFromCodeCoverage]
public partial record DotNetWorkloadInstall: ICommandLine
{
    /// <summary>
    /// Appends an argument.
    /// </summary>
    /// <param name="command">The command to which an argument will be added.</param>
    /// <param name="arg">Argument to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetWorkloadInstall operator +(DotNetWorkloadInstall command, string arg) => command.AddArgs(arg);
    
    /// <summary>
    /// Removes an argument by its name.
    /// </summary>
    /// <param name="command">The command to which an argument will be removed.</param>
    /// <param name="arg">Argument to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetWorkloadInstall operator -(DotNetWorkloadInstall command, string arg) => command.RemoveArgs(arg);

    /// <summary>
    /// Appends arguments.
    /// </summary>
    /// <param name="command">The command to which arguments will be added.</param>
    /// <param name="args">Arguments to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>    
    public static DotNetWorkloadInstall operator +(DotNetWorkloadInstall command, IEnumerable<string> args) => command.AddArgs(args);

    /// <summary>
    /// Removes arguments by their name.
    /// </summary>
    /// <param name="command">The command to which arguments will be removed.</param>
    /// <param name="args">Arguments to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetWorkloadInstall operator -(DotNetWorkloadInstall command, IEnumerable<string> args) => command.RemoveArgs(args);
    
    /// <summary>
    /// Appends an environment variable.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be added.</param>
    /// <param name="var">Environment variable to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetWorkloadInstall operator +(DotNetWorkloadInstall command, (string name, string value) var) => command.AddVars(var);
    
    /// <summary>
    /// Removes environment variable by its name and value.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be removed.</param>
    /// <param name="var">Environment variable to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetWorkloadInstall operator -(DotNetWorkloadInstall command, (string name, string value) var) => command.RemoveVars(var);
    
    /// <summary>
    /// Appends environment variables.
    /// </summary>
    /// <param name="command">The command to which environment variables will be added.</param>
    /// <param name="vars">Environment variables to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetWorkloadInstall operator +(DotNetWorkloadInstall command, IEnumerable<(string name, string value)> vars) => command.AddVars(vars);
    
    /// <summary>
    /// Removes environment variables by their name and value.
    /// </summary>
    /// <param name="command">The command to which environment variables will be removed.</param>
    /// <param name="vars">environment variables to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetWorkloadInstall operator -(DotNetWorkloadInstall command, IEnumerable<(string name, string value)> vars) => command.RemoveVars(vars);
}

[ExcludeFromCodeCoverage]
public partial record DotNetWorkloadList: ICommandLine
{
    /// <summary>
    /// Appends an argument.
    /// </summary>
    /// <param name="command">The command to which an argument will be added.</param>
    /// <param name="arg">Argument to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetWorkloadList operator +(DotNetWorkloadList command, string arg) => command.AddArgs(arg);
    
    /// <summary>
    /// Removes an argument by its name.
    /// </summary>
    /// <param name="command">The command to which an argument will be removed.</param>
    /// <param name="arg">Argument to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetWorkloadList operator -(DotNetWorkloadList command, string arg) => command.RemoveArgs(arg);

    /// <summary>
    /// Appends arguments.
    /// </summary>
    /// <param name="command">The command to which arguments will be added.</param>
    /// <param name="args">Arguments to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>    
    public static DotNetWorkloadList operator +(DotNetWorkloadList command, IEnumerable<string> args) => command.AddArgs(args);

    /// <summary>
    /// Removes arguments by their name.
    /// </summary>
    /// <param name="command">The command to which arguments will be removed.</param>
    /// <param name="args">Arguments to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetWorkloadList operator -(DotNetWorkloadList command, IEnumerable<string> args) => command.RemoveArgs(args);
    
    /// <summary>
    /// Appends an environment variable.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be added.</param>
    /// <param name="var">Environment variable to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetWorkloadList operator +(DotNetWorkloadList command, (string name, string value) var) => command.AddVars(var);
    
    /// <summary>
    /// Removes environment variable by its name and value.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be removed.</param>
    /// <param name="var">Environment variable to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetWorkloadList operator -(DotNetWorkloadList command, (string name, string value) var) => command.RemoveVars(var);
    
    /// <summary>
    /// Appends environment variables.
    /// </summary>
    /// <param name="command">The command to which environment variables will be added.</param>
    /// <param name="vars">Environment variables to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetWorkloadList operator +(DotNetWorkloadList command, IEnumerable<(string name, string value)> vars) => command.AddVars(vars);
    
    /// <summary>
    /// Removes environment variables by their name and value.
    /// </summary>
    /// <param name="command">The command to which environment variables will be removed.</param>
    /// <param name="vars">environment variables to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetWorkloadList operator -(DotNetWorkloadList command, IEnumerable<(string name, string value)> vars) => command.RemoveVars(vars);
}

[ExcludeFromCodeCoverage]
public partial record DotNetWorkloadRepair: ICommandLine
{
    /// <summary>
    /// Appends an argument.
    /// </summary>
    /// <param name="command">The command to which an argument will be added.</param>
    /// <param name="arg">Argument to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetWorkloadRepair operator +(DotNetWorkloadRepair command, string arg) => command.AddArgs(arg);
    
    /// <summary>
    /// Removes an argument by its name.
    /// </summary>
    /// <param name="command">The command to which an argument will be removed.</param>
    /// <param name="arg">Argument to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetWorkloadRepair operator -(DotNetWorkloadRepair command, string arg) => command.RemoveArgs(arg);

    /// <summary>
    /// Appends arguments.
    /// </summary>
    /// <param name="command">The command to which arguments will be added.</param>
    /// <param name="args">Arguments to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>    
    public static DotNetWorkloadRepair operator +(DotNetWorkloadRepair command, IEnumerable<string> args) => command.AddArgs(args);

    /// <summary>
    /// Removes arguments by their name.
    /// </summary>
    /// <param name="command">The command to which arguments will be removed.</param>
    /// <param name="args">Arguments to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetWorkloadRepair operator -(DotNetWorkloadRepair command, IEnumerable<string> args) => command.RemoveArgs(args);
    
    /// <summary>
    /// Appends an environment variable.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be added.</param>
    /// <param name="var">Environment variable to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetWorkloadRepair operator +(DotNetWorkloadRepair command, (string name, string value) var) => command.AddVars(var);
    
    /// <summary>
    /// Removes environment variable by its name and value.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be removed.</param>
    /// <param name="var">Environment variable to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetWorkloadRepair operator -(DotNetWorkloadRepair command, (string name, string value) var) => command.RemoveVars(var);
    
    /// <summary>
    /// Appends environment variables.
    /// </summary>
    /// <param name="command">The command to which environment variables will be added.</param>
    /// <param name="vars">Environment variables to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetWorkloadRepair operator +(DotNetWorkloadRepair command, IEnumerable<(string name, string value)> vars) => command.AddVars(vars);
    
    /// <summary>
    /// Removes environment variables by their name and value.
    /// </summary>
    /// <param name="command">The command to which environment variables will be removed.</param>
    /// <param name="vars">environment variables to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetWorkloadRepair operator -(DotNetWorkloadRepair command, IEnumerable<(string name, string value)> vars) => command.RemoveVars(vars);
}

[ExcludeFromCodeCoverage]
public partial record DotNetWorkloadRestore: ICommandLine
{
    /// <summary>
    /// Appends an argument.
    /// </summary>
    /// <param name="command">The command to which an argument will be added.</param>
    /// <param name="arg">Argument to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetWorkloadRestore operator +(DotNetWorkloadRestore command, string arg) => command.AddArgs(arg);
    
    /// <summary>
    /// Removes an argument by its name.
    /// </summary>
    /// <param name="command">The command to which an argument will be removed.</param>
    /// <param name="arg">Argument to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetWorkloadRestore operator -(DotNetWorkloadRestore command, string arg) => command.RemoveArgs(arg);

    /// <summary>
    /// Appends arguments.
    /// </summary>
    /// <param name="command">The command to which arguments will be added.</param>
    /// <param name="args">Arguments to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>    
    public static DotNetWorkloadRestore operator +(DotNetWorkloadRestore command, IEnumerable<string> args) => command.AddArgs(args);

    /// <summary>
    /// Removes arguments by their name.
    /// </summary>
    /// <param name="command">The command to which arguments will be removed.</param>
    /// <param name="args">Arguments to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetWorkloadRestore operator -(DotNetWorkloadRestore command, IEnumerable<string> args) => command.RemoveArgs(args);
    
    /// <summary>
    /// Appends an environment variable.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be added.</param>
    /// <param name="var">Environment variable to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetWorkloadRestore operator +(DotNetWorkloadRestore command, (string name, string value) var) => command.AddVars(var);
    
    /// <summary>
    /// Removes environment variable by its name and value.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be removed.</param>
    /// <param name="var">Environment variable to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetWorkloadRestore operator -(DotNetWorkloadRestore command, (string name, string value) var) => command.RemoveVars(var);
    
    /// <summary>
    /// Appends environment variables.
    /// </summary>
    /// <param name="command">The command to which environment variables will be added.</param>
    /// <param name="vars">Environment variables to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetWorkloadRestore operator +(DotNetWorkloadRestore command, IEnumerable<(string name, string value)> vars) => command.AddVars(vars);
    
    /// <summary>
    /// Removes environment variables by their name and value.
    /// </summary>
    /// <param name="command">The command to which environment variables will be removed.</param>
    /// <param name="vars">environment variables to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetWorkloadRestore operator -(DotNetWorkloadRestore command, IEnumerable<(string name, string value)> vars) => command.RemoveVars(vars);
}

[ExcludeFromCodeCoverage]
public partial record DotNetWorkloadSearch: ICommandLine
{
    /// <summary>
    /// Appends an argument.
    /// </summary>
    /// <param name="command">The command to which an argument will be added.</param>
    /// <param name="arg">Argument to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetWorkloadSearch operator +(DotNetWorkloadSearch command, string arg) => command.AddArgs(arg);
    
    /// <summary>
    /// Removes an argument by its name.
    /// </summary>
    /// <param name="command">The command to which an argument will be removed.</param>
    /// <param name="arg">Argument to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetWorkloadSearch operator -(DotNetWorkloadSearch command, string arg) => command.RemoveArgs(arg);

    /// <summary>
    /// Appends arguments.
    /// </summary>
    /// <param name="command">The command to which arguments will be added.</param>
    /// <param name="args">Arguments to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>    
    public static DotNetWorkloadSearch operator +(DotNetWorkloadSearch command, IEnumerable<string> args) => command.AddArgs(args);

    /// <summary>
    /// Removes arguments by their name.
    /// </summary>
    /// <param name="command">The command to which arguments will be removed.</param>
    /// <param name="args">Arguments to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetWorkloadSearch operator -(DotNetWorkloadSearch command, IEnumerable<string> args) => command.RemoveArgs(args);
    
    /// <summary>
    /// Appends an environment variable.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be added.</param>
    /// <param name="var">Environment variable to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetWorkloadSearch operator +(DotNetWorkloadSearch command, (string name, string value) var) => command.AddVars(var);
    
    /// <summary>
    /// Removes environment variable by its name and value.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be removed.</param>
    /// <param name="var">Environment variable to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetWorkloadSearch operator -(DotNetWorkloadSearch command, (string name, string value) var) => command.RemoveVars(var);
    
    /// <summary>
    /// Appends environment variables.
    /// </summary>
    /// <param name="command">The command to which environment variables will be added.</param>
    /// <param name="vars">Environment variables to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetWorkloadSearch operator +(DotNetWorkloadSearch command, IEnumerable<(string name, string value)> vars) => command.AddVars(vars);
    
    /// <summary>
    /// Removes environment variables by their name and value.
    /// </summary>
    /// <param name="command">The command to which environment variables will be removed.</param>
    /// <param name="vars">environment variables to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetWorkloadSearch operator -(DotNetWorkloadSearch command, IEnumerable<(string name, string value)> vars) => command.RemoveVars(vars);
}

[ExcludeFromCodeCoverage]
public partial record DotNetWorkloadUninstall: ICommandLine
{
    /// <summary>
    /// Appends an argument.
    /// </summary>
    /// <param name="command">The command to which an argument will be added.</param>
    /// <param name="arg">Argument to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetWorkloadUninstall operator +(DotNetWorkloadUninstall command, string arg) => command.AddArgs(arg);
    
    /// <summary>
    /// Removes an argument by its name.
    /// </summary>
    /// <param name="command">The command to which an argument will be removed.</param>
    /// <param name="arg">Argument to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetWorkloadUninstall operator -(DotNetWorkloadUninstall command, string arg) => command.RemoveArgs(arg);

    /// <summary>
    /// Appends arguments.
    /// </summary>
    /// <param name="command">The command to which arguments will be added.</param>
    /// <param name="args">Arguments to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>    
    public static DotNetWorkloadUninstall operator +(DotNetWorkloadUninstall command, IEnumerable<string> args) => command.AddArgs(args);

    /// <summary>
    /// Removes arguments by their name.
    /// </summary>
    /// <param name="command">The command to which arguments will be removed.</param>
    /// <param name="args">Arguments to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetWorkloadUninstall operator -(DotNetWorkloadUninstall command, IEnumerable<string> args) => command.RemoveArgs(args);
    
    /// <summary>
    /// Appends an environment variable.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be added.</param>
    /// <param name="var">Environment variable to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetWorkloadUninstall operator +(DotNetWorkloadUninstall command, (string name, string value) var) => command.AddVars(var);
    
    /// <summary>
    /// Removes environment variable by its name and value.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be removed.</param>
    /// <param name="var">Environment variable to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetWorkloadUninstall operator -(DotNetWorkloadUninstall command, (string name, string value) var) => command.RemoveVars(var);
    
    /// <summary>
    /// Appends environment variables.
    /// </summary>
    /// <param name="command">The command to which environment variables will be added.</param>
    /// <param name="vars">Environment variables to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetWorkloadUninstall operator +(DotNetWorkloadUninstall command, IEnumerable<(string name, string value)> vars) => command.AddVars(vars);
    
    /// <summary>
    /// Removes environment variables by their name and value.
    /// </summary>
    /// <param name="command">The command to which environment variables will be removed.</param>
    /// <param name="vars">environment variables to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetWorkloadUninstall operator -(DotNetWorkloadUninstall command, IEnumerable<(string name, string value)> vars) => command.RemoveVars(vars);
}

[ExcludeFromCodeCoverage]
public partial record DotNetWorkloadUpdate: ICommandLine
{
    /// <summary>
    /// Appends an argument.
    /// </summary>
    /// <param name="command">The command to which an argument will be added.</param>
    /// <param name="arg">Argument to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetWorkloadUpdate operator +(DotNetWorkloadUpdate command, string arg) => command.AddArgs(arg);
    
    /// <summary>
    /// Removes an argument by its name.
    /// </summary>
    /// <param name="command">The command to which an argument will be removed.</param>
    /// <param name="arg">Argument to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetWorkloadUpdate operator -(DotNetWorkloadUpdate command, string arg) => command.RemoveArgs(arg);

    /// <summary>
    /// Appends arguments.
    /// </summary>
    /// <param name="command">The command to which arguments will be added.</param>
    /// <param name="args">Arguments to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>    
    public static DotNetWorkloadUpdate operator +(DotNetWorkloadUpdate command, IEnumerable<string> args) => command.AddArgs(args);

    /// <summary>
    /// Removes arguments by their name.
    /// </summary>
    /// <param name="command">The command to which arguments will be removed.</param>
    /// <param name="args">Arguments to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetWorkloadUpdate operator -(DotNetWorkloadUpdate command, IEnumerable<string> args) => command.RemoveArgs(args);
    
    /// <summary>
    /// Appends an environment variable.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be added.</param>
    /// <param name="var">Environment variable to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetWorkloadUpdate operator +(DotNetWorkloadUpdate command, (string name, string value) var) => command.AddVars(var);
    
    /// <summary>
    /// Removes environment variable by its name and value.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be removed.</param>
    /// <param name="var">Environment variable to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetWorkloadUpdate operator -(DotNetWorkloadUpdate command, (string name, string value) var) => command.RemoveVars(var);
    
    /// <summary>
    /// Appends environment variables.
    /// </summary>
    /// <param name="command">The command to which environment variables will be added.</param>
    /// <param name="vars">Environment variables to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetWorkloadUpdate operator +(DotNetWorkloadUpdate command, IEnumerable<(string name, string value)> vars) => command.AddVars(vars);
    
    /// <summary>
    /// Removes environment variables by their name and value.
    /// </summary>
    /// <param name="command">The command to which environment variables will be removed.</param>
    /// <param name="vars">environment variables to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetWorkloadUpdate operator -(DotNetWorkloadUpdate command, IEnumerable<(string name, string value)> vars) => command.RemoveVars(vars);
}

[ExcludeFromCodeCoverage]
public partial record DotNetCsi: ICommandLine
{
    /// <summary>
    /// Appends an argument.
    /// </summary>
    /// <param name="command">The command to which an argument will be added.</param>
    /// <param name="arg">Argument to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetCsi operator +(DotNetCsi command, string arg) => command.AddArgs(arg);
    
    /// <summary>
    /// Removes an argument by its name.
    /// </summary>
    /// <param name="command">The command to which an argument will be removed.</param>
    /// <param name="arg">Argument to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetCsi operator -(DotNetCsi command, string arg) => command.RemoveArgs(arg);

    /// <summary>
    /// Appends arguments.
    /// </summary>
    /// <param name="command">The command to which arguments will be added.</param>
    /// <param name="args">Arguments to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>    
    public static DotNetCsi operator +(DotNetCsi command, IEnumerable<string> args) => command.AddArgs(args);

    /// <summary>
    /// Removes arguments by their name.
    /// </summary>
    /// <param name="command">The command to which arguments will be removed.</param>
    /// <param name="args">Arguments to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetCsi operator -(DotNetCsi command, IEnumerable<string> args) => command.RemoveArgs(args);
    
    /// <summary>
    /// Appends an environment variable.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be added.</param>
    /// <param name="var">Environment variable to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetCsi operator +(DotNetCsi command, (string name, string value) var) => command.AddVars(var);
    
    /// <summary>
    /// Removes environment variable by its name and value.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be removed.</param>
    /// <param name="var">Environment variable to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetCsi operator -(DotNetCsi command, (string name, string value) var) => command.RemoveVars(var);
    
    /// <summary>
    /// Appends environment variables.
    /// </summary>
    /// <param name="command">The command to which environment variables will be added.</param>
    /// <param name="vars">Environment variables to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetCsi operator +(DotNetCsi command, IEnumerable<(string name, string value)> vars) => command.AddVars(vars);
    
    /// <summary>
    /// Removes environment variables by their name and value.
    /// </summary>
    /// <param name="command">The command to which environment variables will be removed.</param>
    /// <param name="vars">environment variables to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DotNetCsi operator -(DotNetCsi command, IEnumerable<(string name, string value)> vars) => command.RemoveVars(vars);
}

[ExcludeFromCodeCoverage]
public partial record DockerCustom: ICommandLine
{
    /// <summary>
    /// Appends an argument.
    /// </summary>
    /// <param name="command">The command to which an argument will be added.</param>
    /// <param name="arg">Argument to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerCustom operator +(DockerCustom command, string arg) => command.AddArgs(arg);
    
    /// <summary>
    /// Removes an argument by its name.
    /// </summary>
    /// <param name="command">The command to which an argument will be removed.</param>
    /// <param name="arg">Argument to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerCustom operator -(DockerCustom command, string arg) => command.RemoveArgs(arg);

    /// <summary>
    /// Appends arguments.
    /// </summary>
    /// <param name="command">The command to which arguments will be added.</param>
    /// <param name="args">Arguments to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>    
    public static DockerCustom operator +(DockerCustom command, IEnumerable<string> args) => command.AddArgs(args);

    /// <summary>
    /// Removes arguments by their name.
    /// </summary>
    /// <param name="command">The command to which arguments will be removed.</param>
    /// <param name="args">Arguments to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerCustom operator -(DockerCustom command, IEnumerable<string> args) => command.RemoveArgs(args);
    
    /// <summary>
    /// Appends an environment variable.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be added.</param>
    /// <param name="var">Environment variable to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerCustom operator +(DockerCustom command, (string name, string value) var) => command.AddVars(var);
    
    /// <summary>
    /// Removes environment variable by its name and value.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be removed.</param>
    /// <param name="var">Environment variable to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerCustom operator -(DockerCustom command, (string name, string value) var) => command.RemoveVars(var);
    
    /// <summary>
    /// Appends environment variables.
    /// </summary>
    /// <param name="command">The command to which environment variables will be added.</param>
    /// <param name="vars">Environment variables to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerCustom operator +(DockerCustom command, IEnumerable<(string name, string value)> vars) => command.AddVars(vars);
    
    /// <summary>
    /// Removes environment variables by their name and value.
    /// </summary>
    /// <param name="command">The command to which environment variables will be removed.</param>
    /// <param name="vars">environment variables to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerCustom operator -(DockerCustom command, IEnumerable<(string name, string value)> vars) => command.RemoveVars(vars);
}

[ExcludeFromCodeCoverage]
public partial record DockerRun: ICommandLine
{
    /// <summary>
    /// Appends an argument.
    /// </summary>
    /// <param name="command">The command to which an argument will be added.</param>
    /// <param name="arg">Argument to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerRun operator +(DockerRun command, string arg) => command.AddArgs(arg);
    
    /// <summary>
    /// Removes an argument by its name.
    /// </summary>
    /// <param name="command">The command to which an argument will be removed.</param>
    /// <param name="arg">Argument to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerRun operator -(DockerRun command, string arg) => command.RemoveArgs(arg);

    /// <summary>
    /// Appends arguments.
    /// </summary>
    /// <param name="command">The command to which arguments will be added.</param>
    /// <param name="args">Arguments to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>    
    public static DockerRun operator +(DockerRun command, IEnumerable<string> args) => command.AddArgs(args);

    /// <summary>
    /// Removes arguments by their name.
    /// </summary>
    /// <param name="command">The command to which arguments will be removed.</param>
    /// <param name="args">Arguments to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerRun operator -(DockerRun command, IEnumerable<string> args) => command.RemoveArgs(args);
    
    /// <summary>
    /// Appends an environment variable.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be added.</param>
    /// <param name="var">Environment variable to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerRun operator +(DockerRun command, (string name, string value) var) => command.AddVars(var);
    
    /// <summary>
    /// Removes environment variable by its name and value.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be removed.</param>
    /// <param name="var">Environment variable to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerRun operator -(DockerRun command, (string name, string value) var) => command.RemoveVars(var);
    
    /// <summary>
    /// Appends environment variables.
    /// </summary>
    /// <param name="command">The command to which environment variables will be added.</param>
    /// <param name="vars">Environment variables to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerRun operator +(DockerRun command, IEnumerable<(string name, string value)> vars) => command.AddVars(vars);
    
    /// <summary>
    /// Removes environment variables by their name and value.
    /// </summary>
    /// <param name="command">The command to which environment variables will be removed.</param>
    /// <param name="vars">environment variables to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerRun operator -(DockerRun command, IEnumerable<(string name, string value)> vars) => command.RemoveVars(vars);
}

[ExcludeFromCodeCoverage]
public partial record DockerCreate: ICommandLine
{
    /// <summary>
    /// Appends an argument.
    /// </summary>
    /// <param name="command">The command to which an argument will be added.</param>
    /// <param name="arg">Argument to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerCreate operator +(DockerCreate command, string arg) => command.AddArgs(arg);
    
    /// <summary>
    /// Removes an argument by its name.
    /// </summary>
    /// <param name="command">The command to which an argument will be removed.</param>
    /// <param name="arg">Argument to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerCreate operator -(DockerCreate command, string arg) => command.RemoveArgs(arg);

    /// <summary>
    /// Appends arguments.
    /// </summary>
    /// <param name="command">The command to which arguments will be added.</param>
    /// <param name="args">Arguments to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>    
    public static DockerCreate operator +(DockerCreate command, IEnumerable<string> args) => command.AddArgs(args);

    /// <summary>
    /// Removes arguments by their name.
    /// </summary>
    /// <param name="command">The command to which arguments will be removed.</param>
    /// <param name="args">Arguments to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerCreate operator -(DockerCreate command, IEnumerable<string> args) => command.RemoveArgs(args);
    
    /// <summary>
    /// Appends an environment variable.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be added.</param>
    /// <param name="var">Environment variable to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerCreate operator +(DockerCreate command, (string name, string value) var) => command.AddVars(var);
    
    /// <summary>
    /// Removes environment variable by its name and value.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be removed.</param>
    /// <param name="var">Environment variable to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerCreate operator -(DockerCreate command, (string name, string value) var) => command.RemoveVars(var);
    
    /// <summary>
    /// Appends environment variables.
    /// </summary>
    /// <param name="command">The command to which environment variables will be added.</param>
    /// <param name="vars">Environment variables to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerCreate operator +(DockerCreate command, IEnumerable<(string name, string value)> vars) => command.AddVars(vars);
    
    /// <summary>
    /// Removes environment variables by their name and value.
    /// </summary>
    /// <param name="command">The command to which environment variables will be removed.</param>
    /// <param name="vars">environment variables to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerCreate operator -(DockerCreate command, IEnumerable<(string name, string value)> vars) => command.RemoveVars(vars);
}

[ExcludeFromCodeCoverage]
public partial record DockerExec: ICommandLine
{
    /// <summary>
    /// Appends an argument.
    /// </summary>
    /// <param name="command">The command to which an argument will be added.</param>
    /// <param name="arg">Argument to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerExec operator +(DockerExec command, string arg) => command.AddArgs(arg);
    
    /// <summary>
    /// Removes an argument by its name.
    /// </summary>
    /// <param name="command">The command to which an argument will be removed.</param>
    /// <param name="arg">Argument to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerExec operator -(DockerExec command, string arg) => command.RemoveArgs(arg);

    /// <summary>
    /// Appends arguments.
    /// </summary>
    /// <param name="command">The command to which arguments will be added.</param>
    /// <param name="args">Arguments to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>    
    public static DockerExec operator +(DockerExec command, IEnumerable<string> args) => command.AddArgs(args);

    /// <summary>
    /// Removes arguments by their name.
    /// </summary>
    /// <param name="command">The command to which arguments will be removed.</param>
    /// <param name="args">Arguments to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerExec operator -(DockerExec command, IEnumerable<string> args) => command.RemoveArgs(args);
    
    /// <summary>
    /// Appends an environment variable.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be added.</param>
    /// <param name="var">Environment variable to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerExec operator +(DockerExec command, (string name, string value) var) => command.AddVars(var);
    
    /// <summary>
    /// Removes environment variable by its name and value.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be removed.</param>
    /// <param name="var">Environment variable to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerExec operator -(DockerExec command, (string name, string value) var) => command.RemoveVars(var);
    
    /// <summary>
    /// Appends environment variables.
    /// </summary>
    /// <param name="command">The command to which environment variables will be added.</param>
    /// <param name="vars">Environment variables to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerExec operator +(DockerExec command, IEnumerable<(string name, string value)> vars) => command.AddVars(vars);
    
    /// <summary>
    /// Removes environment variables by their name and value.
    /// </summary>
    /// <param name="command">The command to which environment variables will be removed.</param>
    /// <param name="vars">environment variables to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerExec operator -(DockerExec command, IEnumerable<(string name, string value)> vars) => command.RemoveVars(vars);
}

[ExcludeFromCodeCoverage]
public partial record DockerPs: ICommandLine
{
    /// <summary>
    /// Appends an argument.
    /// </summary>
    /// <param name="command">The command to which an argument will be added.</param>
    /// <param name="arg">Argument to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerPs operator +(DockerPs command, string arg) => command.AddArgs(arg);
    
    /// <summary>
    /// Removes an argument by its name.
    /// </summary>
    /// <param name="command">The command to which an argument will be removed.</param>
    /// <param name="arg">Argument to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerPs operator -(DockerPs command, string arg) => command.RemoveArgs(arg);

    /// <summary>
    /// Appends arguments.
    /// </summary>
    /// <param name="command">The command to which arguments will be added.</param>
    /// <param name="args">Arguments to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>    
    public static DockerPs operator +(DockerPs command, IEnumerable<string> args) => command.AddArgs(args);

    /// <summary>
    /// Removes arguments by their name.
    /// </summary>
    /// <param name="command">The command to which arguments will be removed.</param>
    /// <param name="args">Arguments to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerPs operator -(DockerPs command, IEnumerable<string> args) => command.RemoveArgs(args);
    
    /// <summary>
    /// Appends an environment variable.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be added.</param>
    /// <param name="var">Environment variable to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerPs operator +(DockerPs command, (string name, string value) var) => command.AddVars(var);
    
    /// <summary>
    /// Removes environment variable by its name and value.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be removed.</param>
    /// <param name="var">Environment variable to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerPs operator -(DockerPs command, (string name, string value) var) => command.RemoveVars(var);
    
    /// <summary>
    /// Appends environment variables.
    /// </summary>
    /// <param name="command">The command to which environment variables will be added.</param>
    /// <param name="vars">Environment variables to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerPs operator +(DockerPs command, IEnumerable<(string name, string value)> vars) => command.AddVars(vars);
    
    /// <summary>
    /// Removes environment variables by their name and value.
    /// </summary>
    /// <param name="command">The command to which environment variables will be removed.</param>
    /// <param name="vars">environment variables to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerPs operator -(DockerPs command, IEnumerable<(string name, string value)> vars) => command.RemoveVars(vars);
}

[ExcludeFromCodeCoverage]
public partial record DockerLogs: ICommandLine
{
    /// <summary>
    /// Appends an argument.
    /// </summary>
    /// <param name="command">The command to which an argument will be added.</param>
    /// <param name="arg">Argument to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerLogs operator +(DockerLogs command, string arg) => command.AddArgs(arg);
    
    /// <summary>
    /// Removes an argument by its name.
    /// </summary>
    /// <param name="command">The command to which an argument will be removed.</param>
    /// <param name="arg">Argument to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerLogs operator -(DockerLogs command, string arg) => command.RemoveArgs(arg);

    /// <summary>
    /// Appends arguments.
    /// </summary>
    /// <param name="command">The command to which arguments will be added.</param>
    /// <param name="args">Arguments to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>    
    public static DockerLogs operator +(DockerLogs command, IEnumerable<string> args) => command.AddArgs(args);

    /// <summary>
    /// Removes arguments by their name.
    /// </summary>
    /// <param name="command">The command to which arguments will be removed.</param>
    /// <param name="args">Arguments to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerLogs operator -(DockerLogs command, IEnumerable<string> args) => command.RemoveArgs(args);
    
    /// <summary>
    /// Appends an environment variable.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be added.</param>
    /// <param name="var">Environment variable to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerLogs operator +(DockerLogs command, (string name, string value) var) => command.AddVars(var);
    
    /// <summary>
    /// Removes environment variable by its name and value.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be removed.</param>
    /// <param name="var">Environment variable to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerLogs operator -(DockerLogs command, (string name, string value) var) => command.RemoveVars(var);
    
    /// <summary>
    /// Appends environment variables.
    /// </summary>
    /// <param name="command">The command to which environment variables will be added.</param>
    /// <param name="vars">Environment variables to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerLogs operator +(DockerLogs command, IEnumerable<(string name, string value)> vars) => command.AddVars(vars);
    
    /// <summary>
    /// Removes environment variables by their name and value.
    /// </summary>
    /// <param name="command">The command to which environment variables will be removed.</param>
    /// <param name="vars">environment variables to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerLogs operator -(DockerLogs command, IEnumerable<(string name, string value)> vars) => command.RemoveVars(vars);
}

[ExcludeFromCodeCoverage]
public partial record DockerBuild: ICommandLine
{
    /// <summary>
    /// Appends an argument.
    /// </summary>
    /// <param name="command">The command to which an argument will be added.</param>
    /// <param name="arg">Argument to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerBuild operator +(DockerBuild command, string arg) => command.AddArgs(arg);
    
    /// <summary>
    /// Removes an argument by its name.
    /// </summary>
    /// <param name="command">The command to which an argument will be removed.</param>
    /// <param name="arg">Argument to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerBuild operator -(DockerBuild command, string arg) => command.RemoveArgs(arg);

    /// <summary>
    /// Appends arguments.
    /// </summary>
    /// <param name="command">The command to which arguments will be added.</param>
    /// <param name="args">Arguments to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>    
    public static DockerBuild operator +(DockerBuild command, IEnumerable<string> args) => command.AddArgs(args);

    /// <summary>
    /// Removes arguments by their name.
    /// </summary>
    /// <param name="command">The command to which arguments will be removed.</param>
    /// <param name="args">Arguments to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerBuild operator -(DockerBuild command, IEnumerable<string> args) => command.RemoveArgs(args);
    
    /// <summary>
    /// Appends an environment variable.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be added.</param>
    /// <param name="var">Environment variable to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerBuild operator +(DockerBuild command, (string name, string value) var) => command.AddVars(var);
    
    /// <summary>
    /// Removes environment variable by its name and value.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be removed.</param>
    /// <param name="var">Environment variable to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerBuild operator -(DockerBuild command, (string name, string value) var) => command.RemoveVars(var);
    
    /// <summary>
    /// Appends environment variables.
    /// </summary>
    /// <param name="command">The command to which environment variables will be added.</param>
    /// <param name="vars">Environment variables to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerBuild operator +(DockerBuild command, IEnumerable<(string name, string value)> vars) => command.AddVars(vars);
    
    /// <summary>
    /// Removes environment variables by their name and value.
    /// </summary>
    /// <param name="command">The command to which environment variables will be removed.</param>
    /// <param name="vars">environment variables to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerBuild operator -(DockerBuild command, IEnumerable<(string name, string value)> vars) => command.RemoveVars(vars);
}

[ExcludeFromCodeCoverage]
public partial record DockerPull: ICommandLine
{
    /// <summary>
    /// Appends an argument.
    /// </summary>
    /// <param name="command">The command to which an argument will be added.</param>
    /// <param name="arg">Argument to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerPull operator +(DockerPull command, string arg) => command.AddArgs(arg);
    
    /// <summary>
    /// Removes an argument by its name.
    /// </summary>
    /// <param name="command">The command to which an argument will be removed.</param>
    /// <param name="arg">Argument to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerPull operator -(DockerPull command, string arg) => command.RemoveArgs(arg);

    /// <summary>
    /// Appends arguments.
    /// </summary>
    /// <param name="command">The command to which arguments will be added.</param>
    /// <param name="args">Arguments to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>    
    public static DockerPull operator +(DockerPull command, IEnumerable<string> args) => command.AddArgs(args);

    /// <summary>
    /// Removes arguments by their name.
    /// </summary>
    /// <param name="command">The command to which arguments will be removed.</param>
    /// <param name="args">Arguments to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerPull operator -(DockerPull command, IEnumerable<string> args) => command.RemoveArgs(args);
    
    /// <summary>
    /// Appends an environment variable.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be added.</param>
    /// <param name="var">Environment variable to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerPull operator +(DockerPull command, (string name, string value) var) => command.AddVars(var);
    
    /// <summary>
    /// Removes environment variable by its name and value.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be removed.</param>
    /// <param name="var">Environment variable to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerPull operator -(DockerPull command, (string name, string value) var) => command.RemoveVars(var);
    
    /// <summary>
    /// Appends environment variables.
    /// </summary>
    /// <param name="command">The command to which environment variables will be added.</param>
    /// <param name="vars">Environment variables to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerPull operator +(DockerPull command, IEnumerable<(string name, string value)> vars) => command.AddVars(vars);
    
    /// <summary>
    /// Removes environment variables by their name and value.
    /// </summary>
    /// <param name="command">The command to which environment variables will be removed.</param>
    /// <param name="vars">environment variables to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerPull operator -(DockerPull command, IEnumerable<(string name, string value)> vars) => command.RemoveVars(vars);
}

[ExcludeFromCodeCoverage]
public partial record DockerPush: ICommandLine
{
    /// <summary>
    /// Appends an argument.
    /// </summary>
    /// <param name="command">The command to which an argument will be added.</param>
    /// <param name="arg">Argument to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerPush operator +(DockerPush command, string arg) => command.AddArgs(arg);
    
    /// <summary>
    /// Removes an argument by its name.
    /// </summary>
    /// <param name="command">The command to which an argument will be removed.</param>
    /// <param name="arg">Argument to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerPush operator -(DockerPush command, string arg) => command.RemoveArgs(arg);

    /// <summary>
    /// Appends arguments.
    /// </summary>
    /// <param name="command">The command to which arguments will be added.</param>
    /// <param name="args">Arguments to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>    
    public static DockerPush operator +(DockerPush command, IEnumerable<string> args) => command.AddArgs(args);

    /// <summary>
    /// Removes arguments by their name.
    /// </summary>
    /// <param name="command">The command to which arguments will be removed.</param>
    /// <param name="args">Arguments to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerPush operator -(DockerPush command, IEnumerable<string> args) => command.RemoveArgs(args);
    
    /// <summary>
    /// Appends an environment variable.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be added.</param>
    /// <param name="var">Environment variable to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerPush operator +(DockerPush command, (string name, string value) var) => command.AddVars(var);
    
    /// <summary>
    /// Removes environment variable by its name and value.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be removed.</param>
    /// <param name="var">Environment variable to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerPush operator -(DockerPush command, (string name, string value) var) => command.RemoveVars(var);
    
    /// <summary>
    /// Appends environment variables.
    /// </summary>
    /// <param name="command">The command to which environment variables will be added.</param>
    /// <param name="vars">Environment variables to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerPush operator +(DockerPush command, IEnumerable<(string name, string value)> vars) => command.AddVars(vars);
    
    /// <summary>
    /// Removes environment variables by their name and value.
    /// </summary>
    /// <param name="command">The command to which environment variables will be removed.</param>
    /// <param name="vars">environment variables to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerPush operator -(DockerPush command, IEnumerable<(string name, string value)> vars) => command.RemoveVars(vars);
}

[ExcludeFromCodeCoverage]
public partial record DockerImages: ICommandLine
{
    /// <summary>
    /// Appends an argument.
    /// </summary>
    /// <param name="command">The command to which an argument will be added.</param>
    /// <param name="arg">Argument to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerImages operator +(DockerImages command, string arg) => command.AddArgs(arg);
    
    /// <summary>
    /// Removes an argument by its name.
    /// </summary>
    /// <param name="command">The command to which an argument will be removed.</param>
    /// <param name="arg">Argument to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerImages operator -(DockerImages command, string arg) => command.RemoveArgs(arg);

    /// <summary>
    /// Appends arguments.
    /// </summary>
    /// <param name="command">The command to which arguments will be added.</param>
    /// <param name="args">Arguments to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>    
    public static DockerImages operator +(DockerImages command, IEnumerable<string> args) => command.AddArgs(args);

    /// <summary>
    /// Removes arguments by their name.
    /// </summary>
    /// <param name="command">The command to which arguments will be removed.</param>
    /// <param name="args">Arguments to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerImages operator -(DockerImages command, IEnumerable<string> args) => command.RemoveArgs(args);
    
    /// <summary>
    /// Appends an environment variable.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be added.</param>
    /// <param name="var">Environment variable to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerImages operator +(DockerImages command, (string name, string value) var) => command.AddVars(var);
    
    /// <summary>
    /// Removes environment variable by its name and value.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be removed.</param>
    /// <param name="var">Environment variable to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerImages operator -(DockerImages command, (string name, string value) var) => command.RemoveVars(var);
    
    /// <summary>
    /// Appends environment variables.
    /// </summary>
    /// <param name="command">The command to which environment variables will be added.</param>
    /// <param name="vars">Environment variables to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerImages operator +(DockerImages command, IEnumerable<(string name, string value)> vars) => command.AddVars(vars);
    
    /// <summary>
    /// Removes environment variables by their name and value.
    /// </summary>
    /// <param name="command">The command to which environment variables will be removed.</param>
    /// <param name="vars">environment variables to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerImages operator -(DockerImages command, IEnumerable<(string name, string value)> vars) => command.RemoveVars(vars);
}

[ExcludeFromCodeCoverage]
public partial record DockerRemoveContainer: ICommandLine
{
    /// <summary>
    /// Appends an argument.
    /// </summary>
    /// <param name="command">The command to which an argument will be added.</param>
    /// <param name="arg">Argument to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerRemoveContainer operator +(DockerRemoveContainer command, string arg) => command.AddArgs(arg);
    
    /// <summary>
    /// Removes an argument by its name.
    /// </summary>
    /// <param name="command">The command to which an argument will be removed.</param>
    /// <param name="arg">Argument to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerRemoveContainer operator -(DockerRemoveContainer command, string arg) => command.RemoveArgs(arg);

    /// <summary>
    /// Appends arguments.
    /// </summary>
    /// <param name="command">The command to which arguments will be added.</param>
    /// <param name="args">Arguments to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>    
    public static DockerRemoveContainer operator +(DockerRemoveContainer command, IEnumerable<string> args) => command.AddArgs(args);

    /// <summary>
    /// Removes arguments by their name.
    /// </summary>
    /// <param name="command">The command to which arguments will be removed.</param>
    /// <param name="args">Arguments to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerRemoveContainer operator -(DockerRemoveContainer command, IEnumerable<string> args) => command.RemoveArgs(args);
    
    /// <summary>
    /// Appends an environment variable.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be added.</param>
    /// <param name="var">Environment variable to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerRemoveContainer operator +(DockerRemoveContainer command, (string name, string value) var) => command.AddVars(var);
    
    /// <summary>
    /// Removes environment variable by its name and value.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be removed.</param>
    /// <param name="var">Environment variable to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerRemoveContainer operator -(DockerRemoveContainer command, (string name, string value) var) => command.RemoveVars(var);
    
    /// <summary>
    /// Appends environment variables.
    /// </summary>
    /// <param name="command">The command to which environment variables will be added.</param>
    /// <param name="vars">Environment variables to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerRemoveContainer operator +(DockerRemoveContainer command, IEnumerable<(string name, string value)> vars) => command.AddVars(vars);
    
    /// <summary>
    /// Removes environment variables by their name and value.
    /// </summary>
    /// <param name="command">The command to which environment variables will be removed.</param>
    /// <param name="vars">environment variables to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerRemoveContainer operator -(DockerRemoveContainer command, IEnumerable<(string name, string value)> vars) => command.RemoveVars(vars);
}

[ExcludeFromCodeCoverage]
public partial record DockerRemoveImage: ICommandLine
{
    /// <summary>
    /// Appends an argument.
    /// </summary>
    /// <param name="command">The command to which an argument will be added.</param>
    /// <param name="arg">Argument to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerRemoveImage operator +(DockerRemoveImage command, string arg) => command.AddArgs(arg);
    
    /// <summary>
    /// Removes an argument by its name.
    /// </summary>
    /// <param name="command">The command to which an argument will be removed.</param>
    /// <param name="arg">Argument to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerRemoveImage operator -(DockerRemoveImage command, string arg) => command.RemoveArgs(arg);

    /// <summary>
    /// Appends arguments.
    /// </summary>
    /// <param name="command">The command to which arguments will be added.</param>
    /// <param name="args">Arguments to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>    
    public static DockerRemoveImage operator +(DockerRemoveImage command, IEnumerable<string> args) => command.AddArgs(args);

    /// <summary>
    /// Removes arguments by their name.
    /// </summary>
    /// <param name="command">The command to which arguments will be removed.</param>
    /// <param name="args">Arguments to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerRemoveImage operator -(DockerRemoveImage command, IEnumerable<string> args) => command.RemoveArgs(args);
    
    /// <summary>
    /// Appends an environment variable.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be added.</param>
    /// <param name="var">Environment variable to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerRemoveImage operator +(DockerRemoveImage command, (string name, string value) var) => command.AddVars(var);
    
    /// <summary>
    /// Removes environment variable by its name and value.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be removed.</param>
    /// <param name="var">Environment variable to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerRemoveImage operator -(DockerRemoveImage command, (string name, string value) var) => command.RemoveVars(var);
    
    /// <summary>
    /// Appends environment variables.
    /// </summary>
    /// <param name="command">The command to which environment variables will be added.</param>
    /// <param name="vars">Environment variables to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerRemoveImage operator +(DockerRemoveImage command, IEnumerable<(string name, string value)> vars) => command.AddVars(vars);
    
    /// <summary>
    /// Removes environment variables by their name and value.
    /// </summary>
    /// <param name="command">The command to which environment variables will be removed.</param>
    /// <param name="vars">environment variables to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerRemoveImage operator -(DockerRemoveImage command, IEnumerable<(string name, string value)> vars) => command.RemoveVars(vars);
}

[ExcludeFromCodeCoverage]
public partial record DockerStart: ICommandLine
{
    /// <summary>
    /// Appends an argument.
    /// </summary>
    /// <param name="command">The command to which an argument will be added.</param>
    /// <param name="arg">Argument to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerStart operator +(DockerStart command, string arg) => command.AddArgs(arg);
    
    /// <summary>
    /// Removes an argument by its name.
    /// </summary>
    /// <param name="command">The command to which an argument will be removed.</param>
    /// <param name="arg">Argument to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerStart operator -(DockerStart command, string arg) => command.RemoveArgs(arg);

    /// <summary>
    /// Appends arguments.
    /// </summary>
    /// <param name="command">The command to which arguments will be added.</param>
    /// <param name="args">Arguments to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>    
    public static DockerStart operator +(DockerStart command, IEnumerable<string> args) => command.AddArgs(args);

    /// <summary>
    /// Removes arguments by their name.
    /// </summary>
    /// <param name="command">The command to which arguments will be removed.</param>
    /// <param name="args">Arguments to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerStart operator -(DockerStart command, IEnumerable<string> args) => command.RemoveArgs(args);
    
    /// <summary>
    /// Appends an environment variable.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be added.</param>
    /// <param name="var">Environment variable to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerStart operator +(DockerStart command, (string name, string value) var) => command.AddVars(var);
    
    /// <summary>
    /// Removes environment variable by its name and value.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be removed.</param>
    /// <param name="var">Environment variable to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerStart operator -(DockerStart command, (string name, string value) var) => command.RemoveVars(var);
    
    /// <summary>
    /// Appends environment variables.
    /// </summary>
    /// <param name="command">The command to which environment variables will be added.</param>
    /// <param name="vars">Environment variables to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerStart operator +(DockerStart command, IEnumerable<(string name, string value)> vars) => command.AddVars(vars);
    
    /// <summary>
    /// Removes environment variables by their name and value.
    /// </summary>
    /// <param name="command">The command to which environment variables will be removed.</param>
    /// <param name="vars">environment variables to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerStart operator -(DockerStart command, IEnumerable<(string name, string value)> vars) => command.RemoveVars(vars);
}

[ExcludeFromCodeCoverage]
public partial record DockerStop: ICommandLine
{
    /// <summary>
    /// Appends an argument.
    /// </summary>
    /// <param name="command">The command to which an argument will be added.</param>
    /// <param name="arg">Argument to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerStop operator +(DockerStop command, string arg) => command.AddArgs(arg);
    
    /// <summary>
    /// Removes an argument by its name.
    /// </summary>
    /// <param name="command">The command to which an argument will be removed.</param>
    /// <param name="arg">Argument to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerStop operator -(DockerStop command, string arg) => command.RemoveArgs(arg);

    /// <summary>
    /// Appends arguments.
    /// </summary>
    /// <param name="command">The command to which arguments will be added.</param>
    /// <param name="args">Arguments to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>    
    public static DockerStop operator +(DockerStop command, IEnumerable<string> args) => command.AddArgs(args);

    /// <summary>
    /// Removes arguments by their name.
    /// </summary>
    /// <param name="command">The command to which arguments will be removed.</param>
    /// <param name="args">Arguments to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerStop operator -(DockerStop command, IEnumerable<string> args) => command.RemoveArgs(args);
    
    /// <summary>
    /// Appends an environment variable.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be added.</param>
    /// <param name="var">Environment variable to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerStop operator +(DockerStop command, (string name, string value) var) => command.AddVars(var);
    
    /// <summary>
    /// Removes environment variable by its name and value.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be removed.</param>
    /// <param name="var">Environment variable to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerStop operator -(DockerStop command, (string name, string value) var) => command.RemoveVars(var);
    
    /// <summary>
    /// Appends environment variables.
    /// </summary>
    /// <param name="command">The command to which environment variables will be added.</param>
    /// <param name="vars">Environment variables to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerStop operator +(DockerStop command, IEnumerable<(string name, string value)> vars) => command.AddVars(vars);
    
    /// <summary>
    /// Removes environment variables by their name and value.
    /// </summary>
    /// <param name="command">The command to which environment variables will be removed.</param>
    /// <param name="vars">environment variables to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerStop operator -(DockerStop command, IEnumerable<(string name, string value)> vars) => command.RemoveVars(vars);
}

[ExcludeFromCodeCoverage]
public partial record DockerRestart: ICommandLine
{
    /// <summary>
    /// Appends an argument.
    /// </summary>
    /// <param name="command">The command to which an argument will be added.</param>
    /// <param name="arg">Argument to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerRestart operator +(DockerRestart command, string arg) => command.AddArgs(arg);
    
    /// <summary>
    /// Removes an argument by its name.
    /// </summary>
    /// <param name="command">The command to which an argument will be removed.</param>
    /// <param name="arg">Argument to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerRestart operator -(DockerRestart command, string arg) => command.RemoveArgs(arg);

    /// <summary>
    /// Appends arguments.
    /// </summary>
    /// <param name="command">The command to which arguments will be added.</param>
    /// <param name="args">Arguments to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>    
    public static DockerRestart operator +(DockerRestart command, IEnumerable<string> args) => command.AddArgs(args);

    /// <summary>
    /// Removes arguments by their name.
    /// </summary>
    /// <param name="command">The command to which arguments will be removed.</param>
    /// <param name="args">Arguments to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerRestart operator -(DockerRestart command, IEnumerable<string> args) => command.RemoveArgs(args);
    
    /// <summary>
    /// Appends an environment variable.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be added.</param>
    /// <param name="var">Environment variable to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerRestart operator +(DockerRestart command, (string name, string value) var) => command.AddVars(var);
    
    /// <summary>
    /// Removes environment variable by its name and value.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be removed.</param>
    /// <param name="var">Environment variable to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerRestart operator -(DockerRestart command, (string name, string value) var) => command.RemoveVars(var);
    
    /// <summary>
    /// Appends environment variables.
    /// </summary>
    /// <param name="command">The command to which environment variables will be added.</param>
    /// <param name="vars">Environment variables to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerRestart operator +(DockerRestart command, IEnumerable<(string name, string value)> vars) => command.AddVars(vars);
    
    /// <summary>
    /// Removes environment variables by their name and value.
    /// </summary>
    /// <param name="command">The command to which environment variables will be removed.</param>
    /// <param name="vars">environment variables to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerRestart operator -(DockerRestart command, IEnumerable<(string name, string value)> vars) => command.RemoveVars(vars);
}

[ExcludeFromCodeCoverage]
public partial record DockerKill: ICommandLine
{
    /// <summary>
    /// Appends an argument.
    /// </summary>
    /// <param name="command">The command to which an argument will be added.</param>
    /// <param name="arg">Argument to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerKill operator +(DockerKill command, string arg) => command.AddArgs(arg);
    
    /// <summary>
    /// Removes an argument by its name.
    /// </summary>
    /// <param name="command">The command to which an argument will be removed.</param>
    /// <param name="arg">Argument to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerKill operator -(DockerKill command, string arg) => command.RemoveArgs(arg);

    /// <summary>
    /// Appends arguments.
    /// </summary>
    /// <param name="command">The command to which arguments will be added.</param>
    /// <param name="args">Arguments to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>    
    public static DockerKill operator +(DockerKill command, IEnumerable<string> args) => command.AddArgs(args);

    /// <summary>
    /// Removes arguments by their name.
    /// </summary>
    /// <param name="command">The command to which arguments will be removed.</param>
    /// <param name="args">Arguments to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerKill operator -(DockerKill command, IEnumerable<string> args) => command.RemoveArgs(args);
    
    /// <summary>
    /// Appends an environment variable.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be added.</param>
    /// <param name="var">Environment variable to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerKill operator +(DockerKill command, (string name, string value) var) => command.AddVars(var);
    
    /// <summary>
    /// Removes environment variable by its name and value.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be removed.</param>
    /// <param name="var">Environment variable to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerKill operator -(DockerKill command, (string name, string value) var) => command.RemoveVars(var);
    
    /// <summary>
    /// Appends environment variables.
    /// </summary>
    /// <param name="command">The command to which environment variables will be added.</param>
    /// <param name="vars">Environment variables to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerKill operator +(DockerKill command, IEnumerable<(string name, string value)> vars) => command.AddVars(vars);
    
    /// <summary>
    /// Removes environment variables by their name and value.
    /// </summary>
    /// <param name="command">The command to which environment variables will be removed.</param>
    /// <param name="vars">environment variables to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerKill operator -(DockerKill command, IEnumerable<(string name, string value)> vars) => command.RemoveVars(vars);
}

[ExcludeFromCodeCoverage]
public partial record DockerTag: ICommandLine
{
    /// <summary>
    /// Appends an argument.
    /// </summary>
    /// <param name="command">The command to which an argument will be added.</param>
    /// <param name="arg">Argument to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerTag operator +(DockerTag command, string arg) => command.AddArgs(arg);
    
    /// <summary>
    /// Removes an argument by its name.
    /// </summary>
    /// <param name="command">The command to which an argument will be removed.</param>
    /// <param name="arg">Argument to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerTag operator -(DockerTag command, string arg) => command.RemoveArgs(arg);

    /// <summary>
    /// Appends arguments.
    /// </summary>
    /// <param name="command">The command to which arguments will be added.</param>
    /// <param name="args">Arguments to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>    
    public static DockerTag operator +(DockerTag command, IEnumerable<string> args) => command.AddArgs(args);

    /// <summary>
    /// Removes arguments by their name.
    /// </summary>
    /// <param name="command">The command to which arguments will be removed.</param>
    /// <param name="args">Arguments to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerTag operator -(DockerTag command, IEnumerable<string> args) => command.RemoveArgs(args);
    
    /// <summary>
    /// Appends an environment variable.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be added.</param>
    /// <param name="var">Environment variable to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerTag operator +(DockerTag command, (string name, string value) var) => command.AddVars(var);
    
    /// <summary>
    /// Removes environment variable by its name and value.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be removed.</param>
    /// <param name="var">Environment variable to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerTag operator -(DockerTag command, (string name, string value) var) => command.RemoveVars(var);
    
    /// <summary>
    /// Appends environment variables.
    /// </summary>
    /// <param name="command">The command to which environment variables will be added.</param>
    /// <param name="vars">Environment variables to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerTag operator +(DockerTag command, IEnumerable<(string name, string value)> vars) => command.AddVars(vars);
    
    /// <summary>
    /// Removes environment variables by their name and value.
    /// </summary>
    /// <param name="command">The command to which environment variables will be removed.</param>
    /// <param name="vars">environment variables to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerTag operator -(DockerTag command, IEnumerable<(string name, string value)> vars) => command.RemoveVars(vars);
}

[ExcludeFromCodeCoverage]
public partial record DockerInspect: ICommandLine
{
    /// <summary>
    /// Appends an argument.
    /// </summary>
    /// <param name="command">The command to which an argument will be added.</param>
    /// <param name="arg">Argument to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerInspect operator +(DockerInspect command, string arg) => command.AddArgs(arg);
    
    /// <summary>
    /// Removes an argument by its name.
    /// </summary>
    /// <param name="command">The command to which an argument will be removed.</param>
    /// <param name="arg">Argument to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerInspect operator -(DockerInspect command, string arg) => command.RemoveArgs(arg);

    /// <summary>
    /// Appends arguments.
    /// </summary>
    /// <param name="command">The command to which arguments will be added.</param>
    /// <param name="args">Arguments to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>    
    public static DockerInspect operator +(DockerInspect command, IEnumerable<string> args) => command.AddArgs(args);

    /// <summary>
    /// Removes arguments by their name.
    /// </summary>
    /// <param name="command">The command to which arguments will be removed.</param>
    /// <param name="args">Arguments to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerInspect operator -(DockerInspect command, IEnumerable<string> args) => command.RemoveArgs(args);
    
    /// <summary>
    /// Appends an environment variable.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be added.</param>
    /// <param name="var">Environment variable to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerInspect operator +(DockerInspect command, (string name, string value) var) => command.AddVars(var);
    
    /// <summary>
    /// Removes environment variable by its name and value.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be removed.</param>
    /// <param name="var">Environment variable to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerInspect operator -(DockerInspect command, (string name, string value) var) => command.RemoveVars(var);
    
    /// <summary>
    /// Appends environment variables.
    /// </summary>
    /// <param name="command">The command to which environment variables will be added.</param>
    /// <param name="vars">Environment variables to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerInspect operator +(DockerInspect command, IEnumerable<(string name, string value)> vars) => command.AddVars(vars);
    
    /// <summary>
    /// Removes environment variables by their name and value.
    /// </summary>
    /// <param name="command">The command to which environment variables will be removed.</param>
    /// <param name="vars">environment variables to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerInspect operator -(DockerInspect command, IEnumerable<(string name, string value)> vars) => command.RemoveVars(vars);
}

[ExcludeFromCodeCoverage]
public partial record DockerCopy: ICommandLine
{
    /// <summary>
    /// Appends an argument.
    /// </summary>
    /// <param name="command">The command to which an argument will be added.</param>
    /// <param name="arg">Argument to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerCopy operator +(DockerCopy command, string arg) => command.AddArgs(arg);
    
    /// <summary>
    /// Removes an argument by its name.
    /// </summary>
    /// <param name="command">The command to which an argument will be removed.</param>
    /// <param name="arg">Argument to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerCopy operator -(DockerCopy command, string arg) => command.RemoveArgs(arg);

    /// <summary>
    /// Appends arguments.
    /// </summary>
    /// <param name="command">The command to which arguments will be added.</param>
    /// <param name="args">Arguments to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>    
    public static DockerCopy operator +(DockerCopy command, IEnumerable<string> args) => command.AddArgs(args);

    /// <summary>
    /// Removes arguments by their name.
    /// </summary>
    /// <param name="command">The command to which arguments will be removed.</param>
    /// <param name="args">Arguments to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerCopy operator -(DockerCopy command, IEnumerable<string> args) => command.RemoveArgs(args);
    
    /// <summary>
    /// Appends an environment variable.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be added.</param>
    /// <param name="var">Environment variable to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerCopy operator +(DockerCopy command, (string name, string value) var) => command.AddVars(var);
    
    /// <summary>
    /// Removes environment variable by its name and value.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be removed.</param>
    /// <param name="var">Environment variable to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerCopy operator -(DockerCopy command, (string name, string value) var) => command.RemoveVars(var);
    
    /// <summary>
    /// Appends environment variables.
    /// </summary>
    /// <param name="command">The command to which environment variables will be added.</param>
    /// <param name="vars">Environment variables to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerCopy operator +(DockerCopy command, IEnumerable<(string name, string value)> vars) => command.AddVars(vars);
    
    /// <summary>
    /// Removes environment variables by their name and value.
    /// </summary>
    /// <param name="command">The command to which environment variables will be removed.</param>
    /// <param name="vars">environment variables to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerCopy operator -(DockerCopy command, IEnumerable<(string name, string value)> vars) => command.RemoveVars(vars);
}

[ExcludeFromCodeCoverage]
public partial record DockerLogin: ICommandLine
{
    /// <summary>
    /// Appends an argument.
    /// </summary>
    /// <param name="command">The command to which an argument will be added.</param>
    /// <param name="arg">Argument to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerLogin operator +(DockerLogin command, string arg) => command.AddArgs(arg);
    
    /// <summary>
    /// Removes an argument by its name.
    /// </summary>
    /// <param name="command">The command to which an argument will be removed.</param>
    /// <param name="arg">Argument to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerLogin operator -(DockerLogin command, string arg) => command.RemoveArgs(arg);

    /// <summary>
    /// Appends arguments.
    /// </summary>
    /// <param name="command">The command to which arguments will be added.</param>
    /// <param name="args">Arguments to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>    
    public static DockerLogin operator +(DockerLogin command, IEnumerable<string> args) => command.AddArgs(args);

    /// <summary>
    /// Removes arguments by their name.
    /// </summary>
    /// <param name="command">The command to which arguments will be removed.</param>
    /// <param name="args">Arguments to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerLogin operator -(DockerLogin command, IEnumerable<string> args) => command.RemoveArgs(args);
    
    /// <summary>
    /// Appends an environment variable.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be added.</param>
    /// <param name="var">Environment variable to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerLogin operator +(DockerLogin command, (string name, string value) var) => command.AddVars(var);
    
    /// <summary>
    /// Removes environment variable by its name and value.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be removed.</param>
    /// <param name="var">Environment variable to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerLogin operator -(DockerLogin command, (string name, string value) var) => command.RemoveVars(var);
    
    /// <summary>
    /// Appends environment variables.
    /// </summary>
    /// <param name="command">The command to which environment variables will be added.</param>
    /// <param name="vars">Environment variables to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerLogin operator +(DockerLogin command, IEnumerable<(string name, string value)> vars) => command.AddVars(vars);
    
    /// <summary>
    /// Removes environment variables by their name and value.
    /// </summary>
    /// <param name="command">The command to which environment variables will be removed.</param>
    /// <param name="vars">environment variables to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerLogin operator -(DockerLogin command, IEnumerable<(string name, string value)> vars) => command.RemoveVars(vars);
}

[ExcludeFromCodeCoverage]
public partial record DockerLogout: ICommandLine
{
    /// <summary>
    /// Appends an argument.
    /// </summary>
    /// <param name="command">The command to which an argument will be added.</param>
    /// <param name="arg">Argument to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerLogout operator +(DockerLogout command, string arg) => command.AddArgs(arg);
    
    /// <summary>
    /// Removes an argument by its name.
    /// </summary>
    /// <param name="command">The command to which an argument will be removed.</param>
    /// <param name="arg">Argument to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerLogout operator -(DockerLogout command, string arg) => command.RemoveArgs(arg);

    /// <summary>
    /// Appends arguments.
    /// </summary>
    /// <param name="command">The command to which arguments will be added.</param>
    /// <param name="args">Arguments to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>    
    public static DockerLogout operator +(DockerLogout command, IEnumerable<string> args) => command.AddArgs(args);

    /// <summary>
    /// Removes arguments by their name.
    /// </summary>
    /// <param name="command">The command to which arguments will be removed.</param>
    /// <param name="args">Arguments to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerLogout operator -(DockerLogout command, IEnumerable<string> args) => command.RemoveArgs(args);
    
    /// <summary>
    /// Appends an environment variable.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be added.</param>
    /// <param name="var">Environment variable to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerLogout operator +(DockerLogout command, (string name, string value) var) => command.AddVars(var);
    
    /// <summary>
    /// Removes environment variable by its name and value.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be removed.</param>
    /// <param name="var">Environment variable to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerLogout operator -(DockerLogout command, (string name, string value) var) => command.RemoveVars(var);
    
    /// <summary>
    /// Appends environment variables.
    /// </summary>
    /// <param name="command">The command to which environment variables will be added.</param>
    /// <param name="vars">Environment variables to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerLogout operator +(DockerLogout command, IEnumerable<(string name, string value)> vars) => command.AddVars(vars);
    
    /// <summary>
    /// Removes environment variables by their name and value.
    /// </summary>
    /// <param name="command">The command to which environment variables will be removed.</param>
    /// <param name="vars">environment variables to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerLogout operator -(DockerLogout command, IEnumerable<(string name, string value)> vars) => command.RemoveVars(vars);
}

[ExcludeFromCodeCoverage]
public partial record DockerSave: ICommandLine
{
    /// <summary>
    /// Appends an argument.
    /// </summary>
    /// <param name="command">The command to which an argument will be added.</param>
    /// <param name="arg">Argument to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerSave operator +(DockerSave command, string arg) => command.AddArgs(arg);
    
    /// <summary>
    /// Removes an argument by its name.
    /// </summary>
    /// <param name="command">The command to which an argument will be removed.</param>
    /// <param name="arg">Argument to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerSave operator -(DockerSave command, string arg) => command.RemoveArgs(arg);

    /// <summary>
    /// Appends arguments.
    /// </summary>
    /// <param name="command">The command to which arguments will be added.</param>
    /// <param name="args">Arguments to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>    
    public static DockerSave operator +(DockerSave command, IEnumerable<string> args) => command.AddArgs(args);

    /// <summary>
    /// Removes arguments by their name.
    /// </summary>
    /// <param name="command">The command to which arguments will be removed.</param>
    /// <param name="args">Arguments to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerSave operator -(DockerSave command, IEnumerable<string> args) => command.RemoveArgs(args);
    
    /// <summary>
    /// Appends an environment variable.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be added.</param>
    /// <param name="var">Environment variable to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerSave operator +(DockerSave command, (string name, string value) var) => command.AddVars(var);
    
    /// <summary>
    /// Removes environment variable by its name and value.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be removed.</param>
    /// <param name="var">Environment variable to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerSave operator -(DockerSave command, (string name, string value) var) => command.RemoveVars(var);
    
    /// <summary>
    /// Appends environment variables.
    /// </summary>
    /// <param name="command">The command to which environment variables will be added.</param>
    /// <param name="vars">Environment variables to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerSave operator +(DockerSave command, IEnumerable<(string name, string value)> vars) => command.AddVars(vars);
    
    /// <summary>
    /// Removes environment variables by their name and value.
    /// </summary>
    /// <param name="command">The command to which environment variables will be removed.</param>
    /// <param name="vars">environment variables to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerSave operator -(DockerSave command, IEnumerable<(string name, string value)> vars) => command.RemoveVars(vars);
}

[ExcludeFromCodeCoverage]
public partial record DockerLoad: ICommandLine
{
    /// <summary>
    /// Appends an argument.
    /// </summary>
    /// <param name="command">The command to which an argument will be added.</param>
    /// <param name="arg">Argument to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerLoad operator +(DockerLoad command, string arg) => command.AddArgs(arg);
    
    /// <summary>
    /// Removes an argument by its name.
    /// </summary>
    /// <param name="command">The command to which an argument will be removed.</param>
    /// <param name="arg">Argument to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerLoad operator -(DockerLoad command, string arg) => command.RemoveArgs(arg);

    /// <summary>
    /// Appends arguments.
    /// </summary>
    /// <param name="command">The command to which arguments will be added.</param>
    /// <param name="args">Arguments to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>    
    public static DockerLoad operator +(DockerLoad command, IEnumerable<string> args) => command.AddArgs(args);

    /// <summary>
    /// Removes arguments by their name.
    /// </summary>
    /// <param name="command">The command to which arguments will be removed.</param>
    /// <param name="args">Arguments to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerLoad operator -(DockerLoad command, IEnumerable<string> args) => command.RemoveArgs(args);
    
    /// <summary>
    /// Appends an environment variable.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be added.</param>
    /// <param name="var">Environment variable to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerLoad operator +(DockerLoad command, (string name, string value) var) => command.AddVars(var);
    
    /// <summary>
    /// Removes environment variable by its name and value.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be removed.</param>
    /// <param name="var">Environment variable to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerLoad operator -(DockerLoad command, (string name, string value) var) => command.RemoveVars(var);
    
    /// <summary>
    /// Appends environment variables.
    /// </summary>
    /// <param name="command">The command to which environment variables will be added.</param>
    /// <param name="vars">Environment variables to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerLoad operator +(DockerLoad command, IEnumerable<(string name, string value)> vars) => command.AddVars(vars);
    
    /// <summary>
    /// Removes environment variables by their name and value.
    /// </summary>
    /// <param name="command">The command to which environment variables will be removed.</param>
    /// <param name="vars">environment variables to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerLoad operator -(DockerLoad command, IEnumerable<(string name, string value)> vars) => command.RemoveVars(vars);
}

[ExcludeFromCodeCoverage]
public partial record DockerAttach: ICommandLine
{
    /// <summary>
    /// Appends an argument.
    /// </summary>
    /// <param name="command">The command to which an argument will be added.</param>
    /// <param name="arg">Argument to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerAttach operator +(DockerAttach command, string arg) => command.AddArgs(arg);
    
    /// <summary>
    /// Removes an argument by its name.
    /// </summary>
    /// <param name="command">The command to which an argument will be removed.</param>
    /// <param name="arg">Argument to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerAttach operator -(DockerAttach command, string arg) => command.RemoveArgs(arg);

    /// <summary>
    /// Appends arguments.
    /// </summary>
    /// <param name="command">The command to which arguments will be added.</param>
    /// <param name="args">Arguments to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>    
    public static DockerAttach operator +(DockerAttach command, IEnumerable<string> args) => command.AddArgs(args);

    /// <summary>
    /// Removes arguments by their name.
    /// </summary>
    /// <param name="command">The command to which arguments will be removed.</param>
    /// <param name="args">Arguments to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerAttach operator -(DockerAttach command, IEnumerable<string> args) => command.RemoveArgs(args);
    
    /// <summary>
    /// Appends an environment variable.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be added.</param>
    /// <param name="var">Environment variable to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerAttach operator +(DockerAttach command, (string name, string value) var) => command.AddVars(var);
    
    /// <summary>
    /// Removes environment variable by its name and value.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be removed.</param>
    /// <param name="var">Environment variable to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerAttach operator -(DockerAttach command, (string name, string value) var) => command.RemoveVars(var);
    
    /// <summary>
    /// Appends environment variables.
    /// </summary>
    /// <param name="command">The command to which environment variables will be added.</param>
    /// <param name="vars">Environment variables to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerAttach operator +(DockerAttach command, IEnumerable<(string name, string value)> vars) => command.AddVars(vars);
    
    /// <summary>
    /// Removes environment variables by their name and value.
    /// </summary>
    /// <param name="command">The command to which environment variables will be removed.</param>
    /// <param name="vars">environment variables to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerAttach operator -(DockerAttach command, IEnumerable<(string name, string value)> vars) => command.RemoveVars(vars);
}

[ExcludeFromCodeCoverage]
public partial record DockerWait: ICommandLine
{
    /// <summary>
    /// Appends an argument.
    /// </summary>
    /// <param name="command">The command to which an argument will be added.</param>
    /// <param name="arg">Argument to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerWait operator +(DockerWait command, string arg) => command.AddArgs(arg);
    
    /// <summary>
    /// Removes an argument by its name.
    /// </summary>
    /// <param name="command">The command to which an argument will be removed.</param>
    /// <param name="arg">Argument to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerWait operator -(DockerWait command, string arg) => command.RemoveArgs(arg);

    /// <summary>
    /// Appends arguments.
    /// </summary>
    /// <param name="command">The command to which arguments will be added.</param>
    /// <param name="args">Arguments to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>    
    public static DockerWait operator +(DockerWait command, IEnumerable<string> args) => command.AddArgs(args);

    /// <summary>
    /// Removes arguments by their name.
    /// </summary>
    /// <param name="command">The command to which arguments will be removed.</param>
    /// <param name="args">Arguments to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerWait operator -(DockerWait command, IEnumerable<string> args) => command.RemoveArgs(args);
    
    /// <summary>
    /// Appends an environment variable.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be added.</param>
    /// <param name="var">Environment variable to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerWait operator +(DockerWait command, (string name, string value) var) => command.AddVars(var);
    
    /// <summary>
    /// Removes environment variable by its name and value.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be removed.</param>
    /// <param name="var">Environment variable to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerWait operator -(DockerWait command, (string name, string value) var) => command.RemoveVars(var);
    
    /// <summary>
    /// Appends environment variables.
    /// </summary>
    /// <param name="command">The command to which environment variables will be added.</param>
    /// <param name="vars">Environment variables to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerWait operator +(DockerWait command, IEnumerable<(string name, string value)> vars) => command.AddVars(vars);
    
    /// <summary>
    /// Removes environment variables by their name and value.
    /// </summary>
    /// <param name="command">The command to which environment variables will be removed.</param>
    /// <param name="vars">environment variables to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerWait operator -(DockerWait command, IEnumerable<(string name, string value)> vars) => command.RemoveVars(vars);
}

[ExcludeFromCodeCoverage]
public partial record DockerPause: ICommandLine
{
    /// <summary>
    /// Appends an argument.
    /// </summary>
    /// <param name="command">The command to which an argument will be added.</param>
    /// <param name="arg">Argument to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerPause operator +(DockerPause command, string arg) => command.AddArgs(arg);
    
    /// <summary>
    /// Removes an argument by its name.
    /// </summary>
    /// <param name="command">The command to which an argument will be removed.</param>
    /// <param name="arg">Argument to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerPause operator -(DockerPause command, string arg) => command.RemoveArgs(arg);

    /// <summary>
    /// Appends arguments.
    /// </summary>
    /// <param name="command">The command to which arguments will be added.</param>
    /// <param name="args">Arguments to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>    
    public static DockerPause operator +(DockerPause command, IEnumerable<string> args) => command.AddArgs(args);

    /// <summary>
    /// Removes arguments by their name.
    /// </summary>
    /// <param name="command">The command to which arguments will be removed.</param>
    /// <param name="args">Arguments to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerPause operator -(DockerPause command, IEnumerable<string> args) => command.RemoveArgs(args);
    
    /// <summary>
    /// Appends an environment variable.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be added.</param>
    /// <param name="var">Environment variable to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerPause operator +(DockerPause command, (string name, string value) var) => command.AddVars(var);
    
    /// <summary>
    /// Removes environment variable by its name and value.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be removed.</param>
    /// <param name="var">Environment variable to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerPause operator -(DockerPause command, (string name, string value) var) => command.RemoveVars(var);
    
    /// <summary>
    /// Appends environment variables.
    /// </summary>
    /// <param name="command">The command to which environment variables will be added.</param>
    /// <param name="vars">Environment variables to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerPause operator +(DockerPause command, IEnumerable<(string name, string value)> vars) => command.AddVars(vars);
    
    /// <summary>
    /// Removes environment variables by their name and value.
    /// </summary>
    /// <param name="command">The command to which environment variables will be removed.</param>
    /// <param name="vars">environment variables to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerPause operator -(DockerPause command, IEnumerable<(string name, string value)> vars) => command.RemoveVars(vars);
}

[ExcludeFromCodeCoverage]
public partial record DockerUnpause: ICommandLine
{
    /// <summary>
    /// Appends an argument.
    /// </summary>
    /// <param name="command">The command to which an argument will be added.</param>
    /// <param name="arg">Argument to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerUnpause operator +(DockerUnpause command, string arg) => command.AddArgs(arg);
    
    /// <summary>
    /// Removes an argument by its name.
    /// </summary>
    /// <param name="command">The command to which an argument will be removed.</param>
    /// <param name="arg">Argument to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerUnpause operator -(DockerUnpause command, string arg) => command.RemoveArgs(arg);

    /// <summary>
    /// Appends arguments.
    /// </summary>
    /// <param name="command">The command to which arguments will be added.</param>
    /// <param name="args">Arguments to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>    
    public static DockerUnpause operator +(DockerUnpause command, IEnumerable<string> args) => command.AddArgs(args);

    /// <summary>
    /// Removes arguments by their name.
    /// </summary>
    /// <param name="command">The command to which arguments will be removed.</param>
    /// <param name="args">Arguments to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerUnpause operator -(DockerUnpause command, IEnumerable<string> args) => command.RemoveArgs(args);
    
    /// <summary>
    /// Appends an environment variable.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be added.</param>
    /// <param name="var">Environment variable to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerUnpause operator +(DockerUnpause command, (string name, string value) var) => command.AddVars(var);
    
    /// <summary>
    /// Removes environment variable by its name and value.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be removed.</param>
    /// <param name="var">Environment variable to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerUnpause operator -(DockerUnpause command, (string name, string value) var) => command.RemoveVars(var);
    
    /// <summary>
    /// Appends environment variables.
    /// </summary>
    /// <param name="command">The command to which environment variables will be added.</param>
    /// <param name="vars">Environment variables to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerUnpause operator +(DockerUnpause command, IEnumerable<(string name, string value)> vars) => command.AddVars(vars);
    
    /// <summary>
    /// Removes environment variables by their name and value.
    /// </summary>
    /// <param name="command">The command to which environment variables will be removed.</param>
    /// <param name="vars">environment variables to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerUnpause operator -(DockerUnpause command, IEnumerable<(string name, string value)> vars) => command.RemoveVars(vars);
}

[ExcludeFromCodeCoverage]
public partial record DockerTop: ICommandLine
{
    /// <summary>
    /// Appends an argument.
    /// </summary>
    /// <param name="command">The command to which an argument will be added.</param>
    /// <param name="arg">Argument to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerTop operator +(DockerTop command, string arg) => command.AddArgs(arg);
    
    /// <summary>
    /// Removes an argument by its name.
    /// </summary>
    /// <param name="command">The command to which an argument will be removed.</param>
    /// <param name="arg">Argument to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerTop operator -(DockerTop command, string arg) => command.RemoveArgs(arg);

    /// <summary>
    /// Appends arguments.
    /// </summary>
    /// <param name="command">The command to which arguments will be added.</param>
    /// <param name="args">Arguments to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>    
    public static DockerTop operator +(DockerTop command, IEnumerable<string> args) => command.AddArgs(args);

    /// <summary>
    /// Removes arguments by their name.
    /// </summary>
    /// <param name="command">The command to which arguments will be removed.</param>
    /// <param name="args">Arguments to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerTop operator -(DockerTop command, IEnumerable<string> args) => command.RemoveArgs(args);
    
    /// <summary>
    /// Appends an environment variable.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be added.</param>
    /// <param name="var">Environment variable to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerTop operator +(DockerTop command, (string name, string value) var) => command.AddVars(var);
    
    /// <summary>
    /// Removes environment variable by its name and value.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be removed.</param>
    /// <param name="var">Environment variable to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerTop operator -(DockerTop command, (string name, string value) var) => command.RemoveVars(var);
    
    /// <summary>
    /// Appends environment variables.
    /// </summary>
    /// <param name="command">The command to which environment variables will be added.</param>
    /// <param name="vars">Environment variables to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerTop operator +(DockerTop command, IEnumerable<(string name, string value)> vars) => command.AddVars(vars);
    
    /// <summary>
    /// Removes environment variables by their name and value.
    /// </summary>
    /// <param name="command">The command to which environment variables will be removed.</param>
    /// <param name="vars">environment variables to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerTop operator -(DockerTop command, IEnumerable<(string name, string value)> vars) => command.RemoveVars(vars);
}

[ExcludeFromCodeCoverage]
public partial record DockerDiff: ICommandLine
{
    /// <summary>
    /// Appends an argument.
    /// </summary>
    /// <param name="command">The command to which an argument will be added.</param>
    /// <param name="arg">Argument to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerDiff operator +(DockerDiff command, string arg) => command.AddArgs(arg);
    
    /// <summary>
    /// Removes an argument by its name.
    /// </summary>
    /// <param name="command">The command to which an argument will be removed.</param>
    /// <param name="arg">Argument to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerDiff operator -(DockerDiff command, string arg) => command.RemoveArgs(arg);

    /// <summary>
    /// Appends arguments.
    /// </summary>
    /// <param name="command">The command to which arguments will be added.</param>
    /// <param name="args">Arguments to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>    
    public static DockerDiff operator +(DockerDiff command, IEnumerable<string> args) => command.AddArgs(args);

    /// <summary>
    /// Removes arguments by their name.
    /// </summary>
    /// <param name="command">The command to which arguments will be removed.</param>
    /// <param name="args">Arguments to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerDiff operator -(DockerDiff command, IEnumerable<string> args) => command.RemoveArgs(args);
    
    /// <summary>
    /// Appends an environment variable.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be added.</param>
    /// <param name="var">Environment variable to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerDiff operator +(DockerDiff command, (string name, string value) var) => command.AddVars(var);
    
    /// <summary>
    /// Removes environment variable by its name and value.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be removed.</param>
    /// <param name="var">Environment variable to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerDiff operator -(DockerDiff command, (string name, string value) var) => command.RemoveVars(var);
    
    /// <summary>
    /// Appends environment variables.
    /// </summary>
    /// <param name="command">The command to which environment variables will be added.</param>
    /// <param name="vars">Environment variables to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerDiff operator +(DockerDiff command, IEnumerable<(string name, string value)> vars) => command.AddVars(vars);
    
    /// <summary>
    /// Removes environment variables by their name and value.
    /// </summary>
    /// <param name="command">The command to which environment variables will be removed.</param>
    /// <param name="vars">environment variables to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerDiff operator -(DockerDiff command, IEnumerable<(string name, string value)> vars) => command.RemoveVars(vars);
}

[ExcludeFromCodeCoverage]
public partial record DockerRename: ICommandLine
{
    /// <summary>
    /// Appends an argument.
    /// </summary>
    /// <param name="command">The command to which an argument will be added.</param>
    /// <param name="arg">Argument to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerRename operator +(DockerRename command, string arg) => command.AddArgs(arg);
    
    /// <summary>
    /// Removes an argument by its name.
    /// </summary>
    /// <param name="command">The command to which an argument will be removed.</param>
    /// <param name="arg">Argument to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerRename operator -(DockerRename command, string arg) => command.RemoveArgs(arg);

    /// <summary>
    /// Appends arguments.
    /// </summary>
    /// <param name="command">The command to which arguments will be added.</param>
    /// <param name="args">Arguments to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>    
    public static DockerRename operator +(DockerRename command, IEnumerable<string> args) => command.AddArgs(args);

    /// <summary>
    /// Removes arguments by their name.
    /// </summary>
    /// <param name="command">The command to which arguments will be removed.</param>
    /// <param name="args">Arguments to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerRename operator -(DockerRename command, IEnumerable<string> args) => command.RemoveArgs(args);
    
    /// <summary>
    /// Appends an environment variable.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be added.</param>
    /// <param name="var">Environment variable to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerRename operator +(DockerRename command, (string name, string value) var) => command.AddVars(var);
    
    /// <summary>
    /// Removes environment variable by its name and value.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be removed.</param>
    /// <param name="var">Environment variable to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerRename operator -(DockerRename command, (string name, string value) var) => command.RemoveVars(var);
    
    /// <summary>
    /// Appends environment variables.
    /// </summary>
    /// <param name="command">The command to which environment variables will be added.</param>
    /// <param name="vars">Environment variables to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerRename operator +(DockerRename command, IEnumerable<(string name, string value)> vars) => command.AddVars(vars);
    
    /// <summary>
    /// Removes environment variables by their name and value.
    /// </summary>
    /// <param name="command">The command to which environment variables will be removed.</param>
    /// <param name="vars">environment variables to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerRename operator -(DockerRename command, IEnumerable<(string name, string value)> vars) => command.RemoveVars(vars);
}

[ExcludeFromCodeCoverage]
public partial record DockerUpdate: ICommandLine
{
    /// <summary>
    /// Appends an argument.
    /// </summary>
    /// <param name="command">The command to which an argument will be added.</param>
    /// <param name="arg">Argument to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerUpdate operator +(DockerUpdate command, string arg) => command.AddArgs(arg);
    
    /// <summary>
    /// Removes an argument by its name.
    /// </summary>
    /// <param name="command">The command to which an argument will be removed.</param>
    /// <param name="arg">Argument to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerUpdate operator -(DockerUpdate command, string arg) => command.RemoveArgs(arg);

    /// <summary>
    /// Appends arguments.
    /// </summary>
    /// <param name="command">The command to which arguments will be added.</param>
    /// <param name="args">Arguments to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>    
    public static DockerUpdate operator +(DockerUpdate command, IEnumerable<string> args) => command.AddArgs(args);

    /// <summary>
    /// Removes arguments by their name.
    /// </summary>
    /// <param name="command">The command to which arguments will be removed.</param>
    /// <param name="args">Arguments to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerUpdate operator -(DockerUpdate command, IEnumerable<string> args) => command.RemoveArgs(args);
    
    /// <summary>
    /// Appends an environment variable.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be added.</param>
    /// <param name="var">Environment variable to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerUpdate operator +(DockerUpdate command, (string name, string value) var) => command.AddVars(var);
    
    /// <summary>
    /// Removes environment variable by its name and value.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be removed.</param>
    /// <param name="var">Environment variable to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerUpdate operator -(DockerUpdate command, (string name, string value) var) => command.RemoveVars(var);
    
    /// <summary>
    /// Appends environment variables.
    /// </summary>
    /// <param name="command">The command to which environment variables will be added.</param>
    /// <param name="vars">Environment variables to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerUpdate operator +(DockerUpdate command, IEnumerable<(string name, string value)> vars) => command.AddVars(vars);
    
    /// <summary>
    /// Removes environment variables by their name and value.
    /// </summary>
    /// <param name="command">The command to which environment variables will be removed.</param>
    /// <param name="vars">environment variables to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerUpdate operator -(DockerUpdate command, IEnumerable<(string name, string value)> vars) => command.RemoveVars(vars);
}

[ExcludeFromCodeCoverage]
public partial record DockerPort: ICommandLine
{
    /// <summary>
    /// Appends an argument.
    /// </summary>
    /// <param name="command">The command to which an argument will be added.</param>
    /// <param name="arg">Argument to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerPort operator +(DockerPort command, string arg) => command.AddArgs(arg);
    
    /// <summary>
    /// Removes an argument by its name.
    /// </summary>
    /// <param name="command">The command to which an argument will be removed.</param>
    /// <param name="arg">Argument to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerPort operator -(DockerPort command, string arg) => command.RemoveArgs(arg);

    /// <summary>
    /// Appends arguments.
    /// </summary>
    /// <param name="command">The command to which arguments will be added.</param>
    /// <param name="args">Arguments to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>    
    public static DockerPort operator +(DockerPort command, IEnumerable<string> args) => command.AddArgs(args);

    /// <summary>
    /// Removes arguments by their name.
    /// </summary>
    /// <param name="command">The command to which arguments will be removed.</param>
    /// <param name="args">Arguments to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerPort operator -(DockerPort command, IEnumerable<string> args) => command.RemoveArgs(args);
    
    /// <summary>
    /// Appends an environment variable.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be added.</param>
    /// <param name="var">Environment variable to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerPort operator +(DockerPort command, (string name, string value) var) => command.AddVars(var);
    
    /// <summary>
    /// Removes environment variable by its name and value.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be removed.</param>
    /// <param name="var">Environment variable to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerPort operator -(DockerPort command, (string name, string value) var) => command.RemoveVars(var);
    
    /// <summary>
    /// Appends environment variables.
    /// </summary>
    /// <param name="command">The command to which environment variables will be added.</param>
    /// <param name="vars">Environment variables to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerPort operator +(DockerPort command, IEnumerable<(string name, string value)> vars) => command.AddVars(vars);
    
    /// <summary>
    /// Removes environment variables by their name and value.
    /// </summary>
    /// <param name="command">The command to which environment variables will be removed.</param>
    /// <param name="vars">environment variables to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerPort operator -(DockerPort command, IEnumerable<(string name, string value)> vars) => command.RemoveVars(vars);
}

[ExcludeFromCodeCoverage]
public partial record DockerHistory: ICommandLine
{
    /// <summary>
    /// Appends an argument.
    /// </summary>
    /// <param name="command">The command to which an argument will be added.</param>
    /// <param name="arg">Argument to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerHistory operator +(DockerHistory command, string arg) => command.AddArgs(arg);
    
    /// <summary>
    /// Removes an argument by its name.
    /// </summary>
    /// <param name="command">The command to which an argument will be removed.</param>
    /// <param name="arg">Argument to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerHistory operator -(DockerHistory command, string arg) => command.RemoveArgs(arg);

    /// <summary>
    /// Appends arguments.
    /// </summary>
    /// <param name="command">The command to which arguments will be added.</param>
    /// <param name="args">Arguments to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>    
    public static DockerHistory operator +(DockerHistory command, IEnumerable<string> args) => command.AddArgs(args);

    /// <summary>
    /// Removes arguments by their name.
    /// </summary>
    /// <param name="command">The command to which arguments will be removed.</param>
    /// <param name="args">Arguments to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerHistory operator -(DockerHistory command, IEnumerable<string> args) => command.RemoveArgs(args);
    
    /// <summary>
    /// Appends an environment variable.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be added.</param>
    /// <param name="var">Environment variable to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerHistory operator +(DockerHistory command, (string name, string value) var) => command.AddVars(var);
    
    /// <summary>
    /// Removes environment variable by its name and value.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be removed.</param>
    /// <param name="var">Environment variable to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerHistory operator -(DockerHistory command, (string name, string value) var) => command.RemoveVars(var);
    
    /// <summary>
    /// Appends environment variables.
    /// </summary>
    /// <param name="command">The command to which environment variables will be added.</param>
    /// <param name="vars">Environment variables to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerHistory operator +(DockerHistory command, IEnumerable<(string name, string value)> vars) => command.AddVars(vars);
    
    /// <summary>
    /// Removes environment variables by their name and value.
    /// </summary>
    /// <param name="command">The command to which environment variables will be removed.</param>
    /// <param name="vars">environment variables to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerHistory operator -(DockerHistory command, IEnumerable<(string name, string value)> vars) => command.RemoveVars(vars);
}

[ExcludeFromCodeCoverage]
public partial record DockerVersion: ICommandLine
{
    /// <summary>
    /// Appends an argument.
    /// </summary>
    /// <param name="command">The command to which an argument will be added.</param>
    /// <param name="arg">Argument to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerVersion operator +(DockerVersion command, string arg) => command.AddArgs(arg);
    
    /// <summary>
    /// Removes an argument by its name.
    /// </summary>
    /// <param name="command">The command to which an argument will be removed.</param>
    /// <param name="arg">Argument to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerVersion operator -(DockerVersion command, string arg) => command.RemoveArgs(arg);

    /// <summary>
    /// Appends arguments.
    /// </summary>
    /// <param name="command">The command to which arguments will be added.</param>
    /// <param name="args">Arguments to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>    
    public static DockerVersion operator +(DockerVersion command, IEnumerable<string> args) => command.AddArgs(args);

    /// <summary>
    /// Removes arguments by their name.
    /// </summary>
    /// <param name="command">The command to which arguments will be removed.</param>
    /// <param name="args">Arguments to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerVersion operator -(DockerVersion command, IEnumerable<string> args) => command.RemoveArgs(args);
    
    /// <summary>
    /// Appends an environment variable.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be added.</param>
    /// <param name="var">Environment variable to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerVersion operator +(DockerVersion command, (string name, string value) var) => command.AddVars(var);
    
    /// <summary>
    /// Removes environment variable by its name and value.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be removed.</param>
    /// <param name="var">Environment variable to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerVersion operator -(DockerVersion command, (string name, string value) var) => command.RemoveVars(var);
    
    /// <summary>
    /// Appends environment variables.
    /// </summary>
    /// <param name="command">The command to which environment variables will be added.</param>
    /// <param name="vars">Environment variables to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerVersion operator +(DockerVersion command, IEnumerable<(string name, string value)> vars) => command.AddVars(vars);
    
    /// <summary>
    /// Removes environment variables by their name and value.
    /// </summary>
    /// <param name="command">The command to which environment variables will be removed.</param>
    /// <param name="vars">environment variables to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerVersion operator -(DockerVersion command, IEnumerable<(string name, string value)> vars) => command.RemoveVars(vars);
}

[ExcludeFromCodeCoverage]
public partial record DockerInfo: ICommandLine
{
    /// <summary>
    /// Appends an argument.
    /// </summary>
    /// <param name="command">The command to which an argument will be added.</param>
    /// <param name="arg">Argument to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerInfo operator +(DockerInfo command, string arg) => command.AddArgs(arg);
    
    /// <summary>
    /// Removes an argument by its name.
    /// </summary>
    /// <param name="command">The command to which an argument will be removed.</param>
    /// <param name="arg">Argument to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerInfo operator -(DockerInfo command, string arg) => command.RemoveArgs(arg);

    /// <summary>
    /// Appends arguments.
    /// </summary>
    /// <param name="command">The command to which arguments will be added.</param>
    /// <param name="args">Arguments to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>    
    public static DockerInfo operator +(DockerInfo command, IEnumerable<string> args) => command.AddArgs(args);

    /// <summary>
    /// Removes arguments by their name.
    /// </summary>
    /// <param name="command">The command to which arguments will be removed.</param>
    /// <param name="args">Arguments to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerInfo operator -(DockerInfo command, IEnumerable<string> args) => command.RemoveArgs(args);
    
    /// <summary>
    /// Appends an environment variable.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be added.</param>
    /// <param name="var">Environment variable to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerInfo operator +(DockerInfo command, (string name, string value) var) => command.AddVars(var);
    
    /// <summary>
    /// Removes environment variable by its name and value.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be removed.</param>
    /// <param name="var">Environment variable to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerInfo operator -(DockerInfo command, (string name, string value) var) => command.RemoveVars(var);
    
    /// <summary>
    /// Appends environment variables.
    /// </summary>
    /// <param name="command">The command to which environment variables will be added.</param>
    /// <param name="vars">Environment variables to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerInfo operator +(DockerInfo command, IEnumerable<(string name, string value)> vars) => command.AddVars(vars);
    
    /// <summary>
    /// Removes environment variables by their name and value.
    /// </summary>
    /// <param name="command">The command to which environment variables will be removed.</param>
    /// <param name="vars">environment variables to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerInfo operator -(DockerInfo command, IEnumerable<(string name, string value)> vars) => command.RemoveVars(vars);
}

[ExcludeFromCodeCoverage]
public partial record DockerSearch: ICommandLine
{
    /// <summary>
    /// Appends an argument.
    /// </summary>
    /// <param name="command">The command to which an argument will be added.</param>
    /// <param name="arg">Argument to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerSearch operator +(DockerSearch command, string arg) => command.AddArgs(arg);
    
    /// <summary>
    /// Removes an argument by its name.
    /// </summary>
    /// <param name="command">The command to which an argument will be removed.</param>
    /// <param name="arg">Argument to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerSearch operator -(DockerSearch command, string arg) => command.RemoveArgs(arg);

    /// <summary>
    /// Appends arguments.
    /// </summary>
    /// <param name="command">The command to which arguments will be added.</param>
    /// <param name="args">Arguments to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>    
    public static DockerSearch operator +(DockerSearch command, IEnumerable<string> args) => command.AddArgs(args);

    /// <summary>
    /// Removes arguments by their name.
    /// </summary>
    /// <param name="command">The command to which arguments will be removed.</param>
    /// <param name="args">Arguments to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerSearch operator -(DockerSearch command, IEnumerable<string> args) => command.RemoveArgs(args);
    
    /// <summary>
    /// Appends an environment variable.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be added.</param>
    /// <param name="var">Environment variable to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerSearch operator +(DockerSearch command, (string name, string value) var) => command.AddVars(var);
    
    /// <summary>
    /// Removes environment variable by its name and value.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be removed.</param>
    /// <param name="var">Environment variable to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerSearch operator -(DockerSearch command, (string name, string value) var) => command.RemoveVars(var);
    
    /// <summary>
    /// Appends environment variables.
    /// </summary>
    /// <param name="command">The command to which environment variables will be added.</param>
    /// <param name="vars">Environment variables to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerSearch operator +(DockerSearch command, IEnumerable<(string name, string value)> vars) => command.AddVars(vars);
    
    /// <summary>
    /// Removes environment variables by their name and value.
    /// </summary>
    /// <param name="command">The command to which environment variables will be removed.</param>
    /// <param name="vars">environment variables to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerSearch operator -(DockerSearch command, IEnumerable<(string name, string value)> vars) => command.RemoveVars(vars);
}

[ExcludeFromCodeCoverage]
public partial record DockerSystemDf: ICommandLine
{
    /// <summary>
    /// Appends an argument.
    /// </summary>
    /// <param name="command">The command to which an argument will be added.</param>
    /// <param name="arg">Argument to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerSystemDf operator +(DockerSystemDf command, string arg) => command.AddArgs(arg);
    
    /// <summary>
    /// Removes an argument by its name.
    /// </summary>
    /// <param name="command">The command to which an argument will be removed.</param>
    /// <param name="arg">Argument to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerSystemDf operator -(DockerSystemDf command, string arg) => command.RemoveArgs(arg);

    /// <summary>
    /// Appends arguments.
    /// </summary>
    /// <param name="command">The command to which arguments will be added.</param>
    /// <param name="args">Arguments to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>    
    public static DockerSystemDf operator +(DockerSystemDf command, IEnumerable<string> args) => command.AddArgs(args);

    /// <summary>
    /// Removes arguments by their name.
    /// </summary>
    /// <param name="command">The command to which arguments will be removed.</param>
    /// <param name="args">Arguments to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerSystemDf operator -(DockerSystemDf command, IEnumerable<string> args) => command.RemoveArgs(args);
    
    /// <summary>
    /// Appends an environment variable.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be added.</param>
    /// <param name="var">Environment variable to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerSystemDf operator +(DockerSystemDf command, (string name, string value) var) => command.AddVars(var);
    
    /// <summary>
    /// Removes environment variable by its name and value.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be removed.</param>
    /// <param name="var">Environment variable to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerSystemDf operator -(DockerSystemDf command, (string name, string value) var) => command.RemoveVars(var);
    
    /// <summary>
    /// Appends environment variables.
    /// </summary>
    /// <param name="command">The command to which environment variables will be added.</param>
    /// <param name="vars">Environment variables to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerSystemDf operator +(DockerSystemDf command, IEnumerable<(string name, string value)> vars) => command.AddVars(vars);
    
    /// <summary>
    /// Removes environment variables by their name and value.
    /// </summary>
    /// <param name="command">The command to which environment variables will be removed.</param>
    /// <param name="vars">environment variables to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerSystemDf operator -(DockerSystemDf command, IEnumerable<(string name, string value)> vars) => command.RemoveVars(vars);
}

[ExcludeFromCodeCoverage]
public partial record DockerSystemPrune: ICommandLine
{
    /// <summary>
    /// Appends an argument.
    /// </summary>
    /// <param name="command">The command to which an argument will be added.</param>
    /// <param name="arg">Argument to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerSystemPrune operator +(DockerSystemPrune command, string arg) => command.AddArgs(arg);
    
    /// <summary>
    /// Removes an argument by its name.
    /// </summary>
    /// <param name="command">The command to which an argument will be removed.</param>
    /// <param name="arg">Argument to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerSystemPrune operator -(DockerSystemPrune command, string arg) => command.RemoveArgs(arg);

    /// <summary>
    /// Appends arguments.
    /// </summary>
    /// <param name="command">The command to which arguments will be added.</param>
    /// <param name="args">Arguments to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>    
    public static DockerSystemPrune operator +(DockerSystemPrune command, IEnumerable<string> args) => command.AddArgs(args);

    /// <summary>
    /// Removes arguments by their name.
    /// </summary>
    /// <param name="command">The command to which arguments will be removed.</param>
    /// <param name="args">Arguments to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerSystemPrune operator -(DockerSystemPrune command, IEnumerable<string> args) => command.RemoveArgs(args);
    
    /// <summary>
    /// Appends an environment variable.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be added.</param>
    /// <param name="var">Environment variable to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerSystemPrune operator +(DockerSystemPrune command, (string name, string value) var) => command.AddVars(var);
    
    /// <summary>
    /// Removes environment variable by its name and value.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be removed.</param>
    /// <param name="var">Environment variable to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerSystemPrune operator -(DockerSystemPrune command, (string name, string value) var) => command.RemoveVars(var);
    
    /// <summary>
    /// Appends environment variables.
    /// </summary>
    /// <param name="command">The command to which environment variables will be added.</param>
    /// <param name="vars">Environment variables to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerSystemPrune operator +(DockerSystemPrune command, IEnumerable<(string name, string value)> vars) => command.AddVars(vars);
    
    /// <summary>
    /// Removes environment variables by their name and value.
    /// </summary>
    /// <param name="command">The command to which environment variables will be removed.</param>
    /// <param name="vars">environment variables to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerSystemPrune operator -(DockerSystemPrune command, IEnumerable<(string name, string value)> vars) => command.RemoveVars(vars);
}

[ExcludeFromCodeCoverage]
public partial record DockerSystemEvents: ICommandLine
{
    /// <summary>
    /// Appends an argument.
    /// </summary>
    /// <param name="command">The command to which an argument will be added.</param>
    /// <param name="arg">Argument to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerSystemEvents operator +(DockerSystemEvents command, string arg) => command.AddArgs(arg);
    
    /// <summary>
    /// Removes an argument by its name.
    /// </summary>
    /// <param name="command">The command to which an argument will be removed.</param>
    /// <param name="arg">Argument to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerSystemEvents operator -(DockerSystemEvents command, string arg) => command.RemoveArgs(arg);

    /// <summary>
    /// Appends arguments.
    /// </summary>
    /// <param name="command">The command to which arguments will be added.</param>
    /// <param name="args">Arguments to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>    
    public static DockerSystemEvents operator +(DockerSystemEvents command, IEnumerable<string> args) => command.AddArgs(args);

    /// <summary>
    /// Removes arguments by their name.
    /// </summary>
    /// <param name="command">The command to which arguments will be removed.</param>
    /// <param name="args">Arguments to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerSystemEvents operator -(DockerSystemEvents command, IEnumerable<string> args) => command.RemoveArgs(args);
    
    /// <summary>
    /// Appends an environment variable.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be added.</param>
    /// <param name="var">Environment variable to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerSystemEvents operator +(DockerSystemEvents command, (string name, string value) var) => command.AddVars(var);
    
    /// <summary>
    /// Removes environment variable by its name and value.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be removed.</param>
    /// <param name="var">Environment variable to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerSystemEvents operator -(DockerSystemEvents command, (string name, string value) var) => command.RemoveVars(var);
    
    /// <summary>
    /// Appends environment variables.
    /// </summary>
    /// <param name="command">The command to which environment variables will be added.</param>
    /// <param name="vars">Environment variables to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerSystemEvents operator +(DockerSystemEvents command, IEnumerable<(string name, string value)> vars) => command.AddVars(vars);
    
    /// <summary>
    /// Removes environment variables by their name and value.
    /// </summary>
    /// <param name="command">The command to which environment variables will be removed.</param>
    /// <param name="vars">environment variables to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerSystemEvents operator -(DockerSystemEvents command, IEnumerable<(string name, string value)> vars) => command.RemoveVars(vars);
}

[ExcludeFromCodeCoverage]
public partial record DockerComposeAttach: ICommandLine
{
    /// <summary>
    /// Appends an argument.
    /// </summary>
    /// <param name="command">The command to which an argument will be added.</param>
    /// <param name="arg">Argument to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerComposeAttach operator +(DockerComposeAttach command, string arg) => command.AddArgs(arg);
    
    /// <summary>
    /// Removes an argument by its name.
    /// </summary>
    /// <param name="command">The command to which an argument will be removed.</param>
    /// <param name="arg">Argument to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerComposeAttach operator -(DockerComposeAttach command, string arg) => command.RemoveArgs(arg);

    /// <summary>
    /// Appends arguments.
    /// </summary>
    /// <param name="command">The command to which arguments will be added.</param>
    /// <param name="args">Arguments to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>    
    public static DockerComposeAttach operator +(DockerComposeAttach command, IEnumerable<string> args) => command.AddArgs(args);

    /// <summary>
    /// Removes arguments by their name.
    /// </summary>
    /// <param name="command">The command to which arguments will be removed.</param>
    /// <param name="args">Arguments to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerComposeAttach operator -(DockerComposeAttach command, IEnumerable<string> args) => command.RemoveArgs(args);
    
    /// <summary>
    /// Appends an environment variable.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be added.</param>
    /// <param name="var">Environment variable to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerComposeAttach operator +(DockerComposeAttach command, (string name, string value) var) => command.AddVars(var);
    
    /// <summary>
    /// Removes environment variable by its name and value.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be removed.</param>
    /// <param name="var">Environment variable to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerComposeAttach operator -(DockerComposeAttach command, (string name, string value) var) => command.RemoveVars(var);
    
    /// <summary>
    /// Appends environment variables.
    /// </summary>
    /// <param name="command">The command to which environment variables will be added.</param>
    /// <param name="vars">Environment variables to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerComposeAttach operator +(DockerComposeAttach command, IEnumerable<(string name, string value)> vars) => command.AddVars(vars);
    
    /// <summary>
    /// Removes environment variables by their name and value.
    /// </summary>
    /// <param name="command">The command to which environment variables will be removed.</param>
    /// <param name="vars">environment variables to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerComposeAttach operator -(DockerComposeAttach command, IEnumerable<(string name, string value)> vars) => command.RemoveVars(vars);
}

[ExcludeFromCodeCoverage]
public partial record DockerComposeBridgeConvert: ICommandLine
{
    /// <summary>
    /// Appends an argument.
    /// </summary>
    /// <param name="command">The command to which an argument will be added.</param>
    /// <param name="arg">Argument to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerComposeBridgeConvert operator +(DockerComposeBridgeConvert command, string arg) => command.AddArgs(arg);
    
    /// <summary>
    /// Removes an argument by its name.
    /// </summary>
    /// <param name="command">The command to which an argument will be removed.</param>
    /// <param name="arg">Argument to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerComposeBridgeConvert operator -(DockerComposeBridgeConvert command, string arg) => command.RemoveArgs(arg);

    /// <summary>
    /// Appends arguments.
    /// </summary>
    /// <param name="command">The command to which arguments will be added.</param>
    /// <param name="args">Arguments to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>    
    public static DockerComposeBridgeConvert operator +(DockerComposeBridgeConvert command, IEnumerable<string> args) => command.AddArgs(args);

    /// <summary>
    /// Removes arguments by their name.
    /// </summary>
    /// <param name="command">The command to which arguments will be removed.</param>
    /// <param name="args">Arguments to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerComposeBridgeConvert operator -(DockerComposeBridgeConvert command, IEnumerable<string> args) => command.RemoveArgs(args);
    
    /// <summary>
    /// Appends an environment variable.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be added.</param>
    /// <param name="var">Environment variable to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerComposeBridgeConvert operator +(DockerComposeBridgeConvert command, (string name, string value) var) => command.AddVars(var);
    
    /// <summary>
    /// Removes environment variable by its name and value.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be removed.</param>
    /// <param name="var">Environment variable to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerComposeBridgeConvert operator -(DockerComposeBridgeConvert command, (string name, string value) var) => command.RemoveVars(var);
    
    /// <summary>
    /// Appends environment variables.
    /// </summary>
    /// <param name="command">The command to which environment variables will be added.</param>
    /// <param name="vars">Environment variables to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerComposeBridgeConvert operator +(DockerComposeBridgeConvert command, IEnumerable<(string name, string value)> vars) => command.AddVars(vars);
    
    /// <summary>
    /// Removes environment variables by their name and value.
    /// </summary>
    /// <param name="command">The command to which environment variables will be removed.</param>
    /// <param name="vars">environment variables to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerComposeBridgeConvert operator -(DockerComposeBridgeConvert command, IEnumerable<(string name, string value)> vars) => command.RemoveVars(vars);
}

[ExcludeFromCodeCoverage]
public partial record DockerComposeBuild: ICommandLine
{
    /// <summary>
    /// Appends an argument.
    /// </summary>
    /// <param name="command">The command to which an argument will be added.</param>
    /// <param name="arg">Argument to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerComposeBuild operator +(DockerComposeBuild command, string arg) => command.AddArgs(arg);
    
    /// <summary>
    /// Removes an argument by its name.
    /// </summary>
    /// <param name="command">The command to which an argument will be removed.</param>
    /// <param name="arg">Argument to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerComposeBuild operator -(DockerComposeBuild command, string arg) => command.RemoveArgs(arg);

    /// <summary>
    /// Appends arguments.
    /// </summary>
    /// <param name="command">The command to which arguments will be added.</param>
    /// <param name="args">Arguments to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>    
    public static DockerComposeBuild operator +(DockerComposeBuild command, IEnumerable<string> args) => command.AddArgs(args);

    /// <summary>
    /// Removes arguments by their name.
    /// </summary>
    /// <param name="command">The command to which arguments will be removed.</param>
    /// <param name="args">Arguments to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerComposeBuild operator -(DockerComposeBuild command, IEnumerable<string> args) => command.RemoveArgs(args);
    
    /// <summary>
    /// Appends an environment variable.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be added.</param>
    /// <param name="var">Environment variable to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerComposeBuild operator +(DockerComposeBuild command, (string name, string value) var) => command.AddVars(var);
    
    /// <summary>
    /// Removes environment variable by its name and value.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be removed.</param>
    /// <param name="var">Environment variable to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerComposeBuild operator -(DockerComposeBuild command, (string name, string value) var) => command.RemoveVars(var);
    
    /// <summary>
    /// Appends environment variables.
    /// </summary>
    /// <param name="command">The command to which environment variables will be added.</param>
    /// <param name="vars">Environment variables to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerComposeBuild operator +(DockerComposeBuild command, IEnumerable<(string name, string value)> vars) => command.AddVars(vars);
    
    /// <summary>
    /// Removes environment variables by their name and value.
    /// </summary>
    /// <param name="command">The command to which environment variables will be removed.</param>
    /// <param name="vars">environment variables to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerComposeBuild operator -(DockerComposeBuild command, IEnumerable<(string name, string value)> vars) => command.RemoveVars(vars);
}

[ExcludeFromCodeCoverage]
public partial record DockerComposeCommit: ICommandLine
{
    /// <summary>
    /// Appends an argument.
    /// </summary>
    /// <param name="command">The command to which an argument will be added.</param>
    /// <param name="arg">Argument to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerComposeCommit operator +(DockerComposeCommit command, string arg) => command.AddArgs(arg);
    
    /// <summary>
    /// Removes an argument by its name.
    /// </summary>
    /// <param name="command">The command to which an argument will be removed.</param>
    /// <param name="arg">Argument to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerComposeCommit operator -(DockerComposeCommit command, string arg) => command.RemoveArgs(arg);

    /// <summary>
    /// Appends arguments.
    /// </summary>
    /// <param name="command">The command to which arguments will be added.</param>
    /// <param name="args">Arguments to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>    
    public static DockerComposeCommit operator +(DockerComposeCommit command, IEnumerable<string> args) => command.AddArgs(args);

    /// <summary>
    /// Removes arguments by their name.
    /// </summary>
    /// <param name="command">The command to which arguments will be removed.</param>
    /// <param name="args">Arguments to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerComposeCommit operator -(DockerComposeCommit command, IEnumerable<string> args) => command.RemoveArgs(args);
    
    /// <summary>
    /// Appends an environment variable.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be added.</param>
    /// <param name="var">Environment variable to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerComposeCommit operator +(DockerComposeCommit command, (string name, string value) var) => command.AddVars(var);
    
    /// <summary>
    /// Removes environment variable by its name and value.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be removed.</param>
    /// <param name="var">Environment variable to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerComposeCommit operator -(DockerComposeCommit command, (string name, string value) var) => command.RemoveVars(var);
    
    /// <summary>
    /// Appends environment variables.
    /// </summary>
    /// <param name="command">The command to which environment variables will be added.</param>
    /// <param name="vars">Environment variables to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerComposeCommit operator +(DockerComposeCommit command, IEnumerable<(string name, string value)> vars) => command.AddVars(vars);
    
    /// <summary>
    /// Removes environment variables by their name and value.
    /// </summary>
    /// <param name="command">The command to which environment variables will be removed.</param>
    /// <param name="vars">environment variables to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerComposeCommit operator -(DockerComposeCommit command, IEnumerable<(string name, string value)> vars) => command.RemoveVars(vars);
}

[ExcludeFromCodeCoverage]
public partial record DockerComposeConfig: ICommandLine
{
    /// <summary>
    /// Appends an argument.
    /// </summary>
    /// <param name="command">The command to which an argument will be added.</param>
    /// <param name="arg">Argument to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerComposeConfig operator +(DockerComposeConfig command, string arg) => command.AddArgs(arg);
    
    /// <summary>
    /// Removes an argument by its name.
    /// </summary>
    /// <param name="command">The command to which an argument will be removed.</param>
    /// <param name="arg">Argument to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerComposeConfig operator -(DockerComposeConfig command, string arg) => command.RemoveArgs(arg);

    /// <summary>
    /// Appends arguments.
    /// </summary>
    /// <param name="command">The command to which arguments will be added.</param>
    /// <param name="args">Arguments to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>    
    public static DockerComposeConfig operator +(DockerComposeConfig command, IEnumerable<string> args) => command.AddArgs(args);

    /// <summary>
    /// Removes arguments by their name.
    /// </summary>
    /// <param name="command">The command to which arguments will be removed.</param>
    /// <param name="args">Arguments to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerComposeConfig operator -(DockerComposeConfig command, IEnumerable<string> args) => command.RemoveArgs(args);
    
    /// <summary>
    /// Appends an environment variable.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be added.</param>
    /// <param name="var">Environment variable to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerComposeConfig operator +(DockerComposeConfig command, (string name, string value) var) => command.AddVars(var);
    
    /// <summary>
    /// Removes environment variable by its name and value.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be removed.</param>
    /// <param name="var">Environment variable to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerComposeConfig operator -(DockerComposeConfig command, (string name, string value) var) => command.RemoveVars(var);
    
    /// <summary>
    /// Appends environment variables.
    /// </summary>
    /// <param name="command">The command to which environment variables will be added.</param>
    /// <param name="vars">Environment variables to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerComposeConfig operator +(DockerComposeConfig command, IEnumerable<(string name, string value)> vars) => command.AddVars(vars);
    
    /// <summary>
    /// Removes environment variables by their name and value.
    /// </summary>
    /// <param name="command">The command to which environment variables will be removed.</param>
    /// <param name="vars">environment variables to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerComposeConfig operator -(DockerComposeConfig command, IEnumerable<(string name, string value)> vars) => command.RemoveVars(vars);
}

[ExcludeFromCodeCoverage]
public partial record DockerComposeCopy: ICommandLine
{
    /// <summary>
    /// Appends an argument.
    /// </summary>
    /// <param name="command">The command to which an argument will be added.</param>
    /// <param name="arg">Argument to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerComposeCopy operator +(DockerComposeCopy command, string arg) => command.AddArgs(arg);
    
    /// <summary>
    /// Removes an argument by its name.
    /// </summary>
    /// <param name="command">The command to which an argument will be removed.</param>
    /// <param name="arg">Argument to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerComposeCopy operator -(DockerComposeCopy command, string arg) => command.RemoveArgs(arg);

    /// <summary>
    /// Appends arguments.
    /// </summary>
    /// <param name="command">The command to which arguments will be added.</param>
    /// <param name="args">Arguments to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>    
    public static DockerComposeCopy operator +(DockerComposeCopy command, IEnumerable<string> args) => command.AddArgs(args);

    /// <summary>
    /// Removes arguments by their name.
    /// </summary>
    /// <param name="command">The command to which arguments will be removed.</param>
    /// <param name="args">Arguments to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerComposeCopy operator -(DockerComposeCopy command, IEnumerable<string> args) => command.RemoveArgs(args);
    
    /// <summary>
    /// Appends an environment variable.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be added.</param>
    /// <param name="var">Environment variable to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerComposeCopy operator +(DockerComposeCopy command, (string name, string value) var) => command.AddVars(var);
    
    /// <summary>
    /// Removes environment variable by its name and value.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be removed.</param>
    /// <param name="var">Environment variable to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerComposeCopy operator -(DockerComposeCopy command, (string name, string value) var) => command.RemoveVars(var);
    
    /// <summary>
    /// Appends environment variables.
    /// </summary>
    /// <param name="command">The command to which environment variables will be added.</param>
    /// <param name="vars">Environment variables to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerComposeCopy operator +(DockerComposeCopy command, IEnumerable<(string name, string value)> vars) => command.AddVars(vars);
    
    /// <summary>
    /// Removes environment variables by their name and value.
    /// </summary>
    /// <param name="command">The command to which environment variables will be removed.</param>
    /// <param name="vars">environment variables to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerComposeCopy operator -(DockerComposeCopy command, IEnumerable<(string name, string value)> vars) => command.RemoveVars(vars);
}

[ExcludeFromCodeCoverage]
public partial record DockerComposeCreate: ICommandLine
{
    /// <summary>
    /// Appends an argument.
    /// </summary>
    /// <param name="command">The command to which an argument will be added.</param>
    /// <param name="arg">Argument to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerComposeCreate operator +(DockerComposeCreate command, string arg) => command.AddArgs(arg);
    
    /// <summary>
    /// Removes an argument by its name.
    /// </summary>
    /// <param name="command">The command to which an argument will be removed.</param>
    /// <param name="arg">Argument to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerComposeCreate operator -(DockerComposeCreate command, string arg) => command.RemoveArgs(arg);

    /// <summary>
    /// Appends arguments.
    /// </summary>
    /// <param name="command">The command to which arguments will be added.</param>
    /// <param name="args">Arguments to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>    
    public static DockerComposeCreate operator +(DockerComposeCreate command, IEnumerable<string> args) => command.AddArgs(args);

    /// <summary>
    /// Removes arguments by their name.
    /// </summary>
    /// <param name="command">The command to which arguments will be removed.</param>
    /// <param name="args">Arguments to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerComposeCreate operator -(DockerComposeCreate command, IEnumerable<string> args) => command.RemoveArgs(args);
    
    /// <summary>
    /// Appends an environment variable.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be added.</param>
    /// <param name="var">Environment variable to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerComposeCreate operator +(DockerComposeCreate command, (string name, string value) var) => command.AddVars(var);
    
    /// <summary>
    /// Removes environment variable by its name and value.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be removed.</param>
    /// <param name="var">Environment variable to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerComposeCreate operator -(DockerComposeCreate command, (string name, string value) var) => command.RemoveVars(var);
    
    /// <summary>
    /// Appends environment variables.
    /// </summary>
    /// <param name="command">The command to which environment variables will be added.</param>
    /// <param name="vars">Environment variables to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerComposeCreate operator +(DockerComposeCreate command, IEnumerable<(string name, string value)> vars) => command.AddVars(vars);
    
    /// <summary>
    /// Removes environment variables by their name and value.
    /// </summary>
    /// <param name="command">The command to which environment variables will be removed.</param>
    /// <param name="vars">environment variables to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerComposeCreate operator -(DockerComposeCreate command, IEnumerable<(string name, string value)> vars) => command.RemoveVars(vars);
}

[ExcludeFromCodeCoverage]
public partial record DockerComposeDown: ICommandLine
{
    /// <summary>
    /// Appends an argument.
    /// </summary>
    /// <param name="command">The command to which an argument will be added.</param>
    /// <param name="arg">Argument to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerComposeDown operator +(DockerComposeDown command, string arg) => command.AddArgs(arg);
    
    /// <summary>
    /// Removes an argument by its name.
    /// </summary>
    /// <param name="command">The command to which an argument will be removed.</param>
    /// <param name="arg">Argument to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerComposeDown operator -(DockerComposeDown command, string arg) => command.RemoveArgs(arg);

    /// <summary>
    /// Appends arguments.
    /// </summary>
    /// <param name="command">The command to which arguments will be added.</param>
    /// <param name="args">Arguments to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>    
    public static DockerComposeDown operator +(DockerComposeDown command, IEnumerable<string> args) => command.AddArgs(args);

    /// <summary>
    /// Removes arguments by their name.
    /// </summary>
    /// <param name="command">The command to which arguments will be removed.</param>
    /// <param name="args">Arguments to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerComposeDown operator -(DockerComposeDown command, IEnumerable<string> args) => command.RemoveArgs(args);
    
    /// <summary>
    /// Appends an environment variable.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be added.</param>
    /// <param name="var">Environment variable to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerComposeDown operator +(DockerComposeDown command, (string name, string value) var) => command.AddVars(var);
    
    /// <summary>
    /// Removes environment variable by its name and value.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be removed.</param>
    /// <param name="var">Environment variable to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerComposeDown operator -(DockerComposeDown command, (string name, string value) var) => command.RemoveVars(var);
    
    /// <summary>
    /// Appends environment variables.
    /// </summary>
    /// <param name="command">The command to which environment variables will be added.</param>
    /// <param name="vars">Environment variables to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerComposeDown operator +(DockerComposeDown command, IEnumerable<(string name, string value)> vars) => command.AddVars(vars);
    
    /// <summary>
    /// Removes environment variables by their name and value.
    /// </summary>
    /// <param name="command">The command to which environment variables will be removed.</param>
    /// <param name="vars">environment variables to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerComposeDown operator -(DockerComposeDown command, IEnumerable<(string name, string value)> vars) => command.RemoveVars(vars);
}

[ExcludeFromCodeCoverage]
public partial record DockerComposeEvents: ICommandLine
{
    /// <summary>
    /// Appends an argument.
    /// </summary>
    /// <param name="command">The command to which an argument will be added.</param>
    /// <param name="arg">Argument to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerComposeEvents operator +(DockerComposeEvents command, string arg) => command.AddArgs(arg);
    
    /// <summary>
    /// Removes an argument by its name.
    /// </summary>
    /// <param name="command">The command to which an argument will be removed.</param>
    /// <param name="arg">Argument to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerComposeEvents operator -(DockerComposeEvents command, string arg) => command.RemoveArgs(arg);

    /// <summary>
    /// Appends arguments.
    /// </summary>
    /// <param name="command">The command to which arguments will be added.</param>
    /// <param name="args">Arguments to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>    
    public static DockerComposeEvents operator +(DockerComposeEvents command, IEnumerable<string> args) => command.AddArgs(args);

    /// <summary>
    /// Removes arguments by their name.
    /// </summary>
    /// <param name="command">The command to which arguments will be removed.</param>
    /// <param name="args">Arguments to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerComposeEvents operator -(DockerComposeEvents command, IEnumerable<string> args) => command.RemoveArgs(args);
    
    /// <summary>
    /// Appends an environment variable.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be added.</param>
    /// <param name="var">Environment variable to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerComposeEvents operator +(DockerComposeEvents command, (string name, string value) var) => command.AddVars(var);
    
    /// <summary>
    /// Removes environment variable by its name and value.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be removed.</param>
    /// <param name="var">Environment variable to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerComposeEvents operator -(DockerComposeEvents command, (string name, string value) var) => command.RemoveVars(var);
    
    /// <summary>
    /// Appends environment variables.
    /// </summary>
    /// <param name="command">The command to which environment variables will be added.</param>
    /// <param name="vars">Environment variables to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerComposeEvents operator +(DockerComposeEvents command, IEnumerable<(string name, string value)> vars) => command.AddVars(vars);
    
    /// <summary>
    /// Removes environment variables by their name and value.
    /// </summary>
    /// <param name="command">The command to which environment variables will be removed.</param>
    /// <param name="vars">environment variables to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerComposeEvents operator -(DockerComposeEvents command, IEnumerable<(string name, string value)> vars) => command.RemoveVars(vars);
}

[ExcludeFromCodeCoverage]
public partial record DockerComposeExec: ICommandLine
{
    /// <summary>
    /// Appends an argument.
    /// </summary>
    /// <param name="command">The command to which an argument will be added.</param>
    /// <param name="arg">Argument to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerComposeExec operator +(DockerComposeExec command, string arg) => command.AddArgs(arg);
    
    /// <summary>
    /// Removes an argument by its name.
    /// </summary>
    /// <param name="command">The command to which an argument will be removed.</param>
    /// <param name="arg">Argument to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerComposeExec operator -(DockerComposeExec command, string arg) => command.RemoveArgs(arg);

    /// <summary>
    /// Appends arguments.
    /// </summary>
    /// <param name="command">The command to which arguments will be added.</param>
    /// <param name="args">Arguments to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>    
    public static DockerComposeExec operator +(DockerComposeExec command, IEnumerable<string> args) => command.AddArgs(args);

    /// <summary>
    /// Removes arguments by their name.
    /// </summary>
    /// <param name="command">The command to which arguments will be removed.</param>
    /// <param name="args">Arguments to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerComposeExec operator -(DockerComposeExec command, IEnumerable<string> args) => command.RemoveArgs(args);
    
    /// <summary>
    /// Appends an environment variable.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be added.</param>
    /// <param name="var">Environment variable to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerComposeExec operator +(DockerComposeExec command, (string name, string value) var) => command.AddVars(var);
    
    /// <summary>
    /// Removes environment variable by its name and value.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be removed.</param>
    /// <param name="var">Environment variable to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerComposeExec operator -(DockerComposeExec command, (string name, string value) var) => command.RemoveVars(var);
    
    /// <summary>
    /// Appends environment variables.
    /// </summary>
    /// <param name="command">The command to which environment variables will be added.</param>
    /// <param name="vars">Environment variables to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerComposeExec operator +(DockerComposeExec command, IEnumerable<(string name, string value)> vars) => command.AddVars(vars);
    
    /// <summary>
    /// Removes environment variables by their name and value.
    /// </summary>
    /// <param name="command">The command to which environment variables will be removed.</param>
    /// <param name="vars">environment variables to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerComposeExec operator -(DockerComposeExec command, IEnumerable<(string name, string value)> vars) => command.RemoveVars(vars);
}

[ExcludeFromCodeCoverage]
public partial record DockerComposeExport: ICommandLine
{
    /// <summary>
    /// Appends an argument.
    /// </summary>
    /// <param name="command">The command to which an argument will be added.</param>
    /// <param name="arg">Argument to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerComposeExport operator +(DockerComposeExport command, string arg) => command.AddArgs(arg);
    
    /// <summary>
    /// Removes an argument by its name.
    /// </summary>
    /// <param name="command">The command to which an argument will be removed.</param>
    /// <param name="arg">Argument to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerComposeExport operator -(DockerComposeExport command, string arg) => command.RemoveArgs(arg);

    /// <summary>
    /// Appends arguments.
    /// </summary>
    /// <param name="command">The command to which arguments will be added.</param>
    /// <param name="args">Arguments to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>    
    public static DockerComposeExport operator +(DockerComposeExport command, IEnumerable<string> args) => command.AddArgs(args);

    /// <summary>
    /// Removes arguments by their name.
    /// </summary>
    /// <param name="command">The command to which arguments will be removed.</param>
    /// <param name="args">Arguments to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerComposeExport operator -(DockerComposeExport command, IEnumerable<string> args) => command.RemoveArgs(args);
    
    /// <summary>
    /// Appends an environment variable.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be added.</param>
    /// <param name="var">Environment variable to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerComposeExport operator +(DockerComposeExport command, (string name, string value) var) => command.AddVars(var);
    
    /// <summary>
    /// Removes environment variable by its name and value.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be removed.</param>
    /// <param name="var">Environment variable to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerComposeExport operator -(DockerComposeExport command, (string name, string value) var) => command.RemoveVars(var);
    
    /// <summary>
    /// Appends environment variables.
    /// </summary>
    /// <param name="command">The command to which environment variables will be added.</param>
    /// <param name="vars">Environment variables to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerComposeExport operator +(DockerComposeExport command, IEnumerable<(string name, string value)> vars) => command.AddVars(vars);
    
    /// <summary>
    /// Removes environment variables by their name and value.
    /// </summary>
    /// <param name="command">The command to which environment variables will be removed.</param>
    /// <param name="vars">environment variables to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerComposeExport operator -(DockerComposeExport command, IEnumerable<(string name, string value)> vars) => command.RemoveVars(vars);
}

[ExcludeFromCodeCoverage]
public partial record DockerComposeImages: ICommandLine
{
    /// <summary>
    /// Appends an argument.
    /// </summary>
    /// <param name="command">The command to which an argument will be added.</param>
    /// <param name="arg">Argument to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerComposeImages operator +(DockerComposeImages command, string arg) => command.AddArgs(arg);
    
    /// <summary>
    /// Removes an argument by its name.
    /// </summary>
    /// <param name="command">The command to which an argument will be removed.</param>
    /// <param name="arg">Argument to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerComposeImages operator -(DockerComposeImages command, string arg) => command.RemoveArgs(arg);

    /// <summary>
    /// Appends arguments.
    /// </summary>
    /// <param name="command">The command to which arguments will be added.</param>
    /// <param name="args">Arguments to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>    
    public static DockerComposeImages operator +(DockerComposeImages command, IEnumerable<string> args) => command.AddArgs(args);

    /// <summary>
    /// Removes arguments by their name.
    /// </summary>
    /// <param name="command">The command to which arguments will be removed.</param>
    /// <param name="args">Arguments to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerComposeImages operator -(DockerComposeImages command, IEnumerable<string> args) => command.RemoveArgs(args);
    
    /// <summary>
    /// Appends an environment variable.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be added.</param>
    /// <param name="var">Environment variable to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerComposeImages operator +(DockerComposeImages command, (string name, string value) var) => command.AddVars(var);
    
    /// <summary>
    /// Removes environment variable by its name and value.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be removed.</param>
    /// <param name="var">Environment variable to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerComposeImages operator -(DockerComposeImages command, (string name, string value) var) => command.RemoveVars(var);
    
    /// <summary>
    /// Appends environment variables.
    /// </summary>
    /// <param name="command">The command to which environment variables will be added.</param>
    /// <param name="vars">Environment variables to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerComposeImages operator +(DockerComposeImages command, IEnumerable<(string name, string value)> vars) => command.AddVars(vars);
    
    /// <summary>
    /// Removes environment variables by their name and value.
    /// </summary>
    /// <param name="command">The command to which environment variables will be removed.</param>
    /// <param name="vars">environment variables to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerComposeImages operator -(DockerComposeImages command, IEnumerable<(string name, string value)> vars) => command.RemoveVars(vars);
}

[ExcludeFromCodeCoverage]
public partial record DockerComposeKill: ICommandLine
{
    /// <summary>
    /// Appends an argument.
    /// </summary>
    /// <param name="command">The command to which an argument will be added.</param>
    /// <param name="arg">Argument to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerComposeKill operator +(DockerComposeKill command, string arg) => command.AddArgs(arg);
    
    /// <summary>
    /// Removes an argument by its name.
    /// </summary>
    /// <param name="command">The command to which an argument will be removed.</param>
    /// <param name="arg">Argument to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerComposeKill operator -(DockerComposeKill command, string arg) => command.RemoveArgs(arg);

    /// <summary>
    /// Appends arguments.
    /// </summary>
    /// <param name="command">The command to which arguments will be added.</param>
    /// <param name="args">Arguments to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>    
    public static DockerComposeKill operator +(DockerComposeKill command, IEnumerable<string> args) => command.AddArgs(args);

    /// <summary>
    /// Removes arguments by their name.
    /// </summary>
    /// <param name="command">The command to which arguments will be removed.</param>
    /// <param name="args">Arguments to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerComposeKill operator -(DockerComposeKill command, IEnumerable<string> args) => command.RemoveArgs(args);
    
    /// <summary>
    /// Appends an environment variable.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be added.</param>
    /// <param name="var">Environment variable to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerComposeKill operator +(DockerComposeKill command, (string name, string value) var) => command.AddVars(var);
    
    /// <summary>
    /// Removes environment variable by its name and value.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be removed.</param>
    /// <param name="var">Environment variable to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerComposeKill operator -(DockerComposeKill command, (string name, string value) var) => command.RemoveVars(var);
    
    /// <summary>
    /// Appends environment variables.
    /// </summary>
    /// <param name="command">The command to which environment variables will be added.</param>
    /// <param name="vars">Environment variables to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerComposeKill operator +(DockerComposeKill command, IEnumerable<(string name, string value)> vars) => command.AddVars(vars);
    
    /// <summary>
    /// Removes environment variables by their name and value.
    /// </summary>
    /// <param name="command">The command to which environment variables will be removed.</param>
    /// <param name="vars">environment variables to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerComposeKill operator -(DockerComposeKill command, IEnumerable<(string name, string value)> vars) => command.RemoveVars(vars);
}

[ExcludeFromCodeCoverage]
public partial record DockerComposeList: ICommandLine
{
    /// <summary>
    /// Appends an argument.
    /// </summary>
    /// <param name="command">The command to which an argument will be added.</param>
    /// <param name="arg">Argument to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerComposeList operator +(DockerComposeList command, string arg) => command.AddArgs(arg);
    
    /// <summary>
    /// Removes an argument by its name.
    /// </summary>
    /// <param name="command">The command to which an argument will be removed.</param>
    /// <param name="arg">Argument to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerComposeList operator -(DockerComposeList command, string arg) => command.RemoveArgs(arg);

    /// <summary>
    /// Appends arguments.
    /// </summary>
    /// <param name="command">The command to which arguments will be added.</param>
    /// <param name="args">Arguments to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>    
    public static DockerComposeList operator +(DockerComposeList command, IEnumerable<string> args) => command.AddArgs(args);

    /// <summary>
    /// Removes arguments by their name.
    /// </summary>
    /// <param name="command">The command to which arguments will be removed.</param>
    /// <param name="args">Arguments to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerComposeList operator -(DockerComposeList command, IEnumerable<string> args) => command.RemoveArgs(args);
    
    /// <summary>
    /// Appends an environment variable.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be added.</param>
    /// <param name="var">Environment variable to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerComposeList operator +(DockerComposeList command, (string name, string value) var) => command.AddVars(var);
    
    /// <summary>
    /// Removes environment variable by its name and value.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be removed.</param>
    /// <param name="var">Environment variable to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerComposeList operator -(DockerComposeList command, (string name, string value) var) => command.RemoveVars(var);
    
    /// <summary>
    /// Appends environment variables.
    /// </summary>
    /// <param name="command">The command to which environment variables will be added.</param>
    /// <param name="vars">Environment variables to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerComposeList operator +(DockerComposeList command, IEnumerable<(string name, string value)> vars) => command.AddVars(vars);
    
    /// <summary>
    /// Removes environment variables by their name and value.
    /// </summary>
    /// <param name="command">The command to which environment variables will be removed.</param>
    /// <param name="vars">environment variables to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerComposeList operator -(DockerComposeList command, IEnumerable<(string name, string value)> vars) => command.RemoveVars(vars);
}

[ExcludeFromCodeCoverage]
public partial record DockerComposeLogs: ICommandLine
{
    /// <summary>
    /// Appends an argument.
    /// </summary>
    /// <param name="command">The command to which an argument will be added.</param>
    /// <param name="arg">Argument to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerComposeLogs operator +(DockerComposeLogs command, string arg) => command.AddArgs(arg);
    
    /// <summary>
    /// Removes an argument by its name.
    /// </summary>
    /// <param name="command">The command to which an argument will be removed.</param>
    /// <param name="arg">Argument to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerComposeLogs operator -(DockerComposeLogs command, string arg) => command.RemoveArgs(arg);

    /// <summary>
    /// Appends arguments.
    /// </summary>
    /// <param name="command">The command to which arguments will be added.</param>
    /// <param name="args">Arguments to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>    
    public static DockerComposeLogs operator +(DockerComposeLogs command, IEnumerable<string> args) => command.AddArgs(args);

    /// <summary>
    /// Removes arguments by their name.
    /// </summary>
    /// <param name="command">The command to which arguments will be removed.</param>
    /// <param name="args">Arguments to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerComposeLogs operator -(DockerComposeLogs command, IEnumerable<string> args) => command.RemoveArgs(args);
    
    /// <summary>
    /// Appends an environment variable.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be added.</param>
    /// <param name="var">Environment variable to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerComposeLogs operator +(DockerComposeLogs command, (string name, string value) var) => command.AddVars(var);
    
    /// <summary>
    /// Removes environment variable by its name and value.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be removed.</param>
    /// <param name="var">Environment variable to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerComposeLogs operator -(DockerComposeLogs command, (string name, string value) var) => command.RemoveVars(var);
    
    /// <summary>
    /// Appends environment variables.
    /// </summary>
    /// <param name="command">The command to which environment variables will be added.</param>
    /// <param name="vars">Environment variables to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerComposeLogs operator +(DockerComposeLogs command, IEnumerable<(string name, string value)> vars) => command.AddVars(vars);
    
    /// <summary>
    /// Removes environment variables by their name and value.
    /// </summary>
    /// <param name="command">The command to which environment variables will be removed.</param>
    /// <param name="vars">environment variables to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerComposeLogs operator -(DockerComposeLogs command, IEnumerable<(string name, string value)> vars) => command.RemoveVars(vars);
}

[ExcludeFromCodeCoverage]
public partial record DockerComposePause: ICommandLine
{
    /// <summary>
    /// Appends an argument.
    /// </summary>
    /// <param name="command">The command to which an argument will be added.</param>
    /// <param name="arg">Argument to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerComposePause operator +(DockerComposePause command, string arg) => command.AddArgs(arg);
    
    /// <summary>
    /// Removes an argument by its name.
    /// </summary>
    /// <param name="command">The command to which an argument will be removed.</param>
    /// <param name="arg">Argument to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerComposePause operator -(DockerComposePause command, string arg) => command.RemoveArgs(arg);

    /// <summary>
    /// Appends arguments.
    /// </summary>
    /// <param name="command">The command to which arguments will be added.</param>
    /// <param name="args">Arguments to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>    
    public static DockerComposePause operator +(DockerComposePause command, IEnumerable<string> args) => command.AddArgs(args);

    /// <summary>
    /// Removes arguments by their name.
    /// </summary>
    /// <param name="command">The command to which arguments will be removed.</param>
    /// <param name="args">Arguments to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerComposePause operator -(DockerComposePause command, IEnumerable<string> args) => command.RemoveArgs(args);
    
    /// <summary>
    /// Appends an environment variable.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be added.</param>
    /// <param name="var">Environment variable to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerComposePause operator +(DockerComposePause command, (string name, string value) var) => command.AddVars(var);
    
    /// <summary>
    /// Removes environment variable by its name and value.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be removed.</param>
    /// <param name="var">Environment variable to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerComposePause operator -(DockerComposePause command, (string name, string value) var) => command.RemoveVars(var);
    
    /// <summary>
    /// Appends environment variables.
    /// </summary>
    /// <param name="command">The command to which environment variables will be added.</param>
    /// <param name="vars">Environment variables to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerComposePause operator +(DockerComposePause command, IEnumerable<(string name, string value)> vars) => command.AddVars(vars);
    
    /// <summary>
    /// Removes environment variables by their name and value.
    /// </summary>
    /// <param name="command">The command to which environment variables will be removed.</param>
    /// <param name="vars">environment variables to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerComposePause operator -(DockerComposePause command, IEnumerable<(string name, string value)> vars) => command.RemoveVars(vars);
}

[ExcludeFromCodeCoverage]
public partial record DockerComposePort: ICommandLine
{
    /// <summary>
    /// Appends an argument.
    /// </summary>
    /// <param name="command">The command to which an argument will be added.</param>
    /// <param name="arg">Argument to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerComposePort operator +(DockerComposePort command, string arg) => command.AddArgs(arg);
    
    /// <summary>
    /// Removes an argument by its name.
    /// </summary>
    /// <param name="command">The command to which an argument will be removed.</param>
    /// <param name="arg">Argument to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerComposePort operator -(DockerComposePort command, string arg) => command.RemoveArgs(arg);

    /// <summary>
    /// Appends arguments.
    /// </summary>
    /// <param name="command">The command to which arguments will be added.</param>
    /// <param name="args">Arguments to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>    
    public static DockerComposePort operator +(DockerComposePort command, IEnumerable<string> args) => command.AddArgs(args);

    /// <summary>
    /// Removes arguments by their name.
    /// </summary>
    /// <param name="command">The command to which arguments will be removed.</param>
    /// <param name="args">Arguments to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerComposePort operator -(DockerComposePort command, IEnumerable<string> args) => command.RemoveArgs(args);
    
    /// <summary>
    /// Appends an environment variable.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be added.</param>
    /// <param name="var">Environment variable to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerComposePort operator +(DockerComposePort command, (string name, string value) var) => command.AddVars(var);
    
    /// <summary>
    /// Removes environment variable by its name and value.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be removed.</param>
    /// <param name="var">Environment variable to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerComposePort operator -(DockerComposePort command, (string name, string value) var) => command.RemoveVars(var);
    
    /// <summary>
    /// Appends environment variables.
    /// </summary>
    /// <param name="command">The command to which environment variables will be added.</param>
    /// <param name="vars">Environment variables to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerComposePort operator +(DockerComposePort command, IEnumerable<(string name, string value)> vars) => command.AddVars(vars);
    
    /// <summary>
    /// Removes environment variables by their name and value.
    /// </summary>
    /// <param name="command">The command to which environment variables will be removed.</param>
    /// <param name="vars">environment variables to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerComposePort operator -(DockerComposePort command, IEnumerable<(string name, string value)> vars) => command.RemoveVars(vars);
}

[ExcludeFromCodeCoverage]
public partial record DockerComposePs: ICommandLine
{
    /// <summary>
    /// Appends an argument.
    /// </summary>
    /// <param name="command">The command to which an argument will be added.</param>
    /// <param name="arg">Argument to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerComposePs operator +(DockerComposePs command, string arg) => command.AddArgs(arg);
    
    /// <summary>
    /// Removes an argument by its name.
    /// </summary>
    /// <param name="command">The command to which an argument will be removed.</param>
    /// <param name="arg">Argument to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerComposePs operator -(DockerComposePs command, string arg) => command.RemoveArgs(arg);

    /// <summary>
    /// Appends arguments.
    /// </summary>
    /// <param name="command">The command to which arguments will be added.</param>
    /// <param name="args">Arguments to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>    
    public static DockerComposePs operator +(DockerComposePs command, IEnumerable<string> args) => command.AddArgs(args);

    /// <summary>
    /// Removes arguments by their name.
    /// </summary>
    /// <param name="command">The command to which arguments will be removed.</param>
    /// <param name="args">Arguments to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerComposePs operator -(DockerComposePs command, IEnumerable<string> args) => command.RemoveArgs(args);
    
    /// <summary>
    /// Appends an environment variable.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be added.</param>
    /// <param name="var">Environment variable to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerComposePs operator +(DockerComposePs command, (string name, string value) var) => command.AddVars(var);
    
    /// <summary>
    /// Removes environment variable by its name and value.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be removed.</param>
    /// <param name="var">Environment variable to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerComposePs operator -(DockerComposePs command, (string name, string value) var) => command.RemoveVars(var);
    
    /// <summary>
    /// Appends environment variables.
    /// </summary>
    /// <param name="command">The command to which environment variables will be added.</param>
    /// <param name="vars">Environment variables to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerComposePs operator +(DockerComposePs command, IEnumerable<(string name, string value)> vars) => command.AddVars(vars);
    
    /// <summary>
    /// Removes environment variables by their name and value.
    /// </summary>
    /// <param name="command">The command to which environment variables will be removed.</param>
    /// <param name="vars">environment variables to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerComposePs operator -(DockerComposePs command, IEnumerable<(string name, string value)> vars) => command.RemoveVars(vars);
}

[ExcludeFromCodeCoverage]
public partial record DockerComposePublish: ICommandLine
{
    /// <summary>
    /// Appends an argument.
    /// </summary>
    /// <param name="command">The command to which an argument will be added.</param>
    /// <param name="arg">Argument to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerComposePublish operator +(DockerComposePublish command, string arg) => command.AddArgs(arg);
    
    /// <summary>
    /// Removes an argument by its name.
    /// </summary>
    /// <param name="command">The command to which an argument will be removed.</param>
    /// <param name="arg">Argument to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerComposePublish operator -(DockerComposePublish command, string arg) => command.RemoveArgs(arg);

    /// <summary>
    /// Appends arguments.
    /// </summary>
    /// <param name="command">The command to which arguments will be added.</param>
    /// <param name="args">Arguments to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>    
    public static DockerComposePublish operator +(DockerComposePublish command, IEnumerable<string> args) => command.AddArgs(args);

    /// <summary>
    /// Removes arguments by their name.
    /// </summary>
    /// <param name="command">The command to which arguments will be removed.</param>
    /// <param name="args">Arguments to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerComposePublish operator -(DockerComposePublish command, IEnumerable<string> args) => command.RemoveArgs(args);
    
    /// <summary>
    /// Appends an environment variable.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be added.</param>
    /// <param name="var">Environment variable to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerComposePublish operator +(DockerComposePublish command, (string name, string value) var) => command.AddVars(var);
    
    /// <summary>
    /// Removes environment variable by its name and value.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be removed.</param>
    /// <param name="var">Environment variable to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerComposePublish operator -(DockerComposePublish command, (string name, string value) var) => command.RemoveVars(var);
    
    /// <summary>
    /// Appends environment variables.
    /// </summary>
    /// <param name="command">The command to which environment variables will be added.</param>
    /// <param name="vars">Environment variables to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerComposePublish operator +(DockerComposePublish command, IEnumerable<(string name, string value)> vars) => command.AddVars(vars);
    
    /// <summary>
    /// Removes environment variables by their name and value.
    /// </summary>
    /// <param name="command">The command to which environment variables will be removed.</param>
    /// <param name="vars">environment variables to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerComposePublish operator -(DockerComposePublish command, IEnumerable<(string name, string value)> vars) => command.RemoveVars(vars);
}

[ExcludeFromCodeCoverage]
public partial record DockerComposePull: ICommandLine
{
    /// <summary>
    /// Appends an argument.
    /// </summary>
    /// <param name="command">The command to which an argument will be added.</param>
    /// <param name="arg">Argument to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerComposePull operator +(DockerComposePull command, string arg) => command.AddArgs(arg);
    
    /// <summary>
    /// Removes an argument by its name.
    /// </summary>
    /// <param name="command">The command to which an argument will be removed.</param>
    /// <param name="arg">Argument to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerComposePull operator -(DockerComposePull command, string arg) => command.RemoveArgs(arg);

    /// <summary>
    /// Appends arguments.
    /// </summary>
    /// <param name="command">The command to which arguments will be added.</param>
    /// <param name="args">Arguments to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>    
    public static DockerComposePull operator +(DockerComposePull command, IEnumerable<string> args) => command.AddArgs(args);

    /// <summary>
    /// Removes arguments by their name.
    /// </summary>
    /// <param name="command">The command to which arguments will be removed.</param>
    /// <param name="args">Arguments to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerComposePull operator -(DockerComposePull command, IEnumerable<string> args) => command.RemoveArgs(args);
    
    /// <summary>
    /// Appends an environment variable.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be added.</param>
    /// <param name="var">Environment variable to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerComposePull operator +(DockerComposePull command, (string name, string value) var) => command.AddVars(var);
    
    /// <summary>
    /// Removes environment variable by its name and value.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be removed.</param>
    /// <param name="var">Environment variable to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerComposePull operator -(DockerComposePull command, (string name, string value) var) => command.RemoveVars(var);
    
    /// <summary>
    /// Appends environment variables.
    /// </summary>
    /// <param name="command">The command to which environment variables will be added.</param>
    /// <param name="vars">Environment variables to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerComposePull operator +(DockerComposePull command, IEnumerable<(string name, string value)> vars) => command.AddVars(vars);
    
    /// <summary>
    /// Removes environment variables by their name and value.
    /// </summary>
    /// <param name="command">The command to which environment variables will be removed.</param>
    /// <param name="vars">environment variables to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerComposePull operator -(DockerComposePull command, IEnumerable<(string name, string value)> vars) => command.RemoveVars(vars);
}

[ExcludeFromCodeCoverage]
public partial record DockerComposePush: ICommandLine
{
    /// <summary>
    /// Appends an argument.
    /// </summary>
    /// <param name="command">The command to which an argument will be added.</param>
    /// <param name="arg">Argument to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerComposePush operator +(DockerComposePush command, string arg) => command.AddArgs(arg);
    
    /// <summary>
    /// Removes an argument by its name.
    /// </summary>
    /// <param name="command">The command to which an argument will be removed.</param>
    /// <param name="arg">Argument to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerComposePush operator -(DockerComposePush command, string arg) => command.RemoveArgs(arg);

    /// <summary>
    /// Appends arguments.
    /// </summary>
    /// <param name="command">The command to which arguments will be added.</param>
    /// <param name="args">Arguments to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>    
    public static DockerComposePush operator +(DockerComposePush command, IEnumerable<string> args) => command.AddArgs(args);

    /// <summary>
    /// Removes arguments by their name.
    /// </summary>
    /// <param name="command">The command to which arguments will be removed.</param>
    /// <param name="args">Arguments to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerComposePush operator -(DockerComposePush command, IEnumerable<string> args) => command.RemoveArgs(args);
    
    /// <summary>
    /// Appends an environment variable.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be added.</param>
    /// <param name="var">Environment variable to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerComposePush operator +(DockerComposePush command, (string name, string value) var) => command.AddVars(var);
    
    /// <summary>
    /// Removes environment variable by its name and value.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be removed.</param>
    /// <param name="var">Environment variable to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerComposePush operator -(DockerComposePush command, (string name, string value) var) => command.RemoveVars(var);
    
    /// <summary>
    /// Appends environment variables.
    /// </summary>
    /// <param name="command">The command to which environment variables will be added.</param>
    /// <param name="vars">Environment variables to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerComposePush operator +(DockerComposePush command, IEnumerable<(string name, string value)> vars) => command.AddVars(vars);
    
    /// <summary>
    /// Removes environment variables by their name and value.
    /// </summary>
    /// <param name="command">The command to which environment variables will be removed.</param>
    /// <param name="vars">environment variables to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerComposePush operator -(DockerComposePush command, IEnumerable<(string name, string value)> vars) => command.RemoveVars(vars);
}

[ExcludeFromCodeCoverage]
public partial record DockerComposeRemove: ICommandLine
{
    /// <summary>
    /// Appends an argument.
    /// </summary>
    /// <param name="command">The command to which an argument will be added.</param>
    /// <param name="arg">Argument to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerComposeRemove operator +(DockerComposeRemove command, string arg) => command.AddArgs(arg);
    
    /// <summary>
    /// Removes an argument by its name.
    /// </summary>
    /// <param name="command">The command to which an argument will be removed.</param>
    /// <param name="arg">Argument to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerComposeRemove operator -(DockerComposeRemove command, string arg) => command.RemoveArgs(arg);

    /// <summary>
    /// Appends arguments.
    /// </summary>
    /// <param name="command">The command to which arguments will be added.</param>
    /// <param name="args">Arguments to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>    
    public static DockerComposeRemove operator +(DockerComposeRemove command, IEnumerable<string> args) => command.AddArgs(args);

    /// <summary>
    /// Removes arguments by their name.
    /// </summary>
    /// <param name="command">The command to which arguments will be removed.</param>
    /// <param name="args">Arguments to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerComposeRemove operator -(DockerComposeRemove command, IEnumerable<string> args) => command.RemoveArgs(args);
    
    /// <summary>
    /// Appends an environment variable.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be added.</param>
    /// <param name="var">Environment variable to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerComposeRemove operator +(DockerComposeRemove command, (string name, string value) var) => command.AddVars(var);
    
    /// <summary>
    /// Removes environment variable by its name and value.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be removed.</param>
    /// <param name="var">Environment variable to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerComposeRemove operator -(DockerComposeRemove command, (string name, string value) var) => command.RemoveVars(var);
    
    /// <summary>
    /// Appends environment variables.
    /// </summary>
    /// <param name="command">The command to which environment variables will be added.</param>
    /// <param name="vars">Environment variables to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerComposeRemove operator +(DockerComposeRemove command, IEnumerable<(string name, string value)> vars) => command.AddVars(vars);
    
    /// <summary>
    /// Removes environment variables by their name and value.
    /// </summary>
    /// <param name="command">The command to which environment variables will be removed.</param>
    /// <param name="vars">environment variables to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerComposeRemove operator -(DockerComposeRemove command, IEnumerable<(string name, string value)> vars) => command.RemoveVars(vars);
}

[ExcludeFromCodeCoverage]
public partial record DockerComposeRestart: ICommandLine
{
    /// <summary>
    /// Appends an argument.
    /// </summary>
    /// <param name="command">The command to which an argument will be added.</param>
    /// <param name="arg">Argument to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerComposeRestart operator +(DockerComposeRestart command, string arg) => command.AddArgs(arg);
    
    /// <summary>
    /// Removes an argument by its name.
    /// </summary>
    /// <param name="command">The command to which an argument will be removed.</param>
    /// <param name="arg">Argument to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerComposeRestart operator -(DockerComposeRestart command, string arg) => command.RemoveArgs(arg);

    /// <summary>
    /// Appends arguments.
    /// </summary>
    /// <param name="command">The command to which arguments will be added.</param>
    /// <param name="args">Arguments to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>    
    public static DockerComposeRestart operator +(DockerComposeRestart command, IEnumerable<string> args) => command.AddArgs(args);

    /// <summary>
    /// Removes arguments by their name.
    /// </summary>
    /// <param name="command">The command to which arguments will be removed.</param>
    /// <param name="args">Arguments to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerComposeRestart operator -(DockerComposeRestart command, IEnumerable<string> args) => command.RemoveArgs(args);
    
    /// <summary>
    /// Appends an environment variable.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be added.</param>
    /// <param name="var">Environment variable to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerComposeRestart operator +(DockerComposeRestart command, (string name, string value) var) => command.AddVars(var);
    
    /// <summary>
    /// Removes environment variable by its name and value.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be removed.</param>
    /// <param name="var">Environment variable to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerComposeRestart operator -(DockerComposeRestart command, (string name, string value) var) => command.RemoveVars(var);
    
    /// <summary>
    /// Appends environment variables.
    /// </summary>
    /// <param name="command">The command to which environment variables will be added.</param>
    /// <param name="vars">Environment variables to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerComposeRestart operator +(DockerComposeRestart command, IEnumerable<(string name, string value)> vars) => command.AddVars(vars);
    
    /// <summary>
    /// Removes environment variables by their name and value.
    /// </summary>
    /// <param name="command">The command to which environment variables will be removed.</param>
    /// <param name="vars">environment variables to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerComposeRestart operator -(DockerComposeRestart command, IEnumerable<(string name, string value)> vars) => command.RemoveVars(vars);
}

[ExcludeFromCodeCoverage]
public partial record DockerComposeRun: ICommandLine
{
    /// <summary>
    /// Appends an argument.
    /// </summary>
    /// <param name="command">The command to which an argument will be added.</param>
    /// <param name="arg">Argument to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerComposeRun operator +(DockerComposeRun command, string arg) => command.AddArgs(arg);
    
    /// <summary>
    /// Removes an argument by its name.
    /// </summary>
    /// <param name="command">The command to which an argument will be removed.</param>
    /// <param name="arg">Argument to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerComposeRun operator -(DockerComposeRun command, string arg) => command.RemoveArgs(arg);

    /// <summary>
    /// Appends arguments.
    /// </summary>
    /// <param name="command">The command to which arguments will be added.</param>
    /// <param name="args">Arguments to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>    
    public static DockerComposeRun operator +(DockerComposeRun command, IEnumerable<string> args) => command.AddArgs(args);

    /// <summary>
    /// Removes arguments by their name.
    /// </summary>
    /// <param name="command">The command to which arguments will be removed.</param>
    /// <param name="args">Arguments to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerComposeRun operator -(DockerComposeRun command, IEnumerable<string> args) => command.RemoveArgs(args);
    
    /// <summary>
    /// Appends an environment variable.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be added.</param>
    /// <param name="var">Environment variable to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerComposeRun operator +(DockerComposeRun command, (string name, string value) var) => command.AddVars(var);
    
    /// <summary>
    /// Removes environment variable by its name and value.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be removed.</param>
    /// <param name="var">Environment variable to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerComposeRun operator -(DockerComposeRun command, (string name, string value) var) => command.RemoveVars(var);
    
    /// <summary>
    /// Appends environment variables.
    /// </summary>
    /// <param name="command">The command to which environment variables will be added.</param>
    /// <param name="vars">Environment variables to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerComposeRun operator +(DockerComposeRun command, IEnumerable<(string name, string value)> vars) => command.AddVars(vars);
    
    /// <summary>
    /// Removes environment variables by their name and value.
    /// </summary>
    /// <param name="command">The command to which environment variables will be removed.</param>
    /// <param name="vars">environment variables to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerComposeRun operator -(DockerComposeRun command, IEnumerable<(string name, string value)> vars) => command.RemoveVars(vars);
}

[ExcludeFromCodeCoverage]
public partial record DockerComposeScale: ICommandLine
{
    /// <summary>
    /// Appends an argument.
    /// </summary>
    /// <param name="command">The command to which an argument will be added.</param>
    /// <param name="arg">Argument to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerComposeScale operator +(DockerComposeScale command, string arg) => command.AddArgs(arg);
    
    /// <summary>
    /// Removes an argument by its name.
    /// </summary>
    /// <param name="command">The command to which an argument will be removed.</param>
    /// <param name="arg">Argument to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerComposeScale operator -(DockerComposeScale command, string arg) => command.RemoveArgs(arg);

    /// <summary>
    /// Appends arguments.
    /// </summary>
    /// <param name="command">The command to which arguments will be added.</param>
    /// <param name="args">Arguments to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>    
    public static DockerComposeScale operator +(DockerComposeScale command, IEnumerable<string> args) => command.AddArgs(args);

    /// <summary>
    /// Removes arguments by their name.
    /// </summary>
    /// <param name="command">The command to which arguments will be removed.</param>
    /// <param name="args">Arguments to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerComposeScale operator -(DockerComposeScale command, IEnumerable<string> args) => command.RemoveArgs(args);
    
    /// <summary>
    /// Appends an environment variable.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be added.</param>
    /// <param name="var">Environment variable to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerComposeScale operator +(DockerComposeScale command, (string name, string value) var) => command.AddVars(var);
    
    /// <summary>
    /// Removes environment variable by its name and value.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be removed.</param>
    /// <param name="var">Environment variable to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerComposeScale operator -(DockerComposeScale command, (string name, string value) var) => command.RemoveVars(var);
    
    /// <summary>
    /// Appends environment variables.
    /// </summary>
    /// <param name="command">The command to which environment variables will be added.</param>
    /// <param name="vars">Environment variables to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerComposeScale operator +(DockerComposeScale command, IEnumerable<(string name, string value)> vars) => command.AddVars(vars);
    
    /// <summary>
    /// Removes environment variables by their name and value.
    /// </summary>
    /// <param name="command">The command to which environment variables will be removed.</param>
    /// <param name="vars">environment variables to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerComposeScale operator -(DockerComposeScale command, IEnumerable<(string name, string value)> vars) => command.RemoveVars(vars);
}

[ExcludeFromCodeCoverage]
public partial record DockerComposeStart: ICommandLine
{
    /// <summary>
    /// Appends an argument.
    /// </summary>
    /// <param name="command">The command to which an argument will be added.</param>
    /// <param name="arg">Argument to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerComposeStart operator +(DockerComposeStart command, string arg) => command.AddArgs(arg);
    
    /// <summary>
    /// Removes an argument by its name.
    /// </summary>
    /// <param name="command">The command to which an argument will be removed.</param>
    /// <param name="arg">Argument to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerComposeStart operator -(DockerComposeStart command, string arg) => command.RemoveArgs(arg);

    /// <summary>
    /// Appends arguments.
    /// </summary>
    /// <param name="command">The command to which arguments will be added.</param>
    /// <param name="args">Arguments to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>    
    public static DockerComposeStart operator +(DockerComposeStart command, IEnumerable<string> args) => command.AddArgs(args);

    /// <summary>
    /// Removes arguments by their name.
    /// </summary>
    /// <param name="command">The command to which arguments will be removed.</param>
    /// <param name="args">Arguments to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerComposeStart operator -(DockerComposeStart command, IEnumerable<string> args) => command.RemoveArgs(args);
    
    /// <summary>
    /// Appends an environment variable.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be added.</param>
    /// <param name="var">Environment variable to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerComposeStart operator +(DockerComposeStart command, (string name, string value) var) => command.AddVars(var);
    
    /// <summary>
    /// Removes environment variable by its name and value.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be removed.</param>
    /// <param name="var">Environment variable to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerComposeStart operator -(DockerComposeStart command, (string name, string value) var) => command.RemoveVars(var);
    
    /// <summary>
    /// Appends environment variables.
    /// </summary>
    /// <param name="command">The command to which environment variables will be added.</param>
    /// <param name="vars">Environment variables to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerComposeStart operator +(DockerComposeStart command, IEnumerable<(string name, string value)> vars) => command.AddVars(vars);
    
    /// <summary>
    /// Removes environment variables by their name and value.
    /// </summary>
    /// <param name="command">The command to which environment variables will be removed.</param>
    /// <param name="vars">environment variables to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerComposeStart operator -(DockerComposeStart command, IEnumerable<(string name, string value)> vars) => command.RemoveVars(vars);
}

[ExcludeFromCodeCoverage]
public partial record DockerComposeStats: ICommandLine
{
    /// <summary>
    /// Appends an argument.
    /// </summary>
    /// <param name="command">The command to which an argument will be added.</param>
    /// <param name="arg">Argument to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerComposeStats operator +(DockerComposeStats command, string arg) => command.AddArgs(arg);
    
    /// <summary>
    /// Removes an argument by its name.
    /// </summary>
    /// <param name="command">The command to which an argument will be removed.</param>
    /// <param name="arg">Argument to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerComposeStats operator -(DockerComposeStats command, string arg) => command.RemoveArgs(arg);

    /// <summary>
    /// Appends arguments.
    /// </summary>
    /// <param name="command">The command to which arguments will be added.</param>
    /// <param name="args">Arguments to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>    
    public static DockerComposeStats operator +(DockerComposeStats command, IEnumerable<string> args) => command.AddArgs(args);

    /// <summary>
    /// Removes arguments by their name.
    /// </summary>
    /// <param name="command">The command to which arguments will be removed.</param>
    /// <param name="args">Arguments to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerComposeStats operator -(DockerComposeStats command, IEnumerable<string> args) => command.RemoveArgs(args);
    
    /// <summary>
    /// Appends an environment variable.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be added.</param>
    /// <param name="var">Environment variable to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerComposeStats operator +(DockerComposeStats command, (string name, string value) var) => command.AddVars(var);
    
    /// <summary>
    /// Removes environment variable by its name and value.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be removed.</param>
    /// <param name="var">Environment variable to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerComposeStats operator -(DockerComposeStats command, (string name, string value) var) => command.RemoveVars(var);
    
    /// <summary>
    /// Appends environment variables.
    /// </summary>
    /// <param name="command">The command to which environment variables will be added.</param>
    /// <param name="vars">Environment variables to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerComposeStats operator +(DockerComposeStats command, IEnumerable<(string name, string value)> vars) => command.AddVars(vars);
    
    /// <summary>
    /// Removes environment variables by their name and value.
    /// </summary>
    /// <param name="command">The command to which environment variables will be removed.</param>
    /// <param name="vars">environment variables to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerComposeStats operator -(DockerComposeStats command, IEnumerable<(string name, string value)> vars) => command.RemoveVars(vars);
}

[ExcludeFromCodeCoverage]
public partial record DockerComposeStop: ICommandLine
{
    /// <summary>
    /// Appends an argument.
    /// </summary>
    /// <param name="command">The command to which an argument will be added.</param>
    /// <param name="arg">Argument to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerComposeStop operator +(DockerComposeStop command, string arg) => command.AddArgs(arg);
    
    /// <summary>
    /// Removes an argument by its name.
    /// </summary>
    /// <param name="command">The command to which an argument will be removed.</param>
    /// <param name="arg">Argument to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerComposeStop operator -(DockerComposeStop command, string arg) => command.RemoveArgs(arg);

    /// <summary>
    /// Appends arguments.
    /// </summary>
    /// <param name="command">The command to which arguments will be added.</param>
    /// <param name="args">Arguments to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>    
    public static DockerComposeStop operator +(DockerComposeStop command, IEnumerable<string> args) => command.AddArgs(args);

    /// <summary>
    /// Removes arguments by their name.
    /// </summary>
    /// <param name="command">The command to which arguments will be removed.</param>
    /// <param name="args">Arguments to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerComposeStop operator -(DockerComposeStop command, IEnumerable<string> args) => command.RemoveArgs(args);
    
    /// <summary>
    /// Appends an environment variable.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be added.</param>
    /// <param name="var">Environment variable to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerComposeStop operator +(DockerComposeStop command, (string name, string value) var) => command.AddVars(var);
    
    /// <summary>
    /// Removes environment variable by its name and value.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be removed.</param>
    /// <param name="var">Environment variable to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerComposeStop operator -(DockerComposeStop command, (string name, string value) var) => command.RemoveVars(var);
    
    /// <summary>
    /// Appends environment variables.
    /// </summary>
    /// <param name="command">The command to which environment variables will be added.</param>
    /// <param name="vars">Environment variables to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerComposeStop operator +(DockerComposeStop command, IEnumerable<(string name, string value)> vars) => command.AddVars(vars);
    
    /// <summary>
    /// Removes environment variables by their name and value.
    /// </summary>
    /// <param name="command">The command to which environment variables will be removed.</param>
    /// <param name="vars">environment variables to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerComposeStop operator -(DockerComposeStop command, IEnumerable<(string name, string value)> vars) => command.RemoveVars(vars);
}

[ExcludeFromCodeCoverage]
public partial record DockerComposeTop: ICommandLine
{
    /// <summary>
    /// Appends an argument.
    /// </summary>
    /// <param name="command">The command to which an argument will be added.</param>
    /// <param name="arg">Argument to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerComposeTop operator +(DockerComposeTop command, string arg) => command.AddArgs(arg);
    
    /// <summary>
    /// Removes an argument by its name.
    /// </summary>
    /// <param name="command">The command to which an argument will be removed.</param>
    /// <param name="arg">Argument to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerComposeTop operator -(DockerComposeTop command, string arg) => command.RemoveArgs(arg);

    /// <summary>
    /// Appends arguments.
    /// </summary>
    /// <param name="command">The command to which arguments will be added.</param>
    /// <param name="args">Arguments to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>    
    public static DockerComposeTop operator +(DockerComposeTop command, IEnumerable<string> args) => command.AddArgs(args);

    /// <summary>
    /// Removes arguments by their name.
    /// </summary>
    /// <param name="command">The command to which arguments will be removed.</param>
    /// <param name="args">Arguments to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerComposeTop operator -(DockerComposeTop command, IEnumerable<string> args) => command.RemoveArgs(args);
    
    /// <summary>
    /// Appends an environment variable.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be added.</param>
    /// <param name="var">Environment variable to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerComposeTop operator +(DockerComposeTop command, (string name, string value) var) => command.AddVars(var);
    
    /// <summary>
    /// Removes environment variable by its name and value.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be removed.</param>
    /// <param name="var">Environment variable to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerComposeTop operator -(DockerComposeTop command, (string name, string value) var) => command.RemoveVars(var);
    
    /// <summary>
    /// Appends environment variables.
    /// </summary>
    /// <param name="command">The command to which environment variables will be added.</param>
    /// <param name="vars">Environment variables to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerComposeTop operator +(DockerComposeTop command, IEnumerable<(string name, string value)> vars) => command.AddVars(vars);
    
    /// <summary>
    /// Removes environment variables by their name and value.
    /// </summary>
    /// <param name="command">The command to which environment variables will be removed.</param>
    /// <param name="vars">environment variables to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerComposeTop operator -(DockerComposeTop command, IEnumerable<(string name, string value)> vars) => command.RemoveVars(vars);
}

[ExcludeFromCodeCoverage]
public partial record DockerComposeUnpause: ICommandLine
{
    /// <summary>
    /// Appends an argument.
    /// </summary>
    /// <param name="command">The command to which an argument will be added.</param>
    /// <param name="arg">Argument to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerComposeUnpause operator +(DockerComposeUnpause command, string arg) => command.AddArgs(arg);
    
    /// <summary>
    /// Removes an argument by its name.
    /// </summary>
    /// <param name="command">The command to which an argument will be removed.</param>
    /// <param name="arg">Argument to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerComposeUnpause operator -(DockerComposeUnpause command, string arg) => command.RemoveArgs(arg);

    /// <summary>
    /// Appends arguments.
    /// </summary>
    /// <param name="command">The command to which arguments will be added.</param>
    /// <param name="args">Arguments to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>    
    public static DockerComposeUnpause operator +(DockerComposeUnpause command, IEnumerable<string> args) => command.AddArgs(args);

    /// <summary>
    /// Removes arguments by their name.
    /// </summary>
    /// <param name="command">The command to which arguments will be removed.</param>
    /// <param name="args">Arguments to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerComposeUnpause operator -(DockerComposeUnpause command, IEnumerable<string> args) => command.RemoveArgs(args);
    
    /// <summary>
    /// Appends an environment variable.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be added.</param>
    /// <param name="var">Environment variable to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerComposeUnpause operator +(DockerComposeUnpause command, (string name, string value) var) => command.AddVars(var);
    
    /// <summary>
    /// Removes environment variable by its name and value.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be removed.</param>
    /// <param name="var">Environment variable to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerComposeUnpause operator -(DockerComposeUnpause command, (string name, string value) var) => command.RemoveVars(var);
    
    /// <summary>
    /// Appends environment variables.
    /// </summary>
    /// <param name="command">The command to which environment variables will be added.</param>
    /// <param name="vars">Environment variables to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerComposeUnpause operator +(DockerComposeUnpause command, IEnumerable<(string name, string value)> vars) => command.AddVars(vars);
    
    /// <summary>
    /// Removes environment variables by their name and value.
    /// </summary>
    /// <param name="command">The command to which environment variables will be removed.</param>
    /// <param name="vars">environment variables to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerComposeUnpause operator -(DockerComposeUnpause command, IEnumerable<(string name, string value)> vars) => command.RemoveVars(vars);
}

[ExcludeFromCodeCoverage]
public partial record DockerComposeUp: ICommandLine
{
    /// <summary>
    /// Appends an argument.
    /// </summary>
    /// <param name="command">The command to which an argument will be added.</param>
    /// <param name="arg">Argument to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerComposeUp operator +(DockerComposeUp command, string arg) => command.AddArgs(arg);
    
    /// <summary>
    /// Removes an argument by its name.
    /// </summary>
    /// <param name="command">The command to which an argument will be removed.</param>
    /// <param name="arg">Argument to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerComposeUp operator -(DockerComposeUp command, string arg) => command.RemoveArgs(arg);

    /// <summary>
    /// Appends arguments.
    /// </summary>
    /// <param name="command">The command to which arguments will be added.</param>
    /// <param name="args">Arguments to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>    
    public static DockerComposeUp operator +(DockerComposeUp command, IEnumerable<string> args) => command.AddArgs(args);

    /// <summary>
    /// Removes arguments by their name.
    /// </summary>
    /// <param name="command">The command to which arguments will be removed.</param>
    /// <param name="args">Arguments to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerComposeUp operator -(DockerComposeUp command, IEnumerable<string> args) => command.RemoveArgs(args);
    
    /// <summary>
    /// Appends an environment variable.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be added.</param>
    /// <param name="var">Environment variable to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerComposeUp operator +(DockerComposeUp command, (string name, string value) var) => command.AddVars(var);
    
    /// <summary>
    /// Removes environment variable by its name and value.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be removed.</param>
    /// <param name="var">Environment variable to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerComposeUp operator -(DockerComposeUp command, (string name, string value) var) => command.RemoveVars(var);
    
    /// <summary>
    /// Appends environment variables.
    /// </summary>
    /// <param name="command">The command to which environment variables will be added.</param>
    /// <param name="vars">Environment variables to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerComposeUp operator +(DockerComposeUp command, IEnumerable<(string name, string value)> vars) => command.AddVars(vars);
    
    /// <summary>
    /// Removes environment variables by their name and value.
    /// </summary>
    /// <param name="command">The command to which environment variables will be removed.</param>
    /// <param name="vars">environment variables to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerComposeUp operator -(DockerComposeUp command, IEnumerable<(string name, string value)> vars) => command.RemoveVars(vars);
}

[ExcludeFromCodeCoverage]
public partial record DockerComposeVersion: ICommandLine
{
    /// <summary>
    /// Appends an argument.
    /// </summary>
    /// <param name="command">The command to which an argument will be added.</param>
    /// <param name="arg">Argument to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerComposeVersion operator +(DockerComposeVersion command, string arg) => command.AddArgs(arg);
    
    /// <summary>
    /// Removes an argument by its name.
    /// </summary>
    /// <param name="command">The command to which an argument will be removed.</param>
    /// <param name="arg">Argument to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerComposeVersion operator -(DockerComposeVersion command, string arg) => command.RemoveArgs(arg);

    /// <summary>
    /// Appends arguments.
    /// </summary>
    /// <param name="command">The command to which arguments will be added.</param>
    /// <param name="args">Arguments to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>    
    public static DockerComposeVersion operator +(DockerComposeVersion command, IEnumerable<string> args) => command.AddArgs(args);

    /// <summary>
    /// Removes arguments by their name.
    /// </summary>
    /// <param name="command">The command to which arguments will be removed.</param>
    /// <param name="args">Arguments to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerComposeVersion operator -(DockerComposeVersion command, IEnumerable<string> args) => command.RemoveArgs(args);
    
    /// <summary>
    /// Appends an environment variable.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be added.</param>
    /// <param name="var">Environment variable to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerComposeVersion operator +(DockerComposeVersion command, (string name, string value) var) => command.AddVars(var);
    
    /// <summary>
    /// Removes environment variable by its name and value.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be removed.</param>
    /// <param name="var">Environment variable to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerComposeVersion operator -(DockerComposeVersion command, (string name, string value) var) => command.RemoveVars(var);
    
    /// <summary>
    /// Appends environment variables.
    /// </summary>
    /// <param name="command">The command to which environment variables will be added.</param>
    /// <param name="vars">Environment variables to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerComposeVersion operator +(DockerComposeVersion command, IEnumerable<(string name, string value)> vars) => command.AddVars(vars);
    
    /// <summary>
    /// Removes environment variables by their name and value.
    /// </summary>
    /// <param name="command">The command to which environment variables will be removed.</param>
    /// <param name="vars">environment variables to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerComposeVersion operator -(DockerComposeVersion command, IEnumerable<(string name, string value)> vars) => command.RemoveVars(vars);
}

[ExcludeFromCodeCoverage]
public partial record DockerComposeVolumes: ICommandLine
{
    /// <summary>
    /// Appends an argument.
    /// </summary>
    /// <param name="command">The command to which an argument will be added.</param>
    /// <param name="arg">Argument to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerComposeVolumes operator +(DockerComposeVolumes command, string arg) => command.AddArgs(arg);
    
    /// <summary>
    /// Removes an argument by its name.
    /// </summary>
    /// <param name="command">The command to which an argument will be removed.</param>
    /// <param name="arg">Argument to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerComposeVolumes operator -(DockerComposeVolumes command, string arg) => command.RemoveArgs(arg);

    /// <summary>
    /// Appends arguments.
    /// </summary>
    /// <param name="command">The command to which arguments will be added.</param>
    /// <param name="args">Arguments to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>    
    public static DockerComposeVolumes operator +(DockerComposeVolumes command, IEnumerable<string> args) => command.AddArgs(args);

    /// <summary>
    /// Removes arguments by their name.
    /// </summary>
    /// <param name="command">The command to which arguments will be removed.</param>
    /// <param name="args">Arguments to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerComposeVolumes operator -(DockerComposeVolumes command, IEnumerable<string> args) => command.RemoveArgs(args);
    
    /// <summary>
    /// Appends an environment variable.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be added.</param>
    /// <param name="var">Environment variable to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerComposeVolumes operator +(DockerComposeVolumes command, (string name, string value) var) => command.AddVars(var);
    
    /// <summary>
    /// Removes environment variable by its name and value.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be removed.</param>
    /// <param name="var">Environment variable to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerComposeVolumes operator -(DockerComposeVolumes command, (string name, string value) var) => command.RemoveVars(var);
    
    /// <summary>
    /// Appends environment variables.
    /// </summary>
    /// <param name="command">The command to which environment variables will be added.</param>
    /// <param name="vars">Environment variables to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerComposeVolumes operator +(DockerComposeVolumes command, IEnumerable<(string name, string value)> vars) => command.AddVars(vars);
    
    /// <summary>
    /// Removes environment variables by their name and value.
    /// </summary>
    /// <param name="command">The command to which environment variables will be removed.</param>
    /// <param name="vars">environment variables to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerComposeVolumes operator -(DockerComposeVolumes command, IEnumerable<(string name, string value)> vars) => command.RemoveVars(vars);
}

[ExcludeFromCodeCoverage]
public partial record DockerComposeWait: ICommandLine
{
    /// <summary>
    /// Appends an argument.
    /// </summary>
    /// <param name="command">The command to which an argument will be added.</param>
    /// <param name="arg">Argument to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerComposeWait operator +(DockerComposeWait command, string arg) => command.AddArgs(arg);
    
    /// <summary>
    /// Removes an argument by its name.
    /// </summary>
    /// <param name="command">The command to which an argument will be removed.</param>
    /// <param name="arg">Argument to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerComposeWait operator -(DockerComposeWait command, string arg) => command.RemoveArgs(arg);

    /// <summary>
    /// Appends arguments.
    /// </summary>
    /// <param name="command">The command to which arguments will be added.</param>
    /// <param name="args">Arguments to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>    
    public static DockerComposeWait operator +(DockerComposeWait command, IEnumerable<string> args) => command.AddArgs(args);

    /// <summary>
    /// Removes arguments by their name.
    /// </summary>
    /// <param name="command">The command to which arguments will be removed.</param>
    /// <param name="args">Arguments to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerComposeWait operator -(DockerComposeWait command, IEnumerable<string> args) => command.RemoveArgs(args);
    
    /// <summary>
    /// Appends an environment variable.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be added.</param>
    /// <param name="var">Environment variable to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerComposeWait operator +(DockerComposeWait command, (string name, string value) var) => command.AddVars(var);
    
    /// <summary>
    /// Removes environment variable by its name and value.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be removed.</param>
    /// <param name="var">Environment variable to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerComposeWait operator -(DockerComposeWait command, (string name, string value) var) => command.RemoveVars(var);
    
    /// <summary>
    /// Appends environment variables.
    /// </summary>
    /// <param name="command">The command to which environment variables will be added.</param>
    /// <param name="vars">Environment variables to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerComposeWait operator +(DockerComposeWait command, IEnumerable<(string name, string value)> vars) => command.AddVars(vars);
    
    /// <summary>
    /// Removes environment variables by their name and value.
    /// </summary>
    /// <param name="command">The command to which environment variables will be removed.</param>
    /// <param name="vars">environment variables to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerComposeWait operator -(DockerComposeWait command, IEnumerable<(string name, string value)> vars) => command.RemoveVars(vars);
}

[ExcludeFromCodeCoverage]
public partial record DockerComposeWatch: ICommandLine
{
    /// <summary>
    /// Appends an argument.
    /// </summary>
    /// <param name="command">The command to which an argument will be added.</param>
    /// <param name="arg">Argument to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerComposeWatch operator +(DockerComposeWatch command, string arg) => command.AddArgs(arg);
    
    /// <summary>
    /// Removes an argument by its name.
    /// </summary>
    /// <param name="command">The command to which an argument will be removed.</param>
    /// <param name="arg">Argument to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerComposeWatch operator -(DockerComposeWatch command, string arg) => command.RemoveArgs(arg);

    /// <summary>
    /// Appends arguments.
    /// </summary>
    /// <param name="command">The command to which arguments will be added.</param>
    /// <param name="args">Arguments to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>    
    public static DockerComposeWatch operator +(DockerComposeWatch command, IEnumerable<string> args) => command.AddArgs(args);

    /// <summary>
    /// Removes arguments by their name.
    /// </summary>
    /// <param name="command">The command to which arguments will be removed.</param>
    /// <param name="args">Arguments to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerComposeWatch operator -(DockerComposeWatch command, IEnumerable<string> args) => command.RemoveArgs(args);
    
    /// <summary>
    /// Appends an environment variable.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be added.</param>
    /// <param name="var">Environment variable to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerComposeWatch operator +(DockerComposeWatch command, (string name, string value) var) => command.AddVars(var);
    
    /// <summary>
    /// Removes environment variable by its name and value.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be removed.</param>
    /// <param name="var">Environment variable to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerComposeWatch operator -(DockerComposeWatch command, (string name, string value) var) => command.RemoveVars(var);
    
    /// <summary>
    /// Appends environment variables.
    /// </summary>
    /// <param name="command">The command to which environment variables will be added.</param>
    /// <param name="vars">Environment variables to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerComposeWatch operator +(DockerComposeWatch command, IEnumerable<(string name, string value)> vars) => command.AddVars(vars);
    
    /// <summary>
    /// Removes environment variables by their name and value.
    /// </summary>
    /// <param name="command">The command to which environment variables will be removed.</param>
    /// <param name="vars">environment variables to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static DockerComposeWatch operator -(DockerComposeWatch command, IEnumerable<(string name, string value)> vars) => command.RemoveVars(vars);
}

[ExcludeFromCodeCoverage]
public partial record GitCustom: ICommandLine
{
    /// <summary>
    /// Appends an argument.
    /// </summary>
    /// <param name="command">The command to which an argument will be added.</param>
    /// <param name="arg">Argument to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitCustom operator +(GitCustom command, string arg) => command.AddArgs(arg);
    
    /// <summary>
    /// Removes an argument by its name.
    /// </summary>
    /// <param name="command">The command to which an argument will be removed.</param>
    /// <param name="arg">Argument to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitCustom operator -(GitCustom command, string arg) => command.RemoveArgs(arg);

    /// <summary>
    /// Appends arguments.
    /// </summary>
    /// <param name="command">The command to which arguments will be added.</param>
    /// <param name="args">Arguments to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>    
    public static GitCustom operator +(GitCustom command, IEnumerable<string> args) => command.AddArgs(args);

    /// <summary>
    /// Removes arguments by their name.
    /// </summary>
    /// <param name="command">The command to which arguments will be removed.</param>
    /// <param name="args">Arguments to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitCustom operator -(GitCustom command, IEnumerable<string> args) => command.RemoveArgs(args);
    
    /// <summary>
    /// Appends an environment variable.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be added.</param>
    /// <param name="var">Environment variable to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitCustom operator +(GitCustom command, (string name, string value) var) => command.AddVars(var);
    
    /// <summary>
    /// Removes environment variable by its name and value.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be removed.</param>
    /// <param name="var">Environment variable to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitCustom operator -(GitCustom command, (string name, string value) var) => command.RemoveVars(var);
    
    /// <summary>
    /// Appends environment variables.
    /// </summary>
    /// <param name="command">The command to which environment variables will be added.</param>
    /// <param name="vars">Environment variables to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitCustom operator +(GitCustom command, IEnumerable<(string name, string value)> vars) => command.AddVars(vars);
    
    /// <summary>
    /// Removes environment variables by their name and value.
    /// </summary>
    /// <param name="command">The command to which environment variables will be removed.</param>
    /// <param name="vars">environment variables to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitCustom operator -(GitCustom command, IEnumerable<(string name, string value)> vars) => command.RemoveVars(vars);
}

[ExcludeFromCodeCoverage]
public partial record GitVersion: ICommandLine
{
    /// <summary>
    /// Appends an argument.
    /// </summary>
    /// <param name="command">The command to which an argument will be added.</param>
    /// <param name="arg">Argument to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitVersion operator +(GitVersion command, string arg) => command.AddArgs(arg);
    
    /// <summary>
    /// Removes an argument by its name.
    /// </summary>
    /// <param name="command">The command to which an argument will be removed.</param>
    /// <param name="arg">Argument to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitVersion operator -(GitVersion command, string arg) => command.RemoveArgs(arg);

    /// <summary>
    /// Appends arguments.
    /// </summary>
    /// <param name="command">The command to which arguments will be added.</param>
    /// <param name="args">Arguments to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>    
    public static GitVersion operator +(GitVersion command, IEnumerable<string> args) => command.AddArgs(args);

    /// <summary>
    /// Removes arguments by their name.
    /// </summary>
    /// <param name="command">The command to which arguments will be removed.</param>
    /// <param name="args">Arguments to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitVersion operator -(GitVersion command, IEnumerable<string> args) => command.RemoveArgs(args);
    
    /// <summary>
    /// Appends an environment variable.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be added.</param>
    /// <param name="var">Environment variable to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitVersion operator +(GitVersion command, (string name, string value) var) => command.AddVars(var);
    
    /// <summary>
    /// Removes environment variable by its name and value.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be removed.</param>
    /// <param name="var">Environment variable to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitVersion operator -(GitVersion command, (string name, string value) var) => command.RemoveVars(var);
    
    /// <summary>
    /// Appends environment variables.
    /// </summary>
    /// <param name="command">The command to which environment variables will be added.</param>
    /// <param name="vars">Environment variables to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitVersion operator +(GitVersion command, IEnumerable<(string name, string value)> vars) => command.AddVars(vars);
    
    /// <summary>
    /// Removes environment variables by their name and value.
    /// </summary>
    /// <param name="command">The command to which environment variables will be removed.</param>
    /// <param name="vars">environment variables to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitVersion operator -(GitVersion command, IEnumerable<(string name, string value)> vars) => command.RemoveVars(vars);
}

[ExcludeFromCodeCoverage]
public partial record GitInit: ICommandLine
{
    /// <summary>
    /// Appends an argument.
    /// </summary>
    /// <param name="command">The command to which an argument will be added.</param>
    /// <param name="arg">Argument to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitInit operator +(GitInit command, string arg) => command.AddArgs(arg);
    
    /// <summary>
    /// Removes an argument by its name.
    /// </summary>
    /// <param name="command">The command to which an argument will be removed.</param>
    /// <param name="arg">Argument to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitInit operator -(GitInit command, string arg) => command.RemoveArgs(arg);

    /// <summary>
    /// Appends arguments.
    /// </summary>
    /// <param name="command">The command to which arguments will be added.</param>
    /// <param name="args">Arguments to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>    
    public static GitInit operator +(GitInit command, IEnumerable<string> args) => command.AddArgs(args);

    /// <summary>
    /// Removes arguments by their name.
    /// </summary>
    /// <param name="command">The command to which arguments will be removed.</param>
    /// <param name="args">Arguments to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitInit operator -(GitInit command, IEnumerable<string> args) => command.RemoveArgs(args);
    
    /// <summary>
    /// Appends an environment variable.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be added.</param>
    /// <param name="var">Environment variable to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitInit operator +(GitInit command, (string name, string value) var) => command.AddVars(var);
    
    /// <summary>
    /// Removes environment variable by its name and value.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be removed.</param>
    /// <param name="var">Environment variable to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitInit operator -(GitInit command, (string name, string value) var) => command.RemoveVars(var);
    
    /// <summary>
    /// Appends environment variables.
    /// </summary>
    /// <param name="command">The command to which environment variables will be added.</param>
    /// <param name="vars">Environment variables to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitInit operator +(GitInit command, IEnumerable<(string name, string value)> vars) => command.AddVars(vars);
    
    /// <summary>
    /// Removes environment variables by their name and value.
    /// </summary>
    /// <param name="command">The command to which environment variables will be removed.</param>
    /// <param name="vars">environment variables to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitInit operator -(GitInit command, IEnumerable<(string name, string value)> vars) => command.RemoveVars(vars);
}

[ExcludeFromCodeCoverage]
public partial record GitClone: ICommandLine
{
    /// <summary>
    /// Appends an argument.
    /// </summary>
    /// <param name="command">The command to which an argument will be added.</param>
    /// <param name="arg">Argument to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitClone operator +(GitClone command, string arg) => command.AddArgs(arg);
    
    /// <summary>
    /// Removes an argument by its name.
    /// </summary>
    /// <param name="command">The command to which an argument will be removed.</param>
    /// <param name="arg">Argument to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitClone operator -(GitClone command, string arg) => command.RemoveArgs(arg);

    /// <summary>
    /// Appends arguments.
    /// </summary>
    /// <param name="command">The command to which arguments will be added.</param>
    /// <param name="args">Arguments to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>    
    public static GitClone operator +(GitClone command, IEnumerable<string> args) => command.AddArgs(args);

    /// <summary>
    /// Removes arguments by their name.
    /// </summary>
    /// <param name="command">The command to which arguments will be removed.</param>
    /// <param name="args">Arguments to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitClone operator -(GitClone command, IEnumerable<string> args) => command.RemoveArgs(args);
    
    /// <summary>
    /// Appends an environment variable.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be added.</param>
    /// <param name="var">Environment variable to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitClone operator +(GitClone command, (string name, string value) var) => command.AddVars(var);
    
    /// <summary>
    /// Removes environment variable by its name and value.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be removed.</param>
    /// <param name="var">Environment variable to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitClone operator -(GitClone command, (string name, string value) var) => command.RemoveVars(var);
    
    /// <summary>
    /// Appends environment variables.
    /// </summary>
    /// <param name="command">The command to which environment variables will be added.</param>
    /// <param name="vars">Environment variables to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitClone operator +(GitClone command, IEnumerable<(string name, string value)> vars) => command.AddVars(vars);
    
    /// <summary>
    /// Removes environment variables by their name and value.
    /// </summary>
    /// <param name="command">The command to which environment variables will be removed.</param>
    /// <param name="vars">environment variables to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitClone operator -(GitClone command, IEnumerable<(string name, string value)> vars) => command.RemoveVars(vars);
}

[ExcludeFromCodeCoverage]
public partial record GitAdd: ICommandLine
{
    /// <summary>
    /// Appends an argument.
    /// </summary>
    /// <param name="command">The command to which an argument will be added.</param>
    /// <param name="arg">Argument to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitAdd operator +(GitAdd command, string arg) => command.AddArgs(arg);
    
    /// <summary>
    /// Removes an argument by its name.
    /// </summary>
    /// <param name="command">The command to which an argument will be removed.</param>
    /// <param name="arg">Argument to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitAdd operator -(GitAdd command, string arg) => command.RemoveArgs(arg);

    /// <summary>
    /// Appends arguments.
    /// </summary>
    /// <param name="command">The command to which arguments will be added.</param>
    /// <param name="args">Arguments to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>    
    public static GitAdd operator +(GitAdd command, IEnumerable<string> args) => command.AddArgs(args);

    /// <summary>
    /// Removes arguments by their name.
    /// </summary>
    /// <param name="command">The command to which arguments will be removed.</param>
    /// <param name="args">Arguments to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitAdd operator -(GitAdd command, IEnumerable<string> args) => command.RemoveArgs(args);
    
    /// <summary>
    /// Appends an environment variable.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be added.</param>
    /// <param name="var">Environment variable to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitAdd operator +(GitAdd command, (string name, string value) var) => command.AddVars(var);
    
    /// <summary>
    /// Removes environment variable by its name and value.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be removed.</param>
    /// <param name="var">Environment variable to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitAdd operator -(GitAdd command, (string name, string value) var) => command.RemoveVars(var);
    
    /// <summary>
    /// Appends environment variables.
    /// </summary>
    /// <param name="command">The command to which environment variables will be added.</param>
    /// <param name="vars">Environment variables to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitAdd operator +(GitAdd command, IEnumerable<(string name, string value)> vars) => command.AddVars(vars);
    
    /// <summary>
    /// Removes environment variables by their name and value.
    /// </summary>
    /// <param name="command">The command to which environment variables will be removed.</param>
    /// <param name="vars">environment variables to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitAdd operator -(GitAdd command, IEnumerable<(string name, string value)> vars) => command.RemoveVars(vars);
}

[ExcludeFromCodeCoverage]
public partial record GitRm: ICommandLine
{
    /// <summary>
    /// Appends an argument.
    /// </summary>
    /// <param name="command">The command to which an argument will be added.</param>
    /// <param name="arg">Argument to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitRm operator +(GitRm command, string arg) => command.AddArgs(arg);
    
    /// <summary>
    /// Removes an argument by its name.
    /// </summary>
    /// <param name="command">The command to which an argument will be removed.</param>
    /// <param name="arg">Argument to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitRm operator -(GitRm command, string arg) => command.RemoveArgs(arg);

    /// <summary>
    /// Appends arguments.
    /// </summary>
    /// <param name="command">The command to which arguments will be added.</param>
    /// <param name="args">Arguments to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>    
    public static GitRm operator +(GitRm command, IEnumerable<string> args) => command.AddArgs(args);

    /// <summary>
    /// Removes arguments by their name.
    /// </summary>
    /// <param name="command">The command to which arguments will be removed.</param>
    /// <param name="args">Arguments to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitRm operator -(GitRm command, IEnumerable<string> args) => command.RemoveArgs(args);
    
    /// <summary>
    /// Appends an environment variable.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be added.</param>
    /// <param name="var">Environment variable to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitRm operator +(GitRm command, (string name, string value) var) => command.AddVars(var);
    
    /// <summary>
    /// Removes environment variable by its name and value.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be removed.</param>
    /// <param name="var">Environment variable to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitRm operator -(GitRm command, (string name, string value) var) => command.RemoveVars(var);
    
    /// <summary>
    /// Appends environment variables.
    /// </summary>
    /// <param name="command">The command to which environment variables will be added.</param>
    /// <param name="vars">Environment variables to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitRm operator +(GitRm command, IEnumerable<(string name, string value)> vars) => command.AddVars(vars);
    
    /// <summary>
    /// Removes environment variables by their name and value.
    /// </summary>
    /// <param name="command">The command to which environment variables will be removed.</param>
    /// <param name="vars">environment variables to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitRm operator -(GitRm command, IEnumerable<(string name, string value)> vars) => command.RemoveVars(vars);
}

[ExcludeFromCodeCoverage]
public partial record GitMv: ICommandLine
{
    /// <summary>
    /// Appends an argument.
    /// </summary>
    /// <param name="command">The command to which an argument will be added.</param>
    /// <param name="arg">Argument to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitMv operator +(GitMv command, string arg) => command.AddArgs(arg);
    
    /// <summary>
    /// Removes an argument by its name.
    /// </summary>
    /// <param name="command">The command to which an argument will be removed.</param>
    /// <param name="arg">Argument to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitMv operator -(GitMv command, string arg) => command.RemoveArgs(arg);

    /// <summary>
    /// Appends arguments.
    /// </summary>
    /// <param name="command">The command to which arguments will be added.</param>
    /// <param name="args">Arguments to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>    
    public static GitMv operator +(GitMv command, IEnumerable<string> args) => command.AddArgs(args);

    /// <summary>
    /// Removes arguments by their name.
    /// </summary>
    /// <param name="command">The command to which arguments will be removed.</param>
    /// <param name="args">Arguments to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitMv operator -(GitMv command, IEnumerable<string> args) => command.RemoveArgs(args);
    
    /// <summary>
    /// Appends an environment variable.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be added.</param>
    /// <param name="var">Environment variable to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitMv operator +(GitMv command, (string name, string value) var) => command.AddVars(var);
    
    /// <summary>
    /// Removes environment variable by its name and value.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be removed.</param>
    /// <param name="var">Environment variable to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitMv operator -(GitMv command, (string name, string value) var) => command.RemoveVars(var);
    
    /// <summary>
    /// Appends environment variables.
    /// </summary>
    /// <param name="command">The command to which environment variables will be added.</param>
    /// <param name="vars">Environment variables to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitMv operator +(GitMv command, IEnumerable<(string name, string value)> vars) => command.AddVars(vars);
    
    /// <summary>
    /// Removes environment variables by their name and value.
    /// </summary>
    /// <param name="command">The command to which environment variables will be removed.</param>
    /// <param name="vars">environment variables to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitMv operator -(GitMv command, IEnumerable<(string name, string value)> vars) => command.RemoveVars(vars);
}

[ExcludeFromCodeCoverage]
public partial record GitCommit: ICommandLine
{
    /// <summary>
    /// Appends an argument.
    /// </summary>
    /// <param name="command">The command to which an argument will be added.</param>
    /// <param name="arg">Argument to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitCommit operator +(GitCommit command, string arg) => command.AddArgs(arg);
    
    /// <summary>
    /// Removes an argument by its name.
    /// </summary>
    /// <param name="command">The command to which an argument will be removed.</param>
    /// <param name="arg">Argument to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitCommit operator -(GitCommit command, string arg) => command.RemoveArgs(arg);

    /// <summary>
    /// Appends arguments.
    /// </summary>
    /// <param name="command">The command to which arguments will be added.</param>
    /// <param name="args">Arguments to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>    
    public static GitCommit operator +(GitCommit command, IEnumerable<string> args) => command.AddArgs(args);

    /// <summary>
    /// Removes arguments by their name.
    /// </summary>
    /// <param name="command">The command to which arguments will be removed.</param>
    /// <param name="args">Arguments to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitCommit operator -(GitCommit command, IEnumerable<string> args) => command.RemoveArgs(args);
    
    /// <summary>
    /// Appends an environment variable.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be added.</param>
    /// <param name="var">Environment variable to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitCommit operator +(GitCommit command, (string name, string value) var) => command.AddVars(var);
    
    /// <summary>
    /// Removes environment variable by its name and value.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be removed.</param>
    /// <param name="var">Environment variable to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitCommit operator -(GitCommit command, (string name, string value) var) => command.RemoveVars(var);
    
    /// <summary>
    /// Appends environment variables.
    /// </summary>
    /// <param name="command">The command to which environment variables will be added.</param>
    /// <param name="vars">Environment variables to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitCommit operator +(GitCommit command, IEnumerable<(string name, string value)> vars) => command.AddVars(vars);
    
    /// <summary>
    /// Removes environment variables by their name and value.
    /// </summary>
    /// <param name="command">The command to which environment variables will be removed.</param>
    /// <param name="vars">environment variables to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitCommit operator -(GitCommit command, IEnumerable<(string name, string value)> vars) => command.RemoveVars(vars);
}

[ExcludeFromCodeCoverage]
public partial record GitStatus: ICommandLine
{
    /// <summary>
    /// Appends an argument.
    /// </summary>
    /// <param name="command">The command to which an argument will be added.</param>
    /// <param name="arg">Argument to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitStatus operator +(GitStatus command, string arg) => command.AddArgs(arg);
    
    /// <summary>
    /// Removes an argument by its name.
    /// </summary>
    /// <param name="command">The command to which an argument will be removed.</param>
    /// <param name="arg">Argument to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitStatus operator -(GitStatus command, string arg) => command.RemoveArgs(arg);

    /// <summary>
    /// Appends arguments.
    /// </summary>
    /// <param name="command">The command to which arguments will be added.</param>
    /// <param name="args">Arguments to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>    
    public static GitStatus operator +(GitStatus command, IEnumerable<string> args) => command.AddArgs(args);

    /// <summary>
    /// Removes arguments by their name.
    /// </summary>
    /// <param name="command">The command to which arguments will be removed.</param>
    /// <param name="args">Arguments to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitStatus operator -(GitStatus command, IEnumerable<string> args) => command.RemoveArgs(args);
    
    /// <summary>
    /// Appends an environment variable.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be added.</param>
    /// <param name="var">Environment variable to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitStatus operator +(GitStatus command, (string name, string value) var) => command.AddVars(var);
    
    /// <summary>
    /// Removes environment variable by its name and value.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be removed.</param>
    /// <param name="var">Environment variable to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitStatus operator -(GitStatus command, (string name, string value) var) => command.RemoveVars(var);
    
    /// <summary>
    /// Appends environment variables.
    /// </summary>
    /// <param name="command">The command to which environment variables will be added.</param>
    /// <param name="vars">Environment variables to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitStatus operator +(GitStatus command, IEnumerable<(string name, string value)> vars) => command.AddVars(vars);
    
    /// <summary>
    /// Removes environment variables by their name and value.
    /// </summary>
    /// <param name="command">The command to which environment variables will be removed.</param>
    /// <param name="vars">environment variables to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitStatus operator -(GitStatus command, IEnumerable<(string name, string value)> vars) => command.RemoveVars(vars);
}

[ExcludeFromCodeCoverage]
public partial record GitDiff: ICommandLine
{
    /// <summary>
    /// Appends an argument.
    /// </summary>
    /// <param name="command">The command to which an argument will be added.</param>
    /// <param name="arg">Argument to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitDiff operator +(GitDiff command, string arg) => command.AddArgs(arg);
    
    /// <summary>
    /// Removes an argument by its name.
    /// </summary>
    /// <param name="command">The command to which an argument will be removed.</param>
    /// <param name="arg">Argument to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitDiff operator -(GitDiff command, string arg) => command.RemoveArgs(arg);

    /// <summary>
    /// Appends arguments.
    /// </summary>
    /// <param name="command">The command to which arguments will be added.</param>
    /// <param name="args">Arguments to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>    
    public static GitDiff operator +(GitDiff command, IEnumerable<string> args) => command.AddArgs(args);

    /// <summary>
    /// Removes arguments by their name.
    /// </summary>
    /// <param name="command">The command to which arguments will be removed.</param>
    /// <param name="args">Arguments to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitDiff operator -(GitDiff command, IEnumerable<string> args) => command.RemoveArgs(args);
    
    /// <summary>
    /// Appends an environment variable.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be added.</param>
    /// <param name="var">Environment variable to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitDiff operator +(GitDiff command, (string name, string value) var) => command.AddVars(var);
    
    /// <summary>
    /// Removes environment variable by its name and value.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be removed.</param>
    /// <param name="var">Environment variable to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitDiff operator -(GitDiff command, (string name, string value) var) => command.RemoveVars(var);
    
    /// <summary>
    /// Appends environment variables.
    /// </summary>
    /// <param name="command">The command to which environment variables will be added.</param>
    /// <param name="vars">Environment variables to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitDiff operator +(GitDiff command, IEnumerable<(string name, string value)> vars) => command.AddVars(vars);
    
    /// <summary>
    /// Removes environment variables by their name and value.
    /// </summary>
    /// <param name="command">The command to which environment variables will be removed.</param>
    /// <param name="vars">environment variables to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitDiff operator -(GitDiff command, IEnumerable<(string name, string value)> vars) => command.RemoveVars(vars);
}

[ExcludeFromCodeCoverage]
public partial record GitLog: ICommandLine
{
    /// <summary>
    /// Appends an argument.
    /// </summary>
    /// <param name="command">The command to which an argument will be added.</param>
    /// <param name="arg">Argument to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitLog operator +(GitLog command, string arg) => command.AddArgs(arg);
    
    /// <summary>
    /// Removes an argument by its name.
    /// </summary>
    /// <param name="command">The command to which an argument will be removed.</param>
    /// <param name="arg">Argument to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitLog operator -(GitLog command, string arg) => command.RemoveArgs(arg);

    /// <summary>
    /// Appends arguments.
    /// </summary>
    /// <param name="command">The command to which arguments will be added.</param>
    /// <param name="args">Arguments to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>    
    public static GitLog operator +(GitLog command, IEnumerable<string> args) => command.AddArgs(args);

    /// <summary>
    /// Removes arguments by their name.
    /// </summary>
    /// <param name="command">The command to which arguments will be removed.</param>
    /// <param name="args">Arguments to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitLog operator -(GitLog command, IEnumerable<string> args) => command.RemoveArgs(args);
    
    /// <summary>
    /// Appends an environment variable.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be added.</param>
    /// <param name="var">Environment variable to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitLog operator +(GitLog command, (string name, string value) var) => command.AddVars(var);
    
    /// <summary>
    /// Removes environment variable by its name and value.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be removed.</param>
    /// <param name="var">Environment variable to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitLog operator -(GitLog command, (string name, string value) var) => command.RemoveVars(var);
    
    /// <summary>
    /// Appends environment variables.
    /// </summary>
    /// <param name="command">The command to which environment variables will be added.</param>
    /// <param name="vars">Environment variables to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitLog operator +(GitLog command, IEnumerable<(string name, string value)> vars) => command.AddVars(vars);
    
    /// <summary>
    /// Removes environment variables by their name and value.
    /// </summary>
    /// <param name="command">The command to which environment variables will be removed.</param>
    /// <param name="vars">environment variables to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitLog operator -(GitLog command, IEnumerable<(string name, string value)> vars) => command.RemoveVars(vars);
}

[ExcludeFromCodeCoverage]
public partial record GitShow: ICommandLine
{
    /// <summary>
    /// Appends an argument.
    /// </summary>
    /// <param name="command">The command to which an argument will be added.</param>
    /// <param name="arg">Argument to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitShow operator +(GitShow command, string arg) => command.AddArgs(arg);
    
    /// <summary>
    /// Removes an argument by its name.
    /// </summary>
    /// <param name="command">The command to which an argument will be removed.</param>
    /// <param name="arg">Argument to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitShow operator -(GitShow command, string arg) => command.RemoveArgs(arg);

    /// <summary>
    /// Appends arguments.
    /// </summary>
    /// <param name="command">The command to which arguments will be added.</param>
    /// <param name="args">Arguments to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>    
    public static GitShow operator +(GitShow command, IEnumerable<string> args) => command.AddArgs(args);

    /// <summary>
    /// Removes arguments by their name.
    /// </summary>
    /// <param name="command">The command to which arguments will be removed.</param>
    /// <param name="args">Arguments to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitShow operator -(GitShow command, IEnumerable<string> args) => command.RemoveArgs(args);
    
    /// <summary>
    /// Appends an environment variable.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be added.</param>
    /// <param name="var">Environment variable to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitShow operator +(GitShow command, (string name, string value) var) => command.AddVars(var);
    
    /// <summary>
    /// Removes environment variable by its name and value.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be removed.</param>
    /// <param name="var">Environment variable to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitShow operator -(GitShow command, (string name, string value) var) => command.RemoveVars(var);
    
    /// <summary>
    /// Appends environment variables.
    /// </summary>
    /// <param name="command">The command to which environment variables will be added.</param>
    /// <param name="vars">Environment variables to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitShow operator +(GitShow command, IEnumerable<(string name, string value)> vars) => command.AddVars(vars);
    
    /// <summary>
    /// Removes environment variables by their name and value.
    /// </summary>
    /// <param name="command">The command to which environment variables will be removed.</param>
    /// <param name="vars">environment variables to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitShow operator -(GitShow command, IEnumerable<(string name, string value)> vars) => command.RemoveVars(vars);
}

[ExcludeFromCodeCoverage]
public partial record GitRevParse: ICommandLine
{
    /// <summary>
    /// Appends an argument.
    /// </summary>
    /// <param name="command">The command to which an argument will be added.</param>
    /// <param name="arg">Argument to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitRevParse operator +(GitRevParse command, string arg) => command.AddArgs(arg);
    
    /// <summary>
    /// Removes an argument by its name.
    /// </summary>
    /// <param name="command">The command to which an argument will be removed.</param>
    /// <param name="arg">Argument to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitRevParse operator -(GitRevParse command, string arg) => command.RemoveArgs(arg);

    /// <summary>
    /// Appends arguments.
    /// </summary>
    /// <param name="command">The command to which arguments will be added.</param>
    /// <param name="args">Arguments to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>    
    public static GitRevParse operator +(GitRevParse command, IEnumerable<string> args) => command.AddArgs(args);

    /// <summary>
    /// Removes arguments by their name.
    /// </summary>
    /// <param name="command">The command to which arguments will be removed.</param>
    /// <param name="args">Arguments to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitRevParse operator -(GitRevParse command, IEnumerable<string> args) => command.RemoveArgs(args);
    
    /// <summary>
    /// Appends an environment variable.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be added.</param>
    /// <param name="var">Environment variable to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitRevParse operator +(GitRevParse command, (string name, string value) var) => command.AddVars(var);
    
    /// <summary>
    /// Removes environment variable by its name and value.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be removed.</param>
    /// <param name="var">Environment variable to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitRevParse operator -(GitRevParse command, (string name, string value) var) => command.RemoveVars(var);
    
    /// <summary>
    /// Appends environment variables.
    /// </summary>
    /// <param name="command">The command to which environment variables will be added.</param>
    /// <param name="vars">Environment variables to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitRevParse operator +(GitRevParse command, IEnumerable<(string name, string value)> vars) => command.AddVars(vars);
    
    /// <summary>
    /// Removes environment variables by their name and value.
    /// </summary>
    /// <param name="command">The command to which environment variables will be removed.</param>
    /// <param name="vars">environment variables to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitRevParse operator -(GitRevParse command, IEnumerable<(string name, string value)> vars) => command.RemoveVars(vars);
}

[ExcludeFromCodeCoverage]
public partial record GitRevList: ICommandLine
{
    /// <summary>
    /// Appends an argument.
    /// </summary>
    /// <param name="command">The command to which an argument will be added.</param>
    /// <param name="arg">Argument to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitRevList operator +(GitRevList command, string arg) => command.AddArgs(arg);
    
    /// <summary>
    /// Removes an argument by its name.
    /// </summary>
    /// <param name="command">The command to which an argument will be removed.</param>
    /// <param name="arg">Argument to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitRevList operator -(GitRevList command, string arg) => command.RemoveArgs(arg);

    /// <summary>
    /// Appends arguments.
    /// </summary>
    /// <param name="command">The command to which arguments will be added.</param>
    /// <param name="args">Arguments to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>    
    public static GitRevList operator +(GitRevList command, IEnumerable<string> args) => command.AddArgs(args);

    /// <summary>
    /// Removes arguments by their name.
    /// </summary>
    /// <param name="command">The command to which arguments will be removed.</param>
    /// <param name="args">Arguments to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitRevList operator -(GitRevList command, IEnumerable<string> args) => command.RemoveArgs(args);
    
    /// <summary>
    /// Appends an environment variable.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be added.</param>
    /// <param name="var">Environment variable to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitRevList operator +(GitRevList command, (string name, string value) var) => command.AddVars(var);
    
    /// <summary>
    /// Removes environment variable by its name and value.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be removed.</param>
    /// <param name="var">Environment variable to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitRevList operator -(GitRevList command, (string name, string value) var) => command.RemoveVars(var);
    
    /// <summary>
    /// Appends environment variables.
    /// </summary>
    /// <param name="command">The command to which environment variables will be added.</param>
    /// <param name="vars">Environment variables to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitRevList operator +(GitRevList command, IEnumerable<(string name, string value)> vars) => command.AddVars(vars);
    
    /// <summary>
    /// Removes environment variables by their name and value.
    /// </summary>
    /// <param name="command">The command to which environment variables will be removed.</param>
    /// <param name="vars">environment variables to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitRevList operator -(GitRevList command, IEnumerable<(string name, string value)> vars) => command.RemoveVars(vars);
}

[ExcludeFromCodeCoverage]
public partial record GitDescribe: ICommandLine
{
    /// <summary>
    /// Appends an argument.
    /// </summary>
    /// <param name="command">The command to which an argument will be added.</param>
    /// <param name="arg">Argument to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitDescribe operator +(GitDescribe command, string arg) => command.AddArgs(arg);
    
    /// <summary>
    /// Removes an argument by its name.
    /// </summary>
    /// <param name="command">The command to which an argument will be removed.</param>
    /// <param name="arg">Argument to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitDescribe operator -(GitDescribe command, string arg) => command.RemoveArgs(arg);

    /// <summary>
    /// Appends arguments.
    /// </summary>
    /// <param name="command">The command to which arguments will be added.</param>
    /// <param name="args">Arguments to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>    
    public static GitDescribe operator +(GitDescribe command, IEnumerable<string> args) => command.AddArgs(args);

    /// <summary>
    /// Removes arguments by their name.
    /// </summary>
    /// <param name="command">The command to which arguments will be removed.</param>
    /// <param name="args">Arguments to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitDescribe operator -(GitDescribe command, IEnumerable<string> args) => command.RemoveArgs(args);
    
    /// <summary>
    /// Appends an environment variable.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be added.</param>
    /// <param name="var">Environment variable to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitDescribe operator +(GitDescribe command, (string name, string value) var) => command.AddVars(var);
    
    /// <summary>
    /// Removes environment variable by its name and value.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be removed.</param>
    /// <param name="var">Environment variable to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitDescribe operator -(GitDescribe command, (string name, string value) var) => command.RemoveVars(var);
    
    /// <summary>
    /// Appends environment variables.
    /// </summary>
    /// <param name="command">The command to which environment variables will be added.</param>
    /// <param name="vars">Environment variables to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitDescribe operator +(GitDescribe command, IEnumerable<(string name, string value)> vars) => command.AddVars(vars);
    
    /// <summary>
    /// Removes environment variables by their name and value.
    /// </summary>
    /// <param name="command">The command to which environment variables will be removed.</param>
    /// <param name="vars">environment variables to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitDescribe operator -(GitDescribe command, IEnumerable<(string name, string value)> vars) => command.RemoveVars(vars);
}

[ExcludeFromCodeCoverage]
public partial record GitLsFiles: ICommandLine
{
    /// <summary>
    /// Appends an argument.
    /// </summary>
    /// <param name="command">The command to which an argument will be added.</param>
    /// <param name="arg">Argument to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitLsFiles operator +(GitLsFiles command, string arg) => command.AddArgs(arg);
    
    /// <summary>
    /// Removes an argument by its name.
    /// </summary>
    /// <param name="command">The command to which an argument will be removed.</param>
    /// <param name="arg">Argument to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitLsFiles operator -(GitLsFiles command, string arg) => command.RemoveArgs(arg);

    /// <summary>
    /// Appends arguments.
    /// </summary>
    /// <param name="command">The command to which arguments will be added.</param>
    /// <param name="args">Arguments to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>    
    public static GitLsFiles operator +(GitLsFiles command, IEnumerable<string> args) => command.AddArgs(args);

    /// <summary>
    /// Removes arguments by their name.
    /// </summary>
    /// <param name="command">The command to which arguments will be removed.</param>
    /// <param name="args">Arguments to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitLsFiles operator -(GitLsFiles command, IEnumerable<string> args) => command.RemoveArgs(args);
    
    /// <summary>
    /// Appends an environment variable.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be added.</param>
    /// <param name="var">Environment variable to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitLsFiles operator +(GitLsFiles command, (string name, string value) var) => command.AddVars(var);
    
    /// <summary>
    /// Removes environment variable by its name and value.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be removed.</param>
    /// <param name="var">Environment variable to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitLsFiles operator -(GitLsFiles command, (string name, string value) var) => command.RemoveVars(var);
    
    /// <summary>
    /// Appends environment variables.
    /// </summary>
    /// <param name="command">The command to which environment variables will be added.</param>
    /// <param name="vars">Environment variables to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitLsFiles operator +(GitLsFiles command, IEnumerable<(string name, string value)> vars) => command.AddVars(vars);
    
    /// <summary>
    /// Removes environment variables by their name and value.
    /// </summary>
    /// <param name="command">The command to which environment variables will be removed.</param>
    /// <param name="vars">environment variables to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitLsFiles operator -(GitLsFiles command, IEnumerable<(string name, string value)> vars) => command.RemoveVars(vars);
}

[ExcludeFromCodeCoverage]
public partial record GitGrep: ICommandLine
{
    /// <summary>
    /// Appends an argument.
    /// </summary>
    /// <param name="command">The command to which an argument will be added.</param>
    /// <param name="arg">Argument to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitGrep operator +(GitGrep command, string arg) => command.AddArgs(arg);
    
    /// <summary>
    /// Removes an argument by its name.
    /// </summary>
    /// <param name="command">The command to which an argument will be removed.</param>
    /// <param name="arg">Argument to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitGrep operator -(GitGrep command, string arg) => command.RemoveArgs(arg);

    /// <summary>
    /// Appends arguments.
    /// </summary>
    /// <param name="command">The command to which arguments will be added.</param>
    /// <param name="args">Arguments to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>    
    public static GitGrep operator +(GitGrep command, IEnumerable<string> args) => command.AddArgs(args);

    /// <summary>
    /// Removes arguments by their name.
    /// </summary>
    /// <param name="command">The command to which arguments will be removed.</param>
    /// <param name="args">Arguments to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitGrep operator -(GitGrep command, IEnumerable<string> args) => command.RemoveArgs(args);
    
    /// <summary>
    /// Appends an environment variable.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be added.</param>
    /// <param name="var">Environment variable to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitGrep operator +(GitGrep command, (string name, string value) var) => command.AddVars(var);
    
    /// <summary>
    /// Removes environment variable by its name and value.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be removed.</param>
    /// <param name="var">Environment variable to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitGrep operator -(GitGrep command, (string name, string value) var) => command.RemoveVars(var);
    
    /// <summary>
    /// Appends environment variables.
    /// </summary>
    /// <param name="command">The command to which environment variables will be added.</param>
    /// <param name="vars">Environment variables to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitGrep operator +(GitGrep command, IEnumerable<(string name, string value)> vars) => command.AddVars(vars);
    
    /// <summary>
    /// Removes environment variables by their name and value.
    /// </summary>
    /// <param name="command">The command to which environment variables will be removed.</param>
    /// <param name="vars">environment variables to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitGrep operator -(GitGrep command, IEnumerable<(string name, string value)> vars) => command.RemoveVars(vars);
}

[ExcludeFromCodeCoverage]
public partial record GitBlame: ICommandLine
{
    /// <summary>
    /// Appends an argument.
    /// </summary>
    /// <param name="command">The command to which an argument will be added.</param>
    /// <param name="arg">Argument to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitBlame operator +(GitBlame command, string arg) => command.AddArgs(arg);
    
    /// <summary>
    /// Removes an argument by its name.
    /// </summary>
    /// <param name="command">The command to which an argument will be removed.</param>
    /// <param name="arg">Argument to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitBlame operator -(GitBlame command, string arg) => command.RemoveArgs(arg);

    /// <summary>
    /// Appends arguments.
    /// </summary>
    /// <param name="command">The command to which arguments will be added.</param>
    /// <param name="args">Arguments to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>    
    public static GitBlame operator +(GitBlame command, IEnumerable<string> args) => command.AddArgs(args);

    /// <summary>
    /// Removes arguments by their name.
    /// </summary>
    /// <param name="command">The command to which arguments will be removed.</param>
    /// <param name="args">Arguments to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitBlame operator -(GitBlame command, IEnumerable<string> args) => command.RemoveArgs(args);
    
    /// <summary>
    /// Appends an environment variable.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be added.</param>
    /// <param name="var">Environment variable to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitBlame operator +(GitBlame command, (string name, string value) var) => command.AddVars(var);
    
    /// <summary>
    /// Removes environment variable by its name and value.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be removed.</param>
    /// <param name="var">Environment variable to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitBlame operator -(GitBlame command, (string name, string value) var) => command.RemoveVars(var);
    
    /// <summary>
    /// Appends environment variables.
    /// </summary>
    /// <param name="command">The command to which environment variables will be added.</param>
    /// <param name="vars">Environment variables to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitBlame operator +(GitBlame command, IEnumerable<(string name, string value)> vars) => command.AddVars(vars);
    
    /// <summary>
    /// Removes environment variables by their name and value.
    /// </summary>
    /// <param name="command">The command to which environment variables will be removed.</param>
    /// <param name="vars">environment variables to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitBlame operator -(GitBlame command, IEnumerable<(string name, string value)> vars) => command.RemoveVars(vars);
}

[ExcludeFromCodeCoverage]
public partial record GitShortlog: ICommandLine
{
    /// <summary>
    /// Appends an argument.
    /// </summary>
    /// <param name="command">The command to which an argument will be added.</param>
    /// <param name="arg">Argument to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitShortlog operator +(GitShortlog command, string arg) => command.AddArgs(arg);
    
    /// <summary>
    /// Removes an argument by its name.
    /// </summary>
    /// <param name="command">The command to which an argument will be removed.</param>
    /// <param name="arg">Argument to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitShortlog operator -(GitShortlog command, string arg) => command.RemoveArgs(arg);

    /// <summary>
    /// Appends arguments.
    /// </summary>
    /// <param name="command">The command to which arguments will be added.</param>
    /// <param name="args">Arguments to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>    
    public static GitShortlog operator +(GitShortlog command, IEnumerable<string> args) => command.AddArgs(args);

    /// <summary>
    /// Removes arguments by their name.
    /// </summary>
    /// <param name="command">The command to which arguments will be removed.</param>
    /// <param name="args">Arguments to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitShortlog operator -(GitShortlog command, IEnumerable<string> args) => command.RemoveArgs(args);
    
    /// <summary>
    /// Appends an environment variable.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be added.</param>
    /// <param name="var">Environment variable to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitShortlog operator +(GitShortlog command, (string name, string value) var) => command.AddVars(var);
    
    /// <summary>
    /// Removes environment variable by its name and value.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be removed.</param>
    /// <param name="var">Environment variable to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitShortlog operator -(GitShortlog command, (string name, string value) var) => command.RemoveVars(var);
    
    /// <summary>
    /// Appends environment variables.
    /// </summary>
    /// <param name="command">The command to which environment variables will be added.</param>
    /// <param name="vars">Environment variables to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitShortlog operator +(GitShortlog command, IEnumerable<(string name, string value)> vars) => command.AddVars(vars);
    
    /// <summary>
    /// Removes environment variables by their name and value.
    /// </summary>
    /// <param name="command">The command to which environment variables will be removed.</param>
    /// <param name="vars">environment variables to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitShortlog operator -(GitShortlog command, IEnumerable<(string name, string value)> vars) => command.RemoveVars(vars);
}

[ExcludeFromCodeCoverage]
public partial record GitTag: ICommandLine
{
    /// <summary>
    /// Appends an argument.
    /// </summary>
    /// <param name="command">The command to which an argument will be added.</param>
    /// <param name="arg">Argument to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitTag operator +(GitTag command, string arg) => command.AddArgs(arg);
    
    /// <summary>
    /// Removes an argument by its name.
    /// </summary>
    /// <param name="command">The command to which an argument will be removed.</param>
    /// <param name="arg">Argument to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitTag operator -(GitTag command, string arg) => command.RemoveArgs(arg);

    /// <summary>
    /// Appends arguments.
    /// </summary>
    /// <param name="command">The command to which arguments will be added.</param>
    /// <param name="args">Arguments to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>    
    public static GitTag operator +(GitTag command, IEnumerable<string> args) => command.AddArgs(args);

    /// <summary>
    /// Removes arguments by their name.
    /// </summary>
    /// <param name="command">The command to which arguments will be removed.</param>
    /// <param name="args">Arguments to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitTag operator -(GitTag command, IEnumerable<string> args) => command.RemoveArgs(args);
    
    /// <summary>
    /// Appends an environment variable.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be added.</param>
    /// <param name="var">Environment variable to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitTag operator +(GitTag command, (string name, string value) var) => command.AddVars(var);
    
    /// <summary>
    /// Removes environment variable by its name and value.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be removed.</param>
    /// <param name="var">Environment variable to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitTag operator -(GitTag command, (string name, string value) var) => command.RemoveVars(var);
    
    /// <summary>
    /// Appends environment variables.
    /// </summary>
    /// <param name="command">The command to which environment variables will be added.</param>
    /// <param name="vars">Environment variables to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitTag operator +(GitTag command, IEnumerable<(string name, string value)> vars) => command.AddVars(vars);
    
    /// <summary>
    /// Removes environment variables by their name and value.
    /// </summary>
    /// <param name="command">The command to which environment variables will be removed.</param>
    /// <param name="vars">environment variables to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitTag operator -(GitTag command, IEnumerable<(string name, string value)> vars) => command.RemoveVars(vars);
}

[ExcludeFromCodeCoverage]
public partial record GitBranch: ICommandLine
{
    /// <summary>
    /// Appends an argument.
    /// </summary>
    /// <param name="command">The command to which an argument will be added.</param>
    /// <param name="arg">Argument to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitBranch operator +(GitBranch command, string arg) => command.AddArgs(arg);
    
    /// <summary>
    /// Removes an argument by its name.
    /// </summary>
    /// <param name="command">The command to which an argument will be removed.</param>
    /// <param name="arg">Argument to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitBranch operator -(GitBranch command, string arg) => command.RemoveArgs(arg);

    /// <summary>
    /// Appends arguments.
    /// </summary>
    /// <param name="command">The command to which arguments will be added.</param>
    /// <param name="args">Arguments to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>    
    public static GitBranch operator +(GitBranch command, IEnumerable<string> args) => command.AddArgs(args);

    /// <summary>
    /// Removes arguments by their name.
    /// </summary>
    /// <param name="command">The command to which arguments will be removed.</param>
    /// <param name="args">Arguments to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitBranch operator -(GitBranch command, IEnumerable<string> args) => command.RemoveArgs(args);
    
    /// <summary>
    /// Appends an environment variable.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be added.</param>
    /// <param name="var">Environment variable to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitBranch operator +(GitBranch command, (string name, string value) var) => command.AddVars(var);
    
    /// <summary>
    /// Removes environment variable by its name and value.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be removed.</param>
    /// <param name="var">Environment variable to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitBranch operator -(GitBranch command, (string name, string value) var) => command.RemoveVars(var);
    
    /// <summary>
    /// Appends environment variables.
    /// </summary>
    /// <param name="command">The command to which environment variables will be added.</param>
    /// <param name="vars">Environment variables to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitBranch operator +(GitBranch command, IEnumerable<(string name, string value)> vars) => command.AddVars(vars);
    
    /// <summary>
    /// Removes environment variables by their name and value.
    /// </summary>
    /// <param name="command">The command to which environment variables will be removed.</param>
    /// <param name="vars">environment variables to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitBranch operator -(GitBranch command, IEnumerable<(string name, string value)> vars) => command.RemoveVars(vars);
}

[ExcludeFromCodeCoverage]
public partial record GitCheckout: ICommandLine
{
    /// <summary>
    /// Appends an argument.
    /// </summary>
    /// <param name="command">The command to which an argument will be added.</param>
    /// <param name="arg">Argument to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitCheckout operator +(GitCheckout command, string arg) => command.AddArgs(arg);
    
    /// <summary>
    /// Removes an argument by its name.
    /// </summary>
    /// <param name="command">The command to which an argument will be removed.</param>
    /// <param name="arg">Argument to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitCheckout operator -(GitCheckout command, string arg) => command.RemoveArgs(arg);

    /// <summary>
    /// Appends arguments.
    /// </summary>
    /// <param name="command">The command to which arguments will be added.</param>
    /// <param name="args">Arguments to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>    
    public static GitCheckout operator +(GitCheckout command, IEnumerable<string> args) => command.AddArgs(args);

    /// <summary>
    /// Removes arguments by their name.
    /// </summary>
    /// <param name="command">The command to which arguments will be removed.</param>
    /// <param name="args">Arguments to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitCheckout operator -(GitCheckout command, IEnumerable<string> args) => command.RemoveArgs(args);
    
    /// <summary>
    /// Appends an environment variable.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be added.</param>
    /// <param name="var">Environment variable to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitCheckout operator +(GitCheckout command, (string name, string value) var) => command.AddVars(var);
    
    /// <summary>
    /// Removes environment variable by its name and value.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be removed.</param>
    /// <param name="var">Environment variable to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitCheckout operator -(GitCheckout command, (string name, string value) var) => command.RemoveVars(var);
    
    /// <summary>
    /// Appends environment variables.
    /// </summary>
    /// <param name="command">The command to which environment variables will be added.</param>
    /// <param name="vars">Environment variables to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitCheckout operator +(GitCheckout command, IEnumerable<(string name, string value)> vars) => command.AddVars(vars);
    
    /// <summary>
    /// Removes environment variables by their name and value.
    /// </summary>
    /// <param name="command">The command to which environment variables will be removed.</param>
    /// <param name="vars">environment variables to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitCheckout operator -(GitCheckout command, IEnumerable<(string name, string value)> vars) => command.RemoveVars(vars);
}

[ExcludeFromCodeCoverage]
public partial record GitSwitch: ICommandLine
{
    /// <summary>
    /// Appends an argument.
    /// </summary>
    /// <param name="command">The command to which an argument will be added.</param>
    /// <param name="arg">Argument to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitSwitch operator +(GitSwitch command, string arg) => command.AddArgs(arg);
    
    /// <summary>
    /// Removes an argument by its name.
    /// </summary>
    /// <param name="command">The command to which an argument will be removed.</param>
    /// <param name="arg">Argument to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitSwitch operator -(GitSwitch command, string arg) => command.RemoveArgs(arg);

    /// <summary>
    /// Appends arguments.
    /// </summary>
    /// <param name="command">The command to which arguments will be added.</param>
    /// <param name="args">Arguments to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>    
    public static GitSwitch operator +(GitSwitch command, IEnumerable<string> args) => command.AddArgs(args);

    /// <summary>
    /// Removes arguments by their name.
    /// </summary>
    /// <param name="command">The command to which arguments will be removed.</param>
    /// <param name="args">Arguments to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitSwitch operator -(GitSwitch command, IEnumerable<string> args) => command.RemoveArgs(args);
    
    /// <summary>
    /// Appends an environment variable.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be added.</param>
    /// <param name="var">Environment variable to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitSwitch operator +(GitSwitch command, (string name, string value) var) => command.AddVars(var);
    
    /// <summary>
    /// Removes environment variable by its name and value.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be removed.</param>
    /// <param name="var">Environment variable to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitSwitch operator -(GitSwitch command, (string name, string value) var) => command.RemoveVars(var);
    
    /// <summary>
    /// Appends environment variables.
    /// </summary>
    /// <param name="command">The command to which environment variables will be added.</param>
    /// <param name="vars">Environment variables to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitSwitch operator +(GitSwitch command, IEnumerable<(string name, string value)> vars) => command.AddVars(vars);
    
    /// <summary>
    /// Removes environment variables by their name and value.
    /// </summary>
    /// <param name="command">The command to which environment variables will be removed.</param>
    /// <param name="vars">environment variables to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitSwitch operator -(GitSwitch command, IEnumerable<(string name, string value)> vars) => command.RemoveVars(vars);
}

[ExcludeFromCodeCoverage]
public partial record GitMerge: ICommandLine
{
    /// <summary>
    /// Appends an argument.
    /// </summary>
    /// <param name="command">The command to which an argument will be added.</param>
    /// <param name="arg">Argument to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitMerge operator +(GitMerge command, string arg) => command.AddArgs(arg);
    
    /// <summary>
    /// Removes an argument by its name.
    /// </summary>
    /// <param name="command">The command to which an argument will be removed.</param>
    /// <param name="arg">Argument to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitMerge operator -(GitMerge command, string arg) => command.RemoveArgs(arg);

    /// <summary>
    /// Appends arguments.
    /// </summary>
    /// <param name="command">The command to which arguments will be added.</param>
    /// <param name="args">Arguments to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>    
    public static GitMerge operator +(GitMerge command, IEnumerable<string> args) => command.AddArgs(args);

    /// <summary>
    /// Removes arguments by their name.
    /// </summary>
    /// <param name="command">The command to which arguments will be removed.</param>
    /// <param name="args">Arguments to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitMerge operator -(GitMerge command, IEnumerable<string> args) => command.RemoveArgs(args);
    
    /// <summary>
    /// Appends an environment variable.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be added.</param>
    /// <param name="var">Environment variable to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitMerge operator +(GitMerge command, (string name, string value) var) => command.AddVars(var);
    
    /// <summary>
    /// Removes environment variable by its name and value.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be removed.</param>
    /// <param name="var">Environment variable to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitMerge operator -(GitMerge command, (string name, string value) var) => command.RemoveVars(var);
    
    /// <summary>
    /// Appends environment variables.
    /// </summary>
    /// <param name="command">The command to which environment variables will be added.</param>
    /// <param name="vars">Environment variables to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitMerge operator +(GitMerge command, IEnumerable<(string name, string value)> vars) => command.AddVars(vars);
    
    /// <summary>
    /// Removes environment variables by their name and value.
    /// </summary>
    /// <param name="command">The command to which environment variables will be removed.</param>
    /// <param name="vars">environment variables to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitMerge operator -(GitMerge command, IEnumerable<(string name, string value)> vars) => command.RemoveVars(vars);
}

[ExcludeFromCodeCoverage]
public partial record GitRebase: ICommandLine
{
    /// <summary>
    /// Appends an argument.
    /// </summary>
    /// <param name="command">The command to which an argument will be added.</param>
    /// <param name="arg">Argument to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitRebase operator +(GitRebase command, string arg) => command.AddArgs(arg);
    
    /// <summary>
    /// Removes an argument by its name.
    /// </summary>
    /// <param name="command">The command to which an argument will be removed.</param>
    /// <param name="arg">Argument to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitRebase operator -(GitRebase command, string arg) => command.RemoveArgs(arg);

    /// <summary>
    /// Appends arguments.
    /// </summary>
    /// <param name="command">The command to which arguments will be added.</param>
    /// <param name="args">Arguments to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>    
    public static GitRebase operator +(GitRebase command, IEnumerable<string> args) => command.AddArgs(args);

    /// <summary>
    /// Removes arguments by their name.
    /// </summary>
    /// <param name="command">The command to which arguments will be removed.</param>
    /// <param name="args">Arguments to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitRebase operator -(GitRebase command, IEnumerable<string> args) => command.RemoveArgs(args);
    
    /// <summary>
    /// Appends an environment variable.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be added.</param>
    /// <param name="var">Environment variable to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitRebase operator +(GitRebase command, (string name, string value) var) => command.AddVars(var);
    
    /// <summary>
    /// Removes environment variable by its name and value.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be removed.</param>
    /// <param name="var">Environment variable to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitRebase operator -(GitRebase command, (string name, string value) var) => command.RemoveVars(var);
    
    /// <summary>
    /// Appends environment variables.
    /// </summary>
    /// <param name="command">The command to which environment variables will be added.</param>
    /// <param name="vars">Environment variables to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitRebase operator +(GitRebase command, IEnumerable<(string name, string value)> vars) => command.AddVars(vars);
    
    /// <summary>
    /// Removes environment variables by their name and value.
    /// </summary>
    /// <param name="command">The command to which environment variables will be removed.</param>
    /// <param name="vars">environment variables to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitRebase operator -(GitRebase command, IEnumerable<(string name, string value)> vars) => command.RemoveVars(vars);
}

[ExcludeFromCodeCoverage]
public partial record GitReset: ICommandLine
{
    /// <summary>
    /// Appends an argument.
    /// </summary>
    /// <param name="command">The command to which an argument will be added.</param>
    /// <param name="arg">Argument to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitReset operator +(GitReset command, string arg) => command.AddArgs(arg);
    
    /// <summary>
    /// Removes an argument by its name.
    /// </summary>
    /// <param name="command">The command to which an argument will be removed.</param>
    /// <param name="arg">Argument to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitReset operator -(GitReset command, string arg) => command.RemoveArgs(arg);

    /// <summary>
    /// Appends arguments.
    /// </summary>
    /// <param name="command">The command to which arguments will be added.</param>
    /// <param name="args">Arguments to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>    
    public static GitReset operator +(GitReset command, IEnumerable<string> args) => command.AddArgs(args);

    /// <summary>
    /// Removes arguments by their name.
    /// </summary>
    /// <param name="command">The command to which arguments will be removed.</param>
    /// <param name="args">Arguments to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitReset operator -(GitReset command, IEnumerable<string> args) => command.RemoveArgs(args);
    
    /// <summary>
    /// Appends an environment variable.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be added.</param>
    /// <param name="var">Environment variable to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitReset operator +(GitReset command, (string name, string value) var) => command.AddVars(var);
    
    /// <summary>
    /// Removes environment variable by its name and value.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be removed.</param>
    /// <param name="var">Environment variable to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitReset operator -(GitReset command, (string name, string value) var) => command.RemoveVars(var);
    
    /// <summary>
    /// Appends environment variables.
    /// </summary>
    /// <param name="command">The command to which environment variables will be added.</param>
    /// <param name="vars">Environment variables to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitReset operator +(GitReset command, IEnumerable<(string name, string value)> vars) => command.AddVars(vars);
    
    /// <summary>
    /// Removes environment variables by their name and value.
    /// </summary>
    /// <param name="command">The command to which environment variables will be removed.</param>
    /// <param name="vars">environment variables to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitReset operator -(GitReset command, IEnumerable<(string name, string value)> vars) => command.RemoveVars(vars);
}

[ExcludeFromCodeCoverage]
public partial record GitRestore: ICommandLine
{
    /// <summary>
    /// Appends an argument.
    /// </summary>
    /// <param name="command">The command to which an argument will be added.</param>
    /// <param name="arg">Argument to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitRestore operator +(GitRestore command, string arg) => command.AddArgs(arg);
    
    /// <summary>
    /// Removes an argument by its name.
    /// </summary>
    /// <param name="command">The command to which an argument will be removed.</param>
    /// <param name="arg">Argument to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitRestore operator -(GitRestore command, string arg) => command.RemoveArgs(arg);

    /// <summary>
    /// Appends arguments.
    /// </summary>
    /// <param name="command">The command to which arguments will be added.</param>
    /// <param name="args">Arguments to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>    
    public static GitRestore operator +(GitRestore command, IEnumerable<string> args) => command.AddArgs(args);

    /// <summary>
    /// Removes arguments by their name.
    /// </summary>
    /// <param name="command">The command to which arguments will be removed.</param>
    /// <param name="args">Arguments to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitRestore operator -(GitRestore command, IEnumerable<string> args) => command.RemoveArgs(args);
    
    /// <summary>
    /// Appends an environment variable.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be added.</param>
    /// <param name="var">Environment variable to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitRestore operator +(GitRestore command, (string name, string value) var) => command.AddVars(var);
    
    /// <summary>
    /// Removes environment variable by its name and value.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be removed.</param>
    /// <param name="var">Environment variable to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitRestore operator -(GitRestore command, (string name, string value) var) => command.RemoveVars(var);
    
    /// <summary>
    /// Appends environment variables.
    /// </summary>
    /// <param name="command">The command to which environment variables will be added.</param>
    /// <param name="vars">Environment variables to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitRestore operator +(GitRestore command, IEnumerable<(string name, string value)> vars) => command.AddVars(vars);
    
    /// <summary>
    /// Removes environment variables by their name and value.
    /// </summary>
    /// <param name="command">The command to which environment variables will be removed.</param>
    /// <param name="vars">environment variables to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitRestore operator -(GitRestore command, IEnumerable<(string name, string value)> vars) => command.RemoveVars(vars);
}

[ExcludeFromCodeCoverage]
public partial record GitRevert: ICommandLine
{
    /// <summary>
    /// Appends an argument.
    /// </summary>
    /// <param name="command">The command to which an argument will be added.</param>
    /// <param name="arg">Argument to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitRevert operator +(GitRevert command, string arg) => command.AddArgs(arg);
    
    /// <summary>
    /// Removes an argument by its name.
    /// </summary>
    /// <param name="command">The command to which an argument will be removed.</param>
    /// <param name="arg">Argument to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitRevert operator -(GitRevert command, string arg) => command.RemoveArgs(arg);

    /// <summary>
    /// Appends arguments.
    /// </summary>
    /// <param name="command">The command to which arguments will be added.</param>
    /// <param name="args">Arguments to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>    
    public static GitRevert operator +(GitRevert command, IEnumerable<string> args) => command.AddArgs(args);

    /// <summary>
    /// Removes arguments by their name.
    /// </summary>
    /// <param name="command">The command to which arguments will be removed.</param>
    /// <param name="args">Arguments to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitRevert operator -(GitRevert command, IEnumerable<string> args) => command.RemoveArgs(args);
    
    /// <summary>
    /// Appends an environment variable.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be added.</param>
    /// <param name="var">Environment variable to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitRevert operator +(GitRevert command, (string name, string value) var) => command.AddVars(var);
    
    /// <summary>
    /// Removes environment variable by its name and value.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be removed.</param>
    /// <param name="var">Environment variable to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitRevert operator -(GitRevert command, (string name, string value) var) => command.RemoveVars(var);
    
    /// <summary>
    /// Appends environment variables.
    /// </summary>
    /// <param name="command">The command to which environment variables will be added.</param>
    /// <param name="vars">Environment variables to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitRevert operator +(GitRevert command, IEnumerable<(string name, string value)> vars) => command.AddVars(vars);
    
    /// <summary>
    /// Removes environment variables by their name and value.
    /// </summary>
    /// <param name="command">The command to which environment variables will be removed.</param>
    /// <param name="vars">environment variables to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitRevert operator -(GitRevert command, IEnumerable<(string name, string value)> vars) => command.RemoveVars(vars);
}

[ExcludeFromCodeCoverage]
public partial record GitCherryPick: ICommandLine
{
    /// <summary>
    /// Appends an argument.
    /// </summary>
    /// <param name="command">The command to which an argument will be added.</param>
    /// <param name="arg">Argument to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitCherryPick operator +(GitCherryPick command, string arg) => command.AddArgs(arg);
    
    /// <summary>
    /// Removes an argument by its name.
    /// </summary>
    /// <param name="command">The command to which an argument will be removed.</param>
    /// <param name="arg">Argument to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitCherryPick operator -(GitCherryPick command, string arg) => command.RemoveArgs(arg);

    /// <summary>
    /// Appends arguments.
    /// </summary>
    /// <param name="command">The command to which arguments will be added.</param>
    /// <param name="args">Arguments to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>    
    public static GitCherryPick operator +(GitCherryPick command, IEnumerable<string> args) => command.AddArgs(args);

    /// <summary>
    /// Removes arguments by their name.
    /// </summary>
    /// <param name="command">The command to which arguments will be removed.</param>
    /// <param name="args">Arguments to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitCherryPick operator -(GitCherryPick command, IEnumerable<string> args) => command.RemoveArgs(args);
    
    /// <summary>
    /// Appends an environment variable.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be added.</param>
    /// <param name="var">Environment variable to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitCherryPick operator +(GitCherryPick command, (string name, string value) var) => command.AddVars(var);
    
    /// <summary>
    /// Removes environment variable by its name and value.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be removed.</param>
    /// <param name="var">Environment variable to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitCherryPick operator -(GitCherryPick command, (string name, string value) var) => command.RemoveVars(var);
    
    /// <summary>
    /// Appends environment variables.
    /// </summary>
    /// <param name="command">The command to which environment variables will be added.</param>
    /// <param name="vars">Environment variables to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitCherryPick operator +(GitCherryPick command, IEnumerable<(string name, string value)> vars) => command.AddVars(vars);
    
    /// <summary>
    /// Removes environment variables by their name and value.
    /// </summary>
    /// <param name="command">The command to which environment variables will be removed.</param>
    /// <param name="vars">environment variables to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitCherryPick operator -(GitCherryPick command, IEnumerable<(string name, string value)> vars) => command.RemoveVars(vars);
}

[ExcludeFromCodeCoverage]
public partial record GitApply: ICommandLine
{
    /// <summary>
    /// Appends an argument.
    /// </summary>
    /// <param name="command">The command to which an argument will be added.</param>
    /// <param name="arg">Argument to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitApply operator +(GitApply command, string arg) => command.AddArgs(arg);
    
    /// <summary>
    /// Removes an argument by its name.
    /// </summary>
    /// <param name="command">The command to which an argument will be removed.</param>
    /// <param name="arg">Argument to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitApply operator -(GitApply command, string arg) => command.RemoveArgs(arg);

    /// <summary>
    /// Appends arguments.
    /// </summary>
    /// <param name="command">The command to which arguments will be added.</param>
    /// <param name="args">Arguments to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>    
    public static GitApply operator +(GitApply command, IEnumerable<string> args) => command.AddArgs(args);

    /// <summary>
    /// Removes arguments by their name.
    /// </summary>
    /// <param name="command">The command to which arguments will be removed.</param>
    /// <param name="args">Arguments to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitApply operator -(GitApply command, IEnumerable<string> args) => command.RemoveArgs(args);
    
    /// <summary>
    /// Appends an environment variable.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be added.</param>
    /// <param name="var">Environment variable to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitApply operator +(GitApply command, (string name, string value) var) => command.AddVars(var);
    
    /// <summary>
    /// Removes environment variable by its name and value.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be removed.</param>
    /// <param name="var">Environment variable to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitApply operator -(GitApply command, (string name, string value) var) => command.RemoveVars(var);
    
    /// <summary>
    /// Appends environment variables.
    /// </summary>
    /// <param name="command">The command to which environment variables will be added.</param>
    /// <param name="vars">Environment variables to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitApply operator +(GitApply command, IEnumerable<(string name, string value)> vars) => command.AddVars(vars);
    
    /// <summary>
    /// Removes environment variables by their name and value.
    /// </summary>
    /// <param name="command">The command to which environment variables will be removed.</param>
    /// <param name="vars">environment variables to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitApply operator -(GitApply command, IEnumerable<(string name, string value)> vars) => command.RemoveVars(vars);
}

[ExcludeFromCodeCoverage]
public partial record GitAm: ICommandLine
{
    /// <summary>
    /// Appends an argument.
    /// </summary>
    /// <param name="command">The command to which an argument will be added.</param>
    /// <param name="arg">Argument to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitAm operator +(GitAm command, string arg) => command.AddArgs(arg);
    
    /// <summary>
    /// Removes an argument by its name.
    /// </summary>
    /// <param name="command">The command to which an argument will be removed.</param>
    /// <param name="arg">Argument to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitAm operator -(GitAm command, string arg) => command.RemoveArgs(arg);

    /// <summary>
    /// Appends arguments.
    /// </summary>
    /// <param name="command">The command to which arguments will be added.</param>
    /// <param name="args">Arguments to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>    
    public static GitAm operator +(GitAm command, IEnumerable<string> args) => command.AddArgs(args);

    /// <summary>
    /// Removes arguments by their name.
    /// </summary>
    /// <param name="command">The command to which arguments will be removed.</param>
    /// <param name="args">Arguments to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitAm operator -(GitAm command, IEnumerable<string> args) => command.RemoveArgs(args);
    
    /// <summary>
    /// Appends an environment variable.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be added.</param>
    /// <param name="var">Environment variable to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitAm operator +(GitAm command, (string name, string value) var) => command.AddVars(var);
    
    /// <summary>
    /// Removes environment variable by its name and value.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be removed.</param>
    /// <param name="var">Environment variable to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitAm operator -(GitAm command, (string name, string value) var) => command.RemoveVars(var);
    
    /// <summary>
    /// Appends environment variables.
    /// </summary>
    /// <param name="command">The command to which environment variables will be added.</param>
    /// <param name="vars">Environment variables to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitAm operator +(GitAm command, IEnumerable<(string name, string value)> vars) => command.AddVars(vars);
    
    /// <summary>
    /// Removes environment variables by their name and value.
    /// </summary>
    /// <param name="command">The command to which environment variables will be removed.</param>
    /// <param name="vars">environment variables to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitAm operator -(GitAm command, IEnumerable<(string name, string value)> vars) => command.RemoveVars(vars);
}

[ExcludeFromCodeCoverage]
public partial record GitFormatPatch: ICommandLine
{
    /// <summary>
    /// Appends an argument.
    /// </summary>
    /// <param name="command">The command to which an argument will be added.</param>
    /// <param name="arg">Argument to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitFormatPatch operator +(GitFormatPatch command, string arg) => command.AddArgs(arg);
    
    /// <summary>
    /// Removes an argument by its name.
    /// </summary>
    /// <param name="command">The command to which an argument will be removed.</param>
    /// <param name="arg">Argument to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitFormatPatch operator -(GitFormatPatch command, string arg) => command.RemoveArgs(arg);

    /// <summary>
    /// Appends arguments.
    /// </summary>
    /// <param name="command">The command to which arguments will be added.</param>
    /// <param name="args">Arguments to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>    
    public static GitFormatPatch operator +(GitFormatPatch command, IEnumerable<string> args) => command.AddArgs(args);

    /// <summary>
    /// Removes arguments by their name.
    /// </summary>
    /// <param name="command">The command to which arguments will be removed.</param>
    /// <param name="args">Arguments to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitFormatPatch operator -(GitFormatPatch command, IEnumerable<string> args) => command.RemoveArgs(args);
    
    /// <summary>
    /// Appends an environment variable.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be added.</param>
    /// <param name="var">Environment variable to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitFormatPatch operator +(GitFormatPatch command, (string name, string value) var) => command.AddVars(var);
    
    /// <summary>
    /// Removes environment variable by its name and value.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be removed.</param>
    /// <param name="var">Environment variable to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitFormatPatch operator -(GitFormatPatch command, (string name, string value) var) => command.RemoveVars(var);
    
    /// <summary>
    /// Appends environment variables.
    /// </summary>
    /// <param name="command">The command to which environment variables will be added.</param>
    /// <param name="vars">Environment variables to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitFormatPatch operator +(GitFormatPatch command, IEnumerable<(string name, string value)> vars) => command.AddVars(vars);
    
    /// <summary>
    /// Removes environment variables by their name and value.
    /// </summary>
    /// <param name="command">The command to which environment variables will be removed.</param>
    /// <param name="vars">environment variables to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitFormatPatch operator -(GitFormatPatch command, IEnumerable<(string name, string value)> vars) => command.RemoveVars(vars);
}

[ExcludeFromCodeCoverage]
public partial record GitRangeDiff: ICommandLine
{
    /// <summary>
    /// Appends an argument.
    /// </summary>
    /// <param name="command">The command to which an argument will be added.</param>
    /// <param name="arg">Argument to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitRangeDiff operator +(GitRangeDiff command, string arg) => command.AddArgs(arg);
    
    /// <summary>
    /// Removes an argument by its name.
    /// </summary>
    /// <param name="command">The command to which an argument will be removed.</param>
    /// <param name="arg">Argument to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitRangeDiff operator -(GitRangeDiff command, string arg) => command.RemoveArgs(arg);

    /// <summary>
    /// Appends arguments.
    /// </summary>
    /// <param name="command">The command to which arguments will be added.</param>
    /// <param name="args">Arguments to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>    
    public static GitRangeDiff operator +(GitRangeDiff command, IEnumerable<string> args) => command.AddArgs(args);

    /// <summary>
    /// Removes arguments by their name.
    /// </summary>
    /// <param name="command">The command to which arguments will be removed.</param>
    /// <param name="args">Arguments to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitRangeDiff operator -(GitRangeDiff command, IEnumerable<string> args) => command.RemoveArgs(args);
    
    /// <summary>
    /// Appends an environment variable.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be added.</param>
    /// <param name="var">Environment variable to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitRangeDiff operator +(GitRangeDiff command, (string name, string value) var) => command.AddVars(var);
    
    /// <summary>
    /// Removes environment variable by its name and value.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be removed.</param>
    /// <param name="var">Environment variable to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitRangeDiff operator -(GitRangeDiff command, (string name, string value) var) => command.RemoveVars(var);
    
    /// <summary>
    /// Appends environment variables.
    /// </summary>
    /// <param name="command">The command to which environment variables will be added.</param>
    /// <param name="vars">Environment variables to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitRangeDiff operator +(GitRangeDiff command, IEnumerable<(string name, string value)> vars) => command.AddVars(vars);
    
    /// <summary>
    /// Removes environment variables by their name and value.
    /// </summary>
    /// <param name="command">The command to which environment variables will be removed.</param>
    /// <param name="vars">environment variables to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitRangeDiff operator -(GitRangeDiff command, IEnumerable<(string name, string value)> vars) => command.RemoveVars(vars);
}

[ExcludeFromCodeCoverage]
public partial record GitArchive: ICommandLine
{
    /// <summary>
    /// Appends an argument.
    /// </summary>
    /// <param name="command">The command to which an argument will be added.</param>
    /// <param name="arg">Argument to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitArchive operator +(GitArchive command, string arg) => command.AddArgs(arg);
    
    /// <summary>
    /// Removes an argument by its name.
    /// </summary>
    /// <param name="command">The command to which an argument will be removed.</param>
    /// <param name="arg">Argument to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitArchive operator -(GitArchive command, string arg) => command.RemoveArgs(arg);

    /// <summary>
    /// Appends arguments.
    /// </summary>
    /// <param name="command">The command to which arguments will be added.</param>
    /// <param name="args">Arguments to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>    
    public static GitArchive operator +(GitArchive command, IEnumerable<string> args) => command.AddArgs(args);

    /// <summary>
    /// Removes arguments by their name.
    /// </summary>
    /// <param name="command">The command to which arguments will be removed.</param>
    /// <param name="args">Arguments to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitArchive operator -(GitArchive command, IEnumerable<string> args) => command.RemoveArgs(args);
    
    /// <summary>
    /// Appends an environment variable.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be added.</param>
    /// <param name="var">Environment variable to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitArchive operator +(GitArchive command, (string name, string value) var) => command.AddVars(var);
    
    /// <summary>
    /// Removes environment variable by its name and value.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be removed.</param>
    /// <param name="var">Environment variable to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitArchive operator -(GitArchive command, (string name, string value) var) => command.RemoveVars(var);
    
    /// <summary>
    /// Appends environment variables.
    /// </summary>
    /// <param name="command">The command to which environment variables will be added.</param>
    /// <param name="vars">Environment variables to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitArchive operator +(GitArchive command, IEnumerable<(string name, string value)> vars) => command.AddVars(vars);
    
    /// <summary>
    /// Removes environment variables by their name and value.
    /// </summary>
    /// <param name="command">The command to which environment variables will be removed.</param>
    /// <param name="vars">environment variables to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitArchive operator -(GitArchive command, IEnumerable<(string name, string value)> vars) => command.RemoveVars(vars);
}

[ExcludeFromCodeCoverage]
public partial record GitClean: ICommandLine
{
    /// <summary>
    /// Appends an argument.
    /// </summary>
    /// <param name="command">The command to which an argument will be added.</param>
    /// <param name="arg">Argument to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitClean operator +(GitClean command, string arg) => command.AddArgs(arg);
    
    /// <summary>
    /// Removes an argument by its name.
    /// </summary>
    /// <param name="command">The command to which an argument will be removed.</param>
    /// <param name="arg">Argument to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitClean operator -(GitClean command, string arg) => command.RemoveArgs(arg);

    /// <summary>
    /// Appends arguments.
    /// </summary>
    /// <param name="command">The command to which arguments will be added.</param>
    /// <param name="args">Arguments to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>    
    public static GitClean operator +(GitClean command, IEnumerable<string> args) => command.AddArgs(args);

    /// <summary>
    /// Removes arguments by their name.
    /// </summary>
    /// <param name="command">The command to which arguments will be removed.</param>
    /// <param name="args">Arguments to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitClean operator -(GitClean command, IEnumerable<string> args) => command.RemoveArgs(args);
    
    /// <summary>
    /// Appends an environment variable.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be added.</param>
    /// <param name="var">Environment variable to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitClean operator +(GitClean command, (string name, string value) var) => command.AddVars(var);
    
    /// <summary>
    /// Removes environment variable by its name and value.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be removed.</param>
    /// <param name="var">Environment variable to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitClean operator -(GitClean command, (string name, string value) var) => command.RemoveVars(var);
    
    /// <summary>
    /// Appends environment variables.
    /// </summary>
    /// <param name="command">The command to which environment variables will be added.</param>
    /// <param name="vars">Environment variables to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitClean operator +(GitClean command, IEnumerable<(string name, string value)> vars) => command.AddVars(vars);
    
    /// <summary>
    /// Removes environment variables by their name and value.
    /// </summary>
    /// <param name="command">The command to which environment variables will be removed.</param>
    /// <param name="vars">environment variables to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitClean operator -(GitClean command, IEnumerable<(string name, string value)> vars) => command.RemoveVars(vars);
}

[ExcludeFromCodeCoverage]
public partial record GitGc: ICommandLine
{
    /// <summary>
    /// Appends an argument.
    /// </summary>
    /// <param name="command">The command to which an argument will be added.</param>
    /// <param name="arg">Argument to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitGc operator +(GitGc command, string arg) => command.AddArgs(arg);
    
    /// <summary>
    /// Removes an argument by its name.
    /// </summary>
    /// <param name="command">The command to which an argument will be removed.</param>
    /// <param name="arg">Argument to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitGc operator -(GitGc command, string arg) => command.RemoveArgs(arg);

    /// <summary>
    /// Appends arguments.
    /// </summary>
    /// <param name="command">The command to which arguments will be added.</param>
    /// <param name="args">Arguments to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>    
    public static GitGc operator +(GitGc command, IEnumerable<string> args) => command.AddArgs(args);

    /// <summary>
    /// Removes arguments by their name.
    /// </summary>
    /// <param name="command">The command to which arguments will be removed.</param>
    /// <param name="args">Arguments to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitGc operator -(GitGc command, IEnumerable<string> args) => command.RemoveArgs(args);
    
    /// <summary>
    /// Appends an environment variable.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be added.</param>
    /// <param name="var">Environment variable to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitGc operator +(GitGc command, (string name, string value) var) => command.AddVars(var);
    
    /// <summary>
    /// Removes environment variable by its name and value.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be removed.</param>
    /// <param name="var">Environment variable to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitGc operator -(GitGc command, (string name, string value) var) => command.RemoveVars(var);
    
    /// <summary>
    /// Appends environment variables.
    /// </summary>
    /// <param name="command">The command to which environment variables will be added.</param>
    /// <param name="vars">Environment variables to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitGc operator +(GitGc command, IEnumerable<(string name, string value)> vars) => command.AddVars(vars);
    
    /// <summary>
    /// Removes environment variables by their name and value.
    /// </summary>
    /// <param name="command">The command to which environment variables will be removed.</param>
    /// <param name="vars">environment variables to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitGc operator -(GitGc command, IEnumerable<(string name, string value)> vars) => command.RemoveVars(vars);
}

[ExcludeFromCodeCoverage]
public partial record GitFetch: ICommandLine
{
    /// <summary>
    /// Appends an argument.
    /// </summary>
    /// <param name="command">The command to which an argument will be added.</param>
    /// <param name="arg">Argument to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitFetch operator +(GitFetch command, string arg) => command.AddArgs(arg);
    
    /// <summary>
    /// Removes an argument by its name.
    /// </summary>
    /// <param name="command">The command to which an argument will be removed.</param>
    /// <param name="arg">Argument to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitFetch operator -(GitFetch command, string arg) => command.RemoveArgs(arg);

    /// <summary>
    /// Appends arguments.
    /// </summary>
    /// <param name="command">The command to which arguments will be added.</param>
    /// <param name="args">Arguments to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>    
    public static GitFetch operator +(GitFetch command, IEnumerable<string> args) => command.AddArgs(args);

    /// <summary>
    /// Removes arguments by their name.
    /// </summary>
    /// <param name="command">The command to which arguments will be removed.</param>
    /// <param name="args">Arguments to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitFetch operator -(GitFetch command, IEnumerable<string> args) => command.RemoveArgs(args);
    
    /// <summary>
    /// Appends an environment variable.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be added.</param>
    /// <param name="var">Environment variable to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitFetch operator +(GitFetch command, (string name, string value) var) => command.AddVars(var);
    
    /// <summary>
    /// Removes environment variable by its name and value.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be removed.</param>
    /// <param name="var">Environment variable to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitFetch operator -(GitFetch command, (string name, string value) var) => command.RemoveVars(var);
    
    /// <summary>
    /// Appends environment variables.
    /// </summary>
    /// <param name="command">The command to which environment variables will be added.</param>
    /// <param name="vars">Environment variables to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitFetch operator +(GitFetch command, IEnumerable<(string name, string value)> vars) => command.AddVars(vars);
    
    /// <summary>
    /// Removes environment variables by their name and value.
    /// </summary>
    /// <param name="command">The command to which environment variables will be removed.</param>
    /// <param name="vars">environment variables to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitFetch operator -(GitFetch command, IEnumerable<(string name, string value)> vars) => command.RemoveVars(vars);
}

[ExcludeFromCodeCoverage]
public partial record GitPull: ICommandLine
{
    /// <summary>
    /// Appends an argument.
    /// </summary>
    /// <param name="command">The command to which an argument will be added.</param>
    /// <param name="arg">Argument to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitPull operator +(GitPull command, string arg) => command.AddArgs(arg);
    
    /// <summary>
    /// Removes an argument by its name.
    /// </summary>
    /// <param name="command">The command to which an argument will be removed.</param>
    /// <param name="arg">Argument to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitPull operator -(GitPull command, string arg) => command.RemoveArgs(arg);

    /// <summary>
    /// Appends arguments.
    /// </summary>
    /// <param name="command">The command to which arguments will be added.</param>
    /// <param name="args">Arguments to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>    
    public static GitPull operator +(GitPull command, IEnumerable<string> args) => command.AddArgs(args);

    /// <summary>
    /// Removes arguments by their name.
    /// </summary>
    /// <param name="command">The command to which arguments will be removed.</param>
    /// <param name="args">Arguments to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitPull operator -(GitPull command, IEnumerable<string> args) => command.RemoveArgs(args);
    
    /// <summary>
    /// Appends an environment variable.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be added.</param>
    /// <param name="var">Environment variable to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitPull operator +(GitPull command, (string name, string value) var) => command.AddVars(var);
    
    /// <summary>
    /// Removes environment variable by its name and value.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be removed.</param>
    /// <param name="var">Environment variable to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitPull operator -(GitPull command, (string name, string value) var) => command.RemoveVars(var);
    
    /// <summary>
    /// Appends environment variables.
    /// </summary>
    /// <param name="command">The command to which environment variables will be added.</param>
    /// <param name="vars">Environment variables to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitPull operator +(GitPull command, IEnumerable<(string name, string value)> vars) => command.AddVars(vars);
    
    /// <summary>
    /// Removes environment variables by their name and value.
    /// </summary>
    /// <param name="command">The command to which environment variables will be removed.</param>
    /// <param name="vars">environment variables to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitPull operator -(GitPull command, IEnumerable<(string name, string value)> vars) => command.RemoveVars(vars);
}

[ExcludeFromCodeCoverage]
public partial record GitPush: ICommandLine
{
    /// <summary>
    /// Appends an argument.
    /// </summary>
    /// <param name="command">The command to which an argument will be added.</param>
    /// <param name="arg">Argument to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitPush operator +(GitPush command, string arg) => command.AddArgs(arg);
    
    /// <summary>
    /// Removes an argument by its name.
    /// </summary>
    /// <param name="command">The command to which an argument will be removed.</param>
    /// <param name="arg">Argument to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitPush operator -(GitPush command, string arg) => command.RemoveArgs(arg);

    /// <summary>
    /// Appends arguments.
    /// </summary>
    /// <param name="command">The command to which arguments will be added.</param>
    /// <param name="args">Arguments to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>    
    public static GitPush operator +(GitPush command, IEnumerable<string> args) => command.AddArgs(args);

    /// <summary>
    /// Removes arguments by their name.
    /// </summary>
    /// <param name="command">The command to which arguments will be removed.</param>
    /// <param name="args">Arguments to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitPush operator -(GitPush command, IEnumerable<string> args) => command.RemoveArgs(args);
    
    /// <summary>
    /// Appends an environment variable.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be added.</param>
    /// <param name="var">Environment variable to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitPush operator +(GitPush command, (string name, string value) var) => command.AddVars(var);
    
    /// <summary>
    /// Removes environment variable by its name and value.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be removed.</param>
    /// <param name="var">Environment variable to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitPush operator -(GitPush command, (string name, string value) var) => command.RemoveVars(var);
    
    /// <summary>
    /// Appends environment variables.
    /// </summary>
    /// <param name="command">The command to which environment variables will be added.</param>
    /// <param name="vars">Environment variables to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitPush operator +(GitPush command, IEnumerable<(string name, string value)> vars) => command.AddVars(vars);
    
    /// <summary>
    /// Removes environment variables by their name and value.
    /// </summary>
    /// <param name="command">The command to which environment variables will be removed.</param>
    /// <param name="vars">environment variables to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitPush operator -(GitPush command, IEnumerable<(string name, string value)> vars) => command.RemoveVars(vars);
}

[ExcludeFromCodeCoverage]
public partial record GitRemote: ICommandLine
{
    /// <summary>
    /// Appends an argument.
    /// </summary>
    /// <param name="command">The command to which an argument will be added.</param>
    /// <param name="arg">Argument to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitRemote operator +(GitRemote command, string arg) => command.AddArgs(arg);
    
    /// <summary>
    /// Removes an argument by its name.
    /// </summary>
    /// <param name="command">The command to which an argument will be removed.</param>
    /// <param name="arg">Argument to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitRemote operator -(GitRemote command, string arg) => command.RemoveArgs(arg);

    /// <summary>
    /// Appends arguments.
    /// </summary>
    /// <param name="command">The command to which arguments will be added.</param>
    /// <param name="args">Arguments to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>    
    public static GitRemote operator +(GitRemote command, IEnumerable<string> args) => command.AddArgs(args);

    /// <summary>
    /// Removes arguments by their name.
    /// </summary>
    /// <param name="command">The command to which arguments will be removed.</param>
    /// <param name="args">Arguments to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitRemote operator -(GitRemote command, IEnumerable<string> args) => command.RemoveArgs(args);
    
    /// <summary>
    /// Appends an environment variable.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be added.</param>
    /// <param name="var">Environment variable to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitRemote operator +(GitRemote command, (string name, string value) var) => command.AddVars(var);
    
    /// <summary>
    /// Removes environment variable by its name and value.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be removed.</param>
    /// <param name="var">Environment variable to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitRemote operator -(GitRemote command, (string name, string value) var) => command.RemoveVars(var);
    
    /// <summary>
    /// Appends environment variables.
    /// </summary>
    /// <param name="command">The command to which environment variables will be added.</param>
    /// <param name="vars">Environment variables to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitRemote operator +(GitRemote command, IEnumerable<(string name, string value)> vars) => command.AddVars(vars);
    
    /// <summary>
    /// Removes environment variables by their name and value.
    /// </summary>
    /// <param name="command">The command to which environment variables will be removed.</param>
    /// <param name="vars">environment variables to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitRemote operator -(GitRemote command, IEnumerable<(string name, string value)> vars) => command.RemoveVars(vars);
}

[ExcludeFromCodeCoverage]
public partial record GitConfig: ICommandLine
{
    /// <summary>
    /// Appends an argument.
    /// </summary>
    /// <param name="command">The command to which an argument will be added.</param>
    /// <param name="arg">Argument to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitConfig operator +(GitConfig command, string arg) => command.AddArgs(arg);
    
    /// <summary>
    /// Removes an argument by its name.
    /// </summary>
    /// <param name="command">The command to which an argument will be removed.</param>
    /// <param name="arg">Argument to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitConfig operator -(GitConfig command, string arg) => command.RemoveArgs(arg);

    /// <summary>
    /// Appends arguments.
    /// </summary>
    /// <param name="command">The command to which arguments will be added.</param>
    /// <param name="args">Arguments to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>    
    public static GitConfig operator +(GitConfig command, IEnumerable<string> args) => command.AddArgs(args);

    /// <summary>
    /// Removes arguments by their name.
    /// </summary>
    /// <param name="command">The command to which arguments will be removed.</param>
    /// <param name="args">Arguments to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitConfig operator -(GitConfig command, IEnumerable<string> args) => command.RemoveArgs(args);
    
    /// <summary>
    /// Appends an environment variable.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be added.</param>
    /// <param name="var">Environment variable to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitConfig operator +(GitConfig command, (string name, string value) var) => command.AddVars(var);
    
    /// <summary>
    /// Removes environment variable by its name and value.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be removed.</param>
    /// <param name="var">Environment variable to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitConfig operator -(GitConfig command, (string name, string value) var) => command.RemoveVars(var);
    
    /// <summary>
    /// Appends environment variables.
    /// </summary>
    /// <param name="command">The command to which environment variables will be added.</param>
    /// <param name="vars">Environment variables to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitConfig operator +(GitConfig command, IEnumerable<(string name, string value)> vars) => command.AddVars(vars);
    
    /// <summary>
    /// Removes environment variables by their name and value.
    /// </summary>
    /// <param name="command">The command to which environment variables will be removed.</param>
    /// <param name="vars">environment variables to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitConfig operator -(GitConfig command, IEnumerable<(string name, string value)> vars) => command.RemoveVars(vars);
}

[ExcludeFromCodeCoverage]
public partial record GitStash: ICommandLine
{
    /// <summary>
    /// Appends an argument.
    /// </summary>
    /// <param name="command">The command to which an argument will be added.</param>
    /// <param name="arg">Argument to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitStash operator +(GitStash command, string arg) => command.AddArgs(arg);
    
    /// <summary>
    /// Removes an argument by its name.
    /// </summary>
    /// <param name="command">The command to which an argument will be removed.</param>
    /// <param name="arg">Argument to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitStash operator -(GitStash command, string arg) => command.RemoveArgs(arg);

    /// <summary>
    /// Appends arguments.
    /// </summary>
    /// <param name="command">The command to which arguments will be added.</param>
    /// <param name="args">Arguments to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>    
    public static GitStash operator +(GitStash command, IEnumerable<string> args) => command.AddArgs(args);

    /// <summary>
    /// Removes arguments by their name.
    /// </summary>
    /// <param name="command">The command to which arguments will be removed.</param>
    /// <param name="args">Arguments to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitStash operator -(GitStash command, IEnumerable<string> args) => command.RemoveArgs(args);
    
    /// <summary>
    /// Appends an environment variable.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be added.</param>
    /// <param name="var">Environment variable to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitStash operator +(GitStash command, (string name, string value) var) => command.AddVars(var);
    
    /// <summary>
    /// Removes environment variable by its name and value.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be removed.</param>
    /// <param name="var">Environment variable to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitStash operator -(GitStash command, (string name, string value) var) => command.RemoveVars(var);
    
    /// <summary>
    /// Appends environment variables.
    /// </summary>
    /// <param name="command">The command to which environment variables will be added.</param>
    /// <param name="vars">Environment variables to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitStash operator +(GitStash command, IEnumerable<(string name, string value)> vars) => command.AddVars(vars);
    
    /// <summary>
    /// Removes environment variables by their name and value.
    /// </summary>
    /// <param name="command">The command to which environment variables will be removed.</param>
    /// <param name="vars">environment variables to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitStash operator -(GitStash command, IEnumerable<(string name, string value)> vars) => command.RemoveVars(vars);
}

[ExcludeFromCodeCoverage]
public partial record GitWorktree: ICommandLine
{
    /// <summary>
    /// Appends an argument.
    /// </summary>
    /// <param name="command">The command to which an argument will be added.</param>
    /// <param name="arg">Argument to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitWorktree operator +(GitWorktree command, string arg) => command.AddArgs(arg);
    
    /// <summary>
    /// Removes an argument by its name.
    /// </summary>
    /// <param name="command">The command to which an argument will be removed.</param>
    /// <param name="arg">Argument to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitWorktree operator -(GitWorktree command, string arg) => command.RemoveArgs(arg);

    /// <summary>
    /// Appends arguments.
    /// </summary>
    /// <param name="command">The command to which arguments will be added.</param>
    /// <param name="args">Arguments to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>    
    public static GitWorktree operator +(GitWorktree command, IEnumerable<string> args) => command.AddArgs(args);

    /// <summary>
    /// Removes arguments by their name.
    /// </summary>
    /// <param name="command">The command to which arguments will be removed.</param>
    /// <param name="args">Arguments to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitWorktree operator -(GitWorktree command, IEnumerable<string> args) => command.RemoveArgs(args);
    
    /// <summary>
    /// Appends an environment variable.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be added.</param>
    /// <param name="var">Environment variable to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitWorktree operator +(GitWorktree command, (string name, string value) var) => command.AddVars(var);
    
    /// <summary>
    /// Removes environment variable by its name and value.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be removed.</param>
    /// <param name="var">Environment variable to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitWorktree operator -(GitWorktree command, (string name, string value) var) => command.RemoveVars(var);
    
    /// <summary>
    /// Appends environment variables.
    /// </summary>
    /// <param name="command">The command to which environment variables will be added.</param>
    /// <param name="vars">Environment variables to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitWorktree operator +(GitWorktree command, IEnumerable<(string name, string value)> vars) => command.AddVars(vars);
    
    /// <summary>
    /// Removes environment variables by their name and value.
    /// </summary>
    /// <param name="command">The command to which environment variables will be removed.</param>
    /// <param name="vars">environment variables to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitWorktree operator -(GitWorktree command, IEnumerable<(string name, string value)> vars) => command.RemoveVars(vars);
}

[ExcludeFromCodeCoverage]
public partial record GitSubmodule: ICommandLine
{
    /// <summary>
    /// Appends an argument.
    /// </summary>
    /// <param name="command">The command to which an argument will be added.</param>
    /// <param name="arg">Argument to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitSubmodule operator +(GitSubmodule command, string arg) => command.AddArgs(arg);
    
    /// <summary>
    /// Removes an argument by its name.
    /// </summary>
    /// <param name="command">The command to which an argument will be removed.</param>
    /// <param name="arg">Argument to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitSubmodule operator -(GitSubmodule command, string arg) => command.RemoveArgs(arg);

    /// <summary>
    /// Appends arguments.
    /// </summary>
    /// <param name="command">The command to which arguments will be added.</param>
    /// <param name="args">Arguments to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>    
    public static GitSubmodule operator +(GitSubmodule command, IEnumerable<string> args) => command.AddArgs(args);

    /// <summary>
    /// Removes arguments by their name.
    /// </summary>
    /// <param name="command">The command to which arguments will be removed.</param>
    /// <param name="args">Arguments to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitSubmodule operator -(GitSubmodule command, IEnumerable<string> args) => command.RemoveArgs(args);
    
    /// <summary>
    /// Appends an environment variable.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be added.</param>
    /// <param name="var">Environment variable to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitSubmodule operator +(GitSubmodule command, (string name, string value) var) => command.AddVars(var);
    
    /// <summary>
    /// Removes environment variable by its name and value.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be removed.</param>
    /// <param name="var">Environment variable to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitSubmodule operator -(GitSubmodule command, (string name, string value) var) => command.RemoveVars(var);
    
    /// <summary>
    /// Appends environment variables.
    /// </summary>
    /// <param name="command">The command to which environment variables will be added.</param>
    /// <param name="vars">Environment variables to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitSubmodule operator +(GitSubmodule command, IEnumerable<(string name, string value)> vars) => command.AddVars(vars);
    
    /// <summary>
    /// Removes environment variables by their name and value.
    /// </summary>
    /// <param name="command">The command to which environment variables will be removed.</param>
    /// <param name="vars">environment variables to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitSubmodule operator -(GitSubmodule command, IEnumerable<(string name, string value)> vars) => command.RemoveVars(vars);
}

[ExcludeFromCodeCoverage]
public partial record GitSparseCheckout: ICommandLine
{
    /// <summary>
    /// Appends an argument.
    /// </summary>
    /// <param name="command">The command to which an argument will be added.</param>
    /// <param name="arg">Argument to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitSparseCheckout operator +(GitSparseCheckout command, string arg) => command.AddArgs(arg);
    
    /// <summary>
    /// Removes an argument by its name.
    /// </summary>
    /// <param name="command">The command to which an argument will be removed.</param>
    /// <param name="arg">Argument to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitSparseCheckout operator -(GitSparseCheckout command, string arg) => command.RemoveArgs(arg);

    /// <summary>
    /// Appends arguments.
    /// </summary>
    /// <param name="command">The command to which arguments will be added.</param>
    /// <param name="args">Arguments to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>    
    public static GitSparseCheckout operator +(GitSparseCheckout command, IEnumerable<string> args) => command.AddArgs(args);

    /// <summary>
    /// Removes arguments by their name.
    /// </summary>
    /// <param name="command">The command to which arguments will be removed.</param>
    /// <param name="args">Arguments to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitSparseCheckout operator -(GitSparseCheckout command, IEnumerable<string> args) => command.RemoveArgs(args);
    
    /// <summary>
    /// Appends an environment variable.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be added.</param>
    /// <param name="var">Environment variable to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitSparseCheckout operator +(GitSparseCheckout command, (string name, string value) var) => command.AddVars(var);
    
    /// <summary>
    /// Removes environment variable by its name and value.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be removed.</param>
    /// <param name="var">Environment variable to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitSparseCheckout operator -(GitSparseCheckout command, (string name, string value) var) => command.RemoveVars(var);
    
    /// <summary>
    /// Appends environment variables.
    /// </summary>
    /// <param name="command">The command to which environment variables will be added.</param>
    /// <param name="vars">Environment variables to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitSparseCheckout operator +(GitSparseCheckout command, IEnumerable<(string name, string value)> vars) => command.AddVars(vars);
    
    /// <summary>
    /// Removes environment variables by their name and value.
    /// </summary>
    /// <param name="command">The command to which environment variables will be removed.</param>
    /// <param name="vars">environment variables to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitSparseCheckout operator -(GitSparseCheckout command, IEnumerable<(string name, string value)> vars) => command.RemoveVars(vars);
}

[ExcludeFromCodeCoverage]
public partial record GitBisect: ICommandLine
{
    /// <summary>
    /// Appends an argument.
    /// </summary>
    /// <param name="command">The command to which an argument will be added.</param>
    /// <param name="arg">Argument to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitBisect operator +(GitBisect command, string arg) => command.AddArgs(arg);
    
    /// <summary>
    /// Removes an argument by its name.
    /// </summary>
    /// <param name="command">The command to which an argument will be removed.</param>
    /// <param name="arg">Argument to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitBisect operator -(GitBisect command, string arg) => command.RemoveArgs(arg);

    /// <summary>
    /// Appends arguments.
    /// </summary>
    /// <param name="command">The command to which arguments will be added.</param>
    /// <param name="args">Arguments to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>    
    public static GitBisect operator +(GitBisect command, IEnumerable<string> args) => command.AddArgs(args);

    /// <summary>
    /// Removes arguments by their name.
    /// </summary>
    /// <param name="command">The command to which arguments will be removed.</param>
    /// <param name="args">Arguments to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitBisect operator -(GitBisect command, IEnumerable<string> args) => command.RemoveArgs(args);
    
    /// <summary>
    /// Appends an environment variable.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be added.</param>
    /// <param name="var">Environment variable to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitBisect operator +(GitBisect command, (string name, string value) var) => command.AddVars(var);
    
    /// <summary>
    /// Removes environment variable by its name and value.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be removed.</param>
    /// <param name="var">Environment variable to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitBisect operator -(GitBisect command, (string name, string value) var) => command.RemoveVars(var);
    
    /// <summary>
    /// Appends environment variables.
    /// </summary>
    /// <param name="command">The command to which environment variables will be added.</param>
    /// <param name="vars">Environment variables to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitBisect operator +(GitBisect command, IEnumerable<(string name, string value)> vars) => command.AddVars(vars);
    
    /// <summary>
    /// Removes environment variables by their name and value.
    /// </summary>
    /// <param name="command">The command to which environment variables will be removed.</param>
    /// <param name="vars">environment variables to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitBisect operator -(GitBisect command, IEnumerable<(string name, string value)> vars) => command.RemoveVars(vars);
}

[ExcludeFromCodeCoverage]
public partial record GitNotes: ICommandLine
{
    /// <summary>
    /// Appends an argument.
    /// </summary>
    /// <param name="command">The command to which an argument will be added.</param>
    /// <param name="arg">Argument to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitNotes operator +(GitNotes command, string arg) => command.AddArgs(arg);
    
    /// <summary>
    /// Removes an argument by its name.
    /// </summary>
    /// <param name="command">The command to which an argument will be removed.</param>
    /// <param name="arg">Argument to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitNotes operator -(GitNotes command, string arg) => command.RemoveArgs(arg);

    /// <summary>
    /// Appends arguments.
    /// </summary>
    /// <param name="command">The command to which arguments will be added.</param>
    /// <param name="args">Arguments to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>    
    public static GitNotes operator +(GitNotes command, IEnumerable<string> args) => command.AddArgs(args);

    /// <summary>
    /// Removes arguments by their name.
    /// </summary>
    /// <param name="command">The command to which arguments will be removed.</param>
    /// <param name="args">Arguments to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitNotes operator -(GitNotes command, IEnumerable<string> args) => command.RemoveArgs(args);
    
    /// <summary>
    /// Appends an environment variable.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be added.</param>
    /// <param name="var">Environment variable to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitNotes operator +(GitNotes command, (string name, string value) var) => command.AddVars(var);
    
    /// <summary>
    /// Removes environment variable by its name and value.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be removed.</param>
    /// <param name="var">Environment variable to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitNotes operator -(GitNotes command, (string name, string value) var) => command.RemoveVars(var);
    
    /// <summary>
    /// Appends environment variables.
    /// </summary>
    /// <param name="command">The command to which environment variables will be added.</param>
    /// <param name="vars">Environment variables to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitNotes operator +(GitNotes command, IEnumerable<(string name, string value)> vars) => command.AddVars(vars);
    
    /// <summary>
    /// Removes environment variables by their name and value.
    /// </summary>
    /// <param name="command">The command to which environment variables will be removed.</param>
    /// <param name="vars">environment variables to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitNotes operator -(GitNotes command, IEnumerable<(string name, string value)> vars) => command.RemoveVars(vars);
}

[ExcludeFromCodeCoverage]
public partial record GitMaintenance: ICommandLine
{
    /// <summary>
    /// Appends an argument.
    /// </summary>
    /// <param name="command">The command to which an argument will be added.</param>
    /// <param name="arg">Argument to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitMaintenance operator +(GitMaintenance command, string arg) => command.AddArgs(arg);
    
    /// <summary>
    /// Removes an argument by its name.
    /// </summary>
    /// <param name="command">The command to which an argument will be removed.</param>
    /// <param name="arg">Argument to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitMaintenance operator -(GitMaintenance command, string arg) => command.RemoveArgs(arg);

    /// <summary>
    /// Appends arguments.
    /// </summary>
    /// <param name="command">The command to which arguments will be added.</param>
    /// <param name="args">Arguments to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>    
    public static GitMaintenance operator +(GitMaintenance command, IEnumerable<string> args) => command.AddArgs(args);

    /// <summary>
    /// Removes arguments by their name.
    /// </summary>
    /// <param name="command">The command to which arguments will be removed.</param>
    /// <param name="args">Arguments to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitMaintenance operator -(GitMaintenance command, IEnumerable<string> args) => command.RemoveArgs(args);
    
    /// <summary>
    /// Appends an environment variable.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be added.</param>
    /// <param name="var">Environment variable to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitMaintenance operator +(GitMaintenance command, (string name, string value) var) => command.AddVars(var);
    
    /// <summary>
    /// Removes environment variable by its name and value.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be removed.</param>
    /// <param name="var">Environment variable to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitMaintenance operator -(GitMaintenance command, (string name, string value) var) => command.RemoveVars(var);
    
    /// <summary>
    /// Appends environment variables.
    /// </summary>
    /// <param name="command">The command to which environment variables will be added.</param>
    /// <param name="vars">Environment variables to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitMaintenance operator +(GitMaintenance command, IEnumerable<(string name, string value)> vars) => command.AddVars(vars);
    
    /// <summary>
    /// Removes environment variables by their name and value.
    /// </summary>
    /// <param name="command">The command to which environment variables will be removed.</param>
    /// <param name="vars">environment variables to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitMaintenance operator -(GitMaintenance command, IEnumerable<(string name, string value)> vars) => command.RemoveVars(vars);
}

[ExcludeFromCodeCoverage]
public partial record GitBundle: ICommandLine
{
    /// <summary>
    /// Appends an argument.
    /// </summary>
    /// <param name="command">The command to which an argument will be added.</param>
    /// <param name="arg">Argument to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitBundle operator +(GitBundle command, string arg) => command.AddArgs(arg);
    
    /// <summary>
    /// Removes an argument by its name.
    /// </summary>
    /// <param name="command">The command to which an argument will be removed.</param>
    /// <param name="arg">Argument to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitBundle operator -(GitBundle command, string arg) => command.RemoveArgs(arg);

    /// <summary>
    /// Appends arguments.
    /// </summary>
    /// <param name="command">The command to which arguments will be added.</param>
    /// <param name="args">Arguments to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>    
    public static GitBundle operator +(GitBundle command, IEnumerable<string> args) => command.AddArgs(args);

    /// <summary>
    /// Removes arguments by their name.
    /// </summary>
    /// <param name="command">The command to which arguments will be removed.</param>
    /// <param name="args">Arguments to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitBundle operator -(GitBundle command, IEnumerable<string> args) => command.RemoveArgs(args);
    
    /// <summary>
    /// Appends an environment variable.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be added.</param>
    /// <param name="var">Environment variable to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitBundle operator +(GitBundle command, (string name, string value) var) => command.AddVars(var);
    
    /// <summary>
    /// Removes environment variable by its name and value.
    /// </summary>
    /// <param name="command">The command to which an environment variable will be removed.</param>
    /// <param name="var">Environment variable to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitBundle operator -(GitBundle command, (string name, string value) var) => command.RemoveVars(var);
    
    /// <summary>
    /// Appends environment variables.
    /// </summary>
    /// <param name="command">The command to which environment variables will be added.</param>
    /// <param name="vars">Environment variables to add.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitBundle operator +(GitBundle command, IEnumerable<(string name, string value)> vars) => command.AddVars(vars);
    
    /// <summary>
    /// Removes environment variables by their name and value.
    /// </summary>
    /// <param name="command">The command to which environment variables will be removed.</param>
    /// <param name="vars">environment variables to remove.</param>
    /// <returns>Returns a new command with the corresponding changes.</returns>
    public static GitBundle operator -(GitBundle command, IEnumerable<(string name, string value)> vars) => command.RemoveVars(vars);
}

