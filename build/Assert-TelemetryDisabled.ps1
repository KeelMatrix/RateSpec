# Check the effective process environment, including job and step overrides.
$keys = [Environment]::GetEnvironmentVariables().Keys
if ($keys -cnotcontains 'KEELMATRIX_NO_TELEMETRY' -or $keys -contains 'KEELMATRIX_TELEMETRY' -or
    -not [string]::Equals($env:KEELMATRIX_NO_TELEMETRY, '1', [StringComparison]::Ordinal)) {
    throw 'Expected KEELMATRIX_NO_TELEMETRY=1. KEELMATRIX_TELEMETRY is unsupported.'
}
