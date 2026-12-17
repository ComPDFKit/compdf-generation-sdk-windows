using System;
using ComPDF.PDFGeneration.Kernel.Colors;
using ComPDF.PDFGeneration.Kernel.Geom;
using ComPDF.PDFGeneration.Kernel.Pdf;
using ComPDF.PDFGeneration.Layout;
using ComPDF.PDFGeneration.Layout.Borders;
using ComPDF.PDFGeneration.Layout.Element;
using ComPDF.PDFGeneration.Layout.Properties;

/// <summary>
/// Page setup of a layout document: page size and orientation, margins, page and section breaks, keeping content
/// together, page number fields and text placed at absolute positions. Coordinates and sizes are in points
/// (1/72 inch); the origin of a page is its bottom-left corner.
/// </summary>
class PageLayoutExamples
{
    private static readonly CColor Navy = new CDeviceRgb(18, 52, 86);
    private static readonly CColor Gray = new CDeviceRgb(110, 110, 110);

    static int Main(string[] args)
    {
        if (!SampleHelper.InitializeLibrary())
            return 1;

        Console.WriteLine("Page Layout Examples");
        Console.WriteLine("=================================");
        Console.WriteLine();

        SampleHelper.Run("Example 1: Page size, orientation and margins", Example1_PageSizeAndMargins);
        SampleHelper.Run("Example 2: Page breaks and sections with different page sizes", Example2_BreaksAndSections);
        SampleHelper.Run("Example 3: Keep content together", Example3_KeepTogether);
        SampleHelper.Run("Example 4: Page numbers and text at absolute positions", Example4_PageNumbersAndAbsoluteText);

        return SampleHelper.Finish();
    }

    static CParagraph Heading(string text)
    {
        return new CParagraph(text).SetFontSize(18).SimulateBold().SetFontColor(Navy).SetMarginBottom(8);
    }

    static CParagraph Filler(int index)
    {
        return new CParagraph($"{index}. The layout engine flows content from page to page: when a paragraph does " +
                              "not fit in the remaining space, it continues on the next page with the same page size " +
                              "and margins.").SetTextAlignment(CTextAlignment.JUSTIFIED);
    }

    /// <summary>
    /// Example 1: Choose the page size in the constructor (predefined sizes, a custom size, or Rotate() for
    /// landscape) and the margins with SetMargins. The default is A4 portrait with 36 pt margins.
    /// </summary>
    static void Example1_PageSizeAndMargins()
    {
        string pdfPath = SampleHelper.Output("PageLayout_1_size_margins.pdf");
        using (CPdfWriter writer = new CPdfWriter(pdfPath))
        using (CDocument document = new CDocument(writer, CPageSize.A5.Rotate()))
        {
            // Top, right, bottom, left
            document.SetMargins(30, 40, 30, 40);

            document.Add(Heading("A5 landscape with custom margins"));
            CRectangle area = document.GetPageEffectiveArea(CPageSize.A5.Rotate());
            document.Add(new CParagraph(
                $"Page: {CPageSize.A5.Rotate().GetWidth()} x {CPageSize.A5.Rotate().GetHeight()} pt. " +
                $"Content area: {area.GetWidth()} x {area.GetHeight()} pt, starting at ({area.GetX()}, {area.GetY()})."));
            document.Add(new CParagraph(
                "Other sizes: CPageSize.A4, LETTER, LEGAL, A3 ... or new CPageSize(width, height) for a custom size, " +
                "for example a 4 x 6 inch label: new CPageSize(288, 432).").SetFontColor(Gray));

            // The content area outlined with a border
            document.Add(new CDiv()
                .SetBorder(new CDashedBorder(Gray, 1))
                .SetHeight(80)
                .SetMarginTop(12)
                .Add(new CParagraph("This box spans the full content width between the margins.")
                    .SetTextAlignment(CTextAlignment.CENTER)
                    .SetMarginTop(30)));

            document.Close();
        }
        Console.WriteLine($"  PDF saved as {pdfPath}");
    }

