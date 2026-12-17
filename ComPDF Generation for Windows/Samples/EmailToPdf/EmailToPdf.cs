using System;
using System.IO;
using ComPDF.PDFGeneration;
using ComPDF.PDFGeneration.EmailToPdf;
using ComPDFKit.PDFDocument;
using ComPDFKit.PDFWatermark;
using System.Diagnostics;

/// <summary>
/// EML and Outlook MSG to PDF conversion with <see cref="CEmailConverter"/>.
/// <para>
/// <c>ConvertToPdf</c> and <c>CEmailResult.WritePdf</c> write the PDF directly. <c>ConvertToCPDFDocument</c> returns
/// an in-memory <see cref="CPDFDocument"/> of the PDF SDK instead, for when the PDF is processed further (Example 5).
/// </para>
/// </summary>
class EmailToPdfExamples
{
    /// <summary>
    /// Directory of the sample emails
    /// </summary>
    private static readonly string EmailDirectory = SampleHelper.Input("email") + Path.DirectorySeparatorChar;

    /// <summary>
    /// EML sample with an HTML body, an inline image and an attachment
    /// </summary>
    private static readonly string EmlFilePath = EmailDirectory + "representative.eml";

    /// <summary>
    /// Outlook MSG sample with an embedded message
    /// </summary>
    private static readonly string MsgFilePath = EmailDirectory + "synthetic_nested.msg";

    /// <summary>
    /// Directory of the generated files
    /// </summary>
    private static readonly string OutputDirectory = SampleHelper.Output("EmailToPdf") + Path.DirectorySeparatorChar;

    static int Main(string[] args)
    {
        if (!SampleHelper.InitializeLibrary())
            return 1;

        Console.WriteLine("Email to PDF Conversion Examples");
        Console.WriteLine("=================================");
        Console.WriteLine();

        Directory.CreateDirectory(OutputDirectory);

        EmailToPdfExamples examples = new EmailToPdfExamples();
        SampleHelper.Run("Example 1: Convert an email file to a PDF file", examples.Example1_ConvertEmailFileToPdf);
        SampleHelper.Run("Example 2: Convert to HTML, then export HTML and write PDF", examples.Example2_ConvertToHtmlThenPdf);
        SampleHelper.Run("Example 3: Convert an MSG file with custom page settings", examples.Example3_ConvertMsgWithPageSettings);
        SampleHelper.Run("Example 4: Convert an email stream to a PDF stream", examples.Example4_ConvertStreamToStream);
        SampleHelper.Run("Example 5: Convert an email to CPDFDocument and post-process", examples.Example5_ConvertEmailToCPDFDocumentAndPostProcess);

        return SampleHelper.Finish();
    }

    /// <summary>
    /// Prints the result status and all diagnostics.
    /// A status greater than or equal to zero is a success; EMAIL_SUCCESS_WITH_WARNINGS means the email was
    /// converted with some degradation that is described by the diagnostics.
    /// </summary>
    private void PrintResult(CEmailResult result)
    {
        Console.WriteLine($"  Status: {result.GetStatus()}, format: {result.GetFormat()}");
        foreach (CEmailDiagnostic diagnostic in result.GetDiagnostics())
        {
            Console.WriteLine($"  [{(diagnostic.IsError ? "E" : "W")}] {diagnostic.Code}: {diagnostic.Detail} ({diagnostic.FallbackAction})");
        }
        if (!result.IsSuccess() && result.GetPdfError() != CErrorCode.HTML_CONVERTER_SUCCESS)
        {
            // License, render and save errors of the PDF step are reported here
            Console.WriteLine($"  PDF error: {result.GetPdfError()}");
        }
    }

    /// <summary>
    /// The email API never overwrites existing output, so remove the output of a previous run first.
    /// Returns false if the file or directory cannot be removed, for example because it is open in another program.
    /// </summary>
    private static bool RemovePreviousOutput(string path)
    {
        try
        {
            if (File.Exists(path))
                File.Delete(path);
            else if (Directory.Exists(path))
                Directory.Delete(path, true);
            return true;
        }
        catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
        {
            Console.WriteLine($"Cannot remove the previous output {path}: {ex.Message}");
            Console.WriteLine("Close it in other programs and run the example again.");
            return false;
        }
    }

    /// <summary>
    /// Example 1: Convert an email file to a PDF file in one step
    /// Default options and default page settings (A4, 32px top/bottom and 40px left/right margins)
    /// </summary>
    public bool Example1_ConvertEmailFileToPdf()
    {
        // Method: CEmailConverter.ConvertToPdf(string emailPath, string pdfPath, ...)
        string pdfPath = OutputDirectory + "representative.pdf";
        if (!RemovePreviousOutput(pdfPath))
            return false;

        // The result must be disposed, also when the conversion fails
        using (CEmailResult result = CEmailConverter.ConvertToPdf(EmlFilePath, pdfPath))
        {
            PrintResult(result);
            if (!result.IsSuccess())
            {
                Console.WriteLine($"  Conversion failed, status: {result.GetStatus()}");
                return false;
            }
            Console.WriteLine($"  PDF saved as {pdfPath}");
        }
        return true;
    }

