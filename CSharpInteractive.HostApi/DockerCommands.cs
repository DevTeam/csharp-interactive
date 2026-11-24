// ReSharper disable UnusedMember.Global
// ReSharper disable InconsistentNaming
namespace HostApi;
using Internal.Docker;
using Internal;

/// <summary>
/// Creates a new container.
/// <p>
/// The <c>docker create</c> command creates a new container from the specified image without starting it. Its options are the same as the options of the <c>docker run</c> command. Use <see cref="DockerStart"/> to start the container.
/// </p>
/// <br/><a href="https://docs.docker.com/reference/cli/docker/container/create">Docker CLI command</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="AddHosts">Add a custom host-to-IP mapping in the format <c>host:ip</c>.</param>
/// <param name="Annotations">Add an annotation to the container, passed through to the OCI runtime.</param>
/// <param name="Attach">Attach to STDIN, STDOUT or STDERR.</param>
/// <param name="BlkioWeightDevices">Block IO weight relative to the device, in the format <c>/dev/sda:100</c>.</param>
/// <param name="CapAdd">Add Linux capabilities.</param>
/// <param name="CapDrop">Drop Linux capabilities.</param>
/// <param name="Devices">Add a host device to the container.</param>
/// <param name="DeviceCgroupRules">Add a rule to the cgroup allowed devices list.</param>
/// <param name="DeviceReadBps">Limit the read rate in bytes per second from a device.</param>
/// <param name="DeviceReadIops">Limit the read rate in I/O operations per second from a device.</param>
/// <param name="DeviceWriteBps">Limit the write rate in bytes per second to a device.</param>
/// <param name="DeviceWriteIops">Limit the write rate in I/O operations per second to a device.</param>
/// <param name="Dns">Set custom DNS servers.</param>
/// <param name="DnsOptions">Set DNS options.</param>
/// <param name="DnsSearch">Set custom DNS search domains.</param>
/// <param name="Env">Set environment variables in the container.</param>
/// <param name="EnvFiles">Read in a file of environment variables.</param>
/// <param name="ExposedPorts">Expose a port or a range of ports.</param>
/// <param name="GroupAdd">Add additional groups to join.</param>
/// <param name="Labels">Set metadata on the container.</param>
/// <param name="LabelFiles">Read in a line delimited file of labels.</param>
/// <param name="Links">Add a link to another container.</param>
/// <param name="LinkLocalIps">The container IPv4 or IPv6 link-local addresses.</param>
/// <param name="LogOptions">The logging driver options.</param>
/// <param name="Mounts">Attach a filesystem mount to the container.</param>
/// <param name="NetworkAliases">Add a network-scoped alias for the container.</param>
/// <param name="PublishedPorts">Publish a container port or a range of ports to the host.</param>
/// <param name="SecurityOptions">The security options.</param>
/// <param name="StorageOptions">The storage driver options for the container.</param>
/// <param name="Sysctls">The sysctl options, in the format <c>name=value</c>.</param>
/// <param name="Tmpfs">Mount a tmpfs directory.</param>
/// <param name="Ulimits">The ulimit options.</param>
/// <param name="Volumes">Bind mount a volume.</param>
/// <param name="VolumesFrom">Mount volumes from the specified containers.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Image">The image to create the container from.</param>
/// <param name="BlkioWeight">Block IO relative weight, between 10 and 1000, or 0 to disable.</param>
/// <param name="CgroupParent">An optional parent cgroup for the container.</param>
/// <param name="CgroupNs">The cgroup namespace to use: <c>host</c> or <c>private</c>.</param>
/// <param name="CidFile">Write the container ID to the file.</param>
/// <param name="CpuPeriod">Limit the CPU CFS (Completely Fair Scheduler) period.</param>
/// <param name="CpuQuota">Limit the CPU CFS (Completely Fair Scheduler) quota.</param>
/// <param name="CpuRtPeriod">Limit the CPU real-time period in microseconds.</param>
/// <param name="CpuRtRuntime">Limit the CPU real-time runtime in microseconds.</param>
/// <param name="CpuShares">CPU shares, a relative weight.</param>
/// <param name="Cpus">The number of CPUs.</param>
/// <param name="CpuSetCpus">The CPUs in which execution is allowed, for example <c>0-3</c> or <c>0,1</c>.</param>
/// <param name="CpuSetMems">The memory nodes in which execution is allowed, for example <c>0-3</c> or <c>0,1</c>.</param>
/// <param name="DomainName">The container NIS domain name.</param>
/// <param name="EntryPoint">Overwrite the default <c>ENTRYPOINT</c> of the image.</param>
/// <param name="Gpus">GPU devices to add to the container, for example <c>all</c> to pass all the GPUs.</param>
/// <param name="HealthCmd">The command to run to check the container health.</param>
/// <param name="HealthInterval">The time between running the health check, in <c>ms</c>, <c>s</c>, <c>m</c> or <c>h</c>.</param>
/// <param name="HealthRetries">The number of consecutive failures needed to report the container unhealthy.</param>
/// <param name="HealthStartInterval">The time between running the health check during the start period, in <c>ms</c>, <c>s</c>, <c>m</c> or <c>h</c>.</param>
/// <param name="HealthStartPeriod">The start period for the container to initialize before the health retries countdown starts, in <c>ms</c>, <c>s</c>, <c>m</c> or <c>h</c>.</param>
/// <param name="HealthTimeout">The maximum time to allow one health check to run, in <c>ms</c>, <c>s</c>, <c>m</c> or <c>h</c>.</param>
/// <param name="HostName">The container host name.</param>
/// <param name="Init">Run an init inside the container that forwards signals and reaps processes.</param>
/// <param name="Interactive">Keep STDIN open even if not attached.</param>
/// <param name="Ip">The container IPv4 address, for example <c>172.30.100.104</c>.</param>
/// <param name="Ip6">The container IPv6 address, for example <c>2001:db8::33</c>.</param>
/// <param name="Ipc">The IPC mode to use.</param>
/// <param name="Isolation">The container isolation technology.</param>
/// <param name="LogDriver">The logging driver for the container.</param>
/// <param name="MacAddress">The container MAC address, for example <c>92:d0:c6:0a:29:33</c>.</param>
/// <param name="Memory">The memory limit, for example <c>512m</c>.</param>
/// <param name="MemoryReservation">The memory soft limit.</param>
/// <param name="MemorySwap">The swap limit equal to memory plus swap. Use <c>-1</c> to enable unlimited swap.</param>
/// <param name="MemorySwappiness">Tune the container memory swappiness, from 0 to 100.</param>
/// <param name="Name">Assign a name to the container.</param>
/// <param name="Network">Connect the container to a network.</param>
/// <param name="NoHealthCheck">Disable any container-specified <c>HEALTHCHECK</c>.</param>
/// <param name="OomKillDisable">Disable the OOM killer for the container.</param>
/// <param name="OomScoreAdj">Tune the host OOM preferences, from -1000 to 1000.</param>
/// <param name="Pid">The PID namespace to use.</param>
/// <param name="PidsLimit">Tune the container pids limit. Set <c>-1</c> for unlimited.</param>
/// <param name="Platform">Set the platform if the server is multi-platform capable, for example <c>linux/amd64</c>.</param>
/// <param name="Privileged">Give extended privileges to the container.</param>
/// <param name="PublishAll">Publish all the exposed ports to random ports.</param>
/// <param name="Pull">Pull the image before creating the container: <c>always</c>, <c>missing</c> (the default) or <c>never</c>.</param>
/// <param name="Quiet">Suppress the pull output.</param>
/// <param name="ReadOnly">Mount the container root filesystem as read only.</param>
/// <param name="Restart">The restart policy to apply when the container exits. The default is <c>no</c>.</param>
/// <param name="AutoRemove">Automatically remove the container and its associated anonymous volumes when it exits.</param>
/// <param name="Runtime">The runtime to use for the container.</param>
/// <param name="ShmSize">The size of <c>/dev/shm</c>.</param>
/// <param name="StopSignal">The signal to stop the container.</param>
/// <param name="StopTimeout">The timeout in seconds to stop the container.</param>
/// <param name="Tty">Allocate a pseudo-TTY.</param>
/// <param name="Umask">Set the umask for the container.</param>
/// <param name="UseApiSocket">Bind mount the Docker API socket and the required authentication.</param>
/// <param name="User">Username or UID (format: &lt;name|uid&gt;[:&lt;group|gid&gt;]).</param>
/// <param name="UserNs">The user namespace to use.</param>
/// <param name="Uts">The UTS namespace to use.</param>
/// <param name="VolumeDriver">An optional volume driver for the container.</param>
/// <param name="ContainerWorkingDirectory">Working directory inside the container.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record DockerCreate(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    IEnumerable<string> AddHosts,
    IEnumerable<string> Annotations,
    IEnumerable<string> Attach,
    IEnumerable<string> BlkioWeightDevices,
    IEnumerable<string> CapAdd,
    IEnumerable<string> CapDrop,
    IEnumerable<string> Devices,
    IEnumerable<string> DeviceCgroupRules,
    IEnumerable<string> DeviceReadBps,
    IEnumerable<string> DeviceReadIops,
    IEnumerable<string> DeviceWriteBps,
    IEnumerable<string> DeviceWriteIops,
    IEnumerable<string> Dns,
    IEnumerable<string> DnsOptions,
    IEnumerable<string> DnsSearch,
    IEnumerable<string> Env,
    IEnumerable<string> EnvFiles,
    IEnumerable<string> ExposedPorts,
    IEnumerable<string> GroupAdd,
    IEnumerable<string> Labels,
    IEnumerable<string> LabelFiles,
    IEnumerable<string> Links,
    IEnumerable<string> LinkLocalIps,
    IEnumerable<string> LogOptions,
    IEnumerable<string> Mounts,
    IEnumerable<string> NetworkAliases,
    IEnumerable<string> PublishedPorts,
    IEnumerable<string> SecurityOptions,
    IEnumerable<string> StorageOptions,
    IEnumerable<string> Sysctls,
    IEnumerable<string> Tmpfs,
    IEnumerable<string> Ulimits,
    IEnumerable<string> Volumes,
    IEnumerable<string> VolumesFrom,
    string Image = "",
    int? BlkioWeight = null,
    string CgroupParent = "",
    string CgroupNs = "",
    string CidFile = "",
    int? CpuPeriod = null,
    int? CpuQuota = null,
    int? CpuRtPeriod = null,
    int? CpuRtRuntime = null,
    int? CpuShares = null,
    string Cpus = "",
    string CpuSetCpus = "",
    string CpuSetMems = "",
    string DomainName = "",
    string EntryPoint = "",
    string Gpus = "",
    string HealthCmd = "",
    string HealthInterval = "",
    int? HealthRetries = null,
    string HealthStartInterval = "",
    string HealthStartPeriod = "",
    string HealthTimeout = "",
    string HostName = "",
    bool? Init = null,
    bool? Interactive = null,
    string Ip = "",
    string Ip6 = "",
    string Ipc = "",
    string Isolation = "",
    string LogDriver = "",
    string MacAddress = "",
    string Memory = "",
    string MemoryReservation = "",
    string MemorySwap = "",
    int? MemorySwappiness = null,
    string Name = "",
    string Network = "",
    bool? NoHealthCheck = null,
    bool? OomKillDisable = null,
    int? OomScoreAdj = null,
    string Pid = "",
    int? PidsLimit = null,
    string Platform = "",
    bool? Privileged = null,
    bool? PublishAll = null,
    DockerPullType? Pull = null,
    bool? Quiet = null,
    bool? ReadOnly = null,
    string Restart = "",
    bool? AutoRemove = null,
    string Runtime = "",
    string ShmSize = "",
    string StopSignal = "",
    int? StopTimeout = null,
    bool? Tty = null,
    string Umask = "",
    bool? UseApiSocket = null,
    string User = "",
    string UserNs = "",
    string Uts = "",
    string VolumeDriver = "",
    string ContainerWorkingDirectory = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public DockerCreate(params string[] args)
        : this(args, [], [], [], [], [], [], [], [], [], [], [], [], [], [], [], [], [], [], [], [], [], [], [], [], [], [], [], [], [], [], [], [], [], [], [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public DockerCreate()
        : this([], [], [], [], [], [], [], [], [], [], [], [], [], [], [], [], [], [], [], [], [], [], [], [], [], [], [], [], [], [], [], [], [], [], [], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("create");
        cmd = cmd.AddArgs(AddHosts.ToArgs("--add-host", ""));
        cmd = cmd.AddArgs(Annotations.ToArgs("--annotation", ""));
        cmd = cmd.AddArgs(Attach.ToArgs("--attach", ""));
        cmd = cmd.AddArgs(BlkioWeightDevices.ToArgs("--blkio-weight-device", ""));
        cmd = cmd.AddArgs(CapAdd.ToArgs("--cap-add", ""));
        cmd = cmd.AddArgs(CapDrop.ToArgs("--cap-drop", ""));
        cmd = cmd.AddArgs(Devices.ToArgs("--device", ""));
        cmd = cmd.AddArgs(DeviceCgroupRules.ToArgs("--device-cgroup-rule", ""));
        cmd = cmd.AddArgs(DeviceReadBps.ToArgs("--device-read-bps", ""));
        cmd = cmd.AddArgs(DeviceReadIops.ToArgs("--device-read-iops", ""));
        cmd = cmd.AddArgs(DeviceWriteBps.ToArgs("--device-write-bps", ""));
        cmd = cmd.AddArgs(DeviceWriteIops.ToArgs("--device-write-iops", ""));
        cmd = cmd.AddArgs(Dns.ToArgs("--dns", ""));
        cmd = cmd.AddArgs(DnsOptions.ToArgs("--dns-option", ""));
        cmd = cmd.AddArgs(DnsSearch.ToArgs("--dns-search", ""));
        cmd = cmd.AddArgs(Env.ToArgs("--env", ""));
        cmd = cmd.AddArgs(EnvFiles.ToArgs("--env-file", ""));
        cmd = cmd.AddArgs(ExposedPorts.ToArgs("--expose", ""));
        cmd = cmd.AddArgs(GroupAdd.ToArgs("--group-add", ""));
        cmd = cmd.AddArgs(Labels.ToArgs("--label", ""));
        cmd = cmd.AddArgs(LabelFiles.ToArgs("--label-file", ""));
        cmd = cmd.AddArgs(Links.ToArgs("--link", ""));
        cmd = cmd.AddArgs(LinkLocalIps.ToArgs("--link-local-ip", ""));
        cmd = cmd.AddArgs(LogOptions.ToArgs("--log-opt", ""));
        cmd = cmd.AddArgs(Mounts.ToArgs("--mount", ""));
        cmd = cmd.AddArgs(NetworkAliases.ToArgs("--network-alias", ""));
        cmd = cmd.AddArgs(PublishedPorts.ToArgs("--publish", ""));
        cmd = cmd.AddArgs(SecurityOptions.ToArgs("--security-opt", ""));
        cmd = cmd.AddArgs(StorageOptions.ToArgs("--storage-opt", ""));
        cmd = cmd.AddArgs(Sysctls.ToArgs("--sysctl", ""));
        cmd = cmd.AddArgs(Tmpfs.ToArgs("--tmpfs", ""));
        cmd = cmd.AddArgs(Ulimits.ToArgs("--ulimit", ""));
        cmd = cmd.AddArgs(Volumes.ToArgs("--volume", ""));
        cmd = cmd.AddArgs(VolumesFrom.ToArgs("--volumes-from", ""));
        cmd = cmd.AddArgs(BlkioWeight.ToArgs("--blkio-weight", ""));
        cmd = cmd.AddArgs(CgroupParent.ToArgs("--cgroup-parent", ""));
        cmd = cmd.AddArgs(CgroupNs.ToArgs("--cgroupns", ""));
        cmd = cmd.AddArgs(CidFile.ToArgs("--cidfile", ""));
        cmd = cmd.AddArgs(CpuPeriod.ToArgs("--cpu-period", ""));
        cmd = cmd.AddArgs(CpuQuota.ToArgs("--cpu-quota", ""));
        cmd = cmd.AddArgs(CpuRtPeriod.ToArgs("--cpu-rt-period", ""));
        cmd = cmd.AddArgs(CpuRtRuntime.ToArgs("--cpu-rt-runtime", ""));
        cmd = cmd.AddArgs(CpuShares.ToArgs("--cpu-shares", ""));
        cmd = cmd.AddArgs(Cpus.ToArgs("--cpus", ""));
        cmd = cmd.AddArgs(CpuSetCpus.ToArgs("--cpuset-cpus", ""));
        cmd = cmd.AddArgs(CpuSetMems.ToArgs("--cpuset-mems", ""));
        cmd = cmd.AddArgs(DomainName.ToArgs("--domainname", ""));
        cmd = cmd.AddArgs(EntryPoint.ToArgs("--entrypoint", ""));
        cmd = cmd.AddArgs(Gpus.ToArgs("--gpus", ""));
        cmd = cmd.AddArgs(HealthCmd.ToArgs("--health-cmd", ""));
        cmd = cmd.AddArgs(HealthInterval.ToArgs("--health-interval", ""));
        cmd = cmd.AddArgs(HealthRetries.ToArgs("--health-retries", ""));
        cmd = cmd.AddArgs(HealthStartInterval.ToArgs("--health-start-interval", ""));
        cmd = cmd.AddArgs(HealthStartPeriod.ToArgs("--health-start-period", ""));
        cmd = cmd.AddArgs(HealthTimeout.ToArgs("--health-timeout", ""));
        cmd = cmd.AddArgs(HostName.ToArgs("--hostname", ""));
        cmd = cmd.AddArgs(Ip.ToArgs("--ip", ""));
        cmd = cmd.AddArgs(Ip6.ToArgs("--ip6", ""));
        cmd = cmd.AddArgs(Ipc.ToArgs("--ipc", ""));
        cmd = cmd.AddArgs(Isolation.ToArgs("--isolation", ""));
        cmd = cmd.AddArgs(LogDriver.ToArgs("--log-driver", ""));
        cmd = cmd.AddArgs(MacAddress.ToArgs("--mac-address", ""));
        cmd = cmd.AddArgs(Memory.ToArgs("--memory", ""));
        cmd = cmd.AddArgs(MemoryReservation.ToArgs("--memory-reservation", ""));
        cmd = cmd.AddArgs(MemorySwap.ToArgs("--memory-swap", ""));
        cmd = cmd.AddArgs(MemorySwappiness.ToArgs("--memory-swappiness", ""));
        cmd = cmd.AddArgs(Name.ToArgs("--name", ""));
        cmd = cmd.AddArgs(Network.ToArgs("--network", ""));
        cmd = cmd.AddArgs(OomScoreAdj.ToArgs("--oom-score-adj", ""));
        cmd = cmd.AddArgs(Pid.ToArgs("--pid", ""));
        cmd = cmd.AddArgs(PidsLimit.ToArgs("--pids-limit", ""));
        cmd = cmd.AddArgs(Platform.ToArgs("--platform", ""));
        cmd = cmd.AddArgs(Pull.ToArgs("--pull", ""));
        cmd = cmd.AddArgs(Restart.ToArgs("--restart", ""));
        cmd = cmd.AddArgs(Runtime.ToArgs("--runtime", ""));
        cmd = cmd.AddArgs(ShmSize.ToArgs("--shm-size", ""));
        cmd = cmd.AddArgs(StopSignal.ToArgs("--stop-signal", ""));
        cmd = cmd.AddArgs(StopTimeout.ToArgs("--stop-timeout", ""));
        cmd = cmd.AddArgs(Umask.ToArgs("--umask", ""));
        cmd = cmd.AddArgs(User.ToArgs("--user", ""));
        cmd = cmd.AddArgs(UserNs.ToArgs("--userns", ""));
        cmd = cmd.AddArgs(Uts.ToArgs("--uts", ""));
        cmd = cmd.AddArgs(VolumeDriver.ToArgs("--volume-driver", ""));
        cmd = cmd.AddArgs(ContainerWorkingDirectory.ToArgs("--workdir", ""));
        cmd = cmd.AddBooleanArgs(
            ("--init", Init),
            ("--interactive", Interactive),
            ("--no-healthcheck", NoHealthCheck),
            ("--oom-kill-disable", OomKillDisable),
            ("--privileged", Privileged),
            ("--publish-all", PublishAll),
            ("--quiet", Quiet),
            ("--read-only", ReadOnly),
            ("--rm", AutoRemove),
            ("--tty", Tty),
            ("--use-api-socket", UseApiSocket)
        );
        cmd = cmd.AddNotEmptyArgs(Image.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "docker" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Creates a new container.", ShortName, "create", Image.ToArg());
}

/// <summary>
/// Executes a command in a running container.
/// <p>
/// The <c>docker exec</c> command runs a new command in a running container.
/// </p>
/// <br/><a href="https://docs.docker.com/reference/cli/docker/container/exec">Docker CLI command</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="Env">Set environment variables in the container.</param>
/// <param name="EnvFiles">Read in a file of environment variables.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Container">The container ID or name.</param>
/// <param name="CommandLine">The command to run in the container.</param>
/// <param name="Detach">Detached mode: run the command in the background.</param>
/// <param name="DetachKeys">Override the key sequence for detaching a container.</param>
/// <param name="Interactive">Keep STDIN open even if not attached.</param>
/// <param name="Privileged">Give extended privileges to the command.</param>
/// <param name="Tty">Allocate a pseudo-TTY.</param>
/// <param name="User">Username or UID (format: &lt;name|uid&gt;[:&lt;group|gid&gt;]).</param>
/// <param name="ContainerWorkingDirectory">Working directory inside the container.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record DockerExec(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    IEnumerable<string> Env,
    IEnumerable<string> EnvFiles,
    string Container = "",
    ICommandLine? CommandLine = null,
    bool? Detach = null,
    string DetachKeys = "",
    bool? Interactive = null,
    bool? Privileged = null,
    bool? Tty = null,
    string User = "",
    string ContainerWorkingDirectory = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public DockerExec(params string[] args)
        : this(args, [], [], [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public DockerExec()
        : this([], [], [], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("exec");
        var commandToRun = CommandLine?.GetStartInfo(host);
        cmd = cmd.AddArgs(Env.ToArgs("--env", ""));
        cmd = cmd.AddArgs(EnvFiles.ToArgs("--env-file", ""));
        cmd = cmd.AddArgs(DetachKeys.ToArgs("--detach-keys", ""));
        cmd = cmd.AddArgs(User.ToArgs("--user", ""));
        cmd = cmd.AddArgs(ContainerWorkingDirectory.ToArgs("--workdir", ""));
        cmd = cmd.AddBooleanArgs(
            ("--detach", Detach),
            ("--interactive", Interactive),
            ("--privileged", Privileged),
            ("--tty", Tty)
        );
        cmd = cmd.AddNotEmptyArgs(Container.ToArg());
        if (commandToRun is not null)
        {
            cmd = cmd.AddNotEmptyArgs(commandToRun.ExecutablePath);
            cmd = cmd.AddArgs(commandToRun.Args.ToArray());
        }

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "docker" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Executes a command in a running container.", ShortName, "exec", Container.ToArg());
}

/// <summary>
/// Lists containers.
/// <p>
/// The <c>docker ps</c> command lists containers. Only running containers are listed by default.
/// </p>
/// <br/><a href="https://docs.docker.com/reference/cli/docker/container/ls">Docker CLI command</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="Filters">Filter the output based on the conditions provided.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="All">Show all containers. Only running containers are shown by default.</param>
/// <param name="Format">Format the output using a custom template: <c>table</c> (the default), <c>json</c>, <c>TEMPLATE</c> or <c>table TEMPLATE</c>. Refer to <a href="https://docs.docker.com/go/formatting/">formatting the output</a> for details.</param>
/// <param name="Last">Show the n last created containers, including all states.</param>
/// <param name="Latest">Show the latest created container, including all states.</param>
/// <param name="NoTrunc">Don't truncate the output.</param>
/// <param name="Quiet">Only display container IDs.</param>
/// <param name="Size">Display the total file sizes.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record DockerPs(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    IEnumerable<string> Filters,
    bool? All = null,
    string Format = "",
    int? Last = null,
    bool? Latest = null,
    bool? NoTrunc = null,
    bool? Quiet = null,
    bool? Size = null,
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public DockerPs(params string[] args)
        : this(args, [], [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public DockerPs()
        : this([], [], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("ps");
        cmd = cmd.AddArgs(Filters.ToArgs("--filter", ""));
        cmd = cmd.AddArgs(Format.ToArgs("--format", ""));
        cmd = cmd.AddArgs(Last.ToArgs("--last", ""));
        cmd = cmd.AddBooleanArgs(
            ("--all", All),
            ("--latest", Latest),
            ("--no-trunc", NoTrunc),
            ("--quiet", Quiet),
            ("--size", Size)
        );

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "docker" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Lists containers.", ShortName, "ps");
}

/// <summary>
/// Fetches the logs of a container.
/// <p>
/// The <c>docker logs</c> command shows the logs of a container.
/// </p>
/// <br/><a href="https://docs.docker.com/reference/cli/docker/container/logs">Docker CLI command</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Container">The container ID or name.</param>
/// <param name="Details">Show extra details provided to the logs.</param>
/// <param name="Follow">Follow the log output.</param>
/// <param name="Since">Show results since a timestamp (for example <c>2013-01-02T13:23:37Z</c>) or a relative time (for example <c>42m</c>).</param>
/// <param name="Tail">The number of lines to show from the end of the logs. The default is <c>all</c>.</param>
/// <param name="Timestamps">Show timestamps.</param>
/// <param name="Until">Show results until a timestamp (for example <c>2013-01-02T13:23:37Z</c>) or a relative time (for example <c>42m</c>).</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record DockerLogs(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Container = "",
    bool? Details = null,
    bool? Follow = null,
    string Since = "",
    string Tail = "",
    bool? Timestamps = null,
    string Until = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public DockerLogs(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public DockerLogs()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("logs");
        cmd = cmd.AddArgs(Since.ToArgs("--since", ""));
        cmd = cmd.AddArgs(Tail.ToArgs("--tail", ""));
        cmd = cmd.AddArgs(Until.ToArgs("--until", ""));
        cmd = cmd.AddBooleanArgs(
            ("--details", Details),
            ("--follow", Follow),
            ("--timestamps", Timestamps)
        );
        cmd = cmd.AddNotEmptyArgs(Container.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "docker" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Fetches the logs of a container.", ShortName, "logs", Container.ToArg());
}

/// <summary>
/// Builds an image from a Dockerfile.
/// <p>
/// The <c>docker build</c> command builds an image from a Dockerfile and a build context. The build context is the set of files at the specified path, URL or standard input that the build can refer to.
/// </p>
/// <br/><a href="https://docs.docker.com/reference/cli/docker/build">Docker CLI command</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="AddHosts">Add a custom host-to-IP mapping in the format <c>host:ip</c>.</param>
/// <param name="Allow">Allow an extra privileged entitlement, for example <c>network.host</c>, <c>security.insecure</c> or <c>device</c>.</param>
/// <param name="Annotations">Add annotations to the image.</param>
/// <param name="Attest">The attestation parameters in the format <c>type=sbom,generator=image</c>.</param>
/// <param name="BuildArgs">Set the build-time variables.</param>
/// <param name="BuildContexts">Additional build contexts, for example <c>name=path</c>.</param>
/// <param name="CacheFrom">The external cache sources, for example <c>user/app:cache</c> or <c>type=local,src=path/to/dir</c>.</param>
/// <param name="CacheTo">The cache export destinations, for example <c>user/app:cache</c> or <c>type=local,dest=path/to/dir</c>.</param>
/// <param name="Labels">Set metadata for an image.</param>
/// <param name="NoCacheFilters">Do not cache the specified stages.</param>
/// <param name="Output">The output destination in the format <c>type=local,dest=path</c>.</param>
/// <param name="Platforms">Apply the operation to the given platforms, formatted as <c>os[/arch[/variant]]</c>.</param>
/// <param name="Policies">The policy configuration in the format <c>filename=path[,filename=path][,reset=true|false][,disabled=true|false][,strict=true|false][,log-level=level]</c>.</param>
/// <param name="Resources">The resource limits for the build containers in the format <c>memory=2g</c> or <c>cpu-quota=50000</c>.</param>
/// <param name="Secrets">A secret to expose to the build in the format <c>id=mysecret[,src=/local/secret]</c>.</param>
/// <param name="Ssh">The SSH agent socket or keys to expose to the build in the format <c>default|&lt;id&gt;[=&lt;socket&gt;|&lt;key&gt;[,&lt;key&gt;]]</c>.</param>
/// <param name="Tags">The image identifier in the format <c>[registry/]repository[:tag]</c>.</param>
/// <param name="Ulimits">The ulimit options.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Path">The build context: a path, a URL, or <c>-</c> for the standard input.</param>
/// <param name="Builder">Override the configured builder instance.</param>
/// <param name="Call">Set the method for evaluating the build: <c>check</c>, <c>outline</c>, <c>targets</c> or <c>build</c> (the default).</param>
/// <param name="CgroupParent">Set the parent cgroup for the <c>RUN</c> instructions during the build.</param>
/// <param name="Check">A shorthand for <c>--call=check</c>.</param>
/// <param name="Debug">Enable debug logging.</param>
/// <param name="Dockerfile">The name of the Dockerfile. The default is <c>PATH/Dockerfile</c>.</param>
/// <param name="ImageIdFile">Write the image ID to the file.</param>
/// <param name="Load">A shorthand for <c>--output=type=docker</c>.</param>
/// <param name="MetadataFile">Write the build result metadata to the file.</param>
/// <param name="Network">Set the networking mode for the <c>RUN</c> instructions during the build. The default is <c>default</c>.</param>
/// <param name="NoCache">Do not use the cache when building the image.</param>
/// <param name="Progress">Set the type of the progress output: <c>auto</c> (the default), <c>none</c>, <c>plain</c>, <c>quiet</c>, <c>rawjson</c> or <c>tty</c>. Use <c>plain</c> to show the container output.</param>
/// <param name="Provenance">A shorthand for <c>--attest=type=provenance</c>.</param>
/// <param name="Pull">Always attempt to pull all the referenced images.</param>
/// <param name="Push">A shorthand for <c>--output=type=registry,unpack=false</c>.</param>
/// <param name="Quiet">Suppress the build output and print the image ID on success.</param>
/// <param name="Sbom">A shorthand for <c>--attest=type=sbom</c>.</param>
/// <param name="ShmSize">The shared memory size for the build containers.</param>
/// <param name="Target">Set the target build stage to build.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record DockerBuild(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    IEnumerable<string> AddHosts,
    IEnumerable<string> Allow,
    IEnumerable<string> Annotations,
    IEnumerable<string> Attest,
    IEnumerable<string> BuildArgs,
    IEnumerable<string> BuildContexts,
    IEnumerable<string> CacheFrom,
    IEnumerable<string> CacheTo,
    IEnumerable<string> Labels,
    IEnumerable<string> NoCacheFilters,
    IEnumerable<string> Output,
    IEnumerable<string> Platforms,
    IEnumerable<string> Policies,
    IEnumerable<string> Resources,
    IEnumerable<string> Secrets,
    IEnumerable<string> Ssh,
    IEnumerable<string> Tags,
    IEnumerable<string> Ulimits,
    string Path = "",
    string Builder = "",
    string Call = "",
    string CgroupParent = "",
    bool? Check = null,
    bool? Debug = null,
    string Dockerfile = "",
    string ImageIdFile = "",
    bool? Load = null,
    string MetadataFile = "",
    string Network = "",
    bool? NoCache = null,
    string Progress = "",
    string Provenance = "",
    bool? Pull = null,
    bool? Push = null,
    bool? Quiet = null,
    string Sbom = "",
    string ShmSize = "",
    string Target = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public DockerBuild(params string[] args)
        : this(args, [], [], [], [], [], [], [], [], [], [], [], [], [], [], [], [], [], [], [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public DockerBuild()
        : this([], [], [], [], [], [], [], [], [], [], [], [], [], [], [], [], [], [], [], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("build");
        cmd = cmd.AddArgs(AddHosts.ToArgs("--add-host", ""));
        cmd = cmd.AddArgs(Allow.ToArgs("--allow", ""));
        cmd = cmd.AddArgs(Annotations.ToArgs("--annotation", ""));
        cmd = cmd.AddArgs(Attest.ToArgs("--attest", ""));
        cmd = cmd.AddArgs(BuildArgs.ToArgs("--build-arg", ""));
        cmd = cmd.AddArgs(BuildContexts.ToArgs("--build-context", ""));
        cmd = cmd.AddArgs(CacheFrom.ToArgs("--cache-from", ""));
        cmd = cmd.AddArgs(CacheTo.ToArgs("--cache-to", ""));
        cmd = cmd.AddArgs(Labels.ToArgs("--label", ""));
        cmd = cmd.AddArgs(NoCacheFilters.ToArgs("--no-cache-filter", ""));
        cmd = cmd.AddArgs(Output.ToArgs("--output", ""));
        cmd = cmd.AddArgs(Platforms.ToArgs("--platform", ""));
        cmd = cmd.AddArgs(Policies.ToArgs("--policy", ""));
        cmd = cmd.AddArgs(Resources.ToArgs("--resource", ""));
        cmd = cmd.AddArgs(Secrets.ToArgs("--secret", ""));
        cmd = cmd.AddArgs(Ssh.ToArgs("--ssh", ""));
        cmd = cmd.AddArgs(Tags.ToArgs("--tag", ""));
        cmd = cmd.AddArgs(Ulimits.ToArgs("--ulimit", ""));
        cmd = cmd.AddArgs(Builder.ToArgs("--builder", ""));
        cmd = cmd.AddArgs(Call.ToArgs("--call", ""));
        cmd = cmd.AddArgs(CgroupParent.ToArgs("--cgroup-parent", ""));
        cmd = cmd.AddArgs(Dockerfile.ToArgs("--file", ""));
        cmd = cmd.AddArgs(ImageIdFile.ToArgs("--iidfile", ""));
        cmd = cmd.AddArgs(MetadataFile.ToArgs("--metadata-file", ""));
        cmd = cmd.AddArgs(Network.ToArgs("--network", ""));
        cmd = cmd.AddArgs(Progress.ToArgs("--progress", ""));
        cmd = cmd.AddArgs(Provenance.ToArgs("--provenance", ""));
        cmd = cmd.AddArgs(Sbom.ToArgs("--sbom", ""));
        cmd = cmd.AddArgs(ShmSize.ToArgs("--shm-size", ""));
        cmd = cmd.AddArgs(Target.ToArgs("--target", ""));
        cmd = cmd.AddBooleanArgs(
            ("--check", Check),
            ("--debug", Debug),
            ("--load", Load),
            ("--no-cache", NoCache),
            ("--pull", Pull),
            ("--push", Push),
            ("--quiet", Quiet)
        );
        cmd = cmd.AddNotEmptyArgs(Path.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "docker" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Builds an image from a Dockerfile.", ShortName, "build", Path.ToArg());
}

/// <summary>
/// Downloads an image from a registry.
/// <p>
/// The <c>docker pull</c> command downloads an image from a registry.
/// </p>
/// <br/><a href="https://docs.docker.com/reference/cli/docker/image/pull">Docker CLI command</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Image">The image name in the format <c>NAME[:TAG|@DIGEST]</c>.</param>
/// <param name="AllTags">Apply the operation to all tagged images in the repository.</param>
/// <param name="Platform">Set the platform if the server is multi-platform capable, for example <c>linux/amd64</c>.</param>
/// <param name="Quiet">Suppress the verbose output.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record DockerPull(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Image = "",
    bool? AllTags = null,
    string Platform = "",
    bool? Quiet = null,
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public DockerPull(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public DockerPull()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("pull");
        cmd = cmd.AddArgs(Platform.ToArgs("--platform", ""));
        cmd = cmd.AddBooleanArgs(
            ("--all-tags", AllTags),
            ("--quiet", Quiet)
        );
        cmd = cmd.AddNotEmptyArgs(Image.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "docker" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Downloads an image from a registry.", ShortName, "pull", Image.ToArg());
}

/// <summary>
/// Uploads an image to a registry.
/// <p>
/// The <c>docker push</c> command uploads an image or a repository to a registry.
/// </p>
/// <br/><a href="https://docs.docker.com/reference/cli/docker/image/push">Docker CLI command</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Image">The image name in the format <c>NAME[:TAG]</c>.</param>
/// <param name="AllTags">Push all the image tags to the repository.</param>
/// <param name="Platform">Push a platform-specific manifest as a single-platform image to the registry. The image index is not pushed, so the other manifests, including attestations, are not preserved.</param>
/// <param name="Quiet">Suppress the verbose output.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record DockerPush(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Image = "",
    bool? AllTags = null,
    string Platform = "",
    bool? Quiet = null,
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public DockerPush(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public DockerPush()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("push");
        cmd = cmd.AddArgs(Platform.ToArgs("--platform", ""));
        cmd = cmd.AddBooleanArgs(
            ("--all-tags", AllTags),
            ("--quiet", Quiet)
        );
        cmd = cmd.AddNotEmptyArgs(Image.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "docker" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Uploads an image to a registry.", ShortName, "push", Image.ToArg());
}

/// <summary>
/// Lists images.
/// <p>
/// The <c>docker images</c> command lists images. Intermediate and dangling images are hidden by default.
/// </p>
/// <br/><a href="https://docs.docker.com/reference/cli/docker/image/ls">Docker CLI command</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="Filters">Filter the output based on the conditions provided.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Repository">The repository in the format <c>REPOSITORY[:TAG]</c> to list.</param>
/// <param name="All">Show all images, including intermediate and dangling images.</param>
/// <param name="Digests">Show the digests.</param>
/// <param name="Format">Format the output using a custom template: <c>table</c> (the default), <c>json</c>, <c>TEMPLATE</c> or <c>table TEMPLATE</c>. Refer to <a href="https://docs.docker.com/go/formatting/">formatting the output</a> for details.</param>
/// <param name="NoTrunc">Don't truncate the output.</param>
/// <param name="Quiet">Only show the image IDs.</param>
/// <param name="Tree">List multi-platform images as a tree. Experimental.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record DockerImages(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    IEnumerable<string> Filters,
    string Repository = "",
    bool? All = null,
    bool? Digests = null,
    string Format = "",
    bool? NoTrunc = null,
    bool? Quiet = null,
    bool? Tree = null,
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public DockerImages(params string[] args)
        : this(args, [], [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public DockerImages()
        : this([], [], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("images");
        cmd = cmd.AddArgs(Filters.ToArgs("--filter", ""));
        cmd = cmd.AddArgs(Format.ToArgs("--format", ""));
        cmd = cmd.AddBooleanArgs(
            ("--all", All),
            ("--digests", Digests),
            ("--no-trunc", NoTrunc),
            ("--quiet", Quiet),
            ("--tree", Tree)
        );
        cmd = cmd.AddNotEmptyArgs(Repository.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "docker" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Lists images.", ShortName, "images", Repository.ToArg());
}

/// <summary>
/// Removes one or more containers.
/// <p>
/// The <c>docker rm</c> command removes one or more containers.
/// </p>
/// <br/><a href="https://docs.docker.com/reference/cli/docker/container/rm">Docker CLI command</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="Containers">The container IDs or names.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Force">Force the removal of a running container, using <c>SIGKILL</c>.</param>
/// <param name="Link">Remove the specified link.</param>
/// <param name="Volumes">Remove the anonymous volumes associated with the container.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record DockerRemoveContainer(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    IEnumerable<string> Containers,
    bool? Force = null,
    bool? Link = null,
    bool? Volumes = null,
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public DockerRemoveContainer(params string[] args)
        : this(args, [], [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public DockerRemoveContainer()
        : this([], [], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("rm");
        cmd = cmd.AddBooleanArgs(
            ("--force", Force),
            ("--link", Link),
            ("--volumes", Volumes)
        );
        cmd = cmd.AddNotEmptyArgs(Containers.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "docker" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Removes one or more containers.", ShortName, "rm", string.Join(" ", Containers));
}

/// <summary>
/// Removes one or more images.
/// <p>
/// The <c>docker rmi</c> command removes one or more images. If an image has multiple tags, using this command with the tag as a parameter only removes the tag.
/// </p>
/// <br/><a href="https://docs.docker.com/reference/cli/docker/image/rm">Docker CLI command</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="Images">The images.</param>
/// <param name="Platforms">Remove only the given platform variant, formatted as <c>os[/arch[/variant]]</c>. The option can be specified several times.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Force">Force the removal of the image.</param>
/// <param name="NoPrune">Do not delete the untagged parent images.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record DockerRemoveImage(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    IEnumerable<string> Images,
    IEnumerable<string> Platforms,
    bool? Force = null,
    bool? NoPrune = null,
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public DockerRemoveImage(params string[] args)
        : this(args, [], [], [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public DockerRemoveImage()
        : this([], [], [], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("rmi");
        cmd = cmd.AddArgs(Platforms.ToArgs("--platform", ""));
        cmd = cmd.AddBooleanArgs(
            ("--force", Force),
            ("--no-prune", NoPrune)
        );
        cmd = cmd.AddNotEmptyArgs(Images.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "docker" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Removes one or more images.", ShortName, "rmi", string.Join(" ", Images));
}

/// <summary>
/// Starts one or more stopped containers.
/// <p>
/// The <c>docker start</c> command starts one or more stopped containers.
/// </p>
/// <br/><a href="https://docs.docker.com/reference/cli/docker/container/start">Docker CLI command</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="Containers">The container IDs or names.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Attach">Attach STDOUT and STDERR and forward the signals.</param>
/// <param name="DetachKeys">Override the key sequence for detaching a container.</param>
/// <param name="Interactive">Attach the container's STDIN.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record DockerStart(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    IEnumerable<string> Containers,
    bool? Attach = null,
    string DetachKeys = "",
    bool? Interactive = null,
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public DockerStart(params string[] args)
        : this(args, [], [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public DockerStart()
        : this([], [], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("start");
        cmd = cmd.AddArgs(DetachKeys.ToArgs("--detach-keys", ""));
        cmd = cmd.AddBooleanArgs(
            ("--attach", Attach),
            ("--interactive", Interactive)
        );
        cmd = cmd.AddNotEmptyArgs(Containers.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "docker" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Starts one or more stopped containers.", ShortName, "start", string.Join(" ", Containers));
}

/// <summary>
/// Stops one or more running containers.
/// <p>
/// The <c>docker stop</c> command stops one or more running containers.
/// </p>
/// <br/><a href="https://docs.docker.com/reference/cli/docker/container/stop">Docker CLI command</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="Containers">The container IDs or names.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Signal">Signal to send to the container.</param>
/// <param name="Timeout">Seconds to wait before killing the container.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record DockerStop(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    IEnumerable<string> Containers,
    string Signal = "",
    int? Timeout = null,
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public DockerStop(params string[] args)
        : this(args, [], [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public DockerStop()
        : this([], [], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("stop");
        cmd = cmd.AddArgs(Signal.ToArgs("--signal", ""));
        cmd = cmd.AddArgs(Timeout.ToArgs("--timeout", ""));
        cmd = cmd.AddNotEmptyArgs(Containers.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "docker" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Stops one or more running containers.", ShortName, "stop", string.Join(" ", Containers));
}

/// <summary>
/// Restarts one or more containers.
/// <p>
/// The <c>docker restart</c> command restarts one or more containers.
/// </p>
/// <br/><a href="https://docs.docker.com/reference/cli/docker/container/restart">Docker CLI command</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="Containers">The container IDs or names.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Signal">Signal to send to the container.</param>
/// <param name="Timeout">Seconds to wait before killing the container.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record DockerRestart(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    IEnumerable<string> Containers,
    string Signal = "",
    int? Timeout = null,
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public DockerRestart(params string[] args)
        : this(args, [], [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public DockerRestart()
        : this([], [], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("restart");
        cmd = cmd.AddArgs(Signal.ToArgs("--signal", ""));
        cmd = cmd.AddArgs(Timeout.ToArgs("--timeout", ""));
        cmd = cmd.AddNotEmptyArgs(Containers.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "docker" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Restarts one or more containers.", ShortName, "restart", string.Join(" ", Containers));
}

/// <summary>
/// Kills one or more running containers.
/// <p>
/// The <c>docker kill</c> command kills one or more running containers. The main process inside each container is sent <c>SIGKILL</c> by default, or the signal specified by the <c>--signal</c> option.
/// </p>
/// <br/><a href="https://docs.docker.com/reference/cli/docker/container/kill">Docker CLI command</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="Containers">The container IDs or names.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Signal">Signal to send to the container.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record DockerKill(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    IEnumerable<string> Containers,
    string Signal = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public DockerKill(params string[] args)
        : this(args, [], [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public DockerKill()
        : this([], [], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("kill");
        cmd = cmd.AddArgs(Signal.ToArgs("--signal", ""));
        cmd = cmd.AddNotEmptyArgs(Containers.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "docker" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Kills one or more running containers.", ShortName, "kill", string.Join(" ", Containers));
}

/// <summary>
/// Creates a tag that refers to a source image.
/// <p>
/// The <c>docker tag</c> command creates a tag <c>TARGET_IMAGE</c> that refers to <c>SOURCE_IMAGE</c>.
/// </p>
/// <br/><a href="https://docs.docker.com/reference/cli/docker/image/tag">Docker CLI command</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="SourceImage">The source image in the format <c>SOURCE_IMAGE[:TAG]</c>.</param>
/// <param name="TargetImage">The target image in the format <c>TARGET_IMAGE[:TAG]</c>.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record DockerTag(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string SourceImage = "",
    string TargetImage = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public DockerTag(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public DockerTag()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("tag");
        cmd = cmd.AddNotEmptyArgs(SourceImage.ToArg());
        cmd = cmd.AddNotEmptyArgs(TargetImage.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "docker" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Creates a tag that refers to a source image.", ShortName, "tag", SourceImage.ToArg(), TargetImage.ToArg());
}

/// <summary>
/// Returns lower-level information on Docker objects.
/// <p>
/// The <c>docker inspect</c> command returns lower-level information on Docker objects, such as containers, images, networks and volumes.
/// </p>
/// <br/><a href="https://docs.docker.com/reference/cli/docker/inspect">Docker CLI command</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="Objects">The names or IDs of the objects to inspect.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Format">Format the output using a custom template: <c>table</c> (the default), <c>json</c>, <c>TEMPLATE</c> or <c>table TEMPLATE</c>. Refer to <a href="https://docs.docker.com/go/formatting/">formatting the output</a> for details.</param>
/// <param name="Size">Display the total file sizes if the object is a container.</param>
/// <param name="Type">Only inspect objects of the given type, for example <c>container</c>, <c>image</c>, <c>network</c> or <c>volume</c>.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record DockerInspect(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    IEnumerable<string> Objects,
    string Format = "",
    bool? Size = null,
    string Type = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public DockerInspect(params string[] args)
        : this(args, [], [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public DockerInspect()
        : this([], [], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("inspect");
        cmd = cmd.AddArgs(Format.ToArgs("--format", ""));
        cmd = cmd.AddArgs(Type.ToArgs("--type", ""));
        cmd = cmd.AddBooleanArgs(
            ("--size", Size)
        );
        cmd = cmd.AddNotEmptyArgs(Objects.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "docker" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Returns lower-level information on Docker objects.", ShortName, "inspect", string.Join(" ", Objects));
}

/// <summary>
/// Copies files and folders between a container and the local filesystem.
/// <p>
/// The <c>docker cp</c> command copies files and folders between a container and the local filesystem. Use <c>CONTAINER:SRC_PATH</c> as the source to copy from a container and as the destination to copy into a container. Use <c>-</c> to stream a tar archive through the standard input or output.
/// </p>
/// <br/><a href="https://docs.docker.com/reference/cli/docker/container/cp">Docker CLI command</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Source">The source path, either a local path, <c>CONTAINER:SRC_PATH</c>, or <c>-</c> to read a tar archive from the standard input.</param>
/// <param name="Destination">The destination path, either a local path, <c>CONTAINER:DEST_PATH</c>, or <c>-</c> to write a tar archive to the standard output.</param>
/// <param name="Archive">Archive mode, copies all the uid and gid information.</param>
/// <param name="FollowLink">Always follow the symlinks in the source path.</param>
/// <param name="Quiet">Suppress the progress output during the copy.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record DockerCopy(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Source = "",
    string Destination = "",
    bool? Archive = null,
    bool? FollowLink = null,
    bool? Quiet = null,
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public DockerCopy(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public DockerCopy()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("cp");
        cmd = cmd.AddBooleanArgs(
            ("--archive", Archive),
            ("--follow-link", FollowLink),
            ("--quiet", Quiet)
        );
        cmd = cmd.AddNotEmptyArgs(Source.ToArg());
        cmd = cmd.AddNotEmptyArgs(Destination.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "docker" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Copies files and folders between a container and the local filesystem.", ShortName, "cp", Source.ToArg(), Destination.ToArg());
}

/// <summary>
/// Authenticates to a registry.
/// <p>
/// The <c>docker login</c> command authenticates to a registry. It defaults to Docker Hub if no server is specified.
/// </p>
/// <br/><a href="https://docs.docker.com/reference/cli/docker/login">Docker CLI command</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Server">The registry server to log in to. The default is Docker Hub.</param>
/// <param name="Password">The password or personal access token, or <c>-</c> to read it from the standard input.</param>
/// <param name="PasswordStdin">Take the password or personal access token from the standard input.</param>
/// <param name="Username">The user name.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record DockerLogin(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Server = "",
    string Password = "",
    bool? PasswordStdin = null,
    string Username = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public DockerLogin(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public DockerLogin()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("login");
        cmd = cmd.AddArgs(Password.ToArgs("--password", ""));
        cmd = cmd.AddArgs(Username.ToArgs("--username", ""));
        cmd = cmd.AddBooleanArgs(
            ("--password-stdin", PasswordStdin)
        );
        cmd = cmd.AddNotEmptyArgs(Server.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "docker" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Authenticates to a registry.", ShortName, "login", Server.ToArg());
}

/// <summary>
/// Logs out from a registry.
/// <p>
/// The <c>docker logout</c> command logs out from a registry. If no server is specified, the default is defined by the daemon.
/// </p>
/// <br/><a href="https://docs.docker.com/reference/cli/docker/logout">Docker CLI command</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Server">The registry server to log out from.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record DockerLogout(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Server = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public DockerLogout(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public DockerLogout()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("logout");
        cmd = cmd.AddNotEmptyArgs(Server.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "docker" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Logs out from a registry.", ShortName, "logout", Server.ToArg());
}

/// <summary>
/// Saves one or more images to a tar archive.
/// <p>
/// The <c>docker save</c> command saves one or more images to a tar archive, streamed to the standard output by default.
/// </p>
/// <br/><a href="https://docs.docker.com/reference/cli/docker/image/save">Docker CLI command</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="Images">The images.</param>
/// <param name="Platforms">Save only the given platforms, formatted as a comma-separated list of <c>os[/arch[/variant]]</c>.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Output">Write to the file instead of the standard output.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record DockerSave(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    IEnumerable<string> Images,
    IEnumerable<string> Platforms,
    string Output = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public DockerSave(params string[] args)
        : this(args, [], [], [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public DockerSave()
        : this([], [], [], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("save");
        cmd = cmd.AddArgs(Platforms.ToArgs("--platform", ""));
        cmd = cmd.AddArgs(Output.ToArgs("--output", ""));
        cmd = cmd.AddNotEmptyArgs(Images.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "docker" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Saves one or more images to a tar archive.", ShortName, "save", string.Join(" ", Images));
}

/// <summary>
/// Loads an image from a tar archive or the standard input.
/// <p>
/// The <c>docker load</c> command loads an image or a repository from a tar archive or the standard input.
/// </p>
/// <br/><a href="https://docs.docker.com/reference/cli/docker/image/load">Docker CLI command</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="Platforms">Load only the given platforms, formatted as a comma-separated list of <c>os[/arch[/variant]]</c>.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Input">Read from the tar archive file instead of the standard input.</param>
/// <param name="Quiet">Suppress the load output.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record DockerLoad(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    IEnumerable<string> Platforms,
    string Input = "",
    bool? Quiet = null,
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public DockerLoad(params string[] args)
        : this(args, [], [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public DockerLoad()
        : this([], [], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("load");
        cmd = cmd.AddArgs(Platforms.ToArgs("--platform", ""));
        cmd = cmd.AddArgs(Input.ToArgs("--input", ""));
        cmd = cmd.AddBooleanArgs(
            ("--quiet", Quiet)
        );

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "docker" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Loads an image from a tar archive or the standard input.", ShortName, "load");
}

/// <summary>
/// Attaches the local standard input, output and error streams to a running container.
/// <p>
/// The <c>docker attach</c> command attaches the local standard input, output and error streams to a running container.
/// </p>
/// <br/><a href="https://docs.docker.com/reference/cli/docker/container/attach">Docker CLI command</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Container">The container ID or name.</param>
/// <param name="DetachKeys">Override the key sequence for detaching a container.</param>
/// <param name="NoStdin">Do not attach STDIN.</param>
/// <param name="SigProxy">Proxy all the received signals to the process. The default is <c>true</c>.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record DockerAttach(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Container = "",
    string DetachKeys = "",
    bool? NoStdin = null,
    bool? SigProxy = null,
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public DockerAttach(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public DockerAttach()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("attach");
        cmd = cmd.AddArgs(DetachKeys.ToArgs("--detach-keys", ""));
        cmd = cmd.AddBooleanArgs(
            ("--no-stdin", NoStdin),
            ("--sig-proxy", SigProxy)
        );
        cmd = cmd.AddNotEmptyArgs(Container.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "docker" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Attaches the local standard input, output and error streams to a running container.", ShortName, "attach", Container.ToArg());
}

/// <summary>
/// Blocks until one or more containers stop.
/// <p>
/// The <c>docker wait</c> command blocks until one or more containers stop, then prints their exit codes.
/// </p>
/// <br/><a href="https://docs.docker.com/reference/cli/docker/container/wait">Docker CLI command</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="Containers">The container IDs or names.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record DockerWait(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    IEnumerable<string> Containers,
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public DockerWait(params string[] args)
        : this(args, [], [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public DockerWait()
        : this([], [], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("wait");
        cmd = cmd.AddNotEmptyArgs(Containers.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "docker" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Blocks until one or more containers stop.", ShortName, "wait", string.Join(" ", Containers));
}

/// <summary>
/// Pauses all processes within one or more containers.
/// <p>
/// The <c>docker pause</c> command suspends all processes in the specified containers.
/// </p>
/// <br/><a href="https://docs.docker.com/reference/cli/docker/container/pause">Docker CLI command</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="Containers">The container IDs or names.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record DockerPause(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    IEnumerable<string> Containers,
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public DockerPause(params string[] args)
        : this(args, [], [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public DockerPause()
        : this([], [], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("pause");
        cmd = cmd.AddNotEmptyArgs(Containers.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "docker" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Pauses all processes within one or more containers.", ShortName, "pause", string.Join(" ", Containers));
}

/// <summary>
/// Unpauses all processes within one or more containers.
/// <p>
/// The <c>docker unpause</c> command resumes all the processes in the specified containers.
/// </p>
/// <br/><a href="https://docs.docker.com/reference/cli/docker/container/unpause">Docker CLI command</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="Containers">The container IDs or names.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record DockerUnpause(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    IEnumerable<string> Containers,
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public DockerUnpause(params string[] args)
        : this(args, [], [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public DockerUnpause()
        : this([], [], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("unpause");
        cmd = cmd.AddNotEmptyArgs(Containers.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "docker" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Unpauses all processes within one or more containers.", ShortName, "unpause", string.Join(" ", Containers));
}

/// <summary>
/// Displays the running processes of a container.
/// <p>
/// The <c>docker top</c> command displays the running processes of a container.
/// </p>
/// <br/><a href="https://docs.docker.com/reference/cli/docker/container/top">Docker CLI command</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="PsOptions">The options to pass to the <c>ps</c> command that lists the processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Container">The container ID or name.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record DockerTop(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    IEnumerable<string> PsOptions,
    string Container = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public DockerTop(params string[] args)
        : this(args, [], [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public DockerTop()
        : this([], [], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("top");
        cmd = cmd.AddNotEmptyArgs(Container.ToArg());
        cmd = cmd.AddNotEmptyArgs(PsOptions.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "docker" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Displays the running processes of a container.", ShortName, "top", Container.ToArg(), string.Join(" ", PsOptions));
}

/// <summary>
/// Inspects the changes to files and directories on a container filesystem.
/// <p>
/// The <c>docker diff</c> command lists the changed files and directories in a container filesystem relative to its image. <c>A</c> means added, <c>D</c> means deleted and <c>C</c> means changed.
/// </p>
/// <br/><a href="https://docs.docker.com/reference/cli/docker/container/diff">Docker CLI command</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Container">The container ID or name.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record DockerDiff(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Container = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public DockerDiff(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public DockerDiff()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("diff");
        cmd = cmd.AddNotEmptyArgs(Container.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "docker" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Inspects the changes to files and directories on a container filesystem.", ShortName, "diff", Container.ToArg());
}

/// <summary>
/// Renames a container.
/// <p>
/// The <c>docker rename</c> command renames a container.
/// </p>
/// <br/><a href="https://docs.docker.com/reference/cli/docker/container/rename">Docker CLI command</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Container">The container ID or name.</param>
/// <param name="NewName">The new name of the container.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record DockerRename(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Container = "",
    string NewName = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public DockerRename(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public DockerRename()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("rename");
        cmd = cmd.AddNotEmptyArgs(Container.ToArg());
        cmd = cmd.AddNotEmptyArgs(NewName.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "docker" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Renames a container.", ShortName, "rename", Container.ToArg(), NewName.ToArg());
}

/// <summary>
/// Updates the configuration of one or more containers.
/// <p>
/// The <c>docker update</c> command updates the configuration of one or more containers, for example its resource limits and the restart policy.
/// </p>
/// <br/><a href="https://docs.docker.com/reference/cli/docker/container/update">Docker CLI command</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="Containers">The container IDs or names.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="BlkioWeight">Block IO relative weight, between 10 and 1000, or 0 to disable.</param>
/// <param name="CpuPeriod">Limit the CPU CFS (Completely Fair Scheduler) period.</param>
/// <param name="CpuQuota">Limit the CPU CFS (Completely Fair Scheduler) quota.</param>
/// <param name="CpuRtPeriod">Limit the CPU real-time period in microseconds.</param>
/// <param name="CpuRtRuntime">Limit the CPU real-time runtime in microseconds.</param>
/// <param name="CpuShares">CPU shares, a relative weight.</param>
/// <param name="Cpus">The number of CPUs.</param>
/// <param name="CpuSetCpus">The CPUs in which execution is allowed, for example <c>0-3</c> or <c>0,1</c>.</param>
/// <param name="CpuSetMems">The memory nodes in which execution is allowed, for example <c>0-3</c> or <c>0,1</c>.</param>
/// <param name="Memory">The memory limit, for example <c>512m</c>.</param>
/// <param name="MemoryReservation">The memory soft limit.</param>
/// <param name="MemorySwap">The swap limit equal to memory plus swap. Use <c>-1</c> to enable unlimited swap.</param>
/// <param name="PidsLimit">Tune the container pids limit. Set <c>-1</c> for unlimited.</param>
/// <param name="Restart">The restart policy to apply when the container exits.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record DockerUpdate(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    IEnumerable<string> Containers,
    int? BlkioWeight = null,
    int? CpuPeriod = null,
    int? CpuQuota = null,
    int? CpuRtPeriod = null,
    int? CpuRtRuntime = null,
    int? CpuShares = null,
    string Cpus = "",
    string CpuSetCpus = "",
    string CpuSetMems = "",
    string Memory = "",
    string MemoryReservation = "",
    string MemorySwap = "",
    int? PidsLimit = null,
    string Restart = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public DockerUpdate(params string[] args)
        : this(args, [], [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public DockerUpdate()
        : this([], [], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("update");
        cmd = cmd.AddArgs(BlkioWeight.ToArgs("--blkio-weight", ""));
        cmd = cmd.AddArgs(CpuPeriod.ToArgs("--cpu-period", ""));
        cmd = cmd.AddArgs(CpuQuota.ToArgs("--cpu-quota", ""));
        cmd = cmd.AddArgs(CpuRtPeriod.ToArgs("--cpu-rt-period", ""));
        cmd = cmd.AddArgs(CpuRtRuntime.ToArgs("--cpu-rt-runtime", ""));
        cmd = cmd.AddArgs(CpuShares.ToArgs("--cpu-shares", ""));
        cmd = cmd.AddArgs(Cpus.ToArgs("--cpus", ""));
        cmd = cmd.AddArgs(CpuSetCpus.ToArgs("--cpuset-cpus", ""));
        cmd = cmd.AddArgs(CpuSetMems.ToArgs("--cpuset-mems", ""));
        cmd = cmd.AddArgs(Memory.ToArgs("--memory", ""));
        cmd = cmd.AddArgs(MemoryReservation.ToArgs("--memory-reservation", ""));
        cmd = cmd.AddArgs(MemorySwap.ToArgs("--memory-swap", ""));
        cmd = cmd.AddArgs(PidsLimit.ToArgs("--pids-limit", ""));
        cmd = cmd.AddArgs(Restart.ToArgs("--restart", ""));
        cmd = cmd.AddNotEmptyArgs(Containers.ToArray());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "docker" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Updates the configuration of one or more containers.", ShortName, "update", string.Join(" ", Containers));
}

/// <summary>
/// Lists the port mappings or a specific mapping for a container.
/// <p>
/// The <c>docker port</c> command lists the port mappings or a specific mapping for a container.
/// </p>
/// <br/><a href="https://docs.docker.com/reference/cli/docker/container/port">Docker CLI command</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Container">The container ID or name.</param>
/// <param name="PrivatePort">The private port, optionally with the protocol, for example <c>80/tcp</c>.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record DockerPort(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Container = "",
    string PrivatePort = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public DockerPort(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public DockerPort()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("port");
        cmd = cmd.AddNotEmptyArgs(Container.ToArg());
        cmd = cmd.AddNotEmptyArgs(PrivatePort.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "docker" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Lists the port mappings or a specific mapping for a container.", ShortName, "port", Container.ToArg(), PrivatePort.ToArg());
}

/// <summary>
/// Shows the history of an image.
/// <p>
/// The <c>docker history</c> command shows the history of an image, that is, the commands that created its layers.
/// </p>
/// <br/><a href="https://docs.docker.com/reference/cli/docker/image/history">Docker CLI command</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Image">The image name.</param>
/// <param name="Format">Format the output using a custom template: <c>table</c> (the default), <c>json</c>, <c>TEMPLATE</c> or <c>table TEMPLATE</c>. Refer to <a href="https://docs.docker.com/go/formatting/">formatting the output</a> for details.</param>
/// <param name="Human">Print the sizes and dates in a human readable format. The default is <c>true</c>.</param>
/// <param name="NoTrunc">Don't truncate the output.</param>
/// <param name="Platform">Show the history of the given platform, formatted as <c>os[/arch[/variant]]</c>.</param>
/// <param name="Quiet">Only show the image IDs.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record DockerHistory(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Image = "",
    string Format = "",
    bool? Human = null,
    bool? NoTrunc = null,
    string Platform = "",
    bool? Quiet = null,
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public DockerHistory(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public DockerHistory()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("history");
        cmd = cmd.AddArgs(Format.ToArgs("--format", ""));
        cmd = cmd.AddArgs(Platform.ToArgs("--platform", ""));
        cmd = cmd.AddBooleanArgs(
            ("--human", Human),
            ("--no-trunc", NoTrunc),
            ("--quiet", Quiet)
        );
        cmd = cmd.AddNotEmptyArgs(Image.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "docker" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Shows the history of an image.", ShortName, "history", Image.ToArg());
}

/// <summary>
/// Shows the Docker version information.
/// <p>
/// The <c>docker version</c> command shows the version information of the Docker client and the daemon.
/// </p>
/// <br/><a href="https://docs.docker.com/reference/cli/docker/version">Docker CLI command</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Format">Format the output using a custom template: <c>table</c> (the default), <c>json</c>, <c>TEMPLATE</c> or <c>table TEMPLATE</c>. Refer to <a href="https://docs.docker.com/go/formatting/">formatting the output</a> for details.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record DockerVersion(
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
    public DockerVersion(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public DockerVersion()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("version");
        cmd = cmd.AddArgs(Format.ToArgs("--format", ""));

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "docker" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Shows the Docker version information.", ShortName, "version");
}

/// <summary>
/// Displays the system-wide information.
/// <p>
/// The <c>docker info</c> command displays the system-wide information, including the numbers of containers and images, the storage driver and the operating system type.
/// </p>
/// <br/><a href="https://docs.docker.com/reference/cli/docker/system/info">Docker CLI command</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Format">Format the output using a custom template: <c>table</c> (the default), <c>json</c>, <c>TEMPLATE</c> or <c>table TEMPLATE</c>. Refer to <a href="https://docs.docker.com/go/formatting/">formatting the output</a> for details.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record DockerInfo(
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
    public DockerInfo(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public DockerInfo()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("info");
        cmd = cmd.AddArgs(Format.ToArgs("--format", ""));

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "docker" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Displays the system-wide information.", ShortName, "info");
}

/// <summary>
/// Searches Docker Hub for images.
/// <p>
/// The <c>docker search</c> command searches Docker Hub for images.
/// </p>
/// <br/><a href="https://docs.docker.com/reference/cli/docker/search">Docker CLI command</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="Filters">Filter the output based on the conditions provided.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Term">The term to search for.</param>
/// <param name="Format">Pretty-print the search results using a Go template.</param>
/// <param name="Limit">The maximum number of search results.</param>
/// <param name="NoTrunc">Don't truncate the output.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record DockerSearch(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    IEnumerable<string> Filters,
    string Term = "",
    string Format = "",
    int? Limit = null,
    bool? NoTrunc = null,
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public DockerSearch(params string[] args)
        : this(args, [], [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public DockerSearch()
        : this([], [], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("search");
        cmd = cmd.AddArgs(Filters.ToArgs("--filter", ""));
        cmd = cmd.AddArgs(Format.ToArgs("--format", ""));
        cmd = cmd.AddArgs(Limit.ToArgs("--limit", ""));
        cmd = cmd.AddBooleanArgs(
            ("--no-trunc", NoTrunc)
        );
        cmd = cmd.AddNotEmptyArgs(Term.ToArg());

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "docker" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Searches Docker Hub for images.", ShortName, "search", Term.ToArg());
}

/// <summary>
/// Shows the Docker disk usage.
/// <p>
/// The <c>docker system df</c> command shows the amount of disk space used by images, containers and volumes.
/// </p>
/// <br/><a href="https://docs.docker.com/reference/cli/docker/system/df">Docker CLI command</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Format">Format the output using a custom template: <c>table</c> (the default), <c>json</c>, <c>TEMPLATE</c> or <c>table TEMPLATE</c>. Refer to <a href="https://docs.docker.com/go/formatting/">formatting the output</a> for details.</param>
/// <param name="Verbose">Show detailed information on the space usage.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record DockerSystemDf(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    string Format = "",
    bool? Verbose = null,
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public DockerSystemDf(params string[] args)
        : this(args, [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public DockerSystemDf()
        : this([], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("system", "df");
        cmd = cmd.AddArgs(Format.ToArgs("--format", ""));
        cmd = cmd.AddBooleanArgs(
            ("--verbose", Verbose)
        );

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "docker" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Shows the Docker disk usage.", ShortName, "system", "df");
}

/// <summary>
/// Removes the unused data.
/// <p>
/// The <c>docker system prune</c> command removes the stopped containers, unused networks, dangling images and unused build cache.
/// </p>
/// <br/><a href="https://docs.docker.com/reference/cli/docker/system/prune">Docker CLI command</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="Filters">Provide the filter values, for example <c>label=&lt;key&gt;=&lt;value&gt;</c>.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="All">Remove all the unused images, not just the dangling ones.</param>
/// <param name="Force">Do not prompt for confirmation.</param>
/// <param name="Volumes">Prune the anonymous volumes.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record DockerSystemPrune(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    IEnumerable<string> Filters,
    bool? All = null,
    bool? Force = null,
    bool? Volumes = null,
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public DockerSystemPrune(params string[] args)
        : this(args, [], [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public DockerSystemPrune()
        : this([], [], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("system", "prune");
        cmd = cmd.AddArgs(Filters.ToArgs("--filter", ""));
        cmd = cmd.AddBooleanArgs(
            ("--all", All),
            ("--force", Force),
            ("--volumes", Volumes)
        );

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "docker" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Removes the unused data.", ShortName, "system", "prune");
}

/// <summary>
/// Gets the real-time events from the Docker server.
/// <p>
/// The <c>docker system events</c> command streams the events reported by the Docker server.
/// </p>
/// <br/><a href="https://docs.docker.com/reference/cli/docker/system/events">Docker CLI command</a><br/>
/// </summary>
/// <param name="Args">Specifies the set of command line arguments to use when starting the tool.</param>
/// <param name="Vars">Specifies the set of environment variables that apply to this process and its child processes.</param>
/// <param name="Filters">Filter the events based on the conditions provided.</param>
/// <param name="ExecutablePath">Overrides the tool executable path.</param>
/// <param name="WorkingDirectory">Specifies the working directory for the tool to be started.</param>
/// <param name="Format">Format the output using a custom template: <c>table</c> (the default), <c>json</c>, <c>TEMPLATE</c> or <c>table TEMPLATE</c>. Refer to <a href="https://docs.docker.com/go/formatting/">formatting the output</a> for details.</param>
/// <param name="Since">Show all the events created since a timestamp.</param>
/// <param name="Until">Stream the events until a timestamp.</param>
/// <param name="ShortName">Specifies a short name for this operation.</param>
[Target]
public partial record DockerSystemEvents(
    IEnumerable<string> Args,
    IEnumerable<(string name, string value)> Vars,
    IEnumerable<string> Filters,
    string Format = "",
    string Since = "",
    string Until = "",
    string ExecutablePath = "",
    string WorkingDirectory = "",
    string ShortName = "")
{
    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    /// <param name="args">Specifies the set of command line arguments to use when starting the tool.</param>
    public DockerSystemEvents(params string[] args)
        : this(args, [], [])
    {
    }

    /// <summary>
    /// Create a new instance of the command.
    /// </summary>
    public DockerSystemEvents()
        : this([], [], [])
    {
    }

    /// <inheritdoc/>
    public IStartInfo GetStartInfo(IHost host)
    {
        if (host == null) throw new ArgumentNullException(nameof(host));
        var cmd = host.CreateCommandLine(ExecutablePath)
            .AddNotEmptyArgs("system", "events");
        cmd = cmd.AddArgs(Filters.ToArgs("--filter", ""));
        cmd = cmd.AddArgs(Format.ToArgs("--format", ""));
        cmd = cmd.AddArgs(Since.ToArgs("--since", ""));
        cmd = cmd.AddArgs(Until.ToArgs("--until", ""));

        return cmd
            .WithShortName(ToString())
            .WithWorkingDirectory(WorkingDirectory)
            .WithVars(Vars.ToArray())
            .AddArgs(Args.ToArray());
    }

    /// <inheritdoc/>
    public override string ToString() => (ExecutablePath == string.Empty ? "docker" : System.IO.Path.GetFileNameWithoutExtension(ExecutablePath)).GetShortName("Gets the real-time events from the Docker server.", ShortName, "system", "events");
}
