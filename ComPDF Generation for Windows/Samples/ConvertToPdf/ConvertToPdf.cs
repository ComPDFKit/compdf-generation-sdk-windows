using System;
using System.IO;
using System.Linq;
﻿using System.Text;
using ComPDF.PDFGeneration;
using ComPDFKit.PDFDocument;
using ComPDFKit.PDFWatermark;

/// <summary>
/// HTML to PDF conversion with <see cref="CHtmlConverter"/>.
/// <para>
/// <c>ConvertToPdf</c> writes the PDF directly and is the fastest way to get a PDF file or stream. Every input form
/// (HTML string, Stream, FileInfo, file path) can be combined with every output form (Stream, FileInfo, file path),
/// with or without <see cref="CConverterProperties"/>; the examples show the common combinations.
/// </para>
/// <para>
/// <c>ConvertToCPDFDocument</c> returns an in-memory <see cref="CPDFDocument"/> of the PDF SDK instead, for when the
/// PDF is processed further: watermarks, merging, metadata, security, and so on (Example 6).
/// </para>
/// </summary>
class ConvertToPdfExamples
{
    static int Main(string[] args)
    {
        if (!SampleHelper.InitializeLibrary())
            return 1;

        Console.WriteLine("HTML to PDF Conversion Examples");
        Console.WriteLine("=================================");
        Console.WriteLine();

        SampleHelper.Run("Example 1: Convert an HTML file to a PDF file", Example1_ConvertHtmlFileToPdfFile);
        SampleHelper.Run("Example 2: Convert an HTML string to a PDF in memory", Example2_ConvertHtmlStringToMemory);
        SampleHelper.Run("Example 3: Convert between streams", Example3_ConvertStreamToStream);
        SampleHelper.Run("Example 4: Use custom and system fonts for Chinese text", Example4_UseFonts);
        SampleHelper.Run("Example 5: Handle conversion errors", Example5_HandleErrors);
        SampleHelper.Run("Example 6: Convert to CPDFDocument and post-process", Example6_ConvertToCPDFDocumentAndPostProcess);

        return SampleHelper.Finish();
    }

    /// <summary>
    /// Example 1: Convert an HTML file to a PDF file with page size, margins and a base URI.
    /// </summary>
    static bool Example1_ConvertHtmlFileToPdfFile()
    {
        // Method: ConvertToPdf(string htmlPath, string pdfPath, CConverterProperties properties)
        string htmlPath = SampleHelper.Input("convert_1.html");
        string pdfPath = SampleHelper.Output("ConvertToPdf_1_file.pdf");

        // CConverterProperties holds native resources: dispose it, for example with a using statement
        using (CConverterProperties properties = new CConverterProperties())
        {
            // Relative URLs in the HTML, such as <img src="images/compdfkit.png">, are resolved against the base URI
            properties.SetBaseUri(Path.GetDirectoryName(htmlPath) + Path.DirectorySeparatorChar);

            // Page size in points (A4); margins in CSS pixels. Size and margins declared by @page in the HTML take precedence
            properties.SetPageSize(new CSize { Width = 595, Height = 842 });
            properties.SetPageMargins(new CPageMargins { Top = 48, Right = 40, Bottom = 48, Left = 40 });

            CErrorCode result = CHtmlConverter.ConvertToPdf(htmlPath, pdfPath, properties);
            if (result != CErrorCode.HTML_CONVERTER_SUCCESS)
            {
                Console.WriteLine($"  Conversion failed, error code: {result}");
                return false;
            }
        }

        // The FileInfo overloads behave the same: ConvertToPdf(new FileInfo(htmlPath), new FileInfo(pdfPath), properties)
        Console.WriteLine($"  PDF saved as {pdfPath}");
        return true;
    }

