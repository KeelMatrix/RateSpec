using System.Net;
using System.Runtime.CompilerServices;
using KeelMatrix.Telemetry;

namespace KeelMatrix.RateSpec.Validation;

internal static class OfflineTelemetry
{
    // Only the two in-memory validation hosts compile this initializer. It also runs
    // for individual tests and for direct launches outside the validation script.
    [ModuleInitializer]
    internal static void Initialize()
    {
        const string key = "KEELMATRIX_NO_TELEMETRY";
        Environment.SetEnvironmentVariable(key, "1");

        // The in-memory handlers need no network. Never forward requests through
        // the machine's proxy, even if a client tries to send unexpectedly.
        HttpClient.DefaultProxy = new WebProxy("http://127.0.0.1:0");

        var status = RepositoryTelemetry.GetEffectiveStatus(AppContext.BaseDirectory);
        if (status.IsEnabled || status.WinningSourceKind != RepositoryTelemetrySourceKind.ProcessEnvironment ||
            status.WinningVariableName != key)
        {
            throw new InvalidOperationException("The validation host could not disable telemetry.");
        }
    }
}
