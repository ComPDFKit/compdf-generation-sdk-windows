using System;
using System.IO;
using System.Text;
using ComPDF.PDFGeneration.IO.Image;
using ComPDF.PDFGeneration.Kernel.Colors;
using ComPDF.PDFGeneration.Kernel.Geom;
using ComPDF.PDFGeneration.Kernel.Pdf;
using ComPDF.PDFGeneration.Layout;
using ComPDF.PDFGeneration.Layout.Borders;
using ComPDF.PDFGeneration.Layout.Element;
using ComPDF.PDFGeneration.Layout.Properties;

/// <summary>
/// Images in a layout document: <see cref="CImageDataFactory"/> loads PNG, JPEG, GIF, WebP and SVG images from a
/// file, from bytes or from a URL, and <see cref="CImage"/> places and sizes them.
/// </summary>
class CreateImageExamples
{
    private static readonly CColor Navy = new CDeviceRgb(18, 52, 86);
    private static readonly CColor Gray = new CDeviceRgb(110, 110, 110);

    static int Main(string[] args)
    {
        if (!SampleHelper.InitializeLibrary())
            return 1;

        Console.WriteLine("Create Image Examples");
        Console.WriteLine("=================================");
        Console.WriteLine();

        SampleHelper.Run("Example 1: Images from files, scaled and aligned", Example1_ImagesFromFiles);
        SampleHelper.Run("Example 2: Images from bytes, including SVG", Example2_ImagesFromBytes);
        SampleHelper.Run("Example 3: Fit an image into a fixed box", Example3_ObjectFit);
        SampleHelper.Run("Example 4: Place an image at a fixed position", Example4_FixedPosition);

        return SampleHelper.Finish();
    }

    /// <summary>
    /// Example 1: Load images from files. Unless it is scaled, an image is drawn at 96 pixels per inch, like in
    /// HTML: a 400-pixel-wide image is 300 points wide. An image wider than the page is scaled down automatically.
    /// </summary>
    static void Example1_ImagesFromFiles()
    {
        string pdfPath = SampleHelper.Output("CreateImage_1_files.pdf");
        using (CPdfWriter writer = new CPdfWriter(pdfPath))
        using (CDocument document = new CDocument(writer, CPageSize.A4))
        {
            document.Add(new CParagraph("Images from files").SetFontSize(18).SimulateBold().SetFontColor(Navy));

            CImageData logo = CImageDataFactory.Create(SampleHelper.Input("images/logo.png"));

            // Natural size
            CImage natural = new CImage(logo);
            document.Add(new CParagraph($"Natural size: {natural.GetImageWidth()} x {natural.GetImageHeight()} pixels").SetFontColor(Gray));
            document.Add(natural);

            // Scaled to fit a box in points, keeping the aspect ratio. A paragraph aligns the image like text
            document.Add(new CParagraph("ScaleToFit(150, 150), centered").SetFontColor(Gray).SetMarginTop(16));
            document.Add(new CParagraph()
                .SetTextAlignment(CTextAlignment.CENTER)
                .Add(new CImage(logo).ScaleToFit(150, 150)));

            // Scaled by a factor, with a border and padding, right aligned
            document.Add(new CParagraph("Scale(0.5, 0.5), with a border, right aligned").SetFontColor(Gray).SetMarginTop(16));
            document.Add(new CParagraph()
                .SetTextAlignment(CTextAlignment.RIGHT)
                .Add(new CImage(CImageDataFactory.Create(SampleHelper.Input("images/compdfkit.png")))
                    .Scale(0.5f, 0.5f)
                    .SetBorder(new CSolidBorder(Navy, 1))
                    .SetPadding(4)));

            // An image inside text: a leaf element added to a paragraph
            document.Add(new CParagraph("Inline image ")
                .SetMarginTop(16)
                .Add(new CImage(CImageDataFactory.Create(SampleHelper.Input("images/invoice.png"))).ScaleToFit(60, 14))
                .Add(" inside a line of text."));

            document.Close();
        }
        Console.WriteLine($"  PDF saved as {pdfPath}");
    }

