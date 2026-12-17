using System;
using ComPDF.PDFGeneration.Kernel.Colors;
using ComPDF.PDFGeneration.Kernel.Geom;
using ComPDF.PDFGeneration.Kernel.Pdf;
using ComPDF.PDFGeneration.Layout;
using ComPDF.PDFGeneration.Layout.Element;
using ComPDF.PDFGeneration.Layout.Properties;

/// <summary>
/// Footnotes: a <see cref="CFootnoteAnchor"/> in the text places a marker there and its <see cref="CFootnote"/> at
/// the bottom of the same page. Anchors without a marker are numbered automatically.
/// </summary>
class FootnotesExamples
{
    private static readonly CColor Navy = new CDeviceRgb(18, 52, 86);

    static int Main(string[] args)
    {
        if (!SampleHelper.InitializeLibrary())
            return 1;

        Console.WriteLine("Footnotes Examples");
        Console.WriteLine("=================================");
        Console.WriteLine();

        SampleHelper.Run("Example 1: Numbered footnotes and custom markers", Example1_Footnotes);
        SampleHelper.Run("Example 2: Footnotes across several pages", Example2_FootnotesAcrossPages);

        return SampleHelper.Finish();
    }

    /// <summary>
    /// Example 1: Automatically numbered footnotes, a footnote with a custom marker, and a footnote whose body is a
    /// styled paragraph.
    /// </summary>
    static void Example1_Footnotes()
    {
        string pdfPath = SampleHelper.Output("Footnotes_1_basic.pdf");
        using (CPdfWriter writer = new CPdfWriter(pdfPath))
        using (CDocument document = new CDocument(writer, CPageSize.A5))
        {
            document.Add(new CParagraph("Footnotes").SetFontSize(18).SimulateBold().SetFontColor(Navy));

            document.Add(new CParagraph()
                .SetMultipliedLeading(1.4f)
                .Add("PDF Generation lays out documents in pages")
                .Add(new CFootnoteAnchor(new CFootnote("A page is laid out when the content that fills it is known.")))
                .Add(" and places footnotes at the bottom of the page that refers to them")
                .Add(new CFootnoteAnchor(new CFootnote("Footnotes are numbered in the order of their anchors.")))
                .Add("."));

            document.Add(new CParagraph()
                .SetMultipliedLeading(1.4f)
                .Add("A footnote can use its own marker")
                .Add(new CFootnoteAnchor("*", new CFootnote("This footnote uses \"*\" instead of a number.")))
                .Add(" or a styled body")
                .Add(new CFootnoteAnchor(new CFootnote(new CParagraph()
                    .Add(new CText("Source: ").SimulateBold())
                    .Add(new CText("ComPDF documentation, 2026.").SimulateItalic()))))
                .Add("."));

            document.Close();
        }
        Console.WriteLine($"  PDF saved as {pdfPath}");
    }

    /// <summary>
    /// Example 2: In a longer text, each footnote is placed on the page of its anchor; the body text makes room
    /// for the footnotes of its page.
    /// </summary>
    static void Example2_FootnotesAcrossPages()
    {
        string pdfPath = SampleHelper.Output("Footnotes_2_pages.pdf");
        using (CPdfWriter writer = new CPdfWriter(pdfPath))
        using (CDocument document = new CDocument(writer, CPageSize.A5))
        {
            document.Add(new CParagraph("Footnotes across pages").SetFontSize(18).SimulateBold().SetFontColor(Navy));
            for (int i = 1; i <= 12; i++)
            {
                document.Add(new CParagraph()
                    .SetTextAlignment(CTextAlignment.JUSTIFIED)
                    .Add($"Paragraph {i}. The body text flows from page to page while every footnote stays with ")
                    .Add("the page of its anchor")
                    .Add(new CFootnoteAnchor(new CFootnote($"Footnote of paragraph {i}.")))
                    .Add(", so a reader finds the note below the text it explains."));
            }
            document.Close();
        }
        Console.WriteLine($"  PDF saved as {pdfPath}");
    }
}
