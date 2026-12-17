using System;
using System.IO;
using System.Linq;
using ComPDF.PDFGeneration.Kernel.Colors;
using ComPDF.PDFGeneration.Kernel.Geom;
using ComPDF.PDFGeneration.Kernel.Pdf;
using ComPDF.PDFGeneration.Layout;
using ComPDF.PDFGeneration.Layout.Element;
using ComPDF.PDFGeneration.Layout.Properties;
using ComPDFKit.PDFDocument;
using ComPDFKit.PDFWatermark;

/// <summary>
/// The ways to get the PDF of a layout document, and how to choose between them:
/// <list type="bullet">
/// <item><c>new CDocument(new CPdfWriter(path or stream))</c> + <c>Close()</c>: the built-in PDF writer writes
/// the final PDF. Fastest and smallest; use it when the PDF is the end result.</item>
/// <item><c>new CDocument()</c> + <c>Save(path or stream)</c> or <c>ToCPDFDocument()</c>: the document is drawn
/// into the PDF SDK. Use it when the PDF is processed further with the PDF SDK: watermarks, merging, metadata,
/// annotations, security, and so on.</item>
/// </list>
/// </summary>
class OutputAndPostProcessExamples
{
    private static readonly CColor Navy = new CDeviceRgb(18, 52, 86);

    static int Main(string[] args)
    {
        if (!SampleHelper.InitializeLibrary())
            return 1;

        Console.WriteLine("Output and Post-Processing Examples");
        Console.WriteLine("=================================");
        Console.WriteLine();

        SampleHelper.Run("Example 1: Write a PDF file with CPdfWriter", Example1_WriteFile);
        SampleHelper.Run("Example 2: Write a PDF to a stream with CPdfWriter", Example2_WriteStream);
        SampleHelper.Run("Example 3: Save a document without a writer", Example3_SaveWithoutWriter);
        SampleHelper.Run("Example 4: Export to CPDFDocument and post-process", Example4_ExportAndPostProcess);

        return SampleHelper.Finish();
    }

    /// <summary>Adds the same sample content to a document.</summary>
    static void AddContent(CDocument document, string title)
    {
        document.Add(new CParagraph(title).SetFontSize(20).SimulateBold().SetFontColor(Navy));
        document.Add(new CParagraph("Generated " + DateTime.Now.ToString("yyyy-MM-dd HH:mm")));
        for (int i = 1; i <= 3; i++)
        {
            document.Add(new CParagraph($"Paragraph {i}: a layout document is built from elements and laid out into pages.")
                .SetTextAlignment(CTextAlignment.JUSTIFIED));
        }
    }

    /// <summary>
    /// Example 1: Write to a file. The file is written when Close is called, through a temporary file, so an
    /// existing file is replaced only by a complete PDF.
    /// </summary>
    static void Example1_WriteFile()
    {
        string pdfPath = SampleHelper.Output("OutputAndPostProcess_1_file.pdf");
        using (CPdfWriter writer = new CPdfWriter(pdfPath))
        using (CDocument document = new CDocument(writer, CPageSize.A4))
        {
            AddContent(document, "Written with CPdfWriter(path)");
            document.Close();
        }
        Console.WriteLine($"  PDF saved as {pdfPath} ({new FileInfo(pdfPath).Length} bytes)");
    }

    /// <summary>
    /// Example 2: Write to a stream, for example a web response. The stream receives the PDF on Close, from its
    /// current position, and is not closed by the writer.
    /// </summary>
    static void Example2_WriteStream()
    {
        byte[] pdfBytes;
        using (MemoryStream output = new MemoryStream())
        {
            using (CPdfWriter writer = new CPdfWriter(output))
            using (CDocument document = new CDocument(writer, CPageSize.A4))
            {
                AddContent(document, "Written with CPdfWriter(stream)");
                document.Close();
            }
            pdfBytes = output.ToArray();
        }
        Console.WriteLine($"  PDF created in memory: {pdfBytes.Length} bytes");

        string pdfPath = SampleHelper.Output("OutputAndPostProcess_2_stream.pdf");
        File.WriteAllBytes(pdfPath, pdfBytes);
        Console.WriteLine($"  PDF saved as {pdfPath}");
    }

