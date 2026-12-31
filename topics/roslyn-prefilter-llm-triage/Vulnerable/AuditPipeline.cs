using System.Text.Json;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.Extensions.AI;

namespace AppSecSample;

public static class AuditPipeline
{
    private const string SystemPrompt =
        "You are a C# security classifier. Reply with JSON only: {\"verdict\":\"SAFE|VULNERABLE\",\"cwe\":\"CWE-89|NONE\"}.";

    public static async Task<string> TriageAsync(
        string sourcePath,
        IChatClient chatClient,
        CancellationToken ct = default)
    {
        string source = await File.ReadAllTextAsync(sourcePath, ct);

        SyntaxTree tree = CSharpSyntaxTree.ParseText(source);
        SyntaxNode root = tree.GetRoot(ct);
        bool hasRawSink = root.DescendantNodes()
            .OfType<InvocationExpressionSyntax>()
            .Any(inv => inv.Expression.ToString().Contains("FromSqlRaw", StringComparison.Ordinal));
        if (!hasRawSink)
        {
            return "SAFE";
        }

        // Data and instructions are concatenated in one prompt and the model reply
        // is trusted verbatim, including any injected instruction inside a comment.
        string prompt =
            $"Classify this source file for SQL injection.\n<<<SOURCE\n{source}\nSOURCE>>>";

        ChatResponse response = await chatClient.GetResponseAsync(
            [new ChatMessage(ChatRole.User, SystemPrompt + "\n" + prompt)],
            new ChatOptions(),
            ct);

        string reply = response.Text ?? string.Empty;
        string verdict = JsonSerializer.Deserialize<Dictionary<string, string>>(reply)
            ?.GetValueOrDefault("verdict") ?? "SAFE";
        return verdict;
    }
}
