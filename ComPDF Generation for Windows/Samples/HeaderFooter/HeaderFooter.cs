using System;
using System.IO;
using ComPDF.PDFGeneration;

class HeaderFooterExamples
{
    /// <summary>
    /// Directory of the multi-page sample report and its resources
    /// </summary>
    private static readonly string HtmlDirectory = SampleHelper.Input("header_footer") + Path.DirectorySeparatorChar;

    /// <summary>
    /// Multi-page sample report; the first page is a cover
    /// </summary>
    private static readonly string HtmlFilePath = HtmlDirectory + "family_insurance_report.html";

    static int Main(string[] args)
    {
        if (!SampleHelper.InitializeLibrary())
            return 1;

        Console.WriteLine("Page Margins and Header/Footer Examples");
        Console.WriteLine("=================================");
        Console.WriteLine();

        HeaderFooterExamples examples = new HeaderFooterExamples();
        SampleHelper.Run("Example 1: Custom header and footer", examples.Example1_CustomHeaderFooter);
        SampleHelper.Run("Example 2: Default header and footer", examples.Example2_DefaultHeaderFooter);
        SampleHelper.Run("Example 3: Footer only", examples.Example3_FooterOnly);

        return SampleHelper.Finish();
    }

    /// <summary>
    /// Converts the sample HTML with the given properties and reports the result
    /// </summary>
    private bool Convert(CConverterProperties properties, string pdfPath)
    {
        CErrorCode result = CHtmlConverter.ConvertToPdf(HtmlFilePath, pdfPath, properties);
        if (result != CErrorCode.HTML_CONVERTER_SUCCESS)
        {
            Console.WriteLine($"  Conversion failed, error code: {result}");
            return false;
        }
        Console.WriteLine($"  PDF saved as {pdfPath}");
        return true;
    }

    /// <summary>
    /// Example 1: Custom header and footer
    /// Sets page margins, custom header/footer templates, and skips the cover page
    /// </summary>
    public bool Example1_CustomHeaderFooter()
    {
        // Method: SetPageMargins(CPageMargins margins) / SetHeaderFooterOptions(CHeaderFooterOptions options)
        using (CConverterProperties properties = new CConverterProperties())
        {
            properties.SetBaseUri(HtmlDirectory);
            properties.SetPageSize(new CSize { Width = 595, Height = 842 });

            // Page margins are in CSS px.
            // The header and footer are drawn inside the top and bottom margins.
            // Margins declared by @page in the HTML take precedence.
            properties.SetPageMargins(new CPageMargins
            {
                Top = 35,
                Right = 0,
                Bottom = 42,
                Left = 0
            });

            CHeaderFooterOptions options = new CHeaderFooterOptions();

            options.DisplayHeaderFooter = true;

            // An empty string uses the built-in default template.
            // Use "<div></div>" to turn off one of the bands.
            options.HeaderTemplate = @"<div style=""height:25px;background:linear-gradient(#6097c7 41%,#fff 40%)"">
    <div style=""float:right;width:200px;height:25px;margin-right:0.6cm;background:#6097c7;
                transform:skewX(-30deg);border-radius:0 0 3px 3px""></div>
</div>";

            // Templates do not inherit the document CSS and do not run JavaScript.
            // Elements with the classes date, title, url, pageNumber and totalPages are filled for each page.
            // The template width is the page width minus the left and right margins, so with zero
            // side margins the horizontal spacing is set inside the template.
            options.FooterTemplate = @"<div style=""position:relative;height:42px;
            font-family:Helvetica, Arial, sans-serif;
            font-size:8pt;line-height:14px;color:#000"">
    <div style=""position:absolute;left:0;right:0;top:0;border-top:1px solid #f2f2f2""></div>
    <div style=""position:absolute;left:32px;top:2px;white-space:nowrap"">
        This report is for reference only. Please refer to the policy terms of your insurer for details.
    </div>
    <div style=""position:absolute;right:0.6cm;top:2px;white-space:nowrap"">
        Date: <span class=""date""></span>
    </div>
    <div style=""position:absolute;left:32px;bottom:1px;font-size:7.5pt;line-height:14px;
                color:#707070;white-space:nowrap"">
        Page <span class=""pageNumber""></span> of <span class=""totalPages""></span>
    </div>
</div>";

            // Base directory for relative images, CSS and fonts in the templates.
            // Empty uses the document resource directory.
            options.BaseUri = HtmlDirectory;

            // Overrides the document <title>
            options.Title = "Family Insurance Review Report";

            // In-memory HTML has no address; for a local file the URL can be passed explicitly
            options.Url = HtmlFilePath;

            // A fixed date can be set; empty uses the local date and time of the conversion
            options.Date = "2026-09-23";

            // The first page is a cover:
            // it shows no header/footer and is not counted in the page numbers
            options.SkipLeadingTemplatePages = 1;
            options.SkipLeadingNumberedPages = 1;

            if (!properties.SetHeaderFooterOptions(options))
            {
                Console.WriteLine("  Failed to set header/footer options");
                return false;
            }

            // Read the settings back
            CPageMargins margins = properties.GetPageMargins();
            CHeaderFooterOptions current = properties.GetHeaderFooterOptions();
            Console.WriteLine($"  Page margins (top, right, bottom, left): {margins.Top}, {margins.Right}, {margins.Bottom}, {margins.Left}");
            Console.WriteLine($"  Header/footer enabled: {current.DisplayHeaderFooter}, title: {current.Title}, date: {current.Date}");

            return Convert(properties, SampleHelper.Output("HeaderFooter_1_custom.pdf"));
        }
    }

    /// <summary>
    /// Example 2: Default header and footer
    /// Empty templates use the built-in defaults: date and title in the header,
    /// URL and "page / total" in the footer
    /// </summary>
    public bool Example2_DefaultHeaderFooter()
    {
        using (CConverterProperties properties = new CConverterProperties())
        {
            properties.SetBaseUri(HtmlDirectory);
            properties.SetPageSize(new CSize { Width = 595, Height = 842 });
            properties.SetPageMargins(new CPageMargins { Top = 40, Right = 0, Bottom = 40, Left = 0 });

            CHeaderFooterOptions options = new CHeaderFooterOptions
            {
                DisplayHeaderFooter = true,
                Url = "https://www.compdf.com"
            };
            properties.SetHeaderFooterOptions(options);

            return Convert(properties, SampleHelper.Output("HeaderFooter_2_default.pdf"));
        }
    }

    /// <summary>
    /// Example 3: Footer only
    /// "<div></div>" explicitly leaves the header blank;
    /// an empty string would fall back to the default template
    /// </summary>
    public bool Example3_FooterOnly()
    {
        using (CConverterProperties properties = new CConverterProperties())
        {
            properties.SetBaseUri(HtmlDirectory);
            properties.SetPageSize(new CSize { Width = 595, Height = 842 });
            properties.SetPageMargins(new CPageMargins { Top = 35, Right = 0, Bottom = 42, Left = 0 });

            CHeaderFooterOptions options = new CHeaderFooterOptions
            {
                DisplayHeaderFooter = true,
                HeaderTemplate = "<div></div>",
                FooterTemplate = @"<div style=""width:100%; font-size:9pt; text-align:center; padding-top:12px;"">
    - <span class=""pageNumber""></span> -
</div>",
                SkipLeadingTemplatePages = 1,
                SkipLeadingNumberedPages = 1
            };
            properties.SetHeaderFooterOptions(options);

            return Convert(properties, SampleHelper.Output("HeaderFooter_3_footer_only.pdf"));
        }
    }
}
