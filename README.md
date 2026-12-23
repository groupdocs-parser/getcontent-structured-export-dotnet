# GetContent Structured Document Export

[![Product Page](https://img.shields.io/badge/Product%20Page-2865E0?style=for-the-badge&logo=appveyor&logoColor=white)](https://github.com/groupdocs-parser/GroupDocs.Parser-Docs)
[![Docs](https://img.shields.io/badge/Docs-2865E0?style=for-the-badge&logo=Hugo&logoColor=white)](https://docs.groupdocs.com/parser/net/)
[![Blog](https://img.shields.io/badge/Blog-2865E0?style=for-the-badge&logo=WordPress&logoColor=white)](https://blog.groupdocs.com/categories/groupdocs.parser-product-family/)
[![Free Support](https://img.shields.io/badge/Free%20Support-2865E0?style=for-the-badge&logo=Discourse&logoColor=white)](https://forum.groupdocs.com/c/parser/17)
[![Temporary License](https://img.shields.io/badge/Temporary%20License-2865E0?style=for-the-badge&logo=rocket&logoColor=white)](https://purchase.groupdocs.com/temp-license/100308)

## Overview

`getcontent-structured-export-dotnet` is a runnable .NET 8 demo that extracts structured document content with GroupDocs.Parser `GetContent` and writes JSON, XML, Markdown, or DocLang streams to disk. The sample reads `documents/sample.docx`, `documents/sample.pdf`, and `documents/sample.xlsx`, records `GetDocumentInfo` facts first, then copies each `GetContent` stream without re-encoding. Designed for C# developers who need block-level headings, lists, and tables instead of a single undifferentiated text dump.

## Technology Stack

- **Platform**: .NET 8.0
- **Product**: GroupDocs.Parser 26.12.0
- **Language**: C#
- **Framework**: .NET SDK-style console project (`ExtractDocumentContent.csproj`)
- **Sample inputs**: DOCX (15214 bytes), PDF (150567 bytes), XLSX (14805 bytes)

## Problem Statement

Search and ingest jobs often receive one giant string per file. `GetText` returns a `TextReader` of characters, and `GetFormattedText` can emit Markdown, HTML, or plain text ([formatted text docs](https://docs.groupdocs.com/parser/net/extract-formatted-text-from-document/)). Neither surface is the 26.12 `GetContent` contract: a `Stream` of structured blocks, requested with `ContentOptions` and `ContentFormat`, for the whole document or one page.

I kept hitting that gap when a 2-page `sample.docx` had to feed both a JSON store and a DocLang ingest path. The older `GetStructure` page returns a different XML tree (`document` / `section` / `p`) and does not offer DocLang, page-level streams, or bounding-box flags.

GroupDocs.Parser 26.12 adds `Parser.GetContent(ContentOptions)` and `Parser.GetContent(int pageIndex, ContentOptions)`. Both return a `Stream`, or `null` when content extraction is not supported ([GetContent API](https://reference.groupdocs.com/parser/net/groupdocs.parser/parser/getcontent/)).

## Solution Overview

GroupDocs.Parser addresses these challenges through one `Parser` instance per source path plus a `ContentOptions` object. Key technical features include:

- **Document facts first**: `GetDocumentInfo` reports file type, page count, and size. The bundled DOCX reports 2 pages and 15214 bytes.
- **Four ContentFormat values**: `Json`, `Xml`, `DocLang`, and `Markdown` ([ContentFormat reference](https://reference.groupdocs.com/parser/net/groupdocs.parser.options/contentformat/)).
- **Page overload**: `GetContent(pageIndex, options)` with a zero-based index. The sample extracts PDF page 0 as DocLang.
- **Bounding boxes**: `ContentOptions(ContentFormat.DocLang, true)` asks for `location` values. The sample runs this on `sample.pdf`.
- **Byte-preserving save**: the stream is copied to disk as returned. JSON uses UTF-8; the XML sample starts with `utf-16`.

## When should I call GetContent instead of GetText?

Call `GetContent` when a consumer needs headings, lists, tables, and block types as JSON, XML, Markdown, or DocLang rather than one plain string. GroupDocs.Parser 26.12 returns a `Stream` for the whole file or one zero-based page, and `ContentOptions` can request bounding boxes. Prefer `GetText` when you only need a `TextReader` of characters. On `sample.docx`, `GetDocumentInfo` reports 2 pages and 15214 bytes before any `GetContent` call.

## Prerequisites

Before running these examples, ensure you have:

- **Runtime** - .NET 8 SDK
- **Package** - GroupDocs.Parser 26.12.0 (referenced in `ExtractDocumentContent.csproj`)
- **License (optional)** - point `REPLACE_WITH_YOUR_LICENSE_PATH` at a valid `.lic`, or request a [temporary license](https://purchase.groupdocs.com/temp-license/100308)
- **Sample input** - `documents/sample.docx`, `documents/sample.pdf`, and `documents/sample.xlsx` ship with the repo

## Getting Started

### Installation

**Using Package Manager:**

```bash
dotnet add package GroupDocs.Parser --version 26.12.0
```

**Manual Installation:**

Open `ExtractDocumentContent.csproj` and keep the `PackageReference` for `GroupDocs.Parser` Version `26.12.0`. Restore with `dotnet restore`.

### Configuration

1. Place sample files under `documents/` (the repo already includes DOCX, PDF, and XLSX samples).
2. Optionally set `REPLACE_WITH_YOUR_LICENSE_PATH` to your `.lic` file.
3. Run `dotnet run` - the app writes `Result/document-info.txt` plus JSON, XML, Markdown, and DocLang files.

## Repository Structure

```
getcontent-structured-export-dotnet/
|
+-- .gitignore
+-- ExtractDocumentContent.csproj
+-- Program.cs
+-- documents/
|   +-- sample.docx
|   +-- sample.pdf
|   +-- sample.xlsx
+-- Result/
    +-- document-info.txt
    +-- sample-pdf-boxes.dclg
    +-- sample-pdf-page0.dclg
    +-- sample-xlsx.json
    +-- sample.dclg
    +-- sample.json
    +-- sample.md
    +-- sample.xml
```

### File Descriptions

- **.gitignore** - Ignores `bin/`, `obj/`, and generated `Result/`
- **ExtractDocumentContent.csproj** - .NET 8 project with GroupDocs.Parser 26.12.0
- **Program.cs** - Console entry point and seven documented extract methods
- **documents/** - Folder that holds the three sample source files
- **documents/sample.docx** - Word file used for info, JSON, XML, Markdown, and DocLang
- **documents/sample.pdf** - PDF used for bounding-box DocLang and page 0 DocLang
- **documents/sample.xlsx** - Spreadsheet used for JSON table content
- **Result/** - Folder that holds generated extract files from a sample run
- **Result/document-info.txt** - File type, page count, and size for `sample.docx`
- **Result/sample-pdf-boxes.dclg** - PDF DocLang markup with `location` values (8714 bytes)
- **Result/sample-pdf-page0.dclg** - PDF page 0 DocLang extract (2584 bytes)
- **Result/sample-xlsx.json** - Spreadsheet JSON content (4263 bytes)
- **Result/sample.dclg** - Whole-document DocLang from `sample.docx` (1947 bytes)
- **Result/sample.json** - Whole-document JSON from `sample.docx` (19669 bytes)
- **Result/sample.md** - Whole-document Markdown from `sample.docx` (1571 bytes)
- **Result/sample.xml** - Whole-document XML from `sample.docx` (15336 bytes)

## Code Implementation

### Implementation: Writes file type, page count and size for a source document.

`GetDocumentInfo` runs before any `GetContent` call so the host can confirm the file opened and record how many pages it has. On `sample.docx` the method writes Microsoft Word Open XML Document, 2 pages, and 15214 bytes. Those three facts are cheap compared with a full structured extract, and they tell a batch job whether page 0 exists for the later DocLang page call.

```csharp
        using var parser = new Parser(sourcePath);
        var info = parser.GetDocumentInfo();

        File.WriteAllLines(outputPath, new[]
        {
            $"Source: {Path.GetFileName(sourcePath)}",
            $"File type: {info?.FileType}",
            $"Pages: {info?.PageCount}",
            $"Size: {info?.Size} bytes"
        });
```

#### Technical Details

The method opens one `Parser`, reads `IDocumentInfo`, and writes four lines to `outputPath`. `FileType`, `PageCount`, and `Size` match the [Get document info](https://docs.groupdocs.com/parser/net/get-document-info/) page.

**Key Components:**
- `Parser`: Opens the source document
- `GetDocumentInfo`: Returns file type, page count, and size
- `IDocumentInfo`: Supplies `FileType`, `PageCount`, and `Size`

**Parameters:**
- `sourcePath`: Path to the document to inspect
- `outputPath`: Text file that receives the four info lines

**Output:** `Result/document-info.txt` (102 bytes in the sample run).

---

### Implementation: Extracts the whole document as JSON structured content.

JSON is the format to use when a service wants typed blocks. `GetContent` with `ContentFormat.Json` returns a stream whose `blocks` array holds headings, paragraphs, lists, and tables, each with a `type` and `source`. The sample copies that stream to `sample.json` (19669 bytes) and returns the byte count, or 0 when the stream is null.

```csharp
        using var parser = new Parser(sourcePath);
        using Stream? stream = parser.GetContent(
            new ContentOptions(ContentFormat.Json));
        return SaveContentStream(stream, outputPath);
```

#### Technical Details

`new ContentOptions(ContentFormat.Json)` is the public constructor used in the [GetContent JSON example](https://reference.groupdocs.com/parser/net/groupdocs.parser/parser/getcontent/). A null stream means content extraction is not supported for that file.

**Key Components:**
- `GetContent`: Returns the structured stream
- `ContentOptions`: Carries the requested format
- `ContentFormat.Json`: Selects JSON block output

**Parameters:**
- `sourcePath`: Document to extract
- `outputPath`: Destination JSON path

**Output:** UTF-8 JSON with a `blocks` array. First block on `sample.docx` is heading `Lorem`.

---

### Implementation: Extracts the whole document as XML structured content.

XML is the same structured-content idea in a different wire format. `ContentFormat.Xml` asks `GetContent` for an XML document of `block` elements. The sample copies the stream bytes as returned; the written `sample.xml` starts with `encoding="utf-16"` and contains 15336 bytes.

```csharp
        using var parser = new Parser(sourcePath);
        using Stream? stream = parser.GetContent(
            new ContentOptions(ContentFormat.Xml));
        return SaveContentStream(stream, outputPath);
```

#### Technical Details

Do not re-encode the stream before writing. A consumer that assumes UTF-8 for every format will misread this XML file. The root is `document` with a `blocks` child, which is a different tree from the older `GetStructure` XML.

**Key Components:**
- `ContentFormat.Xml`: Selects XML block output
- `GetContent`: Returns the XML stream
- `SaveContentStream`: Copies bytes and returns length

**Parameters:**
- `sourcePath`: Document to extract
- `outputPath`: Destination XML path

**Output:** `Result/sample.xml` with heading, paragraph, list, and table blocks.

---

### Implementation: Extracts the whole document as Markdown via GetContent.

Markdown from `GetContent` is not the same call as `GetFormattedText(FormattedTextMode.Markdown)`. Here the format is `ContentFormat.Markdown` on `ContentOptions`, and the return type is still a `Stream`. The sample writes `sample.md` (1571 bytes) with heading `# Lorem`, numbered and bullet lists, and a pipe table.

```csharp
        using var parser = new Parser(sourcePath);
        using Stream? stream = parser.GetContent(
            new ContentOptions(ContentFormat.Markdown));
        return SaveContentStream(stream, outputPath);
```

#### Technical Details

Use this path when the ingest job already standardized on `GetContent` and still needs Markdown for a preview or a search index. The [Markdown docs page](https://docs.groupdocs.com/parser/net/markdown/) describes the older `GetFormattedText` route; this sample uses the 26.12 structured-content API.

**Key Components:**
- `ContentFormat.Markdown`: Selects Markdown output
- `GetContent`: Returns the Markdown stream

**Parameters:**
- `sourcePath`: Document to extract
- `outputPath`: Destination Markdown path

**Output:** `Result/sample.md` starting with `# Document` then `## Lorem`.

---

### Implementation: Extracts the whole document as DocLang markup.

DocLang is an XML description of headings, text, tables, and other document elements. `ContentFormat.DocLang` writes a `<doclang version="0.10">` root. On `sample.docx` the whole-document file is 1947 bytes and includes `<heading>`, `<text>`, `<list>`, and `<table>` tags. This is the format GroupDocs.Parser 26.12 adds alongside JSON, XML, and Markdown ([26.12 release notes](https://releases.groupdocs.com/parser/net/release-notes/2026/groupdocs-parser-for-net-26-12-release-notes/)).

```csharp
        using var parser = new Parser(sourcePath);
        using Stream? stream = parser.GetContent(
            new ContentOptions(ContentFormat.DocLang));
        return SaveContentStream(stream, outputPath);
```

#### Technical Details

Keep DocLang as `.dclg` so ingest jobs can distinguish it from the generic XML block dump. The sample uses that extension for whole-document, boxed PDF, and page-0 outputs.

**Key Components:**
- `ContentFormat.DocLang`: Selects DocLang markup
- `GetContent`: Returns the DocLang stream

**Parameters:**
- `sourcePath`: Document to extract
- `outputPath`: Destination `.dclg` path

**Output:** `Result/sample.dclg` with `<doclang version="0.10">`.

---

### Implementation: Extracts DocLang and includes element bounding boxes.

The public constructor `ContentOptions(ContentFormat.DocLang, true)` sets `IncludeBoundingBoxes`. On `sample.pdf` the first `GetContent` call already writes `<location value="..."/>` tags for heading and text spans. The boxed PDF file is 8714 bytes. The sample does not request boxes on the DOCX path; PDF is the file that showed locations on the first call in this evaluation run.

```csharp
        using var parser = new Parser(sourcePath);
        using Stream? stream = parser.GetContent(
            new ContentOptions(ContentFormat.DocLang, true));
        return SaveContentStream(stream, outputPath);
```

#### Technical Details

`IncludeBoundingBoxes` defaults to `false` ([ContentOptions reference](https://reference.groupdocs.com/parser/net/groupdocs.parser.options/contentoptions/)). Pass `true` only when a layout overlay or page-coordinate consumer needs the four location values per element.

**Key Components:**
- `ContentOptions(ContentFormat, bool)`: Format plus bounding-box flag
- `IncludeBoundingBoxes`: Defaults to false

**Parameters:**
- `sourcePath`: Document to extract (sample uses PDF)
- `outputPath`: Destination boxed DocLang path

**Output:** `Result/sample-pdf-boxes.dclg` with `<location>` tags.

---

### Implementation: Extracts one document page as DocLang markup.

The page overload `GetContent(pageIndex, options)` uses a zero-based index, matching the public API. The sample passes `0` for `sample.pdf` and writes `sample-pdf-page0.dclg` (2584 bytes). Use this when a downstream job processes one page at a time instead of the whole file.

```csharp
        using var parser = new Parser(sourcePath);
        using Stream? stream = parser.GetContent(
            pageIndex, new ContentOptions(ContentFormat.DocLang));
        return SaveContentStream(stream, outputPath);
```

#### Technical Details

Call `GetDocumentInfo` first if you need to know `PageCount` before choosing an index. A null stream means page content extraction is not supported. The API reference shows the same page loop for XML ([GetContent page example](https://reference.groupdocs.com/parser/net/groupdocs.parser/parser/getcontent/)).

**Key Components:**
- `GetContent(int, ContentOptions)`: Page-level extract
- `pageIndex`: Zero-based page number

**Parameters:**
- `sourcePath`: Document to extract
- `pageIndex`: Zero-based page index
- `outputPath`: Destination page DocLang path

**Output:** `Result/sample-pdf-page0.dclg` for PDF page 0.

## Best Practices

When implementing GetContent Structured Document Export, consider these best practices:

- **Treat a null stream as unsupported**: both `GetContent` overloads return `null` when extraction is not available. The sample returns 0 bytes in that case.
- **Copy stream bytes as returned**: JSON is UTF-8; the XML sample declares `utf-16`. Re-encoding can break parsers.
- **Ask for bounding boxes only when needed**: `IncludeBoundingBoxes` changes the DocLang payload. The sample requests boxes on PDF.
- **Use the page overload for large files**: `GetContent(0, options)` extracts one page without writing the whole document.
- **Dispose Parser and Stream**: each method uses `using` so the native document handle is released after the copy.
- **Keep the license placeholder**: evaluation mode still produced the sample outputs; production should set a real `.lic` path.
- **Do not mix GetStructure XML with GetContent XML**: the trees differ. Pick one contract per consumer.

## Additional Resources

For more in-depth information about GetContent structured document export, explore these technical resources:

* [**Step-by-step use case guide in the documentation**](https://docs.groupdocs.com/parser/net/use-cases/extract-document-content-with-getcontent/) - architecture notes for JSON, XML, Markdown, and DocLang streams: [Read the article ->](https://docs.groupdocs.com/parser/net/use-cases/extract-document-content-with-getcontent/)

* [**In-depth blog article about this project**](https://blog.groupdocs.com/parser/extract-document-content-with-getcontent-net/) - knowledge-team ingest of structured GetContent output on .NET: [Read the article ->](https://blog.groupdocs.com/parser/extract-document-content-with-getcontent-net/)

* [**Get document info**](https://docs.groupdocs.com/parser/net/get-document-info/) - FileType, PageCount, and Size before extraction: [Read the article ->](https://docs.groupdocs.com/parser/net/get-document-info/)

* [**Extract text structure**](https://docs.groupdocs.com/parser/net/extract-text-structure/) - older GetStructure XML tree, distinct from GetContent XML: [Read the article ->](https://docs.groupdocs.com/parser/net/extract-text-structure/)

* [**Parse documents to Markdown chunks**](https://blog.groupdocs.com/parser/parse-documents-to-markdown-chunks-net/) - heading-sized Markdown chunks with GroupDocs.Parser for .NET: [Read the article ->](https://blog.groupdocs.com/parser/parse-documents-to-markdown-chunks-net/)

* [**Prepare documents for RAG in Java**](https://blog.groupdocs.com/parser/prepare-documents-rag-markdown-chunks-java/) - Java ingest of heading Markdown chunks: [Read the article ->](https://blog.groupdocs.com/parser/prepare-documents-rag-markdown-chunks-java/)

* [**Parse documents via MCP on .NET**](https://blog.groupdocs.com/parser/parse-documents-via-mcp-net/) - MCP tool mirrors for GroupDocs.Parser: [Read the article ->](https://blog.groupdocs.com/parser/parse-documents-via-mcp-net/)

* [**GroupDocs.Parser for .NET documentation**](https://docs.groupdocs.com/parser/net/) - product docs home: [Read the article ->](https://docs.groupdocs.com/parser/net/)

* [**GroupDocs.Parser for .NET API reference**](https://reference.groupdocs.com/parser/net/) - Parser, ContentOptions, and ContentFormat: [Read the article ->](https://reference.groupdocs.com/parser/net/)

## Keywords

`GroupDocs.Parser`, `.NET`, `GetContent`, `DocLang`, `ContentFormat`, `ContentOptions`, `JSON`, `XML`, `Markdown`, `bounding boxes`, `C#`, `structured content`, `Parser.GetContent`, `page extract`, `GetDocumentInfo`, `DOCX`, `PDF`, `XLSX`, `IncludeBoundingBoxes`, `GroupDocs.Parser 26.12`

## Support

For technical support, visit:
- [Free Support Forum](https://forum.groupdocs.com/c/parser/17)
- [Product Documentation](https://docs.groupdocs.com/parser/net/)
- [Get Temporary License](https://purchase.groupdocs.com/temp-license/100308)
