using System;
using System.IO;
using System.Linq;
using ComPDF.PDFGeneration.Kernel.Colors;
using ComPDF.PDFGeneration.Kernel.Geom;
using ComPDF.PDFGeneration.Kernel.Pdf;
using ComPDF.PDFGeneration.Layout;
using ComPDF.PDFGeneration.Layout.Element;
using ComPDF.PDFGeneration.Layout.Properties;
using LayoutFontProvider = ComPDF.PDFGeneration.Layout.Font.CFontProvider;

/// <summary>
/// Fonts and text styles in a layout document. Fonts are chosen by family name with SetFontFamily; a list of
/// families works like the CSS font-family property, and characters missing from all of them fall back to the
/// built-in fonts. Without a font provider the standard PDF fonts and the installed system fonts are available.
/// Note: <see cref="LayoutFontProvider"/> serves layout documents; HTML conversion uses
/// <c>ComPDF.PDFGeneration.CFontProvider</c> (see the ConvertToPdf sample).
/// </summary>
class FontsAndStylesExamples
{
    private static readonly CColor Navy = new CDeviceRgb(18, 52, 86);
    private static readonly CColor Gray = new CDeviceRgb(110, 110, 110);

    static int Main(string[] args)
    {
        if (!SampleHelper.InitializeLibrary())
            return 1;

        Console.WriteLine("Fonts and Styles Examples");
        Console.WriteLine("=================================");
        Console.WriteLine();

        SampleHelper.Run("Example 1: Standard and system fonts, Chinese text", Example1_Fonts);
        SampleHelper.Run("Example 2: Fonts shipped with the application", Example2_FontProvider);
        SampleHelper.Run("Example 3: Text styles and reusable CStyle", Example3_Styles);

        return SampleHelper.Finish();
    }

    static CParagraph Heading(string text)
    {
        return new CParagraph(text).SetFontSize(14).SimulateBold().SetFontColor(Navy).SetMarginTop(12);
    }

    /// <summary>
    /// Example 1: Use the standard PDF fonts and installed system fonts by name. Standard fonts are not embedded,
    /// which keeps the file small; other fonts are embedded as subsets of the characters used.
    /// </summary>
    static void Example1_Fonts()
    {
        string pdfPath = SampleHelper.Output("FontsAndStyles_1_fonts.pdf");
        using (CPdfWriter writer = new CPdfWriter(pdfPath))
        using (CDocument document = new CDocument(writer, CPageSize.A4))
        {
            // The default font of the whole document
            document.SetFontFamily("Helvetica").SetFontSize(11);

            document.Add(Heading("Standard PDF fonts"));
            document.Add(new CParagraph("Helvetica - the default sans-serif font"));
            document.Add(new CParagraph("Times-Roman - a serif font").SetFontFamily("Times-Roman"));
            document.Add(new CParagraph("Courier - a monospaced font").SetFontFamily("Courier"));

            document.Add(Heading("System fonts, with fallbacks for other platforms"));
            document.Add(new CParagraph("Georgia, or Times New Roman, or any serif font")
                .SetFontFamily("Georgia", "Times New Roman", "Liberation Serif", "serif"));

            document.Add(Heading("Chinese text"));
            document.Add(new CParagraph("黑体：PDF 生成 SDK 支持中文、English 与数字 2026 混排。")
                .SetFontFamily("Microsoft YaHei", "PingFang SC", "Noto Sans CJK SC", "sans-serif"));
            document.Add(new CParagraph("宋体：按列表顺序查找字体，使用第一个已安装的字体。")
                .SetFontFamily("SimSun", "Songti SC", "Noto Serif CJK SC", "serif"));

            document.Close();
        }
        Console.WriteLine($"  PDF saved as {pdfPath}");
    }