    /// <summary>
    /// Example 2: Convert to HTML first, then export the HTML, read the content and write the PDF
    /// Useful when the same email needs both an HTML preview and a PDF
    /// </summary>
    public bool Example2_ConvertToHtmlThenPdf()
    {
        // Method: CEmailConverter.ConvertToHtml / CEmailResult.ExportHtml / CEmailResult.WritePdf

        // A new CEmailOptions holds the defaults: headers, attachment list and attachment export enabled
        CEmailOptions options = new CEmailOptions();
        options.Flags |= CEmailFlags.EMAIL_INCLUDE_BCC;

        string attachmentDirectory = Path.Combine(OutputDirectory, "attachments");
        string htmlDirectory = Path.Combine(OutputDirectory, "representative_html");
        string pdfPath = OutputDirectory + "representative_from_html.pdf";
        if (!RemovePreviousOutput(attachmentDirectory) || !RemovePreviousOutput(htmlDirectory) || !RemovePreviousOutput(pdfPath))
            return false;

        using (CEmailResult result = CEmailConverter.ConvertToHtml(EmlFilePath, CEmailFormat.EMAIL_FORMAT_AUTO, options))
        {
            PrintResult(result);
            if (!result.IsSuccess())
            {
                Console.WriteLine($"  Conversion failed, status: {result.GetStatus()}");
                return false;
            }

            // The HTML references its resources by relative paths (resources/, attachments/).
            // Use ExportHtml for a complete offline copy, or set EMAIL_INLINE_RESOURCES to embed images as data URIs.
            string html = result.GetHtml();
            Console.WriteLine($"  HTML length: {html.Length}");

            CEmailBodySource body = result.GetSelectedBodySource();
            if (body != null)
            {
                Console.WriteLine($"  Selected body: {body.MediaType} ({body.Origin})");
            }

            foreach (CEmailResource resource in result.GetResources())
            {
                Console.WriteLine($"  Resource: {resource.RelativePath} ({resource.MediaType}, {resource.Data.Length} bytes)");
            }

            // The PDF only lists the attachments. Read their bytes here to handle them in the application.
            Directory.CreateDirectory(attachmentDirectory);
            foreach (CEmailAttachment attachment in result.GetAttachments())
            {
                Console.WriteLine($"  Attachment: {attachment.DisplayName} ({attachment.MediaType}, has data: {attachment.HasData})");
                if (attachment.HasData)
                {
                    // DisplayName is already sanitized; GetFileName keeps the path inside the target directory anyway
                    string attachmentPath = Path.Combine(attachmentDirectory, Path.GetFileName(attachment.DisplayName));
                    File.WriteAllBytes(attachmentPath, attachment.Data);
                    Console.WriteLine($"  Attachment saved as {attachmentPath}");
                }
            }

            // Writes index.html, resources/ and attachments/. Existing files are not overwritten.
            CEmailStatus exportStatus = result.ExportHtml(htmlDirectory);
            if (exportStatus < CEmailStatus.EMAIL_SUCCESS)
            {
                Console.WriteLine($"  HTML export failed, status: {exportStatus}");
                return false;
            }
            Console.WriteLine($"  HTML exported to {htmlDirectory}");

            // The PDF can be written from the same result, repeatedly if needed
            CEmailStatus pdfStatus = result.WritePdf(pdfPath);
            if (pdfStatus < CEmailStatus.EMAIL_SUCCESS)
            {
                Console.WriteLine($"  PDF conversion failed, status: {pdfStatus}, PDF error: {result.GetPdfError()}");
                return false;
            }
            Console.WriteLine($"  PDF saved as {pdfPath}");
        }
        return true;
    }

    /// <summary>
    /// Example 3: Convert an Outlook MSG file with custom page settings
    /// Supplied properties replace the default email margins, so set the margins explicitly
    /// </summary>
    public bool Example3_ConvertMsgWithPageSettings()
    {
        // Method: CEmailConverter.ConvertToPdf(..., CConverterProperties properties)
        string pdfPath = OutputDirectory + "synthetic_nested_letter.pdf";
        if (!RemovePreviousOutput(pdfPath))
            return false;

        using (CConverterProperties properties = new CConverterProperties())
        {
            // US Letter in points; margins in CSS px (top, right, bottom, left)
            properties.SetPageSize(new CSize { Width = 612, Height = 792 });
            properties.SetPageMargins(new CPageMargins { Top = 48, Right = 48, Bottom = 48, Left = 48 });

            // Page numbers in the footer; the header is left blank
            properties.SetHeaderFooterOptions(new CHeaderFooterOptions
            {
                DisplayHeaderFooter = true,
                HeaderTemplate = "<div></div>",
                FooterTemplate = "<div style='font-size:9px;text-align:center;padding-top:16px'>" +
                                 "<span class='pageNumber'></span> / <span class='totalPages'></span></div>"
            });

            using (CEmailResult result = CEmailConverter.ConvertToPdf(MsgFilePath, pdfPath, CEmailFormat.EMAIL_FORMAT_MSG, null, properties))
            {
                PrintResult(result);
                if (!result.IsSuccess())
                {
                    Console.WriteLine($"  Conversion failed, status: {result.GetStatus()}");
                    return false;
                }
                Console.WriteLine($"  PDF saved as {pdfPath}");
            }
        }
        return true;
    }

