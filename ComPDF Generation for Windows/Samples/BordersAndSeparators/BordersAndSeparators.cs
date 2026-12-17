using System;
using ComPDF.PDFGeneration.Kernel.Colors;
using ComPDF.PDFGeneration.Kernel.Geom;
using ComPDF.PDFGeneration.Kernel.Pdf;
using ComPDF.PDFGeneration.Kernel.Pdf.Canvas.Draw;
using ComPDF.PDFGeneration.Layout;
using ComPDF.PDFGeneration.Layout.Borders;
using ComPDF.PDFGeneration.Layout.Element;
using ComPDF.PDFGeneration.Layout.Properties;

/// <summary>
/// Borders, rounded corners and backgrounds of block elements, horizontal separator lines, and tab leaders.
/// </summary>
class BordersAndSeparatorsExamples
{
    private static readonly CColor Navy = new CDeviceRgb(18, 52, 86);
    private static readonly CColor Blue = new CDeviceRgb(41, 128, 185);
    private static readonly CColor Gray = new CDeviceRgb(130, 130, 130);
    private static readonly CColor Light = new CDeviceRgb(242, 246, 250);

    static int Main(string[] args)
    {
        if (!SampleHelper.InitializeLibrary())
            return 1;

        Console.WriteLine("Borders and Separators Examples");
        Console.WriteLine("=================================");
        Console.WriteLine();

        SampleHelper.Run("Example 1: Border styles, sides and rounded corners", Example1_Borders);
        SampleHelper.Run("Example 2: Separator lines and tab leaders", Example2_Separators);

        return SampleHelper.Finish();
    }

    static CParagraph Heading(string text)
    {
        return new CParagraph(text).SetFontSize(14).SimulateBold().SetFontColor(Navy).SetMarginTop(14);
    }

    /// <summary>
    /// Example 1: The five border styles, borders on single sides, and rounded corners. Borders, backgrounds and
    /// corners apply to paragraphs, divs, cells, tables, lists and images alike.
    /// </summary>
    static void Example1_Borders()
    {
        string pdfPath = SampleHelper.Output("BordersAndSeparators_1_borders.pdf");
        using (CPdfWriter writer = new CPdfWriter(pdfPath))
        using (CDocument document = new CDocument(writer, CPageSize.A4))
        {
            document.Add(Heading("Border styles"));
            CBorder[] borders =
            {
                new CSolidBorder(Navy, 1.5f),
                new CDashedBorder(Blue, 1.5f),
                new CDottedBorder(new CDeviceRgb(39, 174, 96), 1.5f),
                new CDoubleBorder(new CDeviceRgb(142, 68, 173), 3),
                new CRoundDotsBorder(new CDeviceRgb(211, 84, 0), 2)
            };
            string[] names = { "Solid", "Dashed", "Dotted", "Double", "RoundDots" };
            for (int i = 0; i < borders.Length; i++)
            {
                document.Add(new CParagraph(names[i])
                    .SetBorder(borders[i])
                    .SetPadding(8)
                    .SetMarginBottom(8)
                    .SetWidth(CUnitValue.CreatePercentValue(50)));
            }

            document.Add(Heading("Single sides"));
            // A note with a colored bar on the left
            document.Add(new CParagraph("Note: a thick border on the left side only, with a background.")
                .SetBorderLeft(new CSolidBorder(Blue, 4))
                .SetBackgroundColor(Light)
                .SetPadding(8));
            // A heading underlined by a bottom border
            document.Add(new CParagraph("Underlined by a bottom border")
                .SetBorderBottom(new CSolidBorder(Navy, 1))
                .SetPaddingBottom(3)
                .SetMarginTop(10));

            document.Add(Heading("Rounded corners"));
            document.Add(new CDiv()
                .SetBorder(new CSolidBorder(Blue, 1))
                .SetBorderRadius(new CBorderRadius(10))
                .SetBackgroundColor(Light)
                .SetPadding(12)
                .Add(new CParagraph("A card with rounded corners").SimulateBold())
                .Add(new CParagraph("All corners have a 10 pt radius.")));
            // Different radii per corner
            document.Add(new CParagraph("Only the top-left and bottom-right corners are rounded.")
                .SetMarginTop(10)
                .SetBackgroundColor(Navy)
                .SetFontColor(CColorConstants.WHITE)
                .SetPadding(10)
                .SetBorderTopLeftRadius(new CBorderRadius(14))
                .SetBorderBottomRightRadius(new CBorderRadius(14)));

            document.Close();
        }
        Console.WriteLine($"  PDF saved as {pdfPath}");
    }

    /// <summary>
    /// Example 2: CLineSeparator draws a horizontal line with a solid, dashed or dotted line drawer; the same line
    /// drawers fill the space before a tab stop, for example the dotted leaders of a table of contents.
    /// </summary>
    static void Example2_Separators()
    {
        string pdfPath = SampleHelper.Output("BordersAndSeparators_2_separators.pdf");
        using (CPdfWriter writer = new CPdfWriter(pdfPath))
        using (CDocument document = new CDocument(writer, CPageSize.A4))
        {
            document.Add(Heading("Separator lines"));

            document.Add(new CParagraph("Solid, 1 pt"));
            document.Add(new CLineSeparator(new CSolidLine(1)));

            CDashedLine dashed = new CDashedLine(1.5f);
            dashed.SetColor(Blue);
            document.Add(new CParagraph("Dashed, 1.5 pt, blue").SetMarginTop(10));
            document.Add(new CLineSeparator(dashed));

            CDottedLine dotted = new CDottedLine(2, 3);
            dotted.SetColor(Gray);
            document.Add(new CParagraph("Dotted, 2 pt dots with a 3 pt gap").SetMarginTop(10));
            document.Add(new CLineSeparator(dotted));

            // A short separator: 40 % of the width, centered
            document.Add(new CParagraph("Solid, 40 % wide, centered").SetMarginTop(10));
            document.Add(new CLineSeparator(new CSolidLine(2))
                .SetWidth(CUnitValue.CreatePercentValue(40))
                .SetHorizontalAlignment(CHorizontalAlignment.CENTER));

            document.Add(Heading("Tab leaders"));
            CDottedLine leader = new CDottedLine(0.8f);
            leader.SetColor(Gray);
            // Content width of A4 with the default 36 pt margins: 595 - 72 = 523 pt
            CTabStop pageNumberStop = new CTabStop(523, CTabAlignment.RIGHT, leader);
            string[,] entries = { { "1. Introduction", "1" }, { "2. Installation", "4" }, { "3. Reference", "12" } };
            for (int i = 0; i < entries.GetLength(0); i++)
            {
                document.Add(new CParagraph()
                    .AddTabStops(pageNumberStop)
                    .Add(entries[i, 0])
                    .Add(new CTab())
                    .Add(entries[i, 1]));
            }

            document.Close();
        }
        Console.WriteLine($"  PDF saved as {pdfPath}");
    }
}
