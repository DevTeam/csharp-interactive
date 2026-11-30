// ReSharper disable UnusedMember.Global
// ReSharper disable InconsistentNaming
namespace HostApi;
using Internal.Jenkins;

/// <summary>
/// Run any Jenkins CLI command.
/// <p>
/// The Jenkins CLI runs built-in commands on a Jenkins controller. The command and its arguments are passed in <c>Args</c>, so any command and any option that has no typed command line runs through this command line.
/// </p>
/// <br/><a href="https://www.jenkins.io/doc/book/managing/cli/">Jenkins CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after all the other arguments, so the arguments that are not modelled explicitly, such as the arguments of the program or of the tool, are passed to it.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record Jenkins(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public Jenkins(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public Jenkins()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        // The unmodelled arguments follow all the other ones.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "jenkins-cli" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Run any Jenkins CLI command.", ShortName);
}

/// <summary>
/// Adds jobs to view.
/// <p>
/// Adds jobs to view.
/// </p>
/// <br/><a href="https://www.jenkins.io/doc/book/managing/cli/#built-in-cli-commands">Jenkins CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="Jobs">Job names</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="View">Name of the view</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record JenkinsAddJobToView(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    IEnumerable<string> Jobs,
    string View = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public JenkinsAddJobToView(params string[] args)
        : this(args, [], [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public JenkinsAddJobToView()
        : this([], [], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("add-job-to-view");
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());
        cmd = cmd.AddNotEmptyArgs(View.ToArg());
        cmd = cmd.AddNotEmptyArgs(Jobs.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "jenkins-cli" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Adds jobs to view.", ShortName, "add-job-to-view");
}

/// <summary>
/// Builds a job, and optionally waits until its completion.
/// <p>
/// Builds a job, and optionally waits until its completion.
/// </p>
/// <br/><a href="https://www.jenkins.io/doc/book/managing/cli/#built-in-cli-commands">Jenkins CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="P">Specify the build parameters in the key=value format.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="F">Follow the build progress. Like -s only interrupts are not passed through to the build.</param>
/// <param name="S">Wait until the completion/abortion of the command. Interrupts are passed through to the build.</param>
/// <param name="W">Wait until the start of the command</param>
/// <param name="C">Check for SCM changes before starting the build, and if there's no change, exit without doing a build</param>
/// <param name="V">Prints out the console output of the build. Use with -s</param>
/// <param name="R"></param>
/// <param name="JOB">Name of the job to build</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record JenkinsBuild(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    IEnumerable<string> P,
    bool? F = null,
    bool? S = null,
    bool? W = null,
    bool? C = null,
    bool? V = null,
    string R = "",
    string JOB = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public JenkinsBuild(params string[] args)
        : this(args, [], [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public JenkinsBuild()
        : this([], [], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("build");
        cmd = cmd.AddArgs(P.ToArgs("-p", ""));
        cmd = cmd.AddArgs(R.ToArgs("-r", ""));
        cmd = cmd.AddBooleanArgs(
            ("-f", F),
            ("-s", S),
            ("-w", W),
            ("-c", C),
            ("-v", V)
        );
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());
        cmd = cmd.AddNotEmptyArgs(JOB.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "jenkins-cli" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Builds a job, and optionally waits until its completion.", ShortName, "build");
}

/// <summary>
/// Cancel the effect of the 'quiet-down' command.
/// <p>
/// Cancel the effect of the 'quiet-down' command.
/// </p>
/// <br/><a href="https://www.jenkins.io/doc/book/managing/cli/#built-in-cli-commands">Jenkins CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record JenkinsCancelQuietDown(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public JenkinsCancelQuietDown(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public JenkinsCancelQuietDown()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("cancel-quiet-down");
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "jenkins-cli" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Cancel the effect of the 'quiet-down' command.", ShortName, "cancel-quiet-down");
}

/// <summary>
/// Clears the build queue.
/// <p>
/// Clears the build queue.
/// </p>
/// <br/><a href="https://www.jenkins.io/doc/book/managing/cli/#built-in-cli-commands">Jenkins CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record JenkinsClearQueue(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public JenkinsClearQueue(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public JenkinsClearQueue()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("clear-queue");
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "jenkins-cli" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Clears the build queue.", ShortName, "clear-queue");
}

/// <summary>
/// Reconnect to a node(s)
/// <p>
/// Reconnect to a node(s)
/// </p>
/// <br/><a href="https://www.jenkins.io/doc/book/managing/cli/#built-in-cli-commands">Jenkins CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="NAME">Agent name, or empty string for built-in node</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="F">Cancel any currently pending connect operation and retry from scratch</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record JenkinsConnectNode(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    IEnumerable<string> NAME,
    bool? F = null,
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public JenkinsConnectNode(params string[] args)
        : this(args, [], [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public JenkinsConnectNode()
        : this([], [], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("connect-node");
        cmd = cmd.AddBooleanArgs(
            ("-f", F)
        );
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());
        cmd = cmd.AddNotEmptyArgs(NAME.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "jenkins-cli" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Reconnect to a node(s)", ShortName, "connect-node");
}

/// <summary>
/// Retrieves console output of a build.
/// <p>
/// Retrieves console output of a build.
/// </p>
/// <br/><a href="https://www.jenkins.io/doc/book/managing/cli/#built-in-cli-commands">Jenkins CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="F">If the build is in progress, stay around and append console output as it comes, like 'tail -f'</param>
/// <param name="N">Display the last N lines</param>
/// <param name="JOB">Name of the job</param>
/// <param name="BUILD">Build number or permalink to point to the build. Defaults to the last build</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record JenkinsConsole(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    bool? F = null,
    string N = "",
    string JOB = "",
    string BUILD = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public JenkinsConsole(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public JenkinsConsole()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("console");
        cmd = cmd.AddArgs(N.ToArgs("-n", ""));
        cmd = cmd.AddBooleanArgs(
            ("-f", F)
        );
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());
        cmd = cmd.AddNotEmptyArgs(JOB.ToArg());
        cmd = cmd.AddNotEmptyArgs(BUILD.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "jenkins-cli" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Retrieves console output of a build.", ShortName, "console");
}

/// <summary>
/// Copies a job.
/// <p>
/// Copies a job.
/// </p>
/// <br/><a href="https://www.jenkins.io/doc/book/managing/cli/#built-in-cli-commands">Jenkins CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="SRC">Name of the job to copy</param>
/// <param name="DST">Name of the new job to be created.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record JenkinsCopyJob(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string SRC = "",
    string DST = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public JenkinsCopyJob(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public JenkinsCopyJob()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("copy-job");
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());
        cmd = cmd.AddNotEmptyArgs(SRC.ToArg());
        cmd = cmd.AddNotEmptyArgs(DST.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "jenkins-cli" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Copies a job.", ShortName, "copy-job");
}

/// <summary>
/// Creates a new job by reading stdin as a configuration XML file.
/// <p>
/// Creates a new job by reading stdin as a configuration XML file.
/// </p>
/// <br/><a href="https://www.jenkins.io/doc/book/managing/cli/#built-in-cli-commands">Jenkins CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="NAME">Name of the job to create</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record JenkinsCreateJob(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string NAME = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public JenkinsCreateJob(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public JenkinsCreateJob()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("create-job");
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());
        cmd = cmd.AddNotEmptyArgs(NAME.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "jenkins-cli" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Creates a new job by reading stdin as a configuration XML file.", ShortName, "create-job");
}

/// <summary>
/// Creates a new node by reading stdin as a XML configuration.
/// <p>
/// Creates a new node by reading stdin as a XML configuration.
/// </p>
/// <br/><a href="https://www.jenkins.io/doc/book/managing/cli/#built-in-cli-commands">Jenkins CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="NODE">Name of the node</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record JenkinsCreateNode(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string NODE = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public JenkinsCreateNode(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public JenkinsCreateNode()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("create-node");
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());
        cmd = cmd.AddNotEmptyArgs(NODE.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "jenkins-cli" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Creates a new node by reading stdin as a XML configuration.", ShortName, "create-node");
}

/// <summary>
/// Creates a new view by reading stdin as a XML configuration.
/// <p>
/// Creates a new view by reading stdin as a XML configuration.
/// </p>
/// <br/><a href="https://www.jenkins.io/doc/book/managing/cli/#built-in-cli-commands">Jenkins CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="ViewName">Name of the view to use instead of the one in XML</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record JenkinsCreateView(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string ViewName = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public JenkinsCreateView(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public JenkinsCreateView()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("create-view");
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());
        cmd = cmd.AddNotEmptyArgs(ViewName.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "jenkins-cli" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Creates a new view by reading stdin as a XML configuration.", ShortName, "create-view");
}

/// <summary>
/// Deletes build record(s).
/// <p>
/// Deletes build record(s).
/// </p>
/// <br/><a href="https://www.jenkins.io/doc/book/managing/cli/#built-in-cli-commands">Jenkins CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record JenkinsDeleteBuilds(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public JenkinsDeleteBuilds(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public JenkinsDeleteBuilds()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("delete-builds");
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "jenkins-cli" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Deletes build record(s).", ShortName, "delete-builds");
}

