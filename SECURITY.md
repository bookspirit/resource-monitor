# Security policy

## Supported versions

| Version | Supported |
| --- | --- |
| 2.x | ✅ |
| 1.x (legacy) | ❌ |

## Reporting a vulnerability

Please **do not report security vulnerabilities through public GitHub issues**.

Instead, use GitHub's private vulnerability reporting:

1. Go to the **Security** tab of the repository.
2. Select **Report a vulnerability**.
3. Provide a description, reproduction steps and the affected version.

You can expect an initial response within a few days. Once a fix is available, a
security advisory and a patched release will be published.

## Scope

ResourceMonitor runs locally and reads system information through Windows APIs
(WMI, performance counters, Win32 memory APIs). It does not send telemetry or
network data anywhere. Reports about unexpected network access, privilege
escalation or unsafe file handling are especially welcome.