    /// <summary>
    /// Example 2: Register the fonts the document may use with a font provider, for example fonts shipped with the
    /// application, so that the output does not depend on the fonts installed on the server.
    /// </summary>
    static bool Example2_FontProvider()
    {
        // A font file of this computer stands in for a font shipped with the application
        string fontFile = FindFont("arial.ttf", "DejaVuSans.ttf", "LiberationSans-Regular.ttf", "Arial.ttf");
        if (fontFile == null)
        {
            Console.WriteLine("  No sample font found on this computer");
            return false;
        }

        string pdfPath = SampleHelper.Output("FontsAndStyles_2_font_provider.pdf");
        using (LayoutFontProvider fonts = new LayoutFontProvider())
        using (CPdfWriter writer = new CPdfWriter(pdfPath))
        using (CDocument document = new CDocument(writer, CPageSize.A4))
        {
            // AddFont(path) or AddFont(bytes) for single files, AddFont(path, faceIndex) for .ttc collections,
            // AddDirectory(dir) for a folder. A provider replaces the default fonts, so add the standard fonts too
            bool added = fonts.AddFont(fontFile);
            int standard = fonts.AddStandardPdfFonts();
            Console.WriteLine($"  Added {Path.GetFileName(fontFile)}: {added}; standard fonts: {standard}");
            document.SetFontProvider(fonts);

            // The family name is the one stored in the font file, not the file name
            string family = Path.GetFileNameWithoutExtension(fontFile).StartsWith("DejaVu") ? "DejaVu Sans"
                : Path.GetFileNameWithoutExtension(fontFile).StartsWith("Liberation") ? "Liberation Sans" : "Arial";
            document.Add(Heading("Fonts from a font provider"));
            document.Add(new CParagraph($"{family}, registered from {Path.GetFileName(fontFile)}").SetFontFamily(family));
            document.Add(new CParagraph("Courier, one of the standard fonts").SetFontFamily("Courier"));

            document.Close();
        }
        Console.WriteLine($"  PDF saved as {pdfPath}");
        return true;
    }

    /// <summary>Returns the first of the given font files found in the system font directories.</summary>
    static string FindFont(params string[] names)
    {
        string[] directories =
        {
            Environment.GetFolderPath(Environment.SpecialFolder.Fonts),
            "/usr/share/fonts", "/Library/Fonts", "/System/Library/Fonts/Supplemental"
        };
        foreach (string directory in directories.Where(Directory.Exists))
        {
            foreach (string name in names)
            {
                string found = Directory.EnumerateFiles(directory, name, SearchOption.AllDirectories).FirstOrDefault();
                if (found != null)
                    return found;
            }
        }
        return null;
    }

    /// <summary>
    /// Example 3: Text decorations and spacing, and a <see cref="CStyle"/> that applies the same properties to many
    /// elements; properties set on an element override those of its styles.
    /// </summary>
    static void Example3_Styles()
    {
        string pdfPath = SampleHelper.Output("FontsAndStyles_3_styles.pdf");
        using (CPdfWriter writer = new CPdfWriter(pdfPath))
        using (CDocument document = new CDocument(writer, CPageSize.A4))
        {
            document.Add(Heading("Text runs"));
            document.Add(new CParagraph()
                .SetFontSize(12)
                .Add(new CText("Bold ").SimulateBold())
                .Add(new CText("Italic ").SimulateItalic())
                .Add(new CText("Underline").SetUnderline())
                .Add(" ")
                .Add(new CText("Strikethrough").SetLineThrough())
                .Add(" ")
                .Add(new CText("Red").SetFontColor(CColorConstants.RED))
                .Add(" ")
                .Add(new CText("50% opacity").SetFontColor(Navy, 0.5f)));

            document.Add(new CParagraph("Character spacing 2 pt").SetCharacterSpacing(2));
            document.Add(new CParagraph("Word spacing 8 pt between the words").SetWordSpacing(8));
            document.Add(new CParagraph("Line height 1.8 times the font size. The text of this paragraph is long enough " +
                                        "to wrap, so that the spacing between its lines can be seen.")
                .SetMultipliedLeading(1.8f));

            document.Add(Heading("Reusable styles"));
            CStyle note = new CStyle()
                .SetFontSize(10)
                .SetFontColor(Gray)
                .SimulateItalic()
                .SetMarginLeft(20);
            CStyle warning = new CStyle()
                .SetFontColor(new CDeviceRgb(192, 57, 43))
                .SimulateBold();

            document.Add(new CParagraph("A note uses the note style.").AddStyle(note));
            document.Add(new CParagraph("Another note, with the same style.").AddStyle(note));
            document.Add(new CParagraph("A note that is also a warning: both styles apply.").AddStyle(note).AddStyle(warning));
            document.Add(new CParagraph("A note whose own font size overrides the style.").AddStyle(note).SetFontSize(14));

            document.Close();
        }
        Console.WriteLine($"  PDF saved as {pdfPath}");
    }
}