/// <summary>
/// Deletes job(s).
/// <p>
/// Deletes job(s).
/// </p>
/// <br/><a href="https://www.jenkins.io/doc/book/managing/cli/#built-in-cli-commands">Jenkins CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="Jobs">Name of the job(s) to delete</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record JenkinsDeleteJob(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    IEnumerable<string> Jobs,
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public JenkinsDeleteJob(params string[] args)
        : this(args, [], [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public JenkinsDeleteJob()
        : this([], [], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("delete-job");
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());
        cmd = cmd.AddNotEmptyArgs(Jobs.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "jenkins-cli" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Deletes job(s).", ShortName, "delete-job");
}

/// <summary>
/// Deletes node(s)
/// <p>
/// Deletes node(s)
/// </p>
/// <br/><a href="https://www.jenkins.io/doc/book/managing/cli/#built-in-cli-commands">Jenkins CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="Nodes">Names of nodes to delete</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record JenkinsDeleteNode(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    IEnumerable<string> Nodes,
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public JenkinsDeleteNode(params string[] args)
        : this(args, [], [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public JenkinsDeleteNode()
        : this([], [], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("delete-node");
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());
        cmd = cmd.AddNotEmptyArgs(Nodes.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "jenkins-cli" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Deletes node(s)", ShortName, "delete-node");
}

/// <summary>
/// Deletes view(s).
/// <p>
/// Deletes view(s).
/// </p>
/// <br/><a href="https://www.jenkins.io/doc/book/managing/cli/#built-in-cli-commands">Jenkins CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="Views">View names to delete</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record JenkinsDeleteView(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    IEnumerable<string> Views,
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public JenkinsDeleteView(params string[] args)
        : this(args, [], [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public JenkinsDeleteView()
        : this([], [], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("delete-view");
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());
        cmd = cmd.AddNotEmptyArgs(Views.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "jenkins-cli" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Deletes view(s).", ShortName, "delete-view");
}

/// <summary>
/// The Jenkins DisablePlugin command.
/// <p>
/// The Jenkins DisablePlugin command.
/// </p>
/// <br/><a href="https://www.jenkins.io/doc/book/managing/cli/#built-in-cli-commands">Jenkins CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="Plugin1">Plugins to be disabled.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Restart">Restart Jenkins after disabling plugins.</param>
/// <param name="Strategy"></param>
/// <param name="Quiet">Be quiet, print only the error messages</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record JenkinsDisablePlugin(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    IEnumerable<string> Plugin1,
    bool? Restart = null,
    string Strategy = "",
    bool? Quiet = null,
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public JenkinsDisablePlugin(params string[] args)
        : this(args, [], [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public JenkinsDisablePlugin()
        : this([], [], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("disable-plugin");
        cmd = cmd.AddArgs(Strategy.ToArgs("-strategy", ""));
        cmd = cmd.AddBooleanArgs(
            ("-restart", Restart),
            ("-quiet", Quiet)
        );
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());
        cmd = cmd.AddNotEmptyArgs(Plugin1.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "jenkins-cli" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("The Jenkins DisablePlugin command.", ShortName, "disable-plugin");
}

/// <summary>
/// Disconnects from a node.
/// <p>
/// Disconnects from a node.
/// </p>
/// <br/><a href="https://www.jenkins.io/doc/book/managing/cli/#built-in-cli-commands">Jenkins CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="NAME">Agent name, or empty string for built-in node</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="M">Record the reason about why you are disconnecting this node</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record JenkinsDisconnectNode(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    IEnumerable<string> NAME,
    string M = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public JenkinsDisconnectNode(params string[] args)
        : this(args, [], [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public JenkinsDisconnectNode()
        : this([], [], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("disconnect-node");
        cmd = cmd.AddArgs(M.ToArgs("-m", ""));
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());
        cmd = cmd.AddNotEmptyArgs(NAME.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "jenkins-cli" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Disconnects from a node.", ShortName, "disconnect-node");
}

/// <summary>
/// Enables one or more installed plugins transitively.
/// <p>
/// Enables one or more installed plugins transitively.
/// </p>
/// <br/><a href="https://www.jenkins.io/doc/book/managing/cli/#built-in-cli-commands">Jenkins CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="PluginNames">Enables the plugins with the given short names and their dependencies.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Restart">Restart Jenkins after enabling plugins.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record JenkinsEnablePlugin(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    IEnumerable<string> PluginNames,
    bool? Restart = null,
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public JenkinsEnablePlugin(params string[] args)
        : this(args, [], [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public JenkinsEnablePlugin()
        : this([], [], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("enable-plugin");
        cmd = cmd.AddBooleanArgs(
            ("-restart", Restart)
        );
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());
        cmd = cmd.AddNotEmptyArgs(PluginNames.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "jenkins-cli" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Enables one or more installed plugins transitively.", ShortName, "enable-plugin");
}

/// <summary>
/// Dumps the job definition XML to stdout.
/// <p>
/// Dumps the job definition XML to stdout.
/// </p>
/// <br/><a href="https://www.jenkins.io/doc/book/managing/cli/#built-in-cli-commands">Jenkins CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="JOB">Name of the job</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record JenkinsGetJob(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string JOB = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public JenkinsGetJob(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public JenkinsGetJob()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("get-job");
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());
        cmd = cmd.AddNotEmptyArgs(JOB.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "jenkins-cli" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Dumps the job definition XML to stdout.", ShortName, "get-job");
}

/// <summary>
/// Dumps the node definition XML to stdout.
/// <p>
/// Dumps the node definition XML to stdout.
/// </p>
/// <br/><a href="https://www.jenkins.io/doc/book/managing/cli/#built-in-cli-commands">Jenkins CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="NODE">Name of the node</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record JenkinsGetNode(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string NODE = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public JenkinsGetNode(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public JenkinsGetNode()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("get-node");
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());
        cmd = cmd.AddNotEmptyArgs(NODE.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "jenkins-cli" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Dumps the node definition XML to stdout.", ShortName, "get-node");
}

/// <summary>
/// Dumps the view definition XML to stdout.
/// <p>
/// Dumps the view definition XML to stdout.
/// </p>
/// <br/><a href="https://www.jenkins.io/doc/book/managing/cli/#built-in-cli-commands">Jenkins CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="View">Name of the view to obtain</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record JenkinsGetView(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string View = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public JenkinsGetView(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public JenkinsGetView()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("get-view");
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());
        cmd = cmd.AddNotEmptyArgs(View.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "jenkins-cli" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Dumps the view definition XML to stdout.", ShortName, "get-view");
}

/// <summary>
/// Executes the specified Groovy script.
/// <p>
/// Executes the specified Groovy script.
/// </p>
/// <br/><a href="https://www.jenkins.io/doc/book/managing/cli/#built-in-cli-commands">Jenkins CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ARGUMENTS">Command line arguments to pass into script.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="SCRIPT">Script to be executed. Only '=' (to represent stdin) is supported.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record JenkinsGroovy(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    IEnumerable<string> ARGUMENTS,
    string SCRIPT = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public JenkinsGroovy(params string[] args)
        : this(args, [], [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public JenkinsGroovy()
        : this([], [], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("groovy");
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());
        cmd = cmd.AddNotEmptyArgs(SCRIPT.ToArg());
        cmd = cmd.AddNotEmptyArgs(ARGUMENTS.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "jenkins-cli" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Executes the specified Groovy script.", ShortName, "groovy");
}

/// <summary>
/// Runs an interactive groovy shell.
/// <p>
/// Runs an interactive groovy shell.
/// </p>
/// <br/><a href="https://www.jenkins.io/doc/book/managing/cli/#built-in-cli-commands">Jenkins CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ARGS">The ARGS argument.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record JenkinsGroovysh(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    IEnumerable<string> ARGS,
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public JenkinsGroovysh(params string[] args)
        : this(args, [], [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public JenkinsGroovysh()
        : this([], [], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("groovysh");
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());
        cmd = cmd.AddNotEmptyArgs(ARGS.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "jenkins-cli" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Runs an interactive groovy shell.", ShortName, "groovysh");
}

/// <summary>
/// Lists all the available commands or a detailed description of single command.
/// <p>
/// Lists all the available commands or a detailed description of single command.
/// </p>
/// <br/><a href="https://www.jenkins.io/doc/book/managing/cli/#built-in-cli-commands">Jenkins CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="COMMAND">Name of the command</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record JenkinsHelp(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string COMMAND = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public JenkinsHelp(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public JenkinsHelp()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("help");
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());
        cmd = cmd.AddNotEmptyArgs(COMMAND.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "jenkins-cli" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Lists all the available commands or a detailed description of single command.", ShortName, "help");
}

/// <summary>
/// Installs a plugin either from a file, an URL, or from update center.
/// <p>
/// Installs a plugin either from a file, an URL, or from update center.
/// </p>
/// <br/><a href="https://www.jenkins.io/doc/book/managing/cli/#built-in-cli-commands">Jenkins CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="SOURCE">If this is an URL, Jenkins downloads the URL and installs that as a plugin.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Name">No longer used.</param>
/// <param name="Restart">Restart Jenkins upon successful installation.</param>
/// <param name="Deploy">Deploy plugins right away without postponing them until the reboot.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record JenkinsInstallPlugin(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    IEnumerable<string> SOURCE,
    string Name = "",
    bool? Restart = null,
    bool? Deploy = null,
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public JenkinsInstallPlugin(params string[] args)
        : this(args, [], [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public JenkinsInstallPlugin()
        : this([], [], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("install-plugin");
        cmd = cmd.AddArgs(Name.ToArgs("-name", ""));
        cmd = cmd.AddBooleanArgs(
            ("-restart", Restart),
            ("-deploy", Deploy)
        );
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());
        cmd = cmd.AddNotEmptyArgs(SOURCE.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "jenkins-cli" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Installs a plugin either from a file, an URL, or from update center.", ShortName, "install-plugin");
}

/// <summary>
/// Dumps the changelog for the specified build(s).
/// <p>
/// Dumps the changelog for the specified build(s).
/// </p>
/// <br/><a href="https://www.jenkins.io/doc/book/managing/cli/#built-in-cli-commands">Jenkins CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Format">Controls how the output from this command is printed.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record JenkinsListChanges(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Format = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public JenkinsListChanges(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public JenkinsListChanges()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("list-changes");
        cmd = cmd.AddArgs(Format.ToArgs("-format", ""));
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "jenkins-cli" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Dumps the changelog for the specified build(s).", ShortName, "list-changes");
}

/// <summary>
/// Lists all jobs in a specific view or item group.
/// <p>
/// Lists all jobs in a specific view or item group.
/// </p>
/// <br/><a href="https://www.jenkins.io/doc/book/managing/cli/#built-in-cli-commands">Jenkins CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="NAME">Name of the view</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record JenkinsListJobs(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string NAME = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public JenkinsListJobs(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public JenkinsListJobs()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("list-jobs");
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());
        cmd = cmd.AddNotEmptyArgs(NAME.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "jenkins-cli" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Lists all jobs in a specific view or item group.", ShortName, "list-jobs");
}

/// <summary>
/// Outputs a list of installed plugins.
/// <p>
/// Outputs a list of installed plugins.
/// </p>
/// <br/><a href="https://www.jenkins.io/doc/book/managing/cli/#built-in-cli-commands">Jenkins CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="NAME">Name of a specific plugin</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record JenkinsListPlugins(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string NAME = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public JenkinsListPlugins(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public JenkinsListPlugins()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("list-plugins");
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());
        cmd = cmd.AddNotEmptyArgs(NAME.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "jenkins-cli" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Outputs a list of installed plugins.", ShortName, "list-plugins");
}

/// <summary>
/// Stop using a node for performing builds temporarily, until the next 'online-node' command.
/// <p>
/// Stop using a node for performing builds temporarily, until the next 'online-node' command.
/// </p>
/// <br/><a href="https://www.jenkins.io/doc/book/managing/cli/#built-in-cli-commands">Jenkins CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="NAME">Agent name, or empty string for built-in node</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="M">Record the reason about why you are taking this node offline</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record JenkinsOfflineNode(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    IEnumerable<string> NAME,
    string M = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public JenkinsOfflineNode(params string[] args)
        : this(args, [], [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public JenkinsOfflineNode()
        : this([], [], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("offline-node");
        cmd = cmd.AddArgs(M.ToArgs("-m", ""));
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());
        cmd = cmd.AddNotEmptyArgs(NAME.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "jenkins-cli" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Stop using a node for performing builds temporarily, until the next 'online-node' command.", ShortName, "offline-node");
}

/// <summary>
/// Resume using a node for performing builds, to cancel out the earlier 'offline-node' command.
/// <p>
/// Resume using a node for performing builds, to cancel out the earlier 'offline-node' command.
/// </p>
/// <br/><a href="https://www.jenkins.io/doc/book/managing/cli/#built-in-cli-commands">Jenkins CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="NAME">Agent name, or empty string for built-in node</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record JenkinsOnlineNode(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    IEnumerable<string> NAME,
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public JenkinsOnlineNode(params string[] args)
        : this(args, [], [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public JenkinsOnlineNode()
        : this([], [], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("online-node");
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());
        cmd = cmd.AddNotEmptyArgs(NAME.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "jenkins-cli" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Resume using a node for performing builds, to cancel out the earlier 'offline-node' command.", ShortName, "online-node");
}

/// <summary>
/// Quiet down Jenkins, in preparation for a restart. Don’t start any builds.
/// <p>
/// Quiet down Jenkins, in preparation for a restart. Don’t start any builds.
/// </p>
/// <br/><a href="https://www.jenkins.io/doc/book/managing/cli/#built-in-cli-commands">Jenkins CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Block">Block until the system really quiets down and no builds are running. Note that running Pipeline jobs do not block the quiet down: they pause at the end of their current step</param>
/// <param name="Timeout">If non-zero, only block up to the specified number of milliseconds</param>
/// <param name="Reason">Reason for quiet down that will be visible to users</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record JenkinsQuietDown(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    bool? Block = null,
    string Timeout = "",
    string Reason = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public JenkinsQuietDown(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public JenkinsQuietDown()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("quiet-down");
        cmd = cmd.AddArgs(Timeout.ToArgs("-timeout", ""));
        cmd = cmd.AddArgs(Reason.ToArgs("-reason", ""));
        cmd = cmd.AddBooleanArgs(
            ("-block", Block)
        );
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "jenkins-cli" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Quiet down Jenkins, in preparation for a restart. Don’t start any builds.", ShortName, "quiet-down");
}

/// <summary>
/// Discard all the loaded data in memory and reload everything from file system. Useful when you modified config files directly on disk.
/// <p>
/// Discard all the loaded data in memory and reload everything from file system. Useful when you modified config files directly on disk.
/// </p>
/// <br/><a href="https://www.jenkins.io/doc/book/managing/cli/#built-in-cli-commands">Jenkins CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record JenkinsReloadConfiguration(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public JenkinsReloadConfiguration(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public JenkinsReloadConfiguration()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("reload-configuration");
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "jenkins-cli" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Discard all the loaded data in memory and reload everything from file system. Useful when you modified config files directly on disk.", ShortName, "reload-configuration");
}

/// <summary>
/// Reload job(s)
/// <p>
/// Reload job(s)
/// </p>
/// <br/><a href="https://www.jenkins.io/doc/book/managing/cli/#built-in-cli-commands">Jenkins CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="Jobs">Name of the job(s) to reload</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record JenkinsReloadJob(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    IEnumerable<string> Jobs,
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public JenkinsReloadJob(params string[] args)
        : this(args, [], [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public JenkinsReloadJob()
        : this([], [], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("reload-job");
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());
        cmd = cmd.AddNotEmptyArgs(Jobs.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "jenkins-cli" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Reload job(s)", ShortName, "reload-job");
}

/// <summary>
/// Removes jobs from view.
/// <p>
/// Removes jobs from view.
/// </p>
/// <br/><a href="https://www.jenkins.io/doc/book/managing/cli/#built-in-cli-commands">Jenkins CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="Jobs">Job names</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="View">Name of the view</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record JenkinsRemoveJobFromView(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    IEnumerable<string> Jobs,
    string View = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public JenkinsRemoveJobFromView(params string[] args)
        : this(args, [], [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public JenkinsRemoveJobFromView()
        : this([], [], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("remove-job-from-view");
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());
        cmd = cmd.AddNotEmptyArgs(View.ToArg());
        cmd = cmd.AddNotEmptyArgs(Jobs.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "jenkins-cli" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Removes jobs from view.", ShortName, "remove-job-from-view");
}

/// <summary>
/// The Jenkins RunRange command.
/// <p>
/// The Jenkins RunRange command.
/// </p>
/// <br/><a href="https://www.jenkins.io/doc/book/managing/cli/#built-in-cli-commands">Jenkins CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="JOB">Name of the job</param>
/// <param name="RANGE">Range of the build records. 'N-M', 'N,M', or 'N'</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record JenkinsRunRange(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string JOB = "",
    string RANGE = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public JenkinsRunRange(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public JenkinsRunRange()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("run-range");
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());
        cmd = cmd.AddNotEmptyArgs(JOB.ToArg());
        cmd = cmd.AddNotEmptyArgs(RANGE.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "jenkins-cli" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("The Jenkins RunRange command.", ShortName, "run-range");
}

/// <summary>
/// Outputs the session ID, which changes every time Jenkins restarts.
/// <p>
/// Outputs the session ID, which changes every time Jenkins restarts.
/// </p>
/// <br/><a href="https://www.jenkins.io/doc/book/managing/cli/#built-in-cli-commands">Jenkins CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record JenkinsSessionId(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public JenkinsSessionId(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public JenkinsSessionId()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("session-id");
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "jenkins-cli" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Outputs the session ID, which changes every time Jenkins restarts.", ShortName, "session-id");
}

/// <summary>
/// Sets the description of a build.
/// <p>
/// Sets the description of a build.
/// </p>
/// <br/><a href="https://www.jenkins.io/doc/book/managing/cli/#built-in-cli-commands">Jenkins CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="JOB">Name of the job</param>
/// <param name="BUILD">Number of the build</param>
/// <param name="DESCRIPTION">Description to be set. '=' to read from stdin.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record JenkinsSetBuildDescription(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string JOB = "",
    int? BUILD = null,
    string DESCRIPTION = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public JenkinsSetBuildDescription(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public JenkinsSetBuildDescription()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("set-build-description");
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());
        cmd = cmd.AddNotEmptyArgs(JOB.ToArg());
        cmd = cmd.AddNotEmptyArgs(BUILD.ToArg());
        cmd = cmd.AddNotEmptyArgs(DESCRIPTION.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "jenkins-cli" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Sets the description of a build.", ShortName, "set-build-description");
}

/// <summary>
/// Sets the displayName of a build.
/// <p>
/// Sets the displayName of a build.
/// </p>
/// <br/><a href="https://www.jenkins.io/doc/book/managing/cli/#built-in-cli-commands">Jenkins CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="JOB">Name of the job</param>
/// <param name="BUILD">Number of the build</param>
/// <param name="DISPLAYNAME">DisplayName to be set. '-' to read from stdin.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record JenkinsSetBuildDisplayName(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string JOB = "",
    int? BUILD = null,
    string DISPLAYNAME = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public JenkinsSetBuildDisplayName(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public JenkinsSetBuildDisplayName()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("set-build-display-name");
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());
        cmd = cmd.AddNotEmptyArgs(JOB.ToArg());
        cmd = cmd.AddNotEmptyArgs(BUILD.ToArg());
        cmd = cmd.AddNotEmptyArgs(DISPLAYNAME.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "jenkins-cli" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Sets the displayName of a build.", ShortName, "set-build-display-name");
}

/// <summary>
/// Updates the job definition XML from stdin. The opposite of the get-job command.
/// <p>
/// Updates the job definition XML from stdin. The opposite of the get-job command.
/// </p>
/// <br/><a href="https://www.jenkins.io/doc/book/managing/cli/#built-in-cli-commands">Jenkins CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="JOB">Name of the job</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record JenkinsUpdateJob(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string JOB = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public JenkinsUpdateJob(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public JenkinsUpdateJob()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("update-job");
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());
        cmd = cmd.AddNotEmptyArgs(JOB.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "jenkins-cli" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Updates the job definition XML from stdin. The opposite of the get-job command.", ShortName, "update-job");
}

/// <summary>
/// Updates the node definition XML from stdin. The opposite of the get-node command.
/// <p>
/// Updates the node definition XML from stdin. The opposite of the get-node command.
/// </p>
/// <br/><a href="https://www.jenkins.io/doc/book/managing/cli/#built-in-cli-commands">Jenkins CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="NODE">Name of the node</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record JenkinsUpdateNode(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string NODE = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public JenkinsUpdateNode(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public JenkinsUpdateNode()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("update-node");
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());
        cmd = cmd.AddNotEmptyArgs(NODE.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "jenkins-cli" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Updates the node definition XML from stdin. The opposite of the get-node command.", ShortName, "update-node");
}

/// <summary>
/// Updates the view definition XML from stdin. The opposite of the get-view command.
/// <p>
/// Updates the view definition XML from stdin. The opposite of the get-view command.
/// </p>
/// <br/><a href="https://www.jenkins.io/doc/book/managing/cli/#built-in-cli-commands">Jenkins CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="View">Name of the view to update</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record JenkinsUpdateView(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string View = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public JenkinsUpdateView(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public JenkinsUpdateView()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("update-view");
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());
        cmd = cmd.AddNotEmptyArgs(View.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "jenkins-cli" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Updates the view definition XML from stdin. The opposite of the get-view command.", ShortName, "update-view");
}

/// <summary>
/// Outputs the current version.
/// <p>
/// Outputs the current version.
/// </p>
/// <br/><a href="https://www.jenkins.io/doc/book/managing/cli/#built-in-cli-commands">Jenkins CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record JenkinsVersion(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public JenkinsVersion(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public JenkinsVersion()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("version");
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "jenkins-cli" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Outputs the current version.", ShortName, "version");
}

/// <summary>
/// Wait for a node to become offline.
/// <p>
/// Wait for a node to become offline.
/// </p>
/// <br/><a href="https://www.jenkins.io/doc/book/managing/cli/#built-in-cli-commands">Jenkins CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="NODE">Name of the node</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record JenkinsWaitNodeOffline(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string NODE = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public JenkinsWaitNodeOffline(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public JenkinsWaitNodeOffline()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("wait-node-offline");
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());
        cmd = cmd.AddNotEmptyArgs(NODE.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "jenkins-cli" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Wait for a node to become offline.", ShortName, "wait-node-offline");
}

/// <summary>
/// Wait for a node to become online.
/// <p>
/// Wait for a node to become online.
/// </p>
/// <br/><a href="https://www.jenkins.io/doc/book/managing/cli/#built-in-cli-commands">Jenkins CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="NODE">Name of the node</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record JenkinsWaitNodeOnline(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string NODE = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public JenkinsWaitNodeOnline(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public JenkinsWaitNodeOnline()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("wait-node-online");
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());
        cmd = cmd.AddNotEmptyArgs(NODE.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "jenkins-cli" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Wait for a node to become online.", ShortName, "wait-node-online");
}

/// <summary>
/// Reports your credential and permissions.
/// <p>
/// Reports your credential and permissions.
/// </p>
/// <br/><a href="https://www.jenkins.io/doc/book/managing/cli/#built-in-cli-commands">Jenkins CLI reference</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool. They are placed after the options and before the positional arguments, so the arguments that are not modelled explicitly can be passed here.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record JenkinsWhoAmI(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public JenkinsWhoAmI(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public JenkinsWhoAmI()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath);
        cmd = cmd.AddNotEmptyArgs("who-am-i");
        // The unmodelled arguments follow the options and precede the positional arguments.
        cmd = cmd.AddNotEmptyArgs(Args.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "jenkins-cli" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Reports your credential and permissions.", ShortName, "who-am-i");
}
