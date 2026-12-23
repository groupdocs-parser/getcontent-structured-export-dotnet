// Topic: Extract structured document content with GetContent
// as JSON, XML, Markdown and DocLang.
// Uses GroupDocs.Parser for .NET 26.12:
// GetContent(ContentOptions) and GetContent(pageIndex, ContentOptions).

using GroupDocs.Parser;
using GroupDocs.Parser.Options;

namespace Demo.ExtractDocumentContent;

internal static class Program
{
    private const string DocsFolder = "documents";
    private const string ResultFolder = "Result";

    private static readonly string SourceDocx = Path.Combine(DocsFolder, "sample.docx");
    private static readonly string SourcePdf = Path.Combine(DocsFolder, "sample.pdf");
    private static readonly string SourceXlsx = Path.Combine(DocsFolder, "sample.xlsx");

    private static int Main()
    {
        Directory.CreateDirectory(DocsFolder);
        Directory.CreateDirectory(ResultFolder);
        ApplyLicense();

        if (!File.Exists(SourceDocx))
        {
            Console.Error.WriteLine(
                "Missing source document: " + Path.GetFullPath(SourceDocx));
            return 1;
        }

        string infoPath = Path.Combine(ResultFolder, "document-info.txt");
        GetDocumentInfo(SourceDocx, infoPath);
        Console.WriteLine($"Document info: {Path.GetFullPath(infoPath)}");

        int jsonBytes = ExtractContentAsJson(
            SourceDocx, Path.Combine(ResultFolder, "sample.json"));
        int xmlBytes = ExtractContentAsXml(
            SourceDocx, Path.Combine(ResultFolder, "sample.xml"));
        int markdownBytes = ExtractContentAsMarkdown(
            SourceDocx, Path.Combine(ResultFolder, "sample.md"));
        int docLangBytes = ExtractContentAsDocLang(
            SourceDocx, Path.Combine(ResultFolder, "sample.dclg"));

        Console.WriteLine($"JSON bytes: {jsonBytes}");
        Console.WriteLine($"XML bytes: {xmlBytes}");
        Console.WriteLine($"Markdown bytes: {markdownBytes}");
        Console.WriteLine($"DocLang bytes: {docLangBytes}");

        if (File.Exists(SourcePdf))
        {
            int boxedBytes = ExtractDocLangWithBoundingBoxes(
                SourcePdf, Path.Combine(ResultFolder, "sample-pdf-boxes.dclg"));
            int pageBytes = ExtractPageContentAsDocLang(
                SourcePdf, 0, Path.Combine(ResultFolder, "sample-pdf-page0.dclg"));
            Console.WriteLine($"PDF DocLang with boxes bytes: {boxedBytes}");
            Console.WriteLine($"PDF page 0 DocLang bytes: {pageBytes}");
        }

        if (File.Exists(SourceXlsx))
        {
            int tableBytes = ExtractContentAsJson(
                SourceXlsx, Path.Combine(ResultFolder, "sample-xlsx.json"));
            Console.WriteLine($"XLSX JSON bytes: {tableBytes}");
        }

        return docLangBytes > 0 ? 0 : 2;
    }

    private static void ApplyLicense()
    {
        // Point this at your .lic file to remove evaluation limits.
        // Get a free temporary licence: https://purchase.groupdocs.com/temporary-license
        const string licensePath = "REPLACE_WITH_YOUR_LICENSE_PATH";
        if (File.Exists(licensePath))
        {
            new License().SetLicense(licensePath);
            Console.WriteLine("[license] applied");
        }
        else
        {
            Console.WriteLine("[license] no licence set - running in evaluation mode");
        }
    }

    /// <summary>
    /// Writes file type, page count and size for a source document.
    /// </summary>
    /// <remarks>
    /// Calls <see cref="Parser.GetDocumentInfo"/> before GetContent so the
    /// sample can confirm the file opened and report how many pages it has.
    /// </remarks>
    private static void GetDocumentInfo(string sourcePath, string outputPath)
    {
        using var parser = new Parser(sourcePath);
        var info = parser.GetDocumentInfo();

        File.WriteAllLines(outputPath, new[]
        {
            $"Source: {Path.GetFileName(sourcePath)}",
            $"File type: {info?.FileType}",
            $"Pages: {info?.PageCount}",
            $"Size: {info?.Size} bytes"
        });
    }

