using System.Diagnostics;
using System.Globalization;
using WindowsGSH.Core.Modules;
using WindowsGSH.Core.Query;
using WindowsGSH.Core.Servers;

namespace WindowsGSH.Modules.StarRupture;

public sealed class StarRuptureModule : IGameServerModule, IManifestBackedModule, IModuleExistingServerImportCapability, IModulePortCapability
{
    private ModuleManifest? _manifest;
    private string _moduleDirectory = AppContext.BaseDirectory;
    private ModuleManifest Manifest => _manifest ??= ModuleManifest.Load(Path.Combine(_moduleDirectory, "module.json"));
    public string Id => Manifest.Id;
    public string Name => Manifest.Name;
    public string Version => Manifest.Version;
    public ModuleCapabilities Capabilities => Manifest.ToCapabilities(false, false);
    public SteamInstallDefinition? SteamInstall => Manifest.ToSteamInstall();
    public ModuleRuntimeDefinition Runtime => Manifest.ToRuntime();
    public void Configure(ModuleManifest manifest, string moduleDirectory) { _manifest = manifest; _moduleDirectory = moduleDirectory; }
    public IReadOnlyList<ConfigFieldDefinition> GetConfigFields() => Manifest.ToConfigFields();
    public IReadOnlyList<ServerPortDefinition> GetPorts() => Manifest.ToPorts();
    public IReadOnlyList<ServerAddonDefinition> GetAddonDefinitions() => Manifest.ToAddons();
    public IReadOnlyList<ServerBackupTargetDefinition> GetBackupTargets() => Manifest.ToBackupTargets();
    public string GetServerName(IReadOnlyDictionary<string, object?> settings) => "StarRupture Dedicated Server";
    public ServerDisplayInfo GetDisplayInfo(ServerInstance instance) => new("0.0.0.0", Get(instance, "network.port", "7777"), "4");
    public Task<IReadOnlyDictionary<string, object?>> ReadConfigFileSettingsAsync(ServerInstance instance, CancellationToken cancellationToken) => StarRuptureSettings.ReadAsync(instance.InstallPath, cancellationToken);
    public Task WriteConfigFileSettingsAsync(ServerInstance instance, CancellationToken cancellationToken) => StarRuptureSettings.WriteAsync(instance, cancellationToken);
    public Task<InstallPlan> CreateInstallPlanAsync(ServerInstance instance, CancellationToken cancellationToken) => Task.FromResult(new InstallPlan("steamcmd", $"+force_install_dir \"{instance.InstallPath}\" +login anonymous +app_update {SteamInstall?.AppId} validate +quit", instance.InstallPath, ["The vendor currently labels this dedicated server experimental."]));
    public Task<ProcessStartInfo> CreateStartInfoAsync(ServerInstance instance, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var info = new ProcessStartInfo { FileName = Path.Combine(instance.InstallPath, Runtime.StartPath), WorkingDirectory = instance.InstallPath, UseShellExecute = false, CreateNoWindow = true, RedirectStandardInput = true, RedirectStandardOutput = true, RedirectStandardError = true };
        info.ArgumentList.Add("-Log");
        info.ArgumentList.Add($"-Port={Number(instance, "network.port", 7777)}");
        info.ArgumentList.Add("-RCWebControlDisable");
        info.ArgumentList.Add("-RCWebInterfaceDisable");
        return Task.FromResult(info);
    }
    public async Task<Process?> StartAsync(ServerInstance instance, CancellationToken cancellationToken) { if (!IsInstallValid(instance)) throw new FileNotFoundException("StarRuptureServerEOS.exe was not found."); var process = new Process { StartInfo = await CreateStartInfoAsync(instance, cancellationToken), EnableRaisingEvents = true }; process.Start(); return process; }
    public async Task StopAsync(ServerInstance instance, CancellationToken cancellationToken) { foreach (var process in ServerProcessLocator.FindProcesses(this, instance.InstallPath)) using (process) { if (process.HasExited) continue; process.CloseMainWindow(); await Task.Delay(5000, cancellationToken); if (!process.HasExited) { process.Kill(true); await process.WaitForExitAsync(cancellationToken); } } }
    public bool IsInstallValid(ServerInstance instance) => File.Exists(Path.Combine(instance.InstallPath, Runtime.StartPath));
    public string? GetConsoleLogPath(ServerInstance instance) => Path.Combine(instance.InstallPath, "StarRupture", "Saved", "Logs");
    public Task<QueryResult> QueryAsync(ServerInstance instance, CancellationToken cancellationToken) => Task.FromResult(new QueryResult(ModuleServerStatus.Unknown, Message: "WindowsGSH uses process status for StarRupture."));
    public Task<string> ExecuteRconCommandAsync(ServerInstance instance, string command, CancellationToken cancellationToken) => throw new NotSupportedException();
    public Task<IReadOnlyList<Process>> StartAddonProcessesAsync(ServerInstance instance, CancellationToken cancellationToken) => Task.FromResult<IReadOnlyList<Process>>([]);
    public ServerAddonStatus GetAddonStatus(ServerInstance instance, string addonId) => new(addonId, false, false, "Unknown addon");
    public Task InstallAddonAsync(ServerInstance instance, string addonId, CancellationToken cancellationToken) => throw new NotSupportedException();
    public Task RemoveAddonAsync(ServerInstance instance, string addonId, CancellationToken cancellationToken) => throw new NotSupportedException();
    public bool CanImport(string path) { try { return File.Exists(Path.Combine(Resolve(path), Runtime.StartPath)); } catch { return false; } }
    public async Task<ModuleExistingServerImportProbe> PreviewImportAsync(string path, CancellationToken cancellationToken) { var selected = Path.GetFullPath(path); var install = Resolve(selected); if (!File.Exists(Path.Combine(install, Runtime.StartPath))) throw new InvalidDataException("StarRuptureServerEOS.exe was not found."); var settings=await StarRuptureSettings.ReadAsync(install,cancellationToken);var name=settings.TryGetValue("server.sessionName",out var configured)&&configured is not null?configured.ToString()!:Path.GetFileName(selected);return new ModuleExistingServerImportProbe(name, install, settings, ["Vendor settings and saves remain in their existing locations."]); }
    private string Resolve(string path) { var selected = Path.GetFullPath(path); if (File.Exists(Path.Combine(selected, Runtime.StartPath))) return selected; var serverFiles = Path.Combine(selected, "serverfiles"); return File.Exists(Path.Combine(serverFiles, Runtime.StartPath)) ? serverFiles : selected; }
    private static int Number(ServerInstance instance, string key, int fallback) => int.TryParse(Get(instance, key, fallback.ToString(CultureInfo.InvariantCulture)), out var value) && value is >= 1 and <= 65535 ? value : fallback;
    private static string Get(ServerInstance instance, string key, string fallback) => instance.Settings.TryGetValue(key, out var value) && value is not null ? value.ToString()!.Trim() : fallback;
}