    /// <summary>
    /// Example 4: Convert an email stream to a PDF stream, with a byte budget and a cancel callback
    /// </summary>
    public bool Example4_ConvertStreamToStream()
    {
        // Method: CEmailConverter.ConvertToPdf(Stream emailStream, Stream pdfStream, ...)
        string pdfPath = OutputDirectory + "representative_stream.pdf";
        if (!RemovePreviousOutput(pdfPath))
            return false;

        // The cancel callback is checked between phases and I/O blocks, not inside a single parse or layout,
        // so it is not a hard time limit
        Stopwatch stopwatch = Stopwatch.StartNew();
        CEmailOptions options = new CEmailOptions
        {
            MaxInputBytes = 20UL * 1024 * 1024,
            IsCancelled = () => stopwatch.Elapsed > TimeSpan.FromSeconds(30)
        };

        using (FileStream emailStream = new FileStream(EmlFilePath, FileMode.Open, FileAccess.Read))
        using (FileStream pdfStream = new FileStream(pdfPath, FileMode.Create))
        using (CEmailResult result = CEmailConverter.ConvertToPdf(emailStream, pdfStream, CEmailFormat.EMAIL_FORMAT_AUTO, options))
        {
            PrintResult(result);
            if (!result.IsSuccess())
            {
                // On failure the stream may hold partial output that must be discarded
                Console.WriteLine($"  Conversion failed, status: {result.GetStatus()}");
                return false;
            }
            Console.WriteLine($"  PDF saved as {pdfPath}");
        }
        return true;
    }

    /// <summary>
    /// Example 5: Convert an email into an in-memory <see cref="CPDFDocument"/> and process it with the PDF SDK
    /// before saving: here an "ARCHIVED" stamp on every page and a document title.
    /// Use this path when the PDF is processed further; use ConvertToPdf when the PDF is the final result,
    /// which is faster and gives a smaller file.
    /// </summary>
    public bool Example5_ConvertEmailToCPDFDocumentAndPostProcess()
    {
        // Method: CEmailConverter.ConvertToCPDFDocument(string emailPath, out CPDFDocument document, ...)
        string pdfPath = OutputDirectory + "representative_archived.pdf";
        if (!RemovePreviousOutput(pdfPath))
            return false;

        using (CEmailResult result = CEmailConverter.ConvertToCPDFDocument(EmlFilePath, out CPDFDocument document))
        {
            PrintResult(result);
            if (!result.IsSuccess() || document == null)
            {
                Console.WriteLine($"  Conversion failed, status: {result.GetStatus()}, PDF error: {result.GetPdfError()}");
                return false;
            }

            // The document is owned by the caller and must be released
            try
            {
                // A small stamp at the top right of every page
                CPDFWatermark stamp = document.InitWatermark(C_Watermark_Type.WATERMARK_TYPE_TEXT);
                stamp.SetText("ARCHIVED " + DateTime.Now.ToString("yyyy-MM-dd"));
                stamp.SetFontName("Helvetica");
                stamp.SetFontSize(10);
                stamp.SetTextRGBColor(new byte[] { 0, 102, 51 });
                stamp.SetVertalign(C_Watermark_Vertalign.WATERMARK_VERTALIGN_TOP);
                stamp.SetHorizalign(C_Watermark_Horizalign.WATERMARK_HORIZALIGN_RIGHT);
                stamp.SetVertOffset(-12);
                stamp.SetHorizOffset(-16);
                stamp.SetPages("1-" + document.PageCount);
                stamp.SetFront(true);
                bool stamped = stamp.CreateWatermark();
                stamp.Release();
                if (!stamped)
                {
                    Console.WriteLine("  Cannot add the stamp");
                    return false;
                }

                CPDFInfo info = document.GetInfo();
                info.Title = "Archived email";
                document.SetInfo(info);

                if (!document.WriteToFilePath(pdfPath))
                {
                    Console.WriteLine("  Cannot save the PDF");
                    return false;
                }
                Console.WriteLine($"  {document.PageCount} page(s) stamped");
                Console.WriteLine($"  PDF saved as {pdfPath}");
                return true;
            }
            finally
            {
                document.Release();
            }
        }
    }
}