    /// <summary>
    /// Example 2: Convert an HTML string built by the application to PDF bytes in memory, for example to return
    /// them from a web service. Without properties, the default page settings are used.
    /// </summary>
    static bool Example2_ConvertHtmlStringToMemory()
    {
        // Method: ConvertToPdf(string htmlContent, Stream pdfStream)
        StringBuilder rows = new StringBuilder();
        string[] products = { "PDF SDK", "PDF Generation", "Conversion SDK" };
        for (int i = 0; i < products.Length; i++)
        {
            rows.Append($"<tr><td>{i + 1}</td><td>{products[i]}</td><td style='text-align:right'>{(i + 1) * 1200:N0}</td></tr>");
        }

        string html =
            "<html><head><style>" +
            "body { font-family: Helvetica, Arial, sans-serif; font-size: 12px; color: #222; }" +
            "h1 { color: #123456; font-size: 22px; }" +
            "table { width: 100%; border-collapse: collapse; }" +
            "th { background: #123456; color: white; padding: 6px; text-align: left; }" +
            "td { border-bottom: 1px solid #ccd6e0; padding: 6px; }" +
            "</style></head><body>" +
            "<h1>Monthly Report</h1>" +
            $"<p>Generated on {DateTime.Now:yyyy-MM-dd HH:mm}.</p>" +
            "<table><tr><th>#</th><th>Product</th><th style='text-align:right'>Units</th></tr>" + rows + "</table>" +
            "</body></html>";

        // The output stream must be writable and seekable; MemoryStream and FileStream are
        using (MemoryStream pdfStream = new MemoryStream())
        {
            CErrorCode result = CHtmlConverter.ConvertToPdf(html, pdfStream);
            if (result != CErrorCode.HTML_CONVERTER_SUCCESS)
            {
                Console.WriteLine($"  Conversion failed, error code: {result}");
                return false;
            }

            byte[] pdfBytes = pdfStream.ToArray();
            Console.WriteLine($"  PDF created in memory: {pdfBytes.Length} bytes");

            // Saved here only so that the result can be viewed
            string pdfPath = SampleHelper.Output("ConvertToPdf_2_memory.pdf");
            File.WriteAllBytes(pdfPath, pdfBytes);
            Console.WriteLine($"  PDF saved as {pdfPath}");
        }
        return true;
    }

    /// <summary>
    /// Example 3: Read the HTML from a stream and write the PDF to a stream, for example when the HTML comes from
    /// storage that is not a local file.
    /// </summary>
    static bool Example3_ConvertStreamToStream()
    {
        // Method: ConvertToPdf(Stream htmlStream, Stream pdfStream, CConverterProperties properties)
        string htmlPath = SampleHelper.Input("convert_1.html");
        string pdfPath = SampleHelper.Output("ConvertToPdf_3_stream.pdf");

        using (CConverterProperties properties = new CConverterProperties())
        using (FileStream htmlStream = new FileStream(htmlPath, FileMode.Open, FileAccess.Read))
        using (FileStream pdfStream = new FileStream(pdfPath, FileMode.Create))
        {
            // A stream has no location, so set the base URI for its relative resources
            properties.SetBaseUri(Path.GetDirectoryName(htmlPath) + Path.DirectorySeparatorChar);
            // US Letter in points
            properties.SetPageSize(new CSize { Width = 612, Height = 792 });

            CErrorCode result = CHtmlConverter.ConvertToPdf(htmlStream, pdfStream, properties);
            if (result != CErrorCode.HTML_CONVERTER_SUCCESS)
            {
                // The stream may hold partial output that must be discarded
                Console.WriteLine($"  Conversion failed, error code: {result}");
                return false;
            }
        }

        Console.WriteLine($"  PDF saved as {pdfPath}");
        return true;
    }

