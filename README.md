![ComPDF Solutions](Images/ComPDF-Comprehensive%20PDF%20Solutions.png)

[English](README.md) | [繁體中文](README_TW.md) | [简体中文](README_CN.md)

# ComPDF Generation SDK for Windows

Part of the KDAN ecosystem, [ComPDF Generation SDK for Windows](https://www.compdf.com/windows?utm_source=github_generation-sdk-windows&utm_medium=referral&utm_campaign=github_generation-sdk-windows&ref_platform_id=github_compdf_en) lets you generate PDF documents in Windows desktop and server applications built on .NET Framework from HTML, HTML templates with JSON data, email files (EML / MSG), and programmatic document layouts.

> - If you find ComPDF Generation SDK for Windows useful, please consider giving us a ⭐ **Star** on GitHub. It helps us grow and improve.
> - Got questions or ideas? Let us know in [Issues](https://github.com/ComPDFKit/compdf-generation-sdk-windows/issues).

This repository includes the SDK libraries, the NuGet package, the API reference, and 17 runnable sample projects (`ComPDF Generation for Windows/Samples/`).

Building for .NET Core 2.1, .NET 5 or later, or Linux? Use [ComPDF Generation SDK for .NET](https://github.com/ComPDFKit/compdf-generation-sdk-netcore).

<p align="center">
  <a href="#why-choose-compdf-generation-sdk-for-windows">Why Choose ComPDF Generation SDK for Windows</a> •
  <a href="#capabilities">Capabilities</a> •
  <a href="#requirements">Requirements</a> •
  <a href="#installation">Installation</a> •
  <a href="#initialization">Initialization</a> •
  <a href="#basic-usage">Basic Usage</a> •
  <a href="#run-the-samples">Run the Samples</a> •
  <a href="#free-trial-and-license">Free Trial and License</a> •
  <a href="#support">Support</a> •
  <a href="#changelog">Changelog</a> •
  <a href="#license-and-third-party">License and Third-Party</a>
</p>

## Why Choose ComPDF Generation SDK for Windows

- **Commercially licensed, without AGPL obligations**: Build closed-source applications and enterprise solutions without AGPL source-disclosure requirements.
- **HTML template and JSON data generation**: Fill HTML templates with structured JSON data to produce personalized invoices, reports, and other business documents without assembling HTML in your application.
- **One SDK for generation and processing**: Combine PDF generation with ComPDFKit capabilities such as merging, page organization, watermarks, encryption, compression, and document information management, without introducing a separate vendor after generation.
- **Generation options for different workflows**: Create PDFs from HTML, HTML templates with JSON, email files (EML / MSG), or a programmatic layout API, with flexible control over page size, margins, fonts, headers, footers, and page numbers.
- **On-premises generation and a 30-day free trial**: Documents are generated locally in your own process, on x86 and x64. Evaluate the results in your own application before choosing a commercial license.

## Capabilities

### HTML and Template-Based Generation

- Convert HTML strings, files, or streams into PDF documents.
- Dynamically fill HTML templates with JSON data and render them into PDFs.
- Configure page size, page margins, base URI, and fonts.
- Add independent HTML headers and footers with automatic page numbers, total pages, titles, and dates, including the option to skip the cover page.
- Generate PDF bookmarks from headings, and load images, stylesheets, and fonts through a callback.
- Use custom fonts and system fonts.

### Email to PDF

- Convert EML and Outlook MSG email files to PDF.
- Include email headers, body content, and attachment lists in the generated document.
- Export the email as HTML, and read its body resources and attachments.
- Customize page size, page margins, headers, and footers for email output.

### Layout-Based Generation

- Construct PDF documents programmatically with text, paragraphs, tables, lists, images, links, footnotes, and other elements.
- Control block and inline layout, page and section breaks, and absolute positioning.
- Apply reusable styles, margins, padding, borders, rounded corners, backgrounds, and fonts.
- Automatically paginate and reflow content, including repeating table headers and footers across pages.
- Lay out HTML fragments together with programmatically created elements.
- Save output directly to a file or stream, or export it as a `CPDFDocument` for further processing.

### Coordinate-Based Generation

- Place layout elements and text at specified coordinates on PDF pages.
- Draw text, images, paths, gradients, and links with the canvas API of the bundled ComPDFKit PDF SDK.

## Requirements

- Windows 10 or 11
- .NET Framework 4.5 or later
- Platform target: `x86` or `x64` (set it explicitly instead of `AnyCPU`)
- Visual Studio 2022 or later
- [Microsoft Visual C++ Redistributable](https://learn.microsoft.com/cpp/windows/latest-supported-vc-redist) 2015–2022 for the platform target

## Installation

In the Package Manager Console of Visual Studio:

```powershell
Install-Package ComPDF_Generation.NetFramework -Version 2.0.0
```

NuGet also installs [`ComPDFKit.NetFramework`](https://www.nuget.org/packages/ComPDFKit.NetFramework) 3.4.0 or later, the ComPDFKit PDF SDK that provides license verification and PDF processing. The native libraries are copied to the output directory.

To install without NuGet, reference `ComPDFGeneration.dll` and `ComPDFKit.NET.dll` from `ComPDF Generation for Windows/Lib`. Copy `CPDFGenerationNative.dll` of your platform next to your application, and `ComPDFKitNative.dll` to its `x64` or `x86` subfolder.

## Initialization

Initialize the SDK once before calling any generation API. Add your license file `license_key_windows.xml` to the project and copy it to the output directory:

```csharp
using System;
using System.IO;
using ComPDF.PDFGeneration;
using ComPDFKit.NativeMethod;

if (!CPDFGeneration.LoadNativeLibrary() || !CPDFSDKVerifier.LoadNativeLibrary())
    throw new InvalidOperationException("Cannot load the native libraries.");

string licensePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "license_key_windows.xml");
LicenseErrorCode code = CPDFSDKVerifier.LicenseVerify(licensePath);
if (code != LicenseErrorCode.E_LICENSE_SUCCESS)
    throw new InvalidOperationException("License verification failed: " + code);
```

The license is issued for an application ID, which is the assembly name of your application. Sign up and generate a 30-day trial license at [ComPDF Portal](https://www.compdf.com/compdf-portal/signin?utm_source=github_generation-sdk-windows&utm_medium=referral&utm_campaign=github_generation-sdk-windows&ref_platform_id=github_compdf_en).

## Basic Usage

> **Note:** PDF generation is CPU/IO intensive. In applications with a user interface, run these calls on a background thread.

### 1. HTML to PDF

```csharp
using System;
using System.IO;
using ComPDF.PDFGeneration;

string html = "<html><body><h1>Hello ComPDF</h1><p>Generated from HTML.</p></body></html>";

using (CConverterProperties properties = new CConverterProperties())
using (FileStream output = File.Create("html.pdf"))
{
    properties.SetPageSize(new CSize { Width = 595, Height = 842 });  // A4, in points
    properties.SetPageMargins(new CPageMargins { Top = 32, Right = 32, Bottom = 32, Left = 32 });  // CSS pixels

    CErrorCode result = CHtmlConverter.ConvertToPdf(html, output, properties);
    if (result != CErrorCode.HTML_CONVERTER_SUCCESS)
        Console.WriteLine("Conversion failed: " + result);
}
```

### 2. HTML Template + JSON to PDF

```csharp
using System;
using System.IO;
using ComPDF.PDFGeneration;

string templateHtml = "<html><body><h1>Invoice #{{ invoice_no }}</h1><p>Customer: {{ customer }}</p></body></html>";
string jsonData = "{\"invoice_no\": \"INV-2026-001\", \"customer\": \"ComPDF Inc.\"}";

using (FileStream output = File.Create("invoice.pdf"))
{
    CErrorCode result = CHtmlConverter.RenderAndConvertToPdf(templateHtml, jsonData, output);
    if (result != CErrorCode.HTML_CONVERTER_SUCCESS)
        Console.WriteLine("Conversion failed: " + result);
}
```

### 3. Email (EML / MSG) to PDF

```csharp
using System;
using System.IO;
using ComPDF.PDFGeneration.EmailToPdf;

CEmailOptions options = new CEmailOptions
{
    Flags = CEmailFlags.EMAIL_INCLUDE_HEADERS | CEmailFlags.EMAIL_INCLUDE_ATTACHMENT_LIST
};

// EMAIL_FORMAT_AUTO detects whether the file is EML or MSG
using (FileStream input = File.OpenRead("message.eml"))
using (FileStream output = File.Create("email.pdf"))
using (CEmailResult result = CEmailConverter.ConvertToPdf(
    input, output, CEmailFormat.EMAIL_FORMAT_AUTO, options))
{
    CEmailStatus status = result.GetStatus();
    if (status != CEmailStatus.EMAIL_SUCCESS && status != CEmailStatus.EMAIL_SUCCESS_WITH_WARNINGS)
        Console.WriteLine("Conversion failed: " + status);
}
```

### 4. Programmatic Layout to PDF

```csharp
using ComPDF.PDFGeneration.Kernel.Colors;
using ComPDF.PDFGeneration.Kernel.Geom;
using ComPDF.PDFGeneration.Kernel.Pdf;
using ComPDF.PDFGeneration.Layout;
using ComPDF.PDFGeneration.Layout.Borders;
using ComPDF.PDFGeneration.Layout.Element;
using ComPDF.PDFGeneration.Layout.Properties;

using (CPdfWriter writer = new CPdfWriter("report.pdf"))
using (CDocument document = new CDocument(writer, CPageSize.A4))
{
    document.SetMargins(36, 36, 36, 36);
    document.SetFontSize(11).SetFontColor(new CDeviceRgb(30, 41, 59));

    document.Add(new CParagraph("Quarterly Report")
        .SetFontSize(18)
        .SetFontColor(new CDeviceRgb(26, 86, 219))
        .SimulateBold()
        .SetMarginBottom(12));

    document.Add(new CDiv()
        .SetBackgroundColor(new CDeviceRgb(248, 250, 252))
        .SetBorder(new CSolidBorder(new CDeviceRgb(203, 213, 225), 0.8f))
        .SetBorderRadius(new CBorderRadius(6))
        .SetPaddings(10, 12, 10, 12)
        .SetMarginBottom(12)
        .Add(new CParagraph("Built programmatically with the ComPDF Layout API.")));

    CTable table = new CTable(CUnitValue.CreatePercentArray(new float[] { 40, 60 })).UseAllAvailableWidth();
    table.AddHeaderCell(new CCell().Add(new CParagraph("Item").SimulateBold()));
    table.AddHeaderCell(new CCell().Add(new CParagraph("Status").SimulateBold()));
    table.AddCell("HTML / Email / Layout");
    table.AddCell("Ready");
    document.Add(table);

    document.Close();  // lays out the content and writes the PDF
}
```

### 5. Coordinate-Based Positioning

PDF coordinates use points (`1 pt = 1/72 inch`) with the origin `(0, 0)` at the bottom-left corner of the page.

```csharp
using System;
using ComPDF.PDFGeneration.Kernel.Colors;
using ComPDF.PDFGeneration.Kernel.Geom;
using ComPDF.PDFGeneration.Kernel.Pdf;
using ComPDF.PDFGeneration.Layout;
using ComPDF.PDFGeneration.Layout.Borders;
using ComPDF.PDFGeneration.Layout.Element;
using ComPDF.PDFGeneration.Layout.Properties;

using (CPdfWriter writer = new CPdfWriter("positioned.pdf"))
using (CDocument document = new CDocument(writer, CPageSize.A4))
{
    // Place a block at fixed coordinates (page 1, left = 72pt, bottom = 700pt, width = 220pt)
    document.Add(new CDiv()
        .SetFixedPosition(1, 72, 700, 220)
        .SetBorder(new CSolidBorder(new CDeviceRgb(203, 213, 225), 0.8f))
        .SetPaddings(8, 10, 8, 10)
        .Add(new CParagraph("Invoice #INV-2026-001").SimulateBold())
        .Add(new CParagraph("Date: 2026-12-22")));

    // Draw aligned text at exact coordinates (e.g. centered diagonal watermark)
    CParagraph watermark = new CParagraph("CONFIDENTIAL")
        .SetFontSize(36)
        .SetFontColor(new CDeviceRgb(203, 213, 225))
        .SimulateBold();
    document.ShowTextAligned(watermark, 297.5f, 421, 1,
        CTextAlignment.CENTER, CVerticalAlignment.MIDDLE, (float)(35 * Math.PI / 180));

    document.Close();
}
```

### 6. Process the Result with the PDF SDK

Export the generated document as a `CPDFDocument` to merge, watermark, encrypt, or edit it with the ComPDFKit PDF SDK, without saving an intermediate file. HTML and email can be exported the same way with `ConvertToCPDFDocument`.

```csharp
using ComPDF.PDFGeneration.Kernel.Geom;
using ComPDF.PDFGeneration.Layout;
using ComPDF.PDFGeneration.Layout.Element;
using ComPDFKit.PDFDocument;

// Without a CPdfWriter, the document can be exported as a CPDFDocument
using (CDocument layout = new CDocument(CPageSize.A4))
{
    layout.Add(new CParagraph("Ready for further processing"));

    CPDFDocument document = layout.ToCPDFDocument();
    try
    {
        CPDFInfo info = document.GetInfo();
        info.Title = "Quarterly Report";
        document.SetInfo(info);
        document.WriteToFilePath("processed.pdf");
    }
    finally
    {
        document.Release();
    }
}
```

## Run the Samples

1. Clone this repository:

   ```bash
   git clone https://github.com/ComPDFKit/compdf-generation-sdk-windows.git
   cd compdf-generation-sdk-windows
   ```

2. Put your license file at `ComPDF Generation for Windows/Samples/license_key_windows.xml`. All samples use the assembly name `Samples_ComPDFKit`, so the license must be issued for this application ID.

3. Open `ComPDF Generation for Windows/Samples/Samples.sln` in **Visual Studio**, select the `x64` or `x86` platform, set a sample as the startup project, and run it.

The generated PDFs are saved in the `Output` folder next to the executable.

## Free Trial and License

ComPDF Generation SDK for Windows offers a **30-day free trial** so you can evaluate its PDF generation capabilities in your own application.

To get started:

1. [Sign up](https://www.compdf.com/compdf-portal/signin?utm_source=github_generation-sdk-windows&utm_medium=referral&utm_campaign=github_generation-sdk-windows&ref_platform_id=github_compdf_en) to get your free License and configure it.
   ![ComPDF Get Trial License](Images/ComPDF-Get-Trial-License.png)
2. Suitable for individual trials, feature validation, and workflow testing.
3. If you need enterprise deployment or commercial cooperation, please [contact the sales](https://www.compdf.com/contact-sales?utm_source=github_generation-sdk-windows&utm_medium=referral&utm_campaign=github_generation-sdk-windows&ref_platform_id=github_compdf_en).

This lowers the barrier to adoption and makes it easier to test real PDF generation before deciding whether to move into deeper business use.

## Support

ComPDF has a professional R&D team that provides comprehensive technical documentation and guides to help developers. You can also get a quick response from our support team when reporting issues.

- For detailed information, please visit our [Guides](https://www.compdf.com/guides/pdf-sdk/windows/overview?utm_source=github_generation-sdk-windows&utm_medium=referral&utm_campaign=github_generation-sdk-windows&ref_platform_id=github_compdf_en) page.
- The [PDF generation guide for .NET](https://www.compdf.com/guides/pdf-sdk/dotnet-core/pdf-generation?utm_source=github_generation-sdk-windows&utm_medium=referral&utm_campaign=github_generation-sdk-windows&ref_platform_id=github_compdf_en) uses the same C# API and also applies to this SDK.
- For the API reference, open [`api_reference_windows.chm`](./ComPDF%20Generation%20for%20Windows/api_reference_windows.chm) in this repository.
- For technical assistance, please reach out to [Technical Support](https://www.compdf.com/support?utm_source=github_generation-sdk-windows&utm_medium=referral&utm_campaign=github_generation-sdk-windows&ref_platform_id=github_compdf_en).
- For custom deployments or an accurate quote, please contact our [Sales Team](https://www.compdf.com/contact-sales?utm_source=github_generation-sdk-windows&utm_medium=referral&utm_campaign=github_generation-sdk-windows&ref_platform_id=github_compdf_en).

## Changelog

Stay updated with the latest improvements through our [release notes](./ComPDF%20Generation%20for%20Windows/release_notes.txt).

## License and Third-Party

SDK license and third-party notices: [`legal.txt`](./ComPDF%20Generation%20for%20Windows/legal.txt)
