# Security Policy

## Educational Purpose & Intentionally Vulnerable Code

This repository (`dotnet-appsec-samples`) contains **intentionally vulnerable .NET / ASP.NET Core code samples** alongside their hardened fixes and defensive differential xUnit tests (`Vulnerable/`, `Secure/`, `SecurityTests/`).

- **Do NOT deploy any code under `Vulnerable/` to production.**
- Dependabot vulnerability alerts and automated security update PRs are intentionally disabled because specific vulnerable package versions may be pinned inside `Vulnerable/` samples for educational verification.

## Reporting Abuse or Issues

If you discover an unintended security issue in the `Secure/` implementations, or need to report abuse related to this repository, please open a private security report via GitHub Security Advisories:

- https://github.com/ahmed-faruk/dotnet-appsec-samples/security/advisories/new

Or contact the repository owner via GitHub (`@ahmed-faruk`).