    /// <summary>
    /// Example 3: A document constructed without a writer is drawn into the PDF SDK and saved with Save. Save and
    /// ToCPDFDocument can be called once; CanExportCPDFDocument tells whether that is still possible.
    /// </summary>
    static void Example3_SaveWithoutWriter()
    {
        string pdfPath = SampleHelper.Output("OutputAndPostProcess_3_save.pdf");
        using (CDocument document = new CDocument(CPageSize.A4))
        {
            AddContent(document, "Saved with CDocument.Save");
            Console.WriteLine($"  Can export before saving: {document.CanExportCPDFDocument()}");
            document.Save(pdfPath);
            Console.WriteLine($"  Can export after saving: {document.CanExportCPDFDocument()}");
        }

        // A document with a CPdfWriter is written by the built-in writer and can never be exported
        using (MemoryStream output = new MemoryStream())
        using (CPdfWriter writer = new CPdfWriter(output))
        using (CDocument withWriter = new CDocument(writer))
        {
            Console.WriteLine($"  Can export a document with a CPdfWriter: {withWriter.CanExportCPDFDocument()}");
        }
        Console.WriteLine($"  PDF saved as {pdfPath}");
    }

    /// <summary>
    /// Example 4: Export two layout documents to <see cref="CPDFDocument"/>, merge them, add a watermark and
    /// document properties with the PDF SDK, and save once. Exported documents are owned by the caller and must be
    /// released.
    /// </summary>
    static bool Example4_ExportAndPostProcess()
    {
        string pdfPath = SampleHelper.Output("OutputAndPostProcess_4_post_processed.pdf");
        CPDFDocument report = null;
        CPDFDocument appendix = null;
        try
        {
            using (CDocument document = new CDocument(CPageSize.A4))
            {
                AddContent(document, "Report");
                // ToCPDFDocument closes the document if needed
                report = document.ToCPDFDocument();
            }
            using (CDocument document = new CDocument(CPageSize.A4))
            {
                AddContent(document, "Appendix");
                appendix = document.ToCPDFDocument();
            }

            // Merge: append all pages of the appendix
            if (!report.ImportPages(appendix, "1-" + appendix.PageCount))
            {
                Console.WriteLine("  Cannot merge the documents");
                return false;
            }

            // Watermark on every page
            CPDFWatermark watermark = report.InitWatermark(C_Watermark_Type.WATERMARK_TYPE_TEXT);
            watermark.SetText("INTERNAL");
            watermark.SetFontName("Helvetica");
            watermark.SetFontSize(60);
            watermark.SetTextRGBColor(new byte[] { 41, 128, 185 });
            watermark.SetOpacity(50);
            watermark.SetRotation(45);
            watermark.SetVertalign(C_Watermark_Vertalign.WATERMARK_VERTALIGN_CENTER);
            watermark.SetHorizalign(C_Watermark_Horizalign.WATERMARK_HORIZALIGN_CENTER);
            watermark.SetPages("1-" + report.PageCount);
            bool watermarked = watermark.CreateWatermark();
            watermark.Release();
            if (!watermarked)
            {
                Console.WriteLine("  Cannot add the watermark");
                return false;
            }

            // Document properties
            CPDFInfo info = report.GetInfo();
            info.Title = "Report with appendix";
            info.Author = "PDF Generation Samples";
            report.SetInfo(info);

            if (!report.WriteToFilePath(pdfPath))
            {
                Console.WriteLine("  Cannot save the PDF");
                return false;
            }
            Console.WriteLine($"  {report.PageCount} page(s): merged, watermarked, with properties");
            Console.WriteLine($"  PDF saved as {pdfPath}");
            return true;
        }
        finally
        {
            appendix?.Release();
            report?.Release();
        }
    }
}