    /// <summary>
    /// Example 2: CAreaBreak starts a new page with the current page size; CSectionBreak starts a new section, which
    /// can change the page size or orientation, for example for a wide table in a portrait document.
    /// </summary>
    static void Example2_BreaksAndSections()
    {
        string pdfPath = SampleHelper.Output("PageLayout_2_breaks_sections.pdf");
        using (CPdfWriter writer = new CPdfWriter(pdfPath))
        using (CDocument document = new CDocument(writer, CPageSize.A4))
        {
            document.Add(Heading("Section 1, page 1: A4 portrait"));
            document.Add(new CParagraph("A CAreaBreak follows: the next content starts on a new page."));

            document.Add(new CAreaBreak(CAreaBreakType.NEXT_PAGE));
            document.Add(Heading("Section 1, page 2: still A4 portrait"));
            document.Add(new CParagraph("A CSectionBreak with A4 landscape follows."));

            document.Add(new CSectionBreak(CSectionBreakType.NEXT_PAGE, CPageSize.A4.Rotate()));
            document.Add(Heading("Section 2: A4 landscape"));
            document.Add(new CParagraph("Use a landscape section for wide content such as tables or charts."));

            document.Add(new CSectionBreak(CSectionBreakType.NEXT_PAGE, CPageSize.A5));
            document.Add(Heading("Section 3: A5 portrait"));
            document.Add(new CParagraph("Each section can have its own page size."));

            document.Close();
        }
        Console.WriteLine($"  PDF saved as {pdfPath}");
    }

    /// <summary>
    /// Example 3: Keep a block on one page with SetKeepTogether, and keep a heading on the same page as the
    /// content that follows it with SetKeepWithNext.
    /// </summary>
    static void Example3_KeepTogether()
    {
        string pdfPath = SampleHelper.Output("PageLayout_3_keep_together.pdf");
        using (CPdfWriter writer = new CPdfWriter(pdfPath))
        using (CDocument document = new CDocument(writer, CPageSize.A5))
        {
            document.Add(Heading("Keep together"));
            for (int i = 1; i <= 7; i++)
            {
                document.Add(Filler(i));
            }

            // This heading would be the last line of page 1; KeepWithNext moves it to page 2 with its box
            document.Add(new CParagraph("A heading that stays with its box")
                .SimulateBold()
                .SetKeepWithNext(true));

            // The box does not fit in the remaining space of page 1; KeepTogether moves it to page 2 as a whole
            CDiv box = new CDiv()
                .SetKeepTogether(true)
                .SetBackgroundColor(new CDeviceRgb(242, 246, 250))
                .SetBorder(new CSolidBorder(Navy, 1))
                .SetPadding(10);
            for (int i = 1; i <= 6; i++)
            {
                box.Add(new CParagraph($"Line {i} of a block that must not be split across pages."));
            }
            document.Add(box);

            document.Close();
        }
        Console.WriteLine($"  PDF saved as {pdfPath}");
    }

    /// <summary>
    /// Example 4: CDynamicField inserts numbers that are known only after layout: the page number, the number of
    /// pages, the section number and the page of a named destination. ShowTextAligned draws text at an absolute
    /// position on a given page.
    /// </summary>
    static void Example4_PageNumbersAndAbsoluteText()
    {
        string pdfPath = SampleHelper.Output("PageLayout_4_page_numbers.pdf");
        using (CPdfWriter writer = new CPdfWriter(pdfPath))
        using (CDocument document = new CDocument(writer, CPageSize.A5))
        {
            document.Add(Heading("Page numbers"));
            document.Add(new CParagraph("This document has ")
                .Add(new CDynamicField(CPageField.TotalPages))
                .Add(" pages. The summary is on page ")
                .Add(CDynamicField.TargetPage("summary"))
                .Add("."));

            for (int i = 1; i <= 10; i++)
            {
                document.Add(Filler(i));
            }

            // The target of the TargetPage field above
            document.Add(new CParagraph("Summary").SimulateBold().SetDestination("summary"));
            document.Add(new CParagraph("You are on page ")
                .Add(new CDynamicField(CPageField.PageNumber))
                .Add(" of ")
                .Add(new CDynamicField(CPageField.TotalPages))
                .Add(", in section ")
                .Add(new CDynamicField(CPageField.SectionNumber))
                .Add("."));

            // Absolute text: a rotated "DRAFT" mark on page 1, and a line at the bottom of the current page, which is
            // the last page laid out so far
            // (x, y is the anchor point; the alignments say which point of the text is placed there)
            document.ShowTextAligned(new CParagraph("DRAFT").SetFontSize(60).SetFontColor(new CDeviceRgb(230, 200, 200)),
                210, 300, 1, CTextAlignment.CENTER, CVerticalAlignment.MIDDLE, (float)(Math.PI / 4));
            document.ShowTextAligned("Printed " + DateTime.Now.ToString("yyyy-MM-dd"), 384, 20, CTextAlignment.RIGHT);

            document.Close();
        }
        Console.WriteLine($"  PDF saved as {pdfPath}");
    }
}