    /// <summary>
    /// Example 4: Register fonts with <see cref="CFontProvider"/> so that the font families named by the CSS are
    /// found, here for Chinese text. Text that no registered font can display falls back to the built-in fonts.
    /// </summary>
    static bool Example4_UseFonts()
    {
        // Method: CConverterProperties.SetFontProvider(CFontProvider provider)
        string html =
            "<html><body style='font-size:14px'>" +
            "<h2 style='font-family: \"Microsoft YaHei\", \"Noto Sans CJK SC\", SimHei, sans-serif'>字体示例 Font Example</h2>" +
            "<p style='font-family: SimSun, \"Songti SC\", \"Noto Serif CJK SC\", serif'>宋体：PDF 生成 SDK 可以把 HTML 转换为 PDF。</p>" +
            "<p style='font-family: \"Microsoft YaHei\", \"PingFang SC\", \"Noto Sans CJK SC\", sans-serif'>黑体：中文、English 与数字 2026 混排。</p>" +
            "<p style='font-family: Georgia, \"Times New Roman\", serif'>Latin text in a serif font.</p>" +
            "</body></html>";
        string pdfPath = SampleHelper.Output("ConvertToPdf_4_fonts.pdf");

        // The provider must stay alive, and is disposed, after the conversion that uses it
        using (CFontProvider fontProvider = new CFontProvider())
        using (CConverterProperties properties = new CConverterProperties())
        {
            // Fonts shipped with the application are added with AddFont(path), AddFont(bytes) or AddDirectory(dir),
            // for example: fontProvider.AddDirectory(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "fonts"));
            // AddSystemFonts adds the fonts installed on Windows, Linux or macOS. Each method returns the font count
            int fontCount = fontProvider.AddSystemFonts();
            Console.WriteLine($"  Registered fonts: {fontCount}");

            properties.SetFontProvider(fontProvider);
            properties.SetPageMargins(new CPageMargins { Top = 40, Right = 40, Bottom = 40, Left = 40 });

            using (FileStream pdfStream = new FileStream(pdfPath, FileMode.Create))
            {
                CErrorCode result = CHtmlConverter.ConvertToPdf(html, pdfStream, properties);
                if (result != CErrorCode.HTML_CONVERTER_SUCCESS)
                {
                    Console.WriteLine($"  Conversion failed, error code: {result}");
                    return false;
                }
            }
        }

        Console.WriteLine($"  PDF saved as {pdfPath}");
        return true;
    }

    /// <summary>
    /// Example 5: Check the returned <see cref="CErrorCode"/>. The methods do not throw for conversion errors.
    /// A file is written only when the conversion succeeds, so an existing file is never replaced by a partial PDF.
    /// </summary>
    static bool Example5_HandleErrors()
    {
        string missingHtml = SampleHelper.Input("does_not_exist.html");
        string pdfPath = SampleHelper.Output("ConvertToPdf_5_not_created.pdf");

        CErrorCode result = CHtmlConverter.ConvertToPdf(missingHtml, pdfPath);
        Console.WriteLine($"  Missing HTML file: {result} - {Describe(result)}");
        Console.WriteLine($"  Output file created: {File.Exists(pdfPath)}");

        // Expected outcome of this example: the missing file is reported and no output is written
        return result == CErrorCode.HTML_CONVERTER_ERROR_FILE_READ && !File.Exists(pdfPath);
    }

    /// <summary>Returns the meaning of an error code, as an application might report it.</summary>
    static string Describe(CErrorCode code)
    {
        switch (code)
        {
            case CErrorCode.HTML_CONVERTER_SUCCESS:
                return "Success";
            case CErrorCode.HTML_CONVERTER_ERROR_FILE_READ:
                return "The HTML file does not exist or cannot be read";
            case CErrorCode.HTML_CONVERTER_ERROR_INVALID_PARAM:
                return "An argument is empty or invalid";
            case CErrorCode.HTML_CONVERTER_ERROR_PDF_SAVE:
                return "The PDF cannot be written: check the output path, or that the stream is writable and seekable";
            case CErrorCode.HTML_CONVERTER_ERROR_LICENSE_NOT_INIT:
            case CErrorCode.HTML_CONVERTER_ERROR_LICENSE_INVALID:
            case CErrorCode.HTML_CONVERTER_ERROR_LICENSE_EXPIRED:
            case CErrorCode.HTML_CONVERTER_ERROR_LICENSE_NO_PERMISSION:
                return "The PDF SDK license is not verified or does not allow this feature";
            default:
                return "The HTML cannot be parsed or rendered";
        }
    }

