# Zip Slip in .NET Archive Extraction: Why Path.Combine With ZipArchiveEntry.FullName Fails (CWE-22)

- **Slug:** `zip-slip-archive-extraction`
- **devto_article_id:** `pending`
- **status:** `draft`

## Running the Differential Test (.NET 10)

```bash
# Expected: FAIL (proves the vulnerability)
dotnet test SecurityTests/SecurityTests.csproj -p:TargetVariant=Vulnerable

# Expected: PASS (proves the fix blocks the attack vector)
dotnet test SecurityTests/SecurityTests.csproj -p:TargetVariant=Secure
```

> **Warning:** `Vulnerable/` is intentionally insecure for educational demonstration. Never copy it into production.
