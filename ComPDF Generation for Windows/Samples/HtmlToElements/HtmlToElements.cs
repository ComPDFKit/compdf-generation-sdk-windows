using System;
using System.Linq;
using ComPDF.PDFGeneration;
using ComPDF.PDFGeneration.Kernel.Colors;
using ComPDF.PDFGeneration.Kernel.Geom;
using ComPDF.PDFGeneration.Kernel.Pdf;
using ComPDF.PDFGeneration.Layout;
using ComPDF.PDFGeneration.Layout.Element;
using ComPDF.PDFGeneration.Layout.Properties;

/// <summary>
/// HTML fragments as layout elements: <c>CHtmlConverter.ConvertToElement</c> parses HTML and CSS into an element
/// tree that can be inspected, edited with the <see cref="CElementEditing"/> extension methods, and added to a
/// <see cref="CDocument"/> together with elements built in code.
/// </summary>
class HtmlToElementsExamples
{
    private static readonly CColor Navy = new CDeviceRgb(18, 52, 86);

    static int Main(string[] args)
    {
        if (!SampleHelper.InitializeLibrary())
            return 1;

        Console.WriteLine("HTML to Elements Examples");
        Console.WriteLine("=================================");
        Console.WriteLine();

        SampleHelper.Run("Example 1: Mix HTML fragments with layout elements", Example1_MixHtmlAndElements);
        SampleHelper.Run("Example 2: Find and edit imported elements", Example2_EditImportedElements);

        return SampleHelper.Finish();
    }

    /// <summary>
    /// Example 1: Build the frame of a document in code and fill parts of it from HTML, for example rich text
    /// entered by users in a web editor.
    /// </summary>
    static void Example1_MixHtmlAndElements()
    {
        string userContent =
            "<style>h3 { font-size: 14pt; font-weight: bold; } b { font-weight: bold; } i { font-style: italic; }" +
            " li { margin-left: 4px; }</style>" +
            "<h3 style='color:#123456; margin:0 0 6px 0'>Release notes</h3>" +
            "<p>This release adds <b>image</b> and <i>footnote</i> support, and fixes " +
            "<span style='color:#c0392b'>three</span> layout issues.</p>" +
            "<ul><li>Faster table layout</li><li>Smaller PDF files</li></ul>";

        string pdfPath = SampleHelper.Output("HtmlToElements_1_mix.pdf");
        using (CPdfWriter writer = new CPdfWriter(pdfPath))
        using (CDocument document = new CDocument(writer, CPageSize.A4))
        {
            document.Add(new CParagraph("Product Newsletter").SetFontSize(22).SimulateBold().SetFontColor(Navy));
            document.Add(new CParagraph("Content below the line comes from an HTML fragment.").SetMarginBottom(8));

            // The imported root is owned by the caller until it is added to a document
            using (COwnedElement imported = CHtmlConverter.ConvertToElement(
                "<div style='background:#f2f6fa; padding:12px'>" + userContent + "</div>"))
            {
                document.Add(imported);
            }

            document.Add(new CParagraph("Elements built in code and imported from HTML share the same layout.")
                .SetMarginTop(12)
                .SimulateItalic());
            document.Close();
        }
        Console.WriteLine($"  PDF saved as {pdfPath}");
    }

    /// <summary>
    /// Example 2: Walk the imported tree, read tag names and attributes, find an element by its id, change it and
    /// append more HTML to it before the PDF is written.
    /// </summary>
    static void Example2_EditImportedElements()
    {
        string html =
            "<div id='card' style='border:1px solid #2980b9; border-radius:6px; padding:10px'>" +
            "<p id='title' style='font-weight:bold; font-size:14pt'>Order #1001</p>" +
            "<p id='status'>Status: pending</p>" +
            "<p>Contact: <a id='mail' href='mailto:orders@example.com'>orders@example.com</a></p>" +
            "</div>";

        string pdfPath = SampleHelper.Output("HtmlToElements_2_edit.pdf");
        using (COwnedElement root = CHtmlConverter.ConvertToElement(html))
        {
            // Print the element tree
            PrintTree(root, "  ");

            // Find elements by their HTML id and edit them
            IElement status = FindById(root, "status");
            IElement card = FindById(root, "card");
            IElement mail = FindById(root, "mail");
            if (status == null || card == null || mail == null)
                throw new InvalidOperationException("The expected elements were not found");

            Console.WriteLine($"  Link target of #mail: {mail.GetLinkTarget()}");

            // Replace the status paragraph with a new one built in code
            int index = card.GetChildren().ToList().FindIndex(child => child.IsSameElement(status));
            card.RemoveChild(status);
            card.InsertChild(index, new CParagraph("Status: shipped").SetFontColor(new CDeviceRgb(39, 174, 96)).SimulateBold());

            // Append more HTML at the end of the card
            card.AppendHtml("<p style='color:#707070; font-size:9pt'>Updated " + DateTime.Now.ToString("yyyy-MM-dd") + "</p>");

            using (CPdfWriter writer = new CPdfWriter(pdfPath))
            using (CDocument document = new CDocument(writer, CPageSize.A5))
            {
                document.Add(root);
                document.Close();
            }
        }
        Console.WriteLine($"  PDF saved as {pdfPath}");
    }

    /// <summary>Prints the tag name, type and id of each element of a tree.</summary>
    static void PrintTree(IElement element, string indent)
    {
        string id = element.GetAttribute(CHtmlAttribute.Id) is string value ? $" id={value}" : "";
        Console.WriteLine($"{indent}{element.GetTagName() ?? "-"} ({element.GetElementType()}){id}");
        foreach (CElementView child in element.GetChildren())
        {
            PrintTree(child, indent + "  ");
        }
    }

    /// <summary>Returns the first element of a tree whose HTML id attribute is the given id.</summary>
    static IElement FindById(IElement element, string id)
    {
        if (element.GetAttribute(CHtmlAttribute.Id) == id)
            return element;
        foreach (CElementView child in element.GetChildren())
        {
            IElement found = FindById(child, id);
            if (found != null)
                return found;
        }
        return null;
    }
}