    /// <summary>
    /// Extracts the whole document as JSON structured content.
    /// </summary>
    /// <remarks>
    /// Calls <c>GetContent</c> with <see cref="ContentFormat.Json"/>. The
    /// stream holds blocks such as headings, paragraphs and tables. Returns
    /// the number of bytes written, or 0 when extraction is not supported.
    /// </remarks>
    private static int ExtractContentAsJson(string sourcePath, string outputPath)
    {
        using var parser = new Parser(sourcePath);
        using Stream? stream = parser.GetContent(
            new ContentOptions(ContentFormat.Json));
        return SaveContentStream(stream, outputPath);
    }

    /// <summary>
    /// Extracts the whole document as XML structured content.
    /// </summary>
    /// <remarks>
    /// Calls <c>GetContent</c> with <see cref="ContentFormat.Xml"/>. The
    /// public API returns a stream; this method copies those bytes to disk
    /// without re-encoding. Returns 0 when extraction is not supported.
    /// </remarks>
    private static int ExtractContentAsXml(string sourcePath, string outputPath)
    {
        using var parser = new Parser(sourcePath);
        using Stream? stream = parser.GetContent(
            new ContentOptions(ContentFormat.Xml));
        return SaveContentStream(stream, outputPath);
    }

    /// <summary>
    /// Extracts the whole document as Markdown via GetContent.
    /// </summary>
    /// <remarks>
    /// Calls <c>GetContent</c> with <see cref="ContentFormat.Markdown"/>.
    /// This is the structured-content API that also writes JSON, XML and
    /// DocLang through the same GetContent method.
    /// </remarks>
    private static int ExtractContentAsMarkdown(string sourcePath, string outputPath)
    {
        using var parser = new Parser(sourcePath);
        using Stream? stream = parser.GetContent(
            new ContentOptions(ContentFormat.Markdown));
        return SaveContentStream(stream, outputPath);
    }

    /// <summary>
    /// Extracts the whole document as DocLang markup.
    /// </summary>
    /// <remarks>
    /// Calls <c>GetContent</c> with <see cref="ContentFormat.DocLang"/>.
    /// DocLang is an XML description of headings, text, tables and other
    /// document elements intended for language-model and RAG pipelines.
    /// </remarks>
    private static int ExtractContentAsDocLang(string sourcePath, string outputPath)
    {
        using var parser = new Parser(sourcePath);
        using Stream? stream = parser.GetContent(
            new ContentOptions(ContentFormat.DocLang));
        return SaveContentStream(stream, outputPath);
    }

    /// <summary>
    /// Extracts DocLang and includes element bounding boxes.
    /// </summary>
    /// <remarks>
    /// Uses the public constructor
    /// <c>ContentOptions(ContentFormat.DocLang, true)</c> so the markup can
    /// carry location values from the page layout.
    /// </remarks>
    private static int ExtractDocLangWithBoundingBoxes(
        string sourcePath, string outputPath)
    {
        using var parser = new Parser(sourcePath);
        using Stream? stream = parser.GetContent(
            new ContentOptions(ContentFormat.DocLang, true));
        return SaveContentStream(stream, outputPath);
    }

    /// <summary>
    /// Extracts one document page as DocLang markup.
    /// </summary>
    /// <remarks>
    /// Calls <c>GetContent(pageIndex, options)</c> with a zero-based page
    /// index, matching the public overload for page-level extraction.
    /// </remarks>
    private static int ExtractPageContentAsDocLang(
        string sourcePath, int pageIndex, string outputPath)
    {
        using var parser = new Parser(sourcePath);
        using Stream? stream = parser.GetContent(
            pageIndex, new ContentOptions(ContentFormat.DocLang));
        return SaveContentStream(stream, outputPath);
    }

    private static int SaveContentStream(Stream? stream, string outputPath)
    {
        if (stream == null)
        {
            return 0;
        }

        using var output = File.Create(outputPath);
        stream.CopyTo(output);
        return (int)output.Length;
    }
}
