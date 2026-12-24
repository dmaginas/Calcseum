#:package Markdig@1.8.0
#:property PublishAot=false

// Turns a Markdown file into one HTML file for printing. scripts/package.ps1 makes the PDF file of the guide from it.
// Usage: dotnet run --file scripts/guide-to-html.cs -- <file.md> <file.html>
using System.Net;
using Markdig;

var markdown = File.ReadAllText(args[0]);
var title = markdown.Split('\n').First(line => line.StartsWith("# ")).TrimStart('#').Trim();
var content = Markdown.ToHtml(markdown, new MarkdownPipelineBuilder().UsePipeTables().UseAutoIdentifiers(
    Markdig.Extensions.AutoIdentifiers.AutoIdentifierOptions.GitHub).Build());

// Long lines wrap, so nothing is cut off at the edge of a page.
const string Styles = """
    @page { size: A4; margin: 18mm 16mm; }
    body { font: 10.5pt/1.45 "Segoe UI", sans-serif; color: #1a1a1a; }
    h1, h2, h3 { line-height: 1.2; break-after: avoid; }
    h2 { margin-top: 1.8em; padding-bottom: 0.2em; border-bottom: 1px solid #bbb; }
    a { color: #0b57a4; text-decoration: none; }
    code { font: 0.9em Consolas, monospace; background: #f1f1f1; overflow-wrap: anywhere; }
    pre { padding: 8px 10px; background: #f6f6f6; border: 1px solid #ddd; }
    pre code { font-size: 8pt; line-height: 1.35; background: none; white-space: pre-wrap; }
    td:first-child code { white-space: nowrap; }
    p:has(+ pre) { break-after: avoid; }
    p, li { orphans: 2; widows: 2; }
    table { width: 100%; border-collapse: collapse; font-size: 9.5pt; }
    thead { display: table-header-group; }
    tr { break-inside: avoid; }
    th, td { padding: 4px 7px; border: 1px solid #bbb; text-align: left; vertical-align: top; }
    th { background: #eee; }
    """;

File.WriteAllText(args[1], $"""
    <!DOCTYPE html>
    <html lang="en">
    <head><meta charset="utf-8"><title>{WebUtility.HtmlEncode(title)}</title><style>{Styles}</style></head>
    <body>{content}</body>
    </html>
    """);
