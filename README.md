# .NET AppSec Samples

Educational .NET 10 / .NET 11 application security samples pairing realistic **Vulnerable** implementations with hardened **Secure** fixes and differential **xUnit** tests (`ExploitTests`).

> **Warning:** Every `topics/{slug}/Vulnerable/` project is intentionally insecure for educational demonstration. Never copy vulnerable code into production.

## Samples Index

<!-- SAMPLES_INDEX_START -->
| Topic | Slug | Status | dev.to ID |
| --- | --- | --- | --- |
| [Argument Injection in .NET CLI Wrappers: Missing Option Terminator Before Positional Arguments](topics/cliinvoke-argument-injection/README.md) | `cliinvoke-argument-injection` | `live` | `5353379` |
| [CORS With Credentials: Fixing SetIsOriginAllowed(_ => true) in ASP.NET Core](topics/cors-credentials-setisoriginallowed/README.md) | `cors-credentials-setisoriginallowed` | `draft` | `5353243` |
| [Open Redirects in ASP.NET Core Minimal APIs: Why StartsWith("/") Fails Review](topics/open-redirect-minimal-api/README.md) | `open-redirect-minimal-api` | `draft` | `5417989` |
| [Roslyn FromSqlRaw Pre-Filter + Microsoft.Extensions.AI: Stop Trusting Model SAFE Verdicts](topics/roslyn-prefilter-llm-triage/README.md) | `roslyn-prefilter-llm-triage` | `draft` | `pending` |
| [Zip Slip in .NET Archive Extraction: Why Path.Combine With ZipArchiveEntry.FullName Fails (CWE-22)](topics/zip-slip-archive-extraction/README.md) | `zip-slip-archive-extraction` | `draft` | `5418073` |
<!-- SAMPLES_INDEX_END -->