    /// <summary>
    /// Example 2: Load images from bytes, for example from a database or a web response. SVG markup is drawn as
    /// vector graphics.
    /// </summary>
    static void Example2_ImagesFromBytes()
    {
        string pdfPath = SampleHelper.Output("CreateImage_2_bytes.pdf");
        byte[] pngBytes = File.ReadAllBytes(SampleHelper.Input("images/logo.png"));
        string svg =
            "<svg xmlns='http://www.w3.org/2000/svg' width='240' height='120' viewBox='0 0 240 120'>" +
            "<rect width='240' height='120' rx='8' fill='#f4f7fb' stroke='#c8d6e5'/>" +
            "<rect x='20' y='60' width='30' height='45' fill='#2980b9'/>" +
            "<rect x='65' y='40' width='30' height='65' fill='#3498db'/>" +
            "<rect x='110' y='25' width='30' height='80' fill='#1abc9c'/>" +
            "<rect x='155' y='50' width='30' height='55' fill='#f39c12'/>" +
            "<rect x='200' y='15' width='30' height='90' fill='#123456'/>" +
            "</svg>";

        using (CPdfWriter writer = new CPdfWriter(pdfPath))
        using (CDocument document = new CDocument(writer, CPageSize.A4))
        {
            document.Add(new CParagraph("Images from bytes").SetFontSize(18).SimulateBold().SetFontColor(Navy));

            document.Add(new CParagraph("PNG bytes").SetFontColor(Gray));
            document.Add(new CImage(CImageDataFactory.Create(pngBytes)).ScaleToFit(200, 60));

            document.Add(new CParagraph("SVG markup, drawn as vector graphics").SetFontColor(Gray).SetMarginTop(16));
            document.Add(new CImage(CImageDataFactory.Create(Encoding.UTF8.GetBytes(svg))).ScaleToFit(360, 180));

            document.Close();
        }
        Console.WriteLine($"  PDF saved as {pdfPath}");
    }

    /// <summary>
    /// Example 3: Give an image a fixed width and height and choose how it fills the box with
    /// <see cref="CObjectFit"/>, like the CSS object-fit property.
    /// </summary>
    static void Example3_ObjectFit()
    {
        string pdfPath = SampleHelper.Output("CreateImage_3_object_fit.pdf");
        CImageData logo = CImageDataFactory.Create(SampleHelper.Input("images/logo.png"));
        CObjectFit[] fits = { CObjectFit.FILL, CObjectFit.CONTAIN, CObjectFit.COVER, CObjectFit.SCALE_DOWN, CObjectFit.NONE };

        using (CPdfWriter writer = new CPdfWriter(pdfPath))
        using (CDocument document = new CDocument(writer, CPageSize.A4))
        {
            document.Add(new CParagraph("Object fit in a 90 x 90 pt box").SetFontSize(18).SimulateBold().SetFontColor(Navy));

            CTable table = new CTable(CUnitValue.CreatePercentArray(fits.Length)).UseAllAvailableWidth();
            foreach (CObjectFit fit in fits)
            {
                table.AddCell(new CCell()
                    .SetPadding(6)
                    .Add(new CImage(logo)
                        .SetWidth(90)
                        .SetHeight(90)
                        .SetObjectFit(fit)
                        .SetBackgroundColor(new CDeviceRgb(240, 244, 248)))
                    .Add(new CParagraph(fit.ToString()).SetFontSize(9).SetTextAlignment(CTextAlignment.CENTER)));
            }
            document.Add(table);

            document.Close();
        }
        Console.WriteLine($"  PDF saved as {pdfPath}");
    }

    /// <summary>
    /// Example 4: Place an image at a fixed position on a page, outside the normal flow, for example a logo or a
    /// stamp. Coordinates are in points from the bottom-left corner of the page.
    /// </summary>
    static void Example4_FixedPosition()
    {
        string pdfPath = SampleHelper.Output("CreateImage_4_fixed_position.pdf");
        CImageData logo = CImageDataFactory.Create(SampleHelper.Input("images/logo.png"));

        using (CPdfWriter writer = new CPdfWriter(pdfPath))
        using (CDocument document = new CDocument(writer, CPageSize.A4))
        {
            document.SetMargins(90, 50, 50, 50);

            // A logo in the top-right corner of page 1, 120 pt wide
            document.Add(new CImage(logo).SetFixedPosition(1, 595 - 50 - 120, 842 - 70, 120));

            document.Add(new CParagraph("Fixed position").SetFontSize(18).SimulateBold().SetFontColor(Navy));
            document.Add(new CParagraph(
                "The logo above is placed at a fixed position on page 1 and does not take space in the flow of the " +
                "document. The text starts below it because the top margin is larger.").SetFontColor(Gray));

            // A rotated image (angle in radians, counterclockwise)
            document.Add(new CParagraph()
                .SetTextAlignment(CTextAlignment.CENTER)
                .SetMarginTop(40)
                .Add(new CImage(CImageDataFactory.Create(SampleHelper.Input("images/compdfkit.png")))
                    .ScaleToFit(150, 40)
                    .SetRotationAngle(Math.PI / 12)));

            document.Close();
        }
        Console.WriteLine($"  PDF saved as {pdfPath}");
    }
}
