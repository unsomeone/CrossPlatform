using System.Runtime.InteropServices;

namespace Core;

public sealed record EnvironmentSnapshot(
    string OSDescription,
    string OSEnvironment,
    string ProcessArchitecture,
    string ClrVersion,
    string Runtime,
    string BaseDirectory,
    string CurrentDirectory);

public static class EnvironmentInfo
{
    public static EnvironmentSnapshot Collect() => new(
        RuntimeInformation.OSDescription,
        Environment.OSVersion.ToString(),
        RuntimeInformation.ProcessArchitecture.ToString(),
        Environment.Version.ToString(),
        RuntimeInformation.FrameworkDescription,
        AppContext.BaseDirectory,
        Environment.CurrentDirectory);
}
