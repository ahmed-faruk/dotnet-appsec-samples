# Open Redirects in ASP.NET Core Minimal APIs: Why StartsWith("/") Fails Review

- **Slug:** `open-redirect-minimal-api`
- **devto_article_id:** `5417989`
- **status:** `draft`

## Running the Differential Test (.NET 10)

```bash
# Expected: FAIL (proves the vulnerability)
dotnet test SecurityTests/SecurityTests.csproj -p:TargetVariant=Vulnerable

# Expected: PASS (proves the fix blocks the attack vector)
dotnet test SecurityTests/SecurityTests.csproj -p:TargetVariant=Secure
```

> **Warning:** `Vulnerable/` is intentionally insecure for educational demonstration. Never copy it into production.