    /// <summary>
    /// Example 6: Convert HTML into an in-memory <see cref="CPDFDocument"/> and process it with the PDF SDK:
    /// add a cover page from a second conversion, a text watermark and document properties, then save once.
    /// Use this path when the PDF is processed further; use ConvertToPdf when the PDF is the final result,
    /// which is faster and gives a smaller file.
    /// </summary>
    static bool Example6_ConvertToCPDFDocumentAndPostProcess()
    {
        // Method: ConvertToCPDFDocument(string htmlContent, out CPDFDocument document, CConverterProperties properties)
        string htmlPath = SampleHelper.Input("convert_1.html");
        string pdfPath = SampleHelper.Output("ConvertToPdf_6_post_processed.pdf");
        string coverHtml =
            "<html><body style='font-family:Helvetica, Arial, sans-serif; text-align:center; padding-top:280px'>" +
            "<h1 style='color:#123456; font-size:36px'>Product Brochure</h1>" +
            $"<p style='color:#666'>Edition {DateTime.Now:yyyy-MM}</p></body></html>";

        CPDFDocument document = null;
        CPDFDocument cover = null;
        try
        {
            using (CConverterProperties properties = new CConverterProperties())
            {
                properties.SetBaseUri(Path.GetDirectoryName(htmlPath) + Path.DirectorySeparatorChar);
                properties.SetPageSize(new CSize { Width = 595, Height = 842 });

                CErrorCode result = CHtmlConverter.ConvertToCPDFDocument(File.ReadAllText(htmlPath), out document, properties);
                if (result != CErrorCode.HTML_CONVERTER_SUCCESS || document == null)
                {
                    Console.WriteLine($"  Conversion failed, error code: {result}");
                    return false;
                }

                result = CHtmlConverter.ConvertToCPDFDocument(coverHtml, out cover, properties);
                if (result != CErrorCode.HTML_CONVERTER_SUCCESS || cover == null)
                {
                    Console.WriteLine($"  Cover conversion failed, error code: {result}");
                    return false;
                }
            }

            // Merge: insert the cover pages before the first page
            if (!document.ImportPagesAtIndex(cover, "1-" + cover.PageCount, 0))
            {
                Console.WriteLine("  Cannot insert the cover page");
                return false;
            }

            // Watermark on every page except the cover
            CPDFWatermark watermark = document.InitWatermark(C_Watermark_Type.WATERMARK_TYPE_TEXT);
            watermark.SetText("CONFIDENTIAL");
            watermark.SetFontName("Helvetica");
            watermark.SetFontSize(48);
            watermark.SetTextRGBColor(new byte[] { 200, 30, 30 });
            watermark.SetOpacity(60);
            watermark.SetRotation(45);
            watermark.SetVertalign(C_Watermark_Vertalign.WATERMARK_VERTALIGN_CENTER);
            watermark.SetHorizalign(C_Watermark_Horizalign.WATERMARK_HORIZALIGN_CENTER);
            watermark.SetPages("2-" + document.PageCount);
            watermark.SetFront(true);
            bool watermarked = watermark.CreateWatermark();
            watermark.Release();
            if (!watermarked)
            {
                Console.WriteLine("  Cannot add the watermark");
                return false;
            }

            // Document properties
            CPDFInfo info = document.GetInfo();
            info.Title = "Product Brochure";
            info.Author = "PDF Generation Samples";
            document.SetInfo(info);

            if (!document.WriteToFilePath(pdfPath))
            {
                Console.WriteLine("  Cannot save the PDF");
                return false;
            }
            Console.WriteLine($"  {document.PageCount} page(s): cover, content, watermark and properties");
            Console.WriteLine($"  PDF saved as {pdfPath}");
            return true;
        }
        finally
        {
            // Documents returned by ConvertToCPDFDocument are owned by the caller
            cover?.Release();
            document?.Release();
        }
    }
}
