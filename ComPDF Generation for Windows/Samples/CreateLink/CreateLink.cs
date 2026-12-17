using System;
using ComPDF.PDFGeneration.Kernel.Colors;
using ComPDF.PDFGeneration.Kernel.Geom;
using ComPDF.PDFGeneration.Kernel.Pdf;
using ComPDF.PDFGeneration.Kernel.Pdf.Action;
using ComPDF.PDFGeneration.Layout;
using ComPDF.PDFGeneration.Layout.Element;
using ComPDF.PDFGeneration.Layout.Properties;

/// <summary>
/// Links in a layout document: <see cref="CLink"/> is a text run with an action, here a URI. Named destinations
/// mark places in the document that links and page number fields can refer to.
/// </summary>
class CreateLinkExamples
{
    private static readonly CColor LinkBlue = new CDeviceRgb(26, 115, 232);
    private static readonly CColor Navy = new CDeviceRgb(18, 52, 86);

    static int Main(string[] args)
    {
        if (!SampleHelper.InitializeLibrary())
            return 1;

        Console.WriteLine("Create Link Examples");
        Console.WriteLine("=================================");
        Console.WriteLine();

        SampleHelper.Run("Example 1: Web and e-mail links", Example1_ExternalLinks);
        SampleHelper.Run("Example 2: Table of contents with internal links and page numbers", Example2_InternalLinks);

        return SampleHelper.Finish();
    }

    /// <summary>
    /// Example 1: Links to web pages and e-mail addresses. A link is drawn like other text, so give it a color and
    /// an underline to make it recognizable.
    /// </summary>
    static void Example1_ExternalLinks()
    {
        string pdfPath = SampleHelper.Output("CreateLink_1_external.pdf");
        using (CPdfWriter writer = new CPdfWriter(pdfPath))
        using (CDocument document = new CDocument(writer, CPageSize.A4))
        {
            document.Add(new CParagraph("External links").SetFontSize(18).SimulateBold().SetFontColor(Navy));

            // A URI given as a string
            document.Add(new CParagraph("Visit the ")
                .Add(new CLink("ComPDF website", "https://www.compdf.com").SetFontColor(LinkBlue).SetUnderline())
                .Add(" for documentation and downloads."));

            // A URI action, here a mailto: link
            CPdfAction mail = CPdfAction.CreateURI("mailto:support@compdf.com?subject=PDF%20Generation");
            document.Add(new CParagraph("Questions? Write to ")
                .Add(new CLink("support@compdf.com", mail).SetFontColor(LinkBlue).SetUnderline())
                .Add("."));

            // A link can be styled like any text run
            document.Add(new CParagraph()
                .SetMarginTop(16)
                .Add(new CLink("Download the SDK", "https://www.compdf.com/download")
                    .SetFontColor(CColorConstants.WHITE)
                    .SetBackgroundColor(LinkBlue)
                    .SimulateBold()));

            document.Close();
        }
        Console.WriteLine($"  PDF saved as {pdfPath}");
    }

    /// <summary>
    /// Example 2: Mark chapters with SetDestination, link to them with a "#name" URI, and show the page they land on
    /// with <see cref="CDynamicField.TargetPage"/>.
    /// </summary>
    static void Example2_InternalLinks()
    {
        string pdfPath = SampleHelper.Output("CreateLink_2_internal.pdf");
        string[] chapters = { "Introduction", "Installation", "Getting Started", "Reference" };

        using (CPdfWriter writer = new CPdfWriter(pdfPath))
        using (CDocument document = new CDocument(writer, CPageSize.A5))
        {
            document.Add(new CParagraph("Contents").SetFontSize(18).SimulateBold().SetFontColor(Navy));
            for (int i = 0; i < chapters.Length; i++)
            {
                string name = "chapter" + (i + 1);
                // A right-aligned tab stop at the right margin puts the page number at the end of the line
                document.Add(new CParagraph()
                    .AddTabStops(new CTabStop(420 - 72, CTabAlignment.RIGHT))
                    .Add(new CLink($"{i + 1}. {chapters[i]}", "#" + name).SetFontColor(LinkBlue))
                    .Add(new CTab())
                    .Add(CDynamicField.TargetPage(name)));
            }

            for (int i = 0; i < chapters.Length; i++)
            {
                document.Add(new CAreaBreak(CAreaBreakType.NEXT_PAGE));
                document.Add(new CParagraph($"{i + 1}. {chapters[i]}")
                    .SetFontSize(16)
                    .SimulateBold()
                    .SetDestination("chapter" + (i + 1)));
                document.Add(new CParagraph($"Content of the chapter \"{chapters[i]}\"."));
            }

            document.Close();
        }
        Console.WriteLine($"  PDF saved as {pdfPath}");
    }
}
